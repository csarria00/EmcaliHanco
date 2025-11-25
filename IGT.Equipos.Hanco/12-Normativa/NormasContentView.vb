Imports System.ComponentModel
Imports System.Drawing
Imports System.IO
Imports System.Text
Imports IGT.Equipos.Core

Public Class NormasContentView
    Private dbNormas As New DatabaseMySQL()
    Private currentFilter As String = ""

    Private Sub NormasContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarNormas()
    End Sub

    Private Sub CargarNormas(Optional mantenerFiltro As Boolean = False)
        Try
            If Not mantenerFiltro Then
                Dim query = $"SELECT * FROM {App.DatabaseName}vw_normas ORDER BY `FECHA DE CREACIÓN` DESC"

                If dbNormas.Get(query) Then
                    currentFilter = ""
                    DataGridView1.DataSource = dbNormas.Data()
                    ConfigurarColumnasDataGridView()
                    AplicarFormatosDataGridView()
                Else
                    MessageBox.Show("Error al cargar normas: " &
                                  If(dbNormas.Exception IsNot Nothing,
                                     dbNormas.Exception.Message,
                                     "Desconocido"))
                End If
            Else
                AplicarFiltro(currentFilter)
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ConfigurarColumnasDataGridView()
        ' Definir columnas según especificación
        Dim cols As New List(Of Object())
        cols.Add({"ID", 50, True})
        cols.Add({"ÚLTIMA ACTUALIZACIÓN", 120, True})
        cols.Add({"CLASE", 50, True})
        cols.Add({"COLOR", 80, True})
        cols.Add({"TENSIÓN", 50, True})
        cols.Add({"L280", 50, True})
        cols.Add({"L360", 50, True})
        cols.Add({"L410", 50, True})
        cols.Add({"L460", 50, True})
        cols.Add({"FECHA DE CREACIÓN", 120, True})

        ' Ocultar todas las columnas primero
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.Visible = False
        Next

        ' Mostrar y configurar solo las columnas necesarias
        For Each kvp In cols
            If DataGridView1.Columns.Contains(kvp(0)) Then
                With DataGridView1.Columns(kvp(0))
                    .Visible = True
                    .Width = kvp(1)
                    .HeaderText = kvp(0)
                End With
            End If
        Next

        ' Formato de fechas
        If DataGridView1.Columns.Contains("ÚLTIMA ACTUALIZACIÓN") Then
            DataGridView1.Columns("ÚLTIMA ACTUALIZACIÓN").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
        End If

        If DataGridView1.Columns.Contains("FECHA DE CREACIÓN") Then
            DataGridView1.Columns("FECHA DE CREACIÓN").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
        End If
    End Sub

    Private Sub AplicarFormatosDataGridView()
        If DataGridView1.Rows.Count = 0 Then Return

        For i As Integer = 0 To DataGridView1.Rows.Count - 1
            ' Formato para última actualización reciente
            Dim fechaActualizacionCell = DataGridView1.Rows(i).Cells("ÚLTIMA ACTUALIZACIÓN")
            If fechaActualizacionCell.Value IsNot Nothing Then
                Dim fechaActualizacion As DateTime
                If DateTime.TryParse(fechaActualizacionCell.Value.ToString(), fechaActualizacion) Then
                    If (DateTime.Now - fechaActualizacion).TotalHours < 24 Then
                        fechaActualizacionCell.Style.BackColor = App.BackColorInfo
                        fechaActualizacionCell.Style.ForeColor = App.ForeColorInfo
                    End If
                End If
            End If

            ' Formato para valores "NA"
            Dim camposCorriente As String() = {"L280", "L360", "L410", "L460"}
            For Each campo In camposCorriente
                Dim cell = DataGridView1.Rows(i).Cells(campo)
                If cell.Value IsNot Nothing AndAlso cell.Value.ToString() = "NA" Then
                    cell.Style.BackColor = App.BackColorSuccess
                    cell.Style.ForeColor = App.ForeColorSuccess
                End If
            Next

            ' Formato para columna CLASE
            Dim claseCell = DataGridView1.Rows(i).Cells("CLASE")
            If claseCell.Value IsNot Nothing Then
                Select Case claseCell.Value.ToString()
                    Case "00"
                        claseCell.Style.BackColor = Color.Beige
                        claseCell.Style.ForeColor = Color.Black
                    Case "0"
                        claseCell.Style.BackColor = Color.Red
                        claseCell.Style.ForeColor = Color.White
                    Case "1"
                        claseCell.Style.BackColor = Color.White
                        claseCell.Style.ForeColor = Color.Black
                    Case "2"
                        claseCell.Style.BackColor = Color.Yellow
                        claseCell.Style.ForeColor = Color.Black
                    Case "3"
                        claseCell.Style.BackColor = Color.Green
                        claseCell.Style.ForeColor = Color.White
                    Case "4"
                        claseCell.Style.BackColor = Color.Orange
                        claseCell.Style.ForeColor = Color.Black
                End Select
            End If

            ' Formato para columna COLOR
            Dim colorCell = DataGridView1.Rows(i).Cells("COLOR")
            If colorCell.Value IsNot Nothing Then
                Select Case colorCell.Value.ToString().ToUpper()
                    Case "BEIGE"
                        colorCell.Style.BackColor = Color.Beige
                        colorCell.Style.ForeColor = Color.Black
                    Case "ROJO"
                        colorCell.Style.BackColor = Color.Red
                        colorCell.Style.ForeColor = Color.White
                    Case "BLANCO"
                        colorCell.Style.BackColor = Color.White
                        colorCell.Style.ForeColor = Color.Black
                    Case "AMARILLO"
                        colorCell.Style.BackColor = Color.Yellow
                        colorCell.Style.ForeColor = Color.Black
                    Case "VERDE"
                        colorCell.Style.BackColor = Color.Green
                        colorCell.Style.ForeColor = Color.White
                    Case "NARANJA"
                        colorCell.Style.BackColor = Color.Orange
                        colorCell.Style.ForeColor = Color.Black
                    Case "AZUL"
                        colorCell.Style.BackColor = Color.Blue
                        colorCell.Style.ForeColor = Color.White
                End Select
            End If
        Next
    End Sub

    Private Sub TbBuscar_TextChanged(sender As Object, e As EventArgs) Handles TbBuscar.TextChanged
        AplicarFiltro(TbBuscar.Text.Trim())
    End Sub

    Private Sub AplicarFiltro(textoBusqueda As String)
        Try
            If dbNormas.Data() Is Nothing OrElse dbNormas.Data().Rows.Count = 0 Then
                Return
            End If

            If String.IsNullOrEmpty(textoBusqueda) Then
                DataGridView1.DataSource = dbNormas.Data()
                currentFilter = ""
                AplicarFormatosDataGridView()
                Return
            End If

            Dim vista As New DataView(dbNormas.Data())
            Dim filterExp As New StringBuilder()

            For Each col As DataGridViewColumn In DataGridView1.Columns
                If col.Visible AndAlso col.ValueType Is GetType(String) Then
                    If filterExp.Length > 0 Then
                        filterExp.Append(" OR ")
                    End If
                    filterExp.Append($"[{col.HeaderText}] LIKE '%{textoBusqueda.Replace("'", "''")}%'")
                End If
            Next

            vista.RowFilter = filterExp.ToString()
            currentFilter = filterExp.ToString()
            DataGridView1.DataSource = vista.ToTable()
            AplicarFormatosDataGridView()
        Catch ex As Exception
            MessageBox.Show("Error al aplicar filtro: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        CargarNormas()
    End Sub

    Private Sub DataGridView1_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles DataGridView1.DataBindingComplete
        AplicarFormatosDataGridView()
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting
        ' Formato para la última actualización
        DataGridView1.LastUpdateColor("ÚLTIMA ACTUALIZACIÓN", sender, e)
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
