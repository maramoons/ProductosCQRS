using Productos.Cqrs.Infrastructure.Persistence;

namespace Productos.Cqrs.Infrastructure.Health;

public interface IVerificadorConexionDb
{
    Task<bool> EstaDisponibleAsync(CancellationToken ct = default);
}

internal sealed class VerificadorConexionDb(ProductosDbContext dbContext) : IVerificadorConexionDb
{
    public async Task<bool> EstaDisponibleAsync(CancellationToken ct = default)
    {
        try
        {
            return await dbContext.Database.CanConnectAsync(ct);
        }
        catch
        {
            return false;
        }
    }
}
