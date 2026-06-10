using MediatR;
using Microsoft.EntityFrameworkCore;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Application.Features.Reportes.Queries.Dashboard;

public class ObtenerDashboardHandler(IApplicationDbContext context)
    : IRequestHandler<ObtenerDashboardQuery, DashboardDto>
{
    public async Task<DashboardDto> Handle(ObtenerDashboardQuery request, CancellationToken ct)
    {
        var hoy = DateTime.UtcNow.Date;
        var manana = hoy.AddDays(1);
        var inicioSemana = hoy.AddDays(-(int)hoy.DayOfWeek);
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
        var inicioMesAnterior = inicioMes.AddMonths(-1);

        var ventasHoy = await context.Ventas
            .Where(v => v.SucursalId == request.SucursalId &&
                        v.FechaVenta >= hoy && v.FechaVenta < manana &&
                        v.Estado == EstadoVenta.Confirmada)
            .Select(v => new { v.Total, v.FechaVenta })
            .ToListAsync(ct);

        var totalHoy = ventasHoy.Sum(v => v.Total);
        var nHoy = ventasHoy.Count;

        var totalSemana = await context.Ventas
            .Where(v => v.SucursalId == request.SucursalId &&
                        v.FechaVenta >= inicioSemana && v.Estado == EstadoVenta.Confirmada)
            .SumAsync(v => v.Total, ct);

        var totalMes = await context.Ventas
            .Where(v => v.SucursalId == request.SucursalId &&
                        v.FechaVenta >= inicioMes && v.Estado == EstadoVenta.Confirmada)
            .SumAsync(v => v.Total, ct);

        var totalMesAnterior = await context.Ventas
            .Where(v => v.SucursalId == request.SucursalId &&
                        v.FechaVenta >= inicioMesAnterior && v.FechaVenta < inicioMes &&
                        v.Estado == EstadoVenta.Confirmada)
            .SumAsync(v => v.Total, ct);

        var crecimiento = totalMesAnterior > 0
            ? Math.Round((totalMes - totalMesAnterior) / totalMesAnterior * 100, 1)
            : 0;

        var bajoStock = await context.ProductoVariantes
            .CountAsync(v => v.Stock <= v.StockMinimo && v.Activo, ct);  // inline, no BajoStockMinimo

        var clientesNuevos = await context.Clientes
            .CountAsync(c => c.CreadoEn >= hoy && c.CreadoEn < manana, ct);

        // Top productos — join explícito para evitar computed properties y problemas de traducción
        var topProductos = await (
            from d in context.VentaDetalles
            join v in context.Ventas on d.VentaId equals v.Id
            join pv in context.ProductoVariantes on d.ProductoVarianteId equals pv.Id
            join p in context.Productos on pv.ProductoId equals p.Id
            where v.SucursalId == request.SucursalId &&
                  v.FechaVenta >= inicioMes &&
                  v.Estado == EstadoVenta.Confirmada
            group new { d.Cantidad, Monto = d.PrecioUnitario * d.Cantidad - d.DescuentoItem }
                by new { pv.Id, p.Nombre, pv.Talla, pv.Color } into g
            orderby g.Sum(x => x.Cantidad) descending
            select new TopProductoDto(
                g.Key.Nombre,
                g.Key.Talla,
                g.Key.Color,
                g.Sum(x => x.Cantidad),
                g.Sum(x => x.Monto))
        ).Take(5).ToListAsync(ct);

        var porHora = ventasHoy
            .GroupBy(v => v.FechaVenta.Hour)
            .Select(g => new PorHoraDto(g.Key, g.Sum(v => v.Total), g.Count()))
            .OrderBy(h => h.Hora)
            .ToList();

        return new DashboardDto(
            totalHoy, nHoy,
            nHoy > 0 ? Math.Round(totalHoy / nHoy, 2) : 0,
            totalSemana, totalMes, crecimiento,
            bajoStock, clientesNuevos, topProductos, porHora);
    }
}
