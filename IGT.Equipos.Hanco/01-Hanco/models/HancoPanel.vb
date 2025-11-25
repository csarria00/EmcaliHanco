Imports IGT.Equipos.Core


Public Class HancoCorrientePanel

    Public BtnPosicion As Button
    Public Light As TableLayoutPanel
    Public LightMessage As Label
    Public Value As Label
    Public ValueMaximum As Label
    Public ValueTarget As Label
    Public ElementoCodigo As Label


    Sub New()
    End Sub

    Sub Init()
        'Me.SetOff()
        'Me.SetCorriente(0.0)
        'Me.SetCorrienteMaxima(0.0)
        'Me.SetCorrienteTarget(0.0)
        Me.SetEppCodigo(Nothing)
    End Sub


    Public Sub SetOff()
        Me.Light.BackColor = Color.DarkRed
        Me.LightMessage.Text = "Apagado"
    End Sub


    Public Sub SetOn()
        Me.Light.BackColor = Color.Green
        Me.LightMessage.Text = "Encendido"
    End Sub


    Public Sub SetCorriente(value As Single)
        Me.Value.Text = value.ConvertFloatToString(CorrienteModel.N_DECIMALS)
    End Sub


    Public Sub SetCorrienteMaxima(value As Single)
        Me.ValueMaximum.Text = value.ConvertFloatToString(CorrienteModel.N_DECIMALS)
    End Sub


    Public Sub SetCorrienteTarget(value As Single)
        Me.ValueTarget.Text = value.ConvertFloatToString(1)
    End Sub


    Public Sub SetEppCodigo(codigo As String)
        Me.ElementoCodigo.Text = codigo
    End Sub


    Public Sub SetCorrienteSobreCorriente()
        Me.Value.ForeColor = Color.Red
    End Sub


    Public Sub SetCorrienteMaximaSobreCorriente()
        Me.ValueMaximum.ForeColor = Color.Red
    End Sub


    Public Sub SetCorrienteFalla()
        Me.Value.ForeColor = Color.Orange
    End Sub


    Public Sub SetCorrienteMaximaFalla()
        Me.ValueMaximum.ForeColor = Color.Orange
    End Sub


    Public Sub SetCorrienteNormal()
        Me.Value.ForeColor = Color.FromArgb(64, 64, 64)
    End Sub


    Public Sub SetCorrienteMaximaNormal()
        Me.ValueMaximum.ForeColor = Color.FromArgb(64, 64, 64)
    End Sub



End Class


Public Class HancoTensionPanel

    Public value As Label
    Public target As Label

    Sub New()
    End Sub

    Public Sub Init()
        Me.SetTension(0.0)
        Me.SetTensionTarget(0.0)
    End Sub

    Public Sub SetTension(value As Single)
        Me.value.Text = value.ConvertFloatToString(TensionModel.N_DECIMALS)
    End Sub

    Public Sub SetTensionTarget(value As Single)
        Me.target.Text = value.ConvertFloatToString(TensionModel.N_DECIMALS)
    End Sub

End Class


Public Class HancoTempoPanel

    Public value As Label
    Public target As Label

    Sub New()
    End Sub

    Public Sub Init()
        Me.SetSeconds(0)
        Me.SetSecondsTarget(60)
    End Sub

    Public Function SetSeconds(value As Integer) As String
        Dim cSpan = TimeSpan.FromSeconds(value)
        Dim cCount = cSpan.Minutes.ToString.PadLeft(2, "0"c) & ":" & cSpan.Seconds.ToString.PadLeft(2, "0"c)
        Me.value.Text = cCount

        Return cCount
    End Function

    Public Function SetSecondsTarget(value As Integer) As String
        Dim cSpan = TimeSpan.FromSeconds(value)
        Dim cCount = cSpan.Minutes.ToString.PadLeft(2, "0"c) & ":" & cSpan.Seconds.ToString.PadLeft(2, "0"c)
        Me.target.Text = cCount

        Return cCount
    End Function

End Class


Public Class HancoSensorPanel

    Public temperatura As Label
    Public humedad As Label

    Sub New()
    End Sub

    Public Sub Init()
        Me.SetTemperatura(0.0)
        Me.SetHumedad(0.0)
    End Sub

    Public Sub SetTemperatura(value As Single)
        Me.temperatura.Text = value.ConvertFloatToString(TemperaturaModel.N_DECIMALS)
    End Sub

    Public Sub SetHumedad(value As Single)
        Me.humedad.Text = value.ConvertFloatToString(HumedadModel.N_DECIMALS)
    End Sub

End Class

