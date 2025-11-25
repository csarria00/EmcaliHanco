Imports System.Runtime.InteropServices
Imports IGT.Equipos.Core
Imports Microsoft.VisualBasic.Devices

Public Class ConsultaController
    Private cols As New List(Of Object)
    ReadOnly Property Columns As List(Of Object)
        Get
            Return cols
        End Get
    End Property

    Private model As ConsultaModel
    Private mitabla As DataTable

    Sub New()
        cols.Add({"ID", 50, True})
        cols.Add({"Última actualización", 120, True})
        cols.Add({"Código del ensayo", 120, True})
        cols.Add({"ID DE LA SOLICITUD", 50, False})
        cols.Add({"Código de la solicitud", 120, True})
        cols.Add({"ID DEL ESTADO DEL ENSAYO", 80, False})
        cols.Add({"Aprobado", 100, True})
        cols.Add({"Estado del ensayo", 100, True})
        cols.Add({"ID DEL ELEMENTO", 100, False})
        cols.Add({"Código del elemento", 100, True})
        cols.Add({"Clase del elemento", 30, True})
        cols.Add({"Tensión del elemento", 40, True})
        cols.Add({"Longitud del elemento", 40, True})
        cols.Add({"Corriente de Falla", 40, True})
        cols.Add({"Posición Nodo A", 35, True})
        cols.Add({"Corriente Nodo A", 50, True})
        cols.Add({"ISD. Corriente Nnodo A", 50, True})
        cols.Add({"Resultado Nodo A", 40, True})
        cols.Add({"Observación Nodo A", 100, True})
        cols.Add({"Posición Nodo B", 35, True})
        cols.Add({"Corriente Nodo B", 50, True})
        cols.Add({"ISD. Corriente Nnodo B", 50, True})
        cols.Add({"Resultado Nodo B", 40, True})
        cols.Add({"Observación Nodo B", 100, True})
        cols.Add({"Tensión", 50, True})
        cols.Add({"ISD. Tensión", 50, True})
        cols.Add({"Temperatura", 50, True})
        cols.Add({"ISD. Temperatura", 50, True})
        cols.Add({"Humedad", 50, True})
        cols.Add({"ISD. Humedad", 50, True})
        cols.Add({"Tensión aplicada", 50, True})
        cols.Add({"Tensión límite", 50, True})
        cols.Add({"Corriente límite", 50, True})
        cols.Add({"Duración", 50, True})
        cols.Add({"Comentario", 280, True})
        cols.Add({"Fecha de Creación", 120, True})


        Me.model = New ConsultaModel()
        'Me.repo = New ConsultaRepository()
    End Sub


    Public Async Function ListaConsultas() As Task(Of DataTable)
        Await Task.Delay(50)
        Dim repo As New ConsultaRepository
        Return repo.ReadAsync()
    End Function

    Public Async Function ListaClases() As Task(Of DataTable)
        Await Task.Delay(50)
        Dim repo As New ConsultaRepository
        Return repo.GetNorma()
    End Function

    Public Async Function ListaMarcas() As Task(Of DataTable)
        Await Task.Delay(50)
        Dim repo As New ConsultaRepository
        Return repo.GetMarcas()
    End Function




    Public Async Function HacerConsulta(index As Integer, clase As String, marca As String) As Task(Of DataTable)
        Await Task.Delay(50)

        Dim table As New DataTable
        Dim repo As New ConsultaRepository
        Dim usuarioCodigo = Main.login.persona.codigo
        Dim clienteid = Main.login.persona.empresaid

        Select Case (index + 1)
            Case 1 : table = repo.ListaEnsayos_001(clienteid, clase, marca)
            Case 2 : table = repo.ListaEnsayosConformes_002(clienteid, clase, marca)
            Case 3 : table = repo.ListaEnsayosNoConformes_003(clienteid, clase, marca)
            Case 4 : table = repo.ListaConsulta40_004(clienteid, clase, marca)
            Case 5 : table = repo.ListaConsulta40_005(clienteid, clase, marca)
            Case 6 : table = repo.ListaConsulta40_006(clienteid, clase, marca)
            Case 7 : table = repo.ListaConsulta40_007(clienteid, clase, marca)
            Case 8 : table = repo.ListaConsulta40_008(clienteid, clase, marca)
            Case 9 : table = repo.ListaConsulta40_009(clienteid, clase, marca)
            Case 10 : table = repo.ListaConsulta40_010(clienteid, clase, marca)

            Case 11 : table = repo.ListaConsulta40_011()
            Case 12 : table = repo.ListaConsulta40_012()
            Case 13 : table = repo.ListaConsulta40_013()
            Case 14 : table = repo.ListaConsulta40_014()
            Case 15 : table = repo.ListaConsulta40_015()
            Case 16 : table = repo.ListaConsulta40_016()
            Case 17 : table = repo.ListaConsulta40_017()
            Case 18 : table = repo.ListaConsulta40_018()
            Case 19 : table = repo.ListaConsulta40_019()
            Case 20 : table = repo.ListaConsulta40_020()

            Case 21 : table = repo.ListaConsulta40_021()
            Case 22 : table = repo.ListaConsulta40_022()
            Case 23 : table = repo.ListaConsulta40_023()
            Case 24 : table = repo.ListaConsulta40_024()
            Case 25 : table = repo.ListaConsulta40_025()
            Case 26 : table = repo.ListaConsulta40_026()
            Case 27 : table = repo.ListaConsulta40_027()
            Case 28 : table = repo.ListaConsulta40_028()
            Case 29 : table = repo.ListaConsulta40_029()
            Case 30 : table = repo.ListaConsulta40_030()

            Case 31 : table = repo.ListaConsulta40_031()
            Case 32 : table = repo.ListaConsulta40_032()
            Case 33 : table = repo.ListaConsulta40_033()
            Case 34 : table = repo.ListaConsulta40_034()
            Case 35 : table = repo.ListaConsulta40_035()
            Case 36 : table = repo.ListaConsulta40_036()
            Case 37 : table = repo.ListaConsulta40_037()
            Case 38 : table = repo.ListaConsulta40_038()
            Case 39 : table = repo.ListaConsulta40_039()
            Case 40 : table = repo.ListaConsulta40_040()
        End Select

        Me.mitabla = table
        Return table
    End Function


    Public Function FiltrarPorClase(clase As String) As DataTable
        Return Me.mitabla.FilterByAny(clase)
    End Function


    Public Sub VisualizarInforme(codigosEnsayos As List(Of String))
        'Dim p = New ExcelPresenter()
        'Dim filenames = New List(Of String)

        'For Each row As DataGridViewRow In rows
        '    If Not row Is Nothing Then
        '        Dim codigoi = "LGE"
        '        Dim empresa = Convert.ToString(row.Cells("empresaid").Value)
        '        Dim persona = Main.login.persona.nombres
        '        Dim fechaho = Date.Now().ToString("yyyy-MM-dd HH_mm_ss")
        '        Dim fileout = $"{codigoi}-{empresa}-{persona}-{fechaho}"
        '        '-----------------------------------------------------------------------


        '        Dim xm As New ExcelModel
        '        xm.filein = $"{Routes.FolderMain}\plantilla.xlsm"
        '        xm.fileout = $"{Routes.FolderInformes}\{fileout}.xlsm"
        '        xm.format = ExcelModel.ExportFormat.None
        '        filenames.Add(xm.fileout)


        '        xm.cols.Add("B2") : xm.rows.Add(Convert.ToString(row.Cells("tipoid").Value))
        '        xm.cols.Add("B3") : xm.rows.Add(Convert.ToString(row.Cells("codigo").Value))
        '        xm.cols.Add("B4") : xm.rows.Add(Convert.ToString(row.Cells("empresaid").Value))
        '        xm.cols.Add("B5") : xm.rows.Add(Convert.ToString(row.Cells("responsableid").Value))
        '        xm.cols.Add("B6") : xm.rows.Add(Convert.ToString(row.Cells("normaid").Value))
        '        xm.cols.Add("B7") : xm.rows.Add(Convert.ToString(row.Cells("elementoTension").Value))
        '        xm.cols.Add("B8") : xm.rows.Add(Convert.ToString(row.Cells("longitudid").Value))
        '        xm.cols.Add("B9") : xm.rows.Add(Convert.ToString(row.Cells("elementoCorriente").Value))
        '        xm.cols.Add("B10") : xm.rows.Add(Convert.ToString(row.Cells("colorid").Value))
        '        xm.cols.Add("B11") : xm.rows.Add(Convert.ToString(row.Cells("tallaid").Value))
        '        xm.cols.Add("B12") : xm.rows.Add(Convert.ToString(row.Cells("contornoid").Value))
        '        xm.cols.Add("B13") : xm.rows.Add(Convert.ToString(row.Cells("marcaid").Value))
        '        xm.cols.Add("B14") : xm.rows.Add(Convert.ToString(row.Cells("estadoid").Value))
        '        xm.cols.Add("B15") : xm.rows.Add(Convert.ToString(row.Cells("lote").Value))
        '        xm.cols.Add("B16") : xm.rows.Add(Convert.ToString(row.Cells("fabricacion").Value))
        '        xm.cols.Add("B17") : xm.rows.Add(Convert.ToString(row.Cells("tipoSerial").Value))
        '        xm.cols.Add("B18") : xm.rows.Add(Convert.ToString(row.Cells("comentario").Value))
        '        xm.cols.Add("B19") : xm.rows.Add(Convert.ToString(row.Cells("fcreated").Value))

        '        p.Add(xm)
        '    Else
        '        App.Toast($"No se pudo encontrar el informe", Me)
        '    End If
        'Next


        'If filenames.Count > 0 Then
        '    Await p.ExportAsync()

        '    For Each fn In filenames
        '        Process.Start(fn)
        '        Await Task.Delay(20)
        '    Next
        'End If


        'Try
        '    filenames.Clear()
        '    filenames = Nothing
        '    Marshal.ReleaseComObject(p)
        'Catch ex As Exception
        'End Try

    End Sub



    Public Async Sub VisualizarInformeDeEnsayo(ensayosCodigos As List(Of String))
        'For Each codigo In ensayosCodigos
        '    Dim p = New ExcelPresenter()
        '    Dim filenames = New List(Of String)


        '    Dim informe = New EPP.Guantes.InformesGuantesModel
        '    Dim row = informe.ObtenerInforme(codigo)


        '    If Not row Is Nothing Then
        '        Dim elementoCodigo = Convert.ToString(row.Item("elementoCodigo"))
        '        Dim solicitudCodigo = Convert.ToString(row.Item("solicitudCodigo"))
        '        Dim ensayoCodigo = Convert.ToString(row.Item("ensayoCodigo"))
        '        Dim informeCodigo = Convert.ToString(row.Item("informeCodigo"))

        '        Dim xm As New ExcelModel
        '        Dim route = If(elementoCodigo.Contains("G"), Main.Routes.template.Guantes, Main.Routes.template.Mangas)
        '        xm.filein = route

        '        If solicitudCodigo <> Nothing Then
        '            Dim path = $"{Main.Routes.folder.Temporales}{solicitudCodigo.Replace("SPG", "EPR")}.pdf"
        '            If IO.File.Exists(path) = True Then
        '                Process.Start(path)
        '            Else
        '                xm.fileouts.Add(path)
        '                xm.sheetsFrom.Add(1)
        '                xm.sheetsTo.Add(1)
        '                'xm.datetimes.Add(s.fechaIngreso)
        '                filenames.Add(xm.fileouts(0))
        '            End If
        '        End If
        '        xm.format = ExcelModel.ExportFormat.Pdf


        '        If xm.fileouts.Count Then
        '            'xm.fileouts.ToDirectory(s.fechaIngreso)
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
        '            xm.cols.Add("C32") : xm.rows.Add(CSng(row.Item("ensayoTensionAplicada")).ConvertFloatToString(HancoModel.N_DECIMALS))
        '            xm.cols.Add("C33") : xm.rows.Add(Convert.ToString(row.Item("ensayoDuracion")))
        '            xm.cols.Add("C34") : xm.rows.Add(CSng(row.Item("ensayoCorrienteLimite")).ConvertFloatToString(HancoModel.N_DECIMALS))
        '            xm.cols.Add("C35") : xm.rows.Add(Convert.ToString(row.Item("ensayoNodoA")))
        '            xm.cols.Add("C36") : xm.rows.Add(CSng(row.Item("ensayoIsda")).ConvertFloatToString(HancoModel.N_DECIMALS))
        '            xm.cols.Add("C37") : xm.rows.Add(CSng(row.Item("ensayoIma")).ConvertFloatToString(HancoModel.N_DECIMALS))
        '            xm.cols.Add("C38") : xm.rows.Add(Convert.ToString(row.Item("ensayoResultdoA")))
        '            xm.cols.Add("C39") : xm.rows.Add(Convert.ToString(row.Item("ensayoObservacionA")))

        '            xm.cols.Add("C40") : xm.rows.Add(Convert.ToString(row.Item("ensayoNodoB")))
        '            xm.cols.Add("C41") : xm.rows.Add(CSng(row.Item("ensayoIsdb")).ConvertFloatToString(HancoModel.N_DECIMALS))
        '            xm.cols.Add("C42") : xm.rows.Add(CSng(row.Item("ensayoImb")).ConvertFloatToString(HancoModel.N_DECIMALS))
        '            xm.cols.Add("C43") : xm.rows.Add(Convert.ToString(row.Item("ensayoResultdoB")))
        '            xm.cols.Add("C44") : xm.rows.Add(Convert.ToString(row.Item("ensayoObservacionB")))
        '            xm.cols.Add("C45") : xm.rows.Add(CSng(row.Item("ensayoTensionLimite")).ConvertFloatToString(HancoModel.N_DECIMALS))
        '            '/*Funcionarios*/
        '            xm.cols.Add("C46") : xm.rows.Add(Convert.ToString(row.Item("funcionarioRealiza")))
        '            xm.cols.Add("C47") : xm.rows.Add(Convert.ToString(row.Item("funcionarioAprueba")))
        '            '/*Comentarios*/
        '            xm.cols.Add("C55") : xm.rows.Add(Convert.ToString(row.Item("comentarioGeneral")))
        '            xm.cols.Add("C56") : xm.rows.Add(Convert.ToString(row.Item("comentarioAdicional")))
        '            xm.cols.Add("C57") : xm.rows.Add(Convert.ToString(row.Item("comentarioSolicitud")))

        '            p.Add(xm)
        '        End If


        '        p.Export()
        '        Await Task.Delay(50)
        '    Else
        '        App.Toast($"No se pudo encontrar el informe de ensayo.")
        '    End If

        'Next

        'MemoryManager.Flush()
    End Sub


End Class
