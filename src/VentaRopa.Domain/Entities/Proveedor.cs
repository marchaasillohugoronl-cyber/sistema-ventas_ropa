using VentaRopa.Domain.Common;

namespace VentaRopa.Domain.Entities;

public class Proveedor : BaseEntity
{
    public string RazonSocial { get; private set; } = string.Empty;
    public string Ruc { get; private set; } = string.Empty;
    public string? Contacto { get; private set; }
    public string? Telefono { get; private set; }
    public string? Email { get; private set; }
    public string? Direccion { get; private set; }
    public int PlazoPagoDias { get; private set; }
    public int PlazoEntregaDias { get; private set; }
    public decimal? PedidoMinimo { get; private set; }

    private Proveedor() { }

    public static Proveedor Crear(string razonSocial, string ruc, string? contacto = null,
        string? telefono = null, string? email = null, int plazoPagoDias = 30,
        int plazoEntregaDias = 7)
    {
        return new Proveedor
        {
            RazonSocial = razonSocial,
            Ruc = ruc,
            Contacto = contacto,
            Telefono = telefono,
            Email = email,
            PlazoPagoDias = plazoPagoDias,
            PlazoEntregaDias = plazoEntregaDias
        };
    }

    public void Actualizar(string razonSocial, string? contacto, string? telefono, string? email,
        string? direccion, int plazoPagoDias, int plazoEntregaDias, decimal? pedidoMinimo)
    {
        RazonSocial = razonSocial;
        Contacto = contacto;
        Telefono = telefono;
        Email = email;
        Direccion = direccion;
        PlazoPagoDias = plazoPagoDias;
        PlazoEntregaDias = plazoEntregaDias;
        PedidoMinimo = pedidoMinimo;
        MarcarModificado();
    }
}
