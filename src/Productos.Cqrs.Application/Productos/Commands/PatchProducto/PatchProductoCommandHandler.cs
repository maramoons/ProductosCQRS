using Microsoft.Extensions.Logging;
using Productos.Cqrs.Application.Abstractions.Messaging;
using Productos.Cqrs.Application.Common;
using Productos.Cqrs.Domain.Common;
using Productos.Cqrs.Domain.Productos;

namespace Productos.Cqrs.Application.Productos.Commands.PatchProducto;

internal sealed class PatchProductoCommandHandler(
    IProductoRepository repository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    ILogger<PatchProductoCommandHandler> logger) : ICommandHandler<PatchProductoCommand, ProductoResponse>
{
    public async Task<ProductoResponse> Handle(PatchProductoCommand command, CancellationToken ct)
    {
        var producto = await repository.ObtenerPorIdAsync(command.Id, ct)
            ?? throw NotFoundException.Producto(command.Id);

        producto.ActualizarParcial(
            command.Nombre,
            command.Descripcion,
            command.Marca,
            command.Modelo,
            command.Categoria,
            command.Precio,
            command.Stock,
            timeProvider.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Producto {ProductoId} actualizado parcialmente", producto.Id);

        return producto.ToResponse();
    }
}
