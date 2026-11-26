namespace Productos.Cqrs.Domain.Productos;

public interface IProductoRepository
{
    Task<Producto?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    void Agregar(Producto producto);
    void Eliminar(Producto producto);
}
