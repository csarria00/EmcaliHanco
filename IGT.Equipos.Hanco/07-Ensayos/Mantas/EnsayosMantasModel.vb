Imports IGT.Equipos.Core



Namespace EPP.Mantas


	Public Class EnsayosMantasModel
		Inherits Model


		Public Enum Estado
			None = 0
			Pendiente = 1
			Completado = 5
		End Enum

		Public Enum PuedeCrear
			No = 0
			Si
		End Enum


		Public codigo As String
		Public solicitudid As String
		Public elementoid As String
		Public estadoid As String
		Public na As String
		Public Ima As String
		Public Isda As String
		Public Ra As String
		Public Oa As String
		Public nb As String
		Public Imb As String
		Public Isdb As String
		Public Rb As String
		Public Ob As String
		Public Vm As String
		Public Vsd As String
		Public Tm As String
		Public Tsd As String
		Public Hm As String
		Public Hsd As String
		Public tensionaplicada As String
		Public tensionlimite As String
		Public corrientelimite As String
		Public duracion As String
		Public comentario As String
		Public comentarioGeneral As String



		Private cols As New List(Of Object)
		ReadOnly Property Columns As List(Of Object)
			Get
				Return cols
			End Get
		End Property


		Private rows As DataTable
		ReadOnly Property Table As DataTable
			Get
				Return rows
			End Get
		End Property


		Sub New()
			cols.Add({"ID", 50, True})
			cols.Add({"Última actualización", 120, True})
			cols.Add({"Código del ensayo", 130, True})
			cols.Add({"ID DE LA SOLICITUD", 50, False})
			cols.Add({"Código de la solicitud", 120, True})
			cols.Add({"ID DEL ESTADO DEL ENSAYO", 80, False})
			cols.Add({"Estado del ensayo", 100, True})
			cols.Add({"ID DEL ELEMENTO", 100, False})
			cols.Add({"Código del elemento", 100, True})
			cols.Add({"Clase del elemento", 30, True})
			cols.Add({"Tensión del elemento", 40, True})
			cols.Add({"Largo", 40, True})
			cols.Add({"Ancho", 40, True})
			cols.Add({"Separación", 40, True})
			cols.Add({"Corriente de Falla", 40, True})
			cols.Add({"Posición Nodo A", 35, True})
			cols.Add({"Corriente Nodo A", 50, True})
			cols.Add({"ISD. Corriente Nnodo A", 50, True})
			cols.Add({"Resultado Nodo A", 40, True})
			cols.Add({"Observación Nodo A", 100, True})
			cols.Add({"Posición Nodo B", 35, True})
			cols.Add({"Corriente Nodo B", 50, True})
			cols.Add({"ISD. Corriente Nnodo B", 50, True})
			cols.Add({"Resultado Nodo B", 40, True})
			cols.Add({"Observación Nodo B", 100, True})
			cols.Add({"Tensión", 50, True})
			cols.Add({"ISD. Tensión", 50, True})
			cols.Add({"Temperatura", 50, True})
			cols.Add({"ISD. Temperatura", 50, True})
			cols.Add({"Humedad", 50, True})
			cols.Add({"ISD. Humedad", 50, True})
			cols.Add({"Tensión aplicada", 50, True})
			cols.Add({"Tensión límite", 50, True})
			cols.Add({"Corriente límite", 50, True})
			cols.Add({"Duración", 50, True})
			cols.Add({"Comentario", 280, True})
			cols.Add({"Fecha de Creación", 120, True})
		End Sub


		Public Shadows Sub Reset()
		End Sub


		Public Shadows Function Descripcion() As String
			Dim str As String = ""

			Dim model = Me
			str = $"{model.codigo}{vbNewLine}
				{model.solicitudid}{vbNewLine}
				{model.elementoid}{vbNewLine}
				{model.estadoid}
				"

			Return str
		End Function


		Public Function CreateAsync() As Boolean
			Dim model = Me

			Dim fields = New List(Of String)
			fields.Add("codigo")
			fields.Add("solicitudid")
			fields.Add("elementoid")
			fields.Add("estadoid")
			fields.Add("na")
			fields.Add("Ima")
			fields.Add("Isda")
			fields.Add("Ra")
			fields.Add("Oa")
			fields.Add("nb")
			fields.Add("Imb")
			fields.Add("Isdb")
			fields.Add("Rb")
			fields.Add("Ob")
			fields.Add("Tm")
			fields.Add("Tsd")
			fields.Add("Hm")
			fields.Add("Hsd")
			fields.Add("tensionaplicada")
			fields.Add("tensionlimite")
			fields.Add("corrientelimite")
			fields.Add("duracion")
			fields.Add("comentario")

			Dim values = New List(Of String)
			values.Add(model.codigo)
			values.Add(model.solicitudid)
			values.Add(model.elementoid)
			values.Add(model.estadoid)
			values.Add(model.na)
			values.Add(model.Ima)
			values.Add(model.Isda)
			values.Add(model.Ra)
			values.Add(model.Oa)
			values.Add(model.nb)
			values.Add(model.Imb)
			values.Add(model.Isdb)
			values.Add(model.Rb)
			values.Add(model.Ob)
			values.Add(model.Tm)
			values.Add(model.Tsd)
			values.Add(model.Hm)
			values.Add(model.Hsd)
			values.Add(model.tensionaplicada)
			values.Add(model.tensionlimite)
			values.Add(model.corrientelimite)
			values.Add(model.duracion)
			values.Add(model.comentario)

			'App.Toast("Aquí", Me)
			Dim db As IDatabase = New DatabaseMySQL
			Dim resp = db.Insert("tbl_mantas__ensayos", fields, values).Get()

			'IO.File.WriteAllText("tbl_mantas__ensayos", db.GetSql())

			Return resp
		End Function


		Public Function ReadAsync() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.codigo 				as codigo,
				t1.id 					as solicitudid,
				t1.codigo 				as solicitudCodigo,
				t3.id 					as estadoid,
				t3.name 				as estadoEnsayo,
				t2.id 					as elementoid,
				t2.codigo 				as elementoCodigo,
				t4.clase				as elementoClase,
				t4.tension				as elementoTension, 
				t5.name					as elementoLargo,
				t6.name					as elementoAncho,
				t7.name					as elementoSeparacion,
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
				tbl_mantas__ensayos t0
			INNER JOIN tbl_mantas__solicitudes		t1 ON t1.id = t0.solicitudid
			INNER JOIN tbl_mantas					t2 ON t2.id = t0.elementoid
			INNER JOIN tbl_mantas__ensayosestados	t3 ON t3.id = t0.estadoid 
			INNER JOIN tbl_mantas__norma			t4 ON t4.id = t2.normaid 
			INNER JOIN tbl_mantas__largos			t5 ON t5.id = t2.largoid  
			INNER JOIN tbl_mantas__anchos			t6 ON t6.id = t2.anchoid  
			INNER JOIN tbl_mantas__separaciones		t7 ON t7.id = t2.separacionid   
			WHERE t0.id > 0 ORDER BY t0.id"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return rows
		End Function


		Public Function GetById(id As Integer) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.codigo 				as codigo,
				t1.id 					as solicitudid,
				t1.codigo 				as solicitudCodigo,
				t3.id 					as estadoid,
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
			INNER JOIN tbl_mantas				t2 ON t2.id = t0.elementoid
			INNER JOIN tbl_ensayos__estados			t3 ON t3.id = t0.estadoid 
			INNER JOIN tbl_mantas__norma			t4 ON t4.id = t2.normaid 
			INNER JOIN tbl_mantas__longitudes	t5 ON t5.id = t2.longitudid
			WHERE t0.id = {id}"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function GetByField(field As String, value As String) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.codigo 				as codigo,
				t1.id 					as solicitudid,
				t1.codigo 				as solicitudCodigo,
				t3.id 					as estadoid,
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
			INNER JOIN tbl_mantas				t2 ON t2.id = t0.elementoid
			INNER JOIN tbl_ensayos__estados			t3 ON t3.id = t0.estadoid 
			INNER JOIN tbl_mantas__norma			t4 ON t4.id = t2.normaid 
			INNER JOIN tbl_mantas__longitudes	t5 ON t5.id = t2.longitudid
			WHERE t0.{field} = '{value}'"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function GetLastCodigo(solicitudid As String) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id			as id,
				t0.codigo		as codigo,
				t0.estadoid		as estadoid,
				t0.na			as na,
				t0.Ra			as Ra,
				t0.nb			as nb, 
				t0.Rb			as Rb,
				t1.codigo 		as codigoSolicitud, 
                t1.estadoid 	as estadoSolicitud 
			FROM
				tbl_mantas__ensayos t0 
			LEFT JOIN tbl_mantas__solicitudes 	t1 	ON t1.id = t0.solicitudid 
			WHERE t0.solicitudid = '{solicitudid}' ORDER BY t0.id DESC;"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return If(table.Rows.Count > 0, table.Rows(0), Nothing)
		End Function


	End Class



	Public Class EnsayosFormModel

		Public ensayoCodigo As String
		Public ensayoSubCodigo As String

		Public solicitudid As String
		Public solicitudCodigo As String
		Public solicitudEstado As String
		Public elementoid As String
		Public elementoCodigo As String
		Public ensayoEstado As String
		Public elementoClase As String
		Public elementoTension As String
		Public elementoCorriente As String
		Public elementoLargo As String
		Public elementoAncho As String
		Public elementoSeparacion As String
		Public informeCodigo As String
		Public informeAprobacion As String



		Sub New()
		End Sub


		Private Function InitGuantes(id As String) As Boolean
			'Modificar para MANTAS, BOTAS Y COBERTORES
			Dim sql As String = $"
				SELECT 
					t0.id					as id,
					t0.codigo				as codigoSolicitud,
					t0.estadoid				as estadoid,
					t0.elementoid			as elementoid,  
					t1.codigo				as codigoEnsayo,
					t3.codigo				as codigoElemento, 
					t2.id					as estadoEnsayo,
					t4.clase				as elementoClase,
					t4.tension				as elementoTension, 
					CASE 
						WHEN t5.name =  460 THEN	t4.l460 
						WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
						WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
						WHEN t5.name >= 280 THEN	t4.l280 
						WHEN t5.name >= 0 THEN 8.0   
					END						as elementoCorriente,
					t5.name					as elementoLongitud, 
					t6.informeCodigo		as informeCodigo,
					t6.informeAprobacion	as informeAprobacion
				FROM
					tbl_solicitudes t0 
				LEFT JOIN tbl_ensayos 				t1	ON t1.solicitudid 		= t0.id 
				LEFT JOIN tbl_ensayos__estados 		t2 	ON t2.id 				= t1.estadoid
				LEFT JOIN tbl_mantas 			t3 	ON t3.id 				= t0.elementoid 
				LEFT JOIN tbl_mantas__norma		t4	ON t4.id				= t3.normaid 
				LEFT JOIN tbl_mantas__longitudes t5	ON t5.id				= t3.longitudid 
				LEFT JOIN tbl_ensayos__informes_v1	t6	ON t6.solicitudCodigo	= t0.codigo 
				WHERE t1.solicitudid = '{id}' OR t0.id = '{id}' ORDER BY t1.id DESC;"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()

			If table.Rows.Count Then
				Dim row = table.Rows(0)

				Dim codigoSolicitud = Convert.ToString(row.Item("codigoSolicitud"))
				Dim codigoEnsayoBySolicitud = codigoSolicitud.Replace("SPG", "DEG")

				Me.ensayoCodigo = codigoEnsayoBySolicitud
				Me.ensayoSubCodigo = Convert.ToString(row.Item("codigoEnsayo"))

				Me.solicitudid = Convert.ToString(row.Item("id"))
				Me.solicitudCodigo = codigoSolicitud
				Me.solicitudEstado = Convert.ToString(row.Item("estadoid"))
				Me.elementoid = Convert.ToString(row.Item("elementoid"))
				Me.elementoCodigo = Convert.ToString(row.Item("codigoElemento"))
				Me.ensayoEstado = Convert.ToString(row.Item("estadoEnsayo"))

				Me.elementoClase = Convert.ToString(row.Item("elementoClase"))
				Me.elementoTension = Convert.ToString(row.Item("elementoTension"))
				Me.elementoLargo = Convert.ToString(row.Item("elementoLongitud"))
				Me.elementoCorriente = Convert.ToString(row.Item("elementoCorriente"))

				Me.informeCodigo = Convert.ToString(row.Item("informeCodigo"))
				Me.informeAprobacion = Convert.ToString(row.Item("informeAprobacion"))

				Return True
			End If

			Return False
		End Function



		Private Function InitMantas(id As String) As Boolean
			'Modificar para MANTAS, BOTAS Y COBERTORES
			Dim sql As String = $"
			SELECT 
				t0.id					as id,
				t0.codigo				as codigoSolicitud,
				t0.estadoid				as estadoid,
				t0.elementoid			as elementoid,  
				t1.codigo				as codigoEnsayo,
				t3.codigo				as codigoElemento, 
				t2.id					as estadoEnsayo,
				t4.clase				as elementoClase,
				t4.tension				as elementoTension, 
				CASE 
					WHEN t5.name =  460 THEN	t4.l460 
					WHEN t5.name >= 410 AND		t5.name < 460 THEN t4.l410
					WHEN t5.name >= 360 AND		t5.name < 410 THEN t4.l360  
					WHEN t5.name >= 280 THEN	t4.l280 
					WHEN t5.name >= 0 THEN 8.0   
				END						as elementoCorriente,
				t5.name					as elementoLargo, 
				t6.name					as elementoAncho, 
				t7.name					as elementoSeparacion, 
				t8.informeCodigo		as informeCodigo,
				t8.informeAprobacion	as informeAprobacion
			FROM
				tbl_mantas__solicitudes t0 
			LEFT JOIN tbl_mantas__ensayos 				t1	ON t1.solicitudid 		= t0.id 
			LEFT JOIN tbl_mantas__ensayosestados 		t2 	ON t2.id 				= t1.estadoid
			LEFT JOIN tbl_mantas 						t3 	ON t3.id 				= t0.elementoid 
			LEFT JOIN tbl_mantas__norma					t4	ON t4.id				= t3.normaid 
			LEFT JOIN tbl_mantas__largos				t5	ON t5.id				= t3.largoid 
			LEFT JOIN tbl_mantas__anchos				t6	ON t6.id				= t3.anchoid 
			LEFT JOIN tbl_mantas__separaciones			t7	ON t7.id				= t3.separacionid  
			LEFT JOIN tbl_mantas__ensayosinformesv1		t8	ON t8.solicitudCodigo	= t0.codigo 
			WHERE t1.solicitudid = '{id}' OR t0.id = '{id}' ORDER BY t1.id DESC;"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()

			If table.Rows.Count Then
				Dim row = table.Rows(0)

				Dim codigoSolicitud = Convert.ToString(row.Item("codigoSolicitud"))
				Dim codigoEnsayoBySolicitud = codigoSolicitud.Replace("SPG", "DEG")

				Me.ensayoCodigo = codigoEnsayoBySolicitud
				Me.ensayoSubCodigo = Convert.ToString(row.Item("codigoEnsayo"))

				Me.solicitudid = Convert.ToString(row.Item("id"))
				Me.solicitudCodigo = codigoSolicitud
				Me.solicitudEstado = Convert.ToString(row.Item("estadoid"))
				Me.elementoid = Convert.ToString(row.Item("elementoid"))
				Me.elementoCodigo = Convert.ToString(row.Item("codigoElemento"))
				Me.ensayoEstado = Convert.ToString(row.Item("estadoEnsayo"))

				Me.elementoClase = Convert.ToString(row.Item("elementoClase"))
				Me.elementoTension = Convert.ToString(row.Item("elementoTension"))
				Me.elementoLargo = Convert.ToString(row.Item("elementoLargo"))
				Me.elementoAncho = Convert.ToString(row.Item("elementoAncho"))
				Me.elementoSeparacion = Convert.ToString(row.Item("elementoSeparacion"))
				Me.elementoCorriente = Convert.ToString(row.Item("elementoCorriente"))

				Me.informeCodigo = Convert.ToString(row.Item("informeCodigo"))
				Me.informeAprobacion = Convert.ToString(row.Item("informeAprobacion"))

				Return True
			End If

			Return False
		End Function




		Public Function Init(id As String) As Boolean
			Select Case Main.hanco.Instance.currentModulo
				Case ModuloModel.Selector.Guantes
					Me.InitGuantes(id)

				Case ModuloModel.Selector.Mantas
					Me.InitMantas(id)

				Case ModuloModel.Selector.Botas
					'Me.InitBotas(id)

				Case ModuloModel.Selector.Cobertores
					'.InitCobertores(id)

			End Select
		End Function



		Public Function PuedoCrearEnsayo() As Boolean


			'Cuando se genera una solicitud desde la lista de elementos el estado es abierto
			If Me.solicitudEstado = "" Or Me.solicitudEstado = CInt(EPP.Mantas.SolicitudMantaModel.Estado.Abierta).ToString() Then
				Return True
			End If



			If Me.solicitudEstado = CInt(EPP.Mantas.SolicitudMantaModel.Estado.Pendiente).ToString() Then

				If Me.ensayoEstado = CInt(EnsayosMantasModel.Estado.Pendiente).ToString() Then
					App.Toast($"La solicitud {Me.solicitudCodigo} tiene el ensayo {Me.ensayoSubCodigo} pendiente")

				Else
					App.Toast($"La solicitud {Me.solicitudCodigo} no ha sido cerrada")

				End If

				Return False
			End If


			If Me.solicitudEstado = CInt(EPP.Mantas.SolicitudMantaModel.Estado.Cerrada).ToString() Then
				App.Toast($"No se puede generar un ensayo porque la solicitud {Me.solicitudCodigo} está cerrada.")
			End If


			Return False
		End Function


	End Class



	Public Class EnsayoResultadoModel

		Public id As String
		Public codigo As String
		Public solicitudid As String
		Public elementoid As String
		Public estadoid As String

		Public na As String
		Public Ima As String
		Public Isda As String
		Public Ra As String
		Public Oa As String

		Public nb As String
		Public Imb As String
		Public Isdb As String
		Public Rb As String
		Public Ob As String

		Public Vm As String
		Public Vsd As String
		Public Tm As String
		Public Tsd As String
		Public Hm As String
		Public Hsd As String

		Public tensionaplicada As String
		Public tensionlimite As String
		Public corrientelimite As String
		Public duracion As Integer
		Public comentario As String

		Public Function Update() As Boolean
			Dim model = Me
			Dim db As IDatabase = New DatabaseMySQL
			Dim rs = db.Update("tbl_mantas__ensayos").
						Set("estadoid", model.estadoid).
						Set("na", model.na).
						Set("Ima", model.Ima).
						Set("Isda", model.Isda).
						Set("Ra", model.Ra).
						Set("Oa", model.Oa).
						Set("Vm", model.Vm).
						Set("Vsd", model.Vsd).
						Set("Tm", model.Tm).
						Set("Tsd", model.Tsd).
						Set("Hm", model.Hm).
						Set("Hsd", model.Hsd).
						Set("tensionaplicada", model.tensionaplicada).
						Set("tensionlimite", model.tensionlimite).
						Set("corrientelimite", model.corrientelimite).
						Set("duracion", model.duracion).
						Set("comentario", model.comentario).
						Where("id", "=", model.id).
						Get()

			'IO.File.WriteAllText("mantas.txt", db.GetSql())

			If model.Ra = "NC" Then
				db = New DatabaseMySQL
				rs = db.Update("tbl_mantas").
							Set("estadoid", CInt(EPP.Mantas.MantasModel.Estado.Fallado).ToString()).
							Where("id", "=", model.elementoid).
							Get()
			End If


			Return rs
		End Function


	End Class



	Public Class EnsayoPruebaModel

		Public id As String
		Public codigo As String
		Public solicitudid As Integer
		Public elementoid As Integer
		Public estadoid As Integer

		Public uniqueid As String
		Public solicitudCodigo As String
		Public elementoCodigo As String
		Public elementoLado As String

		Public elementoClase As String
		Public elementoTension As String
		Public elementoLargo As String
		Public elementoAncho As String
		Public elementoSeparacion As String
		Public elementoCorriente As String


		Public nodo As String
		Public Im As Single
		Public Isd As Single
		Public Vm As Single
		Public Vsd As Single
		Public Tm As Single
		Public Tsd As Single
		Public Hm As Single
		Public Hsd As Single
		Public Aprobado As Boolean
		Public Resultado As String
		Public Observacion As String


		Public tensionaplicada As Single
		Public tensionlimite As Single
		Public corrientelimite As Single
		Public duracion As Integer = 60
		Public comentario As String


		Public ReadOnly Property ElementoCodigoCompleto
			Get
				Return $"{Me.elementoCodigo}{Me.elementoLado}"
			End Get
		End Property


		Sub New()
		End Sub


		Public Sub Reset()
			Me.codigo = Nothing
			Me.solicitudid = Nothing
			Me.elementoid = Nothing
			Me.estadoid = Nothing

			Me.uniqueid = Nothing
			Me.solicitudCodigo = Nothing
			Me.elementoCodigo = Nothing
			Me.elementoLado = Nothing

			Me.elementoClase = Nothing
			Me.elementoTension = Nothing
			Me.elementoLargo = Nothing
			Me.elementoCorriente = Nothing

			Me.nodo = Nothing
			Me.Im = 0.0
			Me.Isd = 0.0
			Me.Tm = 0.0
			Me.Tsd = 0.0
			Me.Hm = 0.0
			Me.Hsd = 0.0
			Me.Resultado = Nothing
			Me.Observacion = Nothing

			Me.tensionaplicada = 0.0
			Me.tensionlimite = 0.0
			Me.corrientelimite = 0.0
			'Me.duracion = 60

			Me.comentario = Nothing
		End Sub


		Public Overrides Function ToString() As String
			Dim s As String = ""

			s += Me.codigo + vbNewLine
			's += Me.solicitudid + vbNewLine
			's += Me.elementoid + vbNewLine
			's += Me.estadoid + vbNewLine
			s += Me.uniqueid + vbNewLine
			s += Me.solicitudCodigo + vbNewLine
			s += Me.elementoCodigo + vbNewLine
			s += Me.ElementoCodigoCompleto + vbNewLine
			s += Me.nodo.ToString() + vbNewLine
			s += Me.Im.ToString() + vbNewLine
			s += Me.Isd.ToString() + vbNewLine
			s += Me.Vm.ToString() + vbNewLine
			s += Me.Vsd.ToString() + vbNewLine
			s += Me.Tm.ToString() + vbNewLine
			s += Me.Tsd.ToString() + vbNewLine
			s += Me.Hm.ToString() + vbNewLine
			s += Me.Hsd.ToString() + vbNewLine
			s += Me.Resultado + vbNewLine
			s += Me.Observacion + vbNewLine
			s += Me.tensionaplicada.ToString() + vbNewLine
			s += Me.tensionlimite.ToString() + vbNewLine
			s += Me.corrientelimite.ToString() + vbNewLine
			s += Me.duracion.ToString() + vbNewLine
			s += Me.comentario

			Return s
		End Function


	End Class



End Namespace

