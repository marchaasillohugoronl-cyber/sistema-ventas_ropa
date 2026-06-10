using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Domain.Entities;
using VentaRopa.Domain.Enums;
using VentaRopa.Infrastructure.Settings;

namespace VentaRopa.Infrastructure.Services;

public class NubefactService(
    HttpClient http,
    IApplicationDbContext context,
    IOptions<NubefactSettings> options,
    ILogger<NubefactService> logger) : IComprobanteService
{
    private readonly NubefactSettings _cfg = options.Value;

    public async Task<Comprobante> EmitirAsync(Venta venta, TipoComprobante tipo, CancellationToken ct)
    {
        var serie = tipo == TipoComprobante.Boleta ? _cfg.SerieBoleta : _cfg.SerieFactura;
        var correlativo = await ObtenerSiguienteCorrelativoAsync(serie, tipo, ct);
        var comprobante = Comprobante.Crear(venta.Id, tipo, serie, correlativo);

        try
        {
            var payload = ConstruirPayload(venta, comprobante);
            var response = await http.PostAsJsonAsync(_cfg.UrlApi, payload, ct);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<NubefactResponse>(ct);
                if (result?.Aceptada == true)
                    comprobante.RegistrarRespuestaSunat(
                        result.XmlFirmado ?? string.Empty,
                        result.Cdr ?? string.Empty,
                        result.Hash ?? string.Empty,
                        result.LinkPdf);
                else
                    comprobante.MarcarRechazado();
            }
            else
            {
                logger.LogError("Nubefact devolvió {Status} para {Numero}",
                    response.StatusCode, comprobante.NumeroCompleto);
                comprobante.MarcarError();
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error emitiendo comprobante {Numero}", comprobante.NumeroCompleto);
            // R06 — modo contingencia si no hay internet
            comprobante.MarcarError();
        }

        context.Comprobantes.Add(comprobante);
        await context.SaveChangesAsync(ct);
        return comprobante;
    }

    public async Task<Comprobante> EmitirNotaCreditoAsync(Venta ventaOriginal, Comprobante origen,
        string motivo, CancellationToken ct)
    {
        var serie = $"BC{_cfg.SerieBoleta[1..]}";
        var correlativo = await ObtenerSiguienteCorrelativoAsync(serie, TipoComprobante.NotaCredito, ct);
        var nc = Comprobante.CrearNotaCredito(ventaOriginal.Id, serie, correlativo, origen.Id, motivo);

        // Mismo flujo de emisión
        try
        {
            var payload = new { tipo = "nota_credito", origen = origen.NumeroCompleto, motivo };
            var response = await http.PostAsJsonAsync(_cfg.UrlApi + "/nota-credito", payload, ct);
            if (response.IsSuccessStatusCode)
                nc.RegistrarRespuestaSunat(string.Empty, string.Empty, string.Empty);
            else
                nc.MarcarError();
        }
        catch { nc.MarcarError(); }

        context.Comprobantes.Add(nc);
        await context.SaveChangesAsync(ct);
        return nc;
    }

    public Task<string> ObtenerPdfBase64Async(Guid comprobanteId, CancellationToken ct)
        => Task.FromResult(string.Empty);

    public Task<bool> ConsultarEstadoAsync(Guid comprobanteId, CancellationToken ct)
        => Task.FromResult(true);

    private static object ConstruirPayload(Venta venta, Comprobante comprobante)
    {
        return new
        {
            operacion = "generar_comprobante",
            tipo_de_comprobante = comprobante.Tipo == TipoComprobante.Boleta ? 2 : 1,
            serie = comprobante.Serie,
            numero = comprobante.Correlativo,
            fecha_de_emision = comprobante.FechaEmision.ToString("dd-MM-yyyy"),
            moneda = 1,
            total_gravada = venta.BaseImponible - venta.Igv,
            igv = venta.Igv,
            total = venta.Total,
            items = venta.Detalles.Select(d => new
            {
                unidad_de_medida = "NIU",
                codigo = d.ProductoVarianteId.ToString("N")[..8],
                descripcion = "Producto",
                cantidad = d.Cantidad,
                valor_unitario = d.PrecioUnitario / 1.18m,
                precio_unitario = d.PrecioUnitario,
                subtotal = d.Subtotal
            })
        };
    }

    private async Task<int> ObtenerSiguienteCorrelativoAsync(string serie, TipoComprobante tipo, CancellationToken ct)
    {
        var ultimo = context.Comprobantes
            .Where(c => c.Serie == serie && c.Tipo == tipo)
            .Select(c => (int?)c.Correlativo)
            .Max() ?? 0;
        return ultimo + 1;
    }
}

file record NubefactResponse(bool Aceptada, string? XmlFirmado, string? Cdr, string? Hash, string? LinkPdf);
