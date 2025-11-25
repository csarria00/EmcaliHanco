Imports System.IO
Imports Microsoft.Office.Interop.Excel
Imports System.Runtime.InteropServices
Imports IGT.Equipos.Core
Imports System.Threading.Tasks

Public Class SolicitudesFormView
    Inherits Form

    Private ReadOnly _model As New SolicitudesModel()
    Private ReadOnly _idSolicitud As Integer
    Private ReadOnly _modo As App.CrudType
    Private _timerActualizacion As New Timer()
    Private _elementosIds As New List(Of Integer)()
    Private _comentariosPorElemento As New Dictionary(Of Integer, String)()
    Private _estadosPorElemento As New Dictionary(Of Integer, Integer)()
    Private _grupoId As String = Guid.NewGuid().ToString()
    Private _currentElementIndex As Integer = 0

#Region "Constructor"
    Public Sub New(Optional id As Integer = 0, Optional modo As App.CrudType = App.CrudType.Create)
        InitializeComponent()
        _idSolicitud = id
        _modo = modo
        Text = If(modo = App.CrudType.Create, "Nueva Solicitud", "Editar Solicitud")
        ConfigureForm()
    End Sub

    Private Sub ConfigureForm()
        ' Configurar timer para actualizar la hora cada segundo
        _timerActualizacion.Interval = 1000
        AddHandler _timerActualizacion.Tick, AddressOf ActualizarHora
        _timerActualizacion.Start()

        ' Configurar botones de comentarios
        BtnTodos.Tag = "Todos"
        BtnEste.Tag = "Este"
        BtnAdelante.Tag = "Adelante"

        ' Configurar eventos
        AddHandler CbElementos.SelectedIndexChanged, AddressOf ElementoSeleccionadoChanged
        AddHandler CbEntrega.SelectedIndexChanged, AddressOf EntregaChanged
        AddHandler BtnGuardar.Click, AddressOf BtnGuardar_Click
        AddHandler BtnTodos.Click, AddressOf BtnComentario_Click
        AddHandler BtnEste.Click, AddressOf BtnComentario_Click
        AddHandler BtnAdelante.Click, AddressOf BtnComentario_Click
    End Sub
#End Region

#Region "Eventos del formulario"
    Private Async Sub SolicitudesFormView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using New WaitCursor(Me)
                ' Cargar datos iniciales
                Await CargarPersonas()
                Await CargarEstadosElemento()

                If _modo = App.CrudType.Edit AndAlso _idSolicitud > 0 Then
                    If Await _model.ObtenerSolicitudPorIdAsync(_idSolicitud) Then
                        CargarDatosDesdeModelo()
                    End If
                Else
                    ' Configuración inicial para nueva solicitud
                    DtFechaIngreso.Value = DateTime.Now
                    CbEstado.SelectedValue = 1 ' Estado por defecto
                End If

            End Using
        Catch ex As Exception
            MostrarError("Error al cargar datos de la solicitud", ex)
            Close()
        End Try
    End Sub

    Private Sub ActualizarHora(sender As Object, e As EventArgs)
        DtFechaIngreso.Value = DateTime.Now
    End Sub

    Private Sub ElementoSeleccionadoChanged(sender As Object, e As EventArgs)
        If CbElementos.SelectedIndex < 0 OrElse _cargandoDatos Then Return

        Dim elementoId = Convert.ToInt32(CbElementos.SelectedValue)
        _currentElementIndex = _elementosIds.IndexOf(elementoId)
        ActualizarContador()

        ' Cargar información del elemento
        CargarInformacionElemento(elementoId)

        ' Cargar comentario y estado guardados para este elemento
        If _comentariosPorElemento.ContainsKey(elementoId) Then
            TxtObservaciones.Text = _comentariosPorElemento(elementoId)
        Else
            TxtObservaciones.Text = ""
        End If

        If _estadosPorElemento.ContainsKey(elementoId) Then
            CbEstado.SelectedValue = _estadosPorElemento(elementoId)
        End If
    End Sub

    Private Sub EntregaChanged(sender As Object, e As EventArgs)
        If CbEntrega.SelectedIndex < 0 Then Return

        Dim selectedRow As DataRowView = TryCast(CbEntrega.SelectedItem, DataRowView)
        If selectedRow IsNot Nothing Then
            ' Mostrar nombre de la persona
            LbEntregaNombre.Text = $"{selectedRow.Item("nombres")} {selectedRow.Item("apellidos")}"

            ' Mostrar empresa
            Dim db As New DatabaseMySQL()
            Dim query = $"SELECT empresa FROM {App.DatabaseName}tbl_empresas WHERE id = {selectedRow.Item("empresa_id")}"
            If db.Get(query) AndAlso db.Count() > 0 Then
                LbEmpresa.Text = db.Data(0)("empresa").ToString()
            End If
        End If
    End Sub

    Private Sub BtnComentario_Click(sender As Object, e As EventArgs)
        Dim accion = CType(sender, Button).Tag.ToString()
        Dim comentario = TxtObservaciones.Text.Trim()

        Select Case accion
            Case "Todos"
                ' Aplicar a todos los elementos
                For Each id In _elementosIds
                    _comentariosPorElemento(id) = comentario
                Next

            Case "Este"
                ' Aplicar solo al elemento actual
                If CbElementos.SelectedIndex >= 0 Then
                    Dim elementoId = Convert.ToInt32(CbElementos.SelectedValue)
                    _comentariosPorElemento(elementoId) = comentario
                End If

            Case "Adelante"
                ' Aplicar desde el elemento actual hasta el final
                If CbElementos.SelectedIndex >= 0 Then
                    For i = _currentElementIndex To _elementosIds.Count - 1
                        _comentariosPorElemento(_elementosIds(i)) = comentario
                    Next
                End If
        End Select

        MessageBox.Show($"Comentario aplicado a {accion} los elementos", "Información",
                       MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
#End Region

#Region "Métodos públicos"
    Public Sub CargarElementos(elementosIds As List(Of Integer))
        _elementosIds = elementosIds

        ' Inicializar diccionarios para comentarios y estados
        For Each id In _elementosIds
            _comentariosPorElemento(id) = ""
            _estadosPorElemento(id) = 1 ' Estado por defecto
        Next

        ' Cargar combo box con los elementos
        Dim db As New DatabaseMySQL()
        Dim ids = String.Join(",", _elementosIds)
        Dim query = $"
        SELECT e.id, e.codigo, te.nombre AS tipo_elemento
        FROM {App.DatabaseName}tbl_elementos e
        JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
        WHERE e.id IN ({ids})"

        If db.Get(query) Then
            _cargandoDatos = True
            CbElementos.DataSource = db.Data()
            CbElementos.DisplayMember = "codigo"
            CbElementos.ValueMember = "id"
            _cargandoDatos = False

            ' Mostrar información del primer elemento
            If _elementosIds.Count > 0 Then
                CargarInformacionElemento(_elementosIds(0))
                ActualizarContador()
            End If
        End If
    End Sub
#End Region

#Region "Métodos privados - Carga de datos"
    Private _cargandoDatos As Boolean = False

    Private Async Function CargarEstadosElemento() As Task
        Dim db As New DatabaseMySQL()
        If Await Task.Run(Function() db.Select($"{App.DatabaseName}tbl_estados_elemento").OrderBy("nombre", "ASC").Get()) Then
            CbEstado.DataSource = db.Data()
            CbEstado.DisplayMember = "nombre"
            CbEstado.ValueMember = "id"
        End If
    End Function

    Private Async Function CargarPersonas() As Task
        Dim db As New DatabaseMySQL()
        If Await Task.Run(Function() db.Select($"{App.DatabaseName}tbl_personas").Where("active", "=", "1").OrderBy("codigo", "ASC").Get()) Then
            CbEntrega.DataSource = db.Data()
            CbEntrega.DisplayMember = "codigo"
            CbEntrega.ValueMember = "id"
        End If
    End Function

    Private Async Sub CargarInformacionElemento(elementoId As Integer)
        Dim db As New DatabaseMySQL()
        Dim query = $"
        SELECT 
            e.id, e.codigo, te.nombre AS tipo_elemento, 
            n.clase, n.tension, m.nombre AS marca,
            (SELECT nombre FROM {App.DatabaseName}tbl_estados_elemento WHERE id = e.estado_id) AS estado
        FROM {App.DatabaseName}tbl_elementos e
        JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
        JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
        LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
        WHERE e.id = {elementoId}"

        If Await Task.Run(Function() db.Get(query)) AndAlso db.Count() > 0 Then
            Dim row = db.Data(0)

            ' Información básica del elemento
            LbClase.Text = row.Item("clase").ToString()
            LbTension.Text = row.Item("tension").ToString()
            LbAtributo1.Text = row.Item("marca").ToString()

            ' Cargar atributo específico según tipo de elemento
            Dim tipoElemento = row.Item("tipo_elemento").ToString()
            Await CargarAtributoEspecifico(elementoId, tipoElemento)

            ' Establecer estado actual del elemento
            If _modo = App.CrudType.Create Then
                Dim estadoActual = row.Item("estado").ToString()
                Dim estadoId = ObtenerIdEstado(estadoActual)
                If estadoId > 0 Then
                    _estadosPorElemento(elementoId) = estadoId
                    CbEstado.SelectedValue = estadoId
                End If
            End If
        End If
    End Sub

    Private Async Function CargarAtributoEspecifico(elementoId As Integer, tipoElemento As String) As Task
        Dim db As New DatabaseMySQL()
        Dim atributoQuery = ""

        Select Case tipoElemento
            Case "Guantes"
                atributoQuery = "SELECT valor FROM {0}tbl_atributos_elemento WHERE elemento_id = {1} AND atributo_tipo_id = (SELECT id FROM {0}tbl_tipos_atributo WHERE nombre = 'longitud')"
            Case "Mantas"
                atributoQuery = "SELECT (SELECT valor FROM {0}tbl_atributos_elemento WHERE elemento_id = {1} AND atributo_tipo_id = (SELECT id FROM {0}tbl_tipos_atributo WHERE nombre = 'largo')) AS largo, (SELECT valor FROM {0}tbl_atributos_elemento WHERE elemento_id = {1} AND atributo_tipo_id = (SELECT id FROM {0}tbl_tipos_atributo WHERE nombre = 'ancho')) AS ancho"
            Case "Botas"
                atributoQuery = "SELECT valor FROM {0}tbl_atributos_elemento WHERE elemento_id = {1} AND atributo_tipo_id = (SELECT id FROM {0}tbl_tipos_atributo WHERE nombre = 'talla')"
            Case "Cobertores"
                atributoQuery = "SELECT (SELECT valor FROM {0}tbl_atributos_elemento WHERE elemento_id = {1} AND atributo_tipo_id = (SELECT id FROM {0}tbl_tipos_atributo WHERE nombre = 'diametro')) AS diametro, (SELECT valor FROM {0}tbl_atributos_elemento WHERE elemento_id = {1} AND atributo_tipo_id = (SELECT id FROM {0}tbl_tipos_atributo WHERE nombre = 'longitud')) AS longitud"
        End Select

        If Not String.IsNullOrEmpty(atributoQuery) Then
            atributoQuery = String.Format(atributoQuery, App.DatabaseName, elementoId)
            If Await Task.Run(Function() db.Get(atributoQuery)) AndAlso db.Count() > 0 Then
                Dim row = db.Data(0)

                Select Case tipoElemento
                    Case "Guantes"
                        LbAtributo2.Text = $"{row.Item("valor")} mm"
                    Case "Mantas"
                        LbAtributo2.Text = $"{row.Item("largo")} x {row.Item("ancho")} cm"
                    Case "Botas"
                        LbAtributo2.Text = $"Talla {row.Item("valor")}"
                    Case "Cobertores"
                        LbAtributo2.Text = $"{row.Item("diametro")} x {row.Item("longitud")} cm"
                End Select
            End If
        End If
    End Function

    Private Function ObtenerIdEstado(nombreEstado As String) As Integer
        For Each row As DataRowView In CbEstado.Items
            If row.Item("nombre").ToString() = nombreEstado Then
                Return Convert.ToInt32(row.Item("id"))
            End If
        Next
        Return 0
    End Function

    Private Sub CargarDatosDesdeModelo()
        Try
            ' Datos básicos
            DtFechaIngreso.Value = _model.Ingreso

            ' Información de entrega
            If _model.FuncionarioId > 0 Then
                CbEntrega.SelectedValue = _model.FuncionarioId
                LbEntregaNombre.Text = _model.NombreFuncionario
                LbEmpresa.Text = _model.EmpresaFuncionario
            End If

            ' Cargar elemento asociado a la solicitud
            If _model.ElementoId > 0 Then
                _elementosIds.Add(_model.ElementoId)
                _comentariosPorElemento(_model.ElementoId) = _model.Comentario
                _estadosPorElemento(_model.ElementoId) = _model.EstadoId

                ' Cargar combo box con el elemento
                Dim db As New DatabaseMySQL()
                Dim query = $"
                SELECT e.id, e.codigo, te.nombre AS tipo_elemento
                FROM {App.DatabaseName}tbl_elementos e
                JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
                WHERE e.id = {_model.ElementoId}"

                If db.Get(query) Then
                    _cargandoDatos = True
                    CbElementos.DataSource = db.Data()
                    CbElementos.DisplayMember = "codigo"
                    CbElementos.ValueMember = "id"
                    _cargandoDatos = False

                    ' Mostrar información del elemento
                    CargarInformacionElemento(_model.ElementoId)
                    TxtObservaciones.Text = _model.Comentario
                    CbEstado.SelectedValue = _model.EstadoId
                End If
            End If
        Catch ex As Exception
            MostrarError("Error al cargar datos en el formulario", ex)
        End Try
    End Sub

    Private Sub ActualizarContador()
        'LbContador.Text = $"{_currentElementIndex + 1} de {_elementosIds.Count}"
    End Sub
#End Region

#Region "Métodos privados - Guardado de datos"
    Private Async Sub BtnGuardar_Click(sender As Object, e As EventArgs)
        If ValidarFormulario() Then
            Try
                Using New WaitCursor(Me)
                    ' Guardar el estado y comentario actual antes de procesar
                    If CbElementos.SelectedIndex >= 0 Then
                        Dim elementoId = Convert.ToInt32(CbElementos.SelectedValue)
                        _estadosPorElemento(elementoId) = Convert.ToInt32(CbEstado.SelectedValue)
                        _comentariosPorElemento(elementoId) = TxtObservaciones.Text.Trim()
                    End If

                    Dim resultados As New List(Of Boolean)
                    Dim elementosConProblemas As New List(Of String)

                    ' Lista para almacenar los pares (solicitudId, elementoId) creados
                    Dim createdRequests As New List(Of Tuple(Of Integer, Integer))()

                    For Each elementoId In _elementosIds
                        ' Verificar si hay solicitudes abiertas para este elemento
                        Dim resp = Await _model.ValidarSolicitudesAbiertasAsync(elementoId)
                        Dim tieneSolicitudAbierta = resp.Item1
                        Dim mensaje = resp.Item2

                        If tieneSolicitudAbierta Then
                            elementosConProblemas.Add($"{ObtenerCodigoElemento(elementoId)}: {mensaje}")
                            resultados.Add(False)
                            Continue For
                        End If

                        ' Configurar modelo para cada elemento
                        _model.Codigo = _model.GenerarCodigoSolicitud()
                        _model.ElementoId = elementoId
                        _model.Ingreso = DtFechaIngreso.Value
                        _model.ResponsableId = Convert.ToInt32(CbEntrega.SelectedValue.ToString())
                        _model.FuncionarioId = 1 ' Esto debería ser el ID del usuario actual
                        _model.EstadoId = _estadosPorElemento(elementoId)
                        _model.Comentario = _comentariosPorElemento(elementoId)
                        _model.Grupo = _grupoId

                        ' Guardar cada solicitud
                        Dim resultado As Boolean = If(
                            _modo = App.CrudType.Create,
                            Await _model.CrearSolicitudAsync(),
                            Await _model.ActualizarSolicitudAsync())

                        resultados.Add(resultado)

                        If resultado Then
                            ' almacenar para la generación del informe después de actualizar la vista
                            createdRequests.Add(New Tuple(Of Integer, Integer)(_model.Id, elementoId))
                        End If

                    Next

                    ' Mostrar resultados al usuario
                    If elementosConProblemas.Count > 0 Then
                        Dim mensaje = $"No se pudieron crear solicitudes para los siguientes elementos:{vbCrLf}{vbCrLf}"
                        mensaje += String.Join(vbCrLf, elementosConProblemas)

                        If resultados.Any(Function(r) r) Then
                            mensaje += $"{vbCrLf}{vbCrLf}Las demás solicitudes se crearon correctamente."
                        End If

                        MessageBox.Show(mensaje, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If

                    If resultados.Any(Function(r) r) Then
                        If elementosConProblemas.Count = 0 Then
                            MessageBox.Show("Todas las solicitudes se crearon correctamente", "Éxito",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If

                        ' Actualizar la vista de Solicitudes y forzar orden descendente por última actualización
                        Try
                            Dim mainForm = System.Windows.Forms.Application.OpenForms.OfType(Of Main)().FirstOrDefault()
                            If mainForm IsNot Nothing Then
                                Dim solicitudesView = TryCast(mainForm.contents(Main.Content.Solicitudes), SolicitudesContentView)
                                If solicitudesView IsNot Nothing Then
                                    Await solicitudesView.RefreshAndSortByLastUpdate(True)
                                End If
                            End If
                        Catch
                            ' Silencioso: no bloquear si no se puede notificar
                        End Try

                        ' Iniciar generación de informes en background para cada solicitud creada
                        For Each pair In createdRequests
                            StartReportGeneration(pair.Item1, pair.Item2)
                        Next

                        DialogResult = DialogResult.OK
                        Close()
                    ElseIf elementosConProblemas.Count = 0 Then
                        MessageBox.Show("No se pudo crear ninguna solicitud", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            Catch ex As Exception
                MostrarError("Error al guardar las solicitudes", ex)
            End Try
        End If
    End Sub

    Private Function ObtenerCodigoElemento(elementoId As Integer) As String
        For Each item As DataRowView In CbElementos.Items
            If Convert.ToInt32(item("id")) = elementoId Then
                Return item("codigo").ToString()
            End If
        Next
        Return elementoId.ToString()
    End Function

    ' Genera informe en background y notifica al usuario cuando termina
    Private Async Sub StartReportGeneration(solicitudId As Integer, elementoId As Integer)
        Try
            Dim informeModel As New SolicitudesInformesModel(solicitudId, elementoId)
            Using New WaitCursor(Me)
                If Await informeModel.GenerarInformeCompletoAsync() Then
                    ' Mostrar mensaje de éxito en el hilo de la UI
                    If Me.IsHandleCreated Then
                        Me.Invoke(Sub()
                                      MessageBox.Show($"Informe generado correctamente: {informeModel.PdfFilePath}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                  End Sub)
                    End If

                    ' Abrir el PDF (en el hilo UI)
                    If File.Exists(informeModel.PdfFilePath) Then
                        Try
                            Process.Start(informeModel.PdfFilePath)
                        Catch
                            ' ignorar errores al abrir
                        End Try
                    End If
                Else
                    If Me.IsHandleCreated Then
                        Me.Invoke(Sub()
                                      MessageBox.Show($"Error al generar el informe: {informeModel.ErrorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                  End Sub)
                    End If
                End If
            End Using
        Catch ex As Exception
            If Me.IsHandleCreated Then
                Me.Invoke(Sub() MostrarError("Error al generar informe en background", ex))
            End If
        End Try
    End Sub

    Private Function ValidarFormulario() As Boolean
        If _elementosIds.Count = 0 Then
            MessageBox.Show("No hay elementos seleccionados", "Validación",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If CbEntrega.SelectedIndex < 0 Then
            MessageBox.Show("Debe seleccionar una persona para la entrega", "Validación",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

#End Region

#Region "Métodos privados - Utilidades"
    Private Sub MostrarError(mensaje As String, ex As Exception)
        Dim mensajeCompleto = If(ex Is Nothing, mensaje, $"{mensaje}: {ex.Message}")
        MessageBox.Show(mensajeCompleto, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Private Class WaitCursor
        Implements IDisposable
        Private ReadOnly _previousCursor As Cursor
        Private ReadOnly _form As Form
        Public Sub New(form As Form)
            _form = form
            _previousCursor = _form.Cursor
            _form.Cursor = Cursors.WaitCursor
        End Sub
        Public Sub Dispose() Implements IDisposable.Dispose
            _form.Cursor = _previousCursor
        End Sub
    End Class


#End Region

End Class

