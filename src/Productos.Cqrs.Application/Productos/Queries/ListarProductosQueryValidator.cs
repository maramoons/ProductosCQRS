using FluentValidation;
using Productos.Cqrs.Domain.Productos;

namespace Productos.Cqrs.Application.Productos.Queries;

public sealed class ListarProductosQueryValidator : AbstractValidator<ListarProductosQuery>
{
    public ListarProductosQueryValidator()
    {
        RuleFor(x => x.Pagina)
            .GreaterThanOrEqualTo(1)
            .WithMessage("El número de página debe ser mayor o igual a 1.");

        RuleFor(x => x.TamanoPagina)
            .InclusiveBetween(1, 50)
            .WithMessage("El tamaño de página debe estar entre 1 y 50.");

        RuleFor(x => x.Categoria)
            .Must(cat => Enum.TryParse<CategoriaProducto>(cat, ignoreCase: true, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.Categoria))
            .WithMessage("La categoría especificada no es válida.");
    }
}
