Imports IGT.Equipos.Core


Namespace EPP.Mantas

	Public Class InformesMantasModel
		Inherits Model

		'/*Informe*/
		Public informeCodigo As String
		Public informeFechaExpedicion As Object
		Public solicitudCodigo As String
		Public informeAprobacion As String
		Public solicitudFechaIngreso As Object
		'/*Personsa responsable*/
		Public responsableCodigo As String
		Public responsableNombre As String
		Public responsableDocumento As String
		Public responsableEmail As String
		Public responsableTelefono As String
		Public responsableCelular As String
		'/*Empresa*/
		Public empresaRazonSocial As String
		Public empresaNIT As String
		Public empresaDepartamento As String
		Public empresaDireccion As String
		Public empresaNombre As String
		Public empresaTelefono As String
		Public empresaCiudad As String
		Public empresaPais As String
		'/*Elemento EPP*/
		Public elementoCodigo As String
		Public elementoClase As String
		Public elementoLargo As String
		Public elementoAncho As String
		Public elementoSeparacion As String
		Public elementoForma As String
		Public elementoEspesor As String
		Public elementoEstilo As String
		Public elementoElongacion As String
		Public elementoCalibre As String
		Public elementoMarca As String
		Public elementoLote As String
		'/*Ensayo*/
		Public ensayoCodigo As String
		Public ensayoFecha As Object
		Public ensayoTm As String
		Public ensayoTsd As String
		Public ensayoHm As String
		Public ensayoHsd As String
		Public ensayoTensionAplicada As String
		Public ensayoDuracion As String
		Public ensayoCorrienteLimite As String
		Public ensayoNodoA As String
		Public ensayoIsda As String
		Public ensayoIma As String
		Public ensayoResultdoA As String
		Public ensayoObservacionA As String
		Public ensayoNodoB As String
		Public ensayoIsdb As String
		Public ensayoImb As String
		Public ensayoResultdoB As String
		Public ensayoObservacionB As String
		Public ensayoTensionLimite As String
		'/*Funcionarios*/
		Public funcionarioRealiza As String
		Public funcionarioAprueba As String
		'/*Comentarios*/
		Public comentarioGeneral As String
		Public comentarioAdicional As String
		Public comentarioSolicitud As String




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
			cols.Add({"Fecha actualización", 120, True})
			cols.Add({"Informe Código", 130, True})
			cols.Add({"Informe Fecha Expedición", 120, True})
			cols.Add({"Solicitud Código", 120, True})
			cols.Add({"Informe Aprobación", 100, True})
			cols.Add({"Solicitud Fecha Ingreso", 120, True})


			'COD-ELEMENTO BEGIN
			cols.Add({"Código del elemento", 120, True})
			cols.Add({"Clase del elemento", 35, True})
			cols.Add({"Largo", 80, True})
			cols.Add({"Ancho", 80, True})
			cols.Add({"Separación", 80, True})
			cols.Add({"Marca del elemento", 120, True})
			cols.Add({"Lote del elemento", 80, True})
			cols.Add({"Código del ensayo", 130, True})
			cols.Add({"Fecha del ensayo", 120, True})
			cols.Add({"Temperatura [ºC]", 50, True})
			cols.Add({"Temperatura Incertidumbre [ºC]", 50, True})
			cols.Add({"Humedad relativa [%]", 50, True})
			cols.Add({"Humedad Incertidumbre [%]", 50, True})
			cols.Add({"Tensión del ensayo", 50, True})
			cols.Add({"Duración del ensayo", 50, True})
			cols.Add({"Corriente Límite", 50, True})
			cols.Add({"Posición A", 35, True})
			cols.Add({"Corriente Incertidumbre A [mA]", 50, True})
			cols.Add({"Corriente ensayo A [mA]", 50, True})
			cols.Add({"Resultado del ensayo A", 40, True})
			cols.Add({"Observación del ensayo A", 100, True})
			cols.Add({"Posición B", 35, True})
			cols.Add({"Corriente Incertidumbre B [mA]", 60, True})
			cols.Add({"Corriente ensayo B [mA]", 60, True})
			cols.Add({"Resultado del ensayo B", 40, True})
			cols.Add({"Observación del ensayo B", 100, True})
			cols.Add({"Tensión Límite [kV]", 50, True})
			'COD-ELEMENTO END



			cols.Add({"Responsable Código", 120, True})
			cols.Add({"Responsable Nombre", 150, True})
			cols.Add({"Responsable Documento", 100, True})
			cols.Add({"Responsble email", 180, True})
			cols.Add({"Responsable teléfono", 100, True})
			cols.Add({"Responsable celular", 100, True})
			cols.Add({"Empresa Razón Social", 120, True})
			cols.Add({"Empresa NIT", 100, True})
			cols.Add({"Empresa Departamento", 120, True})
			cols.Add({"Empresa Dirección", 150, True})
			cols.Add({"Empresa Nombre", 120, True})
			cols.Add({"Empresa teléfono", 100, True})
			cols.Add({"Emrpesa Ciudad", 120, True})
			cols.Add({"Empresa País", 120, True})
			'BEGIN



			'END
			cols.Add({"Código del funcionario que realiza", 120, True})
			cols.Add({"Código del funcionario que aprueba", 120, True})
			cols.Add({"Comentario general", 150, True})
			cols.Add({"Comentario adicional", 150, True})
			cols.Add({"Comentario de la solicitud", 150, True})
			cols.Add({"FECHA DE CREACIÓN", 120, True})
		End Sub


		Public Shadows Sub Reset()
		End Sub


		Public Shadows Function Descripcion() As String
			Return Nothing
		End Function


		Public Function Create() As Boolean
			Dim model = Me


			Dim fields = New List(Of String)
			fields.Add("informeCodigo")
			fields.Add("informeFechaExpedicion")
			fields.Add("solicitudCodigo")
			fields.Add("informeAprobacion")
			fields.Add("solicitudFechaIngreso")
			'/*Personsa responsable*/
			fields.Add("responsableCodigo")
			fields.Add("responsableNombre")
			fields.Add("responsableDocumento")
			fields.Add("responsableEmail")
			fields.Add("responsableTelefono")
			fields.Add("responsableCelular")
			'/*Empresa*/
			fields.Add("empresaRazonSocial")
			fields.Add("empresaNIT")
			fields.Add("empresaDepartamento")
			fields.Add("empresaDireccion")
			fields.Add("empresaNombre")
			fields.Add("empresaTelefono")
			fields.Add("empresaCiudad")
			fields.Add("empresaPais")
			'/*Elemento EPP*/
			fields.Add("elementoCodigo")
			fields.Add("elementoClase")
			fields.Add("elementoLargo")
			fields.Add("elementoAncho")
			fields.Add("elementoSeparacion")
			fields.Add("elementoForma")
			fields.Add("elementoEspesor")
			fields.Add("elementoEstilo")
			fields.Add("elementoElongacion")
			fields.Add("elementoCalibre")
			fields.Add("elementoMarca")
			fields.Add("elementoLote")
			'/*Ensayo*/
			fields.Add("ensayoCodigo")
			fields.Add("ensayoFecha")
			fields.Add("ensayoTm")
			fields.Add("ensayoTsd")
			fields.Add("ensayoHm")
			fields.Add("ensayoHsd")
			fields.Add("ensayoTensionAplicada")
			fields.Add("ensayoDuracion")
			fields.Add("ensayoCorrienteLimite")
			fields.Add("ensayoNodoA")
			fields.Add("ensayoIsda")
			fields.Add("ensayoIma")
			fields.Add("ensayoResultdoA")
			fields.Add("ensayoObservacionA")
			fields.Add("ensayoNodoB")
			fields.Add("ensayoIsdb")
			fields.Add("ensayoImb")
			fields.Add("ensayoResultdoB")
			fields.Add("ensayoObservacionB")
			fields.Add("ensayoTensionLimite")
			'/*Funcionarios*/
			fields.Add("funcionarioRealiza")
			fields.Add("funcionarioAprueba")
			'/*Comentarios*/
			fields.Add("comentarioGeneral")
			fields.Add("comentarioAdicional")
			fields.Add("comentarioSolicitud")


			Dim values = New List(Of String)
			values.Add(model.informeCodigo)
			values.Add(model.informeFechaExpedicion)
			values.Add(model.solicitudCodigo)
			values.Add(model.informeAprobacion)
			values.Add(model.solicitudFechaIngreso)
			'/*Personsa responsable*/
			values.Add(model.responsableCodigo)
			values.Add(model.responsableNombre)
			values.Add(model.responsableDocumento)
			values.Add(model.responsableEmail)
			values.Add(model.responsableTelefono)
			values.Add(model.responsableCelular)
			'/*Empresa*/
			values.Add(model.empresaRazonSocial)
			values.Add(model.empresaNIT)
			values.Add(model.empresaDepartamento)
			values.Add(model.empresaDireccion)
			values.Add(model.empresaNombre)
			values.Add(model.empresaTelefono)
			values.Add(model.empresaCiudad)
			values.Add(model.empresaPais)
			'/*Elemento EPP*/
			values.Add(model.elementoCodigo)
			values.Add(model.elementoClase)
			values.Add(model.elementoLargo)
			values.Add(model.elementoAncho)
			values.Add(model.elementoSeparacion)
			values.Add(model.elementoForma)
			values.Add(model.elementoEspesor)
			values.Add(model.elementoEstilo)
			values.Add(model.elementoElongacion)
			values.Add(model.elementoCalibre)
			values.Add(model.elementoMarca)
			values.Add(model.elementoLote)
			'/*Ensayo*/
			values.Add(model.ensayoCodigo)
			values.Add(model.ensayoFecha)
			values.Add(model.ensayoTm)
			values.Add(model.ensayoTsd)
			values.Add(model.ensayoHm)
			values.Add(model.ensayoHsd)
			values.Add(model.ensayoTensionAplicada)
			values.Add(model.ensayoDuracion)
			values.Add(model.ensayoCorrienteLimite)
			values.Add(model.ensayoNodoA)
			values.Add(model.ensayoIsda)
			values.Add(model.ensayoIma)
			values.Add(model.ensayoResultdoA)
			values.Add(model.ensayoObservacionA)
			values.Add(model.ensayoNodoB)
			values.Add(model.ensayoIsdb)
			values.Add(model.ensayoImb)
			values.Add(model.ensayoResultdoB)
			values.Add(model.ensayoObservacionB)
			values.Add(model.ensayoTensionLimite)
			'/*Funcionarios*/
			values.Add(model.funcionarioRealiza)
			values.Add(model.funcionarioAprueba)
			'/*Comentarios*/
			values.Add(model.comentarioGeneral)
			values.Add(model.comentarioAdicional)
			values.Add(model.comentarioSolicitud)

			Dim db As IDatabase = New DatabaseMySQL
			Dim resp = db.Insert("tbl_mantas__ensayosinformesv1", fields, values).Get()
			IO.File.WriteAllText("tbl_mantas__ensayosinformesv1.txt", db.GetSql())
			Return resp
		End Function


		Public Function ReadAsync() As DataTable
			Dim sql As String = $"
			SELECT
                t0.id 								as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')					as fupdated,
				t0.informeCodigo 					as informeCodigo,
				date_format(str_to_date(t0.informeFechaExpedicion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')		as informeFechaExpedicion,
				t0.solicitudCodigo 					as solicitudCodigo,
				t0.informeAprobacion 				as informeAprobacion,
				date_format(str_to_date(t0.solicitudFechaIngreso,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')		as solicitudFechaIngreso,

				t0.elementoCodigo 					as elementoCodigo,
				t0.elementoClase 					as elementoClase,
				t0.elementoLargo 					as elementoLargo,
				t0.elementoAncho 					as elementoAncho,
				t0.elementoSeparacion				as elementoSeparacion,
				t0.elementoMarca 					as elementoMarca,
				t0.elementoLote 					as elementoLote,
				t0.ensayoCodigo 					as ensayoCodigo,
				date_format(str_to_date(t0.ensayoFecha,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 				as ensayoFecha,
				t0.ensayoTm 						as ensayoTm,
				t0.ensayoTsd						as ensayoTsd,
				t0.ensayoHm 						as ensayoHm,
				t0.ensayoHsd 						as ensayoHsd,
				t0.ensayoTensionAplicada 			as ensayoTensionAplicada,
				t0.ensayoDuracion 					as ensayoDuracion,
				t0.ensayoCorrienteLimite 			as ensayoCorrienteLimite,
				t0.ensayoNodoA 						as ensayoNodoA,
				t0.ensayoIsda						as ensayoIsda,
				t0.ensayoIma 						as ensayoIma,
				t0.ensayoResultdoA 					as ensayoResultdoA,
				t0.ensayoObservacionA 				as ensayoObservacionA,
				t0.ensayoNodoB 						as ensayoNodoB,
				t0.ensayoIsdb						as ensayoIsdb,
				t0.ensayoImb 						as ensayoImb,
				t0.ensayoResultdoB 					as ensayoResultdoB,
				t0.ensayoObservacionB 				as ensayoObservacionB,
				t0.ensayoTensionLimite 				as ensayoTensionLimite,

				t0.responsableCodigo 				as responsableCodigo,
				t0.responsableNombre 				as responsableNombre,
				t0.responsableDocumento 			as responsableDocumento,
				t0.responsableEmail 				as responsableEmail,
				t0.responsableTelefono 				as responsableTelefono,
				t0.responsableCelular 				as responsableCelular,
				t0.empresaRazonSocial 				as empresaRazonSocial,
				t0.empresaNIT 						as empresaNIT,
				t0.empresaDepartamento 				as empresaDepartamento,
				t0.empresaDireccion 				as empresaDireccion,
				t0.empresaNombre 					as empresaNombre,
				t0.empresaTelefono 					as empresaTelefono,
				t0.empresaCiudad 					as empresaCiudad,
				t0.empresaPais 						as empresaPais,

				t0.funcionarioRealiza 				as funcionarioRealiza,
				t0.funcionarioAprueba 				as funcionarioAprueba,
				t0.comentarioGeneral 				as comentarioGeneral,
				t0.comentarioAdicional 				as comentarioAdicional,
				t0.comentarioSolicitud 				as comentarioSolicitud,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')					as fcreated
			FROM
				tbl_mantas__ensayosinformesv1 t0
			WHERE t0.id > 0 ORDER BY t0.id"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return rows
		End Function


		Public Function GetById(id As Integer) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 								as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')					as fupdated,
				t0.informeCodigo 					as informeCodigo,
				date_format(str_to_date(t0.informeFechaExpedicion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')		as informeFechaExpedicion,
				t0.solicitudCodigo 					as solicitudCodigo,
				t0.informeAprobacion 				as informeAprobacion,
				date_format(str_to_date(t0.solicitudFechaIngreso,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')		as solicitudFechaIngreso,

				t0.elementoCodigo 					as elementoCodigo,
				t0.elementoClase 					as elementoClase,
				t0.elementoLongitud 				as elementoLongitud,
				t0.elementoMarca 					as elementoMarca,
				t0.elementoLote 					as elementoLote,
				t0.ensayoCodigo 					as ensayoCodigo,
				date_format(str_to_date(t0.ensayoFecha,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 				as ensayoFecha,
				t0.ensayoTm 						as ensayoTm,
				t0.ensayoTsd						as ensayoTsd,
				t0.ensayoHm 						as ensayoHm,
				t0.ensayoHsd 						as ensayoHsd,
				t0.ensayoTensionAplicada 			as ensayoTensionAplicada,
				t0.ensayoDuracion 					as ensayoDuracion,
				t0.ensayoCorrienteLimite 			as ensayoCorrienteLimite,
				t0.ensayoNodoA 						as ensayoNodoA,
				t0.ensayoIsda						as ensayoIsda,
				t0.ensayoIma 						as ensayoIma,
				t0.ensayoResultdoA 					as ensayoResultdoA,
				t0.ensayoObservacionA 				as ensayoObservacionA,
				t0.ensayoNodoB 						as ensayoNodoB,
				t0.ensayoIsdb						as ensayoIsdb,
				t0.ensayoImb 						as ensayoImb,
				t0.ensayoResultdoB 					as ensayoResultdoB,
				t0.ensayoObservacionB 				as ensayoObservacionB,
				t0.ensayoTensionLimite 				as ensayoTensionLimite,

				t0.responsableCodigo 				as responsableCodigo,
				t0.responsableNombre 				as responsableNombre,
				t0.responsableDocumento 			as responsableDocumento,
				t0.responsableEmail 				as responsableEmail,
				t0.responsableTelefono 				as responsableTelefono,
				t0.responsableCelular 				as responsableCelular,
				t0.empresaRazonSocial 				as empresaRazonSocial,
				t0.empresaNIT 						as empresaNIT,
				t0.empresaDepartamento 				as empresaDepartamento,
				t0.empresaDireccion 				as empresaDireccion,
				t0.empresaNombre 					as empresaNombre,
				t0.empresaTelefono 					as empresaTelefono,
				t0.empresaCiudad 					as empresaCiudad,
				t0.empresaPais 						as empresaPais,

				t0.funcionarioRealiza 				as funcionarioRealiza,
				t0.funcionarioAprueba 				as funcionarioAprueba,
				t0.comentarioGeneral 				as comentarioGeneral,
				t0.comentarioAdicional 				as comentarioAdicional,
				t0.comentarioSolicitud 				as comentarioSolicitud,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')					as fcreated
			FROM
				tbl_mantas__ensayosinformesv1 t0
			WHERE t0.id = '{id}'"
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
				t0.informeCodigo 		as informeCodigo,
				date_format(str_to_date(t0.informeFechaExpedicion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as informeFechaExpedicion,
				t0.solicitudCodigo 		as solicitudCodigo,
				t0.informeAprobacion 		as informeAprobacion,
				date_format(str_to_date(t0.solicitudFechaIngreso,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as solicitudFechaIngreso,
				t0.responsableCodigo 		as responsableCodigo,
				t0.responsableNombre 		as responsableNombre,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableEmail 		as responsableEmail,
				t0.responsableTelefono 		as responsableTelefono,
				t0.responsableCelular 		as responsableCelular,
				t0.empresaRazonSocial 		as empresaRazonSocial,
				t0.empresaNIT 		as empresaNIT,
				t0.empresaDepartamento 		as empresaDepartamento,
				t0.empresaDireccion 		as empresaDireccion,
				t0.empresaNombre 		as empresaNombre,
				t0.empresaTelefono 		as empresaTelefono,
				t0.empresaCiudad 		as empresaCiudad,
				t0.empresaPais 		as empresaPais,
				t0.elementoCodigo 		as elementoCodigo,
				t0.elementoClase 		as elementoClase,
				t0.elementoLongitud 		as elementoLongitud,
				t0.elementoMarca 		as elementoMarca,
				t0.elementoLote 		as elementoLote,
				t0.ensayoCodigo 		as ensayoCodigo,
				date_format(str_to_date(t0.ensayoFecha,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as ensayoFecha,
				t0.ensayoTemperatura 		as ensayoTemperatura,
				t0.ensayoTemperaturaIncertidumbre 		as ensayoTemperaturaIncertidumbre,
				t0.ensayoHumedad 		as ensayoHumedad,
				t0.ensayoHumedadIncertidumbre 		as ensayoHumedadIncertidumbre,
				t0.ensayoTension 		as ensayoTension,
				t0.ensayoDuracion 		as ensayoDuracion,
				t0.elementoCorrienteFalla 		as elementoCorrienteFalla,
				t0.ensayoPosicion1 		as ensayoPosicion1,
				t0.ensayoCorrienteIncertidumbre1 		as ensayoCorrienteIncertidumbre1,
				t0.ensayoCorriente1 		as ensayoCorriente1,
				t0.ensayoAceptacion1 		as ensayoAceptacion1,
				t0.ensayoComentario1 		as ensayoComentario1,
				t0.ensayoPosicion2 		as ensayoPosicion2,
				t0.ensayoCorrienteIncertidumbre2 		as ensayoCorrienteIncertidumbre2,
				t0.ensayoCorriente2 		as ensayoCorriente2,
				t0.ensayoAceptacion2 		as ensayoAceptacion2,
				t0.ensayoComentario2 		as ensayoComentario2,
				t0.elementoTension 		as elementoTension,
				t0.codigoFuncionarioQueRealiza 		as codigoFuncionarioQueRealiza,
				t0.codigoFuncionarioQueAprueba 		as codigoFuncionarioQueAprueba,
				t0.solicitudComentario 		as solicitudComentario,
				t0.ensayoComentario 		as ensayoComentario,
				t0.informeComentario 		as informeComentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos__informes_v1 t0
			WHERE t0.{field} = '{value}'"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function
		Public Function ConsultarInformacion(codigoEnsayo As String) As DataRow
			Dim sql As String = $"
					/*Informe de ensayo V1*/
					SELECT 
						REPLACE( t0.codigo, 'DEG', 'EPR' ) 		as informeCodigo,
						NOW() 									as informeFechaExpedicion,
						t1.codigo 								as solicitudCodigo,
						'NO APROBADO'							as informeAprobacion,
						date_format(str_to_date(t1.ingreso,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 	as solicitudFechaIngreso,

						/*Elemento EPP*/
						t4.codigo 								as elementoCodigo,
						t5.clase 								as elementoClase,
						t6.name 								as elementoLargo,
						t9.name 								as elementoAncho,
						t10.name 								as elementoSeparacion,
						t10.name 								as elementoForma,
						t4.espesor								as elementoEspesor,
						t4.estilo								as elementoEstilo,
						t4.elongacion							as elementoElongacion,
						t4.calibre								as elementoCalibre,
						t7.name 								as elementoMarca,
						t4.lote									as elementoLote,
						/*Ensayo*/
						t0.codigo								as ensayoCodigo,
						date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 	as ensayoFecha,
						t0.Tm									as ensayoTm,
						t0.Tsd									as ensayoTsd,
						t0.Hm									as ensayoHm,
						t0.Hsd									as ensayoHsd,
						t0.tensionaplicada 						as ensayoTensionAplicada,
						t0.duracion								as ensayoDuracion,
						t0.corrientelimite						as ensayoCorrienteLimite,
						t0.na									as ensayoNodoA,
						t0.Isda									as ensayoIsda,
						t0.Ima									as ensayoIma,
						t0.Ra									as ensayoResultdoA,
						t0.Oa									as ensayoObservacionA,
						t0.nb									as ensayoNodoB,
						t0.Isdb									as ensayoIsdb,
						t0.Imb									as ensayoImb,
						t0.Rb									as ensayoResultdoB,
						t0.Ob									as ensayoObservacionB,
						t0.tensionlimite 						as ensayoTensionLimite,

						/*Personsa responsable*/
						t8.codigo								as responsableCodigo,
						CONCAT(t8.nombres, ' ', t8.apellidos) 	as responsableNombre,
						t8.nidentificacion						as responsableDocumento,
						t8.email								as responsableEmail,
						t8.telefono								as responsableTelefono,
						t8.celular								as responsableCelular,
						/*Empresa*/
						t3.razonsocial							as empresaRazonSocial,
						t3.nit									as empresaNIT,
						t3.departamento							as empresaDepartamento,
						t3.direccion							as empresaDireccion,
						t3.empresa								as empresaNombre,
						t3.telefono								as empresaTelefono,
						t3.ciudad								as empresaCiudad,
						t3.pais									as empresaPais,

						/*Funcionarios*/
						NULL									as funcionarioRealiza,
						NULL 									as funcionarioAprueba,
						/*Comentarios*/
						t0.comentario 							as comentarioGeneral,
						NULL									as comentarioAdicional,
						t1.comentario							as comentarioSolicitud 
					FROM 
						tbl_mantas__ensayos t0 
					LEFT JOIN tbl_solicitudes 				t1 	ON t1.id = t0.solicitudid 
					LEFT JOIN tbl_personas 					t2 	ON t2.id = t1.responsableid 
					LEFT JOIN tbl_empresas 					t3 	ON t3.id = t2.empresaid 
					LEFT JOIN tbl_mantas 					t4 	ON t4.id = t0.elementoid 
					LEFT JOIN tbl_mantas__norma 			t5 	ON t5.id = t4.normaid 
					LEFT JOIN tbl_mantas__marcas 			t7 	ON t7.id = t4.marcaid 
					LEFT JOIN tbl_personas					t8	ON t8.id = t4.responsableid 

					LEFT JOIN tbl_mantas__largos 			t6 	ON t6.id = t4.largoid 
					LEFT JOIN tbl_mantas__anchos 			t9 	ON t9.id = t4.anchoid  
					LEFT JOIN tbl_mantas__separaciones		t10 ON t10.id = t4.separacionid 
					LEFT JOIN tbl_mantas__formas			t11 ON t11.id = t4.formaid 
					WHERE t0.codigo = '{codigoEnsayo}';
					"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function



		Public Function AprobarInforme(id As String, codigoSolicitud As String, funcionarioAprueba As String) As DataRow
			Dim sql As String = $"
				UPDATE 
					tbl_mantas__ensayosinformesv1 t0 
				SET  
					t0.informeAprobacion = 'APROBADO',
					t0.funcionarioAprueba = '{funcionarioAprueba}',
					t0.informeFechaExpedicion = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}'
				WHERE t0.id = '{id}';
				UPDATE 
					tbl_mantas__solicitudes t0 
				SET  
					t0.estadoid = '2' 
				WHERE t0.codigo = '{codigoSolicitud}';
				"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function ObtenerInformeEntrega(codigoEnsayo As String) As DataRow
			Dim sql As String = $"
				/*Informe de ensayo V1*/
				SELECT 
					REPLACE( t0.codigo, 'DEG', 'EPR' ) 		as informeCodigo,
					NOW() 									as informeFechaExpedicion,
					t1.codigo 								as solicitudCodigo,
					'NO APROBADO'							as informeAprobacion,
					date_format(str_to_date(t1.ingreso,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 	as solicitudFechaIngreso,

					/*Elemento EPP*/
					t4.codigo 								as elementoCodigo,
					t5.clase 								as elementoClase,
					t6.name 								as elementoLongitud,
					t7.name 								as elementoMarca,
					t4.lote									as elementoLote,
					t9.name									as elementoTipo,
					/*Ensayo*/
					t0.codigo								as ensayoCodigo,
					date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 	as ensayoFecha,
					t0.Tm									as ensayoTm,
					t0.Tsd									as ensayoTsd,
					t0.Hm									as ensayoHm,
					t0.Hsd									as ensayoHsd,
					t0.tensionaplicada 						as ensayoTensionAplicada,
					t0.duracion								as ensayoDuracion,
					t0.corrientelimite						as ensayoCorrienteLimite,
					t0.na									as ensayoNodoA,
					t0.Isda									as ensayoIsda,
					t0.Ima									as ensayoIma,
					t0.Ra									as ensayoResultdoA,
					t0.Oa									as ensayoObservacionA,
					t0.nb									as ensayoNodoB,
					t0.Isdb									as ensayoIsdb,
					t0.Imb									as ensayoImb,
					t0.Rb									as ensayoResultdoB,
					t0.Ob									as ensayoObservacionB,
					t0.tensionlimite 						as ensayoTensionLimite,

					/*Personsa responsable*/
					t8.codigo								as responsableCodigo,
					CONCAT(t8.nombres, ' ', t8.apellidos) 	as responsableNombre,
					t8.nidentificacion						as responsableDocumento,
					t8.email								as responsableEmail,
					t8.telefono								as responsableTelefono,
					t8.celular								as responsableCelular,
					t8.cargo								as responsableCargo,
					/*Empresa*/
					t3.razonsocial							as empresaRazonSocial,
					t3.nit									as empresaNIT,
					t3.departamento							as empresaDepartamento,
					t3.direccion							as empresaDireccion,
					t3.empresa								as empresaNombre,
					t3.telefono								as empresaTelefono,
					t3.ciudad								as empresaCiudad,
					t3.pais									as empresaPais,

					/*Funcionarios*/
					CONCAT(t10.nombres, ' ', t10.apellidos)	as funcionarioRealiza,
					t10.codigo 								as funcionarioCodigo,
					NULL 									as funcionarioAprueba,
					/*Comentarios*/
					t0.comentario 							as comentarioGeneral,
					NULL									as comentarioAdicional,
					t1.comentario							as comentarioSolicitud 
				FROM 
					tbl_ensayos t0 
				INNER JOIN tbl_solicitudes 				t1 	ON t1.id	= t0.solicitudid 
				INNER JOIN tbl_personas 				t2 	ON t2.id	= t1.responsableid 
				INNER JOIN tbl_empresas 				t3 	ON t3.id	= t2.empresaid 
				INNER JOIN tbl_mantas 					t4 	ON t4.id	= t0.elementoid 
				INNER JOIN tbl_mantas__norma 			t5 	ON t5.id	= t4.normaid 
				INNER JOIN tbl_mantas__longitudes 		t6 	ON t6.id	= t4.longitudid 
				INNER JOIN tbl_mantas__marcas 			t7 	ON t7.id	= t4.marcaid 
				INNER JOIN tbl_personas					t8	ON t8.id	= t4.responsableid 
				INNER JOIN tbl_mantas__tipo				t9	ON t9.id	= t4.tipoid 
				INNER JOIN tbl_personas					t10	ON t10.id	= t1.funcionarioid 
				WHERE t0.codigo = '{codigoEnsayo}';
				"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function ObtenerInforme(codigoInforme As String) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 								as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')					as fupdated,
				t0.informeCodigo 					as informeCodigo,
				date_format(str_to_date(t0.informeFechaExpedicion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')		as informeFechaExpedicion,
				t0.solicitudCodigo 					as solicitudCodigo,
				t0.informeAprobacion 				as informeAprobacion,
				date_format(str_to_date(t0.solicitudFechaIngreso,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')		as solicitudFechaIngreso,

				t0.elementoCodigo 					as elementoCodigo,
				t0.elementoClase 					as elementoClase,
				t0.elementoLargo					as elementoLargo,
				t0.elementoAncho 					as elementoAncho,
				t0.elementoSeparacion 				as elementoSeparacion,
				t0.elementoMarca 					as elementoMarca,
				t0.elementoLote 					as elementoLote,
				t0.ensayoCodigo 					as ensayoCodigo,
				date_format(str_to_date(t0.ensayoFecha,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 				as ensayoFecha,
				t0.ensayoTm 						as ensayoTm,
				t0.ensayoTsd						as ensayoTsd,
				t0.ensayoHm 						as ensayoHm,
				t0.ensayoHsd 						as ensayoHsd,
				t0.ensayoTensionAplicada 			as ensayoTensionAplicada,
				t0.ensayoDuracion 					as ensayoDuracion,
				t0.ensayoCorrienteLimite 			as ensayoCorrienteLimite,
				t0.ensayoNodoA 						as ensayoNodoA,
				t0.ensayoIsda						as ensayoIsda,
				t0.ensayoIma 						as ensayoIma,
				t0.ensayoResultdoA 					as ensayoResultdoA,
				t0.ensayoObservacionA 				as ensayoObservacionA,
				t0.ensayoNodoB 						as ensayoNodoB,
				t0.ensayoIsdb						as ensayoIsdb,
				t0.ensayoImb 						as ensayoImb,
				t0.ensayoResultdoB 					as ensayoResultdoB,
				t0.ensayoObservacionB 				as ensayoObservacionB,
				t0.ensayoTensionLimite 				as ensayoTensionLimite,
				t0.responsableCodigo 				as responsableCodigo,
				t0.responsableNombre 				as responsableNombre,
				t0.responsableDocumento 			as responsableDocumento,
				t0.responsableEmail 				as responsableEmail,
				t0.responsableTelefono 				as responsableTelefono,
				t0.responsableCelular 				as responsableCelular,
				t0.empresaRazonSocial 				as empresaRazonSocial,
				t0.empresaNIT 						as empresaNIT,
				t0.empresaDepartamento 				as empresaDepartamento,
				t0.empresaDireccion 				as empresaDireccion,
				t0.empresaNombre 					as empresaNombre,
				t0.empresaTelefono 					as empresaTelefono,
				t0.empresaCiudad 					as empresaCiudad,
				t0.empresaPais 						as empresaPais,
				t0.funcionarioRealiza 				as funcionarioRealiza,
				t0.funcionarioAprueba 				as funcionarioAprueba,
				t0.ensayoObservacionA				as comentarioNodoA,
				t0.ensayoObservacionB				as comentarioNodoB,
				t0.comentarioGeneral 				as comentarioGeneral,
				t0.comentarioAdicional 				as comentarioAdicional,
				t0.comentarioSolicitud 				as comentarioSolicitud,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')					as fcreated
			FROM
				tbl_mantas__ensayosinformesv1 t0
			WHERE t0.ensayoCodigo = '{codigoInforme}' ORDER BY fcreated"


			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return If(table.Rows.Count > 0, table.Rows(0), Nothing)

			'table = table.FilterByAny(codigoInforme.Replace("DEG", "EPR"))
			'Return If(table.Rows.Count > 0, table.Rows(0), Nothing)
		End Function

	End Class


End Namespace
