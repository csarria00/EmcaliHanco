Public Class ImportarElementos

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

    Function GetColumnValue2(databasename As String, othertablename As String, columname As String, columname2 As String, value As String) As String
        Dim a As String = ""
        Dim b As String = ""
        Dim c As String = ""
        Dim d As String = ""
        Dim sql As String = ""
        Dim db As IDatabase = New DatabaseMySQL
        Dim table As New DataTable
        Dim partes() As String = value.Split(" ")


        If partes.Length > 3 Then
            a = partes(0)
            b = partes(1)
            c = partes(2)
            d = partes(3)

            a = $"{a} {b}"
            b = $"{c} {d}"
            sql = $"(SELECT id FROM `{databasename}`.`{othertablename}` WHERE `{columname}` = '{a}' AND `{columname2}` = '{b}')"
            db.Get(sql)
            table = db.Data()
        ElseIf partes.Length > 2 Then
            a = partes(0)
            b = partes(1)
            c = partes(2)

            a = $"{a}"
            b = $"{b} {c}"
            sql = $"(SELECT id FROM `{databasename}`.`{othertablename}` WHERE `{columname}` = '{a}' AND `{columname2}` = '{b}')"
            db.Get(sql)
            table = db.Data()

        ElseIf partes.Length > 1 Then
            a = partes(0)
            b = partes(1)

            sql = $"(SELECT id FROM `{databasename}`.`{othertablename}` WHERE `{columname}` = '{a}' OR `{columname2}` = '{b}')"
            db.Get(sql)
            table = db.Data()
        ElseIf partes.Length > 0 Then
            a = partes(0)

            sql = $"(SELECT id FROM `{databasename}`.`{othertablename}` WHERE `{columname}` = '{a}')"
            db.Get(sql)
            table = db.Data()

        End If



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



End Class
