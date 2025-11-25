Imports System.Windows.Forms.DataVisualization.Charting
Imports IGT.Equipos.Core


Public Class ChartCorrientesContentPresenter
    Inherits Presenter

    Private StepY As Integer = 5
    Private StepX As Integer = 5
    Private MaximumY As List(Of Single)
    Private view As IChartCorrienteContentView = Nothing
    Private model As ChartModel

    Sub New(view As IChartCorrienteContentView)
        Me.MaximumY = New List(Of Single)

        Me.view = view
        Me.model = New ChartModel
    End Sub


    Public Sub ActualizarChartCorriente(nodo As NodoModel)
        view.SetTitle(nodo)
    End Sub

    Public Sub ActualizarChartTension(tension As TensionModel)
        view.SetTitle(tension)
    End Sub

    Public Sub AgregarCorriente(x As Single, y As Single, t As Single, nodo As Integer)
        Dim point As Single() = {x, y, t}
        If nodo < 1 Or nodo > 8 Then Return

        Select Case nodo
            Case 1 : view.Nodo1 = point
            Case 2 : view.Nodo2 = point
            Case 3 : view.Nodo3 = point
            Case 4 : view.Nodo4 = point
            Case 5 : view.Nodo5 = point
            Case 6 : view.Nodo6 = point
            Case 7 : view.Nodo7 = point
            Case 8 : view.Nodo8 = point
        End Select
    End Sub

    Public Sub AgregarCorriente(nodo As NodoModel)
        Dim x = nodo.corriente.samples.Count
        Dim y = nodo.corriente.value
        Dim t = nodo.corriente.target
        Dim point As Single() = {x, y, t}


        Select Case nodo.id
            Case 1 : view.Nodo1 = point
            Case 2 : view.Nodo2 = point
            Case 3 : view.Nodo3 = point
            Case 4 : view.Nodo4 = point
            Case 5 : view.Nodo5 = point
            Case 6 : view.Nodo6 = point
            Case 7 : view.Nodo7 = point
            Case 8 : view.Nodo8 = point
        End Select

        view.SetTitle(nodo)
    End Sub

    Public Sub AgregarTension(x As Single, y As Single, t As Single)
        Dim point As Single() = {x, y, t}
        view.Tension = point
    End Sub

    Public Sub AgregarTension(tension As TensionModel)
        Dim x = tension.samples.Count
        Dim y = tension.value
        Dim t = tension.target
        Dim point As Single() = {x, y, t}
        view.Tension = point
        view.SetTitle(tension)
    End Sub

    Public Sub Chart_Init(data() As Object, target As Single, index As Integer)
        Dim chart As Chart = data(0)
        Dim title As String = data(1)

        chart.Titles(0).Text = title
        chart.Series("ii").BorderWidth = 2
        chart.Series("ii").Points.Clear()

        chart.Series("if").Points(0).XValue = 0.0
        chart.Series("if").Points(0).YValues = {target}
        chart.Series("if").Points(1).XValue = 10.0
        chart.Series("if").Points(1).YValues = {target}

        chart.Series("io").Points(0).XValue = 0.0
        chart.Series("io").Points(0).YValues = {CorrienteModel.MAX_VALUE}
        chart.Series("io").Points(1).XValue = 10.0
        chart.Series("io").Points(1).YValues = {CorrienteModel.MAX_VALUE}

        Me.MaximumY.Add(0.0)
        Me.Plot(chart, 0, 0, target, index)
    End Sub

    Public Sub Plot(chart As Chart, x As Single, y As Single, t As Single, n As Integer)
        If chart Is Nothing Then Return

        Dim yx = If(y > t, y, t + 0.1)
        If yx > Me.MaximumY(n) Then Me.MaximumY(n) = yx

        model.SacaleAxis(chart, x, StepX, MaximumY(n), StepY)
        chart.Series("ii").Points.AddXY(x, y)
        chart.Series("if").Points(1).XValue = x + StepX
        chart.Series("io").Points(1).XValue = x + StepX
    End Sub

    Public Sub LimpiarGrafica()
        view.Clear()
    End Sub

    Public Overrides Function Init() As Task
        Throw New NotImplementedException()
    End Function

    Public Overrides Function Update() As Task
        Throw New NotImplementedException()
    End Function
End Class
