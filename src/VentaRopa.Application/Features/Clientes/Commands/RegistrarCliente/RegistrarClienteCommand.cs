using MediatR;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Application.Features.Clientes.Commands.RegistrarCliente;

public record RegistrarClienteCommand : IRequest<Guid>
{
    public string Nombres { get; init; } = string.Empty;
    public string Apellidos { get; init; } = string.Empty;
    public TipoDocumento TipoDocumento { get; init; } = TipoDocumento.Dni;
    public string NumeroDocumento { get; init; } = string.Empty;
    public string? Telefono { get; init; }
    public string? Email { get; init; }
    public DateTime? FechaNacimiento { get; init; }
}
