using MediatR;
using Microsoft.EntityFrameworkCore;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Domain.Entities;

namespace VentaRopa.Application.Features.Clientes.Commands.RegistrarCliente;

public class RegistrarClienteHandler(IApplicationDbContext context)
    : IRequestHandler<RegistrarClienteCommand, Guid>
{
    public async Task<Guid> Handle(RegistrarClienteCommand request, CancellationToken ct)
    {
        var existe = await context.Clientes.AnyAsync(
            c => c.NumeroDocumento == request.NumeroDocumento && c.Activo, ct);

        if (existe)
            throw new InvalidOperationException(
                $"Ya existe un cliente con documento {request.NumeroDocumento}");

        var cliente = Cliente.Crear(
            request.Nombres, request.Apellidos, request.TipoDocumento,
            request.NumeroDocumento, request.Telefono, request.Email, request.FechaNacimiento);

        context.Clientes.Add(cliente);
        await context.SaveChangesAsync(ct);
        return cliente.Id;
    }
}
