# Productos.Cqrs — Clean Architecture + CQRS (.NET 10)

API REST para gestión y catálogo de productos tecnológicos (celulares, notebooks, tablets, monitores y accesorios), construida con **.NET 10**, **Minimal APIs**, **Clean Architecture**, **CQRS** (mediador propio `ISender`), **Entity Framework Core + PostgreSQL**, **FluentValidation**, **OpenAPI + Scalar**, **Serilog + Seq**, **Kubernetes + Helm (Minikube)** y **GitHub Actions + Docker Hub**.

---

## 1. Arquitectura y decisiones técnicas

### Capas (Clean Architecture)
* **`Productos.Cqrs.Domain`:** entidad `Producto`, enum `CategoriaProducto`, `Entity`, `IUnitOfWork`, `IProductoRepository`, `DomainException`. Sin dependencias externas.
* **`Productos.Cqrs.Application`:** Commands (`CrearProducto`, `ActualizarProducto`, `PatchProducto`, `EliminarProducto`), Queries (`ListarProductosQuery`, `ObtenerProductoQuery`), validadores FluentValidation, `ProductSettings`, `ResultadoPaginado<T>`, `ISender` y behaviors (`LoggingBehavior`, `ValidationBehavior`). Depende solo de `Domain`.
* **`Productos.Cqrs.Infrastructure`:** `ProductosDbContext`, `ProductoRepository`, `ProductosReadStore` (`AsNoTracking` + paginación determinista), `DatosIniciales` y `VerificadorConexionDb`. Depende de `Application`.
* **`Productos.Cqrs.Api`:** Composition Root (`Program.cs`), Minimal API (`ProductosEndpoints`), `GlobalExceptionHandler`, `SerilogExtensions`, `BaseDeDatosHealthCheck` y Scalar/OpenAPI.

### Decisiones técnicas clave
* **Mediador propio (`ISender`):** evita dependencias externas innecesarias manteniendo desacoplados los endpoints de los casos de uso, con pipeline de `LoggingBehavior` y `ValidationBehavior`.
* **Persistencia resiliente:** `UseNpgsql` utiliza `EnableRetryOnFailure` (hasta 3 reintentos y 5s de espera máxima) para tolerar fallos transitorios de red o arranque de PostgreSQL, compatible con `UnitOfWork` al no abrir transacciones manuales incompatibles.
* **Coexistencia SQL y EF Core:** `database/01_create_tables.sql` define el esquema e índice único `UX_Productos_Marca_Modelo`, y `ProductoConfiguration` replica exactamente el mismo mapeo e índice para que `EnsureCreated()` funcione de forma idéntica en contenedores nuevos.
* **PostgreSQL y Seq integrados en Helm:** el chart incluye ambos servicios como `StatefulSet` con PVC (`1Gi`) para que el proyecto sea 100 % reproducible en cualquier Minikube sin requerir instalaciones externas.
* **Logging asíncrono y trazabilidad:** Serilog escribe de forma asíncrona (`Serilog.Sinks.Async`) en consola y Seq, correlacionando cada petición mediante `X-Correlation-Id` / `CorrelationId`, `TraceId` y metadatos de Kubernetes (Downward API).

---

## 2. Requisitos previos

* [.NET 10 SDK](https://dotnet.microsoft.com/)
* [Docker Desktop](https://www.docker.com/products/docker-desktop/)
* [Minikube](https://minikube.sigs.k8s.io/), `kubectl` y [Helm](https://helm.sh/)

---

## 3. Despliegue principal en Minikube con Helm

### Paso 1: Crear el Secret (sin versionar credenciales)
Reemplaza `<TU_PASSWORD>` por la contraseña elegida:

**PowerShell:**
```powershell
minikube start
kubectl create secret generic productos-secret `
  --from-literal=POSTGRES_PASSWORD='<TU_PASSWORD>' `
  --from-literal="ConnectionStrings__DefaultConnection=Host=productos-api-db;Port=5432;Database=ProductosDb;Username=postgres;Password=<TU_PASSWORD>"
```

**Bash:**
```bash
minikube start
kubectl create secret generic productos-secret \
  --from-literal=POSTGRES_PASSWORD='<TU_PASSWORD>' \
  --from-literal="ConnectionStrings__DefaultConnection=Host=productos-api-db;Port=5432;Database=ProductosDb;Username=postgres;Password=<TU_PASSWORD>"
```

### Paso 2: Desplegar con Helm
El chart descarga por defecto la imagen versionada desde **Docker Hub** (`maramoons/productos-cqrs-api:1.0.0`, con `pullPolicy: IfNotPresent`). Si acabas de compilar cambios locales, también puedes cargarla antes con `docker build -t maramoons/productos-cqrs-api:1.0.0 .` y `minikube image load maramoons/productos-cqrs-api:1.0.0`.

```bash
helm lint deploy/helm/productos-api -f deploy/helm/productos-api/values-local.yaml
helm upgrade --install productos-api deploy/helm/productos-api -f deploy/helm/productos-api/values-local.yaml
kubectl get pods,svc,configmap,secret,pvc
```

### Paso 3: Acceder a Scalar y Seq
En dos terminales:
```bash
kubectl port-forward svc/productos-api 9090:80
kubectl port-forward svc/productos-api-seq 5341:80
```
* **Scalar UI:** `http://localhost:9090/scalar/v1`
* **OpenAPI JSON:** `http://localhost:9090/openapi/v1.json`
* **Health Checks:** `http://localhost:9090/health/live` y `http://localhost:9090/health/ready`
* **Seq (Logs):** `http://localhost:5341`

---

## 4. Configuración de `ProductSettings` y variables de entorno

Las reglas de validación de stock y precio se parametrizan desde `ConfigMap` / `values.yaml` / `docker-compose.yml`:

| Variable | Descripción | Por defecto |
|---|---|---|
| `ProductSettings__MinimumStock` | Stock mínimo permitido al crear/actualizar | `1` |
| `ProductSettings__MinimumPrice` | Precio mínimo permitido | `1000` |
| `ProductSettings__MaximumPrice` | Precio máximo permitido | `50000000` |
| `OpenApi__Habilitado` | Habilita `/scalar/v1` y `/openapi/v1.json` | `true` en local/demo, `false` en prod |
| `Seq__Url` | URL del servicio Seq | `http://productos-api-seq:80` en Helm |

---

## 5. Pruebas CRUD y endpoints (`/v1/api/productos`)

| Método | Ruta | Descripción | Códigos HTTP |
|---|---|---|---|
| `GET` | `/v1/api/productos` | Lista paginada (`search`, `categoria`, `marca`, `pagina`, `tamanoPagina`) | `200`, `400`, `503` |
| `GET` | `/v1/api/productos/{id}` | Obtiene un producto por `Guid` | `200`, `400`, `404`, `503` |
| `POST` | `/v1/api/productos` | Crea un producto (devuelve header `Location`) | `201`, `400`, `409`, `422`, `503` |
| `PUT` | `/v1/api/productos/{id}` | Reemplaza todos los campos | `200`, `400`, `404`, `409`, `422`, `503` |
| `PATCH` | `/v1/api/productos/{id}` | Actualiza solo los campos enviados | `200`, `400`, `404`, `409`, `422`, `503` |
| `DELETE` | `/v1/api/productos/{id}` | Elimina un producto | `204`, `400`, `404`, `503` |

*(Ejemplos listos para ejecutar en `src/Productos.Cqrs.Api/Productos.http`.)*

---

## 6. Observabilidad (Serilog + Seq)

* **Propiedades enriquecidas:** `Servicio`, `Version`, `EnvironmentName`, `MachineName`, `ProcessId`, `ThreadId`, `CorrelationId` (cabecera `X-Correlation-Id`), `TraceId`, `ClientIp`, `UserAgent`, `RequestHost`, `Endpoint`, `StatusCode`, `Elapsed`, `ProductoId`, y metadatos de Kubernetes vía Downward API (`PodName`, `PodNamespace`, `PodIp`, `NodeName`).
* **Niveles:**
  * `Information`: operaciones CRUD exitosas y peticiones `2xx/3xx`.
  * `Warning`: errores controlados del cliente (`400`, `404`, `409`, `422`, `499`).
  * `Error`: excepciones no controladas (`500`) y fallos de disponibilidad de PostgreSQL (`503`).
  * `Debug`: trazas de `LoggingBehavior` y `/health/*`.
  * `Fatal`: errores críticos durante el arranque.
* **Filtros recomendados en Seq:** `@Level = 'Information'`, `@Level = 'Warning'`, `@Level = 'Error'`, `CorrelationId = '<id>'`, `PodName = 'productos-api-...'`.

---

## 7. CI/CD y Docker Hub

* **CI (`.github/workflows/ci.yml`):** se ejecuta en `push` a `main`/`master`/`develop` y `pull_request`. Ejecuta `dotnet restore`, `dotnet build -c Release --no-restore`, `helm lint` (local y prod) y valida el build de Docker.
* **CD (`.github/workflows/cd.yml`):** se ejecuta con tags semver `v*.*.*` o `workflow_dispatch`. Requiere los secrets `DOCKERHUB_USERNAME` y `DOCKERHUB_TOKEN` en GitHub Actions para publicar `<usuario>/productos-cqrs-api:<version>` y `:latest` en **Docker Hub**, realiza el despliegue simulado (`helm template` + `helm package` con `values-prod.yaml` sin credenciales) y sube `helm-release-<version>` como artifact.
* *Nota sobre runner self-hosted:* para un despliegue automático directo en un Minikube local desde GitHub Actions se requeriría registrar un runner `self-hosted` restringido únicamente a ramas/tags de confianza (no a PRs de terceros); por seguridad y portabilidad, el repositorio mantiene el CD simulado permitido por la rúbrica.

---

## 8. Alternativa de desarrollo local: Docker Compose

1. Copia `.env.example` a `.env` y define `POSTGRES_PASSWORD`:
   ```bash
   cp .env.example .env
   ```
2. Levanta API, PostgreSQL y Seq:
   ```bash
   docker compose up -d --build
   docker compose ps
   ```
   *(Si el puerto `5432` está ocupado en Windows, define `POSTGRES_PORT=5433` en `.env` o antes del comando.)*

---

## 9. Solución de problemas frecuentes

* **El producto recién creado no aparece en `GET /v1/api/productos`:** el listado pagina de a 10 elementos ordenados alfabéticamente por `Nombre` e `Id`. Usa `?pagina=2`, `?tamanoPagina=50` o `?search=<nombre>`.
* **Error `503` al iniciar:** espera unos segundos a que `productos-postgres` / `productos-api-db-0` complete su arranque; EF Core reintenta automáticamente hasta 3 veces ante fallos transitorios.
* **Puerto `5432` ocupado en Docker Compose:** cambia `POSTGRES_PORT=5433` en `.env`.
