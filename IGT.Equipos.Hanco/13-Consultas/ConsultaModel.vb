Imports System.Collections.Generic
Imports IGT.Equipos.Core

Public Class ConsultasModel
    Private _db As New DatabaseMySQL()

    ' Diccionario con las 40 consultas
    Public ReadOnly Property Consultas As Dictionary(Of String, (Nombre As String, Descripcion As String, Query As String))
        Get
            Return New Dictionary(Of String, (String, String, String)) From {
                {"LGE", ("Listado general de Elementos (M y G)",
                         "Listado de la base de datos total de los elementos entregados y/o ensayados por el laboratorio y que pertenecen al cliente. NO SE PERMITE LA CONSULTA A DATOS QUE PERTENEZCAN A OTROS CLIENTES DEL LABORATORIO (Guantes y Mangas)",
                         GetQueryLGE())},
                {"LGEC", ("Listado general de Elementos en buen estado (Conformes) (M y G)",
                          "Listado de la base de datos total de los elementos ensayados por el laboratorio y que sus resultados en estos elementos son conformes a lo que exige la norma ASTM-F49620. (Guantes y Mangas)",
                          GetQueryLGEC())},
                {"LGENC", ("Listado general de Elementos en falla (NO Conformes) (M y G)",
                           "Listado de la base de datos total de los elementos ensayados por el laboratorio y que sus resultados en estos elementos son NO conformes a lo que exige la norma ASTM-F49620. (Guantes y Mangas)",
                           GetQueryLGENC())},
                {"LGME", ("Listado general de una marca de elemento (M y G)",
                          "Listado de la base de datos total de los elementos ensayados por el laboratorio Y que tienen la misma marca. (Guantes y Mangas)",
                          GetQueryLGME())},
                {"LGMEC", ("Listado general de una marca de elemento en buen estado (M y G)",
                           "Listado de la base de datos total de los elementos ensayados por el laboratorio, que tienen la misma marca y que sus resultados en estos elementos son conformes a lo que exige la norma ASTM-F49620. (Guantes y Mangas)",
                           GetQueryLGMEC())},
                {"LGMENC", ("Listado general de una marca de elemento en mal estado (M y G)",
                            "Listado de la base de datos total de los elementos ensayados por el laboratorio, que tienen la misma marca y que sus resultados en estos elementos son NO conformes a lo que exige la norma ASTM-F49620. (Guantes y Mangas)",
                            GetQueryLGMENC())},
                {"LGCE", ("Listado general de una clase de elemento (M y G)",
                          "Listado de la base de datos total de los elementos ensayados por el laboratorio y que tienen la misma Clase. (Guantes y Mangas)",
                          GetQueryLGCE())},
                {"LGCEC", ("Listado general de una clase de elemento en buen estado (M y G)",
                           "Listado de la base de datos total de los elementos ensayados por el laboratorio, que tienen la misma Clase y que sus resultados en estos elementos son conformes a lo que exige la norma ASTM-F49620. (Guantes y Mangas)",
                           GetQueryLGCEC())},
                {"LGCENC", ("Listado general de una clase de elemento en mal estado (M y G)",
                            "Listado de la base de datos total de los elementos ensayados por el laboratorio, que tienen la misma Clase y que sus resultados en estos elementos son NO conformes a lo que exige la norma ASTM-F49620. (Guantes y Mangas)",
                            GetQueryLGCENC())},
                {"LGEPE", ("Listado general de elementos pendientes de ensayar (M y G)",
                           "Listado de la base de datos total de los elementos entregados y estan pendientes de ser ensayados por el laboratorio y que pertenecen al cliente. (Guantes y Mangas)",
                           GetQueryLGEPE())},
                {"LPE", ("Listado Personal ó por funcionario de Elementos (M y G)",
                         "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados.",
                         GetQueryLPE())},
                {"LPEC", ("Listado Personal ó por funcionario de Elementos en buen estado (M y G)",
                          "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos pertenecen a la misma empresa y que sus resultados en estos ensayos son conformes a lo que exige la norma ASTM-F49620",
                          GetQueryLPEC())},
                {"LPENC", ("Listado Personal ó por funcionario de Elementos en falla (M y G)",
                           "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos pertenecen a la misma empresa y que sus resultados en estos ensayos son NO conformes a lo que exige la norma ASTM-F49620",
                           GetQueryLPENC())},
                {"LPME", ("Listado Personal ó por funcionario de una marca de elemento (M y G)",
                          "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva, son de la misma marca y que son entregados al laboratorio para ser ensayados. Pertenecen a la misma empresa.",
                          GetQueryLPME())},
                {"LPMEC", ("Listado Personal ó por funcionario de una marca de elemento en buen estado (M y G)",
                           "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma marca, pertenecen a la misma empresa y que sus resultados en estos ensayos son conformes a lo que exige la norma ASTM-F49620",
                           GetQueryLPMEC())},
                {"LPMENC", ("Listado Personal ó por funcionario de una marca de elemento en mal estado (M y G)",
                            "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma marca, pertenecen a la misma empresa y que sus resultados en estos ensayos son NO conformes a lo que exige la norma ASTM-F49620",
                            GetQueryLPMENC())},
                {"LPCE", ("Listado Personal ó por funcionario de una clase de elemento (M y G)",
                          "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma clase y Pertenecen a la misma empresa.",
                          GetQueryLPCE())},
                {"LPCEC", ("Listado Personal ó por funcionario de una clase de elemento en buen estado (M y G)",
                           "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma clase, pertenecen a la misma empresa y que sus resultados en estos ensayos son conformes a lo que exige la norma ASTM-F49620",
                           GetQueryLPCEC())},
                {"LPCENC", ("Listado Personal ó por funcionario de una clase de elemento en mal estado (M y G)",
                            "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayos. Los elementos son de la misma clase, pertenecen a la misma empresa y que sus resultados en estos ensayos son NO conformes a lo que exige la norma ASTM-F49620",
                            GetQueryLPCENC())},
                {"LPEPE", ("Listado Personal ó por funcionario de elementos pendientes de ensayar (M y G)",
                           "Listado de la base de datos a un funcionario de los elementos entregados y estan pendientes de ser ensayados por el laboratorio y que pertenecen al cliente.",
                           GetQueryLPEPE())},
                {"LPGE", ("Listado Personal ó por funcionario de Guantes dieléctricos (G)",
                          "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. (Solo para Guantes)",
                          GetQueryLPGE())},
                {"LPGEC", ("Listado Personal ó por funcionario de Guantes dieléctricos en buen estado (G)",
                           "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos pertenecen a la misma empresa y que sus resultados en estos ensayos son conformes a lo que exige la norma ASTM-F49620. (Solo para Guantes)",
                           GetQueryLPGEC())},
                {"LPGENC", ("Listado Personal ó por funcionario de Guantes dieléctricos en falla (G)",
                            "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos pertenecen a la misma empresa y que sus resultados en estos ensayos son NO conformes a lo que exige la norma ASTM-F49620. (Solo para Guantes)",
                            GetQueryLPGENC())},
                {"LPGME", ("Listado Personal ó por funcionario de una marca de Guantes dieléctricos (G)",
                           "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva, son de la misma marca y que son entregados al laboratorio para ser ensayados. Pertenecen a la misma empresa. (Solo para Guantes)",
                           GetQueryLPGME())},
                {"LPGMEC", ("Listado Personal ó por funcionario de una marca de Guantes dieléctricos en buen estado (G)",
                            "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma marca, pertenecen a la misma empresa y que sus resultados en estos ensayos son conformes a lo que exige la norma ASTM-F49620. (Solo para Guantes)",
                            GetQueryLPGMEC())},
                {"LPGMENC", ("Listado Personal ó por funcionario de una marca de Guantes dieléctricos en mal estado (G)",
                             "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma marca, pertenecen a la misma empresa y que sus resultados en estos ensayos son NO conformes a lo que exige la norma ASTM-F49620. (Solo para Guantes)",
                             GetQueryLPGMENC())},
                {"LPGCE", ("Listado Personal ó por funcionario de una clase de Guantes dieléctricos (G)",
                           "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma clase y Pertenecen a la misma empresa. (Solo para Guantes)",
                           GetQueryLPGCE())},
                {"LPGCEC", ("Listado Personal ó por funcionario de una clase de Guantes dieléctricos en buen estado (G)",
                            "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma clase, pertenecen a la misma empresa y que sus resultados en estos ensayos son conformes a lo que exige la norma ASTM-F49620. (Solo para Guantes)",
                            GetQueryLPGCEC())},
                {"LPGCENC", ("Listado Personal ó por funcionario de una clase de Guantes dieléctricos en mal estado (G)",
                             "Listado de los elementos entregados a a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma clase, pertenecen a la misma empresa y que sus resultados en estos ensayos son NO conformes a lo que exige la norma ASTM-F49620. (Solo para Guantes)",
                             GetQueryLPGCENC())},
                {"LPGEPE", ("Listado Personal ó por funcionario de Guantes dieléctricos pendientes de ensayar (G)",
                            "Listado de la base de datos a un funcionario de los elementos entregados y estan pendientes de ser ensayados por el laboratorio y que pertenecen al cliente. (Solo para Guantes)",
                            GetQueryLPGEPE())},
                {"LPMaE", ("Listado Personal ó por funcionario de Mangas dieléctricas (M)",
                           "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. (Solo para Mangas)",
                           GetQueryLPMaE())},
                {"LPMaEC", ("Listado Personal ó por funcionario de Mangas dieléctricas en buen estado (M)",
                            "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos pertenecen a la misma empresa y que sus resultados en estos ensayos son conformes a lo que exige la norma ASTM-F49620. (Solo para Mangas)",
                            GetQueryLPMaEC())},
                {"LPMaENC", ("Listado Personal ó por funcionario de Mangas dieléctricas en falla (M)",
                             "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos pertenecen a la misma empresa y que sus resultados en estos ensayos son NO conformes a lo que exige la norma ASTM-F49620. (Solo para Mangas)",
                             GetQueryLPMaENC())},
                {"LPMME", ("Listado Personal ó por funcionario de una marca de Mangas dieléctricas (M)",
                           "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva, son de la misma marca y que son entregados al laboratorio para ser ensayados. Pertenecen a la misma empresa. (Solo para Mangas)",
                           GetQueryLPMME())},
                {"LPMMEC", ("Listado Personal ó por funcionario de una marca de Mangas dieléctricas en buen estado (M)",
                            "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma marca, pertenecen a la misma empresa y que sus resultados en estos ensayos son conformes a lo que exige la norma ASTM-F49620. (Solo para Mangas)",
                            GetQueryLPMMEC())},
                {"LPMMENC", ("Listado Personal ó por funcionario de una marca de Mangas dieléctricas en mal estado (M)",
                             "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma marca, pertenecen a la misma empresa y que sus resultados en estos ensayos son NO conformes a lo que exige la norma ASTM-F49620. (Solo para Mangas)",
                             GetQueryLPMMENC())},
                {"LPMCE", ("Listado Personal ó por funcionario de una clase de Mangas dieléctricas (M)",
                           "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma clase y Pertenecen a la misma empresa. (Solo para Mangas)",
                           GetQueryLPMCE())},
                {"LPMCEC", ("Listado Personal ó por funcionario de una clase de Mangas dieléctricas en buen estado (M)",
                            "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma clase, pertenecen a la misma empresa y que sus resultados en estos ensayos son conformes a lo que exige la norma ASTM-F49620. (Solo para Mangas)",
                            GetQueryLPMCEC())},
                {"LPMCENC", ("Listado Personal ó por funcionario de una clase de Mangas dieléctricas en mal estado (M)",
                             "Listado de los elementos entregados a un funcionario para sus trabajos en linea viva y que son entregados al laboratorio para ser ensayados. Los elementos son de la misma clase, pertenecen a la misma empresa y que sus resultados en estos ensayos son NO conformes a lo que exige la norma ASTM-F49620. (Solo para Mangas)",
                             GetQueryLPMCENC())},
                {"LPMEPE", ("Listado Personal ó por funcionario de Mangas dieléctricas pendientes de ensayar (M)",
                            "Listado de la base de datos a un funcionario de los elementos entregados y estan pendientes de ser ensayados por el laboratorio y que pertenecen al cliente. (Solo para Mangas)",
                            GetQueryLPMEPE())}
            }
        End Get
    End Property

    Public Function ObtenerClases() As DataTable
        Dim query = $"SELECT DISTINCT clase FROM {App.DatabaseName}tbl_normas WHERE active = 1 ORDER BY clase"
        _db.Get(query)
        Return _db.Data()
    End Function

    Public Function ObtenerMarcas() As DataTable
        Dim query = $"SELECT DISTINCT nombre FROM {App.DatabaseName}tbl_marcas WHERE active = 1 ORDER BY nombre"
        _db.Get(query)
        Return _db.Data()
    End Function

    Public Function EjecutarConsulta(codigoConsulta As String, Optional clase As String = "", Optional marca As String = "") As DataTable
        If Not Consultas.ContainsKey(codigoConsulta) Then
            Throw New ArgumentException($"Código de consulta no válido: {codigoConsulta}")
        End If

        Dim queryBase = Consultas(codigoConsulta).Query
        Dim whereConditions As New List(Of String)

        ' Filtrar por clase si se especificó
        If Not String.IsNullOrEmpty(clase) Then
            whereConditions.Add($"n.clase = '{clase.Replace("'", "''")}'")
        End If

        ' Filtrar por marca si se especificó
        If Not String.IsNullOrEmpty(marca) Then
            whereConditions.Add($"m.nombre = '{marca.Replace("'", "''")}'")
        End If

        ' Agregar condiciones WHERE si existen
        If whereConditions.Count > 0 Then
            If queryBase.Contains("WHERE") Then
                queryBase += " AND " & String.Join(" AND ", whereConditions)
            Else
                queryBase += " WHERE " & String.Join(" AND ", whereConditions)
            End If
        End If

        _db.Get(queryBase)
        Return _db.Data()
    End Function

#Region "Queries específicas para cada consulta"

    Private Function GetQueryLGE() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE', 
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                CASE 
                    WHEN CAST(ae_longitud.valor AS UNSIGNED) >= 460 THEN n.l460
                    WHEN CAST(ae_longitud.valor AS UNSIGNED) >= 410 THEN n.l410
                    WHEN CAST(ae_longitud.valor AS UNSIGNED) >= 360 THEN n.l360
                    WHEN CAST(ae_longitud.valor AS UNSIGNED) >= 280 THEN n.l280
                    ELSE 'NA'
                END AS 'CORRIENTE FALLA',
                ee.nombre AS 'ESTADO',
                emp.empresa AS 'EMPRESA',
                CONCAT(p.nombres, ' ', p.apellidos) AS 'RESPONSABLE',
                DATE_FORMAT(e.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA CREACIÓN'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            LEFT JOIN {App.DatabaseName}tbl_estados_elemento ee ON e.estado_id = ee.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON e.empresa_id = emp.id
            INNER JOIN {App.DatabaseName}tbl_personas p ON e.responsable_id = p.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') AND e.active = 1"
    End Function

    Private Function GetQueryLGEC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1 
              AND ens.Ra = 'C' 
              AND ens.Rb = 'C'"
    End Function

    Private Function GetQueryLGENC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                ens.comentario AS 'OBSERVACIONES',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1 
              AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    Private Function GetQueryLGME() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                ee.nombre AS 'ESTADO',
                emp.empresa AS 'EMPRESA',
                CONCAT(p.nombres, ' ', p.apellidos) AS 'RESPONSABLE',
                DATE_FORMAT(e.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA CREACIÓN'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            LEFT JOIN {App.DatabaseName}tbl_estados_elemento ee ON e.estado_id = ee.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON e.empresa_id = emp.id
            INNER JOIN {App.DatabaseName}tbl_personas p ON e.responsable_id = p.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') AND e.active = 1"
    End Function

    Private Function GetQueryLGMEC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1 
              AND ens.Ra = 'C' 
              AND ens.Rb = 'C'"
    End Function

    Private Function GetQueryLGMENC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                ens.comentario AS 'OBSERVACIONES',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1 
              AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    Private Function GetQueryLGCE() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                ee.nombre AS 'ESTADO',
                emp.empresa AS 'EMPRESA',
                CONCAT(p.nombres, ' ', p.apellidos) AS 'RESPONSABLE',
                DATE_FORMAT(e.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA CREACIÓN'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            LEFT JOIN {App.DatabaseName}tbl_estados_elemento ee ON e.estado_id = ee.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON e.empresa_id = emp.id
            INNER JOIN {App.DatabaseName}tbl_personas p ON e.responsable_id = p.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') AND e.active = 1"
    End Function

    Private Function GetQueryLGCEC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1 
              AND ens.Ra = 'C' 
              AND ens.Rb = 'C'"
    End Function

    Private Function GetQueryLGCENC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                ens.comentario AS 'OBSERVACIONES',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1 
              AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    Private Function GetQueryLGEPE() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                emp.empresa AS 'EMPRESA',
                CONCAT(p.nombres, ' ', p.apellidos) AS 'RESPONSABLE',
                DATE_FORMAT(e.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA CREACIÓN'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON e.empresa_id = emp.id
            INNER JOIN {App.DatabaseName}tbl_personas p ON e.responsable_id = p.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1
              AND e.estado_id IN (SELECT id FROM {App.DatabaseName}tbl_estados_elemento WHERE nombre = 'PENDIENTE')"
    End Function

    ' Continuar con las otras 30 consultas siguiendo el mismo patrón...
    ' Las consultas LPE, LPEC, LPENC, LPME, LPMEC, LPMENC, LPCE, LPCEC, LPCENC, LPEPE
    ' LPGE, LPGEC, LPGENC, LPGME, LPGMEC, LPGMENC, LPGCE, LPGCEC, LPGCENC, LPGEPE
    ' LPMaE, LPMaEC, LPMaENC, LPMME, LPMMEC, LPMMENC, LPMCE, LPMCEC, LPMCENC, LPMEPE

    ' Consultas LPME, LPMEC, LPMENC (Listados Personales por Marca)
    Private Function GetQueryLPME() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                s.codigo AS 'CÓDIGO SOLICITUD',
                DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') AND e.active = 1"
    End Function

    Private Function GetQueryLPMEC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1 
              AND ens.Ra = 'C' 
              AND ens.Rb = 'C'"
    End Function

    Private Function GetQueryLPMENC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                ens.comentario AS 'OBSERVACIONES',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1 
              AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    ' Consultas LPCE, LPCEC, LPCENC (Listados Personales por Clase)
    Private Function GetQueryLPCE() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                s.codigo AS 'CÓDIGO SOLICITUD',
                DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') AND e.active = 1"
    End Function

    Private Function GetQueryLPCEC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nomenbre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1 
              AND ens.Ra = 'C' 
              AND ens.Rb = 'C'"
    End Function

    Private Function GetQueryLPCENC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                ens.comentario AS 'OBSERVACIONES',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1 
              AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    ' Consulta LPEPE (Listado Personal Elementos Pendientes Ensayar)
    Private Function GetQueryLPEPE() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                te.nombre AS 'TIPO',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                s.codigo AS 'CÓDIGO SOLICITUD',
                DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre IN ('Guantes', 'Mangas') 
              AND e.active = 1
              AND e.estado_id IN (SELECT id FROM {App.DatabaseName}tbl_estados_elemento WHERE nombre = 'PENDIENTE')"
    End Function

    ' Consultas LPGE, LPGEC, LPGENC (Listados Personales Guantes)
    Private Function GetQueryLPGE() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                s.codigo AS 'CÓDIGO SOLICITUD',
                DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre = 'Guantes' AND e.active = 1"
    End Function

    Private Function GetQueryLPGEC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.ffuncionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre = 'Guantes' 
              AND e.active = 1 
              AND ens.Ra = 'C' 
              AND ens.Rb = 'C'"
    End Function

    Private Function GetQueryLPGENC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                ens.comentario AS 'OBSERVACIONES',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre = 'Guantes' 
              AND e.active = 1 
              AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    ' Consultas LPGME, LPGMEC, LPGMENC (Listados Personales Guantes por Marca)
    Private Function GetQueryLPGME() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                s.codigo AS 'CÓDIGO SOLICITUD',
                DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre = 'Guantes' AND e.active = 1"
    End Function

    Private Function GetQueryLPGMEC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre = 'Guantes' 
              AND e.active = 1 
              AND ens.Ra = 'C' 
              AND ens.Rb = 'C'"
    End Function

    Private Function GetQueryLPGMENC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                ens.comentario AS 'OBSERVACIONES',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre = 'Guantes' 
              AND e.active = 1 
              AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    ' Consultas LPGCE, LPGCEC, LPGCENC (Listados Personales Guantes por Clase)
    Private Function GetQueryLPGCE() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                s.codigo AS 'CÓDIGO SOLICITUD',
                DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre = 'Guantes' AND e.active = 1"
    End Function

    Private Function GetQueryLPGCEC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre = 'Guantes' 
              AND e.active = 1 
              AND ens.Ra = 'C' 
              AND ens.Rb = 'C'"
    End Function

    Private Function GetQueryLPGCENC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                ens.comentario AS 'OBSERVACIONES',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre = 'Guantes' 
              AND e.active = 1 
              AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    ' Consulta LPGEPE (Listado Personal Guantes Pendientes Ensayar)
    Private Function GetQueryLPGEPE() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                s.codigo AS 'CÓDIGO SOLICITUD',
                DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre = 'Guantes' 
              AND e.active = 1
              AND e.estado_id IN (SELECT id FROM {App.DatabaseName}tbl_estados_elemento WHERE nombre = 'PENDIENTE')"
    End Function

    ' Consultas LPMaE, LPMaEC, LPMaENC (Listados Personales Mangas)
    Private Function GetQueryLPMaE() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_longitud.valor AS 'LONGITUD',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                s.codigo AS 'CÓDIGO SOLICITUD',
                DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
            WHERE te.nombre = 'Mangas' AND e.active = 1"
    End Function

    Private Function GetQueryLPMaEC() As String
        Return $"
    SELECT 
        e.id AS 'ID',
        e.codigo AS 'CÓDIGO EPP',
        n.clase AS 'CLASE',
        n.tension AS 'TENSIÓN',
        m.nombre AS 'MARCA',
        ae_longitud.valor AS 'LONGITUD',
        p_func.codigo AS 'CÓDIGO FUNCIONARIO',
        CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
        emp.empresa AS 'EMPRESA',
        ens.codigo AS 'CÓDIGO ENSAYO',
        ens.Ra AS 'RESULTADO A',
        ens.Rb AS 'RESULTADO B',
        DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
    FROM {App.DatabaseName}tbl_elementos e
    INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
    INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
    LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
    INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
    INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
    INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
    INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
    LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
        AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
    WHERE te.nombre = 'Mangas' 
      AND e.active = 1 
      AND ens.Ra = 'C' 
      AND ens.Rb = 'C'"
    End Function


    ' Consulta 33: Listado Personal de Mangas dieléctricas en falla (M)
    Private Function GetQueryLPMaENC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_largo.valor AS 'LARGO',
                ae_ancho.valor AS 'ANCHO',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                ens.comentario AS 'OBSERVACIONES',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_largo ON ae_largo.elemento_id = e.id 
                AND ae_largo.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'largo')
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_ancho ON ae_ancho.elemento_id = e.id 
                AND ae_ancho.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'ancho')
            WHERE te.nombre = 'Mangas'
              AND e.active = 1 
              AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    ' Consulta 34: Listado Personal de una marca de Mangas dieléctricas (M)
    Private Function GetQueryLPMME() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_largo.valor AS 'LARGO',
                ae_ancho.valor AS 'ANCHO',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                s.codigo AS 'CÓDIGO SOLICITUD',
                DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_largo ON ae_largo.elemento_id = e.id 
                AND ae_largo.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'largo')
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_ancho ON ae_ancho.elemento_id = e.id 
                AND ae_ancho.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'ancho')
            WHERE te.nombre = 'Mangas' AND e.active = 1"
    End Function

    ' Consulta 35: Listado Personal de una marca de Mangas dieléctricas en buen estado (M)
    Private Function GetQueryLPMMEC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_largo.valor AS 'LARGO',
                ae_ancho.valor AS 'ANCHO',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_largo ON ae_largo.elemento_id = e.id 
                AND ae_largo.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'largo')
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_ancho ON ae_ancho.elemento_id = e.id 
                AND ae_ancho.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'ancho')
            WHERE te.nombre = 'Mangas'
              AND e.active = 1 
              AND ens.Ra = 'C' 
              AND ens.Rb = 'C'"
    End Function

    ' Consulta 36: Listado Personal de una marca de Mangas dieléctricas en mal estado (M)
    Private Function GetQueryLPMMENC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_largo.valor AS 'LARGO',
                ae_ancho.valor AS 'ANCHO',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                ens.comentario AS 'OBSERVACIONES',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            INNER JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_largo ON ae_largo.elemento_id = e.id 
                AND ae_largo.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'largo')
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_ancho ON ae_ancho.elemento_id = e.id 
                AND ae_ancho.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'ancho')
            WHERE te.nombre = 'Mangas'
              AND e.active = 1 
              AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    ' Consulta 37: Listado Personal de una clase de Mangas dieléctricas (M)
    Private Function GetQueryLPMCE() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_largo.valor AS 'LARGO',
                ae_ancho.valor AS 'ANCHO',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                s.codigo AS 'CÓDIGO SOLICITUD',
                DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_largo ON ae_largo.elemento_id = e.id 
                AND ae_largo.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'largo')
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_ancho ON ae_ancho.elemento_id = e.id 
                AND ae_ancho.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'ancho')
            WHERE te.nombre = 'Mangas' AND e.active = 1"
    End Function

    ' Consulta 38: Listado Personal de una clase de Mangas dieléctricas en buen estado (M)
    Private Function GetQueryLPMCEC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_largo.valor AS 'LARGO',
                ae_ancho.valor AS 'ANCHO',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_largo ON ae_largo.elemento_id = e.id 
                AND ae_largo.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'largo')
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_ancho ON ae_ancho.elemento_id = e.id 
                AND ae_ancho.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'ancho')
            WHERE te.nombre = 'Mangas'
              AND e.active = 1 
              AND ens.Ra = 'C' 
              AND ens.Rb = 'C'"
    End Function

    ' Consulta 39: Listado Personal de una clase de Mangas dieléctricas en mal estado (M)
    Private Function GetQueryLPMCENC() As String
        Return $"
            SELECT 
                e.id AS 'ID',
                e.codigo AS 'CÓDIGO EPP',
                n.clase AS 'CLASE',
                n.tension AS 'TENSIÓN',
                m.nombre AS 'MARCA',
                ae_largo.valor AS 'LARGO',
                ae_ancho.valor AS 'ANCHO',
                p_func.codigo AS 'CÓDIGO FUNCIONARIO',
                CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
                emp.empresa AS 'EMPRESA',
                ens.codigo AS 'CÓDIGO ENSAYO',
                ens.Ra AS 'RESULTADO A',
                ens.Rb AS 'RESULTADO B',
                ens.comentario AS 'OBSERVACIONES',
                DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
            FROM {App.DatabaseName}tbl_elementos e
            INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
            INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
            INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_largo ON ae_largo.elemento_id = e.id 
                AND ae_largo.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'largo')
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_ancho ON ae_ancho.elemento_id = e.id 
                AND ae_ancho.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'ancho')
            WHERE te.nombre = 'Mangas'
              AND e.active = 1 
              AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    ' Por ejemplo, para LPE:
    Private Function GetQueryLPE() As String
        Return $"
        SELECT 
            e.id AS 'ID',
            e.codigo AS 'CÓDIGO EPP',
            te.nombre AS 'TIPO',
            n.clase AS 'CLASE',
            n.tension AS 'TENSIÓN',
            m.nombre AS 'MARCA',
            ae_longitud.valor AS 'LONGITUD',
            p_func.codigo AS 'CÓDIGO FUNCIONARIO',
            CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
            emp.empresa AS 'EMPRESA',
            s.codigo AS 'CÓDIGO SOLICITUD',
            DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
        FROM {App.DatabaseName}tbl_elementos e
        INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
        INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
        LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
        INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
        INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
        INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
        LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
            AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
        WHERE te.nombre IN ('Guantes', 'Mangas') AND e.active = 1"
    End Function

    ' Para LPEC (Listado Personal de Elementos Conformes):
    Private Function GetQueryLPEC() As String
        Return $"
        SELECT 
            e.id AS 'ID',
            e.codigo AS 'CÓDIGO EPP',
            te.nombre AS 'TIPO',
            n.clase AS 'CLASE',
            n.tension AS 'TENSIÓN',
            m.nombre AS 'MARCA',
            ae_longitud.valor AS 'LONGITUD',
            p_func.codigo AS 'CÓDIGO FUNCIONARIO',
            CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
            emp.empresa AS 'EMPRESA',
            ens.codigo AS 'CÓDIGO ENSAYO',
            ens.Ra AS 'RESULTADO A',
            ens.Rb AS 'RESULTADO B',
            DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
        FROM {App.DatabaseName}tbl_elementos e
        INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
        INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
        LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
        INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
        INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
        INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
        INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
        LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
            AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
        WHERE te.nombre IN ('Guantes', 'Mangas') 
          AND e.active = 1 
          AND ens.Ra = 'C' 
          AND ens.Rb = 'C'"
    End Function

    ' Para LPENC (Listado Personal de Elementos No Conformes):
    Private Function GetQueryLPENC() As String
        Return $"
        SELECT 
            e.id AS 'ID',
            e.codigo AS 'CÓDIGO EPP',
            te.nombre AS 'TIPO',
            n.clase AS 'CLASE',
            n.tension AS 'TENSIÓN',
            m.nombre AS 'MARCA',
            ae_longitud.valor AS 'LONGITUD',
            p_func.codigo AS 'CÓDIGO FUNCIONARIO',
            CONCAT(p_func.nombres, ' ', p_func.apellidos) AS 'FUNCIONARIO',
            emp.empresa AS 'EMPRESA',
            ens.codigo AS 'CÓDIGO ENSAYO',
            ens.Ra AS 'RESULTADO A',
            ens.Rb AS 'RESULTADO B',
            ens.comentario AS 'OBSERVACIONES',
            DATE_FORMAT(ens.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA ENSAYO'
        FROM {App.DatabaseName}tbl_elementos e
        INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
        INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
        LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
        INNER JOIN {App.DatabaseName}tbl_ensayos ens ON ens.elemento_id = e.id
        INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
        INNER JOIN {App.DatabaseName}tbl_personas p_func ON s.funcionario_id = p_func.id
        INNER JOIN {App.DatabaseName}tbl_empresas emp ON p_func.empresa_id = emp.id
        LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
            AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
        WHERE te.nombre IN ('Guantes', 'Mangas') 
          AND e.active = 1 
          AND (ens.Ra = 'NC' OR ens.Rb = 'NC')"
    End Function

    ' Continuar con el mismo patrón para las demás consultas...
    ' Implementar las 37 consultas restantes siguiendo la misma estructura

    Private Function GetQueryLPMEPE() As String
        Return $"
        SELECT 
            e.id AS 'ID',
            e.codigo AS 'CÓDIGO EPP',
            n.clase AS 'CLASE',
            n.tension AS 'TENSIÓN',
            m.nombre AS 'MARCA',
            ae_longitud.valor AS 'LONGITUD',
            p.codigo AS 'CÓDIGO PERSONA',
            CONCAT(p.nombres, ' ', p.apellidos) AS 'FUNCIONARIO',
            s.codigo AS 'CÓDIGO SOLICITUD',
            DATE_FORMAT(s.fcreated, '%Y-%m-%d %H:%i:%s') AS 'FECHA SOLICITUD'
        FROM {App.DatabaseName}tbl_elementos e
        INNER JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
        INNER JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
        LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
        INNER JOIN {App.DatabaseName}tbl_solicitudes s ON s.elemento_id = e.id
        INNER JOIN {App.DatabaseName}tbl_personas p ON s.funcionario_id = p.id
        LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
            AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud')
        WHERE te.nombre = 'Mangas'
          AND e.active = 1
          AND e.estado_id IN (SELECT id FROM {App.DatabaseName}tbl_estados_elemento WHERE nombre = 'PENDIENTE')"
    End Function

#End Region

End Class