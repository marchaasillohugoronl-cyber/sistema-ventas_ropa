using MediatR;
using Microsoft.EntityFrameworkCore;
using VentaRopa.Application.Common.Exceptions;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Domain.Entities;

namespace VentaRopa.Application.Features.Ventas.Commands.RegistrarVenta;

public class RegistrarVentaHandler(
    IApplicationDbContext context,
    IComprobanteService comprobanteService,
    IPublisher publisher) : IRequestHandler<RegistrarVentaCommand, RegistrarVentaResponse>
{
    public async Task<RegistrarVentaResponse> Handle(RegistrarVentaCommand request, CancellationToken ct)
    {
        var venta = Venta.Crear(request.SucursalId, request.UsuarioId, request.ClienteId);

        foreach (var item in request.Items)
        {
            var variante = await context.ProductoVariantes
                .Include(v => v.Producto)
                .FirstOrDefaultAsync(v => v.Id == item.ProductoVarianteId && v.Activo, ct)
                ?? throw new NotFoundException(nameof(ProductoVariante), item.ProductoVarianteId);

            if (!variante.DescontarStock(item.Cantidad, request.SucursalId))
                throw new InvalidOperationException(
                    $"Stock insuficiente para '{variante.Producto?.Nombre} {variante.Talla}/{variante.Color}'. " +
                    $"Stock disponible: {variante.Stock}");

            venta.AgregarItem(variante.Id, item.Cantidad, item.PrecioUnitario, item.Descuento);
        }

        if (request.DescuentoGeneral > 0)
            venta.AplicarDescuento(request.DescuentoGeneral);

        if (request.EsCredito)
        {
            venta.MarcarComoCredito();
        }
        else
        {
            foreach (var pago in request.Pagos)
                venta.AgregarPago(pago.Metodo, pago.Monto, pago.Referencia);
        }

        venta.Confirmar();

        // Acumular puntos del cliente (R33)
        if (request.ClienteId.HasValue)
        {
            var cliente = await context.Clientes.FindAsync([request.ClienteId.Value], ct);
            cliente?.RegistrarCompra(venta.Total);
        }

        context.Ventas.Add(venta);
        await context.SaveChangesAsync(ct);

        // Publicar domain events (stock bajo, notificaciones, etc.)
        foreach (var evt in venta.DomainEvents)
            await publisher.Publish(evt, ct);
        venta.ClearDomainEvents();

        // Emitir comprobante SUNAT (R01/R02)
        var comprobante = await comprobanteService.EmitirAsync(venta, request.TipoComprobante, ct);

        return new RegistrarVentaResponse(
            venta.Id,
            venta.NumeroVenta,
            venta.Total,
            venta.Igv,
            comprobante.NumeroCompleto,
            comprobante.Id);
    }
}
