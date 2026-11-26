-- ============================================================================
-- 03_select_products.sql (PostgreSQL)
-- Consultas de ejemplo para verificar datos en la base "ProductosDb".
-- ============================================================================

-- 1. Listar todos los productos ordenados por nombre
SELECT "Id", "Nombre", "Marca", "Modelo", "Categoria", "Precio", "Stock", "Estado"
FROM "Productos"
ORDER BY "Nombre";

-- 2. Filtrar solo celulares y notebooks disponibles
SELECT "Nombre", "Marca", "Modelo", "Precio", "Stock"
FROM "Productos"
WHERE "Categoria" IN ('Celular', 'Notebook')
  AND "Estado" = 'Disponible'
ORDER BY "Precio" DESC;

-- 3. Resumen de stock y valor total por categoria
SELECT
    "Categoria",
    COUNT(*)                    AS "CantidadProductos",
    SUM("Stock")                AS "UnidadesTotales",
    ROUND(AVG("Precio"), 2)     AS "PrecioPromedio"
FROM "Productos"
GROUP BY "Categoria"
ORDER BY "CantidadProductos" DESC;

-- 4. Productos sin stock
SELECT "Id", "Nombre", "Marca", "Modelo", "Estado"
FROM "Productos"
WHERE "Stock" = 0;
