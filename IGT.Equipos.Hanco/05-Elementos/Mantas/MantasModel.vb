Imports System.IO
Imports System.Runtime.InteropServices
Imports IGT.Equipos.Core


Namespace EPP.Mantas


	Public Class MantasModel

		Public Enum Estado
			None = 0
			Nuevo = 1
			Usado = 2
			NoConforme = 3
			Fallado = 4
		End Enum

		Public empresaid As String
		Public responsableid As String

		Public tipoid As String

		Public tipoSerial As String
		Public codigo As String
		Public normaid As String
		Public colorid As String
		Public largoid As String
		Public anchoid As String
		Public separacionid As String


		Public formaid As String
		Public espesor As String
		Public estilo As String
		Public elongacion As String
		Public calibre As String

		Public marcaid As String
		Public lote As String
		Public fabricacion As String
		Public estadoid As String
		Public comentario As String



		Private cols As New List(Of Object)
		ReadOnly Property Columns As List(Of Object)
			Get
				Return cols
			End Get
		End Property


		Private rows As DataTable
		Shadows ReadOnly Property Table As DataTable
			Get
				Return rows
			End Get
		End Property


		Sub New()
			cols.Add({"ID", 50, True})
			cols.Add({"Última actualización", 120, True})
			cols.Add({"Tipo de Elemento", 80, True})
			cols.Add({"Código del Elemento", 100, True})
			cols.Add({"Empresa", 120, True})
			cols.Add({"Responsable", 100, True})
			cols.Add({"Clase del elemento", 35, True})
			cols.Add({"Tensión del elemento", 50, True})

			cols.Add({"Corriente", 50, True})
			cols.Add({"Color", 80, True})
			cols.Add({"Largo", 50, True})
			cols.Add({"Ancho", 50, True})
			cols.Add({"Separacion", 50, True})

			cols.Add({"Forma", 100, True})
			cols.Add({"Espesor", 50, True})
			cols.Add({"Estilo", 50, True})
			cols.Add({"Elongación", 50, True})
			cols.Add({"Calibre", 50, True})


			cols.Add({"Marca", 100, True})
			cols.Add({"Estado del Elemento", 80, True})
			cols.Add({"Lote", 80, True})
			cols.Add({"Año de Fabricación", 80, True})
			cols.Add({"Tipo Serial", 80, True})
			cols.Add({"Comentario", 280, True})
			cols.Add({"Fecha de Creación", 120, True})

			Me.Reset()
		End Sub


		Public Sub Reset()
			Me.empresaid = ""
			Me.responsableid = ""

			Me.tipoid = ""

			Me.tipoSerial = ""
			Me.codigo = ""
			Me.normaid = ""
			Me.colorid = ""
			Me.largoid = ""
			Me.anchoid = ""
			Me.separacionid = ""

			Me.formaid = ""
			Me.espesor = ""
			Me.estilo = ""
			Me.elongacion = ""
			Me.calibre = ""

			Me.marcaid = ""
			Me.lote = ""
			Me.fabricacion = ""
			Me.estadoid = ""
			Me.comentario = ""
		End Sub


		Public Function Descripcion() As String
			Return Nothing
		End Function


#Region "Database"


		Public Function CreateAsync() As Boolean
			Dim model = Me

			Dim fields = New List(Of String)
			fields.Add("tipoid")
			fields.Add("empresaid")
			fields.Add("responsableid")
			fields.Add("normaid")
			fields.Add("colorid")
			fields.Add("largoid")
			fields.Add("anchoid")
			fields.Add("separacionid")

			fields.Add("formaid")
			fields.Add("espesor")
			fields.Add("estilo")
			fields.Add("elongacion")
			fields.Add("calibre")


			fields.Add("marcaid")
			fields.Add("estadoid")
			fields.Add("codigo")
			fields.Add("lote")
			fields.Add("fabricacion")
			fields.Add("tipoSerial")
			fields.Add("comentario")

			Dim values = New List(Of String)
			values.Add(model.tipoid)
			values.Add(model.empresaid)
			values.Add(model.responsableid)
			values.Add(model.normaid)
			values.Add(model.colorid)
			values.Add(model.largoid)
			values.Add(model.anchoid)
			values.Add(model.separacionid)

			values.Add(formaid)
			values.Add(espesor)
			values.Add(estilo)
			values.Add(elongacion)
			values.Add(calibre)

			values.Add(model.marcaid)
			values.Add(model.estadoid)
			values.Add(model.codigo)
			values.Add(model.lote)
			values.Add(model.fabricacion)
			values.Add(model.tipoSerial)
			values.Add(model.comentario)

			Dim db As IDatabase = New DatabaseMySQL
			Return db.Insert("tbl_mantas", fields, values).Get()
		End Function


		Public Function ReadAsync() As DataTable
			Dim sql As String = $"
			SELECT 
                t0.id 				as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t1.name 			as tipoid,
				t0.codigo 			as codigo,
				t2.empresa 			as empresaid,
				t3.nombres 			as responsableid,
				t4.clase 			as normaid,
				t4.tension			as elementoTension, 				
				CASE 
					WHEN t7.name =  460 THEN	t4.l460 
					WHEN t7.name >= 410 AND		t7.name < 460 THEN t4.l410
					WHEN t7.name >= 360 AND		t7.name < 410 THEN t4.l360  
					WHEN t7.name >= 280 THEN	t4.l280 
					WHEN t7.name >= 0 THEN 'NA'   
				END					as elementoCorriente,
				t5.name 			as colorid,
				t6.name 			as largoid,
				t7.name 			as anchoid,
				t8.name 			as separacionid,

				t9.name 			as formaid,
				t0.espesor			as espesor,
				t0.estilo			as estilo,
				t0.elongacion		as elongacion,
				t0.calibre			as calibre,

				t10.name 			as marcaid,
				t11.name 			as estadoid,
				t0.lote 			as lote,
				t0.fabricacion 		as fabricacion,
				t0.tipoSerial 		as tipoSerial,
				t0.comentario 		as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas t0
			INNER JOIN tbl_mantas__tipo				t1	ON t1.id	= t0.tipoid
			INNER JOIN tbl_empresas					t2	ON t2.id	= t0.empresaid
			INNER JOIN tbl_personas					t3	ON t3.id	= t0.responsableid
			INNER JOIN tbl_mantas__norma			t4	ON t4.id	= t0.normaid
			INNER JOIN tbl_mantas__colores			t5	ON t5.id	= t0.colorid
			INNER JOIN tbl_mantas__largos			t6	ON t6.id	= t0.largoid
			INNER JOIN tbl_mantas__anchos			t7	ON t7.id	= t0.anchoid
			INNER JOIN tbl_mantas__separaciones		t8	ON t8.id	= t0.separacionid
			INNER JOIN tbl_mantas__formas			t9	ON t9.id	= t0.formaid 
			INNER JOIN tbl_mantas__marcas			t10	ON t10.id	= t0.marcaid
			INNER JOIN tbl_mantas__estados			t11 ON t11.id	= t0.estadoid
			WHERE t0.id > 0 ORDER BY t0.id"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return rows
		End Function


		Public Function GetById(id As Integer) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 				as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t1.name 			as tipoid,
				t0.codigo 			as codigo,
				t2.empresa 			as empresaid,
				t3.nombres 			as responsableid,
				t4.clase 			as normaid,
				t4.tension			as elementoTension, 
				CASE 
					WHEN t7.name =  460 THEN	t4.l460 
					WHEN t7.name >= 410 AND		t7.name < 460 THEN t4.l410
					WHEN t7.name >= 360 AND		t7.name < 410 THEN t4.l360  
					WHEN t7.name >= 280 THEN	t4.l280 
					WHEN t7.name >= 0 THEN 'NA'   
				END					as elementoCorriente,

				t5.name 			as colorid,
				t6.name 			as largoid,
				t7.name 			as anchoid,
				t8.name 			as separacionid,

				t9.name 			as formaid,
				t0.espesor			as espesor,
				t0.estilo			as estilo,
				t0.elongacion		as elongacion,
				t0.calibre			as calibre,

				t10.name 			as marcaid,
				t11.name 			as estadoid,
				t0.lote 			as lote,
				t0.fabricacion 		as fabricacion,
				t0.tipoSerial 		as tipoSerial,
				t0.comentario 		as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas t0
			INNER JOIN tbl_mantas__tipo				t1	ON t1.id	= t0.tipoid
			INNER JOIN tbl_empresas					t2	ON t2.id	= t0.empresaid
			INNER JOIN tbl_personas					t3	ON t3.id	= t0.responsableid
			INNER JOIN tbl_mantas__norma			t4	ON t4.id	= t0.normaid
			INNER JOIN tbl_mantas__colores			t5	ON t5.id	= t0.colorid
			INNER JOIN tbl_mantas__largos			t6	ON t6.id	= t0.largoid
			INNER JOIN tbl_mantas__anchos			t7	ON t7.id	= t0.anchoid
			INNER JOIN tbl_mantas__separaciones		t8	ON t8.id	= t0.separacionid
			INNER JOIN tbl_mantas__formas			t9	ON t9.id	= t0.formaid 
			INNER JOIN tbl_mantas__marcas			t10	ON t10.id	= t0.marcaid
			INNER JOIN tbl_mantas__estados			t11 ON t11.id	= t0.estadoid
			WHERE t0.id = {id}"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function GetByField(field As String, value As String) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 				as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t1.name 			as tipoid,
				t0.codigo 			as codigo,
				t2.empresa 			as empresaid,
				t3.nombres 			as responsableid,
				t4.clase 			as normaid,
				t4.tension			as elementoTension, 
				t7.name 			as anchoid,
				CASE 
					WHEN t7.name =  460 THEN	t4.l460 
					WHEN t7.name >= 410 AND		t7.name < 460 THEN t4.l410
					WHEN t7.name >= 360 AND		t7.name < 410 THEN t4.l360  
					WHEN t7.name >= 280 THEN	t4.l280 
					WHEN t7.name >= 0 THEN 'NA'   
				END					as elementoCorriente,

				t5.name 			as colorid,
				t6.name 			as largoid,
				t7.name 			as anchoid,
				t8.name 			as separacionid,
				t9.name 			as formaid,
				t0.espesor			as espesor,
				t0.estilo			as estilo,
				t0.elongacion		as elongacion,
				t0.calibre			as calibre,

				t10.name 			as marcaid,
				t11.name 			as estadoid,
				t0.lote 			as lote,
				t0.fabricacion 		as fabricacion,
				t0.tipoSerial 		as tipoSerial,
				t0.comentario 		as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas t0
			INNER JOIN tbl_mantas__tipo				t1	ON t1.id	= t0.tipoid
			INNER JOIN tbl_empresas					t2	ON t2.id	= t0.empresaid
			INNER JOIN tbl_personas					t3	ON t3.id	= t0.responsableid
			INNER JOIN tbl_mantas__norma			t4	ON t4.id	= t0.normaid
			INNER JOIN tbl_mantas__colores			t5	ON t5.id	= t0.colorid
			INNER JOIN tbl_mantas__largos			t6	ON t6.id	= t0.largoid
			INNER JOIN tbl_mantas__anchos			t7	ON t7.id	= t0.anchoid
			INNER JOIN tbl_mantas__separaciones		t8	ON t8.id	= t0.separacionid
			INNER JOIN tbl_mantas__formas			t9	ON t9.id	= t0.formaid 
			INNER JOIN tbl_mantas__marcas			t10	ON t10.id	= t0.marcaid
			INNER JOIN tbl_mantas__estados			t11 ON t11.id	= t0.estadoid
			WHERE t0.{field} = '{value}'"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function GetInfoById(id As String) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 				as id,
				t0.tipoid			as tipoid,
				t0.codigo 			as codigo,
				t4.clase 			as clase,
				t4.tension 			as tension,
				t9.name 			as marca,
				t7.name 			as largo,
				t7.name 			as ancho,
				t10.id				as estadoid,
				t10.name 			as estado,
				t0.comentario 		as observaciones 
			FROM
				tbl_mantas t0 
			INNER JOIN tbl_mantas__norma		t4	ON t4.id	= t0.normaid
			INNER JOIN tbl_mantas__anchos		t7	ON t7.id	= t0.anchoid
			INNER JOIN tbl_mantas__largos		t11	ON t11.id	= t0.largoid
			INNER JOIN tbl_mantas__marcas		t9	ON t9.id	= t0.marcaid
			INNER JOIN tbl_mantas__estados		t10 ON t10.id	= t0.estadoid
			WHERE t0.id = '{id}' ORDER BY t0.codigo"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)

			Dim data = db.Data()
			Return If(data.Rows.Count, data.Rows(0), Nothing)
		End Function


		Public Function InformacionRapida(Optional codigo As String = Nothing) As DataRow
			If IsNothing(codigo) = False Then Me.codigo = codigo

			Dim sql As String = $"
			SELECT 
				te.codigo	as codigo,
				tn.clase	as clase,
				CASE 
					WHEN `tl`.`name` =  460 THEN `tn`.`l460`
					WHEN `tl`.`name` >= 410 AND `tl`.`name` < 460 THEN `tn`.`l410`
					WHEN `tl`.`name` >= 360 AND `tl`.`name` < 410 THEN `tn`.`l360` 
					WHEN `tl`.`name` >= 280 THEN `tn`.`l280` 
					WHEN `tl`.`name` >= 0 THEN 'NA'   
				END			as corrienteFalla,
				tn.tension	as tension,
				tm.name		as marca,
   				tl.name		as longitud 
			FROM 
				tbl_mantas te 
			LEFT JOIN tbl_mantas__norma  tn	ON	tn.id = te.normaid 
			LEFT JOIN tbl_mantas__marcas tm	ON	tm.id = te.marcaid 
			LEFT JOIN tbl_mantas__anchos tl	ON	tl.id = te.anchoid 
			WHERE te.codigo = '{Me.codigo}';
			"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)

			Dim data = db.Data()
			Return If(data.Rows.Count, data.Rows(0), Nothing)
		End Function


		Public Function EstaCerradaLaSolicitudDelElemento(elemento As ElementoSolicitud) As Boolean
			Dim solicitudForm = New SolicitudFormModel
			Dim row = solicitudForm.EstadoSolcitud(elemento.id)
			If row Is Nothing Then Return True



			Dim solicitudCodigo = Convert.ToString(row.Item("codigo"))
			Dim solicitudEstado = Convert.ToString(row.Item("estadoid"))
			Dim elementoEstado = Convert.ToString(row.Item("elementoEstado"))
			Dim ensayoCodigo = Convert.ToString(row.Item("ensayoCodigo"))
			Dim na = Convert.ToString(row.Item("na"))
			Dim nb = Convert.ToString(row.Item("nb"))
			Dim Ra = Convert.ToString(row.Item("Ra")).ToUpper()
			Dim Rb = Convert.ToString(row.Item("Rb")).ToUpper()


			'Primero verificar el estado del elemento: si está fallado dar prioridad a este valor
			If elementoEstado = CInt(MantasModel.Estado.Fallado).ToString() Then
				App.Toast($"No se puede generar una solicitud porque el estado de esta elemento es {MantasModel.Estado.Fallado.ToString()}.")
				Return False
			End If

			If Ra = "NC" And Rb = "NC" Then
				App.Toast($"No se puede generar la solicitud del elemento {elemento.elementoCodigo} porque en el ensayo {ensayoCodigo} falló en los nodos {na} y {nb}.")
				Return False
			End If

			If Ra = "NC" Then
				App.Toast($"No se puede generar la solicitud del elemento {elemento.elementoCodigo} porque en el ensayo {ensayoCodigo} el nodo {na} no pasó la prueba.")
				Return False
			End If

			If Rb = "NC" Then
				App.Toast($"No se puede generar la solicitud del elemento {elemento.elementoCodigo} porque en el ensayo {ensayoCodigo} el nodo {nb} no pasó la prueba.")
				Return False
			End If


			If solicitudEstado = CInt(Hanco.EPP.Mantas.SolicitudEstado.Cerrada).ToString() Then
				Return True
			Else
				App.Toast($"No se puede generar la solicitud del elemento {elemento.elementoCodigo} porque la solicitud más reciente {solicitudCodigo} no ha sido cerrada.")
				Return False
			End If

		End Function


#End Region



	End Class


	Public Class MantaFormModel

		Public empresaid As String
		Public responsableid As String

		Public tipoid As String

		Public tipoSerial As String
		Public codigo As String
		Public normaid As String
		Public colorid As String
		Public largoid As String
		Public anchoid As String
		Public separacionid As String

		Public formaid As String
		Public espesor As String
		Public estilo As String
		Public elongacion As String
		Public calibre As String


		Public marcaid As String
		Public lote As String
		Public fabricacion As String
		Public estadoid As String
		Public comentario As String


		Sub New()
			Me.Reset()
		End Sub

		Public Sub Reset()
			Me.empresaid = ""
			Me.responsableid = ""

			Me.tipoid = ""

			Me.tipoSerial = ""
			Me.codigo = ""
			Me.normaid = ""
			Me.colorid = ""
			Me.largoid = ""
			Me.anchoid = ""
			Me.separacionid = ""

			Me.formaid = ""
			Me.espesor = ""
			Me.estilo = ""
			Me.elongacion = ""
			Me.calibre = ""

			Me.marcaid = ""
			Me.lote = ""
			Me.fabricacion = ""
			Me.estadoid = ""
			Me.comentario = ""
		End Sub


		Public Overrides Function ToString() As String
			Dim s As String = ""

			s += $"Empresa: {vbTab}{Me.empresaid}{vbNewLine}"
			s += $"Responsable: {vbTab}{Me.responsableid}{vbNewLine}"
			s += $"Tipo_ID: {vbTab}{vbTab}{Me.tipoid}{vbNewLine}"
			s += $"Tipo_Serial: {vbTab}{Me.tipoSerial}{vbNewLine}"
			s += $"Código: {vbTab}{vbTab}{Me.codigo}{vbNewLine}"
			s += $"Norma_ID: {vbTab}{Me.normaid}{vbNewLine}"
			s += $"Color_ID: {vbTab}{Me.colorid}{vbNewLine}"
			s += $"Largo_ID: {vbTab}{vbTab}{Me.largoid}{vbNewLine}"
			s += $"Ancho_ID: {vbTab}{Me.anchoid}{vbNewLine}"
			s += $"Separacion_ID: {vbTab}{Me.separacionid}{vbNewLine}"
			s += $"Forma_ID: {vbTab}{Me.formaid }{vbNewLine}"
			s += $"Marca_ID: {vbTab}{Me.marcaid}{vbNewLine}"
			s += $"Lote_ID: {vbTab}{vbTab}{Me.lote}{vbNewLine}"
			s += $"Fabricación: {vbTab}{Me.fabricacion}{vbNewLine}"
			s += $"Estado_ID: {vbTab}{Me.estadoid}{vbNewLine}"
			s += $"Comentario: {vbTab}{Me.comentario}{vbNewLine}"

			Return s
		End Function




#Region "Database"


		Public Function GetListaPersonas() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 				as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t1.id 				as empresaid,
				t0.codigo 			as codigo,
				t0.nombres 			as nombres,
				t0.apellidos 		as apellidos,
				t0.nidentificacion	as nidentificacion,
				t0.cargo 			as cargo,
				t0.email 			as email,
				t0.telefono 		as telefono,
				t0.celular 			as celular,
				t0.ciudad 			as ciudad,
				t0.departamento 	as departamento,
				t0.pais 			as pais,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM 
				tbl_personas t0 
			INNER JOIN tbl_empresas t1 ON t1.id = t0.empresaid 
			WHERE t0.id > 0 ORDER BY t0.codigo"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Return db.Data()
		End Function

		Public Function GetTiposElementos() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 			as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 		as name,
				t0.descr 		as descr,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__tipo t0 
			WHERE t0.id > 0 ORDER BY t0.id"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Return db.Data()
		End Function

		Public Function GetPersonaById(id As Integer) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 				as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t1.codigo 			as empresaid,
				t0.codigo 			as codigo,
				t0.nombres 			as nombres,
				t0.apellidos 		as apellidos,
				t0.nidentificacion	as nidentificacion,
				t0.cargo 			as cargo,
				t0.email 			as email,
				t0.telefono 		as telefono,
				t0.celular 			as celular,
				t0.ciudad 			as ciudad,
				t0.departamento 	as departamento,
				t0.pais 			as pais,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_personas t0
			INNER JOIN tbl_empresas t1 ON t1.id = t0.empresaid
			WHERE t0.id = {id}"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return If(table.Rows.Count > 0, table.Rows(0), Nothing)
		End Function

		Public Function GetCodigosGuantes(codigo As String) As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 				as id,
				t0.codigo 			as codigo 
			FROM
				tbl_mantas t0 
			WHERE t0.codigo LIKE '%{codigo}%'"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Return db.Data()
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
				tbl_mantas__norma t0
			WHERE t0.id > 0 ORDER BY t0.id"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Return db.Data()
		End Function

		Public Function GetColores() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 			as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 		as name,
				t0.descr 		as descr,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__colores t0 
			WHERE t0.id > 0 ORDER BY t0.id"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Return db.Data()
		End Function

		Public Function GetLargos() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 			as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 		as name,
				t0.descr 		as descr,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__largos t0 
			WHERE t0.id > 0 ORDER BY t0.id"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Return db.Data()
		End Function

		Public Function GetAnchos() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 			as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 		as name,
				t0.descr 		as descr,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__anchos t0 
			WHERE t0.id > 0 ORDER BY t0.id"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Return db.Data()
		End Function

		Public Function GetSeparaciones() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 			as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 		as name,
				t0.descr 		as descr,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__separaciones t0 
			WHERE t0.id > 0 ORDER BY t0.id"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Return db.Data()
		End Function


		Public Function GetFormas() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 			as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 		as name,
				t0.descr 		as descr,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__formas t0 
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
				tbl_mantas__marcas t0 
			WHERE t0.id > 0 ORDER BY t0.name"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Return db.Data()
		End Function


		Public Function GetEstados() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 			as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 		as name,
				t0.descr 		as descr,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__estados t0 
			WHERE t0.id > 0 ORDER BY t0.id"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Return db.Data()
		End Function


		Public Function GetByField(field As String, value As String) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id		as id,
				t0.codigo	as codigo 
			FROM
				tbl_mantas t0 
			WHERE t0.{field} = '{value}'"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return If(table.Rows.Count > 0, table.Rows(0), Nothing)
		End Function


		Public Function CreateAsync() As Boolean
			Dim model = Me

			Dim fields = New List(Of String)
			fields.Add("tipoid")
			fields.Add("empresaid")
			fields.Add("responsableid")
			fields.Add("normaid")
			fields.Add("colorid")
			fields.Add("largoid")
			fields.Add("anchoid")
			fields.Add("separacionid")
			fields.Add("formaid")
			fields.Add("espesor")
			fields.Add("estilo")
			fields.Add("elongacion")
			fields.Add("calibre")

			fields.Add("marcaid")
			fields.Add("estadoid")
			fields.Add("codigo")
			fields.Add("lote")
			fields.Add("fabricacion")
			fields.Add("tipoSerial")
			fields.Add("comentario")

			Dim values = New List(Of String)
			values.Add(model.tipoid)
			values.Add(model.empresaid)
			values.Add(model.responsableid)
			values.Add(model.normaid)
			values.Add(model.colorid)
			values.Add(model.largoid)
			values.Add(model.anchoid)
			values.Add(model.separacionid)
			values.Add(model.formaid)
			values.Add(model.espesor)
			values.Add(model.estilo)
			values.Add(model.elongacion)
			values.Add(model.calibre)
			values.Add(model.marcaid)
			values.Add(model.estadoid)
			values.Add(model.codigo)
			values.Add(model.lote)
			values.Add(model.fabricacion)
			values.Add(model.tipoSerial)
			values.Add(model.comentario)

			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Insert("tbl_mantas", fields, values).Get()
			'File.WriteAllText("tbl_mantas.txt", db.GetSql())
			Return result
		End Function


		Public Function GetElementoById(id As String) As DataRow
			Dim sql As String = $"
			SELECT  
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t1.id 				as tipoid,
				t1.name 			as tipo,
				t2.id 				as empresaid,
				t2.empresa 			as empresa,
				t3.id 				as responsableid,
				t3.nombres 			as responsable,
				t4.id 				as normaid,
				t4.clase 			as norma,
				t5.id 				as colorid,
				t5.name 			as color,

				t6.id 				as largoid,
				t6.name 			as largo,
				t7.id 				as anchoid,
				t7.name 			as ancho,
				t8.id 				as separacionid,
				t8.name 			as separacion,
				t9.id 				as formaid,
				t9.name 			as forma,
				t0.espesor			as espesor,
				t0.estilo			as estilo,
				t0.elongacion		as elongacion,
				t0.calibre			as calibre,
				t10.id 				as marcaid,
				t10.name 			as marca,
				t11.id 				as estadoid,
				t11.name 			as estado,
				t0.id 				as id,
				t0.codigo 			as codigo,
				t0.lote 			as lote,
				t0.fabricacion 		as fabricacion,
				t0.tipoSerial 		as tipoSerial,
				t0.comentario 		as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM 
				tbl_mantas t0 
			INNER JOIN tbl_mantas__tipo			t1	ON t1.id	= t0.tipoid
			INNER JOIN tbl_empresas				t2	ON t2.id	= t0.empresaid
			INNER JOIN tbl_personas				t3	ON t3.id	= t0.responsableid
			INNER JOIN tbl_mantas__norma		t4	ON t4.id	= t0.normaid
			INNER JOIN tbl_mantas__colores		t5	ON t5.id	= t0.colorid
			INNER JOIN tbl_mantas__largos		t6	ON t6.id	= t0.largoid
			INNER JOIN tbl_mantas__anchos		t7	ON t7.id	= t0.anchoid
			INNER JOIN tbl_mantas__separaciones	t8	ON t8.id	= t0.separacionid
			INNER JOIN tbl_mantas__formas		t9	ON t9.id	= t0.formaid 
			INNER JOIN tbl_mantas__marcas		t10	ON t10.id	= t0.marcaid
			INNER JOIN tbl_mantas__estados		t11 ON t11.id	= t0.estadoid
			WHERE t0.id = '{id}'"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return If(table.Rows.Count > 0, table.Rows(0), Nothing)
		End Function


		Public Function UpdateAsync(id As Integer) As Boolean
			Dim sql As String = $"
			UPDATE 
				tbl_mantas t0 
			SET 
				t0.tipoid 			= '{tipoid}',
				t0.empresaid 		= '{empresaid}',
				t0.responsableid	= '{responsableid}',
				t0.normaid 			= '{normaid}',
				t0.colorid 			= '{colorid}',
				t0.largoid 			= '{largoid}',
				t0.anchoid 			= '{anchoid}',
				t0.separacionid		= '{separacionid}',
				t0.formaid			= '{formaid}',
				t0.espesor			= '{espesor}',
				t0.estilo			= '{estilo}',
				t0.elongacion		= '{elongacion}',
				t0.calibre			= '{calibre}',
				t0.marcaid 			= '{marcaid}',
				t0.estadoid 		= '{estadoid}',
				t0.codigo 			= '{codigo}',
				t0.lote 			= '{lote}',
				t0.fabricacion		= '{fabricacion}',
				t0.tipoSerial		= '{tipoSerial}',
				t0.comentario		= '{comentario}' 
			WHERE t0.id = {id}"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Return result
		End Function


#End Region


	End Class



End Namespace


