Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.HancoDomain

Public Class InformesContentView
    Private dbInformes As New DatabaseMySQL()
    Private currentFilter As String = ""
    Private ReadOnly model As New InformesModel()
    Private currentAprobacionFilter As String = ""

    Private Sub InformesContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarFiltrosAprobacion()
        CargarInformes()
    End Sub

    Private Sub CargarFiltrosAprobacion()
        'CbAprobacion.Items.Clear()
        'CbAprobacion.Items.AddRange({"Todos", "APROBADO", "NO APROBADO", "PENDIENTE"})
        'CbAprobacion.SelectedIndex = 0 ' "Todos" por defecto
    End Sub

    'Private Sub CbAprobacion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbAprobacion.SelectedIndexChanged
    '    If CbAprobacion.SelectedItem IsNot Nothing Then
    '        CargarInformes()
    '    End If
    'End Sub

    Private Sub CargarInformes(Optional mantenerFiltro As Boolean = False)
        Try
            Dim aprobacionFiltro = ""   '"CbAprobacion.SelectedItem.ToString()
            Dim whereClause = "WHERE 1=1" ' Siempre verdadero para facilitar concatenación

            ' Aplicar filtro por aprobación si no es "Todos"
            If aprobacionFiltro <> "Todos" Then
                whereClause += $" AND `APROBACION` = '{aprobacionFiltro}'"
            End If

            If Not mantenerFiltro Then
                ' Usamos la vista vw_epr_informes que ya contiene todos los campos necesarios
                Dim query = $"SELECT * FROM {App.DatabaseName}vw_epr_informes {whereClause} ORDER BY `FECHA_GENERACION` DESC"

                If dbInformes.Get(query) Then
                    currentFilter = ""
                    DataGridView1.DataSource = dbInformes.Data()
                    ConfigurarColumnasDataGridView()
                    ActualizarContadores()
                Else
                    MessageBox.Show("Error al cargar informes: " &
                                  If(dbInformes.Exception IsNot Nothing,
                                     dbInformes.Exception.Message,
                                     "Desconocido"))
                End If
            Else
                AplicarFiltro(currentFilter)
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub TbBuscar_TextChanged(sender As Object, e As EventArgs) Handles TbBuscar.TextChanged
        AplicarFiltro(TbBuscar.Text.Trim())
    End Sub

    Private Sub AplicarFiltro(textoBusqueda As String)
        Try
            ' Primero asegurémonos de que tenemos datos
            If dbInformes.Data() Is Nothing OrElse dbInformes.Data().Rows.Count = 0 Then
                Return
            End If

            ' Si el texto de búsqueda está vacío, mostramos todos los datos
            If String.IsNullOrEmpty(textoBusqueda) Then
                DataGridView1.DataSource = dbInformes.Data()
                currentFilter = ""
                ActualizarContadores()
                Return
            End If

            ' Creamos una vista filtrada de los datos
            Dim vista As New DataView(dbInformes.Data())

            ' Construimos el filtro para todas las columnas visibles de tipo string
            Dim filterExp As New StringBuilder()
            For Each col As DataGridViewColumn In DataGridView1.Columns
                If col.Visible AndAlso (col.ValueType Is GetType(String) OrElse col.ValueType Is GetType(DateTime)) Then
                    If filterExp.Length > 0 Then
                        filterExp.Append(" OR ")
                    End If

                    If col.ValueType Is GetType(DateTime) Then
                        filterExp.Append($"[{col.HeaderText}] LIKE '%{textoBusqueda.Replace("'", "''")}%'")
                    Else
                        filterExp.Append($"[{col.HeaderText}] LIKE '%{textoBusqueda.Replace("'", "''")}%'")
                    End If
                End If
            Next

            ' Aplicamos el filtro a la vista
            vista.RowFilter = filterExp.ToString()
            currentFilter = filterExp.ToString()

            ' Asignamos la vista filtrada al DataGridView
            DataGridView1.DataSource = vista.ToTable()
            ActualizarContadores()
        Catch ex As Exception
            MessageBox.Show("Error al aplicar filtro: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ConfigurarColumnasDataGridView()
        ' Ocultar todas las columnas primero
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.Visible = False
        Next

        ' Mostrar y configurar solo las columnas necesarias
        For Each col In model.ColumnsInformes
            If DataGridView1.Columns.Contains(col(0)) Then
                With DataGridView1.Columns(col(0))
                    .Visible = col(2)
                    .Width = col(1)
                    .HeaderText = col(0)
                End With
            End If
        Next

        ' Formato de fechas
        If DataGridView1.Columns.Contains("FECHA_GENERACION") Then
            DataGridView1.Columns("FECHA_GENERACION").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
        End If

        If DataGridView1.Columns.Contains("FECHA_ENSAYO") Then
            DataGridView1.Columns("FECHA_ENSAYO").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
        End If

        If DataGridView1.Columns.Contains("FECHA_APROBACION") Then
            DataGridView1.Columns("FECHA_APROBACION").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
        End If

        ' Formato para valores numéricos
        Dim numericColumns As String() = {
            "CORRIENTE_MEDIA_A", "INCERTIDUMBRE_A",
            "CORRIENTE_MEDIA_B", "INCERTIDUMBRE_B",
            "TENSION_MEDIA", "INCERTIDUMBRE_TENSION",
            "TEMPERATURA_MEDIA", "INCERTIDUMBRE_TEMPERATURA",
            "HUMEDAD_MEDIA", "INCERTIDUMBRE_HUMEDAD",
            "TENSION_APLICADA", "TENSION_LIMITE", "CORRIENTE_LIMITE"
        }

        For Each colName In numericColumns
            If DataGridView1.Columns.Contains(colName) Then
                DataGridView1.Columns(colName).DefaultCellStyle.Format = "N2"
                DataGridView1.Columns(colName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
        Next

        ' Autoajustar columnas
        DataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells)
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting
        ' Resaltar filas según el estado de aprobación
        If e.RowIndex >= 0 AndAlso DataGridView1.Columns.Contains("APROBACION") Then
            Dim aprobacion = DataGridView1.Rows(e.RowIndex).Cells("APROBACION").Value?.ToString()
            If Not String.IsNullOrEmpty(aprobacion) Then
                Select Case aprobacion.ToUpper()
                    Case "APROBADO"
                        DataGridView1.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightGreen
                        DataGridView1.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.DarkGreen
                    Case "NO APROBADO"
                        DataGridView1.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightPink
                        DataGridView1.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.DarkRed
                    Case "PENDIENTE"
                        DataGridView1.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightYellow
                        DataGridView1.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.DarkOrange
                End Select
            End If
        End If

        ' Formato para fechas recientes
        DataGridView1.LastUpdateColor("FECHA_GENERACION", sender, e)
    End Sub

    Private Sub ActualizarContadores()
        Dim total = DataGridView1.Rows.Count
        Dim aprobados = 0
        Dim noAprobados = 0
        Dim pendientes = 0

        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.Cells("APROBACION").Value IsNot Nothing Then
                Select Case row.Cells("APROBACION").Value.ToString().ToUpper()
                    Case "APROBADO"
                        aprobados += 1
                    Case "NO APROBADO"
                        noAprobados += 1
                    Case "PENDIENTE"
                        pendientes += 1
                End Select
            End If
        Next

        'LblContador.Text = $"Total: {total} | Aprobados: {aprobados} | No Aprobados: {noAprobados} | Pendientes: {pendientes}"
    End Sub

    Private Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        CargarInformes()
    End Sub

    'Private Sub BtnVerInforme_Click(sender As Object, e As EventArgs) Handles BtnVerInforme.Click
    '    If DataGridView1.SelectedRows.Count = 0 Then
    '        MessageBox.Show("Por favor seleccione un informe para visualizar",
    '                  "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        Return
    '    End If

    '    Try
    '        Dim idInforme = Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("ID_INFORME").Value)
    '        Dim rutaPdf = DataGridView1.SelectedRows(0).Cells("RUTA_PDF").Value?.ToString()

    '        If String.IsNullOrEmpty(rutaPdf) OrElse Not File.Exists(rutaPdf) Then
    '            MessageBox.Show("El archivo PDF no existe o no está disponible.",
    '                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '            Return
    '        End If

    '        ' Abrir el PDF con el visor predeterminado del sistema
    '        Process.Start(rutaPdf)

    '    Catch ex As Exception
    '        MostrarError("Error al abrir el informe", ex)
    '    End Try
    'End Sub

    'Private Sub BtnGenerarInforme_Click(sender As Object, e As EventArgs) Handles BtnGenerarInforme.Click
    '    If DataGridView1.SelectedRows.Count = 0 Then
    '        MessageBox.Show("Por favor seleccione un ensayo para generar el informe",
    '                      "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        Return
    '    End If

    '    Try
    '        Dim idEnsayo = Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("ID_INFORME").Value)
    '        Dim informeModel As New EnsayosInformeModel(idEnsayo)

    '        Using New WaitCursor(Me)
    '            If informeModel.GenerarInformeCompletoAsync().GetAwaiter().GetResult() Then
    '                MessageBox.Show($"Informe generado correctamente: {informeModel.PdfFilePath}",
    '                              "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)

    '                ' Actualizar la lista de informes
    '                CargarInformes(True)

    '                ' Opcional: Abrir el PDF automáticamente
    '                Process.Start(informeModel.PdfFilePath)
    '            Else
    '                MessageBox.Show($"Error al generar el informe: {informeModel.ErrorMessage}",
    '                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '            End If
    '        End Using
    '    Catch ex As Exception
    '        MostrarError("Error al generar el informe", ex)
    '    End Try
    'End Sub

    'Private Sub BtnAprobarInforme_Click(sender As Object, e As EventArgs) Handles BtnAprobarInforme.Click
    '    If DataGridView1.SelectedRows.Count = 0 Then
    '        MessageBox.Show("Por favor seleccione un informe para aprobar",
    '                      "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        Return
    '    End If

    '    Try
    '        Dim idInforme = Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("ID_INFORME").Value)
    '        Dim codigoInforme = DataGridView1.SelectedRows(0).Cells("CODIGO_INFORME").Value.ToString()
    '        Dim estadoActual = DataGridView1.SelectedRows(0).Cells("APROBACION").Value.ToString()

    '        If estadoActual = "APROBADO" Then
    '            MessageBox.Show("Este informe ya está aprobado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            Return
    '        End If

    '        Dim resultado = MessageBox.Show($"¿Está seguro que desea aprobar el informe {codigoInforme}?",
    '                                     "Confirmar Aprobación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

    '        If resultado = DialogResult.Yes Then
    '            If ActualizarEstadoAprobacion(idInforme, "APROBADO") Then
    '                MessageBox.Show("Informe aprobado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '                CargarInformes(True)
    '            Else
    '                MessageBox.Show("Error al aprobar el informe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '            End If
    '        End If

    '    Catch ex As Exception
    '        MostrarError("Error al aprobar el informe", ex)
    '    End Try
    'End Sub

    'Private Sub BtnRechazarInforme_Click(sender As Object, e As EventArgs) Handles BtnRechazarInforme.Click
    '    If DataGridView1.SelectedRows.Count = 0 Then
    '        MessageBox.Show("Por favor seleccione un informe para rechazar",
    '                      "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        Return
    '    End If

    '    Try
    '        Dim idInforme = Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("ID_INFORME").Value)
    '        Dim codigoInforme = DataGridView1.SelectedRows(0).Cells("CODIGO_INFORME").Value.ToString()
    '        Dim estadoActual = DataGridView1.SelectedRows(0).Cells("APROBACION").Value.ToString()

    '        If estadoActual = "NO APROBADO" Then
    '            MessageBox.Show("Este informe ya está rechazado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            Return
    '        End If

    '        Dim resultado = MessageBox.Show($"¿Está seguro que desea rechazar el informe {codigoInforme}?",
    '                                     "Confirmar Rechazo", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

    '        If resultado = DialogResult.Yes Then
    '            If ActualizarEstadoAprobacion(idInforme, "NO APROBADO") Then
    '                MessageBox.Show("Informe rechazado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '                CargarInformes(True)
    '            Else
    '                MessageBox.Show("Error al rechazar el informe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '            End If
    '        End If

    '    Catch ex As Exception
    '        MostrarError("Error al rechazar el informe", ex)
    '    End Try
    'End Sub

    Private Function ActualizarEstadoAprobacion(idInforme As Integer, nuevoEstado As String) As Boolean
        Try
            Dim db As New DatabaseMySQL()
            Dim query = $"
                UPDATE {App.DatabaseName}tbl_informes_ensayos 
                SET aprobacion = '{nuevoEstado}', 
                    usuario_aprueba_id = {SessionManager.CurrentSession.Id},
                    fecha_aprobacion = NOW()
                WHERE id = {idInforme}"

            Return db.ExecuteNonQuery() > 0
        Catch ex As Exception
            Return False
        End Try
    End Function

    'Private Sub BtnVerDetalles_Click(sender As Object, e As EventArgs) Handles BtnVerDetalles.Click
    '    If DataGridView1.SelectedRows.Count = 0 Then
    '        MessageBox.Show("Por favor seleccione un informe para ver los detalles",
    '                      "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        Return
    '    End If

    '    Try
    '        Dim idInforme = Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("ID_INFORME").Value)

    '        ' Crear y mostrar el modelo con los detalles del informe
    '        Dim informeModel As New InformesModel()
    '        If informeModel.CargarInformePorId(idInforme) Then
    '            Using detalleForm As New InformeDetalleForm(informeModel)
    '                detalleForm.ShowDialog()
    '            End Using
    '        Else
    '            MessageBox.Show("No se pudieron cargar los detalles del informe",
    '                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        End If

    '    Catch ex As Exception
    '        MostrarError("Error al cargar detalles del informe", ex)
    '    End Try
    'End Sub

    Private Sub MostrarError(mensaje As String, ex As Exception)
        MessageBox.Show($"{mensaje}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

    Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        ' Habilitar/deshabilitar botones según la selección
        Dim tieneSeleccion = DataGridView1.SelectedRows.Count > 0
        'BtnVerInforme.Enabled = tieneSeleccion
        'BtnGenerarInforme.Enabled = tieneSeleccion
        'BtnAprobarInforme.Enabled = tieneSeleccion
        'BtnRechazarInforme.Enabled = tieneSeleccion
        'BtnVerDetalles.Enabled = tieneSeleccion
    End Sub

    'Private Sub BtnFiltroAprobados_Click(sender As Object, e As EventArgs) Handles BtnFiltroAprobados.Click
    '    CbAprobacion.SelectedItem = "APROBADO"
    'End Sub

    'Private Sub BtnFiltroNoAprobados_Click(sender As Object, e As EventArgs) Handles BtnFiltroNoAprobados.Click
    '    CbAprobacion.SelectedItem = "NO APROBADO"
    'End Sub

    'Private Sub BtnFiltroPendientes_Click(sender As Object, e As EventArgs) Handles BtnFiltroPendientes.Click
    '    CbAprobacion.SelectedItem = "PENDIENTE"
    'End Sub

    'Private Sub BtnFiltroTodos_Click(sender As Object, e As EventArgs) Handles BtnFiltroTodos.Click
    '    CbAprobacion.SelectedItem = "Todos"
    'End Sub
End Class