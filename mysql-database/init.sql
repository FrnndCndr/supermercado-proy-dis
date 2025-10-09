-- Crear la base de datos Supermercado si no existe
CREATE DATABASE IF NOT EXISTS Supermercado CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE Supermercado;

-- Tabla supermercado
CREATE TABLE IF NOT EXISTS supermercado (
    id_supermercado INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(255) NOT NULL,
    direccion VARCHAR(500),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Tabla bodega
CREATE TABLE IF NOT EXISTS bodega (
    id_bodega INT AUTO_INCREMENT PRIMARY KEY,
    supermercado_id INT NOT NULL,
    nombre VARCHAR(255) NOT NULL,
    descripcion TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (supermercado_id) REFERENCES supermercado(id_supermercado)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Tabla producto
CREATE TABLE IF NOT EXISTS producto (
    id_producto INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(255) NOT NULL UNIQUE,
    unidad_medida VARCHAR(50) NOT NULL,
    precio DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Tabla caja
CREATE TABLE IF NOT EXISTS caja (
    id_caja INT AUTO_INCREMENT PRIMARY KEY,
    numero_caja INT NOT NULL UNIQUE,
    activa BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Tabla venta
CREATE TABLE IF NOT EXISTS venta (
    id_venta INT AUTO_INCREMENT PRIMARY KEY,
    caja_id INT NOT NULL,
    fecha TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    total DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    FOREIGN KEY (caja_id) REFERENCES caja(id_caja)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Tabla detalles_venta
CREATE TABLE IF NOT EXISTS detalles_venta (
    id_detalle INT AUTO_INCREMENT PRIMARY KEY,
    venta_id INT NOT NULL,
    producto_id INT NOT NULL,
    cantidad DECIMAL(10,3) NOT NULL,
    precio_unitario DECIMAL(10,2) NOT NULL,
    subtotal DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (venta_id) REFERENCES venta(id_venta),
    FOREIGN KEY (producto_id) REFERENCES producto(id_producto)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Tabla bodega_producto (para manejar stock)
CREATE TABLE IF NOT EXISTS bodega_producto (
    id_bodega_producto INT AUTO_INCREMENT PRIMARY KEY,
    producto_id INT NOT NULL,
    bodega_id INT NOT NULL,
    stock DECIMAL(10,3) NOT NULL DEFAULT 0.000,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (producto_id) REFERENCES producto(id_producto),
    FOREIGN KEY (bodega_id) REFERENCES bodega(id_bodega),
    UNIQUE KEY unique_bodega_producto (bodega_id, producto_id)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Tabla movimiento_stock (para rastrear movimientos)
CREATE TABLE IF NOT EXISTS movimiento_stock (
    id_movimiento INT AUTO_INCREMENT PRIMARY KEY,
    producto_id INT NOT NULL,
    bodega_origen_id INT NOT NULL,
    bodega_destino_id INT NOT NULL,
    cantidad DECIMAL(10,3) NOT NULL,
    tipo_movimiento VARCHAR(50) NOT NULL,
    observaciones TEXT,
    fecha TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (producto_id) REFERENCES producto(id_producto),
    FOREIGN KEY (bodega_origen_id) REFERENCES bodega(id_bodega),
    FOREIGN KEY (bodega_destino_id) REFERENCES bodega(id_bodega)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Insertar datos iniciales
-- Supermercado principal
INSERT INTO supermercado (nombre, direccion) VALUES 
('Supermercado Central', 'Av. Principal 123, Ciudad');

-- Bodegas (incluyendo la Sala de Ventas que es requerida para el sistema de ventas)
INSERT INTO bodega (supermercado_id, nombre, descripcion) VALUES 
(1, 'Sala de Ventas', 'Bodega principal donde se encuentran los productos para la venta'),
(1, 'Bodega General', 'Bodega de almacenamiento general'),
(1, 'Bodega Refrigerados', 'Bodega para productos que requieren refrigeración');

-- Las 10 cajas del supermercado (requerimiento del proyecto)
INSERT INTO caja (numero_caja, activa) VALUES 
(1, TRUE), (2, TRUE), (3, TRUE), (4, TRUE), (5, TRUE),
(6, TRUE), (7, TRUE), (8, TRUE), (9, TRUE), (10, TRUE);

-- Productos de ejemplo para comenzar a probar
INSERT INTO producto (nombre, unidad_medida, precio) VALUES 
('Arroz', 'kg', 2.50),
('Aceite', 'litro', 3.20),
('Azúcar', 'kg', 1.80),
('Leche', 'litro', 1.50),
('Pan', 'unidad', 0.80);

-- Stock inicial en Sala de Ventas para los productos de ejemplo
INSERT INTO bodega_producto (producto_id, bodega_id, stock) VALUES 
(1, 1, 100.000),  -- 100 kg de arroz en Sala de Ventas
(2, 1, 50.000),   -- 50 litros de aceite en Sala de Ventas
(3, 1, 75.000),   -- 75 kg de azúcar en Sala de Ventas
(4, 1, 80.000),   -- 80 litros de leche en Sala de Ventas
(5, 1, 200.000);  -- 200 unidades de pan en Sala de Ventas

-- Stock en otras bodegas
INSERT INTO bodega_producto (producto_id, bodega_id, stock) VALUES 
(1, 2, 500.000),  -- 500 kg de arroz en Bodega General
(2, 2, 200.000),  -- 200 litros de aceite en Bodega General
(3, 2, 300.000),  -- 300 kg de azúcar en Bodega General
(4, 3, 150.000),  -- 150 litros de leche en Bodega Refrigerados
(5, 2, 1000.000); -- 1000 unidades de pan en Bodega General