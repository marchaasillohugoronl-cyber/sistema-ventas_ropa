using MediatR;

namespace VentaRopa.Application.Features.Inventario.Commands.AgregarStock;

public record AgregarStockCommand(
    Guid ProductoVarianteId,
    int Cantidad,
    decimal CostoUnitario,
    Guid? OrdenCompraId = null) : IRequest;
