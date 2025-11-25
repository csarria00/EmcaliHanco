Imports System.ComponentModel
Imports System.Threading
Imports IGT.Equipos.Core

Public Class SiUSBController
    Implements IDisposable

    Private _worker As BackgroundWorker
    Private _isRunning As Boolean = False
    Private _disposedValue As Boolean = False

    ' Eventos públicos
    Public Event DataReceived(buffer() As Byte)
    Public Event StatusChanged(message As String)
    Public Event ErrorOccurred(message As String)

    Public ReadOnly Property IsConnected As Boolean
        Get
            Return SiUSBXp.IsOpen
        End Get
    End Property

    Public Sub New()
        InitializeWorker()
    End Sub

    Private Sub InitializeWorker()
        _worker = New BackgroundWorker()
        _worker.WorkerSupportsCancellation = True
        AddHandler _worker.DoWork, AddressOf Worker_DoWork
        _isRunning = True
        _worker.RunWorkerAsync()
    End Sub

    ' Hilo principal de lectura USB
    Private Sub Worker_DoWork(sender As Object, e As DoWorkEventArgs)
        Dim worker = DirectCast(sender, BackgroundWorker)
        Dim ack As Byte() = {&HAC, &H0, &H0, &H0, &H0, &H0, &H0, &HFE}

        While Not worker.CancellationPending And _isRunning
            Try
                Logger.Instance.Write("Hilo USB iniciado", LogModel.LogType.Com)

                If SiUSBXp.IsOpen AndAlso SiUSBXp.CanRead() Then
                    ' Leer con verificación de éxito
                    Dim buffer1 = SiUSBXp.Read()
                    If buffer1 Is Nothing OrElse buffer1.Length < 8 Then
                        Debug.WriteLine("Buffer 1 incompleto o nulo")
                        Return
                    End If

                    Dim buffer2 = SiUSBXp.Read()
                    If buffer2 Is Nothing OrElse buffer2.Length < 8 Then
                        Debug.WriteLine("Buffer 2 incompleto o nulo")
                        Return
                    End If

                    Dim buffer3 = SiUSBXp.Read()
                    If buffer3 Is Nothing OrElse buffer3.Length < 8 Then
                        Debug.WriteLine("Buffer 3 incompleto o nulo")
                        Return
                    End If

                    ' Combinar buffers (24 bytes total)
                    Dim fullBuffer(23) As Byte
                    Buffer.BlockCopy(buffer1, 0, fullBuffer, 0, Math.Min(buffer1.Length, 8))
                    Buffer.BlockCopy(buffer2, 0, fullBuffer, 8, Math.Min(buffer2.Length, 8))
                    Buffer.BlockCopy(buffer3, 0, fullBuffer, 16, Math.Min(buffer3.Length, 8))

                    Thread.Sleep(20)
                    Send(ack)

                    If fullBuffer IsNot Nothing AndAlso fullBuffer.Length >= 24 Then
                        ' Disparar evento de datos recibidos
                        RaiseEvent DataReceived(fullBuffer)
                    End If

                    fullBuffer = Nothing
                End If

                Thread.Sleep(50) ' Pequeña pausa para no saturar

            Catch ex As ThreadAbortException
                Logger.Instance.Write($"Error en hilo USB: {ex.Message}", LogModel.LogType.Error)
                Exit While
            Catch ex As Exception
                RaiseEvent ErrorOccurred($"Error en lectura USB: {ex.Message}")
                Thread.Sleep(100)
            End Try
        End While
    End Sub



#Region "Métodos Públicos Simplificados"

    Public Function Connect() As Boolean
        Try
            If SiUSBXp.DLLExist($"{Routes.Instance.Folder.Main}\SiUSBXp.dll") Then
                If SiUSBXp.Connect() Then
                    RaiseEvent StatusChanged("Conectado al equipo")
                    Return True
                End If
            End If
            Return False
        Catch ex As Exception
            RaiseEvent ErrorOccurred($"Error conectando: {ex.Message}")
            Return False
        End Try
    End Function

    Public Function Disconnect() As Boolean
        Try
            If SiUSBXp.IsOpen Then
                If SiUSBXp.Disconect() Then
                    RaiseEvent StatusChanged("Desconectado")
                    Return True
                End If
            End If
            Return False
        Catch ex As Exception
            RaiseEvent ErrorOccurred($"Error desconectando: {ex.Message}")
            Return False
        End Try
    End Function

    Public Function Send(buffer() As Byte) As Boolean
        Try
            If SiUSBXp.IsOpen Then
                Return SiUSBXp.Write(buffer)
            Else
                RaiseEvent ErrorOccurred("No hay conexión con el equipo")
                Return False
            End If
        Catch ex As Exception
            RaiseEvent ErrorOccurred($"Error enviando datos: {ex.Message}")
            Return False
        End Try
    End Function

    Public Sub FlushBuffers()
        Try
            If SiUSBXp.IsOpen Then
                SiUSBXp.FlushBuffers()
            End If
        Catch ex As Exception
            Debug.WriteLine($"Error flushing buffers: {ex.Message}")
        End Try
    End Sub

#End Region

#Region "IDisposable Support"

    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not _disposedValue Then
            If disposing Then
                _isRunning = False
                _worker?.CancelAsync()
                Thread.Sleep(100)

                If SiUSBXp.IsOpen Then
                    SiUSBXp.Disconect()
                End If
            End If
            _disposedValue = True
        End If
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub

#End Region

End Class