using MediatR;

namespace VentaRopa.Application.Features.Inventario.Queries.BuscarProducto;

public record BuscarProductoQuery : IRequest<List<ProductoVarianteDto>>
{
    public string? CodigoBarras { get; init; }
    public string? Talla { get; init; }
    public string? Color { get; init; }
    public string? Nombre { get; init; }
    public Guid? CategoriaId { get; init; }
    public string? Temporada { get; init; }
    public bool SoloConStock { get; init; } = true;
}

public record ProductoVarianteDto(
    Guid Id,
    Guid ProductoId,
    string ProductoNombre,
    string? Marca,
    string? Temporada,
    string Talla,
    string Color,
    decimal PrecioVenta,
    decimal CostoPromedio,
    int Stock,
    string? CodigoBarras,
    string? FotoUrl,
    bool BajoStockMinimo);
