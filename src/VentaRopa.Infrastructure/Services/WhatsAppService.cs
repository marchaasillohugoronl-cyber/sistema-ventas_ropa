using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Infrastructure.Settings;

namespace VentaRopa.Infrastructure.Services;

public class WhatsAppService(
    HttpClient http,
    IOptions<WhatsAppSettings> options,
    ILogger<WhatsAppService> logger) : IWhatsAppService
{
    private readonly WhatsAppSettings _cfg = options.Value;

    public async Task EnviarComprobanteAsync(string telefono, string numeroComprobante,
        string pdfBase64, CancellationToken ct = default)
    {
        await EnviarAsync(telefono, new
        {
            messaging_product = "whatsapp",
            to = Normalizar(telefono),
            type = "document",
            document = new
            {
                filename = $"{numeroComprobante}.pdf",
                caption = $"Tu comprobante {numeroComprobante}. ¡Gracias por tu compra!",
                data = pdfBase64
            }
        }, ct);
    }

    public async Task EnviarMensajeAsync(string telefono, string mensaje, CancellationToken ct = default)
    {
        await EnviarAsync(telefono, new
        {
            messaging_product = "whatsapp",
            to = Normalizar(telefono),
            type = "text",
            text = new { body = mensaje }
        }, ct);
    }

    public async Task EnviarMasivoAsync(IEnumerable<string> telefonos, string mensaje, CancellationToken ct = default)
    {
        // Envío en lotes de 10 para respetar rate limits de la API de Meta
        var lotes = telefonos.Chunk(10);
        foreach (var lote in lotes)
        {
            var tareas = lote.Select(t => EnviarMensajeAsync(t, mensaje, ct));
            await Task.WhenAll(tareas);
            await Task.Delay(1000, ct);  // 1s entre lotes
        }
    }

    public async Task EnviarCuponCumpleanosAsync(string telefono, string nombreCliente,
        string codigoCupon, CancellationToken ct = default)
    {
        var mensaje = $"🎂 ¡Feliz cumpleaños {nombreCliente}! " +
                      $"Te regalamos un cupón de 10% de descuento: *{codigoCupon}*. " +
                      $"Válido por 7 días. ¡Te esperamos!";
        await EnviarMensajeAsync(telefono, mensaje, ct);
    }

    private async Task EnviarAsync(string telefono, object payload, CancellationToken ct)
    {
        try
        {
            var url = $"https://graph.facebook.com/v19.0/{_cfg.PhoneNumberId}/messages";
            http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _cfg.AccessToken);
            var response = await http.PostAsJsonAsync(url, payload, ct);
            if (!response.IsSuccessStatusCode)
                logger.LogWarning("WhatsApp API error {Status} para {Tel}", response.StatusCode, telefono);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error enviando WhatsApp a {Tel}", telefono);
        }
    }

    private static string Normalizar(string tel)
    {
        var limpio = new string(tel.Where(char.IsDigit).ToArray());
        return limpio.StartsWith("51") ? limpio : "51" + limpio;
    }
}
