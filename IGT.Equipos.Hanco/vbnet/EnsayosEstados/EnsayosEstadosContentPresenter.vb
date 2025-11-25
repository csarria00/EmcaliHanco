Imports System.Runtime.InteropServices
Imports IGT.Equipos.Core

Public Class EnsayosEstadosContentPresenter
Inherits Presenter


Private model As EnsayosEstadosModel
Private view As IEnsayosEstadosContentView


Sub New(view As IEnsayosEstadosContentView)
Me.model = New EnsayosEstadosModel
Me.view = view
view.Title = "Estado del ensayo"
End Sub


Public Overrides Async Function Init() As Task
Await Task.Delay(10)
view.Table = model.ReadAsync()
End Function


Public Overrides Async Function Update() As Task
Await Task.Delay(100)
view.Table = model.ReadAsync()
End Function


Public Async Sub BuscarAsync(keyword As String)
Await Task.Delay(200)
view.Table = model.Table.FilterByAny(keyword)
End Sub


Public Sub BindData(data As DataTable, dg As DataGridView)
dg.BindDataTable(model.Columns, data)
End Sub


Public Async Function VisualizarInforme(ids() As String) As Task
Dim p = New ExcelPresenter()
Dim filenames = New List(Of String)

For Each id In ids
Dim c As String = "B"
Dim r As Integer = 2
Dim row = model.GetById(id)

If Not row Is Nothing Then
Dim xm As New ExcelModel
xm.filein = $"{Routes.FolderMain}\plantilla.xlsm"
xm.fileout = $"{Routes.FolderInformes}\mireporte-{DateTime.Now().Ticks}.xlsm"
xm.format = ExcelModel.ExportFormat.None
filenames.Add(xm.fileout)
xm.cols.Add($"{c}{r}") : xm.rows.Add(Convert.ToString(row.Item("name"))) : r += 1
xm.cols.Add($"{c}{r}") : xm.rows.Add(Convert.ToString(row.Item("descr"))) : r += 1

p.Add(xm)
Else
App.Toast($"No se pudo encontrar el informe {Chr(34)}{id}{Chr(34)}")
End If

Await Task.Delay(1)
Next

If filenames.Count > 0 Then
Await p.ExportAsync()

For Each fn In filenames
Process.Start(fn)
Await Task.Delay(20)
Next
End If

Try
filenames.Clear()
filenames = Nothing
Marshal.ReleaseComObject(p)
Catch ex As Exception
End Try
End Function


End Class