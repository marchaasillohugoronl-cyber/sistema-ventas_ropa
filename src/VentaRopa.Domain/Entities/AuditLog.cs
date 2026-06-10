namespace VentaRopa.Domain.Entities;

// R65 — Registro inmutable de auditoría
public class AuditLog
{
    public long Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string NombreUsuario { get; private set; } = string.Empty;
    public string Accion { get; private set; } = string.Empty;
    public string Entidad { get; private set; } = string.Empty;
    public string? EntidadId { get; private set; }
    public string? Detalle { get; private set; }
    public string? Ip { get; private set; }
    public DateTime FechaHora { get; private set; } = DateTime.UtcNow;

    private AuditLog() { }

    public static AuditLog Crear(Guid usuarioId, string nombreUsuario, string accion,
        string entidad, string? entidadId = null, string? detalle = null, string? ip = null)
    {
        return new AuditLog
        {
            UsuarioId = usuarioId,
            NombreUsuario = nombreUsuario,
            Accion = accion,
            Entidad = entidad,
            EntidadId = entidadId,
            Detalle = detalle,
            Ip = ip
        };
    }
}
