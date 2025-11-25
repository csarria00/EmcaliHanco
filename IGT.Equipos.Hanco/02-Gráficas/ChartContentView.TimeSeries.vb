Imports System
Imports System.Linq
Imports System.Windows.Forms
Imports System.Windows.Forms.DataVisualization.Charting

Partial Public Class ChartContentView
    ' Buscar primer Chart en el control (ajusta si tienes varios)
    Private Function GetChart() As Chart
        Try
            Dim chart = Me.Controls.OfType(Of Chart)().FirstOrDefault()
            Return chart
        Catch
            Return Nothing
        End Try
    End Function

    Public Sub AddNodePointFromStore(logicalIndex As Integer)
        Try
            Dim chart = GetChart()
            If chart Is Nothing Then Return
            Dim samples = HancoSamplesStore.GetNodeSamples(logicalIndex)
            If samples Is Nothing OrElse samples.Count = 0 Then Return

            ' Usar índice de muestra como eje X (0-based)
            Dim seriesName = $"Node{logicalIndex + 1}"

            Dim series As Series = If(chart.Series.IsUniqueName(seriesName), Nothing, chart.Series(seriesName))
            If series Is Nothing Then
                series = New Series(seriesName) With {
                    .ChartType = SeriesChartType.Line,
                    .XValueType = ChartValueType.Double
                }
                chart.Series.Add(series)
            End If

            ' Tomar último sample (index = Count - 1)
            Dim lastIndex = samples.Count - 1
            Dim last = samples(lastIndex)
            Dim x = lastIndex ' usar índice de muestra
            series.Points.AddXY(x, last.Value)
            chart.Invalidate()
        Catch ex As Exception
            Debug.WriteLine("AddNodePointFromStore error: " & ex.Message)
        End Try
    End Sub

    Public Sub AddTensionPointFromStore()
        Try
            Dim chart = GetChart()
            If chart Is Nothing Then Return
            Dim samples = HancoSamplesStore.GetTensionSamples()
            If samples Is Nothing OrElse samples.Count = 0 Then Return

            Dim lastIndex = samples.Count - 1
            Dim last = samples(lastIndex)
            Dim x = lastIndex ' usar índice de muestra
            Dim seriesName = "Tension"

            Dim series As Series = If(chart.Series.IsUniqueName(seriesName), Nothing, chart.Series(seriesName))
            If series Is Nothing Then
                series = New Series(seriesName) With {
                    .ChartType = SeriesChartType.Line,
                    .XValueType = ChartValueType.Double
                }
                chart.Series.Add(series)
            End If

            series.Points.AddXY(x, last.Value)
            chart.Invalidate()
        Catch ex As Exception
            Debug.WriteLine("AddTensionPointFromStore error: " & ex.Message)
        End Try
    End Sub
End Class