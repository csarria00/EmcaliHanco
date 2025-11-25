Public Interface IEmpresasContentView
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
