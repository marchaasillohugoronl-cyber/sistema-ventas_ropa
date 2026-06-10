using MediatR;
using VentaRopa.Application.Common.Exceptions;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Domain.Entities;

namespace VentaRopa.Application.Features.Inventario.Commands.AgregarStock;

public class AgregarStockHandler(IApplicationDbContext context)
    : IRequestHandler<AgregarStockCommand>
{
    public async Task Handle(AgregarStockCommand request, CancellationToken ct)
    {
        var variante = await context.ProductoVariantes.FindAsync([request.ProductoVarianteId], ct)
            ?? throw new NotFoundException(nameof(ProductoVariante), request.ProductoVarianteId);

        variante.AgregarStock(request.Cantidad, request.CostoUnitario);
        await context.SaveChangesAsync(ct);
    }
}
