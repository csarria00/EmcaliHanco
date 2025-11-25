Imports System
Imports System.Collections.Generic

Public NotInheritable Class HancoSamplesStore
    Private Sub New()
    End Sub

    ' Tiempos del ensayo
    Public Shared EnsayoStart As DateTime? = Nothing
    Public Shared TimeTargetReached As DateTime? = Nothing
    Public Shared TimeHoldEnd As DateTime? = Nothing
    Public Shared TimeTestEnd As DateTime? = Nothing

    ' Samples por nodo: lista de (timestamp, value)
    Private Shared ReadOnly _nodeSamples As New Dictionary(Of Integer, List(Of KeyValuePair(Of DateTime, Single)))()

    ' Tension samples (timestamp, value)
    Private Shared ReadOnly _tensionSamples As New List(Of KeyValuePair(Of DateTime, Single))()

    Public Shared Sub Start([when] As DateTime)
        EnsayoStart = [when]
        TimeTargetReached = Nothing
        TimeHoldEnd = Nothing
        TimeTestEnd = Nothing
        SyncLock _nodeSamples
            _nodeSamples.Clear()
        End SyncLock
        SyncLock _tensionSamples
            _tensionSamples.Clear()
        End SyncLock
    End Sub

    Public Shared Sub MarkTargetReached([when] As DateTime)
        TimeTargetReached = [when]
    End Sub

    Public Shared Sub MarkHoldEnd([when] As DateTime)
        TimeHoldEnd = [when]
    End Sub

    Public Shared Sub MarkTestEnd([when] As DateTime)
        TimeTestEnd = [when]
    End Sub

    Public Shared Sub AddNodeSample(nodeIndex As Integer, value As Single, [when] As DateTime)
        SyncLock _nodeSamples
            If Not _nodeSamples.ContainsKey(nodeIndex) Then
                _nodeSamples(nodeIndex) = New List(Of KeyValuePair(Of DateTime, Single))()
            End If
            _nodeSamples(nodeIndex).Add(New KeyValuePair(Of DateTime, Single)([when], value))
        End SyncLock
    End Sub

    Public Shared Function GetNodeSamples(nodeIndex As Integer) As List(Of KeyValuePair(Of DateTime, Single))
        SyncLock _nodeSamples
            If _nodeSamples.ContainsKey(nodeIndex) Then
                Return _nodeSamples(nodeIndex)
            Else
                Return New List(Of KeyValuePair(Of DateTime, Single))()
            End If
        End SyncLock
    End Function

    Public Shared Sub AddTensionSample(value As Single, [when] As DateTime)
        SyncLock _tensionSamples
            _tensionSamples.Add(New KeyValuePair(Of DateTime, Single)([when], value))
        End SyncLock
    End Sub

    Public Shared Function GetTensionSamples() As List(Of KeyValuePair(Of DateTime, Single))
        SyncLock _tensionSamples
            Return New List(Of KeyValuePair(Of DateTime, Single))(_tensionSamples)
        End SyncLock
    End Function
End Class