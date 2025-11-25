Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports System.Windows.Forms.DataVisualization.Charting
Imports IGT.Equipos.Hanco.HancoDomain
Imports System.Drawing

Public Class ChartContentView
    Inherits Form

    Private _charts As New Dictionary(Of Integer, Chart)
    Private _maxValues As New Dictionary(Of Integer, Single)
    Private _currentPoints As New Dictionary(Of Integer, Integer)
    Private _targetValues As New Dictionary(Of Integer, Single)
    Private _dataPoints As New Dictionary(Of Integer, List(Of DataPoint))
    Private _samplingRate As Integer = 5
    Private _originalChartPositions As New Dictionary(Of Chart, TableLayoutPanelCellPosition)
    Private _isChartDocked As New Dictionary(Of Chart, Boolean)
    Private _dockedChart As Chart = Nothing

    ' Nuevas variables para el chart de temperatura/humedad
    Private _tempHumData As New List(Of (timestamp As DateTime, temp1 As Single, hum1 As Single, temp2 As Single, hum2 As Single))()
    Private _tempHumMaxPoints As Integer = 1440 ' 24 horas * 60 minutos (máximo 24 horas de datos)

    Public Sub New()
        InitializeComponent()
        InitializeCharts()
        InitializeDockingSystem()
        InitializeTempHumChart()
    End Sub

    Private Sub InitializeCharts()
        For i As Integer = 1 To 10 ' Ahora 10 charts
            _charts.Add(i, GetChartByIndex(i))
            _maxValues.Add(i, 0)
            _currentPoints.Add(i, 0)
            _targetValues.Add(i, 0)
            _dataPoints.Add(i, New List(Of DataPoint)())
            _charts(i).Tag = i

            If i <= 8 Then
                SetupCurrentChart(_charts(i), $"Posición {i}")
            ElseIf i = 9 Then
                SetupTensionChart(_charts(i), "Tensión")
            ElseIf i = 10 Then
                SetupTempHumChart(_charts(i), "Sensores")
            End If
        Next
    End Sub

    Private Sub InitializeTempHumChart()
        ' Configurar posición del chart 10 en el TableLayoutPanel
        TableLayoutPanel1.Controls.Add(_charts(10), 4, 1) ' Columna 4, Fila 1 (0-based)
        TableLayoutPanel1.SetRowSpan(_charts(10), 1)
        TableLayoutPanel1.SetColumnSpan(_charts(10), 1)
    End Sub

    Public Sub InitializeTempHumFromDb(Optional count As Integer = 30)
        Try
            ' Intentar usar método del modelo SensoresModel que devuelva registros históricos
            Dim dt As DataTable = Nothing
            Dim sensoresModelType = GetType(SensoresModel)
            Dim method = sensoresModelType.GetMethods().FirstOrDefault(Function(m) m.Name.IndexOf("ObtenerUltimos", StringComparison.OrdinalIgnoreCase) >= 0)

            If method IsNot Nothing Then
                Dim inst = Activator.CreateInstance(sensoresModelType)
                Dim parameters = method.GetParameters()
                If parameters.Length = 1 AndAlso parameters(0).ParameterType = GetType(Integer) Then
                    dt = CType(method.Invoke(inst, New Object() {count}), DataTable)
                Else
                    ' Fallback a método sin parámetros si existe (ObtenerUltimos10Registros)
                    Dim paramless = sensoresModelType.GetMethod("ObtenerUltimos10Registros")
                    If paramless IsNot Nothing Then
                        dt = CType(paramless.Invoke(inst, Nothing), DataTable)
                    End If
                End If
            End If

            If dt Is Nothing Then
                ' Fallback: intentar usar un objeto Database directo
                Dim db As New DatabaseMySQL()
                Dim query = $"SELECT temperatura1, humedad1, temperatura2, humedad2, fcreated FROM tbl_sensores ORDER BY fcreated DESC LIMIT {count}"
                If db.Get(query) Then
                    dt = db.Data()
                End If
            End If

            If dt Is Nothing OrElse dt.Rows.Count = 0 Then Return

            ' Procesar en orden cronológico (más antiguo primero)
            For i As Integer = dt.Rows.Count - 1 To 0 Step -1
                Dim row = dt.Rows(i)
                Dim temp1 As Single = If(row("temperatura1") Is DBNull.Value, 0.0F, Convert.ToSingle(row("temperatura1")))
                Dim hum1 As Single = If(row("humedad1") Is DBNull.Value, 0.0F, Convert.ToSingle(row("humedad1")))
                Dim temp2 As Single = If(row("temperatura2") Is DBNull.Value, 0.0F, Convert.ToSingle(row("temperatura2")))
                Dim hum2 As Single = If(row("humedad2") Is DBNull.Value, 0.0F, Convert.ToSingle(row("humedad2")))
                Dim fecha As DateTime = If(row("fcreated") Is DBNull.Value, DateTime.Now, Convert.ToDateTime(row("fcreated")))

                ' Agregar histórico al buffer interno y actualizar gráfico
                UpdateTemperatureHumidityHistorical(temp1, hum1, temp2, hum2, fecha)
            Next
        Catch ex As Exception
            Debug.WriteLine("InitializeTempHumFromDb error: " & ex.Message)
        End Try
    End Sub

    Private Sub InitializeDockingSystem()
        For Each chart In _charts.Values
            _isChartDocked.Add(chart, False)
            Dim position = GetChartPosition(chart)
            _originalChartPositions.Add(chart, position)
        Next

        AddHandler Chart1.DoubleClick, AddressOf Chart_DoubleClick
        AddHandler Chart2.DoubleClick, AddressOf Chart_DoubleClick
        AddHandler Chart3.DoubleClick, AddressOf Chart_DoubleClick
        AddHandler Chart4.DoubleClick, AddressOf Chart_DoubleClick
        AddHandler Chart5.DoubleClick, AddressOf Chart_DoubleClick
        AddHandler Chart6.DoubleClick, AddressOf Chart_DoubleClick
        AddHandler Chart7.DoubleClick, AddressOf Chart_DoubleClick
        AddHandler Chart8.DoubleClick, AddressOf Chart_DoubleClick
        AddHandler Chart9.DoubleClick, AddressOf Chart_DoubleClick
        AddHandler Chart10.DoubleClick, AddressOf Chart_DoubleClick
    End Sub

    Private Function GetChartPosition(chart As Chart) As TableLayoutPanelCellPosition
        For row As Integer = 0 To TableLayoutPanel1.RowCount - 1
            For col As Integer = 0 To TableLayoutPanel1.ColumnCount - 1
                Dim control = TableLayoutPanel1.GetControlFromPosition(col, row)
                If control Is chart Then
                    Return New TableLayoutPanelCellPosition(col, row)
                End If
            Next
        Next
        Return New TableLayoutPanelCellPosition(0, 0)
    End Function

    Private Function GetChartByIndex(index As Integer) As Chart
        Select Case index
            Case 1 : Return Chart1
            Case 2 : Return Chart2
            Case 3 : Return Chart3
            Case 4 : Return Chart4
            Case 5 : Return Chart5
            Case 6 : Return Chart6
            Case 7 : Return Chart7
            Case 8 : Return Chart8
            Case 9 : Return Chart9
            Case 10 : Return Chart10
            Case Else : Return Chart10
        End Select
    End Function

    Private Sub SetupCurrentChart(chart As Chart, titleText As String)
        If chart.InvokeRequired Then
            chart.Invoke(Sub() SetupCurrentChart(chart, titleText))
            Return
        End If

        chart.SuspendLayout()
        chart.ChartAreas.Clear()
        chart.Series.Clear()
        chart.Titles.Clear()

        Dim chartArea As New ChartArea("Default")
        Dim lightGray As Color = Color.FromArgb(240, 240, 240)
        Dim mediumGray As Color = Color.FromArgb(200, 200, 200)

        With chartArea.AxisX
            .Title = "Tiempo (s)"
            .TitleFont = New Font("Segoui", 8, FontStyle.Bold)
            .Minimum = 0
            .Maximum = 60
            .Interval = 12
            .MajorGrid.LineColor = lightGray
            .MajorGrid.LineWidth = 1
            .MajorTickMark.LineColor = mediumGray
            .MinorGrid.Enabled = False
            .LabelStyle.Font = New Font("Segoui", 8)
            .LabelStyle.Format = "F0"
        End With

        With chartArea.AxisY
            .Title = "Corriente (mA)"
            .TitleFont = New Font("Segoui", 8, FontStyle.Bold)
            .Minimum = 0
            .Maximum = 50
            .Interval = 10
            .MajorGrid.LineColor = lightGray
            .MajorGrid.LineWidth = 1
            .MajorTickMark.LineColor = mediumGray
            .MinorGrid.Enabled = False
            .LabelStyle.Font = New Font("Segoui", 8)
            .LabelStyle.Format = "F1"
        End With

        chartArea.BackColor = Color.White
        chartArea.ShadowColor = Color.Transparent
        chart.ChartAreas.Add(chartArea)

        Dim title As New Title(titleText)
        title.Font = New Font("Segoui", 8, FontStyle.Bold)
        title.ForeColor = Color.FromArgb(64, 64, 64)
        chart.Titles.Add(title)

        Dim seriesIi As New Series("Corriente")
        seriesIi.ChartType = SeriesChartType.FastLine
        seriesIi.Color = Color.FromArgb(30, 144, 225)
        seriesIi.BorderWidth = 2
        seriesIi.XValueType = ChartValueType.Double
        seriesIi.IsVisibleInLegend = False

        Dim seriesTarget As New Series("Objetivo")
        seriesTarget.ChartType = SeriesChartType.FastLine
        seriesTarget.Color = Color.FromArgb(34, 139, 34)
        seriesTarget.BorderWidth = 2
        seriesTarget.BorderDashStyle = ChartDashStyle.Dash
        seriesTarget.XValueType = ChartValueType.Double
        seriesTarget.IsVisibleInLegend = False

        Dim seriesLimit As New Series("Límite")
        seriesLimit.ChartType = SeriesChartType.FastLine
        seriesLimit.Color = Color.FromArgb(220, 20, 60)
        seriesLimit.BorderWidth = 2
        seriesLimit.BorderDashStyle = ChartDashStyle.Dash
        seriesLimit.XValueType = ChartValueType.Double
        seriesLimit.IsVisibleInLegend = False

        chart.Series.Add(seriesIi)
        chart.Series.Add(seriesTarget)
        chart.Series.Add(seriesLimit)

        Dim seriesFinal As New Series("FinalSamples")
        seriesFinal.ChartType = SeriesChartType.Point
        seriesFinal.Color = Color.Red
        seriesFinal.MarkerStyle = MarkerStyle.Circle
        seriesFinal.MarkerSize = 7
        seriesFinal.IsVisibleInLegend = False
        seriesFinal.XValueType = ChartValueType.Double
        chart.Series.Add(seriesFinal)

        chart.BackColor = Color.White
        chart.BackSecondaryColor = Color.White
        chart.BackGradientStyle = GradientStyle.None

        seriesTarget.Points.AddXY(0, 0)
        seriesTarget.Points.AddXY(60, 0)
        seriesLimit.Points.AddXY(0, 40)
        seriesLimit.Points.AddXY(60, 40)

        chart.ResumeLayout()
    End Sub

    Private Sub SetupTensionChart(chart As Chart, titleText As String)
        SetupCurrentChart(chart, titleText)
        chart.ChartAreas(0).AxisY.Title = "Tensión (kV)"
        chart.ChartAreas(0).AxisY.Maximum = 50
        chart.ChartAreas(0).AxisY.Interval = 10
        chart.Series("Límite").Points.Clear()
        chart.Series("Límite").Points.AddXY(0, 0)
        chart.Series("Límite").Points.AddXY(60, 0)
        chart.Series("Corriente").Color = Color.FromArgb(255, 140, 0)
    End Sub

    Private Sub SetupTempHumChart(chart As Chart, titleText As String)
        If chart.InvokeRequired Then
            chart.Invoke(Sub() SetupTempHumChart(chart, titleText))
            Return
        End If
        chart.SuspendLayout()
        chart.ChartAreas.Clear()
        chart.Series.Clear()
        chart.Titles.Clear()

        ' Configurar área del chart con dos ejes Y
        Dim chartArea As New ChartArea("TempHumArea")
        Dim lightGray As Color = Color.FromArgb(240, 240, 240)
        Dim mediumGray As Color = Color.FromArgb(200, 200, 200)

        ' Configurar eje X (muestras en lugar de tiempo)
        With chartArea.AxisX
            .Title = ""
            .TitleFont = New Font("Segoui", 8, FontStyle.Bold)
            .LabelStyle.Format = "F0" ' Formato numérico sin decimales
            .MajorGrid.LineColor = lightGray
            .MajorGrid.LineWidth = 1
            .MajorTickMark.LineColor = mediumGray
            .MinorGrid.Enabled = False
            .LabelStyle.Font = New Font("Segoui", 8)
            .Interval = 10 ' Intervalo inicial para muestras
            .IntervalType = DateTimeIntervalType.Number ' Usar intervalo numérico
            .Enabled = False
        End With

        ' Configurar eje Y izquierdo (Temperatura)
        With chartArea.AxisY
            .Title = "Temperatura (°C)"
            .TitleFont = New Font("Segoui", 8, FontStyle.Bold)
            .Minimum = 0
            .Maximum = 50
            .Interval = 10
            .MajorGrid.LineColor = lightGray
            .MajorGrid.LineWidth = 1
            .MajorTickMark.LineColor = mediumGray
            .MinorGrid.Enabled = False
            .LabelStyle.Font = New Font("Segoui", 8)
            .LabelStyle.Format = "F0"
        End With

        ' Configurar eje Y derecho (Humedad)
        With chartArea.AxisY2
            .Title = "Humedad (%)"
            .TitleFont = New Font("Segoui", 8, FontStyle.Bold)
            .Enabled = AxisEnabled.True
            .Minimum = 0
            .Maximum = 100
            .Interval = 20
            .MajorGrid.Enabled = False
            .MajorTickMark.Enabled = False
            .LabelStyle.Font = New Font("Segoui", 8)
            .LabelStyle.Format = "F0"
        End With

        chartArea.BackColor = Color.White
        chartArea.ShadowColor = Color.Transparent
        chart.ChartAreas.Add(chartArea)

        ' Título
        Dim title As New Title(titleText)
        title.Font = New Font("Segoui", 8, FontStyle.Bold)
        title.ForeColor = Color.FromArgb(64, 64, 64)
        chart.Titles.Add(title)

        ' Serie para Temperatura Sensor 1
        Dim seriesTemp1 As New Series("Tm(1)")
        seriesTemp1.ChartType = SeriesChartType.FastLine
        seriesTemp1.Color = Color.FromArgb(220, 20, 60) ' Rojo
        seriesTemp1.BorderWidth = 2
        seriesTemp1.XValueType = ChartValueType.Double ' Usar valores numéricos en X
        seriesTemp1.YAxisType = AxisType.Primary
        seriesTemp1.IsVisibleInLegend = True

        ' Serie para Humedad Sensor 1
        Dim seriesHum1 As New Series("Hr(1)")
        seriesHum1.ChartType = SeriesChartType.FastLine
        seriesHum1.Color = Color.FromArgb(30, 144, 225) ' Azul
        seriesHum1.BorderWidth = 2
        seriesTemp1.XValueType = ChartValueType.Double ' Usar valores numéricos en X
        seriesHum1.YAxisType = AxisType.Secondary
        seriesHum1.IsVisibleInLegend = True

        ' Serie para Temperatura Sensor 2
        Dim seriesTemp2 As New Series("Tm(2)")
        seriesTemp2.ChartType = SeriesChartType.FastLine
        seriesTemp2.Color = Color.FromArgb(255, 140, 0) ' Naranja
        seriesTemp2.BorderWidth = 2
        seriesTemp2.XValueType = ChartValueType.Double ' Usar valores numéricos en X
        seriesTemp2.YAxisType = AxisType.Primary
        seriesTemp2.IsVisibleInLegend = True

        ' Serie para Humedad Sensor 2
        Dim seriesHum2 As New Series("Hr(2)")
        seriesHum2.ChartType = SeriesChartType.FastLine
        seriesHum2.Color = Color.FromArgb(50, 205, 50) ' Verde
        seriesHum2.BorderWidth = 2
        seriesHum2.XValueType = ChartValueType.Double ' Usar valores numéricos en X
        seriesHum2.YAxisType = AxisType.Secondary
        seriesHum2.IsVisibleInLegend = True

        chart.Series.Add(seriesTemp1)
        chart.Series.Add(seriesHum1)
        chart.Series.Add(seriesTemp2)
        chart.Series.Add(seriesHum2)

        chart.BackColor = Color.White
        chart.BackSecondaryColor = Color.White
        chart.BackGradientStyle = GradientStyle.None

        ' Agregar leyenda
        Dim legend As New Legend()
        legend.Docking = Docking.Bottom
        legend.Alignment = StringAlignment.Center
        legend.Font = New Font("Segoui", 8)
        chart.Legends.Add(legend)

        chart.ResumeLayout()
    End Sub

#Region "Sistema de Docking"
    Private Sub Chart_DoubleClick(sender As Object, e As EventArgs)
        Dim chart As Chart = TryCast(sender, Chart)
        If chart IsNot Nothing Then
            ToggleChartDocking(chart)
        End If
    End Sub

    Private Sub ToggleChartDocking(chart As Chart)
        If _isChartDocked(chart) Then
            RestoreChart(chart)
        Else
            If _dockedChart IsNot Nothing Then
                RestoreChart(_dockedChart)
            End If
            DockChart(chart)
        End If
    End Sub

    Private Sub DockChart(chart As Chart)
        If Me.InvokeRequired Then
            Me.Invoke(Sub() DockChart(chart))
            Return
        End If

        TableLayoutPanel1.Controls.Remove(chart)
        Me.Controls.Add(chart)
        chart.Dock = DockStyle.Fill
        chart.BringToFront()
        chart.BorderlineWidth = 3
        chart.BorderlineColor = Color.Blue
        For Each series In chart.Series
            series.BorderWidth = 3
        Next
        _isChartDocked(chart) = True
        _dockedChart = chart

        For Each otherChart In _charts.Values
            If otherChart IsNot chart Then
                otherChart.Visible = False
            End If
        Next

        AdjustChartForDocking(chart)
    End Sub

    Private Sub RestoreChart(chart As Chart)
        If Me.InvokeRequired Then
            Me.Invoke(Sub() RestoreChart(chart))
            Return
        End If

        Me.Controls.Remove(chart)

        If _originalChartPositions.ContainsKey(chart) Then
            Dim position = _originalChartPositions(chart)
            TableLayoutPanel1.Controls.Add(chart, position.Column, position.Row)
        Else
            TableLayoutPanel1.Controls.Add(chart)
        End If

        chart.BorderlineWidth = 0

        For Each series In chart.Series
            series.BorderWidth = 2
        Next

        chart.Dock = DockStyle.Fill
        _isChartDocked(chart) = False
        _dockedChart = Nothing

        ' Restaurar divisiones normales para el chart de temperatura/humedad
        If chart.Tag.Equals(10) Then
            Dim chartArea = chart.ChartAreas(0)
            ' Restaurar intervalos normales
            chartArea.AxisX.Interval = chartArea.AxisX.Interval * 8
            chartArea.AxisY.Interval = chartArea.AxisY.Interval * 2
            chartArea.AxisY2.Interval = chartArea.AxisY2.Interval * 2
        End If

        For Each otherChart In _charts.Values
            otherChart.Visible = True
        Next

        If _currentPoints.ContainsKey(CInt(chart.Tag)) Then
            Dim pointIndex = _currentPoints(CInt(chart.Tag))
            Dim yMax = _maxValues(CInt(chart.Tag))
            ScaleChartAxes(chart, pointIndex, yMax, CInt(chart.Tag) <= 8)
        End If
    End Sub

    Private Sub AdjustChartForDocking(chart As Chart)
        Dim chartArea = chart.ChartAreas(0)
        chartArea.AxisX.TitleFont = New Font("Segoui", 8, FontStyle.Bold)

        If chart.Tag.Equals(10) Then
            ' Chart de temperatura/humedad - DUPLICAR DIVISIONES
            chartArea.AxisY.TitleFont = New Font("Segoui", 8, FontStyle.Bold)
            chartArea.AxisY2.TitleFont = New Font("Segoui", 8, FontStyle.Bold)

            ' Duplicar divisiones en el eje X (muestras)
            Dim currentInterval = chartArea.AxisX.Interval
            chartArea.AxisX.Interval = currentInterval / 8

            ' Duplicar divisiones en el eje Y (temperatura)
            chartArea.AxisY.Interval = chartArea.AxisY.Interval / 2

            ' Duplicar divisiones en el eje Y2 (humedad)
            chartArea.AxisY2.Interval = chartArea.AxisY2.Interval / 2

        Else
            chartArea.AxisY.TitleFont = New Font("Segoui", 8, FontStyle.Bold)
        End If

        chartArea.AxisX.LabelStyle.Font = New Font("Segoui", 8)
        chartArea.AxisY.LabelStyle.Font = New Font("Segoui", 8)

        If chart.Tag.Equals(10) Then
            chartArea.AxisY2.LabelStyle.Font = New Font("Segoui", 8)
        End If

        For Each series In chart.Series
            series.BorderWidth = 3
        Next

        If chart.Titles.Count > 0 Then
            chart.Titles(0).Font = New Font("Segoui", 8, FontStyle.Bold)
        End If

        chartArea.AxisX.MajorGrid.LineWidth = 1
        chartArea.AxisY.MajorGrid.LineWidth = 1

        If chart.Tag.Equals(10) Then
            chartArea.AxisY2.MajorGrid.LineWidth = 1
        End If
    End Sub

    Public Sub RestoreAllCharts()
        If Me.InvokeRequired Then
            Me.Invoke(Sub() RestoreAllCharts())
            Return
        End If

        For Each chart In _charts.Values
            If _isChartDocked(chart) Then
                RestoreChart(chart)
            End If
        Next
    End Sub
#End Region

#Region "Métodos Públicos para Actualización"
    Public Sub UpdateNodeCurrent(nodeIndex As Integer, currentValue As Single, targetCurrent As Single)
        If Not _charts.ContainsKey(nodeIndex) Then Return

        If Me.InvokeRequired Then
            Me.BeginInvoke(Sub() UpdateNodeCurrent(nodeIndex, currentValue, targetCurrent))
            Return
        End If

        Try
            Dim chart As Chart = _charts(nodeIndex)
            Dim pointIndex As Integer = _currentPoints(nodeIndex)
            Dim dataPoints = _dataPoints(nodeIndex)

            dataPoints.Add(New DataPoint(pointIndex, currentValue))

            If pointIndex Mod _samplingRate = 0 OrElse pointIndex = 0 Then
                UpdateChartData(chart, dataPoints, targetCurrent, 40, pointIndex, True, nodeIndex)
            End If

            If currentValue > _maxValues(nodeIndex) Then
                _maxValues(nodeIndex) = currentValue
            End If

            _currentPoints(nodeIndex) = pointIndex + 1
        Catch ex As Exception
            Debug.WriteLine($"Error updating node {nodeIndex}: {ex.Message}")
        End Try
    End Sub

    Public Sub UpdateTension(currentValue As Single, targetTension As Single)
        If Me.InvokeRequired Then
            Me.BeginInvoke(Sub() UpdateTension(currentValue, targetTension))
            Return
        End If

        Try
            Dim chart As Chart = _charts(9)
            Dim pointIndex As Integer = _currentPoints(9)
            Dim dataPoints = _dataPoints(9)

            dataPoints.Add(New DataPoint(pointIndex, currentValue))

            If pointIndex Mod _samplingRate = 0 OrElse pointIndex = 0 Then
                UpdateChartData(chart, dataPoints, targetTension, 0, pointIndex, False, 9)
            End If

            If currentValue > _maxValues(9) Then
                _maxValues(9) = currentValue
            End If

            _currentPoints(9) = pointIndex + 1
        Catch ex As Exception
            Debug.WriteLine($"Error updating tension: {ex.Message}")
        End Try
    End Sub


    Public Sub UpdateTemperatureHumidityHistorical(temp1 As Single, hum1 As Single, temp2 As Single, hum2 As Single, timestamp As DateTime)
        If Me.InvokeRequired Then
            Me.BeginInvoke(Sub() UpdateTemperatureHumidityHistorical(temp1, hum1, temp2, hum2, timestamp))
            Return
        End If

        Try
            ' Agregar datos históricos
            _tempHumData.Add((timestamp, temp1, hum1, temp2, hum2))

            ' Limitar el tamaño máximo
            If _tempHumData.Count > _tempHumMaxPoints Then
                _tempHumData.RemoveRange(0, _tempHumData.Count - _tempHumMaxPoints)
            End If

            ' Forzar actualización del gráfico
            UpdateTempHumChart()

        Catch ex As Exception
            Debug.WriteLine($"Error adding historical temperature/humidity data: {ex.Message}")
        End Try
    End Sub

    ' NUEVO MÉTODO: Actualizar datos de temperatura y humedad
    Public Sub UpdateTemperatureHumidity(temp1 As Single, hum1 As Single, temp2 As Single, hum2 As Single)
        If Me.InvokeRequired Then
            Me.BeginInvoke(Sub() UpdateTemperatureHumidity(temp1, hum1, temp2, hum2))
            Return
        End If

        Try
            Dim currentTime = DateTime.Now

            ' Agregar nuevos datos (solo los valores, no el timestamp)
            _tempHumData.Add((currentTime, temp1, hum1, temp2, hum2))

            ' Eliminar datos antiguos (mantener solo las últimas 120 muestras = 2 horas)
            If _tempHumData.Count > 120 Then
                _tempHumData.RemoveRange(0, _tempHumData.Count - 120)
            End If

            ' Actualizar el chart con más frecuencia para mejor visualización
            UpdateTempHumChart()

        Catch ex As Exception
            Debug.WriteLine($"Error updating temperature/humidity: {ex.Message}")
        End Try
    End Sub

    Private Sub UpdateTempHumChart()
        If _tempHumData.Count = 0 Then Return

        Dim chart = _charts(10)
        If chart.InvokeRequired Then
            chart.BeginInvoke(Sub() UpdateTempHumChart())
            Return
        End If

        chart.SuspendLayout()
        Try
            ' Limpiar series existentes
            For Each series In chart.Series
                series.Points.Clear()
            Next

            ' Agregar nuevos puntos usando índice de muestra en lugar de tiempo
            For i As Integer = 0 To _tempHumData.Count - 1
                Dim dataPoint = _tempHumData(i)
                chart.Series("Tm(1)").Points.AddXY(i, dataPoint.temp1)
                chart.Series("Hr(1)").Points.AddXY(i, dataPoint.hum1)
                chart.Series("Tm(2)").Points.AddXY(i, dataPoint.temp2)
                chart.Series("Hr(2)").Points.AddXY(i, dataPoint.hum2)
            Next

            ' Ajustar escala del eje X para mostrar las últimas 120 muestras (2 horas si hay 1 muestra por minuto)
            If _tempHumData.Count > 0 Then
                Dim chartArea = chart.ChartAreas(0)
                Dim maxSamples = _tempHumData.Count - 1
                Dim minSamples = Math.Max(0, maxSamples - 119) ' Mostrar máximo 120 muestras (2 horas)

                chartArea.AxisX.Minimum = minSamples
                chartArea.AxisX.Maximum = maxSamples

                ' Ajustar intervalos según el número de muestras visibles
                Dim visibleSamples = maxSamples - minSamples + 1
                If visibleSamples <= 60 Then ' 1 hora o menos
                    chartArea.AxisX.Interval = 10 ' Una división cada 10 muestras
                ElseIf visibleSamples <= 120 Then ' 2 horas
                    chartArea.AxisX.Interval = 20 ' Una división cada 20 muestras
                Else
                    chartArea.AxisX.Interval = 30 ' Una división cada 30 muestras
                End If

                ' Si el chart está en modo docking, duplicar las divisiones
                If _isChartDocked(chart) Then
                    chartArea.AxisX.Interval = chartArea.AxisX.Interval / 2
                End If
            End If

        Finally
            chart.ResumeLayout()
        End Try
    End Sub
    Private Sub UpdateChartData(chart As Chart, dataPoints As List(Of DataPoint),
                               targetValue As Single, limitValue As Single,
                               currentPointIndex As Integer, isCurrentChart As Boolean,
                               nodeIndex As Integer)
        If chart.InvokeRequired Then
            chart.BeginInvoke(Sub() UpdateChartData(chart, dataPoints, targetValue, limitValue, currentPointIndex, isCurrentChart, nodeIndex))
            Return
        End If

        chart.SuspendLayout()

        Try
            Dim pointsToShow As New List(Of DataPoint)()

            If dataPoints.Count > 1000 Then
                For i As Integer = 0 To dataPoints.Count - 1 Step 10
                    pointsToShow.Add(dataPoints(i))
                Next
                If dataPoints.Count > 0 Then
                    pointsToShow.Add(dataPoints(dataPoints.Count - 1))
                End If
            Else
                pointsToShow = dataPoints.ToList()
            End If

            chart.Series("Corriente").Points.Clear()
            For Each point In pointsToShow
                chart.Series("Corriente").Points.Add(point)
            Next

            chart.Series("Objetivo").Points.Clear()
            chart.Series("Objetivo").Points.AddXY(0, targetValue)
            chart.Series("Objetivo").Points.AddXY(currentPointIndex, targetValue)

            If isCurrentChart Then
                chart.Series("Límite").Points.Clear()
                chart.Series("Límite").Points.AddXY(0, limitValue)
                chart.Series("Límite").Points.AddXY(currentPointIndex, limitValue)
            End If

            ScaleChartAxes(chart, currentPointIndex, _maxValues(nodeIndex), isCurrentChart)

        Finally
            chart.ResumeLayout()
        End Try
    End Sub

    Private Sub ScaleChartAxes(chart As Chart, xValue As Double, yMax As Single, isCurrentChart As Boolean)
        Dim chartArea = chart.ChartAreas(0)

        If chart.Tag.Equals(10) Then
            ' El chart de temperatura/humedad se escala automáticamente
            Return
        End If

        Dim xMax = Math.Max(xValue, 60)
        xMax = Math.Ceiling(xMax / 12) * 12
        Dim xInterval = xMax / 5.0

        chartArea.AxisX.Maximum = xMax
        chartArea.AxisX.Interval = xInterval
        chartArea.AxisX.MajorGrid.Interval = xInterval
        chartArea.AxisX.MajorTickMark.Interval = xInterval

        Dim yMaxScaled = If(isCurrentChart, Math.Max(yMax * 1.1, 10), Math.Max(yMax * 1.1, 10))
        yMaxScaled = Math.Ceiling(yMaxScaled / 10) * 10
        Dim yInterval = yMaxScaled / 5.0

        chartArea.AxisY.Maximum = yMaxScaled
        chartArea.AxisY.Interval = yInterval
        chartArea.AxisY.MajorGrid.Interval = yInterval
        chartArea.AxisY.MajorTickMark.Interval = yInterval
    End Sub

    Public Sub PlotFinalTensionSamples()
        ' El chart de tensión está en la clave 9 (según inicialización)
        If Me.InvokeRequired Then
            Me.BeginInvoke(Sub() PlotFinalTensionSamples())
            Return
        End If

        Try
            Dim chart As Chart = Nothing
            If _charts.ContainsKey(9) Then chart = _charts(9)
            If chart Is Nothing Then Return

            Dim seriesName As String = "FinalTensionSamples"
            Dim finalSeries As Series = Nothing

            If chart.Series.IsUniqueName(seriesName) Then
                finalSeries = New Series(seriesName) With {
                    .ChartType = SeriesChartType.Point,
                    .Color = Color.DarkOrange,
                    .MarkerStyle = MarkerStyle.Diamond,
                    .MarkerSize = 8,
                    .XValueType = ChartValueType.Double,
                    .IsVisibleInLegend = False
                }
                chart.Series.Add(finalSeries)
            Else
                finalSeries = chart.Series(seriesName)
                finalSeries.Points.Clear()
            End If

            Dim storeSamples = HancoSamplesStore.GetTensionSamples()
            If storeSamples Is Nothing OrElse storeSamples.Count = 0 Then
                chart.Invalidate()
                Return
            End If

            Dim takeN As Integer = Math.Min(10, storeSamples.Count)
            Dim startIndex = Math.Max(0, storeSamples.Count - takeN)

            For i As Integer = 0 To takeN - 1
                Dim idx = startIndex + i
                Dim kvp = storeSamples(idx)
                Dim ts = kvp.Key
                Dim val = kvp.Value
                Dim x = idx ' índice de muestra como X (coherente con series de corriente)
                finalSeries.Points.AddXY(x, val)
            Next

            chart.Invalidate()
        Catch ex As Exception
            Debug.WriteLine($"PlotFinalTensionSamples error: {ex.Message}")
        End Try
    End Sub
#End Region

#Region "Métodos de Utilidad"

    Public Sub ClearAllCharts()
        If Me.InvokeRequired Then
            Me.BeginInvoke(Sub() ClearAllCharts())
            Return
        End If

        RestoreAllCharts()

        For Each kvp In _charts
            Dim chart As Chart = kvp.Value
            Dim chartIndex = kvp.Key

            For Each series In chart.Series
                series.Points.Clear()
            Next

            If chartIndex <= 8 Then
                chart.Series("Objetivo").Points.AddXY(0, 0)
                chart.Series("Objetivo").Points.AddXY(60, 0)
                chart.Series("Límite").Points.AddXY(0, 40)
                chart.Series("Límite").Points.AddXY(60, 40)
            ElseIf chartIndex = 9 Then
                chart.Series("Objetivo").Points.AddXY(0, 0)
                chart.Series("Objetivo").Points.AddXY(60, 0)
            End If
        Next

        For i As Integer = 1 To 10
            _maxValues(i) = 0
            _currentPoints(i) = 0
            _targetValues(i) = 0
            _dataPoints(i).Clear()
        Next

        ' Limpiar datos de temperatura/humedad y resetear el chart
        _tempHumData.Clear()

        ' Resetear el chart de temperatura/humedad
        Dim tempHumChart = _charts(10)
        If tempHumChart IsNot Nothing Then
            Dim chartArea = tempHumChart.ChartAreas(0)
            chartArea.AxisX.Minimum = 0
            chartArea.AxisX.Maximum = 100
            chartArea.AxisX.Interval = 10
        End If
    End Sub
    Public Sub SetNodeTitle(nodeIndex As Integer, eppCode As String)
        If _charts.ContainsKey(nodeIndex) Then
            Dim chart = _charts(nodeIndex)
            Dim title = $"Posición {nodeIndex}"
            If Not String.IsNullOrEmpty(eppCode) Then
                title &= $" - {eppCode}"
            End If

            If chart.InvokeRequired Then
                chart.Invoke(Sub() chart.Titles(0).Text = title)
            Else
                chart.Titles(0).Text = title
            End If
        End If
    End Sub

    Public Function GetChartData(nodeIndex As Integer) As List(Of DataPoint)
        If _dataPoints.ContainsKey(nodeIndex) Then
            Return _dataPoints(nodeIndex).ToList()
        End If
        Return New List(Of DataPoint)()
    End Function

    Public Function GetTempHumData() As List(Of (DateTime, Single, Single, Single, Single))
        Return _tempHumData.ToList()
    End Function
#End Region

#Region "Métodos para actualizar límites"
    Public Sub UpdateCurrentLimit(newLimit As Single)
        If Me.InvokeRequired Then
            Me.Invoke(Sub() UpdateCurrentLimit(newLimit))
            Return
        End If

        For i As Integer = 1 To 8
            If _charts.ContainsKey(i) Then
                UpdateChartLimit(_charts(i), newLimit, True)
            End If
        Next
    End Sub

    Public Sub UpdateTensionLimit(newLimit As Single)
        If Me.InvokeRequired Then
            Me.Invoke(Sub() UpdateTensionLimit(newLimit))
            Return
        End If

        If _charts.ContainsKey(9) Then
            UpdateChartLimit(_charts(9), newLimit, False)
        End If
    End Sub

    Private Sub UpdateChartLimit(chart As Chart, newLimit As Single, isCurrentChart As Boolean)
        If chart.InvokeRequired Then
            chart.Invoke(Sub() UpdateChartLimit(chart, newLimit, isCurrentChart))
            Return
        End If

        chart.SuspendLayout()

        Try
            If isCurrentChart Then
                UpdateSeriesLimit(chart, "Límite", 40.0)
                UpdateSeriesLimit(chart, "Objetivo", newLimit)
            Else
                UpdateSeriesLimit(chart, "Límite", 40.0)
                UpdateSeriesLimit(chart, "Objetivo", newLimit)
            End If
        Finally
            chart.ResumeLayout()
        End Try
    End Sub

    Private Sub UpdateSeriesLimit(chart As Chart, seriesName As String, newValue As Single)
        If chart.Series.Count > 0 AndAlso chart.Series(seriesName).Points.Count >= 2 Then
            Dim series = chart.Series(seriesName)
            series.Points(0).YValues(0) = newValue
            If series.Points.Count > 1 Then
                Dim lastX = series.Points(series.Points.Count - 1).XValue
                series.Points(1).XValue = lastX
                series.Points(1).YValues(0) = newValue
            End If
        End If
    End Sub
#End Region

    Public Sub PlotFinalSamples(nodeIndex As Integer)
        ' nodeIndex es 1-based (Posición 1..8)
        If nodeIndex < 1 Or nodeIndex > 8 Then Return

        If Me.InvokeRequired Then
            Me.BeginInvoke(Sub() PlotFinalSamples(nodeIndex))
            Return
        End If

        Try
            Dim logicalIndex = nodeIndex - 1
            Dim chart As Chart = _charts(nodeIndex)
            If chart Is Nothing Then Return

            ' Serie de puntos finales
            Dim seriesName As String = "FinalSamples"
            Dim finalSeries As Series = Nothing
            If chart.Series.IsUniqueName(seriesName) Then
                finalSeries = New Series(seriesName) With {
                    .ChartType = SeriesChartType.Point,
                    .Color = Color.Red,
                    .MarkerStyle = MarkerStyle.Circle,
                    .MarkerSize = 7,
                    .XValueType = ChartValueType.Double,
                    .IsVisibleInLegend = False
                }
                chart.Series.Add(finalSeries)
            Else
                finalSeries = chart.Series(seriesName)
                finalSeries.Points.Clear()
            End If

            ' Obtener últimos N samples desde el store y usar su índice (0-based) como X
            Dim storeSamples = HancoSamplesStore.GetNodeSamples(logicalIndex)
            If storeSamples Is Nothing OrElse storeSamples.Count = 0 Then
                chart.Invalidate()
                Return
            End If

            Dim takeN As Integer = Math.Min(10, storeSamples.Count)
            Dim startIndex = Math.Max(0, storeSamples.Count - takeN)

            For i As Integer = 0 To takeN - 1
                Dim idx = startIndex + i
                Dim kvp = storeSamples(idx)
                Dim val = kvp.Value
                Dim x = idx ' índice de muestra en X
                finalSeries.Points.AddXY(x, val)
            Next

            chart.Invalidate()
        Catch ex As Exception
            Debug.WriteLine($"PlotFinalSamples error (node {nodeIndex}): {ex.Message}")
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        RestoreAllCharts()
        MyBase.OnFormClosing(e)
    End Sub

    Private Sub ChartContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class