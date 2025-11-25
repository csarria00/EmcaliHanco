Imports IGT.Equipos.Core

Partial Public Class EnsayosEstadosContentView
Implements IEnsayosEstadosContentView


Public presenter As EnsayosEstadosContentPresenter = Nothing


Sub New()
InitializeComponent()

Me.presenter = New EnsayosEstadosContentPresenter(Me)
End Sub


Public WriteOnly Property Title As String Implements IEnsayosEstadosContentView.Title
Set(value As String)
Me.Text = value
Me.LbContentTitle.Text = value
End Set
End Property


Public WriteOnly Property Table As DataTable Implements IEnsayosEstadosContentView.Table
Set(value As DataTable)
Dim this = Me
Dim dg = Me.DataGridView1

Me.Invoke(Sub()
this.presenter.BindData(value, dg)
End Sub)
End Set
End Property


Public Sub CrearNuevo() Implements IEnsayosEstadosContentView.CrearNuevo
End Sub


Public Sub GenerarUnico() Implements IEnsayosEstadosContentView.GenerarUnico
End Sub


Public Sub GenerarMultiples() Implements IEnsayosEstadosContentView.GenerarMultiples
End Sub


Public Sub AprobarInforme() Implements IEnsayosEstadosContentView.AprobarInforme
End Sub


Public Async Sub VisualizarInforme() Implements IEnsayosEstadosContentView.VisualizarInforme
Dim dg As DataGridView = Me.DataGridView1
Dim ids = New List(Of String)

For r = 0 To dg.Rows.Count - 1
Dim row = dg.Rows(r)

If row.Selected = True Then
Dim id = Convert.ToString(row.Cells(0).Value)
ids.Add(id)
End If
Next

Await Me.presenter.VisualizarInforme(ids.ToArray())
MemoryManager.Flush()
End Sub


Public Sub ArchivoText() Implements IEnsayosEstadosContentView.ArchivoText
End Sub


Public Sub ArchivoTextSelected() Implements IEnsayosEstadosContentView.ArchivoTextSelected
End Sub


Public Sub ArchivoCSV() Implements IEnsayosEstadosContentView.ArchivoCSV
End Sub


Public Sub ArchivoCSVSelected() Implements IEnsayosEstadosContentView.ArchivoCSVSelected
End Sub


Public Sub Copiar() Implements IEnsayosEstadosContentView.Copiar
Me.DataGridView1.CopyToClipboard()
End Sub


Public Sub Editar() Implements IEnsayosEstadosContentView.Editar
End Sub


Public Sub Eliminar() Implements IEnsayosEstadosContentView.Eliminar
End Sub


Public Sub Detalles() Implements IEnsayosEstadosContentView.Detalles
End Sub


Private Async Sub EnsayosEstadosContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
Await Me.presenter.Init()
Await Task.Delay(50)
LbContentTitle.Visible = True
LbBucar.Visible = True
TbBuscar.Visible = True
BtnActualizar.Visible = True
BtnNuevo.Visible = True
End Sub


Private Sub TbBuscar_TextChanged(sender As Object, e As EventArgs) Handles TbBuscar.TextChanged
Dim tb As TextBox = sender
Dim keyword As String = tb.Text
Me.presenter.BuscarAsync(keyword)
End Sub


Private Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
'Main.ActualizarContent(App.Tipo.EnsayosEstados)
End Sub


Private Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
Me.CrearNuevo()
End Sub


Private Sub CrearNuevoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CrearNuevoToolStripMenuItem.Click
Me.CrearNuevo()
End Sub


Private Sub GenerarUnicoToolStrip_Click(sender As Object, e As EventArgs) Handles GenerarUnicoToolStrip.Click
Me.GenerarUnico()
End Sub


Private Sub GenerarMultiplesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GenerarMultiplesToolStripMenuItem.Click
Me.GenerarMultiples()
End Sub


Private Sub AprobarInformeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AprobarInformeToolStripMenuItem.Click
Me.AprobarInforme()
End Sub


Private Sub VisualizarInformeToolStrip_Click(sender As Object, e As EventArgs) Handles VisualizarInformeToolStrip.Click
Me.VisualizarInforme()
End Sub


Private Sub ArchivoTextToolStrip_Click(sender As Object, e As EventArgs) Handles ArchivoTextToolStrip.Click
Me.ArchivoText()
End Sub


Private Sub ArchivoTextSelectedToolStrip_Click(sender As Object, e As EventArgs) Handles ArchivoTextSelectedToolStrip.Click
Me.ArchivoTextSelected()
End Sub


Private Sub ArchivoCSVToolStrip_Click(sender As Object, e As EventArgs) Handles ArchivoCSVToolStrip.Click
Me.ArchivoCSV()
End Sub


Private Sub ArchivoCSVSelectedToolStrip_Click(sender As Object, e As EventArgs) Handles ArchivoCSVSelectedToolStrip.Click
Me.ArchivoCSVSelected()
End Sub


Private Sub CopiarToolStrip_Click(sender As Object, e As EventArgs) Handles CopiarToolStrip.Click
Me.Copiar()
End Sub


Private Sub EditarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditarToolStripMenuItem.Click
Me.Editar()
End Sub


Private Sub EliminarToolStrip_Click(sender As Object, e As EventArgs) Handles EliminarToolStrip.Click
Me.Eliminar()
End Sub


Private Sub DetallesToolStrip_Click(sender As Object, e As EventArgs) Handles DetallesToolStrip.Click
Me.Detalles()
End Sub


End Class