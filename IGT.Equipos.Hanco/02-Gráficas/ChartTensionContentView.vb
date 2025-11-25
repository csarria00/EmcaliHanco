Imports System.Windows.Forms.DataVisualization.Charting
Imports IGT.Equipos.Core

Public Class ChartTensionContentView
    Implements IChartTensionContentView

    Public presenter As ChartTensionContentPresenter = Nothing

    Private Const MIN_CHART_SMALL_DIV_X As Single = 5.0
    Private Const MAX_CHART_SMALL_DIV_X As Single = 10.0
    Private Const MIN_CHART_GRANDE_DIV_X As Single = 10.0
    Private Const MAX_CHART_GRANDE_DIV_X As Single = 20.0
    Private maxChartSmallDivX As Single = MIN_CHART_SMALL_DIV_X
    Private maxChartGrandeDivX As Single = MIN_CHART_GRANDE_DIV_X

    Public WriteOnly Property Nodos As List(Of NodoModel) Implements IChartTensionContentView.Nodos
        Set(value As List(Of NodoModel))
            Try
                Dim chart = Me.Chart1
                Dim x = value(0)
                Dim y = value(1)
                Me.PlotCorrientes(chart, value)
            Catch ex As NullReferenceException
            Catch ex As Exception
            End Try
        End Set
    End Property

    Public WriteOnly Property Tension As Single() Implements IChartTensionContentView.Tension
        Set(value As Single())
            Try
                Dim chart = Me.Chart2
                Dim x = value(0)
                Dim y = value(1)
                Me.PlotTension(chart, x, y)
            Catch ex As NullReferenceException
            Catch ex As Exception
            End Try
        End Set
    End Property


#Region "Interface"

    'Public WriteOnly Property Nodo1 As Single() Implements IChartCorrienteContentView.Nodo1
    '    Set(value As Single())
    '        Try
    '            Dim chart = Me.Chart1
    '            Dim x = value(0)
    '            Dim y = value(1)
    '            Me.Plot(chart, x, y)
    '        Catch ex As NullReferenceException
    '        Catch ex As Exception
    '        End Try
    '    End Set
    'End Property

    'Public WriteOnly Property Nodo2 As Single() Implements IChartCorrienteContentView.Nodo2
    '    Set(value As Single())
    '        Try
    '            Dim chart = Me.Chart2
    '            Dim x = value(0)
    '            Dim y = value(1)
    '            Me.Plot(chart, x, y)
    '        Catch ex As NullReferenceException
    '        Catch ex As Exception
    '        End Try
    '    End Set
    'End Property

    'Public WriteOnly Property Nodo3 As Single() Implements IChartCorrienteContentView.Nodo3
    '    Set(value As Single())
    '        Try
    '            Dim chart = Me.Chart3
    '            Dim x = value(0)
    '            Dim y = value(1)
    '            Me.Plot(chart, x, y)
    '        Catch ex As NullReferenceException
    '        Catch ex As Exception
    '        End Try
    '    End Set
    'End Property

    'Public WriteOnly Property Nodo4 As Single() Implements IChartCorrienteContentView.Nodo4
    '    Set(value As Single())
    '        Try
    '            Dim chart = Me.Chart4
    '            Dim x = value(0)
    '            Dim y = value(1)
    '            Me.Plot(chart, x, y)
    '        Catch ex As NullReferenceException
    '        Catch ex As Exception
    '        End Try
    '    End Set
    'End Property

    'Public WriteOnly Property Nodo5 As Single() Implements IChartCorrienteContentView.Nodo5
    '    Set(value As Single())
    '        Try
    '            Dim chart = Me.Chart5
    '            Dim x = value(0)
    '            Dim y = value(1)
    '            Me.Plot(chart, x, y)
    '        Catch ex As NullReferenceException
    '        Catch ex As Exception
    '        End Try
    '    End Set
    'End Property

    'Public WriteOnly Property Nodo6 As Single() Implements IChartCorrienteContentView.Nodo6
    '    Set(value As Single())
    '        Try
    '            Dim chart = Me.Chart6
    '            Dim x = value(0)
    '            Dim y = value(1)
    '            Me.Plot(chart, x, y)
    '        Catch ex As NullReferenceException
    '        Catch ex As Exception
    '        End Try
    '    End Set
    'End Property

    'Public WriteOnly Property Nodo7 As Single() Implements IChartCorrienteContentView.Nodo7
    '    Set(value As Single())
    '        Try
    '            Dim chart = Me.Chart7
    '            Dim x = value(0)
    '            Dim y = value(1)
    '            Me.Plot(chart, x, y)
    '        Catch ex As NullReferenceException
    '        Catch ex As Exception
    '        End Try
    '    End Set
    'End Property

    'Public WriteOnly Property Nodo8 As Single() Implements IChartCorrienteContentView.Nodo8
    '    Set(value As Single())
    '        Try
    '            Dim chart = Me.Chart8
    '            Dim x = value(0)
    '            Dim y = value(1)
    '            Me.Plot(chart, x, y)
    '        Catch ex As NullReferenceException
    '        Catch ex As Exception
    '        End Try
    '    End Set
    'End Property

    'Public Sub SetTitle(nodo As NodoModel) Implements IChartCorrienteContentView.SetTitle
    '    Dim charts As Chart() = {Chart1, Chart2, Chart3, Chart4, Chart5, Chart6, Chart7, Chart8}
    '    Dim index = nodo.id - 1
    '    Dim title = If(nodo.ensayo.elemento.codigo <> "", $"Pos{nodo.id}: {nodo.ensayo.elemento.codigo}", $"Posición {nodo.id}")
    '    charts(index).Titles(0).Text = title
    '    charts(index).Series(1).Points(0).YValues = {nodo.corriente.target}
    '    charts(index).Series(1).Points(1).YValues = {nodo.corriente.target}
    'End Sub

    'Public Async Sub Clear(corrienteTarget As Single) Implements IChartCorrienteContentView.Clear
    '    Dim charts As Chart() = {Chart1, Chart2, Chart3, Chart4, Chart5, Chart6, Chart7, Chart8}
    '    Me.TableLayoutPanel1.Visible = False
    '    Await Task.Delay(100)

    '    For Each chart In charts
    '        chart.Series(1).Points.Clear()
    '        chart.Series(2).Points.Clear()
    '        chart.Series(1).Points.AddXY(0.0, corrienteTarget)
    '        chart.Series(1).Points.AddXY(10.0, corrienteTarget)
    '        chart.Series(2).Points.AddXY(0.0, CorrienteModel.MAX_VALUE)
    '        chart.Series(2).Points.AddXY(10.0, CorrienteModel.MAX_VALUE)

    '        chart.Series(0).Points.Clear()
    '    Next

    '    Await Task.Delay(100)
    '    Me.TableLayoutPanel1.Visible = True
    'End Sub

    Private Sub PlotCorrientes(chart As Chart, nodos As List(Of NodoModel))
        If chart Is Nothing Then Return
        Dim this = Me

        'If (Me.InvokeRequired = True) Then
        '    Me.Invoke(Sub()
        '                  Dim target = nodos(0).corriente.target

        '                  For i = 0 To nodos.Count - 1
        '                      Dim x = nodos(i).corriente.value
        '                      this.ScaleAxisY(chart, target, 4)
        '                      this.ScaleAxisX(chart, x, maxChartSmallDivX)

        '                      chart.Series(8).Points(1).XValue = x
        '                      chart.Series(9).Points(1).XValue = x
        '                  Next
        '                  this.ScaleAxisY(chart, 20, 4)
        '                  this.ScaleAxisX(chart, x, maxChartSmallDivX)
        '                  chart.Series(0).Points.AddXY(x, y)
        '                  chart.Series(1).Points(1).XValue = x
        '                  chart.Series(2).Points(1).XValue = x
        '              End Sub)
        'Else
        '    this.ScaleAxisY(chart, 10, 4)
        '    this.ScaleAxisX(chart, x, maxChartSmallDivX)
        '    chart.Series(0).Points.AddXY(x, y)
        '    chart.Series(1).Points(1).XValue = x
        '    chart.Series(2).Points(1).XValue = x
        'End If
    End Sub

    Private Sub PlotTension(chart As Chart, x As Single, y As Single)
        If chart Is Nothing Then Return
        Dim this = Me

        If (Me.InvokeRequired = True) Then
            Me.Invoke(Sub()
                          this.ScaleAxisY(chart, 20, 4)
                          this.ScaleAxisX(chart, x, maxChartSmallDivX)
                          chart.Series(0).Points.AddXY(x, y)
                          chart.Series(1).Points(1).XValue = x
                          chart.Series(2).Points(1).XValue = x
                      End Sub)
        Else
            this.ScaleAxisY(chart, 10, 4)
            this.ScaleAxisX(chart, x, maxChartSmallDivX)
            chart.Series(0).Points.AddXY(x, y)
            chart.Series(1).Points(1).XValue = x
            chart.Series(2).Points(1).XValue = x
        End If
    End Sub


#End Region


#Region "Form"

    Sub New()

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        If Me.presenter Is Nothing Then Me.presenter = New ChartTensionContentPresenter(Me)
    End Sub

    Private Sub CorrienteContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ScaleAxisY(Chart1, 15, 4)
        Me.ScaleAxisY(Chart2, 15, 4)
        Me.presenter.Init()
    End Sub

    Private Sub Chart1_Click(sender As Object, e As EventArgs) Handles _
            Chart1.DoubleClick, Chart2.DoubleClick

        Dim chart As Chart = sender
        Me.Docking(chart)
    End Sub

#End Region


#Region "Routines"

    Public Sub ScaleAxisY(chart As Chart, maxY As Single, divY As Single)
        If maxY < 1.0 Then
            maxY = 1.0
        Else
            Dim Len = maxY
            Dim skip = 5
            For i = 0 To 50 Step skip
                If i > maxY Then
                    maxY = i
                    Exit For
                End If
            Next
        End If

        chart.ChartAreas(0).AxisY.Interval = maxY / divY


        If maxY > CorrienteModel.MAX_VALUE Then maxY = 60.0

        chart.ChartAreas(0).AxisY.Maximum = maxY
        chart.ChartAreas(0).AxisY.Minimum = 0.0

        chart.ChartAreas(0).AxisY.MajorGrid.Interval = maxY / divY
        chart.ChartAreas(0).AxisY.MajorTickMark.Interval = maxY / divY
    End Sub

    Public Sub ScaleAxisX(chart As Chart, maxX As Single, divX As Single)
        Dim Len = maxX
        Dim skip = 10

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

        chart.ChartAreas(0).AxisX.Interval = maxX / divX

        chart.ChartAreas(0).AxisX.Maximum = maxX
        chart.ChartAreas(0).AxisX.Minimum = 0.0

        chart.ChartAreas(0).AxisX.MajorGrid.Interval = maxX / divX
        chart.ChartAreas(0).AxisX.MajorTickMark.Interval = maxX / divX
    End Sub

    Private Sub Docking(chart As Chart)
        Dim charts As Chart() = {Chart1, Chart2}
        Dim maxX = chart.ChartAreas(0).AxisX.Maximum
        Dim maxY = chart.ChartAreas(0).AxisY.Maximum


        If chart.Series(0).BorderWidth = 2 Then
            Me.TableLayoutPanel1.Visible = False
            Me.Controls.Add(chart)
            chart.Dock = DockStyle.Fill


            chart.ChartAreas(0).AxisX.Interval = maxX / 10
            chart.ChartAreas(0).AxisX.MajorGrid.Interval = maxX / 10
            chart.ChartAreas(0).AxisX.MajorGrid.LineColor = Color.LightGray
            chart.ChartAreas(0).AxisY.Interval = maxY / 4
            chart.ChartAreas(0).AxisY.MajorGrid.Interval = maxY / 4
            chart.ChartAreas(0).AxisY.MajorGrid.LineColor = Color.LightGray

            chart.Series(0).BorderWidth = 4
            chart.Visible = True


        Else
            Me.Controls.Remove(chart)
            Me.TableLayoutPanel1.Controls.Add(chart)
            chart.Dock = DockStyle.Fill

            chart.ChartAreas(0).AxisX.Interval = maxX / 5.0
            chart.ChartAreas(0).AxisX.MajorGrid.Interval = maxX / 5.0
            chart.ChartAreas(0).AxisY.Interval = maxY / 5.0
            chart.ChartAreas(0).AxisY.MajorGrid.Interval = maxY / 5.0

            chart.Series(0).BorderWidth = 2
            Me.TableLayoutPanel1.Visible = True

        End If

    End Sub

    Public Sub Clear(corrienteTarget As Single, tensionTarget As Single) Implements IChartTensionContentView.Clear
        Throw New NotImplementedException()
    End Sub

#End Region

End Class
