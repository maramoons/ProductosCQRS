# Productos.Cqrs — Clean Architecture + CQRS (.NET 10)

API REST para gestión y catálogo de productos tecnológicos (celulares, notebooks, tablets, monitores y accesorios), construida con **.NET 10**, **Minimal APIs**, **Clean Architecture**, **CQRS** (mediador propio `ISender`), **Entity Framework Core + PostgreSQL**, **FluentValidation**, **OpenAPI + Scalar**, **Serilog + Seq**, **Docker**, **Kubernetes + Helm (Minikube)** y **GitHub Actions + GHCR**.

---

## 1. Tecnologías utilizadas

* **Backend:** .NET 10, Minimal APIs, OpenAPI (`Microsoft.AspNetCore.OpenApi`), Scalar (`Scalar.AspNetCore`)
* **Arquitectura:** Clean Architecture (4 capas) + CQRS con mediador propio (`ISender`, `IPipelineBehavior`)
* **Validación y Persistencia:** FluentValidation, Entity Framework Core, Npgsql (PostgreSQL 17)
* **Observabilidad:** Serilog (`Serilog.AspNetCore`, `Serilog.Sinks.Seq`, `Serilog.Enrichers.Environment`) y Seq
* **Resiliencia:** `GlobalExceptionHandler` con RFC 7807 (`ProblemDetails`), Health Checks (`/health/live`, `/health/ready`)
* **Contenedores y Orquestación:** Docker multistage, Docker Compose, Kubernetes, Helm
* **CI/CD:** GitHub Actions + GitHub Container Registry (GHCR)

---

## 2. Requisitos previos

* [.NET 10 SDK](https://dotnet.microsoft.com/)
* [Docker Desktop](https://www.docker.com/products/docker-desktop/) (incluye Docker Compose)
* [Minikube](https://minikube.sigs.k8s.io/), `kubectl` y [Helm](https://helm.sh/) (para despliegue en Kubernetes)
* PostgreSQL 17 (opcional si usas Docker Compose o Minikube)

---

## 3. Arquitectura y flujo CQRS

### Responsabilidades de las capas
* **`Productos.Cqrs.Domain`:** entidad `Producto`, enum `CategoriaProducto`, `Entity`, `IUnitOfWork`, `IProductoRepository`, `DomainException`. Sin dependencias externas.
* **`Productos.Cqrs.Application`:** Commands (`CrearProducto`, `ActualizarProducto`, `PatchProducto`, `EliminarProducto`), Queries (`ListarProductosQuery`, `ObtenerProductoQuery`), validadores FluentValidation, `ResultadoPaginado<T>`, `ISender` y behaviors (`LoggingBehavior`, `ValidationBehavior`). Depende solo de `Domain`.
* **`Productos.Cqrs.Infrastructure`:** `ProductosDbContext`, `ProductoRepository`, `ProductosReadStore` (consultas `AsNoTracking` optimizadas con paginación), `DatosIniciales` y `VerificadorConexionDb`. Depende de `Application`.
* **`Productos.Cqrs.Api`:** Composition Root (`Program.cs`), Minimal API (`ProductosEndpoints`), `GlobalExceptionHandler`, `SerilogExtensions`, `BaseDeDatosHealthCheck` y Scalar/OpenAPI.

### Flujo de una solicitud CQRS
1. El cliente envía una petición HTTP a `/v1/api/productos`.
2. `UseSerilogRequestLogging()` abre el contexto de logging y mide la duración (`Elapsed`).
3. `UseExceptionHandler()` envuelve la ejecución para transformar excepciones en `ProblemDetails` con `traceId`.
4. `ProductosEndpoints` despacha el Command o Query mediante `ISender`.
5. El pipeline ejecuta `LoggingBehavior` (nivel `Debug`) → `ValidationBehavior` (FluentValidation) → Handler.
6. Los Commands escriben vía `IProductoRepository` + `IUnitOfWork.SaveChangesAsync` (con `await` antes de devolver `201 Created` o `200 OK`); las Queries leen vía `IProductosReadStore` con `AsNoTracking`.

---

## 4. Estructura de carpetas

```text
├── .github/workflows/
│   ├── ci.yml                     # Restore, Build Release, Helm lint, Docker build
│   └── cd.yml                     # Publicación en GHCR, helm template, helm package y artifact
├── database/
│   ├── 01_create_tables.sql       # Tabla productos e índices
│   ├── 02_insert_products.sql     # 20 productos iniciales
│   └── 03_select_products.sql     # Consultas de verificación
├── deploy/
│   ├── k8s/                       # Manifiestos planos Kubernetes (namespace, api, postgres, seq)
│   └── helm/productos-api/        # Chart reutilizable (values.yaml, values-local, values-prod)
├── src/
│   ├── Productos.Cqrs.Domain
│   ├── Productos.Cqrs.Application
│   ├── Productos.Cqrs.Infrastructure
│   └── Productos.Cqrs.Api
├── .dockerignore
├── .env.example
├── Directory.Build.props
├── Directory.Packages.props
├── Dockerfile
├── docker-compose.yml
└── Productos.Cqrs.sln
```

---

## 5. Configuración de variables de entorno

Copia `.env.example` a `.env` (excluido de Git) y define una contraseña segura en `POSTGRES_PASSWORD`:

| Variable | Descripción | Ejemplo / Por defecto |
|---|---|---|
| `POSTGRES_DB` | Nombre de la base de datos | `ProductosDb` |
| `POSTGRES_USER` | Usuario de PostgreSQL | `postgres` |
| `POSTGRES_PASSWORD` | Contraseña obligatoria de PostgreSQL | *(sin valor por defecto)* |
| `POSTGRES_PORT` | Puerto local mapeado en Docker Compose | `5432` |
| `API_PORT` | Puerto HTTP local de la API | `9090` |
| `ASPNETCORE_ENVIRONMENT` | Entorno de ejecución | `Development` |
| `OPENAPI_HABILITADO` | Habilita `/openapi/v1.json` y `/scalar/v1` | `true` en local/demo, `false` en prod |
| `SEQ_PORT` | Puerto local de la UI/ingesta de Seq | `5341` |
| `SEQ_URL` | URL de Seq para Serilog (`Seq:Url`) | `http://seq:80` en Docker |
| `PRODUCT_MIN_STOCK` | Stock mínimo permitido (`ProductSettings:MinimumStock`) | `1` |
| `PRODUCT_MIN_PRICE` | Precio mínimo permitido (`ProductSettings:MinimumPrice`) | `1000` |
| `PRODUCT_MAX_PRICE` | Precio máximo permitido (`ProductSettings:MaximumPrice`) | `50000000` |

---

## 6. Ejecución local

### Opción A: .NET CLI
Configura la cadena de conexión con User Secrets o variable de entorno:

**PowerShell:**
```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ProductosDb;Username=postgres;Password=<TU_PASSWORD>" --project src/Productos.Cqrs.Api
dotnet run --project src/Productos.Cqrs.Api
```

**Bash:**
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ProductosDb;Username=postgres;Password=<TU_PASSWORD>" --project src/Productos.Cqrs.Api
dotnet run --project src/Productos.Cqrs.Api
```
* **Scalar UI:** `http://localhost:5103/scalar/v1`
* **OpenAPI JSON:** `http://localhost:5103/openapi/v1.json`

### Opción B: Docker Compose (API + PostgreSQL + Seq)
1. Crea `.env` a partir de `.env.example` definiendo `POSTGRES_PASSWORD`.
2. Levanta los servicios:
   ```bash
   docker compose config --quiet
   docker compose up -d --build
   docker compose ps
   ```
* **Scalar UI:** `http://localhost:9090/scalar/v1`
* **OpenAPI JSON:** `http://localhost:9090/openapi/v1.json`
* **Seq Logs:** `http://localhost:5341`
* **Health Checks:** `http://localhost:9090/health/live` y `http://localhost:9090/health/ready`

---

## 7. Despliegue en Minikube (Helm y Kubernetes)

### Creación de Secrets (sin versionar credenciales)
Antes de desplegar, crea el Secret `productos-secret` en el cluster (reemplaza `<TU_PASSWORD>`):

**PowerShell:**
```powershell
kubectl create secret generic productos-secret `
  --from-literal=POSTGRES_PASSWORD='<TU_PASSWORD>' `
  --from-literal="ConnectionStrings__DefaultConnection=Host=productos-api-db;Port=5432;Database=ProductosDb;Username=postgres;Password=<TU_PASSWORD>"
```

**Bash:**
```bash
kubectl create secret generic productos-secret \
  --from-literal=POSTGRES_PASSWORD='<TU_PASSWORD>' \
  --from-literal="ConnectionStrings__DefaultConnection=Host=productos-api-db;Port=5432;Database=ProductosDb;Username=postgres;Password=<TU_PASSWORD>"
```

### Opción 1: Despliegue con Helm (recomendado)
```bash
minikube start
docker build -t productos-cqrs-api:1.0.0 .
minikube image load productos-cqrs-api:1.0.0

helm lint deploy/helm/productos-api -f deploy/helm/productos-api/values-local.yaml
helm upgrade --install productos-api deploy/helm/productos-api -f deploy/helm/productos-api/values-local.yaml
```

Verifica el despliegue:
```bash
kubectl get pods -A
kubectl get svc -A
kubectl get pvc -A
```

Abre `port-forward` en dos terminales para acceder desde tu máquina:
```bash
kubectl port-forward svc/productos-api 9090:80
kubectl port-forward svc/productos-api-seq 5341:80
```
* **Scalar UI:** `http://localhost:9090/scalar/v1`
* **Seq:** `http://localhost:5341`

### Opción 2: Manifiestos planos (`deploy/k8s/`)
Si usas `deploy/k8s/`, crea el Secret en el namespace `productos-cqrs` (usando `Host=productos-postgres` en la cadena de conexión) y aplica:
```bash
kubectl apply -f deploy/k8s/namespace.yaml
kubectl create secret generic productos-secret -n productos-cqrs \
  --from-literal=POSTGRES_PASSWORD='<TU_PASSWORD>' \
  --from-literal="ConnectionStrings__DefaultConnection=Host=productos-postgres;Port=5432;Database=ProductosDb;Username=postgres;Password=<TU_PASSWORD>"
kubectl apply -f deploy/k8s/
```

---

## 8. Endpoints, Paginación y Ejemplos JSON

| Método | Ruta | Descripción | Códigos HTTP |
|---|---|---|---|
| `GET` | `/v1/api/productos` | Lista paginada con filtros (`search`, `categoria`, `marca`, `pagina`, `tamanoPagina`) | `200`, `400`, `503` |
| `GET` | `/v1/api/productos/{id}` | Obtiene un producto por `Guid` | `200`, `400`, `404`, `503` |
| `POST` | `/v1/api/productos` | Crea un producto (devuelve header `Location`) | `201`, `400`, `409`, `422`, `503` |
| `PUT` | `/v1/api/productos/{id}` | Reemplaza todos los campos del producto | `200`, `400`, `404`, `409`, `422`, `503` |
| `PATCH` | `/v1/api/productos/{id}` | Actualiza parcialmente solo los campos enviados | `200`, `400`, `404`, `409`, `422`, `503` |
| `DELETE` | `/v1/api/productos/{id}` | Elimina un producto | `204`, `400`, `404`, `503` |
| `GET` | `/health/live` | Liveness probe (estado del proceso) | `200` |
| `GET` | `/health/ready` | Readiness probe (verifica PostgreSQL) | `200`, `503` |

### Paginación y filtros
* `pagina`: entero `>= 1` (por defecto `1`).
* `tamanoPagina`: entre `1` y `50` (por defecto `10`).
* La base inicial incluye 20 productos ordenados alfabéticamente por `Nombre` y `Id`; si creas un producto nuevo, puede quedar en una página posterior (consulta `totalElementos`, `totalPaginas` o filtra con `?search=<nombre>`).
* Categorías válidas (`CategoriaProducto`): `Celular`, `Notebook`, `Tablet`, `Monitor`, `Accesorio`.

### Ejemplos de solicitudes JSON

**`POST /v1/api/productos`**
```json
{
  "nombre": "Samsung Galaxy S25",
  "descripcion": "Smartphone 256GB",
  "marca": "SAMSUNG",
  "modelo": "Galaxy S25",
  "categoria": "Celular",
  "precio": 1650000,
  "stock": 10
}
```

**`PUT /v1/api/productos/{id}`**
```json
{
  "nombre": "Samsung Galaxy S24 Ultra",
  "descripcion": "Smartphone flagship con S Pen, 512GB",
  "marca": "SAMSUNG",
  "modelo": "Galaxy S24 Ultra",
  "categoria": "Celular",
  "precio": 1999000,
  "stock": 20
}
```

**`PATCH /v1/api/productos/{id}`**
```json
{
  "precio": 1850000,
  "stock": 18
}
```

*(Archivo completo de pruebas rápidas disponible en `src/Productos.Cqrs.Api/Productos.http`.)*

---

## 9. Observabilidad (Serilog + Seq)

* **Política de niveles:**
  * `Information`: operaciones CRUD exitosas (`Producto {ProductoId} creado correctamente`) y requests HTTP `2xx/3xx`.
  * `Warning`: errores controlados del cliente (`400`, `404`, `409`, `422`, `499`).
  * `Error`: excepciones no controladas (`500`) y fallos de infraestructura (`503` por caída de PostgreSQL).
  * `Debug`: trazas internas del mediador (`LoggingBehavior`) y `/health/*` exitosos (para no saturar Seq).
  * `Fatal`: errores críticos durante el arranque.
* **Filtros útiles en Seq (`http://localhost:5341`):**
  * `@Level = 'Information'` | `@Level = 'Warning'` | `@Level = 'Error'`
  * `StatusCode = 201` | `StatusCode = 404` | `RequestMethod = 'POST'`
  * `Elapsed > 100`
  * `TraceId = '<traceId devuelto en ProblemDetails>'`

---

## 10. CI/CD y Versionado

* **CI (`.github/workflows/ci.yml`):** se ejecuta en `push` a `main`, `master`, `develop` y en `pull_request`. Ejecuta `dotnet restore`, `dotnet build --configuration Release --no-restore`, `helm lint` (local y prod) y build de imagen Docker sin publicar.
* **CD (`.github/workflows/cd.yml`):** se ejecuta al crear un tag `vX.Y.Z` (o manualmente con `workflow_dispatch`). Publica la imagen versionada en **GHCR** (`ghcr.io/<owner>/<repo>-api:<version>` y `:latest`), realiza un despliegue simulado renderizando manifiestos con `helm template` usando `values-prod.yaml` (sin Secrets reales) y sube `helm-release-<version>` (`.tgz` + `rendered-manifests.yaml`) como artifact.

---

## 11. Solución de problemas frecuentes

* **Puerto `5432` ocupado en Docker Compose:** si ya tienes PostgreSQL corriendo en tu host, ejecuta `POSTGRES_PORT=5433 docker compose up -d` (en PowerShell: `$env:POSTGRES_PORT="5433"; docker compose up -d`).
* **Producto recién creado no aparece en `GET /v1/api/productos`:** por defecto muestra la página 1 de 10 elementos ordenados alfabéticamente. Usa `?tamanoPagina=50`, `?pagina=2` o `?search=<nombre>`.
* **`ErrImageNeverPull` en Minikube:** carga la imagen local en Minikube con `minikube image load productos-cqrs-api:1.0.0` antes de reiniciar el pod.
