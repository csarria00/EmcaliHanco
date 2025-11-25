Public Class UserSession
    Public Property Id As Integer
    Public Property Username As String
    Public Property ProfileId As Integer
    Public Property ProfileName As String
    Public Property PersonaCodigo As String
    Public Property Nombres As String
    Public Property Apellidos As String
    Public Property Email As String
    Public Property EmpresaId As Integer
    Public Property Descripcion As String

    Public Sub New(row As DataRow)
        Id = If(row("id") Is DBNull.Value, 0, Convert.ToInt32(row("id")))
        Username = If(row("username") Is DBNull.Value, String.Empty, row("username").ToString())
        ProfileId = If(row("profileid") Is DBNull.Value, 0, Convert.ToInt32(row("profileid")))
        ProfileName = If(row("profile") Is DBNull.Value, String.Empty, row("profile").ToString())
        PersonaCodigo = If(row("personaCodigo") Is DBNull.Value, String.Empty, row("personaCodigo").ToString())
        Nombres = If(row("nombres") Is DBNull.Value, String.Empty, row("nombres").ToString())
        Apellidos = If(row("apellidos") Is DBNull.Value, String.Empty, row("apellidos").ToString())
        Email = If(row("email") Is DBNull.Value, String.Empty, row("email").ToString())
        EmpresaId = If(row("empresaid") Is DBNull.Value, 0, Convert.ToInt32(row("empresaid")))
        Descripcion = If(row("descripcion") Is DBNull.Value, 0, row("descripcion").ToString())
    End Sub


    Public ReadOnly Property NombreCompeto
        Get
            Return $"{Me.Nombres} {Me.Apellidos}"
        End Get
    End Property



    ' Nuevas propiedades para control de acceso
    Public ReadOnly Property IsSuperAdmin As Boolean
        Get
            Return ProfileId = 1 ' Asumiendo que 1 es Superadministrador
        End Get
    End Property

    Public ReadOnly Property IsAdmin As Boolean
        Get
            Return ProfileId = 2 ' Asumiendo que 2 es Administrator
        End Get
    End Property

    Public ReadOnly Property IsEvaluador As Boolean
        Get
            Return ProfileId = 3 ' Asumiendo que 3 es Evaluador
        End Get
    End Property

    Public ReadOnly Property IsOperador As Boolean
        Get
            Return ProfileId = 4 ' Asumiendo que 4 es Operador
        End Get
    End Property

    Public ReadOnly Property IsConsultor As Boolean
        Get
            Return ProfileId = 5 ' Asumiendo que 5 es Consultor
        End Get
    End Property


End Class