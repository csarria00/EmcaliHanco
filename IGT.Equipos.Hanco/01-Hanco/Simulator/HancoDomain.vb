Imports System.Globalization
Imports System.Text

Namespace HancoDomain


    ' Nuevas enumeraciones y clases de apoyo
    Public Enum EPPType
        Guante
        Bota
        Manga
        Manta
        Cobertor
        Desconocido
    End Enum


    Public MustInherit Class ValModel
        Public Property value As Single
        Public Property target As Single
        Public Property minimum As Single
        Public Property maximum As Single
        Public Property valueshot As Single
        Public Property average As Single
        Public Property samples As New List(Of Single)
        Public Property data As New List(Of Single)

        Public Sub New()
            value = 0.0F
            target = 0.0F
            minimum = 0.0F
            maximum = 0.0F
            valueshot = 0.0F
            average = 0.0F
        End Sub

        Public Sub Reset()
            value = 0.0F
            target = 0.0F
            valueshot = 0.0F
            minimum = 0.0F
            maximum = 0.0F
            samples.Clear()
            data.Clear()
        End Sub

        Public Sub Add(value As Single)
            Me.value = value
            samples.Add(value)
            If value > maximum Then maximum = value
            If samples.Count > 0 Then average = samples.Average()
        End Sub

        Public Function IsTrigger() As Boolean
            Return value >= target
        End Function

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO DE VALOR ===")
            sb.AppendLine($"Valor actual: {value:F3}")
            sb.AppendLine($"Objetivo: {target:F3}")
            sb.AppendLine($"Mínimo: {minimum:F3}")
            sb.AppendLine($"Máximo: {maximum:F3}")
            sb.AppendLine($"Valor shot: {valueshot:F3}")
            sb.AppendLine($"Promedio: {average:F3}")
            sb.AppendLine($"Muestra activa: {IsTrigger()}")
            sb.AppendLine($"Cantidad de muestras: {samples.Count}")
            If samples.Count > 0 Then
                sb.AppendLine($"Muestras: [{String.Join(", ", samples.Take(5).Select(Function(s) s.ToString("F3", CultureInfo.InvariantCulture)))}" &
                             If(samples.Count > 5, "...", "") & "]")
            End If
            Return sb.ToString()
        End Function

        Public Function ToJson() As String
            Dim culture As CultureInfo = CultureInfo.InvariantCulture

            Return $"{{" &
                   $"""value"": {value.ToString("F2", culture)}," &
                   $"""target"": {target.ToString("F2", culture)}," &
                   $"""minimum"": {minimum.ToString("F2", culture)}," &
                   $"""maximum"": {maximum.ToString("F2", culture)}," &
                   $"""valueshot"": {valueshot.ToString("F2", culture)}," &
                   $"""average"": {average.ToString("F2", culture)}," &
                   $"""sampleCount"": {samples.Count}," &
                   $"""isTrigger"": {IsTrigger().ToString().ToLower()}," &
                   $"""data"": [{String.Join(",", data.Select(Function(s) s.ToString("F2", culture)))}]" &
                   $"}}"
        End Function

        Private Function EscapeJsonString(value As String) As String
            If String.IsNullOrEmpty(value) Then Return ""
            Return value.Replace("""", "\""").Replace("\", "\\").Replace("/", "\/") _
                       .Replace(vbCr, "\r").Replace(vbLf, "\n").Replace(vbTab, "\t")
        End Function

    End Class

    Public Class HumedadModel
        Inherits ValModel
        Public Sub New()
            MyBase.New()
        End Sub

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO DE HUMEDAD ===")
            sb.AppendLine($"Valor actual: {value:F3}%")
            sb.AppendLine($"Objetivo: {target:F3}%")
            sb.AppendLine($"Mínimo: {minimum:F3}%")
            sb.AppendLine($"Máximo: {maximum:F3}%")
            sb.AppendLine($"Valor shot: {valueshot:F3}%")
            sb.AppendLine($"Promedio: {average:F3}%")
            sb.AppendLine($"Muestra activa: {IsTrigger()}")
            Return sb.ToString()
        End Function

        Public Overloads Function ToJson() As String
            Return MyBase.ToJson()
        End Function

    End Class

    Public Class TemperaturaModel
        Inherits ValModel
        Public Sub New()
            MyBase.New()
        End Sub

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO DE TEMPERATURA ===")
            sb.AppendLine($"Valor actual: {value:F3}°C")
            sb.AppendLine($"Objetivo: {target:F3}°C")
            sb.AppendLine($"Mínimo: {minimum:F3}°C")
            sb.AppendLine($"Máximo: {maximum:F3}°C")
            sb.AppendLine($"Valor shot: {valueshot:F3}°C")
            sb.AppendLine($"Promedio: {average:F3}°C")
            sb.AppendLine($"Muestra activa: {IsTrigger()}")
            Return sb.ToString()
        End Function


        Public Overloads Function ToJson() As String
            Return MyBase.ToJson()
        End Function
    End Class

    Public Class SensorModel
        Public Property temperatura As New TemperaturaModel()
        Public Property humedad As New HumedadModel()

        Public Sub New()
        End Sub

        Public Sub Reset()
            temperatura.Reset()
            humedad.Reset()
        End Sub

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO DE SENSOR ===")
            sb.AppendLine("TEMPERATURA:")
            sb.AppendLine(temperatura.ToString().Replace("=== MODELO DE TEMPERATURA ===" & Environment.NewLine, ""))
            sb.AppendLine("HUMEDAD:")
            sb.AppendLine(humedad.ToString().Replace("=== MODELO DE HUMEDAD ===" & Environment.NewLine, ""))
            Return sb.ToString()
        End Function

        Public Function ToJson() As String
            Return $"{{" &
                   $"""temperatura"": {temperatura.ToJson()}," &
                   $"""humedad"": {humedad.ToJson()}" &
                   $"}}"
        End Function
    End Class

    Public Class CorrienteModel
        Inherits ValModel
        Public Sub New()
            MyBase.New()
        End Sub

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO DE CORRIENTE ===")
            sb.AppendLine($"Valor actual: {value:F3}A")
            sb.AppendLine($"Objetivo: {target:F3}A")
            sb.AppendLine($"Mínimo: {minimum:F3}A")
            sb.AppendLine($"Máximo: {maximum:F3}A")
            sb.AppendLine($"Valor shot: {valueshot:F3}A")
            sb.AppendLine($"Promedio: {average:F3}A")
            sb.AppendLine($"Muestra activa: {IsTrigger()}")
            Return sb.ToString()
        End Function

        Public Overloads Function ToJson() As String
            Return MyBase.ToJson()
        End Function

    End Class

    Public Class TensionModel
        Inherits ValModel
        Public Sub New()
            MyBase.New()
        End Sub

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO DE TENSIÓN ===")
            sb.AppendLine($"Valor actual: {value:F3}V")
            sb.AppendLine($"Objetivo: {target:F3}V")
            sb.AppendLine($"Mínimo: {minimum:F3}V")
            sb.AppendLine($"Máximo: {maximum:F3}V")
            sb.AppendLine($"Valor shot: {valueshot:F3}V")
            sb.AppendLine($"Promedio: {average:F3}V")
            sb.AppendLine($"Muestra activa: {IsTrigger()}")
            Return sb.ToString()
        End Function

        Public Overloads Function ToJson() As String
            Return MyBase.ToJson()
        End Function
    End Class

    Public Class TempoModel
        Inherits ValModel
        Public Property elapsed As Integer = 0
        Public Property remaining As Integer

        Public Sub New()
            MyBase.New()
            elapsed = 0
            remaining = 0
        End Sub

        Public Sub Reset()
            MyBase.Reset()
            elapsed = 0
            remaining = 0
        End Sub

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO TEMPORAL ===")
            sb.AppendLine($"Tiempo transcurrido: {elapsed}s")
            sb.AppendLine($"Tiempo restante: {remaining}s")
            sb.AppendLine($"Valor actual: {value:F3}")
            sb.AppendLine($"Objetivo: {target:F3}")
            Return sb.ToString()
        End Function

        Public Overloads Function ToJson() As String
            Dim culture As CultureInfo = CultureInfo.InvariantCulture
            Return $"{{" &
                   $"""elapsed"": {elapsed}," &
                   $"""remaining"": {remaining}," &
                   $"""value"": {value.ToString("F2", culture)}," &
                   $"""target"": {target.ToString("F2", culture)}" &
                   $"}}"
        End Function

    End Class

    Public Class NodoModel
        Public Property id As Integer
        Public Property isOn As Boolean
        Public Property hasEpp As Boolean
        Public Property isBusy As Boolean
        Public Property isLeakageCurrent As Boolean
        Public Property isLeakageCurrentMaximum As Boolean
        Public Property isOverCurrent As Boolean
        Public Property isOverCurrentMaximum As Boolean
        Public Property corriente As New CorrienteModel()
        Public Property EnsayoConfig As EnsayoConfigModel ' Nueva propiedad



        Public Property EnsayoResultado As EnsayoResult
        Public Property HaFallado As Boolean
        Public Property EstaActivoEnEsteEnsayo As Boolean
        Public Property EsParDe As Integer = -1 ' -1 = sin par, índice del nodo par


        Public Sub New(id As Integer)
            Me.id = id
            Reset()
        End Sub

        Public Sub Reset()
            isOn = False
            hasEpp = False
            isBusy = False
            isLeakageCurrent = False
            isLeakageCurrentMaximum = False
            isOverCurrent = False
            isOverCurrentMaximum = False
            corriente.Reset()
            EnsayoConfig = Nothing ' Limpiar configuración al resetear
        End Sub


        ' Método para verificar si es un EPP que requiere par
        Public Function RequierePar() As Boolean
            Return EnsayoConfig.Epp IsNot Nothing AndAlso
               (EnsayoConfig.Epp.Tipo = EPPType.Guante OrElse
                EnsayoConfig.Epp.Tipo = EPPType.Bota OrElse
                EnsayoConfig.Epp.Tipo = EPPType.Manga)
        End Function

        Public Sub AsignarEnsayo(config As EnsayoConfigModel)
            EnsayoConfig = config
            hasEpp = (config IsNot Nothing)
            isBusy = hasEpp
        End Sub

        Public Sub Update()
            isLeakageCurrent = corriente.IsTrigger()
            isOverCurrent = corriente.value >= 50.0F

            ' Actualizar estado basado en el EPP si existe
            If EnsayoConfig IsNot Nothing Then
                hasEpp = True
                isBusy = True
            End If
        End Sub

        Public Sub AsignarResultadoEnsayo(corrienteMedia As Single, incertidumbre As Single,
                                    tensionAplicada As Single, tiempoEjecutado As Integer,
                                    aprobado As Boolean, observaciones As String)
            EnsayoResultado = New EnsayoResult(corrienteMedia, incertidumbre, tensionAplicada,
                                         tiempoEjecutado, aprobado, observaciones)
        End Sub

        Public Sub LimpiarResultadoEnsayo()
            EnsayoResultado = Nothing
        End Sub

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO DE NODO ===")
            sb.AppendLine($"ID: {id}")
            sb.AppendLine($"Encendido: {isOn}")
            sb.AppendLine($"Tiene EPP: {hasEpp}")
            sb.AppendLine($"Ocupado: {isBusy}")
            sb.AppendLine($"Fuga de corriente: {isLeakageCurrent}")
            sb.AppendLine($"Fuga de corriente máxima: {isLeakageCurrentMaximum}")
            sb.AppendLine($"Sobrecorriente: {isOverCurrent}")
            sb.AppendLine($"Sobrecorriente máxima: {isOverCurrentMaximum}")
            sb.AppendLine("CORRIENTE:")
            sb.AppendLine(corriente.ToString().Replace("=== MODELO DE CORRIENTE ===" & Environment.NewLine, ""))

            If EnsayoConfig IsNot Nothing Then
                sb.AppendLine($"CONFIGURACIÓN DE ENSAYO  {EnsayoConfig.Codigo}")
                sb.AppendLine(EnsayoConfig.ToString().Replace("=== CONFIGURACIÓN DE ENSAYO ===" & Environment.NewLine, ""))
            Else
                sb.AppendLine("Configuración de ensayo: No asignada")
            End If


            If EnsayoResultado IsNot Nothing Then
                sb.AppendLine($"RESULTADOS DEL ENSAYO {EnsayoConfig.Codigo}")
                sb.AppendLine(EnsayoResultado.ToString().Replace("=== CONFIGURACIÓN DE ENSAYO ===" & Environment.NewLine, ""))
            Else
                sb.AppendLine("Configuración de ensayo: No asignada")
            End If

            Return sb.ToString()
        End Function

        Public Overloads Function ToJson() As String
            Return $"{{" &
                   $"""id"": {id}," &
                   $"""isOn"": {isOn.ToString().ToLower()}," &
                   $"""hasEpp"": {hasEpp.ToString().ToLower()}," &
                   $"""isBusy"": {isBusy.ToString().ToLower()}," &
                   $"""isLeakageCurrent"": {isLeakageCurrent.ToString().ToLower()}," &
                   $"""isLeakageCurrentMaximum"": {isLeakageCurrentMaximum.ToString().ToLower()}," &
                   $"""isOverCurrent"": {isOverCurrent.ToString().ToLower()}," &
                   $"""isOverCurrentMaximum"": {isOverCurrentMaximum.ToString().ToLower()}," &
                   $"""corriente"": {corriente.ToJson()}," &
                   $"""ensayoConfig"": {If(EnsayoConfig IsNot Nothing, EnsayoConfig.ToJson(), "null")}," &
                   $"""ensayoResult"": {If(EnsayoResultado IsNot Nothing, EnsayoResultado.ToJson(), "null")}" &
                   $"}}"
        End Function
    End Class

    Public Class ModuloModel
        Public Enum Selector
            None = -1
            Guantes = 0
            Mantas = 1

        End Enum

        Public Property id As Integer
        Public Property isSelected As Boolean
        Public Property selectedIndex As Selector

        Public Sub New()
        End Sub


        'Public Property nodos As New List(Of NodoModel)

        'Public Sub New(nodoCount As Integer)
        '    For i As Integer = 1 To nodoCount
        '        nodos.Add(New NodoModel(i))
        '    Next
        '    Reset()
        'End Sub

        Public Sub Reset()
            isSelected = False
            selectedIndex = Selector.None
        End Sub

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO DE MÓDULO ===")
            sb.AppendLine($"ID: {id}")
            sb.AppendLine($"Seleccionado: {isSelected}")
            sb.AppendLine($"Índice seleccionado: {selectedIndex}")
            Return sb.ToString()
        End Function

        Public Function ToJson() As String
            Return $"{{" &
                   $"""id"": {id}," &
                   $"""isSelected"": {isSelected.ToString().ToLower()}," &
                   $"""selectedIndex"": ""{selectedIndex.ToString()}""" &
                   $"}}"
        End Function
    End Class

    Public Class EventosModel

        Public Enum ParadaPor
            None = 0
            Manual
            BajaPresion
            PuertaAbierta
            Sobrecorriente
            FallaTension
            ParadaPulsador
            FallaRxPC
            PerdidaComunicacion
            Tiempo
            Finalizacion
            Unknown
        End Enum

        Public Property message As String
        Public parada As EventosModel.ParadaPor

        Public Sub New()
            Reset()
        End Sub

        Public Sub Reset()
            message = ""
            parada = ParadaPor.None
        End Sub

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO DE EVENTOS ===")
            sb.AppendLine($"Mensaje: {If(String.IsNullOrEmpty(message), "Ninguno", message)}")
            sb.AppendLine($"Parada por: {parada}")
            Return sb.ToString()
        End Function

        Public Function ToJson() As String
            Return $"{{" &
                   $"""message"": ""{EscapeJsonString(message)}""," &
                   $"""parada"": ""{EscapeJsonString(parada.ToString())}""" &
                   $"}}"
        End Function

        Private Function EscapeJsonString(value As String) As String
            If String.IsNullOrEmpty(value) Then Return ""
            Return value.Replace("""", "\""").Replace("\", "\\").Replace("/", "\/") _
                       .Replace(vbCr, "\r").Replace(vbLf, "\n").Replace(vbTab, "\t")
        End Function
    End Class

    Public Class EppModel
        Public Property Id As Integer
        Public Property Codigo As String
        Public Property CodigoCompleto As String ' Incluye el sufijo -I o -D
        Public Property Tipo As String ' "Guantes", "Mantas", "Botas", "Cobertores"
        Public Property Clase As String
        Public Property Tension As String
        Public Property Marca As String
        Public Property AtributoEspecifico As String
        Public Property CorrienteFalla As String
        Public Property EnsayoId As Integer
        Public Property Lateralidad As String ' "I" (izquierdo), "D" (derecho), o vacío

        Public Sub New()
        End Sub

        Public Function Clone() As EppModel
            Return New EppModel() With {
                .Id = Me.Id,
                .Codigo = Me.Codigo,
                .CodigoCompleto = Me.CodigoCompleto,
                .Tipo = Me.Tipo,
                .Clase = Me.Clase,
                .Tension = Me.Tension,
                .Marca = Me.Marca,
                .AtributoEspecifico = Me.AtributoEspecifico,
                .CorrienteFalla = Me.CorrienteFalla,
                .EnsayoId = Me.EnsayoId,
                .Lateralidad = Me.Lateralidad
            }
        End Function

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO DE EPP ===")
            sb.AppendLine($"ID: {Id}")
            sb.AppendLine($"Código: {Codigo}")
            sb.AppendLine($"Código completo: {CodigoCompleto}")
            sb.AppendLine($"Tipo: {Tipo}")
            sb.AppendLine($"Clase: {Clase}")
            sb.AppendLine($"Tensión: {Tension}")
            sb.AppendLine($"Marca: {Marca}")
            sb.AppendLine($"Atributo específico: {AtributoEspecifico}")
            sb.AppendLine($"Corriente de falla: {CorrienteFalla}")
            sb.AppendLine($"ID de ensayo: {EnsayoId}")
            sb.AppendLine($"Lateralidad: {If(String.IsNullOrEmpty(Lateralidad), "No aplica", Lateralidad)}")
            Return sb.ToString()
        End Function

        Public Function ToJson() As String
            Return $"{{" &
                   $"""id"": {Id}," &
                   $"""codigo"": ""{EscapeJsonString(Codigo)}""," &
                   $"""codigoCompleto"": ""{EscapeJsonString(CodigoCompleto)}""," &
                   $"""tipo"": ""{EscapeJsonString(Tipo)}""," &
                   $"""clase"": ""{EscapeJsonString(Clase)}""," &
                   $"""tension"": ""{EscapeJsonString(Tension)}""," &
                   $"""marca"": ""{EscapeJsonString(Marca)}""," &
                   $"""atributoEspecifico"": ""{EscapeJsonString(AtributoEspecifico)}""," &
                   $"""corrienteFalla"": ""{EscapeJsonString(CorrienteFalla)}""," &
                   $"""ensayoId"": {EnsayoId}," &
                   $"""lateralidad"": ""{EscapeJsonString(Lateralidad)}""" &
                   $"}}"
        End Function

        Private Function EscapeJsonString(value As String) As String
            If String.IsNullOrEmpty(value) Then Return ""
            Return value.Replace("""", "\""").Replace("\", "\\").Replace("/", "\/") _
                       .Replace(vbCr, "\r").Replace(vbLf, "\n").Replace(vbTab, "\t")
        End Function
    End Class

    Public Class EnsayoConfigModel
        Public Property Id As Integer
        Public Property Codigo As String
        Public Property SolicitudId As Integer
        Public Property SolicitudCodigo As String
        Public Property ElementoId As Integer
        Public Property ElementoCodigo As String
        Public Property EstadoId As Integer
        Public Property NodoA As Integer?
        Public Property NodoB As Integer?
        Public Property Epp As EppModel
        Public Property FechaCreacion As DateTime
        Public Property Comentario As String

        Public Sub New()
            Epp = New EppModel()
        End Sub

        Public Function Clone() As EnsayoConfigModel
            Return New EnsayoConfigModel() With {
                .Id = Me.Id,
                .Codigo = Me.Codigo,
                .SolicitudId = Me.SolicitudId,
                .ElementoId = Me.ElementoId,
                .EstadoId = Me.EstadoId,
                .NodoA = Me.NodoA,
                .NodoB = Me.NodoB,
                .Epp = Me.Epp.Clone(),
                .FechaCreacion = Me.FechaCreacion
            }
        End Function

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== CONFIGURACIÓN DE ENSAYO ===")
            sb.AppendLine($"ID: {Id}")
            sb.AppendLine($"Código: {Codigo}")
            sb.AppendLine($"ID de solicitud: {SolicitudId}")
            sb.AppendLine($"Código de solicitud: {SolicitudCodigo}")
            sb.AppendLine($"ID de elemento: {ElementoId}")
            sb.AppendLine($"Código de elemento: {ElementoCodigo}")
            sb.AppendLine($"ID de estado: {EstadoId}")
            sb.AppendLine($"Nodo A: {If(NodoA.HasValue, NodoA.Value.ToString(), "No asignado")}")
            sb.AppendLine($"Nodo B: {If(NodoB.HasValue, NodoB.Value.ToString(), "No asignado")}")
            sb.AppendLine("EPP:")
            sb.AppendLine(Epp.ToString().Replace("=== MODELO DE EPP ===" & Environment.NewLine, ""))
            sb.AppendLine($"Fecha de creación: {FechaCreacion:yyyy-MM-dd HH:mm:ss}")
            Return sb.ToString()
        End Function

        Public Function ToJson() As String
            Return $"{{" &
                   $"""id"": {Id}," &
                   $"""codigo"": ""{EscapeJsonString(Codigo)}""," &
                   $"""solicitudId"": {SolicitudId}," &
                   $"""solicitudCodigo"": ""{EscapeJsonString(SolicitudCodigo)}""," &
                   $"""elementoId"": {ElementoId}," &
                   $"""elementoCodigo"": ""{EscapeJsonString(ElementoCodigo)}""," &
                   $"""estadoId"": {EstadoId}," &
                   $"""nodoA"": {If(NodoA.HasValue, NodoA.Value.ToString(), "null")}," &
                   $"""nodoB"": {If(NodoB.HasValue, NodoB.Value.ToString(), "null")}," &
                   $"""epp"": {Epp.ToJson()}," &
                   $"""fechaCreacion"": ""{FechaCreacion.ToString("yyyy-MM-dd HH:mm:ss")}""," &
                   $"""comentario"": ""{EscapeJsonString(Comentario)}""" &
                   $"}}"
        End Function

        Private Function EscapeJsonString(value As String) As String
            If String.IsNullOrEmpty(value) Then Return ""
            Return value.Replace("""", "\""").Replace("\", "\\").Replace("/", "\/") _
                       .Replace(vbCr, "\r").Replace(vbLf, "\n").Replace(vbTab, "\t")
        End Function
    End Class


    Public Class EnsayoResult
        Public Property Exitoso As Boolean
        Public Property CorrienteMaxima As Single
        Public Property TensionAplicada As Single
        Public Property TiempoEjecutado As Integer
        Public Property FechaHora As DateTime
        Public Property Observaciones As String
        Public Property CorrienteMedia As Single
        Public Property IncertidumbreCorriente As Single
        Public Property Aprobado As Boolean
        Public Property Resultado As String ' "C" (Conforme) o "NC" (No Conforme)
        Public Property Incertidumbre As IncertidumbresModel

        Public Sub New()
            FechaHora = DateTime.Now
            Exitoso = False
            Aprobado = False
            Resultado = "NC"
        End Sub

        Public Sub New(corrienteMedia As Single, incertidumbre As Single, tensionAplicada As Single,
               tiempoEjecutado As Integer, aprobado As Boolean, observaciones As String)
            Me.New()
            Me.CorrienteMedia = corrienteMedia
            Me.IncertidumbreCorriente = incertidumbre
            Me.TensionAplicada = tensionAplicada
            Me.TiempoEjecutado = tiempoEjecutado
            Me.Aprobado = aprobado
            Me.Exitoso = True
            Me.Observaciones = observaciones
            Me.Resultado = If(aprobado, "C", "NC")
            Me.CorrienteMaxima = corrienteMedia + incertidumbre
        End Sub

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()

            sb.AppendLine("=== RESULTADO DE ENSAYO ===")
            sb.AppendLine($"Éxito: {Exitoso}")
            sb.AppendLine($"Aprobado: {Aprobado}")
            sb.AppendLine($"Resultado: {Resultado}")
            sb.AppendLine($"Corriente Media: {CorrienteMedia:F2} mA")
            sb.AppendLine($"Incertidumbre Corriente: {IncertidumbreCorriente:F2} mA")
            sb.AppendLine($"Corriente Máxima: {CorrienteMaxima:F2} mA")
            sb.AppendLine($"Tensión Aplicada: {TensionAplicada:F1} kV")
            sb.AppendLine($"Tiempo Ejecutado: {TiempoEjecutado} s")
            sb.AppendLine($"Observaciones: {Observaciones}")
            sb.AppendLine($"Fecha/Hora: {FechaHora:yyyy-MM-dd HH:mm:ss}")

            If Incertidumbre IsNot Nothing Then
                sb.AppendLine()
                sb.AppendLine("=== DATOS DE INCERTIDUMBRE ===")
                sb.AppendLine($"Incertidumbre ID: {Incertidumbre.Id}")
                sb.AppendLine($"Ensayo ID: {Incertidumbre.EnsayoId}")
                sb.AppendLine($"Código: {Incertidumbre.CodigoEnsayo}")
            Else
                sb.AppendLine("Incertidumbre: No disponible")
            End If

            Return sb.ToString()
        End Function

        Public Function ToJson() As String
            Dim culture As CultureInfo = CultureInfo.InvariantCulture
            Return $"{{" &
                   $"""exitoso"": {Exitoso.ToString().ToLower()}," &
                   $"""corrienteMaxima"": {CorrienteMaxima.ToString("F2", culture)}," &
                   $"""tensionAplicada"": {TensionAplicada.ToString("F1", culture)}," &
                   $"""tiempoEjecutado"": {TiempoEjecutado}," &
                   $"""fechaHora"": ""{FechaHora.ToString("yyyy-MM-dd HH:mm:ss")}""," &
                   $"""observaciones"": ""{EscapeJsonString(Observaciones)}""," &
                   $"""corrienteMedia"": {CorrienteMedia.ToString("F2", culture)}," &
                   $"""incertidumbreCorriente"": {IncertidumbreCorriente.ToString("F2", culture)}," &
                   $"""aprobado"": {Aprobado.ToString().ToLower()}," &
                   $"""resultado"": ""{Resultado}""," &
                   $"""incertidumbre"": {If(Incertidumbre IsNot Nothing, Incertidumbre.ToJson(), "null")}" &
                   $"}}"
        End Function

        Private Function EscapeJsonString(value As String) As String
            If String.IsNullOrEmpty(value) Then Return ""
            Return value.Replace("""", "\""").Replace("\", "\\").Replace("/", "\/") _
                       .Replace(vbCr, "\r").Replace(vbLf, "\n").Replace(vbTab, "\t")
        End Function

    End Class

    Public NotInheritable Class HancoModel
        Private Shared ReadOnly _instance As New Lazy(Of HancoModel)(Function() New HancoModel())

        Public Shared ReadOnly Property Instance As HancoModel
            Get
                Return _instance.Value
            End Get
        End Property


        Public Enum ModoOperacion
            Local
            Remote
        End Enum

        Public Property isOn As Boolean = False
        Public Property isReady As Boolean
        Public Property isRunning As Boolean
        Public Property initialized As Boolean
        Public Property modo As ModoOperacion
        Public Property currentModulo As ModuloModel.Selector
        Public Property modulos As List(Of ModuloModel)
        Public Property nodos As List(Of NodoModel)
        Public Property tension As TensionModel
        Public Property tempo As TempoModel
        Public Property sensors As List(Of SensorModel)
        Public Property [event] As EventosModel


        ' Añadir propiedad para tolerancia de tensión
        Private _tensionTolerance As Single = 0.5F
        Public Property TensionTolerance As Single
            Get
                Return _tensionTolerance
            End Get
            Set(value As Single)
                _tensionTolerance = Math.Max(0.1F, Math.Min(5.0F, value))
            End Set
        End Property



        ' Hacer el constructor privado para Singleton
        Private Sub New()
            Const MODULE_COUNT As Integer = 2
            Const NODE_COUNT As Integer = 8
            Const SENSOR_COUNT As Integer = 2

            ' Inicialización (código existente)
            modulos = New List(Of ModuloModel)()
            For i As Integer = 0 To MODULE_COUNT - 1
                modulos.Add(New ModuloModel())
                modulos(i).id = i + 1
            Next

            nodos = New List(Of NodoModel)()
            For i As Integer = 1 To NODE_COUNT
                nodos.Add(New NodoModel(i))
            Next

            sensors = New List(Of SensorModel)()
            For i As Integer = 1 To SENSOR_COUNT
                sensors.Add(New SensorModel())
            Next

            tension = New TensionModel()
            tempo = New TempoModel()
            [event] = New EventosModel()

            ' Valores por defecto
            Reset()
        End Sub

        Public Sub Reset()
            isOn = True
            isReady = False
            isRunning = False
            initialized = False
            modo = ModoOperacion.Local
            currentModulo = ModuloModel.Selector.Guantes

            For Each modulo In modulos
                modulo.isSelected = (modulo.selectedIndex = currentModulo)
            Next

            For Each nodo In nodos
                nodo.Reset()
            Next


            tension.Reset()
            tempo.Reset()

            For Each sensor In sensors
                sensor.Reset()
            Next

            [event].Reset()
        End Sub

        Public Overrides Function ToString() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("=== MODELO PRINCIPAL HANCO ===")
            sb.AppendLine($"Encendido: {isOn}")
            sb.AppendLine($"Listo: {isReady}")
            sb.AppendLine($"Ejecutando: {isRunning}")
            sb.AppendLine($"Inicializado: {initialized}")
            sb.AppendLine($"Modo de operación: {modo}")
            sb.AppendLine($"Módulo actual: {currentModulo}")
            sb.AppendLine($"Tolerancia de tensión: {TensionTolerance:F1}V")

            sb.AppendLine()
            sb.AppendLine("TENSIÓN:")
            sb.AppendLine(tension.ToString().Replace("=== MODELO DE TENSIÓN ===" & Environment.NewLine, ""))

            sb.AppendLine()
            sb.AppendLine("TEMPORIZADOR:")
            sb.AppendLine(tempo.ToString().Replace("=== MODELO TEMPORAL ===" & Environment.NewLine, ""))

            sb.AppendLine()
            sb.AppendLine("MÓDULOS:")
            For Each modulo In modulos
                sb.AppendLine(modulo.ToString().Replace("=== MODELO DE MÓDULO ===" & Environment.NewLine, ""))
            Next

            sb.AppendLine()
            sb.AppendLine("NODOS:")
            For Each nodo In nodos
                sb.AppendLine(nodo.ToString().Replace("=== MODELO DE NODO ===" & Environment.NewLine, ""))
            Next

            sb.AppendLine()
            sb.AppendLine("SENSORES:")
            For Each sensor In sensors
                sb.AppendLine(sensor.ToString().Replace("=== MODELO DE SENSOR ===" & Environment.NewLine, ""))
            Next

            sb.AppendLine()
            sb.AppendLine("EVENTO:")
            sb.AppendLine([event].ToString().Replace("=== MODELO DE EVENTOS ===" & Environment.NewLine, ""))

            Return sb.ToString()
        End Function

        Public Function ToJson() As String
            Dim json As New StringBuilder()
            Dim culture As CultureInfo = CultureInfo.InvariantCulture

            json.AppendLine("{")
            ' Estado general del equipo
            json.AppendLine($"""isOn"": {isOn.ToString().ToLower()},")
            json.AppendLine($"""isReady"": {isReady.ToString().ToLower()},")
            json.AppendLine($"""isRunning"": {isRunning.ToString().ToLower()},")
            json.AppendLine($"""initialized"": {initialized.ToString().ToLower()},")
            json.AppendLine($"""modo"": ""{modo.ToString()}"",")
            json.AppendLine($"""currentModulo"": ""{currentModulo.ToString()}"",")
            json.AppendLine($"""tensionTolerance"": {TensionTolerance.ToString("F1", culture)},")

            ' Información de tensión
            json.AppendLine($"""tension"": {tension.ToJson()},")

            ' Información de temporizador
            json.AppendLine($"""tempo"": {tempo.ToJson()},")

            ' Módulos
            json.Append("""modulos"": [")
            For i As Integer = 0 To modulos.Count - 1
                json.Append(modulos(i).ToJson())
                If i < modulos.Count - 1 Then json.Append(",")
            Next
            json.AppendLine("],")

            ' Nodos (solo los que tienen EPP)
            json.Append("""nodos"": [")
            Dim nodosConEpp = nodos.Where(Function(n) n.hasEpp).ToList()
            For i As Integer = 0 To nodosConEpp.Count - 1
                json.Append(nodosConEpp(i).ToJson())
                If i < nodosConEpp.Count - 1 Then json.Append(",")
            Next
            json.AppendLine("],")

            ' Sensores
            json.Append("""sensors"": [")
            For i As Integer = 0 To sensors.Count - 1
                json.Append(sensors(i).ToJson())
                If i < sensors.Count - 1 Then json.Append(",")
            Next
            json.AppendLine("],")

            ' Eventos
            json.AppendLine($"""event"": {[event].ToJson()}")


            json.AppendLine("}")
            Return json.ToString()
        End Function


        ' Método para verificar si la tensión alcanzó el objetivo
        Public Function IsTensionTargetReached() As Boolean
            Return Math.Abs(tension.value - tension.target) <= TensionTolerance
        End Function


        Public Sub AsignarEnsayoANodo(ensayoConfig As EnsayoConfigModel)
            ' Para guantes y botas, determinar lateralidad basado en el orden de los nodos
            If ensayoConfig.Epp.Tipo = "Guantes" OrElse ensayoConfig.Epp.Tipo = "Botas" Then
                If ensayoConfig.NodoA.HasValue AndAlso ensayoConfig.NodoB.HasValue Then
                    If ensayoConfig.NodoA.Value < ensayoConfig.NodoB.Value Then
                        ' Nodo A es izquierdo, Nodo B es derecho
                        ensayoConfig.Epp.Lateralidad = "I"
                        ensayoConfig.Epp.CodigoCompleto = ensayoConfig.Epp.Codigo & "-I"

                        ' Para el segundo nodo creamos una copia con lateralidad derecha
                        Dim eppDerecho As New EppModel()
                        eppDerecho = ensayoConfig.Epp.Clone() ' Necesitarás implementar Clone()
                        eppDerecho.Lateralidad = "D"
                        eppDerecho.CodigoCompleto = ensayoConfig.Epp.Codigo & "-D"

                        ' Asignar nodo A (izquierdo)
                        Dim nodoA = nodos.FirstOrDefault(Function(n) n.id = ensayoConfig.NodoA.Value)
                        If nodoA IsNot Nothing Then
                            nodoA.AsignarEnsayo(ensayoConfig)
                        End If

                        ' Asignar nodo B (derecho) con el EPP derecho
                        Dim nodoB = nodos.FirstOrDefault(Function(n) n.id = ensayoConfig.NodoB.Value)
                        If nodoB IsNot Nothing Then
                            Dim configDerecho As New EnsayoConfigModel()
                            configDerecho = ensayoConfig.Clone() ' Necesitarás implementar Clone()
                            configDerecho.Epp = eppDerecho
                            configDerecho.NodoA = Nothing ' Solo tiene un nodo
                            nodoB.AsignarEnsayo(configDerecho)
                        End If

                        Return
                    Else
                        ' Nodo A es derecho, Nodo B es izquierdo
                        ensayoConfig.Epp.Lateralidad = "D"
                        ensayoConfig.Epp.CodigoCompleto = ensayoConfig.Epp.Codigo & "-D"

                        ' Para el segundo nodo creamos una copia con lateralidad izquierda
                        Dim eppIzquierdo As New EppModel()
                        eppIzquierdo = ensayoConfig.Epp.Clone()
                        eppIzquierdo.Lateralidad = "I"
                        eppIzquierdo.CodigoCompleto = ensayoConfig.Epp.Codigo & "-I"

                        ' Asignar nodo A (derecho)
                        Dim nodoA = nodos.FirstOrDefault(Function(n) n.id = ensayoConfig.NodoA.Value)
                        If nodoA IsNot Nothing Then
                            nodoA.AsignarEnsayo(ensayoConfig)
                        End If

                        ' Asignar nodo B (izquierdo) con el EPP izquierdo
                        Dim nodoB = nodos.FirstOrDefault(Function(n) n.id = ensayoConfig.NodoB.Value)
                        If nodoB IsNot Nothing Then
                            Dim configIzquierdo As New EnsayoConfigModel()
                            configIzquierdo = ensayoConfig.Clone()
                            configIzquierdo.Epp = eppIzquierdo
                            configIzquierdo.NodoA = Nothing
                            nodoB.AsignarEnsayo(configIzquierdo)
                        End If

                        Return
                    End If
                End If
            Else
                If ensayoConfig.NodoA.Value Then
                    ' Nodo A es izquierdo, Nodo B es derecho
                    ensayoConfig.Epp.Lateralidad = ""
                    ensayoConfig.Epp.CodigoCompleto = ensayoConfig.Epp.Codigo

                    ' Asignar nodo A (izquierdo)
                    Dim nodoA = nodos.FirstOrDefault(Function(n) n.id = ensayoConfig.NodoA.Value)
                    If nodoA IsNot Nothing Then
                        nodoA.AsignarEnsayo(ensayoConfig)
                    End If
                End If

            End If
        End Sub

        Public Function ObtenerNodosConEpp() As List(Of NodoModel)
            Return nodos.Where(Function(n) n.hasEpp).ToList()
        End Function

        Public Function ObtenerEnsayoPorNodo(nodoId As Integer) As EnsayoConfigModel
            Return nodos.FirstOrDefault(Function(n) n.id = nodoId)?.EnsayoConfig
        End Function




        ' En HancoModel class
        Public Function ObtenerParesDeGuantes() As List(Of (NodoModel, NodoModel))
            Dim pares = New List(Of (NodoModel, NodoModel))()
            Dim nodosConEpp = nodos.Where(Function(n) n.hasEpp).ToList()
            Dim nodosProcesados As New List(Of Integer)()

            For i = 0 To nodosConEpp.Count - 1
                Dim nodoA = nodosConEpp(i)
                If nodosProcesados.Contains(nodoA.id) Then Continue For

                ' Buscar el par (mismo código de EPP pero diferente lateralidad)
                For j = i + 1 To nodosConEpp.Count - 1
                    Dim nodoB = nodosConEpp(j)
                    If nodosProcesados.Contains(nodoB.id) Then Continue For

                    If nodoA.EnsayoConfig IsNot Nothing AndAlso nodoB.EnsayoConfig IsNot Nothing AndAlso
               nodoA.EnsayoConfig.Epp.Codigo = nodoB.EnsayoConfig.Epp.Codigo AndAlso
               nodoA.EnsayoConfig.Epp.Lateralidad <> nodoB.EnsayoConfig.Epp.Lateralidad Then

                        pares.Add((nodoA, nodoB))
                        nodosProcesados.Add(nodoA.id)
                        nodosProcesados.Add(nodoB.id)
                        Exit For
                    End If
                Next
            Next

            Return pares
        End Function

        Public Function ObtenerEppIndividuales() As List(Of NodoModel)
            Dim individuales = New List(Of NodoModel)()
            Dim nodosConEpp = nodos.Where(Function(n) n.hasEpp).ToList()
            Dim nodosEnPares = ObtenerParesDeGuantes().SelectMany(Function(p) New Integer() {p.Item1.id, p.Item2.id}).ToList()

            For Each nodo In nodosConEpp
                If Not nodosEnPares.Contains(nodo.id) Then
                    individuales.Add(nodo)
                End If
            Next

            Return individuales
        End Function

        Public Function TodosLosNodosFallaron() As Boolean
            Return nodos.Where(Function(n) n.hasEpp).All(Function(n) n.isOverCurrent OrElse n.isLeakageCurrentMaximum)
        End Function

        Public Function HaySobrecorrientes() As Boolean
            Return nodos.Any(Function(n) n.isOverCurrent)
        End Function

    End Class

End Namespace

