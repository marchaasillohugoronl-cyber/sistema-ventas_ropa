using VentaRopa.Domain.Common;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Domain.Entities;

public class Cliente : BaseEntity
{
    public string Nombres { get; private set; } = string.Empty;
    public string Apellidos { get; private set; } = string.Empty;
    public TipoDocumento TipoDocumento { get; private set; }
    public string NumeroDocumento { get; private set; } = string.Empty;
    public string? Telefono { get; private set; }
    public string? Email { get; private set; }
    public string? TallasHabituales { get; private set; }  // JSON: {"calzado":"42","polo":"L"}
    public DateTime? FechaNacimiento { get; private set; }
    public int PuntosAcumulados { get; private set; }
    public decimal TotalGastado { get; private set; }
    public int TotalCompras { get; private set; }
    public DateTime? UltimaCompra { get; private set; }
    public string? CodigoQr { get; private set; }  // R39

    private Cliente() { }

    public static Cliente Crear(string nombres, string apellidos, TipoDocumento tipoDoc,
        string numeroDoc, string? telefono = null, string? email = null,
        DateTime? fechaNacimiento = null)
    {
        var cliente = new Cliente
        {
            Nombres = nombres,
            Apellidos = apellidos,
            TipoDocumento = tipoDoc,
            NumeroDocumento = numeroDoc,
            Telefono = telefono,
            Email = email,
            FechaNacimiento = fechaNacimiento
        };
        cliente.CodigoQr = $"CLI-{cliente.Id:N}";
        return cliente;
    }

    public string NombreCompleto => $"{Nombres} {Apellidos}";

    // R33 — S/10 = 1 punto
    public void RegistrarCompra(decimal monto)
    {
        PuntosAcumulados += (int)(monto / 10);
        TotalGastado += monto;
        TotalCompras++;
        UltimaCompra = DateTime.UtcNow;
        MarcarModificado();
    }

    public bool CanjearPuntos(int puntos)
    {
        if (PuntosAcumulados < puntos) return false;
        PuntosAcumulados -= puntos;
        MarcarModificado();
        return true;
    }

    public void ActualizarTallas(string tallasJson) { TallasHabituales = tallasJson; MarcarModificado(); }

    public bool EsCumpleanos =>
        FechaNacimiento.HasValue &&
        FechaNacimiento.Value.Month == DateTime.Today.Month &&
        FechaNacimiento.Value.Day == DateTime.Today.Day;

    // R36 — segmentación
    public bool EsFrecuente => TotalCompras >= 3;
    public bool EsInactivo => UltimaCompra.HasValue &&
        (DateTime.UtcNow - UltimaCompra.Value).TotalDays > 60;
    public bool EsTicketAlto => TotalGastado / Math.Max(TotalCompras, 1) >= 200;
}
