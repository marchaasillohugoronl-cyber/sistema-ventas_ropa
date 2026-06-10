namespace VentaRopa.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid UsuarioId { get; }
    string Nombre { get; }
    string Email { get; }
    string Rol { get; }
    Guid? SucursalId { get; }
    string? IpAddress { get; }
}
