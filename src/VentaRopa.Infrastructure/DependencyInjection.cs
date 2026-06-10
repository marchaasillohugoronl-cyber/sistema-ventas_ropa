using System.Text;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using VentaRopa.Application.Common.Interfaces;
using VentaRopa.Infrastructure.Persistence;
using VentaRopa.Infrastructure.Services;
using VentaRopa.Infrastructure.Settings;

namespace VentaRopa.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        var connStr = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection no configurado.");

        // PostgreSQL con Neon
        // Acepta formato URL (postgresql://user:pass@host/db?sslmode=require)
        // y formato clave-valor (Host=...;SSL Mode=Require;Trust Server Certificate=true)
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connStr, npgsql =>
            {
                npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                // Neon corta conexiones idle — reconectar automáticamente
                npgsql.EnableRetryOnFailure(maxRetryCount: 3);
            }));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        // Redis — opcional. Si no está configurado, se usa cache en memoria.
        var redisConn = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrWhiteSpace(redisConn))
            services.AddStackExchangeRedisCache(opts => opts.Configuration = redisConn);
        else
            services.AddDistributedMemoryCache();

        // Hangfire con almacenamiento en PostgreSQL (no depende de Redis)
        services.AddHangfire(cfg => cfg
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(c => c.UseNpgsqlClientFactory(connStr)));
        services.AddHangfireServer(opts => opts.WorkerCount = 2);

        // Settings
        services.Configure<NubefactSettings>(configuration.GetSection("Nubefact"));
        services.Configure<WhatsAppSettings>(configuration.GetSection("WhatsApp"));
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

        // Servicios externos
        services.AddHttpClient<IComprobanteService, NubefactService>();
        services.AddHttpClient<IWhatsAppService, WhatsAppService>();
        services.AddHttpClient<ISunatService, SunatConsultaService>();
        services.AddScoped<TokenService>();

        // JWT Auth (R64)
        var jwt = configuration.GetSection("Jwt").Get<JwtSettings>()!;
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opts =>
            {
                opts.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwt.SecretKey))
                };
                // SignalR necesita el token en query string
                opts.Events = new JwtBearerEvents
                {
                    OnMessageReceived = ctx =>
                    {
                        var token = ctx.Request.Query["access_token"];
                        var path = ctx.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(token) && path.StartsWithSegments("/hubs"))
                            ctx.Token = token;
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
