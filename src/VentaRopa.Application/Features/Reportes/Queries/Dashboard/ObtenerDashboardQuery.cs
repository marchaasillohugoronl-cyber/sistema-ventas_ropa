using MediatR;

namespace VentaRopa.Application.Features.Reportes.Queries.Dashboard;

public record ObtenerDashboardQuery(Guid SucursalId) : IRequest<DashboardDto>;

public record DashboardDto(
    decimal VentasHoy,
    int TransaccionesHoy,
    decimal TicketPromedio,
    decimal VentasSemana,
    decimal VentasMes,
    decimal CrecimientoMes,       // % vs mes anterior
    int ProductosBajoStock,
    int ClientesNuevosHoy,
    List<TopProductoDto> TopProductos,
    List<PorHoraDto> VentasPorHora);

public record TopProductoDto(string Nombre, string Talla, string Color, int Vendidos, decimal Total);
public record PorHoraDto(int Hora, decimal Total, int Transacciones);
