using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Productos.Cqrs.Application.Abstractions.Data;
using Productos.Cqrs.Domain.Common;
using Productos.Cqrs.Domain.Productos;
using Productos.Cqrs.Infrastructure.Health;
using Productos.Cqrs.Infrastructure.Persistence;
using Productos.Cqrs.Infrastructure.ReadModels;

namespace Productos.Cqrs.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        // Conexion con PostgreSQL con reintentos ante fallos transitorios
        services.AddDbContext<ProductosDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorCodesToAdd: null)));

        // Escritura
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ProductosDbContext>());
        services.AddScoped<IProductoRepository, ProductoRepository>();

        // Lectura
        services.AddScoped<IProductosReadStore, ProductosReadStore>();
        services.AddScoped<IVerificadorConexionDb, VerificadorConexionDb>();

        services.AddSingleton(TimeProvider.System);

        return services;
    }

    public static void InicializarBaseDeDatos(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductosDbContext>();
        db.Database.EnsureCreated();
        DatosIniciales.Cargar(db);
    }
}
