Imports System.Windows.Forms
Imports IGT.Equipos.Hanco.HancoDomain
Imports IGT.Equipos.Hanco.Main
Imports Newtonsoft.Json.Linq

Public Class HancoContentView
    Inherits Form

    Private ReadOnly _hancoModel As HancoModel = HancoModel.Instance
    Private _nodePositionMap As Integer() = {0, 4, 1, 5, 2, 6, 3, 7}
    'Private _nodePositionMap As Integer() = {0, 1, 2, 3, 4, 5, 6, 7}

    Public Sub New()
        InitializeComponent()
        InitializeFromModel()
    End Sub

    Private Sub InitializeFromModel()
        ' Inicializar valores desde el modelo
        NUDCorrienteTarget.Value = CDec(_hancoModel.nodos(0).corriente.target)
        NUDTensionTarget.Value = CDec(_hancoModel.tension.target)
        NUDTiempoTarget.Value = _hancoModel.tempo.target

        UpdateAllDisplays()
    End Sub

#Region "Métodos Públicos de Actualización"
    Public Sub UpdateFromModel()
        If InvokeRequired Then
            Invoke(Sub() UpdateFromModel())
            Return
        End If

        UpdateAllNodesDisplay()
        UpdateTensionDisplay()
        UpdateTimerDisplay()
        UpdateSensorsDisplay()
        UpdateStatusDisplay()
    End Sub

    Public Sub UpdateNode(nodeIndex As Integer)
        If nodeIndex < 0 Or nodeIndex >= _hancoModel.nodos.Count Then Return

        Dim nodo = _hancoModel.nodos(nodeIndex)
        Dim eppCode = GetEppCodeForNode(nodeIndex)
        'Dim index = _nodePositionMap(nodeIndex)

        Select Case nodeIndex
            Case 0
                UpdateSingleNodeDisplay(LitNode1, LbLit1, LbNodeValue1, LbNodeMax1, LbNodeEpp1, nodo, eppCode)
            Case 1
                UpdateSingleNodeDisplay(LitNode2, LbLit2, LbNodeValue2, LbNodeMax2, LbNodeEpp2, nodo, eppCode)
            Case 2
                UpdateSingleNodeDisplay(LitNode3, LbLit3, LbNodeValue3, LbNodeMax3, LbNodeEpp3, nodo, eppCode)
            Case 3
                UpdateSingleNodeDisplay(LitNode4, LbLit4, LbNodeValue4, LbNodeMax4, LbNodeEpp4, nodo, eppCode)
            Case 4
                UpdateSingleNodeDisplay(LitNode5, LbLit5, LbNodeValue5, LbNodeMax5, LbNodeEpp5, nodo, eppCode)
            Case 5
                UpdateSingleNodeDisplay(LitNode6, LbLit6, LbNodeValue6, LbNodeMax6, LbNodeEpp6, nodo, eppCode)
            Case 6
                UpdateSingleNodeDisplay(LitNode7, LbLit7, LbNodeValue7, LbNodeMax7, LbNodeEpp7, nodo, eppCode)
            Case 7
                UpdateSingleNodeDisplay(LitNode8, LbLit8, LbNodeValue8, LbNodeMax8, LbNodeEpp8, nodo, eppCode)
        End Select

    End Sub

    Public Sub UpdateTensionDisplay()
        If LbTension IsNot Nothing Then
            LbTension.Text = $"{_hancoModel.tension.value:F2}"
        End If

        If LbTensionTarget IsNot Nothing Then
            LbTensionTarget.Text = $"{_hancoModel.tension.target:F2}"
        End If

        UpdateTensionColor()
    End Sub

    Public Sub UpdateTimerDisplay()
        Try
            ' Calcular tiempo restante y formato
            Dim minutes = 0
            Dim seconds = 0
            Dim remaining As Integer = 0
            If _hancoModel IsNot Nothing AndAlso _hancoModel.tempo IsNot Nothing Then
                remaining = _hancoModel.tempo.remaining
                minutes = remaining \ 60
                seconds = remaining Mod 60
            End If

            Dim timeText As String = $"{minutes:00}:{seconds:00}"

            ' Actualizar reloj del propio panel de forma segura
            If Me.InvokeRequired Then
                Me.Invoke(Sub() If LbClock IsNot Nothing Then LbClock.Text = timeText)
            Else
                If LbClock IsNot Nothing Then LbClock.Text = timeText
            End If

            ' Actualizar tiempo objetivo en el propio panel
            If LbTempoTarget IsNot Nothing AndAlso _hancoModel IsNot Nothing AndAlso _hancoModel.tempo IsNot Nothing Then
                Dim targetMinutes = _hancoModel.tempo.target \ 60
                Dim targetSeconds = _hancoModel.tempo.target Mod 60
                Dim targetText = $"{targetMinutes:00}:{targetSeconds:00}"
                If Me.InvokeRequired Then
                    Me.Invoke(Sub() LbTempoTarget.Text = targetText)
                Else
                    LbTempoTarget.Text = targetText
                End If
            End If

            ' Determinar color del temporizador según la regla ya existente
            Dim timerColor As Color = Color.FromArgb(64, 64, 64)
            Try
                If remaining < 10 Then
                    timerColor = Color.Red
                ElseIf remaining < 30 Then
                    timerColor = Color.Orange
                Else
                    timerColor = Color.FromArgb(64, 64, 64)
                End If
            Catch
            End Try

            ' Aplicar color al LbClock del propio panel (seguro)
            If Me.InvokeRequired Then
                Me.Invoke(Sub()
                              Try
                                  If LbClock IsNot Nothing Then LbClock.ForeColor = timerColor
                              Catch
                              End Try
                          End Sub)
            Else
                Try
                    If LbClock IsNot Nothing Then LbClock.ForeColor = timerColor
                Catch
                End Try
            End If

            ' También actualizar LbClockAlt en el Main (si existe) usando la misma lógica/color
            Try
                Dim main = Application.OpenForms.OfType(Of Main)().FirstOrDefault()
                If main IsNot Nothing AndAlso Not main.IsDisposed Then
                    Dim updateMainClock = Sub()
                                              Try
                                                  If main.LbClockAlt IsNot Nothing Then
                                                      main.LbClockAlt.Text = timeText
                                                      main.LbClockAlt.ForeColor = timerColor
                                                  End If
                                              Catch
                                              End Try
                                          End Sub

                    If main.InvokeRequired Then
                        main.Invoke(updateMainClock)
                    Else
                        updateMainClock()
                    End If
                End If
            Catch
                ' No bloquear si hay algún problema con Main
            End Try

            ' Llamar al método existente para mantener cualquier lógica adicional (por compatibilidad)
            Try
                UpdateTimerColor()
            Catch
            End Try
        Catch ex As Exception
            Debug.WriteLine("UpdateTimerDisplay error: " & ex.Message)
        End Try
    End Sub

    Public Sub UpdateSensor1Display()
        If _hancoModel.sensors.Count > 0 Then
            If LbTemperatura1 IsNot Nothing Then
                LbTemperatura1.Text = $"{_hancoModel.sensors(0).temperatura.value:F1}"
            End If

            If LbHumedad1 IsNot Nothing Then
                LbHumedad1.Text = $"{_hancoModel.sensors(0).humedad.value:F1}"
            End If

            UpdateSensorColor(LbTemperatura1, _hancoModel.sensors(0).temperatura.value, 20.0, 80.0)
            UpdateSensorColor(LbHumedad1, _hancoModel.sensors(0).humedad.value, 20.0, 80.0)
        End If
    End Sub

    Public Sub UpdateSensor2Display()
        If _hancoModel.sensors.Count > 1 Then
            If LbTemperatura2 IsNot Nothing Then
                LbTemperatura2.Text = $"{_hancoModel.sensors(1).temperatura.value:F1}"
            End If

            If LbHumedad2 IsNot Nothing Then
                LbHumedad2.Text = $"{_hancoModel.sensors(1).humedad.value:F1}"
            End If

            UpdateSensorColor(LbTemperatura2, _hancoModel.sensors(1).temperatura.value, 18.0, 28.0)
            UpdateSensorColor(LbHumedad2, _hancoModel.sensors(1).humedad.value, 40.0, 60.0)
        End If
    End Sub

    Public Sub UpdateStatusDisplay()
        If StatusLabel Is Nothing Then Return

        Dim isError = _hancoModel.[event].parada <> EventosModel.ParadaPor.None AndAlso
                     _hancoModel.[event].parada <> EventosModel.ParadaPor.Finalizacion

        If isError Then
            StatusLabel.ForeColor = Color.Red
        Else
            StatusLabel.ForeColor = Color.Green
        End If

        StatusLabel.Text = _hancoModel.[event].message
    End Sub
#End Region

#Region "Métodos Privados de Actualización"
    Public Sub UpdateAllDisplays()
        UpdateAllNodesDisplay()
        UpdateTensionDisplay()
        UpdateTimerDisplay()
        UpdateSensorsDisplay()
        UpdateStatusDisplay()
    End Sub

    Public Sub UpdateAllNodesDisplay()
        For i As Integer = 0 To _hancoModel.nodos.Count - 1
            UpdateNode(i)
        Next
    End Sub

    Private Sub UpdateSensorsDisplay()
        UpdateSensor1Display()
        UpdateSensor2Display()
    End Sub

    Private Sub UpdateSingleNodeDisplay(panel As TableLayoutPanel, statusLabel As Label,
                                  valueLabel As Label, maxLabel As Label, eppLabel As Label,
                                  nodo As NodoModel, eppCode As String)
        If panel Is Nothing Or statusLabel Is Nothing Or valueLabel Is Nothing Or
       maxLabel Is Nothing Or eppLabel Is Nothing Then
            Return
        End If

        valueLabel.Text = $"{nodo.corriente.value:F2}"
        maxLabel.Text = $"{nodo.corriente.maximum:F2}"
        eppLabel.Text = eppCode

        ' Primero aplicar la visualización basada en estado (mantener lógica existente)
        UpdateNodeVisualState(panel, statusLabel, valueLabel, maxLabel, nodo)

        ' Ahora aplicar coloreado por umbrales en valueLabel y maxLabel
        Try
            Dim currentValue As Single = nodo.corriente.value
            Dim fallaVal As Single = Single.MaxValue
            Try
                If nodo.EnsayoConfig IsNot Nothing AndAlso nodo.EnsayoConfig.Epp IsNot Nothing Then
                    Dim cf = nodo.EnsayoConfig.Epp.CorrienteFalla
                    Dim tmp As Single
                    If Not String.IsNullOrWhiteSpace(cf) AndAlso Single.TryParse(cf, tmp) Then
                        If tmp < 1.0F Then tmp = tmp * 1000.0F

                        ' Se divide por 10 porque viene de la BD con punto
                        fallaVal = tmp / 10.0
                    End If
                End If
            Catch
                fallaVal = Single.MaxValue
            End Try

            Dim colorValue As Color = Color.Black
            If fallaVal < Single.MaxValue AndAlso currentValue >= fallaVal Then
                colorValue = Color.Orange
            ElseIf currentValue >= 40.0F Then
                colorValue = Color.Red
            ElseIf currentValue < 20.0F Then
                colorValue = Color.Black
            Else
                colorValue = Color.Black
            End If

            valueLabel.ForeColor = colorValue
            maxLabel.ForeColor = colorValue
        Catch
        End Try
    End Sub

    Private Sub UpdateNodeVisualState(panel As TableLayoutPanel, statusLabel As Label, valueLabel As Label, maxLabel As Label, nodo As NodoModel)
        If nodo.isOn Then
            If nodo.isOverCurrent Then
                panel.BackColor = Color.DarkRed
                statusLabel.Text = "Sobrecorriente"
                statusLabel.ForeColor = Color.Yellow
                valueLabel.ForeColor = Color.Red
                maxLabel.ForeColor = Color.Red
            ElseIf nodo.isLeakageCurrent Then
                panel.BackColor = Color.Orange
                statusLabel.Text = "Fuga"
                statusLabel.ForeColor = Color.White
                valueLabel.ForeColor = Color.DarkOrange
                maxLabel.ForeColor = Color.DarkOrange
            ElseIf nodo.corriente.value > 0.1 Then
                panel.BackColor = Color.Green
                statusLabel.Text = "Activo"
                statusLabel.ForeColor = Color.White
                valueLabel.ForeColor = Color.Black
                maxLabel.ForeColor = Color.DarkBlue
            Else
                panel.BackColor = Color.DarkGreen
                statusLabel.Text = "Inactivo"
                statusLabel.ForeColor = Color.WhiteSmoke
                valueLabel.ForeColor = Color.FromArgb(64, 64, 64)
                maxLabel.ForeColor = Color.FromArgb(64, 64, 64)
            End If
        Else
            panel.BackColor = Color.LightGray
            statusLabel.Text = "Apagado"
            statusLabel.ForeColor = Color.DarkGray
            valueLabel.ForeColor = Color.FromArgb(64, 64, 64)
            maxLabel.ForeColor = Color.FromArgb(64, 64, 64)
        End If
    End Sub

    Private Sub UpdateTensionColor()
        If LbTension Is Nothing Then Return

        Dim tolerance As Single = 0.5F
        Dim difference As Single = Math.Abs(_hancoModel.tension.value - _hancoModel.tension.target)

        If _hancoModel.tension.value <= 0.1 Then
            LbTension.ForeColor = Color.FromArgb(64, 64, 64)
        ElseIf difference <= tolerance Then
            LbTension.ForeColor = Color.Green
        ElseIf _hancoModel.tension.value < _hancoModel.tension.target Then
            LbTension.ForeColor = Color.Orange
        Else
            LbTension.ForeColor = Color.Red
        End If
    End Sub

    Private Sub UpdateTimerColor()
        If LbClock Is Nothing Then Return

        If _hancoModel.tempo.remaining < 10 Then
            LbClock.ForeColor = Color.Red
        ElseIf _hancoModel.tempo.remaining < 30 Then
            LbClock.ForeColor = Color.Orange
        Else
            LbClock.ForeColor = Color.FromArgb(64, 64, 64)
        End If
    End Sub

    Private Sub UpdateSensorColor(label As Label, value As Single, minNormal As Double, maxNormal As Double)
        If label Is Nothing Then Return

        If value < minNormal Or value > maxNormal Then
            label.ForeColor = Color.Red
        Else
            label.ForeColor = SystemColors.ControlText
        End If
    End Sub
#End Region

#Region "Métodos de Utilidad"
    Private Function GetEppCodeForNode(nodeIndex As Integer) As String
        Dim nodo = _hancoModel.nodos(nodeIndex)
        If nodo.EnsayoConfig IsNot Nothing Then
            Dim codigo = nodo.EnsayoConfig.Epp.CodigoCompleto
            Return If(codigo IsNot Nothing, codigo, "-")
        End If
        Return "-"
    End Function

    Public Sub ShowStatusMessage(message As String, Optional isError As Boolean = False)
        _hancoModel.[event].message = message
        _hancoModel.[event].parada = If(isError, EventosModel.ParadaPor.Unknown, EventosModel.ParadaPor.None)
        UpdateStatusDisplay()
    End Sub

    Public Sub ResetAllValues()
        _hancoModel.Reset()
        UpdateAllDisplays()
        ShowStatusMessage("Valores reseteados")
    End Sub

    Public Sub LimpiarNodos(codigoCompleto As String, main As Main)
        Try
            If String.IsNullOrWhiteSpace(codigoCompleto) Then Return

            Dim nodes = HancoModel.Instance.nodos

            ' Normalizar código base (sin sufijo -I / -D)
            Dim codigoBase = codigoCompleto
            If codigoBase.EndsWith("-I", StringComparison.OrdinalIgnoreCase) OrElse codigoBase.EndsWith("-D", StringComparison.OrdinalIgnoreCase) Then
                codigoBase = codigoBase.Substring(0, codigoBase.Length - 2)
            End If
            codigoBase = codigoBase.Trim()

            Dim labels As Label() = {
            LbNodeEpp1,
            LbNodeEpp2,
            LbNodeEpp3,
            LbNodeEpp4,
            LbNodeEpp5,
            LbNodeEpp6,
            LbNodeEpp7,
            LbNodeEpp8
        }

            Dim labels2 As Label() = {
            main.LbNodeAltEpp1,
            main.LbNodeAltEpp2,
            main.LbNodeAltEpp3,
            main.LbNodeAltEpp4,
            main.LbNodeAltEpp5,
            main.LbNodeAltEpp6,
            main.LbNodeAltEpp7,
            main.LbNodeAltEpp8
        }

            ' Buscar y limpiar nodos que tengan ese EPP (tanto individuales como pares)
            For i = 0 To nodes.Count - 1
                Try
                    Dim n = nodes(i)
                    If n Is Nothing OrElse n.EnsayoConfig Is Nothing OrElse n.EnsayoConfig.Epp Is Nothing Then Continue For

                    Dim epp = n.EnsayoConfig.Epp
                    Dim eppCodigo As String = If(String.IsNullOrWhiteSpace(epp.CodigoCompleto), epp.Codigo, epp.CodigoCompleto)
                    If String.IsNullOrWhiteSpace(eppCodigo) Then Continue For

                    ' Obtener base sin sufijo -I/-D
                    Dim eppBase = eppCodigo
                    If eppBase.EndsWith("-I", StringComparison.OrdinalIgnoreCase) OrElse eppBase.EndsWith("-D", StringComparison.OrdinalIgnoreCase) Then
                        eppBase = eppBase.Substring(0, eppBase.Length - 2)
                    End If
                    eppBase = eppBase.Trim()

                    If String.Equals(eppBase, codigoBase, StringComparison.OrdinalIgnoreCase) Then
                        ' Limpiar nodo: eliminar referencia a Ensayo/Epp y flags
                        nodes(i).EnsayoConfig = New EnsayoConfigModel()
                        nodes(i).hasEpp = False
                        nodes(i).isBusy = False

                        ' Limpiar etiquetas UI si existen
                        If i >= 0 AndAlso i < labels.Length AndAlso labels(i) IsNot Nothing Then
                            labels(i).Text = "-"
                        End If
                        If i >= 0 AndAlso i < labels2.Length AndAlso labels2(i) IsNot Nothing Then
                            labels2(i).Text = "-"
                        End If
                    End If

                Catch exNode As Exception
                    Debug.WriteLine($"LimpiarNodos: error procesando nodo {i + 1}: {exNode.Message}")
                End Try
            Next

            ' Actualizar títulos de charts para remover texto de nodos liberados
            Try
                Dim chartContent = DirectCast(main.contents(Main.Content.ChartCorrientes), ChartContentView)
                For i = 0 To nodes.Count - 1
                    If labels(i).Text = "-" Then
                        chartContent.SetNodeTitle(i + 1, "")
                    End If
                Next
            Catch
                ' Ignorar errores si no se puede acceder al chart
            End Try

            ' Forzar refresco de etiquetas en Main/Hanco
            Try
                main.ActualizarInfoNodos()
                Me.UpdateAllDisplays()
            Catch
            End Try

        Catch ex As Exception
            Debug.WriteLine("LimpiarNodos error: " & ex.Message)
        End Try
    End Sub
#End Region

#Region "Event Handlers de Controles"
    Private Sub NUDCorrienteTarget_ValueChanged(sender As Object, e As EventArgs) Handles NUDCorrienteTarget.ValueChanged
        If _hancoModel IsNot Nothing Then
            Dim newTarget = CSng(NUDCorrienteTarget.Value)
            For Each nodo In _hancoModel.nodos
                nodo.corriente.target = newTarget
            Next

            If LbCorrienteTarget IsNot Nothing Then
                LbCorrienteTarget.Text = $"{newTarget:F1}"
            End If

            NotificarActualizacionLimiteCorriente(newTarget)
        End If
    End Sub

    Private Sub NUDTensionTarget_ValueChanged(sender As Object, e As EventArgs) Handles NUDTensionTarget.ValueChanged
        If _hancoModel IsNot Nothing Then
            _hancoModel.tension.target = CSng(NUDTensionTarget.Value)

            If LbTensionTarget IsNot Nothing Then
                LbTensionTarget.Text = $"{_hancoModel.tension.target:F2}"
            End If

            NotificarActualizacionTensionCorriente(_hancoModel.tension.target)
        End If
    End Sub

    Private Sub NUDTiempoTarget_ValueChanged(sender As Object, e As EventArgs) Handles NUDTiempoTarget.ValueChanged
        If _hancoModel IsNot Nothing Then
            _hancoModel.tempo.target = CInt(NUDTiempoTarget.Value)
            _hancoModel.tempo.remaining = _hancoModel.tempo.target
            UpdateTimerDisplay()
        End If
    End Sub

    Public Sub NotificarActualizacionLimiteCorriente(nuevoLimite As Single)
        Dim chartForm As ChartContentView = Nothing
        For Each form As Form In Application.OpenForms
            If TypeOf form Is ChartContentView Then
                chartForm = DirectCast(form, ChartContentView)
                Exit For
            End If
        Next

        If chartForm IsNot Nothing Then
            chartForm.UpdateCurrentLimit(nuevoLimite)
        End If
    End Sub

    Public Sub NotificarActualizacionTensionCorriente(nuevoLimite As Single)
        Dim chartForm As ChartContentView = Nothing
        For Each form As Form In Application.OpenForms
            If TypeOf form Is ChartContentView Then
                chartForm = DirectCast(form, ChartContentView)
                Exit For
            End If
        Next

        If chartForm IsNot Nothing Then
            chartForm.UpdateTensionLimit(nuevoLimite)
        End If
    End Sub

    Private Sub BtnNode1_Click(sender As Object, e As EventArgs) Handles BtnNode1.Click
        ShowStatusMessage("Nodo 1 seleccionado")
    End Sub




#End Region
End Class