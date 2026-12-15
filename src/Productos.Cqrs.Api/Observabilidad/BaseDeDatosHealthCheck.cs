using Microsoft.Extensions.Diagnostics.HealthChecks;
using Productos.Cqrs.Infrastructure.Health;

namespace Productos.Cqrs.Api.Observabilidad;

public sealed class BaseDeDatosHealthCheck(IVerificadorConexionDb verificador) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var disponible = await verificador.EstaDisponibleAsync(cancellationToken);
        return disponible
            ? HealthCheckResult.Healthy("PostgreSQL disponible")
            : HealthCheckResult.Unhealthy("PostgreSQL no responde");
    }
}
