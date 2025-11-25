Imports System
Imports System.IO
Imports System.Linq
Imports System.Reflection
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Timers
Imports System.Windows.Forms
Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.HancoDomain

Friend Class HancoDataProcessor
    Private ReadOnly _hancoPanel As HancoContentView
    Private ReadOnly _chartPanel As ChartContentView
    Private ReadOnly _nodePositionMap As Integer() = HancoMapping.NodePositionMap
    Private ReadOnly _hancoModel As HancoModel = HancoModel.Instance

    Private _tempoTimer As System.Timers.Timer = Nothing
    Private ReadOnly _tempoLock As New Object()

    Public Sub New(hancoPanel As HancoContentView, chartPanel As ChartContentView)
        _hancoPanel = hancoPanel
        _chartPanel = chartPanel
    End Sub

    ' Entrada principal: recibe una trama de 24 bytes
    Public Sub ProcessData(buffer() As Byte)
        Try
            If buffer Is Nothing OrElse buffer.Length < 24 Then Return

            buffer = CorregirTrama(buffer)
            If buffer.Length < 24 OrElse buffer(23) <> &H8B Then
                Debug.WriteLine("ProcessData: trama inválida o incompleta")
                Return
            End If

            Dim code As Byte = buffer(0)
            Select Case code
                Case &H60 ' READY
                    ActualizarHancoReady()
                Case &H80 ' Datos ensayo (corrientes + tensión)
                    ActualizarDatosEnsayo(buffer)
                Case &H81 ' Parada manual
                    ParadaManual()
                Case &H82 ' Baja presión
                    ParadaPorBajaPresion()
                Case &H83 ' Puerta abierta
                    ParadaPorPuertaAbierta()
                Case &H84 ' (posible código)
                    ParadaPorSobreCorriente()
                Case &H85 ' Tiempo cumplido
                    TiempoCumplido()
                Case &H86 ' Ensayo completado
                    FinalizacionTotalEnsayo()
                Case &H87 ' Respuesta cambio modo
                    ActualizarCambioModoOperacion(buffer(1))
                Case &H88 ' Cambio módulo
                    ActualizarCambioModulo(buffer(1))
                Case &H89 ' Tensión objetivo alcanzada
                    HandleTargetReached()
                Case &H90 ' Sensores
                    Task.Run(Function() ActualizarDatosSensoresAsync(buffer))
                Case &H91 ' Estado nodos
                    ActualizarDatosNodos(buffer(1))
                Case Else
                    Debug.WriteLine($"ProcessData: trama no reconocida 0x{code:X2}")
            End Select
        Catch ex As Exception
            Debug.WriteLine("ProcessData error: " & ex.Message)
            Logger.Instance.Write("ProcessData error: " & ex.Message, LogModel.LogType.Error)
        End Try
    End Sub

    ' Asegura que la trama empieza por un byte válido de protocolo
    Private Function CorregirTrama(tramaOriginal() As Byte) As Byte()
        Dim valid As Byte() = {&H60, &H80, &H81, &H82, &H83, &H84, &H85, &H86, &H87, &H88, &H89, &H90, &H91}
        Dim result(23) As Byte
        Dim idx As Integer = Array.FindIndex(tramaOriginal, Function(b) valid.Contains(b))
        If idx < 0 Then idx = 0
        Dim n As Integer = 0
        For i As Integer = idx To 23
            result(n) = tramaOriginal(i) : n += 1
        Next
        For i As Integer = 0 To idx - 1
            If n <= 23 Then result(n) = tramaOriginal(i) : n += 1
        Next
        Return result
    End Function

    ' -----------------------
    ' Configuración y reinicio
    ' -----------------------
    Public Sub ActualizarConfiguracion(corrienteTarget As Single, tensionTarget As Single, tempoTarget As Integer)
        Try
            If _hancoModel.tension Is Nothing Then _hancoModel.tension = New TensionModel()
            _hancoModel.tension.target = tensionTarget

            If _hancoModel.tempo Is Nothing Then _hancoModel.tempo = New TempoModel()
            _hancoModel.tempo.target = tempoTarget
            _hancoModel.tempo.remaining = tempoTarget

            For Each nodo In _hancoModel.nodos
                If nodo.corriente Is Nothing Then nodo.corriente = New CorrienteModel()
                nodo.corriente.target = corrienteTarget
            Next

            ' Refrescar UI en hilo UI de forma segura
            SafeInvoke(_hancoPanel, Sub()
                                        Try
                                            _hancoPanel.NUDCorrienteTarget.Value = CDec(Math.Max(0, Math.Min(Decimal.MaxValue, Convert.ToDecimal(corrienteTarget))))
                                        Catch
                                        End Try
                                        Try
                                            _hancoPanel.NUDTensionTarget.Value = CDec(Math.Max(0, Math.Min(Decimal.MaxValue, Convert.ToDecimal(tensionTarget))))
                                        Catch
                                        End Try
                                        Try
                                            _hancoPanel.NUDTiempoTarget.Value = Math.Max(0, tempoTarget)
                                        Catch
                                        End Try
                                        _hancoPanel.UpdateTensionDisplay()
                                        _hancoPanel.UpdateAllNodesDisplay()
                                    End Sub)

            SafeInvoke(_chartPanel, Sub()
                                        Try
                                            _chartPanel.UpdateCurrentLimit(corrienteTarget)
                                            _chartPanel.UpdateTensionLimit(tensionTarget)
                                        Catch
                                        End Try
                                    End Sub)
        Catch ex As Exception
            Debug.WriteLine("ActualizarConfiguracion error: " & ex.Message)
        End Try
    End Sub

    Public Sub ResetOnRestart()
        Try
            SafeInvoke(_chartPanel, Sub() _chartPanel.ClearAllCharts())
        Catch
        End Try

        For logicalIndex As Integer = 0 To _hancoModel.nodos.Count - 1
            Dim node = _hancoModel.nodos(logicalIndex)
            If node.corriente Is Nothing Then node.corriente = New CorrienteModel()
            node.corriente.value = 0.0F
            node.corriente.samples.Clear()
            node.corriente.data.Clear()

            Dim physicalIndex As Integer = If(_nodePositionMap IsNot Nothing AndAlso logicalIndex < _nodePositionMap.Length, _nodePositionMap(logicalIndex), logicalIndex)
            SafeInvoke(_chartPanel, Sub() _chartPanel.UpdateNodeCurrent(logicalIndex + 1, 0.0F, If(_hancoModel.nodos(physicalIndex) IsNot Nothing, _hancoModel.nodos(physicalIndex).corriente.target, 0.0F)))
            UpdateMainFormNodeDisplay(physicalIndex, 0.0F)
        Next

        If _hancoModel.tension Is Nothing Then _hancoModel.tension = New TensionModel()
        _hancoModel.tension.value = 0.0F
        _hancoModel.tension.samples.Clear()
        _hancoModel.tension.data.Clear()

        SafeInvoke(_chartPanel, Sub() _chartPanel.UpdateTension(0.0F, _hancoModel.tension.target))
        UpdateMainFormTensionDisplay(0.0F)

        SafeInvoke(_hancoPanel, Sub()
                                    _hancoPanel.UpdateFromModel()
                                    _hancoPanel.UpdateTimerDisplay()
                                    _hancoPanel.UpdateStatusDisplay()
                                End Sub)
    End Sub

    ' -----------------------
    ' Handlers por tipo de trama
    ' -----------------------
    Private Sub ActualizarDatosNodos(stateByte As Byte)
        For i As Integer = 0 To _hancoModel.nodos.Count - 1
            _hancoModel.nodos(i).isOn = ((stateByte And (1 << i)) <> 0)
        Next
        SafeInvoke(_hancoPanel, Sub() _hancoPanel.UpdateAllNodesDisplay())
    End Sub

    Private Sub ActualizarHancoReady()
        If _hancoModel.isReady Then Return
        _hancoModel.isReady = True
        _hancoModel.[event].message = "Equipo listo para nuevo ensayo"
        _hancoModel.event.parada = EventosModel.ParadaPor.None
        If Application.OpenForms.OfType(Of Main)().Any() Then
            Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
            SafeInvoke(mainForm, Sub() mainForm.Notify.Show("Hanco Equipo Listo!", App.AlertType.Success))
        End If
    End Sub

    Private Sub ActualizarCambioModulo(moduleByte As Byte)
        Try
            If moduleByte = &H1 Then
                _hancoModel.currentModulo = ModuloModel.Selector.Guantes
            ElseIf moduleByte = &H2 Then
                _hancoModel.currentModulo = ModuloModel.Selector.Mantas
            Else
                _hancoModel.currentModulo = ModuloModel.Selector.None
            End If

            SafeInvoke(_hancoPanel, Sub() _hancoPanel.ShowStatusMessage($"Módulo cambiado: {_hancoModel.currentModulo}"))

            If Application.OpenForms.OfType(Of Main)().Any() Then
                Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
                SafeInvoke(mainForm, Sub() mainForm.UpdateOperationModeDisplay())
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub ActualizarCambioModoOperacion(modeByte As Byte)
        Try
            If modeByte = &H2 OrElse modeByte = &H51 Then
                _hancoModel.modo = HancoModel.ModoOperacion.Remote
            Else
                _hancoModel.modo = HancoModel.ModoOperacion.Local
            End If

            SafeInvoke(_hancoPanel, Sub() _hancoPanel.ShowStatusMessage($"Modo cambiado a: {_hancoModel.modo}"))

            If Application.OpenForms.OfType(Of Main)().Any() Then
                Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
                SafeInvoke(mainForm, Sub() mainForm.UpdateOperationModeDisplay())
            End If
        Catch
        End Try
    End Sub

    Private Sub HandleTargetReached()
        Try
            SyncLock _tempoLock
                If _tempoTimer Is Nothing Then
                    _tempoTimer = New System.Timers.Timer(1000)
                    AddHandler _tempoTimer.Elapsed, AddressOf TempoTimer_Elapsed
                End If
                If _hancoModel.tempo Is Nothing Then _hancoModel.tempo = New TempoModel()
                _hancoModel.tempo.remaining = _hancoModel.tempo.target
                _tempoTimer.Start()
            End SyncLock

            ' Marcar tiempo en store
            HancoSamplesStore.MarkTargetReached(DateTime.Now)

            Dim main = Application.OpenForms.OfType(Of Main)().FirstOrDefault()
            If main IsNot Nothing Then
                SafeInvoke(main, Sub()
                                     main.UpdateOperationStatus("FASE ESTABLE")
                                     main.LbStatusDevice.Text = "FASE ESTABLE"
                                     main.LbStatusDevice.BackColor = Color.Green
                                 End Sub)
            End If

            If _hancoPanel IsNot Nothing Then
                _hancoPanel.ShowStatusMessage("Tensión objetivo alcanzada. Temporizador iniciado.")
                _hancoPanel.UpdateTimerDisplay()
            End If

            Logger.Instance.Write("HancoDataProcessor: recibido &H89 - tensión objetivo alcanzada", LogModel.LogType.Info)
        Catch ex As Exception
            Debug.WriteLine("HandleTargetReached error: " & ex.Message)
        End Try
    End Sub

    Private Sub TempoTimer_Elapsed(sender As Object, e As ElapsedEventArgs)
        Try
            SyncLock _tempoLock
                If _hancoModel.tempo Is Nothing Then Return
                If _hancoModel.tempo.remaining > 0 Then _hancoModel.tempo.remaining -= 1

                Dim re = _hancoModel.tempo.remaining
                Dim mm = re \ 60
                Dim ss = re Mod 60

                Dim main = Application.OpenForms.OfType(Of Main)().FirstOrDefault()
                If main IsNot Nothing Then
                    SafeInvoke(main, Sub() main.LbClockAlt.Text = $"{mm:00}:{ss:00}")
                End If

                If _hancoPanel IsNot Nothing Then
                    SafeInvoke(_hancoPanel, Sub() _hancoPanel.LbClock.Text = $"{mm:00}:{ss:00}")
                End If

                If _hancoModel.tempo.remaining <= 0 Then
                    Try
                        _tempoTimer.Stop()
                    Catch
                    End Try
                End If
            End SyncLock
        Catch ex As Exception
            Debug.WriteLine("TempoTimer_Elapsed error: " & ex.Message)
        End Try
    End Sub

    ' Modificación en TiempoCumplido: añadir la llamada para graficar tensiones finales
    Private Sub TiempoCumplido()
        Dim Message As String = "Tiempo cumplido"
        _hancoModel.event.parada = EventosModel.ParadaPor.Tiempo

        ' Marcar hold end
        HancoSamplesStore.MarkHoldEnd(DateTime.Now)

        If Application.OpenForms.OfType(Of Main)().Any() Then
            Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
            mainForm.Notify.Show(Message, App.AlertType.Success)
        End If

        GuardarMuestrasFinales()

        ' Graficar los samples finales (últimos ~10) en cada chart para nodos con EPP
        If _chartPanel IsNot Nothing Then
            SafeInvoke(_chartPanel, Sub()
                                        Try
                                            For logicalIndex As Integer = 0 To _hancoModel.nodos.Count - 1
                                                Dim nodo = _hancoModel.nodos(logicalIndex)
                                                If nodo IsNot Nothing AndAlso nodo.hasEpp Then
                                                    _chartPanel.PlotFinalSamples(logicalIndex + 1)
                                                End If
                                            Next
                                            ' También plotear tensiones finales
                                            _chartPanel.PlotFinalTensionSamples()
                                        Catch
                                        End Try
                                    End Sub)
        End If

        If _hancoPanel IsNot Nothing Then
            _hancoPanel.UpdateStatusDisplay()
            _hancoPanel.ShowStatusMessage(Message)
        End If
    End Sub

    Private Sub ParadaPorSobreCorriente()
        Try
            Dim msg As String = "Sobrecorriente detectada"
            _hancoModel.event.parada = EventosModel.ParadaPor.Sobrecorriente

            ' Marcar modelo como detenido
            _hancoModel.isRunning = False

            ' Notificar en Main y actualizar estado persistente en UI
            If Application.OpenForms.OfType(Of Main)().Any() Then
                Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
                SafeInvoke(mainForm, Sub()
                                         mainForm.Notify.Show(msg, App.AlertType.Error)
                                         mainForm.UpdateOperationStatus("ENSAYO DETENIDO - SOBRECORRIENTE")
                                         mainForm.LbStatusDevice.Text = "ENSAYO DETENIDO - SOBRECORRIENTE"
                                         mainForm.LbStatusDevice.BackColor = Color.DarkRed
                                         ' Permitir que el usuario reinicie (BtnInit) pero el flag isOverCurrent permanece
                                         mainForm.ResetInitButton()
                                     End Sub)
            End If

            ' Actualizar panel Hanco y charts: mostrar estado persistente de nodos fallados
            If _hancoPanel IsNot Nothing Then
                SafeInvoke(_hancoPanel, Sub()
                                            _hancoPanel.ShowStatusMessage(msg)
                                            ' UpdateAllNodesDisplay debe interpretar nodo.isOverCurrent y pintar en consecuencia
                                            _hancoPanel.UpdateAllNodesDisplay()
                                        End Sub)
            End If

            ' Actualizar charts (asegurar que el último sample ya enviado queda dibujado)
            If _chartPanel IsNot Nothing Then
                SafeInvoke(_chartPanel, Sub()
                                            Try
                                                ' Forzar re-dibujo y plotting final de nodos con EPP
                                                For logicalIndex As Integer = 0 To _hancoModel.nodos.Count - 1
                                                    Dim nodo = _hancoModel.nodos(logicalIndex)
                                                    If nodo IsNot Nothing AndAlso nodo.hasEpp Then
                                                        _chartPanel.PlotFinalSamples(logicalIndex + 1)
                                                    End If
                                                Next
                                                ' Aquí: plotear tensiones finales también
                                                _chartPanel.PlotFinalTensionSamples()
                                            Catch
                                            End Try
                                        End Sub)
            End If

            Logger.Instance.Write("Parada por sobrecorriente procesada", LogModel.LogType.Error)
        Catch ex As Exception
            Debug.WriteLine("ParadaPorSobreCorriente error: " & ex.Message)
        End Try
    End Sub

    Private Sub ParadaPorPuertaAbierta()
        Dim msg As String = "Puerta abierta"
        _hancoModel.event.parada = EventosModel.ParadaPor.PuertaAbierta
        If Application.OpenForms.OfType(Of Main)().Any() Then
            Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
            SafeInvoke(mainForm, Sub() mainForm.Notify.Show(msg, App.AlertType.Error))
        End If
        SafeInvoke(_hancoPanel, Sub() _hancoPanel.UpdateStatusDisplay())
        SafeInvoke(_hancoPanel, Sub() _hancoPanel.ShowStatusMessage(msg))
    End Sub

    Private Sub ParadaPorBajaPresion()
        Dim msg As String = "Baja presión"
        _hancoModel.event.parada = EventosModel.ParadaPor.BajaPresion
        If Application.OpenForms.OfType(Of Main)().Any() Then
            Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
            SafeInvoke(mainForm, Sub() mainForm.Notify.Show(msg, App.AlertType.Error))
        End If
        SafeInvoke(_hancoPanel, Sub() _hancoPanel.UpdateStatusDisplay())
        SafeInvoke(_hancoPanel, Sub() _hancoPanel.ShowStatusMessage(msg))
    End Sub

    Private Sub ParadaManual()
        Dim msg As String = "Parada manual"
        _hancoModel.event.parada = EventosModel.ParadaPor.ParadaPulsador
        If Application.OpenForms.OfType(Of Main)().Any() Then
            Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
            SafeInvoke(mainForm, Sub() mainForm.Notify.Show(msg, App.AlertType.Error))
        End If
        SafeInvoke(_hancoPanel, Sub() _hancoPanel.UpdateStatusDisplay())
        SafeInvoke(_hancoPanel, Sub() _hancoPanel.ShowStatusMessage(msg))
    End Sub

    Private Sub FinalizacionTotalEnsayo()
        Try
            _hancoModel.isRunning = False
            _hancoModel.event.parada = EventosModel.ParadaPor.Finalizacion
            Dim msg As String = "Prueba finalizada correctamente"

            ' Marcar fin del ensayo
            HancoSamplesStore.MarkTestEnd(DateTime.Now)

            ' Agrupar por EnsayoId y abrir ventanas de resultados según tipo EPP
            Dim grupos = _hancoModel.nodos.
                         Where(Function(n) n IsNot Nothing AndAlso n.EnsayoConfig IsNot Nothing AndAlso n.EnsayoConfig.Epp IsNot Nothing).
                         GroupBy(Function(n) n.EnsayoConfig.Id).
                         ToList()

            ' Buscar el tipo concreto de la vista de resultados en ensamblados cargados
            Dim viewType = AppDomain.CurrentDomain.GetAssemblies().SelectMany(Function(a) a.GetTypes()).FirstOrDefault(Function(t) t.Name = "EnsayosResultadoView" Or t.Name = "EnsayosResultadosView")

            For Each g In grupos
                Dim primer = g.First()
                Dim tipo = If(primer.EnsayoConfig IsNot Nothing AndAlso primer.EnsayoConfig.Epp IsNot Nothing, primer.EnsayoConfig.Epp.Tipo, String.Empty)

                If String.Equals(tipo, "Guantes", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(tipo, "Botas", StringComparison.OrdinalIgnoreCase) Then
                    ' pares: abrir una sola ventana por grupo con los dos nodos
                    If g.Count() >= 2 Then
                        Dim nodes = g.ToList()
                        Dim nodoAIndex = _hancoModel.nodos.IndexOf(nodes(0))
                        Dim nodoBIndex = _hancoModel.nodos.IndexOf(nodes(1))
                        Dim fallaA = If(nodes(0) IsNot Nothing AndAlso nodes(0).isOverCurrent, True, False)
                        Dim fallaB = If(nodes(1) IsNot Nothing AndAlso nodes(1).isOverCurrent, True, False)
                        CreateAndShowEnsayosResultado(viewType, nodoAIndex, nodoBIndex, fallaA, fallaB)
                    ElseIf g.Count() = 1 Then
                        Dim nodo = g.First()
                        Dim nodoIdx = _hancoModel.nodos.IndexOf(nodo)
                        CreateAndShowEnsayosResultado(viewType, nodoIdx, -1, False, False)
                    End If
                Else
                    ' individuales: abrir una ventana por cada EPP/nodo
                    For Each nodo In g
                        Dim idx = _hancoModel.nodos.IndexOf(nodo)
                        CreateAndShowEnsayosResultado(viewType, idx, -1, False, False)
                    Next
                End If
            Next

            If Application.OpenForms.OfType(Of Main)().Any() Then
                Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
                SafeInvoke(mainForm, Sub()
                                         mainForm.ResetInitButton()
                                         mainForm.Notify.Show(msg, App.AlertType.Success)
                                     End Sub)
            End If

            SafeInvoke(_hancoPanel, Sub()
                                        _hancoPanel.UpdateStatusDisplay()
                                        _hancoPanel.ShowStatusMessage(msg)
                                    End Sub)
            Logger.Instance.Write("FinalizacionTotalEnsayo: ventanas de resultados abiertas", LogModel.LogType.Info)
        Catch ex As Exception
            Debug.WriteLine("FinalizacionTotalEnsayo error: " & ex.Message)
        End Try
    End Sub

    Private Sub CreateAndShowEnsayosResultado(viewType As Type, nodoA As Integer, nodoB As Integer, fallaA As Boolean, fallaB As Boolean)
        Try
            If viewType Is Nothing Then
                Logger.Instance.Write($"CreateAndShowEnsayosResultado: tipo de vista no encontrado para nodos {nodoA},{nodoB}", LogModel.LogType.Info)
                Return
            End If

            Dim frm As Form = Nothing

            ' Intentar ctor (Integer,Integer,Boolean,Boolean)
            Dim ctorFull = viewType.GetConstructor(New Type() {GetType(Integer), GetType(Integer), GetType(Boolean), GetType(Boolean)})
            If ctorFull IsNot Nothing Then
                frm = CType(ctorFull.Invoke(New Object() {nodoA, nodoB, fallaA, fallaB}), Form)
            Else
                ' Intentar ctor (Integer,Integer)
                Dim ctorPair = viewType.GetConstructor(New Type() {GetType(Integer), GetType(Integer)})
                If ctorPair IsNot Nothing Then
                    frm = CType(ctorPair.Invoke(New Object() {nodoA, nodoB}), Form)
                Else
                    ' Intentar ctor (Integer) para ventana individual
                    Dim ctorSingle = viewType.GetConstructor(New Type() {GetType(Integer)})
                    If ctorSingle IsNot Nothing Then
                        frm = CType(ctorSingle.Invoke(New Object() {nodoA}), Form)
                    Else
                        ' Fallback: ctor sin parámetros + propiedades
                        Dim paramless = viewType.GetConstructor(Type.EmptyTypes)
                        If paramless IsNot Nothing Then
                            frm = CType(Activator.CreateInstance(viewType), Form)
                            ' intentar establecer propiedades si existen
                            Try
                                Dim pA = viewType.GetProperty("NodoA", BindingFlags.Public Or BindingFlags.Instance)
                                Dim pB = viewType.GetProperty("NodoB", BindingFlags.Public Or BindingFlags.Instance)
                                Dim pFallaA = viewType.GetProperty("FallaA", BindingFlags.Public Or BindingFlags.Instance)
                                Dim pFallaB = viewType.GetProperty("FallaB", BindingFlags.Public Or BindingFlags.Instance)
                                If pA IsNot Nothing AndAlso pA.CanWrite Then pA.SetValue(frm, nodoA)
                                If pB IsNot Nothing AndAlso pB.CanWrite Then pB.SetValue(frm, nodoB)
                                If pFallaA IsNot Nothing AndAlso pFallaA.CanWrite Then pFallaA.SetValue(frm, fallaA)
                                If pFallaB IsNot Nothing AndAlso pFallaB.CanWrite Then pFallaB.SetValue(frm, fallaB)
                            Catch
                            End Try
                        End If
                    End If
                End If
            End If

            If frm IsNot Nothing Then
                ' Mostrar modal centrado en Main si existe; fallback a ShowDialog sin owner
                If Application.OpenForms.OfType(Of Main)().Any() Then
                    Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
                    SafeInvoke(mainForm, Sub()
                                             Try
                                                 frm.StartPosition = FormStartPosition.CenterParent
                                                 frm.ShowDialog(mainForm)
                                             Catch ex As Exception
                                                 Try
                                                     frm.StartPosition = FormStartPosition.CenterScreen
                                                     frm.ShowDialog()
                                                 Catch
                                                 End Try
                                             End Try
                                         End Sub)
                Else
                    Try
                        frm.StartPosition = FormStartPosition.CenterScreen
                        frm.ShowDialog()
                    Catch
                    End Try
                End If
            End If
        Catch ex As Exception
            Debug.WriteLine("CreateAndShowEnsayosResultado error: " & ex.Message)
        End Try
    End Sub

    ' -----------------------
    ' Procesamiento de datos de ensayo (corrientes y tensión)
    ' -----------------------
    Private Sub ActualizarDatosEnsayo(buffer() As Byte)
        Try
            Dim nowTime = DateTime.Now
            For logicalIndex As Integer = 0 To _hancoModel.nodos.Count - 1
                Dim physicalIndex As Integer = If(_nodePositionMap IsNot Nothing AndAlso logicalIndex < _nodePositionMap.Length, _nodePositionMap(logicalIndex), logicalIndex)
                Dim bytePos As Integer = 1 + (physicalIndex * 2)
                If bytePos + 1 > buffer.Length - 1 Then Continue For
                Dim datoh As Integer = buffer(bytePos)
                Dim datol As Integer = buffer(bytePos + 1)
                Dim currentValue As Single = (datoh * 256 + datol) / 100.0F

                Dim nodo = _hancoModel.nodos(logicalIndex)
                If nodo IsNot Nothing Then
                    If nodo.corriente Is Nothing Then nodo.corriente = New CorrienteModel()
                    nodo.corriente.value = currentValue
                    nodo.corriente.samples.Add(currentValue)
                    If nodo.corriente.samples.Count > 2000 Then nodo.corriente.samples.RemoveAt(0)

                    ' Actualizar máximo observado en el modelo
                    Try
                        If nodo.corriente.data Is Nothing Then nodo.corriente.data = New List(Of Single)()
                        nodo.corriente.maximum = Math.Max(nodo.corriente.maximum, currentValue)
                    Catch
                    End Try
                End If

                ' Guardar sample con timestamp en el store
                HancoSamplesStore.AddNodeSample(logicalIndex, currentValue, nowTime)

                ' Actualizar chart y UI: usar UpdateNodeCurrent que maneja el índice de muestras
                If _chartPanel IsNot Nothing Then
                    Try
                        _chartPanel.UpdateNodeCurrent(logicalIndex + 1, currentValue, If(_hancoModel.nodos(physicalIndex) IsNot Nothing, _hancoModel.nodos(physicalIndex).corriente.target, 0.0F))
                    Catch
                    End Try
                End If

                ' Actualizar etiquetas en Main usando índice físico deducido de forma robusta
                UpdateMainFormNodeDisplay(physicalIndex, currentValue)
            Next

            Dim tensionValue As Single = (buffer(20) * 256 + buffer(21)) / 1000.0F
            If _hancoModel.tension Is Nothing Then _hancoModel.tension = New TensionModel()
            _hancoModel.tension.value = tensionValue
            _hancoModel.tension.samples.Add(tensionValue)
            If _hancoModel.tension.samples.Count > 2000 Then _hancoModel.tension.samples.RemoveAt(0)

            ' Guardar tensión con timestamp en el store
            HancoSamplesStore.AddTensionSample(tensionValue, nowTime)

            If _chartPanel IsNot Nothing Then
                Try
                    _chartPanel.UpdateTension(tensionValue, _hancoModel.tension.target)
                Catch
                End Try
            End If

            UpdateMainFormTensionDisplay(tensionValue)

            If _hancoPanel IsNot Nothing Then
                _hancoPanel.UpdateFromModel()
                _hancoPanel.UpdateTimerDisplay()
                _hancoPanel.UpdateStatusDisplay()
            End If
        Catch ex As Exception
            Debug.WriteLine("ActualizarDatosEnsayo error: " & ex.Message)
        End Try
    End Sub

    ' -----------------------
    ' Sensores (async)
    ' -----------------------
    Private Async Function ActualizarDatosSensoresAsync(buffer() As Byte) As Task
        Try
            Dim temp1 As Single = (buffer(1) * 256 + buffer(2)) / 100.0F
            Dim hum1 As Single = (buffer(3) * 256 + buffer(4)) / 100.0F
            Dim temp2 As Single = (buffer(5) * 256 + buffer(6)) / 100.0F
            Dim hum2 As Single = (buffer(7) * 256 + buffer(8)) / 100.0F

            _hancoModel.sensors(0).temperatura.value = temp1
            _hancoModel.sensors(0).humedad.value = hum1
            _hancoModel.sensors(1).temperatura.value = temp2
            _hancoModel.sensors(1).humedad.value = hum2

            _hancoModel.sensors(0).temperatura.data.Add(temp1)
            _hancoModel.sensors(0).humedad.data.Add(hum1)
            _hancoModel.sensors(1).temperatura.data.Add(temp2)
            _hancoModel.sensors(1).humedad.data.Add(hum2)

            SafeInvoke(_hancoPanel, Sub()
                                        _hancoPanel.UpdateSensor1Display()
                                        _hancoPanel.UpdateSensor2Display()
                                    End Sub)

            SafeInvoke(_chartPanel, Sub() _chartPanel.UpdateTemperatureHumidity(temp1, hum1, temp2, hum2))
            UpdateMainFormSensorDisplay(temp1, hum1, temp2, hum2)

            Await GuardarDatosSensoresEnBD(temp1, hum1, temp2, hum2)
        Catch ex As Exception
            Debug.WriteLine("ActualizarDatosSensoresAsync error: " & ex.Message)
        End Try
    End Function

    Private Async Function GuardarDatosSensoresEnBD(temp1 As Single, hum1 As Single, temp2 As Single, hum2 As Single) As Task
        Try
            Dim sensoresModel As New SensoresModel()
            Await sensoresModel.InsertarSensorAsync(temp1, hum1, temp2, hum2)
        Catch ex As Exception
            Debug.WriteLine("GuardarDatosSensoresEnBD error: " & ex.Message)
        End Try
    End Function

    ' -----------------------
    ' Guardar muestras finales
    ' -----------------------
    ' Reemplaza GuardarMuestrasFinales para almacenar las últimas 10 muestras en .data (no 11)
    Private Sub GuardarMuestrasFinales()
        Try
            For Each nodo In _hancoModel.nodos
                If nodo.hasEpp Then
                    If nodo.corriente Is Nothing Then nodo.corriente = New CorrienteModel()
                    If nodo.corriente.data Is Nothing Then nodo.corriente.data = New List(Of Single)() Else nodo.corriente.data.Clear()
                    Dim takeCount = 10
                    Dim startIndex = Math.Max(0, nodo.corriente.samples.Count - takeCount)
                    For i As Integer = startIndex To nodo.corriente.samples.Count - 1
                        nodo.corriente.data.Add(nodo.corriente.samples(i))
                    Next
                    ' Actualizar máximo a partir de data (por si procede)
                    Try
                        If nodo.corriente.data.Count > 0 Then
                            nodo.corriente.maximum = nodo.corriente.data.Max()
                        End If
                    Catch
                    End Try
                End If
            Next

            If _hancoModel.tension Is Nothing Then _hancoModel.tension = New TensionModel()
            If _hancoModel.tension.data Is Nothing Then _hancoModel.tension.data = New List(Of Single)() Else _hancoModel.tension.data.Clear()
            Dim tensionTake = 10
            Dim tensionStart = Math.Max(0, _hancoModel.tension.samples.Count - tensionTake)
            For i As Integer = tensionStart To _hancoModel.tension.samples.Count - 1
                _hancoModel.tension.data.Add(_hancoModel.tension.samples(i))
            Next
            Try
                If _hancoModel.tension.data.Count > 0 Then
                    _hancoModel.tension.maximum = _hancoModel.tension.data.Max()
                End If
            Catch
            End Try
        Catch ex As Exception
            Debug.WriteLine("GuardarMuestrasFinales error: " & ex.Message)
        End Try
    End Sub

    ' -----------------------
    ' UI helpers
    ' -----------------------
    Private Sub UpdateMainFormNodeDisplay(nodeIndex As Integer, currentValue As Single)
        Try
            ' nodeIndex puede ser lógico o físico. Convertir a índice físico si se pasa lógico
            Dim physicalIndex As Integer = -1
            If HancoMapping.NodePositionMap IsNot Nothing AndAlso Array.IndexOf(HancoMapping.NodePositionMap, nodeIndex) >= 0 Then
                physicalIndex = nodeIndex
            ElseIf nodeIndex >= 0 AndAlso nodeIndex < HancoMapping.NodePositionMap.Length Then
                physicalIndex = HancoMapping.NodePositionMap(nodeIndex)
            Else
                physicalIndex = nodeIndex
            End If

            ' Obtener corriente de falla si existe (en mA)
            Dim fallaVal As Single = Single.MaxValue
            Try
                Dim nodo = If(physicalIndex >= 0 AndAlso physicalIndex < _hancoModel.nodos.Count, _hancoModel.nodos(physicalIndex), Nothing)
                If nodo IsNot Nothing AndAlso nodo.EnsayoConfig IsNot Nothing AndAlso nodo.EnsayoConfig.Epp IsNot Nothing Then
                    Dim cf = nodo.EnsayoConfig.Epp.CorrienteFalla
                    Dim tmp As Single
                    If Not String.IsNullOrWhiteSpace(cf) AndAlso Single.TryParse(cf, tmp) Then
                        ' Si tmp parece estar en A (<1) convertir a mA
                        If tmp < 1.0F Then tmp = tmp * 1000.0F

                        ' Como viene de la BD se divide entre 10
                        fallaVal = tmp / 10.0
                    End If
                End If
            Catch
                fallaVal = Single.MaxValue
            End Try

            ' Determinar color según reglas (falla > naranja, luego >=40 rojo, <20 default negro)
            Dim fore As Color = Color.Black
            If fallaVal < Single.MaxValue AndAlso currentValue >= fallaVal Then
                fore = Color.Orange
            ElseIf currentValue >= 40.0F Then
                fore = Color.Red
            ElseIf currentValue < 20.0F Then
                fore = Color.Black
            Else
                fore = Color.Black
            End If

            If Application.OpenForms.OfType(Of Main)().Any() Then
                Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
                SafeInvoke(mainForm, Sub()
                                         Try
                                             Select Case physicalIndex
                                                 Case 0
                                                     mainForm.LbNodeAltValue1.Text = $"{currentValue:F2}"
                                                     mainForm.LbNodeAltValue1.ForeColor = fore
                                                 Case 1
                                                     mainForm.LbNodeAltValue2.Text = $"{currentValue:F2}"
                                                     mainForm.LbNodeAltValue2.ForeColor = fore
                                                 Case 2
                                                     mainForm.LbNodeAltValue3.Text = $"{currentValue:F2}"
                                                     mainForm.LbNodeAltValue3.ForeColor = fore
                                                 Case 3
                                                     mainForm.LbNodeAltValue4.Text = $"{currentValue:F2}"
                                                     mainForm.LbNodeAltValue4.ForeColor = fore
                                                 Case 4
                                                     mainForm.LbNodeAltValue5.Text = $"{currentValue:F2}"
                                                     mainForm.LbNodeAltValue5.ForeColor = fore
                                                 Case 5
                                                     mainForm.LbNodeAltValue6.Text = $"{currentValue:F2}"
                                                     mainForm.LbNodeAltValue6.ForeColor = fore
                                                 Case 6
                                                     mainForm.LbNodeAltValue7.Text = $"{currentValue:F2}"
                                                     mainForm.LbNodeAltValue7.ForeColor = fore
                                                 Case 7
                                                     mainForm.LbNodeAltValue8.Text = $"{currentValue:F2}"
                                                     mainForm.LbNodeAltValue8.ForeColor = fore
                                             End Select
                                         Catch
                                         End Try
                                     End Sub)
            End If
        Catch ex As Exception
            Debug.WriteLine("UpdateMainFormNodeDisplay error: " & ex.Message)
        End Try
    End Sub

    Private Sub UpdateMainFormTensionDisplay(tensionValue As Single)
        If Application.OpenForms.OfType(Of Main)().Any() Then
            Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
            SafeInvoke(mainForm, Sub() mainForm.LbTensionAlt.Text = $"{tensionValue:F2}")
        End If
    End Sub

    Private Sub UpdateMainFormSensorDisplay(t1 As Single, h1 As Single, t2 As Single, h2 As Single)
        If Application.OpenForms.OfType(Of Main)().Any() Then
            Dim mainForm = Application.OpenForms.OfType(Of Main)().First()
            SafeInvoke(mainForm, Sub()
                                     mainForm.LbTempAltValue1.Text = $"{t1:F1}"
                                     mainForm.LbHumAltValue1.Text = $"{h1:F1}"
                                     mainForm.LbTempAltValue2.Text = $"{t2:F1}"
                                     mainForm.LbHumAltValue2.Text = $"{h2:F1}"
                                 End Sub)
        End If
    End Sub

    ' SafeInvoke: ejecuta action en hilo UI del control si es necesario
    Private Sub SafeInvoke(ctrl As Control, action As Action)
        Try
            If ctrl Is Nothing OrElse action Is Nothing Then Return
            If ctrl.IsDisposed Then Return
            If ctrl.InvokeRequired Then
                ctrl.Invoke(action)
            Else
                action()
            End If
        Catch ex As Exception
            Debug.WriteLine("SafeInvoke error: " & ex.Message)
        End Try
    End Sub
End Class