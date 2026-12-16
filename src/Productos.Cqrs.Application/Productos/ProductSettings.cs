namespace Productos.Cqrs.Application.Productos;

public sealed record ProductSettings(
    int MinimumStock = 1,
    decimal MinimumPrice = 1_000m,
    decimal MaximumPrice = 50_000_000m)
{
    public const string SectionName = "ProductSettings";
}
