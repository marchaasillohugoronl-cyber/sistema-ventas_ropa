using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using VentaRopa.Application.Common.Interfaces;

namespace VentaRopa.Infrastructure.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private readonly ClaimsPrincipal? _user = httpContextAccessor.HttpContext?.User;

    public Guid UsuarioId => Guid.TryParse(_user?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
        ? id : Guid.Empty;

    public string Nombre => _user?.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
    public string Email => _user?.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
    public string Rol => _user?.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    public Guid? SucursalId => Guid.TryParse(_user?.FindFirstValue("sucursalId"), out var id)
        ? id : null;

    public string? IpAddress => httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
}
