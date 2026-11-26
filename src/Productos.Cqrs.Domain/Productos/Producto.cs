using Productos.Cqrs.Domain.Common;

namespace Productos.Cqrs.Domain.Productos;

public sealed class Producto : Entity
{
    public const decimal PrecioMinimo = 1_000m;
    public const decimal PrecioMaximo = 50_000_000m;

    private Producto() { } // Requerido por el ORM

    public string Nombre { get; private set; } = null!;
    public string Descripcion { get; private set; } = null!;
    public string Marca { get; private set; } = null!;
    public string Modelo { get; private set; } = null!;
    public CategoriaProducto Categoria { get; private set; }
    public decimal Precio { get; private set; }
    public int Stock { get; private set; }
    public EstadoProducto Estado { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }

    public static Producto Crear(
        Guid id, string nombre, string descripcion, string marca, string modelo,
        CategoriaProducto categoria, decimal precio, int stock, DateTime ahora)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del producto es obligatorio.");
        if (string.IsNullOrWhiteSpace(marca))
            throw new DomainException("La marca del producto es obligatoria.");
        if (string.IsNullOrWhiteSpace(modelo))
            throw new DomainException("El modelo del producto es obligatorio.");
        if (precio is < PrecioMinimo or > PrecioMaximo)
            throw new DomainException($"El precio debe estar entre {PrecioMinimo:N0} y {PrecioMaximo:N0}.");
        if (stock < 0)
            throw new DomainException("El stock no puede ser negativo.");

        return new Producto
        {
            Id = id,
            Nombre = nombre.Trim(),
            Descripcion = (descripcion ?? string.Empty).Trim(),
            Marca = marca.Trim().ToUpperInvariant(),
            Modelo = modelo.Trim(),
            Categoria = categoria,
            Precio = precio,
            Stock = stock,
            Estado = stock > 0 ? EstadoProducto.Disponible : EstadoProducto.SinStock,
            FechaCreacion = ahora
        };
    }

    public void Actualizar(string nombre, string descripcion, string marca, string modelo,
        CategoriaProducto categoria, decimal precio, int stock, DateTime ahora)
    {
        if (Estado == EstadoProducto.Descontinuado)
            throw new DomainException("No se puede actualizar un producto descontinuado.");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del producto es obligatorio.");
        if (string.IsNullOrWhiteSpace(marca))
            throw new DomainException("La marca del producto es obligatoria.");
        if (string.IsNullOrWhiteSpace(modelo))
            throw new DomainException("El modelo del producto es obligatorio.");
        if (precio is < PrecioMinimo or > PrecioMaximo)
            throw new DomainException($"El precio debe estar entre {PrecioMinimo:N0} y {PrecioMaximo:N0}.");
        if (stock < 0)
            throw new DomainException("El stock no puede ser negativo.");

        Nombre = nombre.Trim();
        Descripcion = (descripcion ?? string.Empty).Trim();
        Marca = marca.Trim().ToUpperInvariant();
        Modelo = modelo.Trim();
        Categoria = categoria;
        Precio = precio;
        Stock = stock;
        Estado = stock > 0 ? EstadoProducto.Disponible : EstadoProducto.SinStock;
        FechaActualizacion = ahora;
    }

    public void ActualizarParcial(
        string? nombre, string? descripcion, string? marca, string? modelo,
        CategoriaProducto? categoria, decimal? precio, int? stock, DateTime ahora)
    {
        if (Estado == EstadoProducto.Descontinuado)
            throw new DomainException("No se puede actualizar un producto descontinuado.");

        if (nombre is not null)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new DomainException("El nombre del producto es obligatorio.");
            Nombre = nombre.Trim();
        }

        if (descripcion is not null)
            Descripcion = descripcion.Trim();

        if (marca is not null)
        {
            if (string.IsNullOrWhiteSpace(marca))
                throw new DomainException("La marca del producto es obligatoria.");
            Marca = marca.Trim().ToUpperInvariant();
        }

        if (modelo is not null)
        {
            if (string.IsNullOrWhiteSpace(modelo))
                throw new DomainException("El modelo del producto es obligatorio.");
            Modelo = modelo.Trim();
        }

        if (categoria is not null)
            Categoria = categoria.Value;

        if (precio is not null)
        {
            if (precio.Value is < PrecioMinimo or > PrecioMaximo)
                throw new DomainException($"El precio debe estar entre {PrecioMinimo:N0} y {PrecioMaximo:N0}.");
            Precio = precio.Value;
        }

        if (stock is not null)
        {
            if (stock.Value < 0)
                throw new DomainException("El stock no puede ser negativo.");
            Stock = stock.Value;
            Estado = Stock > 0 ? EstadoProducto.Disponible : EstadoProducto.SinStock;
        }

        FechaActualizacion = ahora;
    }

    public void Descontinuar()
    {
        if (Estado == EstadoProducto.Descontinuado)
            throw new DomainException("El producto ya esta descontinuado.");

        Estado = EstadoProducto.Descontinuado;
    }
}
