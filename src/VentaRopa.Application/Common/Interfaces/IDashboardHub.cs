namespace VentaRopa.Application.Common.Interfaces;

public interface IDashboardHub
{
    Task NotificarNuevaVenta(Guid sucursalId, decimal monto, string numeroVenta);
    Task NotificarStockBajo(Guid sucursalId, string producto, string talla, string color, int stock);
    Task NotificarCierreCaja(Guid sucursalId, decimal totalVentas);
}
