Imports IGT.Equipos.Core

Public Class EventosModel
    Inherits Model

    Public Enum ParadaPor
        None = 0
        Manual
        BajaPresion
        PuertaAbierta
        Sobrecorriente
        FallaTension
        ParadaPulsador
        FallaRxPC
        PerdidaComunicacion
        Tiempo
        Finalizacion
        Unknown
    End Enum


    Public Enum Messages
        None = 0
        HancoReady
        ModoRemoto
        ModoLocal
    End Enum

    Public parada As EventosModel.ParadaPor
    Public message As EventosModel.Messages


    Sub New()
        Me.parada = ParadaPor.None
    End Sub


    Public Overrides Sub Reset()
        Me.parada = ParadaPor.None
    End Sub


    Public Overrides Function Descripcion() As String
        Throw New NotImplementedException()
    End Function
End Class
