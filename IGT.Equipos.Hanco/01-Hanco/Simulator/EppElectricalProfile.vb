' En HancoDomain o en un archivo aparte
Public Enum EppCondition
    Nuevo
    Desgastado
    Fallado
End Enum

Public Enum TestPhase
    Idle
    RampUp
    Stable
    RampDown
    Completed
    [Error]
End Enum

Public Enum EppType
    Guante
    Bota
    Manga
    Manta
    Cobertor
    Desconocido
End Enum

Public Class EppElectricalProfile
    Public Property Clase As String
    Public Property TensionNominal As Single
    Public Property CorrienteFallaNominal As Single
    Public Property Longitud As Integer
    Public Property CurrentNew As Single
    Public Property CurrentWorn As Single
    Public Property CurrentFailed As Single
    Public Property Resistencia As Single
    Public Property Capacitancia As Single

    Public Sub New(clase As String, tension As Single, corrienteFalla As Single, longitud As Integer)
        Me.Clase = clase
        Me.TensionNominal = tension
        Me.CorrienteFallaNominal = corrienteFalla
        Me.Longitud = longitud

        ' Cálculos más realistas basados en datos empíricos
        Select Case clase
            Case "00", "0"
                Resistencia = 5000 / (longitud / 360) ' Mayor resistencia para clases bajas
                Capacitancia = 0.00000005 * (longitud / 360) ' pF
            Case "1", "2"
                Resistencia = 3000 / (longitud / 360)
                Capacitancia = 0.00000008 * (longitud / 360)
            Case "3", "4"
                Resistencia = 1500 / (longitud / 360)
                Capacitancia = 0.00000012 * (longitud / 360)
            Case Else
                Resistencia = 2000 / (longitud / 360)
                Capacitancia = 0.00000007 * (longitud / 360)
        End Select

        ' Corrientes basadas en estado del EPP (valores más realistas)
        CurrentNew = corrienteFalla * 0.15F ' 15% para EPP nuevo
        CurrentWorn = corrienteFalla * 0.45F ' 45% para EPP desgastado  
        CurrentFailed = corrienteFalla * 0.85F ' 85% para EPP fallado (antes de falla completa)
    End Sub

    Public Function CalcularCorrienteReal(tensionAplicada As Single, frecuencia As Single, condicion As EppCondition, phaseAngle As Single) As Single
        Dim corrienteBase As Single

        Select Case condicion
            Case EppCondition.Nuevo
                corrienteBase = CurrentNew
            Case EppCondition.Desgastado
                corrienteBase = CurrentWorn
            Case EppCondition.Fallado
                corrienteBase = CurrentFailed
            Case Else
                corrienteBase = CurrentNew
        End Select

        ' Modelo de impedancia más realista
        Dim reactanciaCapacitiva As Single = 1 / (2 * Math.PI * frecuencia * Capacitancia)
        Dim impedancia As Single = Math.Sqrt(Resistencia * Resistencia + reactanciaCapacitiva * reactanciaCapacitiva)

        ' Corriente teórica basada en impedancia
        Dim corrienteTeorica As Single = (tensionAplicada * 1000) / impedancia ' mA

        ' Combinar con el comportamiento empírico
        Dim corrienteFinal As Single = (corrienteBase + corrienteTeorica) / 2

        ' Variación basada en ángulo de fase
        Dim factorFase As Single = 1 + 0.2F * Math.Sin(phaseAngle)

        Return corrienteFinal * factorFase
    End Function
End Class