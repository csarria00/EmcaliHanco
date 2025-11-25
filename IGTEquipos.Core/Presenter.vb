Public MustInherit Class Presenter

    Sub New()
    End Sub

    Public MustOverride Async Function Init() As Task
    Public MustOverride Async Function Update() As Task

End Class
