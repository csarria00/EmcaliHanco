Public Interface IHancoView

    WriteOnly Property IsReady As Boolean
    WriteOnly Property IsRunning As Boolean

    WriteOnly Property Modo As HancoModel.ModoOperacion
    WriteOnly Property Modulo As ModuloModel.Selector

    WriteOnly Property Nodos As List(Of NodoModel)
    WriteOnly Property Tension As TensionModel
    WriteOnly Property TensionCriterio As TensionModel.CriterioTension
    WriteOnly Property Tempo As TempoModel
    WriteOnly Property SensorAreaEnsayo As SensorModel
    WriteOnly Property SensoraAreaAcondicionamiento As SensorModel
    WriteOnly Property Evento As EventosModel

End Interface



Public Interface ISensoresContentView
    WriteOnly Property Title As String
    WriteOnly Property Table As DataTable

    Sub CrearNuevo()
    Sub GenerarUnico()
    Sub GenerarMultiples()
    Sub AprobarInforme()
    Sub VisualizarInforme()
    Sub ArchivoText()
    Sub ArchivoTextSelected()
    Sub ArchivoCSV()
    Sub ArchivoCSVSelected()
    Sub Copiar()
    Sub Editar()
    Sub Eliminar()
    Sub Detalles()

End Interface