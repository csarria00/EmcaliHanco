SET FOREIGN_KEY_CHECKS = 0;
SET NAMES utf8mb4;

-- Tablas temporales para mapeo de IDs
CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_empresas (
    old_id INT,
    new_id INT
);

CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_personas (
    old_id INT,
    new_id INT
);

CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_normas (
    old_id INT,
    new_id INT
);

CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_colores (
    old_id INT,
    new_id INT
);

CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_marcas (
    old_id INT,
    new_id INT
);

CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_estados_elemento (
    old_id INT,
    new_id INT
);

CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_estados_solicitud (
    old_id INT,
    new_id INT
);

CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_estados_ensayo (
    old_id INT,
    new_id INT
);

CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_perfiles (
    old_id INT,
    new_id INT
);

CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_elementos (
    old_id INT,
    new_id INT
);

CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_solicitudes (
    old_id INT,
    new_id INT
);

CREATE TEMPORARY TABLE IF NOT EXISTS temp_id_mapping_ensayos (
    old_id INT,
    new_id INT
);

-- 1. MIGRACIÓN DE EMPRESAS (sin cambios, IDs únicos)
TRUNCATE TABLE temp_id_mapping_empresas;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_empresas (
    id, active, fupdated, codigo, empresa, razonsocial, nit, nombres, 
    apellidos, telefono, direccion, ciudad, departamento, pais, fcreated
)
SELECT 
    id, active, fupdated, codigo, empresa, razonsocial, nit, nombres, 
    apellidos, telefono, direccion, ciudad, departamento, pais, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_empresas
ON DUPLICATE KEY UPDATE 
    active = VALUES(active),
    fupdated = VALUES(fupdated),
    empresa = VALUES(empresa),
    razonsocial = VALUES(razonsocial),
    nit = VALUES(nit),
    nombres = VALUES(nombres),
    apellidos = VALUES(apellidos),
    telefono = VALUES(telefono),
    direccion = VALUES(direccion),
    ciudad = VALUES(ciudad),
    departamento = VALUES(departamento),
    pais = VALUES(pais);

INSERT INTO temp_id_mapping_empresas (old_id, new_id)
SELECT id, id FROM db_hancoeppmodel_app__pc_emcali.tbl_empresas;

-- 2. TIPOS DE ELEMENTO (valores fijos)
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_elemento (
    id, active, fupdated, nombre, descripcion, fcreated
)
VALUES 
    (1, 1, NOW(), 'Botas', 'Botas de seguridad dieléctricas', NOW()),
    (2, 1, NOW(), 'Guantes', 'Guantes dieléctricos', NOW()),
    (3, 1, NOW(), 'Mantas', 'Mantas dieléctricas', NOW()),
    (4, 1, NOW(), 'Cobertores', 'Cobertores dieléctricos', NOW())
ON DUPLICATE KEY UPDATE 
    nombre = VALUES(nombre),
    descripcion = VALUES(descripcion);

-- 3. MIGRACIÓN DE COLORES (con nuevo ID para evitar conflictos)
TRUNCATE TABLE temp_id_mapping_colores;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_colores (
    active, fupdated, nombre, descripcion, fcreated
)
SELECT DISTINCT 
    active, fupdated, name, descr, fcreated 
FROM (
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__colores
    UNION 
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__colores
    UNION 
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__colores
    UNION 
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__colores
) AS all_colores
ON DUPLICATE KEY UPDATE 
    nombre = VALUES(nombre),
    descripcion = VALUES(descripcion);

-- Mapeo de colores
INSERT INTO temp_id_mapping_colores (old_id, new_id)
SELECT bc.id, nc.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__colores bc
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_colores nc ON bc.name = nc.nombre;

INSERT IGNORE INTO temp_id_mapping_colores (old_id, new_id)
SELECT gc.id, nc.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__colores gc
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_colores nc ON gc.name = nc.nombre;

INSERT IGNORE INTO temp_id_mapping_colores (old_id, new_id)
SELECT mc.id, nc.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__colores mc
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_colores nc ON mc.name = nc.nombre;

INSERT IGNORE INTO temp_id_mapping_colores (old_id, new_id)
SELECT cc.id, nc.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__colores cc
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_colores nc ON cc.name = nc.nombre;

-- 4. MIGRACIÓN DE MARCAS (con nuevo ID)
TRUNCATE TABLE temp_id_mapping_marcas;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_marcas (
    active, fupdated, nombre, descripcion, fcreated
)
SELECT DISTINCT 
    active, fupdated, name, descr, fcreated 
FROM (
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__marcas
    UNION 
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__marcas
    UNION 
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__marcas
    UNION 
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__marcas
) AS all_marcas
ON DUPLICATE KEY UPDATE 
    nombre = VALUES(nombre),
    descripcion = VALUES(descripcion);

-- Mapeo de marcas
INSERT INTO temp_id_mapping_marcas (old_id, new_id)
SELECT bm.id, nm.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__marcas bm
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_marcas nm ON bm.name = nm.nombre;

INSERT IGNORE INTO temp_id_mapping_marcas (old_id, new_id)
SELECT gm.id, nm.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__marcas gm
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_marcas nm ON gm.name = nm.nombre;

INSERT IGNORE INTO temp_id_mapping_marcas (old_id, new_id)
SELECT mm.id, nm.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__marcas mm
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_marcas nm ON mm.name = nm.nombre;

INSERT IGNORE INTO temp_id_mapping_marcas (old_id, new_id)
SELECT cm.id, nm.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__marcas cm
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_marcas nm ON cm.name = nm.nombre;

-- 5. MIGRACIÓN DE NORMAS (con nuevo ID)
TRUNCATE TABLE temp_id_mapping_normas;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_normas (
    active, fupdated, clase, tension, l280, l360, l410, l460, descripcion, fcreated
)
SELECT DISTINCT 
    active, fupdated, clase, tension, l280, l360, l410, l460, 
    CONCAT('Norma para clase ', clase, ' - ', tension, 'V') as descripcion, 
    fcreated 
FROM (
    SELECT active, fupdated, clase, tension, l280, l360, l410, l460, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__norma
    UNION 
    SELECT active, fupdated, clase, tension, l280, l360, l410, l460, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__norma
    UNION 
    SELECT active, fupdated, clase, tension, l280, l360, l410, l460, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__norma
    UNION 
    SELECT active, fupdated, clase, tension, l280, l360, l410, l460, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__norma
) AS all_normas
ON DUPLICATE KEY UPDATE 
    clase = VALUES(clase),
    tension = VALUES(tension),
    l280 = VALUES(l280),
    l360 = VALUES(l360),
    l410 = VALUES(l410),
    l460 = VALUES(l460);

-- Mapeo de normas
INSERT INTO temp_id_mapping_normas (old_id, new_id)
SELECT bn.id, nn.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__norma bn
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_normas nn ON bn.clase = nn.clase AND bn.tension = nn.tension;

INSERT IGNORE INTO temp_id_mapping_normas (old_id, new_id)
SELECT gn.id, nn.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__norma gn
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_normas nn ON gn.clase = nn.clase AND gn.tension = nn.tension;

INSERT IGNORE INTO temp_id_mapping_normas (old_id, new_id)
SELECT mn.id, nn.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__norma mn
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_normas nn ON mn.clase = nn.clase AND mn.tension = nn.tension;

INSERT IGNORE INTO temp_id_mapping_normas (old_id, new_id)
SELECT cn.id, nn.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__norma cn
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_normas nn ON cn.clase = nn.clase AND cn.tension = nn.tension;

-- 6. MIGRACIÓN DE ESTADOS ELEMENTO (con nuevo ID)
TRUNCATE TABLE temp_id_mapping_estados_elemento;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_estados_elemento (
    active, fupdated, nombre, descripcion, fcreated
)
SELECT DISTINCT 
    active, fupdated, name, descr, fcreated 
FROM (
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__estados
    UNION 
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__estados
    UNION 
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__estados
    UNION 
    SELECT active, fupdated, name, descr, fcreated 
    FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__estados
) AS all_estados
ON DUPLICATE KEY UPDATE 
    nombre = VALUES(nombre),
    descripcion = VALUES(descripcion);

-- Mapeo de estados elemento
INSERT INTO temp_id_mapping_estados_elemento (old_id, new_id)
SELECT be.id, ne.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__estados be
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_estados_elemento ne ON be.name = ne.nombre;

INSERT IGNORE INTO temp_id_mapping_estados_elemento (old_id, new_id)
SELECT ge.id, ne.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__estados ge
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_estados_elemento ne ON ge.name = ne.nombre;

INSERT IGNORE INTO temp_id_mapping_estados_elemento (old_id, new_id)
SELECT me.id, ne.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__estados me
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_estados_elemento ne ON me.name = ne.nombre;

INSERT IGNORE INTO temp_id_mapping_estados_elemento (old_id, new_id)
SELECT ce.id, ne.id
FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__estados ce
JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_estados_elemento ne ON ce.name = ne.nombre;

-- 7. MIGRACIÓN DE PERSONAS (usando mismos IDs)
TRUNCATE TABLE temp_id_mapping_personas;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_personas (
    id, active, fupdated, empresa_id, codigo, nombres, apellidos, 
    nidentificacion, cargo, email, telefono, celular, ciudad, 
    departamento, pais, fcreated
)
SELECT 
    p.id, p.active, p.fupdated, 
    COALESCE(me.new_id, p.empresaid) as empresa_id,
    p.codigo, p.nombres, p.apellidos, p.nidentificacion, p.cargo, 
    p.email, p.telefono, p.celular, p.ciudad, p.departamento, p.pais, p.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_personas p
LEFT JOIN temp_id_mapping_empresas me ON p.empresaid = me.old_id
ON DUPLICATE KEY UPDATE 
    empresa_id = VALUES(empresa_id),
    nombres = VALUES(nombres),
    apellidos = VALUES(apellidos),
    nidentificacion = VALUES(nidentificacion),
    cargo = VALUES(cargo),
    email = VALUES(email),
    telefono = VALUES(telefono),
    celular = VALUES(celular),
    ciudad = VALUES(ciudad),
    departamento = VALUES(departamento),
    pais = VALUES(pais);

INSERT INTO temp_id_mapping_personas (old_id, new_id)
SELECT id, id FROM db_hancoeppmodel_app__pc_emcali.tbl_personas;

-- 8. DEFINICIÓN DE TIPOS DE ATRIBUTO
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo (
    tipo_elemento_id, nombre, descripcion, tipo_dato, fcreated
)
VALUES 
    (1, 'talla', 'Talla de la bota', 'texto', NOW()),
    (1, 'especimen', 'Tipo de espécimen', 'texto', NOW()),
    (1, 'impedancia', 'Impedancia eléctrica', 'texto', NOW()),
    (1, 'material', 'Material de construcción', 'texto', NOW()),
    (2, 'talla', 'Talla del guante', 'texto', NOW()),
    (2, 'longitud', 'Longitud del guante', 'texto', NOW()),
    (2, 'contorno', 'Contorno del guante', 'texto', NOW()),
    (3, 'largo', 'Largo de la manta', 'texto', NOW()),
    (3, 'ancho', 'Ancho de la manta', 'texto', NOW()),
    (3, 'separacion', 'Separación de la manta', 'texto', NOW()),
    (3, 'forma', 'Forma de la manta', 'texto', NOW()),
    (3, 'espesor', 'Espesor de la manta', 'texto', NOW()),
    (3, 'estilo', 'Estilo de la manta', 'texto', NOW()),
    (3, 'elongacion', 'Elongación de la manta', 'texto', NOW()),
    (3, 'calibre', 'Calibre de la manta', 'texto', NOW()),
    (4, 'largo', 'Largo del cobertor', 'texto', NOW()),
    (4, 'ancho', 'Ancho del cobertor', 'texto', NOW()),
    (4, 'separacion', 'Separación del cobertor', 'texto', NOW()),
    (4, 'forma', 'Forma del cobertor', 'texto', NOW()),
    (4, 'espesor', 'Espesor del cobertor', 'texto', NOW()),
    (4, 'estilo', 'Estilo del cobertor', 'texto', NOW()),
    (4, 'elongacion', 'Elongación del cobertor', 'texto', NOW()),
    (4, 'calibre', 'Calibre del cobertor', 'texto', NOW())
ON DUPLICATE KEY UPDATE 
    descripcion = VALUES(descripcion),
    tipo_dato = VALUES(tipo_dato);

-- 9. MIGRACIÓN DE ELEMENTOS - BOTAS
TRUNCATE TABLE temp_id_mapping_elementos;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_elementos (
    id, active, fupdated, tipo_elemento_id, empresa_id, responsable_id, 
    norma_id, color_id, marca_id, estado_id, codigo, lote, fabricacion, 
    tipo_serial, comentario, fcreated
)
SELECT 
    b.id, b.active, b.fupdated, 
    1 as tipo_elemento_id,
    COALESCE(me.new_id, b.empresaid) as empresa_id,
    COALESCE(mp.new_id, b.responsableid) as responsable_id,
    COALESCE(mn.new_id, b.normaid) as norma_id,
    COALESCE(mc.new_id, b.colorid) as color_id,
    COALESCE(mma.new_id, b.marcaid) as marca_id,
    COALESCE(mee.new_id, b.estadoid) as estado_id,
    b.codigo, b.lote, b.fabricacion, b.tipoSerial, b.comentario, b.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas b
LEFT JOIN temp_id_mapping_empresas me ON b.empresaid = me.old_id
LEFT JOIN temp_id_mapping_personas mp ON b.responsableid = mp.old_id
LEFT JOIN temp_id_mapping_normas mn ON b.normaid = mn.old_id
LEFT JOIN temp_id_mapping_colores mc ON b.colorid = mc.old_id
LEFT JOIN temp_id_mapping_marcas mma ON b.marcaid = mma.old_id
LEFT JOIN temp_id_mapping_estados_elemento mee ON b.estadoid = mee.old_id
ON DUPLICATE KEY UPDATE 
    tipo_elemento_id = VALUES(tipo_elemento_id),
    empresa_id = VALUES(empresa_id),
    responsable_id = VALUES(responsable_id),
    norma_id = VALUES(norma_id),
    color_id = VALUES(color_id),
    marca_id = VALUES(marca_id),
    estado_id = VALUES(estado_id),
    codigo = VALUES(codigo),
    lote = VALUES(lote),
    fabricacion = VALUES(fabricacion),
    tipo_serial = VALUES(tipo_serial),
    comentario = VALUES(comentario);

INSERT INTO temp_id_mapping_elementos (old_id, new_id)
SELECT id, id FROM db_hancoeppmodel_app__pc_emcali.tbl_botas;

-- ATRIBUTOS PARA BOTAS
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    COALESCE(me.new_id, b.id) as elemento_id,
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 1 AND nombre = 'talla' LIMIT 1) as atributo_tipo_id,
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__tallas WHERE id = b.tallaid) as valor,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas b
LEFT JOIN temp_id_mapping_elementos me ON b.id = me.old_id
WHERE b.tallaid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    COALESCE(me.new_id, b.id) as elemento_id,
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 1 AND nombre = 'especimen' LIMIT 1) as atributo_tipo_id,
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__especimen WHERE id = b.especimenid) as valor,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas b
LEFT JOIN temp_id_mapping_elementos me ON b.id = me.old_id
WHERE b.especimenid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    COALESCE(me.new_id, b.id) as elemento_id,
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 1 AND nombre = 'impedancia' LIMIT 1) as atributo_tipo_id,
    b.impedancia as valor,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas b
LEFT JOIN temp_id_mapping_elementos me ON b.id = me.old_id
WHERE b.impedancia IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    COALESCE(me.new_id, b.id) as elemento_id,
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 1 AND nombre = 'material' LIMIT 1) as atributo_tipo_id,
    b.material as valor,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas b
LEFT JOIN temp_id_mapping_elementos me ON b.id = me.old_id
WHERE b.material IS NOT NULL;

-- 10. MIGRACIÓN DE ELEMENTOS - GUANTES
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_elementos (
    id, active, fupdated, tipo_elemento_id, empresa_id, responsable_id, 
    norma_id, color_id, marca_id, estado_id, codigo, lote, fabricacion, 
    tipo_serial, comentario, fcreated
)
SELECT 
    g.id, g.active, g.fupdated, 
    2 as tipo_elemento_id,
    COALESCE(me.new_id, g.empresaid) as empresa_id,
    COALESCE(mp.new_id, g.responsableid) as responsable_id,
    COALESCE(mn.new_id, g.normaid) as norma_id,
    COALESCE(mc.new_id, g.colorid) as color_id,
    COALESCE(mma.new_id, g.marcaid) as marca_id,
    COALESCE(mee.new_id, g.estadoid) as estado_id,
    g.codigo, g.lote, g.fabricacion, g.tipoSerial, g.comentario, g.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes g
LEFT JOIN temp_id_mapping_empresas me ON g.empresaid = me.old_id
LEFT JOIN temp_id_mapping_personas mp ON g.responsableid = mp.old_id
LEFT JOIN temp_id_mapping_normas mn ON g.normaid = mn.old_id
LEFT JOIN temp_id_mapping_colores mc ON g.colorid = mc.old_id
LEFT JOIN temp_id_mapping_marcas mma ON g.marcaid = mma.old_id
LEFT JOIN temp_id_mapping_estados_elemento mee ON g.estadoid = mee.old_id
ON DUPLICATE KEY UPDATE 
    tipo_elemento_id = VALUES(tipo_elemento_id),
    empresa_id = VALUES(empresa_id),
    responsable_id = VALUES(responsable_id),
    norma_id = VALUES(norma_id),
    color_id = VALUES(color_id),
    marca_id = VALUES(marca_id),
    estado_id = VALUES(estado_id),
    codigo = VALUES(codigo),
    lote = VALUES(lote),
    fabricacion = VALUES(fabricacion),
    tipo_serial = VALUES(tipo_serial),
    comentario = VALUES(comentario);

INSERT IGNORE INTO temp_id_mapping_elementos (old_id, new_id)
SELECT id, id FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes;

-- ATRIBUTOS PARA GUANTES
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    COALESCE(me.new_id, g.id) as elemento_id,
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 2 AND nombre = 'talla' LIMIT 1) as atributo_tipo_id,
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__tallas WHERE id = g.tallaid) as valor,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes g
LEFT JOIN temp_id_mapping_elementos me ON g.id = me.old_id
WHERE g.tallaid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    COALESCE(me.new_id, g.id) as elemento_id,
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 2 AND nombre = 'longitud' LIMIT 1) as atributo_tipo_id,
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__longitudes WHERE id = g.longitudid) as valor,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes g
LEFT JOIN temp_id_mapping_elementos me ON g.id = me.old_id
WHERE g.longitudid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    COALESCE(me.new_id, g.id) as elemento_id,
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 2 AND nombre = 'contorno' LIMIT 1) as atributo_tipo_id,
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__contornos WHERE id = g.contornoid) as valor,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes g
LEFT JOIN temp_id_mapping_elementos me ON g.id = me.old_id
WHERE g.contornoid IS NOT NULL;

-- Continuación del script (debido a límite de longitud)...

-- [EL RESTO DEL SCRIPT CONTINÚA CON LA MISMA LÓGICA PARA MANTAS, COBERTORES, SOLICITUDES, ENSAYOS, ETC.]
-- [POR FAVOR EJECUTA ESTA PRIMERA PARTE Y LUEGO SOLICITA LA SEGUNDA PARTE]

SELECT 'Primera parte completada. Ejecuta la siguiente parte del script.' as mensaje;


-- Migrar atributos de botas
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    b.id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 1 AND nombre = 'talla' LIMIT 1),
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__tallas WHERE id = b.tallaid),
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas b
WHERE b.tallaid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    b.id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 1 AND nombre = 'especimen' LIMIT 1),
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__especimen WHERE id = b.especimenid),
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas b
WHERE b.especimenid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 1 AND nombre = 'impedancia' LIMIT 1),
    impedancia,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas
WHERE impedancia IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 1 AND nombre = 'material' LIMIT 1),
    material,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas
WHERE material IS NOT NULL;

-- Migrar guantes
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_elementos (
    id, active, fupdated, tipo_elemento_id, empresa_id, responsable_id, 
    norma_id, color_id, marca_id, estado_id, codigo, lote, 
    fabricacion, tipo_serial, comentario, fcreated
)
SELECT 
    g.id, g.active, g.fupdated, 2 as tipo_elemento_id, g.empresaid, g.responsableid, 
    g.normaid, g.colorid, g.marcaid, g.estadoid, g.codigo, g.lote, 
    g.fabricacion, g.tipoSerial, g.comentario, g.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes g
ON DUPLICATE KEY UPDATE 
    tipo_elemento_id = VALUES(tipo_elemento_id),
    empresa_id = VALUES(empresa_id),
    responsable_id = VALUES(responsable_id),
    norma_id = VALUES(norma_id),
    color_id = VALUES(color_id),
    marca_id = VALUES(marca_id),
    estado_id = VALUES(estado_id),
    codigo = VALUES(codigo),
    lote = VALUES(lote),
    fabricacion = VALUES(fabricacion),
    tipo_serial = VALUES(tipo_serial),
    comentario = VALUES(comentario);

-- Migrar atributos de guantes
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    g.id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 2 AND nombre = 'talla' LIMIT 1),
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__tallas WHERE id = g.tallaid),
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes g
WHERE g.tallaid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    g.id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 2 AND nombre = 'longitud' LIMIT 1),
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__longitudes WHERE id = g.longitudid),
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes g
WHERE g.longitudid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    g.id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 2 AND nombre = 'contorno' LIMIT 1),
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__contornos WHERE id = g.contornoid),
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes g
WHERE g.contornoid IS NOT NULL;

-- Migrar mantas
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_elementos (
    id, active, fupdated, tipo_elemento_id, empresa_id, responsable_id, 
    norma_id, color_id, marca_id, estado_id, codigo, lote, 
    fabricacion, tipo_serial, comentario, fcreated
)
SELECT 
    m.id, m.active, m.fupdated, 3 as tipo_elemento_id, m.empresaid, m.responsableid, 
    m.normaid, m.colorid, m.marcaid, m.estadoid, m.codigo, m.lote, 
    m.fabricacion, m.tipoSerial, m.comentario, m.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas m
ON DUPLICATE KEY UPDATE 
    tipo_elemento_id = VALUES(tipo_elemento_id),
    empresa_id = VALUES(empresa_id),
    responsable_id = VALUES(responsable_id),
    norma_id = VALUES(norma_id),
    color_id = VALUES(color_id),
    marca_id = VALUES(marca_id),
    estado_id = VALUES(estado_id),
    codigo = VALUES(codigo),
    lote = VALUES(lote),
    fabricacion = VALUES(fabricacion),
    tipo_serial = VALUES(tipo_serial),
    comentario = VALUES(comentario);

-- Migrar atributos de mantas (similar para cobertores)
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    m.id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 3 AND nombre = 'largo' LIMIT 1),
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__largos WHERE id = m.largoid),
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas m
WHERE m.largoid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    m.id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 3 AND nombre = 'ancho' LIMIT 1),
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__anchos WHERE id = m.anchoid),
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas m
WHERE m.anchoid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    m.id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 3 AND nombre = 'separacion' LIMIT 1),
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__separaciones WHERE id = m.separacionid),
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas m
WHERE m.separacionid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    m.id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 3 AND nombre = 'forma' LIMIT 1),
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__formas WHERE id = m.formaid),
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas m
WHERE m.formaid IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 3 AND nombre = 'espesor' LIMIT 1),
    espesor,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas
WHERE espesor IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 3 AND nombre = 'estilo' LIMIT 1),
    estilo,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas
WHERE estilo IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 3 AND nombre = 'elongacion' LIMIT 1),
    elongacion,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas
WHERE elongacion IS NOT NULL;

INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 3 AND nombre = 'calibre' LIMIT 1),
    calibre,
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas
WHERE calibre IS NOT NULL;

-- Migrar cobertores (similar a mantas)
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_elementos (
    id, active, fupdated, tipo_elemento_id, empresa_id, responsable_id, 
    norma_id, color_id, marca_id, estado_id, codigo, lote, 
    fabricacion, tipo_serial, comentario, fcreated
)
SELECT 
    c.id, c.active, c.fupdated, 4 as tipo_elemento_id, c.empresaid, c.responsableid, 
    c.normaid, c.colorid, c.marcaid, c.estadoid, c.codigo, c.lote, 
    c.fabricacion, c.tipoSerial, c.comentario, c.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores c
ON DUPLICATE KEY UPDATE 
    tipo_elemento_id = VALUES(tipo_elemento_id),
    empresa_id = VALUES(empresa_id),
    responsable_id = VALUES(responsable_id),
    norma_id = VALUES(norma_id),
    color_id = VALUES(color_id),
    marca_id = VALUES(marca_id),
    estado_id = VALUES(estado_id),
    codigo = VALUES(codigo),
    lote = VALUES(lote),
    fabricacion = VALUES(fabricacion),
    tipo_serial = VALUES(tipo_serial),
    comentario = VALUES(comentario);

-- Migrar atributos de cobertores (similar a mantas)
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento (
    elemento_id, atributo_tipo_id, valor, fcreated
)
SELECT 
    c.id, 
    (SELECT id FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo 
     WHERE tipo_elemento_id = 4 AND nombre = 'largo' LIMIT 1),
    (SELECT name FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__largos WHERE id = c.largoid),
    NOW()
FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores c
WHERE c.largoid IS NOT NULL;

-- ... (continuar con los demás atributos de cobertores de la misma forma que con mantas)

-- 5. Migración de estados de solicitud
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_estados_solicitud (
    id, active, fupdated, nombre, descripcion, fcreated
)
SELECT id, active, fupdated, name, descr, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__solicitudesestados
UNION
SELECT id, active, fupdated, name, descr, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__solicitudesestados
UNION
SELECT id, active, fupdated, name, descr, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__solicitudesestados
UNION
SELECT id, active, fupdated, name, descr, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__solicitudesestados
UNION
SELECT id, active, fupdated, name, descr, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_solicitudes__estados
ON DUPLICATE KEY UPDATE 
    nombre = VALUES(nombre),
    descripcion = VALUES(descripcion);

-- 6. Migración de solicitudes

-- Migrar solicitudes de botas
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes (
    id, active, fupdated, codigo, ingreso, elemento_id, 
    responsable_id, funcionario_id, estado_id, comentario, grupo, fcreated
)
SELECT 
    s.id, s.active, s.fupdated, s.codigo, s.ingreso, s.elementoid, 
    s.responsableid, s.funcionarioid, s.estadoid, s.comentario, s.groupo, s.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__solicitudes s
ON DUPLICATE KEY UPDATE 
    codigo = VALUES(codigo),
    ingreso = VALUES(ingreso),
    elemento_id = VALUES(elemento_id),
    responsable_id = VALUES(responsable_id),
    funcionario_id = VALUES(funcionario_id),
    estado_id = VALUES(estado_id),
    comentario = VALUES(comentario),
    grupo = VALUES(grupo);

-- Migrar solicitudes de guantes
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes (
    id, active, fupdated, codigo, ingreso, elemento_id, 
    responsable_id, funcionario_id, estado_id, comentario, grupo, fcreated
)
SELECT 
    s.id, s.active, s.fupdated, s.codigo, s.ingreso, s.elementoid, 
    s.responsableid, s.funcionarioid, s.estadoid, s.comentario, s.groupo, s.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__solicitudes s
ON DUPLICATE KEY UPDATE 
    codigo = VALUES(codigo),
    ingreso = VALUES(ingreso),
    elemento_id = VALUES(elemento_id),
    responsable_id = VALUES(responsable_id),
    funcionario_id = VALUES(funcionario_id),
    estado_id = VALUES(estado_id),
    comentario = VALUES(comentario),
    grupo = VALUES(grupo);

-- Migrar solicitudes de mantas
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes (
    id, active, fupdated, codigo, ingreso, elemento_id, 
    responsable_id, funcionario_id, estado_id, comentario, grupo, fcreated
)
SELECT 
    s.id, s.active, s.fupdated, s.codigo, s.ingreso, s.elementoid, 
    s.responsableid, s.funcionarioid, s.estadoid, s.comentario, s.groupo, s.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__solicitudes s
ON DUPLICATE KEY UPDATE 
    codigo = VALUES(codigo),
    ingreso = VALUES(ingreso),
    elemento_id = VALUES(elemento_id),
    responsable_id = VALUES(responsable_id),
    funcionario_id = VALUES(funcionario_id),
    estado_id = VALUES(estado_id),
    comentario = VALUES(comentario),
    grupo = VALUES(grupo);

-- Migrar solicitudes de cobertores
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes (
    id, active, fupdated, codigo, ingreso, elemento_id, 
    responsable_id, funcionario_id, estado_id, comentario, grupo, fcreated
)
SELECT 
    s.id, s.active, s.fupdated, s.codigo, s.ingreso, s.elementoid, 
    s.responsableid, s.funcionarioid, s.estadoid, s.comentario, s.groupo, s.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__solicitudes s
ON DUPLICATE KEY UPDATE 
    codigo = VALUES(codigo),
    ingreso = VALUES(ingreso),
    elemento_id = VALUES(elemento_id),
    responsable_id = VALUES(responsable_id),
    funcionario_id = VALUES(funcionario_id),
    estado_id = VALUES(estado_id),
    comentario = VALUES(comentario),
    grupo = VALUES(grupo);

-- 7. Migración de estados de ensayo
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_estados_ensayo (
    id, active, fupdated, nombre, descripcion, fcreated
)
SELECT id, active, fupdated, name, descr, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__ensayosestados
UNION
SELECT id, active, fupdated, name, descr, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__ensayosestados
UNION
SELECT id, active, fupdated, name, descr, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__ensayosestados
UNION
SELECT id, active, fupdated, name, descr, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__ensayosestados
UNION
SELECT id, active, fupdated, name, descr, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_ensayos__estados
ON DUPLICATE KEY UPDATE 
    nombre = VALUES(nombre),
    descripcion = VALUES(descripcion);

-- 8. Migración de ensayos

-- Migrar ensayos de botas
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_ensayos (
    id, active, fupdated, codigo, solicitud_id, elemento_id, 
    estado_id, na, Ima, Isda, Ra, Oa, nb, Imb, Isdb, Rb, Ob, 
    Vm, Vsd, Tm, Tsd, Hm, Hsd, tension_aplicada, tension_limite, 
    corriente_limite, duracion, comentario, fcreated
)
SELECT 
    e.id, e.active, e.fupdated, e.codigo, e.solicitudid, e.elementoid, 
    e.estadoid, e.na, e.Ima, e.Isda, e.Ra, e.Oa, e.nb, e.Imb, e.Isdb, e.Rb, e.Ob, 
    e.Vm, e.Vsd, e.Tm, e.Tsd, e.Hm, e.Hsd, e.tensionaplicada, e.tensionlimite, 
    e.corrientelimite, e.duracion, e.comentario, e.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__ensayos e
ON DUPLICATE KEY UPDATE 
    codigo = VALUES(codigo),
    solicitud_id = VALUES(solicitud_id),
    elemento_id = VALUES(elemento_id),
    estado_id = VALUES(estado_id),
    na = VALUES(na),
    Ima = VALUES(Ima),
    Isda = VALUES(Isda),
    Ra = VALUES(Ra),
    Oa = VALUES(Oa),
    nb = VALUES(nb),
    Imb = VALUES(Imb),
    Isdb = VALUES(Isdb),
    Rb = VALUES(Rb),
    Ob = VALUES(Ob),
    Vm = VALUES(Vm),
    Vsd = VALUES(Vsd),
    Tm = VALUES(Tm),
    Tsd = VALUES(Tsd),
    Hm = VALUES(Hm),
    Hsd = VALUES(Hsd),
    tension_aplicada = VALUES(tension_aplicada),
    tension_limite = VALUES(tension_limite),
    corriente_limite = VALUES(corriente_limite),
    duracion = VALUES(duracion),
    comentario = VALUES(comentario);

-- Migrar ensayos de guantes
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_ensayos (
    id, active, fupdated, codigo, solicitud_id, elemento_id, 
    estado_id, na, Ima, Isda, Ra, Oa, nb, Imb, Isdb, Rb, Ob, 
    Vm, Vsd, Tm, Tsd, Hm, Hsd, tension_aplicada, tension_limite, 
    corriente_limite, duracion, comentario, fcreated
)
SELECT 
    e.id, e.active, e.fupdated, e.codigo, e.solicitudid, e.elementoid, 
    e.estadoid, e.na, e.Ima, e.Isda, e.Ra, e.Oa, e.nb, e.Imb, e.Isdb, e.Rb, e.Ob, 
    e.Vm, e.Vsd, e.Tm, e.Tsd, e.Hm, e.Hsd, e.tensionaplicada, e.tensionlimite, 
    e.corrientelimite, e.duracion, e.comentario, e.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_ensayos e
ON DUPLICATE KEY UPDATE 
    codigo = VALUES(codigo),
    solicitud_id = VALUES(solicitud_id),
    elemento_id = VALUES(elemento_id),
    estado_id = VALUES(estado_id),
    na = VALUES(na),
    Ima = VALUES(Ima),
    Isda = VALUES(Isda),
    Ra = VALUES(Ra),
    Oa = VALUES(Oa),
    nb = VALUES(nb),
    Imb = VALUES(Imb),
    Isdb = VALUES(Isdb),
    Rb = VALUES(Rb),
    Ob = VALUES(Ob),
    Vm = VALUES(Vm),
    Vsd = VALUES(Vsd),
    Tm = VALUES(Tm),
    Tsd = VALUES(Tsd),
    Hm = VALUES(Hm),
    Hsd = VALUES(Hsd),
    tension_aplicada = VALUES(tension_aplicada),
    tension_limite = VALUES(tension_limite),
    corriente_limite = VALUES(corriente_limite),
    duracion = VALUES(duracion),
    comentario = VALUES(comentario);

-- Migrar ensayos de mantas
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_ensayos (
    id, active, fupdated, codigo, solicitud_id, elemento_id, 
    estado_id, na, Ima, Isda, Ra, Oa, nb, Imb, Isdb, Rb, Ob, 
    Vm, Vsd, Tm, Tsd, Hm, Hsd, tension_aplicada, tension_limite, 
    corriente_limite, duracion, comentario, fcreated
)
SELECT 
    e.id, e.active, e.fupdated, e.codigo, e.solicitudid, e.elementoid, 
    e.estadoid, e.na, e.Ima, e.Isda, e.Ra, e.Oa, e.nb, e.Imb, e.Isdb, e.Rb, e.Ob, 
    e.Vm, e.Vsd, e.Tm, e.Tsd, e.Hm, e.Hsd, e.tensionaplicada, e.tensionlimite, 
    e.corrientelimite, e.duracion, e.comentario, e.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__ensayos e
ON DUPLICATE KEY UPDATE 
    codigo = VALUES(codigo),
    solicitud_id = VALUES(solicitud_id),
    elemento_id = VALUES(elemento_id),
    estado_id = VALUES(estado_id),
    na = VALUES(na),
    Ima = VALUES(Ima),
    Isda = VALUES(Isda),
    Ra = VALUES(Ra),
    Oa = VALUES(Oa),
    nb = VALUES(nb),
    Imb = VALUES(Imb),
    Isdb = VALUES(Isdb),
    Rb = VALUES(Rb),
    Ob = VALUES(Ob),
    Vm = VALUES(Vm),
    Vsd = VALUES(Vsd),
    Tm = VALUES(Tm),
    Tsd = VALUES(Tsd),
    Hm = VALUES(Hm),
    Hsd = VALUES(Hsd),
    tension_aplicada = VALUES(tension_aplicada),
    tension_limite = VALUES(tension_limite),
    corriente_limite = VALUES(corriente_limite),
    duracion = VALUES(duracion),
    comentario = VALUES(comentario);

-- Migrar ensayos de cobertores
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_ensayos (
    id, active, fupdated, codigo, solicitud_id, elemento_id, 
    estado_id, na, Ima, Isda, Ra, Oa, nb, Imb, Isdb, Rb, Ob, 
    Vm, Vsd, Tm, Tsd, Hm, Hsd, tension_aplicada, tension_limite, 
    corriente_limite, duracion, comentario, fcreated
)
SELECT 
    e.id, e.active, e.fupdated, e.codigo, e.solicitudid, e.elementoid, 
    e.estadoid, e.na, e.Ima, e.Isda, e.Ra, e.Oa, e.nb, e.Imb, e.Isdb, e.Rb, e.Ob, 
    e.Vm, e.Vsd, e.Tm, e.Tsd, e.Hm, e.Hsd, e.tensionaplicada, e.tensionlimite, 
    e.corrientelimite, e.duracion, e.comentario, e.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__ensayos e
ON DUPLICATE KEY UPDATE 
    codigo = VALUES(codigo),
    solicitud_id = VALUES(solicitud_id),
    elemento_id = VALUES(elemento_id),
    estado_id = VALUES(estado_id),
    na = VALUES(na),
    Ima = VALUES(Ima),
    Isda = VALUES(Isda),
    Ra = VALUES(Ra),
    Oa = VALUES(Oa),
    nb = VALUES(nb),
    Imb = VALUES(Imb),
    Isdb = VALUES(Isdb),
    Rb = VALUES(Rb),
    Ob = VALUES(Ob),
    Vm = VALUES(Vm),
    Vsd = VALUES(Vsd),
    Tm = VALUES(Tm),
    Tsd = VALUES(Tsd),
    Hm = VALUES(Hm),
    Hsd = VALUES(Hsd),
    tension_aplicada = VALUES(tension_aplicada),
    tension_limite = VALUES(tension_limite),
    corriente_limite = VALUES(corriente_limite),
    duracion = VALUES(duracion),
    comentario = VALUES(comentario);

-- 9. Migración de perfiles de usuario
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_perfiles_usuario (
    id, active, fupdated, nombre, descripcion, fcreated
)
SELECT id, active, fupdated, name, descr, fcreated 
FROM db_hancoeppmodel_app__pc_emcali.tbl_usuarios__perfiles
ON DUPLICATE KEY UPDATE 
    nombre = VALUES(nombre),
    descripcion = VALUES(descripcion);

-- 10. Migración de usuarios
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_usuarios (
    id, active, fupdated, perfil_id, persona_id, username, 
    password, actToken, rstToken, verified, hash, fcreated
)
SELECT 
    u.id, u.active, u.fupdated, u.profileid, u.personaid, u.username, 
    u.password, u.actToken, u.rstToken, u.verified, u.hash, u.fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_usuarios u
ON DUPLICATE KEY UPDATE 
    perfil_id = VALUES(perfil_id),
    persona_id = VALUES(persona_id),
    username = VALUES(username),
    password = VALUES(password),
    actToken = VALUES(actToken),
    rstToken = VALUES(rstToken),
    verified = VALUES(verified),
    hash = VALUES(hash);

-- 11. Migración de sensores
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_sensores (
    id, active, fupdated, temperatura1, humedad1, temperatura2, humedad2, fcreated
)
SELECT 
    id, active, fupdated, temperatura1, humedad1, temperatura2, humedad2, fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_sensores
ON DUPLICATE KEY UPDATE 
    temperatura1 = VALUES(temperatura1),
    humedad1 = VALUES(humedad1),
    temperatura2 = VALUES(temperatura2),
    humedad2 = VALUES(humedad2);

-- 12. Migración de consultas
INSERT IGNORE INTO db_hancoeppmodel_app__pc_emcali__export.tbl_consultas (
    id, active, fupdated, nombre, consulta, descripcion, query, fcreated
)
SELECT 
    id, active, fupdated, name, consulta, descr, query, fcreated
FROM db_hancoeppmodel_app__pc_emcali.tbl_consultas
ON DUPLICATE KEY UPDATE 
    nombre = VALUES(nombre),
    consulta = VALUES(consulta),
    descripcion = VALUES(descripcion),
    query = VALUES(query);

-- 13. Reactivar restricciones de clave foránea
SET FOREIGN_KEY_CHECKS = 1;

-- 14. Actualizar secuencias de auto-incremento (para evitar conflictos en futuras inserciones)
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_empresas;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_empresas AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Repetir para otras tablas principales...
-- 14. Continuación de actualización de secuencias de auto-incremento

-- Actualizar secuencia para tbl_personas
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_personas;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_personas AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_tipos_elemento
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_elemento;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_elemento AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_normas
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_normas;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_normas AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_colores
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_colores;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_colores AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_marcas
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_marcas;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_marcas AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_estados_elemento
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_estados_elemento;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_estados_elemento AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_tipos_atributo
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_tipos_atributo AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_elementos
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_elementos;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_elementos AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_atributos_elemento
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_atributos_elemento AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_estados_solicitud
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_estados_solicitud;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_estados_solicitud AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_solicitudes
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_estados_ensayo
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_estados_ensayo;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_estados_ensayo AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_ensayos
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_ensayos;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_ensayos AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_perfiles_usuario
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_perfiles_usuario;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_perfiles_usuario AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_usuarios
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_usuarios;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_usuarios AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_sensores
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_sensores;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_sensores AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- Actualizar secuencia para tbl_consultas
SELECT @max_id := MAX(id) FROM db_hancoeppmodel_app__pc_emcali__export.tbl_consultas;
SET @sql = CONCAT('ALTER TABLE db_hancoeppmodel_app__pc_emcali__export.tbl_consultas AUTO_INCREMENT = ', @max_id + 1);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- 15. Verificación de migración (consultas de validación)

-- Verificar conteos básicos
SELECT 'Empresas' as tabla, COUNT(*) as original FROM db_hancoeppmodel_app__pc_emcali.tbl_empresas
UNION
SELECT 'Empresas (nuevo)' as tabla, COUNT(*) as nuevo FROM db_hancoeppmodel_app__pc_emcali__export.tbl_empresas

UNION

SELECT 'Personas' as tabla, COUNT(*) as original FROM db_hancoeppmodel_app__pc_emcali.tbl_personas
UNION
SELECT 'Personas (nuevo)' as tabla, COUNT(*) as nuevo FROM db_hancoeppmodel_app__pc_emcali__export.tbl_personas

UNION

SELECT 'Botas' as tabla, COUNT(*) as original FROM db_hancoeppmodel_app__pc_emcali.tbl_botas
UNION
SELECT 'Botas (nuevo)' as tabla, COUNT(*) as nuevo FROM db_hancoeppmodel_app__pc_emcali__export.tbl_elementos WHERE tipo_elemento_id = 1

UNION

SELECT 'Guantes' as tabla, COUNT(*) as original FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes
UNION
SELECT 'Guantes (nuevo)' as tabla, COUNT(*) as nuevo FROM db_hancoeppmodel_app__pc_emcali__export.tbl_elementos WHERE tipo_elemento_id = 2

UNION

SELECT 'Mantas' as tabla, COUNT(*) as original FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas
UNION
SELECT 'Mantas (nuevo)' as tabla, COUNT(*) as nuevo FROM db_hancoeppmodel_app__pc_emcali__export.tbl_elementos WHERE tipo_elemento_id = 3

UNION

SELECT 'Cobertores' as tabla, COUNT(*) as original FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores
UNION
SELECT 'Cobertores (nuevo)' as tabla, COUNT(*) as nuevo FROM db_hancoeppmodel_app__pc_emcali__export.tbl_elementos WHERE tipo_elemento_id = 4

UNION

SELECT 'Solicitudes' as tabla, COUNT(*) as original FROM (
    SELECT id FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__solicitudes
    UNION SELECT id FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__solicitudes
    UNION SELECT id FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__solicitudes
    UNION SELECT id FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__solicitudes
    UNION SELECT id FROM db_hancoeppmodel_app__pc_emcali.tbl_solicitudes
) as original
UNION
SELECT 'Solicitudes (nuevo)' as tabla, COUNT(*) as nuevo FROM db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes

UNION

SELECT 'Ensayos' as tabla, COUNT(*) as original FROM (
    SELECT id FROM db_hancoeppmodel_app__pc_emcali.tbl_botas__ensayos
    UNION SELECT id FROM db_hancoeppmodel_app__pc_emcali.tbl_guantes__ensayos
    UNION SELECT id FROM db_hancoeppmodel_app__pc_emcali.tbl_mantas__ensayos
    UNION SELECT id FROM db_hancoeppmodel_app__pc_emcali.tbl_cobertores__ensayos
    UNION SELECT id FROM db_hancoeppmodel_app__pc_emcali.tbl_ensayos
) as original
UNION
SELECT 'Ensayos (nuevo)' as tabla, COUNT(*) as nuevo FROM db_hancoeppmodel_app__pc_emcali__export.tbl_ensayos;

-- 16. Verificación de relaciones clave

-- Verificar elementos sin empresa
SELECT 'Elementos sin empresa' as problema, COUNT(*) as cantidad 
FROM db_hancoeppmodel_app__pc_emcali__export.tbl_elementos e
LEFT JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_empresas emp ON e.empresa_id = emp.id
WHERE emp.id IS NULL AND e.empresa_id IS NOT NULL;

-- Verificar elementos sin responsable
SELECT 'Elementos sin responsable' as problema, COUNT(*) as cantidad 
FROM db_hancoeppmodel_app__pc_emcali__export.tbl_elementos e
LEFT JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_personas p ON e.responsable_id = p.id
WHERE p.id IS NULL AND e.responsable_id IS NOT NULL;

-- Verificar solicitudes sin elemento
SELECT 'Solicitudes sin elemento' as problema, COUNT(*) as cantidad 
FROM db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes s
LEFT JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_elementos e ON s.elemento_id = e.id
WHERE e.id IS NULL AND s.elemento_id IS NOT NULL;

-- Verificar ensayos sin solicitud
SELECT 'Ensayos sin solicitud' as problema, COUNT(*) as cantidad 
FROM db_hancoeppmodel_app__pc_emcali__export.tbl_ensayos en
LEFT JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes s ON en.solicitud_id = s.id
WHERE s.id IS NULL AND en.solicitud_id IS NOT NULL;

-- Verificar usuarios sin persona asociada
SELECT 'Usuarios sin persona' as problema, COUNT(*) as cantidad 
FROM db_hancoeppmodel_app__pc_emcali__export.tbl_usuarios u
LEFT JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_personas p ON u.persona_id = p.id
WHERE p.id IS NULL AND u.persona_id IS NOT NULL;

-- 17. Corrección de posibles problemas identificados

-- Si hay elementos sin empresa pero con empresa_id (ejemplo de cómo corregir)
/*
UPDATE db_hancoeppmodel_app__pc_emcali__export.tbl_elementos e
SET e.empresa_id = NULL
WHERE e.empresa_id IS NOT NULL
AND NOT EXISTS (SELECT 1 FROM db_hancoeppmodel_app__pc_emcali__export.tbl_empresas emp WHERE emp.id = e.empresa_id);
*/

-- Si hay solicitudes sin elemento (ejemplo de cómo corregir)
/*
UPDATE db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes s
SET s.elemento_id = NULL
WHERE s.elemento_id IS NOT NULL
AND NOT EXISTS (SELECT 1 FROM db_hancoeppmodel_app__pc_emcali__export.tbl_elementos e WHERE e.id = s.elemento_id);
*/

-- 18. Finalización del proceso
SELECT 'Migración completada' as mensaje;

-- Opcional: Generar reporte de posibles problemas
SELECT 'REPORTE POST-MIGRACIÓN' as titulo;

SELECT 'Registros con posibles problemas de relación' as subtitulo;

-- Elementos con relaciones rotas
SELECT 
    'Elemento sin empresa' as problema,
    e.id as elemento_id,
    e.codigo as elemento_codigo,
    e.empresa_id as empresa_id_no_existe
FROM db_hancoeppmodel_app__pc_emcali__export.tbl_elementos e
LEFT JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_empresas emp ON e.empresa_id = emp.id
WHERE emp.id IS NULL AND e.empresa_id IS NOT NULL

UNION ALL

SELECT 
    'Elemento sin responsable' as problema,
    e.id as elemento_id,
    e.codigo as elemento_codigo,
    e.responsable_id as responsable_id_no_existe
FROM db_hancoeppmodel_app__pc_emcali__export.tbl_elementos e
LEFT JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_personas p ON e.responsable_id = p.id
WHERE p.id IS NULL AND e.responsable_id IS NOT NULL

UNION ALL

SELECT 
    'Solicitud sin elemento' as problema,
    s.id as solicitud_id,
    s.codigo as solicitud_codigo,
    s.elemento_id as elemento_id_no_existe
FROM db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes s
LEFT JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_elementos e ON s.elemento_id = e.id
WHERE e.id IS NULL AND s.elemento_id IS NOT NULL

UNION ALL

SELECT 
    'Ensayo sin solicitud' as problema,
    en.id as ensayo_id,
    en.codigo as ensayo_codigo,
    en.solicitud_id as solicitud_id_no_existe
FROM db_hancoeppmodel_app__pc_emcali__export.tbl_ensayos en
LEFT JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_solicitudes s ON en.solicitud_id = s.id
WHERE s.id IS NULL AND en.solicitud_id IS NOT NULL

UNION ALL

SELECT 
    'Usuario sin persona' as problema,
    u.id as usuario_id,
    u.username as usuario_nombre,
    u.persona_id as persona_id_no_existe
FROM db_hancoeppmodel_app__pc_emcali__export.tbl_usuarios u
LEFT JOIN db_hancoeppmodel_app__pc_emcali__export.tbl_personas p ON u.persona_id = p.id
WHERE p.id IS NULL AND u.persona_id IS NOT NULL;

-- 19. Recomendaciones finales
SELECT 'RECOMENDACIONES POST-MIGRACIÓN' as titulo;

SELECT '1. Revisar el reporte de problemas anterior y corregir manualmente las relaciones rotas' as recomendacion
UNION ALL
SELECT '2. Verificar que todos los procesos de negocio funcionen correctamente con la nueva estructura'
UNION ALL
SELECT '3. Realizar pruebas exhaustivas con usuarios clave antes de poner en producción'
UNION ALL
SELECT '4. Considerar mantener la base de datos original como respaldo durante un periodo de transición'
UNION ALL
SELECT '5. Actualizar cualquier aplicación o reporte que acceda directamente a la base de datos para usar la nueva estructura';