using Microsoft.EntityFrameworkCore;
using Productos.Cqrs.Domain.Productos;

namespace Productos.Cqrs.Infrastructure.Persistence;

internal sealed class ProductoRepository(ProductosDbContext db) : IProductoRepository
{
    public Task<Producto?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default)
        => db.Productos.FirstOrDefaultAsync(p => p.Id == id, ct);

    public void Agregar(Producto producto) => db.Productos.Add(producto);

    public void Eliminar(Producto producto) => db.Productos.Remove(producto);
}
