using Productos.Cqrs.Application.Common;
using Productos.Cqrs.Application.Productos;

namespace Productos.Cqrs.Application.Abstractions.Data;

public interface IProductosReadStore
{
    Task<ProductoResponse?> ObtenerAsync(Guid id, CancellationToken ct = default);
    Task<ResultadoPaginado<ProductoResponse>> ListarAsync(
        string? search,
        string? categoria,
        string? marca,
        int pagina,
        int tamanoPagina,
        CancellationToken ct = default);
}
