-- ============================================================================
-- 02_insert_products.sql (PostgreSQL)
-- 20 productos de tecnologia (celulares, notebooks, tablets, monitores y accesorios).
-- ============================================================================

INSERT INTO "Productos" (
    "Id", "Nombre", "Descripcion", "Marca", "Modelo",
    "Categoria", "Precio", "Stock", "Estado", "FechaCreacion"
)
VALUES
    -- Celulares
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1', 'Samsung Galaxy S24 Ultra', 'Smartphone flagship con S Pen, 256GB, camara 200MP', 'SAMSUNG', 'Galaxy S24 Ultra', 'Celular', 1899000.00, 25, 'Disponible', NOW()),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2', 'iPhone 16 Pro Max', 'Smartphone Apple con chip A18 Pro, 256GB, titanio', 'APPLE', 'iPhone 16 Pro Max', 'Celular', 2499000.00, 15, 'Disponible', NOW()),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3', 'Xiaomi 14 Ultra', 'Camara Leica Summilux, Snapdragon 8 Gen 3, 512GB', 'XIAOMI', '14 Ultra', 'Celular', 1450000.00, 18, 'Disponible', NOW()),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa4', 'Motorola Edge 50 Pro', 'Pantalla pOLED 144Hz, carga TurboPower 125W, 256GB', 'MOTOROLA', 'Edge 50 Pro', 'Celular', 890000.00, 30, 'Disponible', NOW()),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa5', 'Google Pixel 9 Pro', 'Chip Tensor G4, funciones de IA integradas, 256GB', 'GOOGLE', 'Pixel 9 Pro', 'Celular', 1750000.00, 10, 'Disponible', NOW()),

    -- Notebooks / Computadoras
    ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1', 'MacBook Air M3 13"', 'Notebook ultraliviana chip M3, 16GB RAM, 512GB SSD', 'APPLE', 'MacBook Air M3', 'Notebook', 2199000.00, 10, 'Disponible', NOW()),
    ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2', 'Lenovo ThinkPad X1 Carbon Gen 12', 'Ultrabook empresarial, Intel Core Ultra 7, 32GB RAM, 1TB SSD', 'LENOVO', 'ThinkPad X1 Carbon Gen 12', 'Notebook', 3499000.00, 8, 'Disponible', NOW()),
    ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb3', 'Dell XPS 15 9530', 'Pantalla OLED 3.5K, Intel Core i9, RTX 4070, 32GB RAM', 'DELL', 'XPS 15 9530', 'Notebook', 3850000.00, 5, 'Disponible', NOW()),
    ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb4', 'ASUS ROG Zephyrus G16', 'Notebook gamer, Ryzen AI 9, RTX 4080, pantalla 240Hz', 'ASUS', 'ROG Zephyrus G16', 'Notebook', 4200000.00, 4, 'Disponible', NOW()),
    ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb5', 'HP Spectre x360 14', 'Convertible 2 en 1, Intel Core Ultra 7, 16GB RAM, 1TB SSD', 'HP', 'Spectre x360 14', 'Notebook', 2650000.00, 12, 'Disponible', NOW()),

    -- Tablets
    ('cccccccc-cccc-cccc-cccc-ccccccccccc1', 'iPad Pro M4 11"', 'Chip M4, 256GB, pantalla Ultra Retina XDR OLED', 'APPLE', 'iPad Pro M4 11', 'Tablet', 1799000.00, 12, 'Disponible', NOW()),
    ('cccccccc-cccc-cccc-cccc-ccccccccccc2', 'Samsung Galaxy Tab S9 Ultra', 'Pantalla AMOLED 14.6", incluye S Pen, 512GB', 'SAMSUNG', 'Galaxy Tab S9 Ultra', 'Tablet', 1650000.00, 9, 'Disponible', NOW()),
    ('cccccccc-cccc-cccc-cccc-ccccccccccc3', 'Xiaomi Pad 6S Pro', 'Pantalla 12.4" 144Hz, Snapdragon 8 Gen 2, 256GB', 'XIAOMI', 'Pad 6S Pro', 'Tablet', 780000.00, 20, 'Disponible', NOW()),

    -- Monitores
    ('dddddddd-dddd-dddd-dddd-ddddddddddd1', 'LG UltraGear 27" OLED', 'Monitor gamer 27" QHD 240Hz, tiempo respuesta 0.03ms', 'LG', 'UltraGear 27GS95QE', 'Monitor', 1350000.00, 7, 'Disponible', NOW()),
    ('dddddddd-dddd-dddd-dddd-ddddddddddd2', 'Dell UltraSharp U2723QE', 'Monitor 27" 4K IPS Black, Hub USB-C 90W', 'DELL', 'UltraSharp U2723QE', 'Monitor', 980000.00, 14, 'Disponible', NOW()),
    ('dddddddd-dddd-dddd-dddd-ddddddddddd3', 'Samsung Odyssey G9 49"', 'Monitor curvo DQHD 240Hz OLED 49 pulgadas', 'SAMSUNG', 'Odyssey OLED G9', 'Monitor', 2400000.00, 0, 'SinStock', NOW()),

    -- Accesorios
    ('eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee1', 'Logitech MX Master 3S', 'Mouse inalambrico ergonomico 8000 DPI, USB-C', 'LOGITECH', 'MX Master 3S', 'Accesorio', 185000.00, 40, 'Disponible', NOW()),
    ('eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee2', 'Keychron Q1 Pro', 'Teclado mecanico custom inalambrico QMK/VIA aluminio', 'KEYCHRON', 'Q1 Pro', 'Accesorio', 320000.00, 22, 'Disponible', NOW()),
    ('eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee3', 'Sony WH-1000XM5', 'Auriculares inalambricos con cancelacion activa de ruido', 'SONY', 'WH-1000XM5', 'Accesorio', 590000.00, 16, 'Disponible', NOW()),
    ('eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee4', 'Samsung T9 2TB NVMe', 'SSD externo portatil USB 3.2 Gen 2x2 hasta 2000 MB/s', 'SAMSUNG', 'T9 2TB', 'Accesorio', 310000.00, 35, 'Disponible', NOW())
ON CONFLICT ("Marca", "Modelo") DO NOTHING;
