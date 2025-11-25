Imports IGT.Equipos.Core
Imports MySql.Data.MySqlClient

Public Class AuthService
    Private ReadOnly _encryption As New Encriptacion()

    Public Function Login(username As String, password As String) As UserSession
        ' Validaciones básicas
        If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
            Throw New ArgumentException("Usuario y contraseña son requeridos")
        End If

        ' Ciframos la contraseña para compararla con la BD
        Dim encryptedPassword = _encryption.Cifrar(password)

        Dim sql As String = "
        SELECT 
            t2.id           as id,
            t0.username     as username,
            t1.id           as profileid,
            t1.nombre       as profile,
            t2.codigo       as personaCodigo,
            t2.nombres      as nombres,
            t2.apellidos    as apellidos,
            t2.email        as email,
            t2.empresa_id   as empresaid, 
            t1.descripcion  as descripcion
        FROM 
            tbl_usuarios t0 
        INNER JOIN tbl_perfiles_usuario t1 ON t1.id = t0.perfil_id 
        INNER JOIN tbl_personas         t2 ON t2.id = t0.persona_id 
        WHERE t0.username = @username AND t0.password = @password AND t0.active = 1"

        Dim db As New DatabaseMySQL
        ' Usamos el método AddParameter de tu clase DatabaseMySQL
        db.AddParameter("@username", username)
        db.AddParameter("@password", encryptedPassword)

        ' Ejecutamos la consulta usando el método Get de tu clase
        If db.Get(sql) Then
            If db.Count() > 0 Then
                Return New UserSession(db.Data(0))
            End If
        Else
            ' Manejo de error si es necesario
            If db.Exception IsNot Nothing Then
                Throw New Exception("Error en la consulta de login: " & db.Exception.Message)
            End If
        End If

        Return Nothing
    End Function

End Class