namespace VentaRopa.Application.Common.Interfaces;

public interface IWhatsAppService
{
    Task EnviarComprobanteAsync(string telefono, string numeroComprobante, string pdfBase64, CancellationToken ct = default);
    Task EnviarMensajeAsync(string telefono, string mensaje, CancellationToken ct = default);
    Task EnviarMasivoAsync(IEnumerable<string> telefonos, string mensaje, CancellationToken ct = default);
    Task EnviarCuponCumpleanosAsync(string telefono, string nombreCliente, string codigoCupon, CancellationToken ct = default);
}
