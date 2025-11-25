Imports System.Text
Imports IGT.Equipos.Core

Public Class LoginView

    Dim userSession As UserSession

    Private Sub LoginView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.InitializeXampp()
    End Sub


    Private Sub LoginView_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Try
            If SessionManager.IsLoggedIn Then
                Logger.Instance.Write($"Cierre desde LoginView - Usuario: {SessionManager.CurrentSession.Username}", LogModel.LogType.Sesion)
            End If
            Application.Exit()
        Catch ex As Exception
            Debug.WriteLine($"Error al cerrar aplicación: {ex.Message}")
        End Try
    End Sub


    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Validar campos
        If String.IsNullOrWhiteSpace(TbUsername.Text) Then
            Logger.Instance.Write("Intento de login sin nombre de usuario", LogModel.LogType.Sesion)
            MessageBox.Show("Por favor ingrese su nombre de usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TbUsername.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(TbPassword.Text) Then
            Logger.Instance.Write("Intento de login sin contraseña", LogModel.LogType.Sesion)
            MessageBox.Show("Por favor ingrese su contraseña", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TbPassword.Focus()
            Return
        End If

        ' Deshabilitar botón para evitar múltiples clics
        BtnLogin.Enabled = False
        Cursor = Cursors.WaitCursor

        Try
            Dim authService As New AuthService()
            userSession = authService.Login(TbUsername.Text.Trim(), TbPassword.Text)

            If userSession IsNot Nothing Then
                Logger.Instance.Write($"Login exitoso - Usuario: {userSession.Username}", LogModel.LogType.Sesion)


                SessionManager.Login(userSession) ' Guardar la sesión
                Me.DialogResult = DialogResult.OK


                ' Login exitoso
                Me.Hide()


                ' Crear y mostrar el formulario principal
                Dim mainForm As New Main()
                mainForm.Show()
            Else
                Logger.Instance.Write("Usuario o contraseña incorrectos", LogModel.LogType.Sesion)
                MessageBox.Show("Usuario o contraseña incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                tbPassword.SelectAll()
                tbPassword.Focus()
            End If
        Catch ex As Exception
            Logger.Instance.Write($"Error en login: {ex.Message}", LogModel.LogType.Error)
            MessageBox.Show($"Error al iniciar sesión: {ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            btnLogin.Enabled = True
            Cursor = Cursors.Default
        End Try
    End Sub


    ' Opcional: Permitir login con Enter
    Private Sub tbPassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles tbPassword.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            btnLogin.PerformClick()
        End If
    End Sub



#Region "0001 - XAMPP"


    Private ReadOnly _xamppManager As New XamppManager()
    Private _xamppReady As Boolean = False

    Private Sub InitializeXampp()
        ' Suscribirse a los eventos
        AddHandler _xamppManager.XamppStarted, AddressOf OnXamppStarted
        AddHandler _xamppManager.XamppFailed, AddressOf OnXamppFailed
        AddHandler _xamppManager.XamppNotFound, AddressOf OnXamppNotFound



        Cursor = Cursors.WaitCursor
        'StatusLabel.Text = "Verificando XAMPP..."
        Application.DoEvents()

        _xamppReady = _xamppManager.InitializeXampp()

        If _xamppReady Then
            If _xamppManager.AreXamppServicesRunning() Then
                ' StatusLabel.Text = "XAMPP listo"
            Else
                'StatusLabel.Text = "XAMPP iniciado pero servicios no corriendo"
                'MessageBox.Show("Los servicios de Apache/MySQL no están corriendo. " &
                '               "Por favor inícialos manualmente desde el panel de control de XAMPP.",
                '               "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If

        Cursor = Cursors.Default
    End Sub

    Private Sub OnXamppStarted(sender As Object, e As EventArgs)
        ' XAMPP se inició correctamente
        'StatusLabel.Text = "XAMPP iniciado correctamente"
    End Sub

    Private Sub OnXamppFailed(sender As Object, message As String)
        ' Hubo un error al iniciar XAMPP
        'StatusLabel.Text = "Error con XAMPP"
        MessageBox.Show(message, "Error con XAMPP", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Private Sub OnXamppNotFound(sender As Object, e As EventArgs)
        ' XAMPP no está instalado
        'StatusLabel.Text = "XAMPP no encontrado"
        Dim result = MessageBox.Show("XAMPP no parece estar instalado en este equipo. ¿Deseas descargarlo ahora?",
                                    "XAMPP no encontrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Process.Start("https://www.apachefriends.org/download.html")
        End If
    End Sub


#End Region




End Class
