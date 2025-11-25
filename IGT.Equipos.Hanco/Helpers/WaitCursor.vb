Public Class WaitCursor
    Implements IDisposable

    Private ReadOnly _previousCursor As Cursor
    Private ReadOnly _form As Form

    Public Sub New(form As Form)
        _form = form
        _previousCursor = _form.Cursor
        _form.Cursor = Cursors.WaitCursor
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        _form.Cursor = _previousCursor
    End Sub
End Class