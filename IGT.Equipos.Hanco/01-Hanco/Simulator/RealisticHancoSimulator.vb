Imports System.ComponentModel
Imports System.Threading
Imports IGT.Equipos.Hanco.HancoDomain

Public Class RealisticHancoSimulator
    Implements IDisposable
    Implements INotifyPropertyChanged

    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged
    Public Event DataReceived(buffer() As Byte)
    Public Event SimulationStateChanged(state As SimulationState)
    Public Event TestPhaseChanged(phase As TestPhase)
    Public Event EppFailed(nodeIndex As Integer, reason As String)

#Region "Enumeraciones"
    Public Enum SimulationState
        Disconnected
        Connected
        Ready
        Running
        Paused
        Stopped
        Completed
        [Error]
    End Enum

    Public Enum OperationMode
        Local
        Remote
    End Enum

    Public Enum ModuleType
        None = 0
        Guantes = 1
        Mangas = 2
        Mantas = 3
        Botas = 4
        Cobertores = 5
        [Error] = 254
        Trama = 255
    End Enum

    Public Enum TestPhase
        Idle
        RampUp
        Stable
        RampDown
        Completed
        [Error]
    End Enum
#End Region

#Region "Constantes y Campos"
    Private Const RAMP_RATE As Single = 1.0F ' 1 kV/s
    Private Const UPDATE_INTERVAL As Integer = 100 ' 100ms para updates precisos

    Private _simulationTimer As System.Timers.Timer
    Private _random As New Random()
    Private _disposedValue As Boolean = False

    Private _currentPhase As TestPhase = TestPhase.Idle
    Private _simulationState As SimulationState = SimulationState.Disconnected
    Private _testStartTime As Integer = 0
    Private _phaseStartTime As Integer = 0

    Private _nodeConditions(7) As EppCondition
    Private _nodeFailures(7) As Boolean
    Private _nodeFailureTimes(7) As Integer

    Private ReadOnly _hancoModel As HancoModel = HancoModel.Instance
    Private ReadOnly _syncLock As New Object()

    ' Mapeo de posiciones del firmware
    Private _nodePositionMap As Integer() = {0, 4, 1, 5, 2, 6, 3, 7}
#End Region

#Region "Propiedades"
    Public Property TensionTarget As Single = 0
    Public Property CurrentTension As Single = 0
    Public Property CorrienteTarget As Single = 5.0F
    Public Property TiempoTarget As Integer = 60

    Public Property ElapsedTime As Integer = 0
    Public Property RemainingTime As Integer = 0
    Public Property PhaseElapsedTime As Integer = 0

    Public Property OperationHancoMode As OperationMode = OperationMode.Local
    Public Property CurrentModule As ModuleType = ModuleType.Guantes

    Public ReadOnly Property CurrentPhase As TestPhase
        Get
            Return _currentPhase
        End Get
    End Property

    Public ReadOnly Property CurrentState As SimulationState
        Get
            Return _simulationState
        End Get
    End Property

    Public Property VariationPercentage As Single = 0.05F ' 5% de variación
    Public Property FailureProbability As Single = 0.1F ' 10% probabilidad de falla
    Public Property IsRunning As Boolean = False
#End Region

#Region "Constructor y Destructor"
    Public Sub New()
        ' Usar System.Timers.Timer en lugar de Threading.Timer
        _simulationTimer = New System.Timers.Timer(UPDATE_INTERVAL)
        AddHandler _simulationTimer.Elapsed, AddressOf SimulationTimer_Elapsed
        _simulationTimer.AutoReset = True
        _simulationTimer.Enabled = False

        InitializeNodeConditions()
    End Sub

    Private Sub InitializeNodeConditions()
        For i As Integer = 0 To 7
            _nodeConditions(i) = EppCondition.Nuevo
            _nodeFailures(i) = False
            _nodeFailureTimes(i) = -1
        Next
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub

    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not _disposedValue Then
            If disposing Then
                _simulationTimer?.Dispose()
            End If
            _disposedValue = True
        End If
    End Sub
#End Region

#Region "Métodos Públicos de Control"
    Public Sub Connect()
        If _simulationState <> SimulationState.Disconnected Then Return

        SetSimulationState(SimulationState.Connected)

        ' No usar Thread.Sleep que bloquea la UI
        Task.Run(Async Function()
                     Await Task.Delay(300) ' Espera asíncrona
                     SyncLock _syncLock
                         SyncWithDomainModel()
                         SetSimulationState(SimulationState.Ready)
                         _simulationTimer.Enabled = True
                         GenerateHancoReady()
                     End SyncLock
                 End Function)
    End Sub

    Public Sub Disconnect()
        SyncLock _syncLock
            [Stop]()
            SetSimulationState(SimulationState.Disconnected)
            '_simulationTimer.Change(Timeout.Infinite, Timeout.Infinite)
        End SyncLock
    End Sub

    Public Sub Start()
        SyncLock _syncLock
            If _simulationState <> SimulationState.Ready Then
                Throw New InvalidOperationException("El simulador no está listo. Conecte primero.")
            End If

            If IsRunning Then Return

            _testStartTime = Environment.TickCount
            _phaseStartTime = _testStartTime
            _currentPhase = TestPhase.RampUp

            ElapsedTime = 0
            RemainingTime = TiempoTarget
            PhaseElapsedTime = 0

            ' Configurar condiciones de EPPs basado en probabilidades
            SetupEppConditions()

            IsRunning = True
            SetSimulationState(SimulationState.Running)
            GenerateTempoStarted()
        End SyncLock
    End Sub

    Public Sub [Stop]()
        SyncLock _syncLock
            If Not IsRunning AndAlso _simulationState <> SimulationState.Running Then Return

            IsRunning = False
            _currentPhase = TestPhase.Idle
            SetSimulationState(SimulationState.Ready)
            GenerateManualStopEvent(1) ' Parada normal
        End SyncLock
    End Sub

    Public Sub EmergencyStop()
        SyncLock _syncLock
            IsRunning = False
            _currentPhase = TestPhase.Idle
            SetSimulationState(SimulationState.Ready)
            GenerateManualStopEvent(0) ' Parada emergencia
        End SyncLock
    End Sub

    Public Sub Pause()
        SyncLock _syncLock
            If Not IsRunning Or _simulationState <> SimulationState.Running Then Return

            IsRunning = False
            SetSimulationState(SimulationState.Paused)
        End SyncLock
    End Sub

    Public Sub ResumeSimulation()
        SyncLock _syncLock
            If _simulationState <> SimulationState.Paused Then Return

            IsRunning = True
            SetSimulationState(SimulationState.Running)
        End SyncLock
    End Sub
#End Region

#Region "Configuración de Condiciones de EPP"
    Private Sub SetupEppConditions()
        For i As Integer = 0 To 7
            If _hancoModel.nodos(i).hasEpp Then
                ' Determinar condición basado en probabilidad y edad del EPP
                Dim epp = _hancoModel.nodos(i).EnsayoConfig.Epp
                Dim edadEpp As Single = CalcularEdadEPP(epp) ' Método que determinaría la edad basado en fecha fabricación

                Dim rand = _random.NextDouble()

                If edadEpp < 0.3 Then ' EPP nuevo (<30% de vida útil)
                    If rand < 0.85 Then ' 85% nuevos
                        _nodeConditions(i) = EppCondition.Nuevo
                    ElseIf rand < 0.95 Then ' 10% desgastados
                        _nodeConditions(i) = EppCondition.Desgastado
                    Else ' 5% fallados
                        _nodeConditions(i) = EppCondition.Fallado
                        _nodeFailures(i) = True
                        _nodeFailureTimes(i) = _random.Next(3, Math.Max(8, TiempoTarget - 10))
                    End If
                ElseIf edadEpp < 0.7 Then ' EPP medio (30-70% vida útil)
                    If rand < 0.6 Then ' 60% nuevos
                        _nodeConditions(i) = EppCondition.Nuevo
                    ElseIf rand < 0.9 Then ' 30% desgastados
                        _nodeConditions(i) = EppCondition.Desgastado
                    Else ' 10% fallados
                        _nodeConditions(i) = EppCondition.Fallado
                        _nodeFailures(i) = True
                        _nodeFailureTimes(i) = _random.Next(2, Math.Max(6, TiempoTarget - 15))
                    End If
                Else ' EPP viejo (>70% vida útil)
                    If rand < 0.3 Then ' 30% nuevos
                        _nodeConditions(i) = EppCondition.Nuevo
                    ElseIf rand < 0.7 Then ' 40% desgastados
                        _nodeConditions(i) = EppCondition.Desgastado
                    Else ' 30% fallados
                        _nodeConditions(i) = EppCondition.Fallado
                        _nodeFailures(i) = True
                        _nodeFailureTimes(i) = _random.Next(1, Math.Max(4, TiempoTarget - 20))
                    End If
                End If

                _hancoModel.nodos(i).CondicionEPP = _nodeConditions(i)
                _hancoModel.nodos(i).ActualizarPerfilElectrico()
            End If
        Next
    End Sub

    Private Function CalcularEdadEPP(epp As HancoDomain.EppModel) As Single
        ' Simular edad basada en código o datos del EPP
        ' En una implementación real, esto usaría la fecha de fabricación
        Dim hash = epp.Codigo.GetHashCode()
        Return (hash Mod 100) / 100.0F ' Valor entre 0 y 1
    End Function

#End Region

#Region "Método Principal de Simulación"
    Private Sub TimerCallback(state As Object)
        If _simulationState = SimulationState.Disconnected Then Return

        Try
            SyncLock _syncLock
                If _simulationState = SimulationState.Running AndAlso IsRunning Then
                    ProcessTestPhase()
                ElseIf _simulationState = SimulationState.Ready Then
                    GenerateEnvironmentalData()
                End If
            End SyncLock
        Catch ex As Exception
            Debug.WriteLine($"Error en simulación: {ex.Message}")
        End Try
    End Sub

    Private Sub SimulationTimer_Elapsed(sender As Object, e As System.Timers.ElapsedEventArgs)
        If _simulationState = SimulationState.Disconnected Then Return

        Try
            SyncLock _syncLock
                If _simulationState = SimulationState.Running Then
                    ProcessTestPhase()
                Else
                    GenerateEnvironmentalData()
                End If
            End SyncLock
        Catch ex As Exception
            Debug.WriteLine($"Error en simulación: {ex.Message}")
        End Try
    End Sub


    Private Sub ProcessTestPhase()
        Dim currentTime = Environment.TickCount
        Dim elapsedTotal = (currentTime - _testStartTime) / 1000.0F
        Dim elapsedPhase = (currentTime - _phaseStartTime) / 1000.0F

        Select Case _currentPhase
            Case TestPhase.RampUp
                ProcessRampUpPhase(elapsedTotal, elapsedPhase)
            Case TestPhase.Stable
                ProcessStablePhase(elapsedTotal, elapsedPhase)
            Case TestPhase.RampDown
                ProcessRampDownPhase(elapsedTotal, elapsedPhase)
        End Select

        ' Generar datos de prueba
        GenerateTestData()
    End Sub

    Private Sub ProcessRampUpPhase(elapsedTotal As Single, elapsedPhase As Single)
        ' Simular rampa no lineal (más realista)
        Dim progress As Single = elapsedPhase / (TensionTarget / RAMP_RATE)

        ' Curva de aceleración suave (ease-in)
        If progress < 0.3 Then
            ' Inicio más lento
            CurrentTension = TensionTarget * (progress * progress * 0.5F)
        ElseIf progress < 0.7 Then
            ' Parte lineal
            CurrentTension = TensionTarget * (0.045F + (progress - 0.3F) * 0.9F)
        Else
            ' Final más lento (suavizado)
            Dim remainingProgress As Single = progress - 0.7F
            CurrentTension = TensionTarget * (0.675F + remainingProgress * 0.3F * (1 - remainingProgress * 0.5F))
        End If

        ' Pequeñas fluctuaciones de tensión (como en equipo real)
        Dim fluctuation As Single = _random.NextDouble() * 0.3F - 0.15F ' ±0.15 kV
        CurrentTension += fluctuation

        CurrentTension = Math.Min(CurrentTension, TensionTarget)

        ' Verificar si alcanzamos la tensión objetivo con tolerancia
        If Math.Abs(CurrentTension - TensionTarget) <= 0.2F Then ' 200V de tolerancia
            _currentPhase = TestPhase.Stable
            _phaseStartTime = Environment.TickCount
            _hancoModel.initialized = True
            SetTestPhase(TestPhase.Stable)
            GenerateTensionStabilized()
        End If
    End Sub

    Private Sub ProcessStablePhase(elapsedTotal As Single, elapsedPhase As Single)
        If _hancoModel.initialized Then
            ElapsedTime = CInt(elapsedTotal)
            RemainingTime = Math.Max(0, TiempoTarget - ElapsedTime)
            PhaseElapsedTime = CInt(elapsedPhase)

            ' Verificar fallas programadas
            CheckForScheduledFailures()

            ' Verificar si el tiempo se completó
            If ElapsedTime >= TiempoTarget Then
                _currentPhase = TestPhase.RampDown
                _phaseStartTime = Environment.TickCount
                SetTestPhase(TestPhase.RampDown)
                GenerateTimeoutEvent()
            End If
        End If
    End Sub

    Private Sub ProcessRampDownPhase(elapsedTotal As Single, elapsedPhase As Single)
        CurrentTension = Math.Max(0, TensionTarget - (elapsedPhase * RAMP_RATE))

        If CurrentTension <= 0 Then
            _currentPhase = TestPhase.Completed
            IsRunning = False
            SetSimulationState(SimulationState.Completed)
            SetTestPhase(TestPhase.Completed)
            GenerateCompletionEvent()
        End If
    End Sub

    Private Sub CheckForScheduledFailures()
        For i As Integer = 0 To 7
            If _nodeFailures(i) AndAlso _nodeFailureTimes(i) > 0 AndAlso ElapsedTime >= _nodeFailureTimes(i) Then
                TriggerEppFailure(i)
                _nodeFailures(i) = False ' Prevenir múltiples triggers
            End If
        Next
    End Sub

    Private Sub TriggerEppFailure(nodeIndex As Integer)
        _hancoModel.nodos(nodeIndex).isOverCurrent = True
        _hancoModel.nodos(nodeIndex).HaFallado = True
        _hancoModel.nodos(nodeIndex).isOn = False ' Apagar nodo fallado

        RaiseEvent EppFailed(nodeIndex, "Sobrecorriente detectada")
        GenerateOverCurrentEvent(nodeIndex)
    End Sub
#End Region

#Region "Generación de Datos de Prueba"
    Private Sub GenerateTestData()
        Dim buffer(23) As Byte
        buffer(0) = &H80 ' Tipo: datos de prueba

        ' Calcular corrientes para cada nodo
        For i As Integer = 0 To 7
            Dim currentValue As Single = 0.1F ' Valor mínimo

            If _hancoModel.nodos(i).hasEpp AndAlso _hancoModel.nodos(i).isOn Then
                currentValue = _hancoModel.nodos(i).CalcularCorriente(CurrentTension, _currentPhase)

                ' Añadir variación aleatoria
                Dim variation = currentValue * VariationPercentage * (CSng(_random.NextDouble()) - 0.5F) * 2
                currentValue = Math.Max(0.1F, Math.Min(50.0F, currentValue + variation))
            End If

            ' Actualizar modelo
            _hancoModel.nodos(i).corriente.value = currentValue
            _hancoModel.nodos(i).corriente.Add(currentValue)

            ' Convertir a bytes (2 bytes por canal)
            Dim valueInt As Integer = CInt(currentValue * 100)
            Dim physicalIndex = _nodePositionMap(i)
            Dim bytePos = 1 + (physicalIndex * 2)

            buffer(bytePos) = CByte((valueInt >> 8) And &HFF)
            buffer(bytePos + 1) = CByte(valueInt And &HFF)
        Next

        ' Bytes de tensión (20-21)
        Dim tensionInt As Integer = CInt(CurrentTension * 1000)
        buffer(20) = CByte((tensionInt >> 8) And &HFF)
        buffer(21) = CByte(tensionInt And &HFF)

        ' Bytes fijos
        buffer(18) = &H8B
        buffer(19) = &H0
        buffer(22) = &H0
        buffer(23) = &H8B

        RaiseEvent DataReceived(buffer)
        UpdateDomainModel()
    End Sub

    Private Sub GenerateEnvironmentalData()
        ' Solo enviar datos ambientales si NO hay prueba en curso
        If IsRunning Then Return

        Dim buffer(23) As Byte
        buffer(0) = &H90 ' Tipo: datos ambientales

        ' Sensor 1 (área de ensayos)
        Dim temp1 As Single = 22.5F + CSng(_random.NextDouble()) * 5.0F
        Dim hum1 As Single = 45.0F + CSng(_random.NextDouble()) * 10.0F
        Dim temp1Int As Integer = CInt(temp1 * 100)
        Dim hum1Int As Integer = CInt(hum1 * 100)

        buffer(1) = CByte((temp1Int >> 8) And &HFF)
        buffer(2) = CByte(temp1Int And &HFF)
        buffer(3) = CByte((hum1Int >> 8) And &HFF)
        buffer(4) = CByte(hum1Int And &HFF)

        ' Sensor 2 (área de acondicionamiento)
        Dim temp2 As Single = 20.0F + CSng(_random.NextDouble()) * 3.0F
        Dim hum2 As Single = 50.0F + CSng(_random.NextDouble()) * 5.0F
        Dim temp2Int As Integer = CInt(temp2 * 100)
        Dim hum2Int As Integer = CInt(hum2 * 100)

        buffer(5) = CByte((temp2Int >> 8) And &HFF)
        buffer(6) = CByte(temp2Int And &HFF)
        buffer(7) = CByte((hum2Int >> 8) And &HFF)
        buffer(8) = CByte(hum2Int And &HFF)

        ' Bytes fijos
        buffer(18) = &H8B
        buffer(23) = &H8B

        RaiseEvent DataReceived(buffer)
    End Sub

    Private Sub UpdateDomainModel()
        _hancoModel.tension.value = CurrentTension
        _hancoModel.tempo.elapsed = ElapsedTime
        _hancoModel.tempo.remaining = RemainingTime

        ' Actualizar sensores (simulado)
        If _hancoModel.sensors.Count > 0 Then
            _hancoModel.sensors(0).temperatura.value = 22.5F + CSng(_random.NextDouble()) * 5.0F
            _hancoModel.sensors(0).humedad.value = 45.0F + CSng(_random.NextDouble()) * 10.0F
            _hancoModel.sensors(0).temperatura.Add(_hancoModel.sensors(0).temperatura.value)
            _hancoModel.sensors(0).humedad.Add(_hancoModel.sensors(0).humedad.value)
        End If

        If _hancoModel.sensors.Count > 1 Then
            _hancoModel.sensors(1).temperatura.value = 20.0F + CSng(_random.NextDouble()) * 3.0F
            _hancoModel.sensors(1).humedad.value = 50.0F + CSng(_random.NextDouble()) * 5.0F
            _hancoModel.sensors(1).temperatura.Add(_hancoModel.sensors(1).temperatura.value)
            _hancoModel.sensors(1).humedad.Add(_hancoModel.sensors(1).humedad.value)
        End If
    End Sub

    Private Sub SyncWithDomainModel()
        TensionTarget = _hancoModel.tension.target
        If _hancoModel.nodos.Count > 0 Then
            CorrienteTarget = _hancoModel.nodos(0).corriente.target
        End If
        TiempoTarget = CInt(_hancoModel.tempo.target)
    End Sub
#End Region

#Region "Métodos de Generación de Eventos (completos)"
    Public Sub GenerateHancoReady()
        Dim buffer(23) As Byte
        buffer(0) = &H60
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
    End Sub

    Public Sub GenerateTempoStarted()
        Dim buffer(23) As Byte
        buffer(0) = &H89
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
    End Sub

    Public Sub GenerateTensionStabilized()
        Dim buffer(23) As Byte
        buffer(0) = &H89
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
    End Sub

    Public Sub GenerateManualStopEvent(stopReason As Byte)
        Dim buffer(23) As Byte
        buffer(0) = &H81
        buffer(1) = stopReason
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
    End Sub

    Public Sub GenerateCompletionEvent()
        Dim buffer(23) As Byte
        buffer(0) = &H86
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
    End Sub

    Public Sub GenerateTimeoutEvent()
        Dim buffer(23) As Byte
        buffer(0) = &H85
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
    End Sub

    Public Sub GenerateOverCurrentEvent(nodeIndex As Integer)
        Dim buffer(23) As Byte
        buffer(0) = &H84
        buffer(22) = CByte(1 << nodeIndex)
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
    End Sub

    Public Sub GenerateLowPressureEvent()
        Dim buffer(23) As Byte
        buffer(0) = &H82
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
    End Sub

    Public Sub GenerateDoorOpenEvent()
        Dim buffer(23) As Byte
        buffer(0) = &H83
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
    End Sub

    Public Sub GenerateModeChangedResponse(isRemote As Boolean)
        Dim buffer(23) As Byte
        buffer(0) = &H87
        buffer(1) = If(isRemote, &H51, &H50)
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
    End Sub

    Public Sub GenerateModuleChangedResponse(moduleType As ModuleType, success As Boolean)
        Dim buffer(23) As Byte
        buffer(0) = &H88
        buffer(1) = CByte(moduleType)
        buffer(2) = If(success, &H0, &H1)
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
    End Sub

    Public Sub GenerateErrorResponse(message As String)
        Dim buffer(23) As Byte
        buffer(0) = &H81
        buffer(1) = &H4 ' Código de error general
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)
        Debug.WriteLine($"Error en simulación: {message}")
    End Sub
#End Region

#Region "Métodos para Forzar Eventos (Testing)"
    Public Sub ForceEppCondition(nodeIndex As Integer, condition As EppCondition)
        SyncLock _syncLock
            If nodeIndex >= 0 And nodeIndex < 8 Then
                _nodeConditions(nodeIndex) = condition
                If _hancoModel.nodos.Count > nodeIndex Then
                    _hancoModel.nodos(nodeIndex).CondicionEPP = condition
                    _hancoModel.nodos(nodeIndex).ActualizarPerfilElectrico()
                End If

                If condition = EppCondition.Fallado Then
                    _nodeFailures(nodeIndex) = True
                    _nodeFailureTimes(nodeIndex) = 5 ' Fallar después de 5 segundos
                Else
                    _nodeFailures(nodeIndex) = False
                End If
            End If
        End SyncLock
    End Sub

    Public Sub ForceAllEppCondition(condition As EppCondition)
        For i As Integer = 0 To 7
            ForceEppCondition(i, condition)
        Next
    End Sub

    Public Sub ForceImmediateFailure(nodeIndex As Integer)
        SyncLock _syncLock
            If nodeIndex >= 0 And nodeIndex < 8 Then
                TriggerEppFailure(nodeIndex)
            End If
        End SyncLock
    End Sub

    Public Sub GenerateTensionFailureEvent()
        Dim buffer(23) As Byte
        buffer(0) = &H81 ' Falla tensión
        buffer(1) = &H2  ' Código específico para falla de tensión
        buffer(18) = &H8B
        buffer(23) = &H8B
        RaiseEvent DataReceived(buffer)

        ' También cambiar el estado
        _currentPhase = TestPhase.Error
        SetSimulationState(SimulationState.Error)

        Debug.WriteLine("Evento de falla de tensión generado")
    End Sub

    Public Sub ForceOverCurrent(nodeIndex As Integer)
        SyncLock _syncLock
            If nodeIndex >= 0 And nodeIndex < 8 Then
                _hancoModel.nodos(nodeIndex).corriente.value = 55.0F
                GenerateOverCurrentEvent(nodeIndex)
            End If
        End SyncLock
    End Sub

    Public Sub ForceTensionFailure()
        SyncLock _syncLock
            CurrentTension = 0.0F
            _currentPhase = TestPhase.Idle
            [Stop]()
            GenerateErrorResponse("Falla de tensión")
        End SyncLock
    End Sub

    Public Sub ForceTimeoutEvent()
        SyncLock _syncLock
            GenerateTimeoutEvent()
            [Stop]()
        End SyncLock
    End Sub

    Public Sub ForceDoorOpenEvent()
        SyncLock _syncLock
            GenerateDoorOpenEvent()
            [Stop]()
        End SyncLock
    End Sub

    Public Sub ForceLowPressureEvent()
        SyncLock _syncLock
            GenerateLowPressureEvent()
            [Stop]()
        End SyncLock
    End Sub
#End Region

#Region "Métodos de Utilidad"
    Private Sub SetSimulationState(state As SimulationState)
        SyncLock _syncLock
            If _simulationState <> state Then
                _simulationState = state
                RaiseEvent SimulationStateChanged(state)
                OnPropertyChanged(NameOf(CurrentState))
            End If
        End SyncLock
    End Sub

    Private Sub SetTestPhase(phase As TestPhase)
        SyncLock _syncLock
            If _currentPhase <> phase Then
                _currentPhase = phase
                RaiseEvent TestPhaseChanged(phase)
                OnPropertyChanged(NameOf(CurrentPhase))
            End If
        End SyncLock
    End Sub

    Protected Sub OnPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub

    Public Sub ProcessCommand(buffer() As Byte)
        SyncLock _syncLock
            Try
                If buffer.Length < 8 OrElse buffer(7) <> &HFE Then
                    GenerateErrorResponse("Trama incompleta o inválida")
                    Return
                End If

                Select Case buffer(0)
                    Case &H50 ' Comando de inicio
                        If buffer(1) = &H53 And buffer(2) = &H1 Then
                            TensionTarget = (buffer(4) * 256 + buffer(5)) / 10.0F
                            Start()
                        End If
                    Case &HAC ' Comando de detención
                        If buffer(1) = &H50 And buffer(2) = &H53 Then
                            Select Case buffer(3)
                                Case &H2 ' Parada normal
                                    [Stop]()
                                Case &H3 ' Parada emergencia
                                    EmergencyStop()
                            End Select
                        End If
                    Case &H87 ' Cambio de modo
                        Select Case buffer(1)
                            Case &H50
                                OperationHancoMode = OperationMode.Local
                                GenerateModeChangedResponse(False)
                            Case &H51
                                OperationHancoMode = OperationMode.Remote
                                GenerateModeChangedResponse(True)
                        End Select
                    Case &H88 ' Cambio de módulo
                        Dim moduleType = CType(buffer(1), ModuleType)
                        If [Enum].IsDefined(GetType(ModuleType), moduleType) Then
                            CurrentModule = moduleType
                            GenerateModuleChangedResponse(moduleType, True)
                        Else
                            GenerateModuleChangedResponse(ModuleType.Error, False)
                        End If
                    Case Else
                        Debug.WriteLine($"Comando no reconocido: {buffer(0):X2}")
                End Select
            Catch ex As Exception
                Debug.WriteLine($"Error procesando comando: {ex.Message}")
                GenerateErrorResponse($"Error procesando comando: {ex.Message}")
            End Try
        End SyncLock
    End Sub
#End Region
End Class