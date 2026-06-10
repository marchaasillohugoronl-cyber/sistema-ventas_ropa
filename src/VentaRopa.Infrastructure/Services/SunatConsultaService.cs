using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using VentaRopa.Application.Common.Interfaces;

namespace VentaRopa.Infrastructure.Services;

public class SunatConsultaService(HttpClient http, ILogger<SunatConsultaService> logger) : ISunatService
{
    // APIs peruanas públicas para consulta de RUC/DNI
    private const string BaseRuc = "https://api.apis.net.pe/v2/sunat/ruc?numero=";
    private const string BaseDni = "https://api.apis.net.pe/v2/reniec/dni?numero=";

    public async Task<(string RazonSocial, string Direccion)> ConsultarRucAsync(string ruc, CancellationToken ct)
    {
        try
        {
            var result = await http.GetFromJsonAsync<RucResponse>(BaseRuc + ruc, ct);
            return (result?.RazonSocial ?? string.Empty, result?.Direccion ?? string.Empty);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "No se pudo consultar RUC {Ruc}", ruc);
            return (string.Empty, string.Empty);
        }
    }

    public async Task<(string Nombres, string Apellidos)> ConsultarDniAsync(string dni, CancellationToken ct)
    {
        try
        {
            var result = await http.GetFromJsonAsync<DniResponse>(BaseDni + dni, ct);
            return (result?.Nombres ?? string.Empty,
                $"{result?.ApellidoPaterno} {result?.ApellidoMaterno}".Trim());
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "No se pudo consultar DNI {Dni}", dni);
            return (string.Empty, string.Empty);
        }
    }

    private record RucResponse(string RazonSocial, string Direccion);
    private record DniResponse(string Nombres, string ApellidoPaterno, string ApellidoMaterno);
}
