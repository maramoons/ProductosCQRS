using Microsoft.EntityFrameworkCore;
using Productos.Cqrs.Application.Abstractions.Data;
using Productos.Cqrs.Application.Common;
using Productos.Cqrs.Application.Productos;
using Productos.Cqrs.Domain.Productos;
using Productos.Cqrs.Infrastructure.Persistence;

namespace Productos.Cqrs.Infrastructure.ReadModels;

internal sealed class ProductosReadStore(ProductosDbContext db) : IProductosReadStore
{
    public Task<ProductoResponse?> ObtenerAsync(Guid id, CancellationToken ct = default)
        => db.Productos.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProductoResponse(
                p.Id, p.Nombre, p.Descripcion, p.Marca, p.Modelo, p.Categoria,
                p.Precio, p.Stock, p.Estado, p.FechaCreacion, p.FechaActualizacion))
            .FirstOrDefaultAsync(ct);

    public async Task<ResultadoPaginado<ProductoResponse>> ListarAsync(
        string? search,
        string? categoria,
        string? marca,
        int pagina,
        int tamanoPagina,
        CancellationToken ct = default)
    {
        var query = db.Productos.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = $"%{search.Trim()}%";
            query = query.Where(p =>
                EF.Functions.ILike(p.Nombre, term) ||
                EF.Functions.ILike(p.Marca, term) ||
                EF.Functions.ILike(p.Modelo, term));
        }

        if (!string.IsNullOrWhiteSpace(categoria)
            && Enum.TryParse<CategoriaProducto>(categoria, ignoreCase: true, out var cat))
            query = query.Where(p => p.Categoria == cat);

        if (!string.IsNullOrWhiteSpace(marca))
            query = query.Where(p => p.Marca == marca.ToUpperInvariant());

        var totalElementos = await query.CountAsync(ct);

        var elementos = await query
            .OrderBy(p => p.Nombre)
            .ThenBy(p => p.Id)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .Select(p => new ProductoResponse(
                p.Id, p.Nombre, p.Descripcion, p.Marca, p.Modelo, p.Categoria,
                p.Precio, p.Stock, p.Estado, p.FechaCreacion, p.FechaActualizacion))
            .ToListAsync(ct);

        return new ResultadoPaginado<ProductoResponse>(elementos, pagina, tamanoPagina, totalElementos);
    }
}
