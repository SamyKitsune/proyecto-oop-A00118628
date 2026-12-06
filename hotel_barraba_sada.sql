-- ============================================================
--  HOTEL BARRABA SADA - Script PostgreSQL
--  Antes de ejecutar: CREATE DATABASE hotel_barraba_sada;
--  y conectarse a esa base de datos.
-- ============================================================

-- Limpieza para poder re-ejecutar el script
DROP TABLE IF EXISTS reserva_servicios;
DROP TABLE IF EXISTS reservas;
DROP TABLE IF EXISTS servicios;
DROP TABLE IF EXISTS huespedes;
DROP TABLE IF EXISTS habitaciones;
DROP TABLE IF EXISTS tipos_habitacion;

-- ============================================================
--  1. TABLAS
-- ============================================================

-- Categorías de habitación y su tarifa
CREATE TABLE tipos_habitacion (
    id           INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre       VARCHAR(40)   NOT NULL UNIQUE,
    capacidad    INTEGER       NOT NULL CHECK (capacidad BETWEEN 1 AND 8),
    precio_noche NUMERIC(10,2) NOT NULL CHECK (precio_noche > 0),
    descripcion  VARCHAR(120)
);

-- Habitaciones físicas del hotel
CREATE TABLE habitaciones (
    id      INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    numero  INTEGER     NOT NULL UNIQUE CHECK (numero > 0),
    piso    INTEGER     NOT NULL CHECK (piso BETWEEN 1 AND 10),
    tipo_id INTEGER     NOT NULL REFERENCES tipos_habitacion(id),
    estado  VARCHAR(15) NOT NULL DEFAULT 'Disponible'
            CHECK (estado IN ('Disponible', 'Ocupada', 'Mantenimiento'))
);

-- Clientes del hotel
CREATE TABLE huespedes (
    id       INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre   VARCHAR(50)  NOT NULL,
    apellido VARCHAR(50)  NOT NULL,
    cedula   VARCHAR(20)  NOT NULL UNIQUE,
    email    VARCHAR(100) NOT NULL UNIQUE CHECK (email LIKE '%_@_%'),
    telefono VARCHAR(20)  NOT NULL,
    ciudad   VARCHAR(50)
);

-- Reservas: un huésped reserva una habitación por un rango de fechas
CREATE TABLE reservas (
    id            INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    huesped_id    INTEGER     NOT NULL REFERENCES huespedes(id),
    habitacion_id INTEGER     NOT NULL REFERENCES habitaciones(id),
    fecha_entrada DATE        NOT NULL,
    fecha_salida  DATE        NOT NULL,
    estado        VARCHAR(15) NOT NULL DEFAULT 'Pendiente'
                  CHECK (estado IN ('Pendiente', 'Confirmada', 'Activa', 'Finalizada', 'Cancelada')),
    CHECK (fecha_salida > fecha_entrada)
);

-- Servicios extra que ofrece el hotel
CREATE TABLE servicios (
    id     INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre VARCHAR(50)   NOT NULL UNIQUE,
    precio NUMERIC(10,2) NOT NULL CHECK (precio >= 0)
);

-- Tabla intermedia (muchos a muchos): reservas <-> servicios
CREATE TABLE reserva_servicios (
    reserva_id  INTEGER NOT NULL REFERENCES reservas(id) ON DELETE CASCADE,
    servicio_id INTEGER NOT NULL REFERENCES servicios(id),
    cantidad    INTEGER NOT NULL DEFAULT 1 CHECK (cantidad > 0),
    PRIMARY KEY (reserva_id, servicio_id)
);

-- ============================================================
--  2. DATOS DE PRUEBA
-- ============================================================

INSERT INTO tipos_habitacion (nombre, capacidad, precio_noche, descripcion) VALUES
('Sencilla',           1,  50.00, 'Una cama individual'),
('Doble',              2,  80.00, 'Una cama matrimonial'),
('Triple',             3, 110.00, 'Tres camas individuales'),
('Familiar',           4, 140.00, 'Dos camas matrimoniales'),
('Suite Junior',       2, 160.00, 'Sala pequeña y balcón'),
('Suite Presidencial', 4, 350.00, 'Sala, jacuzzi y terraza'),
('Económica',          1,  35.00, 'Habitación básica sin ventana'),
('Vista al Mar',       2, 200.00, 'Balcón frente al mar');

-- Ninguna habitación usa el tipo 7 (Económica)
INSERT INTO habitaciones (numero, piso, tipo_id, estado) VALUES
(101, 1, 1, 'Disponible'),
(102, 1, 2, 'Ocupada'),
(103, 1, 2, 'Disponible'),
(201, 2, 3, 'Ocupada'),
(202, 2, 4, 'Ocupada'),
(203, 2, 4, 'Mantenimiento'),
(301, 3, 5, 'Disponible'),
(302, 3, 5, 'Disponible'),
(401, 4, 6, 'Disponible'),
(402, 4, 8, 'Disponible');

-- Los huéspedes 8, 9 y 10 aún no tienen reservas
INSERT INTO huespedes (nombre, apellido, cedula, email, telefono, ciudad) VALUES
('Carlos',  'Martínez', '001-0000001-1', 'carlos.martinez@mail.com', '809-555-0101', 'Santo Domingo'),
('Laura',   'Gómez',    '001-0000002-2', 'laura.gomez@mail.com',     '809-555-0102', 'Santiago'),
('Miguel',  'Rodríguez','001-0000003-3', 'miguel.rodriguez@mail.com','809-555-0103', 'Puerto Plata'),
('Ana',     'Pérez',    '001-0000004-4', 'ana.perez@mail.com',       '829-555-0104', 'La Romana'),
('Luis',    'Fernández','001-0000005-5', 'luis.fernandez@mail.com',  '829-555-0105', 'Santo Domingo'),
('Sofía',   'Castillo', '001-0000006-6', 'sofia.castillo@mail.com',  '849-555-0106', 'Santiago'),
('Pedro',   'Almonte',  '001-0000007-7', 'pedro.almonte@mail.com',   '849-555-0107', 'Samaná'),
('Elena',   'Reyes',    '001-0000008-8', 'elena.reyes@mail.com',     '809-555-0108', 'Moca'),
('Javier',  'Santana',  '001-0000009-9', 'javier.santana@mail.com',  '829-555-0109', 'San Cristóbal'),
('Marta',   'Núñez',    '001-0000010-0', 'marta.nunez@mail.com',     '809-555-0110', NULL);

INSERT INTO reservas (huesped_id, habitacion_id, fecha_entrada, fecha_salida, estado) VALUES
(1, 1,  '2026-11-20', '2026-11-23', 'Finalizada'),
(2, 2,  '2026-11-25', '2026-11-30', 'Finalizada'),
(3, 4,  '2026-12-01', '2026-12-07', 'Activa'),
(1, 9,  '2026-12-20', '2026-12-27', 'Confirmada'),
(4, 5,  '2026-12-05', '2026-12-08', 'Activa'),
(5, 7,  '2026-12-24', '2026-12-26', 'Confirmada'),
(6, 10, '2026-12-15', '2026-12-18', 'Cancelada'),
(2, 3,  '2027-01-05', '2027-01-10', 'Pendiente'),
(7, 6,  '2026-11-10', '2026-11-14', 'Finalizada'),
(3, 1,  '2027-01-15', '2027-01-17', 'Pendiente');

INSERT INTO servicios (nombre, precio) VALUES
('Desayuno buffet',     12.00),
('Spa',                 45.00),
('Lavandería',           8.00),
('Traslado aeropuerto', 30.00),
('Cena romántica',      60.00),
('Minibar',             15.00),
('Excursión Isla Saona',85.00),
('Estacionamiento',      5.00);

INSERT INTO reserva_servicios (reserva_id, servicio_id, cantidad) VALUES
(1, 1, 3), (1, 4, 1),
(2, 1, 5), (2, 3, 2),
(3, 1, 6), (3, 2, 2), (3, 5, 1),
(4, 4, 2),
(5, 6, 3), (5, 8, 3),
(6, 5, 1),
(9, 7, 2), (9, 1, 4);

-- ============================================================
--  3. CONSULTAS SELECT
-- ============================================================

-- 1. WHERE + ORDER BY: habitaciones disponibles, de la más alta a la más baja
SELECT numero, piso, estado
FROM habitaciones
WHERE estado = 'Disponible'
ORDER BY piso DESC, numero;

-- 2. INNER JOIN: habitaciones con su tipo y precio
SELECT h.numero, t.nombre AS tipo, t.capacidad, t.precio_noche
FROM habitaciones h
INNER JOIN tipos_habitacion t ON t.id = h.tipo_id
ORDER BY t.precio_noche DESC;

-- 3. GROUP BY: cantidad de habitaciones por estado
SELECT estado, COUNT(*) AS total
FROM habitaciones
GROUP BY estado
ORDER BY total DESC;

-- 4. GROUP BY + HAVING: huéspedes con 2 o más reservas
SELECT hu.nombre, hu.apellido, COUNT(r.id) AS reservas
FROM huespedes hu
INNER JOIN reservas r ON r.huesped_id = hu.id
GROUP BY hu.id, hu.nombre, hu.apellido
HAVING COUNT(r.id) >= 2
ORDER BY reservas DESC;

-- 5. LEFT JOIN: huéspedes que nunca han reservado
SELECT hu.nombre, hu.apellido, hu.ciudad
FROM huespedes hu
LEFT JOIN reservas r ON r.huesped_id = hu.id
WHERE r.id IS NULL
ORDER BY hu.apellido;

-- 6. Subconsulta: tipos de habitación con precio mayor al promedio
SELECT nombre, precio_noche
FROM tipos_habitacion
WHERE precio_noche > (SELECT AVG(precio_noche) FROM tipos_habitacion)
ORDER BY precio_noche DESC;

-- 7. Varios INNER JOIN: detalle de reservas con noches y costo de hospedaje
SELECT r.id,
       hu.nombre || ' ' || hu.apellido                AS huesped,
       h.numero                                       AS habitacion,
       t.nombre                                       AS tipo,
       r.fecha_salida - r.fecha_entrada               AS noches,
       (r.fecha_salida - r.fecha_entrada) * t.precio_noche AS total_hospedaje,
       r.estado
FROM reservas r
INNER JOIN huespedes hu       ON hu.id = r.huesped_id
INNER JOIN habitaciones h     ON h.id  = r.habitacion_id
INNER JOIN tipos_habitacion t ON t.id  = h.tipo_id
ORDER BY r.fecha_entrada;

-- 8. GROUP BY + SUM: ingresos por tipo de habitación (sin canceladas)
SELECT t.nombre AS tipo,
       COUNT(r.id) AS reservas,
       SUM((r.fecha_salida - r.fecha_entrada) * t.precio_noche) AS ingresos
FROM tipos_habitacion t
INNER JOIN habitaciones h ON h.tipo_id = t.id
INNER JOIN reservas r     ON r.habitacion_id = h.id
WHERE r.estado <> 'Cancelada'
GROUP BY t.nombre
ORDER BY ingresos DESC;

-- 9. Tabla intermedia + HAVING: servicios consumidos 3 veces o más
SELECT s.nombre, SUM(rs.cantidad) AS unidades, SUM(rs.cantidad * s.precio) AS monto
FROM servicios s
INNER JOIN reserva_servicios rs ON rs.servicio_id = s.id
GROUP BY s.nombre
HAVING SUM(rs.cantidad) >= 3
ORDER BY unidades DESC;

-- 10. LEFT JOIN: tipos de habitación sin habitaciones asignadas
SELECT t.nombre, t.precio_noche
FROM tipos_habitacion t
LEFT JOIN habitaciones h ON h.tipo_id = t.id
WHERE h.id IS NULL;

-- 11. Subconsulta con IN: huéspedes con alguna reserva cancelada
SELECT nombre, apellido, email
FROM huespedes
WHERE id IN (SELECT huesped_id FROM reservas WHERE estado = 'Cancelada');

-- 12. LEFT JOIN: reservas sin servicios extra
SELECT r.id, r.fecha_entrada, r.estado
FROM reservas r
LEFT JOIN reserva_servicios rs ON rs.reserva_id = r.id
WHERE rs.reserva_id IS NULL
ORDER BY r.id;
