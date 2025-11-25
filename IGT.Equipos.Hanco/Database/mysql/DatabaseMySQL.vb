Imports System.Text
Imports System.Configuration
Imports MySql.Data.MySqlClient
Imports System.Diagnostics

Public Class DatabaseMySQL

    Private dbserve As String
    Private dbuser As String
    Private dbpass As String
    Private dbname As String
    Private dbconn As String
    Private table As String = Nothing
    Private sql As String = Nothing
    Private dt As New DataTable
    Private _exception As Exception = Nothing
    Private parameters As New Dictionary(Of String, Object)

    Private _originalData As DataTable = Nothing
    Private _currentSortExpression As String = ""

    ' Nuevo: almacenar last insert id obtenido en ExecuteNonQuery()
    Private _lastInsertId As Integer = 0

    Public ReadOnly Property Exception As Exception
        Get
            Return Me._exception
        End Get
    End Property

    Public Sub New()
        ' Leer cadena de conexión desde app.config si existe, si no fallback a valores por defecto
        Try
            Dim cs = ConfigurationManager.ConnectionStrings("MySql")
            If cs IsNot Nothing AndAlso Not String.IsNullOrEmpty(cs.ConnectionString) Then
                dbconn = cs.ConnectionString
                Return
            End If
        Catch
            ' ignorar y usar valores por defecto
        End Try

        dbserve = "localhost"
        dbuser = "root"
        dbpass = ""
        dbname = "db_hancoeppmodel_app__pc_emcali__export"
        dbconn = "server=" & dbserve & ";user=" & dbuser & ";password=" & dbpass & ";database=" & dbname & ";"
        Debug.WriteLine($"DatabaseMySQL: connection prepared -> {dbconn}")
        Try
            Logger.Instance.Write("DatabaseMySQL: instancia creada", LogModel.LogType.Database)
        Catch
        End Try
    End Sub

    ' Método para limpiar parámetros
    Private Sub ClearParameters()
        parameters.Clear()
    End Sub

    ' Método para agregar/actualizar parámetros (seguro ante duplicados)
    Public Function AddParameter(name As String, value As Object) As DatabaseMySQL
        Dim val = If(value Is Nothing, DBNull.Value, value)
        If parameters.ContainsKey(name) Then
            parameters(name) = val
        Else
            parameters.Add(name, val)
        End If
        Return Me
    End Function

    Public Function Rows(tableName As String) As DatabaseMySQL
        Me.sql = "SELECT COUNT(id) FROM " & tableName
        Return Me
    End Function

    Public Function Insert(tableName As String, fields As List(Of String), values As List(Of String)) As DatabaseMySQL
        Me.table = tableName
        Me.sql = Nothing
        ClearParameters()

        Dim columns = "("
        For Each field In fields
            columns &= "`" & field & "`,"
        Next
        columns = columns.TrimEnd(","c) & ")"

        Dim paramList = New List(Of String)
        For i As Integer = 0 To fields.Count - 1
            Dim paramName = "@" & fields(i)
            paramList.Add(paramName)
            If parameters.ContainsKey(paramName) Then
                parameters(paramName) = If(values(i) Is Nothing, DBNull.Value, values(i))
            Else
                parameters.Add(paramName, If(values(i) Is Nothing, DBNull.Value, values(i)))
            End If
        Next

        Me.sql = "INSERT INTO " & tableName & " " & columns & " VALUES (" & String.Join(",", paramList) & ")"
        Return Me
    End Function

    Public Function [Select](tableName As String, Optional columns As List(Of String) = Nothing) As DatabaseMySQL
        Me.table = tableName
        Me.sql = Nothing
        ClearParameters()

        Dim fields = If(columns Is Nothing, "*", String.Join(",", columns.Select(Function(c) $"`{c}`")))
        Me.sql = "SELECT " & fields & " FROM " & tableName
        Return Me
    End Function

    Public Function Update(tableName As String) As DatabaseMySQL
        Me.table = tableName
        Me.sql = "UPDATE " & tableName & " SET"
        ClearParameters()
        Return Me
    End Function

    Public Function [Set](field As String, value As String) As DatabaseMySQL
        Dim paramName = "@set_" & field
        Me.sql &= " `" & field & "` = " & paramName & ","
        If parameters.ContainsKey(paramName) Then
            parameters(paramName) = If(value Is Nothing, DBNull.Value, value)
        Else
            parameters.Add(paramName, If(value Is Nothing, DBNull.Value, value))
        End If
        Return Me
    End Function

    Public Function Delete(tableName As String) As DatabaseMySQL
        Me.sql = "DELETE FROM " & tableName & " "
        ClearParameters()
        Return Me
    End Function

    Public Function Where(field As String, [operator] As String, value As String) As DatabaseMySQL
        Me.sql = Me.sql.TrimEnd(","c)
        Dim paramName = "@where_" & field

        If Me.sql.IndexOf("WHERE", StringComparison.OrdinalIgnoreCase) >= 0 Then
            Me.sql &= " AND `" & field & "` " & [operator] & " " & paramName
        Else
            Me.sql &= " WHERE `" & field & "` " & [operator] & " " & paramName
        End If

        If parameters.ContainsKey(paramName) Then
            parameters(paramName) = If(value Is Nothing, DBNull.Value, value)
        Else
            parameters.Add(paramName, If(value Is Nothing, DBNull.Value, value))
        End If
        Return Me
    End Function

    Public Function [Like](field As String, value As String) As DatabaseMySQL
        Me.sql = Me.sql.TrimEnd(","c)
        Dim paramName = "@like_" & field

        If Me.sql.IndexOf("WHERE", StringComparison.OrdinalIgnoreCase) >= 0 Then
            Me.sql &= " AND `" & field & "` LIKE " & paramName
        Else
            Me.sql &= " WHERE `" & field & "` LIKE " & paramName
        End If

        If parameters.ContainsKey(paramName) Then
            parameters(paramName) = If(value Is Nothing, DBNull.Value, "%" & value & "%")
        Else
            parameters.Add(paramName, If(value Is Nothing, DBNull.Value, "%" & value & "%"))
        End If
        Return Me
    End Function

    Public Function ExecuteNonQuery() As Integer
        Dim affectedRows As Integer = 0
        _lastInsertId = 0

        Dim sw As Stopwatch = Stopwatch.StartNew()
        Try
            Logger.Instance.Write($"ExecuteNonQuery inicio. SQL: {Me.sql}", LogModel.LogType.Database)
        Catch
        End Try
        Debug.WriteLine($"ExecuteNonQuery: ejecutando SQL -> {Me.sql}")

        Using conn As New MySqlConnection(dbconn)
            Using cmd As New MySqlCommand(Me.sql, conn)
                Try
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                    conn.Open()
                    affectedRows = cmd.ExecuteNonQuery()

                    ' Capturar LastInsertedId desde el mismo comando/connection si se generó
                    Dim last = cmd.LastInsertedId
                    _lastInsertId = Convert.ToInt32(last)

                    sw.Stop()
                    Try
                        Logger.Instance.Write($"ExecuteNonQuery fin. filas={affectedRows} lastId={_lastInsertId} tiempo={sw.ElapsedMilliseconds}ms", LogModel.LogType.Database)
                    Catch
                    End Try
                    Debug.WriteLine($"ExecuteNonQuery: filas={affectedRows}, lastId={_lastInsertId}, tiempo={sw.ElapsedMilliseconds}ms")

                Catch ex As Exception
                    sw.Stop()
                    Me._exception = ex
                    affectedRows = -1
                    ' Registrar si Logger está disponible
                    Try
                        Logger.Instance.Write($"ExecuteNonQuery error: {ex.Message} - SQL: {Me.sql} tiempo={sw.ElapsedMilliseconds}ms", LogModel.LogType.Error)
                    Catch
                    End Try
                    Debug.WriteLine($"ExecuteNonQuery excepción: {ex} SQL: {Me.sql}")
                End Try
            End Using
        End Using

        ClearParameters()
        Return affectedRows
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
        Catch ex As Exception
            Me._exception = ex
        End Try
        Return result
    End Function

    Public Function [Get](Optional ByVal sqlOverride As String = Nothing) As Boolean
        Dim result As Boolean = True

        If Not String.IsNullOrEmpty(sqlOverride) Then
            Me.sql = sqlOverride
        End If

        ' Registrar consulta si Logger está disponible
        Try
            Logger.Instance.Write($"Ejecutando consulta: {Me.sql}", LogModel.LogType.Database)
        Catch
        End Try

        Debug.WriteLine($"DatabaseMySQL.Get: ejecutando -> {Me.sql}")
        Me._exception = Nothing
        Me.dt.Clear()

        Dim sw As Stopwatch = Stopwatch.StartNew()
        Using conn As New MySqlConnection(dbconn)
            Using da As New MySqlDataAdapter(Me.sql, conn)
                For Each param In parameters
                    da.SelectCommand.Parameters.AddWithValue(param.Key, param.Value)
                Next

                Try
                    da.Fill(dt)
                    sw.Stop()
                    Try
                        ' Log resumen con número de filas y tiempo
                        Dim paramSummary = String.Join(", ", parameters.Select(Function(p) $"{p.Key}={If(p.Value Is DBNull.Value, "NULL", p.Value.ToString())}"))
                        Logger.Instance.Write($"Consulta OK rows={dt.Rows.Count} tiempo={sw.ElapsedMilliseconds}ms params={paramSummary}", LogModel.LogType.Database)
                    Catch
                    End Try
                    Debug.WriteLine($"DatabaseMySQL.Get: filas={dt.Rows.Count} tiempo={sw.ElapsedMilliseconds}ms")
                Catch ex As MySqlException
                    ' Manejo específico: si falla por columna desconocida en ORDER BY, reintentar sin ORDER BY
                    Me._exception = ex
                    sw.Stop()
                    Dim msg = ex.Message
                    Try
                        Logger.Instance.Write($"Error en consulta MySqlException: {msg} - SQL: {Me.sql} tiempo={sw.ElapsedMilliseconds}ms", LogModel.LogType.Error)
                    Catch
                    End Try
                    Debug.WriteLine($"DatabaseMySQL.Get excepción (MySqlException): {ex} SQL: {Me.sql}")

                    If msg IsNot Nothing AndAlso msg.IndexOf("Unknown column", StringComparison.OrdinalIgnoreCase) >= 0 AndAlso msg.IndexOf("order clause", StringComparison.OrdinalIgnoreCase) >= 0 Then
                        Try
                            ' Eliminar última cláusula ORDER BY y reintentar una vez
                            Dim newSql = System.Text.RegularExpressions.Regex.Replace(Me.sql, "(?is)\border\s+by\b.+$", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                            If Not String.IsNullOrWhiteSpace(newSql) AndAlso Not String.Equals(newSql.Trim(), Me.sql.Trim(), StringComparison.Ordinal) Then
                                Debug.WriteLine("DatabaseMySQL.Get: reintentando sin ORDER BY (columna desconocida en ORDER BY)")
                                Try
                                    ' Intentar nuevo fill con nueva consulta
                                    Dim da2 As New MySqlDataAdapter(newSql, conn)
                                    For Each param In parameters
                                        da2.SelectCommand.Parameters.AddWithValue(param.Key, param.Value)
                                    Next
                                    dt.Clear()
                                    da2.Fill(dt)
                                    result = True
                                    Try
                                        Logger.Instance.Write($"Consulta OK (sin ORDER BY) rows={dt.Rows.Count} tiempo_reintento={sw.ElapsedMilliseconds}ms", LogModel.LogType.Database)
                                    Catch
                                    End Try
                                    Debug.WriteLine($"DatabaseMySQL.Get reintento: filas={dt.Rows.Count}")
                                Catch rex As Exception
                                    Me._exception = rex
                                    result = False
                                    Try
                                        Logger.Instance.Write($"Reintento sin ORDER BY falló: {rex.Message}", LogModel.LogType.Error)
                                    Catch
                                    End Try
                                End Try
                            Else
                                result = False
                            End If
                        Catch
                            result = False
                        End Try
                    Else
                        result = False
                    End If
                Catch ex As Exception
                    Me._exception = ex
                    result = False
                    sw.Stop()
                    Try
                        Logger.Instance.Write($"Error en consulta: {ex.Message} - SQL: {Me.sql} tiempo={sw.ElapsedMilliseconds}ms", LogModel.LogType.Error)
                    Catch
                    End Try
                    Debug.WriteLine($"DatabaseMySQL.Get excepción: {ex} SQL: {Me.sql}")
                End Try
            End Using
        End Using

        ClearParameters()
        Return result
    End Function

    Public Function [And]() As DatabaseMySQL
        Me.sql &= " AND "
        Return Me
    End Function

    Public Function [Or]() As DatabaseMySQL
        Me.sql &= " OR "
        Return Me
    End Function

    Public Function BeginGroup() As DatabaseMySQL
        Me.sql &= " ("
        Return Me
    End Function

    Public Function EndGroup() As DatabaseMySQL
        Me.sql &= " ) "
        Return Me
    End Function

    Public Function OrderBy(key As String, asc As String, Optional limit As String = Nothing) As DatabaseMySQL
        Me.sql &= " ORDER BY `" & key & "` " & asc
        If Not String.IsNullOrEmpty(limit) Then
            Me.sql &= " LIMIT " & limit
        End If
        Return Me
    End Function

    Public Function LeftJoin(other_table As String, self_field As String, [operator] As String, other_field As String) As DatabaseMySQL
        Me.sql &= " LEFT JOIN " & other_table & " ON " & self_field & " " & [operator] & " " & other_field
        Return Me
    End Function

    Public Function AlterTable(Optional tableName As String = Nothing) As DatabaseMySQL
        If Not String.IsNullOrEmpty(tableName) Then
            Me.table = tableName
        End If

        If String.IsNullOrEmpty(Me.table) Then
            Throw New InvalidOperationException("No se ha especificado una tabla para ALTER")
        End If

        Me.sql = "ALTER TABLE `" & Me.table & "` AUTO_INCREMENT = 1;"
        Return Me
    End Function

    Public Function GetLastInsertId() As Integer
        ' Preferir valor capturado durante ExecuteNonQuery()
        If _lastInsertId > 0 Then
            Return _lastInsertId
        End If

        Dim lastId As Integer = 0
        Using conn As New MySqlConnection(dbconn)
            Using cmd As New MySqlCommand("SELECT LAST_INSERT_ID()", conn)
                Try
                    conn.Open()
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        lastId = Convert.ToInt32(result)
                    End If
                Catch ex As Exception
                    Me._exception = ex
                    lastId = -1
                End Try
            End Using
        End Using
        Return lastId
    End Function

    ' FILTRO
    Public Function FilterLocally(filterExpression As String) As DataTable
        Try
            If _originalData Is Nothing Then
                _originalData = dt.Copy()
            End If

            If String.IsNullOrEmpty(filterExpression) Then
                dt = _originalData.Copy()
            Else
                Dim filteredRows() As DataRow = _originalData.Select(filterExpression)
                dt = _originalData.Clone()
                For Each row As DataRow In filteredRows
                    dt.ImportRow(row)
                Next
            End If
        Catch ex As Exception
            ' Registrar si logger disponible
            Try
                Logger.Instance.Write($"FilterLocally error: {ex.Message} - Expr: {filterExpression}", LogModel.LogType.Error)
            Catch
            End Try
            Debug.WriteLine($"FilterLocally excepción: {ex}")
        End Try

        Return dt
    End Function

    Public Function FilterByColumn(columnName As String, searchValue As String) As DataTable
        If _originalData Is Nothing Then _originalData = dt.Copy()

        If String.IsNullOrEmpty(searchValue) Then
            Return _originalData.Copy()
        Else
            Dim dv As New DataView(_originalData)
            dv.RowFilter = $"[{columnName}] LIKE '%{EscapeLikeValue(searchValue)}%'"
            Return dv.ToTable()
        End If
    End Function

    Public Sub ResetLocalFilter()
        If _originalData IsNot Nothing Then
            dt = _originalData.Copy()
            _originalData = Nothing
        End If
    End Sub

    Private Function EscapeLikeValue(value As String) As String
        Dim sb As New StringBuilder(value)
        sb.Replace("[", "[[]")
        sb.Replace("%", "[%]")
        sb.Replace("_", "[_]")
        sb.Replace("'", "''")
        Return sb.ToString()
    End Function

    ' SORT
    Public Function ApplyLocalSort(sortExpression As String) As Boolean
        Try
            If _originalData Is Nothing Then
                _originalData = dt.Copy()
            End If

            _currentSortExpression = sortExpression

            Dim dv As New DataView(_originalData)
            dv.Sort = sortExpression
            dt = dv.ToTable()

            Return True
        Catch ex As Exception
            _exception = ex
            Return False
        End Try
    End Function

    Public Sub ResetLocalSort()
        If _originalData IsNot Nothing Then
            dt = _originalData.Copy()
            _currentSortExpression = ""
        End If
    End Sub

    Public ReadOnly Property CurrentSort As String
        Get
            Return _currentSortExpression
        End Get
    End Property

End Class

