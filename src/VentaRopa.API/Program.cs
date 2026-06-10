using FluentValidation;
using Hangfire;
using MediatR;
using Serilog;
using VentaRopa.API.Hubs;
using VentaRopa.API.Middleware;
using VentaRopa.Application.Common.Behaviors;
using VentaRopa.Infrastructure;
using VentaRopa.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .WriteTo.Console()
       .WriteTo.File("logs/ventaropa-.txt", rollingInterval: RollingInterval.Day));

// MediatR + pipeline de validación
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(
        typeof(VentaRopa.Application.Features.Ventas.Commands.RegistrarVenta.RegistrarVentaHandler).Assembly);
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
});

builder.Services.AddValidatorsFromAssembly(
    typeof(VentaRopa.Application.Features.Ventas.Commands.RegistrarVenta.RegistrarVentaValidator).Assembly);

// Infraestructura completa
builder.Services.AddInfrastructure(builder.Configuration);

// SignalR para dashboard en tiempo real (R40)
builder.Services.AddSignalR();

// Controllers + Swagger con JWT
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "VentaRopa API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new()
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Ingresa el token JWT"
    });
    c.AddSecurityRequirement(new()
    {
        {
            new() { Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

// CORS — permite el frontend React en desarrollo y producción
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:5173"];
builder.Services.AddCors(opts => opts.AddPolicy("Frontend", p =>
    p.WithOrigins(allowedOrigins)
     .AllowAnyMethod()
     .AllowAnyHeader()
     .AllowCredentials()));

var app = builder.Build();

// Migración automática al iniciar (Neon ya tiene la BD lista)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "VentaRopa API v1"));
}

// Health check para Render (healthCheckPath: /health en render.yaml)
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

app.UseMiddleware<ExceptionHandlerMiddleware>();
app.UseSerilogRequestLogging();
app.UseStaticFiles();  // sirve wwwroot/fotos para las imágenes de productos

// Sin UseHttpsRedirection — Render termina TLS en el edge, aquí llega HTTP plano
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

// Hangfire dashboard — solo visible en desarrollo
if (app.Environment.IsDevelopment())
    app.UseHangfireDashboard("/hangfire");

app.MapControllers();
app.MapHub<DashboardHub>("/hubs/dashboard");

// Render inyecta PORT en runtime; ASPNETCORE_URLS ya lo lee automáticamente
app.Run();
