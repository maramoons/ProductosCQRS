using Productos.Cqrs.Application.Productos;

namespace Productos.Cqrs.Application.Abstractions.Data;

public interface IProductosReadStore
{
    Task<ProductoResponse?> ObtenerAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ProductoResponse>> ListarAsync(string? search, string? categoria, string? marca, CancellationToken ct = default);
}
