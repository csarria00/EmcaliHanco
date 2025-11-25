Imports IGT.Equipos.Core

Public Class CorrienteModel
    Inherits Model

    Public Const N_DECIMALS As Integer = 2
    Public value As Single
    Public target As Single
    Public minimum As Single
    Public maximum As Single
    Public valueshot As Single
    Public Const MIN_VALUE As Single = 0.0
    Public Const MAX_VALUE As Single = 45.0
    Public average As Single
    Public samples As List(Of Single)
    Public valueshots As List(Of Integer)
    Public corte As Integer = 0
    Private _json As String

    Sub New()
        Me.samples = New List(Of Single)
        Me.valueshots = New List(Of Integer)
        Me.Reset()
    End Sub


    Public Overrides Sub Reset()
        Me.corte = False
        Me._json = ""
        Me.samples.Clear()
        Me.value = 0.0
        Me.valueshot = 0.0
        Me.average = 0.0
        Me.minimum = CorrienteModel.MAX_VALUE
        Me.maximum = CorrienteModel.MIN_VALUE
        Me.samples.Clear()
        Me.valueshots.Clear()
    End Sub


    Public Sub SetValue(value As Single)
        Me.value = value
        If Me.value > Me.maximum Then Me.maximum = value
    End Sub


    Public Sub AddToJSON(value As Single)
        Dim i = Me.samples.Count
        _json += vbTab + vbTab + vbTab + vbTab + value.ConvertFloatToString(2) + "," + vbNewLine
    End Sub


    Public Function GetToJSON() As String
        Return Me._json
    End Function


    Public Overrides Function Descripcion() As String
        Dim str As String = ""

        str += "Corriente " + Me.id.ToString() + " [mA]" + vbNewLine
        str += "=========================================================="
        str += vbNewLine
        str += "Actual: " + vbTab + " => " + Me.value.ConvertFloatToString(2) + vbNewLine
        str += "Prueba: " + vbTab + " => " + Me.target.ConvertFloatToString(2) + vbNewLine
        str += "Máximo: " + vbTab + " => " + Me.maximum.ConvertFloatToString(2) + vbNewLine
        For i = 0 To Me.samples.Count - 1
            str += "Muestra" + (i + 1).ToString("0000") + vbTab + " => " + Me.samples(i).ConvertFloatToString(2) + vbNewLine
        Next
        str += vbNewLine

        Return str
    End Function

End Class
