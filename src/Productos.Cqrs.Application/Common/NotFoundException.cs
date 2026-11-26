namespace Productos.Cqrs.Application.Common;

public class NotFoundException(string message) : Exception(message)
{
    public static NotFoundException Producto(Guid id) => new($"No existe el producto {id}.");
}
