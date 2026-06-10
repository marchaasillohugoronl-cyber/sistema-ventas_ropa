using VentaRopa.Domain.Entities;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Application.Common.Interfaces;

public interface IComprobanteService
{
    Task<Comprobante> EmitirAsync(Venta venta, TipoComprobante tipo, CancellationToken ct = default);
    Task<Comprobante> EmitirNotaCreditoAsync(Venta ventaOriginal, Comprobante comprobanteOrigen,
        string motivo, CancellationToken ct = default);
    Task<string> ObtenerPdfBase64Async(Guid comprobanteId, CancellationToken ct = default);
    Task<bool> ConsultarEstadoAsync(Guid comprobanteId, CancellationToken ct = default);
}
