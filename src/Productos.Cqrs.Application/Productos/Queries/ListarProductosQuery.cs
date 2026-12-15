using Productos.Cqrs.Application.Abstractions.Data;
using Productos.Cqrs.Application.Abstractions.Messaging;
using Productos.Cqrs.Application.Common;

namespace Productos.Cqrs.Application.Productos.Queries;

public sealed record ListarProductosQuery(
    string? Search,
    string? Categoria,
    string? Marca,
    int Pagina = 1,
    int TamanoPagina = 10) : IQuery<ResultadoPaginado<ProductoResponse>>;

internal sealed class ListarProductosQueryHandler(IProductosReadStore readStore)
    : IQueryHandler<ListarProductosQuery, ResultadoPaginado<ProductoResponse>>
{
    public Task<ResultadoPaginado<ProductoResponse>> Handle(ListarProductosQuery query, CancellationToken ct)
        => readStore.ListarAsync(query.Search, query.Categoria, query.Marca, query.Pagina, query.TamanoPagina, ct);
}
