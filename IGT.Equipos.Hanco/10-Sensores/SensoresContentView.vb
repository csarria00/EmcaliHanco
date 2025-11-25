Imports System.IO
Imports System.Threading.Tasks
Imports IGT.Equipos.Core

Public Class SensoresContentView
    Private ReadOnly _model As New SensoresModel()
    Private _dtSensores As New DataTable()

    Private Sub SensoresContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _dtSensores = New DataTable() ' Inicializar el DataTable
        ConfigureForm()
        CargarSensoresHoy()
    End Sub

    Private Sub ConfigureForm()
        ' Configurar DateTimePickers con valores por defecto
        DateTimePicker1.Value = DateTime.Today
        DateTimePicker2.Value = DateTime.Today

        ' Configurar formato de fechas
        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm:ss"
        DateTimePicker2.Format = DateTimePickerFormat.Custom
        DateTimePicker2.CustomFormat = "yyyy-MM-dd HH:mm:ss"

        ' Configurar eventos
        AddHandler BtnSearch.Click, AddressOf BtnSearch_Click
        AddHandler BtnActualizar.Click, AddressOf BtnActualizar_Click
        AddHandler BtnToday.Click, AddressOf BtnToday_Click
    End Sub

    Private Async Sub BtnSearch_Click(sender As Object, e As EventArgs)
        Await BuscarSensores()
    End Sub

    Private Async Sub BtnActualizar_Click(sender As Object, e As EventArgs)
        Await CargarTodosSensores()
    End Sub

    Private Async Sub BtnToday_Click(sender As Object, e As EventArgs)
        Await CargarSensoresHoy()
    End Sub

    Private Async Function BuscarSensores() As Task
        Try
            Using New WaitCursor(Me)
                Dim fechaInicio As DateTime = DateTimePicker1.Value
                Dim fechaFin As DateTime = DateTimePicker2.Value

                If fechaInicio > fechaFin Then
                    MessageBox.Show("La fecha inicial no puede ser mayor que la fecha final",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                _dtSensores = Await _model.CargarSensoresAsync(fechaInicio, fechaFin)
                MostrarDatosSensores()
                'MostrarEstadisticas()
            End Using
        Catch ex As Exception
            'MostrarError("Error al buscar sensores", ex)
        End Try
    End Function

    Private Async Function CargarTodosSensores() As Task
        Try
            Using New WaitCursor(Me)
                _dtSensores = Await _model.CargarTodosSensoresAsync()
                MostrarDatosSensores()
                'MostrarEstadisticas()

                ' Resetear DateTimePickers
                If _dtSensores.Rows.Count Then
                    DateTimePicker1.Value = Convert.ToDateTime(_dtSensores.Rows(_dtSensores.Rows.Count - 1)("FECHA CREACIÓN"))
                    DateTimePicker2.Value = Convert.ToDateTime(_dtSensores.Rows(0)("FECHA CREACIÓN"))
                Else
                    DateTimePicker1.Value = DateTime.Today
                    DateTimePicker2.Value = DateTime.Today
                End If
            End Using
        Catch ex As Exception
            MostrarError("Error al cargar sensores", ex)
        End Try
    End Function

    Private Async Function CargarSensoresHoy() As Task
        Try
            Using New WaitCursor(Me)
                _dtSensores = Await _model.CargarSensoresHoyAsync()
                MostrarDatosSensores()
                'MostrarEstadisticas()

                ' Setear DateTimePickers a hoy
                DateTimePicker1.Value = DateTime.Today
                DateTimePicker2.Value = DateTime.Today
            End Using
        Catch ex As Exception
            MostrarError("Error al cargar sensores de hoy", ex)
        End Try
    End Function

    Private Sub MostrarDatosSensores()
        Try
            ' Suspender el layout para mejor rendimiento
            DataGridView1.SuspendLayout()

            ' Limpiar el DataSource primero
            DataGridView1.DataSource = Nothing

            ' Verificar que hay datos
            If _dtSensores Is Nothing OrElse _dtSensores.Rows.Count = 0 Then
                DataGridView1.ResumeLayout()
                Return
            End If

            ' Asegurar existencia de la columna de estado
            If Not _dtSensores.Columns.Contains("ESTADO SENSOR") Then
                _dtSensores.Columns.Add("ESTADO SENSOR", GetType(String))
            End If

            ' Rellenar columna de estado para cada fila (usar valores ya presentes en la tabla)
            For Each row As DataRow In _dtSensores.Rows
                Try
                    Dim temp1 As Single = If(row.Table.Columns.Contains("TEMPERATURA 1 (°C)") AndAlso row("TEMPERATURA 1 (°C)") IsNot DBNull.Value, Convert.ToSingle(row("TEMPERATURA 1 (°C)")), Single.NaN)
                    Dim hum1 As Single = If(
                            row.Table.Columns.Contains("HUMEDAD 1 (%)") AndAlso row("HUMEDAD 1 (%)") IsNot DBNull.Value,
                            Convert.ToSingle(row("HUMEDAD 1 (%)").ToString().Replace(")", "")),
                            Single.NaN
                        )
                Catch ex As Exception
                    ' compatibilidad con distintos nombres de columnas en algunas vistas
                End Try
            Next

            ' Mejor leer con nombres robustos y calcular estado
            For Each row As DataRow In _dtSensores.Rows
                Dim temp1 As Single = GetSingleSafe(row, "TEMPERATURA 1 (°C)")
                Dim hum1 As Single = GetSingleSafe(row, "HUMEDAD 1 (%)")
                Dim temp2 As Single = GetSingleSafe(row, "TEMPERATURA 2 (°C)")
                Dim hum2 As Single = GetSingleSafe(row, "HUMEDAD 2 (%)")

                Dim estado = DetermineSensorState(temp1, hum1, temp2, hum2)
                row("ESTADO SENSOR") = estado
            Next

            ' Usar DataView en lugar de DataTable directamente
            Dim dataView As New DataView(_dtSensores)
            DataGridView1.DataSource = dataView

            ConfigurarColumnasDataGridView()
        Catch ex As Exception
            Debug.WriteLine($"Error en MostrarDatosSensores: {ex.Message}")
        Finally
            DataGridView1.ResumeLayout()
        End Try
    End Sub

    Private Sub ConfigurarColumnasDataGridView()
        ' Ocultar todas las columnas primero
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.Visible = False
        Next

        ' Mostrar y configurar solo las columnas necesarias
        ' Añadimos la columna "ESTADO SENSOR" para poder filtrar/identificar rápidamente
        Dim colsToShow As New List(Of Object()) From {
            New Object() {"FECHA CREACIÓN", 150, True},
            New Object() {"TEMPERATURA 1 (°C)", 120, True},
            New Object() {"HUMEDAD 1 (%)", 120, True},
            New Object() {"TEMPERATURA 2 (°C)", 120, True},
            New Object() {"HUMEDAD 2 (%)", 120, True},
            New Object() {"ESTADO SENSOR", 120, True},
            New Object() {"ÚLTIMA ACTUALIZACIÓN", 150, True}
        }

        For Each colDef In colsToShow
            If DataGridView1.Columns.Contains(colDef(0)) Then
                With DataGridView1.Columns(colDef(0))
                    .Visible = CBool(colDef(2))
                    .Width = CInt(colDef(1))
                    .HeaderText = CStr(colDef(0))
                End With
            End If
        Next

        ' Formato de números
        If DataGridView1.Columns.Contains("TEMPERATURA 1 (°C)") Then
            DataGridView1.Columns("TEMPERATURA 1 (°C)").DefaultCellStyle.Format = "F2"
        End If
        If DataGridView1.Columns.Contains("HUMEDAD 1 (%)") Then
            DataGridView1.Columns("HUMEDAD 1 (%)").DefaultCellStyle.Format = "F2"
        End If
        If DataGridView1.Columns.Contains("TEMPERATURA 2 (°C)") Then
            DataGridView1.Columns("TEMPERATURA 2 (°C)").DefaultCellStyle.Format = "F2"
        End If
        If DataGridView1.Columns.Contains("HUMEDAD 2 (%)") Then
            DataGridView1.Columns("HUMEDAD 2 (%)").DefaultCellStyle.Format = "F2"
        End If

        ' Permitir ordenar por ESTADO SENSOR para filtrado rápido
        If DataGridView1.Columns.Contains("ESTADO SENSOR") Then
            DataGridView1.Columns("ESTADO SENSOR").SortMode = DataGridViewColumnSortMode.Automatic
        End If
    End Sub

    'Private Sub MostrarEstadisticas()
    '    If _dtSensores.Rows.Count = 0 Then
    '        LbPromedios.Text = "Promedios: No hay datos"
    '        LbMaximos.Text = "Máximos: No hay datos"
    '        LbMinimos.Text = "Mínimos: No hay datos"
    '        Return
    '    End If

    '    Dim promedios = _model.CalcularPromedios(_dtSensores)
    '    Dim maximos = _model.ObtenerMaximos(_dtSensores)
    '    Dim minimos = _model.ObtenerMinimos(_dtSensores)

    '    LbPromedios.Text = $"Promedios: T1={promedios.temp1Prom:F2}°C, H1={promedios.hum1Prom:F2}%, " &
    '                      $"T2={promedios.temp2Prom:F2}°C, H2={promedios.hum2Prom:F2}%"

    '    LbMaximos.Text = $"Máximos: T1={maximos.temp1Max:F2}°C, H1={maximos.hum1Max:F2}%, " &
    '                    $"T2={maximos.temp2Max:F2}°C, H2={maximos.hum2Max:F2}%"

    '    LbMinimos.Text = $"Mínimos: T1={minimos.temp1Min:F2}°C, H1={minimos.hum1Min:F2}%, " &
    '                    $"T2={minimos.temp2Min:F2}°C, H2={minimos.hum2Min:F2}%"
    'End Sub

    Private Sub MostrarError(mensaje As String, ex As Exception)
        MessageBox.Show($"{mensaje}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting
        ' Verificar que los índices sean válidos y que haya datos
        If e.RowIndex < 0 OrElse e.RowIndex >= DataGridView1.Rows.Count Then
            Return
        End If

        If e.ColumnIndex < 0 OrElse e.ColumnIndex >= DataGridView1.Columns.Count Then
            Return
        End If

        ' Verificar que la fila existe en el DataSource
        If _dtSensores Is Nothing OrElse _dtSensores.Rows.Count = 0 Then
            Return
        End If

        If e.RowIndex >= _dtSensores.Rows.Count Then
            Return
        End If

        If DataGridView1.Rows(e.RowIndex).IsNewRow Then
            Return
        End If

        Try
            Dim columnName = DataGridView1.Columns(e.ColumnIndex).Name
            If e.Value Is Nothing OrElse IsDBNull(e.Value) Then
                Return
            End If

            ' Definiciones de rangos
            Dim tempAcceptMin As Single = 23.0F - 5.0F   ' 18
            Dim tempAcceptMax As Single = 23.0F + 5.0F   ' 28
            Dim humAcceptMin As Single = 60.0F - 15.0F   ' 45
            Dim humAcceptMax As Single = 60.0F + 15.0F   ' 75

            Dim erroneousLow As Single = 15.0F
            Dim erroneousHigh As Single = 85.0F

            If columnName.ToUpper().Contains("TEMPERATURA") Then
                Dim valor = Convert.ToSingle(e.Value)
                ' Casos posiblemente errados (muy fuera de rango físico esperado)
                If valor <= erroneousLow OrElse valor >= erroneousHigh Then
                    e.CellStyle.BackColor = Color.LightCoral
                    e.CellStyle.ForeColor = Color.DarkRed
                    ' Fuera del rango aceptable para ensayo pero no necesariamente errado
                ElseIf valor < tempAcceptMin OrElse valor > tempAcceptMax Then
                    e.CellStyle.BackColor = Color.LightYellow
                    e.CellStyle.ForeColor = Color.DarkGoldenrod
                Else
                    ' Dentro de rango aceptable: restablecer estilo por defecto
                    e.CellStyle.BackColor = Color.White
                    e.CellStyle.ForeColor = Color.Black
                End If

            ElseIf columnName.ToUpper().Contains("HUMEDAD") Then
                Dim valor = Convert.ToSingle(e.Value)
                If valor <= erroneousLow OrElse valor >= erroneousHigh Then
                    e.CellStyle.BackColor = Color.LightCoral
                    e.CellStyle.ForeColor = Color.DarkRed
                ElseIf valor < humAcceptMin OrElse valor > humAcceptMax Then
                    e.CellStyle.BackColor = Color.LightYellow
                    e.CellStyle.ForeColor = Color.DarkGoldenrod
                Else
                    e.CellStyle.BackColor = Color.White
                    e.CellStyle.ForeColor = Color.Black
                End If
            End If

        Catch ex As Exception
            ' Ignorar errores de formato y evitar excepciones en UI
            Debug.WriteLine("Error en CellFormatting sensores: " & ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles DataGridView1.DataError
        ' Manejar errores de datos de forma silenciosa
        Debug.WriteLine($"Error de DataGridView: {e.Exception.Message}")
        e.ThrowException = False ' Esto previene que se muestre el diálogo de error por defecto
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

    ' Helper: obtiene un Single seguro desde DataRow (gestiona DBNull y nombres alternativos)
    Private Function GetSingleSafe(row As DataRow, columnName As String) As Single
        Try
            If row.Table.Columns.Contains(columnName) AndAlso row(columnName) IsNot DBNull.Value Then
                Return Convert.ToSingle(row(columnName))
            End If
        Catch
        End Try
        Return Single.NaN
    End Function

    ' Determina estado global a partir de las dos lecturas de sensores
    ' Resultado: "OK", "FUERA", "POSIBLE ERROR"
    Private Function DetermineSensorState(temp1 As Single, hum1 As Single, temp2 As Single, hum2 As Single) As String
        ' Rangos aceptables
        Dim tempAcceptMin As Single = 23.0F - 5.0F   ' 18
        Dim tempAcceptMax As Single = 23.0F + 5.0F   ' 28
        Dim humAcceptMin As Single = 60.0F - 15.0F   ' 45
        Dim humAcceptMax As Single = 60.0F + 15.0F   ' 75

        Dim erroneousLow As Single = 15.0F
        Dim erroneousHigh As Single = 85.0F

        ' Evalúa un sensor individual
        Dim FunctionSensor = Function(t As Single, h As Single) As Integer
                                 ' 0 = OK, 1 = FUERA, 2 = POSIBLE ERROR, 3 = UNKNOWN (no datos)
                                 If Single.IsNaN(t) AndAlso Single.IsNaN(h) Then Return 3
                                 Dim worst As Integer = 0
                                 Try
                                     If Not Single.IsNaN(t) Then
                                         If t <= erroneousLow OrElse t >= erroneousHigh Then Return 2
                                         If t < tempAcceptMin OrElse t > tempAcceptMax Then worst = Math.Max(worst, 1)
                                     End If
                                     If Not Single.IsNaN(h) Then
                                         If h <= erroneousLow OrElse h >= erroneousHigh Then Return 2
                                         If h < humAcceptMin OrElse h > humAcceptMax Then worst = Math.Max(worst, 1)
                                     End If
                                 Catch
                                 End Try
                                 Return worst
                             End Function

        Dim s1 = FunctionSensor(temp1, hum1)
        Dim s2 = FunctionSensor(temp2, hum2)

        ' Si alguno es POSIBLE ERROR -> POSIBLE ERROR
        If s1 = 2 Or s2 = 2 Then Return "POSIBLE ERROR"
        ' Si alguno es FUERA -> FUERA
        If s1 = 1 Or s2 = 1 Then Return "FUERA"
        ' Si ambos desconocidos -> FUERA (mejor alerta)
        If s1 = 3 And s2 = 3 Then Return "FUERA"
        ' Sino OK
        Return "OK"
    End Function

End Class
