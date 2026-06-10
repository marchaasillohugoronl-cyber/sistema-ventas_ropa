using MediatR;
using Microsoft.EntityFrameworkCore;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Application.Features.Reportes.Queries.RankingProductos;

public class RankingProductosHandler(IApplicationDbContext context)
    : IRequestHandler<RankingProductosQuery, List<RankingProductoDto>>
{
    public async Task<List<RankingProductoDto>> Handle(RankingProductosQuery request, CancellationToken ct)
    {
        // Join explícito: VentaDetalle no tiene propiedad Venta — se evita navigation property
        var resultado = await (
            from d in context.VentaDetalles
            join v in context.Ventas on d.VentaId equals v.Id
            join pv in context.ProductoVariantes on d.ProductoVarianteId equals pv.Id
            join p in context.Productos on pv.ProductoId equals p.Id
            where v.SucursalId == request.SucursalId &&
                  v.FechaVenta >= request.Desde &&
                  v.FechaVenta <= request.Hasta &&
                  v.Estado == EstadoVenta.Confirmada
            group new
            {
                d.Cantidad,
                Monto = d.PrecioUnitario * d.Cantidad - d.DescuentoItem,
                pv.PrecioVenta,
                pv.CostoPromedio,
                pv.Stock
            }
            by new { pv.Id, p.Nombre, pv.Talla, pv.Color } into g
            orderby g.Sum(x => x.Cantidad) descending
            select new RankingProductoDto(
                g.Key.Id,
                g.Key.Nombre,
                g.Key.Talla,
                g.Key.Color,
                g.Sum(x => x.Cantidad),
                g.Sum(x => x.Monto),
                // MargenBruto inline — no se puede usar la propiedad calculada
                g.Max(x => x.PrecioVenta) > 0
                    ? Math.Round((g.Max(x => x.PrecioVenta) - g.Max(x => x.CostoPromedio))
                        / g.Max(x => x.PrecioVenta) * 100, 2)
                    : 0,
                g.Max(x => x.Stock))
        ).Take(request.Top).ToListAsync(ct);

        return resultado;
    }
}
