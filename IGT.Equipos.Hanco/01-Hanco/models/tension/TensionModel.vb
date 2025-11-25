Imports IGT.Equipos.Core

Public Class TensionModel
    Inherits Model

    Public Enum CriterioTension
        None = 0
        TryOver
        Minimum
        Normal
        Maximum
    End Enum


    Public Const N_DECIMALS As Integer = 2
    Public Const PORCENT_OVERTENSION As Single = 1.1 ' 10%
    Public Const MAX_TRIES_OF_OVERTENSION As Integer = 10

    Public Const MIN_ZERO_VALUE As Single = 0.5
    Public Const MIN_TRIES_OF_ZEROTENSION As Integer = 1000

    Private Const TOLERANCE As Single = 5.0
    Public ReadOnly Property TargetTolerance As Single
        Get
            Return (Me.target * TOLERANCE / 100)
        End Get
    End Property
    Public Const MIN_VALUE As Single = 0.0
    Public Const MAX_VALUE As Single = 50.0

    Public estableCount As Integer = 0
    Public tries As Integer = TensionModel.MAX_TRIES_OF_OVERTENSION
    Public zerocheck As Integer = TensionModel.MIN_TRIES_OF_ZEROTENSION
    Public target As Single
    Public value As Single
    Public lvalue As Single
    Public valueshot As Single
    Public minimum As Single
    Public maximum As Single
    Public average As Single
    Public samples As List(Of Single)
    Public valueshots As List(Of Integer)
    Public corte As Integer
    Private _json As String


    Sub New()
        Me.samples = New List(Of Single)
        Me.valueshots = New List(Of Integer)
        Me.Reset()
    End Sub


    Overrides Sub Reset()
        Me.zerocheck = TensionModel.MIN_TRIES_OF_ZEROTENSION
        Me.tries = TensionModel.MAX_TRIES_OF_OVERTENSION
        Me.estableCount = 0

        Me._json = ""
        Me.samples.Clear()
        Me.value = 0.0
        Me.lvalue = 0.0
        Me.valueshot = 0.0
        Me.average = 0.0
        Me.corte = 0
        Me.minimum = TensionModel.MAX_VALUE
        Me.maximum = TensionModel.MIN_VALUE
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

        str += "Tensión [kV]" + Me.id.ToString() + vbNewLine
        str += "=========================================================="
        str += vbNewLine
        str += vbNewLine
        str += "Valor actual: " + vbTab + " => " + Me.value.ConvertFloatToString(2) + vbNewLine
        str += "Valor actual: " + vbTab + " => " + Me.target.ConvertFloatToString(2) + vbNewLine
        str += "Valor actual: " + vbTab + " => " + Me.maximum.ConvertFloatToString(2) + vbNewLine
        For i = 0 To Me.samples.Count - 1
            str += "Muestra: " + (i + 1).ToString("0000") + vbTab + " => " + Me.samples(i).ConvertFloatToString(2) + vbNewLine
        Next
        str += vbNewLine

        Return str
    End Function


End Class
