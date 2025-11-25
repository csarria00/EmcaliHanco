Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Threading.Tasks
Imports IGT.Equipos.Core
Imports Microsoft.Office.Interop.Excel
Imports MySql.Data.MySqlClient
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class EnsayosInformeModel
    Private ReadOnly _ensayoId As Integer
    Private _informeData As System.Data.DataTable
    Private _jsonStructure As JObject

    ' Propiedades públicas
    Public Property PdfFilePath As String
    Public Property ExcelFilePath As String
    Public Property JsonFilePath As String
    Public Property ErrorMessage As String
    Public Property Success As Boolean

    ' Propiedades del informe (comenzando con mayúscula como solicitas)
    Public Property InformeCodigo As String
    Public Property InformeFechaExpedicion As DateTime
    Public Property SolicitudCodigo As String
    Public Property InformeAprobacion As String
    Public Property SolicitudFechaIngreso As DateTime

    ' Personas responsable
    Public Property ResponsableCodigo As String
    Public Property ResponsableNombre As String
    Public Property ResponsableDocumento As String
    Public Property ResponsableEmail As String
    Public Property ResponsableTelefono As String
    Public Property ResponsableCelular As String

    ' Empresa
    Public Property EmpresaRazonSocial As String
    Public Property EmpresaNIT As String
    Public Property EmpresaDepartamento As String
    Public Property EmpresaDireccion As String
    Public Property EmpresaNombre As String
    Public Property EmpresaTelefono As String
    Public Property EmpresaCiudad As String
    Public Property EmpresaPais As String

    ' Elemento EPP
    Public Property ElementoCodigo As String
    Public Property ElementoClase As String
    Public Property ElementoLongitud As String
    Public Property ElementoMarca As String
    Public Property ElementoLote As String
    Public Property ElementoTipo As String
    Public Property ElementoTension As String
    Public Property ElementoAtributoEspecifico As String

    ' Ensayo
    Public Property EnsayoCodigo As String
    Public Property EnsayoFecha As DateTime
    Public Property EnsayoTm As String
    Public Property EnsayoTsd As String
    Public Property EnsayoHm As String
    Public Property EnsayoHsd As String
    Public Property EnsayoTensionAplicada As String
    Public Property EnsayoDuracion As String
    Public Property EnsayoCorrienteLimite As String
    Public Property EnsayoNodoA As String
    Public Property EnsayoIsda As String
    Public Property EnsayoIma As String
    Public Property EnsayoResultdoA As String
    Public Property EnsayoObservacionA As String
    Public Property EnsayoNodoB As String
    Public Property EnsayoIsdb As String
    Public Property EnsayoImb As String
    Public Property EnsayoResultdoB As String
    Public Property EnsayoObservacionB As String
    Public Property EnsayoTensionLimite As String

    ' Funcionarios
    Public Property FuncionarioRealiza As String
    Public Property FuncionarioAprueba As String

    ' Comentarios
    Public Property ComentarioGeneral As String
    Public Property ComentarioAdicional As String
    Public Property ComentarioSolicitud As String

    Public Sub New(ensayoId As Integer)
        _ensayoId = ensayoId
    End Sub

    Public Async Function GenerarInformeCompletoAsync(Optional fromPage As Integer = 1, Optional toPage As Integer = 1) As Task(Of Boolean)
        Dim tempExcelPath As String = ""

        Try
            ' Paso 1: Obtener datos de la base de datos
            If Not Await ObtenerDatosInformeAsync() Then
                ErrorMessage = "No se pudieron obtener los datos del informe desde la base de datos."
                Return False
            End If

            ' Paso 2: Mapear datos a propiedades
            If Not MapearDatosAPropiedades() Then
                ErrorMessage = "Error al mapear los datos a las propiedades del informe."
                Return False
            End If


            Success = True
            Return True

            ' Paso 5: Crear copia temporal del Excel en Mis Documentos
            tempExcelPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), $"temp_ensayo_{Guid.NewGuid().ToString("N")}.xlsx")

            Try
                ' Usar la plantilla de ensayos (debes configurar esta ruta en Routes)
                File.Copy(Routes.Instance.Template.Incertidumbres, tempExcelPath, True)
            Catch ex As Exception
                ErrorMessage = $"Error al copiar la plantilla Excel: {ex.Message}"
                Return False
            End Try

            ' Paso 6: Generar archivo Excel con los datos
            If Not Await GenerarExcelAsync(tempExcelPath) Then
                ErrorMessage = "Error al generar el archivo Excel: " & ErrorMessage
                Return False
            End If

            ' Paso 7: Generar PDF en la ubicación especificada
            If Not Await GenerarPdfAsync(tempExcelPath, fromPage, toPage) Then
                ErrorMessage = "Error al generar el archivo PDF: " & ErrorMessage
                Return False
            End If

            Success = True
            Return True

        Catch ex As Exception
            ErrorMessage = $"Error inesperado al generar el informe: {ex.Message}"
            Return False
        Finally
            ' Limpiar archivos temporales
            If Not String.IsNullOrEmpty(tempExcelPath) AndAlso File.Exists(tempExcelPath) Then
                Try
                    File.Delete(tempExcelPath)
                Catch ex As Exception
                    ' No hacemos nada si falla el borrado
                End Try
            End If
        End Try
    End Function

    Private Async Function ObtenerDatosInformeAsync() As Task(Of Boolean)
        Dim db As New DatabaseMySQL()

        ' Consulta compleja para obtener todos los datos del ensayo y sus relaciones
        Dim query = $"
            SELECT 
                e.id AS EnsayoId,
                e.codigo AS EnsayoCodigo,
                e.fcreated AS EnsayoFecha,
                e.tension_aplicada AS TensionAplicada,
                e.duracion AS Duracion,
                e.corriente_limite AS CorrienteLimite,
                e.tension_limite AS TensionLimite,
                e.na AS NodoA,
                e.Ima AS Ima,
                e.Isda AS Isda,
                e.Ra AS ResultadoA,
                e.Oa AS ObservacionA,
                e.nb AS NodoB,
                e.Imb AS Imb,
                e.Isdb AS Isdb,
                e.Rb AS ResultadoB,
                e.Ob AS ObservacionB,
                e.Vm AS Vm,
                e.Vsd AS Vsd,
                e.Tm AS Tm,
                e.Tsd AS Tsd,
                e.Hm AS Hm,
                e.Hsd AS Hsd,
                e.comentario AS ComentarioEnsayo,
                
                s.id AS SolicitudId,
                s.codigo AS SolicitudCodigo,
                s.ingreso AS SolicitudFechaIngreso,
                s.comentario AS ComentarioSolicitud,
                
                el.id AS ElementoId,
                el.codigo AS ElementoCodigo,
                el.lote AS ElementoLote,
                
                te.nombre AS ElementoTipo,
                n.clase AS ElementoClase,
                n.tension AS ElementoTension,
                m.nombre AS ElementoMarca,
                
                emp.id AS EmpresaId,
                emp.empresa AS EmpresaNombre,
                emp.razonsocial AS EmpresaRazonSocial,
                emp.nit AS EmpresaNIT,
                emp.direccion AS EmpresaDireccion,
                emp.ciudad AS EmpresaCiudad,
                emp.departamento AS EmpresaDepartamento,
                emp.pais AS EmpresaPais,
                emp.telefono AS EmpresaTelefono,
                
                resp.id AS ResponsableId,
                resp.codigo AS ResponsableCodigo,
                resp.nombres AS ResponsableNombres,
                resp.apellidos AS ResponsableApellidos,
                resp.nidentificacion AS ResponsableDocumento,
                resp.email AS ResponsableEmail,
                resp.telefono AS ResponsableTelefono,
                resp.celular AS ResponsableCelular,
                
                func.id AS FuncionarioId,
                func.codigo AS FuncionarioCodigo,
                CONCAT(func.nombres, ' ', func.apellidos) AS FuncionarioNombre,
                
                -- Atributos específicos del elemento
                (SELECT ae.valor FROM tbl_atributos_elemento ae 
                 JOIN tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id 
                 WHERE ae.elemento_id = el.id AND ta.nombre = 'longitud' LIMIT 1) AS ElementoLongitud,
                 
                (SELECT ae.valor FROM tbl_atributos_elemento ae 
                 JOIN tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id 
                 WHERE ae.elemento_id = el.id AND ta.nombre = 'largo' LIMIT 1) AS ElementoLargo,
                 
                (SELECT ae.valor FROM tbl_atributos_elemento ae 
                 JOIN tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id 
                 WHERE ae.elemento_id = el.id AND ta.nombre = 'ancho' LIMIT 1) AS ElementoAncho,
                 
                (SELECT ae.valor FROM tbl_atributos_elemento ae 
                 JOIN tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id 
                 WHERE ae.elemento_id = el.id AND ta.nombre = 'talla' LIMIT 1) AS ElementoTalla,
                 
                (SELECT ae.valor FROM tbl_atributos_elemento ae 
                 JOIN tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id 
                 WHERE ae.elemento_id = el.id AND ta.nombre = 'diametro' LIMIT 1) AS ElementoDiametro

            FROM tbl_ensayos e
            LEFT JOIN tbl_solicitudes s ON e.solicitud_id = s.id
            LEFT JOIN tbl_elementos el ON e.elemento_id = el.id
            LEFT JOIN tbl_tipos_elemento te ON el.tipo_elemento_id = te.id
            LEFT JOIN tbl_normas n ON el.norma_id = n.id
            LEFT JOIN tbl_marcas m ON el.marca_id = m.id
            LEFT JOIN tbl_empresas emp ON el.empresa_id = emp.id
            LEFT JOIN tbl_personas resp ON el.responsable_id = resp.id
            LEFT JOIN tbl_personas func ON s.funcionario_id = func.id
            WHERE e.id = {_ensayoId} AND e.active = 1"

        If Await Task.Run(Function() db.Get(query)) Then
            _informeData = db.Data()
            Return _informeData.Rows.Count > 0
        End If

        Return False
    End Function

    Private Function MapearDatosAPropiedades() As Boolean
        Try
            If _informeData Is Nothing OrElse _informeData.Rows.Count = 0 Then
                Return False
            End If

            Dim row = _informeData.Rows(0)

            ' Informe
            InformeCodigo = GetSafeString(row, "EnsayoCodigo").Replace("DEG", "EPR")
            InformeFechaExpedicion = DateTime.Now
            SolicitudCodigo = GetSafeString(row, "SolicitudCodigo")
            InformeAprobacion = "NO APROBADO"
            SolicitudFechaIngreso = GetSafeDateTime(row, "SolicitudFechaIngreso")

            ' Responsable
            ResponsableCodigo = GetSafeString(row, "ResponsableCodigo")
            ResponsableNombre = GetSafeString(row, "ResponsableNombres") & " " & GetSafeString(row, "ResponsableApellidos")
            ResponsableDocumento = GetSafeString(row, "ResponsableDocumento")
            ResponsableEmail = GetSafeString(row, "ResponsableEmail")
            ResponsableTelefono = GetSafeString(row, "ResponsableTelefono")
            ResponsableCelular = GetSafeString(row, "ResponsableCelular")

            ' Empresa
            EmpresaRazonSocial = GetSafeString(row, "EmpresaRazonSocial")
            EmpresaNIT = GetSafeString(row, "EmpresaNIT")
            EmpresaDepartamento = GetSafeString(row, "EmpresaDepartamento")
            EmpresaDireccion = GetSafeString(row, "EmpresaDireccion")
            EmpresaNombre = GetSafeString(row, "EmpresaNombre")
            EmpresaTelefono = GetSafeString(row, "EmpresaTelefono")
            EmpresaCiudad = GetSafeString(row, "EmpresaCiudad")
            EmpresaPais = GetSafeString(row, "EmpresaPais")

            ' Elemento EPP
            ElementoCodigo = GetSafeString(row, "ElementoCodigo")
            ElementoClase = GetSafeString(row, "ElementoClase")
            ElementoMarca = GetSafeString(row, "ElementoMarca")
            ElementoLote = GetSafeString(row, "ElementoLote")
            ElementoTipo = GetSafeString(row, "ElementoTipo")
            ElementoTension = GetSafeString(row, "ElementoTension")

            ' Determinar atributo específico según tipo de elemento
            ElementoLongitud = ObtenerAtributoEspecifico(row)
            ElementoAtributoEspecifico = ElementoLongitud ' Para compatibilidad

            ' Ensayo
            EnsayoCodigo = GetSafeString(row, "EnsayoCodigo")
            EnsayoFecha = GetSafeDateTime(row, "EnsayoFecha")
            EnsayoTm = GetSafeDecimal(row, "Tm").ToString("F2")
            EnsayoTsd = GetSafeDecimal(row, "Tsd").ToString("F2")
            EnsayoHm = GetSafeDecimal(row, "Hm").ToString("F2")
            EnsayoHsd = GetSafeDecimal(row, "Hsd").ToString("F2")
            EnsayoTensionAplicada = GetSafeDecimal(row, "TensionAplicada").ToString("F2")
            EnsayoDuracion = GetSafeInteger(row, "Duracion").ToString()
            EnsayoCorrienteLimite = GetSafeDecimal(row, "CorrienteLimite").ToString("F2")
            EnsayoNodoA = GetSafeInteger(row, "NodoA").ToString()
            EnsayoIsda = GetSafeDecimal(row, "Isda").ToString("F2")
            EnsayoIma = GetSafeDecimal(row, "Ima").ToString("F2")
            EnsayoResultdoA = GetSafeString(row, "ResultadoA")
            EnsayoObservacionA = GetSafeString(row, "ObservacionA")
            EnsayoNodoB = GetSafeInteger(row, "NodoB").ToString()
            EnsayoIsdb = GetSafeDecimal(row, "Isdb").ToString("F2")
            EnsayoImb = GetSafeDecimal(row, "Imb").ToString("F2")
            EnsayoResultdoB = GetSafeString(row, "ResultadoB")
            EnsayoObservacionB = GetSafeString(row, "ObservacionB")
            EnsayoTensionLimite = GetSafeDecimal(row, "TensionLimite").ToString("F2")

            ' Funcionarios
            FuncionarioRealiza = SessionManager.CurrentSession.PersonaCodigo
            FuncionarioAprueba = "" ' Por defecto

            ' Comentarios
            ComentarioGeneral = GetSafeString(row, "ComentarioEnsayo")
            ComentarioAdicional = ""
            ComentarioSolicitud = GetSafeString(row, "ComentarioSolicitud")

            Return True

        Catch ex As Exception
            ErrorMessage = $"Error en mapeo de datos: {ex.Message}"
            Return False
        End Try
    End Function

    Private Function ObtenerAtributoEspecifico(row As System.Data.DataRow) As String
        Dim tipoElemento = GetSafeString(row, "ElementoTipo").ToUpper()

        Select Case tipoElemento
            Case "GUANTES"
                Return GetSafeString(row, "ElementoLongitud") & " mm"
            Case "BOTAS"
                Return "Talla " & GetSafeString(row, "ElementoTalla")
            Case "MANTAS"
                Dim largo = GetSafeString(row, "ElementoLargo")
                Dim ancho = GetSafeString(row, "ElementoAncho")
                Return $"{largo} x {ancho} mm"
            Case "COBERTORES"
                Dim diametro = GetSafeString(row, "ElementoDiametro")
                Dim longitud = GetSafeString(row, "ElementoLongitud")
                Return $"{diametro} x {longitud} mm"
            Case Else
                Return GetSafeString(row, "ElementoLongitud")
        End Select
    End Function

    Private Async Function GenerarExcelAsync(tempExcelPath As String) As Task(Of Boolean)
        Dim excelApp As Application = Nothing
        Dim workbook As Workbook = Nothing
        Dim worksheet As Worksheet = Nothing

        Try
            ' Inicializar Excel
            excelApp = New Application()
            excelApp.Visible = False
            excelApp.DisplayAlerts = False

            ' Abrir el archivo Excel temporal
            workbook = excelApp.Workbooks.Open(tempExcelPath)
            worksheet = TryCast(workbook.Sheets("Datos"), Worksheet) ' Ajustar nombre de hoja según plantilla

            If worksheet Is Nothing Then
                worksheet = TryCast(workbook.Sheets(1), Worksheet) ' Usar primera hoja por defecto
            End If

            If worksheet Is Nothing Then
                ErrorMessage = "No se encontró una hoja válida en la plantilla."
                Return False
            End If

            ' Mapear datos a celdas específicas (ajustar según tu plantilla Excel)
            ' Este mapeo debe ser personalizado según la estructura de tu plantilla
            MapearDatosAExcel(worksheet)

            ' Guardar el archivo Excel temporal con los cambios
            workbook.Save()

            ' Establecer la ruta del Excel temporal
            ExcelFilePath = tempExcelPath

            Return True

        Catch ex As Exception
            ErrorMessage = $"Error al generar Excel: {ex.Message}"
            Return False
        Finally
            ' Liberar recursos COM
            If worksheet IsNot Nothing Then Marshal.ReleaseComObject(worksheet)
            If workbook IsNot Nothing Then
                workbook.Close(False)
                Marshal.ReleaseComObject(workbook)
            End If
            If excelApp IsNot Nothing Then
                excelApp.Quit()
                Marshal.ReleaseComObject(excelApp)
            End If

            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Function

    Private Sub MapearDatosAExcel(worksheet As Worksheet)
        ' Este método debe ser personalizado según la estructura exacta de tu plantilla Excel
        ' Aquí un ejemplo genérico - debes ajustar las referencias de celdas

        ' Informe
        worksheet.Range("B2").Value = InformeCodigo
        worksheet.Range("B3").Value = InformeFechaExpedicion.ToString("dd/MM/yyyy")
        worksheet.Range("B4").Value = SolicitudCodigo
        worksheet.Range("B5").Value = InformeAprobacion

        ' Responsable
        worksheet.Range("B8").Value = ResponsableCodigo
        worksheet.Range("B9").Value = ResponsableNombre
        worksheet.Range("B10").Value = ResponsableDocumento
        worksheet.Range("B11").Value = ResponsableEmail
        worksheet.Range("B12").Value = ResponsableTelefono
        worksheet.Range("B13").Value = ResponsableCelular

        ' Empresa
        worksheet.Range("B16").Value = EmpresaRazonSocial
        worksheet.Range("B17").Value = EmpresaNIT
        ' ... continuar con el mapeo según tu plantilla
    End Sub

    Private Async Function GenerarPdfAsync(tempExcelPath As String, fromPage As Integer, toPage As Integer) As Task(Of Boolean)
        Dim excelApp As Application = Nothing
        Dim workbook As Workbook = Nothing

        Try
            ' Crear la carpeta destino si no existe
            Dim pdfFolder = Path.Combine(Routes.Instance.Folder.Informes, "Ensayos")
            If Not Directory.Exists(pdfFolder) Then
                Directory.CreateDirectory(pdfFolder)
            End If

            ' Establecer ruta del PDF
            PdfFilePath = Path.Combine(pdfFolder, $"{EnsayoCodigo}.pdf")

            ' Inicializar Excel
            excelApp = New Application()
            excelApp.Visible = False
            excelApp.DisplayAlerts = False

            ' Abrir el archivo Excel temporal
            workbook = excelApp.Workbooks.Open(tempExcelPath)

            ' Generar PDF
            workbook.ExportAsFixedFormat(
                XlFixedFormatType.xlTypePDF,
                PdfFilePath,
                XlFixedFormatQuality.xlQualityStandard,
                True,
                False,
                fromPage,
                toPage,
                False)

            Return True

        Catch ex As Exception
            ErrorMessage = $"Error al generar PDF: {ex.Message}"
            Return False
        Finally
            ' Liberar recursos COM
            If workbook IsNot Nothing Then
                workbook.Close(False)
                Marshal.ReleaseComObject(workbook)
            End If
            If excelApp IsNot Nothing Then
                excelApp.Quit()
                Marshal.ReleaseComObject(excelApp)
            End If

            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Function

    ' Métodos auxiliares para manejo seguro de datos
    Private Function GetSafeString(row As System.Data.DataRow, columnName As String) As String
        Try
            If row.IsNull(columnName) Then Return String.Empty
            Return row(columnName).ToString()
        Catch
            Return String.Empty
        End Try
    End Function

    Private Function GetSafeDecimal(row As System.Data.DataRow, columnName As String) As Decimal
        Try
            If row.IsNull(columnName) Then Return 0D
            Return Convert.ToDecimal(row(columnName))
        Catch
            Return 0D
        End Try
    End Function

    Private Function GetSafeInteger(row As System.Data.DataRow, columnName As String) As Integer
        Try
            If row.IsNull(columnName) Then Return 0
            Return Convert.ToInt32(row(columnName))
        Catch
            Return 0
        End Try
    End Function

    Private Function GetSafeDateTime(row As System.Data.DataRow, columnName As String) As DateTime
        Try
            If row.IsNull(columnName) Then Return DateTime.MinValue
            Return Convert.ToDateTime(row(columnName))
        Catch
            Return DateTime.MinValue
        End Try
    End Function

    ' También implemento ToString() siguiendo el mismo patrón
    Public Overrides Function ToString() As String
        Dim sb As New StringBuilder()

        sb.AppendLine("=== MODELO DE INFORME DE ENSAYO ===")
        sb.AppendLine()

        sb.AppendLine("INFORME:")
        sb.AppendLine($"  Código: {InformeCodigo}")
        sb.AppendLine($"  Fecha Expedición: {InformeFechaExpedicion:yyyy-MM-dd HH:mm:ss}")
        sb.AppendLine($"  Solicitud Código: {SolicitudCodigo}")
        sb.AppendLine($"  Aprobación: {InformeAprobacion}")
        sb.AppendLine($"  Fecha Ingreso: {SolicitudFechaIngreso:yyyy-MM-dd HH:mm:ss}")
        sb.AppendLine()

        sb.AppendLine("RESPONSABLE:")
        sb.AppendLine($"  Código: {ResponsableCodigo}")
        sb.AppendLine($"  Nombre: {ResponsableNombre}")
        sb.AppendLine($"  Documento: {ResponsableDocumento}")
        sb.AppendLine($"  Email: {ResponsableEmail}")
        sb.AppendLine($"  Teléfono: {ResponsableTelefono}")
        sb.AppendLine($"  Celular: {ResponsableCelular}")
        sb.AppendLine()

        sb.AppendLine("EMPRESA:")
        sb.AppendLine($"  Razón Social: {EmpresaRazonSocial}")
        sb.AppendLine($"  NIT: {EmpresaNIT}")
        sb.AppendLine($"  Departamento: {EmpresaDepartamento}")
        sb.AppendLine($"  Dirección: {EmpresaDireccion}")
        sb.AppendLine($"  Nombre: {EmpresaNombre}")
        sb.AppendLine($"  Teléfono: {EmpresaTelefono}")
        sb.AppendLine($"  Ciudad: {EmpresaCiudad}")
        sb.AppendLine($"  País: {EmpresaPais}")
        sb.AppendLine()

        sb.AppendLine("ELEMENTO EPP:")
        sb.AppendLine($"  Código: {ElementoCodigo}")
        sb.AppendLine($"  Clase: {ElementoClase}")
        sb.AppendLine($"  Longitud: {ElementoLongitud}")
        sb.AppendLine($"  Marca: {ElementoMarca}")
        sb.AppendLine($"  Lote: {ElementoLote}")
        sb.AppendLine($"  Tipo: {ElementoTipo}")
        sb.AppendLine($"  Tensión: {ElementoTension}")
        sb.AppendLine($"  Atributo Específico: {ElementoAtributoEspecifico}")
        sb.AppendLine()

        sb.AppendLine("ENSAYO:")
        sb.AppendLine($"  Código: {EnsayoCodigo}")
        sb.AppendLine($"  Fecha: {EnsayoFecha:yyyy-MM-dd HH:mm:ss}")
        sb.AppendLine($"  Tm: {EnsayoTm}")
        sb.AppendLine($"  Tsd: {EnsayoTsd}")
        sb.AppendLine($"  Hm: {EnsayoHm}")
        sb.AppendLine($"  Hsd: {EnsayoHsd}")
        sb.AppendLine($"  Tensión Aplicada: {EnsayoTensionAplicada}")
        sb.AppendLine($"  Duración: {EnsayoDuracion}")
        sb.AppendLine($"  Corriente Límite: {EnsayoCorrienteLimite}")
        sb.AppendLine($"  Tensión Límite: {EnsayoTensionLimite}")
        sb.AppendLine()

        sb.AppendLine("NODO A:")
        sb.AppendLine($"  Número: {EnsayoNodoA}")
        sb.AppendLine($"  Ima: {EnsayoIma}")
        sb.AppendLine($"  Isda: {EnsayoIsda}")
        sb.AppendLine($"  Resultado: {EnsayoResultdoA}")
        sb.AppendLine($"  Observación: {EnsayoObservacionA}")
        sb.AppendLine()

        If Not String.IsNullOrEmpty(EnsayoNodoB) AndAlso EnsayoNodoB <> "0" Then
            sb.AppendLine("NODO B:")
            sb.AppendLine($"  Número: {EnsayoNodoB}")
            sb.AppendLine($"  Imb: {EnsayoImb}")
            sb.AppendLine($"  Isdb: {EnsayoIsdb}")
            sb.AppendLine($"  Resultado: {EnsayoResultdoB}")
            sb.AppendLine($"  Observación: {EnsayoObservacionB}")
            sb.AppendLine()
        End If

        sb.AppendLine("FUNCIONARIOS:")
        sb.AppendLine($"  Realiza: {FuncionarioRealiza}")
        sb.AppendLine($"  Aprueba: {FuncionarioAprueba}")
        sb.AppendLine()

        sb.AppendLine("COMENTARIOS:")
        sb.AppendLine($"  General: {ComentarioGeneral}")
        sb.AppendLine($"  Adicional: {ComentarioAdicional}")
        sb.AppendLine($"  Solicitud: {ComentarioSolicitud}")
        sb.AppendLine()

        sb.AppendLine("ARCHIVOS:")
        sb.AppendLine($"  PDF: {PdfFilePath}")
        sb.AppendLine($"  Excel: {ExcelFilePath}")
        sb.AppendLine($"  JSON: {JsonFilePath}")
        sb.AppendLine($"  Success: {Success}")
        If Not String.IsNullOrEmpty(ErrorMessage) Then
            sb.AppendLine($"  Error: {ErrorMessage}")
        End If

        Return sb.ToString()
    End Function

    ' Función ToJson siguiendo el patrón exacto de HancoDomain
    Public Function ToJson() As String
        Dim culture As CultureInfo = CultureInfo.InvariantCulture
        Dim sb As New StringBuilder()

        sb.Append("{")

        ' Sección INFORME
        sb.Append($"""Informe"": {{")
        sb.Append($"""Codigo"": ""{EscapeJsonString(InformeCodigo)}"",")
        sb.Append($"""FechaExpedicion"": ""{InformeFechaExpedicion:yyyy-MM-dd HH:mm:ss}"",")
        sb.Append($"""SolicitudCodigo"": ""{EscapeJsonString(SolicitudCodigo)}"",")
        sb.Append($"""Aprobacion"": ""{EscapeJsonString(InformeAprobacion)}"",")
        sb.Append($"""FechaIngreso"": ""{SolicitudFechaIngreso:yyyy-MM-dd HH:mm:ss}""") ' Sin coma al final
        sb.Append("},")

        ' Sección RESPONSABLE
        sb.Append($"""Responsable"": {{")
        sb.Append($"""Codigo"": ""{EscapeJsonString(ResponsableCodigo)}"",")
        sb.Append($"""Nombre"": ""{EscapeJsonString(ResponsableNombre)}"",")
        sb.Append($"""Documento"": ""{EscapeJsonString(ResponsableDocumento)}"",")
        sb.Append($"""Email"": ""{EscapeJsonString(ResponsableEmail)}"",")
        sb.Append($"""Telefono"": ""{EscapeJsonString(ResponsableTelefono)}"",")
        sb.Append($"""Celular"": ""{EscapeJsonString(ResponsableCelular)}""") ' Sin coma al final
        sb.Append("},")

        ' Sección EMPRESA
        sb.Append($"""Empresa"": {{")
        sb.Append($"""RazonSocial"": ""{EscapeJsonString(EmpresaRazonSocial)}"",")
        sb.Append($"""NIT"": ""{EscapeJsonString(EmpresaNIT)}"",")
        sb.Append($"""Departamento"": ""{EscapeJsonString(EmpresaDepartamento)}"",")
        sb.Append($"""Direccion"": ""{EscapeJsonString(EmpresaDireccion)}"",")
        sb.Append($"""Nombre"": ""{EscapeJsonString(EmpresaNombre)}"",")
        sb.Append($"""Telefono"": ""{EscapeJsonString(EmpresaTelefono)}"",")
        sb.Append($"""Ciudad"": ""{EscapeJsonString(EmpresaCiudad)}"",")
        sb.Append($"""Pais"": ""{EscapeJsonString(EmpresaPais)}""") ' Sin coma al final
        sb.Append("},")

        ' Sección ELEMENTO
        sb.Append($"""Elemento"": {{")
        sb.Append($"""Codigo"": ""{EscapeJsonString(ElementoCodigo)}"",")
        sb.Append($"""Clase"": ""{EscapeJsonString(ElementoClase)}"",")
        sb.Append($"""Longitud"": ""{EscapeJsonString(ElementoLongitud)}"",")
        sb.Append($"""Marca"": ""{EscapeJsonString(ElementoMarca)}"",")
        sb.Append($"""Lote"": ""{EscapeJsonString(ElementoLote)}"",")
        sb.Append($"""Tipo"": ""{EscapeJsonString(ElementoTipo)}"",")
        sb.Append($"""Tension"": ""{EscapeJsonString(ElementoTension)}"",")
        sb.Append($"""AtributoEspecifico"": ""{EscapeJsonString(ElementoAtributoEspecifico)}""") ' Sin coma al final
        sb.Append("},")

        ' Sección ENSAYO
        sb.Append($"""Ensayo"": {{")
        sb.Append($"""Codigo"": ""{EscapeJsonString(EnsayoCodigo)}"",")
        sb.Append($"""Fecha"": ""{EnsayoFecha:yyyy-MM-dd HH:mm:ss}"",")
        sb.Append($"""Tm"": {SafeToDecimal(EnsayoTm, culture)},")
        sb.Append($"""Tsd"": {SafeToDecimal(EnsayoTsd, culture)},")
        sb.Append($"""Hm"": {SafeToDecimal(EnsayoHm, culture)},")
        sb.Append($"""Hsd"": {SafeToDecimal(EnsayoHsd, culture)},")
        sb.Append($"""TensionAplicada"": {SafeToDecimal(EnsayoTensionAplicada, culture)},")
        sb.Append($"""Duracion"": {SafeToInteger(EnsayoDuracion)},")
        sb.Append($"""CorrienteLimite"": {SafeToDecimal(EnsayoCorrienteLimite, culture)},")
        sb.Append($"""TensionLimite"": {SafeToDecimal(EnsayoTensionLimite, culture)},")

        ' Subsección NodoA - CORREGIDO (sin coma al final)
        sb.Append($"""NodoA"": {{")
        sb.Append($"""Numero"": ""{EscapeJsonString(EnsayoNodoA)}"",")
        sb.Append($"""Ima"": {SafeToDecimal(EnsayoIma, culture)},")
        sb.Append($"""Isda"": {SafeToDecimal(EnsayoIsda, culture)},")
        sb.Append($"""Resultado"": ""{EscapeJsonString(EnsayoResultdoA)}"",")
        sb.Append($"""Observacion"": ""{EscapeJsonString(EnsayoObservacionA)}""") ' Sin coma al final
        sb.Append("},")

        ' Subsección NodoB (solo si existe) - CORREGIDO (sin coma al final)
        If Not String.IsNullOrEmpty(EnsayoNodoB) AndAlso EnsayoNodoB <> "0" Then
            sb.Append($"""NodoB"": {{")
            sb.Append($"""Numero"": ""{EscapeJsonString(EnsayoNodoB)}"",")
            sb.Append($"""Imb"": {SafeToDecimal(EnsayoImb, culture)},")
            sb.Append($"""Isdb"": {SafeToDecimal(EnsayoIsdb, culture)},")
            sb.Append($"""Resultado"": ""{EscapeJsonString(EnsayoResultdoB)}"",")
            sb.Append($"""Observacion"": ""{EscapeJsonString(EnsayoObservacionB)}""") ' Sin coma al final
            sb.Append("}")
        Else
            sb.Append($"""NodoB"": null")
        End If

        sb.Append("},") ' Cierre de sección Ensayo

        ' Sección FUNCIONARIOS - CORREGIDO (sin coma al final)
        sb.Append($"""Funcionarios"": {{")
        sb.Append($"""Realiza"": ""{EscapeJsonString(FuncionarioRealiza)}"",")
        sb.Append($"""Aprueba"": ""{EscapeJsonString(FuncionarioAprueba)}""") ' Sin coma al final
        sb.Append("},")

        ' Sección COMENTARIOS - CORREGIDO (sin coma al final)
        sb.Append($"""Comentarios"": {{")
        sb.Append($"""General"": ""{EscapeJsonString(ComentarioGeneral)}"",")
        sb.Append($"""Adicional"": ""{EscapeJsonString(ComentarioAdicional)}"",")
        sb.Append($"""Solicitud"": ""{EscapeJsonString(ComentarioSolicitud)}""") ' Sin coma al final
        sb.Append("},")

        ' Sección ARCHIVOS - CORREGIDO (sin coma al final)
        sb.Append($"""Archivos"": {{")
        sb.Append($"""Pdf"": ""{EscapeJsonString(PdfFilePath)}"",")
        sb.Append($"""Excel"": ""{EscapeJsonString(ExcelFilePath)}"",")
        sb.Append($"""Json"": ""{EscapeJsonString(JsonFilePath)}"",")
        sb.Append($"""Success"": {Success.ToString().ToLower()},")
        sb.Append($"""ErrorMessage"": ""{EscapeJsonString(ErrorMessage)}""") ' Sin coma al final
        sb.Append("}")

        sb.Append("}")

        Return sb.ToString()
    End Function

    ' Nuevas funciones auxiliares para formateo seguro de números
    Private Function SafeToDecimal(value As String, culture As CultureInfo) As String
        If String.IsNullOrEmpty(value) Then Return "0.0"

        Dim num As Single = Convert.ToSingle(value.Replace(".", ","))

        Try
            Dim decimalValue As Decimal = Convert.ToDecimal(num.ToString(), culture)
            Return decimalValue.ToString("F2", culture).Replace(",", ".")
        Catch
            Return "0.0"
        End Try
    End Function

    Private Function SafeToInteger(value As String) As String
        If String.IsNullOrEmpty(value) Then Return "0"

        Try
            Dim intValue As Integer = Convert.ToInt32(value)
            Return intValue.ToString()
        Catch
            Return "0"
        End Try
    End Function

    ' Función EscapeJsonString se mantiene igual
    Private Function EscapeJsonString(value As String) As String
        If String.IsNullOrEmpty(value) Then Return ""

        Return value.Replace("""", "\""") _
               .Replace("\", "\\") _
               .Replace("/", "\/") _
               .Replace(vbCr, "\r") _
               .Replace(vbLf, "\n") _
               .Replace(vbTab, "\t") _
               .Replace(vbBack, "\b") _
               .Replace(Chr(12), "\f")
    End Function
    ' Función para obtener propiedades como objeto (útil para binding)
    Public Function GetPropertiesAsDictionary() As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object) From {
            {"InformeCodigo", InformeCodigo},
            {"InformeFechaExpedicion", InformeFechaExpedicion},
            {"SolicitudCodigo", SolicitudCodigo},
            {"InformeAprobacion", InformeAprobacion},
            {"SolicitudFechaIngreso", SolicitudFechaIngreso},
            {"ResponsableCodigo", ResponsableCodigo},
            {"ResponsableNombre", ResponsableNombre},
            {"ResponsableDocumento", ResponsableDocumento},
            {"ResponsableEmail", ResponsableEmail},
            {"ResponsableTelefono", ResponsableTelefono},
            {"ResponsableCelular", ResponsableCelular},
            {"EmpresaRazonSocial", EmpresaRazonSocial},
            {"EmpresaNIT", EmpresaNIT},
            {"EmpresaDepartamento", EmpresaDepartamento},
            {"EmpresaDireccion", EmpresaDireccion},
            {"EmpresaNombre", EmpresaNombre},
            {"EmpresaTelefono", EmpresaTelefono},
            {"EmpresaCiudad", EmpresaCiudad},
            {"EmpresaPais", EmpresaPais},
            {"ElementoCodigo", ElementoCodigo},
            {"ElementoClase", ElementoClase},
            {"ElementoLongitud", ElementoLongitud},
            {"ElementoMarca", ElementoMarca},
            {"ElementoLote", ElementoLote},
            {"EnsayoCodigo", EnsayoCodigo},
            {"EnsayoFecha", EnsayoFecha},
            {"EnsayoTm", EnsayoTm},
            {"EnsayoTsd", EnsayoTsd},
            {"EnsayoHm", EnsayoHm},
            {"EnsayoHsd", EnsayoHsd},
            {"EnsayoTensionAplicada", EnsayoTensionAplicada},
            {"EnsayoDuracion", EnsayoDuracion},
            {"EnsayoCorrienteLimite", EnsayoCorrienteLimite},
            {"EnsayoNodoA", EnsayoNodoA},
            {"EnsayoIsda", EnsayoIsda},
            {"EnsayoIma", EnsayoIma},
            {"EnsayoResultdoA", EnsayoResultdoA},
            {"EnsayoObservacionA", EnsayoObservacionA},
            {"EnsayoNodoB", EnsayoNodoB},
            {"EnsayoIsdb", EnsayoIsdb},
            {"EnsayoImb", EnsayoImb},
            {"EnsayoResultdoB", EnsayoResultdoB},
            {"EnsayoObservacionB", EnsayoObservacionB},
            {"EnsayoTensionLimite", EnsayoTensionLimite},
            {"FuncionarioRealiza", FuncionarioRealiza},
            {"FuncionarioAprueba", FuncionarioAprueba},
            {"ComentarioGeneral", ComentarioGeneral},
            {"ComentarioAdicional", ComentarioAdicional},
            {"ComentarioSolicitud", ComentarioSolicitud}
        }
    End Function

End Class

