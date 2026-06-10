using MediatR;
using Microsoft.EntityFrameworkCore;
using VentaRopa.Application.Common.Interfaces;

namespace VentaRopa.Application.Features.Clientes.Queries.BuscarCliente;

public class BuscarClienteHandler(IApplicationDbContext context)
    : IRequestHandler<BuscarClienteQuery, List<ClienteResumenDto>>
{
    public async Task<List<ClienteResumenDto>> Handle(BuscarClienteQuery request, CancellationToken ct)
    {
        var termino = request.Termino.ToLower();

        return await context.Clientes
            .Where(c => c.Activo && (
                c.Nombres.ToLower().Contains(termino) ||
                c.Apellidos.ToLower().Contains(termino) ||
                c.NumeroDocumento.Contains(termino) ||
                (c.Telefono != null && c.Telefono.Contains(termino)) ||
                (c.CodigoQr != null && c.CodigoQr == request.Termino)))
            .OrderBy(c => c.Apellidos)
            .Take(20)
            .Select(c => new ClienteResumenDto(
                c.Id,
                c.Nombres + " " + c.Apellidos,  // inline: NombreCompleto no es traducible a SQL
                c.NumeroDocumento,
                c.Telefono,
                c.PuntosAcumulados,
                c.TotalGastado,
                c.TotalCompras,
                c.UltimaCompra,
                c.CodigoQr ?? string.Empty))
            .ToListAsync(ct);
    }
}
