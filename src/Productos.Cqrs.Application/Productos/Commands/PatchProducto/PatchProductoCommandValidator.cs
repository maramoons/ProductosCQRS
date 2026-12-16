using FluentValidation;

namespace Productos.Cqrs.Application.Productos.Commands.PatchProducto;

internal sealed class PatchProductoCommandValidator : AbstractValidator<PatchProductoCommand>
{
    public PatchProductoCommandValidator(ProductSettings settings)
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x)
            .Must(x => x.Nombre is not null
                    || x.Descripcion is not null
                    || x.Marca is not null
                    || x.Modelo is not null
                    || x.Categoria is not null
                    || x.Precio is not null
                    || x.Stock is not null)
            .WithMessage("Debe enviar al menos un campo para actualizar.");

        When(x => x.Nombre is not null, () =>
            RuleFor(x => x.Nombre!).NotEmpty().MaximumLength(200));

        When(x => x.Descripcion is not null, () =>
            RuleFor(x => x.Descripcion!).MaximumLength(1000));

        When(x => x.Marca is not null, () =>
            RuleFor(x => x.Marca!).NotEmpty().MaximumLength(100));

        When(x => x.Modelo is not null, () =>
            RuleFor(x => x.Modelo!).NotEmpty().MaximumLength(100));

        When(x => x.Categoria is not null, () =>
            RuleFor(x => x.Categoria!.Value).IsInEnum());

        When(x => x.Precio is not null, () =>
            RuleFor(x => x.Precio!.Value)
                .InclusiveBetween(settings.MinimumPrice, settings.MaximumPrice)
                .WithMessage($"El precio debe estar entre {settings.MinimumPrice:N0} y {settings.MaximumPrice:N0}."));

        When(x => x.Stock is not null, () =>
            RuleFor(x => x.Stock!.Value)
                .GreaterThanOrEqualTo(settings.MinimumStock)
                .WithMessage($"El stock minimo permitido es {settings.MinimumStock}."));
    }
}
