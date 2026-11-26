using Productos.Cqrs.Application.Abstractions.Messaging;
using Productos.Cqrs.Domain.Productos;

namespace Productos.Cqrs.Application.Productos.Commands.PatchProducto;

public sealed record PatchProductoCommand(
    Guid Id,
    string? Nombre,
    string? Descripcion,
    string? Marca,
    string? Modelo,
    CategoriaProducto? Categoria,
    decimal? Precio,
    int? Stock) : ICommand<ProductoResponse>;
