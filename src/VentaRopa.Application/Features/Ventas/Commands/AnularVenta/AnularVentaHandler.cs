using MediatR;
using Microsoft.EntityFrameworkCore;
using VentaRopa.Application.Common.Exceptions;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Domain.Entities;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Application.Features.Ventas.Commands.AnularVenta;

public class AnularVentaHandler(
    IApplicationDbContext context,
    IComprobanteService comprobanteService,
    IPublisher publisher) : IRequestHandler<AnularVentaCommand>
{
    public async Task Handle(AnularVentaCommand request, CancellationToken ct)
    {
        var venta = await context.Ventas
            .Include(v => v.Detalles)
            .FirstOrDefaultAsync(v => v.Id == request.VentaId, ct)
            ?? throw new NotFoundException(nameof(Venta), request.VentaId);

        // Reintegrar stock al inventario (R28)
        foreach (var detalle in venta.Detalles)
        {
            var variante = await context.ProductoVariantes.FindAsync([detalle.ProductoVarianteId], ct);
            if (variante != null)
                variante.AgregarStock(detalle.Cantidad, variante.CostoPromedio);
        }

        venta.Anular(request.Motivo);
        await context.SaveChangesAsync(ct);

        // Generar nota de crédito automática (R30)
        var comprobante = await context.Comprobantes
            .FirstOrDefaultAsync(c => c.VentaId == request.VentaId &&
                c.Estado == EstadoComprobante.Aceptado, ct);

        if (comprobante != null)
            await comprobanteService.EmitirNotaCreditoAsync(venta, comprobante, request.Motivo, ct);

        foreach (var evt in venta.DomainEvents)
            await publisher.Publish(evt, ct);
        venta.ClearDomainEvents();
    }
}
