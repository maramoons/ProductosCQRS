using Microsoft.Extensions.Logging;
using Productos.Cqrs.Application.Abstractions.Messaging;
using Productos.Cqrs.Application.Common;
using Productos.Cqrs.Domain.Productos;
using Productos.Cqrs.Domain.Common;

namespace Productos.Cqrs.Application.Productos.Commands.EliminarProducto;

internal sealed class EliminarProductoCommandHandler(
    IProductoRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<EliminarProductoCommandHandler> logger) : ICommandHandler<EliminarProductoCommand, bool>
{
    public async Task<bool> Handle(EliminarProductoCommand command, CancellationToken ct)
    {
        var producto = await repository.ObtenerPorIdAsync(command.Id, ct)
            ?? throw NotFoundException.Producto(command.Id);

        repository.Eliminar(producto);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Producto {ProductoId} eliminado", producto.Id);

        return true;
    }
}
