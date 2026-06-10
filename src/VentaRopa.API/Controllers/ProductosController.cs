using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VentaRopa.Application.Features.Inventario.Commands.AgregarStock;
using VentaRopa.Application.Features.Inventario.Commands.CrearProducto;
using VentaRopa.Application.Features.Inventario.Queries.BuscarProducto;

namespace VentaRopa.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductosController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Guid>> Crear([FromBody] CrearProductoCommand command, CancellationToken ct)
    {
        var id = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(Buscar), new { nombre = command.Nombre }, id);
    }

    [HttpGet("buscar")]
    public async Task<ActionResult<List<ProductoVarianteDto>>> Buscar(
        [FromQuery] string? codigoBarras,
        [FromQuery] string? talla,
        [FromQuery] string? color,
        [FromQuery] string? nombre,
        [FromQuery] Guid? categoriaId,
        [FromQuery] bool soloConStock = true,
        CancellationToken ct = default)
    {
        var query = new BuscarProductoQuery
        {
            CodigoBarras = codigoBarras,
            Talla = talla,
            Color = color,
            Nombre = nombre,
            CategoriaId = categoriaId,
            SoloConStock = soloConStock
        };
        return await mediator.Send(query, ct);
    }

    [HttpPost("{varianteId}/stock")]
    public async Task<IActionResult> AgregarStock(
        Guid varianteId, [FromBody] AgregarStockRequest body, CancellationToken ct)
    {
        await mediator.Send(new AgregarStockCommand(varianteId, body.Cantidad, body.CostoUnitario), ct);
        return NoContent();
    }
}

public record AgregarStockRequest(int Cantidad, decimal CostoUnitario);
