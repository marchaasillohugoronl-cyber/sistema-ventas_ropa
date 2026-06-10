using MediatR;
using Microsoft.EntityFrameworkCore;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Application.Features.Ventas.Queries.ObtenerVentasDia;

public class ObtenerVentasDiaHandler(IApplicationDbContext context)
    : IRequestHandler<ObtenerVentasDiaQuery, VentasDiaResponse>
{
    public async Task<VentasDiaResponse> Handle(ObtenerVentasDiaQuery request, CancellationToken ct)
    {
        var fecha = request.Fecha?.Date ?? DateTime.UtcNow.Date;
        var siguiente = fecha.AddDays(1);

        var ventas = await context.Ventas
            .Include(v => v.Cliente)
            .Include(v => v.Pagos)
            .Where(v => v.SucursalId == request.SucursalId &&
                        v.FechaVenta >= fecha &&
                        v.FechaVenta < siguiente &&
                        v.Estado != EstadoVenta.Anulada)
            .OrderByDescending(v => v.FechaVenta)
            // NombreCompleto no se puede traducir a SQL — traer datos y procesar en memoria
            .Select(v => new
            {
                v.Id, v.NumeroVenta, v.FechaVenta, v.Total, v.Estado,
                ClienteNombres = v.Cliente != null ? v.Cliente.Nombres : null,
                ClienteApellidos = v.Cliente != null ? v.Cliente.Apellidos : null,
                Pagos = v.Pagos.Select(p => new { p.Metodo, p.Monto })
            })
            .ToListAsync(ct);

        // Buscar comprobantes por separado (evita Join complejo)
        var ventaIds = ventas.Select(v => v.Id).ToList();
        var comprobantes = await context.Comprobantes
            .Where(c => ventaIds.Contains(c.VentaId) && c.Estado == EstadoComprobante.Aceptado)
            .Select(c => new { c.VentaId, c.Serie, c.Correlativo })
            .ToListAsync(ct);

        var comprobanteMap = comprobantes.ToDictionary(
            c => c.VentaId,
            c => $"{c.Serie}-{c.Correlativo:D8}");

        var resumen = ventas.Select(v => new ResumenVentaDto(
            v.Id,
            v.NumeroVenta,
            v.FechaVenta,
            v.ClienteNombres != null ? $"{v.ClienteNombres} {v.ClienteApellidos}" : null,
            v.Total,
            v.Estado,
            comprobanteMap.GetValueOrDefault(v.Id))).ToList();

        var totalVentas = ventas.Sum(v => v.Total);
        var n = ventas.Count;
        var todosPagos = ventas.SelectMany(v => v.Pagos).ToList();

        return new VentasDiaResponse(
            TotalVentas: totalVentas,
            NumeroTransacciones: n,
            TicketPromedio: n > 0 ? Math.Round(totalVentas / n, 2) : 0,
            TotalEfectivo: todosPagos.Where(p => p.Metodo == MetodoPago.Efectivo).Sum(p => p.Monto),
            TotalYape: todosPagos.Where(p => p.Metodo == MetodoPago.Yape).Sum(p => p.Monto),
            TotalPlin: todosPagos.Where(p => p.Metodo == MetodoPago.Plin).Sum(p => p.Monto),
            TotalTarjeta: todosPagos.Where(p => p.Metodo is MetodoPago.TarjetaCredito or MetodoPago.TarjetaDebito).Sum(p => p.Monto),
            TotalTransferencia: todosPagos.Where(p => p.Metodo == MetodoPago.Transferencia).Sum(p => p.Monto),
            Ventas: resumen);
    }
}
