Imports System

Public Class SiUSBSimulacion
    Implements IDisposable

    Public Enum Mode
        None = 0
        OnReady
        OnInit
        EstadoNodos
        Sensores
        Data
        ParadaManual
        ParadaBajaPresion
        ParadaPuertaAbierta
        ParadaSobrecorriente
        ParadaFallaTension
        ParadaPulsador
        ParadaFallaRxPC
        ParadaPerdidaComunicacion
        ParadaTiempo
        Finalizacion
        ParadaUnknown
        CambioModoLocal
        CambioModoRemoto
        CambioModulo
    End Enum

    Private startTicks As Long
    Private _random As New Random()
    Private _disposed As Boolean = False
    Private _nodeStates As Byte = &HFF ' Todos los nodos activos inicialmente
    Private _currentModule As Byte = &H1 ' Módulo de guantes por defecto

    ' Estados de corriente para cada nodo (en mA)
    Private _nodeCurrents(7) As Single

    Sub New()
        Me.startTicks = DateTime.Now.Ticks
        ' Inicializar corrientes de nodos
        For i As Integer = 0 To 7
            _nodeCurrents(i) = 0.0F
        Next
    End Sub

    Public Function GetBytesFrom(mode As Mode) As Byte()
        Select Case mode
            Case Mode.OnReady : Return Me.OnReady()
            Case Mode.OnInit : Return Me.OnInit()
            Case Mode.EstadoNodos : Return Me.Estados()
            Case Mode.Sensores : Return Me.OnSensores()
            Case Mode.Data : Return Me.OnData()
            Case Mode.ParadaManual : Return Me.OnParadaManual()
            Case Mode.ParadaBajaPresion : Return Me.ParadaBajaPresion()
            Case Mode.ParadaPuertaAbierta : Return Me.ParadaPuertaAbierta()
            Case Mode.ParadaSobrecorriente : Return Me.ParadaSobrecorriente()
            Case Mode.ParadaFallaTension : Return Me.ParadaFallaTension()
            Case Mode.ParadaPulsador : Return Me.ParadaPulsador()
            Case Mode.ParadaFallaRxPC : Return Me.ParadaFallaRxPC()
            Case Mode.ParadaPerdidaComunicacion : Return Me.ParadaPerdidaComunicacion()
            Case Mode.ParadaTiempo : Return Me.ParadaTiempo()
            Case Mode.Finalizacion : Return Me.Finalizacion()
            Case Mode.CambioModoLocal : Return Me.CambioModoLocal()
            Case Mode.CambioModoRemoto : Return Me.CambioModoRemoto()
            Case Mode.CambioModulo : Return Me.CambioModulo()
            Case Else : Return Me.ParadaUnknown()
        End Select
    End Function

#Region "Métodos de generación de tramas específicas"

    Private Function OnReady() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H60 ' PLC Ready
        buffer(18) = &H8B ' Marcador
        buffer(23) = &H8B ' Fin de trama
        Return buffer
    End Function

    Private Function OnInit() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H88 ' Cambio de módulo
        buffer(1) = _currentModule ' Módulo actual
        buffer(2) = &H0 ' Éxito
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function Estados() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H91 ' Estados de nodos
        buffer(1) = _nodeStates ' Estado de los 8 nodos (bits)
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function OnData() As Byte()
        Dim buffer(23) As Byte

        ' Byte 0: Tipo de trama (datos de prueba)
        buffer(0) = &H80

        ' Bytes 1-16: 8 canales de corriente (2 bytes cada uno)
        For i As Integer = 0 To 7
            If (_nodeStates And (1 << i)) <> 0 Then
                ' Nodo activo - generar corriente con variación
                Dim currentValue As Single = _nodeCurrents(i) + CSng(_random.NextDouble() * 0.5) - 0.25
                currentValue = Math.Max(0.1F, Math.Min(50.0F, currentValue))
                _nodeCurrents(i) = currentValue

                Dim currentInt As Integer = CInt(currentValue * 100)
                Dim baseIndex As Integer = 1 + (i * 2)
                buffer(baseIndex) = CByte((currentInt >> 8) And &HFF)   ' DATOH
                buffer(baseIndex + 1) = CByte(currentInt And &HFF)       ' DATOL
            Else
                ' Nodo inactivo - corriente mínima
                buffer(1 + (i * 2)) = &H0
                buffer(2 + (i * 2)) = &HA ' 0.1 mA
            End If
        Next

        ' Bytes 20-21: Tensión (con variación)
        Dim tensionValue As Single = 20.0F + CSng(_random.NextDouble() * 0.2) - 0.1
        Dim tensionInt As Integer = CInt(tensionValue * 1000)
        buffer(20) = CByte((tensionInt >> 8) And &HFF)
        buffer(21) = CByte(tensionInt And &HFF)

        ' Bytes fijos según protocolo
        buffer(18) = &H8B
        buffer(22) = &H0 ' Reservado
        buffer(23) = &H8B ' Fin de trama

        Return buffer
    End Function

    Private Function OnSensores() As Byte()
        Dim buffer(23) As Byte

        ' Byte 0: Tipo de trama (datos ambientales)
        buffer(0) = &H90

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

        Return buffer
    End Function

#End Region

#Region "Métodos de eventos de parada"

    Private Function OnParadaManual() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H81 ' Parada manual
        buffer(1) = &H1  ' Código: Parada por pulsador
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function ParadaBajaPresion() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H82 ' Baja presión
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function ParadaPuertaAbierta() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H83 ' Puerta abierta
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function ParadaSobrecorriente() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H84 ' Sobrecorriente
        buffer(1) = &H1  ' Nodo afectado (bitmask)
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function ParadaFallaTension() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H81 ' Falla tensión
        buffer(1) = &H2  ' Código específico
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function ParadaPulsador() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H81 ' Parada por pulsador
        buffer(1) = &H1  ' Código específico
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function ParadaFallaRxPC() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H81 ' Falla RxPC
        buffer(1) = &H4  ' Código específico
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function ParadaPerdidaComunicacion() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H81 ' Pérdida comunicación
        buffer(1) = &H3  ' Código específico
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function ParadaTiempo() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H85 ' Timeout
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function Finalizacion() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H86 ' Prueba finalizada correctamente
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function CambioModoLocal() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H87 ' Cambio de modo
        buffer(1) = &H50 ' Modo local
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function CambioModoRemoto() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H87 ' Cambio de modo
        buffer(1) = &H51 ' Modo remoto
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function CambioModulo() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H88 ' Cambio de módulo
        buffer(1) = _currentModule
        buffer(2) = &H0  ' Éxito
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

    Private Function ParadaUnknown() As Byte()
        Dim buffer(23) As Byte
        buffer(0) = &H81 ' Error desconocido
        buffer(1) = &H0  ' Código desconocido
        buffer(18) = &H8B
        buffer(23) = &H8B
        Return buffer
    End Function

#End Region

#Region "Métodos de control de estado"

    Public Sub SetNodeState(nodeIndex As Integer, active As Boolean)
        If nodeIndex < 0 OrElse nodeIndex > 7 Then Return

        If active Then
            _nodeStates = _nodeStates Or CByte(1 << nodeIndex)
        Else
            _nodeStates = _nodeStates And CByte(Not (1 << nodeIndex))
        End If
    End Sub

    Public Sub SetNodeCurrent(nodeIndex As Integer, currentmA As Single)
        If nodeIndex >= 0 AndAlso nodeIndex < 8 Then
            _nodeCurrents(nodeIndex) = Math.Max(0.1F, Math.Min(50.0F, currentmA))
        End If
    End Sub

    Public Sub SetCurrentModule(moduleType As Byte)
        _currentModule = moduleType
    End Sub

    Public Function GetNodeState(nodeIndex As Integer) As Boolean
        If nodeIndex >= 0 AndAlso nodeIndex < 8 Then
            Return (_nodeStates And (1 << nodeIndex)) <> 0
        End If
        Return False
    End Function

#End Region

#Region "IDisposable Implementation"

    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not _disposed Then
            If disposing Then
                _random = Nothing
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