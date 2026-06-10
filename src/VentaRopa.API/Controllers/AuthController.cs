using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Infrastructure.Services;

namespace VentaRopa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IApplicationDbContext context, TokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var usuario = await context.Usuarios
            .Include(u => u.Sucursal)
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant() && u.Activo, ct);

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash))
            return Unauthorized(new { mensaje = "Credenciales inválidas" });

        usuario.RegistrarAcceso();
        await context.SaveChangesAsync(ct);

        var token = tokenService.GenerarToken(usuario);
        return Ok(new
        {
            token,
            usuario = new
            {
                id = usuario.Id,
                nombre = usuario.Nombre,
                email = usuario.Email,
                rol = usuario.Rol.ToString(),
                sucursalId = usuario.SucursalId,
                sucursalNombre = usuario.Sucursal?.Nombre
            }
        });
    }
}

public record LoginRequest(string Email, string Password);
