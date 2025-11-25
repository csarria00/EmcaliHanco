Imports System.Windows.Forms.DataVisualization.Charting
Imports IGT.Equipos.Core

Public Class ChartModel

    Public Sub ScaleAxisY(c As Chart, samples As List(Of Single))
        If samples.Count = 0 Then Return

        Dim max = 10.0 'samples.Max()
        Dim skip = 1

        If max > 10 Then skip = 10

        For i = 0 To 50 Step skip
            If i > max Then
                max = i
                Exit For
            End If
        Next

        c.ChartAreas(0).AxisY.Interval = max / 5.0


        If max > CorrienteModel.MAX_VALUE Then max = 60.0
        c.ChartAreas(0).AxisY.Maximum = max
        c.ChartAreas(0).AxisY.Minimum = 0.0

        c.ChartAreas(0).AxisY.MajorGrid.Interval = max / 5.0
        c.ChartAreas(0).AxisY.MajorTickMark.Interval = max / 5.0
    End Sub

    Public Sub ScaleAxisX(c As Chart, samples As List(Of Single))
        If samples.Count = 0 Then Return

        Dim Len = samples.Count
        Dim skip = 1

        If Len > 1000 Then
            skip = 100
        ElseIf Len > 100 Then
            skip = 20
        ElseIf Len > 10 Then
            skip = 10
        Else
            skip = 1
        End If

        For i = 0 To 50 Step skip
            If i > Len Then
                Len = i
                Exit For
            End If
        Next

        c.ChartAreas(0).AxisX.Interval = Len / 5.0                 'Muestras / 10

        c.ChartAreas(0).AxisX.Maximum = Len
        c.ChartAreas(0).AxisX.Minimum = 0.0

        c.ChartAreas(0).AxisX.MajorGrid.Interval = Len / 5.0
        c.ChartAreas(0).AxisX.MajorTickMark.Interval = Len / 5.0
    End Sub

    Public Sub AddData(c As Chart, serie As Integer, samples As List(Of Single))
        If samples.Count = 0 Then Return
        If samples.Count = 1 Then c.Series(serie).Points.Clear()

        Dim x As Integer = samples.Count - 2
        Dim y As Single = samples(x)

        c.Series(serie).Points.AddXY(x, y)
    End Sub




    Public Sub SacaleAxis(chart As Chart, maxX As Single, divX As Single, maxY As Single, divY As Single)
        If maxY < divY Then maxY = divY
        Dim a = maxY / divY
        Dim i As Integer = 0
        Dim YMAX = If(Integer.TryParse(a, i), a * divY, Math.Ceiling(a) * divY)
        Dim YDIV = YMAX / divY
        chart.ChartAreas(0).AxisY.Minimum = 0.0
        chart.ChartAreas(0).AxisY.Maximum = YMAX
        chart.ChartAreas(0).AxisY.Interval = YDIV
        chart.ChartAreas(0).AxisY.MajorGrid.Interval = YDIV
        chart.ChartAreas(0).AxisY.MajorTickMark.Interval = YDIV

        If maxX < divX Then maxX = divX
        Dim b = maxX / divX
        Dim j As Integer = 0
        Dim XMAX = If(Integer.TryParse(b, j), b * divX, Math.Ceiling(b) * divX)
        Dim XDIV = XMAX / divX
        chart.ChartAreas(0).AxisX.Minimum = 0.0
        chart.ChartAreas(0).AxisX.Maximum = XMAX
        chart.ChartAreas(0).AxisX.Interval = XDIV
        chart.ChartAreas(0).AxisX.MajorGrid.Interval = XDIV
        chart.ChartAreas(0).AxisX.MajorTickMark.Interval = XDIV
    End Sub

    Public Sub SacaleAxis2(chart As Chart, maxX As Single, divX As Single, maxY As Single, divY As Single)
        If maxY < divY Then maxY = divY
        Dim a = maxY / divY
        Dim i As Integer = 0
        Dim YMAX = If(Integer.TryParse(a, i), a * divY, Math.Ceiling(a) * divY)
        Dim YDIV = YMAX / divY
        chart.ChartAreas(0).AxisY2.Minimum = 0.0
        chart.ChartAreas(0).AxisY2.Maximum = YMAX
        chart.ChartAreas(0).AxisY2.Interval = YDIV
        chart.ChartAreas(0).AxisY2.MajorGrid.Interval = YDIV
        chart.ChartAreas(0).AxisY2.MajorTickMark.Interval = YDIV

        If maxX < divX Then maxX = divX
        Dim b = maxX / divX
        Dim j As Integer = 0
        Dim XMAX = If(Integer.TryParse(b, j), b * divX, Math.Ceiling(b) * divX)
        Dim XDIV = XMAX / divX
        chart.ChartAreas(0).AxisX2.Minimum = 0.0
        chart.ChartAreas(0).AxisX2.Maximum = XMAX
        chart.ChartAreas(0).AxisX2.Interval = XDIV
        chart.ChartAreas(0).AxisX2.MajorGrid.Interval = XDIV
        chart.ChartAreas(0).AxisX2.MajorTickMark.Interval = XDIV
    End Sub


End Class
