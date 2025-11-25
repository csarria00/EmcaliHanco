Imports IGT.Equipos.Core

Public Class TempoModel
    Inherits Model


    Public Const WARNING_LIMITE As Integer = 5
    Private Const MAX_RETRIES As Integer = 3
    Public tries As Integer = TempoModel.MAX_RETRIES
    Public isCompleted As Boolean = False
    Public isInitialized As Boolean = False
    Public count As Integer = 0
    Public target As Integer = 62
    Private timer As Timer
    Public stepMili As Single = 0.0
    Public samples As List(Of Single)


    Sub New()
        Me.tries = TempoModel.MAX_RETRIES
        Me.count = 62
        Me.target = 62
        Me.timer = New Timer
        Me.stepMili = 0.0
        Me.samples = New List(Of Single)
        AddHandler timer.Tick, AddressOf Me.CountDown
    End Sub


    Public Overrides Sub Reset()
        Me.isCompleted = False
        Me.isInitialized = False
#If DEBUG Then
        Me.timer.Interval = 1000
#Else
        Me.timer.Interval = 1000
#End If
        Me.tries = TempoModel.MAX_RETRIES

        Me.stepMili = 0.0
        Me.samples = New List(Of Single)
    End Sub


    Public Sub Start()
        Me.isCompleted = False
        Me.count = Me.target
        Me.timer.Interval = 1000
        Me.isInitialized = True

        Me.timer.Start()
    End Sub


    Public Sub [Stop]()
        Me.timer.Stop()
        'Me.isCompleted = False
    End Sub


    Public Function CountDown()
        If Me.count > 0 Then
            Me.count = Me.count - 1
        Else
            Me.Stop()
            Me.isCompleted = True
        End If
        Return 0
    End Function


    Public Overrides Function Descripcion() As String
        Return ""
    End Function


End Class
