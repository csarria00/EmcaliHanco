Public Class ProcessExternal

    Private proc As Process = Nothing

    Public Async Function Start(path As String, Optional windowStyle As ProcessWindowStyle = ProcessWindowStyle.Normal) As Task(Of Process)
        Dim vds = New ProcessStartInfo()
        vds.FileName = path
        vds.Arguments = String.Empty
        vds.WindowStyle = windowStyle


        Dim proc = Process.Start(vds)
        Await Task.Delay(1200)
        Return proc
    End Function

    Public Sub Finish()
        If Me.proc Is Nothing Then Return

        Try
            Me.proc.Kill()
        Catch ex As Exception

        End Try
    End Sub

End Class
