using MediatR;

namespace VentaRopa.Application.Features.CierreCaja.Commands.CerrarCaja;

public record CerrarCajaCommand(
    Guid CierreCajaId,
    decimal EfectivoContado,
    string? Observaciones) : IRequest<CerrarCajaResponse>;

public record CerrarCajaResponse(
    decimal TotalVentas,
    decimal EfectivoEsperado,
    decimal EfectivoContado,
    decimal Diferencia,
    bool Cuadrado,
    bool RequiereAutorizacion);
