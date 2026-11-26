using Productos.Cqrs.Domain.Productos;

namespace Productos.Cqrs.Infrastructure.Persistence;


public static class DatosIniciales
{
    public static readonly Guid ProductoCelular1Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid ProductoCelular2Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid ProductoNotebook1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
    public static readonly Guid ProductoNotebook2Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    public static readonly Guid ProductoTabletId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");

    internal static void Cargar(ProductosDbContext db)
    {
        if (db.Productos.Any())
            return;

        var hoy = DateTime.UtcNow;

        var celular1 = Producto.Crear(ProductoCelular1Id,
            "Samsung Galaxy S24 Ultra", "Smartphone flagship con S Pen, 256GB", "SAMSUNG", "Galaxy S24 Ultra",
            CategoriaProducto.Celular, 1_899_000m, 25, hoy.AddDays(-30));

        var celular2 = Producto.Crear(ProductoCelular2Id,
            "iPhone 16 Pro Max", "Smartphone Apple con chip A18 Pro, 256GB", "APPLE", "iPhone 16 Pro Max",
            CategoriaProducto.Celular, 2_499_000m, 15, hoy.AddDays(-15));

        var notebook1 = Producto.Crear(ProductoNotebook1Id,
            "MacBook Air M3", "Notebook ultraliviana con chip M3, 16GB RAM, 512GB SSD", "APPLE", "MacBook Air M3",
            CategoriaProducto.Notebook, 2_199_000m, 10, hoy.AddDays(-20));

        var notebook2 = Producto.Crear(ProductoNotebook2Id,
            "Lenovo ThinkPad X1 Carbon", "Notebook empresarial, Intel Core Ultra 7, 32GB RAM, 1TB SSD", "LENOVO", "ThinkPad X1 Carbon Gen 12",
            CategoriaProducto.Notebook, 3_499_000m, 8, hoy.AddDays(-10));

        var tablet = Producto.Crear(ProductoTabletId,
            "iPad Pro M4 11\"", "Tablet con chip M4, 256GB, pantalla Liquid Retina XDR", "APPLE", "iPad Pro M4",
            CategoriaProducto.Tablet, 1_799_000m, 12, hoy.AddDays(-5));

        db.Productos.AddRange(celular1, celular2, notebook1, notebook2, tablet);
        db.SaveChanges();
    }
}
