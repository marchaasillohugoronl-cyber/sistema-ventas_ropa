using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VentaRopa.Application.Common.Interfaces;

namespace VentaRopa.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ArchivosController(IApplicationDbContext context, IWebHostEnvironment env) : ControllerBase
{
    private static readonly string[] _extPermitidas = [".jpg", ".jpeg", ".png", ".webp"];

    // POST api/archivos/foto-producto/{varianteId}
    [HttpPost("foto-producto/{varianteId}")]
    [RequestSizeLimit(5 * 1024 * 1024)]  // 5 MB máximo
    public async Task<ActionResult<string>> SubirFotoProducto(
        Guid varianteId, IFormFile archivo, CancellationToken ct)
    {
        var ext = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (!_extPermitidas.Contains(ext))
            return BadRequest("Solo se permiten imágenes JPG, PNG o WEBP.");

        var variante = await context.ProductoVariantes.FindAsync([varianteId], ct);
        if (variante == null) return NotFound();

        // Guardar en wwwroot/fotos (desarrollo). En producción usar Azure Blob o Cloudinary.
        var carpeta = Path.Combine(env.WebRootPath ?? env.ContentRootPath, "fotos");
        Directory.CreateDirectory(carpeta);

        var nombreArchivo = $"{varianteId}{ext}";
        var rutaCompleta = Path.Combine(carpeta, nombreArchivo);

        await using var stream = System.IO.File.Create(rutaCompleta);
        await archivo.CopyToAsync(stream, ct);

        var url = $"{Request.Scheme}://{Request.Host}/fotos/{nombreArchivo}";
        variante.ActualizarFoto(url);
        await context.SaveChangesAsync(ct);

        return Ok(url);
    }

    // GET api/archivos/comprobante/{ventaId}/pdf  — busca por venta, no por comprobante
    [HttpGet("comprobante/{ventaId}/pdf")]
    public async Task<IActionResult> DescargarComprobante(Guid ventaId, CancellationToken ct)
    {
        var comprobante = await context.Comprobantes
            .Where(c => c.VentaId == ventaId)
            .OrderByDescending(c => c.FechaEmision)
            .Select(c => new { c.Serie, c.Correlativo, c.XmlContent, c.LinkSunat })
            .FirstOrDefaultAsync(ct);

        if (comprobante == null) return NotFound();

        var numeroCompleto = $"{comprobante.Serie}-{comprobante.Correlativo:D8}";

        // Si el PSE devolvió un link, redirigir allá
        if (!string.IsNullOrEmpty(comprobante.LinkSunat))
            return Redirect(comprobante.LinkSunat);

        // Si no hay PDF externo, devolver el XML como descarga de emergencia
        if (!string.IsNullOrEmpty(comprobante.XmlContent))
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(comprobante.XmlContent);
            return File(bytes, "application/xml", $"{numeroCompleto}.xml");
        }

        return NotFound("Comprobante pendiente de sincronización con SUNAT.");
    }
}
