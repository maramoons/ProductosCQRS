namespace Productos.Cqrs.Application.Common;

public sealed record ResultadoPaginado<T>(
    IReadOnlyList<T> Elementos,
    int PaginaActual,
    int TamanoPagina,
    int TotalElementos)
{
    public int TotalPaginas => TamanoPagina > 0
        ? (int)Math.Ceiling(TotalElementos / (double)TamanoPagina)
        : 0;

    public bool TieneAnterior => PaginaActual > 1;
    public bool TieneSiguiente => PaginaActual < TotalPaginas;
}
