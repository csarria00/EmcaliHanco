Public Class ImportarPersonas

    Function GetColumnValue(databasename As String, othertablename As String, columname As String, value As String) As String
        Dim sql As String = $"(SELECT id FROM `{databasename}`.`{othertablename}` WHERE `{columname}` = '{value}')"
        Dim db As IDatabase = New DatabaseMySQL
        db.Get(sql)
        Dim table = db.Data()
        If table.Rows.Count Then
            Return Convert.ToString(table.Rows(0).Item(0))
        Else
            Return "NULL"
        End If
    End Function

    Function GetColumnsSQL(databasename As String, tablename As String)
        Dim names As String =
        $"
            SELECT `COLUMN_NAME` 
            FROM `INFORMATION_SCHEMA`.`COLUMNS` 
            WHERE `TABLE_SCHEMA`='{databasename}' AND `TABLE_NAME`='{tablename}';
        "
        Dim db As IDatabase = New DatabaseMySQL
        Dim result = db.Get(names)
        Dim table = db.Data()
        Dim columnNamesSQL As String = ""

        For r = 0 To table.Rows.Count - 1
            Dim colname = Convert.ToString(table.Rows(r).Item(0))

            If colname = "id" Then Continue For
            If colname = "active" Then Continue For
            If colname = "fupdated" Then Continue For
            If colname = "fcreated" Then Continue For

            columnNamesSQL += $"`{colname}`, "
        Next
        columnNamesSQL = columnNamesSQL.TrimEnd(New Char() {" ", ","})

        Return columnNamesSQL
    End Function

    Public Function GetQueryFromFile(databasename As String, tablename As String, filename As String, columns As String) As String
        Dim sql As String = ""
        'Dim columns As String = Me.GetColumnsSQL("db_hancoeppmodel_app", "tbl_personas")

        Try
            Dim path = $"{Application.StartupPath}\imports\{filename}.txt"
            Dim lines = IO.File.ReadAllLines(path)
            Dim columnIndexes As New List(Of Integer)
            Dim row = lines(0)
            Dim cols = row.Split(vbTab)


            For c = 0 To cols.Count - 1
                Dim cell = Convert.ToString(cols(c))


                If cell = "ID" Then
                    columnIndexes.Add(c)
                    Continue For
                End If

                If cell = "ÚLTIMA ACTUALIZACIÓN" Then
                    columnIndexes.Add(c)
                    Continue For
                End If

                If cell = "FECHA DE CREACIÓN" Then
                    columnIndexes.Add(c)
                    Continue For
                End If
            Next



            For r = 1 To lines.Count - 1
                row = lines(r)
                cols = row.Split(vbTab)
                sql += $"INSERT IGNORE INTO `{databasename}`.`{tablename}` ({columns}) VALUES ("


                For c = 2 To cols.Count - 2
                    Dim cell = Convert.ToString(cols(c))

                    If c = 2 Then
                        Dim id = Me.GetColumnValue(databasename, "tbl_empresas", "codigo", cell)
                        sql += $"'{id}', "
                    Else
                        sql += $"'{cell}', "
                    End If
                Next
                sql = sql.TrimEnd(New Char() {" ", ","})


                sql += ") "
                sql += ";"
                sql += vbNewLine
            Next

        Catch ex As Exception
        End Try

        Return sql
    End Function


End Class
