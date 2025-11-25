Public NotInheritable Class SessionManager
    Private Shared _currentSession As UserSession

    ' Propiedad pública para acceder a la sesión actual
    Public Shared Property CurrentSession As UserSession
        Get
            Return _currentSession
        End Get
        Private Set(value As UserSession)
            _currentSession = value
        End Set
    End Property

    ' Método para iniciar sesión
    Public Shared Sub Login(session As UserSession)
        CurrentSession = session
    End Sub

    ' Método para cerrar sesión
    Public Shared Sub Logout()
        CurrentSession = Nothing
    End Sub

    ' Verificar si hay una sesión activa
    Public Shared ReadOnly Property IsLoggedIn As Boolean
        Get
            Return CurrentSession IsNot Nothing
        End Get
    End Property
End Class