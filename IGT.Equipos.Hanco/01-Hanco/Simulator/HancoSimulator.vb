Imports System.Threading
Imports System.Timers
Imports IGT.Equipos.Hanco.HancoDomain

Public Class HancoSimulator
    Implements IDisposable

    Private _mainForm As Main
    Private _simulationTimer As System.Timers.Timer
    Private _simulationStep As Integer = 0
    Private _currentVoltage As Single = 0.0F
    Private _randomGen As New Random()
    Private _cancellationTokenSource As New CancellationTokenSource()
    Private _uiSynchronizationContext As SynchronizationContext

    ' Configuración de la simulación (Ahora con valores por defecto y propiedades públicas)
    Private _targetVoltage As Single = 20.0F
    Private _targetCurrent As Single = 5.0F ' mA
    Private _rampRate As Single = 1.0F ' kV/s
    Private _holdTime As Integer = 60 ' segundos
    Private _elapsedHoldTime As Single = 0.0F
    Private _isRunning As Boolean = False

    ' Mapeo global (usa HancoMapping.NodePositionMap)
    Private ReadOnly _nodePositionMap As Integer() = HancoMapping.NodePositionMap

    ' Estados/variables por nodo para la simulación realista
    Private _nodeSimFactor As Single() = New Single(7) {}
    Private _nodeWillLeak As Boolean() = New Boolean(7) {}
    Private _nodeWillFail As Boolean() = New Boolean(7) {}
    Private _nodeActiveMask As Byte = 0

    Public ReadOnly Property IsRunning As Boolean
        Get
            Return _isRunning
        End Get
    End Property

    Public Property TargetVoltage As Single
        Get
            Return _targetVoltage
        End Get
        Set(value As Single)
            _targetVoltage = value
        End Set
    End Property

    Public Property TargetCurrent As Single
        Get
            Return _targetCurrent
        End Get
        Set(value As Single)
            _targetCurrent = value
        End Set
    End Property

    Public Property RampRate As Single
        Get
            Return _rampRate
        End Get
        Set(value As Single)
            _rampRate = value
        End Set
    End Property

    Public Property HoldTime As Integer
        Get
            Return _holdTime
        End Get
        Set(value As Integer)
            _holdTime = value
        End Set
    End Property

    Public Sub New(mainFormReference As Main)
        _mainForm = mainFormReference
        _uiSynchronizationContext = SynchronizationContext.Current
        _simulationTimer = New System.Timers.Timer(50)
        _simulationTimer.AutoReset = True
        AddHandler _simulationTimer.Elapsed, AddressOf SimulationTimer_Elapsed
    End Sub

    Public Sub Start()
        [Stop]()
        _simulationStep = 0
        _currentVoltage = 0.0F
        _elapsedHoldTime = 0.0F
        _isRunning = True

        _simulationTimer.Interval = 50

        ' Inicializar estados por nodo (factor, probabilidad, máscara de nodos activos)
        InitializeNodeSimulationStates()

        ' Enviar presencia/módulo y estado de nodos (ahora basado en asignaciones reales)
        SendHancoReady()
        SendHancoModule()
        SendNodeStatus()

        ScheduleNextStep(1000, AddressOf StartSensorDataSequence)
    End Sub

    Public Sub [Stop]()
        _isRunning = False
        Try
            _cancellationTokenSource.Cancel()
        Catch
        End Try
        _cancellationTokenSource = New CancellationTokenSource()
        Try
            _simulationTimer.Stop()
        Catch
        End Try
    End Sub

    Private Sub ScheduleNextStep(delayMs As Integer, action As Action)
        Dim token As CancellationToken = _cancellationTokenSource.Token
        Task.Delay(delayMs, token).ContinueWith(Sub(t)
                                                    If Not token.IsCancellationRequested Then
                                                        _uiSynchronizationContext.Post(Sub(state) action.Invoke(), Nothing)
                                                    End If
                                                End Sub, token)
    End Sub

    Private Sub SendHancoReady()
        Dim readyFrame(23) As Byte
        readyFrame(0) = &H60
        For i As Integer = 1 To 22
            readyFrame(i) = &H0
        Next
        readyFrame(23) = &H8B
        InvokeDataReceived(readyFrame.Clone())
    End Sub

    Private Sub SendNodeStatus()
        Dim nodeStatusFrame(23) As Byte
        nodeStatusFrame(0) = &H91
        nodeStatusFrame(1) = _nodeActiveMask
        For i As Integer = 2 To 22
            nodeStatusFrame(i) = &H0
        Next
        nodeStatusFrame(23) = &H8B
        InvokeDataReceived(nodeStatusFrame.Clone())
    End Sub

    Private Sub SendHancoModule()
        Dim readyFrame(23) As Byte
        readyFrame(0) = &H88
        readyFrame(1) = &H1
        For i As Integer = 2 To 22
            readyFrame(i) = &H0
        Next
        readyFrame(23) = &H8B
        InvokeDataReceived(readyFrame.Clone())
    End Sub

    Private Sub StartSensorDataSequence()
        For i As Integer = 1 To 5
            Dim capture = i
            ScheduleNextStep(1000 * i, Sub() SendSensorData(capture))
        Next
        ScheduleNextStep(6000, AddressOf StartRampUp)
    End Sub

    Private Sub SendSensorData(sequenceNumber As Integer)
        Dim sensorFrame(23) As Byte
        sensorFrame(0) = &H90
        Dim temp1 As Single = 22.5F + (_randomGen.NextDouble() * 2.0F - 1.0F)
        Dim hum1 As Single = 45.0F + (_randomGen.NextDouble() * 5.0F - 2.5F)
        Dim temp1Int As Integer = CInt(temp1 * 100)
        Dim hum1Int As Integer = CInt(hum1 * 100)
        sensorFrame(1) = CByte((temp1Int >> 8) And &HFF)
        sensorFrame(2) = CByte(temp1Int And &HFF)
        sensorFrame(3) = CByte((hum1Int >> 8) And &HFF)
        sensorFrame(4) = CByte(hum1Int And &HFF)

        Dim temp2 As Single = 21.0F + (_randomGen.NextDouble() * 1.5F - 0.75F)
        Dim hum2 As Single = 50.0F + (_randomGen.NextDouble() * 6.0F - 3.0F)
        Dim temp2Int As Integer = CInt(temp2 * 100)
        Dim hum2Int As Integer = CInt(hum2 * 100)
        sensorFrame(5) = CByte((temp2Int >> 8) And &HFF)
        sensorFrame(6) = CByte(temp2Int And &HFF)
        sensorFrame(7) = CByte((hum2Int >> 8) And &HFF)
        sensorFrame(8) = CByte(hum2Int And &HFF)

        For i As Integer = 9 To 22
            sensorFrame(i) = &H0
        Next
        sensorFrame(23) = &H8B
        InvokeDataReceived(sensorFrame.Clone())
    End Sub

    Private Sub StartRampUp()
        _simulationStep = 1
        _simulationTimer.Start()
    End Sub

    Private Sub SimulationTimer_Elapsed(sender As Object, e As ElapsedEventArgs)
        If Not _isRunning Then Return

        Select Case _simulationStep
            Case 1
                _currentVoltage += _rampRate * (_simulationTimer.Interval / 1000.0F)
                If _currentVoltage >= _targetVoltage Then
                    _currentVoltage = _targetVoltage
                    _simulationStep = 2
                    _elapsedHoldTime = 0.0F
                    SendTargetReached()
                End If
            Case 2
                _elapsedHoldTime += (_simulationTimer.Interval / 1000.0F)
                If _elapsedHoldTime >= _holdTime Then
                    _simulationStep = 3
                    SendTimeCompleted()
                End If
            Case 3
                _currentVoltage -= _rampRate * (_simulationTimer.Interval / 1000.0F)
                If _currentVoltage <= 0.1F Then
                    _currentVoltage = 0.0F
                    _simulationTimer.Stop()
                    SendTestData()
                    ScheduleNextStep(2000, AddressOf SendTestCompleted)
                End If
        End Select

        SendTestData()
    End Sub

    ' Inicializa factores y probabilidades por nodo al inicio del ensayo
    Private Sub InitializeNodeSimulationStates()
        _nodeActiveMask = 0
        For logicalIndex As Integer = 0 To 7
            Dim nodo As NodoModel = Nothing
            Try
                nodo = HancoModel.Instance.nodos(logicalIndex)
            Catch
            End Try

            If nodo IsNot Nothing AndAlso nodo.EnsayoConfig IsNot Nothing AndAlso nodo.EnsayoConfig.Epp IsNot Nothing AndAlso Not nodo.isOverCurrent Then
                ' Nodo asignado y NO fallado: marcar activo y generar factor (0.9 .. 1.6)
                Dim factor As Single = CSng(0.9F + (_randomGen.NextDouble() * 0.7F))
                _nodeSimFactor(logicalIndex) = factor

                ' Probabilidades base
                Dim leakProb As Double = 0.3
                Dim failProb As Double = 0.1

                ' Ajustes por clase
                Try
                    Dim cls = nodo.EnsayoConfig.Epp.Clase
                    If Not String.IsNullOrEmpty(cls) Then
                        Dim c = cls.ToUpperInvariant()
                        If c.Contains("II") OrElse c.Contains("2") Then
                            failProb *= 0.5
                            leakProb *= 0.8
                        ElseIf c.Contains("I") OrElse c.Contains("1") Then
                            failProb *= 1.2
                            leakProb *= 1.1
                        End If
                    End If
                Catch
                End Try

                ' Ajuste por tensión del elemento si está presente
                Try
                    Dim tensionStr = nodo.EnsayoConfig.Epp.Tension
                    Dim tVal As Single
                    If Not String.IsNullOrWhiteSpace(tensionStr) AndAlso Single.TryParse(tensionStr, tVal) Then
                        If tVal > (_targetVoltage * 0.8F) Then
                            failProb += 0.05
                        End If
                    End If
                Catch
                End Try

                ' Aplicar factor desgaste
                Dim factorAdj = Math.Max(0.8F, Math.Min(2.0F, factor))
                leakProb = Math.Min(1.0, leakProb * (0.9 + (factorAdj - 0.8F)))
                failProb = Math.Min(1.0, failProb * (0.8 + (factorAdj - 0.8F)))

                ' Decidir eventos (una sola vez)
                _nodeWillLeak(logicalIndex) = (_randomGen.NextDouble() <= leakProb)
                _nodeWillFail(logicalIndex) = (_randomGen.NextDouble() <= failProb)

                ' Marcar bit activo POR ÍNDICE LÓGICO (así lo espera HancoDataProcessor)
                _nodeActiveMask = CByte(_nodeActiveMask Or (1 << logicalIndex))
            Else
                ' Nodo sin EPP o ya fallado: no activo
                _nodeSimFactor(logicalIndex) = 1.0F
                _nodeWillLeak(logicalIndex) = False
                _nodeWillFail(logicalIndex) = False
            End If
        Next
    End Sub

    Private Function CalcularCorrienteNodo(nodo As NodoModel, voltage As Single) As Single
        If nodo Is Nothing OrElse (Not nodo.isOn AndAlso Not nodo.hasEpp) Then
            Return Math.Max(0.0F, CSng((_randomGen.NextDouble() * 0.1F - 0.05F)))
        End If

        ' Si el nodo ya ha sufrido sobrecorriente, no genera corriente útil (queda inactivo)
        Try
            If nodo.isOverCurrent Then
                ' Retornar ruido muy bajo (muestra inactiva), por ejemplo hasta 0.05 mA
                Return Math.Max(0.0F, CSng((_randomGen.NextDouble() * 0.05F)))
            End If
        Catch
        End Try

        Dim logicalIndex = HancoDomain.HancoModel.Instance.nodos.IndexOf(nodo)
        If logicalIndex < 0 OrElse logicalIndex > 7 Then logicalIndex = 0

        ' Corriente objetivo base (mA) desde el modelo o desde la configuración del nodo
        Dim corrienteTargetLocal As Single = If(_targetCurrent > 0.0F, _targetCurrent, nodo.corriente.target)

        ' Resistencia equivalente
        Dim resistenciaEquivalente As Single = If(corrienteTargetLocal > 0.0001F, (_targetVoltage * 1000.0F) / corrienteTargetLocal, 100000.0F)
        Dim corrienteCalculada As Single = If(resistenciaEquivalente > 0.0F, (voltage * 1000.0F) / resistenciaEquivalente, 0.1F)

        ' Aplicar factor de nodo (desgaste)
        Dim factor As Single = _nodeSimFactor(logicalIndex)
        corrienteCalculada *= factor

        ' Ruido: ±2.5% máximo
        Dim ruidoFactor As Single = 1.0F + CSng((_randomGen.NextDouble() * 0.14F - 0.025F))
        Dim corrienteConRuido As Single = corrienteCalculada * ruidoFactor

        ' Durante la fase HOLD (step 2) aplicar probabilidades para acercarse a corrienteTarget o llegar a CorrienteFalla
        If _simulationStep = 2 Then
            ' Intentar alcanzar corrienteTarget (fuga)
            If _nodeWillLeak(logicalIndex) Then
                ' acercarse a corrienteTargetLocal (con algo de variación)
                Dim leakVariation = 0.9F + CSng(_randomGen.NextDouble() * 0.2F)
                corrienteConRuido = Math.Max(corrienteConRuido, corrienteTargetLocal * leakVariation)
            End If

            ' Si está previsto fallo, subir hasta la corriente de falla (si existe)
            If _nodeWillFail(logicalIndex) Then
                Dim fallaVal As Single = 50.0F ' mA por defecto si no hay dato
                Try
                    Dim cf = nodo.EnsayoConfig.Epp.CorrienteFalla
                    Dim tmp As Single
                    If Not String.IsNullOrWhiteSpace(cf) AndAlso Single.TryParse(cf, tmp) Then
                        If tmp < 1.0F Then tmp = tmp * 1000.0F
                        fallaVal = tmp
                    End If
                Catch
                End Try

                ' Subir la corriente hacia fallaVal usando el factor y una fracción aleatoria
                Dim approach = 0.85F + CSng(_randomGen.NextDouble() * 0.2F)
                corrienteConRuido = Math.Max(corrienteConRuido, fallaVal * approach)
            End If
        End If

        ' Asegurar límites razonables
        Return Math.Max(0.0F, corrienteConRuido)
    End Function

    Private Sub SendTestData()
        Dim testFrame(23) As Byte
        testFrame(0) = &H80

        For i As Integer = 1 To 22
            testFrame(i) = &H0
        Next

        Dim overcurrentDetected As Boolean = False

        ' recorrer índices lógicos y escribir en posiciones físicas
        For logicalIndex As Integer = 0 To 7
            Dim nodo As NodoModel = Nothing
            Try
                nodo = HancoModel.Instance.nodos(logicalIndex)
            Catch
            End Try

            Dim currentValue As Single = 0.0F
            If nodo IsNot Nothing Then
                currentValue = CalcularCorrienteNodo(nodo, _currentVoltage)
            Else
                currentValue = CSng((_randomGen.NextDouble() * 0.1F - 0.05F))
            End If

            ' Si supera el umbral de fallo, marcarlo y limitar el valor a 50 mA
            If currentValue >= 50.0F Then
                currentValue = 50.0F
                Try
                    Dim modelNodo = HancoModel.Instance.nodos(logicalIndex)
                    If modelNodo IsNot Nothing Then
                        modelNodo.isOverCurrent = True
                    End If
                Catch
                End Try
                overcurrentDetected = True
            End If

            Dim currentInt As Integer = CInt(currentValue * 100)
            Dim physicalIndex As Integer = If(_nodePositionMap IsNot Nothing AndAlso logicalIndex < _nodePositionMap.Length, _nodePositionMap(logicalIndex), logicalIndex)
            Dim bytePos As Integer = 1 + (physicalIndex * 2)
            If bytePos + 1 <= 22 Then
                testFrame(bytePos) = CByte((currentInt >> 8) And &HFF)
                testFrame(bytePos + 1) = CByte(currentInt And &HFF)
            End If
        Next

        ' Aplicar ruido a la tensión (±3%)
        Dim noiseVoltPercent As Double = (_randomGen.NextDouble() * 0.06 - 0.03) ' [-0.03, +0.03]
        Dim noisyVoltage As Single = CSng(_currentVoltage * (1.0 + noiseVoltPercent))
        Dim voltageInt As Integer = CInt(noisyVoltage * 1000.0F)
        testFrame(20) = CByte((voltageInt >> 8) And &HFF)
        testFrame(21) = CByte(voltageInt And &HFF)
        testFrame(22) = &H0
        testFrame(23) = &H8B

        ' Enviar la trama con valores (corriente capada a 50 si hubo fallo)
        InvokeDataReceived(testFrame.Clone())

        If overcurrentDetected Then
            Try
                ' Enviar código de parada por sobrecorriente
                Dim overFrame(23) As Byte
                overFrame(0) = &H84
                For i As Integer = 1 To 22
                    overFrame(i) = &H0
                Next
                overFrame(23) = &H8B
                InvokeDataReceived(overFrame.Clone())

                ' Marcar modelo como detenido por sobrecorriente y detener el simulador
                HancoModel.Instance.isRunning = False
                _isRunning = False
                Try
                    _simulationTimer.Stop()
                Catch
                End Try

                ' Si todos los nodos con EPP fallaron, finalizar ensayo (mostrar resultados)
                If HancoModel.Instance.TodosLosNodosFallaron() Then
                    ' Programar envío de TEST_COMPLETED tras un breve retardo para que el DataProcessor procese la parada
                    ScheduleNextStep(500, AddressOf SendTestCompleted)
                End If
            Catch ex As Exception
                Debug.WriteLine("SendTestData (overcurrent) error: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub SendTargetReached()
        Try
            Dim frame(23) As Byte
            frame(0) = &H89
            For i As Integer = 1 To 22
                frame(i) = &H0
            Next
            frame(23) = &H8B
            InvokeDataReceived(frame.Clone())
        Catch
        End Try
    End Sub

    Private Sub SendTimeCompleted()
        Dim timeCompleteFrame(23) As Byte
        timeCompleteFrame(0) = &H85
        For i As Integer = 1 To 22
            timeCompleteFrame(i) = &H0
        Next
        timeCompleteFrame(23) = &H8B
        InvokeDataReceived(timeCompleteFrame.Clone())
    End Sub

    Private Sub SendTestCompleted()
        Dim testCompleteFrame(23) As Byte
        testCompleteFrame(0) = &H86
        For i As Integer = 1 To 22
            testCompleteFrame(i) = &H0
        Next
        testCompleteFrame(23) = &H8B
        InvokeDataReceived(testCompleteFrame.Clone())

        _simulationStep = 0
        _isRunning = False
    End Sub

    Public Sub InitializeDevice()
        Try
            SendHancoReady()
            SendHancoModule()
            SendNodeStatus()
        Catch ex As Exception
            Debug.WriteLine("InitializeDevice error: " & ex.Message)
        End Try
    End Sub

    Private Sub InvokeDataReceived(buffer() As Byte)
        Try
            If _mainForm IsNot Nothing AndAlso Not _mainForm.IsDisposed Then
                If _mainForm.InvokeRequired Then
                    _mainForm.Invoke(Sub() _mainForm.DecodeRxData(buffer))
                Else
                    _mainForm.DecodeRxData(buffer)
                End If
            End If
        Catch
        End Try
    End Sub

    Public Sub ProcessCommand(buffer() As Byte)
        Try
            If buffer Is Nothing OrElse buffer.Length = 0 Then Return
            Dim b0 = buffer(0)

            Select Case b0
                Case &H50
                    If buffer.Length >= 3 Then
                        Dim b1 = buffer(1)
                        Dim b2 = buffer(2)

                        If b1 = &H53 AndAlso b2 = &H1 Then
                            If buffer.Length >= 6 Then
                                Dim vHi = buffer(4)
                                Dim vLo = buffer(5)
                                Dim vRaw = (CInt(vHi) << 8) Or CInt(vLo)
                                Dim newTarget As Single = vRaw / 10.0F
                                Me.TargetVoltage = newTarget
                            Else
                                If Application.OpenForms.OfType(Of Main)().Any() Then
                                    Me.TargetVoltage = HancoModel.Instance.tension.target
                                End If
                            End If

                            Try
                                If HancoModel.Instance IsNot Nothing Then
                                    For Each nodo In HancoModel.Instance.nodos
                                        If nodo.hasEpp Then
                                            Me.TargetCurrent = nodo.corriente.target
                                            Exit For
                                        End If
                                    Next
                                    Me.HoldTime = CInt(HancoModel.Instance.tempo.target)
                                End If
                            Catch
                            End Try

                            If Not Me.IsRunning Then Me.Start()
                            Return
                        End If

                        If b1 = &H51 Then
                            Dim newModeIsRemote As Boolean = (b2 = 2 OrElse b2 = &H2)
                            Dim reply(23) As Byte
                            reply(0) = &H87
                            reply(1) = b2
                            reply(23) = &H8B
                            InvokeDataReceived(reply)
                            If newModeIsRemote Then
                                SendHancoReady()
                            End If
                            Return
                        End If
                    End If

                Case &HAC
                    If buffer.Length >= 4 AndAlso buffer(1) = &H50 AndAlso buffer(2) = &H53 AndAlso buffer(3) = &H2 Then
                        If Me.IsRunning Then Me.Stop()
                        Dim reply(23) As Byte
                        reply(0) = &H81
                        reply(23) = &H8B
                        InvokeDataReceived(reply)
                        Return
                    End If
            End Select
        Catch ex As Exception
            Debug.WriteLine("HancoSimulator.ProcessCommand error: " & ex.Message)
        End Try
    End Sub

    Private _disposedValue As Boolean = False
    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not _disposedValue Then
            If disposing Then
                [Stop]()
                _simulationTimer?.Dispose()
                _cancellationTokenSource?.Dispose()
            End If
            _disposedValue = True
        End If
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
End Class