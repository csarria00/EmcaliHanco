Public Class ExcelModel

    Public Enum ExportFormat
        None = 0
        Txt
        Csv
        Html
        PdfSimple
        Pdf
        Xls
        Xlm
    End Enum

    Public filein As String
    Public cols As List(Of String) = Nothing
    Public rows As List(Of Object) = Nothing

    Public fileout As String
    Public format As ExcelModel.ExportFormat = ExportFormat.None
    Public visible As Boolean = False
    Public sheetFrom As Integer = 1
    Public sheetTo As Integer = 1
    Public datetime As String = Nothing

    Public fileouts As List(Of String)
    Public sheetnames As List(Of String)
    Public sheetsFrom As List(Of Integer)
    Public sheetsTo As List(Of Integer)
    Public datetimes As List(Of String)


    Public Const DATASHEETNAME As String = "input"

    Sub New()
        Me.cols = New List(Of String)
        Me.rows = New List(Of Object)
        Me.fileouts = New List(Of String)
        Me.sheetnames = New List(Of String)
        Me.sheetsFrom = New List(Of Integer)
        Me.sheetsTo = New List(Of Integer)
        Me.datetimes = New List(Of String)
    End Sub

End Class
