using MediatR;

namespace VentaRopa.Application.Features.Reportes.Queries.RankingProductos;

public record RankingProductosQuery(
    Guid SucursalId,
    DateTime Desde,
    DateTime Hasta,
    int Top = 20) : IRequest<List<RankingProductoDto>>;

public record RankingProductoDto(
    Guid VarianteId,
    string Producto,
    string Talla,
    string Color,
    int UnidadesVendidas,
    decimal TotalVentas,
    decimal MargenBruto,
    int StockActual);
