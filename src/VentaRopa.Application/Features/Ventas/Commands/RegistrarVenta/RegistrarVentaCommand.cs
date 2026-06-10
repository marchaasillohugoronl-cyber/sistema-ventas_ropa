using MediatR;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Application.Features.Ventas.Commands.RegistrarVenta;

public record RegistrarVentaCommand : IRequest<RegistrarVentaResponse>
{
    public Guid SucursalId { get; init; }
    public Guid UsuarioId { get; init; }
    public Guid? ClienteId { get; init; }
    public TipoComprobante TipoComprobante { get; init; } = TipoComprobante.Boleta;
    public decimal DescuentoGeneral { get; init; }
    public bool EsCredito { get; init; }
    public List<ItemVentaDto> Items { get; init; } = [];
    public List<PagoVentaDto> Pagos { get; init; } = [];
    public string? Observaciones { get; init; }
}

public record ItemVentaDto(
    Guid ProductoVarianteId,
    int Cantidad,
    decimal PrecioUnitario,
    decimal Descuento = 0);

public record PagoVentaDto(
    MetodoPago Metodo,
    decimal Monto,
    string? Referencia = null);

public record RegistrarVentaResponse(
    Guid VentaId,
    string NumeroVenta,
    decimal Total,
    decimal Igv,
    string? NumeroComprobante,
    Guid? ComprobanteId);
