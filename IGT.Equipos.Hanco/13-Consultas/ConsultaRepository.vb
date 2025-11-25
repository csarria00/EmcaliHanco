Imports System.Text.RegularExpressions
Imports IGT.Equipos.Core

Public Class ConsultaRepository

	Sub New()

	End Sub

	Public Function ReadAsync() As DataTable
		Dim sql As String = $"
			SELECT 
				t0.id 				as id,
				t0.active			as active,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 			as nombre,
				t0.consulta 		as consulta,
				t0.descr 			as descr,
				t0.query 			as query,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_consultas t0
			WHERE t0.id > 0 ORDER BY t0.id"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function GetNorma() As DataTable
		Dim sql As String = $"
			SELECT 
				t0.id 			as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.clase 		as clase,
				t0.color 		as color,
				t0.tension 		as tension,
				t0.l280 		as l280,
				t0.l360 		as l360,
				t0.l410 		as l410,
				t0.l460 		as l460,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_guantes__norma t0
			WHERE t0.id > 0 ORDER BY t0.id"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Return db.Data()
	End Function

	Public Function GetMarcas() As DataTable
		Dim sql As String = $"
			SELECT 
				t0.id 			as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 		as name,
				t0.descr 		as descr,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_guantes__marcas t0 
			WHERE t0.id > 0 ORDER BY t0.name"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Return db.Data()
	End Function







	Public Function ListaEnsayos_001(clienteid As String, clase As String, marca As String) As DataTable
		Dim where As String = ""

		If clienteid <> "" Then where = $"WHERE t2.empresaid = '{clienteid}' "
		If clase <> "" Then where += $"AND t4.clase = '{clase}' "
		If marca <> "" Then where += $"AND t6.name = '{marca}' "


		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.codigo 				as codigo,
				t1.id 					as solicitudid,
				t1.codigo 				as solicitudCodigo,
				t3.id 					as estadoid,
				t7.informeAprobacion	as aprobado,
				t3.name 				as estadoEnsayo,
				t2.id 					as elementoid,
				t2.codigo 				as elementoCodigo,
				t4.clase				as elementoClase,
				t4.tension				as elementoTension, 
				t5.name					as elementoLongitud,
				CASE 
					WHEN t5.name =  460 THEN	t4.l460 
					WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
					WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
					WHEN t5.name >= 280 THEN	t4.l280 
					WHEN t5.name >= 0 THEN 'NA'   
				END						as elementoCorriente,
				t0.na 					as na,
				t0.Ima 					as Ima,
				t0.Isda 				as Isda,
				t0.Ra 					as Ra,
				t0.Oa 					as Oa,
				t0.nb 					as nb,
				t0.Imb 					as Imb,
				t0.Isdb 				as Isdb,
				t0.Rb 					as Rb,
				t0.Ob 					as Ob,
				t0.Vm 					as Vm,
				t0.Vsd 					as Vsd,
				t0.Tm 					as Tm,
				t0.Tsd 					as Tsd,
				t0.Hm 					as Hm,
				t0.Hsd 					as Hsd,
				t0.tensionaplicada 		as tensionaplicada,
				t0.tensionlimite 		as tensionlimite,
				t0.corrientelimite 		as corrientelimite,
				t0.duracion 			as duracion,
				t0.comentario 			as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos t0
			INNER JOIN tbl_solicitudes				t1 ON t1.id = t0.solicitudid
			INNER JOIN tbl_guantes				t2 ON t2.id = t0.elementoid
			INNER JOIN tbl_ensayos__estados			t3 ON t3.id = t0.estadoid 
			INNER JOIN tbl_guantes__norma			t4 ON t4.id = t2.normaid 
			INNER JOIN tbl_guantes__longitudes	t5 ON t5.id = t2.longitudid 
			INNER JOIN tbl_guantes__marcas		t6 ON t6.id = t2.marcaid 
			INNER JOIN tbl_ensayos__informes_v1		t7 ON t7.ensayoCodigo = t0.codigo 
			{where}
			ORDER BY t0.id"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaEnsayosConformes_002(clienteid As String, clase As String, marca As String, Optional porCodigoPersona As String = "") As DataTable
		Dim INNER_JOIN_POR_CODIGO_PERSONA As String = If(porCodigoPersona <> "", $"INNER JOIN tbl_personas t6 ON t6.codigo	= '{porCodigoPersona}'", "")
		Dim INNER_JOIN_POR_CODIGO_EMPRESA As String = If(porCodigoPersona <> "", $"INNER JOIN tbl_empresas t7 ON t7.id		= t6.empresaid", "")

		Dim where As String = ""

		If clienteid <> "" Then where = $"WHERE t2.empresaid = '{clienteid}' "
		If clase <> "" Then where += $"AND t4.clase = '{clase}' "
		If marca <> "" Then where += $"AND t6.name = '{marca}' "

		Dim sql As String = $"
		SELECT 
			t0.id 					as id,
			date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
			t0.codigo 				as codigo,
			t1.id 					as solicitudid,
			t1.codigo 				as solicitudCodigo,
			t3.id 					as estadoid,
			t7.informeAprobacion	as aprobado,
			t3.name 				as estadoEnsayo,
			t2.id 					as elementoid,
			t2.codigo 				as elementoCodigo,
			t4.clase				as elementoClase,
			t4.tension				as elementoTension, 
			t5.name					as elementoLongitud,
			CASE 
				WHEN t5.name =  460 THEN	t4.l460 
				WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
				WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
				WHEN t5.name >= 280 THEN	t4.l280 
				WHEN t5.name >= 0 THEN 'NA'   
			END						as elementoCorriente,
			t0.na 					as na,
			t0.Ima 					as Ima,
			t0.Isda 				as Isda,
			t0.Ra 					as Ra,
			t0.Oa 					as Oa,
			t0.nb 					as nb,
			t0.Imb 					as Imb,
			t0.Isdb 				as Isdb,
			t0.Rb 					as Rb,
			t0.Ob 					as Ob,
			t0.Vm 					as Vm,
			t0.Vsd 					as Vsd,
			t0.Tm 					as Tm,
			t0.Tsd 					as Tsd,
			t0.Hm 					as Hm,
			t0.Hsd 					as Hsd,
			t0.tensionaplicada 		as tensionaplicada,
			t0.tensionlimite 		as tensionlimite,
			t0.corrientelimite 		as corrientelimite,
			t0.duracion 			as duracion,
			t0.comentario 			as comentario,
			date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
		FROM
			tbl_ensayos t0
		INNER JOIN tbl_solicitudes				t1 	ON 	t1.id 			= t0.solicitudid
		INNER JOIN tbl_guantes				t2 	ON 	t2.id 			= t0.elementoid
		INNER JOIN tbl_ensayos__estados			t3 	ON 	t3.id 			= t0.estadoid 
		INNER JOIN tbl_guantes__norma			t4 	ON 	t4.id 			= t2.normaid 
		INNER JOIN tbl_guantes__longitudes	t5 	ON 	t5.id 			= t2.longitudid 
		INNER JOIN tbl_ensayos__informes_v1		t7 ON t7.ensayoCodigo	= t0.codigo 
        {INNER_JOIN_POR_CODIGO_PERSONA} 
        {INNER_JOIN_POR_CODIGO_EMPRESA}  
        {where} AND t0.Ra = 'C' AND t0.Rb = 'C' 
		ORDER BY t0.id;"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaEnsayosNoConformes_003(clienteid As String, clase As String, marca As String, Optional porCodigoPersona As String = "") As DataTable
		Dim INNER_JOIN_POR_CODIGO_PERSONA As String = If(porCodigoPersona <> "", $"INNER JOIN tbl_personas t6 ON t6.codigo	= '{porCodigoPersona}'", "")
		Dim INNER_JOIN_POR_CODIGO_EMPRESA As String = If(porCodigoPersona <> "", $"INNER JOIN tbl_empresas t7 ON t7.id		= t6.empresaid", "")

		Dim where As String = ""

		If clienteid <> "" Then where = $"WHERE t2.empresaid = '{clienteid}' "
		If clase <> "" Then where += $"AND t4.clase = '{clase}' "
		If marca <> "" Then where += $"AND t6.name = '{marca}' "

		Dim sql As String = $"
		SELECT 
			t0.id 					as id,
			date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
			t0.codigo 				as codigo,
			t1.id 					as solicitudid,
			t1.codigo 				as solicitudCodigo,
			t3.id 					as estadoid,
			t7.informeAprobacion	as aprobado,
			t3.name 				as estadoEnsayo,
			t2.id 					as elementoid,
			t2.codigo 				as elementoCodigo,
			t4.clase				as elementoClase,
			t4.tension				as elementoTension, 
			t5.name					as elementoLongitud,
			CASE 
				WHEN t5.name =  460 THEN	t4.l460 
				WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
				WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
				WHEN t5.name >= 280 THEN	t4.l280 
				WHEN t5.name >= 0 THEN 'NA'   
			END						as elementoCorriente,
			t0.na 					as na,
			t0.Ima 					as Ima,
			t0.Isda 				as Isda,
			t0.Ra 					as Ra,
			t0.Oa 					as Oa,
			t0.nb 					as nb,
			t0.Imb 					as Imb,
			t0.Isdb 				as Isdb,
			t0.Rb 					as Rb,
			t0.Ob 					as Ob,
			t0.Vm 					as Vm,
			t0.Vsd 					as Vsd,
			t0.Tm 					as Tm,
			t0.Tsd 					as Tsd,
			t0.Hm 					as Hm,
			t0.Hsd 					as Hsd,
			t0.tensionaplicada 		as tensionaplicada,
			t0.tensionlimite 		as tensionlimite,
			t0.corrientelimite 		as corrientelimite,
			t0.duracion 			as duracion,
			t0.comentario 			as comentario,
			date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
		FROM
			tbl_ensayos t0
		INNER JOIN tbl_solicitudes				t1 	ON 	t1.id 			= t0.solicitudid
		INNER JOIN tbl_guantes				t2 	ON 	t2.id 			= t0.elementoid
		INNER JOIN tbl_ensayos__estados			t3 	ON 	t3.id 			= t0.estadoid 
		INNER JOIN tbl_guantes__norma			t4 	ON 	t4.id 			= t2.normaid 
		INNER JOIN tbl_guantes__longitudes	t5 	ON 	t5.id 			= t2.longitudid 
		INNER JOIN tbl_ensayos__informes_v1		t7 ON t7.ensayoCodigo	= t0.codigo 
        {INNER_JOIN_POR_CODIGO_PERSONA} 
        {INNER_JOIN_POR_CODIGO_EMPRESA}  
        {where} AND (t0.Ra = 'NC' OR t0.Rb = 'NC') 
		ORDER BY t0.id;"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_004(clienteid As String, clase As String, marca As String) As DataTable
		Dim where As String = ""

		If clienteid <> "" Then where = $"WHERE t2.empresaid = '{clienteid}' "
		If clase <> "" Then where += $"AND t4.clase = '{clase}' "
		If marca <> "" Then where += $"AND t6.name = '{marca}' "


		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.codigo 				as codigo,
				t1.id 					as solicitudid,
				t1.codigo 				as solicitudCodigo,
				t3.id 					as estadoid,
				t7.informeAprobacion	as aprobado,
				t3.name 				as estadoEnsayo,
				t2.id 					as elementoid,
				t2.codigo 				as elementoCodigo,
				t4.clase				as elementoClase,
				t4.tension				as elementoTension, 
				t5.name					as elementoLongitud,
				CASE 
					WHEN t5.name =  460 THEN	t4.l460 
					WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
					WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
					WHEN t5.name >= 280 THEN	t4.l280 
					WHEN t5.name >= 0 THEN 'NA'   
				END						as elementoCorriente,
				t0.na 					as na,
				t0.Ima 					as Ima,
				t0.Isda 				as Isda,
				t0.Ra 					as Ra,
				t0.Oa 					as Oa,
				t0.nb 					as nb,
				t0.Imb 					as Imb,
				t0.Isdb 				as Isdb,
				t0.Rb 					as Rb,
				t0.Ob 					as Ob,
				t0.Vm 					as Vm,
				t0.Vsd 					as Vsd,
				t0.Tm 					as Tm,
				t0.Tsd 					as Tsd,
				t0.Hm 					as Hm,
				t0.Hsd 					as Hsd,
				t0.tensionaplicada 		as tensionaplicada,
				t0.tensionlimite 		as tensionlimite,
				t0.corrientelimite 		as corrientelimite,
				t0.duracion 			as duracion,
				t0.comentario 			as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos t0
			INNER JOIN tbl_solicitudes				t1 ON t1.id = t0.solicitudid
			INNER JOIN tbl_guantes				t2 ON t2.id = t0.elementoid
			INNER JOIN tbl_ensayos__estados			t3 ON t3.id = t0.estadoid 
			INNER JOIN tbl_guantes__norma			t4 ON t4.id = t2.normaid 
			INNER JOIN tbl_guantes__longitudes	t5 ON t5.id = t2.longitudid 
			INNER JOIN tbl_guantes__marcas		t6 ON t6.id = t2.marcaid 
			INNER JOIN tbl_ensayos__informes_v1		t7 ON t7.ensayoCodigo = t0.codigo 
			{where}
			ORDER BY t0.id"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_005(clienteid As String, clase As String, marca As String) As DataTable
		Dim where As String = ""

		If clienteid <> "" Then where = $"WHERE t2.empresaid = '{clienteid}' "
		If clase <> "" Then where += $"AND t4.clase = '{clase}' "
		If marca <> "" Then where += $"AND t6.name = '{marca}' "


		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.codigo 				as codigo,
				t1.id 					as solicitudid,
				t1.codigo 				as solicitudCodigo,
				t3.id 					as estadoid,
				t7.informeAprobacion	as aprobado,
				t3.name 				as estadoEnsayo,
				t2.id 					as elementoid,
				t2.codigo 				as elementoCodigo,
				t4.clase				as elementoClase,
				t4.tension				as elementoTension, 
				t5.name					as elementoLongitud,
				CASE 
					WHEN t5.name =  460 THEN	t4.l460 
					WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
					WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
					WHEN t5.name >= 280 THEN	t4.l280 
					WHEN t5.name >= 0 THEN 'NA'   
				END						as elementoCorriente,
				t0.na 					as na,
				t0.Ima 					as Ima,
				t0.Isda 				as Isda,
				t0.Ra 					as Ra,
				t0.Oa 					as Oa,
				t0.nb 					as nb,
				t0.Imb 					as Imb,
				t0.Isdb 				as Isdb,
				t0.Rb 					as Rb,
				t0.Ob 					as Ob,
				t0.Vm 					as Vm,
				t0.Vsd 					as Vsd,
				t0.Tm 					as Tm,
				t0.Tsd 					as Tsd,
				t0.Hm 					as Hm,
				t0.Hsd 					as Hsd,
				t0.tensionaplicada 		as tensionaplicada,
				t0.tensionlimite 		as tensionlimite,
				t0.corrientelimite 		as corrientelimite,
				t0.duracion 			as duracion,
				t0.comentario 			as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos t0
			INNER JOIN tbl_solicitudes				t1 ON t1.id = t0.solicitudid
			INNER JOIN tbl_guantes				t2 ON t2.id = t0.elementoid
			INNER JOIN tbl_ensayos__estados			t3 ON t3.id = t0.estadoid 
			INNER JOIN tbl_guantes__norma			t4 ON t4.id = t2.normaid 
			INNER JOIN tbl_guantes__longitudes	t5 ON t5.id = t2.longitudid 
			INNER JOIN tbl_guantes__marcas		t6 ON t6.id = t2.marcaid 
			INNER JOIN tbl_ensayos__informes_v1		t7 ON t7.ensayoCodigo = t0.codigo 
			INNER JOIN tbl_guantes__estados		t8 ON t8.id = t2.estadoid  
			{where} AND (t8.id = 1 OR t8.id = 2) 
			ORDER BY t0.id"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function


	Public Function ListaConsulta40_006(clienteid As String, clase As String, marca As String, Optional porCodigoPersona As String = "") As DataTable
		Dim where As String = ""

		If clienteid <> "" Then where = $"WHERE t2.empresaid = '{clienteid}' "
		If clase <> "" Then where += $"AND t4.clase = '{clase}' "
		If marca <> "" Then where += $"AND t6.name = '{marca}' "


		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.codigo 				as codigo,
				t1.id 					as solicitudid,
				t1.codigo 				as solicitudCodigo,
				t3.id 					as estadoid,
				t7.informeAprobacion	as aprobado,
				t3.name 				as estadoEnsayo,
				t2.id 					as elementoid,
				t2.codigo 				as elementoCodigo,
				t4.clase				as elementoClase,
				t4.tension				as elementoTension, 
				t5.name					as elementoLongitud,
				CASE 
					WHEN t5.name =  460 THEN	t4.l460 
					WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
					WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
					WHEN t5.name >= 280 THEN	t4.l280 
					WHEN t5.name >= 0 THEN 'NA'   
				END						as elementoCorriente,
				t0.na 					as na,
				t0.Ima 					as Ima,
				t0.Isda 				as Isda,
				t0.Ra 					as Ra,
				t0.Oa 					as Oa,
				t0.nb 					as nb,
				t0.Imb 					as Imb,
				t0.Isdb 				as Isdb,
				t0.Rb 					as Rb,
				t0.Ob 					as Ob,
				t0.Vm 					as Vm,
				t0.Vsd 					as Vsd,
				t0.Tm 					as Tm,
				t0.Tsd 					as Tsd,
				t0.Hm 					as Hm,
				t0.Hsd 					as Hsd,
				t0.tensionaplicada 		as tensionaplicada,
				t0.tensionlimite 		as tensionlimite,
				t0.corrientelimite 		as corrientelimite,
				t0.duracion 			as duracion,
				t0.comentario 			as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos t0
			INNER JOIN tbl_solicitudes				t1 ON t1.id = t0.solicitudid
			INNER JOIN tbl_guantes				t2 ON t2.id = t0.elementoid
			INNER JOIN tbl_ensayos__estados			t3 ON t3.id = t0.estadoid 
			INNER JOIN tbl_guantes__norma			t4 ON t4.id = t2.normaid 
			INNER JOIN tbl_guantes__longitudes	t5 ON t5.id = t2.longitudid 
			INNER JOIN tbl_guantes__marcas		t6 ON t6.id = t2.marcaid 
			INNER JOIN tbl_ensayos__informes_v1		t7 ON t7.ensayoCodigo = t0.codigo 
			INNER JOIN tbl_guantes__estados		t8 ON t8.id = t2.estadoid  
			{where} AND (t8.id = 3) 
			ORDER BY t0.id"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_007(clienteid As String, clase As String, marca As String, Optional porCodigoPersona As String = "") As DataTable
		Dim where As String = ""

		If clienteid <> "" Then where = $"WHERE t2.empresaid = '{clienteid}' "
		If clase <> "" Then where += $"AND t4.clase = '{clase}' "
		If marca <> "" Then where += $"AND t6.name = '{marca}' "


		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.codigo 				as codigo,
				t1.id 					as solicitudid,
				t1.codigo 				as solicitudCodigo,
				t3.id 					as estadoid,
				t7.informeAprobacion	as aprobado,
				t3.name 				as estadoEnsayo,
				t2.id 					as elementoid,
				t2.codigo 				as elementoCodigo,
				t4.clase				as elementoClase,
				t4.tension				as elementoTension, 
				t5.name					as elementoLongitud,
				CASE 
					WHEN t5.name =  460 THEN	t4.l460 
					WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
					WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
					WHEN t5.name >= 280 THEN	t4.l280 
					WHEN t5.name >= 0 THEN 'NA'   
				END						as elementoCorriente,
				t0.na 					as na,
				t0.Ima 					as Ima,
				t0.Isda 				as Isda,
				t0.Ra 					as Ra,
				t0.Oa 					as Oa,
				t0.nb 					as nb,
				t0.Imb 					as Imb,
				t0.Isdb 				as Isdb,
				t0.Rb 					as Rb,
				t0.Ob 					as Ob,
				t0.Vm 					as Vm,
				t0.Vsd 					as Vsd,
				t0.Tm 					as Tm,
				t0.Tsd 					as Tsd,
				t0.Hm 					as Hm,
				t0.Hsd 					as Hsd,
				t0.tensionaplicada 		as tensionaplicada,
				t0.tensionlimite 		as tensionlimite,
				t0.corrientelimite 		as corrientelimite,
				t0.duracion 			as duracion,
				t0.comentario 			as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos t0
			INNER JOIN tbl_solicitudes				t1 ON t1.id = t0.solicitudid
			INNER JOIN tbl_guantes				t2 ON t2.id = t0.elementoid
			INNER JOIN tbl_ensayos__estados			t3 ON t3.id = t0.estadoid 
			INNER JOIN tbl_guantes__norma			t4 ON t4.id = t2.normaid 
			INNER JOIN tbl_guantes__longitudes	t5 ON t5.id = t2.longitudid 
			INNER JOIN tbl_guantes__marcas		t6 ON t6.id = t2.marcaid 
			INNER JOIN tbl_ensayos__informes_v1		t7 ON t7.ensayoCodigo = t0.codigo 
			{where}
			ORDER BY t0.id"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_008(clienteid As String, clase As String, marca As String, Optional porCodigoPersona As String = "") As DataTable
		Dim where As String = ""

		If clienteid <> "" Then where = $"WHERE t2.empresaid = '{clienteid}' "
		If clase <> "" Then where += $"AND t4.clase = '{clase}' "
		If marca <> "" Then where += $"AND t6.name = '{marca}' "


		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.codigo 				as codigo,
				t1.id 					as solicitudid,
				t1.codigo 				as solicitudCodigo,
				t3.id 					as estadoid,
				t7.informeAprobacion	as aprobado,
				t3.name 				as estadoEnsayo,
				t2.id 					as elementoid,
				t2.codigo 				as elementoCodigo,
				t4.clase				as elementoClase,
				t4.tension				as elementoTension, 
				t5.name					as elementoLongitud,
				CASE 
					WHEN t5.name =  460 THEN	t4.l460 
					WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
					WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
					WHEN t5.name >= 280 THEN	t4.l280 
					WHEN t5.name >= 0 THEN 'NA'   
				END						as elementoCorriente,
				t0.na 					as na,
				t0.Ima 					as Ima,
				t0.Isda 				as Isda,
				t0.Ra 					as Ra,
				t0.Oa 					as Oa,
				t0.nb 					as nb,
				t0.Imb 					as Imb,
				t0.Isdb 				as Isdb,
				t0.Rb 					as Rb,
				t0.Ob 					as Ob,
				t0.Vm 					as Vm,
				t0.Vsd 					as Vsd,
				t0.Tm 					as Tm,
				t0.Tsd 					as Tsd,
				t0.Hm 					as Hm,
				t0.Hsd 					as Hsd,
				t0.tensionaplicada 		as tensionaplicada,
				t0.tensionlimite 		as tensionlimite,
				t0.corrientelimite 		as corrientelimite,
				t0.duracion 			as duracion,
				t0.comentario 			as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos t0
			INNER JOIN tbl_solicitudes				t1 ON t1.id = t0.solicitudid
			INNER JOIN tbl_guantes				t2 ON t2.id = t0.elementoid
			INNER JOIN tbl_ensayos__estados			t3 ON t3.id = t0.estadoid 
			INNER JOIN tbl_guantes__norma			t4 ON t4.id = t2.normaid 
			INNER JOIN tbl_guantes__longitudes	t5 ON t5.id = t2.longitudid 
			INNER JOIN tbl_guantes__marcas		t6 ON t6.id = t2.marcaid 
			INNER JOIN tbl_ensayos__informes_v1		t7 ON t7.ensayoCodigo = t0.codigo 
			INNER JOIN tbl_guantes__estados		t8 ON t8.id = t2.estadoid  
			{where} AND (t8.id = 3) 
			ORDER BY t0.id"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_009(clienteid As String, clase As String, marca As String, Optional porCodigoPersona As String = "") As DataTable
		Dim where As String = ""

		If clienteid <> "" Then where = $"WHERE t2.empresaid = '{clienteid}' "
		If clase <> "" Then where += $"AND t4.clase = '{clase}' "
		If marca <> "" Then where += $"AND t6.name = '{marca}' "


		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.codigo 				as codigo,
				t1.id 					as solicitudid,
				t1.codigo 				as solicitudCodigo,
				t3.id 					as estadoid,
				t7.informeAprobacion	as aprobado,
				t3.name 				as estadoEnsayo,
				t2.id 					as elementoid,
				t2.codigo 				as elementoCodigo,
				t4.clase				as elementoClase,
				t4.tension				as elementoTension, 
				t5.name					as elementoLongitud,
				CASE 
					WHEN t5.name =  460 THEN	t4.l460 
					WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
					WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
					WHEN t5.name >= 280 THEN	t4.l280 
					WHEN t5.name >= 0 THEN 'NA'   
				END						as elementoCorriente,
				t0.na 					as na,
				t0.Ima 					as Ima,
				t0.Isda 				as Isda,
				t0.Ra 					as Ra,
				t0.Oa 					as Oa,
				t0.nb 					as nb,
				t0.Imb 					as Imb,
				t0.Isdb 				as Isdb,
				t0.Rb 					as Rb,
				t0.Ob 					as Ob,
				t0.Vm 					as Vm,
				t0.Vsd 					as Vsd,
				t0.Tm 					as Tm,
				t0.Tsd 					as Tsd,
				t0.Hm 					as Hm,
				t0.Hsd 					as Hsd,
				t0.tensionaplicada 		as tensionaplicada,
				t0.tensionlimite 		as tensionlimite,
				t0.corrientelimite 		as corrientelimite,
				t0.duracion 			as duracion,
				t0.comentario 			as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos t0
			INNER JOIN tbl_solicitudes				t1 ON t1.id = t0.solicitudid
			INNER JOIN tbl_guantes				t2 ON t2.id = t0.elementoid
			INNER JOIN tbl_ensayos__estados			t3 ON t3.id = t0.estadoid 
			INNER JOIN tbl_guantes__norma			t4 ON t4.id = t2.normaid 
			INNER JOIN tbl_guantes__longitudes	t5 ON t5.id = t2.longitudid 
			INNER JOIN tbl_guantes__marcas		t6 ON t6.id = t2.marcaid 
			INNER JOIN tbl_ensayos__informes_v1		t7 ON t7.ensayoCodigo = t0.codigo 
			INNER JOIN tbl_guantes__estados		t8 ON t8.id = t2.estadoid  
			{where} AND (t8.id = 1 OR t8.id = 2) 
			ORDER BY t0.id"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_010(clienteid As String, clase As String, marca As String, Optional porCodigoPersona As String = "") As DataTable
		Dim where As String = ""

		If clienteid <> "" Then where = $"WHERE t2.empresaid = '{clienteid}' "
		If clase <> "" Then where += $"AND t4.clase = '{clase}' "
		If marca <> "" Then where += $"AND t6.name = '{marca}' "


		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.codigo 				as codigo,
				t1.id 					as solicitudid,
				t1.codigo 				as solicitudCodigo,
				t3.id 					as estadoid,
				t7.informeAprobacion	as aprobado,
				t3.name 				as estadoEnsayo,
				t2.id 					as elementoid,
				t2.codigo 				as elementoCodigo,
				t4.clase				as elementoClase,
				t4.tension				as elementoTension, 
				t5.name					as elementoLongitud,
				CASE 
					WHEN t5.name =  460 THEN	t4.l460 
					WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
					WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
					WHEN t5.name >= 280 THEN	t4.l280 
					WHEN t5.name >= 0 THEN 'NA'   
				END						as elementoCorriente,
				t0.na 					as na,
				t0.Ima 					as Ima,
				t0.Isda 				as Isda,
				t0.Ra 					as Ra,
				t0.Oa 					as Oa,
				t0.nb 					as nb,
				t0.Imb 					as Imb,
				t0.Isdb 				as Isdb,
				t0.Rb 					as Rb,
				t0.Ob 					as Ob,
				t0.Vm 					as Vm,
				t0.Vsd 					as Vsd,
				t0.Tm 					as Tm,
				t0.Tsd 					as Tsd,
				t0.Hm 					as Hm,
				t0.Hsd 					as Hsd,
				t0.tensionaplicada 		as tensionaplicada,
				t0.tensionlimite 		as tensionlimite,
				t0.corrientelimite 		as corrientelimite,
				t0.duracion 			as duracion,
				t0.comentario 			as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos t0
			INNER JOIN tbl_solicitudes				t1 ON t1.id = t0.solicitudid
			INNER JOIN tbl_guantes				t2 ON t2.id = t0.elementoid
			INNER JOIN tbl_ensayos__estados			t3 ON t3.id = t0.estadoid 
			INNER JOIN tbl_guantes__norma			t4 ON t4.id = t2.normaid 
			INNER JOIN tbl_guantes__longitudes	t5 ON t5.id = t2.longitudid 
			INNER JOIN tbl_guantes__marcas		t6 ON t6.id = t2.marcaid 
			INNER JOIN tbl_ensayos__informes_v1		t7 ON t7.ensayoCodigo = t0.codigo 
			{where} AND t0.estadoid = 1
			ORDER BY t0.id"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_011(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_012(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_013(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_014(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_015(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_016(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_017(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_018(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_019(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_020(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_021(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_022(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_023(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_024(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_025(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_026(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_027(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_028(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_029(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_030(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_031(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_032(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_033(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_034(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_035(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_036(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_037(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_038(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_039(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function

	Public Function ListaConsulta40_040(Optional porCodigoPersona As String = "") As DataTable
		Dim sql As String = $"
		"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		Dim table = db.Data()
		Return table
	End Function


End Class
