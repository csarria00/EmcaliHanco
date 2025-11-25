Imports System
Imports System.Collections.Generic
Imports System.Threading

Public Class SiUSBSimulator
    Implements IDisposable

    Private _simulacion As SiUSBSimulacion
    Private _dataQueue As New Queue(Of Byte())
    Private _readIndex As Integer = 0
    Private _currentPacket() As Byte = Nothing
    Private _syncLock As New Object()
    Private _disposed As Boolean = False
    Private _random As New Random()

    ' Eventos para simular el comportamiento real
    Public Event DataReceived As EventHandler
    Public Event ErrorOccurred As EventHandler(Of String)

    Public Sub New()
        _simulacion = New SiUSBSimulacion()
        ' Inicializar con algunos datos
        GenerarDatosIniciales()
    End Sub


    Public Function Read() As Byte()
        SyncLock _syncLock
            If _disposed Then
                Throw New ObjectDisposedException("SiUSBSimulator")
            End If

            ' Si no hay paquete actual o ya se leyó completo, obtener uno nuevo
            If _currentPacket Is Nothing OrElse _readIndex >= _currentPacket.Length Then
                If _dataQueue.Count = 0 Then
                    GenerarPaqueteDatos()
                End If

                If _dataQueue.Count > 0 Then
                    _currentPacket = _dataQueue.Dequeue()
                    _readIndex = 0
                Else
                    Return New Byte(7) {} ' Retornar array vacío
                End If
            End If

            ' Leer 8 bytes del paquete actual
            Dim bytesToRead As Integer = Math.Min(8, _currentPacket.Length - _readIndex)
            Dim buffer(7) As Byte

            Array.Copy(_currentPacket, _readIndex, buffer, 0, bytesToRead)
            _readIndex += bytesToRead

            ' Si llegamos al final del paquete, limpiar
            If _readIndex >= _currentPacket.Length Then
                _currentPacket = Nothing
                _readIndex = 0
            End If

            Return buffer
        End SyncLock
    End Function


    Public Function Write(buffer() As Byte) As Boolean
        SyncLock _syncLock
            If _disposed Then
                Throw New ObjectDisposedException("SiUSBSimulator")
            End If

            If buffer Is Nothing OrElse buffer.Length = 0 Then
                Return False
            End If

            Try
                ' Procesar el comando según el protocolo
                ProcesarComando(buffer)
                Return True
            Catch ex As Exception
                RaiseEvent ErrorOccurred(Me, $"Error en Write: {ex.Message}")
                Return False
            End Try
        End SyncLock
    End Function


    Public ReadOnly Property IsOpen As Boolean
        Get
            SyncLock _syncLock
                Return Not _disposed
            End SyncLock
        End Get
    End Property


    Public Function Connect() As Boolean
        SyncLock _syncLock
            If _disposed Then
                Return False
            End If

            ' Generar evento de conexión exitosa
            GenerarEventoConexion()
            Return True
        End SyncLock
    End Function


    Public Function Disconnect() As Boolean
        SyncLock _syncLock
            _dataQueue.Clear()
            _currentPacket = Nothing
            _readIndex = 0
            Return True
        End SyncLock
    End Function


    Public Function CanRead() As Boolean
        SyncLock _syncLock
            Return _dataQueue.Count > 0 OrElse _currentPacket IsNot Nothing
        End SyncLock
    End Function

#Region "Métodos Internos de Procesamiento"

    Private Sub GenerarDatosIniciales()
        ' Generar evento de ready al conectar
        Dim readyPacket() As Byte = _simulacion.GetBytesFrom(SiUSBSimulacion.Mode.OnReady)
        DividirEnPaquetesDe8(readyPacket)
    End Sub

    Private Sub GenerarEventoConexion()
        ' Limpiar cola existente
        _dataQueue.Clear()

        ' Generar eventos iniciales de conexión
        Dim initPacket() As Byte = _simulacion.GetBytesFrom(SiUSBSimulacion.Mode.OnInit)
        DividirEnPaquetesDe8(initPacket)

        Dim estadosPacket() As Byte = _simulacion.GetBytesFrom(SiUSBSimulacion.Mode.EstadoNodos)
        DividirEnPaquetesDe8(estadosPacket)

        RaiseEvent DataReceived(Me, EventArgs.Empty)
    End Sub

    Private Sub GenerarPaqueteDatos()
        ' Generar datos normales de operación
        Dim dataPacket() As Byte = _simulacion.GetBytesFrom(SiUSBSimulacion.Mode.Data)
        DividirEnPaquetesDe8(dataPacket)

        ' Ocasionalmente generar datos de sensores (cada 5-10 paquetes)
        If _random.Next(0, 10) > 7 Then
            Dim sensoresPacket() As Byte = _simulacion.GetBytesFrom(SiUSBSimulacion.Mode.Sensores)
            DividirEnPaquetesDe8(sensoresPacket)
        End If
    End Sub

    Private Sub ProcesarComando(buffer() As Byte)
        If buffer.Length < 8 OrElse buffer(7) <> &HFE Then
            Throw New ArgumentException("Trama incompleta o inválida")
        End If

        Select Case buffer(0)
            Case &H50 ' Comando de inicio de prueba
                If buffer(1) = &H53 AndAlso buffer(2) = &H1 Then
                    ' Extraer tensión objetivo
                    Dim tensionTarget As Single = (buffer(4) << 8 Or buffer(5)) / 10.0F
                    _simulacion.SetNodeCurrent(0, tensionTarget * 0.3F) ' Ejemplo
                    GenerarPaqueteDatos()
                End If

            Case &HAC ' Comando de detención
                If buffer(1) = &H50 AndAlso buffer(2) = &H53 Then
                    Select Case buffer(3)
                        Case &H2 ' Parada normal
                            Dim paradaPacket() As Byte = _simulacion.GetBytesFrom(SiUSBSimulacion.Mode.ParadaManual)
                            DividirEnPaquetesDe8(paradaPacket)
                        Case &H3 ' Parada emergencia
                            Dim emergenciaPacket() As Byte = _simulacion.GetBytesFrom(SiUSBSimulacion.Mode.ParadaPulsador)
                            DividirEnPaquetesDe8(emergenciaPacket)
                    End Select
                End If

            Case &H87 ' Cambio de modo
                Select Case buffer(1)
                    Case &H50 ' Modo local
                        Dim modoPacket() As Byte = _simulacion.GetBytesFrom(SiUSBSimulacion.Mode.CambioModoLocal)
                        DividirEnPaquetesDe8(modoPacket)
                    Case &H51 ' Modo remoto
                        Dim modoPacket() As Byte = _simulacion.GetBytesFrom(SiUSBSimulacion.Mode.CambioModoRemoto)
                        DividirEnPaquetesDe8(modoPacket)
                End Select

            Case &H88 ' Cambio de módulo
                _simulacion.SetCurrentModule(buffer(1))
                Dim modoPacket() As Byte = _simulacion.GetBytesFrom(SiUSBSimulacion.Mode.CambioModulo)
                DividirEnPaquetesDe8(modoPacket)

            Case Else
                Throw New ArgumentException($"Comando no reconocido: {buffer(0):X2}")
        End Select

        RaiseEvent DataReceived(Me, EventArgs.Empty)
    End Sub

    Private Sub DividirEnPaquetesDe8(packet() As Byte)
        If packet Is Nothing OrElse packet.Length = 0 Then Return

        For i As Integer = 0 To packet.Length - 1 Step 8
            Dim bytesRestantes As Integer = packet.Length - i
            Dim chunkSize As Integer = Math.Min(8, bytesRestantes)
            Dim chunk(7) As Byte

            Array.Copy(packet, i, chunk, 0, chunkSize)

            ' Rellenar con zeros si es necesario
            If chunkSize < 8 Then
                Array.Clear(chunk, chunkSize, 8 - chunkSize)
            End If

            _dataQueue.Enqueue(chunk)
        Next
    End Sub

#End Region

#Region "Métodos de Control para Testing"

    Public Sub ForceEvent(mode As SiUSBSimulacion.Mode)
        SyncLock _syncLock
            Dim eventPacket() As Byte = _simulacion.GetBytesFrom(mode)
            DividirEnPaquetesDe8(eventPacket)
            RaiseEvent DataReceived(Me, EventArgs.Empty)
        End SyncLock
    End Sub

    Public Sub SetNodeActive(nodeIndex As Integer, active As Boolean)
        _simulacion.SetNodeState(nodeIndex, active)

        ' Actualizar estados
        Dim estadosPacket() As Byte = _simulacion.GetBytesFrom(SiUSBSimulacion.Mode.EstadoNodos)
        DividirEnPaquetesDe8(estadosPacket)
    End Sub

    Public Sub SetNodeCurrentValue(nodeIndex As Integer, currentmA As Single)
        _simulacion.SetNodeCurrent(nodeIndex, currentmA)
    End Sub

#End Region

#Region "IDisposable Implementation"

    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not _disposed Then
            If disposing Then
                SyncLock _syncLock
                    _dataQueue.Clear()
                    _currentPacket = Nothing
                    _simulacion?.Dispose()
                    _simulacion = Nothing
                End SyncLock
            End If
            _disposed = True
        End If
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub

#End Region

End Class