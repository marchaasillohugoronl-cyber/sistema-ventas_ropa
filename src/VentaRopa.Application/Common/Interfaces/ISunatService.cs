namespace VentaRopa.Application.Common.Interfaces;

public interface ISunatService
{
    Task<(string RazonSocial, string Direccion)> ConsultarRucAsync(string ruc, CancellationToken ct = default);
    Task<(string Nombres, string Apellidos)> ConsultarDniAsync(string dni, CancellationToken ct = default);
}
