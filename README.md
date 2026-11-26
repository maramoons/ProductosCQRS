# Productos.Cqrs — Clean Architecture + CQRS (.NET 10)

API REST para gestión y venta de productos de tecnología (celulares, notebooks, tablets, monitores y accesorios), construida con **Minimal APIs**, **Clean Architecture**, **CQRS** (con mediador propio `ISender`), **PostgreSQL (EF Core / Npgsql)** y **Docker**.

## Estructura

```text
├── database/
│   ├── 01_create_tables.sql      # Esquema PostgreSQL e índices
│   ├── 02_insert_products.sql    # 20 productos de ejemplo
│   └── 03_select_products.sql    # Consultas de verificación
├── src/
│   ├── Productos.Cqrs.Domain          # Entidad Producto, reglas de negocio, IProductoRepository, IUnitOfWork
│   ├── Productos.Cqrs.Application     # Commands, Queries, Handlers, Validadores, Behaviors, ISender
│   ├── Productos.Cqrs.Infrastructure  # ProductosDbContext (Npgsql), ProductoRepository, ProductosReadStore
│   └── Productos.Cqrs.Api             # Minimal API (/v1/api/productos), GlobalExceptionHandler, Scalar
├── Dockerfile
├── docker-compose.yml
└── Productos.Cqrs.sln
```

## Endpoints (`/v1/api/productos`)

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/v1/api/productos?search=&categoria=&marca=` | Lista productos con filtros opcionales |
| `GET` | `/v1/api/productos/{id}` | Obtiene un producto por ID |
| `POST` | `/v1/api/productos` | Crea un producto |
| `PUT` | `/v1/api/productos/{id}` | Reemplaza todos los campos |
| `PATCH` | `/v1/api/productos/{id}` | Actualiza solo los campos enviados |
| `DELETE` | `/v1/api/productos/{id}` | Elimina un producto |

## Ejecución local

```bash
dotnet run --project src/Productos.Cqrs.Api
```

- **Scalar UI**: `http://localhost:5103/scalar/v1`
- **Connection string**: configurada en `appsettings.Development.json` o mediante la variable de entorno `ConnectionStrings__DefaultConnection`.

## Ejecución con Docker

```bash
docker compose up --build
```

- **Scalar UI**: `http://localhost:9090/scalar/v1`
