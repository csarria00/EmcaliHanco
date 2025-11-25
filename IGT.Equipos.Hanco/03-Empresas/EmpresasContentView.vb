Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports System.Linq
Imports System.Drawing
Imports System.Threading.Tasks
Imports IGT.Equipos.Core
Imports System.Diagnostics

Public Class EmpresasContentView

    Private dbEmpresas As DatabaseMySQL = New DatabaseMySQL()
    Private currentFilter As String = String.Empty
    Private currentSortColumn As String = String.Empty
    Private currentSortDirection As SortOrder = SortOrder.None

    ' Estilo cacheado para la columna CÓDIGO
    Private _codeFont As Font = Nothing
    Private ReadOnly _codeForeColor As Color = Color.Blue

    Private Async Sub EmpresasContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Logger.Instance.Write("EmpresasContentView.Load inicio", LogModel.LogType.AppModel)
            Debug.WriteLine("EmpresasContentView.Load inicio")
        Catch
        End Try

        If DataGridView1 IsNot Nothing Then
            _codeFont = New Font(DataGridView1.Font, FontStyle.Bold)
            AddHandler DataGridView1.DataError, AddressOf DataGridView1_DataError
            AddHandler DataGridView1.ColumnHeaderMouseClick, AddressOf DataGridView1_ColumnHeaderMouseClick
        Else
            _codeFont = New Font(Me.Font, FontStyle.Bold)
        End If

        ' Carga inicial sin preservar estado
        Await CargarEmpresasAsync(False)

        Try
            Logger.Instance.Write("EmpresasContentView.Load fin", LogModel.LogType.AppModel)
            Debug.WriteLine("EmpresasContentView.Load fin")
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Recarga la tabla desde la BD (async). Si mantenerEstado=True preserva filtro/orden/selección/scroll.
    ''' </summary>
    Private Async Function CargarEmpresasAsync(mantenerEstado As Boolean) As Task
        Try
            Debug.WriteLine($"CargarEmpresasAsync inicio mantenerEstado={mantenerEstado}")

            ' Capturar estado actual
            Dim selectedIds As New List(Of Integer)
            Dim firstDisplayed As Integer = -1
            Dim sortColName As String = String.Empty
            Dim sortDir As SortOrder = SortOrder.None

            If DataGridView1 IsNot Nothing Then
                selectedIds = GetSelectedIds()
                Try
                    firstDisplayed = If(DataGridView1.FirstDisplayedScrollingRowIndex >= 0, DataGridView1.FirstDisplayedScrollingRowIndex, -1)
                Catch
                    firstDisplayed = -1
                End Try
                If DataGridView1.SortedColumn IsNot Nothing Then
                    sortColName = DataGridView1.SortedColumn.Name
                    sortDir = DataGridView1.SortOrder
                End If
            End If

            If Not mantenerEstado Then
                currentFilter = String.Empty
                currentSortColumn = "CÓDIGO"
                currentSortDirection = SortOrder.Ascending
            End If

            ' Forzar nueva instancia DB para asegurar datos frescos
            dbEmpresas = New DatabaseMySQL()

            ' Ejecutar consulta en hilo de fondo (no bloquear UI)
            Dim ok As Boolean = False
            Dim dt As DataTable = Nothing
            Await Task.Run(Sub()
                               ok = dbEmpresas.Select($"{App.DatabaseName}vw_empresas").Get()
                               If ok Then dt = dbEmpresas.Data()
                           End Sub)

            If Not ok OrElse dt Is Nothing Then
                Dim detalle = If(dbEmpresas.Exception IsNot Nothing, dbEmpresas.Exception.Message, "Desconocido")
                MessageBox.Show($"Error al cargar empresas: {detalle}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Debug.WriteLine($"CargarEmpresasAsync fallo: {detalle}")
                Return
            End If

            ' Rebind seguro con DataView para permitir filtrado cliente-side
            If DataGridView1 IsNot Nothing Then
                DataGridView1.SuspendLayout()
                Try
                    DataGridView1.DataSource = Nothing
                    DataGridView1.DataSource = dt.DefaultView
                    ConfigurarColumnasDataGridView()
                Finally
                    DataGridView1.ResumeLayout()
                End Try
            End If

            ' Reaplicar filtro guardado (cliente-side) si procede
            If mantenerEstado AndAlso Not String.IsNullOrWhiteSpace(currentFilter) Then
                dbEmpresas.FilterLocally(currentFilter)
                If DataGridView1 IsNot Nothing Then DataGridView1.DataSource = dbEmpresas.Data()
            End If

            ' Reaplicar orden (cliente-side)
            Dim applyCol = If(Not String.IsNullOrEmpty(sortColName), sortColName, If(DataGridView1 IsNot Nothing AndAlso DataGridView1.Columns.Contains("CÓDIGO"), "CÓDIGO", String.Empty))
            If Not String.IsNullOrEmpty(applyCol) AndAlso DataGridView1.Columns.Contains(applyCol) Then
                Dim col = DataGridView1.Columns(applyCol)
                Try
                    If sortDir = SortOrder.Ascending Then
                        DataGridView1.Sort(col, ListSortDirection.Ascending)
                        currentSortColumn = applyCol
                        currentSortDirection = SortOrder.Ascending
                    ElseIf sortDir = SortOrder.Descending Then
                        DataGridView1.Sort(col, ListSortDirection.Descending)
                        currentSortColumn = applyCol
                        currentSortDirection = SortOrder.Descending
                    ElseIf applyCol = "CÓDIGO" Then
                        DataGridView1.Sort(col, ListSortDirection.Ascending)
                        currentSortColumn = "CÓDIGO"
                        currentSortDirection = SortOrder.Ascending
                    End If
                Catch
                    ' Ignorar error de sort cliente-side
                End Try
            End If

            ' Restaurar selección por IDs
            RestoreSelection(selectedIds)

            ' Restaurar scroll
            If firstDisplayed >= 0 AndAlso DataGridView1.Rows.Count > 0 AndAlso firstDisplayed < DataGridView1.Rows.Count Then
                Try
                    DataGridView1.FirstDisplayedScrollingRowIndex = firstDisplayed
                Catch
                End Try
            End If

            ' Flash visual corto
            Await FlashGridAsync()

            Debug.WriteLine($"CargarEmpresasAsync fin registros={dt.Rows.Count}")
        Catch ex As Exception
            Debug.WriteLine("CargarEmpresasAsync excepción: " & ex.ToString())
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    ' Evitar cuadro de error del DataGridView en binding/formatting
    Private Sub DataGridView1_DataError(sender As Object, e As DataGridViewDataErrorEventArgs)
        Try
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

    Private Async Sub NuevaEmpresa()
        Try
            Using f As New EmpresaFormView(0, App.CrudType.Create)
                Dim dr = f.ShowDialog()
                If dr = DialogResult.OK OrElse f.WasSaved Then
                    Await CargarEmpresasAsync(True)
                End If
            End Using
        Catch ex As Exception
            MostrarError("Error al crear empresa", ex)
        End Try
    End Sub

    Private Async Sub EditarEmpresa(id As Integer)
        Try
            Using f As New EmpresaFormView(id, App.CrudType.Edit)
                Dim dr = f.ShowDialog()
                If dr = DialogResult.OK OrElse f.WasSaved Then
                    Await CargarEmpresasAsync(True)
                End If
            End Using
        Catch ex As Exception
            MostrarError("Error al editar empresa", ex)
        End Try
    End Sub

    Private Sub TbBuscar_TextChanged(sender As Object, e As EventArgs) Handles TbBuscar.TextChanged
        AplicarFiltro(TbBuscar.Text.Trim())
    End Sub

    Private Sub AplicarFiltro(textoBusqueda As String)
        If DataGridView1 Is Nothing Then Return
        If String.IsNullOrEmpty(textoBusqueda) Then
            dbEmpresas.ResetLocalFilter()
            currentFilter = String.Empty
        Else
            Dim filterExp As New StringBuilder()
            For Each col As DataGridViewColumn In DataGridView1.Columns
                If col Is Nothing Then Continue For
                If col.ValueType Is GetType(String) AndAlso col.Visible Then
                    If filterExp.Length > 0 Then filterExp.Append(" OR ")
                    filterExp.Append($"[{col.HeaderText}] LIKE '%{textoBusqueda.Replace("'", "''")}%'")
                End If
            Next
            currentFilter = filterExp.ToString()
            dbEmpresas.FilterLocally(currentFilter)
        End If
        DataGridView1.DataSource = dbEmpresas.Data()
        ConfigurarColumnasDataGridView()
    End Sub

    Private Sub ConfigurarColumnasDataGridView()
        If DataGridView1 Is Nothing Then Return

        Dim cols As New List(Of Object())
        cols.Add({"ID", 50, True})
        cols.Add({"ÚLTIMA ACTUALIZACIÓN", 120, True})
        cols.Add({"CÓDIGO", 100, True})
        cols.Add({"EMPRESA", 150, True})
        cols.Add({"RAZÓN SOCIAL", 150, True})
        cols.Add({"NIT", 100, True})
        cols.Add({"NOMBRES", 100, True})
        cols.Add({"APELLIDOS", 100, True})
        cols.Add({"TELÉFONO", 100, True})
        cols.Add({"DIRECCIÓN", 120, True})
        cols.Add({"CIUDAD", 120, True})
        cols.Add({"DEPARTAMENTO", 120, True})
        cols.Add({"PAÍS", 120, True})
        cols.Add({"FECHA DE CREACIÓN", 120, True})

        For Each col In cols
            If DataGridView1.Columns.Contains(col(0)) Then
                With DataGridView1.Columns(col(0))
                    .Visible = col(2)
                    If CInt(col(1)) > 0 Then .Width = CInt(col(1))
                    .HeaderText = CStr(col(0))
                End With
            End If
        Next

        If DataGridView1.Columns.Contains("ÚLTIMA ACTUALIZACIÓN") Then
            DataGridView1.Columns("ÚLTIMA ACTUALIZACIÓN").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
        End If
        If DataGridView1.Columns.Contains("FECHA DE CREACIÓN") Then
            DataGridView1.Columns("FECHA DE CREACIÓN").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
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
        Await CargarEmpresasAsync(True)
    End Sub

    Private Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        Logger.Instance.Write("EmpresasContentView: BtnNuevo_Click", LogModel.LogType.AppModel)
        NuevaEmpresa()
    End Sub

    Private Sub CrearNuevoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CrearNuevoToolStripMenuItem.Click
        Logger.Instance.Write("EmpresasContentView: CrearNuevoToolStripMenuItem_Click", LogModel.LogType.AppModel)
        NuevaEmpresa()
    End Sub

    Private Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        Logger.Instance.Write("EmpresasContentView: BtnEditar_Click", LogModel.LogType.AppModel)
        Debug.WriteLine("EmpresasContentView: BtnEditar_Click")
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show($"Por favor seleccione un id para editar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        For Each row In DataGridView1.SelectedRows
            Try
                Dim id = Convert.ToInt32(row.Cells("ID").Value)
                Me.EditarEmpresa(id)
            Catch ex As Exception
                MostrarError($"Error al abrir formulario de edición de empresas", ex)
            End Try
        Next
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
            Logger.Instance.Write($"ExportarArchivo inicio format={format} selectedOnly={selectedRowsOnly}", LogModel.LogType.AppModel)
            Debug.WriteLine($"ExportarArchivo inicio format={format} selectedOnly={selectedRowsOnly}")

            If selectedRowsOnly AndAlso DataGridView1.SelectedRows.Count = 0 Then
                MessageBox.Show("No hay filas seleccionadas para exportar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim contentType = Me.GetType().Name.Replace("ContentView", "").ToUpper()
            Dim filename = $"{Routes.Instance.Folder.Exportaciones}\{contentType}-{DateTime.Now:yyyyMMdd-HHmmss}"

            Using New WaitCursor(Me)
                Dim filePath = Await DataGridView1.ToFile(filename, format, selectedRowsOnly)
                Me.ShowExportSuccessMessage(filePath)
                Logger.Instance.Write($"ExportarArchivo fin -> {filePath}", LogModel.LogType.AppModel)
                Debug.WriteLine($"ExportarArchivo fin -> {filePath}")
            End Using

        Catch ex As Exception
            Logger.Instance.Write($"ExportarArchivo excepción: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine("ExportarArchivo excepción: " & ex.ToString())
            MessageBox.Show($"Error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
#End Region

    Private Sub MostrarError(mensaje As String, ex As Exception)
        MessageBox.Show($"{mensaje}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Logger.Instance.Write($"EmpresasContentView.MostrarError: {mensaje} - {ex.Message}", LogModel.LogType.Error)
        Debug.WriteLine($"EmpresasContentView.MostrarError: {mensaje} - {ex.ToString()}")
    End Sub

    Private Sub ShowExportSuccessMessage(filePath As String)
        Try
            If LbLinkRoute Is Nothing Then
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

            Logger.Instance.Write($"ShowExportSuccessMessage mostrado -> {filePath}", LogModel.LogType.AppModel)
            Debug.WriteLine($"ShowExportSuccessMessage mostrado -> {filePath}")

            Task.Delay(10000).ContinueWith(Sub()
                                               If Me.IsHandleCreated Then
                                                   Me.Invoke(Sub() LbLinkRoute.Visible = False)
                                               End If
                                           End Sub)
        Catch ex As Exception
            Logger.Instance.Write($"ShowExportSuccessMessage excepción: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine("ShowExportSuccessMessage excepción: " & ex.ToString())
            MessageBox.Show($"Archivo exportado: {filePath}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Sub

    Private Sub LbLinkRoute_Click(sender As Object, e As EventArgs)
        Dim filePath = DirectCast(sender, Label).Tag.ToString()
        If File.Exists(filePath) Then
            Process.Start("explorer.exe", $"/select, ""{filePath}""")
            Logger.Instance.Write($"EmpresasContentView: abrir explorer -> {filePath}", LogModel.LogType.AppModel)
            Debug.WriteLine($"EmpresasContentView: abrir explorer -> {filePath}")
        End If
    End Sub

    Private Sub LbLinkRoute_MouseEnter(sender As Object, e As EventArgs)
        DirectCast(sender, Label).ForeColor = Color.Red
    End Sub

    Private Sub LbLinkRoute_MouseLeave(sender As Object, e As EventArgs)
        DirectCast(sender, Label).ForeColor = Color.Blue
    End Sub

End Class

