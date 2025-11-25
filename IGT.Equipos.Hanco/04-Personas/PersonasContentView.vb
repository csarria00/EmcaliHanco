Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports System.Linq
Imports System.Drawing
Imports System.Threading.Tasks
Imports IGT.Equipos.Core
Imports System.Diagnostics

Public Class PersonasContentView

    Private dbPersonas As New DatabaseMySQL()
    Private currentFilter As String = ""
    Private currentSortColumn As String = ""
    Private currentSortDirection As SortOrder = SortOrder.None

    ' Estilo cacheado (destacar CÓDIGO)
    Private _codeFont As Font = Nothing
    Private _codeForeColor As Color = Color.Blue

    Private Async Sub PersonasContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Logger.Instance.Write("PersonasContentView.Load inicio", LogModel.LogType.AppModel)
            Debug.WriteLine("PersonasContentView.Load inicio")
        Catch
        End Try

        If DataGridView1 IsNot Nothing Then
            _codeFont = New Font(DataGridView1.Font, FontStyle.Bold)
            AddHandler DataGridView1.DataError, AddressOf DataGridView1_DataError
            ' ColumnHeaderMouseClick se maneja por el método con Handles al final
        Else
            _codeFont = New Font(Me.Font, FontStyle.Bold)
        End If

        Await CargarPersonasAsync(False)

        Try
            Logger.Instance.Write("PersonasContentView.Load fin", LogModel.LogType.AppModel)
            Debug.WriteLine("PersonasContentView.Load fin")
        Catch
        End Try
    End Sub

    Private Async Function CargarPersonasAsync(mantenerEstado As Boolean) As Task
        Try
            Logger.Instance.Write($"CargarPersonasAsync inicio mantenerEstado={mantenerEstado}", LogModel.LogType.Database)
            Debug.WriteLine($"CargarPersonasAsync inicio mantenerEstado={mantenerEstado}")

            Dim selectedIds As New List(Of Integer)
            Dim firstDisplayed As Integer = -1
            Dim sortColName As String = String.Empty
            Dim sortDir As SortOrder = SortOrder.None

            If DataGridView1 IsNot Nothing Then
                selectedIds = GetSelectedIds()
                Try
                    firstDisplayed = If(DataGridView1.FirstDisplayedScrollingRowIndex >= 0, DataGridView1.FirstDisplayedScrollingRowIndex, -1)
                Catch ex As Exception
                    Debug.WriteLine("CargarPersonasAsync: error leyendo FirstDisplayedScrollingRowIndex: " & ex.Message)
                    firstDisplayed = -1
                End Try
                If DataGridView1.SortedColumn IsNot Nothing Then
                    sortColName = DataGridView1.SortedColumn.Name
                    sortDir = DataGridView1.SortOrder
                End If
            End If

            If Not mantenerEstado Then
                currentFilter = ""
                currentSortColumn = "CÓDIGO"
                currentSortDirection = SortOrder.Ascending
            End If

            ' Forzar nueva instancia DB
            dbPersonas = New DatabaseMySQL()

            ' Ejecutar consulta en fondo
            Dim ok As Boolean = False
            Dim dt As DataTable = Nothing
            Await Task.Run(Sub()
                               ok = dbPersonas.Select($"{App.DatabaseName}vw_personas").Get()
                               If ok Then dt = dbPersonas.Data()
                           End Sub)

            Debug.WriteLine($"DEBUG: dt.Rows.Count={If(dt IsNot Nothing, dt.Rows.Count, -1)}")
            Logger.Instance.Write($"DEBUG: dt.Rows.Count={If(dt IsNot Nothing, dt.Rows.Count, -1)}", LogModel.LogType.AppModel)

            If ok AndAlso dt IsNot Nothing Then
                ' Si existe filtro guardado (expresión RowFilter), aplicar después de bind
                If DataGridView1 IsNot Nothing Then
                    DataGridView1.SuspendLayout()
                    Try
                        DataGridView1.DataSource = Nothing
                        DataGridView1.DataSource = dt.DefaultView
                        ConfigurarColumnasDataGridView()
                    Finally
                        DataGridView1.ResumeLayout()
                    End Try

                    ' Reaplicar filtro guardado como RowFilter usando nombres reales de columna
                    If Not String.IsNullOrWhiteSpace(currentFilter) Then
                        Try
                            Dim dv = DirectCast(DataGridView1.DataSource, DataView)
                            dv.RowFilter = currentFilter
                        Catch ex As Exception
                            Debug.WriteLine("Error aplicando RowFilter: " & ex.Message)
                        End Try
                    End If
                End If

                ' Reaplicar orden (cliente-side) usando el nombre de la columna
                Dim applyCol = If(Not String.IsNullOrEmpty(sortColName), sortColName, If(DataGridView1 IsNot Nothing AndAlso DataGridView1.Columns.Contains("CÓDIGO"), "CÓDIGO", String.Empty))
                If Not String.IsNullOrEmpty(applyCol) AndAlso DataGridView1.Columns.Contains(applyCol) Then
                    Dim col = DataGridView1.Columns(applyCol)
                    Try
                        If sortDir = SortOrder.Ascending Then
                            DataGridView1.Sort(col, ListSortDirection.Ascending)
                        ElseIf sortDir = SortOrder.Descending Then
                            DataGridView1.Sort(col, ListSortDirection.Descending)
                        End If
                    Catch ex As Exception
                        Debug.WriteLine("CargarPersonasAsync: error aplicando sort: " & ex.Message)
                    End Try
                End If

                ' Restaurar selección por IDs
                RestoreSelection(selectedIds)

                ' Restaurar scroll
                If firstDisplayed >= 0 AndAlso DataGridView1.Rows.Count > 0 AndAlso firstDisplayed < DataGridView1.Rows.Count Then
                    Try
                        DataGridView1.FirstDisplayedScrollingRowIndex = firstDisplayed
                    Catch ex As Exception
                        Debug.WriteLine("CargarPersonasAsync: error restaurando scroll: " & ex.Message)
                    End Try
                End If

                Await FlashGridAsync()

                Logger.Instance.Write($"CargarPersonasAsync fin registros={dt.Rows.Count}", LogModel.LogType.Database)
                Debug.WriteLine($"CargarPersonasAsync fin registros={dt.Rows.Count}")
            Else
                Dim detalle = If(dbPersonas.Exception IsNot Nothing, dbPersonas.Exception.Message, "Desconocido")
                MessageBox.Show("Error al cargar personas: " & detalle)
                Logger.Instance.Write($"CargarPersonasAsync: Get() devolvió false. ex={detalle}", LogModel.LogType.Error)
                Debug.WriteLine($"CargarPersonasAsync: Get() devolvió false. ex={detalle}")
            End If
        Catch ex As Exception
            Logger.Instance.Write($"CargarPersonasAsync excepción: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine("CargarPersonasAsync excepción: " & ex.ToString())
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Function

    Private Sub DataGridView1_DataError(sender As Object, e As DataGridViewDataErrorEventArgs)
        Try
            Try
                Logger.Instance.Write($"DataGridView Personas DataError: {e.Exception?.Message} Context={e.Context}", LogModel.LogType.Error)
                Debug.WriteLine($"DataGridView Personas DataError: {e.Exception?.Message} Context={e.Context}")
            Catch
            End Try
            e.ThrowException = False
            e.Cancel = True
        Catch
        End Try
    End Sub

    Private Function GetSelectedIds() As List(Of Integer)
        Dim ids As New List(Of Integer)
        Try
            If DataGridView1 Is Nothing Then Return ids
            For Each r As DataGridViewRow In DataGridView1.SelectedRows
                If r Is Nothing OrElse r.IsNewRow Then Continue For
                If DataGridView1.Columns.Contains("ID") Then
                    Dim v = r.Cells("ID").Value
                    If v IsNot Nothing AndAlso Not IsDBNull(v) Then
                        Dim id As Integer
                        If Integer.TryParse(Convert.ToString(v), id) Then ids.Add(id)
                    End If
                End If
            Next
        Catch ex As Exception
            Debug.WriteLine("GetSelectedIds excepción: " & ex.Message)
        End Try
        Return ids
    End Function

    Private Sub RestoreSelection(ids As List(Of Integer))
        Try
            If DataGridView1 Is Nothing OrElse ids Is Nothing OrElse ids.Count = 0 Then Return
            DataGridView1.ClearSelection()
            For Each row As DataGridViewRow In DataGridView1.Rows
                If row Is Nothing OrElse row.IsNewRow Then Continue For
                If DataGridView1.Columns.Contains("ID") Then
                    Dim v = row.Cells("ID").Value
                    If v IsNot Nothing AndAlso Not IsDBNull(v) Then
                        Dim id As Integer
                        If Integer.TryParse(Convert.ToString(v), id) AndAlso ids.Contains(id) Then
                            row.Selected = True
                        End If
                    End If
                End If
            Next
        Catch ex As Exception
            Debug.WriteLine("RestoreSelection excepción: " & ex.Message)
        End Try
    End Sub

    Private Async Function FlashGridAsync() As Task
        Try
            If DataGridView1 Is Nothing Then Return
            Dim originalBack As Color = DataGridView1.RowsDefaultCellStyle.BackColor
            Dim flashColor As Color = Color.LightYellow
            DataGridView1.RowsDefaultCellStyle.BackColor = flashColor
            DataGridView1.Refresh()
            Await Task.Delay(300)
            DataGridView1.RowsDefaultCellStyle.BackColor = originalBack
            DataGridView1.Refresh()
        Catch
        End Try
    End Function

    Private Async Function NuevaPersona() As Task
        Try
            Logger.Instance.Write("PersonasContentView.NuevaPersona inicio", LogModel.LogType.AppModel)
            Using f As New PersonaFormView(0, App.CrudType.Create)
                Dim dr = f.ShowDialog()
                If dr = DialogResult.OK OrElse f.WasSaved Then
                    Await CargarPersonasAsync(True)
                End If
            End Using
            Logger.Instance.Write("PersonasContentView.NuevaPersona fin", LogModel.LogType.AppModel)
        Catch ex As Exception
            MostrarError("Error al abrir formulario de creación", ex)
        End Try
    End Function

    Private Async Function EditarPersona(id As Integer) As Task
        Try
            Using f As New PersonaFormView(id, App.CrudType.Edit)
                Dim dr = f.ShowDialog()
                If dr = DialogResult.OK OrElse f.WasSaved Then
                    Await CargarPersonasAsync(True)
                End If
            End Using
        Catch ex As Exception
            MostrarError("Error al abrir formulario de edición", ex)
        End Try
    End Function

    Private Sub TbBuscar_TextChanged(sender As Object, e As EventArgs) Handles TbBuscar.TextChanged
        AplicarFiltro(TbBuscar.Text.Trim())
    End Sub

    Private Sub AplicarFiltro(textoBusqueda As String)
        If String.IsNullOrEmpty(textoBusqueda) Then
            dbPersonas.ResetLocalFilter()
            currentFilter = ""
        Else
            Dim filterExp As New StringBuilder()
            If DataGridView1 IsNot Nothing Then
                For Each col As DataGridViewColumn In DataGridView1.Columns
                    If col Is Nothing Then Continue For
                    If col.ValueType Is GetType(String) AndAlso col.Visible Then
                        If filterExp.Length > 0 Then filterExp.Append(" OR ")
                        filterExp.Append($"[{col.HeaderText}] LIKE '%{textoBusqueda.Replace("'", "''")}%'")
                    End If
                Next
            End If
            currentFilter = filterExp.ToString()
            dbPersonas.FilterLocally(currentFilter)
        End If

        If DataGridView1 IsNot Nothing Then
            DataGridView1.DataSource = dbPersonas.Data()
            ConfigurarColumnasDataGridView()
        End If
    End Sub

    Private Sub ConfigurarColumnasDataGridView()
        Dim cols As New List(Of Object())
        cols.Add({"ID", 50, True})
        cols.Add({"ÚLTIMA ACTUALIZACIÓN", 120, True})
        cols.Add({"EMPRESA", 100, True})
        cols.Add({"CÓDIGO", 100, True})
        cols.Add({"NOMBRES", 100, True})
        cols.Add({"APELLIDOS", 100, True})
        cols.Add({"DOCUMENTO", 100, True})
        cols.Add({"CARGO", 180, True})
        cols.Add({"CORREO ELECTRÓNICO", 200, True})
        cols.Add({"TELÉFONO", 100, True})
        cols.Add({"CELULAR", 100, True})
        cols.Add({"CIUDAD", 120, True})
        cols.Add({"DEPARTAMENTO", 120, True})
        cols.Add({"PAÍS", 120, True})
        cols.Add({"FECHA DE CREACIÓN", 120, True})

        If DataGridView1 Is Nothing Then Return

        For Each col In cols
            If DataGridView1.Columns.Contains(col(0)) Then
                DataGridView1.Columns(col(0)).Width = col(1)
                DataGridView1.Columns(col(0)).Visible = col(2)
            End If
        Next

        If DataGridView1.Rows.Count > 0 Then
            If DataGridView1.Columns.Contains("ÚLTIMA ACTUALIZACIÓN") Then
                DataGridView1.Columns("ÚLTIMA ACTUALIZACIÓN").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
            End If
            If DataGridView1.Columns.Contains("FECHA DE CREACIÓN") Then
                DataGridView1.Columns("FECHA DE CREACIÓN").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
            End If
        End If

        If DataGridView1.Columns.Contains("CÓDIGO") Then
            DataGridView1.Columns("CÓDIGO").SortMode = DataGridViewColumnSortMode.Automatic
        End If

        If DataGridView1.Columns.Contains("EMPRESA_ID") Then
            DataGridView1.Columns("EMPRESA_ID").Visible = False
        End If
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting
        Try
            Dim dgv = DirectCast(sender, DataGridView)
            If e.ColumnIndex >= 0 AndAlso e.ColumnIndex < dgv.Columns.Count Then
                Dim hdr = dgv.Columns(e.ColumnIndex).HeaderText
                If String.Equals(hdr, "CÓDIGO", StringComparison.OrdinalIgnoreCase) Then
                    If _codeFont IsNot Nothing Then e.CellStyle.Font = _codeFont
                    e.CellStyle.ForeColor = _codeForeColor
                End If
            End If
            dgv.LastUpdateColor("ÚLTIMA ACTUALIZACIÓN", sender, e)
        Catch ex As Exception
            Debug.WriteLine("DataGridView1_CellFormatting excepción: " & ex.Message)
        End Try
    End Sub

    Private Async Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        Await CargarPersonasAsync(True)
    End Sub

    Private Async Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        Await NuevaPersona()
    End Sub

    Private Async Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Por favor seleccione una persona para editar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        For Each row As DataGridViewRow In DataGridView1.SelectedRows
            Try
                Dim id = Convert.ToInt32(row.Cells("ID").Value)
                Await EditarPersona(id)
            Catch ex As Exception
                MostrarError("Error al abrir formulario de edición", ex)
            End Try
        Next
    End Sub

    Private Sub MostrarError(mensaje As String, ex As Exception)
        MessageBox.Show($"{mensaje}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Logger.Instance.Write($"PersonasContentView.MostrarError: {mensaje} - {ex.Message}", LogModel.LogType.Error)
    End Sub

    ' Capturar orden cuando el usuario hace click en la cabecera
    Private Sub DataGridView1_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.ColumnHeaderMouseClick
        Try
            Dim col = DataGridView1.Columns(e.ColumnIndex)
            currentSortColumn = col.Name
            currentSortDirection = DataGridView1.SortOrder
        Catch
        End Try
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
            Logger.Instance.Write($"PersonasContentView.ExportarArchivo inicio format={format} selectedOnly={selectedRowsOnly}", LogModel.LogType.AppModel)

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
                Logger.Instance.Write($"PersonasContentView.ExportarArchivo fin -> {filePath}", LogModel.LogType.AppModel)
            End Using

        Catch ex As Exception
            Logger.Instance.Write($"PersonasContentView.ExportarArchivo excepción: {ex.Message}", LogModel.LogType.Error)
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

            Logger.Instance.Write($"PersonasContentView.ShowExportSuccessMessage mostrado -> {filePath}", LogModel.LogType.AppModel)

            ' Ocultar después de 10 segundos
            Task.Delay(10000).ContinueWith(Sub()
                                               If Me.IsHandleCreated Then
                                                   Me.Invoke(Sub() LbLinkRoute.Visible = False)
                                               End If
                                           End Sub)
        Catch ex As Exception
            Logger.Instance.Write($"PersonasContentView.ShowExportSuccessMessage excepción: {ex.Message}", LogModel.LogType.Error)
            MessageBox.Show($"Archivo exportado: {filePath}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Sub

    Private Sub LbLinkRoute_Click(sender As Object, e As EventArgs)
        Dim filePath = DirectCast(sender, Label).Tag.ToString()
        If File.Exists(filePath) Then
            Process.Start("explorer.exe", $"/select, ""{filePath}""")
            Logger.Instance.Write($"PersonasContentView: abrir explorer -> {filePath}", LogModel.LogType.AppModel)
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