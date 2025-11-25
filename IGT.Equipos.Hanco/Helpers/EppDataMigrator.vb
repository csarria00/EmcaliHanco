'Imports System.Collections.Generic

'Public Class EmpresaManager
'    Private ReadOnly _database As MySQLDatabase

'    Public Sub New(database As MySQLDatabase)
'        _database = database
'    End Sub

'    ' Método para insertar una nueva empresa
'    Public Function InsertarEmpresa(codigo As String,
'                                   empresa As String,
'                                   razonsocial As String,
'                                   nit As String,
'                                   Optional nombres As String = Nothing,
'                                   Optional apellidos As String = Nothing,
'                                   Optional telefono As String = Nothing,
'                                   Optional direccion As String = Nothing,
'                                   Optional ciudad As String = Nothing,
'                                   Optional departamento As String = Nothing,
'                                   Optional pais As String = Nothing) As Boolean
'        ' Validar campos obligatorios
'        If String.IsNullOrWhiteSpace(codigo) OrElse
'           String.IsNullOrWhiteSpace(empresa) OrElse
'           String.IsNullOrWhiteSpace(razonsocial) OrElse
'           String.IsNullOrWhiteSpace(nit) Then
'            Throw New ArgumentException("Los campos código, empresa, razón social y NIT son obligatorios")
'        End If

'        ' Crear diccionario de parámetros
'        Dim parametros = New Dictionary(Of String, Object) From {
'            {"codigo", codigo},
'            {"empresa", empresa},
'            {"razonsocial", razonsocial},
'            {"nit", nit},
'            {"nombres", If(String.IsNullOrEmpty(nombres), DBNull.Value, nombres)},
'            {"apellidos", If(String.IsNullOrEmpty(apellidos), DBNull.Value, apellidos)},
'            {"telefono", If(String.IsNullOrEmpty(telefono), DBNull.Value, telefono)},
'            {"direccion", If(String.IsNullOrEmpty(direccion), DBNull.Value, direccion)},
'            {"ciudad", If(String.IsNullOrEmpty(ciudad), DBNull.Value, ciudad)},
'            {"departamento", If(String.IsNullOrEmpty(departamento), DBNull.Value, departamento)},
'            {"pais", If(String.IsNullOrEmpty(pais), DBNull.Value, pais)}
'        }

'        ' Consulta SQL para insertar
'        Dim sql = "INSERT INTO tbl_empresas (codigo, empresa, razonsocial, nit, nombres, apellidos, " &
'                  "telefono, direccion, ciudad, departamento, pais) " &
'                  "VALUES (@codigo, @empresa, @razonsocial, @nit, @nombres, @apellidos, " &
'                  "@telefono, @direccion, @ciudad, @departamento, @pais)"

'        ' Ejecutar la inserción
'        Dim filasAfectadas = _database.ExecuteNonQuery(sql, parametros)

'        ' Retornar true si se insertó correctamente
'        Return filasAfectadas > 0
'    End Function
'End Class