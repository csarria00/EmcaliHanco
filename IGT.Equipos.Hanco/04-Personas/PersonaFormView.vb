Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Text.RegularExpressions
Imports System.Threading.Tasks
Imports System.Linq
Imports System.Drawing
Imports IGT.Equipos.Core

Public Class PersonaFormView
    Inherits Form

    ' Indica si se guardó correctamente
    Public Property WasSaved As Boolean = False

    ' Constantes para mensajes
    Private Const MSG_ERROR_CARGA As String = "Error al cargar datos de la persona"
    Private Const MSG_ERROR_GUARDAR As String = "Error al guardar la persona"
    Private Const MSG_EXITO_GUARDAR As String = "Persona guardada correctamente"
    Private Const MSG_ERROR_VALIDACION As String = "Errores de validación"

    ' Campos privados
    Private ReadOnly _model As New PersonasModel()
    Private ReadOnly _idPersona As Integer
    Private ReadOnly _modo As App.CrudType
    Private ReadOnly _validacion As New Dictionary(Of String, String)()
    Private _validando As Boolean = False
    Private _camposRequeridos As New List(Of Control)

#Region "Constructor"
    Public Sub New(id As Integer, modo As App.CrudType)
        InitializeComponent()
        _idPersona = id
        _modo = modo
        Text = If(modo = App.CrudType.Create, "Nueva Persona", "Editar Persona")
        ConfigureForm()
    End Sub

    Private Sub ConfigureForm()
        AcceptButton = BtnGuardar
        AutoValidate = AutoValidate.EnableAllowFocusChange

        ' Añadir sólo los controles existentes (evita referencia a controles que el Designer pueda haber renombrado)
        For Each n In {"TxtCodigo", "TxtNombres", "TxtApellidos", "TxtDocumento"}
            Dim c = Controls.Find(n, True).FirstOrDefault()
            If c IsNot Nothing AndAlso TypeOf c Is Control Then
                _camposRequeridos.Add(DirectCast(c, Control))
            End If
        Next

        CargarEmpresas()

        ' Registrar handlers sólo si existen los controles (TextChanged)
        SafeAddHandler("TxtCodigo", AddressOf ValidarCampoDinamico)
        SafeAddHandler("TxtNombres", AddressOf ValidarCampoDinamico)
        SafeAddHandler("TxtApellidos", AddressOf ValidarCampoDinamico)
        SafeAddHandler("TxtDocumento", AddressOf ValidarCampoDinamico)
        SafeAddHandler("TxtEmail", AddressOf ValidarCampoDinamico)
        SafeAddHandler("TxtTelefono", AddressOf ValidarCampoDinamico)
        SafeAddHandler("TxtCelular", AddressOf ValidarCampoDinamico)

        ' Actualizar LbInfoCliente cuando cambien nombres/apellidos o empresa
        SafeAddHandler("TxtNombres", AddressOf UpdateLbInfoCliente)
        SafeAddHandler("TxtApellidos", AddressOf UpdateLbInfoCliente)
        SafeAddSelectedIndexChanged("CbEmpresa", AddressOf UpdateLbInfoCliente)

        OcultarTodosLosMensajesError()
        ActualizarEstadoBotonGuardar()
    End Sub

    Private Sub SafeAddHandler(controlName As String, handler As EventHandler)
        Dim c = Controls.Find(controlName, True).FirstOrDefault()
        If c Is Nothing Then Return
        Dim evt = c.GetType().GetEvent("TextChanged")
        If evt IsNot Nothing Then
            evt.AddEventHandler(c, handler)
        End If
    End Sub

    Private Sub SafeAddSelectedIndexChanged(controlName As String, handler As EventHandler)
        Dim c = Controls.Find(controlName, True).FirstOrDefault()
        If c Is Nothing Then Return
        Dim evt = c.GetType().GetEvent("SelectedIndexChanged")
        If evt IsNot Nothing Then
            evt.AddEventHandler(c, handler)
        End If
    End Sub

    Private Sub CargarEmpresas()
        Try
            Dim db As New DatabaseMySQL()
            If db.Select("tbl_empresas").Where("active", "=", "1").OrderBy("empresa", "ASC").Get() Then
                Dim cb = Controls.Find("CbEmpresa", True).FirstOrDefault()
                If TypeOf cb Is ComboBox Then
                    Dim combo = DirectCast(cb, ComboBox)
                    combo.DataSource = db.Data()
                    combo.DisplayMember = "empresa"
                    combo.ValueMember = "id"
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar empresas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
#End Region

#Region "Eventos del formulario"
    Private Async Sub PersonaFormView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _modo = App.CrudType.Edit AndAlso _idPersona > 0 Then
            Await CargarDatosPersonaAsync()
        Else
            ' Asegurar label inicial si es nuevo
            UpdateLbInfoCliente(Nothing, EventArgs.Empty)
        End If
    End Sub

    Private Async Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If ValidarFormulario() Then
            Await GuardarPersonaAsync()
        End If
    End Sub

    Private Sub ValidarCampoDinamico(sender As Object, e As EventArgs)
        If _validando Then Return
        _validando = True

        Dim control = TryCast(DirectCast(sender, Object), Control)
        If control Is Nothing Then
            _validando = False
            Return
        End If

        Dim nombreCampo = control.Name.Replace("Txt", "").Replace("Cb", "")

        Select Case nombreCampo
            Case "Codigo", "Nombres", "Apellidos", "Documento"
                ValidarCampoRequerido(control, nombreCampo)
            Case "Email"
                ValidarEmail(control)
            Case "Telefono", "Celular"
                ValidarTelefono(control)
        End Select

        ActualizarEstadoBotonGuardar()
        UpdateLbInfoCliente(Nothing, EventArgs.Empty)
        _validando = False
    End Sub
#End Region

#Region "Guardado y carga"
    Private Async Function CargarDatosPersonaAsync() As Task
        Try
            Using New WaitCursor(Me)
                If Await _model.ObtenerPersonaPorIdAsync(_idPersona) Then
                    CargarDatosDesdeModelo()
                Else
                    Me.Notify.Show("No se encontró la persona especificada", App.AlertType.Error)
                    Close()
                End If
            End Using
        Catch ex As Exception
            MostrarError(MSG_ERROR_CARGA, ex)
            Close()
        End Try
    End Function

    Private Sub CargarDatosDesdeModelo()
        SafeSetText("TxtCodigo", _model.Codigo)
        SafeSetText("TxtNombres", _model.Nombres)
        SafeSetText("TxtApellidos", _model.Apellidos)
        SafeSetText("TxtDocumento", _model.Documento)

        Dim cb = Controls.Find("CbEmpresa", True).FirstOrDefault()
        If TypeOf cb Is ComboBox AndAlso _model.EmpresaId > 0 Then
            DirectCast(cb, ComboBox).SelectedValue = _model.EmpresaId
        End If

        SafeSetText("TxtCargo", _model.Cargo)
        SafeSetText("TxtEmail", _model.Email)
        SafeSetText("TxtTelefono", _model.Telefono)
        SafeSetText("TxtCelular", _model.Celular)
        SafeSetText("TxtCiudad", _model.Ciudad)
        SafeSetText("TxtDepartamento", _model.Departamento)
        SafeSetText("TxtPais", _model.Pais)

        ' Actualizar la etiqueta con nombre + apellido del responsable
        UpdateLbInfoCliente(Nothing, EventArgs.Empty)

        If _modo = App.CrudType.Edit Then
            Dim cCodigo = Controls.Find("TxtCodigo", True).FirstOrDefault()
            If TypeOf cCodigo Is Control Then cCodigo.Enabled = False
            Dim cDocumento = Controls.Find("TxtDocumento", True).FirstOrDefault()
            If TypeOf cDocumento Is Control Then cDocumento.Enabled = False
            Dim cEmail = Controls.Find("TxtEmail", True).FirstOrDefault()
            If TypeOf cEmail Is Control Then cEmail.Enabled = False
        End If

        ValidarTodosLosCampos()
        ActualizarEstadoBotonGuardar()
    End Sub

    Private Sub SafeSetText(name As String, value As String)
        Dim c = Controls.Find(name, True).FirstOrDefault()
        If TypeOf c Is TextBox Then
            DirectCast(c, TextBox).Text = If(value, String.Empty)
        ElseIf TypeOf c Is ComboBox Then
            DirectCast(c, ComboBox).Text = If(value, String.Empty)
        ElseIf c IsNot Nothing Then
            Try
                c.Text = If(value, String.Empty)
            Catch
            End Try
        End If
    End Sub

    Private Sub CargarDatosAlModelo()
        _model.Codigo = SafeGetText("TxtCodigo")
        _model.Nombres = SafeGetText("TxtNombres")
        _model.Apellidos = SafeGetText("TxtApellidos")
        _model.Documento = SafeGetText("TxtDocumento")

        Dim cb = Controls.Find("CbEmpresa", True).FirstOrDefault()
        If TypeOf cb Is ComboBox AndAlso IsNumeric(DirectCast(cb, ComboBox).SelectedValue) Then
            _model.EmpresaId = Convert.ToInt32(DirectCast(cb, ComboBox).SelectedValue)
        End If

        _model.Cargo = SafeGetText("TxtCargo")
        _model.Email = SafeGetText("TxtEmail")
        _model.Telefono = SafeGetText("TxtTelefono")
        _model.Celular = SafeGetText("TxtCelular")
        _model.Ciudad = SafeGetText("TxtCiudad")
        _model.Departamento = SafeGetText("TxtDepartamento")
        _model.Pais = SafeGetText("TxtPais")
    End Sub

    Private Function SafeGetText(name As String) As String
        Dim c = Controls.Find(name, True).FirstOrDefault()
        If c Is Nothing Then Return String.Empty
        Try
            Return c.Text
        Catch
            Return String.Empty
        End Try
    End Function

    ' (reemplazar GuardarPersonaAsync por esta versión con timeout y diagnóstico)
    Private Async Function GuardarPersonaAsync() As Task
        Try
            Using New WaitCursor(Me)
                CargarDatosAlModelo()

                Dim respTask As Task(Of Boolean)

                If _modo = App.CrudType.Create Then
                    If Not Await ValidarCamposUnicosAsync() Then Return
                    respTask = _model.CrearPersonaAsync()
                Else
                    respTask = _model.ActualizarPersonaAsync()
                End If

                ' Esperar la tarea con timeout (10s)
                Dim completed = Await Task.WhenAny(respTask, Task.Delay(200))
                If completed IsNot respTask Then
                    ' timeout
                    MessageBox.Show("La operación de guardado tardó demasiado y fue abortada (timeout). Comprueba conexión/BD.", "Timeout", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    ' Mostrar diagnóstico si existe
                    If Not String.IsNullOrWhiteSpace(_model.LastExceptionMessage) Then
                        MessageBox.Show($"Detalle: {_model.LastExceptionMessage}", "Diagnóstico", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                    Return
                End If

                Dim resp = Await respTask ' ya completada
                If resp Then
                    ProcesarResultadoGuardado(True)
                Else
                    Dim detalle = If(String.IsNullOrWhiteSpace(_model.LastExceptionMessage), $"Operación ejecutada pero no se afectaron filas. SQL={_model.LastExceptionMessage}", _model.LastExceptionMessage)
                    MessageBox.Show($"No se guardó la persona. Detalle: {detalle}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End Using
        Catch ex As Exception
            MostrarError(MSG_ERROR_GUARDAR, ex)
        End Try
    End Function

    Private Async Function ValidarCamposUnicosAsync() As Task(Of Boolean)
        Dim idExcluir As Integer = If(_modo = App.CrudType.Edit, _model.Id, 0)

        If Await _model.VerificarExistenciaAsync("codigo", _model.Codigo, idExcluir) Then
            MostrarErrorEnControlByName("TxtCodigoError", "El código ya existe")
            SafeFocus("TxtCodigo")
            SafeSetBackColor("TxtCodigo", Color.LightPink)
            ActualizarEstadoBotonGuardar()
            Return False
        End If

        If Await _model.VerificarExistenciaAsync("nidentificacion", _model.Documento) Then
            MostrarErrorEnControlByName("TxtDocumentoError", "El documento ya existe")
            SafeFocus("TxtDocumento")
            SafeSetBackColor("TxtDocumento", Color.LightPink)
            ActualizarEstadoBotonGuardar()
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(_model.Email) AndAlso Await _model.VerificarExistenciaAsync("email", _model.Email) Then
            MostrarErrorEnControlByName("TxtEmailError", "El correo electrónico ya existe")
            SafeFocus("TxtEmail")
            SafeSetBackColor("TxtEmail", Color.LightPink)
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
            Me.Notify.Show("No se pudo guardar la persona", App.AlertType.Error)
        End If
    End Sub
#End Region

#Region "Validación"
    ' Validación reforzada: comprueba explícitamente campos requeridos por nombre
    Private Function ValidarFormulario() As Boolean
        _validacion.Clear()
        OcultarTodosLosMensajesError()

        ' Lista de nombres de controles requeridos
        Dim requiredNames = New List(Of String) From {"TxtCodigo", "TxtNombres", "TxtApellidos", "TxtDocumento"}

        For Each n In requiredNames
            Dim value = SafeGetText(n)
            If String.IsNullOrWhiteSpace(value) Then
                Dim campo = n.Replace("Txt", "")
                _validacion(campo) = $"El campo {campo} es requerido"
                Dim lblName = n & "Error"
                MostrarErrorEnControlByName(lblName, _validacion(campo))
            End If
        Next

        ' Validaciones de formato
        ValidarEmail(Controls.Find("TxtEmail", True).FirstOrDefault())
        ValidarTelefono(Controls.Find("TxtTelefono", True).FirstOrDefault())
        ValidarTelefono(Controls.Find("TxtCelular", True).FirstOrDefault())

        If _validacion.Count > 0 Then
            ' Mostrar resumen y enfocar primer control con error
            Dim mensaje = String.Join(Environment.NewLine, _validacion.Values)
            MessageBox.Show(mensaje, "Errores de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Dim primer = requiredNames.Select(Function(n) Controls.Find(n, True).FirstOrDefault()).FirstOrDefault(Function(c) c IsNot Nothing AndAlso String.IsNullOrWhiteSpace(c.Text))
            If TypeOf primer Is Control Then primer.Focus()
            ActualizarEstadoBotonGuardar()
            Return False
        End If

        ActualizarEstadoBotonGuardar()
        Return True
    End Function

    Private Sub ValidarTodosLosCampos()
        For Each campo In _camposRequeridos
            Dim nombreCampo = campo.Name.Replace("Txt", "").Replace("Cb", "")
            ValidarCampoRequerido(campo, nombreCampo)
        Next

        ValidarEmail(Controls.Find("TxtEmail", True).FirstOrDefault())
        ValidarTelefono(Controls.Find("TxtTelefono", True).FirstOrDefault())
        ValidarTelefono(Controls.Find("TxtCelular", True).FirstOrDefault())
    End Sub

    Private Sub ValidarCampoRequerido(control As Control, nombreCampo As String)
        If control Is Nothing Then Return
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

    Private Sub ValidarEmail(controlObj As Object)
        Dim control = TryCast(controlObj, Control)
        If control Is Nothing Then Return
        Dim errorControl As Label = ObtenerControlError(control)
        If Not String.IsNullOrWhiteSpace(control.Text) AndAlso Not EsEmailValido(control.Text) Then
            _validacion("Email") = "Formato de correo electrónico inválido"
            MostrarErrorEnControl(errorControl, _validacion("Email"))
            control.BackColor = Color.LightPink
        Else
            OcultarErrorEnControl(errorControl)
            control.BackColor = SystemColors.Window
        End If
    End Sub

    Private Sub ValidarTelefono(controlObj As Object)
        Dim control = TryCast(controlObj, Control)
        If control Is Nothing Then Return
        Dim errorControl As Label = ObtenerControlError(control)
        Dim key = control.Name.Replace("Txt", "")
        If Not String.IsNullOrWhiteSpace(control.Text) AndAlso Not EsTelefonoValido(control.Text) Then
            _validacion(key) = "Formato de teléfono inválido"
            MostrarErrorEnControl(errorControl, _validacion(key))
            control.BackColor = Color.LightPink
        Else
            OcultarErrorEnControl(errorControl)
            control.BackColor = SystemColors.Window
        End If
    End Sub

    Private Sub MostrarErroresValidacion()
        Dim mensaje = String.Join(Environment.NewLine, _validacion.Values)
        Me.Notify.Show(MSG_ERROR_VALIDACION + ": " + mensaje, App.AlertType.Warning)
        Dim primerControl = Controls.OfType(Of Control)().FirstOrDefault(Function(c) c.BackColor = Color.LightPink)
        primerControl?.Focus()
    End Sub

    Private Function EsEmailValido(email As String) As Boolean
        Try
            Dim addr = New System.Net.Mail.MailAddress(email)
            Return addr.Address = email
        Catch
            Return False
        End Try
    End Function

    Private Function EsTelefonoValido(telefono As String) As Boolean
        Return Regex.IsMatch(telefono, "^\s*(?:\+?(\d{1,3}))?[-. (]*(\d{3})[-. )]*(\d{3})[-. ]*(\d{4})(?: *x(\d+))?\s*$")
    End Function

    Private Function ObtenerControlError(control As Control) As Label
        ' Buscar label de error por convención de nombre (no depende de variable de Designer)
        Dim name = control.Name & "Error"
        Dim c = Controls.Find(name, True).FirstOrDefault()
        If TypeOf c Is Label Then Return DirectCast(c, Label)
        Return Nothing
    End Function

    Private Sub MostrarErrorEnControlByName(name As String, mensaje As String)
        Dim c = Controls.Find(name, True).FirstOrDefault()
        If TypeOf c Is Label Then
            DirectCast(c, Label).Text = mensaje
            DirectCast(c, Label).Visible = True
            DirectCast(c, Label).ForeColor = Color.Red
        End If
    End Sub

    Private Sub SafeFocus(name As String)
        Dim c = Controls.Find(name, True).FirstOrDefault()
        If TypeOf c Is Control Then DirectCast(c, Control).Focus()
    End Sub

    Private Sub SafeSetBackColor(name As String, color As Color)
        Dim c = Controls.Find(name, True).FirstOrDefault()
        If TypeOf c Is Control Then DirectCast(c, Control).BackColor = color
    End Sub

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
        For Each ctrlName In {"TxtCodigoError", "TxtNombresError", "TxtApellidosError", "TxtDocumentoError", "TxtEmailError", "TxtTelefonoError", "TxtCelularError"}
            Dim c = Controls.Find(ctrlName, True).FirstOrDefault()
            If TypeOf c Is Label Then
                DirectCast(c, Label).Visible = False
                DirectCast(c, Label).Text = ""
            End If
        Next
    End Sub
#End Region

#Region "Utilidades"
    Private Sub MostrarError(mensaje As String, ex As Exception)
        Dim mensajeCompleto = If(ex Is Nothing, mensaje, $"{mensaje}: {ex.Message}")
        Me.Notify.Show(mensajeCompleto, App.AlertType.Error)
    End Sub

    Private Sub ActualizarEstadoBotonGuardar()
        Try
            Dim camposCompletos As Boolean = True
            For Each campo In _camposRequeridos
                If campo Is Nothing OrElse String.IsNullOrWhiteSpace(campo.Text) Then
                    camposCompletos = False
                    Exit For
                End If
            Next

            Dim hayErrores As Boolean = Controls.OfType(Of Control)().Any(Function(c) c.BackColor = Color.LightPink)

            BtnGuardar.Enabled = camposCompletos AndAlso Not hayErrores

            ' Opcional: apariencia
            If BtnGuardar.Enabled Then
                BtnGuardar.BackColor = Color.FromArgb(43, 69, 143)
                BtnGuardar.ForeColor = Color.White
            Else
                BtnGuardar.BackColor = Color.FromArgb(200, 200, 200)
                BtnGuardar.ForeColor = Color.FromArgb(100, 100, 100)
            End If
        Catch
        End Try
    End Sub

    ' Nuevo: actualiza LbInfoCliente con "Nombres Apellidos" si existe
    Private Sub UpdateLbInfoCliente(sender As Object, e As EventArgs)
        Dim lb = Controls.Find("LbInfoCliente", True).FirstOrDefault()
        If Not TypeOf lb Is Label Then Return

        ' Intentar obtener nombres/apellidos desde el ComboBox (DataRowView)
        Dim cb = Controls.Find("CbEmpresa", True).FirstOrDefault()
        Dim nombre As String = String.Empty
        Dim apellido As String = String.Empty

        If TypeOf cb Is ComboBox Then
            Dim combo = DirectCast(cb, ComboBox)
            Dim drv = TryCast(combo.SelectedItem, DataRowView)
            If drv IsNot Nothing Then
                If drv.Row.Table.Columns.Contains("NOMBRES") Then nombre = Convert.ToString(drv("NOMBRES"))
                If drv.Row.Table.Columns.Contains("APELLIDOS") Then apellido = Convert.ToString(drv("APELLIDOS"))
            End If
        End If

        ' Si no hay datos desde ComboBox, usar los TextBoxes
        If String.IsNullOrWhiteSpace(nombre) And String.IsNullOrWhiteSpace(apellido) Then
            nombre = SafeGetText("TxtNombres")
            apellido = SafeGetText("TxtApellidos")
        End If

        DirectCast(lb, Label).Text = $"{nombre} {apellido}".Trim()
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