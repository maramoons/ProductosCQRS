# Productos.Cqrs — Clean Architecture + CQRS (.NET 10)

API REST para gestión y venta de productos de tecnología (celulares, notebooks, tablets, monitores y accesorios), construida con **Minimal APIs**, **Clean Architecture**, **CQRS** (mediador propio `ISender`), **PostgreSQL (EF Core / Npgsql)**, **Serilog + Seq**, **Rate Limiting por IP**, **Docker** y **Kubernetes / Helm**.

## Estructura del repositorio

```text
├── .github/workflows/          # Pipelines de CI (build, helm lint, docker) y CD (GHCR + Helm)
├── database/                   # Scripts SQL iniciales para PostgreSQL
├── deploy/
│   ├── k8s/                    # Manifiestos planos de Kubernetes (namespace, api, postgres, seq)
│   └── helm/productos-api/     # Helm chart reutilizable (values.yaml, values-local, values-prod)
├── src/
│   ├── Productos.Cqrs.Domain          # Entidad Producto, reglas de negocio, IProductoRepository, IUnitOfWork
│   ├── Productos.Cqrs.Application     # Commands, Queries (paginadas), Validadores, Behaviors, ISender
│   ├── Productos.Cqrs.Infrastructure  # ProductosDbContext (Npgsql), ProductoRepository, ProductosReadStore
│   └── Productos.Cqrs.Api             # Minimal API, GlobalExceptionHandler, Serilog, Rate Limiting, HealthChecks
├── Dockerfile                  # Build multistage (usuario non-root)
├── docker-compose.yml          # API + PostgreSQL + Seq para entorno local
└── Productos.Cqrs.sln
```

## Endpoints (`/v1/api/productos`)

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/v1/api/productos?search=&categoria=&marca=&pagina=1&tamanoPagina=10` | Lista paginada de productos con filtros opcionales |
| `GET` | `/v1/api/productos/{id}` | Obtiene un producto por ID |
| `POST` | `/v1/api/productos` | Crea un producto |
| `PUT` | `/v1/api/productos/{id}` | Reemplaza todos los campos |
| `PATCH` | `/v1/api/productos/{id}` | Actualiza solo los campos enviados |
| `DELETE` | `/v1/api/productos/{id}` | Elimina un producto |
| `GET` | `/health/live` | Liveness probe |
| `GET` | `/health/ready` | Readiness probe (verifica conexión a PostgreSQL) |

### Manejo de errores (`ProblemDetails`)
- `400`: datos de entrada inválidos (FluentValidation / formato)
- `404`: producto no encontrado
- `409`: conflicto de datos únicos en PostgreSQL
- `422`: regla de negocio violada en el dominio
- `429`: límite de solicitudes por IP excedido
- `503`: base de datos no disponible
- `500`: error interno sin filtrar detalles

## Observabilidad y Seguridad

- **Serilog + Seq:** logs estructurados con `Servicio`, `ClientIp`, `TraceId`, `EnvironmentName` y `MachineName`. Clasificación automática de niveles (`Information` en operaciones exitosas, `Warning` en errores 4xx / rate limit / DB caída, `Error` en 5xx, `Fatal` en fallo de arranque).
- **Rate Limiting por IP:** políticas diferenciadas (`consultas` y `mutaciones`) configurables mediante la sección `LimitesTasa`.

## Ejecución local

### Con .NET CLI
```bash
dotnet run --project src/Productos.Cqrs.Api
```
- **Scalar UI**: `http://localhost:5103/scalar/v1`

### Con Docker Compose (API + PostgreSQL + Seq)
```bash
docker compose up --build
```
- **Scalar UI**: `http://localhost:9090/scalar/v1`
- **Seq Logs**: `http://localhost:5341`

## Despliegue en Kubernetes (Minikube)

### Opción 1: con Helm (recomendado)
```bash
minikube start
eval $(minikube docker-env)
docker build -t productos-cqrs-api:1.0.0 .

helm upgrade --install productos-api deploy/helm/productos-api \
  -f deploy/helm/productos-api/values-local.yaml

kubectl port-forward svc/productos-api 9090:80
kubectl port-forward svc/productos-api-seq 5341:80
```

### Opción 2: manifiestos planos (`kubectl`)
```bash
kubectl apply -f deploy/k8s/namespace.yaml
kubectl apply -f deploy/k8s/secret.yaml.example   # en entorno real usar Secret propio
kubectl apply -f deploy/k8s/
```

## CI/CD

- **CI (`.github/workflows/ci.yml`)**: en cada PR o push a `main`/`master` ejecuta `dotnet restore`, `dotnet build -c Release`, `helm lint` y valida la construcción de la imagen Docker.
- **CD (`.github/workflows/cd.yml`)**: al crear un tag `vX.Y.Z` (o ejecución manual) publica la imagen en GHCR, renderiza los manifiestos de producción y empaqueta el release de Helm como artefacto.
