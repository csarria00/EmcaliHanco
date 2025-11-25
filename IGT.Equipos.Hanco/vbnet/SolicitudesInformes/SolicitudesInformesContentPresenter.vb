Imports System.Runtime.InteropServices
Imports IGT.Equipos.Core

Public Class SolicitudesInformesContentPresenter
    Inherits Presenter


    Private model As EPP.Guantes.SolicitudesInformesModel
    Private view As ISolicitudesInformesContentView


    Sub New(view As ISolicitudesInformesContentView)
        Me.model = New EPP.Guantes.SolicitudesInformesModel
        Me.view = view
        view.Title = "Informes de solicitud"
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


    Public Async Function VisualizarInforme(ids() As Integer) As Task
        Dim p = New ExcelPresenter()
        Dim filenames = New List(Of String)

        For Each id In ids
            Dim row = model.GetById(id)

            If Not row Is Nothing Then
                Dim xm As New ExcelModel
                xm.filein = $"{Routes.FolderMain}\plantilla.xlsx"
                xm.fileout = $"{Routes.FolderInformes}\mireporte-{DateTime.Now().Ticks}.xlsx"
                xm.format = ExcelModel.ExportFormat.None
                filenames.Add(xm.fileout)
                xm.cols.Add("B2") : xm.rows.Add(Convert.ToString(row.Item("solicitudCodigo")))
                xm.cols.Add("B3") : xm.rows.Add(Convert.ToString(row.Item("solicitudFechaCreacion")))
                xm.cols.Add("B4") : xm.rows.Add(Convert.ToString(row.Item("solicitudEstado")))
                xm.cols.Add("B5") : xm.rows.Add(Convert.ToString(row.Item("empresaPersonaCodigo")))
                xm.cols.Add("B6") : xm.rows.Add(Convert.ToString(row.Item("empresaNIT")))
                xm.cols.Add("B7") : xm.rows.Add(Convert.ToString(row.Item("empresaRazonSocial")))
                xm.cols.Add("B8") : xm.rows.Add(Convert.ToString(row.Item("empresaDireccion")))
                xm.cols.Add("B9") : xm.rows.Add(Convert.ToString(row.Item("empresaNombre")))
                xm.cols.Add("B10") : xm.rows.Add(Convert.ToString(row.Item("empresaCiudad")))
                xm.cols.Add("B11") : xm.rows.Add(Convert.ToString(row.Item("empresaDepartamento")))
                xm.cols.Add("B12") : xm.rows.Add(Convert.ToString(row.Item("empresaPais")))
                xm.cols.Add("B13") : xm.rows.Add(Convert.ToString(row.Item("responsableCodigo")))
                xm.cols.Add("B14") : xm.rows.Add(Convert.ToString(row.Item("responsableDocumento")))
                xm.cols.Add("B15") : xm.rows.Add(Convert.ToString(row.Item("responsableNombre")))
                xm.cols.Add("B16") : xm.rows.Add(Convert.ToString(row.Item("responsableCargo")))
                xm.cols.Add("B17") : xm.rows.Add(Convert.ToString(row.Item("responsableTelefono")))
                xm.cols.Add("B18") : xm.rows.Add(Convert.ToString(row.Item("responsableCelular")))
                xm.cols.Add("B19") : xm.rows.Add(Convert.ToString(row.Item("responsableEmpresaCodigo")))
                xm.cols.Add("B20") : xm.rows.Add(Convert.ToString(row.Item("responsableEmail")))
                xm.cols.Add("B21") : xm.rows.Add(Convert.ToString(row.Item("entregaCodigo")))
                xm.cols.Add("B22") : xm.rows.Add(Convert.ToString(row.Item("entregaDocumento")))
                xm.cols.Add("B23") : xm.rows.Add(Convert.ToString(row.Item("entregaNombre")))
                xm.cols.Add("B24") : xm.rows.Add(Convert.ToString(row.Item("entregaCargo")))
                xm.cols.Add("B25") : xm.rows.Add(Convert.ToString(row.Item("entregaTelefono")))
                xm.cols.Add("B26") : xm.rows.Add(Convert.ToString(row.Item("entregaCelular")))
                xm.cols.Add("B27") : xm.rows.Add(Convert.ToString(row.Item("entregaEmpresaCodigo")))
                xm.cols.Add("B28") : xm.rows.Add(Convert.ToString(row.Item("entregaEmail")))
                xm.cols.Add("B29") : xm.rows.Add(Convert.ToString(row.Item("elementoTipo")))
                xm.cols.Add("B30") : xm.rows.Add(Convert.ToString(row.Item("elementoCodigo")))
                xm.cols.Add("B31") : xm.rows.Add(Convert.ToString(row.Item("elementoClase")))
                xm.cols.Add("B32") : xm.rows.Add(Convert.ToString(row.Item("elementoTipoEPP")))
                xm.cols.Add("B33") : xm.rows.Add(Convert.ToString(row.Item("elementoMarca")))
                xm.cols.Add("B34") : xm.rows.Add(Convert.ToString(row.Item("elementoLongitud")))
                xm.cols.Add("B35") : xm.rows.Add(Convert.ToString(row.Item("elementoEstado")))
                xm.cols.Add("B36") : xm.rows.Add(Convert.ToString(row.Item("laboratorioFuncionarioNombre")))
                xm.cols.Add("B37") : xm.rows.Add(Convert.ToString(row.Item("solicitudObservaciones")))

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
