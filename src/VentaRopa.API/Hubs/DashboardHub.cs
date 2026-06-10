using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace VentaRopa.API.Hubs;

[Authorize]
public class DashboardHub : Hub
{
    // El cliente se une al grupo de su sucursal para recibir solo sus notificaciones
    public async Task UnirseASucursal(string sucursalId)
        => await Groups.AddToGroupAsync(Context.ConnectionId, $"sucursal-{sucursalId}");

    public async Task SalirDeSucursal(string sucursalId)
        => await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"sucursal-{sucursalId}");
}
