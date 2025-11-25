Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Text.RegularExpressions
Imports System.Threading.Tasks
Imports System.Linq
Imports System.Drawing
Imports IGT.Equipos.Core

Public Class EmpresaFormView
    Inherits Form

    ' Indica si se guardó correctamente (usada por la vista que abre el formulario)
    Public Property WasSaved As Boolean = False

    ' Constantes para mensajes
    Private Const MSG_ERROR_CARGA As String = "Error al cargar datos de la empresa"
    Private Const MSG_ERROR_GUARDAR As String = "Error al guardar la empresa"
    Private Const MSG_EXITO_GUARDAR As String = "Empresa guardada correctamente"
    Private Const MSG_ERROR_VALIDACION As String = "Errores de validación"
    ' Campos privados
    Private ReadOnly _model As New EmpresasModel()
    Private ReadOnly _idEmpresa As Integer
    Private ReadOnly _modo As App.CrudType
    Private ReadOnly _validacion As New Dictionary(Of String, String)()
    Private _validando As Boolean = False
    ' Cambiado a Control para soportar TextBox y ComboBox
    Private _camposRequeridos As New List(Of Control)

#Region "Constructor"
    Public Sub New(id As Integer, modo As App.CrudType)
        InitializeComponent()
        _idEmpresa = id
        _modo = modo
        Text = If(modo = App.CrudType.Create, "Nueva Empresa", "Editar Empresa")
        ConfigureForm()
    End Sub

    Private Sub ConfigureForm()
        AcceptButton = BtnGuardar
        AutoValidate = AutoValidate.EnableAllowFocusChange
        ' Configurar lista de campos requeridos (Control para admitir TextBox/ComboBox)
        _camposRequeridos.AddRange({TxtCodigo, TxtEmpresa, TxtRazonSocial, TxtNit}.OfType(Of Control)().ToArray())
        ' Configurar apariencia inicial del botón
        ActualizarEstadoBotonGuardar()
        ' Configurar eventos de validación dinámica (TextChanged) — funciona en TextBox y ComboBox
        AddHandler TxtCodigo.TextChanged, AddressOf ValidarCampoDinamico
        AddHandler TxtEmpresa.TextChanged, AddressOf ValidarCampoDinamico
        AddHandler TxtRazonSocial.TextChanged, AddressOf ValidarCampoDinamico
        AddHandler TxtNit.TextChanged, AddressOf ValidarCampoDinamico
        AddHandler TxtTelefono.TextChanged, AddressOf ValidarCampoDinamico
        ' Ocultar mensajes de error inicialmente
        OcultarTodosLosMensajesError()
    End Sub
#End Region

#Region "Eventos del formulario"
    Private Async Sub EmpresaFormView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _modo = App.CrudType.Edit AndAlso _idEmpresa > 0 Then
            Await CargarDatosEmpresaAsync()
        End If
    End Sub

    Private Async Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If ValidarFormulario() Then
            Await GuardarEmpresaAsync()
        End If
    End Sub

    Private Sub ValidarCampoDinamico(sender As Object, e As EventArgs)
        If _validando Then Return
        _validando = True
        Dim control = DirectCast(sender, Control)
        Dim nombreCampo = control.Name.Replace("Txt", "")
        Select Case nombreCampo
            Case "Codigo", "Empresa", "RazonSocial", "Nit"
                ValidarCampoRequerido(control, nombreCampo)
            Case "Telefono"
                ValidarTelefono(control)
        End Select
        ActualizarEstadoBotonGuardar()
        _validando = False
    End Sub
#End Region

#Region "Métodos privados - Estado del botón Guardar"
    Private Sub ActualizarEstadoBotonGuardar()
        ' Verificar campos requeridos
        Dim camposCompletos As Boolean = True
        For Each campo In _camposRequeridos
            If String.IsNullOrWhiteSpace(campo.Text) Then
                camposCompletos = False
                Exit For
            End If
        Next
        ' Verificar si hay errores de validación
        Dim hayErrores As Boolean = False
        For Each control In {TxtCodigo, TxtEmpresa, TxtRazonSocial, TxtNit, TxtTelefono}.OfType(Of Control)()
            If control.BackColor = Color.LightPink Then
                hayErrores = True
                Exit For
            End If
        Next
        ' Actualizar estado del botón
        BtnGuardar.Enabled = camposCompletos AndAlso Not hayErrores
        If BtnGuardar.Enabled Then
            BtnGuardar.BackColor = Color.FromArgb(43, 69, 143)
            BtnGuardar.ForeColor = Color.White
        Else
            BtnGuardar.BackColor = Color.FromArgb(200, 200, 200)
            BtnGuardar.ForeColor = Color.FromArgb(100, 100, 100)
        End If
    End Sub
#End Region

#Region "Métodos privados - Carga de datos"
    Private Async Function CargarDatosEmpresaAsync() As Task
        Try
            Using New WaitCursor(Me)
                If Await _model.ObtenerEmpresaPorIdAsync(_idEmpresa) Then
                    CargarDatosDesdeModelo()
                Else
                    Me.Notify.Show("No se encontró la empresa especificada", App.AlertType.Error)
                    Close()
                End If
            End Using
        Catch ex As Exception
            MostrarError(MSG_ERROR_CARGA, ex)
            Close()
        End Try
    End Function

    Private Sub CargarDatosDesdeModelo()
        ' Datos básicos
        TxtCodigo.Text = _model.Codigo
        TxtEmpresa.Text = _model.Empresa
        TxtRazonSocial.Text = _model.RazonSocial
        TxtNit.Text = _model.Nit
        ' Datos de contacto
        TxtNombres.Text = _model.Nombres
        TxtApellidos.Text = _model.Apellidos
        TxtTelefono.Text = _model.Telefono
        ' Datos de ubicación
        TxtDireccion.Text = _model.Direccion
        TxtCiudad.Text = _model.Ciudad
        TxtDepartamento.Text = _model.Departamento
        TxtPais.Text = _model.Pais
        ' Bloquear campos únicos en edición
        If _modo = App.CrudType.Edit Then
            TxtCodigo.Enabled = False
            TxtNit.Enabled = False
        End If
        ' Validar campos después de cargar
        ValidarTodosLosCampos()
        ActualizarEstadoBotonGuardar()
    End Sub

    Private Sub CargarDatosAlModelo()
        ' Datos básicos
        _model.Codigo = TxtCodigo.Text.Trim()
        _model.Empresa = TxtEmpresa.Text.Trim()
        _model.RazonSocial = TxtRazonSocial.Text.Trim()
        _model.Nit = TxtNit.Text.Trim()
        ' Datos de contacto
        _model.Nombres = TxtNombres.Text.Trim()
        _model.Apellidos = TxtApellidos.Text.Trim()
        _model.Telefono = TxtTelefono.Text.Trim()
        ' Datos de ubicación
        _model.Direccion = TxtDireccion.Text.Trim()
        _model.Ciudad = TxtCiudad.Text.Trim()
        _model.Departamento = TxtDepartamento.Text.Trim()
        _model.Pais = TxtPais.Text.Trim()
    End Sub
#End Region

#Region "Métodos privados - Guardado de datos"
    Private Async Function GuardarEmpresaAsync() As Task
        Try
            Using New WaitCursor(Me)
                CargarDatosAlModelo()
                ' Validaciones adicionales para creación
                If _modo = App.CrudType.Create Then
                    If Not Await ValidarCamposUnicosAsync() Then
                        Return
                    End If
                End If
                Dim resultado As Boolean = If(
                    _modo = App.CrudType.Create,
                    Await _model.CrearEmpresaAsync(),
                    Await _model.ActualizarEmpresaAsync())
                ProcesarResultadoGuardado(resultado)
            End Using
        Catch ex As Exception
            MostrarError(MSG_ERROR_GUARDAR, ex)
        End Try
    End Function

    Private Async Function ValidarCamposUnicosAsync() As Task(Of Boolean)
        If Await _model.VerificarExistenciaAsync("codigo", _model.Codigo) Then
            MostrarErrorEnControl(TxtCodigoError, "El código ya existe")
            TxtCodigo.Focus()
            TxtCodigo.BackColor = Color.LightPink
            ActualizarEstadoBotonGuardar()
            Return False
        End If
        If Await _model.VerificarExistenciaAsync("nit", _model.Nit) Then
            MostrarErrorEnControl(TxtNitError, "El NIT ya existe")
            TxtNit.Focus()
            TxtNit.BackColor = Color.LightPink
            ActualizarEstadoBotonGuardar()
            Return False
        End If
        Return True
    End Function

    Private Sub ProcesarResultadoGuardado(resultado As Boolean)
        If resultado Then
            Me.WasSaved = True
            Me.Notify.Show(MSG_EXITO_GUARDAR, App.AlertType.Success)
            DialogResult = DialogResult.OK
        Else
            Me.Notify.Show("No se pudo guardar la empresa", App.AlertType.Error)
        End If
    End Sub
#End Region

#Region "Métodos privados - Validación"
    Private Function ValidarFormulario() As Boolean
        _validacion.Clear()
        OcultarTodosLosMensajesError()
        ' Validar campos requeridos
        For Each campo In _camposRequeridos
            Dim nombreCampo = campo.Name.Replace("Txt", "")
            ValidarCampoRequerido(campo, nombreCampo)
        Next
        ValidarTelefono(TxtTelefono)
        ' Mostrar errores si existen
        If _validacion.Count > 0 Then
            MostrarErroresValidacion()
            ActualizarEstadoBotonGuardar()
            Return False
        End If
        Return True
    End Function

    Private Sub ValidarTodosLosCampos()
        For Each campo In _camposRequeridos
            Dim nombreCampo = campo.Name.Replace("Txt", "")
            ValidarCampoRequerido(campo, nombreCampo)
        Next
        ValidarTelefono(TxtTelefono)
    End Sub

    Private Sub ValidarCampoRequerido(control As Control, nombreCampo As String)
        Dim errorControl As Label = ObtenerControlError(control)
        If String.IsNullOrWhiteSpace(control.Text) Then
            _validacion(nombreCampo) = $"El campo {nombreCampo} es requerido"
            MostrarErrorEnControl(errorControl, _validacion(nombreCampo))
            control.BackColor = Color.LightPink
        Else
            OcultarErrorEnControl(errorControl)
            control.BackColor = SystemColors.Window
        End If
    End Sub

    Private Sub ValidarTelefono(control As Control)
        Dim errorControl As Label = ObtenerControlError(control)
        If Not String.IsNullOrWhiteSpace(control.Text) AndAlso Not EsTelefonoValido(control.Text) Then
            _validacion("Teléfono") = "Formato de teléfono inválido"
            MostrarErrorEnControl(errorControl, _validacion("Teléfono"))
            control.BackColor = Color.LightPink
        Else
            OcultarErrorEnControl(errorControl)
            control.BackColor = SystemColors.Window
        End If
    End Sub

    Private Sub MostrarErroresValidacion()
        Dim mensaje = String.Join(Environment.NewLine, _validacion.Values)
        Me.Notify.Show(MSG_ERROR_VALIDACION + ": " + mensaje, App.AlertType.Warning)
        ' Enfocar el primer campo con error
        Dim primerControl = Controls.OfType(Of Control)().FirstOrDefault(Function(c) c.BackColor = Color.LightPink)
        primerControl?.Focus()
    End Sub

    Private Function EsTelefonoValido(telefono As String) As Boolean
        Return Regex.IsMatch(telefono, "^\s*(?:\+?(\d{1,3}))?[-. (]*(\d{3})[-. )]*(\d{3})[-. ]*(\d{4})(?: *x(\d+))?\s*$")
    End Function

    Private Function ObtenerControlError(control As Control) As Label
        Select Case control.Name
            Case "TxtCodigo" : Return TxtCodigoError
            Case "TxtEmpresa" : Return TxtEmpresaError
            Case "TxtRazonSocial" : Return TxtRazonSocialError
            Case "TxtNit" : Return TxtNitError
            Case "TxtTelefono" : Return TxtTelefonoError
            Case Else : Return Nothing
        End Select
    End Function

    Private Sub MostrarErrorEnControl(control As Label, mensaje As String)
        If control IsNot Nothing Then
            control.Text = mensaje
            control.Visible = True
            control.ForeColor = Color.Red
        End If
    End Sub

    Private Sub OcultarErrorEnControl(control As Label)
        If control IsNot Nothing Then
            control.Text = ""
            control.Visible = False
        End If
    End Sub

    Private Sub OcultarTodosLosMensajesError()
        TxtCodigoError.Visible = False
        TxtEmpresaError.Visible = False
        TxtRazonSocialError.Visible = False
        TxtNitError.Visible = False
        TxtTelefonoError.Visible = False
    End Sub
#End Region

#Region "Métodos privados - Utilidades"
    Private Sub MostrarError(mensaje As String, ex As Exception)
        Dim mensajeCompleto = If(ex Is Nothing, mensaje, $"{mensaje}: {ex.Message}")
        Me.Notify.Show(mensajeCompleto, App.AlertType.Error)
    End Sub

    ' Clase helper para el cursor de espera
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