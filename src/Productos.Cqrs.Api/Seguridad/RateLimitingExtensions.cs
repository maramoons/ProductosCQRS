using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Productos.Cqrs.Api.Observabilidad;

namespace Productos.Cqrs.Api.Seguridad;

public static class PoliticasLimite
{
    public const string Consultas = "consultas";
    public const string Mutaciones = "mutaciones";
}

public sealed class LimitesTasaOptions
{
    public const string Seccion = "LimitesTasa";

    public int VentanaSegundos { get; set; } = 60;
    public int ConsultasPorVentana { get; set; } = 60;
    public int MutacionesPorVentana { get; set; } = 20;
}

public static class RateLimitingExtensions
{
    public static IServiceCollection AgregarRateLimitingPorIp(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var opciones = configuration.GetSection(LimitesTasaOptions.Seccion).Get<LimitesTasaOptions>()
            ?? new LimitesTasaOptions();

        var ventana = TimeSpan.FromSeconds(Math.Max(1, opciones.VentanaSegundos));

        services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            limiter.AddPolicy(PoliticasLimite.Consultas, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: SerilogExtensions.ObtenerIpCliente(httpContext),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = Math.Max(1, opciones.ConsultasPorVentana),
                        Window = ventana,
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));

            limiter.AddPolicy(PoliticasLimite.Mutaciones, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: SerilogExtensions.ObtenerIpCliente(httpContext),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = Math.Max(1, opciones.MutacionesPorVentana),
                        Window = ventana,
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));

            limiter.OnRejected = async (context, ct) =>
            {
                var ip = SerilogExtensions.ObtenerIpCliente(context.HttpContext);
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("Productos.Cqrs.Api.RateLimiting");

                logger.LogWarning("Limite de solicitudes excedido para IP {ClientIp} en {Ruta}",
                    ip, context.HttpContext.Request.Path.Value);

                var problemDetailsService = context.HttpContext.RequestServices
                    .GetRequiredService<IProblemDetailsService>();

                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status429TooManyRequests,
                    Title = "Demasiadas solicitudes",
                    Detail = "Se supero el limite de peticiones permitido por ventana de tiempo. Intenta nuevamente en unos segundos."
                };

                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                {
                    HttpContext = context.HttpContext,
                    ProblemDetails = problem
                });
            };
        });

        return services;
    }
}
