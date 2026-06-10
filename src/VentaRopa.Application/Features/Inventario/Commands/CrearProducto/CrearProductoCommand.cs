using MediatR;

namespace VentaRopa.Application.Features.Inventario.Commands.CrearProducto;

public record CrearProductoCommand : IRequest<Guid>
{
    public string Nombre { get; init; } = string.Empty;
    public string? Descripcion { get; init; }
    public string? Marca { get; init; }
    public string? Temporada { get; init; }
    public string? Coleccion { get; init; }
    public Guid CategoriaId { get; init; }
    public List<VarianteDto> Variantes { get; init; } = [];
}

public record VarianteDto(
    string Talla,
    string Color,
    decimal PrecioVenta,
    decimal CostoInicial,
    int StockInicial,
    int StockMinimo = 3);
