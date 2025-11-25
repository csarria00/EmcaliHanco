Primero comenzar diciendo que este proyecto trata de un programa para ccontrolar un equipo HANCO que inyecta un tensión a unos EPPs para mirar cuánto corriente circula y determinar si el EPP falla o no, o si es apto para seguir en operación.

El software controla la funciones del equipo mediando comiunicación USB. Sin embargo, la parte más tediosa es la parte administrativa de la información los datos del ensayo para generar un informe.

¿Cuál es el flujo de operación?

1. Un cliente llega a laboratorio y le dice al operario que de desea hacer un ensayo a un EPP de guantes (puede ser también una manta, un par de botas o un cobertor).

2. El operario toma los datos del cliente (si es primera vez). Solicita los datos de la empresa y de la persona, la que ha ido al laboratorio o responsable (ver tbl_empresas, tbl_personas).

3. Una vez que se llena los datos de la empresa y de la persona. Se crean los datos del EPP (ver tbl_elementos). Cuando el EPP se crea, el operario crea una solicitud y genera un informe de solicitud y un informe de entrega de la solicitud. Para generar el informe se utiliza una plantilla de Excel en la que en una hoja se meten los datos correspondientes y en otra hoja sale el informe con un formato propio del laboratorio. Los datos que se van a la plantilla de Excel son (sólo como ejemplo en JSON):

{"SOLICITUD":{"Codigo":"SPG-251118-00675","FechaCreacion":"2025-11-18 17:19:05"},"EMPRESA":{"Codigo":"EMIC","NIT":"8903990034","RazonSocial":"EMCALI","Direccion":"CR 80 # 18 - 121","Empresa":"EMCALI","Ciudad":"CALI","Departamento":"VALLE","Pais":"COLOMBIA"},"RESPONSABLE":{"Codigo":"20799","Documento":"16763599","Nombre":"HENRY GARCÉS GARCÍA","Cargo":"TECNICO DE LABORATOR","Telefono":"8997330","Celular":"3165218269","CodigoEmpresa":"EMIC","Email":"hegarces@emcali.com.co"},"ENTREGA":{"Codigo":"20799","Documento":"16763599","Nombre":"HENRY GARCÉS GARCÍA","Cargo":"TECNICO DE LABORATOR","Telefono":"8997330","Celular":"3165218269","CodigoEmpresa":"EMIC","Email":"hegarces@emcali.com.co"},"ELEMENTO":{"Tipo":"Guantes","Serie":"305827-G10","Clase":"2","TipoEPP":"Guantes","Marca":"GATOX","Longitud":"380","Estado":"NUEVO"},"LABORATORIO":{"NombreFuncionario":"HENRY GARCÉS GARCÍA","Observaciones":"SOLICITUD ENSAYO EPP LAB"},"CANTIDADES":{"NumeroElementos":1,"NumeroEnsayosPendientes":0}}.

El informe de entrega también salen de estos datos JSON.

4. Una vez se ha creado la solicitud se puede generar un ensayo. Sólo si se generó la solicitud del EPP. Y qué es generar un ensayo? Dejar en lista (ver tbl_ensayos) como PENDIENTE para realizar el ensayo. 

5. El operario realizará el ensayo en el momento oportuno. Cuando se realiza el ensayo y termina se abre una ventana con el resumen de los datos. Cuáles datos?

La ventana que resumen los datos son:

Código de la solicitud
Código del ensayo
Coriente Nodo A, Corriente Nodo B, si el EPP es guantes o botas. Si es mantas o cobertores sólo el nodo A. 
El código del EPP en cada nodo (porque hay dos filas una para cada nodo si es guantes o botas), la tensión y la corriente de ensayo (por norma) la corriente +/- incertidumbre tantto en el nodo A y nodo B, o sólo nodo B.
Tensión promedio de la prueba +/- incertidumbre
Temperatura +/- incertidumbre
Humedad +/. incertidumbre
Duración de la prueba (en segundos).

La incertidumbre se calcula por medio de una plantilla Excel donde se meten 30 datos de cada parámetro, corriente nodo A, corriente nodo B, tensión, temperatura y humedad. cuando se meten los datos hay toda un cantidad de hojas de cáclulo que permiten entregar el valor dela incertidumbre por canal (y es lo que le interesa al programa).

6. Cuando finaliza el ensayo y se cierra la ventana de visualización de resultados se guarda los datos del ensayo (ver tbl_ensayos) y se guarda los datos del informe (no puede ser en una tabla con datos relacionados porque el informa no puede ser alterado de ninguna manera) y se previsualiza en una ventana. Esto se hace generando un html a partir del Excel en una ventana WinForm con WebViewer (creo que se llama en VB.net).

7. El informe debe ser APROBADO por una persona con otro rol de usuario. Si el informe no es aprobado, se puede generar un ensayo nuevo a partir del ensayo terminado. Compartirán el mismo código con un consecutivo adicional. Más adelante hablaremos de los códigos. Y si ese nuevo ensayo se ejecuta generará un informe relacionado con ese ensayo con el mismo código de informe pero con un consecutivo adicional. Si un informe se aprueba ya no se podrá generar más ensayos a partir de los códigos relacionados con ese EPP y ensayo. Si todos los informes se aprueban no se podrá generar más informes y ensayos y entonces la solicitud quedará cerrada. Dispoble para generar una nueva solicitud a ese mismo EPP.

8. El modelo VB.net del equipo que manejo es:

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
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
        End Function

    End Class

    Public Class HumedadModel
        Inherits ValModel
        Public Sub New()
            MyBase.New()
        End Sub

        Public Overrides Function ToString() As String
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Overloads Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
        End Function

    End Class

    Public Class TemperaturaModel
        Inherits ValModel
        Public Sub New()
            MyBase.New()
        End Sub

        Public Overrides Function ToString() As String
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Overloads Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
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
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
        End Function
    End Class

    Public Class CorrienteModel
        Inherits ValModel
        Public Sub New()
            MyBase.New()
        End Sub

        Public Overrides Function ToString() As String
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Overloads Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
        End Function

    End Class

    Public Class TensionModel
        Inherits ValModel
        Public Sub New()
            MyBase.New()
        End Sub

        Public Overrides Function ToString() As String
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Overloads Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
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
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Overloads Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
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
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Overloads Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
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

        Public Sub Reset()
            isSelected = False
            selectedIndex = Selector.None
        End Sub

        Public Overrides Function ToString() As String
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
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
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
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
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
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
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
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
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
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
            ' ToString placeholder
            Return String.Empty
        End Function

        Public Function ToJson() As String
            ' ToJson placeholder
            Return String.Empty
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

9. Para separar funcionalidades y tener modularidad a partir de que una variable se active se comienza el proceso de visulización de resultados, generación de informe de ensayos,etc. Esto con el fin de separar responsabilidades y poder testear la parte opertiva del equipo con los resultados de un ensayo e incluso simular unos resultados y mandarlo a ese bloque funcional.




Visión general
•	Aplicación WinForms para controlar y registrar ensayos eléctricos (Hanco).
•	Componentes principales: Main (navegación), HancoContentView (panel de control), ChartContentView (gráficas), HancoDataProcessor (lógica de trama y sincronización UI/modelo), HancoSimulator (simulador de dispositivo), HancoSamplesStore (almacén temporal con timestamps), modelos de dominio (HancoModel y submodelos), vistas de ensayos (EnsayosContentView, EnsayosResultadoView) e IncertidumbresModel (cálculo de incertidumbre).
•	Objetivo: ejecutar ensayos por nodos (individuales o pares), capturar corriente/tensión/sensores, visualizar series temporales, calcular resultados e incertidumbres y guardar reportes.
Arquitectura y ficheros clave
•	Main.vb — contenedor, navegación, envío de comandos (DeviceSend), inicialización de componentes.
•	HancoContentView.vb — UI de control por nodo (valores, estado, temporizador).
•	ChartContentView.vb (+ .TimeSeries.vb) — creación y actualización de charts (corriente, tensión, temp/hum), plotting por timestamps.
•	HancoDataProcessor.vb — interpreta tramas recibidas, actualiza modelo, charts y UI; controla temporizador de HOLD.
•	HancoSimulator.vb — genera tramas simuladas (READY, MODULE, STATUS, TESTDATA, TARGET_REACHED, TIME_COMPLETE, TEST_COMPLETE, SENSORS).
•	HancoSamplesStore.vb — almacena muestras con timestamps y marcas (EnsayoStart, TargetReached, HoldEnd, TestEnd).
•	EnsayosContentView.vb — asignación EPP a nodos (crea EnsayoConfig), interfaz para seleccionar ensayos desde BD.
•	EnsayosResultadoView.vb + IncertidumbresModel.vb — cálculo (simulado/Excel) de incertidumbres y presentación de resultado.
•	Modelos (HancoDomain): NodoModel, CorrienteModel, TensionModel, EnsayoConfigModel, EppModel, TempoModel, SensorModel, etc.
Flujo de trabajo (alto nivel)
1.	Preparación / asignación
•	Desde EnsayosContentView se selecciona un ensayo (fila de la vista vw_ensayos).
•	Al configurar se abre EnsayosFormView; al aceptar se crea EnsayoConfigModel y se asigna a HancoModel.Instance.nodos[n].
•	HancoModel.nodos[n].hasEpp = True y .isBusy = True; targets (corriente/tensión) se propagan al modelo.
•	Main.ActualizarInfoNodos actualiza títulos y etiquetas UI.
2.	Inicio del ensayo
•	Usuario pulsa BtnInit en Main. Valida modo REMOTO y límites.
•	Main construye y envía START (comando 0x50 0x53 0x01 + tensión).
•	HancoSamplesStore.Start(DateTime.Now) marca inicio de rampa (ensayoStart).
3.	Ejecución (real o simulado)
•	Dispositivo (real) o HancoSimulator envía tramas periódicas al puerto; Main.DecodeRxData recibe y pasa a HancoDataProcessor.ProcessData.
•	Tramas relevantes (códigos):
•	0x60 READY
•	0x80 Datos ensayo (corrientes por nodo + tensión)
•	0x89 Tensión objetivo alcanzada (START -> inicia tempo HOLD)
•	0x85 Tiempo cumplido
•	0x86 Ensayo completado
•	0x90 Sensores (temp/hum)
•	0x91 Estado nodos (bits)
•	0x88 Cambio de módulo, 0x87 respuesta modo, 0x81 ack STOP, etc.
•	HancoDataProcessor:
•	Decodifica corriente/tensión; actualiza HancoModel.nodos[logicalIndex].corriente.value, samples; guarda timestamped sample en HancoSamplesStore.
•	Llama ChartContentView.AddNodePointFromStore / AddTensionPointFromStore para plotear por tiempo (X = segundos desde EnsayoStart).
•	Actualiza etiquetas en Main (UpdateMainFormNodeDisplay) y en HancoContentView (UpdateFromModel / UpdateSingleNodeDisplay).
•	Al recibir 0x89 inicia un System.Timers.Timer de 1s (tempo) que decrementa remaining; marca TimeTargetReached en HancoSamplesStore.
•	Al cumplir time (0x85) guarda últimas muestras y grafica puntos finales.
4.	Finalización / resultados
•	GuardarMuestrasFinales extrae las últimas 10 muestras por nodo/tensión y las coloca en nodo.corriente.data / tension.data.
•	Se abren ventanas de resultados agrupadas por EnsayoId (CreateAndShowEnsayosResultado).
•	En EnsayosResultadoView:
•	Se carga _incertidumbreModel con las últimas muestras (Ia1..Ia10, V1..V10, T1..T5, H1..H5).
•	Se calcula incertidumbres (simulado o mediante plantilla Excel).
•	Se aplican criterios de aprobación (media + incertidumbre <= límite).
•	Se actualiza BD y se guarda registro de incertidumbres.
Protocolo de simulación (HancoSimulator)
•	Simulador reproduce secuencia realista:
•	SendHancoReady (0x60), SendHancoModule (0x88), SendNodeStatus (0x91 con máscara _nodeActiveMask).
•	StartSensorDataSequence envia varias tramas 0x90 con temp/hum.
•	StartRampUp y timer de simulación (interval ~50 ms):
•	Fase 1: rampa subida, incrementa _currentVoltage; al alcanzar target -> SendTargetReached (0x89).
•	Fase 2: HOLD, recoge corrientes por nodo con lógica de factor/ruido; al expirar SendTimeCompleted (0x85).
•	Fase 3: rampa bajada -> SendTestData y SendTestCompleted (0x86).
•	Mapeo nodos: simulador usa HancoMapping.NodePositionMap para escribir corrientes en bytes físicos; antes hubo desajuste y se corrigió para marcar bits por índice lógico.
Qué hemos mejorado (lista)
•	Temporizador y UI:
•	UpdateTimerDisplay ahora actualiza tanto LbClock (HancoContentView) como Main.LbClockAlt; aplica color según reglas.
•	TempoTimer_Elapsed implementado y sincronizado (Main + Hanco panel).
•	Mapeo y estados:
•	Corrección en HancoSimulator.InitializeNodeSimulationStates para marcar bits _nodeActiveMask por índice lógico (coincide con HancoDataProcessor).
•	Main.ActualizarInfoNodos actualizado para usar HancoMapping.NodePositionMap — coherencia entre HancoContentView y Main.
•	Almacenamiento y trazado temporal:
•	HancoSamplesStore: almacena muestras timestamped; marcas EnsayoStart, TargetReached, HoldEnd, TestEnd.
•	ChartContentView.TimeSeries: plot por X = segundos desde EnsayoStart; AddNodePointFromStore y AddTensionPointFromStore.
•	PlotFinalSamples: dibuja serie "FinalSamples" (puntos rojos) usando las últimas 10 muestras con sus timestamps.
•	Guardado y selección de muestras:
•	GuardarMuestrasFinales: guarda últimas 10 muestras en nodo.corriente.data y tension.data; actualiza nodo.corriente.maximum.
•	EnsayosResultadoView / IncertidumbresModel: usan esas 10 muestras para promedios y desviaciones; incertidumbre simulada implementada (k=2).
•	Ensayos / metadata:
•	EnsayosContentView: al asignar EPP ahora captura correctamente CodigoSolicitud (prioriza columna DataGridView) y rellena cfg.SolicitudCodigo; marca nodo.hasEpp = True.
•	Forzado de refresco UI (hancoContent.UpdateAllDisplays) tras asignación.
•	Coloreado:
•	Umbrales coloreado implementado:
•	current >= CorrienteFalla → naranja
•	current >= 40 mA → rojo
•	current < 20 mA → color por defecto
•	Aplicado en Main (LbNodeAltValue*) y en HancoContentView (LbNodeValue*, LbNodeMax*).
•	Simulación y controles:
•	BtnSim bloqueado mientras ensayo en curso.
•	Main_FormClosing y Main_FormClosing handler: pregunta al cerrar si hay ensayo; si confirma envía STOP y detiene ensayo; libera simulador.
•	Inicialización temp/hum:
•	ChartContentView.InitializeTempHumFromDb(30) carga 30 últimos registros de BD; Main llama a InitializeGraficoTempHum al iniciar la app y al iniciar cada ensayo.
Qué falta / siguientes mejoras recomendadas (informe y aprobación)
1.	Persistencia completa de timestamps de las 10 muestras finales
•	Actualmente las 10 muestras quedan en nodo.corriente.data (valores) y HancoSamplesStore tiene timestamps. Recomiendo añadir nodo.corriente.dataTimestamps (List(Of DateTime)) y sincronizar en GuardarMuestrasFinales para poder exportar / guardar en BD con correspondencia X–Y.
2.	Exportación e informe final
•	Incluir en el JSON/BD: EnsayoStart, TargetReached, HoldEnd, TestEnd, muestras con timestamps, CodigoSolicitud (garantizar campo en BD).
•	Generar PDF/plantilla con gráfica incluida (exportar imagen del chart).
3.	Marcas verticales en charts
•	Dibujar verticales (anotaciones) en X_target, X_hold_end, X_test_end usando HancoSamplesStore.TimeTargetReached/TimeHoldEnd/TimeTestEnd.
4.	Validación normativa y evidencia
•	Registrar unidades y conversiones (p. ej. CorrienteFalla viene de BD y/o en centésimas; estandarizar parsing).
•	Registrar y documentar criterio de aprobación y tolerancias; permitir configuración.
5.	Incertidumbre real (Excel)
•	Calidad: validar plantilla Excel, tests de lectura, evitar COM leaks; ofrecer fallback robusto.
6.	Robustez y límites
•	Limitar nº de puntos por serie (p. ej. 20k) para evitar memoria.
•	Mejor gestión de hilos: asegurar Dispose de timers y sincronización.
•	Manejo explícito de errores de comunicación y reintentos en DeviceSend.
7.	Tests y trazabilidad
•	Unit tests para DataProcessor (corrección trama), simulador, y mapeo lógico→físico.
•	Log detallado de eventos (inicio, target, muestras críticas, fallos).
8.	UX
•	Indicar bloqueos (modo sim/desconexión) en UI, mostrar diálogo de "esperando STOP" al cerrar con un timeout configurable.
•	Leyenda para "FinalSamples" y opción ON/OFF.
9.	Integración BD
•	Guardar muestras timestamped en la base (tbl_muestras) para trazabilidad.
•	Asegurar que EnsayosResultadoView guarda CodigoSolicitud correctamente en BD y en JSON final.
Breve checklist técnico (acciones prioritarias)
•	[ ] Añadir nodo.corriente.dataTimestamps y sincronizar en GuardarMuestrasFinales.
•	[ ] Marcar y dibujar anotaciones verticales en ChartContentView (usar HancoSamplesStore marks).
•	[ ] Exportar JSON/PDF con muestras timestamped y CodigoSolicitud real.
•	[ ] Añadir límites en series y liberar puntos antiguos.
•	[ ] Tests unitarios para mapeo y parsing CorrienteFalla.
•	[ ] Revisar plantilla Excel y añadir fallback seguro.