<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MantasFormView
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MantasFormView))
        Me.LbObservaciones = New System.Windows.Forms.Label()
        Me.LbEstado = New System.Windows.Forms.Label()
        Me.LbFechaFabricacion = New System.Windows.Forms.Label()
        Me.TxtEstadoEpp = New System.Windows.Forms.ComboBox()
        Me.LbLote = New System.Windows.Forms.Label()
        Me.LbTension = New System.Windows.Forms.Label()
        Me.LbNorma = New System.Windows.Forms.Label()
        Me.LbMarca = New System.Windows.Forms.Label()
        Me.TxtFechaFabricacion = New System.Windows.Forms.ComboBox()
        Me.TxtLote = New System.Windows.Forms.ComboBox()
        Me.TxtTension = New System.Windows.Forms.ComboBox()
        Me.ComboBox13 = New System.Windows.Forms.ComboBox()
        Me.LbSeparacion = New System.Windows.Forms.Label()
        Me.LbLongitud = New System.Windows.Forms.Label()
        Me.LbTalla = New System.Windows.Forms.Label()
        Me.LbColor = New System.Windows.Forms.Label()
        Me.LbClase = New System.Windows.Forms.Label()
        Me.TxtMarca = New System.Windows.Forms.ComboBox()
        Me.TxtSeparacion = New System.Windows.Forms.ComboBox()
        Me.TxtAncho = New System.Windows.Forms.ComboBox()
        Me.TxtLargo = New System.Windows.Forms.ComboBox()
        Me.TxtColor = New System.Windows.Forms.ComboBox()
        Me.LbCodigoPersona = New System.Windows.Forms.Label()
        Me.LbTipoElemento = New System.Windows.Forms.Label()
        Me.TxtCodigoEpp = New System.Windows.Forms.ComboBox()
        Me.TxtClase = New System.Windows.Forms.ComboBox()
        Me.TxtCodigoPersona = New System.Windows.Forms.ComboBox()
        Me.CbTipoElemento = New System.Windows.Forms.ComboBox()
        Me.LbCodigo = New System.Windows.Forms.Label()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.TxtObservaciones = New System.Windows.Forms.RichTextBox()
        Me.LbNombrePersona = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.BtnNewSeparacion = New System.Windows.Forms.Button()
        Me.BtnTipoElemento = New System.Windows.Forms.Button()
        Me.BtnNewColor = New System.Windows.Forms.Button()
        Me.BtnNewAncho = New System.Windows.Forms.Button()
        Me.BtnNewLargo = New System.Windows.Forms.Button()
        Me.Notify = New System.Windows.Forms.TableLayoutPanel()
        Me.LbMessage = New System.Windows.Forms.Label()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel()
        Me.BtnNewEstado = New System.Windows.Forms.Button()
        Me.BtnNewMarca = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.LbTitle1 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel5 = New System.Windows.Forms.TableLayoutPanel()
        Me.LbResponsable = New System.Windows.Forms.Label()
        Me.TxtCodigoResponsable = New System.Windows.Forms.ComboBox()
        Me.LbNombreResponsable = New System.Windows.Forms.Label()
        Me.TableLayoutPanel6 = New System.Windows.Forms.TableLayoutPanel()
        Me.LbTipoSerial = New System.Windows.Forms.Label()
        Me.TxtTipoSerial = New System.Windows.Forms.ComboBox()
        Me.TableLayoutPanel7 = New System.Windows.Forms.TableLayoutPanel()
        Me.BtnNewCalibre = New System.Windows.Forms.Button()
        Me.BtnNewElongacion = New System.Windows.Forms.Button()
        Me.BtnNewEstilo = New System.Windows.Forms.Button()
        Me.BtnNewEspesor = New System.Windows.Forms.Button()
        Me.LbEspesor = New System.Windows.Forms.Label()
        Me.LbEstilo = New System.Windows.Forms.Label()
        Me.LbElongacion = New System.Windows.Forms.Label()
        Me.LbCalibre = New System.Windows.Forms.Label()
        Me.TxtForma = New System.Windows.Forms.ComboBox()
        Me.LbForma = New System.Windows.Forms.Label()
        Me.BtnNewForma = New System.Windows.Forms.Button()
        Me.TxtEspesor = New System.Windows.Forms.ComboBox()
        Me.TxtEstilo = New System.Windows.Forms.ComboBox()
        Me.TxtElongacion = New System.Windows.Forms.ComboBox()
        Me.TxtCalibre = New System.Windows.Forms.ComboBox()
        Me.LbAnchoError = New System.Windows.Forms.Label()
        Me.LbLargoError = New System.Windows.Forms.Label()
        Me.LbColorError = New System.Windows.Forms.Label()
        Me.LbClaseError = New System.Windows.Forms.Label()
        Me.LbResponsableError = New System.Windows.Forms.Label()
        Me.LbPersonaError = New System.Windows.Forms.Label()
        Me.LbCodigoError = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.Notify.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.TableLayoutPanel4.SuspendLayout()
        Me.TableLayoutPanel5.SuspendLayout()
        Me.TableLayoutPanel6.SuspendLayout()
        Me.TableLayoutPanel7.SuspendLayout()
        Me.SuspendLayout()
        '
        'LbObservaciones
        '
        Me.LbObservaciones.AutoSize = True
        Me.LbObservaciones.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbObservaciones.Location = New System.Drawing.Point(3, 0)
        Me.LbObservaciones.Name = "LbObservaciones"
        Me.LbObservaciones.Size = New System.Drawing.Size(98, 19)
        Me.LbObservaciones.TabIndex = 1
        Me.LbObservaciones.Text = "Observaciones"
        '
        'LbEstado
        '
        Me.LbEstado.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbEstado.AutoSize = True
        Me.LbEstado.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbEstado.Location = New System.Drawing.Point(3, 145)
        Me.LbEstado.Name = "LbEstado"
        Me.LbEstado.Size = New System.Drawing.Size(50, 19)
        Me.LbEstado.TabIndex = 13
        Me.LbEstado.Text = "Estado"
        '
        'LbFechaFabricacion
        '
        Me.LbFechaFabricacion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbFechaFabricacion.AutoSize = True
        Me.LbFechaFabricacion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbFechaFabricacion.Location = New System.Drawing.Point(3, 109)
        Me.LbFechaFabricacion.Name = "LbFechaFabricacion"
        Me.LbFechaFabricacion.Size = New System.Drawing.Size(113, 19)
        Me.LbFechaFabricacion.TabIndex = 10
        Me.LbFechaFabricacion.Text = "Fecha fabricación"
        '
        'TxtEstadoEpp
        '
        Me.TxtEstadoEpp.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtEstadoEpp.BackColor = System.Drawing.SystemColors.Window
        Me.TxtEstadoEpp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtEstadoEpp.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtEstadoEpp.FormattingEnabled = True
        Me.TxtEstadoEpp.Location = New System.Drawing.Point(127, 142)
        Me.TxtEstadoEpp.Name = "TxtEstadoEpp"
        Me.TxtEstadoEpp.Size = New System.Drawing.Size(168, 25)
        Me.TxtEstadoEpp.TabIndex = 14
        '
        'LbLote
        '
        Me.LbLote.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbLote.AutoSize = True
        Me.LbLote.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbLote.Location = New System.Drawing.Point(3, 75)
        Me.LbLote.Name = "LbLote"
        Me.LbLote.Size = New System.Drawing.Size(36, 19)
        Me.LbLote.TabIndex = 7
        Me.LbLote.Text = "Lote"
        '
        'LbTension
        '
        Me.LbTension.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbTension.AutoSize = True
        Me.LbTension.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbTension.Location = New System.Drawing.Point(3, 260)
        Me.LbTension.Name = "LbTension"
        Me.LbTension.Size = New System.Drawing.Size(83, 19)
        Me.LbTension.TabIndex = 19
        Me.LbTension.Text = "Tensión [kV]"
        '
        'LbNorma
        '
        Me.LbNorma.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbNorma.AutoSize = True
        Me.LbNorma.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbNorma.Location = New System.Drawing.Point(3, 41)
        Me.LbNorma.Name = "LbNorma"
        Me.LbNorma.Size = New System.Drawing.Size(51, 19)
        Me.LbNorma.TabIndex = 4
        Me.LbNorma.Text = "Norma"
        Me.LbNorma.Visible = False
        '
        'LbMarca
        '
        Me.LbMarca.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbMarca.AutoSize = True
        Me.LbMarca.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbMarca.Location = New System.Drawing.Point(3, 7)
        Me.LbMarca.Name = "LbMarca"
        Me.LbMarca.Size = New System.Drawing.Size(47, 19)
        Me.LbMarca.TabIndex = 1
        Me.LbMarca.Text = "Marca"
        '
        'TxtFechaFabricacion
        '
        Me.TxtFechaFabricacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtFechaFabricacion.BackColor = System.Drawing.SystemColors.Window
        Me.TxtFechaFabricacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.TxtFechaFabricacion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtFechaFabricacion.FormattingEnabled = True
        Me.TxtFechaFabricacion.Location = New System.Drawing.Point(127, 105)
        Me.TxtFechaFabricacion.Name = "TxtFechaFabricacion"
        Me.TxtFechaFabricacion.Size = New System.Drawing.Size(168, 28)
        Me.TxtFechaFabricacion.TabIndex = 11
        '
        'TxtLote
        '
        Me.TxtLote.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtLote.BackColor = System.Drawing.SystemColors.Window
        Me.TxtLote.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.TxtLote.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtLote.FormattingEnabled = True
        Me.TxtLote.Location = New System.Drawing.Point(127, 71)
        Me.TxtLote.Name = "TxtLote"
        Me.TxtLote.Size = New System.Drawing.Size(168, 28)
        Me.TxtLote.TabIndex = 8
        '
        'TxtTension
        '
        Me.TxtTension.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtTension.BackColor = System.Drawing.SystemColors.Window
        Me.TxtTension.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtTension.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtTension.FormattingEnabled = True
        Me.TxtTension.Location = New System.Drawing.Point(120, 259)
        Me.TxtTension.Name = "TxtTension"
        Me.TxtTension.Size = New System.Drawing.Size(118, 25)
        Me.TxtTension.TabIndex = 20
        '
        'ComboBox13
        '
        Me.ComboBox13.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboBox13.BackColor = System.Drawing.SystemColors.Window
        Me.ComboBox13.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox13.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ComboBox13.FormattingEnabled = True
        Me.ComboBox13.Location = New System.Drawing.Point(127, 38)
        Me.ComboBox13.Name = "ComboBox13"
        Me.ComboBox13.Size = New System.Drawing.Size(168, 25)
        Me.ComboBox13.TabIndex = 5
        Me.ComboBox13.Visible = False
        '
        'LbSeparacion
        '
        Me.LbSeparacion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbSeparacion.AutoSize = True
        Me.LbSeparacion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbSeparacion.Location = New System.Drawing.Point(3, 224)
        Me.LbSeparacion.Name = "LbSeparacion"
        Me.LbSeparacion.Size = New System.Drawing.Size(111, 19)
        Me.LbSeparacion.TabIndex = 16
        Me.LbSeparacion.Text = "Separación [mm]"
        '
        'LbLongitud
        '
        Me.LbLongitud.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbLongitud.AutoSize = True
        Me.LbLongitud.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbLongitud.Location = New System.Drawing.Point(3, 188)
        Me.LbLongitud.Name = "LbLongitud"
        Me.LbLongitud.Size = New System.Drawing.Size(84, 19)
        Me.LbLongitud.TabIndex = 13
        Me.LbLongitud.Text = "Ancho [mm]"
        '
        'LbTalla
        '
        Me.LbTalla.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbTalla.AutoSize = True
        Me.LbTalla.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbTalla.Location = New System.Drawing.Point(3, 152)
        Me.LbTalla.Name = "LbTalla"
        Me.LbTalla.Size = New System.Drawing.Size(80, 19)
        Me.LbTalla.TabIndex = 9
        Me.LbTalla.Text = "Largo [mm]"
        '
        'LbColor
        '
        Me.LbColor.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbColor.AutoSize = True
        Me.LbColor.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbColor.Location = New System.Drawing.Point(3, 116)
        Me.LbColor.Name = "LbColor"
        Me.LbColor.Size = New System.Drawing.Size(42, 19)
        Me.LbColor.TabIndex = 10
        Me.LbColor.Text = "Color"
        '
        'LbClase
        '
        Me.LbClase.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbClase.AutoSize = True
        Me.LbClase.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbClase.Location = New System.Drawing.Point(3, 80)
        Me.LbClase.Name = "LbClase"
        Me.LbClase.Size = New System.Drawing.Size(41, 19)
        Me.LbClase.TabIndex = 7
        Me.LbClase.Text = "Clase"
        '
        'TxtMarca
        '
        Me.TxtMarca.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtMarca.BackColor = System.Drawing.SystemColors.Window
        Me.TxtMarca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtMarca.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtMarca.FormattingEnabled = True
        Me.TxtMarca.Location = New System.Drawing.Point(127, 4)
        Me.TxtMarca.Name = "TxtMarca"
        Me.TxtMarca.Size = New System.Drawing.Size(168, 25)
        Me.TxtMarca.TabIndex = 2
        '
        'TxtSeparacion
        '
        Me.TxtSeparacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtSeparacion.BackColor = System.Drawing.SystemColors.Window
        Me.TxtSeparacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtSeparacion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtSeparacion.FormattingEnabled = True
        Me.TxtSeparacion.Location = New System.Drawing.Point(120, 221)
        Me.TxtSeparacion.Name = "TxtSeparacion"
        Me.TxtSeparacion.Size = New System.Drawing.Size(118, 25)
        Me.TxtSeparacion.TabIndex = 17
        '
        'TxtAncho
        '
        Me.TxtAncho.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtAncho.BackColor = System.Drawing.SystemColors.Window
        Me.TxtAncho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtAncho.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtAncho.FormattingEnabled = True
        Me.TxtAncho.Location = New System.Drawing.Point(120, 185)
        Me.TxtAncho.Name = "TxtAncho"
        Me.TxtAncho.Size = New System.Drawing.Size(118, 25)
        Me.TxtAncho.TabIndex = 14
        '
        'TxtLargo
        '
        Me.TxtLargo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtLargo.BackColor = System.Drawing.SystemColors.Window
        Me.TxtLargo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtLargo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtLargo.FormattingEnabled = True
        Me.TxtLargo.Location = New System.Drawing.Point(120, 149)
        Me.TxtLargo.Name = "TxtLargo"
        Me.TxtLargo.Size = New System.Drawing.Size(118, 25)
        Me.TxtLargo.TabIndex = 11
        '
        'TxtColor
        '
        Me.TxtColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtColor.BackColor = System.Drawing.SystemColors.Window
        Me.TxtColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtColor.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtColor.FormattingEnabled = True
        Me.TxtColor.Location = New System.Drawing.Point(120, 113)
        Me.TxtColor.Name = "TxtColor"
        Me.TxtColor.Size = New System.Drawing.Size(118, 25)
        Me.TxtColor.TabIndex = 8
        '
        'LbCodigoPersona
        '
        Me.LbCodigoPersona.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbCodigoPersona.AutoSize = True
        Me.LbCodigoPersona.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbCodigoPersona.Location = New System.Drawing.Point(3, 8)
        Me.LbCodigoPersona.Name = "LbCodigoPersona"
        Me.LbCodigoPersona.Size = New System.Drawing.Size(105, 19)
        Me.LbCodigoPersona.TabIndex = 1
        Me.LbCodigoPersona.Text = "Código Persona"
        '
        'LbTipoElemento
        '
        Me.LbTipoElemento.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbTipoElemento.AutoSize = True
        Me.LbTipoElemento.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbTipoElemento.Location = New System.Drawing.Point(3, 8)
        Me.LbTipoElemento.Name = "LbTipoElemento"
        Me.LbTipoElemento.Size = New System.Drawing.Size(66, 19)
        Me.LbTipoElemento.TabIndex = 1
        Me.LbTipoElemento.Text = "Elemento"
        '
        'TxtCodigoEpp
        '
        Me.TxtCodigoEpp.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCodigoEpp.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCodigoEpp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtCodigoEpp.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCodigoEpp.FormattingEnabled = True
        Me.TxtCodigoEpp.Location = New System.Drawing.Point(120, 43)
        Me.TxtCodigoEpp.Name = "TxtCodigoEpp"
        Me.TxtCodigoEpp.Size = New System.Drawing.Size(118, 25)
        Me.TxtCodigoEpp.TabIndex = 5
        '
        'TxtClase
        '
        Me.TxtClase.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtClase.BackColor = System.Drawing.SystemColors.Window
        Me.TxtClase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtClase.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtClase.FormattingEnabled = True
        Me.TxtClase.Location = New System.Drawing.Point(120, 77)
        Me.TxtClase.Name = "TxtClase"
        Me.TxtClase.Size = New System.Drawing.Size(118, 25)
        Me.TxtClase.TabIndex = 8
        '
        'TxtCodigoPersona
        '
        Me.TxtCodigoPersona.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCodigoPersona.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCodigoPersona.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtCodigoPersona.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCodigoPersona.FormattingEnabled = True
        Me.TxtCodigoPersona.Location = New System.Drawing.Point(123, 5)
        Me.TxtCodigoPersona.Name = "TxtCodigoPersona"
        Me.TxtCodigoPersona.Size = New System.Drawing.Size(234, 25)
        Me.TxtCodigoPersona.TabIndex = 2
        '
        'CbTipoElemento
        '
        Me.CbTipoElemento.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CbTipoElemento.BackColor = System.Drawing.SystemColors.Window
        Me.CbTipoElemento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbTipoElemento.Enabled = False
        Me.CbTipoElemento.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CbTipoElemento.FormattingEnabled = True
        Me.CbTipoElemento.Items.AddRange(New Object() {"MANTA"})
        Me.CbTipoElemento.Location = New System.Drawing.Point(120, 7)
        Me.CbTipoElemento.Name = "CbTipoElemento"
        Me.CbTipoElemento.Size = New System.Drawing.Size(118, 25)
        Me.CbTipoElemento.TabIndex = 2
        '
        'LbCodigo
        '
        Me.LbCodigo.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbCodigo.AutoSize = True
        Me.LbCodigo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbCodigo.Location = New System.Drawing.Point(3, 44)
        Me.LbCodigo.Name = "LbCodigo"
        Me.LbCodigo.Size = New System.Drawing.Size(53, 19)
        Me.LbCodigo.TabIndex = 4
        Me.LbCodigo.Text = "Código"
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnGuardar.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnGuardar.ForeColor = System.Drawing.Color.White
        Me.BtnGuardar.Location = New System.Drawing.Point(660, 630)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(100, 35)
        Me.BtnGuardar.TabIndex = 11
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = False
        '
        'TxtObservaciones
        '
        Me.TxtObservaciones.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtObservaciones.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TxtObservaciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtObservaciones.Location = New System.Drawing.Point(126, 3)
        Me.TxtObservaciones.MaxLength = 512
        Me.TxtObservaciones.Name = "TxtObservaciones"
        Me.TxtObservaciones.Size = New System.Drawing.Size(231, 97)
        Me.TxtObservaciones.TabIndex = 2
        Me.TxtObservaciones.Text = ""
        '
        'LbNombrePersona
        '
        Me.LbNombrePersona.AutoSize = True
        Me.LbNombrePersona.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Italic)
        Me.LbNombrePersona.ForeColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.LbNombrePersona.Location = New System.Drawing.Point(133, 107)
        Me.LbNombrePersona.Name = "LbNombrePersona"
        Me.LbNombrePersona.Size = New System.Drawing.Size(65, 13)
        Me.LbNombrePersona.TabIndex = 4
        Me.LbNombrePersona.Text = "Info Persona"
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66.66666!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.LbCodigoPersona, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtCodigoPersona, 1, 0)
        Me.TableLayoutPanel1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(18, 70)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(360, 36)
        Me.TableLayoutPanel1.TabIndex = 3
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 3
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.36066!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 51.63934!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.BtnNewSeparacion, 2, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnTipoElemento, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnNewColor, 2, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnNewAncho, 2, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnNewLargo, 2, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.LbLongitud, 0, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.LbTipoElemento, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LbCodigo, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.LbClase, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LbColor, 0, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LbTalla, 0, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtSeparacion, 1, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.CbTipoElemento, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtAncho, 1, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtCodigoEpp, 1, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtLargo, 1, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtClase, 1, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtColor, 1, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LbSeparacion, 0, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.LbTension, 0, 7)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtTension, 1, 7)
        Me.TableLayoutPanel2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(18, 258)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 8
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(360, 288)
        Me.TableLayoutPanel2.TabIndex = 8
        '
        'BtnNewSeparacion
        '
        Me.BtnNewSeparacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewSeparacion.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewSeparacion.Location = New System.Drawing.Point(244, 221)
        Me.BtnNewSeparacion.Name = "BtnNewSeparacion"
        Me.BtnNewSeparacion.Size = New System.Drawing.Size(113, 25)
        Me.BtnNewSeparacion.TabIndex = 16
        Me.BtnNewSeparacion.Text = "Nuevo"
        Me.BtnNewSeparacion.UseVisualStyleBackColor = True
        '
        'BtnTipoElemento
        '
        Me.BtnTipoElemento.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnTipoElemento.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnTipoElemento.Location = New System.Drawing.Point(244, 5)
        Me.BtnTipoElemento.Name = "BtnTipoElemento"
        Me.BtnTipoElemento.Size = New System.Drawing.Size(113, 25)
        Me.BtnTipoElemento.TabIndex = 3
        Me.BtnTipoElemento.Text = "Nuevo"
        Me.BtnTipoElemento.UseVisualStyleBackColor = True
        Me.BtnTipoElemento.Visible = False
        '
        'BtnNewColor
        '
        Me.BtnNewColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewColor.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewColor.Location = New System.Drawing.Point(244, 113)
        Me.BtnNewColor.Name = "BtnNewColor"
        Me.BtnNewColor.Size = New System.Drawing.Size(113, 25)
        Me.BtnNewColor.TabIndex = 13
        Me.BtnNewColor.Text = "Nuevo"
        Me.BtnNewColor.UseVisualStyleBackColor = True
        '
        'BtnNewAncho
        '
        Me.BtnNewAncho.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewAncho.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewAncho.Location = New System.Drawing.Point(244, 185)
        Me.BtnNewAncho.Name = "BtnNewAncho"
        Me.BtnNewAncho.Size = New System.Drawing.Size(113, 25)
        Me.BtnNewAncho.TabIndex = 15
        Me.BtnNewAncho.Text = "Nuevo"
        Me.BtnNewAncho.UseVisualStyleBackColor = True
        '
        'BtnNewLargo
        '
        Me.BtnNewLargo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewLargo.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewLargo.Location = New System.Drawing.Point(244, 149)
        Me.BtnNewLargo.Name = "BtnNewLargo"
        Me.BtnNewLargo.Size = New System.Drawing.Size(113, 25)
        Me.BtnNewLargo.TabIndex = 12
        Me.BtnNewLargo.Text = "Nuevo"
        Me.BtnNewLargo.UseVisualStyleBackColor = True
        '
        'Notify
        '
        Me.Notify.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.Notify.ColumnCount = 1
        Me.Notify.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.Notify.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.Notify.Controls.Add(Me.LbMessage, 0, 0)
        Me.Notify.Dock = System.Windows.Forms.DockStyle.Top
        Me.Notify.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Notify.ForeColor = System.Drawing.Color.Transparent
        Me.Notify.Location = New System.Drawing.Point(0, 0)
        Me.Notify.Name = "Notify"
        Me.Notify.RowCount = 1
        Me.Notify.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.Notify.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.Notify.Size = New System.Drawing.Size(772, 22)
        Me.Notify.TabIndex = 1
        Me.Notify.Visible = False
        '
        'LbMessage
        '
        Me.LbMessage.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbMessage.AutoSize = True
        Me.LbMessage.BackColor = System.Drawing.Color.Transparent
        Me.LbMessage.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LbMessage.ForeColor = System.Drawing.Color.DarkGreen
        Me.LbMessage.Location = New System.Drawing.Point(3, 1)
        Me.LbMessage.Name = "LbMessage"
        Me.LbMessage.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.LbMessage.Size = New System.Drawing.Size(148, 19)
        Me.LbMessage.TabIndex = 1
        Me.LbMessage.Text = "Mensajes de eventos"
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 2
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.44444!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.55556!))
        Me.TableLayoutPanel3.Controls.Add(Me.LbObservaciones, 0, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.TxtObservaciones, 1, 0)
        Me.TableLayoutPanel3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(400, 443)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 1
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(360, 103)
        Me.TableLayoutPanel3.TabIndex = 10
        '
        'TableLayoutPanel4
        '
        Me.TableLayoutPanel4.ColumnCount = 3
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.61074!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.38926!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62.0!))
        Me.TableLayoutPanel4.Controls.Add(Me.BtnNewEstado, 2, 4)
        Me.TableLayoutPanel4.Controls.Add(Me.LbNorma, 0, 1)
        Me.TableLayoutPanel4.Controls.Add(Me.LbLote, 0, 2)
        Me.TableLayoutPanel4.Controls.Add(Me.LbFechaFabricacion, 0, 3)
        Me.TableLayoutPanel4.Controls.Add(Me.LbEstado, 0, 4)
        Me.TableLayoutPanel4.Controls.Add(Me.TxtEstadoEpp, 1, 4)
        Me.TableLayoutPanel4.Controls.Add(Me.TxtLote, 1, 2)
        Me.TableLayoutPanel4.Controls.Add(Me.ComboBox13, 1, 1)
        Me.TableLayoutPanel4.Controls.Add(Me.TxtMarca, 1, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.TxtFechaFabricacion, 1, 3)
        Me.TableLayoutPanel4.Controls.Add(Me.LbMarca, 0, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.BtnNewMarca, 2, 0)
        Me.TableLayoutPanel4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(400, 258)
        Me.TableLayoutPanel4.Name = "TableLayoutPanel4"
        Me.TableLayoutPanel4.RowCount = 5
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel4.Size = New System.Drawing.Size(360, 174)
        Me.TableLayoutPanel4.TabIndex = 9
        '
        'BtnNewEstado
        '
        Me.BtnNewEstado.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewEstado.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewEstado.Location = New System.Drawing.Point(301, 142)
        Me.BtnNewEstado.Name = "BtnNewEstado"
        Me.BtnNewEstado.Size = New System.Drawing.Size(56, 25)
        Me.BtnNewEstado.TabIndex = 13
        Me.BtnNewEstado.Text = "Nuevo"
        Me.BtnNewEstado.UseVisualStyleBackColor = True
        '
        'BtnNewMarca
        '
        Me.BtnNewMarca.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewMarca.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewMarca.Location = New System.Drawing.Point(301, 4)
        Me.BtnNewMarca.Name = "BtnNewMarca"
        Me.BtnNewMarca.Size = New System.Drawing.Size(56, 25)
        Me.BtnNewMarca.TabIndex = 3
        Me.BtnNewMarca.Text = "Nuevo"
        Me.BtnNewMarca.UseVisualStyleBackColor = True
        '
        'Timer1
        '
        Me.Timer1.Interval = 5
        '
        'LbTitle1
        '
        Me.LbTitle1.AutoSize = True
        Me.LbTitle1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LbTitle1.Location = New System.Drawing.Point(15, 30)
        Me.LbTitle1.Name = "LbTitle1"
        Me.LbTitle1.Size = New System.Drawing.Size(124, 19)
        Me.LbTitle1.TabIndex = 2
        Me.LbTitle1.Text = "Ingreso de Mantas"
        '
        'TableLayoutPanel5
        '
        Me.TableLayoutPanel5.ColumnCount = 2
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.05556!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66.94444!))
        Me.TableLayoutPanel5.Controls.Add(Me.LbResponsable, 0, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.TxtCodigoResponsable, 1, 0)
        Me.TableLayoutPanel5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel5.Location = New System.Drawing.Point(18, 140)
        Me.TableLayoutPanel5.Name = "TableLayoutPanel5"
        Me.TableLayoutPanel5.RowCount = 1
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel5.Size = New System.Drawing.Size(360, 36)
        Me.TableLayoutPanel5.TabIndex = 5
        '
        'LbResponsable
        '
        Me.LbResponsable.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbResponsable.AutoSize = True
        Me.LbResponsable.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbResponsable.Location = New System.Drawing.Point(3, 8)
        Me.LbResponsable.Name = "LbResponsable"
        Me.LbResponsable.Size = New System.Drawing.Size(85, 19)
        Me.LbResponsable.TabIndex = 1
        Me.LbResponsable.Text = "Responsable"
        '
        'TxtCodigoResponsable
        '
        Me.TxtCodigoResponsable.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCodigoResponsable.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCodigoResponsable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtCodigoResponsable.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCodigoResponsable.FormattingEnabled = True
        Me.TxtCodigoResponsable.Location = New System.Drawing.Point(122, 5)
        Me.TxtCodigoResponsable.Name = "TxtCodigoResponsable"
        Me.TxtCodigoResponsable.Size = New System.Drawing.Size(235, 25)
        Me.TxtCodigoResponsable.TabIndex = 2
        '
        'LbNombreResponsable
        '
        Me.LbNombreResponsable.AutoSize = True
        Me.LbNombreResponsable.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Italic)
        Me.LbNombreResponsable.ForeColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.LbNombreResponsable.Location = New System.Drawing.Point(133, 176)
        Me.LbNombreResponsable.Name = "LbNombreResponsable"
        Me.LbNombreResponsable.Size = New System.Drawing.Size(85, 13)
        Me.LbNombreResponsable.TabIndex = 6
        Me.LbNombreResponsable.Text = "Info Responsable"
        '
        'TableLayoutPanel6
        '
        Me.TableLayoutPanel6.ColumnCount = 2
        Me.TableLayoutPanel6.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.5!))
        Me.TableLayoutPanel6.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67.5!))
        Me.TableLayoutPanel6.Controls.Add(Me.LbTipoSerial, 0, 0)
        Me.TableLayoutPanel6.Controls.Add(Me.TxtTipoSerial, 1, 0)
        Me.TableLayoutPanel6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel6.Location = New System.Drawing.Point(18, 208)
        Me.TableLayoutPanel6.Name = "TableLayoutPanel6"
        Me.TableLayoutPanel6.RowCount = 1
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel6.Size = New System.Drawing.Size(360, 36)
        Me.TableLayoutPanel6.TabIndex = 7
        '
        'LbTipoSerial
        '
        Me.LbTipoSerial.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbTipoSerial.AutoSize = True
        Me.LbTipoSerial.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbTipoSerial.Location = New System.Drawing.Point(3, 8)
        Me.LbTipoSerial.Name = "LbTipoSerial"
        Me.LbTipoSerial.Size = New System.Drawing.Size(35, 19)
        Me.LbTipoSerial.TabIndex = 1
        Me.LbTipoSerial.Text = "Tipo"
        '
        'TxtTipoSerial
        '
        Me.TxtTipoSerial.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtTipoSerial.BackColor = System.Drawing.SystemColors.Window
        Me.TxtTipoSerial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.TxtTipoSerial.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtTipoSerial.FormattingEnabled = True
        Me.TxtTipoSerial.Location = New System.Drawing.Point(120, 4)
        Me.TxtTipoSerial.Name = "TxtTipoSerial"
        Me.TxtTipoSerial.Size = New System.Drawing.Size(237, 28)
        Me.TxtTipoSerial.TabIndex = 2
        '
        'TableLayoutPanel7
        '
        Me.TableLayoutPanel7.ColumnCount = 3
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.61074!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.38926!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62.0!))
        Me.TableLayoutPanel7.Controls.Add(Me.BtnNewCalibre, 2, 4)
        Me.TableLayoutPanel7.Controls.Add(Me.BtnNewElongacion, 2, 3)
        Me.TableLayoutPanel7.Controls.Add(Me.BtnNewEstilo, 2, 2)
        Me.TableLayoutPanel7.Controls.Add(Me.BtnNewEspesor, 2, 1)
        Me.TableLayoutPanel7.Controls.Add(Me.LbEspesor, 0, 1)
        Me.TableLayoutPanel7.Controls.Add(Me.LbEstilo, 0, 2)
        Me.TableLayoutPanel7.Controls.Add(Me.LbElongacion, 0, 3)
        Me.TableLayoutPanel7.Controls.Add(Me.LbCalibre, 0, 4)
        Me.TableLayoutPanel7.Controls.Add(Me.TxtForma, 1, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.LbForma, 0, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.BtnNewForma, 2, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.TxtEspesor, 1, 1)
        Me.TableLayoutPanel7.Controls.Add(Me.TxtEstilo, 1, 2)
        Me.TableLayoutPanel7.Controls.Add(Me.TxtElongacion, 1, 3)
        Me.TableLayoutPanel7.Controls.Add(Me.TxtCalibre, 1, 4)
        Me.TableLayoutPanel7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel7.Location = New System.Drawing.Point(400, 66)
        Me.TableLayoutPanel7.Name = "TableLayoutPanel7"
        Me.TableLayoutPanel7.RowCount = 5
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307!))
        Me.TableLayoutPanel7.Size = New System.Drawing.Size(360, 174)
        Me.TableLayoutPanel7.TabIndex = 12
        '
        'BtnNewCalibre
        '
        Me.BtnNewCalibre.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewCalibre.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewCalibre.Location = New System.Drawing.Point(301, 142)
        Me.BtnNewCalibre.Name = "BtnNewCalibre"
        Me.BtnNewCalibre.Size = New System.Drawing.Size(56, 25)
        Me.BtnNewCalibre.TabIndex = 22
        Me.BtnNewCalibre.Text = "Nuevo"
        Me.BtnNewCalibre.UseVisualStyleBackColor = True
        '
        'BtnNewElongacion
        '
        Me.BtnNewElongacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewElongacion.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewElongacion.Location = New System.Drawing.Point(301, 106)
        Me.BtnNewElongacion.Name = "BtnNewElongacion"
        Me.BtnNewElongacion.Size = New System.Drawing.Size(56, 25)
        Me.BtnNewElongacion.TabIndex = 21
        Me.BtnNewElongacion.Text = "Nuevo"
        Me.BtnNewElongacion.UseVisualStyleBackColor = True
        '
        'BtnNewEstilo
        '
        Me.BtnNewEstilo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewEstilo.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewEstilo.Location = New System.Drawing.Point(301, 72)
        Me.BtnNewEstilo.Name = "BtnNewEstilo"
        Me.BtnNewEstilo.Size = New System.Drawing.Size(56, 25)
        Me.BtnNewEstilo.TabIndex = 20
        Me.BtnNewEstilo.Text = "Nuevo"
        Me.BtnNewEstilo.UseVisualStyleBackColor = True
        '
        'BtnNewEspesor
        '
        Me.BtnNewEspesor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewEspesor.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewEspesor.Location = New System.Drawing.Point(301, 38)
        Me.BtnNewEspesor.Name = "BtnNewEspesor"
        Me.BtnNewEspesor.Size = New System.Drawing.Size(56, 25)
        Me.BtnNewEspesor.TabIndex = 15
        Me.BtnNewEspesor.Text = "Nuevo"
        Me.BtnNewEspesor.UseVisualStyleBackColor = True
        '
        'LbEspesor
        '
        Me.LbEspesor.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbEspesor.AutoSize = True
        Me.LbEspesor.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbEspesor.Location = New System.Drawing.Point(3, 41)
        Me.LbEspesor.Name = "LbEspesor"
        Me.LbEspesor.Size = New System.Drawing.Size(92, 19)
        Me.LbEspesor.TabIndex = 4
        Me.LbEspesor.Text = "Espesor [mm]"
        '
        'LbEstilo
        '
        Me.LbEstilo.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbEstilo.AutoSize = True
        Me.LbEstilo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbEstilo.Location = New System.Drawing.Point(3, 75)
        Me.LbEstilo.Name = "LbEstilo"
        Me.LbEstilo.Size = New System.Drawing.Size(41, 19)
        Me.LbEstilo.TabIndex = 7
        Me.LbEstilo.Text = "Estilo"
        '
        'LbElongacion
        '
        Me.LbElongacion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbElongacion.AutoSize = True
        Me.LbElongacion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbElongacion.Location = New System.Drawing.Point(3, 109)
        Me.LbElongacion.Name = "LbElongacion"
        Me.LbElongacion.Size = New System.Drawing.Size(111, 19)
        Me.LbElongacion.TabIndex = 10
        Me.LbElongacion.Text = "Elongación [mm]"
        '
        'LbCalibre
        '
        Me.LbCalibre.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbCalibre.AutoSize = True
        Me.LbCalibre.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbCalibre.Location = New System.Drawing.Point(3, 145)
        Me.LbCalibre.Name = "LbCalibre"
        Me.LbCalibre.Size = New System.Drawing.Size(51, 19)
        Me.LbCalibre.TabIndex = 13
        Me.LbCalibre.Text = "Calibre"
        '
        'TxtForma
        '
        Me.TxtForma.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtForma.BackColor = System.Drawing.SystemColors.Window
        Me.TxtForma.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtForma.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtForma.FormattingEnabled = True
        Me.TxtForma.Location = New System.Drawing.Point(127, 6)
        Me.TxtForma.Name = "TxtForma"
        Me.TxtForma.Size = New System.Drawing.Size(168, 25)
        Me.TxtForma.TabIndex = 2
        '
        'LbForma
        '
        Me.LbForma.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbForma.AutoSize = True
        Me.LbForma.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbForma.Location = New System.Drawing.Point(3, 7)
        Me.LbForma.Name = "LbForma"
        Me.LbForma.Size = New System.Drawing.Size(48, 19)
        Me.LbForma.TabIndex = 1
        Me.LbForma.Text = "Forma"
        '
        'BtnNewForma
        '
        Me.BtnNewForma.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewForma.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewForma.Location = New System.Drawing.Point(301, 4)
        Me.BtnNewForma.Name = "BtnNewForma"
        Me.BtnNewForma.Size = New System.Drawing.Size(56, 25)
        Me.BtnNewForma.TabIndex = 3
        Me.BtnNewForma.Text = "Nuevo"
        Me.BtnNewForma.UseVisualStyleBackColor = True
        '
        'TxtEspesor
        '
        Me.TxtEspesor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtEspesor.FormattingEnabled = True
        Me.TxtEspesor.Location = New System.Drawing.Point(127, 38)
        Me.TxtEspesor.Name = "TxtEspesor"
        Me.TxtEspesor.Size = New System.Drawing.Size(168, 25)
        Me.TxtEspesor.TabIndex = 16
        '
        'TxtEstilo
        '
        Me.TxtEstilo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtEstilo.FormattingEnabled = True
        Me.TxtEstilo.Location = New System.Drawing.Point(127, 72)
        Me.TxtEstilo.Name = "TxtEstilo"
        Me.TxtEstilo.Size = New System.Drawing.Size(168, 25)
        Me.TxtEstilo.TabIndex = 17
        '
        'TxtElongacion
        '
        Me.TxtElongacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtElongacion.FormattingEnabled = True
        Me.TxtElongacion.Location = New System.Drawing.Point(127, 106)
        Me.TxtElongacion.Name = "TxtElongacion"
        Me.TxtElongacion.Size = New System.Drawing.Size(168, 25)
        Me.TxtElongacion.TabIndex = 18
        '
        'TxtCalibre
        '
        Me.TxtCalibre.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCalibre.FormattingEnabled = True
        Me.TxtCalibre.Location = New System.Drawing.Point(127, 142)
        Me.TxtCalibre.Name = "TxtCalibre"
        Me.TxtCalibre.Size = New System.Drawing.Size(168, 25)
        Me.TxtCalibre.TabIndex = 19
        '
        'LbAnchoError
        '
        Me.LbAnchoError.AutoSize = True
        Me.LbAnchoError.Location = New System.Drawing.Point(113, 823)
        Me.LbAnchoError.Name = "LbAnchoError"
        Me.LbAnchoError.Size = New System.Drawing.Size(38, 13)
        Me.LbAnchoError.TabIndex = 30
        Me.LbAnchoError.Text = "Label1"
        '
        'LbLargoError
        '
        Me.LbLargoError.AutoSize = True
        Me.LbLargoError.Location = New System.Drawing.Point(113, 793)
        Me.LbLargoError.Name = "LbLargoError"
        Me.LbLargoError.Size = New System.Drawing.Size(38, 13)
        Me.LbLargoError.TabIndex = 29
        Me.LbLargoError.Text = "Label1"
        '
        'LbColorError
        '
        Me.LbColorError.AutoSize = True
        Me.LbColorError.Location = New System.Drawing.Point(105, 774)
        Me.LbColorError.Name = "LbColorError"
        Me.LbColorError.Size = New System.Drawing.Size(38, 13)
        Me.LbColorError.TabIndex = 28
        Me.LbColorError.Text = "Label1"
        '
        'LbClaseError
        '
        Me.LbClaseError.AutoSize = True
        Me.LbClaseError.Location = New System.Drawing.Point(113, 747)
        Me.LbClaseError.Name = "LbClaseError"
        Me.LbClaseError.Size = New System.Drawing.Size(38, 13)
        Me.LbClaseError.TabIndex = 27
        Me.LbClaseError.Text = "Label1"
        '
        'LbResponsableError
        '
        Me.LbResponsableError.AutoSize = True
        Me.LbResponsableError.Location = New System.Drawing.Point(18, 786)
        Me.LbResponsableError.Name = "LbResponsableError"
        Me.LbResponsableError.Size = New System.Drawing.Size(38, 13)
        Me.LbResponsableError.TabIndex = 26
        Me.LbResponsableError.Text = "Label1"
        '
        'LbPersonaError
        '
        Me.LbPersonaError.AutoSize = True
        Me.LbPersonaError.Location = New System.Drawing.Point(22, 765)
        Me.LbPersonaError.Name = "LbPersonaError"
        Me.LbPersonaError.Size = New System.Drawing.Size(38, 13)
        Me.LbPersonaError.TabIndex = 25
        Me.LbPersonaError.Text = "Label1"
        '
        'LbCodigoError
        '
        Me.LbCodigoError.AutoSize = True
        Me.LbCodigoError.Location = New System.Drawing.Point(16, 742)
        Me.LbCodigoError.Name = "LbCodigoError"
        Me.LbCodigoError.Size = New System.Drawing.Size(38, 13)
        Me.LbCodigoError.TabIndex = 24
        Me.LbCodigoError.Text = "Label1"
        '
        'MantasFormView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(772, 677)
        Me.Controls.Add(Me.LbAnchoError)
        Me.Controls.Add(Me.LbLargoError)
        Me.Controls.Add(Me.LbColorError)
        Me.Controls.Add(Me.LbClaseError)
        Me.Controls.Add(Me.LbResponsableError)
        Me.Controls.Add(Me.LbPersonaError)
        Me.Controls.Add(Me.LbCodigoError)
        Me.Controls.Add(Me.TableLayoutPanel7)
        Me.Controls.Add(Me.TableLayoutPanel6)
        Me.Controls.Add(Me.LbNombreResponsable)
        Me.Controls.Add(Me.TableLayoutPanel5)
        Me.Controls.Add(Me.LbTitle1)
        Me.Controls.Add(Me.TableLayoutPanel4)
        Me.Controls.Add(Me.TableLayoutPanel3)
        Me.Controls.Add(Me.Notify)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.LbNombrePersona)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "MantasFormView"
        Me.Opacity = 0.97R
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel2.PerformLayout()
        Me.Notify.ResumeLayout(False)
        Me.Notify.PerformLayout()
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.TableLayoutPanel3.PerformLayout()
        Me.TableLayoutPanel4.ResumeLayout(False)
        Me.TableLayoutPanel4.PerformLayout()
        Me.TableLayoutPanel5.ResumeLayout(False)
        Me.TableLayoutPanel5.PerformLayout()
        Me.TableLayoutPanel6.ResumeLayout(False)
        Me.TableLayoutPanel6.PerformLayout()
        Me.TableLayoutPanel7.ResumeLayout(False)
        Me.TableLayoutPanel7.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LbObservaciones As Label
    Friend WithEvents LbEstado As Label
    Friend WithEvents LbFechaFabricacion As Label
    Friend WithEvents TxtEstadoEpp As ComboBox
    Friend WithEvents LbLote As Label
    Friend WithEvents LbTension As Label
    Friend WithEvents LbNorma As Label
    Friend WithEvents LbMarca As Label
    Friend WithEvents TxtFechaFabricacion As ComboBox
    Friend WithEvents TxtLote As ComboBox
    Friend WithEvents TxtTension As ComboBox
    Friend WithEvents ComboBox13 As ComboBox
    Friend WithEvents LbSeparacion As Label
    Friend WithEvents LbLongitud As Label
    Friend WithEvents LbTalla As Label
    Friend WithEvents LbColor As Label
    Friend WithEvents LbClase As Label
    Friend WithEvents TxtMarca As ComboBox
    Friend WithEvents TxtSeparacion As ComboBox
    Friend WithEvents TxtAncho As ComboBox
    Friend WithEvents TxtLargo As ComboBox
    Friend WithEvents TxtColor As ComboBox
    Friend WithEvents LbCodigoPersona As Label
    Friend WithEvents LbTipoElemento As Label
    Friend WithEvents TxtCodigoEpp As ComboBox
    Friend WithEvents TxtClase As ComboBox
    Friend WithEvents TxtCodigoPersona As ComboBox
    Friend WithEvents CbTipoElemento As ComboBox
    Friend WithEvents LbCodigo As Label
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents TxtObservaciones As RichTextBox
    Friend WithEvents LbNombrePersona As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Notify As TableLayoutPanel
    Friend WithEvents LbMessage As Label
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents LbTitle1 As Label
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents LbResponsable As Label
    Friend WithEvents TxtCodigoResponsable As ComboBox
    Friend WithEvents LbNombreResponsable As Label
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents LbTipoSerial As Label
    Friend WithEvents TxtTipoSerial As ComboBox
    Friend WithEvents BtnNewMarca As Button
    Friend WithEvents BtnTipoElemento As Button
    Friend WithEvents BtnNewColor As Button
    Friend WithEvents BtnNewAncho As Button
    Friend WithEvents BtnNewLargo As Button
    Friend WithEvents BtnNewEstado As Button
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents LbEspesor As Label
    Friend WithEvents LbEstilo As Label
    Friend WithEvents LbElongacion As Label
    Friend WithEvents LbCalibre As Label
    Friend WithEvents TxtForma As ComboBox
    Friend WithEvents LbForma As Label
    Friend WithEvents BtnNewForma As Button
    Friend WithEvents BtnNewSeparacion As Button
    Friend WithEvents LbAnchoError As Label
    Friend WithEvents LbLargoError As Label
    Friend WithEvents LbColorError As Label
    Friend WithEvents LbClaseError As Label
    Friend WithEvents LbResponsableError As Label
    Friend WithEvents LbPersonaError As Label
    Friend WithEvents LbCodigoError As Label
    Friend WithEvents BtnNewEspesor As Button
    Friend WithEvents TxtEspesor As ComboBox
    Friend WithEvents TxtEstilo As ComboBox
    Friend WithEvents TxtElongacion As ComboBox
    Friend WithEvents TxtCalibre As ComboBox
    Friend WithEvents BtnNewCalibre As Button
    Friend WithEvents BtnNewElongacion As Button
    Friend WithEvents BtnNewEstilo As Button
End Class
