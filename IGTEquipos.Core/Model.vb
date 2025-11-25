Imports IGT.Equipos.Core

Public MustInherit Class Model

    Public Const MAX_DIFF_TIME As Long = 8

    'Public db As IDatabase
    Public id As Integer
    Public name As String
    Public enabled As Boolean
    Public visible As Boolean

    Sub New()
        'Me.db = New DatabaseMySQL
        Me.id = 1
        Me.name = ""
        Me.enabled = True
        Me.visible = True
    End Sub

    Public MustOverride Sub Reset()
    Public MustOverride Function Descripcion() As String

End Class
