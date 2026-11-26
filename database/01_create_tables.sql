-- ============================================================================
-- 01_create_tables.sql (PostgreSQL)
-- Crea la tabla "Productos" compatible con el mapeo de EF Core (ProductosDbContext).
-- ============================================================================

CREATE TABLE IF NOT EXISTS "Productos" (
    "Id"                 UUID            PRIMARY KEY,
    "Nombre"             VARCHAR(200)    NOT NULL,
    "Descripcion"        VARCHAR(1000)   NOT NULL DEFAULT '',
    "Marca"              VARCHAR(100)    NOT NULL,
    "Modelo"             VARCHAR(100)    NOT NULL,
    "Categoria"          VARCHAR(50)     NOT NULL,
    "Precio"             NUMERIC(18, 2)  NOT NULL,
    "Stock"              INTEGER         NOT NULL,
    "Estado"             VARCHAR(50)     NOT NULL,
    "FechaCreacion"      TIMESTAMPTZ     NOT NULL DEFAULT NOW(),
    "FechaActualizacion" TIMESTAMPTZ     NULL,

    CONSTRAINT "CK_Productos_Precio" CHECK ("Precio" >= 1000 AND "Precio" <= 50000000),
    CONSTRAINT "CK_Productos_Stock"  CHECK ("Stock" >= 0),
    CONSTRAINT "CK_Productos_Categoria" CHECK ("Categoria" IN ('Celular', 'Notebook', 'Tablet', 'Monitor', 'Accesorio')),
    CONSTRAINT "CK_Productos_Estado"    CHECK ("Estado" IN ('Disponible', 'SinStock', 'Descontinuado'))
);

-- Indice unico por Marca + Modelo para evitar duplicados del mismo equipo
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Productos_Marca_Modelo"
    ON "Productos" ("Marca", "Modelo");
