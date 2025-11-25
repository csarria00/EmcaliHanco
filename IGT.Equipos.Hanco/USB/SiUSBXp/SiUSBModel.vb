Public Class SiUSBModel

    Public Enum ComStatus
        OnIdle
        OnConnect
        OnWrite
        OnRead
        OnDisconnect
        OnFinish
    End Enum

    Private package As Integer = 1
    Public ReadOnly Property PackageSize As Integer
        Get
            Return Me.package
        End Get
    End Property

    Public status As SiUSBModel.ComStatus = SiUSBModel.ComStatus.OnIdle
    Public TxBuffer As List(Of Byte)
    Public RxBuffer As List(Of Byte)
    Private _txByteCount As Long = 0
    Public ReadOnly Property TxByteCount As Long
        Get
            Return _txByteCount
        End Get
    End Property
    Private _rxByteCount As Long = 0
    Public ReadOnly Property RxByteCount As Long
        Get
            Return _rxByteCount
        End Get
    End Property



    Sub New(packageSize As Integer)
        Me.status = ComStatus.OnIdle
        Me.TxBuffer = New List(Of Byte)
        Me.RxBuffer = New List(Of Byte)
        Me.package = packageSize
    End Sub


    Public Sub TxCount()
        Me._txByteCount += Me.TxBuffer.Count
    End Sub


    Public Sub TxClear()
        Me.TxBuffer.Clear()
    End Sub


    Public Sub RxCount()
        Me._rxByteCount += Me.RxBuffer.Count
    End Sub


    Public Sub RxClear()
        Me.RxBuffer.Clear()
    End Sub


    Public Function CRC16(buffer() As Byte) As Byte()
        Dim bytes = New List(Of Byte)
        Dim temp As Long
        Dim crc As Long

        bytes.AddRange(buffer)

        For i = 0 To UBound(buffer) - 1
            temp = buffer(i) * &H100&
            crc = crc Xor temp
            For j = 0 To 7
                If (crc And &H8000&) Then
                    crc = ((crc * 2) Xor &H1021&) And &HFFFF&
                Else
                    crc = (crc * 2) And &HFFFF&
                End If
            Next j
        Next i


        Dim rs = crc And &HFFFF
        Dim bs = BitConverter.GetBytes(rs)
        bytes.Add(bs(0))
        bytes.Add(bs(1))

        Return bytes.ToArray()
    End Function

End Class
