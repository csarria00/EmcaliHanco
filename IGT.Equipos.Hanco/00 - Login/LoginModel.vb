Imports IGT.Equipos.Core
Imports Mysqlx.XDevAPI.Relational

Public Class LoginModel
    Inherits Model

    Public username As String
    Public password As String
    Public email As String
    Public profilerid As UsuariosModel.Perfil = UsuariosModel.Perfil.None
    Public persona As PersonasModel

    Sub New()
        Me.Reset()
    End Sub

    Public Overrides Sub Reset()
        Me.email = ""
        Me.username = ""
        Me.password = ""
        Me.profilerid = UsuariosModel.Perfil.None

        Me.persona = New PersonasModel()
    End Sub

    Public Overrides Function Descripcion() As String
        Return ""
    End Function


    Public Function Validate() As Boolean
        If (Me.username = "" Or Me.password = "") Then
            Return False
        End If

        Return True
    End Function

    Public Function Signin() As DataRow
        Dim sql As String = $"
			SELECT 
				t2.id 				as id,
                t0.username 		as username,
				t1.id 		        as profileid,
                t1.name             as profile,
				t2.codigo 		    as personaCodigo,
                t2.nombres          as nombres,
                t2.apellidos        as apellidos,
                t2.email            as email,
                t2.empresaid        as empresaid 
			FROM 
				tbl_usuarios t0 
			INNER JOIN tbl_usuarios__perfiles   t1    ON t1.id = t0.profileid 
			INNER JOIN tbl_personas             t2    ON t2.id = t0.personaid 
			WHERE t0.username = '{Me.username}' AND t0.password = '{Me.password}'"
        Dim db As IDatabase = New DatabaseMySQL
        Dim result = db.Get(sql)
        Dim table = db.Data()
        Return If(table.Rows.Count > 0, table.Rows(0), Nothing)
    End Function


End Class
