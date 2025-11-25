'Imports IGT.Equipos.Core

'Public Class EnsayoInformeView

'    Private codigo As String
'    Private elementoFalladoA As Boolean = False
'    Private elementoFalladoB As Boolean = False

'    Private N0 As Size
'    Private N1 As Size
'    Private W0 As Size
'    Private W1 As Size
'    Private L0 As Point
'    Private L1 As Point
'    Private menuHidden As Boolean = True

'    Private fileout As String = ""


'    Sub New(filename As String, wndTitle As String, Optional menu As Boolean = False)

'        ' Esta llamada es exigida por el diseñador.
'        InitializeComponent()

'        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
'        Me.Text = wndTitle
'        Me.N0 = Me.NavBar.Size
'        Me.N1 = New Size(Me.NavBar.Size.Width, 0)
'        Me.W0 = Me.WebBrowser1.Size
'        Me.W1 = New Size(Me.WebBrowser1.Size.Width, Me.WebBrowser1.Size.Height + 40)
'        Me.L0 = Me.WebBrowser1.Location
'        Me.L1 = New Point(Me.WebBrowser1.Location.X, 0)
'        Me.menuHidden = Not menu

'        Me.Authenticacion()
'        Me.MostrarInforme(filename)
'        'Me.Show()
'    End Sub


'    Sub New(codigoEnsayo As String, elementoFalladoA As Boolean, elementoFalladoB As Boolean, Optional menuHidden As Boolean = False)

'        ' Esta llamada es exigida por el diseñador.
'        InitializeComponent()

'        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

'        Me.codigo = codigoEnsayo
'        Me.elementoFalladoA = elementoFalladoA
'        Me.elementoFalladoB = elementoFalladoB

'        Me.N0 = Me.NavBar.Size
'        Me.N1 = New Size(Me.NavBar.Size.Width, 0)
'        Me.W0 = Me.WebBrowser1.Size
'        Me.W1 = New Size(Me.WebBrowser1.Size.Width, Me.WebBrowser1.Size.Height + 40)
'        Me.L0 = Me.WebBrowser1.Location
'        Me.L1 = New Point(Me.WebBrowser1.Location.X, 0)
'        Me.menuHidden = Not menuHidden

'        If menuHidden Then
'            Me.BtnAccept.Visible = False
'            Me.BtnCancel.Visible = False
'            Me.BtnPrint.Visible = False
'            Me.NavBar.Size = N1
'            Me.WebBrowser1.Location = L1
'            Me.WebBrowser1.Size = W1
'        End If


'        'Me.Authenticacion()
'        'Me.Show()
'    End Sub


'    Private Sub EnsayoInformeView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        Me.Text = codigo
'        Me.PrepararDatos(codigo)
'    End Sub


'    Private Sub EnsayoInformeView_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
'        Me.WebBrowser1.Visible = False
'        Me.WebBrowser1.Navigate("")
'        Me.WebBrowser1.DocumentText = Nothing
'        Me.WebBrowser1.Dispose()
'        Me.WebBrowser1 = Nothing

'        Dim file = Me.fileout
'        Dim dir = Me.fileout.Replace(".html", "_archivos")
'        If IO.File.Exists(file) Then IO.File.Delete(file)
'        If IO.Directory.Exists(dir) Then IO.Directory.Delete(dir, True)

'        Me.Dispose()
'    End Sub


'    Private Async Sub PrepararDatos(codigoEnsayo As String)
'        Dim p = New ExcelPresenter()
'        Dim filenames = New List(Of String)

'        Dim xm As New ExcelModel
'        Dim informe = New EnsayosInformesModel
'        Dim row = informe.ObtenerInforme(codigoEnsayo)


'        If Not row Is Nothing Then

'            Dim codigoElemento = Convert.ToString(row.Item("elementoCodigo"))
'            Dim route = If(codigoElemento.Contains("G"), Main.Routes.template.Guantes, Main.Routes.template.Mangas)

'            xm.filein = $"{route}"
'            xm.fileout = $"{Main.Routes.folder.Temporales}{codigoEnsayo}.html"
'            xm.format = ExcelModel.ExportFormat.Html
'            filenames.Add(xm.fileout)


'            xm.cols.Add("C2") : xm.rows.Add(Convert.ToString(row.Item("informeCodigo")))
'            xm.cols.Add("C3") : xm.rows.Add(Convert.ToString(row.Item("informeFechaExpedicion")))
'            xm.cols.Add("C4") : xm.rows.Add(Convert.ToString(row.Item("solicitudCodigo")))
'            xm.cols.Add("C5") : xm.rows.Add(Convert.ToString(row.Item("informeAprobacion")))
'            xm.cols.Add("C6") : xm.rows.Add(Convert.ToString(row.Item("solicitudFechaIngreso")))
'            '/*Personsa responsable*/
'            xm.cols.Add("C7") : xm.rows.Add(Convert.ToString(row.Item("responsableCodigo")))
'            xm.cols.Add("C8") : xm.rows.Add(Convert.ToString(row.Item("responsableNombre")))
'            xm.cols.Add("C9") : xm.rows.Add(Convert.ToString(row.Item("responsableDocumento")))
'            xm.cols.Add("C10") : xm.rows.Add(Convert.ToString(row.Item("responsableEmail")))
'            xm.cols.Add("C11") : xm.rows.Add(Convert.ToString(row.Item("responsableTelefono")))
'            xm.cols.Add("C12") : xm.rows.Add(Convert.ToString(row.Item("responsableCelular")))
'            '/*Empresa*/
'            xm.cols.Add("C13") : xm.rows.Add(Convert.ToString(row.Item("empresaRazonSocial")))
'            xm.cols.Add("C14") : xm.rows.Add(Convert.ToString(row.Item("empresaNIT")))
'            xm.cols.Add("C15") : xm.rows.Add(Convert.ToString(row.Item("empresaDepartamento")))
'            xm.cols.Add("C16") : xm.rows.Add(Convert.ToString(row.Item("empresaDireccion")))
'            xm.cols.Add("C17") : xm.rows.Add(Convert.ToString(row.Item("empresaNombre")))
'            xm.cols.Add("C18") : xm.rows.Add(Convert.ToString(row.Item("empresaTelefono")))
'            xm.cols.Add("C19") : xm.rows.Add(Convert.ToString(row.Item("empresaCiudad")))
'            xm.cols.Add("C20") : xm.rows.Add(Convert.ToString(row.Item("empresaPais")))
'            '/*Elemento EPP*/
'            xm.cols.Add("C21") : xm.rows.Add(Convert.ToString(row.Item("elementoCodigo")))
'            xm.cols.Add("C22") : xm.rows.Add(Convert.ToString(row.Item("elementoClase")))
'            xm.cols.Add("C23") : xm.rows.Add(Convert.ToString(row.Item("elementoLongitud")))
'            xm.cols.Add("C24") : xm.rows.Add(Convert.ToString(row.Item("elementoMarca")))
'            xm.cols.Add("C25") : xm.rows.Add(Convert.ToString(row.Item("elementoLote")))
'            '/*Ensayo*/
'            xm.cols.Add("C26") : xm.rows.Add(Convert.ToString(row.Item("ensayoCodigo")))
'            xm.cols.Add("C27") : xm.rows.Add(Convert.ToString(row.Item("ensayoFecha")))
'            xm.cols.Add("C28") : xm.rows.Add(CSng(row.Item("ensayoTm")).ConvertFloatToString(HancoModel.N_DECIMALS))
'            xm.cols.Add("C29") : xm.rows.Add(CSng(row.Item("ensayoTsd")).ConvertFloatToString(HancoModel.N_DECIMALS))
'            xm.cols.Add("C30") : xm.rows.Add(CSng(row.Item("ensayoHm")).ConvertFloatToString(HancoModel.N_DECIMALS))
'            xm.cols.Add("C31") : xm.rows.Add(CSng(row.Item("ensayoHsd")).ConvertFloatToString(HancoModel.N_DECIMALS))
'            xm.cols.Add("C32") : xm.rows.Add(Convert.ToString(row.Item("ensayoTensionAplicada")))
'            xm.cols.Add("C33") : xm.rows.Add(Convert.ToString(row.Item("ensayoDuracion")))
'            xm.cols.Add("C34") : xm.rows.Add(Convert.ToString(row.Item("ensayoCorrienteLimite")))
'            xm.cols.Add("C35") : xm.rows.Add(Convert.ToString(row.Item("ensayoNodoA")))

'            'Poner F si hubo sobrecorriente
'            If Me.elementoFalladoA Then
'                xm.cols.Add("C36") : xm.rows.Add(CSng(-1.0).ConvertFloatToString(HancoModel.N_DECIMALS))
'            Else
'                xm.cols.Add("C36") : xm.rows.Add(CSng(row.Item("ensayoIsda")).ConvertFloatToString(HancoModel.N_DECIMALS))
'            End If

'            xm.cols.Add("C37") : xm.rows.Add(CSng(row.Item("ensayoIma")).ConvertFloatToString(HancoModel.N_DECIMALS))
'            xm.cols.Add("C38") : xm.rows.Add(Convert.ToString(row.Item("ensayoResultdoA")))
'            xm.cols.Add("C39") : xm.rows.Add(Convert.ToString(row.Item("ensayoObservacionA")))
'            xm.cols.Add("C40") : xm.rows.Add(Convert.ToString(row.Item("ensayoNodoB")))

'            'Poner F si hubo sobrecorriente
'            If Me.elementoFalladoB Then
'                xm.cols.Add("C41") : xm.rows.Add("F")
'            Else
'                xm.cols.Add("C41") : xm.rows.Add(CSng(-1.0).ConvertFloatToString(HancoModel.N_DECIMALS))
'            End If
'            xm.cols.Add("C42") : xm.rows.Add(CSng(row.Item("ensayoImb")).ConvertFloatToString(HancoModel.N_DECIMALS))
'            xm.cols.Add("C43") : xm.rows.Add(Convert.ToString(row.Item("ensayoResultdoB")))
'            xm.cols.Add("C44") : xm.rows.Add(Convert.ToString(row.Item("ensayoObservacionB")))
'            xm.cols.Add("C45") : xm.rows.Add(Convert.ToString(row.Item("ensayoTensionLimite")))


'            '/*Funcionarios*/
'            xm.cols.Add("C46") : xm.rows.Add(Convert.ToString(row.Item("funcionarioRealiza")))
'            xm.cols.Add("C47") : xm.rows.Add(Convert.ToString(row.Item("funcionarioAprueba")))
'            '/*Comentarios*/
'            xm.cols.Add("C55") : xm.rows.Add(Convert.ToString(row.Item("comentarioGeneral")))
'            xm.cols.Add("C56") : xm.rows.Add(Convert.ToString(row.Item("comentarioAdicional")))
'            xm.cols.Add("C57") : xm.rows.Add(Convert.ToString(row.Item("comentarioSolicitud")))

'            p.Add(xm)

'        End If


'        If filenames.Count > 0 Then
'            Dim r = Await p.ExportAsync()

'            If r = True Then
'                Me.MostrarInforme(xm.fileout)
'                Me.fileout = xm.fileout
'            End If
'        End If


'        Try
'            filenames.Clear()
'            filenames = Nothing
'        Catch ex As Exception
'        End Try

'    End Sub



'    Private Sub MostrarInforme(filename As String)
'        If IsNothing(Me.WebBrowser1) = False Then
'            Me.WebBrowser1.Visible = True

'            Try
'                Me.WebBrowser1.Navigate(filename)
'                Me.BtnAccept.Visible = True
'                Me.BtnCancel.Visible = True
'                Me.BtnPrint.Visible = True
'            Catch ex As Exception
'                App.Toast(ex, Me)
'            End Try
'        End If
'    End Sub


'    Private Sub Authenticacion()
'        If menuHidden = False Then Return

'        Select Case 1
'            Case UsuariosModel.Perfil.Superadmin
'                Me.BtnAccept.Visible = True
'                Me.BtnCancel.Visible = True
'                Me.BtnPrint.Visible = True
'                Me.NavBar.Size = N1
'                Me.WebBrowser1.Location = L0
'                Me.WebBrowser1.Size = W0



'            Case UsuariosModel.Perfil.Administrador
'                Me.BtnAccept.Visible = False
'                Me.BtnCancel.Visible = False
'                Me.BtnPrint.Visible = False
'                Me.NavBar.Size = N1
'                Me.WebBrowser1.Location = L1
'                Me.WebBrowser1.Size = W1



'            Case UsuariosModel.Perfil.Operador
'                Me.BtnAccept.Visible = False
'                Me.BtnCancel.Visible = False
'                Me.BtnPrint.Visible = True
'                Me.NavBar.Size = N1
'                Me.WebBrowser1.Location = L1
'                Me.WebBrowser1.Size = W1



'            Case UsuariosModel.Perfil.Evaluador
'                Me.BtnAccept.Visible = True
'                Me.BtnCancel.Visible = True
'                Me.BtnPrint.Visible = False
'                Me.NavBar.Size = N1
'                Me.WebBrowser1.Location = L0
'                Me.WebBrowser1.Size = W0
'        End Select

'    End Sub

'    Private Sub BtnAccept_Click(sender As Object, e As EventArgs) Handles BtnAccept.Click
'        Dim result = MsgBox($"¿Desea aprobar el informe {Me.codigo.Replace("DEG", "EPR")}?", vbOKCancel, App.Title)
'        If result = MsgBoxResult.Ok Then
'            Me.DialogResult = DialogResult.OK
'        End If
'    End Sub

'    Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
'        Me.Close()
'    End Sub


'End Class


Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.HancoDomain
Imports Microsoft.Office.Interop


Public Class EnsayosInformeView

    Private codigo As String
    Public elementoFalladoA As Boolean = False
    Public elementoFalladoB As Boolean = False
    Private N0 As Size
    Private N1 As Size
    Private W0 As Size
    Private W1 As Size
    Private L0 As Point
    Private L1 As Point
    Private menuHidden As Boolean = True

    Private fileout As String = ""


    Sub New(filename As String, wndTitle As String, Optional menu As Boolean = False)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Me.Text = wndTitle
        Me.N0 = Me.NavBar.Size
        Me.N1 = New Size(Me.NavBar.Size.Width, 0)
        Me.W0 = Me.WebBrowser1.Size
        Me.W1 = New Size(Me.WebBrowser1.Size.Width, Me.WebBrowser1.Size.Height + 40)
        Me.L0 = Me.WebBrowser1.Location
        Me.L1 = New Point(Me.WebBrowser1.Location.X, 0)
        Me.menuHidden = Not menu

        'Me.Authenticacion()
        'Me.MostrarInforme(filename)
        'Me.Show()
    End Sub


    Sub New(codigoEnsayo As String, Optional menuHidden As Boolean = False)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

        Me.codigo = codigoEnsayo
        Me.N0 = Me.NavBar.Size
        Me.N1 = New Size(Me.NavBar.Size.Width, 0)
        Me.W0 = Me.WebBrowser1.Size
        Me.W1 = New Size(Me.WebBrowser1.Size.Width, Me.WebBrowser1.Size.Height + 40)
        Me.L0 = Me.WebBrowser1.Location
        Me.L1 = New Point(Me.WebBrowser1.Location.X, 0)
        Me.menuHidden = Not menuHidden

        If menuHidden Then
            Me.BtnAccept.Visible = False
            Me.BtnCancel.Visible = False
            Me.BtnPrint.Visible = False
            Me.NavBar.Size = N1
            Me.WebBrowser1.Location = L1
            Me.WebBrowser1.Size = W1
        End If


        'Me.Authenticacion()
        'Me.Show()
    End Sub


    Private Sub EnsayoInformeView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = codigo

        Select Case HancoModel.Instance.currentModulo
            Case ModuloModel.Selector.Guantes
                'Me.PrepararDatosGuantes(codigo)


            Case ModuloModel.Selector.Mantas
                'Me.PrepararDatosMantas(codigo)


        End Select

    End Sub


    Private Sub EnsayoInformeView_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Me.WebBrowser1.Visible = False
        Me.WebBrowser1.Navigate("")
        Me.WebBrowser1.DocumentText = Nothing
        Me.WebBrowser1.Dispose()
        Me.WebBrowser1 = Nothing

        Dim file = Me.fileout
        Dim dir = Me.fileout.Replace(".html", "_archivos")
        If IO.File.Exists(file) Then IO.File.Delete(file)
        If IO.Directory.Exists(dir) Then IO.Directory.Delete(dir, True)

        Me.Dispose()
    End Sub



    '#Region "GUANTES"

    '    Private Async Sub PrepararDatosGuantes(codigoEnsayo As String)
    '        Dim informe = New EPP.Guantes.InformesGuantesModel
    '        Dim row = informe.ObtenerInforme(codigoEnsayo)
    '        If row Is Nothing Then Return


    '        'Corrección para copias de seguridad en URANO
    '        'Carlos Sarria
    '        'Junio 04 2024
    '        Dim codigoElemento = Convert.ToString(row.Item("elementoCodigo"))
    '        Dim filein = If(
    '            codigoElemento.Contains("G"),
    '            Main.Routes.template.Guantes.OpenCopyTo(Routes.FolderLocal),
    '            Main.Routes.template.Mangas.OpenCopyTo(Routes.FolderLocal)
    '        )
    '        'Verifica si se copió el archivo en el directorio local temporal
    '        If IO.File.Exists(filein) = False Then
    '            App.Toast($"El nombre de la plantilla de Solicitudes está vacío o no se encuentra en la ruta especificada")
    '            Return
    '        End If
    '        'Abre la plantlla de Excel
    '        Dim sheet = ExcelModel.DATASHEETNAME
    '        Dim xapp As Excel.Application = New Excel.Application
    '        Dim workbook As Excel.Workbook = xapp.Workbooks.Open(filein)
    '        xapp.DisplayAlerts = False
    '        xapp.Visible = False
    '        Await Task.Delay(300)


    '        Try
    '            Dim filetemp = $"{Routes.FolderLocal}\{codigoEnsayo}.html"
    '            'Dim fileout = $"{Main.Routes.folder.Temporales}{codigoEnsayo}.html"
    '            Me.GenerarExcelParaInformeEnsayoGuantes(filetemp, xapp, workbook, filein, filetemp, row)
    '            Me.MostrarInforme(filetemp)
    '        Catch ex As Exception
    '            App.Toast(ex, Me)
    '        End Try


    '        Await Task.Delay(500)
    '        workbook.Close(False)
    '        xapp.Quit()
    '        workbook = Nothing
    '        xapp = Nothing

    '        MemoryManager.Flush()
    '    End Sub


    '    Private Sub GenerarExcelParaInformeEnsayoGuantes(filename As String, xapp As Excel.Application, workbook As Excel.Workbook, filein As String, fileout As String, row As DataRow)
    '        Dim sheet = ExcelModel.DATASHEETNAME


    '        xapp.Sheets(sheet).Range("C2").Value2 = Convert.ToString(row.Item("informeCodigo"))
    '        xapp.Sheets(sheet).Range("C3").Value2 = Convert.ToString(row.Item("informeFechaExpedicion"))
    '        xapp.Sheets(sheet).Range("C4").Value2 = Convert.ToString(row.Item("solicitudCodigo"))
    '        xapp.Sheets(sheet).Range("C5").Value2 = Convert.ToString(row.Item("informeAprobacion"))
    '        xapp.Sheets(sheet).Range("C6").Value2 = Convert.ToString(row.Item("solicitudFechaIngreso"))
    '        '/*Personsa responsable*/
    '        xapp.Sheets(sheet).Range("C7").Value2 = Convert.ToString(row.Item("responsableCodigo"))
    '        xapp.Sheets(sheet).Range("C8").Value2 = Convert.ToString(row.Item("responsableNombre"))
    '        xapp.Sheets(sheet).Range("C9").Value2 = Convert.ToString(row.Item("responsableDocumento"))
    '        xapp.Sheets(sheet).Range("C10").Value2 = Convert.ToString(row.Item("responsableEmail"))
    '        xapp.Sheets(sheet).Range("C11").Value2 = Convert.ToString(row.Item("responsableTelefono"))
    '        xapp.Sheets(sheet).Range("C12").Value2 = Convert.ToString(row.Item("responsableCelular"))
    '        '/*Empresa*/
    '        xapp.Sheets(sheet).Range("C13").Value2 = Convert.ToString(row.Item("empresaRazonSocial"))
    '        xapp.Sheets(sheet).Range("C14").Value2 = Convert.ToString(row.Item("empresaNIT"))
    '        xapp.Sheets(sheet).Range("C15").Value2 = Convert.ToString(row.Item("empresaDepartamento"))
    '        xapp.Sheets(sheet).Range("C16").Value2 = Convert.ToString(row.Item("empresaDireccion"))
    '        xapp.Sheets(sheet).Range("C17").Value2 = Convert.ToString(row.Item("empresaNombre"))
    '        xapp.Sheets(sheet).Range("C18").Value2 = Convert.ToString(row.Item("empresaTelefono"))
    '        xapp.Sheets(sheet).Range("C19").Value2 = Convert.ToString(row.Item("empresaCiudad"))
    '        xapp.Sheets(sheet).Range("C20").Value2 = Convert.ToString(row.Item("empresaPais"))
    '        '/*Elemento EPP*/
    '        xapp.Sheets(sheet).Range("C21").Value2 = Convert.ToString(row.Item("elementoCodigo"))
    '        xapp.Sheets(sheet).Range("C22").Value2 = Convert.ToString(row.Item("elementoClase"))
    '        xapp.Sheets(sheet).Range("C23").Value2 = Convert.ToString(row.Item("elementoLongitud"))
    '        xapp.Sheets(sheet).Range("C24").Value2 = Convert.ToString(row.Item("elementoMarca"))
    '        xapp.Sheets(sheet).Range("C25").Value2 = Convert.ToString(row.Item("elementoLote"))
    '        '/*Ensayo*/
    '        xapp.Sheets(sheet).Range("C26").Value2 = Convert.ToString(row.Item("ensayoCodigo"))
    '        xapp.Sheets(sheet).Range("C27").Value2 = Convert.ToString(row.Item("ensayoFecha"))
    '        xapp.Sheets(sheet).Range("C28").Value2 = Convert.ToSingle(row.Item("ensayoTm")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C29").Value2 = Convert.ToSingle(row.Item("ensayoTsd")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C30").Value2 = Convert.ToSingle(row.Item("ensayoHm")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C31").Value2 = Convert.ToSingle(row.Item("ensayoHsd")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C32").Value2 = Convert.ToSingle(row.Item("ensayoTensionAplicada")).ConvertFloatToString(TensionModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C33").Value2 = Convert.ToString(row.Item("ensayoDuracion"))
    '        xapp.Sheets(sheet).Range("C34").Value2 = Convert.ToSingle(row.Item("ensayoCorrienteLimite")).ConvertFloatToString(CorrienteModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C35").Value2 = Convert.ToString(row.Item("ensayoNodoA"))


    '        ''Poner F si hubo sobrecorriente
    '        'If Me.elementoFalladoA Then
    '        '    xapp.Sheets(sheet).Range("C36").Value2 = CSng(-1.0).ConvertFloatToString(HancoModel.N_DECIMALS))
    '        'Else
    '        '    xapp.Sheets(sheet).Range("C36").Value2 = CSng(row.Item("ensayoIsda")).ConvertFloatToString(HancoModel.N_DECIMALS))
    '        'End If

    '        xapp.Sheets(sheet).Range("C36").Value2 = Convert.ToSingle(row.Item("ensayoIsda")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C37").Value2 = Convert.ToSingle(row.Item("ensayoIma")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C38").Value2 = Convert.ToString(row.Item("ensayoResultdoA"))
    '        xapp.Sheets(sheet).Range("C39").Value2 = Convert.ToString(row.Item("ensayoObservacionA"))
    '        xapp.Sheets(sheet).Range("C40").Value2 = Convert.ToString(row.Item("ensayoNodoB"))

    '        ''Poner F si hubo sobrecorriente
    '        'If Me.elementoFalladoB Then
    '        '    xapp.Sheets(sheet).Range("C41").Value2 = "F")
    '        'Else
    '        '    xapp.Sheets(sheet).Range("C41").Value2 = CSng(-1.0).ConvertFloatToString(HancoModel.N_DECIMALS))
    '        'End If
    '        xapp.Sheets(sheet).Range("C41").Value2 = Convert.ToSingle(row.Item("ensayoIsdb")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C42").Value2 = Convert.ToSingle(row.Item("ensayoImb")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C43").Value2 = Convert.ToString(row.Item("ensayoResultdoB"))
    '        xapp.Sheets(sheet).Range("C44").Value2 = Convert.ToString(row.Item("ensayoObservacionB"))
    '        xapp.Sheets(sheet).Range("C45").Value2 = Convert.ToString(row.Item("ensayoTensionLimite"))


    '        '/*Funcionarios*/
    '        xapp.Sheets(sheet).Range("C46").Value2 = Convert.ToString(row.Item("funcionarioRealiza"))
    '        xapp.Sheets(sheet).Range("C47").Value2 = Convert.ToString(row.Item("funcionarioAprueba"))
    '        '/*Comentarios*/
    '        xapp.Sheets(sheet).Range("C55").Value2 = Convert.ToString(row.Item("comentarioGeneral"))
    '        'xapp.Sheets(sheet).Range("C56").Value2 = Convert.ToString(row.Item("comentarioAdicional"))
    '        'xapp.Sheets(sheet).Range("C57").Value2 = Convert.ToString(row.Item("comentarioSolicitud"))



    '        workbook.ActiveSheet.SaveAs(fileout, FileFormat:=Excel.XlFileFormat.xlHtml)
    '    End Sub

    '#End Region




    '#Region "MANTAS"

    '    'Private Async Sub PrepararDatosMantas(codigoEnsayo As String)
    '    '    Dim xm As New ExcelModel
    '    '    Dim informe = New EPP.Mantas.InformesMantasModel


    '    '    Dim row = informe.ObtenerInforme(codigoEnsayo)
    '    '    If row Is Nothing Then Return


    '    '    'Corrección de fechas en formato DateTime
    '    '    'Carlos Sarria
    '    '    'Feberero 09 2024
    '    '    Dim codigoElemento = Convert.ToString(row.Item("elementoCodigo"))
    '    '    Dim filein = If(codigoElemento.Contains("G"), Main.Routes.template.Guantes, Main.Routes.template.Mangas)
    '    '    '1. Pregunta si la plantilla tiene texto
    '    '    If filein Is Nothing Then
    '    '        App.Toast($"El nombre de la plantilla está vacío.")
    '    '        Return
    '    '    End If


    '    '    '3. Pregunta si la plantilla existe en la ruta
    '    '    If IO.File.Exists(filein) = False Then
    '    '        App.Toast($"No se encuentra la plantilla en {filein}")
    '    '        Return
    '    '    End If



    '    '    Dim sheet = ExcelModel.DATASHEETNAME
    '    '    Dim xapp As Excel.Application = New Excel.Application
    '    '    Dim workbook As Excel.Workbook = xapp.Workbooks.Open(filein)
    '    '    xapp.DisplayAlerts = False
    '    '    xapp.Visible = False
    '    '    Await Task.Delay(300)


    '    '    Try
    '    '        Dim fileout = $"{Main.Routes.folder.Temporales}{codigoEnsayo}.html"
    '    '        Me.GenerarExcelParaInformeEnsayoBotas(fileout, xapp, workbook, filein, fileout, row)
    '    '        Me.MostrarInforme(fileout)
    '    '    Catch ex As Exception
    '    '        App.Toast(ex, Me)
    '    '    End Try


    '    '    Await Task.Delay(500)
    '    '    workbook.Close(False)
    '    '    xapp.Quit()
    '    '    workbook = Nothing
    '    '    xapp = Nothing

    '    '    MemoryManager.Flush()
    '    'End Sub

    '    Private Async Sub PrepararDatosMantas(codigoEnsayo As String)
    '        Dim informe = New EPP.Mantas.InformesMantasModel
    '        Dim row = informe.ObtenerInforme(codigoEnsayo)
    '        If row Is Nothing Then Return



    '        'Corrección para copias de seguridad en URANO
    '        'Carlos Sarria
    '        'Junio 04 2024
    '        Dim codigoElemento = Convert.ToString(row.Item("elementoCodigo"))
    '        Dim filein = If(
    '            codigoElemento.Contains("MA"),
    '            Main.Routes.template.Mantas.OpenCopyTo(Routes.FolderLocal),
    '            Main.Routes.template.Mantas.OpenCopyTo(Routes.FolderLocal)
    '        )
    '        'Verifica si se copió el archivo en el directorio local temporal
    '        If IO.File.Exists(filein) = False Then
    '            App.Toast($"El nombre de la plantilla de Solicitudes está vacío o no se encuentra en la ruta especificada")
    '            Return
    '        End If
    '        'Abre la plantlla de Excel
    '        Dim sheet = ExcelModel.DATASHEETNAME
    '        Dim xapp As Excel.Application = New Excel.Application
    '        Dim workbook As Excel.Workbook = xapp.Workbooks.Open(filein)
    '        xapp.DisplayAlerts = False
    '        xapp.Visible = False
    '        Await Task.Delay(300)


    '        Try
    '            Dim filetemp = $"{Routes.FolderLocal}\{codigoEnsayo}.html"
    '            'Dim fileout = $"{Main.Routes.folder.Temporales}{codigoEnsayo}.html"
    '            Me.GenerarExcelParaInformeEnsayoMantas(filetemp, xapp, workbook, filein, filetemp, row)
    '            Me.MostrarInforme(filetemp)
    '        Catch ex As Exception
    '            App.Toast(ex, Me)
    '        End Try


    '        Await Task.Delay(500)
    '        workbook.Close(False)
    '        xapp.Quit()
    '        workbook = Nothing
    '        xapp = Nothing

    '        MemoryManager.Flush()
    '    End Sub




    '    Private Sub GenerarExcelParaInformeEnsayoMantas(filename As String, xapp As Excel.Application, workbook As Excel.Workbook, filein As String, fileout As String, row As DataRow)
    '        Dim sheet = ExcelModel.DATASHEETNAME


    '        xapp.Sheets(sheet).Range("C2").Value2 = Convert.ToString(row.Item("informeCodigo"))
    '        xapp.Sheets(sheet).Range("C3").Value2 = Convert.ToString(row.Item("informeFechaExpedicion"))
    '        xapp.Sheets(sheet).Range("C4").Value2 = Convert.ToString(row.Item("solicitudCodigo"))
    '        xapp.Sheets(sheet).Range("C5").Value2 = Convert.ToString(row.Item("informeAprobacion"))
    '        xapp.Sheets(sheet).Range("C6").Value2 = Convert.ToString(row.Item("solicitudFechaIngreso"))
    '        '/*Personsa responsable*/
    '        xapp.Sheets(sheet).Range("C7").Value2 = Convert.ToString(row.Item("responsableCodigo"))
    '        xapp.Sheets(sheet).Range("C8").Value2 = Convert.ToString(row.Item("responsableNombre"))
    '        xapp.Sheets(sheet).Range("C9").Value2 = Convert.ToString(row.Item("responsableDocumento"))
    '        xapp.Sheets(sheet).Range("C10").Value2 = Convert.ToString(row.Item("responsableEmail"))
    '        xapp.Sheets(sheet).Range("C11").Value2 = Convert.ToString(row.Item("responsableTelefono"))
    '        xapp.Sheets(sheet).Range("C12").Value2 = Convert.ToString(row.Item("responsableCelular"))
    '        '/*Empresa*/
    '        xapp.Sheets(sheet).Range("C13").Value2 = Convert.ToString(row.Item("empresaRazonSocial"))
    '        xapp.Sheets(sheet).Range("C14").Value2 = Convert.ToString(row.Item("empresaNIT"))
    '        xapp.Sheets(sheet).Range("C15").Value2 = Convert.ToString(row.Item("empresaDepartamento"))
    '        xapp.Sheets(sheet).Range("C16").Value2 = Convert.ToString(row.Item("empresaDireccion"))
    '        xapp.Sheets(sheet).Range("C17").Value2 = Convert.ToString(row.Item("empresaNombre"))
    '        xapp.Sheets(sheet).Range("C18").Value2 = Convert.ToString(row.Item("empresaTelefono"))
    '        xapp.Sheets(sheet).Range("C19").Value2 = Convert.ToString(row.Item("empresaCiudad"))
    '        xapp.Sheets(sheet).Range("C20").Value2 = Convert.ToString(row.Item("empresaPais"))
    '        '/*Elemento EPP*/
    '        xapp.Sheets(sheet).Range("C21").Value2 = Convert.ToString(row.Item("elementoCodigo"))
    '        xapp.Sheets(sheet).Range("C22").Value2 = Convert.ToString(row.Item("elementoClase"))
    '        xapp.Sheets(sheet).Range("C23").Value2 = Convert.ToString(row.Item("elementoLargo"))
    '        xapp.Sheets(sheet).Range("C24").Value2 = Convert.ToString(row.Item("elementoAncho"))
    '        xapp.Sheets(sheet).Range("C25").Value2 = Convert.ToString(row.Item("elementoSeparacion"))
    '        xapp.Sheets(sheet).Range("C26").Value2 = Convert.ToString(row.Item("elementoMarca"))
    '        xapp.Sheets(sheet).Range("C27").Value2 = Convert.ToString(row.Item("elementoLote"))
    '        '/*Ensayo*/
    '        xapp.Sheets(sheet).Range("C28").Value2 = Convert.ToString(row.Item("ensayoCodigo"))
    '        xapp.Sheets(sheet).Range("C29").Value2 = Convert.ToString(row.Item("ensayoFecha"))
    '        xapp.Sheets(sheet).Range("C30").Value2 = Convert.ToSingle(row.Item("ensayoTm")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C31").Value2 = Convert.ToSingle(row.Item("ensayoTsd")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C32").Value2 = Convert.ToSingle(row.Item("ensayoHm")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C33").Value2 = Convert.ToSingle(row.Item("ensayoHsd")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C34").Value2 = Convert.ToString(row.Item("ensayoTensionAplicada"))
    '        xapp.Sheets(sheet).Range("C35").Value2 = Convert.ToString(row.Item("ensayoDuracion"))
    '        xapp.Sheets(sheet).Range("C36").Value2 = Convert.ToString(row.Item("ensayoCorrienteLimite"))
    '        xapp.Sheets(sheet).Range("C37").Value2 = Convert.ToString(row.Item("ensayoNodoA"))


    '        ''Poner F si hubo sobrecorriente
    '        'If Me.elementoFalladoA Then
    '        '    xapp.Sheets(sheet).Range("C36").Value2 = CSng(-1.0).ConvertFloatToString(HancoModel.N_DECIMALS))
    '        'Else
    '        '    xapp.Sheets(sheet).Range("C36").Value2 = CSng(row.Item("ensayoIsda")).ConvertFloatToString(HancoModel.N_DECIMALS))
    '        'End If

    '        xapp.Sheets(sheet).Range("C38").Value2 = Convert.ToSingle(row.Item("ensayoIsda")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C39").Value2 = Convert.ToSingle(row.Item("ensayoIma")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C40").Value2 = Convert.ToString(row.Item("ensayoResultdoA"))
    '        xapp.Sheets(sheet).Range("C41").Value2 = Convert.ToString(row.Item("ensayoObservacionA"))
    '        xapp.Sheets(sheet).Range("C42").Value2 = Convert.ToString(row.Item("ensayoNodoB"))

    '        ''Poner F si hubo sobrecorriente
    '        'If Me.elementoFalladoB Then
    '        '    xapp.Sheets(sheet).Range("C41").Value2 = "F")
    '        'Else
    '        '    xapp.Sheets(sheet).Range("C41").Value2 = CSng(-1.0).ConvertFloatToString(HancoModel.N_DECIMALS))
    '        'End If
    '        xapp.Sheets(sheet).Range("C43").Value2 = Convert.ToSingle(row.Item("ensayoIsdb")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C44").Value2 = Convert.ToSingle(row.Item("ensayoImb")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C44").Value2 = Convert.ToString(row.Item("ensayoResultdoB"))
    '        xapp.Sheets(sheet).Range("C45").Value2 = Convert.ToString(row.Item("ensayoObservacionB"))
    '        xapp.Sheets(sheet).Range("C46").Value2 = Convert.ToString(row.Item("ensayoTensionLimite"))


    '        '/*Funcionarios*/
    '        xapp.Sheets(sheet).Range("C47").Value2 = Convert.ToString(row.Item("funcionarioRealiza"))
    '        xapp.Sheets(sheet).Range("C48").Value2 = Convert.ToString(row.Item("funcionarioAprueba"))
    '        '/*Comentarios*/
    '        xapp.Sheets(sheet).Range("C57").Value2 = Convert.ToString(row.Item("comentarioGeneral"))
    '        'xapp.Sheets(sheet).Range("C58").Value2 = Convert.ToString(row.Item("comentarioAdicional"))
    '        'xapp.Sheets(sheet).Range("C59").Value2 = Convert.ToString(row.Item("comentarioSolicitud"))



    '        workbook.ActiveSheet.SaveAs(fileout, FileFormat:=Excel.XlFileFormat.xlHtml)
    '    End Sub


    '#End Region




    '#Region "BOTAS"

    '    Private Async Sub PrepararDatosBotas(codigoEnsayo As String)
    '        Dim xm As New ExcelModel
    '        Dim informe = New EPP.Botas.InformesBotasModel

    '        Dim row = informe.ObtenerInforme(codigoEnsayo)
    '        If row Is Nothing Then Return


    '        'Corrección de fechas en formato DateTime
    '        'Carlos Sarria
    '        'Feberero 09 2024
    '        Dim codigoElemento = Convert.ToString(row.Item("elementoCodigo"))
    '        Dim filein = Main.Routes.template.Botas
    '        '1. Pregunta si la plantilla tiene texto
    '        If filein Is Nothing Then
    '            App.Toast($"El nombre de la plantilla está vacío.")
    '            Return
    '        End If


    '        '3. Pregunta si la plantilla existe en la ruta
    '        If IO.File.Exists(filein) = False Then
    '            App.Toast($"No se encuentra la plantilla en {filein}")
    '            Return
    '        End If



    '        Dim sheet = ExcelModel.DATASHEETNAME
    '        Dim xapp As Excel.Application = New Excel.Application
    '        Dim workbook As Excel.Workbook = xapp.Workbooks.Open(filein)
    '        xapp.DisplayAlerts = False
    '        xapp.Visible = False
    '        Await Task.Delay(300)


    '        Try
    '            Dim fileout = $"{Main.Routes.folder.Temporales}{codigoEnsayo}.html"
    '            Me.GenerarExcelParaInformeEnsayoMantas(fileout, xapp, workbook, filein, fileout, row)
    '            Me.MostrarInforme(fileout)
    '        Catch ex As Exception
    '            App.Toast(ex, Me)
    '        End Try


    '        Await Task.Delay(500)
    '        workbook.Close(False)
    '        xapp.Quit()
    '        workbook = Nothing
    '        xapp = Nothing

    '        MemoryManager.Flush()
    '    End Sub


    '    Private Sub GenerarExcelParaInformeEnsayoBotas(filename As String, xapp As Excel.Application, workbook As Excel.Workbook, filein As String, fileout As String, row As DataRow)
    '        Dim sheet = ExcelModel.DATASHEETNAME


    '        xapp.Sheets(sheet).Range("C2").Value2 = Convert.ToString(row.Item("informeCodigo"))
    '        xapp.Sheets(sheet).Range("C3").Value2 = Convert.ToString(row.Item("informeFechaExpedicion"))
    '        xapp.Sheets(sheet).Range("C4").Value2 = Convert.ToString(row.Item("solicitudCodigo"))
    '        xapp.Sheets(sheet).Range("C5").Value2 = Convert.ToString(row.Item("informeAprobacion"))
    '        xapp.Sheets(sheet).Range("C6").Value2 = Convert.ToString(row.Item("solicitudFechaIngreso"))
    '        '/*Personsa responsable*/
    '        xapp.Sheets(sheet).Range("C7").Value2 = Convert.ToString(row.Item("responsableCodigo"))
    '        xapp.Sheets(sheet).Range("C8").Value2 = Convert.ToString(row.Item("responsableNombre"))
    '        xapp.Sheets(sheet).Range("C9").Value2 = Convert.ToString(row.Item("responsableDocumento"))
    '        xapp.Sheets(sheet).Range("C10").Value2 = Convert.ToString(row.Item("responsableEmail"))
    '        xapp.Sheets(sheet).Range("C11").Value2 = Convert.ToString(row.Item("responsableTelefono"))
    '        xapp.Sheets(sheet).Range("C12").Value2 = Convert.ToString(row.Item("responsableCelular"))
    '        '/*Empresa*/
    '        xapp.Sheets(sheet).Range("C13").Value2 = Convert.ToString(row.Item("empresaRazonSocial"))
    '        xapp.Sheets(sheet).Range("C14").Value2 = Convert.ToString(row.Item("empresaNIT"))
    '        xapp.Sheets(sheet).Range("C15").Value2 = Convert.ToString(row.Item("empresaDepartamento"))
    '        xapp.Sheets(sheet).Range("C16").Value2 = Convert.ToString(row.Item("empresaDireccion"))
    '        xapp.Sheets(sheet).Range("C17").Value2 = Convert.ToString(row.Item("empresaNombre"))
    '        xapp.Sheets(sheet).Range("C18").Value2 = Convert.ToString(row.Item("empresaTelefono"))
    '        xapp.Sheets(sheet).Range("C19").Value2 = Convert.ToString(row.Item("empresaCiudad"))
    '        xapp.Sheets(sheet).Range("C20").Value2 = Convert.ToString(row.Item("empresaPais"))
    '        '/*Elemento EPP*/
    '        xapp.Sheets(sheet).Range("C21").Value2 = Convert.ToString(row.Item("elementoCodigo"))
    '        xapp.Sheets(sheet).Range("C22").Value2 = Convert.ToString(row.Item("elementoClase"))
    '        xapp.Sheets(sheet).Range("C23").Value2 = Convert.ToString(row.Item("elementoLargo"))
    '        xapp.Sheets(sheet).Range("C24").Value2 = Convert.ToString(row.Item("elementoAncho"))
    '        xapp.Sheets(sheet).Range("C25").Value2 = Convert.ToString(row.Item("elementoSeparacion"))
    '        xapp.Sheets(sheet).Range("C26").Value2 = Convert.ToString(row.Item("elementoMarca"))
    '        xapp.Sheets(sheet).Range("C27").Value2 = Convert.ToString(row.Item("elementoLote"))
    '        '/*Ensayo*/
    '        xapp.Sheets(sheet).Range("C28").Value2 = Convert.ToString(row.Item("ensayoCodigo"))
    '        xapp.Sheets(sheet).Range("C29").Value2 = Convert.ToString(row.Item("ensayoFecha"))
    '        xapp.Sheets(sheet).Range("C30").Value2 = Convert.ToSingle(row.Item("ensayoTm")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C31").Value2 = Convert.ToSingle(row.Item("ensayoTsd")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C32").Value2 = Convert.ToSingle(row.Item("ensayoHm")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C33").Value2 = Convert.ToSingle(row.Item("ensayoHsd")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C34").Value2 = Convert.ToString(row.Item("ensayoTensionAplicada"))
    '        xapp.Sheets(sheet).Range("C35").Value2 = Convert.ToString(row.Item("ensayoDuracion"))
    '        xapp.Sheets(sheet).Range("C36").Value2 = Convert.ToString(row.Item("ensayoCorrienteLimite"))
    '        xapp.Sheets(sheet).Range("C37").Value2 = Convert.ToString(row.Item("ensayoNodoA"))


    '        ''Poner F si hubo sobrecorriente
    '        'If Me.elementoFalladoA Then
    '        '    xapp.Sheets(sheet).Range("C36").Value2 = CSng(-1.0).ConvertFloatToString(HancoModel.N_DECIMALS))
    '        'Else
    '        '    xapp.Sheets(sheet).Range("C36").Value2 = CSng(row.Item("ensayoIsda")).ConvertFloatToString(HancoModel.N_DECIMALS))
    '        'End If

    '        xapp.Sheets(sheet).Range("C38").Value2 = Convert.ToSingle(row.Item("ensayoIsda")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C39").Value2 = Convert.ToSingle(row.Item("ensayoIma")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C40").Value2 = Convert.ToString(row.Item("ensayoResultdoA"))
    '        xapp.Sheets(sheet).Range("C41").Value2 = Convert.ToString(row.Item("ensayoObservacionA"))
    '        xapp.Sheets(sheet).Range("C42").Value2 = Convert.ToString(row.Item("ensayoNodoB"))

    '        ''Poner F si hubo sobrecorriente
    '        'If Me.elementoFalladoB Then
    '        '    xapp.Sheets(sheet).Range("C41").Value2 = "F")
    '        'Else
    '        '    xapp.Sheets(sheet).Range("C41").Value2 = CSng(-1.0).ConvertFloatToString(HancoModel.N_DECIMALS))
    '        'End If
    '        xapp.Sheets(sheet).Range("C43").Value2 = Convert.ToSingle(row.Item("ensayoIsdb")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C44").Value2 = Convert.ToSingle(row.Item("ensayoImb")).ConvertFloatToString(HancoModel.N_DECIMALS)
    '        xapp.Sheets(sheet).Range("C44").Value2 = Convert.ToString(row.Item("ensayoResultdoB"))
    '        xapp.Sheets(sheet).Range("C45").Value2 = Convert.ToString(row.Item("ensayoObservacionB"))
    '        xapp.Sheets(sheet).Range("C46").Value2 = Convert.ToString(row.Item("ensayoTensionLimite"))


    '        '/*Funcionarios*/
    '        xapp.Sheets(sheet).Range("C47").Value2 = Convert.ToString(row.Item("funcionarioRealiza"))
    '        xapp.Sheets(sheet).Range("C48").Value2 = Convert.ToString(row.Item("funcionarioAprueba"))
    '        '/*Comentarios*/
    '        xapp.Sheets(sheet).Range("C57").Value2 = Convert.ToString(row.Item("comentarioGeneral"))
    '        'xapp.Sheets(sheet).Range("C58").Value2 = Convert.ToString(row.Item("comentarioAdicional"))
    '        'xapp.Sheets(sheet).Range("C59").Value2 = Convert.ToString(row.Item("comentarioSolicitud"))



    '        workbook.ActiveSheet.SaveAs(fileout, FileFormat:=Excel.XlFileFormat.xlHtml)
    '    End Sub


    '#End Region





    '    Private Sub MostrarInforme(filename As String)
    '        If IsNothing(Me.WebBrowser1) = False Then
    '            Me.WebBrowser1.Visible = True

    '            Try
    '                Me.WebBrowser1.Navigate(filename)
    '                Me.BtnAccept.Visible = True
    '                Me.BtnCancel.Visible = True
    '                Me.BtnPrint.Visible = True
    '            Catch ex As Exception
    '                App.Toast(ex, Me)
    '            End Try
    '        End If
    '    End Sub


    '    Private Sub Authenticacion()
    '        If menuHidden = False Then Return

    '        Select Case 1
    '            Case UsuariosModel.Perfil.Superadmin
    '                Me.BtnAccept.Visible = True
    '                Me.BtnCancel.Visible = True
    '                Me.BtnPrint.Visible = True
    '                Me.NavBar.Size = N1
    '                Me.WebBrowser1.Location = L0
    '                Me.WebBrowser1.Size = W0



    '            Case UsuariosModel.Perfil.Administrador
    '                Me.BtnAccept.Visible = False
    '                Me.BtnCancel.Visible = False
    '                Me.BtnPrint.Visible = False
    '                Me.NavBar.Size = N1
    '                Me.WebBrowser1.Location = L1
    '                Me.WebBrowser1.Size = W1



    '            Case UsuariosModel.Perfil.Operador
    '                Me.BtnAccept.Visible = False
    '                Me.BtnCancel.Visible = False
    '                Me.BtnPrint.Visible = True
    '                Me.NavBar.Size = N1
    '                Me.WebBrowser1.Location = L1
    '                Me.WebBrowser1.Size = W1



    '            Case UsuariosModel.Perfil.Evaluador
    '                Me.BtnAccept.Visible = True
    '                Me.BtnCancel.Visible = True
    '                Me.BtnPrint.Visible = False
    '                Me.NavBar.Size = N1
    '                Me.WebBrowser1.Location = L0
    '                Me.WebBrowser1.Size = W0
    '        End Select

    '    End Sub


    '    Private Sub BtnAccept_Click(sender As Object, e As EventArgs) Handles BtnAccept.Click
    '        Dim result = MsgBox($"¿Desea aprobar el informe {Me.codigo.Replace("DEG", "EPR")}?", vbOKCancel, App.Title)
    '        If result = MsgBoxResult.Ok Then
    '            Me.DialogResult = DialogResult.OK
    '        End If
    '    End Sub


    '    Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
    '        Me.Close()
    '    End Sub


End Class




