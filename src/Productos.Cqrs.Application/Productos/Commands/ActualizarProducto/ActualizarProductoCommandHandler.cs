using Microsoft.Extensions.Logging;
using Productos.Cqrs.Application.Abstractions.Messaging;
using Productos.Cqrs.Application.Common;
using Productos.Cqrs.Domain.Productos;
using Productos.Cqrs.Domain.Common;

namespace Productos.Cqrs.Application.Productos.Commands.ActualizarProducto;

internal sealed class ActualizarProductoCommandHandler(
    IProductoRepository repository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    ILogger<ActualizarProductoCommandHandler> logger) : ICommandHandler<ActualizarProductoCommand, ProductoResponse>
{
    public async Task<ProductoResponse> Handle(ActualizarProductoCommand command, CancellationToken ct)
    {
        var producto = await repository.ObtenerPorIdAsync(command.Id, ct)
            ?? throw NotFoundException.Producto(command.Id);

        producto.Actualizar(
            command.Nombre,
            command.Descripcion,
            command.Marca,
            command.Modelo,
            command.Categoria,
            command.Precio,
            command.Stock,
            timeProvider.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Producto {ProductoId} actualizado completamente", producto.Id);

        return producto.ToResponse();
    }
}
