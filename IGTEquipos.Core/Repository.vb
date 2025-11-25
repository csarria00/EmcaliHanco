Imports MySql.Data.MySqlClient

Public Class Repository


    Private dbserve As String
    Private dbuser As String
    Private dbpass As String
    Private dbname As String
    Private dbconn As String

    Private table As String = Nothing
    Private sql As String = Nothing
    Private dt As New DataTable

    Private _exception As Exception = Nothing
    Public ReadOnly Property Exception As Exception
        Get
            Return Me._exception
        End Get
    End Property


    Sub New()
        dbserve = "localhost" '"172.20.44.113"
        dbuser = "root"
        dbpass = ""
        dbname = "db_hancoeppmodel_app"
        dbconn = "data source=" + dbserve + "; user=" + dbuser + "; password=" + dbpass + "; database=" + dbname
    End Sub


    Public Function Rows(table As String) As Repository
        Me.sql = "Select COUNT(id) FROM " + table
        Return Me
    End Function


    Public Function Insert(table As String, fields As List(Of String), values As List(Of String)) As Repository
        Me.table = table
        Me.sql = Nothing

        Dim columns = "("
        For Each field In fields
            columns += "" + field + "" + ","
        Next
        columns = columns.TrimEnd(",")
        columns += ")"

        Dim rows = "("
        For Each value In values
            rows += "'" + value + "'" + ","
        Next
        rows = rows.TrimEnd(",")
        rows += ")"

        Me.sql = " INSERT INTO " + table + " " + columns + " VALUES " + rows
        Return Me
    End Function


    Public Function [Select](table As String, Optional columns As List(Of String) = Nothing) As Repository
        Me.table = table
        Me.sql = Nothing

        Dim fields = ""
        If IsNothing(columns) = True Then
            fields = "*"
        Else
            For Each col In columns
                fields += "" + col + "" + ","
            Next
            fields = fields.TrimEnd(",")
        End If

        Me.sql = " SELECT " + fields + " FROM " + table

        Return Me
    End Function


    Public Function Update(table As String) As Repository
        Me.sql = " UPDATE " + table + " SET"
        Return Me
    End Function


    Public Function [Set](field As String, value As String) As Repository
        Me.sql += " " + field + " = '" + value + "',"
        Return Me
    End Function


    Public Function Delete(table As String) As Repository
        Me.sql = " DELETE FROM " + table + " "
        Return Me
    End Function


    Public Function Where(field As String, [operator] As String, value As String) As Repository
        Me.sql = Me.sql.TrimEnd(",")

        If Me.sql.Contains("WHERE") = True Then
            Me.sql += field + [operator] + "'" + value + "'"
        Else
            Me.sql += " WHERE " + field + [operator] + "'" + value + "'"
        End If

        Return Me
    End Function


    Public Function [Like](field As String, value As String) As Repository
        Me.sql = Me.sql.TrimEnd(",")

        If Me.sql.Contains("WHERE") = True Then
            Me.sql += "`" + field + "`" + " LIKE '" + value + "%" + "'"
        Else
            Me.sql += " WHERE " + "`" + field + "`" + " LIKE '" + value + "%" + "'"
        End If

        Return Me
    End Function


    Public Function OrderBy(key As String, asc As String, limit As String) As Repository
        If IsNothing(limit) = True Then
            Me.sql += " ORDER BY " + "`" + key + "`" + " " + asc
        Else
            Me.sql += " ORDER BY " + "`" + key + "`" + " " + asc + " LIMIT " + limit
        End If

        Return Me
    End Function


    Public Function Begin() As Repository
        Me.sql += " ("
        Return Me
    End Function


    Public Function [End]() As Repository
        Me.sql += " ) "
        Return Me
    End Function


    Public Function [And]() As Repository
        Me.sql += " AND "
        Return Me
    End Function


    Public Function [Or]() As Repository
        Me.sql += " OR "
        Return Me
    End Function


    Public Function AlterTable(Optional table As String = Nothing) As Repository
        If Not table Is Nothing Then
            Me.table = table
        End If

        Me.sql = "ALTER TABLE " & Me.table & " AUTO_INCREMENT = 1;"
        Return Me
    End Function


    Public Function LeftJoin(other_table As String, self_field As String, [operator] As String, other_field As String) As Repository
        Me.sql += " LEFT JOIN " & other_table & " ON " & self_field & " = " & other_field
        Return Me
    End Function


    Public Function GetSql() As String
        Return Me.sql
    End Function

    Public Function Count() As Integer
        Return Me.dt.Rows.Count
    End Function


    Public Function Data() As DataTable
        If Me.dt.Rows.Count > 0 Then
            Return Me.dt
        Else
            Return New DataTable()
        End If
    End Function


    Public Function Data(rowIndex As Integer) As DataRow
        Dim result As DataRow = Nothing

        Try
            result = dt.Rows(rowIndex)

        Catch ex As ArgumentException
            'Modales.ShowException("Database", "Data", "ArgumentException", ex.Message)
        Catch ex As InvalidCastException
            'Modales.ShowException("Database", "Data", "InvalidCastException", ex.Message)
        Catch ex As ConstraintException
            'Modales.ShowException("Database", "Data", "ConstraintException", ex.Message)
        Catch ex As ReadOnlyException
            'Modales.ShowException("Database", "Data", "ReadOnlyException", ex.Message)
        Catch ex As NoNullAllowedException
            'Modales.ShowException("Database", "Data", "NoNullAllowedException", ex.Message)
        Catch ex As DeletedRowInaccessibleException
            'Modales.ShowException("Database", "Data", "DeletedRowInaccessibleException", ex.Message)
        Catch ex As Exception
            'Modales.ShowException("Database", "Data", "Exception", ex.Message)
        End Try

        Return result
    End Function


    Public Function [Get](Optional ByVal sql As String = Nothing) As Boolean
        Dim result As Boolean = True
        If (Not sql Is Nothing) Then Me.sql = sql
        Me._exception = Nothing
        Me.dt.Rows.Clear()


        Using conn As New MySqlConnection(dbconn)
            Using da As New MySqlDataAdapter(Me.sql, conn)
                Try
                    da.Fill(dt)

                Catch ex As Exception
                    Me._exception = ex
                    result = False
                End Try
            End Using
        End Using


        Return result
    End Function


    Public Async Function GetAsync(Optional ByVal sql As String = Nothing) As Task(Of Boolean)
        Dim result As Boolean = True
        If (Not sql Is Nothing) Then Me.sql = sql
        Me._exception = Nothing
        Me.dt.Rows.Clear()


        Using conn As New MySqlConnection(dbconn)
            Using da As New MySqlDataAdapter(Me.sql, conn)
                Try
                    Await da.FillAsync(dt)

                Catch ex As Exception
                    Me._exception = ex
                    result = False
                End Try
            End Using
        End Using


        Return result
    End Function


End Class
