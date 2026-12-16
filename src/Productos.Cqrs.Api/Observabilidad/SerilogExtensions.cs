using System.Reflection;
using Serilog;
using Serilog.Context;
using Serilog.Events;

namespace Productos.Cqrs.Api.Observabilidad;

public static class SerilogExtensions
{
    private const string CorrelationHeader = "X-Correlation-Id";

    public static void ConfigurarBootstrapLogger()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateBootstrapLogger();
    }

    public static ConfigureHostBuilder AgregarObservabilidadSerilog(this ConfigureHostBuilder host)
    {
        var version = Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "1.0.0";

        host.UseSerilog((context, services, loggerConfig) =>
        {
            loggerConfig
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithEnvironmentName()
                .Enrich.WithProcessId()
                .Enrich.WithThreadId()
                .Enrich.WithProperty("Servicio", "Productos.Cqrs.Api")
                .Enrich.WithProperty("Version", version)
                .Enrich.WithProperty("PodName", ObtenerVariableEntorno("POD_NAME"))
                .Enrich.WithProperty("PodNamespace", ObtenerVariableEntorno("POD_NAMESPACE"))
                .Enrich.WithProperty("PodIp", ObtenerVariableEntorno("POD_IP"))
                .Enrich.WithProperty("NodeName", ObtenerVariableEntorno("NODE_NAME"))
                .WriteTo.Async(a => a.Console(
                    outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] ({Servicio}) {Message:lj} {Properties:j}{NewLine}{Exception}"));

            var seqUrl = context.Configuration["Seq:Url"];
            if (!string.IsNullOrWhiteSpace(seqUrl))
            {
                var seqApiKey = context.Configuration["Seq:ApiKey"];
                loggerConfig.WriteTo.Async(a => a.Seq(
                    serverUrl: seqUrl,
                    apiKey: string.IsNullOrWhiteSpace(seqApiKey) ? null : seqApiKey));
            }
        });

        return host;
    }

    public static WebApplication UsarCorrelacionYLoggingHttp(this WebApplication app)
    {
        app.Use(async (httpContext, next) =>
        {
            var correlationId = httpContext.Request.Headers[CorrelationHeader].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(correlationId))
                correlationId = httpContext.TraceIdentifier;

            httpContext.Items[CorrelationHeader] = correlationId;
            httpContext.Response.Headers[CorrelationHeader] = correlationId;

            using (LogContext.PushProperty("CorrelationId", correlationId))
            {
                await next();
            }
        });

        app.UseSerilogRequestLogging(options =>
        {
            options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} respondio {StatusCode} en {Elapsed:0.0} ms";

            options.GetLevel = (httpContext, elapsed, ex) =>
            {
                if (ex is not null || httpContext.Response.StatusCode >= 500)
                    return LogEventLevel.Error;

                if (httpContext.Response.StatusCode >= 400)
                    return LogEventLevel.Warning;

                if (httpContext.Request.Path.StartsWithSegments("/health"))
                    return LogEventLevel.Debug;

                return LogEventLevel.Information;
            };

            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                diagnosticContext.Set("ClientIp", ObtenerIpCliente(httpContext));
                diagnosticContext.Set("TraceId", httpContext.TraceIdentifier);
                diagnosticContext.Set("UserAgent", httpContext.Request.Headers.UserAgent.ToString());
                diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
                diagnosticContext.Set("Endpoint", httpContext.GetEndpoint()?.DisplayName ?? "sin-endpoint");
            };
        });

        return app;
    }

    internal static string ObtenerCorrelationId(HttpContext context)
        => context.Items["X-Correlation-Id"] as string ?? context.TraceIdentifier;

    internal static string ObtenerIpCliente(HttpContext context)
    {
        var forwarded = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(forwarded))
            return forwarded.Split(',', StringSplitOptions.TrimEntries)[0];

        return context.Connection.RemoteIpAddress?.ToString() ?? "desconocida";
    }

    private static string ObtenerVariableEntorno(string nombre)
    {
        var valor = Environment.GetEnvironmentVariable(nombre);
        return string.IsNullOrWhiteSpace(valor) ? "local" : valor;
    }
}
