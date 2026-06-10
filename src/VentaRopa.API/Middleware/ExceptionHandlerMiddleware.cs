using System.Net;
using System.Text.Json;
using VentaRopa.Application.Common.Exceptions;

namespace VentaRopa.API.Middleware;

public class ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error no controlado: {Message}", ex.Message);
            await ManejarExcepcion(context, ex);
        }
    }

    private static async Task ManejarExcepcion(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (status, mensaje, errores) = ex switch
        {
            NotFoundException nfe => (HttpStatusCode.NotFound, nfe.Message, (IDictionary<string, string[]>?)null),
            ValidationException ve => (HttpStatusCode.BadRequest, "Errores de validación", ve.Errors),
            InvalidOperationException ioe => (HttpStatusCode.BadRequest, ioe.Message, null),
            UnauthorizedAccessException => (HttpStatusCode.Forbidden, "Acceso denegado", null),
            _ => (HttpStatusCode.InternalServerError, "Error interno del servidor", null)
        };

        context.Response.StatusCode = (int)status;

        var response = errores != null
            ? new { mensaje, errores }
            : (object)new { mensaje };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}
