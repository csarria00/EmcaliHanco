Imports IGT.Equipos.Core

Public Class ChartTensionContentPresenter
    Inherits Presenter

    Private view As IChartTensionContentView = Nothing

    Sub New(view As IChartTensionContentView)
        Me.view = view
    End Sub

    Public Overrides Async Function Init() As Task
        Await Task.Delay(10)
        view.Clear(10.0, 10.0)
    End Function

    Public Overrides Function Update() As Task
        Throw New NotImplementedException()
    End Function

    Public Sub AgregarMuestra(x As Single, y As Single, nodo As Integer)
        Dim point As Single() = {x, y}
        If nodo < 1 Or nodo > 8 Then Return

        'Select Case nodo
        '    Case 1 : view.Nodo1 = point
        '    Case 2 : view.Nodo2 = point
        '    Case 3 : view.Nodo3 = point
        '    Case 4 : view.Nodo4 = point
        '    Case 5 : view.Nodo5 = point
        '    Case 6 : view.Nodo6 = point
        '    Case 7 : view.Nodo7 = point
        '    Case 8 : view.Nodo8 = point
        'End Select
    End Sub

    Public Sub LimpiarGrafica(corrienteTarget As Single)
        'view.Clear(corrienteTarget)
    End Sub


End Class
