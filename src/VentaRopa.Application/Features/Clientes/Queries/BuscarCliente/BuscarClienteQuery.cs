using MediatR;

namespace VentaRopa.Application.Features.Clientes.Queries.BuscarCliente;

public record BuscarClienteQuery(string Termino) : IRequest<List<ClienteResumenDto>>;

public record ClienteResumenDto(
    Guid Id,
    string NombreCompleto,
    string NumeroDocumento,
    string? Telefono,
    int PuntosAcumulados,
    decimal TotalGastado,
    int TotalCompras,
    DateTime? UltimaCompra,
    string CodigoQr);
