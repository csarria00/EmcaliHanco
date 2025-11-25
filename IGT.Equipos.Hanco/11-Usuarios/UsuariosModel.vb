Imports System.ComponentModel
Imports System.Threading.Tasks
Imports IGT.Equipos.Core

Public Class UsuariosModel
    Implements INotifyPropertyChanged

    Private _db As New DatabaseMySQL()
    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

#Region "Propiedades"
    Private _id As Integer
    Public Property Id() As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
            NotifyPropertyChanged("Id")
        End Set
    End Property

    Private _username As String
    Public Property Username() As String
        Get
            Return _username
        End Get
        Set(value As String)
            _username = value
            NotifyPropertyChanged("Username")
        End Set
    End Property

    Private _password As String
    Public Property Password() As String
        Get
            Return _password
        End Get
        Set(value As String)
            _password = value
            NotifyPropertyChanged("Password")
        End Set
    End Property

    Private _perfilId As Integer
    Public Property PerfilId() As Integer
        Get
            Return _perfilId
        End Get
        Set(value As Integer)
            _perfilId = value
            NotifyPropertyChanged("PerfilId")
        End Set
    End Property

    Private _personaId As Integer
    Public Property PersonaId() As Integer
        Get
            Return _personaId
        End Get
        Set(value As Integer)
            _personaId = value
            NotifyPropertyChanged("PersonaId")
        End Set
    End Property

    Private _active As Boolean = True
    Public Property Active() As Boolean
        Get
            Return _active
        End Get
        Set(value As Boolean)
            _active = value
            NotifyPropertyChanged("Active")
        End Set
    End Property

    ' Propiedades de visualización
    Private _perfilNombre As String
    Public Property PerfilNombre() As String
        Get
            Return _perfilNombre
        End Get
        Set(value As String)
            _perfilNombre = value
            NotifyPropertyChanged("PerfilNombre")
        End Set
    End Property

    Private _personaCodigo As String
    Public Property PersonaCodigo() As String
        Get
            Return _personaCodigo
        End Get
        Set(value As String)
            _personaCodigo = value
            NotifyPropertyChanged("PersonaCodigo")
        End Set
    End Property

    Private _personaNombreCompleto As String
    Public Property PersonaNombreCompleto() As String
        Get
            Return _personaNombreCompleto
        End Get
        Set(value As String)
            _personaNombreCompleto = value
            NotifyPropertyChanged("PersonaNombreCompleto")
        End Set
    End Property

    Private _fechaCreacion As DateTime
    Public Property FechaCreacion() As DateTime
        Get
            Return _fechaCreacion
        End Get
        Set(value As DateTime)
            _fechaCreacion = value
            NotifyPropertyChanged("FechaCreacion")
        End Set
    End Property

    Private _fechaActualizacion As DateTime
    Public Property FechaActualizacion() As DateTime
        Get
            Return _fechaActualizacion
        End Get
        Set(value As DateTime)
            _fechaActualizacion = value
            NotifyPropertyChanged("FechaActualizacion")
        End Set
    End Property

#End Region

#Region "Métodos CRUD"
    Public Async Function ObtenerUsuarioPorIdAsync(id As Integer) As Task(Of Boolean)
        Try
            Dim query = $"
            SELECT u.*, 
                   pu.nombre AS perfil_nombre, 
                   p.codigo AS persona_codigo,
                   CONCAT(p.nombres, ' ', p.apellidos) AS persona_nombre_completo
            FROM {App.DatabaseName}tbl_usuarios u
            LEFT JOIN {App.DatabaseName}tbl_perfiles_usuario pu ON u.perfil_id = pu.id
            LEFT JOIN {App.DatabaseName}tbl_personas p ON u.persona_id = p.id
            WHERE u.id = {id}"

            If Await Task.Run(Function() _db.Get(query)) AndAlso _db.Count() > 0 Then
                Dim row = _db.Data(0)

                id = Convert.ToInt32(row("id"))
                Username = row("username").ToString()
                PerfilId = If(IsDBNull(row("perfil_id")), 0, Convert.ToInt32(row("perfil_id")))
                PersonaId = If(IsDBNull(row("persona_id")), 0, Convert.ToInt32(row("persona_id")))
                Active = Convert.ToBoolean(row("active"))
                PerfilNombre = If(IsDBNull(row("perfil_nombre")), "", row("perfil_nombre").ToString())
                PersonaCodigo = If(IsDBNull(row("persona_codigo")), "", row("persona_codigo").ToString())
                PersonaNombreCompleto = If(IsDBNull(row("persona_nombre_completo")), "", row("persona_nombre_completo").ToString())
                FechaCreacion = Convert.ToDateTime(row("fcreated"))
                FechaActualizacion = Convert.ToDateTime(row("fupdated"))

                Return True
            End If
            Return False
        Catch ex As Exception
            Throw New Exception("Error al obtener usuario: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function CrearUsuarioAsync() As Task(Of Boolean)
        Try
            Dim fields As New List(Of String) From {
                "username", "password", "perfil_id", "persona_id", "active"
            }

            Dim values As New List(Of String) From {
                Username,
                Password,
                PerfilId.ToString(),
                PersonaId.ToString(),
                Active.ToString()
            }

            Dim affectedRows = Await Task.Run(Function()
                                                  Return _db.Insert($"{App.DatabaseName}tbl_usuarios", fields, values).ExecuteNonQuery()
                                              End Function)

            Return affectedRows > 0
        Catch ex As Exception
            Throw New Exception("Error al crear usuario: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function ActualizarUsuarioAsync() As Task(Of Boolean)
        Try
            Dim db As New DatabaseMySQL()
            Dim query = $"
            UPDATE {App.DatabaseName}tbl_usuarios SET
            username = @username,
            perfil_id = @perfil_id,
            persona_id = @persona_id,
            active = @active
            WHERE id = @id"

            db.AddParameter("@id", Id)
            db.AddParameter("@username", Username)
            db.AddParameter("@perfil_id", PerfilId)
            db.AddParameter("@persona_id", PersonaId)
            db.AddParameter("@active", Active)

            ' Solo actualizar password si se proporcionó uno nuevo
            If Not String.IsNullOrEmpty(Password) Then
                query = query.Replace("SET", "SET password = @password,")
                db.AddParameter("@password", Password)
            End If

            Dim result = Await Task.Run(Function() db.ExecuteNonQuery())
            Return result > 0
        Catch ex As Exception
            Throw New Exception("Error al actualizar usuario: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function EliminarUsuarioAsync() As Task(Of Boolean)
        Try
            Dim db As New DatabaseMySQL()
            Dim query = $"UPDATE {App.DatabaseName}tbl_usuarios SET active = 0 WHERE id = {Id}"

            Dim result = Await Task.Run(Function() db.ExecuteNonQuery())
            Return result > 0
        Catch ex As Exception
            Throw New Exception("Error al eliminar usuario: " & ex.Message, ex)
        End Try
    End Function

#End Region

#Region "Métodos auxiliares"

    Private Sub NotifyPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub

    Public Function ValidarUsuario() As (Boolean, String)
        If String.IsNullOrEmpty(Username) Then
            Return (False, "El nombre de usuario es requerido")
        End If

        If PerfilId <= 0 Then
            Return (False, "Debe seleccionar un perfil de usuario")
        End If

        If PersonaId <= 0 Then
            Return (False, "Debe seleccionar una persona")
        End If

        Return (True, "")
    End Function
#End Region

#Region "Métodos para FormView"
    Public Async Function CargarPerfilesAsync() As Task(Of DataTable)
        Dim db As New DatabaseMySQL()
        Dim query = $"SELECT id, nombre FROM {App.DatabaseName}tbl_perfiles_usuario WHERE active = 1 ORDER BY nombre"

        Await Task.Run(Sub() db.Get(query))
        Return db.Data()
    End Function

    Public Async Function CargarPersonasAsync() As Task(Of DataTable)
        Dim db As New DatabaseMySQL()
        Dim query = $"SELECT id, codigo, CONCAT(nombres, ' ', apellidos) AS nombre_completo FROM {App.DatabaseName}tbl_personas WHERE active = 1 ORDER BY codigo"

        Await Task.Run(Sub() db.Get(query))
        Return db.Data()
    End Function

    Public Function VerificarUsuarioExistente(username As String, Optional excludeId As Integer = 0) As Boolean
        Dim db As New DatabaseMySQL()
        Dim query = $"SELECT id FROM {App.DatabaseName}tbl_usuarios WHERE username = '{username.Replace("'", "''")}' AND active = 1"

        If excludeId > 0 Then
            query += $" AND id <> {excludeId}"
        End If

        If db.Get(query) Then
            Return db.Count() > 0
        End If
        Return False
    End Function

    Public Async Function ObtenerCodigoPersonaPorIdAsync(personaId As Integer) As Task(Of String)
        Try
            Dim query = $"SELECT codigo FROM {App.DatabaseName}tbl_personas WHERE id = {personaId} AND active = 1"

            If Await Task.Run(Function() _db.Get(query)) AndAlso _db.Count() > 0 Then
                Return _db.Data(0)("codigo").ToString()
            End If
            Return String.Empty
        Catch ex As Exception
            Throw New Exception("Error al obtener código de persona: " & ex.Message, ex)
        End Try
    End Function
#End Region

End Class