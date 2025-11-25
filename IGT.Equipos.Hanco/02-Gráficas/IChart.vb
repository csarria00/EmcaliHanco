Imports System.Windows.Forms.DataVisualization.Charting

Public Interface IChart
End Interface

Public Interface IChartCorrienteContentView
    WriteOnly Property Nodo1 As Single()
    WriteOnly Property Nodo2 As Single()
    WriteOnly Property Nodo3 As Single()
    WriteOnly Property Nodo4 As Single()
    WriteOnly Property Nodo5 As Single()
    WriteOnly Property Nodo6 As Single()
    WriteOnly Property Nodo7 As Single()
    WriteOnly Property Nodo8 As Single()
    WriteOnly Property Tension As Single()
    Sub SetTitle(nodo As NodoModel)
    Sub SetTitle(tension As TensionModel)
    Sub Clear()
End Interface


Public Interface IChartTensionContentView
    WriteOnly Property Nodos As List(Of NodoModel)
    WriteOnly Property Tension As Single()
    Sub Clear(corrienteTarget As Single, tensionTarget As Single)
End Interface