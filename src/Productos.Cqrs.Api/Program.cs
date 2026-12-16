using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Productos.Cqrs.Api.Endpoints;
using Productos.Cqrs.Api.ExceptionHandling;
using Productos.Cqrs.Api.Observabilidad;
using Productos.Cqrs.Application;
using Productos.Cqrs.Application.Productos;
using Productos.Cqrs.Infrastructure;
using Scalar.AspNetCore;
using Serilog;

SerilogExtensions.ConfigurarBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.AgregarObservabilidadSerilog();

    builder.Services.ConfigureHttpJsonOptions(o =>
    {
        o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        o.SerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Latin1Supplement);
    });

    builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = "Productos CQRS API";
        document.Info.Version = "v1";
        document.Info.Description = "API REST para gestion y catalogo de productos tecnologicos con Clean Architecture y CQRS.";
        return Task.CompletedTask;
    }));

    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException(
            "Falta la connection string 'DefaultConnection'. Configurala en appsettings.Development.json, User Secrets o ConnectionStrings__DefaultConnection.");

    var productSettings = builder.Configuration
        .GetSection(ProductSettings.SectionName)
        .Get<ProductSettings>() ?? new ProductSettings();

    builder.Services.AddApplication(productSettings);
    builder.Services.AddInfrastructure(connectionString);

    builder.Services.AddHealthChecks()
        .AddCheck<BaseDeDatosHealthCheck>("postgresql", tags: ["ready"]);

    var app = builder.Build();

    app.Services.InicializarBaseDeDatos();

    app.UsarCorrelacionYLoggingHttp();
    app.UseExceptionHandler();

    var openApiHabilitado = app.Configuration.GetValue("OpenApi:Habilitado", app.Environment.IsDevelopment());
    if (openApiHabilitado)
    {
        app.MapOpenApi();
        app.MapScalarApiReference(options => options.WithTitle("Productos CQRS API"));
    }

    app.MapHealthChecks("/health/live", new HealthCheckOptions
    {
        Predicate = _ => false
    });

    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready")
    });

    app.MapProductosEndpoints();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "La aplicacion termino de forma inesperada");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}

return 0;
