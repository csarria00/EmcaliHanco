Imports System.Threading

Public Module ThreadManager

    Private Const numThreads As Integer = 4
    Private Const MAXTHREADS As Integer = 5
    Private actions As New List(Of Action)
    Private currentActions As New List(Of Action)
    Private timer As New Windows.Forms.Timer

    Public Sub Init()
        timer.Interval = 33
        AddHandler timer.Tick, AddressOf UpdateTick
        timer.Enabled = True
    End Sub

    Public Sub Finish()
        timer.Enabled = False
    End Sub

    Public Sub QueueOnMainThread(ByVal action As Action)
        ThreadManager.actions.Add(action)
    End Sub

    Public Function RunAsync(ByVal action As Action) As Thread
        While (numThreads >= MAXTHREADS)
            Thread.Sleep(1)
        End While
        Interlocked.Increment(numThreads)
        ThreadPool.QueueUserWorkItem(AddressOf ThreadManager.RunAction, action)
        Return Nothing
    End Function

    Private Sub RunAction(ByVal action As Action)
        Try
            action()
        Catch ex As Exception

        Finally
            Interlocked.Decrement(numThreads)
        End Try
    End Sub

    Private Sub UpdateTick()
        SyncLock actions
            currentActions.Clear()
            currentActions.AddRange(actions)
            actions.Clear()
        End SyncLock

        For Each a In currentActions
            a()
        Next
    End Sub

End Module
