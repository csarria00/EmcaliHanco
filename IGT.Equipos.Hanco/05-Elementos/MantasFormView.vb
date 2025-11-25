Imports System.ComponentModel
Imports System.Threading.Tasks
Imports IGT.Equipos.Core
Imports System.Data

Public Class MantasFormView
    Inherits Form

    Private ReadOnly _model As New EPPModel()
    Private ReadOnly _idEPP As Integer
    Private ReadOnly _modo As App.CrudType
    Private ReadOnly _validacion As New Dictionary(Of String, String)()
    Private _validando As Boolean = False
    Private _camposRequeridos As New List(Of Control)
    Private _cargandoDatos As Boolean = False

#Region "Constructor"
    Public Sub New(id As Integer, modo As App.CrudType)
        InitializeComponent()
        _idEPP = id
        _modo = modo
        _model.CurrentTipoEPP = "Mantas"
        Text = If(modo = App.CrudType.Create, "Nueva Manta", "Editar Manta")
        ConfigureForm()
    End Sub

    Private Sub ConfigureForm()
        AcceptButton = BtnGuardar
        AutoValidate = AutoValidate.EnableAllowFocusChange

        ' Configurar lista de campos requeridos
        _camposRequeridos.AddRange({TxtCodigoEpp, TxtCodigoPersona, TxtCodigoResponsable, TxtClase, TxtColor, TxtLargo, TxtAncho})

        ' Configurar eventos
        AddHandler TxtCodigoPersona.SelectedIndexChanged, AddressOf CodigoPersonaChanged
        AddHandler TxtCodigoResponsable.SelectedIndexChanged, AddressOf CodigoResponsableChanged
        AddHandler CbTipoElemento.SelectedIndexChanged, AddressOf TipoElementoChanged
        AddHandler TxtClase.SelectedIndexChanged, AddressOf ClaseChanged
        AddHandler TxtColor.SelectedIndexChanged, AddressOf ValidarCampoDinamico
        AddHandler TxtLargo.TextChanged, AddressOf ValidarCampoDinamico
        AddHandler TxtAncho.TextChanged, AddressOf ValidarCampoDinamico
        AddHandler TxtSeparacion.TextChanged, AddressOf ValidarCampoDinamico
        AddHandler TxtEspesor.TextChanged, AddressOf ValidarCampoDinamico

        ' Botones
        AddHandler BtnNewColor.Click, AddressOf NuevoColor
        AddHandler BtnNewLargo.Click, AddressOf NuevoLargo
        AddHandler BtnNewAncho.Click, AddressOf NuevoAncho
        AddHandler BtnNewSeparacion.Click, AddressOf NuevaSeparacion


        AddHandler BtnNewForma.Click, AddressOf NuevoForma
        AddHandler BtnNewEspesor.Click, AddressOf NuevoEspesor
        AddHandler BtnNewEstilo.Click, AddressOf NuevoEstilo
        AddHandler BtnNewElongacion.Click, AddressOf NuevoElongacion
        AddHandler BtnNewCalibre.Click, AddressOf NuevoCalibre


        AddHandler BtnNewMarca.Click, AddressOf NuevaMarca
        AddHandler BtnNewEstado.Click, AddressOf NuevoEstado
        AddHandler BtnGuardar.Click, AddressOf BtnGuardar_Click

        ' Ocultar mensajes de error inicialmente
        OcultarTodosLosMensajesError()
    End Sub
#End Region

#Region "Eventos del formulario"
    Private Sub MantasFormView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using New WaitCursor(Me)
                _cargandoDatos = True

                ' Cargar comboboxes
                CargarComboboxes()

                If _modo = App.CrudType.Edit AndAlso _idEPP > 0 Then
                    If _model.ObtenerEPPPorIdAsync(_idEPP).GetAwaiter().GetResult() Then
                        CargarDatosDesdeModelo()
                    End If
                Else
                    ' Configuración inicial para nuevo elemento
                    CbTipoElemento.SelectedIndex = 0 ' MANTA por defecto
                    If TxtCodigoPersona.Items.Count > 0 Then
                        TxtCodigoPersona.SelectedIndex = 0
                    End If
                End If
            End Using
        Catch ex As Exception
            MostrarError("Error al cargar datos de la manta", ex)
            Close()
        Finally
            _cargandoDatos = False
        End Try
    End Sub

    Private Sub CargarComboboxes()
        CargarPersonas()
        CargarResponsables()
        CargarTiposElemento()
        CargarColores()
        CargarNormas()
        CargarLargos()
        CargarAnchos()
        CargarSeparaciones()
        CargarFormas()
        CargarEspesores()
        CargarEstilos()
        CargarElongaciones()
        CargarCalibres()
        CargarMarcas()
        CargarEstados()
    End Sub

    Private Sub CargarPersonas()
        Dim db As New DatabaseMySQL()
        If db.Select($"{App.DatabaseName}tbl_personas").Where("active", "=", "1").OrderBy("codigo", "ASC").Get() Then
            TxtCodigoPersona.DataSource = db.Data()
            TxtCodigoPersona.DisplayMember = "codigo"
            TxtCodigoPersona.ValueMember = "id"
        End If
    End Sub

    Private Sub CargarResponsables()
        Dim db As New DatabaseMySQL()
        If db.Select($"{App.DatabaseName}tbl_personas").Where("active", "=", "1").OrderBy("codigo", "ASC").Get() Then
            TxtCodigoResponsable.DataSource = db.Data()
            TxtCodigoResponsable.DisplayMember = "codigo"
            TxtCodigoResponsable.ValueMember = "id"
        End If
    End Sub

    Private Sub CargarTiposElemento()
        CbTipoElemento.Items.Clear()
        CbTipoElemento.Items.Add("MANTA ABIERTA")
        CbTipoElemento.Items.Add("MANTA CERRADA")
        CbTipoElemento.SelectedIndex = 0
    End Sub

    Private Sub CargarNormas()
        Dim db As New DatabaseMySQL()
        If db.Select($"{App.DatabaseName}tbl_normas").OrderBy("id", "ASC").Get() Then
            TxtClase.DataSource = db.Data()
            TxtClase.DisplayMember = "clase"
            TxtClase.ValueMember = "id"
            TxtTension.DataSource = db.Data().Copy()
            TxtTension.DisplayMember = "tension"
            TxtTension.ValueMember = "id"
        End If
    End Sub

    Private Sub CargarColores()
        Dim db As New DatabaseMySQL()
        If db.Select($"{App.DatabaseName}tbl_colores").OrderBy("id", "ASC").Get() Then
            TxtColor.DataSource = db.Data()
            TxtColor.DisplayMember = "nombre"
            TxtColor.ValueMember = "id"
        End If
    End Sub

    Private Sub CargarLargos()
        Dim db As New DatabaseMySQL()
        Dim query = $"
        SELECT DISTINCT valor 
        FROM {App.DatabaseName}tbl_atributos_elemento ae
        JOIN {App.DatabaseName}tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id
        WHERE ta.nombre = 'largo' AND valor <> ''
        ORDER BY valor"

        If db.Get(query) Then
            TxtLargo.Items.Clear()
            For Each row As DataRow In db.Data().Rows
                TxtLargo.Items.Add(row("valor").ToString())
            Next

            If TxtLargo.Items.Count Then TxtLargo.SelectedIndex = 0
        End If
    End Sub

    Private Sub CargarAnchos()
        Dim db As New DatabaseMySQL()
        Dim query = $"
        SELECT DISTINCT valor 
        FROM {App.DatabaseName}tbl_atributos_elemento ae
        JOIN {App.DatabaseName}tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id
        WHERE ta.nombre = 'ancho' AND valor <> ''
        ORDER BY valor"

        If db.Get(query) Then
            TxtAncho.Items.Clear()
            For Each row As DataRow In db.Data().Rows
                TxtAncho.Items.Add(row("valor").ToString())
            Next

            If TxtAncho.Items.Count Then TxtAncho.SelectedIndex = 0
        End If
    End Sub

    Private Sub CargarSeparaciones()
        Dim db As New DatabaseMySQL()
        Dim query = $"
        SELECT DISTINCT valor 
        FROM {App.DatabaseName}tbl_atributos_elemento ae
        JOIN {App.DatabaseName}tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id
        WHERE ta.nombre = 'separacion' AND valor <> ''
        ORDER BY valor"

        If db.Get(query) Then
            TxtSeparacion.Items.Clear()
            For Each row As DataRow In db.Data().Rows
                TxtSeparacion.Items.Add(row("valor").ToString())
            Next

            If TxtSeparacion.Items.Count Then TxtSeparacion.SelectedIndex = 0
        End If
    End Sub

    Private Sub CargarFormas()
        Dim db As New DatabaseMySQL()
        Dim query = $"
        SELECT DISTINCT valor 
        FROM {App.DatabaseName}tbl_atributos_elemento ae
        JOIN {App.DatabaseName}tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id
        WHERE ta.nombre = 'forma' AND valor <> ''
        ORDER BY valor"

        If db.Get(query) Then
            TxtForma.Items.Clear()
            For Each row As DataRow In db.Data().Rows
                TxtForma.Items.Add(row("valor").ToString())
            Next

            If TxtForma.Items.Count Then TxtLargo.SelectedIndex = 0
        End If
    End Sub

    Private Sub CargarEspesores()
        Dim db As New DatabaseMySQL()
        Dim query = $"
        SELECT DISTINCT valor 
        FROM {App.DatabaseName}tbl_atributos_elemento ae
        JOIN {App.DatabaseName}tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id
        WHERE ta.nombre = 'espesor' AND valor <> ''
        ORDER BY valor"

        If db.Get(query) Then
            TxtEspesor.Items.Clear()
            For Each row As DataRow In db.Data().Rows
                TxtEspesor.Items.Add(row("valor").ToString())
            Next

            If TxtEspesor.Items.Count Then TxtEspesor.SelectedIndex = 0
        End If
    End Sub

    Private Sub CargarEstilos()
        Dim db As New DatabaseMySQL()
        Dim query = $"
        SELECT DISTINCT valor 
        FROM {App.DatabaseName}tbl_atributos_elemento ae
        JOIN {App.DatabaseName}tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id
        WHERE ta.nombre = 'estilo' AND valor <> ''
        ORDER BY valor"

        If db.Get(query) Then
            TxtEstilo.Items.Clear()
            For Each row As DataRow In db.Data().Rows
                TxtEstilo.Items.Add(row("valor").ToString())
            Next

            If TxtEstilo.Items.Count Then TxtEstilo.SelectedIndex = 0
        End If
    End Sub

    Private Sub CargarElongaciones()
        Dim db As New DatabaseMySQL()
        Dim query = $"
        SELECT DISTINCT valor 
        FROM {App.DatabaseName}tbl_atributos_elemento ae
        JOIN {App.DatabaseName}tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id
        WHERE ta.nombre = 'elongacion' AND valor <> ''
        ORDER BY valor"

        If db.Get(query) Then
            TxtElongacion.Items.Clear()
            For Each row As DataRow In db.Data().Rows
                TxtElongacion.Items.Add(row("valor").ToString())
            Next

            If TxtElongacion.Items.Count Then TxtEstilo.SelectedIndex = 0
        End If
    End Sub

    Private Sub CargarCalibres()
        Dim db As New DatabaseMySQL()
        Dim query = $"
        SELECT DISTINCT valor 
        FROM {App.DatabaseName}tbl_atributos_elemento ae
        JOIN {App.DatabaseName}tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id
        WHERE ta.nombre = 'calibre' AND valor <> ''
        ORDER BY valor"

        If db.Get(query) Then
            TxtCalibre.Items.Clear()
            For Each row As DataRow In db.Data().Rows
                TxtCalibre.Items.Add(row("valor").ToString())
            Next

            If TxtCalibre.Items.Count Then TxtEstilo.SelectedIndex = 0
        End If
    End Sub


    Private Sub CargarMarcas()
        Dim db As New DatabaseMySQL()
        If db.Select($"{App.DatabaseName}tbl_marcas").OrderBy("nombre", "ASC").Get() Then
            TxtMarca.DataSource = db.Data()
            TxtMarca.DisplayMember = "nombre"
            TxtMarca.ValueMember = "id"
        End If
    End Sub

    Private Sub CargarEstados()
        Dim db As New DatabaseMySQL()
        If db.Select($"{App.DatabaseName}tbl_estados_elemento").OrderBy("nombre", "ASC").Get() Then
            TxtEstadoEpp.DataSource = db.Data()
            TxtEstadoEpp.DisplayMember = "nombre"
            TxtEstadoEpp.ValueMember = "id"
        End If
    End Sub

    Private Sub CodigoPersonaChanged(sender As Object, e As EventArgs)
        If _cargandoDatos OrElse TxtCodigoPersona.SelectedIndex < 0 Then Exit Sub

        Dim selectedRow As DataRowView = TryCast(TxtCodigoPersona.SelectedItem, DataRowView)
        If selectedRow IsNot Nothing Then
            ' Mostrar nombre de la persona
            LbNombrePersona.Text = $"{selectedRow("nombres")} {selectedRow("apellidos")}"

            ' Establecer el mismo responsable por defecto
            If _modo = App.CrudType.Create Then
                TxtCodigoResponsable.SelectedValue = selectedRow("id")
                LbNombreResponsable.Text = LbNombrePersona.Text
            End If

            ' Generar código automático solo en modo creación
            If _modo = App.CrudType.Create Then
                GenerarCodigoEPP()
            End If
        End If
    End Sub

    Private Sub CodigoResponsableChanged(sender As Object, e As EventArgs)
        If _cargandoDatos OrElse TxtCodigoResponsable.SelectedIndex < 0 Then Exit Sub

        Dim selectedRow As DataRowView = TryCast(TxtCodigoResponsable.SelectedItem, DataRowView)
        If selectedRow IsNot Nothing Then
            LbNombreResponsable.Text = $"{selectedRow("nombres")} {selectedRow("apellidos")}"
        End If
    End Sub

    Private Sub TipoElementoChanged(sender As Object, e As EventArgs)
        If _modo = App.CrudType.Create AndAlso Not _cargandoDatos Then
            GenerarCodigoEPP()
        End If
    End Sub

    Private Sub ClaseChanged(sender As Object, e As EventArgs)
        If TxtClase.SelectedIndex < 0 Then Return

        Dim selectedRow As DataRowView = TryCast(TxtClase.SelectedItem, DataRowView)
        If selectedRow IsNot Nothing Then
            ' Actualizar la tensión correspondiente
            TxtTension.SelectedValue = selectedRow("id")
            _model.NormaId = Convert.ToInt32(selectedRow("id"))
        End If
    End Sub

    Private Sub GenerarCodigoEPP()
        If TxtCodigoPersona.SelectedIndex < 0 OrElse CbTipoElemento.SelectedIndex < 0 Then Exit Sub

        Dim selectedRow As DataRowView = TryCast(TxtCodigoPersona.SelectedItem, DataRowView)
        Dim codigoPersona = selectedRow("codigo").ToString()
        Dim tipoEPP = CbTipoElemento.SelectedIndex ' 0: MANTA, 1: COBERTOR
        Dim letra As String = If(tipoEPP = 0, "-MA", "-MC")
        Dim db As New DatabaseMySQL()
        Dim codigoBase = codigoPersona + letra

        ' Consulta para obtener el siguiente número consecutivo
        Dim query = $"
            SELECT IFNULL(MAX(
                CAST(
                    SUBSTRING(codigo, {codigoBase.Length + 1}) 
                    AS UNSIGNED
                )
            ), 0) + 1 AS next_num 
            FROM {App.DatabaseName}tbl_elementos 
            WHERE codigo LIKE '{codigoBase}%' 
            AND active = 1"

        TxtCodigoEpp.Items.Clear()
        If db.Get(query) AndAlso db.Count() > 0 Then
            Dim nextNum = Convert.ToInt32(db.Data(0)("next_num"))
            TxtCodigoEpp.Items.Add($"{codigoBase}{nextNum}")
        Else
            TxtCodigoEpp.Items.Add($"{codigoBase}1")
        End If

        TxtCodigoEpp.SelectedIndex = 0
    End Sub
#End Region

#Region "Métodos para botones New/Edit"
    Private Sub NuevoColor(sender As Object, e As EventArgs)
        Dim formAtributo As New AtributoFormView(App.CrudType.Create, EPPModel.TipoAtributo.Color, EPPModel.TipoEpp.Manta, TxtColor.Text)

        If formAtributo.ShowDialog() = DialogResult.OK Then
            ' Recargar colores desde la base de datos
            CargarColores()

            ' Seleccionar el nuevo valor si existe
            If TxtColor.Items.Cast(Of DataRowView)().Any(Function(r) r("nombre").ToString() = formAtributo.ValorAtributo) Then
                TxtColor.Text = formAtributo.ValorAtributo
            End If
        End If
    End Sub

    Private Sub NuevoLargo(sender As Object, e As EventArgs)
        Dim formAtributo As New AtributoFormView(App.CrudType.Create, EPPModel.TipoAtributo.Largo, EPPModel.TipoEpp.Manta, TxtLargo.Text)

        If formAtributo.ShowDialog() = DialogResult.OK Then
            ' Agregar el nuevo valor al combobox si no existe
            If Not TxtLargo.Items.Contains(formAtributo.ValorAtributo) Then
                TxtLargo.Items.Add(formAtributo.ValorAtributo)
            End If

            ' Seleccionar el nuevo valor
            TxtLargo.Text = formAtributo.ValorAtributo
        End If
    End Sub

    Private Sub NuevoAncho(sender As Object, e As EventArgs)
        Dim formAtributo As New AtributoFormView(App.CrudType.Create, EPPModel.TipoAtributo.Ancho, EPPModel.TipoEpp.Manta, TxtLargo.Text)

        If formAtributo.ShowDialog() = DialogResult.OK Then
            ' Agregar el nuevo valor al combobox si no existe
            If Not TxtAncho.Items.Contains(formAtributo.ValorAtributo) Then
                TxtAncho.Items.Add(formAtributo.ValorAtributo)
            End If

            ' Seleccionar el nuevo valor
            TxtAncho.Text = formAtributo.ValorAtributo
        End If
    End Sub

    Private Sub NuevaSeparacion(sender As Object, e As EventArgs)
        Dim formAtributo As New AtributoFormView(App.CrudType.Create, EPPModel.TipoAtributo.Separacion, EPPModel.TipoEpp.Manta, TxtLargo.Text)

        If formAtributo.ShowDialog() = DialogResult.OK Then
            ' Agregar el nuevo valor al combobox si no existe
            If Not TxtSeparacion.Items.Contains(formAtributo.ValorAtributo) Then
                TxtSeparacion.Items.Add(formAtributo.ValorAtributo)
            End If

            ' Seleccionar el nuevo valor
            TxtSeparacion.Text = formAtributo.ValorAtributo
        End If
    End Sub

    Private Sub NuevoForma(sender As Object, e As EventArgs)
        Dim formAtributo As New AtributoFormView(App.CrudType.Create, EPPModel.TipoAtributo.Forma, EPPModel.TipoEpp.Manta, TxtLargo.Text)

        If formAtributo.ShowDialog() = DialogResult.OK Then
            ' Agregar el nuevo valor al combobox si no existe
            If Not TxtForma.Items.Contains(formAtributo.ValorAtributo) Then
                TxtForma.Items.Add(formAtributo.ValorAtributo)
            End If
        End If
    End Sub

    Private Sub NuevoEspesor(sender As Object, e As EventArgs)
        Dim formAtributo As New AtributoFormView(App.CrudType.Create, EPPModel.TipoAtributo.Espesor, EPPModel.TipoEpp.Manta, TxtLargo.Text)

        If formAtributo.ShowDialog() = DialogResult.OK Then
            ' Agregar el nuevo valor al combobox si no existe
            If Not TxtEspesor.Items.Contains(formAtributo.ValorAtributo) Then
                TxtEspesor.Items.Add(formAtributo.ValorAtributo)
            End If
        End If
    End Sub

    Private Sub NuevoEstilo(sender As Object, e As EventArgs)
        Dim formAtributo As New AtributoFormView(App.CrudType.Create, EPPModel.TipoAtributo.Estilo, EPPModel.TipoEpp.Manta, TxtLargo.Text)

        If formAtributo.ShowDialog() = DialogResult.OK Then
            ' Agregar el nuevo valor al combobox si no existe
            If Not TxtEstilo.Items.Contains(formAtributo.ValorAtributo) Then
                TxtEstilo.Items.Add(formAtributo.ValorAtributo)
            End If
        End If
    End Sub

    Private Sub NuevoElongacion(sender As Object, e As EventArgs)
        Dim formAtributo As New AtributoFormView(App.CrudType.Create, EPPModel.TipoAtributo.Elongacion, EPPModel.TipoEpp.Manta, TxtLargo.Text)

        If formAtributo.ShowDialog() = DialogResult.OK Then
            ' Agregar el nuevo valor al combobox si no existe
            If Not TxtElongacion.Items.Contains(formAtributo.ValorAtributo) Then
                TxtElongacion.Items.Add(formAtributo.ValorAtributo)
            End If
        End If
    End Sub

    Private Sub NuevoCalibre(sender As Object, e As EventArgs)
        Dim formAtributo As New AtributoFormView(App.CrudType.Create, EPPModel.TipoAtributo.Calibre, EPPModel.TipoEpp.Manta, TxtLargo.Text)

        If formAtributo.ShowDialog() = DialogResult.OK Then
            ' Agregar el nuevo valor al combobox si no existe
            If Not TxtCalibre.Items.Contains(formAtributo.ValorAtributo) Then
                TxtCalibre.Items.Add(formAtributo.ValorAtributo)
            End If
        End If
    End Sub

    Private Sub NuevaMarca(sender As Object, e As EventArgs)
        Dim formAtributo As New AtributoFormView(App.CrudType.Create, EPPModel.TipoAtributo.Marca, EPPModel.TipoEpp.Manta, TxtColor.Text)

        If formAtributo.ShowDialog() = DialogResult.OK Then
            ' Recargar colores desde la base de datos
            CargarMarcas()

            ' Seleccionar el nuevo valor si existe
            If TxtMarca.Items.Cast(Of DataRowView)().Any(Function(r) r("nombre").ToString() = formAtributo.ValorAtributo) Then
                TxtMarca.Text = formAtributo.ValorAtributo
            End If
        End If
    End Sub

    Private Sub NuevoEstado(sender As Object, e As EventArgs)
        Dim formAtributo As New AtributoFormView(App.CrudType.Create, EPPModel.TipoAtributo.EstadoEPP, EPPModel.TipoEpp.Manta, TxtColor.Text)

        If formAtributo.ShowDialog() = DialogResult.OK Then
            ' Recargar colores desde la base de datos
            CargarEstados()

            ' Seleccionar el nuevo valor si existe
            If TxtEstadoEpp.Items.Cast(Of DataRowView)().Any(Function(r) r("nombre").ToString() = formAtributo.ValorAtributo) Then
                TxtEstadoEpp.Text = formAtributo.ValorAtributo
            End If
        End If
    End Sub
#End Region

#Region "Métodos privados - Carga de datos"
    Private Sub CargarDatosDesdeModelo()
        Try
            ' Datos básicos
            TxtCodigoEpp.Items.Add(_model.Codigo)
            TxtCodigoEpp.SelectedIndex = 0
            TxtCodigoEpp.Enabled = False

            ' Extraer código de persona del código del EPP (formato: CODIGOPERSONA-MT001)
            Dim codigoPersona = _model.Codigo.Split("-"c)(0)
            SeleccionarItem(TxtCodigoPersona, "codigo", codigoPersona)
            TxtCodigoPersona.Enabled = False

            ' Cargar responsable
            If _model.ResponsableId Then
                SeleccionarItem(TxtCodigoResponsable, "id", _model.ResponsableId.ToString())
            End If

            ' Otros datos
            TxtTipoSerial.Text = _model.TipoSerial
            TxtLote.Text = _model.Lote
            TxtFechaFabricacion.Text = _model.Fabricacion
            TxtObservaciones.Text = _model.Comentario

            ' Datos específicos
            TxtLargo.Text = _model.Largo
            TxtAncho.Text = _model.Ancho
            TxtSeparacion.Text = _model.Separacion
            TxtEspesor.Text = _model.Espesor
            TxtForma.Text = _model.Forma
            TxtEstilo.Text = _model.Estilo
            TxtElongacion.Text = _model.Elongacion
            TxtCalibre.Text = _model.Calibre

            ' Seleccionar valores en comboboxes
            If _model.NormaId Then SeleccionarItem(TxtClase, "id", _model.NormaId.ToString())
            If _model.ColorId.HasValue Then SeleccionarItem(TxtColor, "id", _model.ColorId.Value.ToString())
            If _model.MarcaId.HasValue Then SeleccionarItem(TxtMarca, "id", _model.MarcaId.Value.ToString())
            If _model.EstadoId.HasValue Then SeleccionarItem(TxtEstadoEpp, "id", _model.EstadoId.Value.ToString())

            ' Tipo de elemento (MANTA o COBERTOR)
            If _model.Codigo.Contains("-MA") Then
                CbTipoElemento.SelectedIndex = 0
            ElseIf _model.Codigo.Contains("-MC") Then
                CbTipoElemento.SelectedIndex = 1
            End If
            CbTipoElemento.Enabled = False

        Catch ex As Exception
            MostrarError("Error al cargar datos en el formulario", ex)
        End Try
    End Sub

    Private Sub SeleccionarItem(combo As ComboBox, fieldName As String, value As String)
        For i As Integer = 0 To combo.Items.Count - 1
            Dim row As DataRowView = TryCast(combo.Items(i), DataRowView)
            If row IsNot Nothing AndAlso row(fieldName).ToString() = value Then
                combo.SelectedIndex = i
                Exit For
            End If
        Next
    End Sub

    Private Sub CargarDatosAlModelo()
        ' Datos básicos
        _model.Codigo = TxtCodigoEpp.Text.Trim()
        _model.TipoSerial = TxtTipoSerial.Text.Trim()
        _model.Lote = TxtLote.Text.Trim()
        _model.Fabricacion = TxtFechaFabricacion.Text.Trim()
        _model.Comentario = TxtObservaciones.Text.Trim()

        ' Datos específicos
        _model.Largo = TxtLargo.Text.Trim()
        _model.Ancho = TxtAncho.Text.Trim()
        _model.Separacion = TxtSeparacion.Text.Trim()
        _model.Espesor = TxtEspesor.Text.Trim()
        _model.Forma = TxtForma.Text.Trim()
        _model.Estilo = TxtEstilo.Text.Trim()
        _model.Elongacion = TxtElongacion.Text.Trim()
        _model.Calibre = TxtCalibre.Text.Trim()

        ' IDs de relaciones
        If TxtCodigoPersona.SelectedValue IsNot Nothing Then
            _model.EmpresaId = ObtenerEmpresaIdDePersona(Convert.ToInt32(TxtCodigoPersona.SelectedValue))
        End If

        If TxtCodigoResponsable.SelectedValue IsNot Nothing Then
            _model.ResponsableId = Convert.ToInt32(TxtCodigoResponsable.SelectedValue)
        End If

        If TxtClase.SelectedValue IsNot Nothing Then
            _model.NormaId = Convert.ToInt32(TxtClase.SelectedValue)
        End If

        If TxtColor.SelectedValue IsNot Nothing Then
            _model.ColorId = Convert.ToInt32(TxtColor.SelectedValue)
        End If

        If TxtMarca.SelectedValue IsNot Nothing Then
            _model.MarcaId = Convert.ToInt32(TxtMarca.SelectedValue)
        End If

        If TxtEstadoEpp.SelectedValue IsNot Nothing Then
            _model.EstadoId = Convert.ToInt32(TxtEstadoEpp.SelectedValue)
        End If

        ' Tipo de elemento
        _model.TipoElementoId = EPPModel.TipoEpp.Manta 'If(CbTipoElemento.SelectedIndex = 0, 2, 3) ' Asumiendo que 2=Mantas, 3=Cobertores en la BD
    End Sub

    Private Function ObtenerEmpresaIdDePersona(personaId As Integer) As Integer
        Dim db As New DatabaseMySQL()
        If db.Select($"{App.DatabaseName}tbl_personas").Where("id", "=", personaId.ToString()).Get() AndAlso db.Count() > 0 Then
            Return Convert.ToInt32(db.Data(0)("empresa_id"))
        End If
        Return 0
    End Function
#End Region

#Region "Métodos privados - Guardado de datos"
    Private Async Sub BtnGuardar_Click(sender As Object, e As EventArgs)
        If ValidarFormulario() Then
            Await GuardarMantaAsync()
        End If
    End Sub

    Private Sub ValidarCampoDinamico(sender As Object, e As EventArgs)
        If _validando Then Return
        _validando = True

        Dim control = DirectCast(sender, Control)
        Dim nombreCampo = control.Name.Replace("Txt", "")

        Select Case nombreCampo
            Case "Color", "Largo", "Ancho", "Separacion", "Espesor"
                ValidarCampoRequerido(control, nombreCampo)
        End Select

        ActualizarEstadoBotonGuardar()
        _validando = False
    End Sub

    Private Async Function GuardarMantaAsync() As Task
        Try
            Using New WaitCursor(Me)
                CargarDatosAlModelo()

                ' Validaciones adicionales para creación
                If _modo = App.CrudType.Create Then
                    If Not Await ValidarCamposUnicosAsync() Then
                        Return
                    End If
                End If

                ' Guardar el elemento principal
                Dim resultado As Boolean = If(
                _modo = App.CrudType.Create,
                Await _model.CrearEPPAsync(),
                Await _model.ActualizarEPPAsync())

                If resultado AndAlso _model.Id > 0 Then
                    ' Guardar los atributos específicos
                    Await GuardarAtributosEspecificos(_model.Id)
                    ProcesarResultadoGuardado(True)
                Else
                    ProcesarResultadoGuardado(False)
                End If
            End Using
        Catch ex As Exception
            MostrarError("Error al guardar manta", ex)
        End Try
    End Function

    Private Async Function GuardarAtributosEspecificos(elementoId As Integer) As Task
        ' Obtener los IDs de los tipos de atributo
        Dim tipoAtributoLargo = Await ObtenerTipoAtributoId("largo")
        Dim tipoAtributoAncho = Await ObtenerTipoAtributoId("ancho")
        Dim tipoAtributoSeparacion = Await ObtenerTipoAtributoId("separacion")
        Dim tipoAtributoEspesor = Await ObtenerTipoAtributoId("espesor")
        Dim tipoAtributoForma = Await ObtenerTipoAtributoId("forma")
        Dim tipoAtributoEstilo = Await ObtenerTipoAtributoId("estilo")
        Dim tipoAtributoElongacion = Await ObtenerTipoAtributoId("elongacion")
        Dim tipoAtributoCalibre = Await ObtenerTipoAtributoId("calibre")

        ' Guardar cada atributo
        Await GuardarAtributo(elementoId, tipoAtributoLargo, TxtLargo.Text)
        Await GuardarAtributo(elementoId, tipoAtributoAncho, TxtAncho.Text)
        Await GuardarAtributo(elementoId, tipoAtributoSeparacion, TxtSeparacion.Text)
        Await GuardarAtributo(elementoId, tipoAtributoEspesor, TxtEspesor.Text)
        Await GuardarAtributo(elementoId, tipoAtributoForma, TxtForma.Text)
        Await GuardarAtributo(elementoId, tipoAtributoEstilo, TxtEstilo.Text)
        Await GuardarAtributo(elementoId, tipoAtributoElongacion, TxtElongacion.Text)
        Await GuardarAtributo(elementoId, tipoAtributoCalibre, TxtCalibre.Text)
    End Function

    Private Async Function ObtenerTipoAtributoId(nombreAtributo As String) As Task(Of Integer)
        Dim db As New DatabaseMySQL()
        Dim query = $"SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = '{nombreAtributo}'"

        If db.Get(query) AndAlso db.Count() > 0 Then
            Return Convert.ToInt32(db.Data(0)("id"))
        End If

        ' Si no existe, crear el tipo de atributo (asumiendo que el tipo de elemento para mantas es 2)
        Dim insertQuery = $"INSERT INTO {App.DatabaseName}tbl_tipos_atributo (tipo_elemento_id, nombre, descripcion, tipo_dato) VALUES (2, '{nombreAtributo}', 'Atributo para mantas', 'numero')"
        If db.Get(insertQuery) Then
            Return db.GetLastInsertId()
        End If

        Return 0
    End Function

    Private Async Function GuardarAtributo(elementoId As Integer, tipoAtributoId As Integer, valor As String) As Task
        If tipoAtributoId = 0 OrElse String.IsNullOrEmpty(valor) Then Return

        Dim db As New DatabaseMySQL()

        ' Primero verificar si ya existe
        Dim checkQuery = $"SELECT id FROM {App.DatabaseName}tbl_atributos_elemento WHERE elemento_id = {elementoId} AND atributo_tipo_id = {tipoAtributoId}"

        If db.Get(checkQuery) AndAlso db.Count() > 0 Then
            ' Actualizar
            Dim updateQuery = $"UPDATE {App.DatabaseName}tbl_atributos_elemento SET valor = '{valor}' WHERE id = {db.Data(0)("id")}"
            Await Task.Run(Sub() db.Get(updateQuery))
        Else
            ' Insertar
            Dim insertQuery = $"INSERT INTO {App.DatabaseName}tbl_atributos_elemento (elemento_id, atributo_tipo_id, valor) VALUES ({elementoId}, {tipoAtributoId}, '{valor}')"
            Await Task.Run(Sub() db.Get(insertQuery))
        End If
    End Function

    Private Async Function ValidarCamposUnicosAsync() As Task(Of Boolean)
        If Await _model.VerificarExistenciaAsync("codigo", _model.Codigo) Then
            MostrarErrorEnControl(LbCodigoError, "El código ya existe")
            TxtCodigoEpp.Focus()
            TxtCodigoEpp.BackColor = Color.LightPink
            ActualizarEstadoBotonGuardar()
            Return False
        End If
        Return True
    End Function

    Private Sub ProcesarResultadoGuardado(resultado As Boolean)
        If resultado Then
            MessageBox.Show("Manta guardada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            DialogResult = DialogResult.OK
            Close()
        Else
            MessageBox.Show("No se pudo guardar la manta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
#End Region

#Region "Métodos privados - Validación"
    Private Function ValidarFormulario() As Boolean
        _validacion.Clear()
        OcultarTodosLosMensajesError()

        ' Validar campos requeridos
        For Each campo In _camposRequeridos
            Dim nombreCampo = campo.Name.Replace("Txt", "").Replace("Cb", "")
            ValidarCampoRequerido(campo, nombreCampo)
        Next

        ' Mostrar errores si existen
        If _validacion.Count > 0 Then
            MostrarErroresValidacion()
            ActualizarEstadoBotonGuardar()
            Return False
        End If

        Return True
    End Function

    Private Sub ValidarCampoRequerido(control As Control, nombreCampo As String)
        Dim errorControl As Label = ObtenerControlError(control)
        Dim valor As String = String.Empty

        If TypeOf control Is ComboBox Then
            valor = DirectCast(control, ComboBox).Text
        ElseIf TypeOf control Is TextBox Then
            valor = DirectCast(control, TextBox).Text
        End If

        If String.IsNullOrWhiteSpace(valor) Then
            _validacion(nombreCampo) = $"El campo {nombreCampo} es requerido"
            MostrarErrorEnControl(errorControl, _validacion(nombreCampo))
            control.BackColor = Color.LightPink
        Else
            OcultarErrorEnControl(errorControl)
            control.BackColor = SystemColors.Window
        End If
    End Sub

    Private Sub MostrarErroresValidacion()
        Dim mensaje = String.Join(Environment.NewLine, _validacion.Values)
        MessageBox.Show("Errores de validación: " + mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)

        ' Enfocar el primer campo con error
        Dim primerControl = Controls.OfType(Of Control)().FirstOrDefault(Function(c) c.BackColor = Color.LightPink)
        primerControl?.Focus()
    End Sub

    Private Function ObtenerControlError(control As Control) As Label
        Select Case control.Name
            Case "TxtCodigoEpp" : Return LbCodigoError
            Case "TxtCodigoPersona" : Return LbPersonaError
            Case "TxtCodigoResponsable" : Return LbResponsableError
            Case "TxtClase" : Return LbClaseError
            Case "TxtColor" : Return LbColorError
            Case "TxtLargo" : Return LbLargoError
            Case "TxtAncho" : Return LbAnchoError
            Case Else : Return Nothing
        End Select
    End Function

    Private Sub MostrarErrorEnControl(control As Label, mensaje As String)
        If control IsNot Nothing Then
            control.Text = mensaje
            control.Visible = True
            control.ForeColor = Color.Red
        End If
    End Sub

    Private Sub OcultarErrorEnControl(control As Label)
        If control IsNot Nothing Then
            control.Text = ""
            control.Visible = False
        End If
    End Sub

    Private Sub OcultarTodosLosMensajesError()
        LbCodigoError.Visible = False
        LbPersonaError.Visible = False
        LbResponsableError.Visible = False
        LbClaseError.Visible = False
        LbColorError.Visible = False
        LbLargoError.Visible = False
        LbAnchoError.Visible = False
    End Sub
#End Region

#Region "Métodos privados - Estado del botón Guardar"
    Private Sub ActualizarEstadoBotonGuardar()
        ' Verificar campos requeridos
        Dim camposCompletos As Boolean = True
        For Each campo In _camposRequeridos
            Dim valor As String = String.Empty
            If TypeOf campo Is ComboBox Then
                valor = DirectCast(campo, ComboBox).Text
            ElseIf TypeOf campo Is TextBox Then
                valor = DirectCast(campo, TextBox).Text
            End If
            If String.IsNullOrWhiteSpace(valor) Then
                camposCompletos = False
                Exit For
            End If
        Next

        ' Verificar si hay errores de validación
        Dim hayErrores As Boolean = _validacion.Count > 0

        ' Actualizar estado del botón
        BtnGuardar.Enabled = camposCompletos AndAlso Not hayErrores
    End Sub
#End Region

#Region "Métodos privados - Utilidades"
    Private Sub MostrarError(mensaje As String, ex As Exception)
        Dim mensajeCompleto = If(ex Is Nothing, mensaje, $"{mensaje}: {ex.Message}")
        MessageBox.Show(mensajeCompleto, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    ' Clase helper para el cursor de espera
    Private Class WaitCursor
        Implements IDisposable

        Private ReadOnly _previousCursor As Cursor
        Private ReadOnly _form As Form

        Public Sub New(form As Form)
            _form = form
            _previousCursor = _form.Cursor
            _form.Cursor = Cursors.WaitCursor
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            _form.Cursor = _previousCursor
        End Sub
    End Class
#End Region
End Class