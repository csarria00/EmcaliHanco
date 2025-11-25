Imports IGT.Equipos.Hanco.HancoModel


'Namespace Equipos

'    Namespace Hanco

'        Public MustInherit Class ValModel
'            Public value As Single
'            Public target As Single
'            Public minimum As Single
'            Public maximum As Single
'            Public valueshot As Single
'            Public average As Single
'            Public samples As New List(Of Single)

'            Sub New()
'            End Sub


'            Public Sub Reset()
'                Me.value = 0.0
'                Me.target = 0.0
'                Me.valueshot = 0.0
'                Me.minimum = 0.0
'                Me.maximum = 0.0

'                Me.samples.Clear()
'            End Sub


'            Public Sub Add(value As Single)
'                Me.value = value
'                Me.samples.Add(value)
'                If Me.value > Me.maximum Then Me.maximum = value
'            End Sub


'            Public Function IsTrigger() As Boolean
'                Return If(Me.value >= Me.target, True, False)
'            End Function

'        End Class



'        Public Class HumedadModel
'            Inherits ValModel

'            Sub New()
'            End Sub
'        End Class




'        Public Class TemperaturaModel
'            Inherits ValModel

'            Sub New()
'            End Sub
'        End Class




'        Public Class SensorModel
'            Public temperatura As New TemperaturaModel()
'            Public humedad As New HumedadModel()

'            Sub New()
'            End Sub
'        End Class




'        Public Class CorrienteModel
'            Inherits ValModel
'        End Class




'        Public Class TensionModel
'            Inherits ValModel
'        End Class




'        Public Class NodoModel
'            Public id As Integer
'            Public isOn As Boolean
'            Public hasEpp As Boolean
'            Public isBusy As Boolean
'            Public isLeakageCurrent As Boolean
'            Public isLeakageCurrentMaximum As Boolean
'            Public isOverCurrent As Boolean
'            Public isOverCurrentMaximum As Boolean

'            Public corriente As New CorrienteModel

'            Sub New(id As Integer)
'                Me.id = id
'            End Sub


'            Public Sub Reset()
'                corriente.Reset()
'            End Sub


'            Public Sub Update()
'                Me.isLeakageCurrent = corriente.IsTrigger()
'                Me.isOverCurrent = If(corriente.value >= 50.0, True, False)
'            End Sub

'        End Class



'        Public Class ModuloModel
'            Public Enum Selector
'                None = -1
'                [Error] = -2
'                Trama = -3
'                Guantes = 0
'                Mangas = 1
'                Mantas = 1
'                Protectores = 2
'                Botas = 3
'            End Enum


'            Public id As Integer
'            Public isSelected As Boolean
'            Public selectedIndex As Selector = ModuloModel.Selector.Guantes
'            Public nodos As New List(Of NodoModel)

'            Sub New(nodoCount As Integer)
'                For i = 1 To nodoCount
'                    nodos.Add(New NodoModel(i))
'                Next
'            End Sub


'            Public Sub Reset()
'                For i = 1 To 8
'                    nodos(i - 1).Reset()
'                Next
'            End Sub
'        End Class


'        Public Class Hanco
'            Private MODULE_COUNT As Integer = 4
'            Private SENSOR_COUNT As Integer = 2
'            Private NODE_COUNTS() As Integer = {8, 8, 4, 4}

'            Public isOn As Boolean
'            Public isReady As Boolean
'            Public isRunning As Boolean
'            Public initialized As Boolean
'            Public modo As HancoModel.ModoOperacion
'            Public currentModulo As ModuloModel.Selector
'            Public modulos As List(Of ModuloModel)
'            Public tension As TensionModel
'            Public tempo As TempoModel
'            Public sensors As List(Of SensorModel)
'            Public [event] As EventosModel

'            Sub New()
'                Me.isOn = True
'                Me.isReady = False
'                Me.isRunning = False
'                Me.modo = ModoOperacion.Local


'                Me.modulos = New List(Of ModuloModel)
'                For i = 1 To Me.MODULE_COUNT
'                    Dim n = Me.NODE_COUNTS(i - 1)
'                    Dim modulo As New ModuloModel(n)

'                    modulo.id = i
'                    Me.modulos.Add(modulo)
'                Next
'                Me.currentModulo = ModuloModel.Selector.Guantes
'                Me.modulos(currentModulo).isSelected = True
'                Me.modulos(currentModulo).selectedIndex = ModuloModel.Selector.Guantes


'                Me.tension = New TensionModel()
'                Me.tempo = New TempoModel()


'                Me.sensors = New List(Of SensorModel)
'                For i = 1 To Me.SENSOR_COUNT
'                    Dim sensor As New SensorModel()
'                    Me.sensors.Add(sensor)
'                Next


'                Me.event = New EventosModel()


'                Me.isOn = True
'                Me.isReady = False
'                Me.isRunning = False
'                Me.modo = ModoOperacion.Local
'                Me.currentModulo = ModuloModel.Selector.Guantes

'                For i = 0 To Me.modulos.Count - 1
'                    Me.modulos(i).Reset()
'                Next
'                Me.tension.Reset()
'                Me.tempo.Reset()
'                Me.event.Reset()
'            End Sub


'            Public Sub Reset()
'                Dim hanco = Me
'                '
'                'Corrientes
'                '
'                For m = 0 To hanco.modulos.Count - 1
'                    For n = 0 To hanco.modulos(m).nodos.Count - 1
'                        hanco.modulos(m).nodos(n).corriente.Reset()
'                    Next
'                Next
'                '
'                'Tensión
'                '
'                hanco.tension.Reset()
'                '
'                'Temporizador
'                '
'                hanco.tempo.Reset()
'                '
'                'Sensores
'                '
'                For s = 0 To hanco.sensors.Count - 1
'                    '
'                    'Temperatura
'                    '
'                    hanco.sensors(s).temperatura.Reset()
'                    '
'                    'Humedada
'                    '
'                    hanco.sensors(s).humedad.Reset()
'                Next
'            End Sub
'        End Class

'    End Namespace


'End Namespace


'Namespace EPP

'    Public MustInherit Class Database
'        Sub New()

'        End Sub
'    End Class



'    Public MustInherit Class Model
'        Inherits Database

'        Public table As DataTable

'        Sub New()
'        End Sub
'    End Class



'    Public Class GuanteModel
'        Inherits Model


'        Sub New()
'        End Sub


'    End Class



'    Public Class MangaModel
'        Inherits Model

'        Sub New()
'        End Sub
'    End Class



'    Public Class MantaModel
'        Inherits Model

'        Sub New()

'        End Sub
'    End Class



'    Public Class BotaModel
'        Inherits Model
'        Sub New()

'        End Sub
'    End Class



'    Public Class CobertorModel
'        Inherits Model
'        Sub New()

'        End Sub
'    End Class


'End Namespace



Namespace Hanco


    Public Class ModuloModel
        Public Enum Selector
            Guantes
            Mangas
            Mantas
            Botas
            Cobertores
        End Enum

        Public Property Tipo As Selector
        Public Property Nombre As String
        Public Property Nodos As New List(Of NodoModel)
        Public Property NodosActivos As Integer() = {1, 2, 3, 4, 5, 6, 7, 8} ' Todos activos por defecto

        Sub New(cantidadNodos As Integer)
            For i As Integer = 1 To cantidadNodos
                Nodos.Add(New NodoModel(i))
            Next
        End Sub

        Public Function NodoPorId(id As Integer) As NodoModel
            Return Nodos.FirstOrDefault(Function(n) n.Id = id)
        End Function
    End Class

    Public Class NodoModel
        Public Property Id As Integer
        Public Property Nombre As String
        Public Property IsOn As Boolean
        Public Property HasEpp As Boolean
        Public Property IsOverCurrent As Boolean
        Public Property IsLeakageCurrent As Boolean
        Public Property Corriente As New CorrienteModel
        Public Property EPPAsignado As EPPInfo

        Sub New(id As Integer)
            Me.Id = id
            Me.Nombre = $"Nodo {id}"
        End Sub
    End Class

    Public Class EPPInfo
        Public Property Codigo As String
        Public Property Clase As String
        Public Property TensionPrueba As Single ' kV
        Public Property CorrienteFugaNominal As Single ' mA
        Public Property CorrienteFugaMaxima As Single ' mA
    End Class

    Public Class TensionModel
        Inherits ValModel
        Public Sub New()
            MyBase.New()
            minimum = 0
            maximum = 50 ' kV
        End Sub
    End Class

    Public Class CorrienteModel
        Inherits ValModel
        Public Sub New()
            MyBase.New()
            minimum = 0
            maximum = 50 ' mA (límite de sobrecorriente)
        End Sub
    End Class

    Public Class TemporizadorModel

        ' Eventos
        Public Event TiempoActualizado(tiempoRestante As TimeSpan)
        Public Event TiempoCumplido()
        Public Event TiempoIniciado()
        Public Event TiempoDetenido()

        ' Constantes
        Public Const INTERVALO_ACTUALIZACION As Integer = 100 ' ms
        Public Const TIEMPO_POR_DEFECTO As Integer = 60 ' segundos (1 minuto)

        ' Campos privados
        Private WithEvents _timer As Timer
        Private _tiempoInicio As DateTime
        Private _tiempoPausa As DateTime
        Private _tiempoAcumulado As TimeSpan
        Private _enPausa As Boolean

        ' Propiedades públicas
        Public Property TiempoTotal As Integer ' en segundos
        Public ReadOnly Property TiempoRestante As Integer ' en segundos
            Get
                If Not _enPausa AndAlso _timer.Enabled Then
                    Dim tiempoTranscurrido = (DateTime.Now - _tiempoInicio) + _tiempoAcumulado
                    Return Math.Max(0, TiempoTotal - CInt(tiempoTranscurrido.TotalSeconds))
                Else
                    Return Math.Max(0, TiempoTotal - CInt(_tiempoAcumulado.TotalSeconds))
                End If
            End Get
        End Property
        Public ReadOnly Property PorcentajeCompletado As Single
            Get
                If TiempoTotal <= 0 Then Return 0
                Return 1 - (TiempoRestante / TiempoTotal)
            End Get
        End Property
        Public ReadOnly Property EnEjecucion As Boolean
            Get
                Return _timer.Enabled
            End Get
        End Property
        Public ReadOnly Property EnPausa As Boolean
            Get
                Return _enPausa
            End Get
        End Property

        ' Constructor
        Public Sub New()
            _timer = New Timer()
            _timer.Interval = INTERVALO_ACTUALIZACION
            _tiempoAcumulado = TimeSpan.Zero
            _enPausa = False
            TiempoTotal = TIEMPO_POR_DEFECTO
        End Sub

        ' Métodos públicos
        Public Sub Iniciar()
            If Not _timer.Enabled Then
                _tiempoInicio = DateTime.Now
                _tiempoAcumulado = TimeSpan.Zero
                _timer.Start()
                _enPausa = False
                RaiseEvent TiempoIniciado()
            ElseIf _enPausa Then
                ' Reanudar desde pausa
                _tiempoAcumulado += (DateTime.Now - _tiempoPausa)
                _enPausa = False
                _timer.Start()
                RaiseEvent TiempoIniciado()
            End If
        End Sub

        Public Sub Pausar()
            If _timer.Enabled AndAlso Not _enPausa Then
                _tiempoPausa = DateTime.Now
                _timer.Stop()
                _enPausa = True
                RaiseEvent TiempoDetenido()
            End If
        End Sub

        Public Sub Detener()
            _timer.Stop()
            _tiempoAcumulado = TimeSpan.Zero
            _enPausa = False
            RaiseEvent TiempoDetenido()
        End Sub

        Public Sub Reiniciar()
            Detener()
            Iniciar()
        End Sub

        Public Sub Reset()
            Detener()
            TiempoTotal = TIEMPO_POR_DEFECTO
        End Sub

        ' Métodos privados
        Private Sub _timer_Tick(sender As Object, e As EventArgs) Handles _timer.Tick
            Dim tiempoRestante = Me.TiempoRestante
            Dim tiempoSpan = TimeSpan.FromSeconds(tiempoRestante)

            ' Notificar actualización
            RaiseEvent TiempoActualizado(tiempoSpan)

            ' Verificar si se completó el tiempo
            If tiempoRestante <= 0 Then
                Detener()
                RaiseEvent TiempoCumplido()
            End If
        End Sub

        ' Métodos de formato
        Public Function FormatoMMSS() As String
            Return TimeSpan.FromSeconds(TiempoRestante).ToString("mm\:ss")
        End Function

        Public Function FormatoHHMMSS() As String
            Return TimeSpan.FromSeconds(TiempoRestante).ToString("hh\:mm\:ss")
        End Function
    End Class

    Public MustInherit Class ValModel
        Public Property value As Single
        Public Property target As Single
        Public Property minimum As Single
        Public Property maximum As Single
        Public Property samples As New List(Of Single)

        Public Sub Reset()
            value = 0
            samples.Clear()
        End Sub
    End Class


End Namespace