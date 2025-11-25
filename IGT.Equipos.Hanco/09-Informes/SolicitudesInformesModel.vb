Imports System.IO
Imports IGT.Equipos.Core


Namespace EPP.Guantes

	Public Class SolicitudesInformesModel
		Inherits Model


		Public solicitudCodigo As String
		Public solicitudFechaCreacion As String
		Public solicitudEstado As String
		Public empresaPersonaCodigo As String
		Public empresaNIT As String
		Public empresaRazonSocial As String
		Public empresaDireccion As String
		Public empresaNombre As String
		Public empresaCiudad As String
		Public empresaDepartamento As String
		Public empresaPais As String
		Public responsableCodigo As String
		Public responsableDocumento As String
		Public responsableNombre As String
		Public responsableCargo As String
		Public responsableTelefono As String
		Public responsableCelular As String
		Public responsableEmpresaCodigo As String
		Public responsableEmail As String
		Public entregaCodigo As String
		Public entregaDocumento As String
		Public entregaNombre As String
		Public entregaCargo As String
		Public entregaTelefono As String
		Public entregaCelular As String
		Public entregaEmpresaCodigo As String
		Public entregaEmail As String
		Public elementoTipo As String
		Public elementoCodigo As String
		Public elementoClase As String
		Public elementoTipoEPP As String
		Public elementoMarca As String
		Public elementoLongitud As String
		Public elementoEstado As String
		Public laboratorioFuncionarioNombre As String
		Public solicitudObservaciones As String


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
			cols.Add({"FECHA ACTUALIZACIÓN", 120, True})
			cols.Add({"SOLICITUD CÓDIGO", 120, True})
			cols.Add({"SOLICITUD FECHA CREACIÓN", 120, True})
			cols.Add({"SOLICITUD ESTADO", 120, True})
			cols.Add({"CÓDIGO EMPRESA", 120, True})
			cols.Add({"EMPRESA NIT", 120, True})
			cols.Add({"EMPRESA RAZÓN SOCIAL", 120, True})
			cols.Add({"EMPRESA DIRECCIÓN", 120, True})
			cols.Add({"EMPRESA NOMBRE", 120, True})
			cols.Add({"EMPRESA CIUDAD", 120, True})
			cols.Add({"EMPRESA DEPARTAMENTO", 120, True})
			cols.Add({"EMPRESA PAÍS", 120, True})
			cols.Add({"RESPONSABLE CÓDIGO", 120, True})
			cols.Add({"RESPONSABLE DOCUMENTO", 120, True})
			cols.Add({"RESPONSABLE NOMBRE", 120, True})
			cols.Add({"RESPONSABLE CARGO", 120, True})
			cols.Add({"RESPONSABLE TELÉFONO", 120, True})
			cols.Add({"RESPONSABLE CELULAR", 120, True})
			cols.Add({"CÓDIGO DE EMPRESA DEL RESPONSABLE", 120, True})
			cols.Add({"RESPONSABLE EMAIL", 120, True})
			cols.Add({"CÓDIGO DE QUIEN ENTREGA", 120, True})
			cols.Add({"DOCUMENTO DE QUIEN ENTREGA", 120, True})
			cols.Add({"NOMBRE DE QUIEN ENTREGA", 120, True})
			cols.Add({"CARGO DE QUIEN ENTREGA", 120, True})
			cols.Add({"TELÉFONO DE QUIEN ENTREGA", 120, True})
			cols.Add({"CELULAR DE QUIEN ENTREGA", 120, True})
			cols.Add({"CÓDIGO DE EMPRESA DE QUIEN ENTREGA", 120, True})
			cols.Add({"EMAIL DE QUIEN ENTREGA", 120, True})
			cols.Add({"TIPO DE ELEMENTO", 120, True})
			cols.Add({"CÓDIGO DEL ELEMENTO", 120, True})
			cols.Add({"CLASE DEL ELEMENTO", 120, True})
			cols.Add({"TIPO ELEMENTO EPP", 120, True})
			cols.Add({"MARCA DEL ELEMENTO", 120, True})
			cols.Add({"LONGITUD DEL ELEMENTO ESTADO", 120, True})
			cols.Add({"ESTADO DEL ELEMENTO", 120, True})
			cols.Add({"NOMBRE DEL FUNCIONARIO DEL LABORATORIO", 120, True})
			cols.Add({"OBSERVACIONES DE SOLICITUD", 280, True})
			cols.Add({"FECHA DE CREACIÓN", 120, True})
		End Sub


		Public Shared Sub Reset()
		End Sub


		Public Shared Function Descripcion() As String
			Return Nothing
		End Function


		Public Function CreateAsync() As Boolean
			Dim model = Me

			Dim fields = New List(Of String)
			fields.Add("solicitudCodigo")
			fields.Add("solicitudFechaCreacion")
			fields.Add("solicitudEstado")
			fields.Add("empresaPersonaCodigo")
			fields.Add("empresaNIT")
			fields.Add("empresaRazonSocial")
			fields.Add("empresaDireccion")
			fields.Add("empresaNombre")
			fields.Add("empresaCiudad")
			fields.Add("empresaDepartamento")
			fields.Add("empresaPais")
			fields.Add("responsableCodigo")
			fields.Add("responsableDocumento")
			fields.Add("responsableNombre")
			fields.Add("responsableCargo")
			fields.Add("responsableTelefono")
			fields.Add("responsableCelular")
			fields.Add("responsableEmpresaCodigo")
			fields.Add("responsableEmail")
			fields.Add("entregaCodigo")
			fields.Add("entregaDocumento")
			fields.Add("entregaNombre")
			fields.Add("entregaCargo")
			fields.Add("entregaTelefono")
			fields.Add("entregaCelular")
			fields.Add("entregaEmpresaCodigo")
			fields.Add("entregaEmail")
			fields.Add("elementoTipo")
			fields.Add("elementoCodigo")
			fields.Add("elementoClase")
			fields.Add("elementoTipoEPP")
			fields.Add("elementoMarca")
			fields.Add("elementoLongitud")
			fields.Add("elementoEstado")
			fields.Add("laboratorioFuncionarioNombre")
			fields.Add("solicitudObservaciones")

			Dim values = New List(Of String)
			values.Add(model.solicitudCodigo)
			values.Add(model.solicitudFechaCreacion)
			values.Add(model.solicitudEstado)
			values.Add(model.empresaPersonaCodigo)
			values.Add(model.empresaNIT)
			values.Add(model.empresaRazonSocial)
			values.Add(model.empresaDireccion)
			values.Add(model.empresaNombre)
			values.Add(model.empresaCiudad)
			values.Add(model.empresaDepartamento)
			values.Add(model.empresaPais)
			values.Add(model.responsableCodigo)
			values.Add(model.responsableDocumento)
			values.Add(model.responsableNombre)
			values.Add(model.responsableCargo)
			values.Add(model.responsableTelefono)
			values.Add(model.responsableCelular)
			values.Add(model.responsableEmpresaCodigo)
			values.Add(model.responsableEmail)
			values.Add(model.entregaCodigo)
			values.Add(model.entregaDocumento)
			values.Add(model.entregaNombre)
			values.Add(model.entregaCargo)
			values.Add(model.entregaTelefono)
			values.Add(model.entregaCelular)
			values.Add(model.entregaEmpresaCodigo)
			values.Add(model.entregaEmail)
			values.Add(model.elementoTipo)
			values.Add(model.elementoCodigo)
			values.Add(model.elementoClase)
			values.Add(model.elementoTipoEPP)
			values.Add(model.elementoMarca)
			values.Add(model.elementoLongitud)
			values.Add(model.elementoEstado)
			values.Add(model.laboratorioFuncionarioNombre)
			values.Add(model.solicitudObservaciones)

			Dim db As IDatabase = New DatabaseMySQL
			Return db.Insert("tbl_solicitudes__informes_v1", fields, values).Get()
		End Function


		Public Function ReadAsync() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.solicitudCodigo 		as solicitudCodigo,
				date_format(str_to_date(t0.solicitudFechaCreacion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as solicitudFechaCreacion,
				t0.solicitudEstado 		as solicitudEstado,
				t0.empresaPersonaCodigo 		as empresaPersonaCodigo,
				t0.empresaNIT 		as empresaNIT,
				t0.empresaRazonSocial 		as empresaRazonSocial,
				t0.empresaDireccion 		as empresaDireccion,
				t0.empresaNombre 		as empresaNombre,
				t0.empresaCiudad 		as empresaCiudad,
				t0.empresaDepartamento 		as empresaDepartamento,
				t0.empresaPais 		as empresaPais,
				t0.responsableCodigo 		as responsableCodigo,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableNombre 		as responsableNombre,
				t0.responsableCargo 		as responsableCargo,
				t0.responsableTelefono 		as responsableTelefono,
				t0.responsableCelular 		as responsableCelular,
				t0.responsableEmpresaCodigo 		as responsableEmpresaCodigo,
				t0.responsableEmail 		as responsableEmail,
				t0.entregaCodigo 		as entregaCodigo,
				t0.entregaDocumento 		as entregaDocumento,
				t0.entregaNombre 		as entregaNombre,
				t0.entregaCargo 		as entregaCargo,
				t0.entregaTelefono 		as entregaTelefono,
				t0.entregaCelular 		as entregaCelular,
				t0.entregaEmpresaCodigo 		as entregaEmpresaCodigo,
				t0.entregaEmail 		as entregaEmail,
				t0.elementoTipo 		as elementoTipo,
				t0.elementoCodigo 		as elementoCodigo,
				t0.elementoClase 		as elementoClase,
				t0.elementoTipoEPP 		as elementoTipoEPP,
				t0.elementoMarca 		as elementoMarca,
				t0.elementoLongitud 		as elementoLongitud,
				t0.elementoEstado 		as elementoEstado,
				t0.laboratorioFuncionarioNombre 		as laboratorioFuncionarioNombre,
				t0.solicitudObservaciones 		as solicitudObservaciones,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_solicitudes__informes_v1 t0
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
				t0.solicitudCodigo 		as solicitudCodigo,
				date_format(str_to_date(t0.solicitudFechaCreacion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as solicitudFechaCreacion,
				t0.solicitudEstado 		as solicitudEstado,
				t0.empresaPersonaCodigo 		as empresaPersonaCodigo,
				t0.empresaNIT 		as empresaNIT,
				t0.empresaRazonSocial 		as empresaRazonSocial,
				t0.empresaDireccion 		as empresaDireccion,
				t0.empresaNombre 		as empresaNombre,
				t0.empresaCiudad 		as empresaCiudad,
				t0.empresaDepartamento 		as empresaDepartamento,
				t0.empresaPais 		as empresaPais,
				t0.responsableCodigo 		as responsableCodigo,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableNombre 		as responsableNombre,
				t0.responsableCargo 		as responsableCargo,
				t0.responsableTelefono 		as responsableTelefono,
				t0.responsableCelular 		as responsableCelular,
				t0.responsableEmpresaCodigo 		as responsableEmpresaCodigo,
				t0.responsableEmail 		as responsableEmail,
				t0.entregaCodigo 		as entregaCodigo,
				t0.entregaDocumento 		as entregaDocumento,
				t0.entregaNombre 		as entregaNombre,
				t0.entregaCargo 		as entregaCargo,
				t0.entregaTelefono 		as entregaTelefono,
				t0.entregaCelular 		as entregaCelular,
				t0.entregaEmpresaCodigo 		as entregaEmpresaCodigo,
				t0.entregaEmail 		as entregaEmail,
				t0.elementoTipo 		as elementoTipo,
				t0.elementoCodigo 		as elementoCodigo,
				t0.elementoClase 		as elementoClase,
				t0.elementoTipoEPP 		as elementoTipoEPP,
				t0.elementoMarca 		as elementoMarca,
				t0.elementoLongitud 		as elementoLongitud,
				t0.elementoEstado 		as elementoEstado,
				t0.laboratorioFuncionarioNombre 		as laboratorioFuncionarioNombre,
				t0.solicitudObservaciones 		as solicitudObservaciones,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_solicitudes__informes_v1 t0
			WHERE t0.id = {id}"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function GetByField(field As String, value As String) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 							as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')				as fupdated,
				t0.solicitudCodigo 				as solicitudCodigo,
				date_format(str_to_date(t0.solicitudFechaCreacion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as solicitudFechaCreacion,
				t0.solicitudEstado 				as solicitudEstado,
				t0.empresaPersonaCodigo 		as empresaPersonaCodigo,
				t0.empresaNIT 					as empresaNIT,
				t0.empresaRazonSocial 			as empresaRazonSocial,
				t0.empresaDireccion 			as empresaDireccion,
				t0.empresaNombre 				as empresaNombre,
				t0.empresaCiudad 				as empresaCiudad,
				t0.empresaDepartamento 			as empresaDepartamento,
				t0.empresaPais 					as empresaPais,
				t0.responsableCodigo 			as responsableCodigo,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableNombre 			as responsableNombre,
				t0.responsableCargo 			as responsableCargo,
				t0.responsableTelefono 			as responsableTelefono,
				t0.responsableCelular 			as responsableCelular,
				t0.responsableEmpresaCodigo		as responsableEmpresaCodigo,
				t0.responsableEmail 			as responsableEmail,
				t0.entregaCodigo 				as entregaCodigo,
				t0.entregaDocumento 			as entregaDocumento,
				t0.entregaNombre 				as entregaNombre,
				t0.entregaCargo 				as entregaCargo,
				t0.entregaTelefono 				as entregaTelefono,
				t0.entregaCelular 				as entregaCelular,
				t0.entregaEmpresaCodigo 		as entregaEmpresaCodigo,
				t0.entregaEmail 				as entregaEmail,
				t0.elementoTipo 				as elementoTipo,
				t0.elementoCodigo 				as elementoCodigo,
				t0.elementoClase 				as elementoClase,
				t0.elementoTipoEPP 				as elementoTipoEPP,
				t0.elementoMarca 				as elementoMarca,
				t0.elementoLongitud 			as elementoLongitud,
				t0.elementoEstado 				as elementoEstado,
				t0.laboratorioFuncionarioNombre as laboratorioFuncionarioNombre,
				t0.solicitudObservaciones 		as solicitudObservaciones,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')				as fcreated
			FROM
				tbl_solicitudes__informes_v1 t0
			WHERE t0.{field} = '{value}'"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function EnsayosGuantesPendientes() As Integer
			Dim sql = $"
		SELECT 
			COUNT(*) as guantesPendientes 
		FROM 
			tbl_ensayos t0 
		LEFT JOIN tbl_guantes t1 ON t1.id = t0.elementoid 
		WHERE t0.estadoid = 1 AND t1.tipoid = 1;
		"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("guantesPendientes"))
		End Function


		Public Function EnsayosMangasPendientes() As Integer
			Dim sql = $"
		SELECT 
			COUNT(*) as mangasPendientes 
		FROM 
			tbl_ensayos t0 
		LEFT JOIN tbl_guantes t1 ON t1.id = t0.elementoid 
		WHERE t0.estadoid = 1 AND t1.tipoid = 2;
		"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("mangasPendientes"))
		End Function


		Public Function ObtenerDatosParaGenerar(funcionarioId As String) As DataTable
			Dim sql As String = $"SELECT 
	        ts.codigo								as empresaPersonaCodigo,
            ts.nit									as empresaNIT,
            ts.razonsocial							as empresaRazonSocial,
            ts.direccion							as empresaDireccion,
            ts.empresa								as empresaNombre,
            ts.ciudad								as empresaCiudad,
            ts.departamento							as empresaDepartamento,
            ts.pais									as empresaPais,
    
	        tr.codigo								as responsableCodigo,
            tr.nidentificacion						as responsableDocumento,
	        CONCAT(tr.nombres, ' ', tr.apellidos)	as responsableNombre,
            tr.cargo								as responsableCargo,
            tr.telefono								as responsableTelefono,
            tr.celular								as responsableCelular,
            tr.empresaid							as responsableEmpresaCodigo,
            tr.email								as responsableEmail,
    
	        ten.codigo								as entregaCodigo,
            ten.nidentificacion						as entregaDocumento,
	        CONCAT(ten.nombres, ' ', ten.apellidos)	as entregaNombre,
            ten.cargo								as entregaCargo,
            ten.telefono							as entregaTelefono,
            ten.celular								as entregaCelular,
            ten.empresaid							as entregaEmpresaCodigo,
            ten.email								as entregaEmail,
    
            ty.name									as elementoTipo,
            te.codigo 								as elementoCodigo,
            tn.clase 								as elementoClase,
            te.tipoSerial							as elementoTipoEPP,
            tm.name 								as elementoMarca,
            tl.name 								as elementoLongitud,
            tee.name 								as elementoEstado,
    
            CONCAT(tf.nombres, ' ', tf.apellidos)	as laboratorioFuncionarioNombre 
        FROM 
	        tbl_guantes te 
        LEFT JOIN tbl_personas					tr		ON tr.id		= te.responsableid  
        LEFT JOIN tbl_personas					ten		ON ten.id		= '{Me.entregaCodigo}' 
        LEFT JOIN tbl_guantes__tipo 			ty		ON ty.id		= te.tipoid 
        LEFT JOIN tbl_guantes__norma 			tn		ON tn.id		= te.normaid 
        LEFT JOIN tbl_guantes__marcas 		tm		ON tm.id		= te.marcaid  
        LEFT JOIN tbl_guantes__longitudes 	tl		ON tl.id		= te.longitudid 
        LEFT JOIN tbl_empresas					ts		ON ts.id		= tr.empresaid 
        LEFT JOIN tbl_personas					tf		ON tf.id		= '{funcionarioId}' 
        LEFT JOIN tbl_guantes__estados 		tee     ON tee.id		= '{Me.elementoEstado}' 
        WHERE te.codigo = '{Me.elementoCodigo}' AND te.active = 1 LIMIT 1;
        "
			Dim db As IDatabase = New DatabaseMySQL
			Dim table = db.Get(sql)
			Return db.Data()
		End Function


	End Class

End Namespace



Namespace EPP.Mantas

	Public Class SolicitudesInformesModel
		Inherits Model


		Public solicitudCodigo As String
		Public solicitudFechaCreacion As String
		Public solicitudEstado As String
		Public empresaPersonaCodigo As String
		Public empresaNIT As String
		Public empresaRazonSocial As String
		Public empresaDireccion As String
		Public empresaNombre As String
		Public empresaCiudad As String
		Public empresaDepartamento As String
		Public empresaPais As String
		Public responsableCodigo As String
		Public responsableDocumento As String
		Public responsableNombre As String
		Public responsableCargo As String
		Public responsableTelefono As String
		Public responsableCelular As String
		Public responsableEmpresaCodigo As String
		Public responsableEmail As String
		Public entregaCodigo As String
		Public entregaDocumento As String
		Public entregaNombre As String
		Public entregaCargo As String
		Public entregaTelefono As String
		Public entregaCelular As String
		Public entregaEmpresaCodigo As String
		Public entregaEmail As String
		Public elementoTipo As String
		Public elementoCodigo As String
		Public elementoClase As String
		Public elementoTipoEPP As String
		Public elementoMarca As String
		Public elementoLargo As String
		Public elementoAncho As String
		Public elementoSeparacion As String

		Public elementoForma As String
		Public elementoEspesor As String
		Public elementoEstilo As String
		Public elementoElongacion As String
		Public elementoCalibre As String

		Public elementoEstado As String
		Public laboratorioFuncionarioNombre As String
		Public solicitudObservaciones As String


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
			cols.Add({"FECHA ACTUALIZACIÓN", 120, True})
			cols.Add({"SOLICITUD CÓDIGO", 120, True})
			cols.Add({"SOLICITUD FECHA CREACIÓN", 120, True})
			cols.Add({"SOLICITUD ESTADO", 120, True})
			cols.Add({"CÓDIGO EMPRESA", 120, True})
			cols.Add({"EMPRESA NIT", 120, True})
			cols.Add({"EMPRESA RAZÓN SOCIAL", 120, True})
			cols.Add({"EMPRESA DIRECCIÓN", 120, True})
			cols.Add({"EMPRESA NOMBRE", 120, True})
			cols.Add({"EMPRESA CIUDAD", 120, True})
			cols.Add({"EMPRESA DEPARTAMENTO", 120, True})
			cols.Add({"EMPRESA PAÍS", 120, True})
			cols.Add({"RESPONSABLE CÓDIGO", 120, True})
			cols.Add({"RESPONSABLE DOCUMENTO", 120, True})
			cols.Add({"RESPONSABLE NOMBRE", 120, True})
			cols.Add({"RESPONSABLE CARGO", 120, True})
			cols.Add({"RESPONSABLE TELÉFONO", 120, True})
			cols.Add({"RESPONSABLE CELULAR", 120, True})
			cols.Add({"CÓDIGO DE EMPRESA DEL RESPONSABLE", 120, True})
			cols.Add({"RESPONSABLE EMAIL", 120, True})
			cols.Add({"CÓDIGO DE QUIEN ENTREGA", 120, True})
			cols.Add({"DOCUMENTO DE QUIEN ENTREGA", 120, True})
			cols.Add({"NOMBRE DE QUIEN ENTREGA", 120, True})
			cols.Add({"CARGO DE QUIEN ENTREGA", 120, True})
			cols.Add({"TELÉFONO DE QUIEN ENTREGA", 120, True})
			cols.Add({"CELULAR DE QUIEN ENTREGA", 120, True})
			cols.Add({"CÓDIGO DE EMPRESA DE QUIEN ENTREGA", 120, True})
			cols.Add({"EMAIL DE QUIEN ENTREGA", 120, True})
			cols.Add({"TIPO DE ELEMENTO", 120, True})
			cols.Add({"CÓDIGO DEL ELEMENTO", 120, True})
			cols.Add({"CLASE DEL ELEMENTO", 120, True})
			cols.Add({"TIPO ELEMENTO EPP", 120, True})

			cols.Add({"MARCA DEL ELEMENTO", 120, True})
			cols.Add({"LARGO DEL ELEMENTO", 120, True})
			cols.Add({"ANCHO DEL ELEMENTO", 120, True})
			cols.Add({"SEPARACION DEL ELEMENTO", 120, True})

			cols.Add({"FORMA DEL ELEMENTO", 120, True})
			cols.Add({"ESPESOR DEL ELEMENTO", 80, True})
			cols.Add({"ESTILO DEL ELEMENTO", 80, True})
			cols.Add({"ELONGACIÓN DEL ELEMENTO", 80, True})
			cols.Add({"CALIBRE DEL ELEMENTO", 80, True})

			cols.Add({"ESTADO DEL ELEMENTO", 120, True})
			cols.Add({"NOMBRE DEL FUNCIONARIO DEL LABORATORIO", 120, True})
			cols.Add({"OBSERVACIONES DE SOLICITUD", 280, True})
			cols.Add({"FECHA DE CREACIÓN", 120, True})
		End Sub


		Public Shared Sub Reset()
		End Sub


		Public Shared Function Descripcion() As String
			Return Nothing
		End Function


		Public Function CreateAsync() As Boolean
			Dim model = Me

			Dim fields = New List(Of String)
			fields.Add("solicitudCodigo")
			fields.Add("solicitudFechaCreacion")
			fields.Add("solicitudEstado")
			fields.Add("empresaPersonaCodigo")
			fields.Add("empresaNIT")
			fields.Add("empresaRazonSocial")
			fields.Add("empresaDireccion")
			fields.Add("empresaNombre")
			fields.Add("empresaCiudad")
			fields.Add("empresaDepartamento")
			fields.Add("empresaPais")
			fields.Add("responsableCodigo")
			fields.Add("responsableDocumento")
			fields.Add("responsableNombre")
			fields.Add("responsableCargo")
			fields.Add("responsableTelefono")
			fields.Add("responsableCelular")
			fields.Add("responsableEmpresaCodigo")
			fields.Add("responsableEmail")
			fields.Add("entregaCodigo")
			fields.Add("entregaDocumento")
			fields.Add("entregaNombre")
			fields.Add("entregaCargo")
			fields.Add("entregaTelefono")
			fields.Add("entregaCelular")
			fields.Add("entregaEmpresaCodigo")
			fields.Add("entregaEmail")
			fields.Add("elementoTipo")
			fields.Add("elementoCodigo")
			fields.Add("elementoClase")
			fields.Add("elementoTipoEPP")
			fields.Add("elementoMarca")
			fields.Add("elementoLargo")
			fields.Add("elementoAncho")
			fields.Add("elementoSeparacion")
			fields.Add("elementoForma")
			fields.Add("elementoEspesor")
			fields.Add("elementoEstilo")
			fields.Add("elementoElongacion")
			fields.Add("elementoCalibre")

			fields.Add("elementoEstado")
			fields.Add("laboratorioFuncionarioNombre")
			fields.Add("solicitudObservaciones")

			Dim values = New List(Of String)
			values.Add(model.solicitudCodigo)
			values.Add(model.solicitudFechaCreacion)
			values.Add(model.solicitudEstado)
			values.Add(model.empresaPersonaCodigo)
			values.Add(model.empresaNIT)
			values.Add(model.empresaRazonSocial)
			values.Add(model.empresaDireccion)
			values.Add(model.empresaNombre)
			values.Add(model.empresaCiudad)
			values.Add(model.empresaDepartamento)
			values.Add(model.empresaPais)
			values.Add(model.responsableCodigo)
			values.Add(model.responsableDocumento)
			values.Add(model.responsableNombre)
			values.Add(model.responsableCargo)
			values.Add(model.responsableTelefono)
			values.Add(model.responsableCelular)
			values.Add(model.responsableEmpresaCodigo)
			values.Add(model.responsableEmail)
			values.Add(model.entregaCodigo)
			values.Add(model.entregaDocumento)
			values.Add(model.entregaNombre)
			values.Add(model.entregaCargo)
			values.Add(model.entregaTelefono)
			values.Add(model.entregaCelular)
			values.Add(model.entregaEmpresaCodigo)
			values.Add(model.entregaEmail)
			values.Add(model.elementoTipo)
			values.Add(model.elementoCodigo)
			values.Add(model.elementoClase)
			values.Add(model.elementoTipoEPP)
			values.Add(model.elementoMarca)
			values.Add(model.elementoLargo)
			values.Add(model.elementoAncho)
			values.Add(model.elementoSeparacion)
			values.Add(model.elementoForma)
			values.Add(model.elementoEspesor)
			values.Add(model.elementoEstilo)
			values.Add(model.elementoElongacion)
			values.Add(model.elementoCalibre)
			values.Add(model.elementoEstado)
			values.Add(model.laboratorioFuncionarioNombre)
			values.Add(model.solicitudObservaciones)


			Dim db As IDatabase = New DatabaseMySQL
			Dim resp = db.Insert("tbl_mantas__solicitudesinformesv1", fields, values).Get()
			'File.WriteAllText("tbl_mantas__solicitudesinformesv1.txt", db.GetSql())
			Return resp
		End Function


		Public Function ReadAsync() As DataTable
			Dim sql As String = $"
			Select Case
                t0.id 							as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.solicitudCodigo 				as solicitudCodigo,
				date_format(str_to_date(t0.solicitudFechaCreacion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as solicitudFechaCreacion,
				t0.solicitudEstado 				as solicitudEstado,
				t0.empresaPersonaCodigo 		as empresaPersonaCodigo,
				t0.empresaNIT 					as empresaNIT,
				t0.empresaRazonSocial 			as empresaRazonSocial,
				t0.empresaDireccion 			as empresaDireccion,
				t0.empresaNombre 				as empresaNombre,
				t0.empresaCiudad 				as empresaCiudad,
				t0.empresaDepartamento 			as empresaDepartamento,
				t0.empresaPais 					as empresaPais,
				t0.responsableCodigo 			as responsableCodigo,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableNombre 			as responsableNombre,
				t0.responsableCargo 			as responsableCargo,
				t0.responsableTelefono 			as responsableTelefono,
				t0.responsableCelular 			as responsableCelular,
				t0.responsableEmpresaCodigo 	as responsableEmpresaCodigo,
				t0.responsableEmail 			as responsableEmail,
				t0.entregaCodigo 				as entregaCodigo,
				t0.entregaDocumento 			as entregaDocumento,
				t0.entregaNombre 				as entregaNombre,
				t0.entregaCargo 				as entregaCargo,
				t0.entregaTelefono 				as entregaTelefono,
				t0.entregaCelular 				as entregaCelular,
				t0.entregaEmpresaCodigo 		as entregaEmpresaCodigo,
				t0.entregaEmail 				as entregaEmail,
				t0.elementoTipo 				as elementoTipo,
				t0.elementoCodigo 				as elementoCodigo,
				t0.elementoClase 				as elementoClase,
				t0.elementoTipoEPP 				as elementoTipoEPP,
				t0.elementoMarca 				as elementoMarca,
				t0.elementoLargo 				as elementoLargo,
				t0.elementoAncho 				as elementoAncho,
				t0.elementoSeparacion			as elementoSeparacion,
				t0.elementoForma				as elementoForma,

				t0.elementoForma				as elementoForma,
				t0.elementoEspesor				as elementoEspesor,
				t0.elementoEstilo				as elementoEstilo,
				t0.elementoElongacion			as elementoElongacion,
				t0.elementoCalibre				as elementoCalibre,

				t0.elementoEstado 				as elementoEstado,
				t0.laboratorioFuncionarioNombre	as laboratorioFuncionarioNombre,
				t0.solicitudObservaciones 		as solicitudObservaciones,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__solicitudesinformesv1 t0
			WHERE t0.id > 0 ORDER BY t0.id"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return rows
		End Function


		Public Function GetByField(field As String, value As String) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 							as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')				as fupdated,
				t0.solicitudCodigo 				as solicitudCodigo,
				date_format(str_to_date(t0.solicitudFechaCreacion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as solicitudFechaCreacion,
				t0.solicitudEstado 				as solicitudEstado,
				t0.empresaPersonaCodigo 		as empresaPersonaCodigo,
				t0.empresaNIT 					as empresaNIT,
				t0.empresaRazonSocial 			as empresaRazonSocial,
				t0.empresaDireccion 			as empresaDireccion,
				t0.empresaNombre 				as empresaNombre,
				t0.empresaCiudad 				as empresaCiudad,
				t0.empresaDepartamento 			as empresaDepartamento,
				t0.empresaPais 					as empresaPais,
				t0.responsableCodigo 			as responsableCodigo,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableNombre 			as responsableNombre,
				t0.responsableCargo 			as responsableCargo,
				t0.responsableTelefono 			as responsableTelefono,
				t0.responsableCelular 			as responsableCelular,
				t0.responsableEmpresaCodigo		as responsableEmpresaCodigo,
				t0.responsableEmail 			as responsableEmail,
				t0.entregaCodigo 				as entregaCodigo,
				t0.entregaDocumento 			as entregaDocumento,
				t0.entregaNombre 				as entregaNombre,
				t0.entregaCargo 				as entregaCargo,
				t0.entregaTelefono 				as entregaTelefono,
				t0.entregaCelular 				as entregaCelular,
				t0.entregaEmpresaCodigo 		as entregaEmpresaCodigo,
				t0.entregaEmail 				as entregaEmail,
				t0.elementoTipo 				as elementoTipo,
				t0.elementoCodigo 				as elementoCodigo,
				t0.elementoClase 				as elementoClase,
				t0.elementoTipoEPP 				as elementoTipoEPP,
				t0.elementoMarca 				as elementoMarca,
				t0.elementoAncho 				as elementoAncho,
				t0.elementoLargo 				as elementoLargo,
				t0.elementoAncho 				as elementoAncho,
				t0.elementoSeparacion			as elementoSeparacion,

				t0.elementoForma				as elementoForma,
				t0.elementoEspesor				as elementoEspesor,
				t0.elementoEstilo				as elementoEstilo,
				t0.elementoElongacion			as elementoElongacion,
				t0.elementoCalibre				as elementoCalibre,

				t0.elementoEstado 				as elementoEstado,
				t0.laboratorioFuncionarioNombre as laboratorioFuncionarioNombre,
				t0.solicitudObservaciones 		as solicitudObservaciones,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')				as fcreated
			FROM
				tbl_mantas__solicitudesinformesv1 t0
			WHERE t0.{field} = '{value}'"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function EnsayosGuantesPendientes() As Integer
			Dim sql = $"
		SELECT 
			COUNT(*) as guantesPendientes 
		FROM 
			tbl_ensayos t0 
		LEFT JOIN tbl_mantas t1 ON t1.id = t0.elementoid 
		WHERE t0.estadoid = 1 AND t1.tipoid = 1;
		"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("guantesPendientes"))
		End Function


		Public Function EnsayosMangasPendientes() As Integer
			Dim sql = $"
			SELECT 
				COUNT(*) as mangasPendientes 
			FROM 
				tbl_mantas__ensayos t0 
			LEFT JOIN tbl_mantas t1 ON t1.id = t0.elementoid 
			WHERE t0.estadoid = 1 AND t1.tipoid = 2;
			"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("mangasPendientes"))
		End Function


		Public Function EnsayosBotasPendientes() As Integer
			Dim sql = $"
			SELECT 
				COUNT(*) as botasPendientes 
			FROM 
				tbl_botas__ensayos t0 
			LEFT JOIN tbl_botas t1 ON t1.id = t0.elementoid 
			WHERE t0.estadoid = 1 AND t1.tipoid = 2;
			"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("botasPendientes"))
		End Function


		Public Function EnsayosCobertoresPendientes() As Integer
			Dim sql = $"
			SELECT 
				COUNT(*) as cobertoresPendientes 
			FROM 
				tbl_cobertores__ensayos t0 
			LEFT JOIN tbl_cobertores t1 ON t1.id = t0.elementoid 
			WHERE t0.estadoid = 1 AND t1.tipoid = 2;
			"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("cobertoresPendientes"))
		End Function


		Public Function ObtenerDatosParaGenerar(funcionarioId As String) As DataTable
			Dim sql As String = $"SELECT 
	        ts.codigo								as empresaPersonaCodigo,
            ts.nit									as empresaNIT,
            ts.razonsocial							as empresaRazonSocial,
            ts.direccion							as empresaDireccion,
            ts.empresa								as empresaNombre,
            ts.ciudad								as empresaCiudad,
            ts.departamento							as empresaDepartamento,
            ts.pais									as empresaPais,
    
	        tr.codigo								as responsableCodigo,
            tr.nidentificacion						as responsableDocumento,
	        CONCAT(tr.nombres, ' ', tr.apellidos)	as responsableNombre,
            tr.cargo								as responsableCargo,
            tr.telefono								as responsableTelefono,
            tr.celular								as responsableCelular,
            tr.empresaid							as responsableEmpresaCodigo,
            tr.email								as responsableEmail,
    
	        ten.codigo								as entregaCodigo,
            ten.nidentificacion						as entregaDocumento,
	        CONCAT(ten.nombres, ' ', ten.apellidos)	as entregaNombre,
            ten.cargo								as entregaCargo,
            ten.telefono							as entregaTelefono,
            ten.celular								as entregaCelular,
            ten.empresaid							as entregaEmpresaCodigo,
            ten.email								as entregaEmail,
    
            ty.name									as elementoTipo,
            te.codigo 								as elementoCodigo,
            tn.clase 								as elementoClase,
            te.tipoSerial							as elementoTipoEPP,
			te.espesor								as elementoEspesor,
			te.estilo								as elementoEstilo,
			te.elongacion							as elementoElongacion,
			te.calibre								as elementoCalibre,
            tm.name 								as elementoMarca,
            tl.name 								as elementoLargo,
            ta.name 								as elementoAncho,
            tsep.name 								as elementoSeparacion,
			tform.name								as elementoForma,
            tee.name 								as elementoEstado,
    
            CONCAT(tf.nombres, ' ', tf.apellidos)	as laboratorioFuncionarioNombre 
        FROM 
	        tbl_mantas te 
        LEFT JOIN tbl_personas				tr		ON tr.id		= te.responsableid  
        LEFT JOIN tbl_personas				ten		ON ten.id		= '{Me.entregaCodigo}' 
        LEFT JOIN tbl_mantas__tipo 			ty		ON ty.id		= te.tipoid 
        LEFT JOIN tbl_mantas__norma 		tn		ON tn.id		= te.normaid 
        LEFT JOIN tbl_mantas__marcas 		tm		ON tm.id		= te.marcaid  
        LEFT JOIN tbl_mantas__largos 		tl		ON tl.id		= te.largoid 
        LEFT JOIN tbl_mantas__anchos 		ta		ON ta.id		= te.anchoid 
        LEFT JOIN tbl_mantas__separaciones	tsep	ON tsep.id		= te.separacionid 
		LEFT JOIN tbl_mantas__formas		tform	ON tform.id		= te.formaid 
        LEFT JOIN tbl_empresas				ts		ON ts.id		= tr.empresaid 
        LEFT JOIN tbl_personas				tf		ON tf.id		= '{funcionarioId}' 
        LEFT JOIN tbl_mantas__estados 		tee     ON tee.id		= '{Me.elementoEstado}' 
        WHERE te.codigo = '{Me.elementoCodigo}' AND te.active = 1 LIMIT 1;
        "
			'hfoIO.File.WriteAllText("ObtenerDatosParaGenerar.txt", sql)
			Dim db As IDatabase = New DatabaseMySQL
			Dim table = db.Get(sql)
			Return db.Data()
		End Function


	End Class


End Namespace



Namespace EPP.Cobertores

	Public Class SolicitudesInformesModel
		Inherits Model


		Public solicitudCodigo As String
		Public solicitudFechaCreacion As String
		Public solicitudEstado As String
		Public empresaPersonaCodigo As String
		Public empresaNIT As String
		Public empresaRazonSocial As String
		Public empresaDireccion As String
		Public empresaNombre As String
		Public empresaCiudad As String
		Public empresaDepartamento As String
		Public empresaPais As String
		Public responsableCodigo As String
		Public responsableDocumento As String
		Public responsableNombre As String
		Public responsableCargo As String
		Public responsableTelefono As String
		Public responsableCelular As String
		Public responsableEmpresaCodigo As String
		Public responsableEmail As String
		Public entregaCodigo As String
		Public entregaDocumento As String
		Public entregaNombre As String
		Public entregaCargo As String
		Public entregaTelefono As String
		Public entregaCelular As String
		Public entregaEmpresaCodigo As String
		Public entregaEmail As String
		Public elementoTipo As String
		Public elementoCodigo As String
		Public elementoClase As String
		Public elementoTipoEPP As String
		Public elementoMarca As String
		Public elementoDiametro As String
		Public elementoLongitud As String
		Public elementoPeso As String
		Public elementoEstado As String
		Public laboratorioFuncionarioNombre As String
		Public solicitudObservaciones As String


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
			cols.Add({"FECHA ACTUALIZACIÓN", 120, True})
			cols.Add({"SOLICITUD CÓDIGO", 120, True})
			cols.Add({"SOLICITUD FECHA CREACIÓN", 120, True})
			cols.Add({"SOLICITUD ESTADO", 120, True})
			cols.Add({"CÓDIGO EMPRESA", 120, True})
			cols.Add({"EMPRESA NIT", 120, True})
			cols.Add({"EMPRESA RAZÓN SOCIAL", 120, True})
			cols.Add({"EMPRESA DIRECCIÓN", 120, True})
			cols.Add({"EMPRESA NOMBRE", 120, True})
			cols.Add({"EMPRESA CIUDAD", 120, True})
			cols.Add({"EMPRESA DEPARTAMENTO", 120, True})
			cols.Add({"EMPRESA PAÍS", 120, True})
			cols.Add({"RESPONSABLE CÓDIGO", 120, True})
			cols.Add({"RESPONSABLE DOCUMENTO", 120, True})
			cols.Add({"RESPONSABLE NOMBRE", 120, True})
			cols.Add({"RESPONSABLE CARGO", 120, True})
			cols.Add({"RESPONSABLE TELÉFONO", 120, True})
			cols.Add({"RESPONSABLE CELULAR", 120, True})
			cols.Add({"CÓDIGO DE EMPRESA DEL RESPONSABLE", 120, True})
			cols.Add({"RESPONSABLE EMAIL", 120, True})
			cols.Add({"CÓDIGO DE QUIEN ENTREGA", 120, True})
			cols.Add({"DOCUMENTO DE QUIEN ENTREGA", 120, True})
			cols.Add({"NOMBRE DE QUIEN ENTREGA", 120, True})
			cols.Add({"CARGO DE QUIEN ENTREGA", 120, True})
			cols.Add({"TELÉFONO DE QUIEN ENTREGA", 120, True})
			cols.Add({"CELULAR DE QUIEN ENTREGA", 120, True})
			cols.Add({"CÓDIGO DE EMPRESA DE QUIEN ENTREGA", 120, True})
			cols.Add({"EMAIL DE QUIEN ENTREGA", 120, True})
			cols.Add({"TIPO DE ELEMENTO", 120, True})
			cols.Add({"CÓDIGO DEL ELEMENTO", 120, True})
			cols.Add({"CLASE DEL ELEMENTO", 120, True})
			cols.Add({"TIPO ELEMENTO EPP", 120, True})
			cols.Add({"MARCA DEL ELEMENTO", 120, True})
			cols.Add({"LARGO DEL ELEMENTO", 120, True})
			cols.Add({"ANCHO DEL ELEMENTO", 120, True})
			cols.Add({"SEPARACION DEL ELEMENTO", 120, True})
			cols.Add({"ESTADO DEL ELEMENTO", 120, True})
			cols.Add({"NOMBRE DEL FUNCIONARIO DEL LABORATORIO", 120, True})
			cols.Add({"OBSERVACIONES DE SOLICITUD", 280, True})
			cols.Add({"FECHA DE CREACIÓN", 120, True})
		End Sub


		Public Shared Sub Reset()
		End Sub


		Public Shared Function Descripcion() As String
			Return Nothing
		End Function


		Public Function CreateAsync() As Boolean
			Dim model = Me

			Dim fields = New List(Of String)
			fields.Add("solicitudCodigo")
			fields.Add("solicitudFechaCreacion")
			fields.Add("solicitudEstado")
			fields.Add("empresaPersonaCodigo")
			fields.Add("empresaNIT")
			fields.Add("empresaRazonSocial")
			fields.Add("empresaDireccion")
			fields.Add("empresaNombre")
			fields.Add("empresaCiudad")
			fields.Add("empresaDepartamento")
			fields.Add("empresaPais")
			fields.Add("responsableCodigo")
			fields.Add("responsableDocumento")
			fields.Add("responsableNombre")
			fields.Add("responsableCargo")
			fields.Add("responsableTelefono")
			fields.Add("responsableCelular")
			fields.Add("responsableEmpresaCodigo")
			fields.Add("responsableEmail")
			fields.Add("entregaCodigo")
			fields.Add("entregaDocumento")
			fields.Add("entregaNombre")
			fields.Add("entregaCargo")
			fields.Add("entregaTelefono")
			fields.Add("entregaCelular")
			fields.Add("entregaEmpresaCodigo")
			fields.Add("entregaEmail")
			fields.Add("elementoTipo")
			fields.Add("elementoCodigo")
			fields.Add("elementoClase")
			fields.Add("elementoTipoEPP")
			fields.Add("elementoMarca")
			fields.Add("elementoDiametro")
			fields.Add("elementoLongitud")
			fields.Add("elementoPeso")
			fields.Add("elementoEstado")
			fields.Add("laboratorioFuncionarioNombre")
			fields.Add("solicitudObservaciones")

			Dim values = New List(Of String)
			values.Add(model.solicitudCodigo)
			values.Add(model.solicitudFechaCreacion)
			values.Add(model.solicitudEstado)
			values.Add(model.empresaPersonaCodigo)
			values.Add(model.empresaNIT)
			values.Add(model.empresaRazonSocial)
			values.Add(model.empresaDireccion)
			values.Add(model.empresaNombre)
			values.Add(model.empresaCiudad)
			values.Add(model.empresaDepartamento)
			values.Add(model.empresaPais)
			values.Add(model.responsableCodigo)
			values.Add(model.responsableDocumento)
			values.Add(model.responsableNombre)
			values.Add(model.responsableCargo)
			values.Add(model.responsableTelefono)
			values.Add(model.responsableCelular)
			values.Add(model.responsableEmpresaCodigo)
			values.Add(model.responsableEmail)
			values.Add(model.entregaCodigo)
			values.Add(model.entregaDocumento)
			values.Add(model.entregaNombre)
			values.Add(model.entregaCargo)
			values.Add(model.entregaTelefono)
			values.Add(model.entregaCelular)
			values.Add(model.entregaEmpresaCodigo)
			values.Add(model.entregaEmail)
			values.Add(model.elementoTipo)
			values.Add(model.elementoCodigo)
			values.Add(model.elementoClase)
			values.Add(model.elementoTipoEPP)
			values.Add(model.elementoMarca)
			values.Add(model.elementoDiametro)
			values.Add(model.elementoLongitud)
			values.Add(model.elementoPeso)
			values.Add(model.elementoEstado)
			values.Add(model.laboratorioFuncionarioNombre)
			values.Add(model.solicitudObservaciones)

			Dim db As IDatabase = New DatabaseMySQL
			Dim resp = db.Insert("tbl_cobertores__solicitudesinformesv1", fields, values).Get()
			Return resp
		End Function


		Public Function ReadAsync() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 							as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.solicitudCodigo 				as solicitudCodigo,
				date_format(str_to_date(t0.solicitudFechaCreacion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as solicitudFechaCreacion,
				t0.solicitudEstado 				as solicitudEstado,
				t0.empresaPersonaCodigo 		as empresaPersonaCodigo,
				t0.empresaNIT 					as empresaNIT,
				t0.empresaRazonSocial 			as empresaRazonSocial,
				t0.empresaDireccion 			as empresaDireccion,
				t0.empresaNombre 				as empresaNombre,
				t0.empresaCiudad 				as empresaCiudad,
				t0.empresaDepartamento 			as empresaDepartamento,
				t0.empresaPais 					as empresaPais,
				t0.responsableCodigo 			as responsableCodigo,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableNombre 			as responsableNombre,
				t0.responsableCargo 			as responsableCargo,
				t0.responsableTelefono 			as responsableTelefono,
				t0.responsableCelular 			as responsableCelular,
				t0.responsableEmpresaCodigo 	as responsableEmpresaCodigo,
				t0.responsableEmail 			as responsableEmail,
				t0.entregaCodigo 				as entregaCodigo,
				t0.entregaDocumento 			as entregaDocumento,
				t0.entregaNombre 				as entregaNombre,
				t0.entregaCargo 				as entregaCargo,
				t0.entregaTelefono 				as entregaTelefono,
				t0.entregaCelular 				as entregaCelular,
				t0.entregaEmpresaCodigo 		as entregaEmpresaCodigo,
				t0.entregaEmail 				as entregaEmail,
				t0.elementoTipo 				as elementoTipo,
				t0.elementoCodigo 				as elementoCodigo,
				t0.elementoClase 				as elementoClase,
				t0.elementoTipoEPP 				as elementoTipoEPP,
				t0.elementoMarca 				as elementoMarca,
				t0.elementoLargo 				as elementoLargo,
				t0.elementoAncho 				as elementoAncho,
				t0.elementoSeparacion			as elementoSeparacion,
				t0.elementoEstado 				as elementoEstado,
				t0.laboratorioFuncionarioNombre	as laboratorioFuncionarioNombre,
				t0.solicitudObservaciones 		as solicitudObservaciones,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__solicitudesinformesv1 t0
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
				t0.solicitudCodigo 		as solicitudCodigo,
				date_format(str_to_date(t0.solicitudFechaCreacion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as solicitudFechaCreacion,
				t0.solicitudEstado 		as solicitudEstado,
				t0.empresaPersonaCodigo 		as empresaPersonaCodigo,
				t0.empresaNIT 		as empresaNIT,
				t0.empresaRazonSocial 		as empresaRazonSocial,
				t0.empresaDireccion 		as empresaDireccion,
				t0.empresaNombre 		as empresaNombre,
				t0.empresaCiudad 		as empresaCiudad,
				t0.empresaDepartamento 		as empresaDepartamento,
				t0.empresaPais 		as empresaPais,
				t0.responsableCodigo 		as responsableCodigo,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableNombre 		as responsableNombre,
				t0.responsableCargo 		as responsableCargo,
				t0.responsableTelefono 		as responsableTelefono,
				t0.responsableCelular 		as responsableCelular,
				t0.responsableEmpresaCodigo 		as responsableEmpresaCodigo,
				t0.responsableEmail 		as responsableEmail,
				t0.entregaCodigo 		as entregaCodigo,
				t0.entregaDocumento 		as entregaDocumento,
				t0.entregaNombre 		as entregaNombre,
				t0.entregaCargo 		as entregaCargo,
				t0.entregaTelefono 		as entregaTelefono,
				t0.entregaCelular 		as entregaCelular,
				t0.entregaEmpresaCodigo 		as entregaEmpresaCodigo,
				t0.entregaEmail 		as entregaEmail,
				t0.elementoTipo 		as elementoTipo,
				t0.elementoCodigo 		as elementoCodigo,
				t0.elementoClase 		as elementoClase,
				t0.elementoTipoEPP 		as elementoTipoEPP,
				t0.elementoMarca 		as elementoMarca,
				t0.elementoAncho 		as elementoAncho,
				t0.elementoEstado 		as elementoEstado,
				t0.laboratorioFuncionarioNombre 		as laboratorioFuncionarioNombre,
				t0.solicitudObservaciones 		as solicitudObservaciones,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__solicitudesinformesv1 t0
			WHERE t0.id = {id}"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function GetByField(field As String, value As String) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 							as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')				as fupdated,
				t0.solicitudCodigo 				as solicitudCodigo,
				date_format(str_to_date(t0.solicitudFechaCreacion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as solicitudFechaCreacion,
				t0.solicitudEstado 				as solicitudEstado,
				t0.empresaPersonaCodigo 		as empresaPersonaCodigo,
				t0.empresaNIT 					as empresaNIT,
				t0.empresaRazonSocial 			as empresaRazonSocial,
				t0.empresaDireccion 			as empresaDireccion,
				t0.empresaNombre 				as empresaNombre,
				t0.empresaCiudad 				as empresaCiudad,
				t0.empresaDepartamento 			as empresaDepartamento,
				t0.empresaPais 					as empresaPais,
				t0.responsableCodigo 			as responsableCodigo,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableNombre 			as responsableNombre,
				t0.responsableCargo 			as responsableCargo,
				t0.responsableTelefono 			as responsableTelefono,
				t0.responsableCelular 			as responsableCelular,
				t0.responsableEmpresaCodigo		as responsableEmpresaCodigo,
				t0.responsableEmail 			as responsableEmail,
				t0.entregaCodigo 				as entregaCodigo,
				t0.entregaDocumento 			as entregaDocumento,
				t0.entregaNombre 				as entregaNombre,
				t0.entregaCargo 				as entregaCargo,
				t0.entregaTelefono 				as entregaTelefono,
				t0.entregaCelular 				as entregaCelular,
				t0.entregaEmpresaCodigo 		as entregaEmpresaCodigo,
				t0.entregaEmail 				as entregaEmail,
				t0.elementoTipo 				as elementoTipo,
				t0.elementoCodigo 				as elementoCodigo,
				t0.elementoClase 				as elementoClase,
				t0.elementoTipoEPP 				as elementoTipoEPP,
				t0.elementoMarca 				as elementoMarca,
				t0.elementoAncho 				as elementoAncho,
				t0.elementoEstado 				as elementoEstado,
				t0.laboratorioFuncionarioNombre as laboratorioFuncionarioNombre,
				t0.solicitudObservaciones 		as solicitudObservaciones,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')				as fcreated
			FROM
				tbl_cobertores__solicitudesinformesv1 t0
			WHERE t0.{field} = '{value}'"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function EnsayosGuantesPendientes() As Integer
			Dim sql = $"
		SELECT 
			COUNT(*) as guantesPendientes 
		FROM 
			tbl_ensayos t0 
		LEFT JOIN tbl_cobertores t1 ON t1.id = t0.elementoid 
		WHERE t0.estadoid = 1 AND t1.tipoid = 1;
		"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("guantesPendientes"))
		End Function


		Public Function EnsayosMangasPendientes() As Integer
			Dim sql = $"
		SELECT 
			COUNT(*) as mangasPendientes 
		FROM 
			tbl_ensayos t0 
		LEFT JOIN tbl_cobertores t1 ON t1.id = t0.elementoid 
		WHERE t0.estadoid = 1 AND t1.tipoid = 2;
		"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("mangasPendientes"))
		End Function


		Public Function ObtenerDatosParaGenerar(funcionarioId As String) As DataTable
			Dim sql As String = $"SELECT 
					ts.codigo								as empresaPersonaCodigo,
					ts.nit									as empresaNIT,
					ts.razonsocial							as empresaRazonSocial,
					ts.direccion							as empresaDireccion,
					ts.empresa								as empresaNombre,
					ts.ciudad								as empresaCiudad,
					ts.departamento							as empresaDepartamento,
					ts.pais									as empresaPais,
    
					tr.codigo								as responsableCodigo,
					tr.nidentificacion						as responsableDocumento,
					CONCAT(tr.nombres, ' ', tr.apellidos)	as responsableNombre,
					tr.cargo								as responsableCargo,
					tr.telefono								as responsableTelefono,
					tr.celular								as responsableCelular,
					tr.empresaid							as responsableEmpresaCodigo,
					tr.email								as responsableEmail,
    
					ten.codigo								as entregaCodigo,
					ten.nidentificacion						as entregaDocumento,
					CONCAT(ten.nombres, ' ', ten.apellidos)	as entregaNombre,
					ten.cargo								as entregaCargo,
					ten.telefono							as entregaTelefono,
					ten.celular								as entregaCelular,
					ten.empresaid							as entregaEmpresaCodigo,
					ten.email								as entregaEmail,
    
					ty.name									as elementoTipo,
					te.codigo 								as elementoCodigo,
					tn.clase 								as elementoClase,
					te.tipoSerial							as elementoTipoEPP,
					tm.name 								as elementoMarca,
					tl.name 								as elementoDiametro,
					ta.name 								as elementoLongitud,
					tsep.name 								as elementoPeso,
					tee.name 								as elementoEstado,
    
					CONCAT(tf.nombres, ' ', tf.apellidos)	as laboratorioFuncionarioNombre 
				FROM 
					tbl_cobertores te 
				LEFT JOIN tbl_personas					tr		ON tr.id		= te.responsableid  
				LEFT JOIN tbl_personas					ten		ON ten.id		= '{Me.entregaCodigo}' 
				LEFT JOIN tbl_cobertores__tipo 			ty		ON ty.id		= te.tipoid 
				LEFT JOIN tbl_cobertores__norma 		tn		ON tn.id		= te.normaid 
				LEFT JOIN tbl_cobertores__marcas 		tm		ON tm.id		= te.marcaid  
				LEFT JOIN tbl_cobertores__diametros		tl		ON tl.id		= te.diametroid 
				LEFT JOIN tbl_cobertores__longitudes	ta		ON ta.id		= te.longitudid 
				LEFT JOIN tbl_cobertores__pesos			tsep	ON tsep.id		= te.pesoid 
				LEFT JOIN tbl_empresas					ts		ON ts.id		= tr.empresaid 
				LEFT JOIN tbl_personas					tf		ON tf.id		= '{funcionarioId}' 
				LEFT JOIN tbl_mantas__estados 			tee     ON tee.id		= '{Me.elementoEstado}' 
				WHERE te.codigo = '{Me.elementoCodigo}' AND te.active = 1 LIMIT 1;"
			Dim db As IDatabase = New DatabaseMySQL
			Dim table = db.Get(sql)
			Return db.Data()
		End Function


	End Class


End Namespace



Namespace EPP.Botas

	Public Class SolicitudesInformesModel
		Inherits Model


		Public solicitudCodigo As String
		Public solicitudFechaCreacion As String
		Public solicitudEstado As String
		Public empresaPersonaCodigo As String
		Public empresaNIT As String
		Public empresaRazonSocial As String
		Public empresaDireccion As String
		Public empresaNombre As String
		Public empresaCiudad As String
		Public empresaDepartamento As String
		Public empresaPais As String
		Public responsableCodigo As String
		Public responsableDocumento As String
		Public responsableNombre As String
		Public responsableCargo As String
		Public responsableTelefono As String
		Public responsableCelular As String
		Public responsableEmpresaCodigo As String
		Public responsableEmail As String
		Public entregaCodigo As String
		Public entregaDocumento As String
		Public entregaNombre As String
		Public entregaCargo As String
		Public entregaTelefono As String
		Public entregaCelular As String
		Public entregaEmpresaCodigo As String
		Public entregaEmail As String
		Public elementoTipo As String
		Public elementoCodigo As String
		Public elementoClase As String
		Public elementoTipoEPP As String
		Public elementoMarca As String
		Public elementoTalla As String
		Public elementoEspecimen As String
		Public elementoImpedancia As String
		Public elementoMaterial As String
		Public elementoEstado As String
		Public laboratorioFuncionarioNombre As String
		Public solicitudObservaciones As String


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
			cols.Add({"FECHA ACTUALIZACIÓN", 120, True})
			cols.Add({"SOLICITUD CÓDIGO", 120, True})
			cols.Add({"SOLICITUD FECHA CREACIÓN", 120, True})
			cols.Add({"SOLICITUD ESTADO", 120, True})
			cols.Add({"CÓDIGO EMPRESA", 120, True})
			cols.Add({"EMPRESA NIT", 120, True})
			cols.Add({"EMPRESA RAZÓN SOCIAL", 120, True})
			cols.Add({"EMPRESA DIRECCIÓN", 120, True})
			cols.Add({"EMPRESA NOMBRE", 120, True})
			cols.Add({"EMPRESA CIUDAD", 120, True})
			cols.Add({"EMPRESA DEPARTAMENTO", 120, True})
			cols.Add({"EMPRESA PAÍS", 120, True})
			cols.Add({"RESPONSABLE CÓDIGO", 120, True})
			cols.Add({"RESPONSABLE DOCUMENTO", 120, True})
			cols.Add({"RESPONSABLE NOMBRE", 120, True})
			cols.Add({"RESPONSABLE CARGO", 120, True})
			cols.Add({"RESPONSABLE TELÉFONO", 120, True})
			cols.Add({"RESPONSABLE CELULAR", 120, True})
			cols.Add({"CÓDIGO DE EMPRESA DEL RESPONSABLE", 120, True})
			cols.Add({"RESPONSABLE EMAIL", 120, True})
			cols.Add({"CÓDIGO DE QUIEN ENTREGA", 120, True})
			cols.Add({"DOCUMENTO DE QUIEN ENTREGA", 120, True})
			cols.Add({"NOMBRE DE QUIEN ENTREGA", 120, True})
			cols.Add({"CARGO DE QUIEN ENTREGA", 120, True})
			cols.Add({"TELÉFONO DE QUIEN ENTREGA", 120, True})
			cols.Add({"CELULAR DE QUIEN ENTREGA", 120, True})
			cols.Add({"CÓDIGO DE EMPRESA DE QUIEN ENTREGA", 120, True})
			cols.Add({"EMAIL DE QUIEN ENTREGA", 120, True})
			cols.Add({"TIPO DE ELEMENTO", 120, True})
			cols.Add({"CÓDIGO DEL ELEMENTO", 120, True})
			cols.Add({"CLASE DEL ELEMENTO", 120, True})
			cols.Add({"TIPO ELEMENTO EPP", 120, True})
			cols.Add({"MARCA DEL ELEMENTO", 120, True})
			cols.Add({"LARGO DEL ELEMENTO", 120, True})
			cols.Add({"ANCHO DEL ELEMENTO", 120, True})
			cols.Add({"SEPARACION DEL ELEMENTO", 120, True})
			cols.Add({"ESTADO DEL ELEMENTO", 120, True})
			cols.Add({"NOMBRE DEL FUNCIONARIO DEL LABORATORIO", 120, True})
			cols.Add({"OBSERVACIONES DE SOLICITUD", 280, True})
			cols.Add({"FECHA DE CREACIÓN", 120, True})
		End Sub


		Public Shared Sub Reset()
		End Sub


		Public Shared Function Descripcion() As String
			Return Nothing
		End Function


		Public Function CreateAsync() As Boolean
			Dim model = Me

			Dim fields = New List(Of String)
			fields.Add("solicitudCodigo")
			fields.Add("solicitudFechaCreacion")
			fields.Add("solicitudEstado")
			fields.Add("empresaPersonaCodigo")
			fields.Add("empresaNIT")
			fields.Add("empresaRazonSocial")
			fields.Add("empresaDireccion")
			fields.Add("empresaNombre")
			fields.Add("empresaCiudad")
			fields.Add("empresaDepartamento")
			fields.Add("empresaPais")
			fields.Add("responsableCodigo")
			fields.Add("responsableDocumento")
			fields.Add("responsableNombre")
			fields.Add("responsableCargo")
			fields.Add("responsableTelefono")
			fields.Add("responsableCelular")
			fields.Add("responsableEmpresaCodigo")
			fields.Add("responsableEmail")
			fields.Add("entregaCodigo")
			fields.Add("entregaDocumento")
			fields.Add("entregaNombre")
			fields.Add("entregaCargo")
			fields.Add("entregaTelefono")
			fields.Add("entregaCelular")
			fields.Add("entregaEmpresaCodigo")
			fields.Add("entregaEmail")
			fields.Add("elementoTipo")
			fields.Add("elementoCodigo")
			fields.Add("elementoClase")
			fields.Add("elementoTipoEPP")
			fields.Add("elementoMarca")
			fields.Add("elementoTalla")
			fields.Add("elementoEspecimen")
			fields.Add("elementoImpedancia")
			fields.Add("elementoMaterial")
			fields.Add("elementoEstado")
			fields.Add("laboratorioFuncionarioNombre")
			fields.Add("solicitudObservaciones")

			Dim values = New List(Of String)
			values.Add(model.solicitudCodigo)
			values.Add(model.solicitudFechaCreacion)
			values.Add(model.solicitudEstado)
			values.Add(model.empresaPersonaCodigo)
			values.Add(model.empresaNIT)
			values.Add(model.empresaRazonSocial)
			values.Add(model.empresaDireccion)
			values.Add(model.empresaNombre)
			values.Add(model.empresaCiudad)
			values.Add(model.empresaDepartamento)
			values.Add(model.empresaPais)
			values.Add(model.responsableCodigo)
			values.Add(model.responsableDocumento)
			values.Add(model.responsableNombre)
			values.Add(model.responsableCargo)
			values.Add(model.responsableTelefono)
			values.Add(model.responsableCelular)
			values.Add(model.responsableEmpresaCodigo)
			values.Add(model.responsableEmail)
			values.Add(model.entregaCodigo)
			values.Add(model.entregaDocumento)
			values.Add(model.entregaNombre)
			values.Add(model.entregaCargo)
			values.Add(model.entregaTelefono)
			values.Add(model.entregaCelular)
			values.Add(model.entregaEmpresaCodigo)
			values.Add(model.entregaEmail)
			values.Add(model.elementoTipo)
			values.Add(model.elementoCodigo)
			values.Add(model.elementoClase)
			values.Add(model.elementoTipoEPP)
			values.Add(model.elementoMarca)
			values.Add(model.elementoTalla)
			values.Add(model.elementoEspecimen)
			values.Add(model.elementoImpedancia)
			values.Add(model.elementoMaterial)
			values.Add(model.elementoEstado)
			values.Add(model.laboratorioFuncionarioNombre)
			values.Add(model.solicitudObservaciones)

			Dim db As IDatabase = New DatabaseMySQL
			Dim resp = db.Insert("tbl_botas__solicitudesinformesv1", fields, values).Get()
			'IO.File.WriteAllText("tbl_botas__solicitudesinformesv1.txt", db.GetSql())
			Return resp
		End Function


		Public Function ReadAsync() As DataTable
			Dim sql As String = $"
			SELECT 
				t0.id 							as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.solicitudCodigo 				as solicitudCodigo,
				date_format(str_to_date(t0.solicitudFechaCreacion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as solicitudFechaCreacion,
				t0.solicitudEstado 				as solicitudEstado,
				t0.empresaPersonaCodigo 		as empresaPersonaCodigo,
				t0.empresaNIT 					as empresaNIT,
				t0.empresaRazonSocial 			as empresaRazonSocial,
				t0.empresaDireccion 			as empresaDireccion,
				t0.empresaNombre 				as empresaNombre,
				t0.empresaCiudad 				as empresaCiudad,
				t0.empresaDepartamento 			as empresaDepartamento,
				t0.empresaPais 					as empresaPais,
				t0.responsableCodigo 			as responsableCodigo,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableNombre 			as responsableNombre,
				t0.responsableCargo 			as responsableCargo,
				t0.responsableTelefono 			as responsableTelefono,
				t0.responsableCelular 			as responsableCelular,
				t0.responsableEmpresaCodigo 	as responsableEmpresaCodigo,
				t0.responsableEmail 			as responsableEmail,
				t0.entregaCodigo 				as entregaCodigo,
				t0.entregaDocumento 			as entregaDocumento,
				t0.entregaNombre 				as entregaNombre,
				t0.entregaCargo 				as entregaCargo,
				t0.entregaTelefono 				as entregaTelefono,
				t0.entregaCelular 				as entregaCelular,
				t0.entregaEmpresaCodigo 		as entregaEmpresaCodigo,
				t0.entregaEmail 				as entregaEmail,
				t0.elementoTipo 				as elementoTipo,
				t0.elementoCodigo 				as elementoCodigo,
				t0.elementoClase 				as elementoClase,
				t0.elementoTipoEPP 				as elementoTipoEPP,
				t0.elementoMarca 				as elementoMarca,
				t0.elementoTalla 				as elementoTalla,
				t0.elementoEspecimen			as elementoEspecimen,
				t0.elementoMaterial				as elementoMaterial,
				t0.elementoEstado 				as elementoEstado,
				t0.laboratorioFuncionarioNombre	as laboratorioFuncionarioNombre,
				t0.solicitudObservaciones 		as solicitudObservaciones,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM 
				tbl_botas__solicitudesinformesv1 t0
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
				t0.solicitudCodigo 		as solicitudCodigo,
				date_format(str_to_date(t0.solicitudFechaCreacion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as solicitudFechaCreacion,
				t0.solicitudEstado 		as solicitudEstado,
				t0.empresaPersonaCodigo 		as empresaPersonaCodigo,
				t0.empresaNIT 		as empresaNIT,
				t0.empresaRazonSocial 		as empresaRazonSocial,
				t0.empresaDireccion 		as empresaDireccion,
				t0.empresaNombre 		as empresaNombre,
				t0.empresaCiudad 		as empresaCiudad,
				t0.empresaDepartamento 		as empresaDepartamento,
				t0.empresaPais 		as empresaPais,
				t0.responsableCodigo 		as responsableCodigo,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableNombre 		as responsableNombre,
				t0.responsableCargo 		as responsableCargo,
				t0.responsableTelefono 		as responsableTelefono,
				t0.responsableCelular 		as responsableCelular,
				t0.responsableEmpresaCodigo 		as responsableEmpresaCodigo,
				t0.responsableEmail 		as responsableEmail,
				t0.entregaCodigo 		as entregaCodigo,
				t0.entregaDocumento 		as entregaDocumento,
				t0.entregaNombre 		as entregaNombre,
				t0.entregaCargo 		as entregaCargo,
				t0.entregaTelefono 		as entregaTelefono,
				t0.entregaCelular 		as entregaCelular,
				t0.entregaEmpresaCodigo 		as entregaEmpresaCodigo,
				t0.entregaEmail 		as entregaEmail,
				t0.elementoTipo 		as elementoTipo,
				t0.elementoCodigo 		as elementoCodigo,
				t0.elementoClase 		as elementoClase,
				t0.elementoTipoEPP 		as elementoTipoEPP,
				t0.elementoMarca 		as elementoMarca,
				t0.elementoAncho 		as elementoAncho,
				t0.elementoEstado 		as elementoEstado,
				t0.laboratorioFuncionarioNombre 		as laboratorioFuncionarioNombre,
				t0.solicitudObservaciones 		as solicitudObservaciones,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__solicitudesinformesv1 t0
			WHERE t0.id = {id}"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function GetByField(field As String, value As String) As DataRow
			Dim sql As String = $"
			SELECT 
				t0.id 							as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')				as fupdated,
				t0.solicitudCodigo 				as solicitudCodigo,
				date_format(str_to_date(t0.solicitudFechaCreacion,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as solicitudFechaCreacion,
				t0.solicitudEstado 				as solicitudEstado,
				t0.empresaPersonaCodigo 		as empresaPersonaCodigo,
				t0.empresaNIT 					as empresaNIT,
				t0.empresaRazonSocial 			as empresaRazonSocial,
				t0.empresaDireccion 			as empresaDireccion,
				t0.empresaNombre 				as empresaNombre,
				t0.empresaCiudad 				as empresaCiudad,
				t0.empresaDepartamento 			as empresaDepartamento,
				t0.empresaPais 					as empresaPais,
				t0.responsableCodigo 			as responsableCodigo,
				t0.responsableDocumento 		as responsableDocumento,
				t0.responsableNombre 			as responsableNombre,
				t0.responsableCargo 			as responsableCargo,
				t0.responsableTelefono 			as responsableTelefono,
				t0.responsableCelular 			as responsableCelular,
				t0.responsableEmpresaCodigo		as responsableEmpresaCodigo,
				t0.responsableEmail 			as responsableEmail,
				t0.entregaCodigo 				as entregaCodigo,
				t0.entregaDocumento 			as entregaDocumento,
				t0.entregaNombre 				as entregaNombre,
				t0.entregaCargo 				as entregaCargo,
				t0.entregaTelefono 				as entregaTelefono,
				t0.entregaCelular 				as entregaCelular,
				t0.entregaEmpresaCodigo 		as entregaEmpresaCodigo,
				t0.entregaEmail 				as entregaEmail,
				t0.elementoTipo 				as elementoTipo,
				t0.elementoCodigo 				as elementoCodigo,
				t0.elementoClase 				as elementoClase,
				t0.elementoTipoEPP 				as elementoTipoEPP,
				t0.elementoMarca 				as elementoMarca,
				t0.elementoAncho 			as elementoAncho,
				t0.elementoEstado 				as elementoEstado,
				t0.laboratorioFuncionarioNombre as laboratorioFuncionarioNombre,
				t0.solicitudObservaciones 		as solicitudObservaciones,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')				as fcreated
			FROM
				tbl_mantas__solicitudesinformesv1 t0
			WHERE t0.{field} = '{value}'"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			rows = db.Data()
			Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
		End Function


		Public Function EnsayosGuantesPendientes() As Integer
			Dim sql = $"
		SELECT 
			COUNT(*) as guantesPendientes 
		FROM 
			tbl_ensayos t0 
		LEFT JOIN tbl_botas t1 ON t1.id = t0.elementoid 
		WHERE t0.estadoid = 1 AND t1.tipoid = 1;
		"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("guantesPendientes"))
		End Function


		Public Function EnsayosMangasPendientes() As Integer
			Dim sql = $"
		SELECT 
			COUNT(*) as mangasPendientes 
		FROM 
			tbl_ensayos t0 
		LEFT JOIN tbl_botas t1 ON t1.id = t0.elementoid 
		WHERE t0.estadoid = 1 AND t1.tipoid = 2;
		"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("mangasPendientes"))
		End Function


		Public Function EnsayosBotasPendientes() As Integer
			Dim sql = $"
			SELECT 
				COUNT(*) as botasPendientes 
			FROM 
				tbl_botas__ensayos t0 
			LEFT JOIN tbl_botas t1 ON t1.id = t0.elementoid 
			WHERE t0.estadoid = 1 AND t1.tipoid = 2;
			"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("botasPendientes"))
		End Function


		Public Function EnsayosCobertoresPendientes() As Integer
			Dim sql = $"
			SELECT 
				COUNT(*) as cobertoresPendientes 
			FROM 
				tbl_cobertores__ensayos t0 
			LEFT JOIN tbl_cobertores t1 ON t1.id = t0.elementoid 
			WHERE t0.estadoid = 1 AND t1.tipoid = 2;
			"
			Dim db As IDatabase = New DatabaseMySQL
			Dim result = db.Get(sql)
			Dim table = db.Data()
			Return Convert.ToInt32(table.Rows(0).Item("cobertoresPendientes"))
		End Function


		Public Function ObtenerDatosParaGenerar(funcionarioId As String) As DataTable
			Dim sql As String = $"SELECT 
	        ts.codigo								as empresaPersonaCodigo,
            ts.nit									as empresaNIT,
            ts.razonsocial							as empresaRazonSocial,
            ts.direccion							as empresaDireccion,
            ts.empresa								as empresaNombre,
            ts.ciudad								as empresaCiudad,
            ts.departamento							as empresaDepartamento,
            ts.pais									as empresaPais,
    
	        tr.codigo								as responsableCodigo,
            tr.nidentificacion						as responsableDocumento,
	        CONCAT(tr.nombres, ' ', tr.apellidos)	as responsableNombre,
            tr.cargo								as responsableCargo,
            tr.telefono								as responsableTelefono,
            tr.celular								as responsableCelular,
            tr.empresaid							as responsableEmpresaCodigo,
            tr.email								as responsableEmail,
    
	        ten.codigo								as entregaCodigo,
            ten.nidentificacion						as entregaDocumento,
	        CONCAT(ten.nombres, ' ', ten.apellidos)	as entregaNombre,
            ten.cargo								as entregaCargo,
            ten.telefono							as entregaTelefono,
            ten.celular								as entregaCelular,
            ten.empresaid							as entregaEmpresaCodigo,
            ten.email								as entregaEmail,
    
            ty.name									as elementoTipo,
            te.codigo 								as elementoCodigo,
            tn.clase 								as elementoClase,
            te.tipoSerial							as elementoTipoEPP,
            tm.name 								as elementoMarca,
            tl.name 								as elementoTalla,
            te.impedancia							as elementoImpedancia,
            tsep.name 								as elementoEspecimen,
			te.material								as elementoMaterial,
            tee.name 								as elementoEstado,

            CONCAT(tf.nombres, ' ', tf.apellidos)	as laboratorioFuncionarioNombre 
        FROM 
	        tbl_botas te 
        LEFT JOIN tbl_personas				tr		ON tr.id		= te.responsableid  
        LEFT JOIN tbl_personas				ten		ON ten.id		= '{Me.entregaCodigo}' 
        LEFT JOIN tbl_botas__tipo 			ty		ON ty.id		= te.tipoid 
        LEFT JOIN tbl_botas__norma 			tn		ON tn.id		= te.normaid 
        LEFT JOIN tbl_botas__marcas 		tm		ON tm.id		= te.marcaid  
        LEFT JOIN tbl_botas__tallas 		tl		ON tl.id		= te.tallaid 
        LEFT JOIN tbl_botas__especimen		tsep	ON tsep.id		= te.especimenid  
        LEFT JOIN tbl_empresas				ts		ON ts.id		= tr.empresaid 
        LEFT JOIN tbl_personas				tf		ON tf.id		= '{funcionarioId}' 
        LEFT JOIN tbl_botas__estados 		tee     ON tee.id		= '{Me.elementoEstado}' 
        WHERE te.codigo = '{Me.elementoCodigo}' AND te.active = 1 LIMIT 1;
        "
			Dim db As IDatabase = New DatabaseMySQL
			Dim table = db.Get(sql)
			Return db.Data()
		End Function


	End Class


End Namespace