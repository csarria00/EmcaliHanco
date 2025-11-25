Imports System.Threading.Tasks
Imports IGT.Equipos.Core

Public Class UsuariosFormView
    Inherits Form

    Private ReadOnly _model As New UsuariosModel()
    Private ReadOnly _idUsuario As Integer
    Private ReadOnly _modo As App.CrudType
    Private _cargandoDatos As Boolean = False
    Private _personasData As DataTable

    Public Sub New(idUsuario As Integer, modo As App.CrudType)
        InitializeComponent()
        _idUsuario = idUsuario
        _modo = modo
        Text = If(modo = App.CrudType.Create, "Nuevo Usuario", "Editar Usuario")
    End Sub

    Private Async Sub UsuariosFormView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            _cargandoDatos = True

            ' Cargar comboboxes
            Await CargarPerfiles()
            Await CargarPersonas()

            If _modo = App.CrudType.Edit AndAlso _idUsuario > 0 Then
                If Await _model.ObtenerUsuarioPorIdAsync(_idUsuario) Then
                    CargarDatosDesdeModelo()
                Else
                    MessageBox.Show("No se pudo cargar el usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Close()
                End If
            End If

            ' Configurar validación de contraseña
            AddHandler TxtPassword1.TextChanged, AddressOf ValidarPasswordEnTiempoReal
            AddHandler TxtPassword2.TextChanged, AddressOf ValidarPasswordEnTiempoReal

        Catch ex As Exception
            MessageBox.Show($"Error al cargar formulario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Close()
        Finally
            _cargandoDatos = False
        End Try
    End Sub

    Private Async Function CargarPerfiles() As Task
        Try
            Dim dt = Await _model.CargarPerfilesAsync()
            CbPerfiles.Items.Clear()
            CbPerfiles.DisplayMember = "Text"
            CbPerfiles.ValueMember = "Value"

            For Each row As DataRow In dt.Rows
                CbPerfiles.Items.Add(New With {
                    .Text = row("nombre").ToString(),
                    .Value = row("id")
                })
            Next

        Catch ex As Exception
            MessageBox.Show($"Error al cargar perfiles: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Async Function CargarPersonas() As Task
        Try
            _personasData = Await _model.CargarPersonasAsync()
            TxtCodigo.Items.Clear()

            For Each row As DataRow In _personasData.Rows
                TxtCodigo.Items.Add(row("codigo").ToString())
            Next

        Catch ex As Exception
            MessageBox.Show($"Error al cargar personas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Sub CargarDatosDesdeModelo()
        Try
            _cargandoDatos = True

            ' Cargar datos básicos
            TxtUsuario.Text = _model.Username

            ' Seleccionar perfil
            For Each item In CbPerfiles.Items
                Dim perfil = TryCast(item, Object)
                If perfil IsNot Nothing AndAlso CType(perfil.GetType().GetProperty("Value").GetValue(perfil), Integer) = _model.PerfilId Then
                    CbPerfiles.SelectedItem = item
                    Exit For
                End If
            Next

            ' Establecer código de persona y nombre
            If _model.PersonaId > 0 Then
                TxtCodigo.Text = _model.PersonaCodigo
                LbInfoPersona.Text = _model.PersonaNombreCompleto
                LbInfoPersona.ForeColor = App.ForeColorPrimary
            End If

            ' Los campos de password están vacíos en edición
            TxtPassword1.Text = ""
            TxtPassword2.Text = ""
            LbInfoPassword.Text = "Dejar en blanco para mantener la contraseña actual"
            LbInfoPassword.ForeColor = Color.Gray

        Catch ex As Exception
            MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _cargandoDatos = False
        End Try
    End Sub

    Private Async Sub TxtCodigo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TxtCodigo.SelectedIndexChanged
        If _cargandoDatos Then Return

        If TxtCodigo.SelectedItem IsNot Nothing Then
            Dim codigo = TxtCodigo.SelectedItem.ToString()
            Await ActualizarPersonaDesdeCodigo(codigo)
        End If
    End Sub

    Private Async Sub TxtCodigo_TextChanged(sender As Object, e As EventArgs) Handles TxtCodigo.TextChanged
        If _cargandoDatos Then Return

        Dim codigo = TxtCodigo.Text.Trim()
        If Not String.IsNullOrEmpty(codigo) Then
            Await ActualizarPersonaDesdeCodigo(codigo)
        Else
            LbInfoPersona.Text = "Seleccione o ingrese un código"
            LbInfoPersona.ForeColor = Color.Gray
            _model.PersonaId = 0
        End If
    End Sub

    Private Async Function ActualizarPersonaDesdeCodigo(codigo As String) As Task
        For Each row As DataRow In _personasData.Rows
            If row("codigo").ToString() = codigo Then
                _model.PersonaId = Convert.ToInt32(row("id"))
                LbInfoPersona.Text = row("nombre_completo").ToString()
                LbInfoPersona.ForeColor = Color.Black
                Return
            End If
        Next

        LbInfoPersona.Text = "Código no encontrado"
        LbInfoPersona.ForeColor = Color.Red
        _model.PersonaId = 0
    End Function

    Private Sub CbPerfiles_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbPerfiles.SelectedIndexChanged
        If _cargandoDatos Then Return

        If CbPerfiles.SelectedItem IsNot Nothing Then
            Dim perfil = CbPerfiles.SelectedItem
            Dim idPerfil = CType(perfil.GetType().GetProperty("Value").GetValue(perfil), Integer)
            _model.PerfilId = idPerfil
        End If
    End Sub

    Private Sub ValidarPasswordEnTiempoReal(sender As Object, e As EventArgs)
        If _cargandoDatos Then Return

        Dim password1 = TxtPassword1.Text
        Dim password2 = TxtPassword2.Text

        If _modo = App.CrudType.Create Then
            If password1.Length < 6 Then
                LbInfoPassword.Text = "La contraseña debe tener al menos 6 caracteres"
                LbInfoPassword.ForeColor = Color.Red
                Return
            End If

            If password1 <> password2 Then
                LbInfoPassword.Text = "Las contraseñas no coinciden"
                LbInfoPassword.ForeColor = Color.Red
                Return
            End If
        Else
            If Not String.IsNullOrEmpty(password1) AndAlso Not String.IsNullOrEmpty(password2) Then
                If password1 <> password2 Then
                    LbInfoPassword.Text = "Las contraseñas no coinciden"
                    LbInfoPassword.ForeColor = Color.Red
                    Return
                End If
            End If
        End If

        ' Validar fortaleza
        Dim tieneMayuscula = password1.Any(AddressOf Char.IsUpper)
        Dim tieneNumero = password1.Any(AddressOf Char.IsDigit)
        Dim tieneEspecial = password1.Any(Function(c) Not Char.IsLetterOrDigit(c))

        If password1.Length >= 8 AndAlso tieneMayuscula AndAlso tieneNumero AndAlso tieneEspecial Then
            LbInfoPassword.Text = "Contraseña fuerte ✓"
            LbInfoPassword.ForeColor = Color.Green
        ElseIf password1.Length >= 6 Then
            LbInfoPassword.Text = "Contraseña aceptable"
            LbInfoPassword.ForeColor = Color.Orange
        ElseIf Not String.IsNullOrEmpty(password1) Then
            LbInfoPassword.Text = "Contraseña válida"
            LbInfoPassword.ForeColor = Color.Blue
        Else
            LbInfoPassword.Text = "Dejar en blanco para mantener la contraseña actual"
            LbInfoPassword.ForeColor = Color.Gray
        End If
    End Sub

    Private Async Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If ValidarFormulario() Then
            Try
                ' Asignar valores al modelo
                _model.Username = TxtUsuario.Text.Trim()

                ' Validar usuario existente
                If _model.VerificarUsuarioExistente(_model.Username, If(_modo = App.CrudType.Edit, _model.Id, 0)) Then
                    MessageBox.Show("El nombre de usuario ya existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                ' Manejar contraseña
                If _modo = App.CrudType.Create Then
                    If String.IsNullOrEmpty(TxtPassword1.Text) Then
                        MessageBox.Show("La contraseña es requerida para nuevo usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If
                    Dim encriptacion As New Encriptacion()
                    _model.Password = encriptacion.Cifrar(TxtPassword1.Text)
                ElseIf Not String.IsNullOrEmpty(TxtPassword1.Text) Then
                    Dim encriptacion As New Encriptacion()
                    _model.Password = encriptacion.Cifrar(TxtPassword1.Text)
                End If

                Dim resultado As Boolean

                If _modo = App.CrudType.Create Then
                    resultado = Await _model.CrearUsuarioAsync()
                Else
                    resultado = Await _model.ActualizarUsuarioAsync()
                End If

                If resultado Then
                    MessageBox.Show("Usuario guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    DialogResult = DialogResult.OK
                    Close()
                Else
                    MessageBox.Show("No se pudo guardar el usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Catch ex As Exception
                MessageBox.Show($"Error al guardar usuario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Function ValidarFormulario() As Boolean
        If String.IsNullOrEmpty(TxtUsuario.Text.Trim()) Then
            MessageBox.Show("El nombre de usuario es requerido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TxtUsuario.Focus()
            Return False
        End If

        If CbPerfiles.SelectedIndex = -1 Then
            MessageBox.Show("Debe seleccionar un perfil de usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            CbPerfiles.Focus()
            Return False
        End If

        If _model.PersonaId <= 0 Then
            MessageBox.Show("Debe seleccionar una persona válida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TxtCodigo.Focus()
            Return False
        End If

        If _modo = App.CrudType.Create AndAlso String.IsNullOrEmpty(TxtPassword1.Text) Then
            MessageBox.Show("La contraseña es requerida para nuevo usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TxtPassword1.Focus()
            Return False
        End If

        If Not String.IsNullOrEmpty(TxtPassword1.Text) AndAlso TxtPassword1.Text <> TxtPassword2.Text Then
            MessageBox.Show("Las contraseñas no coinciden", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TxtPassword2.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub
End Class