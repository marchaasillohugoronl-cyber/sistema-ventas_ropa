using MediatR;
using Microsoft.EntityFrameworkCore;
using VentaRopa.Application.Common.Interfaces;

namespace VentaRopa.Application.Features.Inventario.Queries.BuscarProducto;

public class BuscarProductoHandler(IApplicationDbContext context)
    : IRequestHandler<BuscarProductoQuery, List<ProductoVarianteDto>>
{
    public async Task<List<ProductoVarianteDto>> Handle(BuscarProductoQuery request, CancellationToken ct)
    {
        var query = context.ProductoVariantes
            .Include(v => v.Producto)
            .Where(v => v.Activo && v.Producto != null && v.Producto.Activo);

        if (!string.IsNullOrWhiteSpace(request.CodigoBarras))
            query = query.Where(v => v.CodigoBarras == request.CodigoBarras);

        if (!string.IsNullOrWhiteSpace(request.Talla))
            query = query.Where(v => v.Talla.ToLower() == request.Talla.ToLower());

        if (!string.IsNullOrWhiteSpace(request.Color))
            query = query.Where(v => v.Color.ToLower().Contains(request.Color.ToLower()));

        if (!string.IsNullOrWhiteSpace(request.Nombre))
            query = query.Where(v => v.Producto!.Nombre.ToLower().Contains(request.Nombre.ToLower()));

        if (request.CategoriaId.HasValue)
            query = query.Where(v => v.Producto!.CategoriaId == request.CategoriaId);

        if (!string.IsNullOrWhiteSpace(request.Temporada))
            query = query.Where(v => v.Producto!.Temporada == request.Temporada);

        if (request.SoloConStock)
            query = query.Where(v => v.Stock > 0);

        return await query
            .OrderBy(v => v.Producto!.Nombre).ThenBy(v => v.Talla)
            .Select(v => new ProductoVarianteDto(
                v.Id,
                v.ProductoId,
                v.Producto!.Nombre,
                v.Producto.Marca,
                v.Producto.Temporada,
                v.Talla,
                v.Color,
                v.PrecioVenta,
                v.CostoPromedio,
                v.Stock,
                v.CodigoBarras,
                v.FotoUrl,
                v.Stock <= v.StockMinimo))  // inline: no usar propiedad calculada en LINQ-to-SQL
            .ToListAsync(ct);
    }
}
