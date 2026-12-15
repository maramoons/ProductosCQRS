using Productos.Cqrs.Api.Seguridad;
using Productos.Cqrs.Application.Abstractions.Messaging;
using Productos.Cqrs.Application.Productos.Commands.ActualizarProducto;
using Productos.Cqrs.Application.Productos.Commands.CrearProducto;
using Productos.Cqrs.Application.Productos.Commands.EliminarProducto;
using Productos.Cqrs.Application.Productos.Commands.PatchProducto;
using Productos.Cqrs.Application.Productos.Queries;
using Productos.Cqrs.Domain.Productos;

namespace Productos.Cqrs.Api.Endpoints;

public static class ProductosEndpoints
{
    public static IEndpointRouteBuilder MapProductosEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/v1/api/productos")
            .WithTags("Productos")
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        // ---------- Queries (GET) ----------
        group.MapGet("/", async (
                string? search,
                string? categoria,
                string? marca,
                int? pagina,
                int? tamanoPagina,
                ISender sender,
                CancellationToken ct)
                => TypedResults.Ok(await sender.Send(
                    new ListarProductosQuery(search, categoria, marca, pagina ?? 1, tamanoPagina ?? 10), ct)))
            .WithName("ListarProductos")
            .WithSummary("Listar productos")
            .WithDescription("Obtiene una lista paginada de productos con filtros opcionales por texto, categoria y marca.")
            .RequireRateLimiting(PoliticasLimite.Consultas)
            .ProducesValidationProblem();

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(new ObtenerProductoQuery(id), ct)))
            .WithName("ObtenerProducto")
            .WithSummary("Obtener producto por ID")
            .RequireRateLimiting(PoliticasLimite.Consultas)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        // ---------- Commands (POST, PUT, PATCH, DELETE) ----------
        group.MapPost("/", async (CrearProductoCommand command, ISender sender, CancellationToken ct) =>
            {
                var producto = await sender.Send(command, ct);
                return TypedResults.CreatedAtRoute(producto, "ObtenerProducto", new { id = producto.Id });
            })
            .WithName("CrearProducto")
            .WithSummary("Crear un nuevo producto")
            .RequireRateLimiting(PoliticasLimite.Mutaciones)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        group.MapPut("/{id:guid}", async (Guid id, ActualizarProductoRequest body, ISender sender, CancellationToken ct) =>
            {
                var command = new ActualizarProductoCommand(
                    id, body.Nombre, body.Descripcion, body.Marca, body.Modelo,
                    body.Categoria, body.Precio, body.Stock);
                var producto = await sender.Send(command, ct);
                return TypedResults.Ok(producto);
            })
            .WithName("ActualizarProducto")
            .WithSummary("Reemplazar un producto completo")
            .RequireRateLimiting(PoliticasLimite.Mutaciones)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        group.MapPatch("/{id:guid}", async (Guid id, PatchProductoRequest body, ISender sender, CancellationToken ct) =>
            {
                var command = new PatchProductoCommand(
                    id, body.Nombre, body.Descripcion, body.Marca, body.Modelo,
                    body.Categoria, body.Precio, body.Stock);
                var producto = await sender.Send(command, ct);
                return TypedResults.Ok(producto);
            })
            .WithName("PatchProducto")
            .WithSummary("Actualizar parcialmente un producto")
            .RequireRateLimiting(PoliticasLimite.Mutaciones)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
            {
                await sender.Send(new EliminarProductoCommand(id), ct);
                return TypedResults.NoContent();
            })
            .WithName("EliminarProducto")
            .WithSummary("Eliminar un producto")
            .RequireRateLimiting(PoliticasLimite.Mutaciones)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    public sealed record ActualizarProductoRequest(
        string Nombre,
        string Descripcion,
        string Marca,
        string Modelo,
        CategoriaProducto Categoria,
        decimal Precio,
        int Stock);

    public sealed record PatchProductoRequest(
        string? Nombre = null,
        string? Descripcion = null,
        string? Marca = null,
        string? Modelo = null,
        CategoriaProducto? Categoria = null,
        decimal? Precio = null,
        int? Stock = null);
}
