using Productos.Cqrs.Application.Abstractions.Messaging;
using Productos.Cqrs.Domain.Productos;
using Productos.Cqrs.Domain.Common;

namespace Productos.Cqrs.Application.Productos.Commands.CrearProducto;

internal sealed class CrearProductoCommandHandler(
    IProductoRepository repository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ICommandHandler<CrearProductoCommand, ProductoResponse>
{
    public async Task<ProductoResponse> Handle(CrearProductoCommand command, CancellationToken ct)
    {
        var producto = Producto.Crear(
            Guid.CreateVersion7(),
            command.Nombre,
            command.Descripcion,
            command.Marca,
            command.Modelo,
            command.Categoria,
            command.Precio,
            command.Stock,
            timeProvider.GetUtcNow().UtcDateTime);

        repository.Agregar(producto);
        await unitOfWork.SaveChangesAsync(ct);

        return producto.ToResponse();
    }
}
