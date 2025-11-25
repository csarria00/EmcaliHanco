Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading.Tasks
Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.HancoDomain
Imports Microsoft.Office.Interop.Excel

Public Class EnsayosResultadoView
    Inherits Form

    Private _nodoA As Integer
    Private _nodoB As Integer
    Private _fallaA As Boolean
    Private _fallaB As Boolean
    Private ReadOnly _hancoModel As HancoModel = HancoModel.Instance
    Private _incertidumbreModel As IncertidumbresModel
    Private _calculandoIncertidumbres As Boolean = False
    Private _ensayoId As Integer
    Private _ensayoConfig As EnsayoConfigModel

    ' Nuevas propiedades para criterios de aprobación
    Private _aprobadoA As Boolean = False
    Private _aprobadoB As Boolean = False
    Private _observacionA As String = ""
    Private _observacionB As String = ""
    Private _comentarioGeneral As String = ""

    ' Nuevas propiedades para gestión de comentarios
    Private _comentariosModificados As Boolean = False
    Private _timerGuardado As System.Windows.Forms.Timer

    Public Sub New(nodoA As Integer, nodoB As Integer, fallaA As Boolean, fallaB As Boolean)
        ' Validar que los nodos existan
        If nodoA < 0 OrElse nodoA >= _hancoModel.nodos.Count Then
            MessageBox.Show("Nodo A inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Return
        End If
        If nodoB >= 0 AndAlso nodoB >= _hancoModel.nodos.Count Then
            MessageBox.Show("Nodo B inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Return
        End If

        _nodoA = nodoA
        _nodoB = nodoB
        _fallaA = fallaA
        _fallaB = fallaB

        ' Obtener configuración del ensayo
        If _hancoModel.nodos(_nodoA).EnsayoConfig IsNot Nothing Then
            _ensayoConfig = _hancoModel.nodos(_nodoA).EnsayoConfig
            _ensayoId = _ensayoConfig.Id
        End If

        ' Inicializar modelo de incertidumbres
        _incertidumbreModel = New IncertidumbresModel()

        InitializeComponent()
    End Sub

    Private Sub EnsayosResultadoView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Inicializar timer para guardado automático
        _timerGuardado = New System.Windows.Forms.Timer()
        _timerGuardado.Interval = 2000 ' 2 segundos
        _timerGuardado.Enabled = False
        AddHandler _timerGuardado.Tick, AddressOf TimerGuardado_Tick

        CalcularYMostrarResultadosAsync()
    End Sub

    Private Async Sub CalcularYMostrarResultadosAsync()
        Try
            ConfigureUIForCalculation()

            ' Paso 1: Calcular incertidumbres (simulado)
            Dim exito As Boolean = Await CalcularIncertidumbresAsync()
            If exito Then
                Logger.Instance.Write($"Incertidumbres calculadas (simulado) para ensayo {_ensayoId}", LogModel.LogType.Info)

                ' Paso 2: Aplicar criterios de aprobación
                AplicarCriteriosAprobacion()

                ' Paso 3: Asignar resultados a los nodos (usa últimas 10 muestras si existen)
                AsignarResultadosANodos()

                ' Paso 4: Actualizar ensayo en BD con estado REALIZADO
                exito = Await ActualizarEnsayoEnBDAsync()
                If exito Then
                    ' Paso 5: Guardar incertidumbres
                    exito = Await GuardarIncertidumbresAsync()
                    If exito Then
                        ' Paso 6: Mostrar resultados
                        Invoke(Sub()
                                   MostrarResultadosConIncertidumbres()
                               End Sub)
                        Invoke(Sub() NotifyLayout.ShowMessage("Ensayo finalizado correctamente", App.AlertType.Success))
                    Else
                        Invoke(Sub() NotifyLayout.ShowMessage("Error al guardar incertidumbres", App.AlertType.Error))
                    End If
                Else
                    Invoke(Sub() NotifyLayout.ShowMessage("Error al actualizar ensayo", App.AlertType.Error))
                End If
            Else
                ' Si falló el cálculo, loguear y continuar (incertidumbre simulada)
                Logger.Instance.Write($"Falló cálculo de incertidumbres, se usarán valores simulados (ensayo {_ensayoId})", LogModel.LogType.Info)
                Invoke(Sub() NotifyLayout.ShowMessage("Error al calcular incertidumbres (usando valores simulados)", App.AlertType.Warning))
            End If
        Catch ex As Exception
            Invoke(Sub()
                       MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                       Me.Close()
                   End Sub)
        Finally
            Invoke(Sub()
                       _calculandoIncertidumbres = False
                       Me.Cursor = Cursors.Default
                       Me.Enabled = True
                   End Sub)
        End Try
    End Sub

    Private Sub ConfigureUIForCalculation()
        _calculandoIncertidumbres = True
        Me.Cursor = Cursors.WaitCursor
        Me.Enabled = False
        NotifyLayout.ShowMessage("Calculando resultados del ensayo...", App.AlertType.Warning)
    End Sub

    Private Async Function CalcularIncertidumbresAsync() As Task(Of Boolean)
        Return Await Task.Run(Function()
                                  Try
                                      CargarDatosIncertidumbres()
                                      Return _incertidumbreModel.CalcularIncertidumbresSimulado()
                                  Catch ex As Exception
                                      Debug.WriteLine($"Error calculando incertidumbres: {ex.Message}")
                                      Return False
                                  End Try
                              End Function)
    End Function

    Private Sub CargarDatosIncertidumbres()
        ' Configurar información básica
        _incertidumbreModel.EnsayoId = _ensayoId
        If _ensayoConfig IsNot Nothing Then
            _incertidumbreModel.CodigoEnsayo = _ensayoConfig.Codigo
        End If

        ' Cargar datos del nodo A
        _incertidumbreModel.Na = _nodoA + 1
        _incertidumbreModel.CargarDesdeNodo(_hancoModel.nodos(_nodoA), "A")

        ' Cargar datos del nodo B si existe
        If _nodoB >= 0 Then
            _incertidumbreModel.Nb = _nodoB + 1
            _incertidumbreModel.CargarDesdeNodo(_hancoModel.nodos(_nodoB), "B")
        End If

        ' Cargar datos de tensión
        _incertidumbreModel.CargarDesdeTension(_hancoModel.tension)

        ' Cargar datos de sensores
        Dim sensorIndex As Integer = If(_hancoModel.currentModulo = ModuloModel.Selector.Guantes, 0, 1)
        If sensorIndex < _hancoModel.sensors.Count Then
            _incertidumbreModel.CargarDesdeSensor(_hancoModel.sensors(sensorIndex))
        End If
    End Sub

    Private Sub AplicarCriteriosAprobacion()
        ' Aplicar criterio para nodo A
        _aprobadoA = AplicarCriterioAprobacion(_nodoA, _incertidumbreModel.Ima, _incertidumbreModel.Isda)
        _observacionA = If(_aprobadoA, "APROBADO", "NO APROBADO")

        ' Aplicar criterio para nodo B si existe
        If _nodoB >= 0 Then
            _aprobadoB = AplicarCriterioAprobacion(_nodoB, _incertidumbreModel.Imb, _incertidumbreModel.Isdb)
            _observacionB = If(_aprobadoB, "APROBADO", "NO APROBADO")
        End If

        ' Considerar fallas eléctricas
        If _fallaA Then
            _aprobadoA = False
            _observacionA = "FALLA ELÉCTRICA"
        End If

        If _nodoB >= 0 AndAlso _fallaB Then
            _aprobadoB = False
            _observacionB = "FALLA ELÉCTRICA"
        End If
    End Sub

    Private Function AplicarCriterioAprobacion(nodoIndex As Integer, corrienteMedia As Single, incertidumbre As Single) As Boolean
        Dim nodo = _hancoModel.nodos(nodoIndex)

        ' Si hay sobrecorriente, automáticamente no aprueba
        If nodo.isOverCurrent Then Return False

        ' Obtener corriente límite de la norma
        Dim corrienteLimite As Single = nodo.corriente.target

        ' [Criterio de APROBACIÓN]
        ' La corriente media más la incertidumbre debe ser menor o igual a la corriente límite
        Dim criterioAprobacion = (corrienteMedia + incertidumbre) <= corrienteLimite

        Return criterioAprobacion
    End Function

    Private Sub AsignarResultadosANodos()
        ' Asignar resultado al nodo A
        Dim nodoA = _hancoModel.nodos(_nodoA)
        If nodoA.EnsayoResultado Is Nothing Then
            nodoA.EnsayoResultado = New EnsayoResult()
        End If

        ' Promedio de últimas muestras (si hay data) --> usa .data guardado por GuardarMuestrasFinales
        Dim avgA As Single = 0.0F
        Dim maxA As Single = 0.0F
        If nodoA.corriente IsNot Nothing AndAlso nodoA.corriente.data IsNot Nothing AndAlso nodoA.corriente.data.Count > 0 Then
            avgA = CSng(nodoA.corriente.data.Average())
            maxA = CSng(nodoA.corriente.data.Max())
        ElseIf _incertidumbreModel IsNot Nothing Then
            avgA = _incertidumbreModel.Ima
            maxA = avgA + _incertidumbreModel.Isda
        End If

        nodoA.EnsayoResultado.Exitoso = True
        nodoA.EnsayoResultado.CorrienteMedia = avgA
        nodoA.EnsayoResultado.IncertidumbreCorriente = If(_incertidumbreModel IsNot Nothing, _incertidumbreModel.Isda, 0.0F)
        nodoA.EnsayoResultado.CorrienteMaxima = maxA
        nodoA.EnsayoResultado.TensionAplicada = If(_hancoModel.tension.data IsNot Nothing AndAlso _hancoModel.tension.data.Count > 0, _hancoModel.tension.data.Average(), _incertidumbreModel.Vm)
        nodoA.EnsayoResultado.TiempoEjecutado = _hancoModel.tempo.target
        nodoA.EnsayoResultado.Aprobado = _aprobadoA AndAlso Not _fallaA
        nodoA.EnsayoResultado.Resultado = If(_aprobadoA AndAlso Not _fallaA, "C", "NC")
        nodoA.EnsayoResultado.Observaciones = _observacionA
        nodoA.EnsayoResultado.FechaHora = DateTime.Now
        nodoA.EnsayoResultado.Incertidumbre = _incertidumbreModel

        ' Nodo B si existe (mismo enfoque)
        If _nodoB >= 0 Then
            Dim nodoB = _hancoModel.nodos(_nodoB)
            If nodoB.EnsayoResultado Is Nothing Then nodoB.EnsayoResultado = New EnsayoResult()

            Dim avgB As Single = 0.0F
            Dim maxB As Single = 0.0F
            If nodoB.corriente IsNot Nothing AndAlso nodoB.corriente.data IsNot Nothing AndAlso nodoB.corriente.data.Count > 0 Then
                avgB = CSng(nodoB.corriente.data.Average())
                maxB = CSng(nodoB.corriente.data.Max())
            ElseIf _incertidumbreModel IsNot Nothing Then
                avgB = _incertidumbreModel.Imb
                maxB = avgB + _incertidumbreModel.Isdb
            End If

            nodoB.EnsayoResultado.Exitoso = True
            nodoB.EnsayoResultado.CorrienteMedia = avgB
            nodoB.EnsayoResultado.IncertidumbreCorriente = If(_incertidumbreModel IsNot Nothing, _incertidumbreModel.Isdb, 0.0F)
            nodoB.EnsayoResultado.CorrienteMaxima = maxB
            nodoB.EnsayoResultado.TensionAplicada = If(_hancoModel.tension.data IsNot Nothing AndAlso _hancoModel.tension.data.Count > 0, _hancoModel.tension.data.Average(), _incertidumbreModel.Vm)
            nodoB.EnsayoResultado.TiempoEjecutado = _hancoModel.tempo.target
            nodoB.EnsayoResultado.Aprobado = _aprobadoB AndAlso Not _fallaB
            nodoB.EnsayoResultado.Resultado = If(_aprobadoB AndAlso Not _fallaB, "C", "NC")
            nodoB.EnsayoResultado.Observaciones = _observacionB
            nodoB.EnsayoResultado.FechaHora = DateTime.Now
            nodoB.EnsayoResultado.Incertidumbre = _incertidumbreModel
        End If
    End Sub

    Private Sub MostrarResultadosConIncertidumbres()
        Try
            ' Intentar asegurar que _ensayoConfig tiene SolicitudCodigo; si no, buscar en HancoModel
            If (_ensayoConfig Is Nothing OrElse String.IsNullOrWhiteSpace(_ensayoConfig.SolicitudCodigo)) AndAlso _ensayoId > 0 Then
                Try
                    For i As Integer = 0 To _hancoModel.nodos.Count - 1
                        Dim n = _hancoModel.nodos(i)
                        If n IsNot Nothing AndAlso n.EnsayoConfig IsNot Nothing AndAlso n.EnsayoConfig.Id = _ensayoId Then
                            _ensayoConfig = n.EnsayoConfig
                            Exit For
                        End If
                    Next
                Catch
                End Try
            End If

            If _ensayoConfig IsNot Nothing Then
                LbCodeSolicitud.Text = If(String.IsNullOrWhiteSpace(_ensayoConfig.SolicitudCodigo), _ensayoConfig.SolicitudId.ToString(), _ensayoConfig.SolicitudCodigo)
                LbCodeEnsayo.Text = _ensayoConfig.Codigo
            Else
                LbCodeSolicitud.Text = $"ID {_ensayoId}"
            End If

            ' Datos generales
            LbGenTension.Text = _incertidumbreModel.ObtenerTensionFormateada()
            LbGenDuracion.Text = $"{_hancoModel.tempo.target} s"
            LbGenTemperatura.Text = _incertidumbreModel.ObtenerTemperaturaFormateada()
            LbGenHumedad.Text = _incertidumbreModel.ObtenerHumedadFormateada()

            ' Nodo A si existe
            If _nodoA >= 0 Then
                ' Obtener configuración del ensayo
                If _hancoModel.nodos(_nodoA).EnsayoConfig IsNot Nothing Then
                    _ensayoConfig = _hancoModel.nodos(_nodoA).EnsayoConfig
                    _ensayoId = _ensayoConfig.Id
                End If

                ' Cargar datos del nodo A
                If _ensayoConfig?.Epp IsNot Nothing Then
                    Dim epp = _ensayoConfig.Epp

                    ' Nodo A
                    LbNodo1.Text = $"{_nodoA + 1}"
                    LbElemento1.Text = epp.CodigoCompleto
                    LbClase1.Text = epp.Clase
                    LbTension1.Text = epp.Tension
                    LbFalla1.Text = epp.CorrienteFalla
                    LbCorriente1.Text = _incertidumbreModel.ObtenerCorrienteFormateada("A")
                    LbComment1.Text = _observacionA

                    ' Configurar colores según resultado
                    Dim colorFondoA = If(_aprobadoA AndAlso Not _fallaA, Color.FromArgb(200, 255, 200), Color.FromArgb(255, 200, 200))
                    Dim colorTextoA = If(_aprobadoA AndAlso Not _fallaA, Color.DarkGreen, Color.DarkRed)
                    LbCorriente1.BackColor = colorFondoA
                    PnCorriente1.BackColor = colorFondoA
                    LbComment1.ForeColor = colorTextoA
                End If
            End If

            ' Nodo B si existe
            If _nodoB >= 0 Then
                ' Obtener configuración del ensayo
                If _hancoModel.nodos(_nodoB).EnsayoConfig IsNot Nothing Then
                    _ensayoConfig = _hancoModel.nodos(_nodoB).EnsayoConfig
                    _ensayoId = _ensayoConfig.Id
                End If

                If _ensayoConfig?.Epp IsNot Nothing Then
                    Dim epp = _ensayoConfig.Epp

                    LbNodo2.Text = $"{_nodoB + 1}"
                    LbElemento2.Text = epp.CodigoCompleto ' Mismo EPP
                    LbClase2.Text = epp.Clase
                    LbTension2.Text = epp.Tension
                    LbFalla2.Text = epp.CorrienteFalla
                    LbCorriente2.Text = _incertidumbreModel.ObtenerCorrienteFormateada("B")
                    LbComment2.Text = _observacionB

                    Dim colorFondoB = If(_aprobadoB AndAlso Not _fallaB, Color.FromArgb(200, 255, 200), Color.FromArgb(255, 200, 200))
                    Dim colorTextoB = If(_aprobadoB AndAlso Not _fallaB, Color.DarkGreen, Color.DarkRed)
                    LbCorriente2.BackColor = colorFondoB
                    PnCorriente2.BackColor = colorFondoB
                    LbComment2.ForeColor = colorTextoB
                End If
            Else
                ' Ocultar sección del nodo B
                LbNodo2.Visible = False
                LbElemento2.Visible = False
                LbClase2.Visible = False
                LbTension2.Visible = False
                LbFalla2.Visible = False
                LbCorriente2.Visible = False
                LbComment2.Visible = False
                PnCorriente2.Visible = False
            End If

            ' Comentario general
            LbComment.Text = $"Resultados: Nodo A {_observacionA}" & If(_nodoB >= 0, $", Nodo B {_observacionB}", "")
        Catch ex As Exception
            MessageBox.Show($"Error cargando datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ActualizarComentariosEnModelo()
        ' Actualizar comentario del nodo A
        Dim nodoA = _hancoModel.nodos(_nodoA)
        If nodoA.EnsayoResultado IsNot Nothing Then
            nodoA.EnsayoResultado.Observaciones = _observacionA
        End If

        ' Actualizar comentario del nodo B si existe
        If _nodoB >= 0 Then
            Dim nodoB = _hancoModel.nodos(_nodoB)
            If nodoB.EnsayoResultado IsNot Nothing Then
                nodoB.EnsayoResultado.Observaciones = _observacionB
            End If
        End If

        ' Actualizar comentario general en el ensayo config
        If _ensayoConfig IsNot Nothing Then
            _ensayoConfig.Comentario = LbComment.Text
        End If
    End Sub

    Private Async Function ActualizarEnsayoEnBDAsync() As Task(Of Boolean)
        Return Await Task.Run(Function()
                                  Try
                                      Dim db As New DatabaseMySQL()

                                      ' Primero obtener el ID del estado "REALIZADO"
                                      Dim estadoRealizadoId As Integer = ObtenerIdEstadoRealizado(db)
                                      If estadoRealizadoId = 0 Then
                                          Debug.WriteLine("No se encontró el estado REALIZADO en la base de datos")
                                          Return False
                                      End If

                                      ' Construir la consulta UPDATE
                                      db.Update("tbl_ensayos")

                                      ' Configurar nodo A
                                      db.Set("na", (_nodoA + 1).ToString())
                                      db.Set("Ima", _incertidumbreModel.Ima.ToString("F2"))
                                      db.Set("Isda", _incertidumbreModel.Isda.ToString("F2"))
                                      db.Set("Ra", If(_aprobadoA AndAlso Not _fallaA, "C", "NC"))
                                      db.Set("Oa", _observacionA)

                                      ' Configurar nodo B si existe
                                      If _nodoB >= 0 Then
                                          db.Set("nb", (_nodoB + 1).ToString())
                                          db.Set("Imb", _incertidumbreModel.Imb.ToString("F2"))
                                          db.Set("Isdb", _incertidumbreModel.Isdb.ToString("F2"))
                                          db.Set("Rb", If(_aprobadoB AndAlso Not _fallaB, "C", "NC"))
                                          db.Set("Ob", _observacionB)
                                      Else
                                          ' Limpiar datos del nodo B si no existe
                                          db.Set("nb", "NULL")
                                          db.Set("Imb", "NULL")
                                          db.Set("Isdb", "NULL")
                                          db.Set("Rb", "NULL")
                                          db.Set("Ob", "NULL")
                                      End If

                                      ' Configurar datos generales
                                      db.Set("Vm", _incertidumbreModel.Vm.ToString("F2"))
                                      db.Set("Vsd", _incertidumbreModel.Vsd.ToString("F2"))
                                      db.Set("Tm", _incertidumbreModel.Tm.ToString("F2"))
                                      db.Set("Tsd", _incertidumbreModel.Tsd.ToString("F2"))
                                      db.Set("Hm", _incertidumbreModel.Hm.ToString("F2"))
                                      db.Set("Hsd", _incertidumbreModel.Hsd.ToString("F2"))

                                      ' Configurar parámetros de ensayo
                                      db.Set("tension_aplicada", _incertidumbreModel.Vm.ToString("F2"))
                                      db.Set("tension_limite", _hancoModel.tension.target.ToString("F2"))
                                      db.Set("corriente_limite", _hancoModel.nodos(_nodoA).corriente.target.ToString("F2"))
                                      db.Set("duracion", _hancoModel.tempo.target.ToString())

                                      ' Configurar comentario general
                                      Dim comentarioGeneral = $"Ensayo finalizado. " &
                                                             $"Nodo A: {_observacionA}" &
                                                             If(_nodoB >= 0, $", Nodo B: {_observacionB}", "")
                                      db.Set("comentario", comentarioGeneral)

                                      ' Configurar estado del ensayo a REALIZADO
                                      db.Set("estado_id", estadoRealizadoId.ToString())

                                      ' Aplicar WHERE
                                      db.Where("id", "=", _ensayoId.ToString())

                                      Dim affectedRows = db.ExecuteNonQuery()
                                      Return affectedRows > 0
                                  Catch ex As Exception
                                      Debug.WriteLine($"Error actualizando ensayo en BD: {ex.Message}")
                                      Return False
                                  End Try
                              End Function)
    End Function

    Private Function ObtenerIdEstadoRealizado(db As DatabaseMySQL) As Integer
        Try
            Dim query = "SELECT id FROM tbl_estados_ensayo WHERE nombre = 'REALIZADO' AND active = 1"
            If db.Get(query) AndAlso db.Count() > 0 Then
                Return Convert.ToInt32(db.Data(0)("id"))
            End If

            ' Si no encuentra "REALIZADO", buscar alternativas
            query = "SELECT id FROM tbl_estados_ensayo WHERE nombre LIKE '%REALIZADO%' AND active = 1"
            If db.Get(query) AndAlso db.Count() > 0 Then
                Return Convert.ToInt32(db.Data(0)("id"))
            End If

            ' Si aún no encuentra, tomar el primer estado activo
            query = "SELECT id FROM tbl_estados_ensayo WHERE active = 1 ORDER BY id LIMIT 1"
            If db.Get(query) AndAlso db.Count() > 0 Then
                Return Convert.ToInt32(db.Data(0)("id"))
            End If

            Return 0
        Catch ex As Exception
            Debug.WriteLine($"Error obteniendo ID del estado REALIZADO: {ex.Message}")
            Return 0
        End Try
    End Function

    Private Async Function GuardarIncertidumbresAsync() As Task(Of Boolean)
        Return Await Task.Run(Function()
                                  Try
                                      Return _incertidumbreModel.Guardar()
                                  Catch ex As Exception
                                      Debug.WriteLine($"Error guardando incertidumbres: {ex.Message}")
                                      Return False
                                  End Try
                              End Function)
    End Function

    Private Async Function GuardarComentariosEnBDAsync() As Task(Of Boolean)
        AsignarResultadosANodos()

        Return Await Task.Run(Function()
                                  Try
                                      Dim db As New DatabaseMySQL()

                                      ' Actualizar comentarios en tbl_ensayos
                                      db.Update("tbl_ensayos")

                                      ' Actualizar comentario del nodo A
                                      db.Set("Oa", _observacionA)

                                      ' Actualizar comentario del nodo B si existe
                                      If _nodoB >= 0 Then
                                          db.Set("Ob", _observacionB)
                                      Else
                                          db.Set("Ob", "NULL")
                                      End If

                                      ' Actualizar comentario general
                                      db.Set("comentario", _comentarioGeneral)

                                      ' Aplicar WHERE
                                      db.Where("id", "=", _ensayoId.ToString())

                                      Dim affectedRows = db.ExecuteNonQuery()
                                      Return affectedRows > 0
                                  Catch ex As Exception
                                      Debug.WriteLine($"Error guardando comentarios: {ex.Message}")
                                      Return False
                                  End Try
                              End Function)
    End Function

    ' Manejadores de eventos para cambios en los comentarios
    Private Sub LbComment1_TextChanged(sender As Object, e As EventArgs) Handles LbComment1.TextChanged
        _observacionA = LbComment1.Text
        _comentariosModificados = True
        IniciarTimerGuardado()
        ActualizarComentariosEnModelo()
    End Sub

    Private Sub LbComment2_TextChanged(sender As Object, e As EventArgs) Handles LbComment2.TextChanged
        If _nodoB >= 0 Then
            _observacionB = LbComment2.Text
            _comentariosModificados = True
            IniciarTimerGuardado()
            ActualizarComentariosEnModelo()
        End If
    End Sub

    Private Sub LbComment_TextChanged(sender As Object, e As EventArgs) Handles LbComment.TextChanged
        _comentariosModificados = True
        _comentarioGeneral = LbComment.Text
        IniciarTimerGuardado()
        ActualizarComentariosEnModelo()
    End Sub

    Private Sub IniciarTimerGuardado()
        If _timerGuardado.Enabled Then
            _timerGuardado.Stop()
        End If
        _timerGuardado.Start()
    End Sub

    Private Async Sub TimerGuardado_Tick(sender As Object, e As EventArgs)
        _timerGuardado.Stop()

        If _comentariosModificados Then
            Try
                Dim exito = Await GuardarComentariosEnBDAsync()
                If exito Then
                    _comentariosModificados = False
                    ' Mostrar feedback visual de guardado exitoso
                    NotifyLayout.Show("Comentarios guardados en BD", App.AlertType.Success, 1000)
                Else
                    NotifyLayout.Show("Error guardando comentarios en BD", App.AlertType.Error, 2000)
                End If
            Catch ex As Exception
                Debug.WriteLine($"Error en TimerGuardado_Tick: {ex.Message}")
                NotifyLayout.Show("Error al guardar comentarios", App.AlertType.Error, 2000)
            End Try
        End If
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        ' Guardar comentarios pendientes antes de cerrar
        If _comentariosModificados Then
            Dim result = MessageBox.Show("Hay comentarios sin guardar. ¿Desea guardarlos antes de cerrar?",
                                       "Comentarios pendientes",
                                       MessageBoxButtons.YesNoCancel,
                                       MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                e.Cancel = True
                GuardarYSalirAsync()
            ElseIf result = DialogResult.Cancel Then
                e.Cancel = True
            End If
        End If

        If _calculandoIncertidumbres Then
            e.Cancel = True
            MessageBox.Show("Espere a que finalice el cálculo", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        If _timerGuardado IsNot Nothing Then
            _timerGuardado.Stop()
            _timerGuardado.Dispose()
        End If

        MyBase.OnFormClosing(e)
    End Sub

    Private Async Sub GuardarYSalirAsync()
        Try
            Me.Enabled = False
            Me.Cursor = Cursors.WaitCursor

            Dim exito = Await GuardarComentariosEnBDAsync()
            If exito Then
                _comentariosModificados = False
                Me.Cursor = Cursors.Default
                Me.Close()
            Else
                MessageBox.Show("No se pudieron guardar los comentarios. Intente nuevamente.",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Enabled = True
                Me.Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Enabled = True
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub SaveTestReportToJson()
        Try
            Dim reportDir As String = Path.Combine(Routes.Instance.Folder.Main, "reportes")
            If Not Directory.Exists(reportDir) Then
                Directory.CreateDirectory(reportDir)
            End If

            Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            Dim fileName As String = $"SIM_{timestamp}.json"
            Dim fullPath As String = Path.Combine(reportDir, fileName)

            Dim jsonContent As String = _hancoModel.ToJson()
            Dim formattedJson As String = JsonUtils.FormatJson(jsonContent)

            File.WriteAllText(fullPath, formattedJson, Encoding.UTF8)

            Logger.Instance.Write($"Reporte JSON guardado: {fullPath}", LogModel.LogType.Info)
            '_hancoPanel.ShowStatusMessage($"Reporte guardado: {fileName}")
        Catch ex As Exception
            Dim errorMsg As String = $"Error guardando reporte JSON: {ex.Message}"
            Logger.Instance.Write(errorMsg, LogModel.LogType.Error)
            Debug.WriteLine(errorMsg)
            '_hancoPanel.ShowStatusMessage("Error guardando reporte", True)
        End Try
    End Sub

    Private Sub EnsayosResultadoView_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        SaveTestReportToJson()
    End Sub

    '' Evento del botón Cerrar
    'Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
    '    Me.Close()
    'End Sub

    '' Evento del botón Imprimir (si existe)
    'Private Sub BtnImprimir_Click(sender As Object, e As EventArgs) Handles BtnImprimir.Click
    '    ' Lógica de impresión existente...
    '    MessageBox.Show("Funcionalidad de impresión", "Imprimir", MessageBoxButtons.OK, MessageBoxIcon.Information)
    'End Sub

End Class