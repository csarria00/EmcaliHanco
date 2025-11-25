Imports System.IO
Imports System.Net
Imports System.Runtime.CompilerServices
Imports System.Text
Imports System.Text.RegularExpressions



Public Module Validation
    Public Function EmailFormat(ByVal s As String) As Boolean
        Return Regex.IsMatch(s, "^([0-9a-zA-Z]([-\.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9})$")
    End Function
End Module


Public Module Allow



    <Extension()>
    Public Function IntPositiveNumberOnly(cb As ComboBox, ByVal e As System.Windows.Forms.KeyPressEventArgs) As Boolean

        'If not backspace or acceptable char flush key
        If (Not e.KeyChar = ChrW(Keys.Back) And ("0123456789").IndexOf(e.KeyChar) = -1) Then
            e.Handled = True
            Return False
        End If

        'Only one decimal allowed
        If (e.KeyChar = "." And cb.Text.ToCharArray().Count(Function(c) c = ".") > -1) Then
            e.Handled = True
            Return False
        End If

        Return True
    End Function

    <Extension()>
    Public Sub FloatPositiveNumberOnly(tb As TextBox, ByVal e As System.Windows.Forms.KeyPressEventArgs)

        'If not backspace or acceptable char flush key
        If (Not e.KeyChar = ChrW(Keys.Back) And ("0123456789.").IndexOf(e.KeyChar) = -1) Then
            e.Handled = True
        End If

        'Only one decimal allowed
        If (e.KeyChar = "." And tb.Text.ToCharArray().Count(Function(c) c = ".") > 0) Then
            e.Handled = True
        End If

        ''Deal with selected text too.
        'If tb.SelectionLength > 0 Then
        '    If tb.Text.Length <> tb.SelectionLength Then
        '        If e.KeyChar = "-" Then
        '            e.Handled = True
        '            Exit Sub 'avoid other checks, we're done
        '        End If 'e.KeyChar = "-"
        '    Else ''txtBox.Text.Length <> txtBox.SelectionLength
        '        Exit Sub 'allow it, all text is replaced
        '    End If 'txtBox.Text.Length <> txtBox.SelectionLength
        'End If 'txtBox.SelectionLength > 0

        ''Only one minus allowed and must be first char
        'If (e.KeyChar = "-" And tb.Text.ToCharArray().Count(Function(c) c = "-") > 0) Then
        '    e.Handled = True
        'End If

        'If e.KeyChar = "-" And tb.Text.Length > 0 Then
        '    e.Handled = True
        'End If


    End Sub

    <Extension()>
    Public Function FloatPositiveNumberOnly(cb As ComboBox, ByVal e As System.Windows.Forms.KeyPressEventArgs) As Boolean

        'If not backspace or acceptable char flush key
        If (Not e.KeyChar = ChrW(Keys.Back) And ("0123456789.").IndexOf(e.KeyChar) = -1) Then
            e.Handled = True
            Return False
        End If

        'Only one decimal allowed
        If (e.KeyChar = "." And cb.Text.ToCharArray().Count(Function(c) c = ".") > 0) Then
            e.Handled = True
            Return False
        End If

        Return True
    End Function

    <Extension()>
    Public Sub FloatNumberOnly(tb As TextBox, ByVal e As System.Windows.Forms.KeyPressEventArgs)

        'If not backspace or acceptable char flush key
        If (Not e.KeyChar = ChrW(Keys.Back) And ("0123456789.-").IndexOf(e.KeyChar) = -1) Then
            e.Handled = True
        End If

        'Only one decimal allowed
        If (e.KeyChar = "." And tb.Text.ToCharArray().Count(Function(c) c = ".") > 0) Then
            e.Handled = True
        End If

        'Deal with selected text too.
        If tb.SelectionLength > 0 Then
            If tb.Text.Length <> tb.SelectionLength Then
                If e.KeyChar = "-" Then
                    e.Handled = True
                    Exit Sub 'avoid other checks, we're done
                End If 'e.KeyChar = "-"
            Else ''txtBox.Text.Length <> txtBox.SelectionLength
                Exit Sub 'allow it, all text is replaced
            End If 'txtBox.Text.Length <> txtBox.SelectionLength
        End If 'txtBox.SelectionLength > 0

        'Only one minus allowed and must be first char
        If (e.KeyChar = "-" And tb.Text.ToCharArray().Count(Function(c) c = "-") > 0) Then
            e.Handled = True
        End If

        If e.KeyChar = "-" And tb.Text.Length > 0 Then
            e.Handled = True
        End If


    End Sub

End Module


Public Module TimeManager

    <Extension()>
    Public Function GetTimeDifference(dt As String, interval As DateInterval) As Long
        Dim t0 As DateTime = DateTime.ParseExact(dt, "yyyy-MM-dd HH:mm:ss", Globalization.CultureInfo.InvariantCulture)
        Dim t1 = Date.Now()

        Dim t = DateDiff(interval, t0, t1)
        Return t
    End Function

    <Extension()>
    Public Function ToDateWithFormat(value As String, format As String) As String
        Dim dt = DateTime.ParseExact(value, format, System.Globalization.CultureInfo.InvariantCulture)
        Return dt.ToString(format)
    End Function

    <Extension()>
    Public Function ToDateFile(d As Date) As String
        Return d.ToString("yyyy.MM.dd")
    End Function

End Module


Public Module FileManager

    <Extension()>
    Public Sub ToDirectory(path As String, Optional d As String = Nothing)
        Try
            Dim full = IO.Path.GetDirectoryName(path)
            IO.Directory.CreateDirectory(full)

            If d <> Nothing Then
                Dim datetime = d.ToDateWithFormat("yyyy-MM-dd HH:mm:ss")
                IO.Directory.SetCreationTime(full, datetime)
                IO.Directory.SetLastWriteTime(full, datetime)
                IO.Directory.SetLastAccessTime(full, Date.Now())
            End If
        Catch ex As Exception

        End Try
    End Sub


    <Extension()>
    Public Sub ToDirectory(path() As String, Optional d As String = Nothing)

        For Each p In path
            Try
                Dim full = IO.Path.GetDirectoryName(p)
                IO.Directory.CreateDirectory(full)

                If d <> Nothing Then
                    Dim datetime = d.ToDateWithFormat("yyyy-MM-dd HH:mm:ss")
                    IO.Directory.SetCreationTime(full, datetime)
                    IO.Directory.SetLastWriteTime(full, datetime)
                    IO.Directory.SetLastAccessTime(full, Date.Now())
                End If
            Catch ex As Exception

            End Try

        Next
    End Sub


    <Extension()>
    Public Sub ToDirectory(path As List(Of String), Optional d As String = Nothing)
        For Each p In path
            Try
                Dim full = IO.Path.GetDirectoryName(p)
                IO.Directory.CreateDirectory(full)

                If d <> Nothing Then
                    Dim datetime = d.ToDateWithFormat("yyyy-MM-dd HH:mm:ss")
                    IO.Directory.SetCreationTime(full, datetime)
                    IO.Directory.SetLastWriteTime(full, datetime)
                    IO.Directory.SetLastAccessTime(full, Date.Now())
                End If

            Catch ex As Exception
            End Try

        Next

    End Sub



    <Extension()>
    Public Function ToCopyAsFile(source As String, dest As String) As String
        Try
            'dest = dest.Replace("\\", "\").Replace("//", "/")


            ' Verificar si la carpeta temporal existe, si no, crearla
            If Not Directory.Exists(dest) Then
                Directory.CreateDirectory(dest)
            End If

            ' Obtener solo el nombre del archivo sin la ruta
            Dim nombreArchivo As String = Path.GetFileName(source)

            ' Construir la ruta de destino
            Dim rutaDestino As String = Path.Combine(dest, nombreArchivo)


            ' Copiar el archivo
            'Eliminar el archivo existente
            If IO.File.Exists(rutaDestino) Then IO.File.Delete(rutaDestino)
            File.Copy(source, rutaDestino, True)

            Return rutaDestino
        Catch ex As Exception
            App.Toast(ex.StackTrace, "Extension")
        End Try

        Return ""
    End Function



    <Extension()>
    Public Function OpenCopyTo(fileSrc As String, fileDest As String) As String

        ' Pregunta si la plantilla tiene texto
        If fileSrc Is Nothing Then
            App.Toast($"El nombre de la plantilla está vacío.")
            Return ""
        End If


        ' Pregunta si la plantilla existe en la ruta
        If IO.File.Exists(fileSrc) = False Then
            App.Toast($"No se encuentra la plantilla en {fileSrc}")
            Return ""
        End If

        'Eliminar el archivo existente
        If IO.File.Exists(fileDest) Then IO.File.Delete(fileDest)


        ' Copia la plantilla a una ubicación temporal porque la plantilla
        ' está protegida contra lectura y escritura en la ubicación actual
        Return fileSrc.ToCopyAsFile(fileDest)
    End Function

End Module


Public Module FormManager

    <Extension()>
    Public Sub AddView(control As System.Windows.Forms.Control, view As System.Windows.Forms.Form)
        view.ShowInTaskbar = False
        view.TopLevel = False
        view.FormBorderStyle = FormBorderStyle.None

        'view.Location = New Point(2, 2)
        'view.Size = New Size(control.Size.Width - 2 * view.Location.X, control.Size.Height - 2 * view.Location.Y)
        'view.Anchor += AnchorStyles.Right + AnchorStyles.Bottom
        view.Visible = True
        view.Dock = DockStyle.Fill


        control.Controls.Add(view)
        view.BringToFront()
    End Sub


    <Extension()>
    Public Sub RemoveView(control As System.Windows.Forms.Control, view As System.Windows.Forms.Form)
        view.SendToBack()
        view.Visible = False
        control.Controls.Remove(view)

        ' IMPORTANTE: Remover el manejador de eventos que causa el Dispose
        RemoveHandler control.ControlRemoved, Nothing
    End Sub


    <Extension()>
    Public Sub ExportarControlesAArchivo(form As Form)
        ' Crear el nombre del archivo basado en el nombre del formulario
        Dim nombreArchivo As String = $"{form.Name}_Controles.txt"
        Dim rutaCompleta As String = Path.Combine(Application.StartupPath, "forms", nombreArchivo)

        ' Crear el contenido del archivo
        Dim contenido As New System.Text.StringBuilder()

        contenido.AppendLine($"Lista de controles del formulario: {form.Name}")
        contenido.AppendLine($"Fecha de generación: {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}")
        contenido.AppendLine("=".PadRight(50, "="))

        ' Recorrer todos los controles del formulario
        ListarControles(form, contenido, 0)

        ' Escribir en el archivo
        Try
            File.WriteAllText(rutaCompleta, contenido.ToString())
            MessageBox.Show($"Lista de controles guardada en: {rutaCompleta}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"Error al guardar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ListarControles(control As Control, contenido As System.Text.StringBuilder, nivel As Integer)
        ' Agregar información del control actual
        contenido.AppendLine($"{New String(" "c, nivel * 2)}{control.Name} ({control.GetType().Name})")

        ' Si el control tiene controles hijos, procesarlos recursivamente
        If control.HasChildren Then
            For Each hijo As Control In control.Controls
                ListarControles(hijo, contenido, nivel + 1)
            Next
        End If
    End Sub


End Module


Public Module ConvertionManager

    <Extension>
    Function ToUnitBytes(count As Long) As Object()
        Dim r() As Object = {count, "B"}

        If count >= 1000000000 Then
            r(0) = CSng(count / 1099511627776).ConvertFloatToString(1)
            r(1) = "TB"

        ElseIf count >= 1000000000 Then
            r(0) = CSng(count / 1073741824).ConvertFloatToString(1)
            r(1) = "GB"

        ElseIf count >= 1000000 Then
            r(0) = CSng(count / 1048576.0).ConvertFloatToString(1)
            r(1) = "MB"

        ElseIf count >= 1000 Then
            r(0) = CSng(count / 1024.0).ConvertFloatToString(1)
            r(1) = "KB"

        Else
            r(0) = count.ToString("0")
            r(1) = "B"
        End If

        Return r
    End Function

    <Extension()>
    Public Function ConvertStringToFloat(value As String) As Single
        Return Convert.ToSingle(value.Replace(".", ","))
    End Function


    <Extension()>
    Public Function ToDatetimeMiliseconds(d As Date) As String
        Return d.ToString("yyyy-MM-dd HH:mm:ss.fff")
    End Function


    <Extension()>
    Public Function ToMySql(d As Date) As String
        Return d.ToString("yyyy-MM-dd HH:mm:ss")
    End Function


    <Extension()>
    Public Function ToFileDatetime(d As Date) As String
        Return d.ToString("yyMMddHHmmss")
    End Function


    <Extension()>
    Public Function ToNumberMySql(s As String) As String
        Return s.Replace(",", ".")
    End Function


    <Extension()>
    Function ConvertFloatToString(value As Single, decimals As Integer) As String
        Dim fixed As String = "0"
        If decimals > 0 Then
            fixed += "."
            For i = 1 To decimals
                fixed += "0"
            Next
        End If

        Return value.ToString(fixed).Replace(",", ".")
    End Function

End Module


Public Module RichTextBoxManager

    <Extension()>
    Public Sub SubIndex(rb As RichTextBox, start As Integer, length As Integer)
        rb.SelectionStart = start
        rb.SelectionLength = length
        rb.SelectionCharOffset = 0
        rb.SelectionFont = New Font("Segoe UI Semibold", 10, FontStyle.Bold)
        rb.SelectionLength = 0
    End Sub

End Module


Public Module DataGridViewManager

    Public Enum FileFormat
        txt = 0
        csv
    End Enum


    <Extension()>
    Public Sub LastUpdateColor(dgv As DataGridView, columnName As String, sender As Object, e As DataGridViewCellFormattingEventArgs)
        ' Solo aplicamos a la columna de FECHA ACTUALIZACIÓN
        If dgv.Columns(e.ColumnIndex).Name = columnName Then
            If e.Value IsNot Nothing Then
                Dim fechaActualizacion As DateTime
                If DateTime.TryParse(e.Value.ToString(), fechaActualizacion) Then
                    If fechaActualizacion > DateTime.Now.AddHours(-8) Then
                        e.CellStyle.BackColor = App.BackColorInfo
                        e.CellStyle.ForeColor = App.ForeColorInfo
                        e.CellStyle.Font = New Font(dgv.Font, FontStyle.Bold)
                    End If
                End If
            End If
        End If
    End Sub

    <Extension>
    Sub CopyToClipboard(dg As DataGridView)
        Dim s As String = ""
        Dim oCurrentCol As DataGridViewColumn    'Get header
        oCurrentCol = dg.Columns.GetFirstColumn(DataGridViewElementStates.Visible)
        Do
            s &= oCurrentCol.HeaderText & Chr(Keys.Tab)
            oCurrentCol = dg.Columns.GetNextColumn(oCurrentCol,
         DataGridViewElementStates.Visible, DataGridViewElementStates.None)
        Loop Until oCurrentCol Is Nothing
        s = s.Substring(0, s.Length - 1)
        s &= Environment.NewLine    'Get rows
        For Each row As DataGridViewRow In dg.Rows
            oCurrentCol = dg.Columns.GetFirstColumn(DataGridViewElementStates.Visible)
            Do
                If row.Cells(oCurrentCol.Index).Value IsNot Nothing Then
                    s &= row.Cells(oCurrentCol.Index).Value.ToString
                End If
                s &= Chr(Keys.Tab)
                oCurrentCol = dg.Columns.GetNextColumn(oCurrentCol,
              DataGridViewElementStates.Visible, DataGridViewElementStates.None)
            Loop Until oCurrentCol Is Nothing
            s = s.Substring(0, s.Length - 1)
            s &= Environment.NewLine
        Next    'Put to clipboard
        Dim o As New DataObject
        o.SetText(s)
        Clipboard.SetDataObject(o, True)
    End Sub

    <Extension()>
    Public Async Function ToFile(dg As DataGridView, filename As String, format As FileFormat, selectedRows As Boolean) As Task(Of String)
        Try
            Dim ext = format.ToString().ToLower()
            Dim file As String = $"{filename}.{ext}"
            Dim path As String = file

            '' Asegurar que el directorio existe
            'Dim directory = System.IO.Directory.GetDirectoryName(path)
            'If Not directory.Exists(directory) Then
            '    directory.CreateDirectory(directory)
            'End If

            ' Eliminar archivo existente si existe
            If System.IO.File.Exists(path) Then
                System.IO.File.Delete(path)
            End If

            Dim sb As New StringBuilder()
            Dim delimiter As String = If(format = FileFormat.txt, vbTab, ";")

            Using f As New StreamWriter(path, True, Encoding.UTF8)
                ' Encabezados (solo columnas visibles)
                For Each column As DataGridViewColumn In dg.Columns
                    If column.Visible Then
                        sb.Append($"{EscapeValue(column.HeaderText, format)}{delimiter}")
                    End If
                Next
                Await f.WriteLineAsync(sb.ToString().TrimEnd(delimiter))
                sb.Clear()

                ' Filas
                Dim rowsToExport As IEnumerable(Of DataGridViewRow)
                If selectedRows Then
                    rowsToExport = dg.SelectedRows.Cast(Of DataGridViewRow)()
                Else
                    rowsToExport = dg.Rows.Cast(Of DataGridViewRow)().Where(Function(r) Not r.IsNewRow)
                End If

                For Each row As DataGridViewRow In rowsToExport
                    For Each cell As DataGridViewCell In row.Cells
                        If cell.OwningColumn.Visible Then
                            Dim cellValue = If(cell.Value Is Nothing, "", cell.Value.ToString())
                            sb.Append($"{EscapeValue(cellValue, format)}{delimiter}")
                        End If
                    Next
                    Await f.WriteLineAsync(sb.ToString().TrimEnd(delimiter))
                    sb.Clear()
                Next
            End Using

            Return path
        Catch ex As Exception
            Throw New Exception($"Error al exportar DataGridView: {ex.Message}", ex)
        End Try
    End Function

    Private Function EscapeValue(value As String, format As FileFormat) As String
        If String.IsNullOrEmpty(value) Then Return ""

        Select Case format
            Case FileFormat.csv
                ' Escapar comillas y encerrar en comillas si contiene el delimitador
                If value.Contains(";") OrElse value.Contains("""") OrElse value.Contains(vbCr) OrElse value.Contains(vbLf) Then
                    Return $"""{value.Replace("""", """""")}"""
                Else
                    Return value
                End If
            Case FileFormat.txt
                ' Reemplazar tabs y saltos de línea
                Return value.Replace(vbTab, " ").Replace(vbCr, " ").Replace(vbLf, " ")
            Case Else
                Return value
        End Select
    End Function

    <Extension()>
    Public Sub ShowExportSuccessMessage(parentControl As Control, filePath As String)
        Try
            Dim fileName = Path.GetFileName(filePath)
            Dim directory = Path.GetDirectoryName(filePath)

            ' Mostrar mensaje con link
            If TypeOf parentControl Is Form Then
                Dim form = DirectCast(parentControl, Form)
                Using linkLabel As New LinkLabel()
                    linkLabel.Text = $"Archivo exportado: {fileName}"
                    linkLabel.Links.Add(12, fileName.Length, directory)
                    linkLabel.AutoSize = True
                    linkLabel.Location = New Point(20, 20)

                    AddHandler linkLabel.LinkClicked, Sub(sender, e)
                                                          Process.Start("explorer.exe", $"/select, ""{filePath}""")
                                                      End Sub

                    Using dialog As New Form()
                        dialog.Text = "Exportación Exitosa"
                        dialog.Size = New Size(400, 100)
                        dialog.Controls.Add(linkLabel)
                        dialog.StartPosition = FormStartPosition.CenterParent
                        dialog.ShowDialog(parentControl)
                    End Using
                End Using
            Else
                MessageBox.Show(parentControl, $"Archivo exportado: {fileName}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show(parentControl, $"Archivo exportado pero no se pudo mostrar el enlace: {ex.Message}", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Sub

    <Extension()>
    Public Sub BindDataTable(dg As DataGridView, columns As List(Of Object), table As DataTable)
        Dim selected As New List(Of Integer)

        For Each row As DataGridViewRow In dg.SelectedRows
            selected.Add(row.Index)
        Next


        dg.AutoGenerateColumns = False
        dg.Columns.Clear()

        For i = 0 To table.Columns.Count - 1
            Dim name As String = table.Columns(i).ColumnName
            Dim text As String = columns(i)(0)
            dg.Columns.Add(name, text.ToUpper())

            dg.Columns(i).DataPropertyName = name
            dg.Columns(i).Width = columns(i)(1)
            dg.Columns(i).Visible = columns(i)(2)
        Next

        dg.DataSource = table

        Try
            If dg.Rows.Count > 0 Then
                For i = 0 To selected.Count - 1
                    If i < selected.Count Then
                        dg.Rows(selected(i)).Selected = True
                    End If
                Next
                dg.Rows(0).Selected = False
            End If
        Catch ex As Exception

        End Try
    End Sub

    <Extension()>
    Public Function ToDataTableSelectedRows(dg As DataGridView, Optional selected As Boolean = False) As DataTable
        Dim table As DataTable = (dg.DataSource).Clone()

        If selected = True Then
            For Each row As DataGridViewRow In dg.SelectedRows
                Dim temp As DataTable = dg.DataSource
                table.ImportRow(temp.Rows(row.Index))
            Next
        Else
            For Each row As DataGridViewRow In dg.Rows
                Dim temp As DataTable = dg.DataSource
                table.ImportRow(temp.Rows(row.Index))
            Next
        End If

        table.AcceptChanges()
        Return table
    End Function

    <Extension()>
    Public Function ToDataTableSelectedRows(dg As DataGridView, row As DataGridViewRow) As DataTable
        Dim table As DataTable = (dg.DataSource).Clone()

        Dim temp As DataTable = dg.DataSource
        table.ImportRow(temp.Rows(row.Index))

        table.AcceptChanges()
        Return table
    End Function


End Module


Public Module DataTableManager

    <Extension()>
    Public Function FindIndexById(table As DataTable, value As String) As Integer
        Dim index As Integer = 0
        Dim Len = table.Rows.Count - 1

        For Each row As DataRow In table.Rows
            Dim id = Convert.ToString(row.Item("id"))
            If id = value Then Exit For

            index = index + 1
        Next

        Return index
    End Function

    <Extension()>
    Public Function FilterByAny(table As DataTable, keyword As String, Optional columns As List(Of Object) = Nothing) As DataTable
        Dim index As Integer = 0
        Dim dt As New DataTable

        Try
            If keyword.Length > 0 Then
                For Each item As DataColumn In table.Columns
                    If columns Is Nothing Then
                        If item.DataType = GetType(System.String) Then
                            Dim Rows = table.Select($"{item.ColumnName} LIKE '%{keyword}%'")
                            If Rows.Length > 0 Then
                                dt = Rows.CopyToDataTable()
                                Exit For
                            End If
                        End If

                    ElseIf item.DataType = GetType(System.Single) Then
                        Dim Rows = table.Select($"{item.ColumnName} LIKE '%{keyword}%'")
                        If Rows.Length > 0 Then
                            dt = Rows.CopyToDataTable()
                            Exit For
                        End If

                    Else
                        If index < columns.Count Then
                            If columns(index)(2) = True Then
                                If item.DataType = GetType(System.String) Then
                                    Dim Rows = table.Select($"{item.ColumnName} LIKE '%{keyword}%'")
                                    If Rows.Length > 0 Then
                                        dt = Rows.CopyToDataTable()
                                        Exit For
                                    End If

                                End If
                            End If

                            index += 1
                        End If
                    End If
                Next
            Else
                dt = table
            End If
        Catch ex As Exception
            App.Toast(ex)
        End Try


        Return dt
    End Function

    <Extension()>
    Public Function FilterTable(table As DataTable, from As Integer, [to] As Integer) As DataView
        Dim dv As New DataView(table)
        dv.Sort = table.Columns(0).ColumnName

        If dv.Count > 0 Then
            Dim ROW_FROM As Integer = from - 1
            Dim ROW_LIMIT As Integer = [to] - 1

            dv.RowFilter = $"
                            {dv.Sort} >= '{dv(ROW_FROM).Row(dv.Sort)}' 
                            AND 
                            {dv.Sort} <= '{dv(ROW_LIMIT).Row(dv.Sort)}'
                            "
        End If

        Return dv
    End Function

    <Extension()>
    Public Function ToTextFile(table As DataTable, filename As String, delimitter As String) As Boolean

        Try
            Dim i As Integer = 0
            Dim sw = New StreamWriter(filename, False, System.Text.Encoding.UTF8)

            For i = 0 To table.Columns.Count - 2

                sw.Write(table.Columns(i).ColumnName + ControlChars.Tab)

            Next i
            sw.Write(table.Columns(i).ColumnName)
            sw.WriteLine()


            For Each row As DataRow In table.Rows
                Dim array() As Object = row.ItemArray

                For i = 0 To array.Length - 2
                    sw.Write(array(i).ToString() + delimitter)
                Next i
                sw.Write(array(i).ToString())
                sw.WriteLine()
            Next row

            sw.Close()
            sw.Dispose()
            Return True
        Catch ex As Exception

        End Try

        Return False
    End Function

End Module


Public Module NotifyManager

    <Extension()>
    Public Sub NotifyShow(notifyLayout As TableLayoutPanel, text As String, type As App.AlertType)
        NotifyManager.ShowMessage(notifyLayout, text, type)
    End Sub

    <Extension()>
    Public Sub NotifyHide(notifyLayout As TableLayoutPanel)
        NotifyManager.ShowMessage(notifyLayout, Nothing, App.AlertType.None)
    End Sub


    <Extension()>
    Public Async Sub Show(notifyLayout As TableLayoutPanel, text As String, type As App.AlertType, Optional timeout As Integer = 6000)
        NotifyManager.ShowMessage(notifyLayout, text, type)
        Await Task.Delay(timeout)

        NotifyManager.ShowMessage(notifyLayout, Nothing, App.AlertType.None)
    End Sub

    <Extension()>
    Public Function ShowMessage(notifyLayout As TableLayoutPanel, text As String, messageType As App.AlertType) As String
        notifyLayout.Visible = False

        If Not text Is Nothing Then
            Dim nlines = text.Split(vbNewLine).Length
            Dim size = notifyLayout.Size
            notifyLayout.Size = New Size(size.Width, 20 * nlines)
        End If


        Select Case messageType
            Case App.AlertType.None
                notifyLayout.Visible = False


            Case App.AlertType.Success
                notifyLayout.BackColor = App.BackColorSuccess
                If notifyLayout.Controls.Count Then
                    Dim control = notifyLayout.Controls(0)
                    control.ForeColor = App.ForeColorSuccess
                    If TypeOf control Is LinkLabel Then
                        Dim link As LinkLabel = control
                        link.LinkColor = App.ForeColorSuccess
                    End If
                    notifyLayout.Controls(0).Text = text
                End If
                notifyLayout.Visible = True


            Case App.AlertType.Error
                notifyLayout.BackColor = App.BackColorError
                If notifyLayout.Controls.Count Then
                    Dim control = notifyLayout.Controls(0)
                    control.ForeColor = App.ForeColorError
                    If TypeOf control Is LinkLabel Then
                        Dim link As LinkLabel = control
                        link.LinkColor = App.ForeColorError
                    End If
                    notifyLayout.Controls(0).Text = text
                End If
                notifyLayout.Visible = True


            Case App.AlertType.Warning
                notifyLayout.BackColor = App.BackColorWarning
                If notifyLayout.Controls.Count Then
                    Dim control = notifyLayout.Controls(0)
                    control.ForeColor = App.ForeColorWarning
                    If TypeOf control Is LinkLabel Then
                        Dim link As LinkLabel = control
                        link.LinkColor = Color.FromArgb(200, 100, 0)
                    End If
                    notifyLayout.Controls(0).Text = text
                End If
                notifyLayout.Visible = True

        End Select

        Return text
    End Function

End Module



Public Module JsonUtils
    Public Function FormatJson(jsonString As String) As String
        Dim indentLevel As Integer = 0
        Dim formatted As New StringBuilder()
        Dim inString As Boolean = False

        For Each c As Char In jsonString
            If c = """" Then inString = Not inString

            If Not inString Then
                Select Case c
                    Case "{"c, "["c
                        formatted.AppendLine(c)
                        indentLevel += 1
                        formatted.Append(New String(" "c, indentLevel * 2))

                    Case "}"c, "]"c
                        formatted.AppendLine()
                        indentLevel -= 1
                        formatted.Append(New String(" "c, indentLevel * 2))
                        formatted.Append(c)

                    Case ","c
                        formatted.AppendLine(c)
                        formatted.Append(New String(" "c, indentLevel * 2))

                    Case Else
                        formatted.Append(c)
                End Select
            Else
                formatted.Append(c)
            End If
        Next

        Return formatted.ToString()
    End Function

    Public Function EscapeJsonValue(value As String) As String
        If value Is Nothing Then Return "null"
        Return """" & value.Replace("""", "\""").Replace(vbCr, "\r").Replace(vbLf, "\n").Replace(vbTab, "\t") & """"
    End Function
End Module