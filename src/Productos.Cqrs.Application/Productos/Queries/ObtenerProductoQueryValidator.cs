using FluentValidation;

namespace Productos.Cqrs.Application.Productos.Queries;

public sealed class ObtenerProductoQueryValidator : AbstractValidator<ObtenerProductoQuery>
{
    public ObtenerProductoQueryValidator()
    {
        RuleFor(x => x.ProductoId)
            .NotEmpty()
            .WithMessage("El identificador del producto es obligatorio.");
    }
}
