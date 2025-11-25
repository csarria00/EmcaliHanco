Imports IGT.Equipos.Core

Partial Public Class IncertidumbresView


    Private ensayoId As String
    Private model As New IncertidumbresModel
    Public tablaIsd As DataTable


    Sub New(ensayoId As String)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Me.ensayoId = ensayoId
    End Sub

    Sub New()
        InitializeComponent()
    End Sub



#Region "Helper Functions"

    Sub Init()
        Me.Actualizar()
    End Sub


    Public Sub Actualizar()
        model.GetByField("ensayoid", ensayoId)
        Me.tablaIsd = model.Table
        Me.DataGridView1.BindDataTable(model.Columns, Me.tablaIsd.FilterByAny(Me.TbBuscar.Text))
    End Sub


    Public Sub Copiar()
        Me.DataGridView1.CopyToClipboard()
    End Sub

#End Region



#Region "WinForm"


    Private Sub EnsayosIncertidumbresContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Init()
    End Sub


    Private Sub TbBuscar_TextChanged(sender As Object, e As EventArgs) Handles TbBuscar.TextChanged
        Dim tb As TextBox = sender
        Dim keyword As String = tb.Text
        Me.DataGridView1.BindDataTable(model.Columns, Me.tablaIsd.FilterByAny(Me.TbBuscar.Text))
    End Sub


#End Region





#Region "DataGridView"


    Public Sub ActualizarDataGridView(dg As DataGridView)
        Dim ACTIVO As Integer = 1
        Dim CODIGO_ENSAYO As String = "ensayoid"
        Dim IMA As String = "mia"
        Dim ISDA As String = "eia"
        Dim IMB As String = "mib"
        Dim ISDB As String = "eib"
        Dim VM As String = "mv"
        Dim VSD As String = "ev"
        Dim TM As String = "mt"
        Dim TSD As String = "et"
        Dim HM As String = "mh"
        Dim HSD As String = "eh"

        Dim FECHA_ACTUALIZACION As String = "fupdated"

        If dg.Columns.Count Then
            'Corrientes nodo A
            dg.Columns("na").DefaultCellStyle.Format = "N1"
            dg.Columns("mia").DefaultCellStyle.Format = "N2"
            dg.Columns("eia").DefaultCellStyle.Format = "N2"

            'Corrientes nodo B
            dg.Columns("nb").DefaultCellStyle.Format = "N0"
            dg.Columns("mib").DefaultCellStyle.Format = "N2"
            dg.Columns("eib").DefaultCellStyle.Format = "N2"

            'Tensión
            dg.Columns("mv").DefaultCellStyle.Format = "N2"
            dg.Columns("ev").DefaultCellStyle.Format = "N2"

            'Temperatura
            dg.Columns("mt").DefaultCellStyle.Format = "N2"
            dg.Columns("et").DefaultCellStyle.Format = "N2"

            'Humedad
            dg.Columns("mh").DefaultCellStyle.Format = "N2"
            dg.Columns("eh").DefaultCellStyle.Format = "N2"
        End If



        For i = 0 To dg.Rows.Count - 1
            If Convert.ToString(dg.Rows(i).Cells(FECHA_ACTUALIZACION).Value).GetTimeDifference(DateInterval.Hour) < model.MAX_DIFF_TIME Then
                dg.Rows(i).Cells(FECHA_ACTUALIZACION).Style.BackColor = App.BackColorInfo
                dg.Rows(i).Cells(FECHA_ACTUALIZACION).Style.ForeColor = App.ForeColorInfo
            End If



            'Resaltar el color del código
            dg.Rows(i).Cells(CODIGO_ENSAYO).Style.ForeColor = App.ForeColorLink

            dg.Rows(i).Cells(IMA).Style.BackColor = App.BackColorSuccess
            dg.Rows(i).Cells(IMA).Style.ForeColor = App.ForeColorSuccess
            dg.Rows(i).Cells(ISDA).Style.BackColor = App.BackColorSuccess
            dg.Rows(i).Cells(ISDA).Style.ForeColor = App.ForeColorSuccess

            dg.Rows(i).Cells(IMB).Style.BackColor = App.BackColorSuccess
            dg.Rows(i).Cells(IMB).Style.ForeColor = App.ForeColorSuccess
            dg.Rows(i).Cells(ISDB).Style.BackColor = App.BackColorSuccess
            dg.Rows(i).Cells(ISDB).Style.ForeColor = App.ForeColorSuccess

            dg.Rows(i).Cells(VM).Style.BackColor = App.BackColorSuccess
            dg.Rows(i).Cells(VM).Style.ForeColor = App.ForeColorSuccess
            dg.Rows(i).Cells(VSD).Style.BackColor = App.BackColorSuccess
            dg.Rows(i).Cells(VSD).Style.ForeColor = App.ForeColorSuccess

            dg.Rows(i).Cells(TM).Style.BackColor = App.BackColorSuccess
            dg.Rows(i).Cells(TM).Style.ForeColor = App.ForeColorSuccess
            dg.Rows(i).Cells(TSD).Style.BackColor = App.BackColorSuccess
            dg.Rows(i).Cells(TSD).Style.ForeColor = App.ForeColorSuccess

            dg.Rows(i).Cells(HM).Style.BackColor = App.BackColorSuccess
            dg.Rows(i).Cells(HM).Style.ForeColor = App.ForeColorSuccess
            dg.Rows(i).Cells(HSD).Style.BackColor = App.BackColorSuccess
            dg.Rows(i).Cells(HSD).Style.ForeColor = App.ForeColorSuccess
        Next

    End Sub




    Private Sub DataGridView1_DataSourceChanged(sender As Object, e As EventArgs) Handles DataGridView1.DataSourceChanged
        Me.ActualizarDataGridView(sender)
    End Sub


    Private Sub DataGridView1_Sorted(sender As Object, e As EventArgs) Handles DataGridView1.Sorted
        Me.ActualizarDataGridView(sender)
    End Sub

    Private Sub ArchivoTextToolStrip_Click(sender As Object, e As EventArgs) Handles ArchivoTextToolStrip.Click

    End Sub


#End Region


End Class
