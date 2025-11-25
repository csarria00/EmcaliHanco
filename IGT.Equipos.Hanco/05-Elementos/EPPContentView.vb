Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports System.Linq
Imports System.Drawing
Imports System.Threading.Tasks
Imports IGT.Equipos.Core

Public Class EPPContentView
    Private dbEpp As DatabaseMySQL = New DatabaseMySQL()
    Private currentFilter As String = String.Empty
    Private ReadOnly model As New EPPModel()

    ' Estado para preservar entre recargas
    Private currentSortColumn As String = String.Empty
    Private currentSortDirection As SortOrder = SortOrder.None

    Private _codeFont As Font = Nothing
    Private ReadOnly _codeForeColor As Color = Color.Blue

    Private Async Sub EPPContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Inicializar estilo de CÓDIGO
        If DataGridView1 IsNot Nothing Then
            _codeFont = New Font(DataGridView1.Font, FontStyle.Bold)
            AddHandler DataGridView1.DataError, AddressOf DataGridView1_DataError
        Else
            _codeFont = New Font(Me.Font, FontStyle.Bold)
        End If

        ' Inicializar selector de tipo (sin "Todos")
        CargarTiposEPP()

        ' Carga inicial (no mantener estado)
        Await CargarEPPAsync(False)
    End Sub

    Private Sub CargarTiposEPP()
        CbTipoEPP.Items.Clear()
        CbTipoEPP.Items.AddRange({"Guantes", "Mantas", "Botas", "Cobertores"})
        CbTipoEPP.SelectedIndex = 0 ' Guantes por defecto
    End Sub

    Private Async Sub CbTipoEPP_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbTipoEPP.SelectedIndexChanged
        If CbTipoEPP.SelectedItem IsNot Nothing Then
            model.CurrentTipoEPP = CbTipoEPP.SelectedItem.ToString()
            Await CargarEPPAsync(False)
        End If
    End Sub

    ''' <summary>
    ''' Carga datos desde la BD (async). Si mantenerEstado = True reaplica filtro/orden/selección/scroll.
    ''' </summary>
    Private Async Function CargarEPPAsync(mantenerEstado As Boolean) As Task
        Try
            Dim tipoSeleccionado = If(CbTipoEPP.SelectedItem IsNot Nothing, CbTipoEPP.SelectedItem.ToString(), "Guantes")

            ' Capturar estado actual antes de recargar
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
                ' Si hablamos de recarga limpia, resetear filtro guardado
                currentFilter = String.Empty
                currentSortColumn = "ÚLTIMA ACTUALIZACIÓN"
                currentSortDirection = SortOrder.Descending
            End If

            ' Forzar nueva instancia DB para evitar cualquier caché interno
            dbEpp = New DatabaseMySQL()

            ' Ejecutar la consulta en hilo de fondo, filtrando por tipo seleccionado
            Dim ok As Boolean = False
            Dim dt As DataTable = Nothing
            Await Task.Run(Sub()
                               ok = dbEpp.Select($"{App.DatabaseName}vw_{tipoSeleccionado.ToLower()}").Get()
                               If ok Then dt = dbEpp.Data()
                           End Sub)

            If Not ok OrElse dt Is Nothing Then
                MessageBox.Show($"Error al cargar {tipoSeleccionado}: " &
                                If(dbEpp.Exception IsNot Nothing, dbEpp.Exception.Message, "Desconocido"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Asignar DataSource (usar DefaultView para permitir filtrado/orden client-side)
            If DataGridView1 IsNot Nothing Then
                DataGridView1.SuspendLayout()
                Try
                    DataGridView1.DataSource = Nothing
                    DataGridView1.DataSource = dt.DefaultView
                    ConfigurarColumnasDataGridView()
                Finally
                    DataGridView1.ResumeLayout()
                End Try

                ' Reaplicar filtro guardado si procede
                If mantenerEstado AndAlso Not String.IsNullOrWhiteSpace(currentFilter) Then
                    dbEpp.FilterLocally(currentFilter)
                    If DataGridView1 IsNot Nothing Then DataGridView1.DataSource = dbEpp.Data()
                End If
            End If

            ' Reaplicar orden (cliente-side)
            Dim applyCol = If(Not String.IsNullOrEmpty(sortColName), sortColName, If(DataGridView1 IsNot Nothing AndAlso DataGridView1.Columns.Contains("ÚLTIMA ACTUALIZACIÓN"), "ÚLTIMA ACTUALIZACIÓN", String.Empty))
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
                    ElseIf applyCol = "ÚLTIMA ACTUALIZACIÓN" Then
                        DataGridView1.Sort(col, ListSortDirection.Descending)
                        currentSortColumn = "ÚLTIMA ACTUALIZACIÓN"
                        currentSortDirection = SortOrder.Descending
                    End If
                Catch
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

        Catch ex As Exception
            MessageBox.Show("Error al cargar elementos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    ' Evitar mensaje molesto en errores de cell binding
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
        Catch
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
        Catch
        End Try
    End Sub

    Private Sub TbBuscar_TextChanged(sender As Object, e As EventArgs) Handles TbBuscar.TextChanged
        AplicarFiltro(TbBuscar.Text.Trim())
    End Sub

    Private Sub AplicarFiltro(textoBusqueda As String)
        If DataGridView1 Is Nothing Then Return
        If String.IsNullOrEmpty(textoBusqueda) Then
            dbEpp.ResetLocalFilter()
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
            dbEpp.FilterLocally(currentFilter)
        End If
        DataGridView1.DataSource = dbEpp.Data()
        ConfigurarColumnasDataGridView()
    End Sub

    Private Sub ConfigurarColumnasDataGridView()
        If DataGridView1 Is Nothing Then Return

        ' Ajustes según model.Columns (header, width, visibility)
        For Each colDef In model.Columns
            Dim hdr = CStr(colDef(0))
            Dim width = CInt(colDef(1))
            Dim vis = CBool(colDef(2))
            If DataGridView1.Columns.Contains(hdr) Then
                With DataGridView1.Columns(hdr)
                    .Visible = vis
                    If width > 0 Then .Width = width
                    .HeaderText = hdr
                End With
            End If
        Next

        ' Formatos de fecha si existen
        If DataGridView1.Columns.Contains("ÚLTIMA ACTUALIZACIÓN") Then
            DataGridView1.Columns("ÚLTIMA ACTUALIZACIÓN").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
        End If
        If DataGridView1.Columns.Contains("FECHA DE CREACIÓN") Then
            DataGridView1.Columns("FECHA DE CREACIÓN").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
        End If

        ' Asegurar sorting de CÓDIGO
        If DataGridView1.Columns.Contains("CÓDIGO") Then
            DataGridView1.Columns("CÓDIGO").SortMode = DataGridViewColumnSortMode.Automatic
        End If
    End Sub

    Private Async Sub CrearSolicitudConElementosSeleccionados()
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Por favor seleccione al menos un EPP para generar la solicitud", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim elementosIds As New List(Of Integer)
        Dim solicitud = New SolicitudesModel
        For Each row As DataGridViewRow In DataGridView1.SelectedRows
            Dim id = Convert.ToInt32(row.Cells("ID").Value)
            Dim resp = Await Task.Run(Async Function()
                                          Return Await solicitud.ValidarSolicitudesAbiertasAsync(id)
                                      End Function)
            Dim tieneSolicitudAbierta = resp.Item1
            Dim mensaje = resp.Item2
            If tieneSolicitudAbierta Then
                MessageBox.Show($"{mensaje}", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                elementosIds.Add(id)
            End If
        Next

        If elementosIds.Count > 0 Then
            Dim formSolicitud As New SolicitudesFormView()
            formSolicitud.CargarElementos(elementosIds)
            If formSolicitud.ShowDialog() = DialogResult.OK Then
                Await CargarEPPAsync(True)
            End If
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
            ' Colorear última actualización si existe (helper extension)
            dgv.LastUpdateColor("ÚLTIMA ACTUALIZACIÓN", sender, e)
        Catch
        End Try
    End Sub

    ' Actualizar mantiene estado
    Private Async Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        Await CargarEPPAsync(True)
    End Sub

    Private Async Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        Try
            Dim tipo = If(CbTipoEPP.SelectedItem IsNot Nothing, CbTipoEPP.SelectedItem.ToString().ToLower(), "guantes")
            Select Case tipo
                Case "guantes"
                    Using f As New GuantesFormView(0, App.CrudType.Create)
                        If f.ShowDialog() = DialogResult.OK Then Await CargarEPPAsync(True)
                    End Using
                Case "mantas"
                    Using f As New MantasFormView(0, App.CrudType.Create)
                        If f.ShowDialog() = DialogResult.OK Then Await CargarEPPAsync(True)
                    End Using
                Case "botas"
                    Using f As New BotasFormView(0, App.CrudType.Create)
                        If f.ShowDialog() = DialogResult.OK Then Await CargarEPPAsync(True)
                    End Using
                Case "cobertores"
                    Using f As New CobertoresFormView(0, App.CrudType.Create)
                        If f.ShowDialog() = DialogResult.OK Then Await CargarEPPAsync(True)
                    End Using
                Case Else
                    MessageBox.Show("Tipo de EPP no soportado", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Select
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Por favor seleccione un elemento para editar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        For Each r As DataGridViewRow In DataGridView1.SelectedRows
            Try
                Dim id = Convert.ToInt32(r.Cells("ID").Value)
                Dim tipo = If(CbTipoEPP.SelectedItem IsNot Nothing, CbTipoEPP.SelectedItem.ToString().ToLower(), "guantes")
                Select Case tipo
                    Case "guantes"
                        Using f As New GuantesFormView(id, App.CrudType.Edit)
                            If f.ShowDialog() = DialogResult.OK Then Await CargarEPPAsync(True)
                        End Using
                    Case "mantas"
                        Using f As New MantasFormView(id, App.CrudType.Edit)
                            If f.ShowDialog() = DialogResult.OK Then Await CargarEPPAsync(True)
                        End Using
                    Case "botas"
                        Using f As New BotasFormView(id, App.CrudType.Edit)
                            If f.ShowDialog() = DialogResult.OK Then Await CargarEPPAsync(True)
                        End Using
                    Case "cobertores"
                        Using f As New CobertoresFormView(id, App.CrudType.Edit)
                            If f.ShowDialog() = DialogResult.OK Then Await CargarEPPAsync(True)
                        End Using
                    Case Else
                        MessageBox.Show("Tipo de EPP no soportado", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Select
            Catch ex As Exception
                MessageBox.Show("Error al abrir formulario de edición: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Next
    End Sub

    Private Sub BtnCrearSolicitud_Click(sender As Object, e As EventArgs) Handles BtnCrearSolicitud.Click
        CrearSolicitudConElementosSeleccionados()
    End Sub

    ' Eventos UI: actualizar estado de orden cuando usuario hace clic en cabecera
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
            If selectedRowsOnly AndAlso DataGridView1.SelectedRows.Count = 0 Then
                MessageBox.Show("No hay filas seleccionadas para exportar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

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

            Task.Delay(10000).ContinueWith(Sub()
                                               If Me.IsHandleCreated Then
                                                   Me.Invoke(Sub() LbLinkRoute.Visible = False)
                                               End If
                                           End Sub)
        Catch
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

    Private Async Sub ContextMenuStrip1_Opening(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ContextMenuStrip1.Opening
        Try
            BtnCrearSolicitud.Enabled = False
            If DataGridView1 Is Nothing OrElse DataGridView1.SelectedRows.Count = 0 Then Return

            Dim sm As New SolicitudesModel()
            ' Si alguna fila seleccionada tiene una solicitud abierta, deshabilitar
            For Each r As DataGridViewRow In DataGridView1.SelectedRows
                If r Is Nothing OrElse r.IsNewRow Then Continue For
                If Not DataGridView1.Columns.Contains("ID") Then Continue For

                Dim v = r.Cells("ID").Value
                If v Is Nothing OrElse IsDBNull(v) Then Continue For
                Dim id As Integer
                If Not Integer.TryParse(Convert.ToString(v), id) Then Continue For

                Dim resp = Await sm.ValidarSolicitudesAbiertasAsync(id)
                Dim tieneAbierta = resp.Item1
                If tieneAbierta Then
                    ' Si existe una solicitud abierta para este elemento, no permitir generar nueva
                    BtnCrearSolicitud.Enabled = False
                    Exit For
                Else
                    ' Si llegamos aquí y ninguna fila anterior tenía abierta, permitir
                    BtnCrearSolicitud.Enabled = True
                End If
            Next
        Catch ex As Exception
            ' En caso de error de validación, no permitir generar
            BtnCrearSolicitud.Enabled = False
        End Try
    End Sub

End Class