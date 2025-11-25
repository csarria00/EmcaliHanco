Imports IGT.Equipos.Core

Public Class SolicitudesMantaFormView

    Private currentElemento As Integer = -1
    Private currentEstado As Integer = -1
    Private currentEntregable As Integer = -1
    Private currentPropietario As Integer = -1
    Private solicitudForm As EPP.Mantas.SolicitudFormModel = Nothing



    Sub New(solicitudForm As EPP.Mantas.SolicitudFormModel)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Me.solicitudForm = solicitudForm
    End Sub



    Private Sub SolicitudesFormView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CargarFechaIngreso()
        Me.CargarPersonasEntregables()
        Me.CargarEstados()
        Me.CargarElementos()


        Me.currentElemento = 0
        Me.currentEstado = 0
        Me.currentEntregable = 0
    End Sub



    Private Sub SolicitudesFormView_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Me.DialogResult = DialogResult.Cancel
    End Sub



    Private Sub CbElementos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbElementos.SelectedIndexChanged
        If currentElemento < 0 Then Return

        Dim cb As ComboBox = sender
        currentElemento = cb.SelectedIndex
        Me.OnChangeElementos(currentElemento)
    End Sub



    Private Sub CbEstados_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbEstados.SelectedIndexChanged
        If currentElemento < 0 Then Return

        Dim cb As ComboBox = sender
        currentEstado = cb.SelectedIndex

        Dim index = currentElemento
        Dim estado = Me.solicitudForm.estados(currentEstado)
        Me.OnChangeEstado(index, estado)
    End Sub



    Private Sub TbObsevaciones_TextChanged(sender As Object, e As EventArgs) Handles TbObsevaciones.TextChanged
        If currentElemento < 0 Then Return

        Dim rct As RichTextBox = sender
        Me.OnChangeObservaciones(currentElemento, rct.Text)
    End Sub



    Private Sub BtnTodos_Click(sender As Object, e As EventArgs) Handles BtnTodos.Click
        Dim result = MsgBox($"Todas las solicitudes tendrán el actual comentario. ¿Desea realizarlo?", vbOKCancel + vbQuestion, App.Title)

        If result = MsgBoxResult.Ok Then
            Dim text = Me.TbObsevaciones.Text
            Me.PonerUnComentarioParaTodos(text)
        End If
    End Sub



    Private Sub BtnEste_Click(sender As Object, e As EventArgs) Handles BtnEste.Click
        Dim result = MsgBox($"Sólo la solicitud actual tendrá este comentario. Las demás permanecerán iguales. ¿Desea realizarlo?", vbOKCancel + vbQuestion, App.Title)

        If result = MsgBoxResult.Ok Then
            Dim text = Me.TbObsevaciones.Text
            Me.PonerComentarioActualParaEste(currentElemento, text)
        End If
    End Sub



    Private Sub BtnAdelante_Click(sender As Object, e As EventArgs) Handles BtnAdelante.Click
        Dim result = MsgBox($"Todas las solicitudes a partir de la actual tendrán este comentario. ¿Desea realizarlo?", vbOKCancel + vbQuestion, App.Title)

        If result = MsgBoxResult.Ok Then
            Dim text = Me.TbObsevaciones.Text
            Me.PonerEsteComentarioHaciaAdelante(currentElemento, text)
        End If
    End Sub



    Private Sub CbEntrega_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbEntrega.SelectedIndexChanged
        If currentEntregable < 0 Then Return

        Dim cb As ComboBox = sender
        currentEntregable = cb.SelectedIndex
        Me.OnChangeEntrega(currentEntregable)
    End Sub



    Private Sub LbFechaIngreso_ValueChanged(sender As Object, e As EventArgs) Handles LbFechaIngreso.ValueChanged
        If currentEntregable < 0 Then Return

        Dim datetime As DateTimePicker = sender
        Dim value = datetime.Value.ToMySql()
        Me.OnChangeFechaIngreso(currentElemento, value)
    End Sub



    Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
        Me.Aceptar()
    End Sub



    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs)
        Me.Cancelar()
    End Sub



    Public Sub CargarElementos()
        If Me.solicitudForm.elementoInfo.Count = 0 Then Return

        For Each e In Me.solicitudForm.elementoInfo
            Me.CbElementos.Items.Add(e.elementoCodigo)

            If CInt(e.elementoTipo) = 1 Then Me.solicitudForm.cantidadGuantes += 1
            If CInt(e.elementoTipo) = 2 Then Me.solicitudForm.cantidadMangas += 1
        Next

        Me.CbElementos.SelectedIndex = 0
        Me.LbClase.Text = Me.solicitudForm.elementoInfo(0).elementoClase
        Me.LbTension.Text = Me.solicitudForm.elementoInfo(0).elementoTension
        Me.LbMarca.Text = Me.solicitudForm.elementoInfo(0).elementoMarca
        Me.LbLongitud.Text = Me.solicitudForm.elementoInfo(0).elementoAncho
    End Sub


    Public Sub CargarEstados()
        If Me.solicitudForm.estados.Count = 0 Then Return


        For Each e In Me.solicitudForm.estados
            Me.CbEstados.Items.Add(e.name)
        Next

        Me.CbEstados.Text = Me.solicitudForm.elementoInfo(0).elementoEstado.name
    End Sub


    Public Sub CargarPersonasEntregables()
        If Me.solicitudForm.personas.Count = 0 Then Return

        For Each p In Me.solicitudForm.personas
            Me.CbEntrega.Items.Add(p.codigo)
        Next

        Me.CbEntrega.SelectedIndex = 0
        Me.LbEntregaNombre.Text = Me.solicitudForm.personas(0).nombreCompleto
        Me.LbEmpresa.Text = Me.solicitudForm.personas(0).empresaNombre
    End Sub


    Public Sub OnChangeElementos(index As Integer)
        Me.LbClase.Text = Me.solicitudForm.elementoInfo(index).elementoClase
        Me.LbTension.Text = Me.solicitudForm.elementoInfo(index).elementoTension
        Me.LbMarca.Text = Me.solicitudForm.elementoInfo(index).elementoMarca
        Me.LbLongitud.Text = Me.solicitudForm.elementoInfo(index).elementoAncho
        Me.CbEstados.Text = Me.solicitudForm.elementoInfo(index).elementoEstado.name
        Me.TbObsevaciones.Text = Me.solicitudForm.elementoInfo(index).observaciones
    End Sub


    Public Sub OnChangeEstado(index As Integer, estado As EPP.Mantas.ElementoEstadoSolicitud)
        Me.solicitudForm.elementoInfo(currentElemento).elementoEstado = estado
    End Sub


    Public Sub CargarFechaIngreso()
        Dim now = Date.Now()
        Me.solicitudForm.solicitudFechaIngreso = now.ToMySql()
        Me.LbFechaIngreso.Value = now
    End Sub


    Public Sub OnChangeObservaciones(index As Integer, text As String)
        Me.solicitudForm.elementoInfo(index).observaciones = text
    End Sub


    Public Sub OnChangeEntrega(index As Integer)
        Me.LbEntregaNombre.Text = Me.solicitudForm.personas(index).nombreCompleto
        Me.LbEmpresa.Text = Me.solicitudForm.personas(index).empresaNombre
    End Sub


    Public Sub OnChangeFechaIngreso(index As Integer, datetime As String)
        Me.solicitudForm.solicitudFechaIngreso = datetime
    End Sub


    Public Sub PonerUnComentarioParaTodos(text As String)
        For Each solicitud In Me.solicitudForm.elementoInfo
            solicitud.observaciones = text
        Next
    End Sub


    Public Sub PonerComentarioActualParaEste(index As Integer, text As String)
        Me.solicitudForm.elementoInfo(index).observaciones = text
    End Sub


    Public Sub PonerEsteComentarioHaciaAdelante(index As Integer, text As String)
        For i = index To Me.solicitudForm.elementoInfo.Count - 1
            Me.solicitudForm.elementoInfo(index).observaciones = text
        Next
    End Sub


    Public Sub Aceptar()
        If IO.File.Exists(Main.Routes.template.SolicitudesGuantes) = False Then
            Dim filename = IO.Path.GetFileName(Main.Routes.template.SolicitudesGuantes)
            App.Toast($"No se pudo econtrar la plantilla en {Main.Routes.template.SolicitudesGuantes}. Verifique que la plantilla {filename} se encuentre en la ruta o cambiar la dirección destino")
            Return
        End If


        Dim funcionarioid = Main.login.persona.id
        Dim responsableid = Me.solicitudForm.personas(currentEntregable).id


        ' 1. Guardar en la base de datos los datos de la solicitud en las tablas tbl_mantas__solicitudes
        Dim solicitudes = Me.solicitudForm.GenerarSolicitudes(funcionarioid, responsableid, currentEntregable)


        ' 2. Actualizar el estado del elemento
        Me.solicitudForm.ActualizarEstadoDeElementos(solicitudes)


        ' 3. Guardar en la base de datos los datos del informe de solicitud en la tabla tbl_solicitudes
        Me.solicitudForm.GuardarInformeSolicitud(solicitudes, funcionarioid)


        ' 4. Visualizar el informe de solicitud
        Me.solicitudForm.VisualizarInformes(solicitudes)


        ' 5. Mostrar mensaje
        Main.Notify.Show($"Se han generado {solicitudForm.elementoInfo.Count} solicitudes nuevas", App.AlertType.Success)
        Me.Close()
    End Sub


    Public Sub Cancelar()
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub



End Class
