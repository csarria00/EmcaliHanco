Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports System.Linq
Imports System.Drawing
Imports System.Threading.Tasks
Imports IGT.Equipos.Core

Public Class SolicitudesContentView
    Private dbSolicitudes As DatabaseMySQL = New DatabaseMySQL()
    Private currentFilter As String = String.Empty   ' expresión RowFilter basada en nombres de columna
    Private ReadOnly model As New SolicitudesModel()
    Private currentSortColumn As String = String.Empty
    Private currentSortDirection As SortOrder = SortOrder.None

    Private _codeFont As Font = Nothing
    Private ReadOnly _codeForeColor As Color = Color.Blue

    Private Async Sub SolicitudesContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarTiposEPP()
        If DataGridView1 IsNot Nothing Then
            _codeFont = New Font(DataGridView1.Font, FontStyle.Bold)
            AddHandler DataGridView1.DataError, AddressOf DataGridView1_DataError
        Else
            _codeFont = New Font(Me.Font, FontStyle.Bold)
        End If

        Await CargarSolicitudesAsync(False)
    End Sub

    Private Sub CargarTiposEPP()
        CbTipoEPP.Items.Clear()
        CbTipoEPP.Items.AddRange({"Guantes", "Mantas", "Botas", "Cobertores"})
        CbTipoEPP.SelectedIndex = 0 ' Guantes por defecto
    End Sub

    Private Async Sub CbTipoEPP_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbTipoEPP.SelectedIndexChanged
        If CbTipoEPP.SelectedItem IsNot Nothing Then
            Await CargarSolicitudesAsync(False)
        End If
    End Sub

    Private Async Function CargarSolicitudesAsync(Optional mantenerFiltro As Boolean = False) As Task
        Try
            ' Guardar estado actual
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

            If Not mantenerFiltro Then
                currentFilter = String.Empty
                ' Orden inicial por ÚLTIMA ACTUALIZACIÓN descendente
                currentSortColumn = "ÚLTIMA ACTUALIZACIÓN"
                currentSortDirection = SortOrder.Descending
            End If

            Dim tipoEPP = If(CbTipoEPP.SelectedItem IsNot Nothing, CbTipoEPP.SelectedItem.ToString(), "Guantes")

            ' Forzar nueva instancia y cargar en background
            dbSolicitudes = New DatabaseMySQL()
            Dim ok As Boolean = False
            Dim dt As DataTable = Nothing
            Await Task.Run(Sub()
                               ok = dbSolicitudes.Select($"{App.DatabaseName}vw_solicitudes").Where("TIPO_ELEMENTO", "=", tipoEPP).Get()
                               If ok Then dt = dbSolicitudes.Data()
                           End Sub)

            If Not ok OrElse dt Is Nothing Then
                Dim detalle = If(dbSolicitudes.Exception IsNot Nothing, dbSolicitudes.Exception.Message, "Desconocido")
                MessageBox.Show($"Error al cargar solicitudes: {detalle}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Rebind seguro con DataView
            If DataGridView1 IsNot Nothing Then
                DataGridView1.SuspendLayout()
                Try
                    DataGridView1.DataSource = Nothing
                    DataGridView1.DataSource = dt.DefaultView
                    ConfigurarColumnasDataGridView()
                Finally
                    DataGridView1.ResumeLayout()
                End Try

                ' Reaplicar filtro guardado (RowFilter) si aplica
                If mantenerFiltro AndAlso Not String.IsNullOrWhiteSpace(currentFilter) Then
                    Try
                        Dim dv = DirectCast(DataGridView1.DataSource, DataView)
                        dv.RowFilter = currentFilter
                    Catch
                    End Try
                End If
            End If

            ' Reaplicar orden (cliente-side) — fallback a ÚLTIMA ACTUALIZACIÓN descendente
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
                    Else
                        ' No había orden previa: aplicar la orden inicial configurada
                        If String.Equals(currentSortColumn, "ÚLTIMA ACTUALIZACIÓN", StringComparison.OrdinalIgnoreCase) Then
                            DataGridView1.Sort(col, ListSortDirection.Descending)
                            currentSortColumn = "ÚLTIMA ACTUALIZACIÓN"
                            currentSortDirection = SortOrder.Descending
                        ElseIf applyCol = "CÓDIGO SOLICITUD" Then
                            DataGridView1.Sort(col, ListSortDirection.Ascending)
                            currentSortColumn = applyCol
                            currentSortDirection = SortOrder.Ascending
                        End If
                    End If
                Catch
                End Try
            End If

            ' Restaurar selección
            RestoreSelection(selectedIds)

            ' Restaurar scroll
            If firstDisplayed >= 0 AndAlso DataGridView1.Rows.Count > 0 AndAlso firstDisplayed < DataGridView1.Rows.Count Then
                Try
                    DataGridView1.FirstDisplayedScrollingRowIndex = firstDisplayed
                Catch
                End Try
            End If

            Await FlashGridAsync()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    ' Nuevo: método público para refrescar y forzar orden descendente por "ÚLTIMA ACTUALIZACIÓN"
    Public Async Function RefreshAndSortByLastUpdate(Optional mantenerFiltro As Boolean = True) As Task
        ' Reutiliza la lógica de carga y luego fuerza el orden por "ÚLTIMA ACTUALIZACIÓN" descendente
        Await CargarSolicitudesAsync(mantenerFiltro)
        Try
            If DataGridView1 IsNot Nothing AndAlso DataGridView1.Columns.Contains("ÚLTIMA ACTUALIZACIÓN") Then
                Dim col = DataGridView1.Columns("ÚLTIMA ACTUALIZACIÓN")
                DataGridView1.Sort(col, ListSortDirection.Descending)
                currentSortColumn = "ÚLTIMA ACTUALIZACIÓN"
                currentSortDirection = SortOrder.Descending
            End If
        Catch
            ' ignorar errores de ordenamiento
        End Try
    End Function

    Private Sub TbBuscar_TextChanged(sender As Object, e As EventArgs) Handles TbBuscar.TextChanged
        AplicarFiltro(TbBuscar.Text.Trim())
    End Sub

    Private Sub AplicarFiltro(textoBusqueda As String)
        If DataGridView1 Is Nothing OrElse DataGridView1.DataSource Is Nothing Then Return

        If String.IsNullOrEmpty(textoBusqueda) Then
            currentFilter = String.Empty
            If TypeOf DataGridView1.DataSource Is DataView Then
                DirectCast(DataGridView1.DataSource, DataView).RowFilter = String.Empty
            Else
                DataGridView1.DataSource = dbSolicitudes.Data()
            End If
            Return
        End If

        ' Construir RowFilter usando nombres de columna (col.Name)
        Dim filterExp As New StringBuilder()
        For Each col As DataGridViewColumn In DataGridView1.Columns
            If col Is Nothing Then Continue For
            If col.ValueType Is GetType(String) AndAlso col.Visible Then
                If filterExp.Length > 0 Then filterExp.Append(" OR ")
                filterExp.AppendFormat("{0} LIKE '%{1}%'", col.Name, textoBusqueda.Replace("'", "''"))
            End If
        Next

        currentFilter = filterExp.ToString()
        If TypeOf DataGridView1.DataSource Is DataView Then
            Try
                DirectCast(DataGridView1.DataSource, DataView).RowFilter = currentFilter
            Catch ex As Exception
                Debug.WriteLine("AplicarFiltro RowFilter error: " & ex.Message)
            End Try
        Else
            ' Crear DataView y aplicar RowFilter
            Dim dv As New DataView(dbSolicitudes.Data())
            Try
                dv.RowFilter = currentFilter
                DataGridView1.DataSource = dv
            Catch ex As Exception
                Debug.WriteLine("AplicarFiltro error creando DataView: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub ConfigurarColumnasDataGridView()
        If DataGridView1 Is Nothing Then Return

        ' Definición de columnas (header text y ancho)
        Dim cols As New List(Of Object())
        cols.Add({"ID", 50, False})
        cols.Add({"ÚLTIMA ACTUALIZACIÓN", 120, True})
        cols.Add({"CÓDIGO SOLICITUD", 140, True})
        cols.Add({"FECHA INGRESO", 140, True})
        cols.Add({"CÓDIGO DEL ELEMENTO", 120, True})
        cols.Add({"CLASE DEL ELEMENTO", 100, True})
        cols.Add({"TENSIÓN DEL ELEMENTO", 100, True})
        cols.Add({"TIPO_ELEMENTO", 100, True})
        cols.Add({"ATRIBUTOS", 150, True})
        cols.Add({"CORRIENTE DE FALLA", 100, True})
        cols.Add({"CÓDIGO DEL RESPONSABLE", 120, True})
        cols.Add({"CÓDIGO DE FUNCIONARIO", 120, True})
        cols.Add({"ESTADO DE LA SOLICITUD", 120, True})
        cols.Add({"OBSERVACIONES", 200, True})
        cols.Add({"GRUPO", 150, True})
        cols.Add({"FECHA DE CREACIÓN", 120, True})

        For Each colDef In cols
            If DataGridView1.Columns.Contains(colDef(0)) Then
                With DataGridView1.Columns(colDef(0))
                    .HeaderText = CStr(colDef(0))
                    .Visible = CBool(colDef(2))
                    If CInt(colDef(1)) > 0 Then .Width = CInt(colDef(1))
                End With
            End If
        Next

        ' Formatos de fecha
        If DataGridView1.Columns.Contains("ÚLTIMA ACTUALIZACIÓN") Then
            DataGridView1.Columns("ÚLTIMA ACTUALIZACIÓN").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
        End If
        If DataGridView1.Columns.Contains("FECHA DE CREACIÓN") Then
            DataGridView1.Columns("FECHA DE CREACIÓN").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
        End If

        ' Asegurar sort automático en códigos
        If DataGridView1.Columns.Contains("CÓDIGO SOLICITUD") Then
            DataGridView1.Columns("CÓDIGO SOLICITUD").SortMode = DataGridViewColumnSortMode.Automatic
        End If
        If DataGridView1.Columns.Contains("CÓDIGO DEL ELEMENTO") Then
            DataGridView1.Columns("CÓDIGO DEL ELEMENTO").SortMode = DataGridViewColumnSortMode.Automatic
        End If
    End Sub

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

    Private Async Function FlashGridAsync() As Task
        Try
            If DataGridView1 Is Nothing Then Return
            Dim originalBack As Color = DataGridView1.RowsDefaultCellStyle.BackColor
            Dim flashColor As Color = Color.LightYellow
            DataGridView1.RowsDefaultCellStyle.BackColor = flashColor
            DataGridView1.Refresh()
            Await Task.Delay(250)
            DataGridView1.RowsDefaultCellStyle.BackColor = originalBack
            DataGridView1.Refresh()
        Catch
        End Try
    End Function

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting
        Try
            Dim dgv = DirectCast(sender, DataGridView)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.ColumnIndex >= dgv.Columns.Count Then Return

            Dim hdr = dgv.Columns(e.ColumnIndex).HeaderText

            ' Resaltar CÓDIGO SOLICITUD y CÓDIGO DEL ELEMENTO
            If String.Equals(hdr, "CÓDIGO SOLICITUD", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(hdr, "CÓDIGO DEL ELEMENTO", StringComparison.OrdinalIgnoreCase) Then
                If _codeFont IsNot Nothing Then e.CellStyle.Font = _codeFont
                e.CellStyle.ForeColor = _codeForeColor
            End If

            ' Colorear estado ABIERTA/CERRADA
            If String.Equals(hdr, "ESTADO DE LA SOLICITUD", StringComparison.OrdinalIgnoreCase) Then
                Dim val = Convert.ToString(dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value)
                If String.Equals(val, "ABIERTA", StringComparison.OrdinalIgnoreCase) Then
                    e.CellStyle.BackColor = App.BackColorError
                    e.CellStyle.ForeColor = App.ForeColorError
                ElseIf String.Equals(val, "CERRADA", StringComparison.OrdinalIgnoreCase) Then
                    e.CellStyle.BackColor = App.BackColorSuccess
                    e.CellStyle.ForeColor = App.ForeColorSuccess
                End If
            End If

            dgv.LastUpdateColor("ÚLTIMA ACTUALIZACIÓN", sender, e)
        Catch ex As Exception
        End Try
    End Sub

    Private Async Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        Await CargarSolicitudesAsync(True)
    End Sub

    Private Async Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        Try
            Using f As New SolicitudesFormView(0, App.CrudType.Create)
                If f.ShowDialog() = DialogResult.OK Then
                    Await CargarSolicitudesAsync(True)
                End If
            End Using
        Catch ex As Exception
            MostrarError("Error al abrir formulario de creación de solicitud", ex)
        End Try
    End Sub

    Private Sub MostrarError(mensaje As String, ex As Exception)
        MessageBox.Show($"{mensaje}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

End Class