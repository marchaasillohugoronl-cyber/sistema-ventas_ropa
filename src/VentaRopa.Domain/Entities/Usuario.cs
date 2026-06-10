using VentaRopa.Domain.Common;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Domain.Entities;

public class Usuario : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public RolUsuario Rol { get; private set; }
    public Guid? SucursalId { get; private set; }
    public Sucursal? Sucursal { get; private set; }
    public DateTime? UltimoAcceso { get; private set; }

    private Usuario() { }

    public static Usuario Crear(string nombre, string email, string passwordHash,
        RolUsuario rol, Guid? sucursalId = null)
    {
        return new Usuario
        {
            Nombre = nombre,
            Email = email.ToLowerInvariant(),
            PasswordHash = passwordHash,
            Rol = rol,
            SucursalId = sucursalId
        };
    }

    public void ActualizarPassword(string nuevoHash) { PasswordHash = nuevoHash; MarcarModificado(); }
    public void RegistrarAcceso() { UltimoAcceso = DateTime.UtcNow; MarcarModificado(); }

    // Permisos por rol (R64)
    public bool PuedeVerCostos => Rol is RolUsuario.Dueno or RolUsuario.Administrador;
    public bool PuedeAnularSinAutorizacion => Rol is RolUsuario.Dueno or RolUsuario.Administrador;
    public bool PuedeVerReportesRentabilidad => Rol is RolUsuario.Dueno or RolUsuario.Administrador;
    public bool PuedeCerrarCaja => Rol is not RolUsuario.Almacenero;
}
