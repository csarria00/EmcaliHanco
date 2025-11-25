Public Interface IDatabase
    ' Propiedades
    ReadOnly Property Exception As Exception

    ' Métodos básicos CRUD
    Function Rows(table As String) As IDatabase
    Function Insert(table As String, fields As List(Of String), values As List(Of String)) As IDatabase
    Function [Select](table As String, Optional columns As List(Of String) = Nothing) As IDatabase
    Function Update(table As String) As IDatabase
    Function [Set](field As String, value As String) As IDatabase
    Function Delete(table As String) As IDatabase

    ' Métodos para condiciones
    Function Where(field As String, [operator] As String, value As String) As IDatabase
    Function [Like](field As String, value As String) As IDatabase
    Function [And]() As IDatabase
    Function [Or]() As IDatabase
    Function BeginGroup() As IDatabase
    Function EndGroup() As IDatabase

    ' Métodos para ordenamiento y agrupación
    Function OrderBy(key As String, asc As String, Optional limit As String = Nothing) As IDatabase
    Function LeftJoin(other_table As String, self_field As String, [operator] As String, other_field As String) As IDatabase

    ' Métodos para manejo de tablas
    Function AlterTable(Optional table As String = Nothing) As IDatabase

    ' Métodos para parámetros (seguridad contra inyección SQL)
    Function AddParameter(name As String, value As Object) As IDatabase

    ' Métodos de ejecución
    Function ExecuteNonQuery() As Integer
    Function [Get](Optional sql As String = Nothing) As Boolean

    ' Métodos para obtener resultados
    Function GetSql() As String
    Function Count() As Integer
    Function Data() As DataTable
    Function Data(rowIndex As Integer) As DataRow
    Function GetLastInsertId() As Integer
End Interface