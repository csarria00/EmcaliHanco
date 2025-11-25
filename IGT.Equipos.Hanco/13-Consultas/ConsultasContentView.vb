Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports IGT.Equipos.Core

Public Class ConsultasContentView
    Private _model As New ConsultasModel()
    Private _dbConsultas As New DatabaseMySQL()
    Private _consultaActual As String = ""

    Private Sub ConsultasContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarConsultas()
        CargarFiltros()
    End Sub

    Private Sub CargarConsultas()
        Try
            CbConsultaItems.Items.Clear()

            For Each consulta In _model.Consultas
                CbConsultaItems.Items.Add($"{consulta.Value.Nombre} - {consulta.Key}")
            Next

            If CbConsultaItems.Items.Count > 0 Then
                CbConsultaItems.SelectedIndex = 0
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar consultas: " & ex.Message)
        End Try
    End Sub

    Private Sub CargarFiltros()
        Try
            ' Cargar clases
            CbClases.Items.Clear()
            CbClases.Items.Add("TODAS")
            Dim clases = _model.ObtenerClases()
            For Each row As DataRow In clases.Rows
                CbClases.Items.Add(row("clase").ToString())
            Next
            CbClases.SelectedIndex = 0

            ' Cargar marcas
            CbMarcas.Items.Clear()
            CbMarcas.Items.Add("TODAS")
            Dim marcas = _model.ObtenerMarcas()
            For Each row As DataRow In marcas.Rows
                CbMarcas.Items.Add(row("nombre").ToString())
            Next
            CbMarcas.SelectedIndex = 0

        Catch ex As Exception
            MessageBox.Show("Error al cargar filtros: " & ex.Message)
        End Try
    End Sub

    Private Sub CbConsultaItems_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbConsultaItems.SelectedIndexChanged
        If CbConsultaItems.SelectedItem IsNot Nothing Then
            ActualizarDescripcionConsulta()
        End If
    End Sub

    Private Sub ActualizarDescripcionConsulta()
        Try
            Dim selectedItem = CbConsultaItems.SelectedItem.ToString()
            Dim codigoConsulta = selectedItem.Split("-"c).Last().Trim()

            If _model.Consultas.ContainsKey(codigoConsulta) Then
                LbDescr.Text = _model.Consultas(codigoConsulta).Descripcion
                _consultaActual = codigoConsulta
            End If
        Catch ex As Exception
            LbDescr.Text = "Descripción no disponible"
        End Try
    End Sub

    Private Sub BtnEjecutar_Click(sender As Object, e As EventArgs) Handles BtnEjecutar.Click
        EjecutarConsulta()
    End Sub

    Private Sub EjecutarConsulta()
        Try
            If String.IsNullOrEmpty(_consultaActual) Then
                MessageBox.Show("Seleccione una consulta primero", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Using New WaitCursor(Me)
                ' Obtener filtros
                Dim clase = If(CbClases.SelectedIndex > 0, CbClases.SelectedItem.ToString(), "")
                Dim marca = If(CbMarcas.SelectedIndex > 0, CbMarcas.SelectedItem.ToString(), "")

                ' Ejecutar consulta
                Dim resultado = _model.EjecutarConsulta(_consultaActual, clase, marca)

                If resultado IsNot Nothing AndAlso resultado.Rows.Count > 0 Then
                    DataGridView1.DataSource = resultado
                    ConfigurarColumnasDataGridView()
                    MessageBox.Show($"Consulta ejecutada correctamente. Resultados: {resultado.Rows.Count} registros",
                                  "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    DataGridView1.DataSource = Nothing
                    MessageBox.Show("La consulta no devolvió resultados", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show($"Error al ejecutar consulta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ConfigurarColumnasDataGridView()
        If DataGridView1.Columns.Count = 0 Then Return

        ' Ajustar automáticamente el ancho de las columnas
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

        ' Formato de fechas
        For Each col As DataGridViewColumn In DataGridView1.Columns
            If col.HeaderText.Contains("FECHA") Then
                col.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
            End If
        Next
    End Sub

    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        If DataGridView1.Rows.Count = 0 Then
            MessageBox.Show("No hay datos para exportar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using sfd As New SaveFileDialog()
                sfd.Filter = "Archivo CSV (*.csv)|*.csv|Archivo Excel (*.xlsx)|*.xlsx"
                sfd.Title = "Exportar resultados de consulta"
                sfd.FileName = $"{_consultaActual}_{DateTime.Now:yyyyMMdd_HHmmss}"

                If sfd.ShowDialog() = DialogResult.OK Then
                    ExportarDatos(sfd.FileName)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show($"Error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ExportarDatos(filePath As String)
        Try
            If filePath.EndsWith(".csv") Then
                ExportarCSV(filePath)
            ElseIf filePath.EndsWith(".xlsx") Then
                ExportarExcel(filePath)
            End If

            MessageBox.Show("Datos exportados correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            Throw New Exception("Error en exportación: " & ex.Message)
        End Try
    End Sub

    Private Sub ExportarCSV(filePath As String)
        Dim sb As New StringBuilder()

        ' Encabezados
        For Each col As DataGridViewColumn In DataGridView1.Columns
            sb.Append($"""{col.HeaderText}"",")
        Next
        sb.AppendLine()

        ' Datos
        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                For Each cell As DataGridViewCell In row.Cells
                    Dim value = If(cell.Value IsNot Nothing, cell.Value.ToString(), "")
                    sb.Append($"""{value.Replace("""", """""")}"",")
                Next
                sb.AppendLine()
            End If
        Next

        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8)
    End Sub

    Private Sub ExportarExcel(filePath As String)
        ' Implementar exportación a Excel usando librerías como EPPlus o ClosedXML
        MessageBox.Show("Exportación a Excel no implementada aún", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub BtnLimpiar_Click(sender As Object, e As EventArgs) Handles BtnLimpiar.Click
        DataGridView1.DataSource = Nothing
        CbClases.SelectedIndex = 0
        CbMarcas.SelectedIndex = 0
    End Sub




#Region "Exportacion de Tabla"


    Private Async Sub ArchivoTextToolStrip_Click(sender As Object, e As EventArgs) Handles ArchivoTextToolStrip.Click
        Await ExportarArchivo(FileFormat.txt, False)
    End Sub

    Private Async Sub ArchivoTextSelectedToolStrip_Click(sender As Object, e As EventArgs) Handles ArchivoTextSelectedToolStrip.Click
        Await ExportarArchivo(FileFormat.txt, True)
    End Sub

    Private Async Sub ArchivoCSVToolStrip_Click(sender As Object, e As EventArgs) Handles ArchivoCSVToolStrip.Click
        Await ExportarArchivo(FileFormat.csv, False)
    End Sub

    Private Async Sub ArchivoCSVSelectedToolStrip_Click(sender As Object, e As EventArgs) Handles ArchivoCSVSelectedToolStrip.Click
        Await ExportarArchivo(FileFormat.csv, True)
    End Sub

    Private Async Function ExportarArchivo(format As FileFormat, selectedRowsOnly As Boolean) As Task
        Try
            If selectedRowsOnly AndAlso DataGridView1.SelectedRows.Count = 0 Then
                MessageBox.Show("No hay filas seleccionadas para exportar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Crear nombre de archivo basado en el tipo de contenido
            Dim contentType = Me.GetType().Name.Replace("ContentView", "").ToUpper()
            Dim filename = $"{Routes.Instance.Folder.Exportaciones}\{contentType}-{DateTime.Now:yyyyMMdd-HHmmss}"

            Using New WaitCursor(Me)
                Dim filePath = Await DataGridView1.ToFile(filename, format, selectedRowsOnly)
                Me.ShowExportSuccessMessage(filePath)
            End Using

        Catch ex As Exception
            MessageBox.Show($"Error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Sub ShowExportSuccessMessage(filePath As String)
        Try
            ' Mostrar label temporal con el enlace
            If LbLinkRoute Is Nothing Then
                ' Crear label si no existe
                LbLinkRoute = New Label()
                LbLinkRoute.AutoSize = True
                LbLinkRoute.ForeColor = Color.Blue
                LbLinkRoute.Cursor = Cursors.Hand
                LbLinkRoute.Font = New Font(LbLinkRoute.Font, FontStyle.Underline)
                LbLinkRoute.Location = New Point(10, Me.Height - 30)
                Me.Controls.Add(LbLinkRoute)
            End If

            LbLinkRoute.Text = $"Archivo exportado: {Path.GetFileName(filePath)}"
            LbLinkRoute.Tag = filePath
            LbLinkRoute.Visible = True

            AddHandler LbLinkRoute.Click, AddressOf LbLinkRoute_Click
            AddHandler LbLinkRoute.MouseEnter, AddressOf LbLinkRoute_MouseEnter
            AddHandler LbLinkRoute.MouseLeave, AddressOf LbLinkRoute_MouseLeave

            ' Ocultar después de 10 segundos
            Task.Delay(10000).ContinueWith(Sub()
                                               If Me.IsHandleCreated Then
                                                   Me.Invoke(Sub() LbLinkRoute.Visible = False)
                                               End If
                                           End Sub)
        Catch ex As Exception
            MessageBox.Show($"Archivo exportado: {filePath}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Sub

    Private Sub LbLinkRoute_Click(sender As Object, e As EventArgs)
        Dim filePath = DirectCast(sender, Label).Tag.ToString()
        If File.Exists(filePath) Then
            Process.Start("explorer.exe", $"/select, ""{filePath}""")
        End If
    End Sub

    Private Sub LbLinkRoute_MouseEnter(sender As Object, e As EventArgs)
        DirectCast(sender, Label).ForeColor = Color.Red
    End Sub

    Private Sub LbLinkRoute_MouseLeave(sender As Object, e As EventArgs)
        DirectCast(sender, Label).ForeColor = Color.Blue
    End Sub

#End Region



End Class

