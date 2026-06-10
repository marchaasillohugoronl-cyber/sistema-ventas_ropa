using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Application.Features.Clientes.Commands.RegistrarCliente;
using VentaRopa.Application.Features.Clientes.Queries.BuscarCliente;

namespace VentaRopa.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ClientesController(IMediator mediator, ISunatService sunat) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Guid>> Registrar([FromBody] RegistrarClienteCommand command,
        CancellationToken ct)
    {
        var id = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(Buscar), new { termino = command.NumeroDocumento }, id);
    }

    [HttpGet("buscar")]
    public async Task<ActionResult<List<ClienteResumenDto>>> Buscar(
        [FromQuery] string termino, CancellationToken ct)
    {
        return await mediator.Send(new BuscarClienteQuery(termino), ct);
    }

    // R07 — autocomplete RUC/DNI desde SUNAT
    [HttpGet("consultar-documento")]
    public async Task<IActionResult> ConsultarDocumento(
        [FromQuery] string tipo, [FromQuery] string numero, CancellationToken ct)
    {
        if (tipo == "ruc")
        {
            var (razonSocial, direccion) = await sunat.ConsultarRucAsync(numero, ct);
            return Ok(new { razonSocial, direccion });
        }
        var (nombres, apellidos) = await sunat.ConsultarDniAsync(numero, ct);
        return Ok(new { nombres, apellidos });
    }
}
