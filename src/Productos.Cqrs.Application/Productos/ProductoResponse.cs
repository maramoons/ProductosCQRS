using Productos.Cqrs.Domain.Productos;

namespace Productos.Cqrs.Application.Productos;

public record ProductoResponse(
    Guid Id,
    string Nombre,
    string Descripcion,
    string Marca,
    string Modelo,
    CategoriaProducto Categoria,
    decimal Precio,
    int Stock,
    EstadoProducto Estado,
    DateTime FechaCreacion,
    DateTime? FechaActualizacion);

internal static class ProductoMappings
{
    public static ProductoResponse ToResponse(this Producto p) => new(
        p.Id, p.Nombre, p.Descripcion, p.Marca, p.Modelo, p.Categoria,
        p.Precio, p.Stock, p.Estado, p.FechaCreacion, p.FechaActualizacion);
}
