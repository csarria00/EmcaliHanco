Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports IGT.Equipos.Core

Public Class UsuariosContentView
    Private dbUsuarios As New DatabaseMySQL()
    Private currentFilter As String = ""

    Private Sub UsuariosContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarUsuarios()
    End Sub

    Private Sub CargarUsuarios(Optional mantenerFiltro As Boolean = False)
        Try
            If Not mantenerFiltro Then
                Dim query = $"SELECT * FROM {App.DatabaseName}vw_usuarios ORDER BY `FECHA DE CREACIÓN` DESC"

                If dbUsuarios.Get(query) Then
                    currentFilter = ""
                    DataGridView1.DataSource = dbUsuarios.Data()
                    ConfigurarColumnasDataGridView()
                Else
                    MessageBox.Show("Error al cargar usuarios: " &
                                  If(dbUsuarios.Exception IsNot Nothing,
                                     dbUsuarios.Exception.Message,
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
        cols.Add({"PERFIL DE USUARIO", 120, True})
        cols.Add({"CÓDIGO DE LA PERSONA", 100, True})
        cols.Add({"NOMBRE DEL USUARIO", 120, True})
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

    Private Sub TbBuscar_TextChanged(sender As Object, e As EventArgs) Handles TbBuscar.TextChanged
        AplicarFiltro(TbBuscar.Text.Trim())
    End Sub

    Private Sub AplicarFiltro(textoBusqueda As String)
        Try
            If dbUsuarios.Data() Is Nothing OrElse dbUsuarios.Data().Rows.Count = 0 Then
                Return
            End If

            If String.IsNullOrEmpty(textoBusqueda) Then
                DataGridView1.DataSource = dbUsuarios.Data()
                currentFilter = ""
                Return
            End If

            Dim vista As New DataView(dbUsuarios.Data())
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
        Catch ex As Exception
            MessageBox.Show("Error al aplicar filtro: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        CargarUsuarios()
    End Sub

    Private Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        CrearNuevoUsuario()
    End Sub

    Private Sub CrearNuevoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CrearNuevoToolStripMenuItem.Click
        CrearNuevoUsuario()
    End Sub

    Private Sub EditarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditarToolStripMenuItem.Click
        EditarUsuario()
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        If e.RowIndex >= 0 Then
            EditarUsuario()
        End If
    End Sub

    Private Sub CrearNuevoUsuario()
        Try
            Using f As New UsuariosFormView(0, App.CrudType.Create)
                If f.ShowDialog() = DialogResult.OK Then
                    CargarUsuarios()
                End If
            End Using
        Catch ex As Exception
            MostrarError("Error al abrir formulario de creación de usuario", ex)
        End Try
    End Sub

    Private Sub EditarUsuario()
        Try
            If DataGridView1.SelectedRows.Count = 0 Then
                MessageBox.Show("Por favor seleccione un usuario para editar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim usuarioId = Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("ID").Value)

            Using f As New UsuariosFormView(usuarioId, App.CrudType.Edit)
                If f.ShowDialog() = DialogResult.OK Then
                    CargarUsuarios()
                End If
            End Using
        Catch ex As Exception
            MostrarError("Error al abrir formulario de edición de usuario", ex)
        End Try
    End Sub

    Private Sub MostrarError(mensaje As String, ex As Exception)
        MessageBox.Show($"{mensaje}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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