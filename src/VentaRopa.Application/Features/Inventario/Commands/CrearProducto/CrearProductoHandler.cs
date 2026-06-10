using MediatR;
using VentaRopa.Application.Common.Exceptions;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Domain.Entities;

namespace VentaRopa.Application.Features.Inventario.Commands.CrearProducto;

public class CrearProductoHandler(IApplicationDbContext context)
    : IRequestHandler<CrearProductoCommand, Guid>
{
    public async Task<Guid> Handle(CrearProductoCommand request, CancellationToken ct)
    {
        var categoria = await context.Categorias.FindAsync([request.CategoriaId], ct)
            ?? throw new NotFoundException(nameof(Categoria), request.CategoriaId);

        var producto = Producto.Crear(
            request.Nombre, request.CategoriaId, request.Descripcion,
            request.Marca, request.Temporada, request.Coleccion);

        foreach (var v in request.Variantes)
        {
            var variante = producto.AgregarVariante(
                v.Talla, v.Color, v.PrecioVenta, v.CostoInicial, v.StockMinimo);

            if (v.StockInicial > 0)
                variante.AgregarStock(v.StockInicial, v.CostoInicial);
        }

        context.Productos.Add(producto);
        await context.SaveChangesAsync(ct);
        return producto.Id;
    }
}
