using Productos.Cqrs.Application.Abstractions.Messaging;
using Productos.Cqrs.Domain.Productos;

namespace Productos.Cqrs.Application.Productos.Commands.CrearProducto;

public sealed record CrearProductoCommand(
    string Nombre,
    string Descripcion,
    string Marca,
    string Modelo,
    CategoriaProducto Categoria,
    decimal Precio,
    int Stock) : ICommand<ProductoResponse>;
