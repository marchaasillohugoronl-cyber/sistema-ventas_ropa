using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VentaRopa.Application.Features.Ventas.Commands.AnularVenta;
using VentaRopa.Application.Features.Ventas.Commands.RegistrarVenta;
using VentaRopa.Application.Features.Ventas.Queries.ObtenerVentasDia;

namespace VentaRopa.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class VentasController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<RegistrarVentaResponse>> Registrar(
        [FromBody] RegistrarVentaCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(ObtenerDia), new { sucursalId = command.SucursalId }, result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Anular(Guid id, [FromBody] AnularRequest body, CancellationToken ct)
    {
        await mediator.Send(new AnularVentaCommand(id, body.Motivo), ct);
        return NoContent();
    }

    [HttpGet("dia")]
    public async Task<ActionResult<VentasDiaResponse>> ObtenerDia(
        [FromQuery] Guid sucursalId, [FromQuery] DateTime? fecha, CancellationToken ct)
    {
        return await mediator.Send(new ObtenerVentasDiaQuery(sucursalId, fecha), ct);
    }
}

public record AnularRequest(string Motivo);
