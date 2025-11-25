Imports Microsoft.Office.Interop
Imports System.Runtime.InteropServices
Imports System.Threading
Imports IGT.Equipos.Core

Public Class ExcelPresenter
    Inherits Presenter

    Private ready As Boolean = False
    Private result As Boolean = True
    Private models As List(Of ExcelModel) = Nothing

    Public ReadOnly Property IsReady As Boolean
        Get
            Return Me.ready
        End Get
    End Property

    Sub New()
        Me.models = New List(Of ExcelModel)
    End Sub

    Public Overrides Async Function Init() As Task
        Await Task.Delay(1)
    End Function

    Public Overrides Async Function Update() As Task
        Await Task.Delay(1)
    End Function

    Public Sub Add(model As ExcelModel)
        Me.models.Add(model)
    End Sub

    Public Sub Export()
        Dim pw = New ProcessWorker(AddressOf Me.Run)
    End Sub

    Public Async Function ExportAsync() As Task(Of Boolean)
        Me.ready = False
        Dim pw = New ProcessWorker(AddressOf Me.Run)

        While (Me.ready = False)
            Await Task.Delay(100)
        End While

        pw = Nothing
        Return True
    End Function

    Private Sub Run()
        'If IO.File.Exists(Me.models(0).filein) = False Then
        '    App.Toast($"No se pudo econtrar la plantilla en {Me.models(0).filein}")
        '    Me.ready = True
        '    Me.result = True
        '    Return
        'End If

        Dim sheet = ExcelModel.DATASHEETNAME
        Dim xapp As Excel.Application = New Excel.Application
        Dim workbook As Excel.Workbook = xapp.Workbooks.Open(Me.models(0).filein)
        xapp.DisplayAlerts = False
        xapp.Visible = False
        Me.result = True
        Me.ready = False


        For Each e As ExcelModel In Me.models
            Thread.Sleep(50)


            '1. Pregunta si la plantilla tiene texto
            If e.filein Is Nothing Then
                App.Toast($"El nombre de la plantilla está vacío.")
                Continue For
            End If

            '2. Pregunta si el número de columanas es igual al número de filas
            If e.cols.Count <> e.rows.Count Then
                App.Toast($"El número de columnas {e.cols.Count} es diferente al número de filas {e.rows.Count}.")
                Continue For
            End If

            '3. Pregunta si la plantilla existe en la ruta
            If IO.File.Exists(e.filein) = False Then
                App.Toast($"No se encuentra la plantilla en {e.filein}")
                Continue For
            End If

            '4. Abre la plantilla
            'Dim xapp As Excel.Application = New Excel.Application
            'Dim workbook As Excel.Workbook = xapp.Workbooks.Open(e.filein)
            'xapp.DisplayAlerts = False

            Try
                Dim Cols As Integer = e.cols.Count - 1
                Dim Rows As Integer = e.rows.Count - 1
                Dim Lens As Integer = If(Cols < Rows, Cols, Rows)

                '1. Copia los valores en celda correspondiente
                For i = 0 To Lens
                    If (i >= e.cols.Count Or i >= e.rows.Count) Then Exit For

                    Dim key = e.cols(i)
                    Dim value = e.rows(i)
                    xapp.Sheets(sheet).Range(key).Value2 = value
                Next


                '2. Exportar formato
                If IO.File.Exists(e.fileout) Then IO.File.Delete(e.fileout)

                Select Case e.format
                    Case ExcelModel.ExportFormat.Txt
                        If e.fileouts.Count Then
                            For Each file In e.fileouts
                                workbook.SaveAs(file, Excel.XlFileFormat.xlUnicodeText)
                            Next
                        Else
                            workbook.SaveAs(e.fileout, Excel.XlFileFormat.xlUnicodeText)
                        End If


                    Case ExcelModel.ExportFormat.Csv
                        If e.fileouts.Count Then
                            For Each file In e.fileouts
                                workbook.SaveAs(file, Excel.XlFileFormat.xlCSV)
                            Next
                        Else
                            workbook.SaveAs(e.fileout, Excel.XlFileFormat.xlCSV)
                        End If


                    Case ExcelModel.ExportFormat.Html
                        If e.fileouts.Count Then
                            For Each file In e.fileouts
                                workbook.ActiveSheet.SaveAs(file, FileFormat:=Excel.XlFileFormat.xlHtml)
                            Next
                        Else
                            workbook.ActiveSheet.SaveAs(e.fileout, FileFormat:=Excel.XlFileFormat.xlHtml)
                        End If


                    Case ExcelModel.ExportFormat.PdfSimple
                        If e.fileouts.Count Then
                            For i = 0 To e.fileouts.Count - 1
                                Dim file = e.fileouts(i)
                                Dim sFrom = e.sheetsFrom(i)
                                Dim sTo = e.sheetsTo(i)
                                Dim dt = If(e.datetimes.Count, e.datetimes(i).ToDateWithFormat("yyyy-MM-dd HH:mm:ss"), Nothing)

                                workbook.ActiveSheet.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, file)

                                If dt IsNot Nothing Then
                                    Thread.Sleep(1)
                                    IO.File.SetCreationTime(file, dt)
                                    IO.File.SetLastWriteTime(file, dt)
                                End If
                            Next
                        Else

                            workbook.ActiveSheet.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, e.fileout)
                        End If



                    Case ExcelModel.ExportFormat.Pdf
                        If e.fileouts.Count Then
                            For i = 0 To e.fileouts.Count - 1
                                Dim file = e.fileouts(i)
                                Dim sFrom = e.sheetsFrom(i)
                                Dim sTo = e.sheetsTo(i)
                                Dim dt = If(e.datetimes.Count, e.datetimes(i).ToDateWithFormat("yyyy-MM-dd HH:mm:ss"), Nothing)
                                Dim len As Integer = workbook.Sheets.Count

                                workbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, file, Excel.XlFixedFormatQuality.xlQualityStandard, True, True, sFrom, sTo, True)
                                CType(workbook.Sheets(1), Excel.Worksheet).Move(After:=workbook.Worksheets(len))
                                Thread.Sleep(10)


                                If dt IsNot Nothing Then
                                    Thread.Sleep(1)
                                    IO.File.SetCreationTime(file, dt)
                                    IO.File.SetLastWriteTime(file, dt)
                                End If
                            Next
                        Else
                            workbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, e.fileout, Excel.XlFixedFormatQuality.xlQualityStandard, True, True, e.sheetFrom, e.sheetTo, False)
                        End If


                    Case ExcelModel.ExportFormat.Xls
                        If e.fileouts.Count Then
                            For Each file In e.fileouts
                                workbook.SaveCopyAs(file)
                            Next
                        Else
                            workbook.SaveCopyAs(e.fileout)
                        End If


                    Case ExcelModel.ExportFormat.Xlm
                        If e.fileouts.Count Then
                            For Each file In e.fileouts
                                workbook.SaveAs(file, Excel.XlFileFormat.xlXMLSpreadsheet)
                            Next
                        Else
                            workbook.SaveAs(e.fileout, Excel.XlFileFormat.xlXMLSpreadsheet)
                        End If


                    Case Else
                        If e.fileouts.Count Then
                            For Each file In e.fileouts
                                workbook.SaveAs(file)
                            Next
                        Else
                            workbook.SaveAs(e.fileout)
                        End If

                End Select

                'IO.File.SetAttributes(e.fileout, IO.FileAttributes.ReadOnly)



            Catch ex As Exception
                Me.result = False
                'App.Toast(ex, Me)

            End Try

        Next


        workbook.Close(False)
        xapp.Quit()
        Marshal.ReleaseComObject(workbook)
        Marshal.ReleaseComObject(xapp)
        workbook = Nothing
        Me.result = True
        xapp = Nothing
        Me.ready = True
    End Sub

End Class
