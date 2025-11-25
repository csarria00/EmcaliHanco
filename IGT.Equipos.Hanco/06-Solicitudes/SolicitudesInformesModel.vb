Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports IGT.Equipos.Core
Imports Microsoft.Office.Interop.Excel
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class SolicitudesInformesModel
    Private ReadOnly _solicitudId As Integer
    Private ReadOnly _elementoId As Integer
    Private _informeData As System.Data.DataTable
    Private _jsonStructure As JObject

    ' Propiedades públicas
    Public Property PdfFilePath As String
    Public Property ExcelFilePath As String
    Public Property JsonFilePath As String
    Public Property ErrorMessage As String
    Public Property Success As Boolean

    ' Propiedades derivadas de los datos
    Private ReadOnly Property CodigoSolicitud As String
        Get
            Return If(_informeData?.Rows.Count > 0, _informeData.Rows(0)("CODIGO_SOLICITUD").ToString(), "")
        End Get
    End Property

    Private ReadOnly Property CodigoElemento As String
        Get
            Return If(_informeData?.Rows.Count > 0, _informeData.Rows(0)("CODIGO_ELEMENTO").ToString(), "")
        End Get
    End Property

    Public Sub New(solicitudId As Integer, elementoId As Integer)
        _solicitudId = solicitudId
        _elementoId = elementoId
    End Sub

    Public Async Function GenerarInformeCompletoAsync(Optional fromPage As Integer = 1, Optional toPage As Integer = 1) As Task(Of Boolean)
        Dim tempExcelPath As String = ""
        Await Task.Delay(200) ' Pequeña pausa para asegurar lectura exitosa en la BD

        Try
            ' Paso 1: Obtener datos de la base de datos
            If Not Await ObtenerDatosInformeAsync() Then
                ErrorMessage = "No se pudieron obtener los datos del informe desde la base de datos."
                Return False
            End If

            ' Verificar que tenemos los códigos necesarios
            If String.IsNullOrEmpty(CodigoSolicitud) OrElse String.IsNullOrEmpty(CodigoElemento) Then
                ErrorMessage = "No se pudo obtener el código de solicitud o elemento."
                Return False
            End If

            ' Paso 2: Crear estructura JSON organizada
            CrearEstructuraJson()
            Await Task.Delay(300) ' Pequeña pausa para asegurar que la estructura se crea antes de continuar


            ' Paso 3: Guardar JSON en la carpeta reportes
            If Not GuardarJson() Then
                Return False
            End If

            ' Paso 4: Crear copia temporal del Excel en carpeta temporal del sistema
            Try
                ' Verificar que el archivo origen existe
                If Not File.Exists(Routes.Instance.Template.SolicitudesGuantes) Then
                    ErrorMessage = $"El archivo origen no existe: {Routes.Instance.Template.SolicitudesGuantes}"
                    Logger.Instance.Write(ErrorMessage, LogModel.LogType.Error)
                    Return False
                End If

                ' Determinar extensión del archivo fuente y usarla en el temporal
                Dim srcExt As String = Path.GetExtension(Routes.Instance.Template.SolicitudesGuantes)
                If String.IsNullOrEmpty(srcExt) Then
                    srcExt = ".xlsx" ' fallback
                End If

                ' Usar carpeta temporal del sistema para la copia (más fiable que MyDocuments)
                Dim tempFolder As String = Path.GetTempPath()
                tempExcelPath = Path.Combine(tempFolder, $"temp_{Guid.NewGuid().ToString("N")}{srcExt}")

                ' Mostrar información de depuración (origen y destino)
                Logger.Instance.Write($"Copiando plantilla -> Origen: {Routes.Instance.Template.SolicitudesGuantes} Destino: {tempExcelPath}", LogModel.LogType.Info)
                Try
                    App.Toast($"Copiando plantilla...{vbCrLf}Destino: {tempExcelPath}", Me)
                Catch
                End Try

                ' Realizar la copia (sobrescribir si existe)
                File.Copy(Routes.Instance.Template.SolicitudesGuantes, tempExcelPath, True)

                ' Verificar que la copia se realizó correctamente
                If Not File.Exists(tempExcelPath) Then
                    ErrorMessage = "La copia no se realizó correctamente (archivo no encontrado tras File.Copy)."
                    Logger.Instance.Write(ErrorMessage, LogModel.LogType.Error)
                    Return False
                End If

                ' Confirmación visible para depuración: ruta completa del temporal
                Logger.Instance.Write($"Copia temporal creada correctamente: {tempExcelPath}", LogModel.LogType.Info)
                Try
                    MessageBox.Show($"Copia temporal creada en:{vbCrLf}{tempExcelPath}", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch
                End Try

            Catch ex As Exception
                ErrorMessage = $"Error al copiar la plantilla Excel: {ex.Message}" + vbNewLine + $"StackTrace: {ex.StackTrace}"
                Logger.Instance.Write(ErrorMessage, LogModel.LogType.Error)
                Return False
            End Try

            ' Paso 5: Generar archivo Excel con los datos
            If GenerarExcelAsync(tempExcelPath) = False Then
                ErrorMessage = "Error al generar el archivo Excel: " & ErrorMessage
                Return False
            End If

            ' Paso 6: Generar PDF en la ubicación especificada
            If Not Await GenerarPdfAsync(tempExcelPath, fromPage, toPage) Then
                ErrorMessage = "Error al generar el archivo PDF: " & ErrorMessage
                Return False
            End If

            ' Paso 7: Guardar registro en base de datos
            If Not Await GuardarRegistroInformeAsync() Then
                ErrorMessage = "Error al guardar el registro del informe: " & ErrorMessage
                Return False
            End If

            Success = True
            Return True

        Catch ex As Exception
            ErrorMessage = $"Error inesperado al generar el informe: {ex.Message}"
            Logger.Instance.Write(ErrorMessage, LogModel.LogType.Error)
            Return False
        Finally
            '' Limpiar archivos temporales (opcional; descomentarlo si quieres borrar)
            'If Not String.IsNullOrEmpty(tempExcelPath) AndAlso File.Exists(tempExcelPath) Then
            '    Try
            '        File.Delete(tempExcelPath)
            '    Catch ex As Exception
            '        ' No hacemos nada si falla el borrado
            '    End Try
            'End If

            'If Not String.IsNullOrEmpty(ExcelFilePath) AndAlso File.Exists(ExcelFilePath) Then
            '    Try
            '        File.Delete(ExcelFilePath)
            '    Catch ex As Exception
            '        ' No hacemos nada si falla el borrado
            '    End Try
            'End If
        End Try
    End Function

    Private Function GuardarJson() As Boolean
        Try
            ' Crear carpeta reportes si no existe
            Dim reportesPath = Path.Combine(System.Windows.Forms.Application.StartupPath, "reportes")
            If Not Directory.Exists(reportesPath) Then
                Directory.CreateDirectory(reportesPath)
            End If

            ' Guardar archivo JSON
            JsonFilePath = Path.Combine(reportesPath, $"{CodigoSolicitud}.json")
            File.WriteAllText(JsonFilePath, _jsonStructure.ToString(Formatting.Indented))

            Return True
        Catch ex As Exception
            ErrorMessage = $"Error al guardar el archivo JSON: {ex.Message}"
            Logger.Instance.Write(ErrorMessage, LogModel.LogType.Error)
            Return False
        End Try
    End Function

    Private Async Function ObtenerDatosInformeAsync() As Task(Of Boolean)
        Dim db As New DatabaseMySQL()
        Dim query = $"SELECT * FROM {App.DatabaseName}vw_spg_informes WHERE ID_SOLICITUD = {_solicitudId} AND ID_ELEMENTO = {_elementoId}"

        If Await Task.Run(Function() db.Get(query)) Then
            _informeData = db.Data()
            Return _informeData.Rows.Count > 0
        End If

        Return False
    End Function

    Private Sub CrearEstructuraJson()
        If _informeData Is Nothing OrElse _informeData.Rows.Count = 0 Then
            Throw New InvalidOperationException("No hay datos para crear la estructura JSON")
        End If

        Dim rowData = _informeData.Rows(0)
        _jsonStructure = New JObject()

        ' Sección SOLICITUD
        Dim solicitudSection = New JObject()
        solicitudSection.Add("Codigo", rowData("CODIGO_SOLICITUD").ToString())
        solicitudSection.Add("FechaCreacion", Convert.ToDateTime(rowData("FECHA_INGRESO")).ToString("yyyy-MM-dd HH:mm:ss"))
        _jsonStructure.Add("SOLICITUD", solicitudSection)

        ' Sección EMPRESA
        Dim empresaSection = New JObject()
        empresaSection.Add("Codigo", rowData("CODIGO_EMPRESA").ToString())
        empresaSection.Add("NIT", rowData("NIT_EMPRESA").ToString())
        empresaSection.Add("RazonSocial", rowData("NOMBRE_EMPRESA").ToString())
        empresaSection.Add("Direccion", rowData("DIRECCION_EMPRESA").ToString())
        empresaSection.Add("Empresa", rowData("NOMBRE_EMPRESA").ToString())
        empresaSection.Add("Ciudad", rowData("CIUDAD_EMPRESA").ToString())
        empresaSection.Add("Departamento", rowData("DEPARTAMENTO_EMPRESA").ToString())
        empresaSection.Add("Pais", rowData("PAIS_EMPRESA").ToString())
        _jsonStructure.Add("EMPRESA", empresaSection)

        ' Sección RESPONSABLE
        Dim responsableSection = New JObject()
        responsableSection.Add("Codigo", rowData("CODIGO_FUNCIONARIO").ToString())
        responsableSection.Add("Documento", rowData("DOCUMENTO_FUNCIONARIO").ToString())
        responsableSection.Add("Nombre", rowData("NOMBRE_FUNCIONARIO").ToString())
        responsableSection.Add("Cargo", rowData("CARGO_FUNCIONARIO").ToString())
        responsableSection.Add("Telefono", rowData("TELEFONO_FUNCIONARIO").ToString())
        responsableSection.Add("Celular", rowData("CELULAR_FUNCIONARIO").ToString())
        responsableSection.Add("CodigoEmpresa", rowData("CODIGO_EMPRESA").ToString())
        responsableSection.Add("Email", rowData("EMAIL_FUNCIONARIO").ToString())
        _jsonStructure.Add("RESPONSABLE", responsableSection)

        ' Sección ENTREGA (mismos datos que responsable en este caso)
        _jsonStructure.Add("ENTREGA", responsableSection.DeepClone())

        ' Sección ELEMENTO
        Dim elementoSection = New JObject()
        elementoSection.Add("Tipo", rowData("TIPO_ELEMENTO").ToString())
        elementoSection.Add("Serie", rowData("CODIGO_ELEMENTO").ToString())
        elementoSection.Add("Clase", rowData("CLASE_ELEMENTO").ToString())
        elementoSection.Add("TipoEPP", rowData("TIPO_ELEMENTO").ToString())
        elementoSection.Add("Marca", If(rowData("MARCA_ELEMENTO") Is DBNull.Value, "", rowData("MARCA_ELEMENTO").ToString()))

        ' Atributos específicos por tipo de elemento
        Select Case rowData("TIPO_ELEMENTO").ToString().ToUpper()
            Case "GUANTES"
                elementoSection.Add("Longitud", If(rowData("LONGITUD") Is DBNull.Value, "", rowData("LONGITUD").ToString()))
            Case "BOTAS"
                elementoSection.Add("Talla", If(rowData("TALLA") Is DBNull.Value, "", rowData("TALLA").ToString()))
            Case "MANTAS"
                elementoSection.Add("Largo", If(rowData("LARGO") Is DBNull.Value, "", rowData("LARGO").ToString()))
                elementoSection.Add("Ancho", If(rowData("ANCHO") Is DBNull.Value, "", rowData("ANCHO").ToString()))
            Case "COBERTORES"
                elementoSection.Add("Diametro", If(rowData("DIAMETRO") Is DBNull.Value, "", rowData("DIAMETRO").ToString()))
                elementoSection.Add("Longitud", If(rowData("LONGITUD") Is DBNull.Value, "", rowData("LONGITUD").ToString()))
        End Select

        elementoSection.Add("Estado", If(rowData("ESTADO_ELEMENTO") Is DBNull.Value, "", rowData("ESTADO_ELEMENTO").ToString()))
        _jsonStructure.Add("ELEMENTO", elementoSection)

        ' Sección LABORATORIO
        Dim labSection = New JObject()
        labSection.Add("NombreFuncionario", rowData("NOMBRE_FUNCIONARIO").ToString())
        labSection.Add("Observaciones", If(rowData("OBSERVACIONES") Is DBNull.Value, "", rowData("OBSERVACIONES").ToString()))
        _jsonStructure.Add("LABORATORIO", labSection)

        ' Sección CANTIDADES
        Dim cantidadesSection = New JObject()
        cantidadesSection.Add("NumeroElementos", 1) ' Por defecto 1, podría parametrizarse
        cantidadesSection.Add("NumeroEnsayosPendientes", 0) ' Por defecto 0, podría obtenerse de BD
        _jsonStructure.Add("CANTIDADES", cantidadesSection)
    End Sub

    Private Function GenerarExcelAsync(tempExcelPath As String) As Boolean
        Dim excelApp As Application = Nothing
        Dim workbook As Workbook = Nothing
        Dim worksheet As Worksheet = Nothing
        Dim rng As Microsoft.Office.Interop.Excel.Range = Nothing

        Try
            ' Inicializar Excel
            excelApp = New Application()
            excelApp.Visible = False
            excelApp.DisplayAlerts = False

            ' Abrir el archivo Excel temporal
            workbook = excelApp.Workbooks.Open(tempExcelPath)

            ' Obtener la hoja "input" de forma segura
            Dim sheetObj As Object = Nothing
            Try
                sheetObj = workbook.Sheets("108P01I001F003 (V10)")
            Catch ex As Exception
                ErrorMessage = "No se encontró la hoja 'input' en la plantilla."
                Logger.Instance.Write(ErrorMessage & " (" & ex.Message & ")", LogModel.LogType.Error)
                Return False
            End Try

            If sheetObj Is Nothing Then
                ErrorMessage = "La hoja 'input' es nula."
                Return False
            End If

            worksheet = CType(sheetObj, Worksheet)

            ' Llenar los datos en la plantilla usando Range.Value2 (más robusto)
            Dim currentRow As Integer = 2 ' Comenzar en C2
            Dim AssignCell = Sub(row As Integer, col As Integer, val As String)
                                 Try
                                     rng = CType(worksheet.Cells(row, col), Microsoft.Office.Interop.Excel.Range)
                                     rng.Value2 = If(val, "")
                                 Catch ex As Exception
                                     Logger.Instance.Write($"Error asignando celda R{row}C{col}: {ex.Message}", LogModel.LogType.Error)
                                 Finally
                                     If rng IsNot Nothing Then Marshal.ReleaseComObject(rng) : rng = Nothing
                                 End Try
                             End Sub

            ' SOLICITUD
            AssignCell(currentRow, 3, _jsonStructure("SOLICITUD")("Codigo").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("SOLICITUD")("FechaCreacion").ToString()) : currentRow += 1

            ' EMPRESA
            currentRow += 1 ' Espacio entre secciones
            AssignCell(currentRow, 3, _jsonStructure("EMPRESA")("Codigo").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("EMPRESA")("NIT").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("EMPRESA")("RazonSocial").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("EMPRESA")("Direccion").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("EMPRESA")("Empresa").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("EMPRESA")("Ciudad").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("EMPRESA")("Departamento").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("EMPRESA")("Pais").ToString()) : currentRow += 1

            ' RESPONSABLE
            currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("RESPONSABLE")("Codigo").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("RESPONSABLE")("Documento").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("RESPONSABLE")("Nombre").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("RESPONSABLE")("Cargo").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("RESPONSABLE")("Telefono").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("RESPONSABLE")("Celular").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("RESPONSABLE")("CodigoEmpresa").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("RESPONSABLE")("Email").ToString()) : currentRow += 1

            ' ENTREGA (mismos datos que responsable)
            currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ENTREGA")("Codigo").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ENTREGA")("Documento").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ENTREGA")("Nombre").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ENTREGA")("Cargo").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ENTREGA")("Telefono").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ENTREGA")("Celular").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ENTREGA")("CodigoEmpresa").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ENTREGA")("Email").ToString()) : currentRow += 1

            ' ELEMENTO
            currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ELEMENTO")("Tipo").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ELEMENTO")("Serie").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ELEMENTO")("Clase").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ELEMENTO")("TipoEPP").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("ELEMENTO")("Marca").ToString()) : currentRow += 1

            ' Atributo específico según tipo de elemento
            Select Case _jsonStructure("ELEMENTO")("Tipo").ToString().ToUpper()
                Case "GUANTES"
                    AssignCell(currentRow, 3, _jsonStructure("ELEMENTO")("Longitud").ToString()) : currentRow += 1
                Case "BOTAS"
                    AssignCell(currentRow, 3, _jsonStructure("ELEMENTO")("Talla").ToString()) : currentRow += 1
                Case "MANTAS"
                    AssignCell(currentRow, 3, $"{_jsonStructure("ELEMENTO")("Largo")} x {_jsonStructure("ELEMENTO")("Ancho")}") : currentRow += 1
                Case "COBERTORES"
                    AssignCell(currentRow, 3, $"{_jsonStructure("ELEMENTO")("Diametro")} x {_jsonStructure("ELEMENTO")("Longitud")}") : currentRow += 1
            End Select

            AssignCell(currentRow, 3, _jsonStructure("ELEMENTO")("Estado").ToString()) : currentRow += 1

            ' LABORATORIO
            currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("LABORATORIO")("NombreFuncionario").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("LABORATORIO")("Observaciones").ToString()) : currentRow += 1

            ' CANTIDADES
            currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("CANTIDADES")("NumeroElementos").ToString()) : currentRow += 1
            AssignCell(currentRow, 3, _jsonStructure("CANTIDADES")("NumeroEnsayosPendientes").ToString()) : currentRow += 1

            ' Guardar el archivo Excel temporal con los cambios
            workbook.Save()

            ' Establecer la ruta del Excel temporal
            ExcelFilePath = tempExcelPath

            Return True

        Catch ex As InvalidCastException
            ErrorMessage = $"Error de conversión al manipular Excel: {ex.Message}"
            Logger.Instance.Write(ErrorMessage, LogModel.LogType.Error)
            Return False
        Catch ex As Exception
            ErrorMessage = $"Error al generar Excel: {ex.Message}"
            Logger.Instance.Write(ErrorMessage, LogModel.LogType.Error)
            Return False
        Finally
            ' Liberar recursos COM
            If worksheet IsNot Nothing Then Marshal.ReleaseComObject(worksheet) : worksheet = Nothing
            If workbook IsNot Nothing Then
                Try
                    workbook.Close(False)
                Catch
                End Try
                Marshal.ReleaseComObject(workbook) : workbook = Nothing
            End If
            If excelApp IsNot Nothing Then
                Try
                    excelApp.Quit()
                Catch
                End Try
                Marshal.ReleaseComObject(excelApp) : excelApp = Nothing
            End If

            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Function

    Private Async Function GenerarPdfAsync(tempExcelPath As String, fromPage As Integer, toPage As Integer) As Task(Of Boolean)
        Dim excelApp As Application = Nothing
        Dim workbook As Workbook = Nothing

        Try
            ' Crear la carpeta destino si no existe
            Dim pdfFolder = Path.Combine(Routes.Instance.Folder.Informes, CodigoElemento)
            If Not Directory.Exists(pdfFolder) Then
                Directory.CreateDirectory(pdfFolder)
            End If

            ' Establecer ruta del PDF
            PdfFilePath = Path.Combine(pdfFolder, $"{CodigoSolicitud}.pdf")

            ' Inicializar Excel
            excelApp = New Application()
            excelApp.Visible = False
            excelApp.DisplayAlerts = False

            ' Abrir el archivo Excel temporal
            workbook = excelApp.Workbooks.Open(tempExcelPath)

            ' Guardar por si hay macros u otros cambios (mejora la estabilidad del export)
            Try
                workbook.Save()
            Catch ex As Exception
                Logger.Instance.Write($"Advertencia al guardar workbook antes de exportar: {ex.Message}", LogModel.LogType.Info)
            End Try

            ' Generar PDF con configuración de páginas
            If fromPage > 0 AndAlso toPage > 0 Then
                workbook.ExportAsFixedFormat(
                    XlFixedFormatType.xlTypePDF,
                    PdfFilePath,
                    XlFixedFormatQuality.xlQualityStandard,
                    True,
                    False,
                    fromPage,
                    toPage,
                    False)
            Else
                workbook.ExportAsFixedFormat(
                    XlFixedFormatType.xlTypePDF,
                    PdfFilePath,
                    XlFixedFormatQuality.xlQualityStandard,
                    True)
            End If

            Return True

        Catch ex As InvalidCastException
            ErrorMessage = $"Error de conversión durante exportación a PDF: {ex.Message}"
            Logger.Instance.Write(ErrorMessage, LogModel.LogType.Error)
            Return False
        Catch ex As Exception
            ErrorMessage = $"Error al generar PDF: {ex.Message}"
            Logger.Instance.Write(ErrorMessage, LogModel.LogType.Error)
            Return False
        Finally
            ' Liberar recursos COM
            If workbook IsNot Nothing Then
                Try
                    workbook.Close(False)
                Catch
                End Try
                Marshal.ReleaseComObject(workbook) : workbook = Nothing
            End If
            If excelApp IsNot Nothing Then
                Try
                    excelApp.Quit()
                Catch
                End Try
                Marshal.ReleaseComObject(excelApp) : excelApp = Nothing
            End If

            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Function

    Private Async Function GuardarRegistroInformeAsync() As Task(Of Boolean)
        Dim db As New DatabaseMySQL()
        Dim fileHash = ComputeFileHash(PdfFilePath)

        Try
            Dim query = $"
                INSERT INTO {App.DatabaseName}tbl_informes_generados 
                (solicitud_id, elemento_id, ruta_pdf, datos_json, hash_archivo, fecha_generacion)
                VALUES (@solicitud_id, @elemento_id, @ruta_pdf, @datos_json, @hash_archivo, NOW())"

            db.AddParameter("@solicitud_id", _solicitudId)
            db.AddParameter("@elemento_id", _elementoId)
            db.AddParameter("@ruta_pdf", PdfFilePath)
            db.AddParameter("@datos_json", _jsonStructure.ToString(Formatting.None))
            db.AddParameter("@hash_archivo", fileHash)

            Dim result = Await Task.Run(Function() db.ExecuteNonQuery())
            Return result > 0

        Catch ex As Exception
            ErrorMessage = $"Error al guardar registro: {ex.Message}"
            Logger.Instance.Write(ErrorMessage, LogModel.LogType.Error)
            Return False
        End Try
    End Function

    Private Function ComputeFileHash(filePath As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Using stream As FileStream = File.OpenRead(filePath)
                Dim hashBytes() As Byte = sha256.ComputeHash(stream)
                Return BitConverter.ToString(hashBytes).Replace("-", "").ToLower()
            End Using
        End Using
    End Function

End Class