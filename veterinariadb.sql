-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1:3306
-- Tiempo de generación: 16-11-2025 a las 07:37:56
-- Versión del servidor: 9.1.0
-- Versión de PHP: 8.3.14

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `veterinariadb`
--

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `citas`
--

DROP TABLE IF EXISTS `citas`;
CREATE TABLE IF NOT EXISTS `citas` (
  `IdCita` int NOT NULL AUTO_INCREMENT,
  `IdMascota` int NOT NULL,
  `FechaCita` date NOT NULL,
  `HoraCita` time NOT NULL,
  `Motivo` varchar(200) DEFAULT NULL,
  `Estado` varchar(20) DEFAULT 'Programada',
  PRIMARY KEY (`IdCita`),
  KEY `IdMascota` (`IdMascota`)
) ENGINE=MyISAM AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `citas`
--

INSERT INTO `citas` (`IdCita`, `IdMascota`, `FechaCita`, `HoraCita`, `Motivo`, `Estado`) VALUES
(1, 1, '2024-11-10', '09:00:00', 'Vacunacion', 'Programada'),
(2, 2, '2024-11-10', '10:00:00', 'Chequeo general', 'Programada'),
(3, 3, '2024-11-11', '09:00:00', 'Control de peso', 'Programada'),
(4, 4, '2024-11-15', '11:00:00', 'Vacuna antirabica', 'Completada'),
(5, 5, '2024-11-12', '10:00:00', 'Revision dental', 'Programada'),
(6, 6, '2024-11-12', '14:00:00', 'Desparasitacion', 'Programada'),
(7, 7, '2024-11-13', '09:00:00', 'Corte de uñas', 'Programada'),
(8, 8, '2024-11-13', '15:00:00', 'Baño medicado', 'Programada'),
(9, 9, '2024-11-14', '10:00:00', 'Chequeo general', 'Programada'),
(11, 3, '2025-11-15', '10:52:31', 'pruebas', 'Programada'),
(12, 4, '2025-11-15', '11:05:42', 'limpieza dental', 'Cancelada');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `clientes`
--

DROP TABLE IF EXISTS `clientes`;
CREATE TABLE IF NOT EXISTS `clientes` (
  `IdCliente` int NOT NULL AUTO_INCREMENT,
  `Nombres` varchar(100) NOT NULL,
  `Apellidos` varchar(100) NOT NULL,
  `Telefono` varchar(15) NOT NULL,
  `Email` varchar(100) DEFAULT NULL,
  `Direccion` varchar(200) DEFAULT NULL,
  PRIMARY KEY (`IdCliente`)
) ENGINE=MyISAM AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `clientes`
--

INSERT INTO `clientes` (`IdCliente`, `Nombres`, `Apellidos`, `Telefono`, `Email`, `Direccion`) VALUES
(1, 'Juan Felipe', 'Perez', '7123-4567', 'juan@email.com', 'San Salvador'),
(2, 'Maria', 'Lopez', '7234-5678', 'maria@email.com', 'Santa Tecla'),
(3, 'Pedro', 'Garcia', '7345-6789', 'pedro@email.com', 'Antiguo Cuscatlan'),
(4, 'Ana', 'Rodriguez', '7456-7890', 'ana@email.com', 'San Salvador'),
(5, 'Luis', 'Martinez', '7567-8901', 'luis@email.com', 'Soyapango'),
(6, 'Carmen', 'Hernandez', '7678-9012', 'carmen@email.com', 'Mejicanos'),
(7, 'Roberto', 'Flores', '7789-0123', 'roberto@email.com', 'Apopa'),
(8, 'Sofia', 'Ramirez', '7890-1234', 'sofia@email.com', 'Ilopango'),
(9, 'Diego', 'Castro', '7901-2345', 'diego@email.com', 'San Marcos'),
(10, 'Laura', 'Gomez', '7012-3456', 'laura@email.com', 'Santa Ana');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `compras`
--

DROP TABLE IF EXISTS `compras`;
CREATE TABLE IF NOT EXISTS `compras` (
  `IdCompra` int NOT NULL AUTO_INCREMENT,
  `IdCliente` int NOT NULL,
  `IdProducto` int NOT NULL,
  `Cantidad` int NOT NULL,
  `PrecioUnitario` decimal(10,2) NOT NULL,
  `PrecioTotal` decimal(10,2) NOT NULL,
  `Fecha` date NOT NULL,
  `Total` decimal(10,2) NOT NULL DEFAULT '0.00',
  PRIMARY KEY (`IdCompra`),
  KEY `IdCliente` (`IdCliente`),
  KEY `IdProducto` (`IdProducto`),
  KEY `idx_compra_fecha` (`Fecha`)
) ENGINE=MyISAM AUTO_INCREMENT=18 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `compras`
--

INSERT INTO `compras` (`IdCompra`, `IdCliente`, `IdProducto`, `Cantidad`, `PrecioUnitario`, `PrecioTotal`, `Fecha`, `Total`) VALUES
(17, 1, 0, 0, 0.00, 0.00, '2025-11-16', 69.00),
(16, 1, 7, 2, 35.00, 70.00, '2025-11-16', 95.00),
(15, 1, 3, 1, 25.00, 25.00, '2025-11-16', 95.00),
(14, 1, 2, 2, 12.50, 25.00, '2025-11-16', 25.00);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `detallecompra`
--

DROP TABLE IF EXISTS `detallecompra`;
CREATE TABLE IF NOT EXISTS `detallecompra` (
  `IdDetalle` int NOT NULL AUTO_INCREMENT,
  `IdCompra` int NOT NULL,
  `IdProducto` int NOT NULL,
  `Cantidad` int NOT NULL,
  `PrecioUnitario` decimal(10,2) NOT NULL,
  `Subtotal` decimal(10,2) NOT NULL,
  PRIMARY KEY (`IdDetalle`),
  KEY `IdCompra` (`IdCompra`),
  KEY `IdProducto` (`IdProducto`),
  KEY `idx_detalle_compra` (`IdCompra`),
  KEY `idx_detalle_producto` (`IdProducto`)
) ENGINE=MyISAM AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `detallecompra`
--

INSERT INTO `detallecompra` (`IdDetalle`, `IdCompra`, `IdProducto`, `Cantidad`, `PrecioUnitario`, `Subtotal`) VALUES
(15, 17, 10, 1, 45.00, 45.00),
(14, 17, 1, 3, 8.00, 24.00);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `mascotas`
--

DROP TABLE IF EXISTS `mascotas`;
CREATE TABLE IF NOT EXISTS `mascotas` (
  `IdMascota` int NOT NULL AUTO_INCREMENT,
  `IdCliente` int NOT NULL,
  `NombreMascota` varchar(50) NOT NULL,
  `Especie` varchar(30) NOT NULL,
  `Edad` int DEFAULT NULL,
  PRIMARY KEY (`IdMascota`),
  KEY `IdCliente` (`IdCliente`)
) ENGINE=MyISAM AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `mascotas`
--

INSERT INTO `mascotas` (`IdMascota`, `IdCliente`, `NombreMascota`, `Especie`, `Edad`) VALUES
(1, 1, 'Max', 'Perro', 3),
(2, 1, 'Luna', 'Gato', 2),
(3, 2, 'Rocky', 'Perro', 5),
(4, 3, 'Michi', 'Gato', 1),
(5, 4, 'Bella', 'Perro', 4),
(6, 5, 'Toby', 'Perro', 2),
(7, 6, 'Pelusa', 'Gato', 3),
(8, 7, 'Bobby', 'Perro', 6),
(9, 8, 'Nala', 'Gato', 1),
(10, 9, 'Zeus', 'Perro', 4);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `productos`
--

DROP TABLE IF EXISTS `productos`;
CREATE TABLE IF NOT EXISTS `productos` (
  `IdProducto` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `Descripcion` varchar(200) DEFAULT NULL,
  `Precio` decimal(10,2) NOT NULL,
  PRIMARY KEY (`IdProducto`)
) ENGINE=MyISAM AUTO_INCREMENT=17 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `productos`
--

INSERT INTO `productos` (`IdProducto`, `Nombre`, `Descripcion`, `Precio`) VALUES
(1, 'shampoo antipulgas', 'shampo para perros y gatos anti pulgas', 8.00),
(2, 'Collar antipulgas', 'Collar para perros y gatos con protección antipulgas de larga duración', 12.50),
(3, 'Comida para perros adulto', 'Alimento balanceado para perros adultos, presentación 5kg', 25.00),
(4, 'Comida para gatos adulto', 'Alimento premium para gatos adultos, presentación 2kg', 18.75),
(5, 'Juguete hueso de goma', 'Hueso de goma resistente para perros de todas las razas', 6.80),
(6, 'Arena sanitaria', 'Arena aglomerante para gatos, control de olores, 4kg', 9.90),
(7, 'Vacuna múltiple canina', 'Vacuna múltiple para perros (moquillo, hepatitis, parvovirus)', 35.00),
(8, 'Vacuna múltiple felina', 'Vacuna múltiple para gatos (rinotraqueitis, calicivirus, panleucopenia)', 32.50),
(9, 'Correa ajustable', 'Correa para perros ajustable de 1.5 metros, material resistente', 7.50),
(10, 'Transportadora pequeña', 'Transportadora para mascotas pequeñas, medidas 40x25x30 cm', 45.00),
(11, 'Cepillo para pelo largo', 'Cepillo especial para perros y gatos de pelo largo', 5.25),
(12, 'Desparasitante interno', 'Tabletas desparasitantes para perros y gatos', 8.75),
(13, 'Snacks dentales', 'Snacks para perros que ayudan a la limpieza dental', 10.00),
(14, 'Bebedero automático', 'Bebedero automático para gatos, capacidad 2 litros', 22.00),
(15, 'Cama térmica', 'Cama térmica para mascotas, tamaño mediano', 28.50),
(16, 'Kit de primeros auxilios', 'Kit básico de primeros auxilios para mascotas', 15.00);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `usuarios`
--

DROP TABLE IF EXISTS `usuarios`;
CREATE TABLE IF NOT EXISTS `usuarios` (
  `IdUsuario` int NOT NULL AUTO_INCREMENT,
  `NombreUsuario` varchar(50) NOT NULL,
  `Contrasena` varchar(50) NOT NULL,
  `TipoUsuario` varchar(20) NOT NULL,
  PRIMARY KEY (`IdUsuario`)
) ENGINE=MyISAM AUTO_INCREMENT=19 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `usuarios`
--

INSERT INTO `usuarios` (`IdUsuario`, `NombreUsuario`, `Contrasena`, `TipoUsuario`) VALUES
(1, 'admin', 'admin123', 'Administrador'),
(2, 'vet1', 'vet123', 'Veterinario'),
(3, 'vet2', 'vet123', 'Veterinario'),
(4, 'admin2', 'admin123', 'Administrador'),
(5, 'vet3', 'vet123', 'Veterinario'),
(6, 'vet4', 'vet123', 'Veterinario'),
(7, 'admin3', 'admin123', 'Administrador'),
(8, 'vet5', 'vet123', 'Veterinario'),
(9, 'vet6', 'vet123', 'Veterinario'),
(10, 'admin4', 'admin123', 'Administrador'),
(11, 'admin5', 'admin123', 'Administrador'),
(15, 'Juan', 'Juanvet123', 'Veterinario'),
(18, 'aaaa', 'hola', 'Administrador');
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
