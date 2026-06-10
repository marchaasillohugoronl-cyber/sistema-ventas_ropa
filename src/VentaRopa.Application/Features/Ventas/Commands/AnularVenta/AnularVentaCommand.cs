using MediatR;

namespace VentaRopa.Application.Features.Ventas.Commands.AnularVenta;

public record AnularVentaCommand(Guid VentaId, string Motivo) : IRequest;
