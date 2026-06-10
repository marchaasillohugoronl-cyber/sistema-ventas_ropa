using VentaRopa.Domain.Common;

namespace VentaRopa.Domain.Entities;

public class Sucursal : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public string Direccion { get; private set; } = string.Empty;
    public string? Telefono { get; private set; }
    public string? Email { get; private set; }
    public string Ruc { get; private set; } = string.Empty;
    public string RazonSocial { get; private set; } = string.Empty;
    public string? LogoUrl { get; private set; }

    private Sucursal() { }

    public static Sucursal Crear(string nombre, string ruc, string razonSocial,
        string direccion, string? telefono = null, string? email = null)
    {
        return new Sucursal
        {
            Nombre = nombre,
            Ruc = ruc,
            RazonSocial = razonSocial,
            Direccion = direccion,
            Telefono = telefono,
            Email = email
        };
    }

    public void ActualizarLogo(string url) { LogoUrl = url; MarcarModificado(); }
}
