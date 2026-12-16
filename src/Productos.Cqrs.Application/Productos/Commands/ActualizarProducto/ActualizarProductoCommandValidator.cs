using FluentValidation;

namespace Productos.Cqrs.Application.Productos.Commands.ActualizarProducto;

internal sealed class ActualizarProductoCommandValidator : AbstractValidator<ActualizarProductoCommand>
{
    public ActualizarProductoCommandValidator(ProductSettings settings)
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Descripcion).MaximumLength(1000);
        RuleFor(x => x.Marca).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Modelo).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Categoria).IsInEnum();
        RuleFor(x => x.Precio)
            .InclusiveBetween(settings.MinimumPrice, settings.MaximumPrice)
            .WithMessage($"El precio debe estar entre {settings.MinimumPrice:N0} y {settings.MaximumPrice:N0}.");
        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(settings.MinimumStock)
            .WithMessage($"El stock minimo permitido es {settings.MinimumStock}.");
    }
}
