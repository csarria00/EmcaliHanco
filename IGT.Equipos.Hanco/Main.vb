Imports System.IO
Imports System.Runtime.Serialization.Formatters.Binary
Imports System.Text
Imports System.Threading
Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.HancoDomain
Imports IGT.Equipos.Hanco.HancoSimulator
Imports Microsoft.Office.Core
Imports Microsoft.VisualBasic.ApplicationServices

Public Class Main
    Public Enum Content
        None = -1
        Hanco
        ChartCorrientes
        Empresas
        Personas
        Elementos
        Solicitudes
        Ensayos
        Informes
        Sensores
        Usuarios
        Normas
        Routes
        Consultas
        Length
    End Enum

    Public contents As List(Of Form)
    Public currentContent As Main.Content = Main.Content.None

    Private _usbController As SiUSBController
    Private _dataProcessor As HancoDataProcessor
    Private _currentOperationMode As HancoModel.ModoOperacion = HancoModel.ModoOperacion.Local

    ' Simulación
    Private _hancoSimulator As HancoSimulator = Nothing
    Private _isSimulating As Boolean = False
    Private _simConnected As Boolean = False

    Sub New()
        InitializeComponent()
        MainInit()
    End Sub

    Private Sub Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RoutesInit()
        ContentInit()

        BtnPlots.PerformClick()
        BtnMain.PerformClick()

        PermissionsInit()
        DataProcessorInit()
        UsbControllerInit()
    End Sub

    Private Sub Main_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            ' Si hay un ensayo en curso, preguntar y detener antes de cerrar
            If HancoModel.Instance IsNot Nothing AndAlso HancoModel.Instance.isRunning Then
                Dim pregunta As String = "Hay un ensayo en curso. ¿Desea detenerlo y salir de la aplicación?"
                Dim resp = MessageBox.Show(pregunta, "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If resp <> DialogResult.Yes Then
                    e.Cancel = True
                    Return
                End If

                ' Intentar enviar STOP al dispositivo (simulado o real)
                Try
                    Dim stopBuffer() As Byte = {&HAC, &H50, &H53, &H2, &H0, &H0, &H0, &HFE}
                    DeviceSend(stopBuffer)
                Catch ex As Exception
                    Debug.WriteLine("Main_FormClosing: error enviando STOP: " & ex.Message)
                End Try

                ' Asegurar estado local y actualizar UI
                Try
                    HancoModel.Instance.isRunning = False
                    ResetInitButton()
                    UpdateOperationStatus("Prueba detenida")
                    LbStatusDevice.Text = "ENSAYO DETENIDO"
                    LbStatusDevice.BackColor = Color.DarkRed
                Catch
                End Try
            End If

            ' Detener y liberar simulador si existe
            Try
                If _hancoSimulator IsNot Nothing Then
                    _hancoSimulator.Stop()
                    _hancoSimulator.Dispose()
                    _hancoSimulator = Nothing
                End If
            Catch
            End Try

        Catch ex As Exception
            Debug.WriteLine("Main_FormClosing error: " & ex.Message)
        End Try
    End Sub


    Private Sub Main_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Try
            If SessionManager.IsLoggedIn Then
                Logger.Instance.Write($"Aplicación cerrada - Usuario: {SessionManager.CurrentSession.Username}", LogModel.LogType.Sesion)
            Else
                Logger.Instance.Write("Aplicación cerrada sin sesión activa", LogModel.LogType.Sesion)
            End If
        Catch ex As Exception
            ' Log silencioso para evitar bucles en el cierre
            Debug.WriteLine($"Error al registrar cierre: {ex.Message}")
        Finally
            Application.Exit()
        End Try
    End Sub

    Private Sub MainInit()
        Try
            If Not SessionManager.IsLoggedIn Then
                MessageBox.Show("No hay sesión activa. Redirigiendo al login...")
                Me.Close()
                Return
            End If

            Logger.Instance.Write($"{SessionManager.CurrentSession.PersonaCodigo}{vbTab}Inicio de sesión", LogModel.LogType.Sesion)
            Me.Text = App.Title
            Me.lblUsername.Text = $"{SessionManager.CurrentSession.NombreCompeto}{vbNewLine}{SessionManager.CurrentSession.Descripcion}"
        Catch ex As Exception
            MessageBox.Show($"Error inicializando aplicación: {ex.Message}")
            Me.Close()
        End Try
    End Sub

    Private Sub RoutesInit()
        If Not Routes.Instance.ValidateTemplates() Then
            MessageBox.Show("Algunas plantillas no existen. Por favor configure las rutas.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        Routes.Instance.EnsureFoldersExist()
    End Sub

    Private Sub ContentInit()
        If contents Is Nothing Then
            contents = New List(Of Form)
            contents.Add(New HancoContentView)
            contents.Add(New ChartContentView)
            contents.Add(New EmpresasContentView)
            contents.Add(New PersonasContentView)
            contents.Add(New EPPContentView)
            contents.Add(New SolicitudesContentView)
            contents.Add(New EnsayosContentView)
            contents.Add(New InformesContentView)
            contents.Add(New SensoresContentView)
            contents.Add(New UsuariosContentView)
            contents.Add(New NormasContentView)
            contents.Add(New RoutesView)
            contents.Add(New ConsultasContentView)
        End If
    End Sub

    Private Sub PermissionsInit()
        If Not SessionManager.IsLoggedIn Then Return
        Dim profileId = SessionManager.CurrentSession.ProfileId
    End Sub

    Private Sub DataProcessorInit()
        Dim hancoContent = DirectCast(contents(Content.Hanco), HancoContentView)
        Dim chartContent = DirectCast(contents(Content.ChartCorrientes), ChartContentView)
        _dataProcessor = New HancoDataProcessor(hancoContent, chartContent)

        ' INICIALIZAR GRÁFICO DE TEMPERATURA/HUMEDAD CON DATOS HISTÓRICOS
        InicializarGraficoTempHum()
    End Sub

    Private Sub InicializarGraficoTempHum()
        Try
            ' Obtener últimos 10 registros de sensores
            Dim datosSensores = SensoresModel.ObtenerUltimos10Registros()

            If datosSensores.Rows.Count > 0 Then
                ' Obtener referencia al chart content view
                Dim chartContent = DirectCast(contents(Content.ChartCorrientes), ChartContentView)

                ' Procesar cada registro en orden cronológico (más antiguo primero)
                For i As Integer = datosSensores.Rows.Count - 1 To 0 Step -1
                    Dim row = datosSensores.Rows(i)

                    ' Obtener valores de temperatura y humedad
                    Dim temp1 As Single = If(row("temperatura1") Is DBNull.Value, 0.0F, Convert.ToSingle(row("temperatura1")))
                    Dim hum1 As Single = If(row("humedad1") Is DBNull.Value, 0.0F, Convert.ToSingle(row("humedad1")))
                    Dim temp2 As Single = If(row("temperatura2") Is DBNull.Value, 0.0F, Convert.ToSingle(row("temperatura2")))
                    Dim hum2 As Single = If(row("humedad2") Is DBNull.Value, 0.0F, Convert.ToSingle(row("humedad2")))
                    Dim fecha As DateTime = If(row("fcreated") Is DBNull.Value, DateTime.Now, Convert.ToDateTime(row("fcreated")))

                    ' Solo procesar si hay valores válidos
                    If temp1 <> 0.0F OrElse hum1 <> 0.0F OrElse temp2 <> 0.0F OrElse hum2 <> 0.0F Then
                        ' Actualizar el gráfico con datos históricos
                        chartContent.UpdateTemperatureHumidityHistorical(temp1, hum1, temp2, hum2, fecha)
                    End If
                Next

                Logger.Instance.Write("Gráfico de temperatura/humedad inicializado con datos históricos", LogModel.LogType.Info)
            Else
                Logger.Instance.Write("No se encontraron datos históricos de sensores para inicializar el gráfico", LogModel.LogType.Info)
            End If

        Catch ex As Exception
            Logger.Instance.Write($"Error inicializando gráfico de temperatura/humedad: {ex.Message}", LogModel.LogType.Error)
        End Try
    End Sub

#Region "USB Controller"
    Private Sub UsbControllerInit()
        _usbController = New SiUSBController()
        AddHandler _usbController.DataReceived, AddressOf USB_DataReceived
        AddHandler _usbController.StatusChanged, AddressOf USB_StatusChanged
        AddHandler _usbController.ErrorOccurred, AddressOf USB_ErrorOccurred
    End Sub

    Private Sub USB_DataReceived(buffer() As Byte)
        DecodeRxData(buffer)
    End Sub

    Private Sub USB_StatusChanged(message As String)
        If InvokeRequired Then
            Invoke(Sub() USB_StatusChanged(message))
            Return
        End If
        StatusLabel.Text = message
    End Sub

    Private Sub USB_ErrorOccurred(message As String)
        If InvokeRequired Then
            Invoke(Sub() USB_ErrorOccurred(message))
            Return
        End If
        MessageBox.Show(message, "Error USB", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub
#End Region

#Region "Helpers device routing"
    ' Enruta el buffer al dispositivo real (USB) o al simulador (si está activo).
    Private Function DeviceSend(buffer() As Byte) As Boolean
        Try
            If _isSimulating AndAlso _hancoSimulator IsNot Nothing Then
                ' Pasar el comando al simulador para que lo procese
                Try
                    _hancoSimulator.ProcessCommand(buffer)
                    Return True
                Catch ex As Exception
                    Debug.WriteLine("DeviceSend (sim): " & ex.Message)
                    Return False
                End Try
            Else
                If _usbController IsNot Nothing Then
                    Return _usbController.Send(buffer)
                End If
                Return False
            End If
        Catch ex As Exception
            Debug.WriteLine("DeviceSend error: " & ex.Message)
            Return False
        End Try
    End Function
#End Region

#Region "Navbar Controls"
    Private Sub BtnConn_Click(sender As Object, e As EventArgs) Handles BtnConn.Click
        Try
            If _isSimulating Then
                ' Toggle conexión simulada: al conectar inicializamos el dispositivo simulado (sin arrancar ensayo)
                _simConnected = Not _simConnected
                If _simConnected Then
                    ' Crear simulador si no existe
                    If _hancoSimulator Is Nothing Then
                        _hancoSimulator = New HancoSimulator(Me)
                    End If
                    ' Inicializar dispositivo simulado (envía READY/MODULE/STATUS)
                    Try
                        _hancoSimulator.InitializeDevice()
                    Catch
                    End Try
                    UpdateConnectionStatus(True)
                    BtnConn.Text = "Desconectar"
                    BtnConn.BackColor = Color.LightGreen
                Else
                    ' Desconectar simulador (detener cualquier rampa si está corriendo)
                    Try
                        _hancoSimulator?.[Stop]()
                    Catch
                    End Try
                    UpdateConnectionStatus(False)
                    BtnConn.Text = "Conectar"
                    BtnConn.BackColor = SystemColors.Control
                End If
                Return
            End If

            ' Modo real: comportamiento previo
            If _usbController.IsConnected Then
                Dim commandBuffer() As Byte
                If _currentOperationMode = HancoModel.ModoOperacion.Remote Then
                    commandBuffer = {&H50, &H51, &H1, &H0, &H0, &H0, &H0, &HFE}
                    _currentOperationMode = HancoModel.ModoOperacion.Local
                    HancoModel.Instance.modo = HancoModel.ModoOperacion.Local
                    UpdateOperationModeDisplay()
                End If

                If _usbController.Disconnect() Then
                    UpdateConnectionStatus(False)
                    ResetInitButton()
                    BtnConn.Text = "Conectar"
                    BtnConn.BackColor = SystemColors.Control
                End If
            Else
                If _usbController.Connect() Then
                    UpdateConnectionStatus(True)
                    BtnConn.Text = "Desconectar"
                    BtnConn.BackColor = Color.LightGreen
                End If
            End If
        Catch ex As Exception
            MessageBox.Show($"Error en conexión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnMode_Click(sender As Object, e As EventArgs) Handles BtnMode.Click
        Try
            ' En modo simulación usar DeviceSend; en real también
            Dim commandBuffer() As Byte
            If _currentOperationMode = HancoModel.ModoOperacion.Local Then
                commandBuffer = {&H50, &H51, &H2, &H0, &H0, &H0, &H0, &HFE}
                _currentOperationMode = HancoModel.ModoOperacion.Remote
                HancoModel.Instance.modo = HancoModel.ModoOperacion.Remote
            Else
                commandBuffer = {&H50, &H51, &H1, &H0, &H0, &H0, &H0, &HFE}
                _currentOperationMode = HancoModel.ModoOperacion.Local
                HancoModel.Instance.modo = HancoModel.ModoOperacion.Local
            End If

            If DeviceSend(commandBuffer) Then
                Dim hexString = BitConverter.ToString(commandBuffer).Replace("-", " ")
                RichTextBox1.AppendText($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}: {hexString}{Environment.NewLine}")
            End If
        Catch ex As Exception
            MessageBox.Show($"Error cambiando modo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnInit_Click(sender As Object, e As EventArgs) Handles BtnInit.Click
        Try
            ' Validar conexión (real o simulada)
            If Not _usbController.IsConnected AndAlso Not (_isSimulating AndAlso _simConnected) Then
                MessageBox.Show("No hay conexión con el equipo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Si ya está corriendo -> Detener
            If HancoModel.Instance.isRunning Then
                Dim stopBuffer() As Byte = {&HAC, &H50, &H53, &H2, &H0, &H0, &H0, &HFE}
                If DeviceSend(stopBuffer) Then
                    Dim hexString = BitConverter.ToString(stopBuffer).Replace("-", " ")
                    RichTextBox1.AppendText($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}: {hexString}{Environment.NewLine}")
                    HancoModel.Instance.isRunning = False
                    ResetInitButton()
                    UpdateOperationStatus("Prueba detenida")
                    LbStatusDevice.Text = "ENSAYO DETENIDO"
                    LbStatusDevice.BackColor = Color.DarkRed
                Else
                    MessageBox.Show("No se pudo enviar comando STOP al equipo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

                Return
            End If

            ' No está corriendo -> intentar iniciar
            ' Comprobar que el modo de operación es REMOTO
            If HancoModel.Instance.modo <> HancoModel.ModoOperacion.Remote Then
                MessageBox.Show("El equipo debe estar en MODO REMOTO para iniciar el ensayo. Cambia el modo y vuelve a intentar.", "Modo no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim hancoContent = DirectCast(contents(Content.Hanco), HancoContentView)
            Dim tensionTarget As Single = CSng(hancoContent.NUDTensionTarget.Value)
            Dim corrienteTarget As Single = CSng(hancoContent.NUDCorrienteTarget.Value)
            Dim tempoTarget As Integer = CInt(hancoContent.NUDTiempoTarget.Value)

            ' VALIDACIÓN GENERAL: no permitir configuración/inicio si tensión < 1.0 kV
            If tensionTarget < 1.0F Then
                MessageBox.Show("La tensión objetivo debe ser >= 1.0 kV. Ajusta la tensión antes de iniciar.", "Tensión no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Actualizar configuración en el procesador (tanto sim como real)
            _dataProcessor.ActualizarConfiguracion(corrienteTarget, tensionTarget, tempoTarget)
            _dataProcessor.ResetOnRestart()

            ' Construir y enviar START
            Dim startInt As Integer = CInt(tensionTarget * 10)
            Dim startBuffer() As Byte = {&H50, &H53, &H1, &H0,
                                       CByte((startInt >> 8) And &HFF),
                                       CByte(startInt And &HFF),
                                       &H0, &HFE}

            If DeviceSend(startBuffer) Then
                Dim hexString = BitConverter.ToString(startBuffer).Replace("-", " ")
                RichTextBox1.AppendText($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}: {hexString}{Environment.NewLine}")

                ' Registrar inicio de ensayo (tiempo de inicio de rampa)
                HancoSamplesStore.Start(DateTime.Now)

                ' Rellenar gráfico Temp/Hum con últimos 30 registros (no borrar históricos)
                Try
                    Dim chartContent = DirectCast(contents(Content.ChartCorrientes), ChartContentView)
                    If chartContent IsNot Nothing Then
                        chartContent.InitializeTempHumFromDb(30)
                    End If
                Catch
                End Try

                ' Sólo marcar como en ejecución si el envío fue exitoso
                HancoModel.Instance.isRunning = True
                BtnInit.Text = "Detener"
                BtnInit.BackColor = Color.LightCoral
                UpdateOperationStatus("Prueba en curso")
                LbStatusDevice.Text = "ENSAYO EN CURSO"
                LbStatusDevice.BackColor = Color.Green
            Else
                MessageBox.Show("No se pudo enviar comando START al equipo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show($"Error iniciando/deteniendo prueba: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnStop_Click(sender As Object, e As EventArgs) Handles BtnStop.Click
        Try
            If Not _usbController.IsConnected AndAlso Not (_isSimulating AndAlso _simConnected) Then
                MessageBox.Show("No hay conexión con el equipo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim stopBuffer() As Byte = {&HAC, &H50, &H53, &H2, &H0, &H0, &H0, &HFE}
            If DeviceSend(stopBuffer) Then
                Dim hexString = BitConverter.ToString(stopBuffer).Replace("-", " ")
                RichTextBox1.AppendText($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}: {hexString}{Environment.NewLine}")
                HancoModel.Instance.isRunning = False
                ResetInitButton()
                UpdateOperationStatus("Emergencia - Detenido")
                LbStatusDevice.Text = "ENSAYO DETENIDO"
                LbStatusDevice.BackColor = Color.DarkRed
            End If
        Catch ex As Exception
            MessageBox.Show($"Error en parada de emergencia: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ResetInitButton()
        If InvokeRequired Then
            Invoke(Sub() ResetInitButton())
            Return
        End If
        BtnInit.Text = "Iniciar"
        BtnInit.BackColor = SystemColors.Control
        If _isSimulating Then
            BtnInit.Enabled = _simConnected
        Else
            BtnInit.Enabled = (_usbController IsNot Nothing AndAlso _usbController.IsConnected)
        End If
    End Sub

#End Region

#Region "Status Updates"
    Public Sub UpdateConnectionStatus(connected As Boolean)
        If InvokeRequired Then
            Invoke(Sub() UpdateConnectionStatus(connected))
            Return
        End If

        BtnConn.Text = If(connected, "Desconectar", "Conectar")
        BtnConn.BackColor = If(connected, Color.LightGreen, SystemColors.Control)
        BtnMode.Enabled = connected
        BtnInit.Enabled = connected
        BtnStop.Enabled = connected

        LbStatusConn.Text = If(connected, "CONEXIÓN: ON", "CONEXIÓN: OFF")
        LbStatusConn.BackColor = If(connected, Color.Green, Color.DarkRed)

        HancoModel.Instance.isOn = connected
    End Sub

    Public Sub UpdateOperationStatus(statusText As String)
        If InvokeRequired Then
            Invoke(Sub() UpdateOperationStatus(statusText))
            Return
        End If

        LbStatusOperation.Text = $"MODO: {statusText}"

        Select Case statusText.ToUpper()
            Case "RAMPA SUBIDA", "FASE ESTABLE", "RAMPA BAJADA", "COMPLETADO"
                LbStatusOperation.BackColor = Color.Green
                LbStatusOperation.ForeColor = Color.White
            Case Else
                LbStatusOperation.BackColor = SystemColors.Control
                LbStatusOperation.ForeColor = SystemColors.ControlText
        End Select
    End Sub

    ' Inserta este método dentro de la clase Main (sección "Status Updates") si no existe.
    Public Sub UpdateOperationModeDisplay()
        Try
            If _currentOperationMode = HancoModel.ModoOperacion.Remote Then
                BtnMode.Text = "Modo Remoto"
                BtnMode.BackColor = Color.LightBlue
                LbStatusOperation.Text = "MODO: REMOTO"
                LbStatusOperation.BackColor = Color.Green
            Else
                BtnMode.Text = "Modo Local"
                BtnMode.BackColor = Color.LightYellow
                LbStatusOperation.Text = "MODO: LOCAL"
                LbStatusOperation.BackColor = Color.DarkRed
            End If
        Catch
        End Try
    End Sub

#End Region

#Region "USB Data Processing"
    Friend Sub DecodeRxData(buffer() As Byte)
        If buffer Is Nothing OrElse buffer.Length < 24 Then
            Debug.WriteLine("Buffer nulo o muy corto")
            Return
        End If

        If RichTextBox1.InvokeRequired Then
            RichTextBox1.Invoke(Sub()
                                    Dim hexString As String = BitConverter.ToString(buffer).Replace("-", " ")
                                    RichTextBox1.AppendText($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}: {hexString}{vbNewLine}")

                                    Try
                                        _dataProcessor.ProcessData(buffer)
                                    Catch ex As Exception
                                        Debug.WriteLine($"Error en ProcessData: {ex.Message}")
                                    End Try
                                End Sub)
        Else
            Dim hexString As String = BitConverter.ToString(buffer).Replace("-", " ")
            RichTextBox1.AppendText($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}: {hexString}{vbNewLine}")

            Try
                _dataProcessor.ProcessData(buffer)
            Catch ex As Exception
                Debug.WriteLine($"Error en ProcessData: {ex.Message}")
            End Try
        End If
    End Sub

#End Region

#Region "UI Updates"
    Friend Sub ActualizarInfoNodos()
        If Me.InvokeRequired Then
            Me.Invoke(Sub() ActualizarInfoNodos())
            Return
        End If

        Try
            Dim hancoContent = DirectCast(contents(Content.Hanco), HancoContentView)
            If hancoContent IsNot Nothing Then
                For i As Integer = 0 To 7
                    Dim label As Label = Nothing
                    Dim labelAlt As Label = Nothing

                    ' Mapear nodo físicos...


                    Select Case i
                        Case 0 : label = hancoContent.LbNodeEpp1 : labelAlt = Me.LbNodeAltEpp1
                        Case 1 : label = hancoContent.LbNodeEpp2 : labelAlt = Me.LbNodeAltEpp2
                        Case 2 : label = hancoContent.LbNodeEpp3 : labelAlt = Me.LbNodeAltEpp3
                        Case 3 : label = hancoContent.LbNodeEpp4 : labelAlt = Me.LbNodeAltEpp4
                        Case 4 : label = hancoContent.LbNodeEpp5 : labelAlt = Me.LbNodeAltEpp5
                        Case 5 : label = hancoContent.LbNodeEpp6 : labelAlt = Me.LbNodeAltEpp6
                        Case 6 : label = hancoContent.LbNodeEpp7 : labelAlt = Me.LbNodeAltEpp7
                        Case 7 : label = hancoContent.LbNodeEpp8 : labelAlt = Me.LbNodeAltEpp8
                    End Select

                    If label IsNot Nothing Then
                        Dim nodo = HancoModel.Instance.nodos(i)

                        If nodo.EnsayoConfig IsNot Nothing AndAlso nodo.EnsayoConfig.Epp IsNot Nothing Then
                            label.Text = nodo.EnsayoConfig.Epp.CodigoCompleto
                            labelAlt.Text = nodo.EnsayoConfig.Epp.CodigoCompleto

                            'Actualización de NumericUpDown de Corriente
                            hancoContent.NUDCorrienteTarget.Value = nodo.corriente.target
                        Else
                            label.Text = "-"
                            labelAlt.Text = "-"
                        End If
                    End If
                Next

                'Actualización de NumericUpDown de Tensión
                hancoContent.NUDTensionTarget.Value = HancoModel.Instance.tension.target
                hancoContent.NUDTiempoTarget.Value = HancoModel.Instance.tempo.target
            End If
        Catch ex As Exception
            Debug.WriteLine("Error al actualizar info nodos: " & ex.Message)
        End Try
    End Sub
#End Region

#Region "Sidebar Navigation"
    Private Function AddView(view As Main.Content) As Boolean
        Dim this As Main = Me
        Dim lview = this.currentContent
        If view = this.currentContent Then Return False

        If view <> Content.None Then
            this.MainContent.AddView(contents(view))
        End If

        this.currentContent = view
        If lview <> Main.Content.None Then this.MainContent.RemoveView(contents(lview))
        Return True
    End Function

    Private Sub SelectSidebarMenu(button As Button)
        If button.Parent Is Nothing Then Return

        For Each control In button.Parent.Controls
            If TypeOf control Is Button Then
                control.BackColor = Color.White
                control.ForeColor = App.BackColorPrimary
            End If
        Next

        button.BackColor = Color.FromArgb(50, 76, 150)
        button.ForeColor = Color.White
    End Sub

    Private Sub NavigateTo(view As Content, button As Button)
        If AddView(view) Then
            SelectSidebarMenu(button)
            Logger.Instance.Write($"Navegación a: {view}", LogModel.LogType.AppModel)
        End If
    End Sub

    Private Sub BtnMain_Click(sender As Object, e As EventArgs) Handles BtnMain.Click
        NavigateTo(Content.Hanco, DirectCast(sender, Button))
    End Sub

    Private Sub BtnPlots_Click(sender As Object, e As EventArgs) Handles BtnPlots.Click
        NavigateTo(Content.ChartCorrientes, DirectCast(sender, Button))
    End Sub

    Private Sub btnEmpresas_Click(sender As Object, e As EventArgs) Handles BtnEmpresas.Click
        NavigateTo(Content.Empresas, DirectCast(sender, Button))
    End Sub

    Private Sub btnPersonas_Click(sender As Object, e As EventArgs) Handles BtnPersonas.Click
        NavigateTo(Content.Personas, DirectCast(sender, Button))
    End Sub

    Private Sub btnElementos_Click(sender As Object, e As EventArgs) Handles BtnElementos.Click
        NavigateTo(Content.Elementos, DirectCast(sender, Button))
    End Sub

    Private Sub btnSolicitudes_Click(sender As Object, e As EventArgs) Handles BtnSolicitudes.Click
        NavigateTo(Content.Solicitudes, DirectCast(sender, Button))
    End Sub

    Private Sub btnEnsayos_Click(sender As Object, e As EventArgs) Handles BtnEnsayos.Click
        NavigateTo(Content.Ensayos, DirectCast(sender, Button))
    End Sub

    Private Sub BtnInformes_Click(sender As Object, e As EventArgs) Handles BtnInformes.Click
        NavigateTo(Content.Informes, DirectCast(sender, Button))
    End Sub

    Private Sub BtnSensors_Click(sender As Object, e As EventArgs) Handles BtnSensors.Click
        NavigateTo(Content.Sensores, DirectCast(sender, Button))
    End Sub

    Private Sub BtnRoutes_Click(sender As Object, e As EventArgs) Handles BtnRoutes.Click
        NavigateTo(Content.Routes, DirectCast(sender, Button))
    End Sub

    Private Sub BtnUsuarios_Click(sender As Object, e As EventArgs) Handles BtnUsuarios.Click
        NavigateTo(Content.Usuarios, DirectCast(sender, Button))
    End Sub

    Private Sub BtnNorma_Click(sender As Object, e As EventArgs) Handles BtnNorma.Click
        NavigateTo(Content.Normas, DirectCast(sender, Button))
    End Sub

    Private Sub BtnConsultas_Click(sender As Object, e As EventArgs) Handles BtnConsultas.Click
        NavigateTo(Content.Consultas, DirectCast(sender, Button))
    End Sub

    Private Sub BtnLogout_Click(sender As Object, e As EventArgs) Handles BtnLogout.Click
        Try
            ' Registrar cierre de sesión
            If SessionManager.IsLoggedIn Then
                Logger.Instance.Write($"Cierre de sesión manual - Usuario: {SessionManager.CurrentSession.Username}", LogModel.LogType.Sesion)
            End If

            ' Cerrar sesión
            SessionManager.Logout()

            ' Ocultar Main y mostrar LoginView
            Me.Hide()
            Dim loginView = New LoginView()
            loginView.Show()

        Catch ex As Exception
            Logger.Instance.Write($"Error en logout: {ex.Message}", LogModel.LogType.Error)
            MessageBox.Show($"Error al cerrar sesión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

#Region "Simulator"

    Private Sub BtnSim_Click(sender As Object, e As EventArgs) Handles BtnSim.Click
        Try
            ' Impedir cambiar el modo de simulación si ya hay un ensayo en curso
            If HancoModel.Instance.isRunning Then
                MessageBox.Show("No se puede cambiar el modo de simulación mientras hay un ensayo en curso. Detén la prueba antes de cambiar el modo.", "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Solo alterna el modo de operación (simulación <-> real).
            _isSimulating = Not _isSimulating

            If _isSimulating Then
                BtnSim.Text = $"Simulación{vbNewLine}ON"
                BtnSim.BackColor = Color.LightYellow
                ' Al activar modo simulación garantizamos que la conexión simulada esté desactivada
                _simConnected = False
                UpdateConnectionStatus(False)
                ' Informar al usuario (no arrancar el simulador aún)
                App.Toast("Modo simulación activado. Usa Conectar para inicializar el dispositivo simulado.")
            Else
                BtnSim.Text = $"Simulación{vbNewLine}OFF"
                BtnSim.BackColor = Color.LightBlue
                ' Si había un simulador en memoria, detenerlo y marcar desconectado
                Try
                    _hancoSimulator?.[Stop]()
                Catch
                End Try
                _simConnected = False
                UpdateConnectionStatus(False)
                App.Toast("Modo simulación desactivado.")
            End If

            ' Ajustar habilitación del botón Init según nuevo estado de conexión
            ResetInitButton()
        Catch ex As Exception
            MessageBox.Show($"Error cambiando modo de simulación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Async Sub BtnLimpiar_Click(sender As Object, e As EventArgs) Handles BtnLimpiar.Click
        Dim informe = New EnsayosInformeModel(910)
        Dim result = Await informe.GenerarInformeCompletoAsync()
        If result = True Then
            SaveInformeEnsayoJson(informe.ToJson())
        Else
            App.Toast(informe.ErrorMessage)
        End If
    End Sub

    Private Sub SaveInformeEnsayoJson(content As String)
        Try
            Dim reportDir As String = Path.Combine(Routes.Instance.Folder.Main, "reportes")
            If Not Directory.Exists(reportDir) Then
                Directory.CreateDirectory(reportDir)
            End If

            Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            Dim fileName As String = $"EPR_{timestamp}.json"
            Dim fullPath As String = Path.Combine(reportDir, fileName)

            Dim jsonContent As String = content
            Dim formattedJson As String = JsonUtils.FormatJson(jsonContent)

            File.WriteAllText(fullPath, formattedJson, Encoding.UTF8)

            Logger.Instance.Write($"Reporte JSON guardado: {fullPath}", LogModel.LogType.Info)
        Catch ex As Exception
            Dim errorMsg As String = $"Error guardando reporte JSON: {ex.Message}"
            Logger.Instance.Write(errorMsg, LogModel.LogType.Error)
            Debug.WriteLine(errorMsg)
        End Try
    End Sub

    Private Sub QuitarEsteElementoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuitarEsteElementoToolStripMenuItem.Click
        Dim myItem As ToolStripMenuItem = CType(sender, ToolStripMenuItem)
        Dim cms As ContextMenuStrip = CType(myItem.Owner, ContextMenuStrip)

        Dim p As HancoContentView = Me.contents(Main.Content.Hanco)
        p.LimpiarNodos(cms.SourceControl.Text, Me)
    End Sub


#End Region

End Class

