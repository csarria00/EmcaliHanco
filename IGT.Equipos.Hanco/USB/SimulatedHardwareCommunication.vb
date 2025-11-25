Imports System.Threading
Imports System.Collections.Concurrent

Public Class SimulatedHardwareCommunication
    Implements IHardwareCommunication
    Implements IDisposable

    ' Campos privados
    Private _isConnected As Boolean = False
    Private _readTimeout As Integer = 3000
    Private _writeTimeout As Integer = 3000
    Private _disposedValue As Boolean = False
    Private ReadOnly _syncLock As New Object()
    Private ReadOnly _dataQueue As New ConcurrentQueue(Of Byte())()
    Private ReadOnly _random As New Random()
    Private _simulationThread As Thread
    Private _simulationRunning As Boolean = False
    Private _hancoSimulator As New HancoProtocolSimulator()

    ' Eventos
    Public Event ConnectionStatusChanged As EventHandler(Of ConnectionStatusEventArgs)
    Public Event DataReceived As EventHandler(Of DataReceivedEventArgs)
    Public Event ErrorOccurred As EventHandler(Of ErrorEventArgs)

#Region "Propiedades Públicas"
    Public ReadOnly Property IsConnected As Boolean Implements IHardwareCommunication.IsConnected
        Get
            SyncLock _syncLock
                Return _isConnected
            End SyncLock
        End Get
    End Property

    Public Property ReadTimeout As Integer
        Get
            Return _readTimeout
        End Get
        Set(value As Integer)
            _readTimeout = Math.Max(100, value)
        End Set
    End Property

    Public Property WriteTimeout As Integer
        Get
            Return _writeTimeout
        End Get
        Set(value As Integer)
            _writeTimeout = Math.Max(100, value)
        End Set
    End Property

    Public ReadOnly Property BytesAvailable As Integer
        Get
            SyncLock _syncLock
                Return _dataQueue.Count * 24 ' Cada trama son 24 bytes
            End SyncLock
        End Get
    End Property
#End Region

#Region "Constructor y Destructor"
    Public Sub New()
        ' Inicializar con timeouts por defecto
        _readTimeout = 3000
        _writeTimeout = 3000
    End Sub

    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not _disposedValue Then
            If disposing Then
                ' Liberar recursos administrados
                If _isConnected Then
                    Disconnect()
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

#Region "Métodos Principales de IHardwareCommunication"
    Public Function Connect() As Boolean Implements IHardwareCommunication.Connect
        SyncLock _syncLock
            If _isConnected Then Return True

            Try
                ' Inicializar simulador
                _hancoSimulator = New HancoProtocolSimulator()
                '_dataQueue.Clear()

                ' Iniciar thread de simulación
                _simulationRunning = True
                _simulationThread = New Thread(AddressOf SimulationWorker)
                _simulationThread.IsBackground = True
                _simulationThread.Start()

                _isConnected = True
                RaiseEvent ConnectionStatusChanged(Me, New ConnectionStatusEventArgs(True, "Simulación conectada exitosamente"))
                Return True

            Catch ex As Exception
                _isConnected = False
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Excepción en Connect: {ex.Message}"))
                Return False
            End Try
        End SyncLock
    End Function

    Public Function Disconnect() As Boolean Implements IHardwareCommunication.Disconnect
        SyncLock _syncLock
            If Not _isConnected Then Return True

            Try
                ' Detener simulación
                _simulationRunning = False
                If _simulationThread IsNot Nothing AndAlso _simulationThread.IsAlive Then
                    _simulationThread.Join(1000)
                End If

                '_dataQueue.Clear()
                _isConnected = False
                RaiseEvent ConnectionStatusChanged(Me, New ConnectionStatusEventArgs(False, "Simulación desconectada"))
                Return True

            Catch ex As Exception
                _isConnected = False
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Excepción en Disconnect: {ex.Message}"))
                Return False
            End Try
        End SyncLock
    End Function

    Public Function Write(buffer() As Byte) As Boolean Implements IHardwareCommunication.Write
        SyncLock _syncLock
            If Not _isConnected Then
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs("No hay conexión establecida"))
                Return False
            End If

            If buffer Is Nothing OrElse buffer.Length = 0 Then
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs("Buffer de escritura vacío"))
                Return False
            End If

            Try
                ' Procesar el comando a través del simulador de protocolo
                Dim response = _hancoSimulator.ProcessCommand(buffer)

                If response IsNot Nothing AndAlso response.Length > 0 Then
                    _dataQueue.Enqueue(response)
                    RaiseEvent DataReceived(Me, New DataReceivedEventArgs(response))
                End If

                Return True

            Catch ex As Exception
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Excepción en Write: {ex.Message}"))
                Return False
            End Try
        End SyncLock
    End Function

    Public Function Read() As Byte() Implements IHardwareCommunication.Read
        SyncLock _syncLock
            If Not _isConnected Then
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs("No hay conexión establecida"))
                Return New Byte() {}
            End If

            Try
                Dim data As Byte() = Nothing
                If _dataQueue.TryDequeue(data) Then
                    Return data
                Else
                    ' No hay datos en cola, devolver array vacío
                    Return New Byte() {}
                End If

            Catch ex As Exception
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Excepción en Read: {ex.Message}"))
                Return New Byte() {}
            End Try
        End SyncLock
    End Function

    Public Function CanRead() As Boolean Implements IHardwareCommunication.CanRead
        SyncLock _syncLock
            Return _isConnected AndAlso Not _dataQueue.IsEmpty
        End SyncLock
    End Function

    Public Function GetNumDevices() As Integer Implements IHardwareCommunication.GetNumDevices
        SyncLock _syncLock
            ' Simular que siempre hay 1 dispositivo disponible
            Return 1
        End SyncLock
    End Function

    Public Sub SetTimeouts(readTimeout As Integer, writeTimeout As Integer) Implements IHardwareCommunication.SetTimeouts
        SyncLock _syncLock
            _readTimeout = readTimeout
            _writeTimeout = writeTimeout
        End SyncLock
    End Sub
#End Region

#Region "Métodos de Simulación"
    Private Sub SimulationWorker()
        Dim lastEnvironmentalUpdate As Integer = Environment.TickCount
        Dim environmentalInterval As Integer = 5000 ' 5 segundos

        While _simulationRunning
            Try
                Dim currentTime = Environment.TickCount

                ' Generar datos ambientales periódicamente
                If currentTime - lastEnvironmentalUpdate >= environmentalInterval Then
                    GenerateEnvironmentalData()
                    lastEnvironmentalUpdate = currentTime
                End If

                ' Generar datos de prueba si está en ejecución
                If _hancoSimulator.IsTestRunning Then
                    GenerateTestData()
                End If

                Thread.Sleep(100) ' 100ms entre iteraciones

            Catch ex As Exception
                ' Silenciar errores en el thread de simulación
                Thread.Sleep(1000)
            End Try
        End While
    End Sub

    Private Sub GenerateTestData()
        Dim testData = _hancoSimulator.GenerateTestData()
        If testData IsNot Nothing AndAlso testData.Length > 0 Then
            _dataQueue.Enqueue(testData)
            RaiseEvent DataReceived(Me, New DataReceivedEventArgs(testData))
        End If
    End Sub

    Private Sub GenerateEnvironmentalData()
        Dim envData = _hancoSimulator.GenerateEnvironmentalData()
        If envData IsNot Nothing AndAlso envData.Length > 0 Then
            _dataQueue.Enqueue(envData)
            RaiseEvent DataReceived(Me, New DataReceivedEventArgs(envData))
        End If
    End Sub

    Public Sub ForceEvent(eventType As HancoProtocolSimulator.HancoEventType, Optional parameter As Object = Nothing)
        SyncLock _syncLock
            If _isConnected Then
                Dim eventData = _hancoSimulator.GenerateEvent(eventType, parameter)
                If eventData IsNot Nothing AndAlso eventData.Length > 0 Then
                    _dataQueue.Enqueue(eventData)
                    RaiseEvent DataReceived(Me, New DataReceivedEventArgs(eventData))
                End If
            End If
        End SyncLock
    End Sub
#End Region

#Region "Métodos de Utilidad"
    Public Function GetSimulationStatus() As SimulationStatus
        SyncLock _syncLock
            Return New SimulationStatus() With {
                .IsConnected = _isConnected,
                .IsTestRunning = _hancoSimulator.IsTestRunning,
                .QueuedMessages = _dataQueue.Count,
                .CurrentTension = _hancoSimulator.CurrentTension,
                .TargetTension = _hancoSimulator.TargetTension,
                .ElapsedTime = _hancoSimulator.ElapsedTime
            }
        End SyncLock
    End Function

    Public Sub ResetSimulation()
        SyncLock _syncLock
            _hancoSimulator.Reset()
            '_dataQueue.Clear()
        End SyncLock
    End Sub

    Public Function ReadWithTimeout(Optional timeoutMs As Integer = -1) As Byte()
        If timeoutMs = -1 Then timeoutMs = _readTimeout

        Dim startTime = Environment.TickCount
        While (Environment.TickCount - startTime) < timeoutMs
            If CanRead() Then
                Return Read()
            End If
            Thread.Sleep(10)
        End While

        RaiseEvent ErrorOccurred(Me, New ErrorEventArgs("Timeout esperando datos"))
        Return New Byte() {}
    End Function

    Public Function WriteAndRead(buffer() As Byte, Optional readTimeoutMs As Integer = -1) As Byte()
        If Write(buffer) Then
            Return ReadWithTimeout(readTimeoutMs)
        Else
            Return New Byte() {}
        End If
    End Function
#End Region
End Class

#Region "Clases de Soporte para Simulación"
Public Class SimulationStatus
    Public Property IsConnected As Boolean
    Public Property IsTestRunning As Boolean
    Public Property QueuedMessages As Integer
    Public Property CurrentTension As Single
    Public Property TargetTension As Single
    Public Property ElapsedTime As Integer
    Public Property NodeCurrents As Single()
    Public Property NodeStates As Boolean()

    Public Sub New()
        NodeCurrents = New Single(7) {}
        NodeStates = New Boolean(7) {}
    End Sub
End Class

Public Class HancoProtocolSimulator
    Public Enum HancoEventType
        None
        Ready
        TestStarted
        TestCompleted
        ManualStop
        LowPressure
        DoorOpen
        OverCurrent
        TensionFailure
        Timeout
        CommunicationError
    End Enum

    ' Campos privados
    Private _currentTension As Single = 0.0F
    Private _targetTension As Single = 0.0F
    Private _elapsedTime As Integer = 0
    Private _testRunning As Boolean = False
    Private _nodeCurrents(7) As Single
    Private _nodeStates(7) As Boolean
    Private _random As New Random()
    Private _startTime As Integer = 0

    ' Propiedades públicas
    Public ReadOnly Property IsTestRunning As Boolean
        Get
            Return _testRunning
        End Get
    End Property

    Public ReadOnly Property CurrentTension As Single
        Get
            Return _currentTension
        End Get
    End Property

    Public ReadOnly Property TargetTension As Single
        Get
            Return _targetTension
        End Get
    End Property

    Public ReadOnly Property ElapsedTime As Integer
        Get
            Return _elapsedTime
        End Get
    End Property

    Public Sub New()
        Reset()
    End Sub

    Public Sub Reset()
        _currentTension = 0.0F
        _targetTension = 0.0F
        _elapsedTime = 0
        _testRunning = False
        _startTime = 0

        For i As Integer = 0 To 7
            _nodeCurrents(i) = 0.1F
            _nodeStates(i) = True
        Next
    End Sub

    Public Function ProcessCommand(buffer() As Byte) As Byte()
        If buffer Is Nothing OrElse buffer.Length < 8 Then
            Return Nothing
        End If

        Try
            Select Case buffer(0)
                Case &H50 ' Comando de control
                    Return ProcessControlCommand(buffer)

                Case &HAC ' Comando de parada
                    Return ProcessStopCommand(buffer)

                Case &H87 ' Cambio de modo
                    Return ProcessModeCommand(buffer)

                Case Else
                    Return GenerateErrorResponse("Comando no reconocido")
            End Select

        Catch ex As Exception
            Return GenerateErrorResponse($"Error procesando comando: {ex.Message}")
        End Try
    End Function

    Public Function GenerateTestData() As Byte()
        If Not _testRunning Then Return Nothing

        ' Actualizar estado de la prueba
        UpdateTestState()

        Dim buffer(23) As Byte
        buffer(0) = &H80 ' Tipo: datos de prueba

        ' Generar datos de corriente para 8 nodos
        For i As Integer = 0 To 7
            If _nodeStates(i) Then
                ' Corriente con variación aleatoria
                Dim variation = (_random.NextDouble() - 0.5) * 2.0
                _nodeCurrents(i) = Math.Max(0.1F, Math.Min(50.0F, _nodeCurrents(i) + CSng(variation)))
            Else
                _nodeCurrents(i) = 0.1F
            End If

            Dim currentInt As Integer = CInt(_nodeCurrents(i) * 100)
            buffer(1 + i * 2) = CByte((currentInt >> 8) And &HFF) ' DATOH
            buffer(2 + i * 2) = CByte(currentInt And &HFF)        ' DATOL
        Next

        ' Datos de tensión (bytes 20-21)
        Dim tensionInt As Integer = CInt(_currentTension * 1000)
        buffer(20) = CByte((tensionInt >> 8) And &HFF)
        buffer(21) = CByte(tensionInt And &HFF)

        ' Bytes fijos según protocolo
        buffer(18) = &H8B
        buffer(23) = &H8B

        Return buffer
    End Function

    Public Function GenerateEnvironmentalData() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H90 ' Tipo: datos ambientales

        ' Sensor 1 (área de ensayos)
        Dim temp1 As Single = 22.5F + CSng(_random.NextDouble() * 5.0F)
        Dim hum1 As Single = 45.0F + CSng(_random.NextDouble() * 10.0F)

        Dim temp1Int As Integer = CInt(temp1 * 100)
        Dim hum1Int As Integer = CInt(hum1 * 100)

        buffer(1) = CByte((temp1Int >> 8) And &HFF)
        buffer(2) = CByte(temp1Int And &HFF)
        buffer(3) = CByte((hum1Int >> 8) And &HFF)
        buffer(4) = CByte(hum1Int And &HFF)

        ' Sensor 2 (área de acondicionamiento)
        Dim temp2 As Single = 20.0F + CSng(_random.NextDouble() * 3.0F)
        Dim hum2 As Single = 50.0F + CSng(_random.NextDouble() * 5.0F)

        Dim temp2Int As Integer = CInt(temp2 * 100)
        Dim hum2Int As Integer = CInt(hum2 * 100)

        buffer(5) = CByte((temp2Int >> 8) And &HFF)
        buffer(6) = CByte(temp2Int And &HFF)
        buffer(7) = CByte((hum2Int >> 8) And &HFF)
        buffer(8) = CByte(hum2Int And &HFF)

        ' Bytes fijos
        buffer(18) = &H8B
        buffer(23) = &H8B

        Return buffer
    End Function

    Public Function GenerateEvent(eventType As HancoEventType, Optional parameter As Object = Nothing) As Byte()
        Select Case eventType
            Case HancoEventType.Ready
                Return GenerateReadyEvent()
            Case HancoEventType.TestStarted
                Return GenerateTestStartedEvent()
            Case HancoEventType.TestCompleted
                Return GenerateTestCompletedEvent()
            Case HancoEventType.ManualStop
                Return GenerateManualStopEvent(parameter)
            Case HancoEventType.LowPressure
                Return GenerateLowPressureEvent()
            Case HancoEventType.DoorOpen
                Return GenerateDoorOpenEvent()
            Case HancoEventType.OverCurrent
                Return GenerateOverCurrentEvent(parameter)
            Case HancoEventType.TensionFailure
                Return GenerateTensionFailureEvent()
            Case HancoEventType.Timeout
                Return GenerateTimeoutEvent()
            Case Else
                Return Nothing
        End Select
    End Function

    Private Sub UpdateTestState()
        If _testRunning Then
            ' Simular rampa de tensión (1 kV por segundo)
            If _currentTension < _targetTension Then
                _currentTension = Math.Min(_currentTension + 1.0F, _targetTension)
            End If

            ' Actualizar tiempo transcurrido
            If _startTime > 0 Then
                _elapsedTime = (Environment.TickCount - _startTime) \ 1000
            End If

            ' Simular eventual falla después de 30 segundos (10% de probabilidad)
            If _elapsedTime > 30 AndAlso _random.Next(100) < 10 Then
                Dim failedNode = _random.Next(8)
                _nodeStates(failedNode) = False
                _nodeCurrents(failedNode) = 55.0F ' Sobrecorriente
            End If
        End If
    End Sub

    Private Function ProcessControlCommand(buffer() As Byte) As Byte()
        If buffer(1) = &H53 And buffer(2) = &H1 Then ' Comando de inicio
            _targetTension = (buffer(4) << 8 Or buffer(5)) / 10.0F
            _startTime = Environment.TickCount
            _testRunning = True
            Return GenerateTestStartedEvent()
        End If
        Return Nothing
    End Function

    Private Function ProcessStopCommand(buffer() As Byte) As Byte()
        If buffer(1) = &H50 And buffer(2) = &H53 Then
            Select Case buffer(3)
                Case &H2 ' Parada normal
                    _testRunning = False
                    Return GenerateManualStopEvent(1)
                Case &H3 ' Parada emergencia
                    _testRunning = False
                    Return GenerateManualStopEvent(0)
            End Select
        End If
        Return Nothing
    End Function

    Private Function ProcessModeCommand(buffer() As Byte) As Byte()
        Dim buff(23) As Byte
        buff(0) = &H87
        buff(18) = &H8B
        buff(23) = &H8B

        If buff(2) = &H1 Then
            buff(1) = &H50 ' Modo local
        ElseIf buff(2) = &H2 Then
            buff(1) = &H51 ' Modo remoto
        End If

        Return buff
    End Function

    Private Function GenerateReadyEvent() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H60
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function GenerateTestStartedEvent() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H89
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function GenerateTestCompletedEvent() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H86
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function GenerateManualStopEvent(reason As Object) As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H81
        buffer(1) = CByte(If(reason Is Nothing, 0, Convert.ToInt32(reason)))
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function GenerateLowPressureEvent() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H82
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function GenerateDoorOpenEvent() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H83
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function GenerateOverCurrentEvent(parameter As Object) As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H84
        If parameter IsNot Nothing Then
            buffer(22) = CByte(Convert.ToInt32(parameter))
        End If
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function GenerateTensionFailureEvent() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H85
        buffer(1) = &H2
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function GenerateTimeoutEvent() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H85
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function GenerateErrorResponse(message As String) As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H81
        buffer(1) = &H4
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function
End Class
#End Region