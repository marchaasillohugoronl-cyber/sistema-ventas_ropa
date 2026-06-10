using MediatR;
using Microsoft.EntityFrameworkCore;
using VentaRopa.Application.Common.Exceptions;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Application.Features.CierreCaja.Commands.CerrarCaja;

public class CerrarCajaHandler(IApplicationDbContext context)
    : IRequestHandler<CerrarCajaCommand, CerrarCajaResponse>
{
    public async Task<CerrarCajaResponse> Handle(CerrarCajaCommand request, CancellationToken ct)
    {
        var cierre = await context.CierresCaja.FindAsync([request.CierreCajaId], ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.CierreCaja), request.CierreCajaId);

        // Calcular totales del turno desde ventas confirmadas
        var ventas = await context.Ventas
            .Include(v => v.Pagos)
            .Where(v => v.SucursalId == cierre.SucursalId &&
                        v.FechaVenta >= cierre.FechaApertura &&
                        v.Estado == EstadoVenta.Confirmada)
            .ToListAsync(ct);

        var pagos = ventas.SelectMany(v => v.Pagos).ToList();

        cierre.Cerrar(
            request.EfectivoContado,
            pagos.Where(p => p.Metodo == MetodoPago.Efectivo).Sum(p => p.Monto),
            pagos.Where(p => p.Metodo is MetodoPago.TarjetaCredito or MetodoPago.TarjetaDebito).Sum(p => p.Monto),
            pagos.Where(p => p.Metodo == MetodoPago.Yape).Sum(p => p.Monto),
            pagos.Where(p => p.Metodo == MetodoPago.Plin).Sum(p => p.Monto),
            pagos.Where(p => p.Metodo == MetodoPago.Transferencia).Sum(p => p.Monto),
            ventas.Count,
            request.Observaciones);

        await context.SaveChangesAsync(ct);

        return new CerrarCajaResponse(
            cierre.TotalVentas,
            cierre.EfectivoEsperado,
            cierre.EfectivoContado,
            cierre.Diferencia,
            cierre.Cuadrado,
            cierre.RequiereAutorizacion);
    }
}
