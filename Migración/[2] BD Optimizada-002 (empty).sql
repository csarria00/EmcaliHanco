-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 26-09-2025 a las 11:23:36
-- Versión del servidor: 10.4.28-MariaDB
-- Versión de PHP: 8.2.4

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `db_hancoeppmodel_app__pc_emcali__optimizada`
--

DELIMITER $$
--
-- Funciones
--
CREATE DEFINER=`root`@`localhost` FUNCTION `fn_detectar_discrepancias` (`informe_id` INT) RETURNS TEXT CHARSET utf8mb4 COLLATE utf8mb4_general_ci DETERMINISTIC READS SQL DATA BEGIN
    DECLARE discrepancia TEXT DEFAULT '';
    DECLARE v_ensayo_id INT;
    DECLARE v_elemento_id INT;
    DECLARE v_solicitud_id INT;
    
    -- Obtener IDs relacionados
    SELECT ensayo_id, elemento_id, solicitud_id 
    INTO v_ensayo_id, v_elemento_id, v_solicitud_id
    FROM tbl_informes_ensayos WHERE id = informe_id;
    
    -- 1. DISCREPANCIAS EN EL ELEMENTO/EPP
    IF v_elemento_id IS NOT NULL THEN
        -- Longitud del elemento
        SELECT CONCAT(discrepancia, 
            IF(i.elemento_longitud != COALESCE(ae_longitud.valor, ''), 
               CONCAT('LONGITUD: "', i.elemento_longitud, '" → "', COALESCE(ae_longitud.valor, ''), '"; '), ''))
        INTO discrepancia
        FROM tbl_informes_ensayos i
        LEFT JOIN tbl_elementos e ON i.elemento_id = e.id
        LEFT JOIN tbl_atributos_elemento ae_longitud ON e.id = ae_longitud.elemento_id 
            AND ae_longitud.atributo_tipo_id = (SELECT id FROM tbl_tipos_atributo WHERE nombre = 'longitud')
        WHERE i.id = informe_id;
        
        -- Lote del elemento
        SELECT CONCAT(discrepancia,
            IF(i.elemento_lote != COALESCE(e.lote, ''), 
               CONCAT('LOTE: "', i.elemento_lote, '" → "', COALESCE(e.lote, ''), '"; '), ''))
        INTO discrepancia
        FROM tbl_informes_ensayos i
        LEFT JOIN tbl_elementos e ON i.elemento_id = e.id
        WHERE i.id = informe_id;
        
        -- Marca del elemento
        SELECT CONCAT(discrepancia,
            IF(i.elemento_marca != COALESCE(m.nombre, ''), 
               CONCAT('MARCA: "', i.elemento_marca, '" → "', COALESCE(m.nombre, ''), '"; '), ''))
        INTO discrepancia
        FROM tbl_informes_ensayos i
        LEFT JOIN tbl_elementos e ON i.elemento_id = e.id
        LEFT JOIN tbl_marcas m ON e.marca_id = m.id
        WHERE i.id = informe_id;
        
        -- Atributos específicos por tipo de elemento
        SELECT CONCAT(discrepancia,
            CASE i.elemento_tipo
                WHEN 'Guantes' THEN 
                    IF(i.elemento_longitud != COALESCE(ae_longitud.valor, ''), 
                       CONCAT('LONGITUD_GUANTES: "', i.elemento_longitud, '" → "', COALESCE(ae_longitud.valor, ''), '"; '), '')
                WHEN 'Botas' THEN 
                    IF(i.elemento_atributo_especifico != COALESCE(ae_talla.valor, ''), 
                       CONCAT('TALLA_BOTAS: "', i.elemento_atributo_especifico, '" → "', COALESCE(ae_talla.valor, ''), '"; '), '')
                WHEN 'Mantas' THEN 
                    IF(i.elemento_atributo_especifico != CONCAT(COALESCE(ae_largo.valor, ''), ' x ', COALESCE(ae_ancho.valor, '')), 
                       CONCAT('DIMENSIONES_MANTAS: "', i.elemento_atributo_especifico, '" → "', 
                              CONCAT(COALESCE(ae_largo.valor, ''), ' x ', COALESCE(ae_ancho.valor, '')), '"; '), '')
                WHEN 'Cobertores' THEN 
                    IF(i.elemento_atributo_especifico != CONCAT(COALESCE(ae_diametro.valor, ''), ' x ', COALESCE(ae_longitud.valor, '')), 
                       CONCAT('DIMENSIONES_COBERTORES: "', i.elemento_atributo_especifico, '" → "', 
                              CONCAT(COALESCE(ae_diametro.valor, ''), ' x ', COALESCE(ae_longitud.valor, '')), '"; '), '')
                ELSE ''
            END)
        INTO discrepancia
        FROM tbl_informes_ensayos i
        LEFT JOIN tbl_elementos e ON i.elemento_id = e.id
        LEFT JOIN tbl_atributos_elemento ae_longitud ON e.id = ae_longitud.elemento_id 
            AND ae_longitud.atributo_tipo_id = (SELECT id FROM tbl_tipos_atributo WHERE nombre = 'longitud')
        LEFT JOIN tbl_atributos_elemento ae_talla ON e.id = ae_talla.elemento_id 
            AND ae_talla.atributo_tipo_id = (SELECT id FROM tbl_tipos_atributo WHERE nombre = 'talla')
        LEFT JOIN tbl_atributos_elemento ae_largo ON e.id = ae_largo.elemento_id 
            AND ae_largo.atributo_tipo_id = (SELECT id FROM tbl_tipos_atributo WHERE nombre = 'largo')
        LEFT JOIN tbl_atributos_elemento ae_ancho ON e.id = ae_ancho.elemento_id 
            AND ae_ancho.atributo_tipo_id = (SELECT id FROM tbl_tipos_atributo WHERE nombre = 'ancho')
        LEFT JOIN tbl_atributos_elemento ae_diametro ON e.id = ae_diametro.elemento_id 
            AND ae_diametro.atributo_tipo_id = (SELECT id FROM tbl_tipos_atributo WHERE nombre = 'diametro')
        WHERE i.id = informe_id;
    END IF;
    
    -- 2. DISCREPANCIAS EN EL ENSAYO
    IF v_ensayo_id IS NOT NULL THEN
        -- Resultados del ensayo
        SELECT CONCAT(discrepancia,
            IF(i.ensayo_ra != COALESCE(e.Ra, ''), 
               CONCAT('RESULTADO_A: "', i.ensayo_ra, '" → "', COALESCE(e.Ra, ''), '"; '), ''),
            IF(i.ensayo_rb != COALESCE(e.Rb, ''), 
               CONCAT('RESULTADO_B: "', i.ensayo_rb, '" → "', COALESCE(e.Rb, ''), '"; '), ''),
            IF(i.ensayo_oa != COALESCE(e.Oa, ''), 
               CONCAT('OBSERVACION_A: "', i.ensayo_oa, '" → "', COALESCE(e.Oa, ''), '"; '), ''),
            IF(i.ensayo_ob != COALESCE(e.Ob, ''), 
               CONCAT('OBSERVACION_B: "', i.ensayo_ob, '" → "', COALESCE(e.Ob, ''), '"; '), ''),
            IF(ABS(i.ensayo_ima - COALESCE(e.Ima, 0)) > 0.01, 
               CONCAT('CORRIENTE_MEDIA_A: ', i.ensayo_ima, ' → ', COALESCE(e.Ima, 0), '; '), ''),
            IF(ABS(i.ensayo_imb - COALESCE(e.Imb, 0)) > 0.01, 
               CONCAT('CORRIENTE_MEDIA_B: ', i.ensayo_imb, ' → ', COALESCE(e.Imb, 0), '; '), '')
        )
        INTO discrepancia
        FROM tbl_informes_ensayos i
        LEFT JOIN tbl_ensayos e ON i.ensayo_id = e.id
        WHERE i.id = informe_id;
    END IF;
    
    -- 3. DISCREPANCIAS EN LA EMPRESA
    IF v_elemento_id IS NOT NULL THEN
        SELECT CONCAT(discrepancia,
            IF(i.empresa_razon_social != COALESCE(emp.razonsocial, ''), 
               CONCAT('RAZON_SOCIAL: "', i.empresa_razon_social, '" → "', COALESCE(emp.razonsocial, ''), '"; '), ''),
            IF(i.empresa_nit != COALESCE(emp.nit, ''), 
               CONCAT('NIT: "', i.empresa_nit, '" → "', COALESCE(emp.nit, ''), '"; '), ''),
            IF(i.empresa_direccion != COALESCE(emp.direccion, ''), 
               CONCAT('DIRECCION: "', i.empresa_direccion, '" → "', COALESCE(emp.direccion, ''), '"; '), '')
        )
        INTO discrepancia
        FROM tbl_informes_ensayos i
        LEFT JOIN tbl_elementos el ON i.elemento_id = el.id
        LEFT JOIN tbl_empresas emp ON el.empresa_id = emp.id
        WHERE i.id = informe_id;
    END IF;
    
    -- 4. DISCREPANCIAS EN EL RESPONSABLE
    IF v_elemento_id IS NOT NULL THEN
        SELECT CONCAT(discrepancia,
            IF(i.responsable_nombre != CONCAT(COALESCE(resp.nombres, ''), ' ', COALESCE(resp.apellidos, '')), 
               CONCAT('RESPONSABLE: "', i.responsable_nombre, '" → "', 
                      CONCAT(COALESCE(resp.nombres, ''), ' ', COALESCE(resp.apellidos, '')), '"; '), ''),
            IF(i.responsable_documento != COALESCE(resp.nidentificacion, ''), 
               CONCAT('DOCUMENTO_RESPONSABLE: "', i.responsable_documento, '" → "', 
                      COALESCE(resp.nidentificacion, ''), '"; '), '')
        )
        INTO discrepancia
        FROM tbl_informes_ensayos i
        LEFT JOIN tbl_elementos el ON i.elemento_id = el.id
        LEFT JOIN tbl_personas resp ON el.responsable_id = resp.id
        WHERE i.id = informe_id;
    END IF;
    
    -- 5. VERIFICAR INTEGRIDAD DEL PDF
    SELECT CONCAT(discrepancia,
        IF(i.hash_pdf != '' AND i.ruta_pdf IS NOT NULL AND i.hash_pdf != fn_calcular_hash_archivo(i.ruta_pdf),
           'PDF_MODIFICADO: El archivo PDF ha sido alterado; ', '')
    )
    INTO discrepancia
    FROM tbl_informes_ensayos i
    WHERE i.id = informe_id;
    
    RETURN IF(discrepancia = '', 'SIN_DISCREPANCIAS', discrepancia);
END$$

DELIMITER ;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_atributos_elemento`
--

CREATE TABLE `tbl_atributos_elemento` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `elemento_id` int(11) NOT NULL,
  `atributo_tipo_id` int(11) NOT NULL,
  `valor` varchar(100) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_colores`
--

CREATE TABLE `tbl_colores` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `nombre` varchar(50) NOT NULL,
  `descripcion` varchar(255) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_consultas`
--

CREATE TABLE `tbl_consultas` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `nombre` char(15) DEFAULT NULL,
  `consulta` char(200) DEFAULT NULL,
  `descripcion` varchar(512) DEFAULT NULL,
  `query` varchar(4096) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_elementos`
--

CREATE TABLE `tbl_elementos` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `tipo_elemento_id` int(11) NOT NULL,
  `empresa_id` int(11) NOT NULL,
  `responsable_id` int(11) NOT NULL,
  `norma_id` int(11) NOT NULL,
  `color_id` int(11) DEFAULT NULL,
  `marca_id` int(11) DEFAULT NULL,
  `estado_id` int(11) DEFAULT NULL,
  `codigo` char(20) DEFAULT NULL,
  `lote` char(20) DEFAULT NULL,
  `fabricacion` char(32) DEFAULT NULL,
  `tipo_serial` char(20) DEFAULT NULL,
  `comentario` varchar(500) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_empresas`
--

CREATE TABLE `tbl_empresas` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `codigo` char(20) DEFAULT NULL,
  `empresa` char(50) DEFAULT NULL,
  `razonsocial` char(50) DEFAULT NULL,
  `nit` char(20) DEFAULT NULL,
  `nombres` char(32) DEFAULT NULL,
  `apellidos` char(32) DEFAULT NULL,
  `telefono` char(16) DEFAULT NULL,
  `direccion` char(64) DEFAULT NULL,
  `ciudad` char(64) DEFAULT NULL,
  `departamento` char(64) DEFAULT NULL,
  `pais` char(64) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_ensayos`
--

CREATE TABLE `tbl_ensayos` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `codigo` char(20) DEFAULT NULL,
  `solicitud_id` int(11) DEFAULT NULL,
  `elemento_id` int(11) DEFAULT NULL,
  `estado_id` int(11) DEFAULT NULL,
  `na` int(1) DEFAULT NULL,
  `Ima` float(6,2) DEFAULT NULL,
  `Isda` float(6,2) DEFAULT NULL,
  `Ra` char(32) DEFAULT NULL,
  `Oa` char(100) DEFAULT NULL,
  `nb` int(1) DEFAULT NULL,
  `Imb` float(6,2) DEFAULT NULL,
  `Isdb` float(6,2) DEFAULT NULL,
  `Rb` char(32) DEFAULT NULL,
  `Ob` char(100) DEFAULT NULL,
  `Vm` float(6,2) DEFAULT NULL,
  `Vsd` float(6,2) DEFAULT NULL,
  `Tm` float(6,2) DEFAULT NULL,
  `Tsd` float(6,2) DEFAULT NULL,
  `Hm` float(6,2) DEFAULT NULL,
  `Hsd` float(6,2) DEFAULT NULL,
  `tension_aplicada` float(6,2) DEFAULT NULL,
  `tension_limite` float(6,2) DEFAULT NULL,
  `corriente_limite` float(6,2) DEFAULT NULL,
  `duracion` int(3) DEFAULT NULL,
  `comentario` varchar(500) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_estados_elemento`
--

CREATE TABLE `tbl_estados_elemento` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `nombre` varchar(50) NOT NULL,
  `descripcion` varchar(255) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_estados_ensayo`
--

CREATE TABLE `tbl_estados_ensayo` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `nombre` varchar(50) NOT NULL,
  `descripcion` varchar(255) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_estados_solicitud`
--

CREATE TABLE `tbl_estados_solicitud` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `nombre` varchar(50) NOT NULL,
  `descripcion` varchar(255) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_incertidumbres_ensayo`
--

CREATE TABLE `tbl_incertidumbres_ensayo` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `ensayoid` int(11) DEFAULT NULL,
  `na` int(1) DEFAULT NULL,
  `ia1` float(6,2) DEFAULT NULL,
  `ia2` float(6,2) DEFAULT NULL,
  `ia3` float(6,2) DEFAULT NULL,
  `ia4` float(6,2) DEFAULT NULL,
  `ia5` float(6,2) DEFAULT NULL,
  `ia6` float(6,2) DEFAULT NULL,
  `ia7` float(6,2) DEFAULT NULL,
  `ia8` float(6,2) DEFAULT NULL,
  `ia9` float(6,2) DEFAULT NULL,
  `ia10` float(6,2) DEFAULT NULL,
  `Ima` float(6,2) DEFAULT NULL,
  `Isda` float(6,2) DEFAULT NULL,
  `nb` int(1) DEFAULT NULL,
  `ib1` float(6,2) DEFAULT NULL,
  `ib2` float(6,2) DEFAULT NULL,
  `ib3` float(6,2) DEFAULT NULL,
  `ib4` float(6,2) DEFAULT NULL,
  `ib5` float(6,2) DEFAULT NULL,
  `ib6` float(6,2) DEFAULT NULL,
  `ib7` float(6,2) DEFAULT NULL,
  `ib8` float(6,2) DEFAULT NULL,
  `ib9` float(6,2) DEFAULT NULL,
  `ib10` float(6,2) DEFAULT NULL,
  `Imb` float(6,2) DEFAULT NULL,
  `Isdb` float(6,2) DEFAULT NULL,
  `v1` float(6,2) DEFAULT NULL,
  `v2` float(6,2) DEFAULT NULL,
  `v3` float(6,2) DEFAULT NULL,
  `v4` float(6,2) DEFAULT NULL,
  `v5` float(6,2) DEFAULT NULL,
  `v6` float(6,2) DEFAULT NULL,
  `v7` float(6,2) DEFAULT NULL,
  `v8` float(6,2) DEFAULT NULL,
  `v9` float(6,2) DEFAULT NULL,
  `v10` float(6,2) DEFAULT NULL,
  `Vm` float(6,2) DEFAULT NULL,
  `Vsd` float(6,2) DEFAULT NULL,
  `t1` float(6,2) DEFAULT NULL,
  `t2` float(6,2) DEFAULT NULL,
  `t3` float(6,2) DEFAULT NULL,
  `t4` float(6,2) DEFAULT NULL,
  `t5` float(6,2) DEFAULT NULL,
  `Tm` float(6,2) DEFAULT NULL,
  `Tsd` float(6,2) DEFAULT NULL,
  `h1` float(6,2) DEFAULT NULL,
  `h2` float(6,2) DEFAULT NULL,
  `h3` float(6,2) DEFAULT NULL,
  `h4` float(6,2) DEFAULT NULL,
  `h5` float(6,2) DEFAULT NULL,
  `Hm` float(6,2) DEFAULT NULL,
  `Hsd` float(6,2) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_informes_ensayos`
--

CREATE TABLE `tbl_informes_ensayos` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp(),
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `ensayo_id` int(11) NOT NULL,
  `solicitud_id` int(11) NOT NULL,
  `elemento_id` int(11) NOT NULL,
  `codigo_informe` varchar(50) NOT NULL,
  `fecha_generacion` datetime NOT NULL,
  `ensayo_codigo` varchar(20) NOT NULL,
  `ensayo_fecha` datetime NOT NULL,
  `ensayo_na` int(11) DEFAULT NULL,
  `ensayo_ima` decimal(8,3) DEFAULT NULL,
  `ensayo_isda` decimal(8,3) DEFAULT NULL,
  `ensayo_ra` varchar(10) DEFAULT NULL,
  `ensayo_oa` text DEFAULT NULL,
  `ensayo_nb` int(11) DEFAULT NULL,
  `ensayo_imb` decimal(8,3) DEFAULT NULL,
  `ensayo_isdb` decimal(8,3) DEFAULT NULL,
  `ensayo_rb` varchar(10) DEFAULT NULL,
  `ensayo_ob` text DEFAULT NULL,
  `ensayo_vm` decimal(8,3) DEFAULT NULL,
  `ensayo_vsd` decimal(8,3) DEFAULT NULL,
  `ensayo_tm` decimal(8,3) DEFAULT NULL,
  `ensayo_tsd` decimal(8,3) DEFAULT NULL,
  `ensayo_hm` decimal(8,3) DEFAULT NULL,
  `ensayo_hsd` decimal(8,3) DEFAULT NULL,
  `ensayo_tension_aplicada` decimal(8,3) DEFAULT NULL,
  `ensayo_tension_limite` decimal(8,3) DEFAULT NULL,
  `ensayo_corriente_limite` decimal(8,3) DEFAULT NULL,
  `ensayo_duracion` int(11) DEFAULT NULL,
  `elemento_codigo` varchar(20) NOT NULL,
  `elemento_tipo` varchar(50) NOT NULL,
  `elemento_clase` varchar(10) NOT NULL,
  `elemento_tension` varchar(10) NOT NULL,
  `elemento_marca` varchar(50) DEFAULT NULL,
  `elemento_lote` varchar(20) DEFAULT NULL,
  `elemento_longitud` varchar(50) DEFAULT NULL,
  `elemento_atributo_especifico` varchar(100) DEFAULT NULL,
  `empresa_codigo` varchar(20) NOT NULL,
  `empresa_razon_social` varchar(100) NOT NULL,
  `empresa_nit` varchar(20) NOT NULL,
  `empresa_direccion` varchar(200) DEFAULT NULL,
  `empresa_ciudad` varchar(50) DEFAULT NULL,
  `empresa_departamento` varchar(50) DEFAULT NULL,
  `empresa_pais` varchar(50) DEFAULT NULL,
  `responsable_codigo` varchar(20) NOT NULL,
  `responsable_nombre` varchar(100) NOT NULL,
  `responsable_documento` varchar(20) NOT NULL,
  `responsable_email` varchar(100) DEFAULT NULL,
  `responsable_telefono` varchar(20) DEFAULT NULL,
  `aprobacion` enum('APROBADO','NO APROBADO','PENDIENTE') DEFAULT 'NO APROBADO',
  `comentario_adicional` text DEFAULT NULL,
  `ruta_pdf` varchar(500) DEFAULT NULL,
  `ruta_excel` varchar(500) DEFAULT NULL,
  `hash_pdf` varchar(64) DEFAULT NULL,
  `datos_completos_json` longtext NOT NULL,
  `usuario_genera_id` int(11) DEFAULT NULL,
  `usuario_aprueba_id` int(11) DEFAULT NULL,
  `fecha_aprobacion` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_informes_generados`
--

CREATE TABLE `tbl_informes_generados` (
  `id` int(11) NOT NULL,
  `solicitud_id` int(11) NOT NULL,
  `elemento_id` int(11) NOT NULL,
  `ruta_pdf` varchar(255) NOT NULL,
  `datos_json` text NOT NULL,
  `hash_archivo` varchar(64) NOT NULL,
  `fecha_generacion` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_marcas`
--

CREATE TABLE `tbl_marcas` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `nombre` varchar(50) NOT NULL,
  `descripcion` varchar(255) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_normas`
--

CREATE TABLE `tbl_normas` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `clase` char(2) NOT NULL,
  `tension` char(5) NOT NULL,
  `l280` char(5) DEFAULT NULL,
  `l360` char(5) DEFAULT NULL,
  `l410` char(5) DEFAULT NULL,
  `l460` char(5) DEFAULT NULL,
  `descripcion` varchar(255) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_perfiles_usuario`
--

CREATE TABLE `tbl_perfiles_usuario` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `nombre` varchar(50) NOT NULL,
  `descripcion` varchar(255) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_personas`
--

CREATE TABLE `tbl_personas` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `empresa_id` int(11) DEFAULT NULL,
  `codigo` char(20) DEFAULT NULL,
  `nombres` char(32) DEFAULT NULL,
  `apellidos` char(32) DEFAULT NULL,
  `nidentificacion` char(20) DEFAULT NULL,
  `cargo` char(32) DEFAULT NULL,
  `email` char(96) DEFAULT NULL,
  `telefono` char(20) DEFAULT NULL,
  `celular` char(20) DEFAULT NULL,
  `ciudad` char(64) DEFAULT NULL,
  `departamento` char(64) DEFAULT NULL,
  `pais` char(64) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_sensores`
--

CREATE TABLE `tbl_sensores` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `temperatura1` float(6,2) DEFAULT NULL,
  `humedad1` float(6,2) DEFAULT NULL,
  `temperatura2` float(6,2) DEFAULT NULL,
  `humedad2` float(6,2) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_solicitudes`
--

CREATE TABLE `tbl_solicitudes` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `codigo` char(20) DEFAULT NULL,
  `ingreso` datetime(1) DEFAULT NULL,
  `elemento_id` int(11) DEFAULT NULL,
  `responsable_id` int(11) DEFAULT NULL,
  `funcionario_id` int(11) DEFAULT NULL,
  `estado_id` int(11) DEFAULT NULL,
  `comentario` varchar(500) DEFAULT NULL,
  `grupo` char(60) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_tipos_atributo`
--

CREATE TABLE `tbl_tipos_atributo` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `tipo_elemento_id` int(11) NOT NULL,
  `nombre` varchar(50) NOT NULL,
  `descripcion` varchar(255) DEFAULT NULL,
  `tipo_dato` enum('texto','numero','decimal','fecha') DEFAULT 'texto',
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_tipos_elemento`
--

CREATE TABLE `tbl_tipos_elemento` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `nombre` varchar(50) NOT NULL,
  `descripcion` varchar(255) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tbl_usuarios`
--

CREATE TABLE `tbl_usuarios` (
  `id` int(11) NOT NULL,
  `active` int(1) NOT NULL DEFAULT 1,
  `fupdated` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `perfil_id` int(11) DEFAULT NULL,
  `persona_id` int(11) DEFAULT NULL,
  `username` char(20) DEFAULT NULL,
  `password` char(60) DEFAULT NULL,
  `actToken` char(32) DEFAULT NULL,
  `rstToken` char(32) DEFAULT NULL,
  `verified` datetime(1) DEFAULT NULL,
  `hash` char(60) DEFAULT NULL,
  `fcreated` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_botas`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_botas` (
`ID` int(11)
,`ÚLTIMA ACTUALIZACIÓN` varchar(24)
,`CÓDIGO` char(20)
,`EMPRESA_ID` int(11)
,`EMPRESA` char(50)
,`RESPONSABLE_ID` int(11)
,`RESPONSABLE` varchar(65)
,`NORMA_ID` int(11)
,`CLASE` char(2)
,`TENSIÓN` char(5)
,`CORRIENTE` varchar(5)
,`COLOR_ID` int(11)
,`COLOR` varchar(50)
,`MARCA_ID` int(11)
,`MARCA` varchar(50)
,`ESTADO_ID` int(11)
,`ESTADO` varchar(50)
,`LOTE` char(20)
,`FABRICACIÓN` char(32)
,`TALLA` varchar(100)
,`ESPECIMEN` varchar(100)
,`IMPEDANCIA` varchar(100)
,`MATERIAL` varchar(100)
,`TIPO_SERIAL` char(20)
,`OBSERVACIONES` varchar(500)
,`FECHA DE CREACIÓN` varchar(24)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_cobertores`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_cobertores` (
`ID` int(11)
,`ÚLTIMA ACTUALIZACIÓN` varchar(24)
,`CÓDIGO` char(20)
,`EMPRESA_ID` int(11)
,`EMPRESA` char(50)
,`RESPONSABLE_ID` int(11)
,`RESPONSABLE` varchar(65)
,`NORMA_ID` int(11)
,`CLASE` char(2)
,`TENSIÓN` char(5)
,`CORRIENTE` varchar(5)
,`COLOR_ID` int(11)
,`COLOR` varchar(50)
,`MARCA_ID` int(11)
,`MARCA` varchar(50)
,`ESTADO_ID` int(11)
,`ESTADO` varchar(50)
,`LOTE` char(20)
,`FABRICACIÓN` char(32)
,`DIÁMETRO` varchar(100)
,`LONGITUD` varchar(100)
,`PESO` varchar(100)
,`ESTREMO` varchar(100)
,`ESTILO` varchar(100)
,`EMPALME` varchar(100)
,`MATERIAL` varchar(100)
,`TIPO_SERIAL` char(20)
,`OBSERVACIONES` varchar(500)
,`FECHA DE CREACIÓN` varchar(24)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_empresas`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_empresas` (
`ID` int(11)
,`ÚLTIMA ACTUALIZACIÓN` varchar(24)
,`CÓDIGO` char(20)
,`EMPRESA` char(50)
,`RAZÓN SOCIAL` char(50)
,`NIT` char(20)
,`NOMBRES` char(32)
,`APELLIDOS` char(32)
,`TELÉFONO` char(16)
,`DIRECCIÓN` char(64)
,`CIUDAD` char(64)
,`DEPARTAMENTO` char(64)
,`PAÍS` char(64)
,`FECHA DE CREACIÓN` varchar(24)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_ensayos`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_ensayos` (
`ID` int(11)
,`ÚLTIMA ACTUALIZACIÓN` varchar(24)
,`CÓDIGO DEL ENSAYO` char(20)
,`ID DE LA SOLICITUD` int(11)
,`CÓDIGO DE LA SOLICITUD` char(20)
,`ID DEL ESTADO DEL ENSAYO` int(11)
,`ESTADO DEL ENSAYO` varchar(50)
,`ID DEL ELEMENTO` int(11)
,`CÓDIGO DEL ELEMENTO` char(20)
,`CLASE DEL ELEMENTO` char(2)
,`TENSIÓN DEL ELEMENTO` char(5)
,`TIPO_ELEMENTO_ID` int(11)
,`TIPO_ELEMENTO` varchar(50)
,`ATRIBUTO ESPECÍFICO` varchar(203)
,`CORRIENTE DE FALLA` varchar(5)
,`POSICIÓN NODO A` int(1)
,`CORRIENTE NODO A` float(6,2)
,`ISD. CORRIENTE NODO A` float(6,2)
,`RESULTADO NODO A` char(32)
,`OBSERVACIÓN NODO A` char(100)
,`POSICIÓN NODO B` int(1)
,`CORRIENTE NODO B` float(6,2)
,`ISD. CORRIENTE NODO B` float(6,2)
,`RESULTADO NODO B` char(32)
,`OBSERVACIÓN NODO B` char(100)
,`TENSIÓN` float(6,2)
,`ISD. TENSIÓN` float(6,2)
,`TEMPERATURA` float(6,2)
,`ISD. TEMPERATURA` float(6,2)
,`HUMEDAD` float(6,2)
,`ISD. HUMEDAD` float(6,2)
,`TENSIÓN APLICADA` float(6,2)
,`TENSIÓN LÍMITE` float(6,2)
,`CORRIENTE LÍMITE` float(6,2)
,`DURACIÓN` int(3)
,`COMENTARIO` varchar(500)
,`FECHA DE CREACIÓN` varchar(24)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_epr_informes`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_epr_informes` (
`ID_INFORME` int(11)
,`CODIGO_INFORME` varchar(50)
,`FECHA_GENERACION` datetime
,`APROBACION` enum('APROBADO','NO APROBADO','PENDIENTE')
,`COMENTARIO_ADICIONAL` text
,`CODIGO_ENSAYO` varchar(20)
,`FECHA_ENSAYO` datetime
,`NODO_A` int(11)
,`CORRIENTE_MEDIA_A` decimal(8,3)
,`INCERTIDUMBRE_A` decimal(8,3)
,`RESULTADO_A` varchar(10)
,`OBSERVACION_A` text
,`NODO_B` int(11)
,`CORRIENTE_MEDIA_B` decimal(8,3)
,`INCERTIDUMBRE_B` decimal(8,3)
,`RESULTADO_B` varchar(10)
,`OBSERVACION_B` text
,`TENSION_MEDIA` decimal(8,3)
,`INCERTIDUMBRE_TENSION` decimal(8,3)
,`TEMPERATURA_MEDIA` decimal(8,3)
,`INCERTIDUMBRE_TEMPERATURA` decimal(8,3)
,`HUMEDAD_MEDIA` decimal(8,3)
,`INCERTIDUMBRE_HUMEDAD` decimal(8,3)
,`TENSION_APLICADA` decimal(8,3)
,`TENSION_LIMITE` decimal(8,3)
,`CORRIENTE_LIMITE` decimal(8,3)
,`DURACION` int(11)
,`CODIGO_ELEMENTO` varchar(20)
,`TIPO_ELEMENTO` varchar(50)
,`CLASE_ELEMENTO` varchar(10)
,`TENSION_ELEMENTO` varchar(10)
,`MARCA_ELEMENTO` varchar(50)
,`LOTE_ELEMENTO` varchar(20)
,`LONGITUD_ELEMENTO` varchar(50)
,`ATRIBUTO_ESPECIFICO` varchar(100)
,`RAZON_SOCIAL_EMPRESA` varchar(100)
,`NIT_EMPRESA` varchar(20)
,`DIRECCION_EMPRESA` varchar(200)
,`CIUDAD_EMPRESA` varchar(50)
,`DEPARTAMENTO_EMPRESA` varchar(50)
,`PAIS_EMPRESA` varchar(50)
,`NOMBRE_RESPONSABLE` varchar(100)
,`DOCUMENTO_RESPONSABLE` varchar(20)
,`EMAIL_RESPONSABLE` varchar(100)
,`TELEFONO_RESPONSABLE` varchar(20)
,`RUTA_PDF` varchar(500)
,`USUARIO_APRUEBA_ID` int(11)
,`FECHA_APROBACION` datetime
,`ACTIVO` int(1)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_guantes`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_guantes` (
`ID` int(11)
,`ÚLTIMA ACTUALIZACIÓN` varchar(24)
,`CÓDIGO` char(20)
,`EMPRESA_ID` int(11)
,`EMPRESA` char(50)
,`RESPONSABLE_ID` int(11)
,`RESPONSABLE` varchar(65)
,`NORMA_ID` int(11)
,`CLASE` char(2)
,`TENSIÓN` char(5)
,`CORRIENTE` varchar(5)
,`COLOR_ID` int(11)
,`COLOR` varchar(50)
,`MARCA_ID` int(11)
,`MARCA` varchar(50)
,`ESTADO_ID` int(11)
,`ESTADO` varchar(50)
,`LOTE` char(20)
,`FABRICACIÓN` char(32)
,`LONGITUD` varchar(100)
,`TALLA` varchar(100)
,`CONTORNO` varchar(100)
,`TIPO_SERIAL` char(20)
,`OBSERVACIONES` varchar(500)
,`FECHA DE CREACIÓN` varchar(24)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_mantas`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_mantas` (
`ID` int(11)
,`ÚLTIMA ACTUALIZACIÓN` varchar(24)
,`CÓDIGO` char(20)
,`EMPRESA_ID` int(11)
,`EMPRESA` char(50)
,`RESPONSABLE_ID` int(11)
,`RESPONSABLE` varchar(65)
,`NORMA_ID` int(11)
,`CLASE` char(2)
,`TENSIÓN` char(5)
,`CORRIENTE` varchar(5)
,`COLOR_ID` int(11)
,`COLOR` varchar(50)
,`MARCA_ID` int(11)
,`MARCA` varchar(50)
,`ESTADO_ID` int(11)
,`ESTADO` varchar(50)
,`LOTE` char(20)
,`FABRICACIÓN` char(32)
,`LARGO` varchar(100)
,`ANCHO` varchar(100)
,`SEPARACIÓN` varchar(100)
,`FORMA` varchar(100)
,`ESPESOR` varchar(100)
,`ESTILO` varchar(100)
,`ELONGACIÓN` varchar(100)
,`CALIBRE` varchar(100)
,`TIPO_SERIAL` char(20)
,`OBSERVACIONES` varchar(500)
,`FECHA DE CREACIÓN` varchar(24)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_normas`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_normas` (
`ID` int(11)
,`ÚLTIMA ACTUALIZACIÓN` varchar(24)
,`CLASE` char(2)
,`COLOR` varchar(8)
,`TENSIÓN` char(5)
,`L280` varchar(5)
,`L360` varchar(5)
,`L410` varchar(5)
,`L460` varchar(5)
,`FECHA DE CREACIÓN` varchar(24)
,`ACTIVO` varchar(2)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_personas`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_personas` (
`ID` int(11)
,`ÚLTIMA ACTUALIZACIÓN` varchar(24)
,`EMPRESA` char(50)
,`CÓDIGO` char(20)
,`NOMBRES` char(32)
,`APELLIDOS` char(32)
,`DOCUMENTO` char(20)
,`CARGO` char(32)
,`CORREO ELECTRÓNICO` char(96)
,`TELÉFONO` char(20)
,`CELULAR` char(20)
,`CIUDAD` char(64)
,`DEPARTAMENTO` char(64)
,`PAÍS` char(64)
,`FECHA DE CREACIÓN` varchar(24)
,`EMPRESA_ID` int(11)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_sensores`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_sensores` (
`ID` int(11)
,`FECHA CREACIÓN` varchar(24)
,`TEMPERATURA 1 (°C)` float(6,2)
,`HUMEDAD 1 (%)` float(6,2)
,`TEMPERATURA 2 (°C)` float(6,2)
,`HUMEDAD 2 (%)` float(6,2)
,`ÚLTIMA ACTUALIZACIÓN` varchar(24)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_solicitudes`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_solicitudes` (
`ID` int(11)
,`ÚLTIMA ACTUALIZACIÓN` varchar(24)
,`CÓDIGO SOLICITUD` char(20)
,`FECHA INGRESO` varchar(24)
,`CÓDIGO DEL ELEMENTO` char(20)
,`CLASE DEL ELEMENTO` char(2)
,`TENSIÓN DEL ELEMENTO` char(5)
,`TIPO_ELEMENTO_ID` int(11)
,`TIPO_ELEMENTO` varchar(50)
,`ATRIBUTOS` varchar(203)
,`CORRIENTE DE FALLA` varchar(5)
,`CÓDIGO DEL RESPONSABLE` char(20)
,`CÓDIGO DE FUNCIONARIO` char(20)
,`ESTADO DE LA SOLICITUD` varchar(50)
,`OBSERVACIONES` varchar(500)
,`GRUPO` char(60)
,`FECHA DE CREACIÓN` varchar(24)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_spg_informes`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_spg_informes` (
`ID_SOLICITUD` int(11)
,`CODIGO_SOLICITUD` char(20)
,`FECHA_INGRESO` varchar(24)
,`ULTIMA_ACTUALIZACION` varchar(24)
,`OBSERVACIONES` varchar(500)
,`GRUPO_SOLICITUD` char(60)
,`ID_ELEMENTO` int(11)
,`CODIGO_ELEMENTO` char(20)
,`TIPO_ELEMENTO` varchar(50)
,`CLASE_ELEMENTO` char(2)
,`TENSION_ELEMENTO` char(5)
,`MARCA_ELEMENTO` varchar(50)
,`ESTADO_ELEMENTO` varchar(50)
,`LONGITUD` varchar(100)
,`TALLA` varchar(100)
,`LARGO` varchar(100)
,`ANCHO` varchar(100)
,`DIAMETRO` varchar(100)
,`ID_FUNCIONARIO` int(11)
,`CODIGO_FUNCIONARIO` char(20)
,`NOMBRE_FUNCIONARIO` varchar(65)
,`DOCUMENTO_FUNCIONARIO` char(20)
,`CARGO_FUNCIONARIO` char(32)
,`TELEFONO_FUNCIONARIO` char(20)
,`CELULAR_FUNCIONARIO` char(20)
,`EMAIL_FUNCIONARIO` char(96)
,`ID_EMPRESA` int(11)
,`CODIGO_EMPRESA` char(20)
,`NOMBRE_EMPRESA` char(50)
,`NIT_EMPRESA` char(20)
,`DIRECCION_EMPRESA` char(64)
,`CIUDAD_EMPRESA` char(64)
,`DEPARTAMENTO_EMPRESA` char(64)
,`PAIS_EMPRESA` char(64)
,`FECHA_CREACION` varchar(24)
,`ACTIVO` int(1)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vw_usuarios`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vw_usuarios` (
`ID` int(11)
,`ÚLTIMA ACTUALIZACIÓN` varchar(24)
,`PERFIL DE USUARIO` varchar(50)
,`CÓDIGO DE LA PERSONA` char(20)
,`NOMBRE DEL USUARIO` char(20)
,`FECHA DE CREACIÓN` varchar(24)
,`ACTIVO` int(1)
,`PERFIL_ID` int(11)
,`PERSONA_ID` int(11)
);

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_botas`
--
DROP TABLE IF EXISTS `vw_botas`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_botas`  AS SELECT `e`.`id` AS `ID`, date_format(`e`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ÚLTIMA ACTUALIZACIÓN`, `e`.`codigo` AS `CÓDIGO`, `e`.`empresa_id` AS `EMPRESA_ID`, `emp`.`empresa` AS `EMPRESA`, `e`.`responsable_id` AS `RESPONSABLE_ID`, concat(`res`.`nombres`,' ',`res`.`apellidos`) AS `RESPONSABLE`, `e`.`norma_id` AS `NORMA_ID`, `n`.`clase` AS `CLASE`, `n`.`tension` AS `TENSIÓN`, CASE WHEN `n`.`l460` is not null THEN `n`.`l460` WHEN `n`.`l410` is not null THEN `n`.`l410` WHEN `n`.`l360` is not null THEN `n`.`l360` WHEN `n`.`l280` is not null THEN `n`.`l280` ELSE 'NA' END AS `CORRIENTE`, `e`.`color_id` AS `COLOR_ID`, `c`.`nombre` AS `COLOR`, `e`.`marca_id` AS `MARCA_ID`, `m`.`nombre` AS `MARCA`, `e`.`estado_id` AS `ESTADO_ID`, `ee`.`nombre` AS `ESTADO`, `e`.`lote` AS `LOTE`, `e`.`fabricacion` AS `FABRICACIÓN`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'talla' limit 1) AS `TALLA`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'especimen' limit 1) AS `ESPECIMEN`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'impedancia' limit 1) AS `IMPEDANCIA`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'material' limit 1) AS `MATERIAL`, `e`.`tipo_serial` AS `TIPO_SERIAL`, `e`.`comentario` AS `OBSERVACIONES`, date_format(`e`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA DE CREACIÓN` FROM (((((((`db_hancoeppmodel_app__pc_emcali__export`.`tbl_elementos` `e` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_elemento` `te` on(`e`.`tipo_elemento_id` = `te`.`id` and `te`.`nombre` = 'Botas')) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas` `emp` on(`e`.`empresa_id` = `emp`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_personas` `res` on(`e`.`responsable_id` = `res`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_normas` `n` on(`e`.`norma_id` = `n`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_colores` `c` on(`e`.`color_id` = `c`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_marcas` `m` on(`e`.`marca_id` = `m`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_estados_elemento` `ee` on(`e`.`estado_id` = `ee`.`id`)) GROUP BY `e`.`id`, `emp`.`id`, `res`.`id`, `n`.`id`, `c`.`id`, `m`.`id`, `ee`.`id` ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_cobertores`
--
DROP TABLE IF EXISTS `vw_cobertores`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_cobertores`  AS SELECT `e`.`id` AS `ID`, date_format(`e`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ÚLTIMA ACTUALIZACIÓN`, `e`.`codigo` AS `CÓDIGO`, `e`.`empresa_id` AS `EMPRESA_ID`, `emp`.`empresa` AS `EMPRESA`, `e`.`responsable_id` AS `RESPONSABLE_ID`, concat(`res`.`nombres`,' ',`res`.`apellidos`) AS `RESPONSABLE`, `e`.`norma_id` AS `NORMA_ID`, `n`.`clase` AS `CLASE`, `n`.`tension` AS `TENSIÓN`, CASE WHEN `n`.`l460` is not null THEN `n`.`l460` WHEN `n`.`l410` is not null THEN `n`.`l410` WHEN `n`.`l360` is not null THEN `n`.`l360` WHEN `n`.`l280` is not null THEN `n`.`l280` ELSE 'NA' END AS `CORRIENTE`, `e`.`color_id` AS `COLOR_ID`, `c`.`nombre` AS `COLOR`, `e`.`marca_id` AS `MARCA_ID`, `m`.`nombre` AS `MARCA`, `e`.`estado_id` AS `ESTADO_ID`, `ee`.`nombre` AS `ESTADO`, `e`.`lote` AS `LOTE`, `e`.`fabricacion` AS `FABRICACIÓN`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'diametro' limit 1) AS `DIÁMETRO`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'longitud' limit 1) AS `LONGITUD`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'peso' limit 1) AS `PESO`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'estremo' limit 1) AS `ESTREMO`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'estilo' limit 1) AS `ESTILO`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'empalme' limit 1) AS `EMPALME`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'material' limit 1) AS `MATERIAL`, `e`.`tipo_serial` AS `TIPO_SERIAL`, `e`.`comentario` AS `OBSERVACIONES`, date_format(`e`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA DE CREACIÓN` FROM (((((((`db_hancoeppmodel_app__pc_emcali__export`.`tbl_elementos` `e` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_elemento` `te` on(`e`.`tipo_elemento_id` = `te`.`id` and `te`.`nombre` = 'Cobertores')) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas` `emp` on(`e`.`empresa_id` = `emp`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_personas` `res` on(`e`.`responsable_id` = `res`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_normas` `n` on(`e`.`norma_id` = `n`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_colores` `c` on(`e`.`color_id` = `c`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_marcas` `m` on(`e`.`marca_id` = `m`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_estados_elemento` `ee` on(`e`.`estado_id` = `ee`.`id`)) GROUP BY `e`.`id`, `emp`.`id`, `res`.`id`, `n`.`id`, `c`.`id`, `m`.`id`, `ee`.`id` ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_empresas`
--
DROP TABLE IF EXISTS `vw_empresas`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_empresas`  AS SELECT `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`id` AS `ID`, date_format(`db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ÚLTIMA ACTUALIZACIÓN`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`codigo` AS `CÓDIGO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`empresa` AS `EMPRESA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`razonsocial` AS `RAZÓN SOCIAL`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`nit` AS `NIT`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`nombres` AS `NOMBRES`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`apellidos` AS `APELLIDOS`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`telefono` AS `TELÉFONO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`direccion` AS `DIRECCIÓN`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`ciudad` AS `CIUDAD`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`departamento` AS `DEPARTAMENTO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`pais` AS `PAÍS`, date_format(`db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA DE CREACIÓN` FROM `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas` WHERE `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas`.`active` = 1 ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_ensayos`
--
DROP TABLE IF EXISTS `vw_ensayos`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_ensayos`  AS SELECT `e`.`id` AS `ID`, date_format(`e`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ÚLTIMA ACTUALIZACIÓN`, `e`.`codigo` AS `CÓDIGO DEL ENSAYO`, `e`.`solicitud_id` AS `ID DE LA SOLICITUD`, `s`.`codigo` AS `CÓDIGO DE LA SOLICITUD`, `e`.`estado_id` AS `ID DEL ESTADO DEL ENSAYO`, `ee`.`nombre` AS `ESTADO DEL ENSAYO`, `el`.`id` AS `ID DEL ELEMENTO`, `el`.`codigo` AS `CÓDIGO DEL ELEMENTO`, `n`.`clase` AS `CLASE DEL ELEMENTO`, `n`.`tension` AS `TENSIÓN DEL ELEMENTO`, `te`.`id` AS `TIPO_ELEMENTO_ID`, `te`.`nombre` AS `TIPO_ELEMENTO`, CASE WHEN `te`.`nombre` = 'Guantes' THEN (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `el`.`id` and `ta`.`nombre` = 'longitud') WHEN `te`.`nombre` = 'Mantas' THEN concat((select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `el`.`id` and `ta`.`nombre` = 'largo'),' x ',(select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `el`.`id` and `ta`.`nombre` = 'ancho')) WHEN `te`.`nombre` = 'Botas' THEN (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `el`.`id` and `ta`.`nombre` = 'talla') WHEN `te`.`nombre` = 'Cobertores' THEN concat((select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `el`.`id` and `ta`.`nombre` = 'diametro'),' x ',(select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `el`.`id` and `ta`.`nombre` = 'longitud')) END AS `ATRIBUTO ESPECÍFICO`, CASE WHEN `n`.`l460` is not null THEN `n`.`l460` WHEN `n`.`l410` is not null THEN `n`.`l410` WHEN `n`.`l360` is not null THEN `n`.`l360` WHEN `n`.`l280` is not null THEN `n`.`l280` ELSE 'NA' END AS `CORRIENTE DE FALLA`, `e`.`na` AS `POSICIÓN NODO A`, `e`.`Ima` AS `CORRIENTE NODO A`, `e`.`Isda` AS `ISD. CORRIENTE NODO A`, `e`.`Ra` AS `RESULTADO NODO A`, `e`.`Oa` AS `OBSERVACIÓN NODO A`, `e`.`nb` AS `POSICIÓN NODO B`, `e`.`Imb` AS `CORRIENTE NODO B`, `e`.`Isdb` AS `ISD. CORRIENTE NODO B`, `e`.`Rb` AS `RESULTADO NODO B`, `e`.`Ob` AS `OBSERVACIÓN NODO B`, `e`.`Vm` AS `TENSIÓN`, `e`.`Vsd` AS `ISD. TENSIÓN`, `e`.`Tm` AS `TEMPERATURA`, `e`.`Tsd` AS `ISD. TEMPERATURA`, `e`.`Hm` AS `HUMEDAD`, `e`.`Hsd` AS `ISD. HUMEDAD`, `e`.`tension_aplicada` AS `TENSIÓN APLICADA`, `e`.`tension_limite` AS `TENSIÓN LÍMITE`, `e`.`corriente_limite` AS `CORRIENTE LÍMITE`, `e`.`duracion` AS `DURACIÓN`, `e`.`comentario` AS `COMENTARIO`, date_format(`e`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA DE CREACIÓN` FROM (((((`db_hancoeppmodel_app__pc_emcali__export`.`tbl_ensayos` `e` left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_solicitudes` `s` on(`e`.`solicitud_id` = `s`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_elementos` `el` on(`e`.`elemento_id` = `el`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_elemento` `te` on(`el`.`tipo_elemento_id` = `te`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_normas` `n` on(`el`.`norma_id` = `n`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_estados_ensayo` `ee` on(`e`.`estado_id` = `ee`.`id`)) WHERE `e`.`active` = 1 ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_epr_informes`
--
DROP TABLE IF EXISTS `vw_epr_informes`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_epr_informes`  AS SELECT `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`id` AS `ID_INFORME`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`codigo_informe` AS `CODIGO_INFORME`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`fecha_generacion` AS `FECHA_GENERACION`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`aprobacion` AS `APROBACION`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`comentario_adicional` AS `COMENTARIO_ADICIONAL`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_codigo` AS `CODIGO_ENSAYO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_fecha` AS `FECHA_ENSAYO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_na` AS `NODO_A`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_ima` AS `CORRIENTE_MEDIA_A`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_isda` AS `INCERTIDUMBRE_A`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_ra` AS `RESULTADO_A`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_oa` AS `OBSERVACION_A`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_nb` AS `NODO_B`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_imb` AS `CORRIENTE_MEDIA_B`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_isdb` AS `INCERTIDUMBRE_B`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_rb` AS `RESULTADO_B`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_ob` AS `OBSERVACION_B`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_vm` AS `TENSION_MEDIA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_vsd` AS `INCERTIDUMBRE_TENSION`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_tm` AS `TEMPERATURA_MEDIA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_tsd` AS `INCERTIDUMBRE_TEMPERATURA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_hm` AS `HUMEDAD_MEDIA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_hsd` AS `INCERTIDUMBRE_HUMEDAD`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_tension_aplicada` AS `TENSION_APLICADA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_tension_limite` AS `TENSION_LIMITE`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_corriente_limite` AS `CORRIENTE_LIMITE`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ensayo_duracion` AS `DURACION`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`elemento_codigo` AS `CODIGO_ELEMENTO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`elemento_tipo` AS `TIPO_ELEMENTO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`elemento_clase` AS `CLASE_ELEMENTO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`elemento_tension` AS `TENSION_ELEMENTO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`elemento_marca` AS `MARCA_ELEMENTO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`elemento_lote` AS `LOTE_ELEMENTO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`elemento_longitud` AS `LONGITUD_ELEMENTO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`elemento_atributo_especifico` AS `ATRIBUTO_ESPECIFICO`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`empresa_razon_social` AS `RAZON_SOCIAL_EMPRESA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`empresa_nit` AS `NIT_EMPRESA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`empresa_direccion` AS `DIRECCION_EMPRESA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`empresa_ciudad` AS `CIUDAD_EMPRESA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`empresa_departamento` AS `DEPARTAMENTO_EMPRESA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`empresa_pais` AS `PAIS_EMPRESA`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`responsable_nombre` AS `NOMBRE_RESPONSABLE`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`responsable_documento` AS `DOCUMENTO_RESPONSABLE`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`responsable_email` AS `EMAIL_RESPONSABLE`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`responsable_telefono` AS `TELEFONO_RESPONSABLE`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`ruta_pdf` AS `RUTA_PDF`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`usuario_aprueba_id` AS `USUARIO_APRUEBA_ID`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`fecha_aprobacion` AS `FECHA_APROBACION`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`active` AS `ACTIVO` FROM `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos` WHERE `db_hancoeppmodel_app__pc_emcali__export`.`tbl_informes_ensayos`.`active` = 1 ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_guantes`
--
DROP TABLE IF EXISTS `vw_guantes`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_guantes`  AS SELECT `e`.`id` AS `ID`, date_format(`e`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ÚLTIMA ACTUALIZACIÓN`, `e`.`codigo` AS `CÓDIGO`, `e`.`empresa_id` AS `EMPRESA_ID`, `emp`.`empresa` AS `EMPRESA`, `e`.`responsable_id` AS `RESPONSABLE_ID`, concat(`res`.`nombres`,' ',`res`.`apellidos`) AS `RESPONSABLE`, `e`.`norma_id` AS `NORMA_ID`, `n`.`clase` AS `CLASE`, `n`.`tension` AS `TENSIÓN`, CASE WHEN (select cast(`ae`.`valor` as unsigned) from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` AND `ta`.`nombre` = 'longitud' limit 1) >= 460 THEN `n`.`l460` WHEN (select cast(`ae`.`valor` as unsigned) from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` AND `ta`.`nombre` = 'longitud' limit 1) >= 410 THEN `n`.`l410` WHEN (select cast(`ae`.`valor` as unsigned) from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` AND `ta`.`nombre` = 'longitud' limit 1) >= 360 THEN `n`.`l360` WHEN (select cast(`ae`.`valor` as unsigned) from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` AND `ta`.`nombre` = 'longitud' limit 1) >= 280 THEN `n`.`l280` ELSE 'NA' END AS `CORRIENTE`, `e`.`color_id` AS `COLOR_ID`, `c`.`nombre` AS `COLOR`, `e`.`marca_id` AS `MARCA_ID`, `m`.`nombre` AS `MARCA`, `e`.`estado_id` AS `ESTADO_ID`, `ee`.`nombre` AS `ESTADO`, `e`.`lote` AS `LOTE`, `e`.`fabricacion` AS `FABRICACIÓN`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'longitud' limit 1) AS `LONGITUD`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'talla' limit 1) AS `TALLA`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'contorno' limit 1) AS `CONTORNO`, `e`.`tipo_serial` AS `TIPO_SERIAL`, `e`.`comentario` AS `OBSERVACIONES`, date_format(`e`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA DE CREACIÓN` FROM (((((((`db_hancoeppmodel_app__pc_emcali__export`.`tbl_elementos` `e` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_elemento` `te` on(`e`.`tipo_elemento_id` = `te`.`id` and `te`.`nombre` = 'Guantes')) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas` `emp` on(`e`.`empresa_id` = `emp`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_personas` `res` on(`e`.`responsable_id` = `res`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_normas` `n` on(`e`.`norma_id` = `n`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_colores` `c` on(`e`.`color_id` = `c`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_marcas` `m` on(`e`.`marca_id` = `m`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_estados_elemento` `ee` on(`e`.`estado_id` = `ee`.`id`)) GROUP BY `e`.`id`, `emp`.`id`, `res`.`id`, `n`.`id`, `c`.`id`, `m`.`id`, `ee`.`id` ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_mantas`
--
DROP TABLE IF EXISTS `vw_mantas`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_mantas`  AS SELECT `e`.`id` AS `ID`, date_format(`e`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ÚLTIMA ACTUALIZACIÓN`, `e`.`codigo` AS `CÓDIGO`, `e`.`empresa_id` AS `EMPRESA_ID`, `emp`.`empresa` AS `EMPRESA`, `e`.`responsable_id` AS `RESPONSABLE_ID`, concat(`res`.`nombres`,' ',`res`.`apellidos`) AS `RESPONSABLE`, `e`.`norma_id` AS `NORMA_ID`, `n`.`clase` AS `CLASE`, `n`.`tension` AS `TENSIÓN`, CASE WHEN `n`.`l460` is not null THEN `n`.`l460` WHEN `n`.`l410` is not null THEN `n`.`l410` WHEN `n`.`l360` is not null THEN `n`.`l360` WHEN `n`.`l280` is not null THEN `n`.`l280` ELSE 'NA' END AS `CORRIENTE`, `e`.`color_id` AS `COLOR_ID`, `c`.`nombre` AS `COLOR`, `e`.`marca_id` AS `MARCA_ID`, `m`.`nombre` AS `MARCA`, `e`.`estado_id` AS `ESTADO_ID`, `ee`.`nombre` AS `ESTADO`, `e`.`lote` AS `LOTE`, `e`.`fabricacion` AS `FABRICACIÓN`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'largo' limit 1) AS `LARGO`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'ancho' limit 1) AS `ANCHO`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'separacion' limit 1) AS `SEPARACIÓN`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'forma' limit 1) AS `FORMA`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'espesor' limit 1) AS `ESPESOR`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'estilo' limit 1) AS `ESTILO`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'elongacion' limit 1) AS `ELONGACIÓN`, (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'calibre' limit 1) AS `CALIBRE`, `e`.`tipo_serial` AS `TIPO_SERIAL`, `e`.`comentario` AS `OBSERVACIONES`, date_format(`e`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA DE CREACIÓN` FROM (((((((`db_hancoeppmodel_app__pc_emcali__export`.`tbl_elementos` `e` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_elemento` `te` on(`e`.`tipo_elemento_id` = `te`.`id` and `te`.`nombre` = 'Mantas')) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas` `emp` on(`e`.`empresa_id` = `emp`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_personas` `res` on(`e`.`responsable_id` = `res`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_normas` `n` on(`e`.`norma_id` = `n`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_colores` `c` on(`e`.`color_id` = `c`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_marcas` `m` on(`e`.`marca_id` = `m`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_estados_elemento` `ee` on(`e`.`estado_id` = `ee`.`id`)) ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_normas`
--
DROP TABLE IF EXISTS `vw_normas`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_normas`  AS SELECT `n`.`id` AS `ID`, date_format(`n`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ÚLTIMA ACTUALIZACIÓN`, `n`.`clase` AS `CLASE`, CASE WHEN `n`.`clase` = '00' THEN 'BEIGE' WHEN `n`.`clase` = '0' THEN 'ROJO' WHEN `n`.`clase` = '1' THEN 'BLANCO' WHEN `n`.`clase` = '2' THEN 'AMARILLO' WHEN `n`.`clase` = '3' THEN 'VERDE' WHEN `n`.`clase` = '4' THEN 'NARANJA' ELSE 'AZUL' END AS `COLOR`, `n`.`tension` AS `TENSIÓN`, coalesce(`n`.`l280`,'NA') AS `L280`, coalesce(`n`.`l360`,'NA') AS `L360`, coalesce(`n`.`l410`,'NA') AS `L410`, coalesce(`n`.`l460`,'NA') AS `L460`, date_format(`n`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA DE CREACIÓN`, CASE `n`.`active` WHEN 1 THEN 'SÍ' ELSE 'NO' END AS `ACTIVO` FROM `db_hancoeppmodel_app__pc_emcali__export`.`tbl_normas` AS `n` WHERE `n`.`active` = 1 ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_personas`
--
DROP TABLE IF EXISTS `vw_personas`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_personas`  AS SELECT `p`.`id` AS `ID`, date_format(`p`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ÚLTIMA ACTUALIZACIÓN`, `e`.`empresa` AS `EMPRESA`, `p`.`codigo` AS `CÓDIGO`, `p`.`nombres` AS `NOMBRES`, `p`.`apellidos` AS `APELLIDOS`, `p`.`nidentificacion` AS `DOCUMENTO`, `p`.`cargo` AS `CARGO`, `p`.`email` AS `CORREO ELECTRÓNICO`, `p`.`telefono` AS `TELÉFONO`, `p`.`celular` AS `CELULAR`, `p`.`ciudad` AS `CIUDAD`, `p`.`departamento` AS `DEPARTAMENTO`, `p`.`pais` AS `PAÍS`, date_format(`p`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA DE CREACIÓN`, `p`.`empresa_id` AS `EMPRESA_ID` FROM (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_personas` `p` left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas` `e` on(`p`.`empresa_id` = `e`.`id`)) WHERE `p`.`active` = 1 ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_sensores`
--
DROP TABLE IF EXISTS `vw_sensores`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_sensores`  AS SELECT `db_hancoeppmodel_app__pc_emcali__export`.`tbl_sensores`.`id` AS `ID`, date_format(`db_hancoeppmodel_app__pc_emcali__export`.`tbl_sensores`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA CREACIÓN`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_sensores`.`temperatura1` AS `TEMPERATURA 1 (°C)`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_sensores`.`humedad1` AS `HUMEDAD 1 (%)`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_sensores`.`temperatura2` AS `TEMPERATURA 2 (°C)`, `db_hancoeppmodel_app__pc_emcali__export`.`tbl_sensores`.`humedad2` AS `HUMEDAD 2 (%)`, date_format(`db_hancoeppmodel_app__pc_emcali__export`.`tbl_sensores`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ÚLTIMA ACTUALIZACIÓN` FROM `db_hancoeppmodel_app__pc_emcali__export`.`tbl_sensores` WHERE `db_hancoeppmodel_app__pc_emcali__export`.`tbl_sensores`.`active` = 1 ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_solicitudes`
--
DROP TABLE IF EXISTS `vw_solicitudes`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_solicitudes`  AS SELECT `s`.`id` AS `ID`, date_format(`s`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ÚLTIMA ACTUALIZACIÓN`, `s`.`codigo` AS `CÓDIGO SOLICITUD`, date_format(`s`.`ingreso`,'%Y-%m-%d %H:%i:%s') AS `FECHA INGRESO`, `e`.`codigo` AS `CÓDIGO DEL ELEMENTO`, `n`.`clase` AS `CLASE DEL ELEMENTO`, `n`.`tension` AS `TENSIÓN DEL ELEMENTO`, `te`.`id` AS `TIPO_ELEMENTO_ID`, `te`.`nombre` AS `TIPO_ELEMENTO`, CASE WHEN `te`.`nombre` = 'Guantes' THEN (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'longitud') WHEN `te`.`nombre` = 'Mantas' THEN concat((select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'largo'),' x ',(select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'ancho')) WHEN `te`.`nombre` = 'Botas' THEN (select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'talla') WHEN `te`.`nombre` = 'Cobertores' THEN concat((select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'diametro'),' x ',(select `ae`.`valor` from (`db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` on(`ae`.`atributo_tipo_id` = `ta`.`id`)) where `ae`.`elemento_id` = `e`.`id` and `ta`.`nombre` = 'longitud')) END AS `ATRIBUTOS`, CASE WHEN `n`.`l460` is not null THEN `n`.`l460` WHEN `n`.`l410` is not null THEN `n`.`l410` WHEN `n`.`l360` is not null THEN `n`.`l360` WHEN `n`.`l280` is not null THEN `n`.`l280` ELSE 'NA' END AS `CORRIENTE DE FALLA`, `rp`.`codigo` AS `CÓDIGO DEL RESPONSABLE`, `fp`.`codigo` AS `CÓDIGO DE FUNCIONARIO`, `es`.`nombre` AS `ESTADO DE LA SOLICITUD`, `s`.`comentario` AS `OBSERVACIONES`, `s`.`grupo` AS `GRUPO`, date_format(`s`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA DE CREACIÓN` FROM ((((((`db_hancoeppmodel_app__pc_emcali__export`.`tbl_solicitudes` `s` left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_elementos` `e` on(`s`.`elemento_id` = `e`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_personas` `rp` on(`s`.`responsable_id` = `rp`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_personas` `fp` on(`s`.`funcionario_id` = `fp`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_estados_solicitud` `es` on(`s`.`estado_id` = `es`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_elemento` `te` on(`e`.`tipo_elemento_id` = `te`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_normas` `n` on(`e`.`norma_id` = `n`.`id`)) WHERE `s`.`active` = 1 ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_spg_informes`
--
DROP TABLE IF EXISTS `vw_spg_informes`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_spg_informes`  AS SELECT `s`.`id` AS `ID_SOLICITUD`, `s`.`codigo` AS `CODIGO_SOLICITUD`, date_format(`s`.`ingreso`,'%Y-%m-%d %H:%i:%s') AS `FECHA_INGRESO`, date_format(`s`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ULTIMA_ACTUALIZACION`, `s`.`comentario` AS `OBSERVACIONES`, `s`.`grupo` AS `GRUPO_SOLICITUD`, `e`.`id` AS `ID_ELEMENTO`, `e`.`codigo` AS `CODIGO_ELEMENTO`, `te`.`nombre` AS `TIPO_ELEMENTO`, `n`.`clase` AS `CLASE_ELEMENTO`, `n`.`tension` AS `TENSION_ELEMENTO`, (select `m`.`nombre` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_marcas` `m` where `m`.`id` = `e`.`marca_id`) AS `MARCA_ELEMENTO`, (select `ee`.`nombre` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_estados_elemento` `ee` where `ee`.`id` = `e`.`estado_id`) AS `ESTADO_ELEMENTO`, (select `ae`.`valor` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` where `ae`.`elemento_id` = `e`.`id` and `ae`.`atributo_tipo_id` = (select `ta`.`id` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` where `ta`.`nombre` = 'longitud' limit 1)) AS `LONGITUD`, (select `ae`.`valor` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` where `ae`.`elemento_id` = `e`.`id` and `ae`.`atributo_tipo_id` = (select `ta`.`id` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` where `ta`.`nombre` = 'talla' limit 1)) AS `TALLA`, (select `ae`.`valor` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` where `ae`.`elemento_id` = `e`.`id` and `ae`.`atributo_tipo_id` = (select `ta`.`id` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` where `ta`.`nombre` = 'largo' limit 1)) AS `LARGO`, (select `ae`.`valor` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` where `ae`.`elemento_id` = `e`.`id` and `ae`.`atributo_tipo_id` = (select `ta`.`id` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` where `ta`.`nombre` = 'ancho' limit 1)) AS `ANCHO`, (select `ae`.`valor` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_atributos_elemento` `ae` where `ae`.`elemento_id` = `e`.`id` and `ae`.`atributo_tipo_id` = (select `ta`.`id` from `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_atributo` `ta` where `ta`.`nombre` = 'diametro' limit 1)) AS `DIAMETRO`, `p`.`id` AS `ID_FUNCIONARIO`, `p`.`codigo` AS `CODIGO_FUNCIONARIO`, concat(`p`.`nombres`,' ',`p`.`apellidos`) AS `NOMBRE_FUNCIONARIO`, `p`.`nidentificacion` AS `DOCUMENTO_FUNCIONARIO`, `p`.`cargo` AS `CARGO_FUNCIONARIO`, `p`.`telefono` AS `TELEFONO_FUNCIONARIO`, `p`.`celular` AS `CELULAR_FUNCIONARIO`, `p`.`email` AS `EMAIL_FUNCIONARIO`, `emp`.`id` AS `ID_EMPRESA`, `emp`.`codigo` AS `CODIGO_EMPRESA`, `emp`.`empresa` AS `NOMBRE_EMPRESA`, `emp`.`nit` AS `NIT_EMPRESA`, `emp`.`direccion` AS `DIRECCION_EMPRESA`, `emp`.`ciudad` AS `CIUDAD_EMPRESA`, `emp`.`departamento` AS `DEPARTAMENTO_EMPRESA`, `emp`.`pais` AS `PAIS_EMPRESA`, date_format(`s`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA_CREACION`, `s`.`active` AS `ACTIVO` FROM (((((`db_hancoeppmodel_app__pc_emcali__export`.`tbl_solicitudes` `s` join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_elementos` `e` on(`s`.`elemento_id` = `e`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_tipos_elemento` `te` on(`e`.`tipo_elemento_id` = `te`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_personas` `p` on(`s`.`funcionario_id` = `p`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_empresas` `emp` on(`p`.`empresa_id` = `emp`.`id`)) join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_normas` `n` on(`e`.`norma_id` = `n`.`id`)) WHERE `s`.`active` = 1 ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vw_usuarios`
--
DROP TABLE IF EXISTS `vw_usuarios`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_usuarios`  AS SELECT `u`.`id` AS `ID`, date_format(`u`.`fupdated`,'%Y-%m-%d %H:%i:%s') AS `ÚLTIMA ACTUALIZACIÓN`, `pu`.`nombre` AS `PERFIL DE USUARIO`, `p`.`codigo` AS `CÓDIGO DE LA PERSONA`, `u`.`username` AS `NOMBRE DEL USUARIO`, date_format(`u`.`fcreated`,'%Y-%m-%d %H:%i:%s') AS `FECHA DE CREACIÓN`, `u`.`active` AS `ACTIVO`, `u`.`perfil_id` AS `PERFIL_ID`, `u`.`persona_id` AS `PERSONA_ID` FROM ((`db_hancoeppmodel_app__pc_emcali__export`.`tbl_usuarios` `u` left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_perfiles_usuario` `pu` on(`u`.`perfil_id` = `pu`.`id`)) left join `db_hancoeppmodel_app__pc_emcali__export`.`tbl_personas` `p` on(`u`.`persona_id` = `p`.`id`)) WHERE `u`.`active` = 1 ;

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `tbl_atributos_elemento`
--
ALTER TABLE `tbl_atributos_elemento`
  ADD PRIMARY KEY (`id`),
  ADD KEY `tbl_atributos_elemento_fk1` (`elemento_id`),
  ADD KEY `tbl_atributos_elemento_fk2` (`atributo_tipo_id`),
  ADD KEY `idx_atributos_elemento` (`elemento_id`,`atributo_tipo_id`);

--
-- Indices de la tabla `tbl_colores`
--
ALTER TABLE `tbl_colores`
  ADD PRIMARY KEY (`id`);

--
-- Indices de la tabla `tbl_consultas`
--
ALTER TABLE `tbl_consultas`
  ADD PRIMARY KEY (`id`);

--
-- Indices de la tabla `tbl_elementos`
--
ALTER TABLE `tbl_elementos`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `codigo` (`codigo`),
  ADD KEY `tbl_elementos_fk1` (`tipo_elemento_id`),
  ADD KEY `tbl_elementos_fk2` (`empresa_id`),
  ADD KEY `tbl_elementos_fk3` (`responsable_id`),
  ADD KEY `tbl_elementos_fk4` (`norma_id`),
  ADD KEY `tbl_elementos_fk5` (`color_id`),
  ADD KEY `tbl_elementos_fk6` (`marca_id`),
  ADD KEY `tbl_elementos_fk7` (`estado_id`),
  ADD KEY `idx_elementos_tipo` (`tipo_elemento_id`),
  ADD KEY `idx_elementos_empresa` (`empresa_id`),
  ADD KEY `idx_elementos_responsable` (`responsable_id`),
  ADD KEY `idx_elementos_norma` (`norma_id`),
  ADD KEY `idx_elementos_tipo_codigo` (`tipo_elemento_id`,`codigo`),
  ADD KEY `idx_elementos_estado` (`estado_id`);

--
-- Indices de la tabla `tbl_empresas`
--
ALTER TABLE `tbl_empresas`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `codigo` (`codigo`),
  ADD UNIQUE KEY `nit` (`nit`);

--
-- Indices de la tabla `tbl_ensayos`
--
ALTER TABLE `tbl_ensayos`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `codigo` (`codigo`),
  ADD KEY `tbl_ensayos_fk1` (`solicitud_id`),
  ADD KEY `tbl_ensayos_fk2` (`elemento_id`),
  ADD KEY `tbl_ensayos_fk3` (`estado_id`);

--
-- Indices de la tabla `tbl_estados_elemento`
--
ALTER TABLE `tbl_estados_elemento`
  ADD PRIMARY KEY (`id`);

--
-- Indices de la tabla `tbl_estados_ensayo`
--
ALTER TABLE `tbl_estados_ensayo`
  ADD PRIMARY KEY (`id`);

--
-- Indices de la tabla `tbl_estados_solicitud`
--
ALTER TABLE `tbl_estados_solicitud`
  ADD PRIMARY KEY (`id`);

--
-- Indices de la tabla `tbl_incertidumbres_ensayo`
--
ALTER TABLE `tbl_incertidumbres_ensayo`
  ADD PRIMARY KEY (`id`),
  ADD KEY `tbl_ensayos__incertidumbres_fk1` (`ensayoid`);

--
-- Indices de la tabla `tbl_informes_ensayos`
--
ALTER TABLE `tbl_informes_ensayos`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `codigo_informe` (`codigo_informe`),
  ADD KEY `idx_ensayo_fecha` (`ensayo_fecha`),
  ADD KEY `idx_aprobacion` (`aprobacion`),
  ADD KEY `idx_elemento_codigo` (`elemento_codigo`),
  ADD KEY `idx_empresa_nit` (`empresa_nit`);

--
-- Indices de la tabla `tbl_informes_generados`
--
ALTER TABLE `tbl_informes_generados`
  ADD PRIMARY KEY (`id`),
  ADD KEY `fk_solicitud` (`solicitud_id`),
  ADD KEY `fk_elemento` (`elemento_id`);

--
-- Indices de la tabla `tbl_marcas`
--
ALTER TABLE `tbl_marcas`
  ADD PRIMARY KEY (`id`);

--
-- Indices de la tabla `tbl_normas`
--
ALTER TABLE `tbl_normas`
  ADD PRIMARY KEY (`id`);

--
-- Indices de la tabla `tbl_perfiles_usuario`
--
ALTER TABLE `tbl_perfiles_usuario`
  ADD PRIMARY KEY (`id`);

--
-- Indices de la tabla `tbl_personas`
--
ALTER TABLE `tbl_personas`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `codigo` (`codigo`),
  ADD UNIQUE KEY `nidentificacion` (`nidentificacion`),
  ADD UNIQUE KEY `email` (`email`),
  ADD KEY `tbl_personas_fk1` (`empresa_id`);

--
-- Indices de la tabla `tbl_sensores`
--
ALTER TABLE `tbl_sensores`
  ADD PRIMARY KEY (`id`);

--
-- Indices de la tabla `tbl_solicitudes`
--
ALTER TABLE `tbl_solicitudes`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `codigo` (`codigo`),
  ADD KEY `tbl_solicitudes_fk1` (`elemento_id`),
  ADD KEY `tbl_solicitudes_fk2` (`responsable_id`),
  ADD KEY `tbl_solicitudes_fk3` (`funcionario_id`),
  ADD KEY `tbl_solicitudes_fk4` (`estado_id`);

--
-- Indices de la tabla `tbl_tipos_atributo`
--
ALTER TABLE `tbl_tipos_atributo`
  ADD PRIMARY KEY (`id`),
  ADD KEY `tbl_tipos_atributo_fk1` (`tipo_elemento_id`);

--
-- Indices de la tabla `tbl_tipos_elemento`
--
ALTER TABLE `tbl_tipos_elemento`
  ADD PRIMARY KEY (`id`);

--
-- Indices de la tabla `tbl_usuarios`
--
ALTER TABLE `tbl_usuarios`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `username` (`username`),
  ADD KEY `tbl_usuarios_fk1` (`perfil_id`),
  ADD KEY `tbl_usuarios_fk2` (`persona_id`);

--
-- AUTO_INCREMENT de las tablas volcadas
--

--
-- AUTO_INCREMENT de la tabla `tbl_atributos_elemento`
--
ALTER TABLE `tbl_atributos_elemento`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5419;

--
-- AUTO_INCREMENT de la tabla `tbl_colores`
--
ALTER TABLE `tbl_colores`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT de la tabla `tbl_consultas`
--
ALTER TABLE `tbl_consultas`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=41;

--
-- AUTO_INCREMENT de la tabla `tbl_elementos`
--
ALTER TABLE `tbl_elementos`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21025;

--
-- AUTO_INCREMENT de la tabla `tbl_empresas`
--
ALTER TABLE `tbl_empresas`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT de la tabla `tbl_ensayos`
--
ALTER TABLE `tbl_ensayos`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=964;

--
-- AUTO_INCREMENT de la tabla `tbl_estados_elemento`
--
ALTER TABLE `tbl_estados_elemento`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT de la tabla `tbl_estados_ensayo`
--
ALTER TABLE `tbl_estados_ensayo`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT de la tabla `tbl_estados_solicitud`
--
ALTER TABLE `tbl_estados_solicitud`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT de la tabla `tbl_incertidumbres_ensayo`
--
ALTER TABLE `tbl_incertidumbres_ensayo`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=20;

--
-- AUTO_INCREMENT de la tabla `tbl_informes_ensayos`
--
ALTER TABLE `tbl_informes_ensayos`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `tbl_informes_generados`
--
ALTER TABLE `tbl_informes_generados`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `tbl_marcas`
--
ALTER TABLE `tbl_marcas`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=43;

--
-- AUTO_INCREMENT de la tabla `tbl_normas`
--
ALTER TABLE `tbl_normas`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT de la tabla `tbl_perfiles_usuario`
--
ALTER TABLE `tbl_perfiles_usuario`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT de la tabla `tbl_personas`
--
ALTER TABLE `tbl_personas`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=977;

--
-- AUTO_INCREMENT de la tabla `tbl_sensores`
--
ALTER TABLE `tbl_sensores`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=99278;

--
-- AUTO_INCREMENT de la tabla `tbl_solicitudes`
--
ALTER TABLE `tbl_solicitudes`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21042;

--
-- AUTO_INCREMENT de la tabla `tbl_tipos_atributo`
--
ALTER TABLE `tbl_tipos_atributo`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=24;

--
-- AUTO_INCREMENT de la tabla `tbl_tipos_elemento`
--
ALTER TABLE `tbl_tipos_elemento`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT de la tabla `tbl_usuarios`
--
ALTER TABLE `tbl_usuarios`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=26;

--
-- Restricciones para tablas volcadas
--

--
-- Filtros para la tabla `tbl_atributos_elemento`
--
ALTER TABLE `tbl_atributos_elemento`
  ADD CONSTRAINT `tbl_atributos_elemento_fk1` FOREIGN KEY (`elemento_id`) REFERENCES `tbl_elementos` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_atributos_elemento_fk2` FOREIGN KEY (`atributo_tipo_id`) REFERENCES `tbl_tipos_atributo` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Filtros para la tabla `tbl_elementos`
--
ALTER TABLE `tbl_elementos`
  ADD CONSTRAINT `tbl_elementos_fk1` FOREIGN KEY (`tipo_elemento_id`) REFERENCES `tbl_tipos_elemento` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_elementos_fk2` FOREIGN KEY (`empresa_id`) REFERENCES `tbl_empresas` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_elementos_fk3` FOREIGN KEY (`responsable_id`) REFERENCES `tbl_personas` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_elementos_fk4` FOREIGN KEY (`norma_id`) REFERENCES `tbl_normas` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_elementos_fk5` FOREIGN KEY (`color_id`) REFERENCES `tbl_colores` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_elementos_fk6` FOREIGN KEY (`marca_id`) REFERENCES `tbl_marcas` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_elementos_fk7` FOREIGN KEY (`estado_id`) REFERENCES `tbl_estados_elemento` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Filtros para la tabla `tbl_ensayos`
--
ALTER TABLE `tbl_ensayos`
  ADD CONSTRAINT `tbl_ensayos_fk1` FOREIGN KEY (`solicitud_id`) REFERENCES `tbl_solicitudes` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_ensayos_fk2` FOREIGN KEY (`elemento_id`) REFERENCES `tbl_elementos` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_ensayos_fk3` FOREIGN KEY (`estado_id`) REFERENCES `tbl_estados_ensayo` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Filtros para la tabla `tbl_incertidumbres_ensayo`
--
ALTER TABLE `tbl_incertidumbres_ensayo`
  ADD CONSTRAINT `tbl_incertidumbres_fk1` FOREIGN KEY (`ensayoid`) REFERENCES `tbl_ensayos` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Filtros para la tabla `tbl_personas`
--
ALTER TABLE `tbl_personas`
  ADD CONSTRAINT `tbl_personas_fk1` FOREIGN KEY (`empresa_id`) REFERENCES `tbl_empresas` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Filtros para la tabla `tbl_solicitudes`
--
ALTER TABLE `tbl_solicitudes`
  ADD CONSTRAINT `tbl_solicitudes_fk1` FOREIGN KEY (`elemento_id`) REFERENCES `tbl_elementos` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_solicitudes_fk2` FOREIGN KEY (`responsable_id`) REFERENCES `tbl_personas` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_solicitudes_fk3` FOREIGN KEY (`funcionario_id`) REFERENCES `tbl_personas` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_solicitudes_fk4` FOREIGN KEY (`estado_id`) REFERENCES `tbl_estados_solicitud` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Filtros para la tabla `tbl_tipos_atributo`
--
ALTER TABLE `tbl_tipos_atributo`
  ADD CONSTRAINT `tbl_tipos_atributo_fk1` FOREIGN KEY (`tipo_elemento_id`) REFERENCES `tbl_tipos_elemento` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Filtros para la tabla `tbl_usuarios`
--
ALTER TABLE `tbl_usuarios`
  ADD CONSTRAINT `tbl_usuarios_fk1` FOREIGN KEY (`perfil_id`) REFERENCES `tbl_perfiles_usuario` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `tbl_usuarios_fk2` FOREIGN KEY (`persona_id`) REFERENCES `tbl_personas` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
