Imports System.ComponentModel
Imports System.Threading

Public Delegate Sub OnSuccess()
Public Delegate Sub OnError()
Public Delegate Sub OnCancel()
Public Delegate Sub OnRunning()

Public Class ProcessWorker

    Private onRunning As OnRunning
    Private onSuccess As OnSuccess
    Private onError As OnError
    Private onCancel As OnCancel

    Sub New(onRun As OnRunning, Optional onSuccess As OnSuccess = Nothing, Optional onError As OnError = Nothing, Optional onCancel As OnCancel = Nothing)
        Me.onRunning = onRun
        Me.onSuccess = onSuccess
        Me.onError = onError
        Me.onCancel = onCancel
        Me.Run()
    End Sub

    Private Sub Run()
        Dim worker = New BackgroundWorker()
        worker.WorkerReportsProgress = True
        worker.WorkerSupportsCancellation = True
        AddHandler worker.DoWork, AddressOf DoWork
        AddHandler worker.ProgressChanged, AddressOf WorkProgressChange
        AddHandler worker.RunWorkerCompleted, AddressOf WorkerCompleted
        worker.RunWorkerAsync()
    End Sub

    Private Sub DoWork(sender As Object, e As DoWorkEventArgs)
        Dim worker As BackgroundWorker = CType(sender, BackgroundWorker)
        worker.ReportProgress(0, "0")

        If worker.CancellationPending = False Then
            If Not Me.onRunning Is Nothing Then Me.onRunning()
            worker.ReportProgress(0, "2")
            Thread.Sleep(50)
        End If
    End Sub

    Private Sub WorkProgressChange(sender As Object, e As ProgressChangedEventArgs)
        Dim worker As BackgroundWorker = CType(sender, BackgroundWorker)
        Dim ustate = e.UserState.ToString()

        Select Case ustate
            Case "0"    '0%
            Case "1"    '50%
            Case "2"    '100%
        End Select
    End Sub

    Private Sub WorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs)
        Dim worker As BackgroundWorker = CType(sender, BackgroundWorker)

        If e.Error IsNot Nothing Then
            If Not Me.OnError Is Nothing Then Me.OnError()
        ElseIf e.Cancelled Then
            If Not Me.OnCancel Is Nothing Then Me.OnCancel()
        Else
            If Not Me.OnSuccess Is Nothing Then Me.OnSuccess()
        End If

        RemoveHandler worker.DoWork, AddressOf DoWork
        RemoveHandler worker.ProgressChanged, AddressOf WorkProgressChange
        RemoveHandler worker.RunWorkerCompleted, AddressOf WorkerCompleted

        worker.Dispose()
        worker = Nothing
        Me.onRunning = Nothing
        Me.onSuccess = Nothing
        Me.onError = Nothing
        Me.onCancel = Nothing
    End Sub


End Class
