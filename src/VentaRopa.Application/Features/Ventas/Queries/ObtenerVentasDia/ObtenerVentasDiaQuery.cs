using MediatR;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Application.Features.Ventas.Queries.ObtenerVentasDia;

public record ObtenerVentasDiaQuery(Guid SucursalId, DateTime? Fecha = null) : IRequest<VentasDiaResponse>;

public record VentasDiaResponse(
    decimal TotalVentas,
    int NumeroTransacciones,
    decimal TicketPromedio,
    decimal TotalEfectivo,
    decimal TotalYape,
    decimal TotalPlin,
    decimal TotalTarjeta,
    decimal TotalTransferencia,
    List<ResumenVentaDto> Ventas);

public record ResumenVentaDto(
    Guid Id,
    string NumeroVenta,
    DateTime FechaVenta,
    string? ClienteNombre,
    decimal Total,
    EstadoVenta Estado,
    string? NumeroComprobante);
