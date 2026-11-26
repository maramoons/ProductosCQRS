namespace Productos.Cqrs.Domain.Productos;

public enum CategoriaProducto
{
    Celular = 1,
    Notebook = 2,
    Tablet = 3,
    Monitor = 4,
    Accesorio = 5
}

public enum EstadoProducto
{
    Disponible = 1,
    SinStock = 2,
    Descontinuado = 3
}
