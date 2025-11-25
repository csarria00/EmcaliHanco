Imports System.Runtime.InteropServices
Imports IGT.Equipos.Core

Public Class PersonasContentPresenter
    Inherits Presenter


    Private model As PersonasModel
    Private view As IPersonasContentView


    Sub New(view As IPersonasContentView)
        Me.model = New PersonasModel
        Me.view = view
        view.Title = "Personas"
    End Sub


    Public Overrides Async Function Init() As Task
        Await Task.Delay(10)
        view.Table = model.ReadAsync()
    End Function


    Public Overrides Async Function Update() As Task
        Await Task.Delay(100)
        view.Table = model.ReadAsync()
    End Function


    Public Async Function BuscarAsync(keyword As String) As Task
        Await Task.Delay(200)
        model.ReadAsync()
        view.Table = model.Table.FilterByAny(keyword)
    End Function


    Public Sub BindData(data As DataTable, dg As DataGridView)
        dg.BindDataTable(model.Columns, data)
    End Sub


    Public Async Function VisualizarInforme(ids() As Integer) As Task
        Dim p = New ExcelPresenter()
        Dim filenames = New List(Of String)

        For Each id In ids
            Dim row = model.GetById(id)

            If Not row Is Nothing Then
                Dim xm As New ExcelModel
                xm.filein = $"{Routes.FolderMain}\plantilla.xlsm"
                xm.fileout = $"{Routes.FolderInformes}\mireporte-{DateTime.Now().Ticks}.xlsm"
                xm.format = ExcelModel.ExportFormat.None
                filenames.Add(xm.fileout)
                xm.cols.Add("B2") : xm.rows.Add(Convert.ToString(row.Item("empresaid")))
                xm.cols.Add("B3") : xm.rows.Add(Convert.ToString(row.Item("codigo")))
                xm.cols.Add("B4") : xm.rows.Add(Convert.ToString(row.Item("nombres")))
                xm.cols.Add("B5") : xm.rows.Add(Convert.ToString(row.Item("apellidos")))
                xm.cols.Add("B6") : xm.rows.Add(Convert.ToString(row.Item("nidentificacion")))
                xm.cols.Add("B7") : xm.rows.Add(Convert.ToString(row.Item("cargo")))
                xm.cols.Add("B8") : xm.rows.Add(Convert.ToString(row.Item("email")))
                xm.cols.Add("B9") : xm.rows.Add(Convert.ToString(row.Item("telefono")))
                xm.cols.Add("B10") : xm.rows.Add(Convert.ToString(row.Item("celular")))
                xm.cols.Add("B11") : xm.rows.Add(Convert.ToString(row.Item("ciudad")))
                xm.cols.Add("B12") : xm.rows.Add(Convert.ToString(row.Item("departamento")))
                xm.cols.Add("B13") : xm.rows.Add(Convert.ToString(row.Item("pais")))

                p.Add(xm)
            Else
                App.Toast($"No se pudo encontrar el informe {Chr(34)}{id}{Chr(34)}", Me)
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
