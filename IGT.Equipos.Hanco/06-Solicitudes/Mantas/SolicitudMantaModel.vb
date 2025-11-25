Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.ComTypes
Imports IGT.Equipos.Core
Imports Microsoft.Office.Interop
Imports System.IO


Namespace EPP.Mantas


    Public Class SolicitudMantaModel
        Inherits Model


        Public codigo As String
        Public ingreso As String
        Public elementoid As String
        Public responsableid As String
        Public funcionarioid As String
        Public estadoid As String
        Public comentario As String
        Public groupo As String



        Public Enum Estado
            Abierta = 1
            Cerrada
            Pendiente
        End Enum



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
            cols.Add({"Código de la Solicitud", 120, True})
            cols.Add({"Fecha de ingreso", 120, True})
            cols.Add({"Código del elemento", 100, True})
            cols.Add({"Clase del elemento", 35, True})
            cols.Add({"Tensión del elemento", 50, True})
            cols.Add({"Largo", 50, True})
            cols.Add({"Ancho", 50, True})
            cols.Add({"Separación", 50, True})
            cols.Add({"Corriente de falla", 50, True})
            cols.Add({"Responsable", 100, True})
            cols.Add({"Funcionario", 100, True})
            cols.Add({"Estado del elemento", 80, True})
            cols.Add({"Comoentario", 280, True})
            cols.Add({"Grupo", 220, True})
            cols.Add({"Fecha de creación", 120, True})
        End Sub


        Public Shadows Sub Reset()
        End Sub


        Public Shadows Function Descripcion() As String
            Dim str As String = ""

            str += $"{Me.codigo}{vbNewLine}{Me.ingreso}{vbNewLine}{Me.elementoid}{vbNewLine}"
            str += $"{Me.responsableid}{vbNewLine}{Me.funcionarioid}{vbNewLine}{Me.estadoid}{vbNewLine}"
            str += $"{Me.comentario}{vbNewLine}{Me.groupo}"

            Return str
        End Function


        Public Function CreateAsync() As Boolean
            Dim model = Me

            Dim fields = New List(Of String)
            fields.Add("codigo")
            fields.Add("ingreso")
            fields.Add("elementoid")
            fields.Add("responsableid")
            fields.Add("funcionarioid")
            fields.Add("estadoid")
            fields.Add("comentario")
            fields.Add("groupo")

            Dim values = New List(Of String)
            values.Add(model.codigo)
            values.Add(model.ingreso)
            values.Add(model.elementoid)
            values.Add(model.responsableid)
            values.Add(model.funcionarioid)
            values.Add(model.estadoid)
            values.Add(model.comentario)
            values.Add(model.groupo)


            Dim db As IDatabase = New DatabaseMySQL
            Dim resp = db.Insert("tbl_mantas__solicitudes", fields, values).Get()
            'IO.File.WriteAllText("tbl_mantas__solicitudes.txt", db.GetSql())
            Return resp
        End Function


        Public Function ReadAsync() As DataTable
            Dim sql As String = $"
			SELECT 
				t0.id 				    as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')   as fupdated,
				t0.codigo 		        as codigo,
				date_format(str_to_date(t0.ingreso,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')    as ingreso,
				t1.codigo 		        as elementoid,
				t5.clase				as elementoClase,
				t5.tension				as elementoTension, 
				t6.name					as elementoLongitud,
                t7.name					as elementoAncho,
                t8.name					as elementoSeparacion,
				CASE 
					WHEN t6.name =  460 THEN	t5.l460 
					WHEN t6.name >= 410 AND		t6.name < 460 THEN t5.l410
					WHEN t6.name >= 360 AND		t6.name < 410 THEN t5.l360  
					WHEN t6.name >= 280 THEN	t5.l280 
					WHEN t6.name >= 0 THEN 'NA'   
				END					as elementoCorriente,
				t2.codigo 		    as responsableid,
				t3.codigo 		    as funcionarioid,
				t4.name 		    as estadoid,
				t0.comentario 		as comentario,
				t0.groupo     		as groupo,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s')   as fcreated
			FROM
				tbl_mantas__solicitudes t0
			LEFT JOIN tbl_mantas                       t1  ON t1.id = t0.elementoid
			LEFT JOIN tbl_personas                     t2  ON t2.id = t0.responsableid
			LEFT JOIN tbl_personas                     t3  ON t3.id = t0.funcionarioid
			LEFT JOIN tbl_mantas__solicitudesestados   t4  ON t4.id = t0.estadoid 
            LEFT JOIN tbl_mantas__norma 	            t5 	ON t5.id = t1.normaid 
            LEFT JOIN tbl_mantas__largos 	            t6 	ON t6.id = t1.largoid 
            LEFT JOIN tbl_mantas__anchos 	            t7 	ON t7.id = t1.anchoid 
            LEFT JOIN tbl_mantas__separaciones         t8 	ON t8.id = t1.separacionid   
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
				t0.codigo 		    as codigo,
				date_format(str_to_date(t0.ingreso,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as ingreso,
				t1.codigo 		    as elementoid,
                t5.clase			as clase,
                CASE 
		            WHEN t6.name =  460 THEN t5.l460
		            WHEN t6.name >= 410 AND t6.name < 460 THEN t5.l410
		            WHEN t6.name >= 360 AND t6.name < 410 THEN t5.l360 
		            WHEN t6.name >= 280 THEN t5.l280 
		            WHEN t6.name >= 0 THEN 'NA'   
		        END                 as corrienteFalla,
                t5.tension			as tension,
				t2.codigo 		    as responsableid,
				t3.codigo 		    as funcionarioid,
				t4.name 		    as estadoid,
				t0.comentario 		as comentario,
                t0.grupo     		as grupo,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_solicitudes t0
			LEFT JOIN tbl_mantas                t1  ON t1.id = t0.elementoid
			LEFT JOIN tbl_personas                 t2  ON t2.id = t0.responsableid
			LEFT JOIN tbl_personas                 t3  ON t3.id = t0.funcionarioid
			LEFT JOIN tbl_solicitudes__estados     t4  ON t4.id = t0.estadoid 
            LEFT JOIN tbl_mantas__norma 	    t5 	ON t5.id = t1.normaid 
            LEFT JOIN tbl_mantas__longitudes 	t6 	ON t6.id = t1.longitudid 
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
				t0.codigo 		    as codigo,
				date_format(str_to_date(t0.ingreso,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') 		as ingreso,
				t1.codigo 		    as elementoid,
                t5.clase			as clase,
                CASE 
		            WHEN t6.name =  460 THEN t5.l460
		            WHEN t6.name >= 410 AND t6.name < 460 THEN t5.l410
		            WHEN t6.name >= 360 AND t6.name < 410 THEN t5.l360 
		            WHEN t6.name >= 280 THEN t5.l280 
		            WHEN t6.name >= 0 THEN 'NA'   
		        END                 as corrienteFalla,
                t5.tension			as tension,
				t2.codigo 		    as responsableid,
				t3.codigo 		    as funcionarioid,
				t4.name 		    as estadoid,
				t0.comentario 		as comentario,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_solicitudes t0
			LEFT JOIN tbl_mantas                t1  ON t1.id = t0.elementoid
			LEFT JOIN tbl_personas                 t2  ON t2.id = t0.responsableid
			LEFT JOIN tbl_personas                 t3  ON t3.id = t0.funcionarioid
			LEFT JOIN tbl_solicitudes__estados     t4  ON t4.id = t0.estadoid 
            LEFT JOIN tbl_mantas__norma 	    t5 	ON t5.id = t1.normaid 
            LEFT JOIN tbl_mantas__longitudes 	t6 	ON t6.id = t1.longitudid 
			WHERE t0.{field} = '{value}'"
            Dim db As IDatabase = New DatabaseMySQL
            Dim result = db.Get(sql)
            rows = db.Data()
            Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
        End Function


        Public Function UpdateStatus(solicitudid As String, statusid As SolicitudMantaModel.Estado) As DataTable
            Dim sql As String = $"
			UPDATE tbl_mantas__solicitudes t0 
            SET t0.estadoid = '{CInt(statusid)}'
			WHERE t0.id = '{solicitudid}';"
            Dim db As IDatabase = New DatabaseMySQL
            Dim result = db.Get(sql)
            Return db.Data()
        End Function


    End Class



    Public Enum SolicitudEstado
        None = 0
        Abierta = 1
        Cerrada
        Pendiente
    End Enum



    Public Class ElementoSolicitud

        Public id As String
        Public elementoTipo As String
        Public elementoCodigo As String
        Public elementoClase As String
        Public elementoTension As String
        Public elementoMarca As String
        Public elementoLargo As String
        Public elementoAncho As String
        Public elementoSeparacion As String
        Public elementoEstado As ElementoEstadoSolicitud
        Public observaciones As String

        Sub New()
            Me.elementoEstado = New ElementoEstadoSolicitud
        End Sub

    End Class



    Public Class ElementoEstadoSolicitud
        Public id As String
        Public name As String
    End Class



    Public Class PersonaSolicitud
        Public id As String
        Public codigo As String
        Public nombreCompleto As String
        Public empresaNombre As String
    End Class



    Public Class SolicitudFormOutput

        Public solicitudCodigo As String
        Public tiempoEstimadoCodigo As String
        Public elemento As ElementoSolicitud
        Public estado As ElementoEstadoSolicitud
        Public persona As PersonaSolicitud
        Public fechaIngreso As String
        Public cantidadGuantes As Integer
        Public cantidadMangas As Integer
        Public cantidadMantas As Integer
        Public cantidadBotas As Integer
        Public cantidadCobertores As Integer

        Sub New()
            Me.elemento = New ElementoSolicitud
            Me.estado = New ElementoEstadoSolicitud
            Me.cantidadGuantes = 0
            Me.cantidadMangas = 0
            Me.cantidadMantas = 0
        End Sub

    End Class



    Public Class SolicitudFormModel

        Public solicitudCodigo As String
        Public elementoInfo As List(Of ElementoSolicitud)
        Public solicitudObservaciones As String
        Public estados As List(Of ElementoEstadoSolicitud)
        Public personas As List(Of PersonaSolicitud)
        Public solicitudFechaIngreso As String
        Public cantidadGuantes As Integer = 0
        Public cantidadMangas As Integer = 0
        Public cantidadMantas As Integer = 0
        Public cantidadBotas As Integer = 0
        Public cantidadCobertores As Integer = 0


        Sub New()
            Me.elementoInfo = New List(Of ElementoSolicitud)

            Me.ObtenerTodosEstadosDeElementos()
            Me.ObtenerTodosPersonas()
        End Sub


        Public Function EstadoSolcitud(elementoId As String) As DataRow
            Dim sql As String = $"
            SELECT 
                t0.codigo 		as codigo, 
                t0.estadoid 	as estadoid,
                t1.codigo 		as ensayoCodigo,
                t1.na 			as na,
                t1.Ra 			as Ra,
                t1.nb 			as nb,
                t1.Rb 			as Rb,
                t2.estadoid     as elementoEstado 
            FROM 
                tbl_mantas__solicitudes t0 
            LEFT JOIN tbl_ensayos       t1  ON t1.solicitudid   = t0.id  
            LEFT JOIN tbl_mantas     t2  ON t2.id            = t0.elementoid 
            WHERE t0.elementoid = '{elementoId}' ORDER BY t1.codigo DESC LIMIT 1;"
            Dim db As IDatabase = New DatabaseMySQL
            Dim result = db.Get(sql)

            If result = True Then
                Dim data = db.Data()
                If data.Rows.Count > 0 Then
                    Return data.Rows(0)
                End If
            End If

            Return Nothing
        End Function


        Public Function GenerarCodigo(Optional count As Integer = 0) As String()
            Dim key As String = "SPG"
            Dim consecutivo As Integer = 1

            ' Obtiene el último código de solicitud de la tabla
            Dim sql As String = "SELECT t0.codigo as codigo FROM tbl_mantas__solicitudes t0 WHERE t0.active = 1 ORDER BY t0.id DESC LIMIT 1"
            Dim db As IDatabase = New DatabaseMySQL
            Dim res = db.Get(sql)
            Dim lastCodigo As String = If(db.Count(), db.Data().Rows(0).Item("codigo"), Nothing)


            ' Agrega el formato 000000
            Dim fecha As String = Date.Now().ToString("yyMMdd")
            If IsNothing(lastCodigo) = False Then
                Dim parts = lastCodigo.Split("-")
                'If fecha = parts(1) Then
                '    consecutivo = CInt(parts(2)) + 1
                'End If
                consecutivo = CInt(parts(2)) + 1
            End If


            'Construye el formato general del código de solicitud
            Dim a = 0
            Dim b = If(count, count - 1, 0)
            Dim codes As New List(Of String)


            For i = a To b
                Dim numeracion = String.Format("{0:00000}", (consecutivo + i))
                Dim code As String = $"{key}-{fecha}-{numeracion}"
                codes.Add(code)
            Next

            Return codes.ToArray()
        End Function


        Public Function GenerarSolicitudes(funcionarioId As String, responsableId As String, responsableIndex As Integer) As List(Of SolicitudFormOutput)
            ' codigo
            ' ingreso
            ' elementoid 
            ' responsableid (quien entrega)
            ' funcionarioid (quien tiene la sesión abierta, Henry Garcés)
            ' estadoid (nuevo, usado, fallado, etc)
            ' grupo (generar hash para la solicitudes que se fueron en la selección)
            Dim index As Integer = 0
            Dim estadoSolicitud As String = "1"
            Dim grupoHash = Guid.NewGuid().ToString()
            Dim codigos = Me.GenerarCodigo(Me.elementoInfo.Count)

            Dim model = New SolicitudMantaModel
            Dim solicitudes As New List(Of SolicitudFormOutput)


            For Each elemento In Me.elementoInfo
                model.codigo = codigos(index)
                model.ingreso = Me.solicitudFechaIngreso
                model.elementoid = elemento.id
                model.responsableid = responsableId
                model.funcionarioid = funcionarioId
                model.estadoid = estadoSolicitud
                model.comentario = elemento.observaciones
                model.groupo = grupoHash


                Dim resp = model.CreateAsync()
                If resp = True Then
                    Dim s As New SolicitudFormOutput
                    s.solicitudCodigo = model.codigo
                    s.tiempoEstimadoCodigo = model.codigo.Replace("SPG", "EPP")
                    s.elemento = elemento
                    s.estado = elemento.elementoEstado
                    s.persona = personas(responsableIndex)
                    s.fechaIngreso = Me.solicitudFechaIngreso

                    s.cantidadGuantes = Me.cantidadGuantes
                    s.cantidadMangas = Me.cantidadMangas
                    s.cantidadMantas = Me.cantidadMantas
                    s.cantidadBotas = Me.cantidadBotas
                    s.cantidadCobertores = Me.cantidadCobertores

                    solicitudes.Add(s)
                End If

                index = index + 1
            Next

            Return solicitudes
        End Function


        Public Function ActualizarEstadoDeElementos(solicitudes As List(Of SolicitudFormOutput)) As Boolean
            Dim sql As String = ""
            For Each s In solicitudes
                sql += $"UPDATE tbl_mantas t0 SET t0.estadoid = '{s.elemento.elementoEstado.id}' WHERE `codigo` = '{s.elemento.elementoCodigo}';{vbNewLine}"
            Next
            Dim db As IDatabase = New DatabaseMySQL
            Dim result = db.Get(sql)
            Return result
        End Function


        Public Sub GuardarInformeSolicitud(solicitudes As List(Of SolicitudFormOutput), codigoFuncionario As String)
            Dim model = New SolicitudesInformesModel


            For Each s In solicitudes
                model.solicitudCodigo = s.solicitudCodigo
                model.elementoCodigo = s.elemento.elementoCodigo
                model.elementoEstado = s.elemento.elementoEstado.id
                model.entregaCodigo = s.persona.id


                Dim table = model.ObtenerDatosParaGenerar(codigoFuncionario)
                If table.Rows.Count Then
                    Dim row = table.Rows(0)


                    model.solicitudCodigo = s.solicitudCodigo
                    model.solicitudFechaCreacion = s.fechaIngreso
                    model.solicitudEstado = "CERRADO"

                    model.empresaPersonaCodigo = Convert.ToString(row.Item("empresaPersonaCodigo"))
                    model.empresaNIT = Convert.ToString(row.Item("empresaNIT"))
                    model.empresaRazonSocial = Convert.ToString(row.Item("empresaRazonSocial"))
                    model.empresaDireccion = Convert.ToString(row.Item("empresaDireccion"))
                    model.empresaNombre = Convert.ToString(row.Item("empresaNombre"))
                    model.empresaCiudad = Convert.ToString(row.Item("empresaCiudad"))
                    model.empresaDepartamento = Convert.ToString(row.Item("empresaDepartamento"))
                    model.empresaPais = Convert.ToString(row.Item("empresaPais"))

                    model.responsableCodigo = Convert.ToString(row.Item("responsableCodigo"))
                    model.responsableDocumento = Convert.ToString(row.Item("responsableDocumento"))
                    model.responsableNombre = Convert.ToString(row.Item("responsableNombre"))
                    model.responsableCargo = Convert.ToString(row.Item("responsableCargo"))
                    model.responsableTelefono = Convert.ToString(row.Item("responsableTelefono"))
                    model.responsableCelular = Convert.ToString(row.Item("responsableCelular"))
                    model.responsableEmpresaCodigo = Convert.ToString(row.Item("responsableEmpresaCodigo"))
                    model.responsableEmail = Convert.ToString(row.Item("responsableEmail"))

                    model.entregaCodigo = Convert.ToString(row.Item("entregaCodigo"))
                    model.entregaDocumento = Convert.ToString(row.Item("entregaDocumento"))
                    model.entregaNombre = Convert.ToString(row.Item("entregaNombre"))
                    model.entregaCargo = Convert.ToString(row.Item("entregaCargo"))
                    model.entregaTelefono = Convert.ToString(row.Item("entregaTelefono"))
                    model.entregaCelular = Convert.ToString(row.Item("entregaCelular"))
                    model.entregaEmpresaCodigo = Convert.ToString(row.Item("entregaEmpresaCodigo"))
                    model.entregaEmail = Convert.ToString(row.Item("entregaEmail"))

                    model.elementoTipo = Convert.ToString(row.Item("elementoTipo"))
                    model.elementoCodigo = Convert.ToString(row.Item("elementoCodigo"))
                    model.elementoClase = Convert.ToString(row.Item("elementoClase"))
                    model.elementoTipoEPP = Convert.ToString(row.Item("elementoTipoEPP"))
                    model.elementoMarca = Convert.ToString(row.Item("elementoMarca"))
                    model.elementoLargo = Convert.ToString(row.Item("elementoLargo"))
                    model.elementoAncho = Convert.ToString(row.Item("elementoAncho"))
                    model.elementoSeparacion = Convert.ToString(row.Item("elementoSeparacion"))

                    model.elementoForma = Convert.ToString(row.Item("elementoForma"))
                    model.elementoEspesor = Convert.ToString(row.Item("elementoEspesor"))
                    model.elementoEstilo = Convert.ToString(row.Item("elementoEstilo"))
                    model.elementoElongacion = Convert.ToString(row.Item("elementoElongacion"))
                    model.elementoCalibre = Convert.ToString(row.Item("elementoCalibre"))

                    model.elementoEstado = Convert.ToString(row.Item("elementoEstado"))
                    model.laboratorioFuncionarioNombre = Convert.ToString(row.Item("laboratorioFuncionarioNombre"))
                    model.solicitudObservaciones = s.elemento.observaciones

                    'Guarda este informe en la tabla "tbl_solicitudes__informes_v1"
                    model.CreateAsync()
                End If
            Next
        End Sub


        Public Sub VisualizarInformes(solicitudes As List(Of EPP.Mantas.SolicitudFormOutput))
            ''Corrección de fechas en formato DateTime
            ''Carlos Sarria
            ''Diciembre 01 2023
            'Dim filein = Main.Routes.template.Solicitudes
            ''1. Pregunta si la plantilla tiene texto
            'If filein Is Nothing Then
            '    App.Toast($"El nombre de la plantilla está vacío.")
            '    Return
            'End If



            ''3. Pregunta si la plantilla existe en la ruta
            'If IO.File.Exists(filein) = False Then
            '    App.Toast($"No se encuentra la plantilla en {filein}")
            '    Return
            'End If 


            Dim fileIn = Main.Routes.template.SolicitudesGuantes.OpenCopyTo(Routes.FolderLocal)
            If IO.File.Exists(fileIn) = False Then
                App.Toast($"El nombre de la plantilla de Solicitudes está vacío")
                Return
            End If

            App.Toast(fileIn, Me)

            Dim sheet = ExcelModel.DATASHEETNAME
            Dim xapp As Excel.Application = New Excel.Application
            Dim workbook As Excel.Workbook = xapp.Workbooks.Open(fileIn)
            xapp.DisplayAlerts = False
            xapp.Visible = False

            Dim cantidadAdicinalGuantes As Integer = 0
            Dim cantidadAdicionalMangas As Integer = 0
            Dim cantidadAdicionalMantas As Integer = 0
            Dim cantidadAdicionalBotas As Integer = 0
            Dim cantidadAdicionalCobertores As Integer = 0


            Try
                For Each s In solicitudes
                    Dim modelSolicitudInforme = New SolicitudesInformesModel()
                    Dim row = modelSolicitudInforme.GetByField("solicitudCodigo", s.solicitudCodigo)


                    If Not row Is Nothing Then
                        Main.Notify.Show($"Generando el informe de solicitud {s.solicitudCodigo}...", App.AlertType.Success, 3000)

                        If Convert.ToString(row.Item("elementoTipo")) = "GUANTE" Then cantidadAdicinalGuantes += 1
                        If Convert.ToString(row.Item("elementoTipo")) = "MANGA" Then cantidadAdicionalMangas += 1
                        If Convert.ToString(row.Item("elementoTipo")) = "MANTA" Then cantidadAdicionalMantas += 1
                        If Convert.ToString(row.Item("elementoTipo")) = "BOTA" Then cantidadAdicionalBotas += 1
                        If Convert.ToString(row.Item("elementoTipo")) = "COBERTOR" Then cantidadAdicionalCobertores += 1


                        If s.solicitudCodigo <> Nothing Then
                            Dim fileout = $"{Main.Routes.folder.Informes}\{s.elemento.elementoCodigo}\{s.solicitudCodigo}.pdf"
                            Dim filetemp = $"{Routes.FolderLocal}\{s.solicitudCodigo}.pdf"
                            fileout.ToDirectory(s.fechaIngreso)

                            If File.Exists(fileout) = True Then
                                Process.Start(fileout)

                            Else
                                Me.GenerarExcelParaInformeSolicitud(
                                    xapp,
                                    workbook,
                                    fileIn,
                                    filetemp,
                                    row,
                                    s,
                                    modelSolicitudInforme,
                                    cantidadAdicinalGuantes,
                                    cantidadAdicionalMangas,
                                    cantidadAdicionalMantas,
                                    cantidadAdicionalBotas,
                                    cantidadAdicionalCobertores,
                                    1,
                                    1)
                                If File.Exists(filetemp) Then
                                    File.Copy(filetemp, fileout, True)
                                    File.Delete(filetemp)
                                    Process.Start(fileout)
                                End If
                            End If
                        End If


                        If s.tiempoEstimadoCodigo <> Nothing Then
                            Dim fileout = $"{Main.Routes.folder.Informes}\{s.elemento.elementoCodigo}\{s.tiempoEstimadoCodigo}.pdf"

                            If IO.File.Exists(fileout) = True Then
                                Process.Start(fileout)
                            Else
                                fileout.ToDirectory(s.fechaIngreso)
                                Me.GenerarExcelParaInformeSolicitud(
                                    xapp,
                                    workbook,
                                    fileIn,
                                    fileout,
                                    row,
                                    s,
                                    modelSolicitudInforme,
                                    cantidadAdicinalGuantes,
                                    cantidadAdicionalMangas,
                                    cantidadAdicionalMantas,
                                    cantidadAdicionalBotas,
                                    cantidadAdicionalCobertores,
                                    2,
                                    2)

                            End If
                        End If


                        If s.tiempoEstimadoCodigo <> Nothing Then
                            Dim fileout = $"{Main.Routes.folder.Informes}\{s.elemento.elementoCodigo}\{s.tiempoEstimadoCodigo.Replace("EPP", "LAB")}.pdf"
                            fileout.ToDirectory(s.fechaIngreso)

                            If IO.File.Exists(fileout) = True Then
                                Process.Start(fileout)
                            Else
                                Me.GenerarExcelParaInformeSolicitud(
                                    xapp,
                                    workbook,
                                    fileIn,
                                    fileout,
                                    row,
                                    s,
                                    modelSolicitudInforme,
                                    cantidadAdicinalGuantes,
                                    cantidadAdicionalMangas,
                                    cantidadAdicionalMantas,
                                    cantidadAdicionalBotas,
                                    cantidadAdicionalCobertores,
                                    3,
                                    3)
                            End If
                        End If


                        If s.tiempoEstimadoCodigo <> Nothing Then
                            Dim fileout = $"{Main.Routes.folder.Informes}\{s.elemento.elementoCodigo}\{s.tiempoEstimadoCodigo.Replace("EPP", "DAT")}.pdf"
                            fileout.ToDirectory(s.fechaIngreso)
                            Me.GenerarExcelParaInformeSolicitud(
                                xapp,
                                workbook,
                                fileIn,
                                fileout,
                                row,
                                s,
                                modelSolicitudInforme,
                                cantidadAdicinalGuantes,
                                cantidadAdicionalMangas,
                                cantidadAdicionalMantas,
                                cantidadAdicionalBotas,
                                cantidadAdicionalCobertores,
                                4,
                                4)
                        End If
                    Else
                        App.Toast($"No se pudo encontrar el informe de solicitud {Chr(34)}{s.solicitudCodigo}{Chr(34)}")
                    End If
                Next

            Catch ex As Exception
                App.Toast(ex, Me)

            End Try


            workbook.Close(False)
            xapp.Quit()
            Marshal.ReleaseComObject(workbook)
            Marshal.ReleaseComObject(xapp)
            workbook = Nothing
            xapp = Nothing

            MemoryManager.Flush()
        End Sub



        'Modificcación para generar informe de solicitud con formato correcto: 29/01/2024
        Private Sub GenerarExcelParaInformeSolicitud(
                                                xapp As Excel.Application,
                                                workbook As Excel.Workbook,
                                                filein As String,
                                                fileout As String,
                                                row As DataRow,
                                                s As SolicitudFormOutput,
                                                modelSolicitudInforme As SolicitudesInformesModel,
                                                cantidadAdicinalGuantes As Integer,
                                                cantidadAdicionalManga As Integer,
                                                cantidadAdicionalMantas As Integer,
                                                cantidadAdicionalBotas As Integer,
                                                cantidadAdicionalCobertores As Integer,
                                                fromPage As Integer,
                                                toPage As Integer
                                                )
            Dim sheet = ExcelModel.DATASHEETNAME

            '1. Copia los valores en celda correspondiente
            xapp.Sheets(sheet).Range("C2").Value2 = Convert.ToString(row.Item("solicitudCodigo"))
            xapp.Sheets(sheet).Range("C3").Value2 = Convert.ToDateTime(row.Item("solicitudFechaCreacion"))
            xapp.Sheets(sheet).Range("C4").Value2 = Convert.ToString(row.Item("empresaPersonaCodigo"))
            xapp.Sheets(sheet).Range("C5").Value2 = Convert.ToString(row.Item("empresaNIT"))
            xapp.Sheets(sheet).Range("C6").Value2 = Convert.ToString(row.Item("empresaRazonSocial"))
            xapp.Sheets(sheet).Range("C7").Value2 = Convert.ToString(row.Item("empresaDireccion"))
            xapp.Sheets(sheet).Range("C8").Value2 = Convert.ToString(row.Item("empresaNombre"))
            xapp.Sheets(sheet).Range("C9").Value2 = Convert.ToString(row.Item("empresaCiudad"))
            xapp.Sheets(sheet).Range("C10").Value2 = Convert.ToString(row.Item("empresaDepartamento"))
            xapp.Sheets(sheet).Range("C11").Value2 = Convert.ToString(row.Item("empresaPais"))
            xapp.Sheets(sheet).Range("C12").Value2 = Convert.ToString(row.Item("responsableCodigo"))
            xapp.Sheets(sheet).Range("C13").Value2 = Convert.ToString(row.Item("responsableDocumento"))
            xapp.Sheets(sheet).Range("C14").Value2 = Convert.ToString(row.Item("responsableNombre"))
            xapp.Sheets(sheet).Range("C15").Value2 = Convert.ToString(row.Item("responsableCargo"))
            xapp.Sheets(sheet).Range("C16").Value2 = Convert.ToString(row.Item("responsableTelefono"))
            xapp.Sheets(sheet).Range("C17").Value2 = Convert.ToString(row.Item("responsableCelular"))
            xapp.Sheets(sheet).Range("C18").Value2 = Convert.ToString(row.Item("responsableEmpresaCodigo"))
            xapp.Sheets(sheet).Range("C19").Value2 = Convert.ToString(row.Item("responsableEmail"))
            xapp.Sheets(sheet).Range("C20").Value2 = Convert.ToString(row.Item("entregaCodigo"))
            xapp.Sheets(sheet).Range("C21").Value2 = Convert.ToString(row.Item("entregaDocumento"))
            xapp.Sheets(sheet).Range("C22").Value2 = Convert.ToString(row.Item("entregaNombre"))
            xapp.Sheets(sheet).Range("C23").Value2 = Convert.ToString(row.Item("entregaCargo"))
            xapp.Sheets(sheet).Range("C24").Value2 = Convert.ToString(row.Item("entregaTelefono"))
            xapp.Sheets(sheet).Range("C25").Value2 = Convert.ToString(row.Item("entregaCelular"))
            xapp.Sheets(sheet).Range("C26").Value2 = Convert.ToString(row.Item("entregaEmpresaCodigo"))
            xapp.Sheets(sheet).Range("C27").Value2 = Convert.ToString(row.Item("entregaEmail"))
            xapp.Sheets(sheet).Range("C28").Value2 = Convert.ToString(row.Item("elementoTipo"))
            xapp.Sheets(sheet).Range("C29").Value2 = Convert.ToString(row.Item("elementoCodigo"))
            xapp.Sheets(sheet).Range("C30").Value2 = Convert.ToString(row.Item("elementoClase"))
            xapp.Sheets(sheet).Range("C31").Value2 = Convert.ToString(row.Item("elementoTipoEPP"))
            xapp.Sheets(sheet).Range("C32").Value2 = Convert.ToString(row.Item("elementoMarca"))
            xapp.Sheets(sheet).Range("C33").Value2 = Convert.ToString(row.Item("elementoLargo"))
            xapp.Sheets(sheet).Range("C34").Value2 = Convert.ToString(row.Item("elementoAncho"))
            xapp.Sheets(sheet).Range("C35").Value2 = Convert.ToString(row.Item("elementoSeparacion"))

            xapp.Sheets(sheet).Range("C36").Value2 = Convert.ToString(row.Item("elementoForma"))
            xapp.Sheets(sheet).Range("C37").Value2 = Convert.ToString(row.Item("elementoEspesor"))
            xapp.Sheets(sheet).Range("C38").Value2 = Convert.ToString(row.Item("elementoEstilo"))
            xapp.Sheets(sheet).Range("C39").Value2 = Convert.ToString(row.Item("elementoElongacion"))
            xapp.Sheets(sheet).Range("C40").Value2 = Convert.ToString(row.Item("elementoCalibre"))


            xapp.Sheets(sheet).Range("C41").Value2 = Convert.ToString(row.Item("elementoEstado"))
            xapp.Sheets(sheet).Range("C42").Value2 = Convert.ToString(row.Item("laboratorioFuncionarioNombre"))
            xapp.Sheets(sheet).Range("C43").Value2 = Convert.ToString(row.Item("solicitudObservaciones"))
            xapp.Sheets(sheet).Range("C44").Value2 = s.cantidadGuantes
            xapp.Sheets(sheet).Range("C45").Value2 = s.cantidadMangas
            xapp.Sheets(sheet).Range("C46").Value2 = s.cantidadMantas
            xapp.Sheets(sheet).Range("C47").Value2 = modelSolicitudInforme.EnsayosGuantesPendientes() + cantidadAdicinalGuantes
            xapp.Sheets(sheet).Range("C48").Value2 = modelSolicitudInforme.EnsayosMangasPendientes() + cantidadAdicionalManga
            xapp.Sheets(sheet).Range("C49").Value2 = modelSolicitudInforme.EnsayosMangasPendientes() + cantidadAdicionalMantas
            xapp.Sheets(sheet).Range("C50").Value2 = modelSolicitudInforme.EnsayosBotasPendientes() + cantidadAdicionalBotas
            xapp.Sheets(sheet).Range("C51").Value2 = modelSolicitudInforme.EnsayosCobertoresPendientes() + cantidadAdicionalCobertores




            '2. Exportar formato
            If IO.File.Exists(fileout) Then IO.File.Delete(fileout)
            workbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, fileout, Excel.XlFixedFormatQuality.xlQualityStandard, True, False, fromPage, toPage, True)
        End Sub



        Private Sub ObtenerTodosEstadosDeElementos()
            Me.estados = New List(Of ElementoEstadoSolicitud)
            Dim estado = New GuantesEstadosModel()
            Dim table = estado.ReadAsync()


            For Each row As DataRow In table.Rows
                Dim e = New ElementoEstadoSolicitud

                e.id = Convert.ToString(row.Item("id"))
                e.name = Convert.ToString(row.Item("name"))
                Me.estados.Add(e)
            Next
        End Sub



        Private Sub ObtenerTodosPersonas()
            Me.personas = New List(Of PersonaSolicitud)
            Dim model = New PersonasModel
            'Dim table = model.ReadAsync()


            'For Each row In table.Rows
            '    Dim persona As New PersonaSolicitud
            '    Dim nombres = Convert.ToString(row.Item("nombres"))
            '    Dim apellidos = Convert.ToString(row.Item("apellidos"))

            '    persona.id = Convert.ToString(row.Item("id"))
            '    persona.codigo = Convert.ToString(row.Item("codigo"))
            '    persona.nombreCompleto = $"{nombres} {apellidos}"
            '    persona.empresaNombre = Convert.ToString(row.Item("empresaid"))

            '    Me.personas.Add(persona)
            'Next
        End Sub



    End Class



End Namespace

