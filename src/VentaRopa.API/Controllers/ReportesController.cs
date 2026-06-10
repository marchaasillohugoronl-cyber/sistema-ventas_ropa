using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VentaRopa.Application.Features.CierreCaja.Commands.CerrarCaja;
using VentaRopa.Application.Features.Reportes.Queries.Dashboard;
using VentaRopa.Application.Features.Reportes.Queries.RankingProductos;

namespace VentaRopa.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReportesController(IMediator mediator) : ControllerBase
{
    // R40 — Dashboard tiempo real
    [HttpGet("dashboard/{sucursalId}")]
    public async Task<ActionResult<DashboardDto>> Dashboard(Guid sucursalId, CancellationToken ct)
        => await mediator.Send(new ObtenerDashboardQuery(sucursalId), ct);

    // R41 — Ranking productos
    [HttpGet("ranking-productos")]
    public async Task<ActionResult<List<RankingProductoDto>>> RankingProductos(
        [FromQuery] Guid sucursalId,
        [FromQuery] DateTime desde,
        [FromQuery] DateTime hasta,
        [FromQuery] int top = 20,
        CancellationToken ct = default)
        => await mediator.Send(new RankingProductosQuery(sucursalId, desde, hasta, top), ct);

    // R43 — Cierre de caja
    [HttpPost("cierre-caja/{id}")]
    public async Task<ActionResult<CerrarCajaResponse>> CerrarCaja(
        Guid id, [FromBody] CerrarCajaCommand command, CancellationToken ct)
        => await mediator.Send(command with { CierreCajaId = id }, ct);
}
