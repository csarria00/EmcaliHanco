Imports System.IO
Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.HancoModel
Imports Microsoft.VisualBasic.ApplicationServices

Public Class HancoPresenter
    Inherits Presenter


    Public ReadOnly Property Instance As HancoModel
        Get
            Return model
        End Get
    End Property
    Public ReadOnly Property Modulo As ModuloModel
        Get
            Dim hanco = Main.hanco.Instance
            Dim m = hanco.currentModulo
            Dim modu = hanco.modulos(m)
            Return modu
        End Get
    End Property
    Public ReadOnly Property Nodes As List(Of NodoModel)
        Get
            If Main.hanco Is Nothing Then
                Return New List(Of NodoModel)
            Else
                Dim hanco = Main.hanco.Instance
                Dim m = hanco.currentModulo
                Dim nodos = hanco.modulos(m).nodos
                Return nodos
            End If
        End Get
    End Property


    Private model As HancoModel
    Private view As IHancoView = Nothing


    Sub New(view As IHancoView)
        Me.view = view
        Me.model = New HancoModel
        Me.model.Init()
    End Sub


    Public Overrides Function Init() As Task
        Throw New NotImplementedException()
    End Function


    Public Overrides Async Function Update() As Task
        Dim nodos = model.modulos(model.currentModulo).nodos
        view.Nodos = nodos
        Await Task.Delay(1)
    End Function


    Public Sub Reset()
        'Reset corrientes, temperatura, humedad
        For i = 0 To Me.Modulo.nodos.Count - 1

            If Me.Modulo.nodos(i).isOverCurrent = False Then Me.Modulo.nodos(i).corriente.samples.Clear()
            If Me.Modulo.nodos(i).isOverCurrent = False Then Me.Modulo.nodos(i).corriente.maximum = 0.0
        Next

        For i = 0 To model.sensors.Count - 1
            model.sensors(i).temperatura.samples.Clear()
            model.sensors(i).humedad.samples.Clear()
        Next

        'Tensión
        model.tension.Reset()
        'Temporizador
        model.tempo.Reset()
        'Limpiar panel principal
        'Limpia las gráficas


        'Obtiene los últimos 5 datos de temperatura de la BD
        Dim sm = New SensorModel
        Dim tb = sm.ReadLast(10)
        Dim ln = tb.Rows.Count - 1

        For i = 0 To ln
            model.sensors(0).temperatura.samples.Add(tb.Rows(i).Item("temperatura1"))
            model.sensors(0).humedad.samples.Add(tb.Rows(i).Item("humedad1"))
            model.sensors(1).temperatura.samples.Add(tb.Rows(i).Item("temperatura2"))
            model.sensors(1).humedad.samples.Add(tb.Rows(i).Item("humedad2"))
        Next
    End Sub


    Private Async Function ResetDespuesDeFinalizarEnsayo() As Task
        Dim tensionTarget = model.tension.target
        Dim corrienteTarget As Single = 0.0

        For i = 0 To model.modulos(model.currentModulo).nodos.Count - 1
            If model.modulos(model.currentModulo).nodos(i).corriente.target > 0.0 Then
                corrienteTarget = model.modulos(model.currentModulo).nodos(i).corriente.target
                Exit For
            End If
        Next

        'Inicializar de nuevo la instancia como un objeto nuevo
        Me.model = New HancoModel
        Me.model.Init()

        'Mantener algunos estados actualales después del ensayo
        Me.model.isOn = True
        Me.model.isReady = True
        Me.model.modo = ModoOperacion.Remoto
        model.tension.target = tensionTarget
        For i = 0 To model.modulos(model.currentModulo).nodos.Count - 1
            model.modulos(model.currentModulo).nodos(i).corriente.target = corrienteTarget
        Next

        'Actualiza interfaz gráfica
        Await Me.Update()
    End Function




#Region "Decodificación de bytes recibidos"

    Function CorregirTrama(tramaOriginal() As Byte) As Byte()
        Dim bytesPermitidos As Byte() = {&H60, &H80, &H81, &H82, &H83, &H84, &H85, &H86, &H87, &H88, &H89, &H90, &H91}
        Dim tramaCorregida(0 To 23) As Byte

        ' Encuentra la posición del primer byte permitido
        Dim index As Integer = Array.FindIndex(tramaOriginal, Function(b) bytesPermitidos.Contains(b))
        Dim n As Integer = 0

        For i = index To 23
            tramaCorregida(n) = tramaOriginal(i)
            n = n + 1
        Next

        For i = 0 To (index - 1)
            tramaCorregida(n) = tramaOriginal(i)
            n = n + 1
        Next

        Return tramaCorregida
    End Function


    Sub SaveBufferToFile(buffer() As Byte)
        ' Abrir el archivo en modo Append para agregar sin sobrescribir
        Using writer As New StreamWriter("buffer_output.txt", True)
            For Each b As Byte In buffer
                writer.Write("0x" & b.ToString("X2") & "   ")
            Next
            writer.WriteLine() ' Para finalizar la línea al final
        End Using
    End Sub


    'Decodificación original
    'Agosto 16 2024
    Public Sub DecodeRxData(buffer() As Byte)

        buffer = CorregirTrama(buffer)
        SaveBufferToFile(buffer)


        Select Case buffer(0)
            Case &H60
                If buffer(18) = &H8B And buffer(23) = &H8B Then
                    model.tempo.tries = 0
                    model.isReady = True
                    model.event.message = EventosModel.Messages.HancoReady
                    view.IsReady = model.isReady
                    view.Evento = model.event
                    'Actualizar interface después del comando Hanco Ready
                    Main.Invoke(Sub()
                                    Main.BtnMode.Visible = True
                                End Sub)
                End If


            Case &H80
                If buffer(18) = &H8B And buffer(23) = &H8B Then
                    Me.CorrienteData(buffer)
                    Me.TensionData(buffer)
                    Me.TimerClock()
                End If


            Case &H81
                If buffer(18) = &H8B And buffer(23) = &H8B Then
                    Select Case buffer(1)
                        Case &H1
                            model.event.parada = (EventosModel.ParadaPor.ParadaPulsador)
                            model.isRunning = False
                            view.Evento = model.event
                            view.IsRunning = model.isRunning

                        Case &H2
                            model.event.parada = (EventosModel.ParadaPor.FallaTension)
                            model.isRunning = False
                            view.Evento = model.event
                            view.IsRunning = model.isRunning

                        Case &H4
                            model.event.parada = (EventosModel.ParadaPor.FallaRxPC)
                            model.isRunning = False
                            view.Evento = model.event
                            view.IsRunning = model.isRunning

                        Case Else
                            model.event.parada = (EventosModel.ParadaPor.Manual)
                            model.isRunning = False
                            view.Evento = model.event
                            view.IsRunning = model.isRunning
                    End Select
                End If


            Case &H82
                If buffer(18) = &H8B And buffer(23) = &H8B Then
                    model.event.parada = (EventosModel.ParadaPor.BajaPresion)
                    model.isRunning = False
                    view.Evento = model.event
                    view.IsRunning = model.isRunning
                End If


            Case &H83
                If buffer(18) = &H8B And buffer(23) = &H8B Then
                    model.event.parada = (EventosModel.ParadaPor.PuertaAbierta)
                    model.isRunning = False
                    view.Evento = model.event
                    view.IsRunning = model.isRunning
                End If


            Case &H84
                If buffer(18) = &H8B And buffer(23) = &H8B Then
                    Dim nodos = Me.Nodes
                    Dim channel = buffer(22)
                    For i = 0 To 7
                        If (channel And (1 << i)) <> 0 Then
                            nodos(i).isOverCurrent = True
                        End If
                    Next
                    model.event.parada = (EventosModel.ParadaPor.Sobrecorriente)
                    model.isRunning = False
                    view.Evento = model.event
                    view.IsRunning = model.isRunning
                End If


            Case &H85
                If buffer(18) = &H8B And buffer(23) = &H8B Then
                    model.event.parada = EventosModel.ParadaPor.Tiempo
                    model.tempo.tries = 0
                    If model.modo = HancoModel.ModoOperacion.Local Then
                        model.isRunning = False
                    End If
                    view.Evento = model.event
                    view.IsRunning = model.isRunning
                End If


            Case &H86
                If buffer(18) = &H8B And buffer(23) = &H8B Then
                    model.event.parada = EventosModel.ParadaPor.Finalizacion
                    model.tempo.tries = 0
                    model.isRunning = False
                    model.isReady = True
                    view.Evento = model.event
                    view.IsRunning = model.isRunning
                End If


            Case &H87   'Respuesta del modo local/remoto
                If buffer(18) = &H8B And buffer(23) = &H8B Then
                    If buffer(1) = &H51 Then
                        'Confirmación del modo remoto
                        model.modo = HancoModel.ModoOperacion.Remoto
                        model.event.message = EventosModel.Messages.ModoRemoto
                        'view.Modo = model.modo
                        'view.Evento = model.event
                        Main.Invoke(Sub()
                                        Main.BtnMode.Text = $"Modo{vbNewLine}Remoto"
                                        Main.modeStripStatus.Text = "MODO REMOTO"
                                        Main.modeStripStatus.BackColor = Color.Green
                                        Main.BtnMode.Visible = True
                                    End Sub)


                    ElseIf buffer(1) = &H50 Then
                        'Confirmación del modo local
                        model.modo = HancoModel.ModoOperacion.Local
                        model.event.message = EventosModel.Messages.ModoLocal
                        'view.Modo = model.modo
                        'view.Evento = model.event
                        Main.Invoke(Sub()
                                        Main.BtnMode.Text = $"Modo{vbNewLine}Local"
                                        Main.modeStripStatus.Text = "MODO LOCAL"
                                        Main.modeStripStatus.BackColor = Color.DarkRed
                                        Main.BtnMode.Visible = True
                                    End Sub)


                    ElseIf buffer(1) = &H1 Then
                        'Confirmación del botón iniciar
                        'App.Toast("Inicio de prueba")
                        model.isRunning = True
                        'view.IsRunning = True
                        Main.Invoke(Sub()
                                        Main.BtnInit.Text = "Detener"
                                        Main.runningStripStatus.Text = "EN EJECUCIÓN"
                                        Main.runningStripStatus.BackColor = Color.Green
                                    End Sub)
                    End If
                End If


            Case &H88   'Cambio de módulo Guantes/Mantas
                If buffer(18) = &H8B And buffer(23) = &H8B Then

                    If buffer(2) = &H0 Then
                        Select Case buffer(1)
                            Case &H1
                                'Módulo de guantes
                                Me.model.currentModulo = ModuloModel.Selector.Guantes
                                view.Modulo = Me.model.currentModulo


                            Case &H2
                                'Módulo de mantas
                                'Si está en modo local el programa envía el comando de modo remoto
                                Me.model.currentModulo = ModuloModel.Selector.Mantas
                                view.Modulo = Me.model.currentModulo


                            Case Else
                                view.Modulo = ModuloModel.Selector.None
                        End Select

                    Else
                        view.Modulo = ModuloModel.Selector.Error
                    End If

                Else
                    view.Modulo = ModuloModel.Selector.Trama
                End If



            Case &H89   'Inicio de temporizción
                '
                'Inicializa la temporización del ensayo
                '
                model.tempo.Reset()
                model.tempo.Start()
                model.initialized = True
                Main.Notify.Show($"Inicio de temporización", App.AlertType.Success)




            Case &H90
                If buffer(23) = &H8B Then
                    Me.Sensor1(buffer)
                    Me.Sensor2(buffer)
                    Me.GuardarSensores()
                End If



            Case &H91
                Dim nodos = Me.Nodes
                Dim estados = buffer(1)

                For i = 0 To nodos.Count - 1
                    If (estados And (1 << i)) <> 0 Then
                        nodos(i).isOn = True
                    Else
                        nodos(i).isOn = False
                    End If
                Next

                view.Nodos = nodos


            Case Else
                SiUSBXp.FlushBuffers()
                Main.Notify.Show($"Recepción desconocida", App.AlertType.Warning)

        End Select
    End Sub


    'Public Sub DecodeRxData(buffer() As Byte)

    '    buffer = CorregirTrama(buffer)

    '    SaveBufferToFile(buffer)


    '    Select Case buffer(0)
    '        Case &H60
    '            If buffer(18) = &H8B Then
    '                model.tempo.tries = 0
    '                model.isReady = True
    '                model.event.message = EventosModel.Messages.HancoReady
    '                view.IsReady = model.isReady
    '                view.Evento = model.event
    '                'Actualizar interface después del comando Hanco Ready
    '                Main.Invoke(Sub()
    '                                Main.BtnFunc.Visible = True
    '                            End Sub)
    '            End If


    '        Case &H80
    '            If buffer(18) = &H8B Then
    '                Me.CorrienteData(buffer)
    '                Me.TensionData(buffer)
    '                Me.TimerClock()
    '            End If


    '        Case &H81
    '            If buffer(18) = &H8B Then
    '                Select Case buffer(1)
    '                    Case &H1
    '                        model.event.parada = (EventosModel.ParadaPor.ParadaPulsador)
    '                        model.isRunning = False
    '                        view.Evento = model.event
    '                        view.IsRunning = model.isRunning

    '                    Case &H2
    '                        model.event.parada = (EventosModel.ParadaPor.FallaTension)
    '                        model.isRunning = False
    '                        view.Evento = model.event
    '                        view.IsRunning = model.isRunning

    '                    Case &H4
    '                        model.event.parada = (EventosModel.ParadaPor.FallaRxPC)
    '                        model.isRunning = False
    '                        view.Evento = model.event
    '                        view.IsRunning = model.isRunning

    '                    Case Else
    '                        model.event.parada = (EventosModel.ParadaPor.Manual)
    '                        model.isRunning = False
    '                        view.Evento = model.event
    '                        view.IsRunning = model.isRunning
    '                End Select
    '            End If


    '        Case &H82
    '            If buffer(18) = &H8B Then
    '                model.event.parada = (EventosModel.ParadaPor.BajaPresion)
    '                model.isRunning = False
    '                view.Evento = model.event
    '                view.IsRunning = model.isRunning
    '            End If


    '        Case &H83
    '            If buffer(18) = &H8B Then
    '                model.event.parada = (EventosModel.ParadaPor.PuertaAbierta)
    '                model.isRunning = False
    '                view.Evento = model.event
    '                view.IsRunning = model.isRunning
    '            End If


    '        Case &H84
    '            If buffer(18) = &H8B Then
    '                Dim nodos = Me.Nodes
    '                Dim channel = buffer(22)
    '                For i = 0 To 7
    '                    If (channel And (1 << i)) <> 0 Then
    '                        nodos(i).isOverCurrent = True
    '                    End If
    '                Next
    '                model.event.parada = (EventosModel.ParadaPor.Sobrecorriente)
    '                model.isRunning = False
    '                view.Evento = model.event
    '                view.IsRunning = model.isRunning
    '            End If


    '        Case &H85
    '            If buffer(18) = &H8B Then
    '                model.event.parada = EventosModel.ParadaPor.Tiempo
    '                model.tempo.tries = 0
    '                If model.modo = HancoModel.ModoOperacion.Local Then
    '                    model.isRunning = False
    '                End If
    '                view.Evento = model.event
    '                view.IsRunning = model.isRunning
    '            End If


    '        Case &H86
    '            If buffer(18) = &H8B Then
    '                model.event.parada = EventosModel.ParadaPor.Finalizacion
    '                model.tempo.tries = 0
    '                model.isRunning = False
    '                model.isReady = True
    '                view.Evento = model.event
    '                view.IsRunning = model.isRunning
    '            End If


    '        Case &H87   'Respuesta del modo local/remoto
    '            If buffer(18) = &H8B Then
    '                If buffer(1) = &H51 Then
    '                    'Confirmación del modo remoto
    '                    model.modo = HancoModel.ModoOperacion.Remoto
    '                    model.event.message = EventosModel.Messages.ModoRemoto
    '                    'view.Modo = model.modo
    '                    'view.Evento = model.event
    '                    Main.Invoke(Sub()
    '                                    Main.BtnFunc.Text = $"Modo{vbNewLine}Remoto"
    '                                    Main.modeStripStatus.Text = "MODO REMOTO"
    '                                    Main.modeStripStatus.BackColor = Color.Green
    '                                    Main.BtnFunc.Visible = True
    '                                End Sub)


    '                ElseIf buffer(1) = &H50 Then
    '                    'Confirmación del modo local
    '                    model.modo = HancoModel.ModoOperacion.Local
    '                    model.event.message = EventosModel.Messages.ModoLocal
    '                    'view.Modo = model.modo
    '                    'view.Evento = model.event
    '                    Main.Invoke(Sub()
    '                                    Main.BtnFunc.Text = $"Modo{vbNewLine}Local"
    '                                    Main.modeStripStatus.Text = "MODO LOCAL"
    '                                    Main.modeStripStatus.BackColor = Color.DarkRed
    '                                    Main.BtnFunc.Visible = True
    '                                End Sub)


    '                ElseIf buffer(1) = &H1 Then
    '                    'Confirmación del botón iniciar
    '                    'App.Toast("Inicio de prueba")
    '                    model.isRunning = True
    '                    'view.IsRunning = True
    '                    Main.Invoke(Sub()
    '                                    Main.BtnInit.Text = "Detener"
    '                                    Main.runningStripStatus.Text = "EN EJECUCIÓN"
    '                                    Main.runningStripStatus.BackColor = Color.Green
    '                                End Sub)
    '                End If
    '            End If


    '        Case &H88   'Cambio de módulo Guantes/Mantas
    '            If buffer(18) = &H8B Then

    '                If buffer(2) = &H0 Then
    '                    Select Case buffer(1)
    '                        Case &H1
    '                            'Módulo de guantes
    '                            Me.model.currentModulo = ModuloModel.Selector.Guantes
    '                            view.Modulo = Me.model.currentModulo


    '                        Case &H2
    '                            'Módulo de mantas
    '                            'Si está en modo local el programa envía el comando de modo remoto
    '                            Me.model.currentModulo = ModuloModel.Selector.Mantas
    '                            view.Modulo = Me.model.currentModulo


    '                        Case Else
    '                            view.Modulo = ModuloModel.Selector.None
    '                    End Select

    '                Else
    '                    view.Modulo = ModuloModel.Selector.Error
    '                End If

    '            Else
    '                view.Modulo = ModuloModel.Selector.Trama
    '            End If



    '        Case &H89   'Inicio de temporizción
    '            '
    '            'Inicializa la temporización del ensayo
    '            '
    '            model.tempo.Reset()
    '            model.tempo.Start()
    '            model.initialized = True
    '            Main.Notify.Show($"Inicio de temporización", App.AlertType.Success)




    '        Case &H90
    '            Me.Sensor1(buffer)
    '            Me.Sensor2(buffer)
    '            Me.GuardarSensores()



    '        Case &H91
    '            Dim nodos = Me.Nodes
    '            Dim estados = buffer(1)

    '            For i = 0 To nodos.Count - 1
    '                If (estados And (1 << i)) <> 0 Then
    '                    nodos(i).isOn = True
    '                Else
    '                    nodos(i).isOn = False
    '                End If
    '            Next

    '            view.Nodos = nodos


    '        Case Else
    '            SiUSBXp.FlushBuffers()
    '            Main.Notify.Show($"Recepción desconocida", App.AlertType.Warning)

    '    End Select
    'End Sub



    Private Sub OnRxDatos_Estados(buffer() As Byte)
        Dim nodos = model.modulos(model.currentModulo).nodos
        Dim estados = buffer(1)

        For i = 0 To nodos.Count - 1
            If (estados And (1 << i)) <> 0 Then
                nodos(i).isOn = True
            Else
                nodos(i).isOn = False
            End If
        Next


        view.Nodos = nodos
    End Sub


    Private Sub CorrienteData(buffer() As Byte)
        Dim n As Integer = 0
        Dim temp As New List(Of Single)
        Dim modulo = model.modulos(model.currentModulo)
        Dim nodos = modulo.nodos

        For i = 1 To 16 Step 2
            temp.Add(New Single)
            Dim current = 256 * buffer(i + 0) + buffer(i + 1)
            temp(n) = current / 100.0
            n = n + 1
        Next
        '
        'Corrientes de nodos: swap de posicioenes
        '
        Dim values As New List(Of Single)
        values.Add(temp(0))
        values.Add(temp(4))
        values.Add(temp(1))
        values.Add(temp(5))
        values.Add(temp(2))
        values.Add(temp(6))
        values.Add(temp(3))
        values.Add(temp(7))

        For i = 0 To values.Count - 1
            Dim len = nodos(i).corriente.samples.Count
            Dim val = values(i)

            'Tomar el valor anterior válido
            If val >= 55.0 Then
                If len > 1 Then val = nodos(i).corriente.samples(len - 1)
            End If


            'Actualiza el valor máximo con el que se compara el dato actual
            If val > modulo.maximum Then modulo.maximum = val


            'Corriente del nodo
            nodos(i).corriente.value = val
            nodos(i).corriente.samples.Add(val)
            nodos(i).corriente.AddToJSON(val)


            'Actualiza el valor de corriente más grande alcanzado
            If val > nodos(i).corriente.maximum Then nodos(i).corriente.maximum = val


            'Si la corriente es más grande que la máxima establecida (50 mA) es SOBRECORRIENTE
            'Si la corriente es más grande que la corriente de fuga es corriente de FALLA
            'De otro modo reiniciar flags de SOBRECORRIENTE Y FALLA
            If val > CorrienteModel.MAX_VALUE Then
                nodos(i).isOverCurrent = True

            ElseIf val > nodos(i).corriente.target Then
                nodos(i).isLeakageCurrent = True

            Else
                nodos(i).isLeakageCurrent = False
                nodos(i).isOverCurrent = False

            End If
        Next

        view.Nodos = nodos
    End Sub


    Private Sub TensionData(buffer() As Byte)
        If model.isRunning = False Then Return

        Dim modulo = model.modulos(model.currentModulo)
        Dim nodos = modulo.nodos
        Dim tension As Single = (256 * CInt(buffer(20)) + CInt(buffer(21))) / 1000.0


        'Si la tensión es más grande que la tensión de prueba se INICIALIZA el ensayo MODO LOCAL
        If model.modo = HancoModel.ModoOperacion.Local Then
            If model.tension.value > (model.tension.target - model.tension.TargetTolerance) Then
                model.initialized = True
            End If

        End If


        'Filtro
        If tension > 5.5 And tension < 9.5 Then
            Dim len = model.tension.samples.Count

            If len > 1 Then
                Dim rt = tension / model.tension.samples(len - 1)

                If rt < 0.9 Or rt > 1.1 Then
                    tension = 1.024 * model.tension.samples(len - 1)
                End If
            End If
        End If


        'Actualiza el valor de la tensión en el modelo y de guardan muestras durante el ensayo
        model.tension.value = tension
        model.tension.samples.Add(tension)
        model.tension.AddToJSON(tension)


        'Actualiza el valor de corriente más grande alcanzado
        If tension > model.tension.maximum Then model.tension.maximum = tension

        view.Tension = model.tension
    End Sub


    Public Function CriterioTension() As TensionModel.CriterioTension
        Dim tension = model.tension

        If tension.value >= (TensionModel.PORCENT_OVERTENSION * tension.target) Then
            'LbTensionAlt.ForeColor = Color.Red
            'LbTension.ForeColor = Color.Red

            If tension.tries = 0 Then
                'Me.hanco.DetenerPrueba()
                Return TensionModel.CriterioTension.TryOver
            Else
                If tension.tries > 0 Then tension.tries = tension.tries - 1
            End If

            Return TensionModel.CriterioTension.Maximum

        Else
            Return TensionModel.CriterioTension.Normal
            'LbTensionAlt.ForeColor = GlobalModel.DefaultLabelForeColor
            'LbTension.ForeColor = GlobalModel.DefaultLabelForeColor

        End If


        ' Condición si la tensión permanece en un valor mínimo y no sube
        If tension.value < TensionModel.MIN_ZERO_VALUE Then
            If tension.zerocheck = 0 Then
                'Me.hanco.DetenerPrueba()
                Return TensionModel.CriterioTension.Minimum
            Else
                If tension.zerocheck > 0 Then tension.zerocheck = tension.zerocheck - 1
            End If
        End If


        Return TensionModel.CriterioTension.None
    End Function


    Private Sub Sensor1(buffer() As Byte)
        'Sensor del área de ensayos
        'If model.isRunning = True Then Return

        Dim i As Integer = 0
        Dim temperatura = (256 * buffer(5) + buffer(6)) / 10.0
        Dim humedad = (256 * buffer(7) + buffer(8)) / 10.0


        'Actualiza el valor de la temperatura en el modelo y se guardan muestras durante el ensayo
        model.sensors(i).temperatura.value = temperatura
        model.sensors(i).temperatura.samples.Add(temperatura)
        model.sensors(i).temperatura.AddToJSON(temperatura)


        'Actualiza el valor de la humedad relativa en el modelo y se guardan muestras durante el ensayo
        model.sensors(i).humedad.value = humedad
        model.sensors(i).humedad.samples.Add(humedad)
        model.sensors(i).humedad.AddToJSON(humedad)


        'Actualiza el valor de temperatura y de humeedad más grande alcanzado
        If temperatura > model.sensors(i).temperatura.maximum Then model.sensors(i).temperatura.maximum = temperatura
        If humedad > model.sensors(i).humedad.maximum Then model.sensors(i).humedad.maximum = humedad

        view.SensorAreaEnsayo = model.sensors(i)
    End Sub


    Private Sub Sensor2(buffer() As Byte)
        'Sensor del área de ensayos
        'If model.isRunning = True Then Return

        Dim i As Integer = 1
        Dim temperatura = (256 * buffer(1) + buffer(2)) / 100.0
        Dim humedad = (256 * buffer(3) + buffer(4)) / 100.0


        'Actualiza el valor de la temperatura en el modelo y se guardan muestras durante el ensayo
        model.sensors(i).temperatura.value = temperatura
        model.sensors(i).temperatura.samples.Add(temperatura)
        model.sensors(i).temperatura.AddToJSON(temperatura)


        'Actualiza el valor de la humedad relativa en el modelo y se guardan muestras durante el ensayo
        model.sensors(i).humedad.value = humedad
        model.sensors(i).humedad.samples.Add(humedad)
        model.sensors(i).humedad.AddToJSON(humedad)


        'Actualiza el valor de temperatura y de humeedad más grande alcanzado
        If temperatura > model.sensors(i).temperatura.maximum Then model.sensors(i).temperatura.maximum = temperatura
        If humedad > model.sensors(i).humedad.maximum Then model.sensors(i).humedad.maximum = humedad

        view.SensoraAreaAcondicionamiento = model.sensors(i)
    End Sub


    Private Sub GuardarSensores()
        Dim sql As String = $"
			INSERT INTO tbl_sensores 
            (
                temperatura1,
                humedad1,
                temperatura2,
                humedad2 
            )
            VALUES 
            (
                '{model.sensors(0).temperatura.value.ConvertFloatToString(1)}',
                '{model.sensors(0).humedad.value.ConvertFloatToString(1)}',
                '{model.sensors(1).temperatura.value.ConvertFloatToString(1)}',
                '{model.sensors(1).humedad.value.ConvertFloatToString(1)}' 
            )"
        Dim db As IDatabase = New DatabaseMySQL
        Dim result = db.Get(sql)
        Main.UpdateView(Main.Content.Sensores)
    End Sub


    Private Sub TimerClock()
        If model.isRunning = False Then Return
        If model.modo = HancoModel.ModoOperacion.Local Then Return 'Local es valor por defecto aquí


        If model.tension.value > (model.tension.target - model.tension.TargetTolerance) And model.tempo.isCompleted = False Then
            If model.tempo.isInitialized = False Then

                '
                'Inicializa la temporización del ensayo
                '
                model.tempo.Reset()
                model.tempo.Start()
                model.initialized = True

            ElseIf model.tempo.isCompleted = True Then
                '
                'El ensayo ha terminado por cumplir tiempo de prueba
                '
                model.tempo.isInitialized = False
                model.tempo.Stop()
                '
                'Envía comando de finalización de prueba en MODO ROMOTO
                '
                Me.FinalizarPrueba()
            End If



        Else
            'If model.tempo.isInitialized = False Then
            '    'Implementación:
            '    'Mayo 18 de 2023
            '    'Carlos Sarria
            '    'Si la tensión no alcanza el umbral espera a que la lectura sea estable
            '    If model.tension.value > 2.0 Then
            '        If Math.Abs(model.tension.lvalue - model.tension.value) < 0.1 Then
            '            model.tension.estableCount += 1

            '            If model.tension.estableCount > 5 Then
            '                model.tension.estableCount = 0
            '                model.tempo.Reset()
            '                model.tempo.Start()
            '                model.initialized = True
            '            End If
            '        Else
            '            model.tension.estableCount = 0
            '        End If
            '    End If
            '    'Fin implmentación

            'ElseIf model.tempo.isCompleted = True Then
            '    '
            '    'El ensayo ha terminado por cumplir tiempo de prueba
            '    '
            '    model.tempo.isInitialized = False
            '    model.tempo.Stop()
            '    '
            '    'Envía comando de finalización de prueba en MODO ROMOTO
            '    '
            '    Me.FinalizarPrueba()

            'End If

        End If

        model.tension.lvalue = model.tension.value


        'Finalización de tiempo
        If model.tempo.isCompleted = True Then
            If model.tempo.tries > 0 Then
                model.tempo.isCompleted = False
                Me.FinalizarPrueba()
            End If
        End If

        view.Tempo = model.tempo
    End Sub


    Public Sub Iniciar(tensionTarget As Single)
        Dim tensionReferenciaHI As Byte = (CInt(10 * tensionTarget) And &HFF00) / 256
        Dim tensionReferenciaLO As Byte = (CInt(10 * tensionTarget) And &HFF)

        Dim TxBuffer(0 To SiUSBXp.TX_BUFFER_SIZE) As Byte

        TxBuffer(0) = &H50
        TxBuffer(1) = &H53
        TxBuffer(2) = &H1
        TxBuffer(3) = &H0
        TxBuffer(4) = tensionReferenciaHI
        TxBuffer(5) = tensionReferenciaLO
        TxBuffer(6) = &H0
        TxBuffer(7) = &HFE


        Main.usb.Send(TxBuffer)
    End Sub


    Public Sub Detener()
        Dim TxBuffer(0 To SiUSBXp.TX_BUFFER_SIZE) As Byte

        TxBuffer(0) = &HAC
        TxBuffer(1) = &H50
        TxBuffer(2) = &H53
        TxBuffer(3) = &H2
        TxBuffer(4) = &H0
        TxBuffer(5) = &H0
        TxBuffer(6) = &H0
        TxBuffer(7) = &HFE

        Main.usb.Send(TxBuffer)
    End Sub


    Private Async Sub FinalizarPrueba()
        Dim TxBuffer(0 To SiUSBXp.TX_BUFFER_SIZE) As Byte

        TxBuffer(0) = &HAC
        TxBuffer(1) = &H50
        TxBuffer(2) = &H57
        TxBuffer(3) = &H2
        TxBuffer(4) = &H0
        TxBuffer(5) = &H0
        TxBuffer(6) = &H0
        TxBuffer(7) = &HFE

        For i = 1 To 3
            Main.usb.Send(TxBuffer)
            Await Task.Delay(100)
        Next

    End Sub


    Public Sub DetenerPrueba()
        Dim TxBuffer(0 To SiUSBXp.TX_BUFFER_SIZE) As Byte

        TxBuffer(0) = &HAC
        TxBuffer(1) = &H50
        TxBuffer(2) = &H57
        TxBuffer(3) = &H2
        TxBuffer(4) = &H0
        TxBuffer(5) = &H0
        TxBuffer(6) = &H0
        TxBuffer(7) = &HFE

        Main.usb.Send(TxBuffer)
    End Sub


#End Region




#Region "Explicación de los eventos"

    Public Sub ResetEvento()
        model.event.parada = EventosModel.ParadaPor.None
        model.event.message = EventosModel.Messages.None
    End Sub


    Public Sub HancoEquipoListo()
        Dim s = "Hanco Equipo Listo."
        Main.Notify.Show($"{s}", App.AlertType.Success)
        'Implementar log
    End Sub


    Public Sub HancoModoRemoto()
        Dim s = "Modo remoto activo."
        Main.Notify.Show($"{s}", App.AlertType.Success)
        'Implementar log
    End Sub


    Public Sub HancoModoLocal()
        Dim s = "Modo local activo."
        Main.Notify.Show($"{s}", App.AlertType.Success)
        'Implementar log
    End Sub


    Public Sub ParadaManual()
        Dim s As String = ""
        Dim hanco = model

        If hanco.tension.tries = 0 Then
            Dim porcent = 100 * Math.Abs((TensionModel.PORCENT_OVERTENSION - 1))
            s = $"La tensión superó el {porcent}% de la tensión de prueba"

        ElseIf hanco.tension.zerocheck = 0 Then
            hanco.tension.tries = TensionModel.MAX_TRIES_OF_OVERTENSION
            hanco.tension.zerocheck = TensionModel.MIN_TRIES_OF_ZEROTENSION
            s = "La tensión se mantiene en 0kV"

        Else
            hanco.tension.tries = TensionModel.MAX_TRIES_OF_OVERTENSION
            hanco.tension.zerocheck = TensionModel.MIN_TRIES_OF_ZEROTENSION
            s = "Parada manual"

        End If


        Main.Notify.Show($"{s}", App.AlertType.Error)
        'Implementar log
    End Sub


    Public Sub ParadaBajaPresion()
        Dim s = "Parada por baja presión."
        Main.Notify.Show($"{s}", App.AlertType.Error)
        'Implementar log
    End Sub


    Public Sub ParadaPorPuertaAbierta()
        Dim s = "Parada por puerta abierta."
        Main.Notify.Show($"{s}", App.AlertType.Error)
        'Implementar log
    End Sub


    Private Function GetNodoOnOvercurrent() As List(Of Integer)
        Dim value As Single = 0.0
        Dim indexes As New List(Of Integer)
        Dim [module] As Integer = model.currentModulo

        For i = 0 To model.modulos([module]).nodos.Count - 1
            Dim nodo = model.modulos([module]).nodos(i)

            If nodo.isOverCurrent = True Then
                indexes.Add(i + 1)
            End If
        Next

        'Si la corriente es más grande que la máxima establecida (50 mA) es SOBRECORRIENTE
        Return indexes
    End Function


    Public Async Sub ParadaPorSobreCorriente()
        Await Task.Delay(10)
        Dim s As String = ""
        Dim nodoIndexes = Me.GetNodoOnOvercurrent()

        If nodoIndexes.Count = 1 Then
            s = $"Parada por sobrecorriente en el nodo {nodoIndexes(0)}."

        Else
            s = "Parada por sobrecorriente en los nodos "
            For i = 0 To nodoIndexes.Count - 1
                s += nodoIndexes(i).ToString() + ", "
            Next
            s = s.TrimEnd(" ").TrimEnd(",")
        End If
        s += "."


        Main.Notify.Show($"{s}", App.AlertType.Error)
        'Implementar log




    End Sub


    Public Async Sub ParadaPorPerdidaComunicacion()
        Await Task.Delay(10)

        Dim s As String = "Parada por pérdida de comunicación."
        Main.Notify.Show($"{s}", App.AlertType.Error)
        'Implementar log
    End Sub


    Public Async Sub ParadaPorFallaTension()
        Await Task.Delay(10)

        Dim s As String = "Falló la tensión de prueba. Revise conexiones."
        Main.Notify.Show($"{s}", App.AlertType.Error)
        'Implementar log
    End Sub


    Public Async Sub ParadaPorPulsador()
        Await Task.Delay(10)

        Dim s As String = "Detención por pulsador."
        Main.Notify.Show($"{s}", App.AlertType.Error)
        'Implementar log
    End Sub


    Public Async Sub ParadaPorFallaRxPC()
        Await Task.Delay(10)

        Dim s As String = "Falla en la recepción de datos o comunicación con el PC."
        Main.Notify.Show($"{s}", App.AlertType.Error)
        'Implementar log
    End Sub


    Public Async Sub ParadaDesconocida()
        Await Task.Delay(10)

        Dim s As String = "Trama inválida o evento desconocido."
        Main.Notify.Show($"{s}", App.AlertType.Warning)
        'Implementar log
    End Sub


    Public Async Sub ParadaPorTiempo()
        Await Task.Delay(10)

        Dim s As String = "Tiempo terminado. Espere..."
        App.Toast(s)
        'Implementar log
    End Sub


    Public Async Sub CapturaUltimoDato()
        Dim nodos = Me.Nodes
        Await Task.Delay(50)

        For i = 0 To nodos.Count - 1
            model.modulos(model.currentModulo).nodos(i).corriente.corte = model.modulos(model.currentModulo).nodos(i).corriente.samples.Count - 13
            nodos(i).corriente.valueshot = nodos(i).corriente.value
        Next

        model.tension.corte = model.tension.samples.Count - 13
        model.tension.valueshot = model.tension.value


        For i = 0 To model.sensors.Count - 1
            model.sensors(i).temperatura.valueshot = model.sensors(i).temperatura.value
            model.sensors(i).humedad.valueshot = model.sensors(i).humedad.value
        Next

        Main.Notify.Show($"Tiempo terminado.", App.AlertType.Success)
    End Sub


    'Finialización del ensayo
    '==========================================================================

    Public Async Sub FinalizacionGuantes()
        Main.Notify.Show($"Finalización del ensayo de guantes", App.AlertType.Success)

        Dim na As New List(Of Integer)
        Dim nb As New List(Of Integer)
        Dim m As Integer = -1
        Dim nodos = Me.Nodes
        Dim codigoDeEnsayos = New List(Of String)
        Dim elementosFalladosA = New List(Of Boolean)
        Dim elementosFalladosB = New List(Of Boolean)

        'Obtiene los últimos 5 datos de temperatura de la BD
        Dim sm = New SensorModel
        Dim tb = sm.ReadLast(10)
        Dim ln = tb.Rows.Count - 1
        For i = 0 To ln
            model.sensors(0).temperatura.samples.Add(tb.Rows(i).Item("temperatura1"))
            model.sensors(0).humedad.samples.Add(tb.Rows(i).Item("humedad1"))
            model.sensors(1).temperatura.samples.Add(tb.Rows(i).Item("temperatura2"))
            model.sensors(1).humedad.samples.Add(tb.Rows(i).Item("humedad2"))
        Next

        'Verificar que no hayan ocurrido sobrecorrientes
        If Me.ExisteSobrecorriente() = True Then
            'If model.modulos(model.currentModulo).overCurrentNodos() = True Then

            'Else

            'End If

            Dim count As Integer = 0

            For i = 0 To nodos.Count - 1
                Dim nodo = nodos(i)

                If nodo.hasEpp = False Then
                    count = count + 1
                End If
            Next

            If count <> nodos.Count Then Return
        End If

        'Mostrar ventanas de resultados según asociación de EPPs a nodos
        For i = 0 To nodos.Count - 1
            If i = m Then Continue For

            If nodos(i).isBusy = True Then
                Dim codigoA As String = nodos(i).ensayoGuantes.elementoCodigo

                For j = (i + 1) To nodos.Count - 1

                    If nodos(j).isBusy = True Then
                        Dim codigoB As String = nodos(j).ensayoGuantes.elementoCodigo


                        If codigoA = codigoB Then
                            m = j


                            'Abrir ventana de resultados
                            Dim a = i
                            Dim b = j
                            'Dim resultado = New EnsayoResultadoView(a, b, model.modulos(model.currentModulo).nodosEnSobreCorriente(a), model.modulos(model.currentModulo).nodosEnSobreCorriente(b))
                            'resultado.ShowDialog()


                            Main.UpdateView(Main.Content.Elementos)
                            Main.UpdateView(Main.Content.Ensayos)
                            Main.UpdateView(Main.Content.Informes)


                            codigoDeEnsayos.Add(nodos(a).ensayoGuantes.codigo)
                            elementosFalladosA.Add(model.modulos(model.currentModulo).nodosEnSobreCorriente(a))
                            elementosFalladosB.Add(model.modulos(model.currentModulo).nodosEnSobreCorriente(b))


                            Await Task.Delay(1000)
                            na.Add(a)
                            nb.Add(b)
                            MemoryManager.Flush()

                        End If
                    End If
                Next

            End If
        Next

        'Visualización de informes
        If codigoDeEnsayos.Count Then
            For i = 0 To codigoDeEnsayos.Count - 1
                Dim codigo = codigoDeEnsayos(i)

                'Dim html = New EnsayoInformeView(codigo, True)
                'html.elementoFalladoA = elementosFalladosA(i)
                'html.elementoFalladoB = elementosFalladosB(i)
                'html.ShowDialog()

                Await Task.Delay(300)
            Next
        End If


        If m = -1 Then
            'Si no se han asignado EPPs a los nodos imprime este mensaje
            App.Toast("No se encontró ningún elemento asociado a algún nodo. Para generar el informe de ensayo, vaya a la tabla de ensayos y genere un ensayo para que seleccione los nodos de los elementos que se van a ensayar.")

        Else
            'Si el ensayo ha finalizado completamente 
            'Hace un retardo de 1000 ms mientras se están despliegando las ventanas de visualización de informes de ensayos
            Await Task.Delay(1000)

            'Imprime un mensaje final
            App.Toast("El ensayo ha terminado satisfactoriamente")

            'Vuelve a crear la clase Hanco para que
            'un nuevo ensayo pueda ser inicializado
            Await Me.ResetDespuesDeFinalizarEnsayo()
        End If


        'Este reinicio fuciona para continuar con el ensayo actual.
        'Por ejemplo, después de una sobrecorriente el estado de
        'algunas variables deben permanecer iguales
        Me.Reset()
    End Sub

    Public Async Sub FinalizacionMantas()
        Main.Notify.Show($"Finalización del ensayo de mantas", App.AlertType.Success)

        Dim na As New List(Of Integer)
        Dim nb As New List(Of Integer)
        Dim nodos = Me.Nodes
        Dim codigoDeEnsayos = New List(Of String)
        Dim elementosFalladosA = New List(Of Boolean)
        Dim elementosFalladosB = New List(Of Boolean)

        'Obtiene los últimos 5 datos de temperatura de la BD
        Dim sm = New SensorModel
        Dim tb = sm.ReadLast(10)
        Dim ln = tb.Rows.Count - 1
        For i = 0 To ln
            model.sensors(0).temperatura.samples.Add(tb.Rows(i).Item("temperatura1"))
            model.sensors(0).humedad.samples.Add(tb.Rows(i).Item("humedad1"))
            model.sensors(1).temperatura.samples.Add(tb.Rows(i).Item("temperatura2"))
            model.sensors(1).humedad.samples.Add(tb.Rows(i).Item("humedad2"))
        Next

        'Verificar que no hayan ocurrido sobrecorrientes
        If Me.ExisteSobrecorriente() = True Then
            'If model.modulos(model.currentModulo).overCurrentNodos() = True Then

            'Else

            'End If

            Dim count As Integer = 0

            For i = 0 To nodos.Count - 1
                Dim nodo = nodos(i)

                If nodo.hasEpp = False Then
                    count = count + 1
                End If
            Next

            If count <> nodos.Count Then Return
        End If

        'Mostrar ventanas de resultados según asociación de EPPs a nodos
        For i = 0 To nodos.Count - 1

            If nodos(i).isBusy = True Then
                Dim codigoA As String = nodos(i).ensayoMantas.elementoCodigo


                'Abrir ventana de resultados
                Dim a = i
                'Dim resultado = New EnsayoResultadoView(a, -1, model.modulos(model.currentModulo).nodosEnSobreCorriente(a), False)
                'resultado.ShowDialog()

                Main.UpdateView(Main.Content.Elementos)
                Main.UpdateView(Main.Content.Ensayos)
                Main.UpdateView(Main.Content.Informes)


                codigoDeEnsayos.Add(nodos(a).ensayoMantas.codigo)
                elementosFalladosA.Add(model.modulos(model.currentModulo).nodosEnSobreCorriente(a))



                na.Add(a)
                MemoryManager.Flush()
                Await Task.Delay(1000)

            End If
        Next

        'Visualización de informes
        If codigoDeEnsayos.Count Then
            For i = 0 To codigoDeEnsayos.Count - 1
                Dim codigo = codigoDeEnsayos(i)
                App.Toast(codigo)

                'Dim html = New EnsayoInformeView(codigo, True)
                'html.elementoFalladoA = elementosFalladosA(i)
                'html.elementoFalladoB = False
                'html.ShowDialog()

                Await Task.Delay(300)
            Next
        End If


        'Si el ensayo ha finalizado completamente 
        'Hace un retardo de 1000 ms mientras se están despliegando las ventanas de visualización de informes de ensayos
        Await Task.Delay(1000)

        'Imprime un mensaje final
        App.Toast("El ensayo ha terminado satisfactoriamente")

        'Vuelve a crear la clase Hanco para que
        'un nuevo ensayo pueda ser inicializado
        Await Me.ResetDespuesDeFinalizarEnsayo()


        'Este reinicio fuciona para continuar con el ensayo actual.
        'Por ejemplo, después de una sobrecorriente el estado de
        'algunas variables deben permanecer iguales
        Me.Reset()
    End Sub

    Public Async Sub FinalizacionBotas()
        Main.Notify.Show($"Finalización del ensayo de botas", App.AlertType.Success)

        Dim na As New List(Of Integer)
        Dim nb As New List(Of Integer)
        Dim m As Integer = -1
        Dim nodos = Me.Nodes
        Dim codigoDeEnsayos = New List(Of String)
        Dim elementosFalladosA = New List(Of Boolean)
        Dim elementosFalladosB = New List(Of Boolean)

        'Obtiene los últimos 5 datos de temperatura de la BD
        Dim sm = New SensorModel
        Dim tb = sm.ReadLast(10)
        Dim ln = tb.Rows.Count - 1
        For i = 0 To ln
            model.sensors(0).temperatura.samples.Add(tb.Rows(i).Item("temperatura1"))
            model.sensors(0).humedad.samples.Add(tb.Rows(i).Item("humedad1"))
            model.sensors(1).temperatura.samples.Add(tb.Rows(i).Item("temperatura2"))
            model.sensors(1).humedad.samples.Add(tb.Rows(i).Item("humedad2"))
        Next

        'Verificar que no hayan ocurrido sobrecorrientes
        If Me.ExisteSobrecorriente() = True Then
            'If model.modulos(model.currentModulo).overCurrentNodos() = True Then

            'Else

            'End If

            Dim count As Integer = 0

            For i = 0 To nodos.Count - 1
                Dim nodo = nodos(i)

                If nodo.hasEpp = False Then
                    count = count + 1
                End If
            Next

            If count <> nodos.Count Then Return
        End If

        'Mostrar ventanas de resultados según asociación de EPPs a nodos
        For i = 0 To nodos.Count - 1
            If i = m Then Continue For

            If nodos(i).isBusy = True Then
                Dim codigoA As String = nodos(i).ensayoBotas.elementoCodigo

                For j = (i + 1) To nodos.Count - 1

                    If nodos(j).isBusy = True Then
                        Dim codigoB As String = nodos(j).ensayoBotas.elementoCodigo


                        If codigoA = codigoB Then
                            m = j


                            'Abrir ventana de resultados
                            Dim a = i
                            Dim b = j
                            'Dim resultado = New EnsayoResultadoView(a, b, model.modulos(model.currentModulo).nodosEnSobreCorriente(a), model.modulos(model.currentModulo).nodosEnSobreCorriente(b))
                            'resultado.ShowDialog()


                            Main.UpdateView(Main.Content.Elementos)
                            Main.UpdateView(Main.Content.Ensayos)
                            Main.UpdateView(Main.Content.Informes)


                            codigoDeEnsayos.Add(nodos(a).ensayoBotas.codigo)
                            elementosFalladosA.Add(model.modulos(model.currentModulo).nodosEnSobreCorriente(a))
                            elementosFalladosB.Add(model.modulos(model.currentModulo).nodosEnSobreCorriente(b))


                            Await Task.Delay(1000)
                            na.Add(a)
                            nb.Add(b)
                            MemoryManager.Flush()

                        End If
                    End If
                Next

            End If
        Next

        'Visualización de informes
        If codigoDeEnsayos.Count Then
            For i = 0 To codigoDeEnsayos.Count - 1
                Dim codigo = codigoDeEnsayos(i)

                'Dim html = New EnsayoInformeView(codigo, True)
                'html.elementoFalladoA = elementosFalladosA(i)
                'html.elementoFalladoB = elementosFalladosB(i)
                'html.ShowDialog()

                Await Task.Delay(300)
            Next
        End If


        If m = -1 Then
            'Si no se han asignado EPPs a los nodos imprime este mensaje
            App.Toast("No se encontró ningún elemento asociado a algún nodo. Para generar el informe de ensayo, vaya a la tabla de ensayos y genere un ensayo para que seleccione los nodos de los elementos que se van a ensayar.")

        Else
            'Si el ensayo ha finalizado completamente 
            'Hace un retardo de 1000 ms mientras se están despliegando las ventanas de visualización de informes de ensayos
            Await Task.Delay(1000)

            'Imprime un mensaje final
            App.Toast("El ensayo ha terminado satisfactoriamente")

            'Vuelve a crear la clase Hanco para que
            'un nuevo ensayo pueda ser inicializado
            Await Me.ResetDespuesDeFinalizarEnsayo()
        End If


        'Este reinicio fuciona para continuar con el ensayo actual.
        'Por ejemplo, después de una sobrecorriente el estado de
        'algunas variables deben permanecer iguales
        Me.Reset()
    End Sub

    Public Async Sub FinalizacionCobertores()
        Main.Notify.Show($"Finalización del ensayo de cobertores", App.AlertType.Success)

        Dim na As New List(Of Integer)
        Dim nb As New List(Of Integer)
        Dim m As Integer = -1
        Dim nodos = Me.Nodes
        Dim codigoDeEnsayos = New List(Of String)
        Dim elementosFalladosA = New List(Of Boolean)
        Dim elementosFalladosB = New List(Of Boolean)

        'Obtiene los últimos 5 datos de temperatura de la BD
        Dim sm = New SensorModel
        Dim tb = sm.ReadLast(10)
        Dim ln = tb.Rows.Count - 1
        For i = 0 To ln
            model.sensors(0).temperatura.samples.Add(tb.Rows(i).Item("temperatura1"))
            model.sensors(0).humedad.samples.Add(tb.Rows(i).Item("humedad1"))
            model.sensors(1).temperatura.samples.Add(tb.Rows(i).Item("temperatura2"))
            model.sensors(1).humedad.samples.Add(tb.Rows(i).Item("humedad2"))
        Next

        'Verificar que no hayan ocurrido sobrecorrientes
        If Me.ExisteSobrecorriente() = True Then
            'If model.modulos(model.currentModulo).overCurrentNodos() = True Then

            'Else

            'End If

            Dim count As Integer = 0

            For i = 0 To nodos.Count - 1
                Dim nodo = nodos(i)

                If nodo.hasEpp = False Then
                    count = count + 1
                End If
            Next

            If count <> nodos.Count Then Return
        End If

        'Mostrar ventanas de resultados según asociación de EPPs a nodos
        For i = 0 To nodos.Count - 1
            If i = m Then Continue For

            If nodos(i).isBusy = True Then
                Dim codigoA As String = nodos(i).ensayoCobertores.elementoCodigo

                For j = (i + 1) To nodos.Count - 1

                    If nodos(j).isBusy = True Then
                        Dim codigoB As String = nodos(j).ensayoCobertores.elementoCodigo


                        If codigoA = codigoB Then
                            m = j


                            'Abrir ventana de resultados
                            Dim a = i
                            Dim b = j
                            'Dim resultado = New EnsayoResultadoView(a, b, model.modulos(model.currentModulo).nodosEnSobreCorriente(a), model.modulos(model.currentModulo).nodosEnSobreCorriente(b))
                            'resultado.ShowDialog()


                            Main.UpdateView(Main.Content.Elementos)
                            Main.UpdateView(Main.Content.Ensayos)
                            Main.UpdateView(Main.Content.Informes)


                            codigoDeEnsayos.Add(nodos(a).ensayoCobertores.codigo)
                            elementosFalladosA.Add(model.modulos(model.currentModulo).nodosEnSobreCorriente(a))
                            elementosFalladosB.Add(model.modulos(model.currentModulo).nodosEnSobreCorriente(b))


                            Await Task.Delay(1000)
                            na.Add(a)
                            nb.Add(b)
                            MemoryManager.Flush()

                        End If
                    End If
                Next

            End If
        Next

        'Visualización de informes
        If codigoDeEnsayos.Count Then
            For i = 0 To codigoDeEnsayos.Count - 1
                Dim codigo = codigoDeEnsayos(i)

                'Dim html = New EnsayoInformeView(codigo, True)
                'html.elementoFalladoA = elementosFalladosA(i)
                'html.elementoFalladoB = elementosFalladosB(i)
                'html.ShowDialog()

                Await Task.Delay(300)
            Next
        End If


        If m = -1 Then
            'Si no se han asignado EPPs a los nodos imprime este mensaje
            App.Toast("No se encontró ningún elemento asociado a algún nodo. Para generar el informe de ensayo, vaya a la tabla de ensayos y genere un ensayo para que seleccione los nodos de los elementos que se van a ensayar.")

        Else
            'Si el ensayo ha finalizado completamente 
            'Hace un retardo de 1000 ms mientras se están despliegando las ventanas de visualización de informes de ensayos
            Await Task.Delay(1000)

            'Imprime un mensaje final
            App.Toast("El ensayo ha terminado satisfactoriamente")

            'Vuelve a crear la clase Hanco para que
            'un nuevo ensayo pueda ser inicializado
            Await Me.ResetDespuesDeFinalizarEnsayo()
        End If


        'Este reinicio fuciona para continuar con el ensayo actual.
        'Por ejemplo, después de una sobrecorriente el estado de
        'algunas variables deben permanecer iguales
        Me.Reset()
    End Sub





    Private Function ExisteSobrecorriente() As Boolean
        Dim nodos = Me.Nodes

        For i = 0 To nodos.Count - 1
            Dim nodo = nodos(i)


            If nodo.isOverCurrent = True Then
                nodo.hasEpp = False
                model.isRunning = False
                view.Evento = model.event
                view.IsRunning = model.isRunning
                model.modulos(model.currentModulo).nodosEnSobreCorriente(i) = True

                Return True
            End If
        Next
        Return False
    End Function


#End Region



End Class
