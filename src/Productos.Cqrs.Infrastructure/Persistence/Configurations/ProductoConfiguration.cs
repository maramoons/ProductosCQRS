using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Productos.Cqrs.Domain.Productos;

namespace Productos.Cqrs.Infrastructure.Persistence.Configurations;

internal sealed class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.Nombre).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Descripcion).HasMaxLength(1000);
        builder.Property(p => p.Marca).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Modelo).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Precio).HasPrecision(18, 2);
        builder.Property(p => p.Categoria).HasConversion<string>().HasMaxLength(50);
        builder.Property(p => p.Estado).HasConversion<string>().HasMaxLength(50);
        builder.HasIndex(p => new { p.Marca, p.Modelo })
            .IsUnique()
            .HasDatabaseName("UX_Productos_Marca_Modelo");
    }
}
