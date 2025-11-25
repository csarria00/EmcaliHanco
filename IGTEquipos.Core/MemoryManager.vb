Public Class MemoryManager

    Private Declare Function SetProcessWorkingSetSize Lib "kernel32.dll" (
    ByVal process As IntPtr,
    ByVal minimumWorkingSetSize As Integer,
    ByVal maximumWorkingSetSize As Integer) As Integer

    Public Shared Sub Flush()
        Try
            GC.Collect()
            GC.WaitForPendingFinalizers()
            If (Environment.OSVersion.Platform = PlatformID.Win32NT Or Environment.OSVersion.Platform = PlatformID.Win32Windows) Then
                SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, -1, -1)
            End If
        Catch ex As Exception

        End Try
    End Sub

End Class