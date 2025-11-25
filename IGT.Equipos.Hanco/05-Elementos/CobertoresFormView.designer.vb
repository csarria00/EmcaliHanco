<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CobertoresFormView
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CobertoresFormView))
        Me.BtnTipoElemento = New System.Windows.Forms.Button()
        Me.BtnNewColor = New System.Windows.Forms.Button()
        Me.BtnNewLongitud = New System.Windows.Forms.Button()
        Me.BtnNewDiametro = New System.Windows.Forms.Button()
        Me.Notify = New System.Windows.Forms.TableLayoutPanel()
        Me.LbMessage = New System.Windows.Forms.Label()
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel()
        Me.BtnNewEstado = New System.Windows.Forms.Button()
        Me.LbNorma = New System.Windows.Forms.Label()
        Me.LbLote = New System.Windows.Forms.Label()
        Me.LbFechaFabricacion = New System.Windows.Forms.Label()
        Me.LbEstado = New System.Windows.Forms.Label()
        Me.TxtEstadoEpp = New System.Windows.Forms.ComboBox()
        Me.TxtLote = New System.Windows.Forms.ComboBox()
        Me.ComboBox13 = New System.Windows.Forms.ComboBox()
        Me.TxtMarca = New System.Windows.Forms.ComboBox()
        Me.TxtFechaFabricacion = New System.Windows.Forms.ComboBox()
        Me.LbMarca = New System.Windows.Forms.Label()
        Me.BtnNewMarca = New System.Windows.Forms.Button()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.LbObservaciones = New System.Windows.Forms.Label()
        Me.TxtObservaciones = New System.Windows.Forms.RichTextBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.TableLayoutPanel5 = New System.Windows.Forms.TableLayoutPanel()
        Me.LbResponsable = New System.Windows.Forms.Label()
        Me.TxtCodigoResponsable = New System.Windows.Forms.ComboBox()
        Me.LbTitle1 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel6 = New System.Windows.Forms.TableLayoutPanel()
        Me.LbTipoSerial = New System.Windows.Forms.Label()
        Me.TxtTipoSerial = New System.Windows.Forms.ComboBox()
        Me.LbNombreResponsable = New System.Windows.Forms.Label()
        Me.TableLayoutPanel7 = New System.Windows.Forms.TableLayoutPanel()
        Me.BtnNewMaterial = New System.Windows.Forms.Button()
        Me.BtnNewEmpalme = New System.Windows.Forms.Button()
        Me.BtnNewEstilo = New System.Windows.Forms.Button()
        Me.BtnNewEstremo = New System.Windows.Forms.Button()
        Me.LbEstremo = New System.Windows.Forms.Label()
        Me.LbEstilo = New System.Windows.Forms.Label()
        Me.LbEmpalme = New System.Windows.Forms.Label()
        Me.LbMaterial = New System.Windows.Forms.Label()
        Me.TxtEstremo = New System.Windows.Forms.ComboBox()
        Me.TxtEstilo = New System.Windows.Forms.ComboBox()
        Me.TxtEmpalme = New System.Windows.Forms.ComboBox()
        Me.TxtMaterial = New System.Windows.Forms.ComboBox()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.BtnNewPeso = New System.Windows.Forms.Button()
        Me.LbLongitud = New System.Windows.Forms.Label()
        Me.LbTipoElemento = New System.Windows.Forms.Label()
        Me.LbCodigo = New System.Windows.Forms.Label()
        Me.LbClase = New System.Windows.Forms.Label()
        Me.LbColor = New System.Windows.Forms.Label()
        Me.LbDiametro = New System.Windows.Forms.Label()
        Me.TxtPeso = New System.Windows.Forms.ComboBox()
        Me.CbTipoElemento = New System.Windows.Forms.ComboBox()
        Me.TxtLongitud = New System.Windows.Forms.ComboBox()
        Me.TxtCodigoEpp = New System.Windows.Forms.ComboBox()
        Me.TxtDiametro = New System.Windows.Forms.ComboBox()
        Me.TxtClase = New System.Windows.Forms.ComboBox()
        Me.TxtColor = New System.Windows.Forms.ComboBox()
        Me.LbPeso = New System.Windows.Forms.Label()
        Me.LbTension = New System.Windows.Forms.Label()
        Me.TxtTension = New System.Windows.Forms.ComboBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.LbCodigoPersona = New System.Windows.Forms.Label()
        Me.TxtCodigoPersona = New System.Windows.Forms.ComboBox()
        Me.LbNombrePersona = New System.Windows.Forms.Label()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.LbDiametroError = New System.Windows.Forms.Label()
        Me.LbColorError = New System.Windows.Forms.Label()
        Me.LbClaseError = New System.Windows.Forms.Label()
        Me.LbResponsableError = New System.Windows.Forms.Label()
        Me.LbPersonaError = New System.Windows.Forms.Label()
        Me.LbCodigoError = New System.Windows.Forms.Label()
        Me.LbLongitudError = New System.Windows.Forms.Label()
        Me.Notify.SuspendLayout()
        Me.TableLayoutPanel4.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.TableLayoutPanel5.SuspendLayout()
        Me.TableLayoutPanel6.SuspendLayout()
        Me.TableLayoutPanel7.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnTipoElemento
        '
        Me.BtnTipoElemento.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnTipoElemento.Enabled = False
        Me.BtnTipoElemento.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnTipoElemento.Location = New System.Drawing.Point(296, 5)
        Me.BtnTipoElemento.Name = "BtnTipoElemento"
        Me.BtnTipoElemento.Size = New System.Drawing.Size(61, 25)
        Me.BtnTipoElemento.TabIndex = 3
        Me.BtnTipoElemento.Text = "Nuevo"
        Me.BtnTipoElemento.UseVisualStyleBackColor = True
        Me.BtnTipoElemento.Visible = False
        '
        'BtnNewColor
        '
        Me.BtnNewColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewColor.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewColor.Location = New System.Drawing.Point(296, 113)
        Me.BtnNewColor.Name = "BtnNewColor"
        Me.BtnNewColor.Size = New System.Drawing.Size(61, 25)
        Me.BtnNewColor.TabIndex = 13
        Me.BtnNewColor.Text = "Nuevo"
        Me.BtnNewColor.UseVisualStyleBackColor = True
        '
        'BtnNewLongitud
        '
        Me.BtnNewLongitud.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewLongitud.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewLongitud.Location = New System.Drawing.Point(296, 185)
        Me.BtnNewLongitud.Name = "BtnNewLongitud"
        Me.BtnNewLongitud.Size = New System.Drawing.Size(61, 25)
        Me.BtnNewLongitud.TabIndex = 15
        Me.BtnNewLongitud.Text = "Nuevo"
        Me.BtnNewLongitud.UseVisualStyleBackColor = True
        '
        'BtnNewDiametro
        '
        Me.BtnNewDiametro.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewDiametro.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewDiametro.Location = New System.Drawing.Point(296, 149)
        Me.BtnNewDiametro.Name = "BtnNewDiametro"
        Me.BtnNewDiametro.Size = New System.Drawing.Size(61, 25)
        Me.BtnNewDiametro.TabIndex = 12
        Me.BtnNewDiametro.Text = "Nuevo"
        Me.BtnNewDiametro.UseVisualStyleBackColor = True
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
        Me.Notify.TabIndex = 13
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
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(400, 264)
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
        Me.TableLayoutPanel4.TabIndex = 21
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
        'TxtEstadoEpp
        '
        Me.TxtEstadoEpp.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtEstadoEpp.BackColor = System.Drawing.SystemColors.Window
        Me.TxtEstadoEpp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtEstadoEpp.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtEstadoEpp.FormattingEnabled = True
        Me.TxtEstadoEpp.Location = New System.Drawing.Point(127, 144)
        Me.TxtEstadoEpp.Name = "TxtEstadoEpp"
        Me.TxtEstadoEpp.Size = New System.Drawing.Size(168, 25)
        Me.TxtEstadoEpp.TabIndex = 14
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
        'ComboBox13
        '
        Me.ComboBox13.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboBox13.BackColor = System.Drawing.SystemColors.Window
        Me.ComboBox13.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox13.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ComboBox13.FormattingEnabled = True
        Me.ComboBox13.Location = New System.Drawing.Point(127, 40)
        Me.ComboBox13.Name = "ComboBox13"
        Me.ComboBox13.Size = New System.Drawing.Size(168, 25)
        Me.ComboBox13.TabIndex = 5
        Me.ComboBox13.Visible = False
        '
        'TxtMarca
        '
        Me.TxtMarca.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtMarca.BackColor = System.Drawing.SystemColors.Window
        Me.TxtMarca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtMarca.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtMarca.FormattingEnabled = True
        Me.TxtMarca.Location = New System.Drawing.Point(127, 6)
        Me.TxtMarca.Name = "TxtMarca"
        Me.TxtMarca.Size = New System.Drawing.Size(168, 25)
        Me.TxtMarca.TabIndex = 2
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
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 2
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.44444!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.55556!))
        Me.TableLayoutPanel3.Controls.Add(Me.LbObservaciones, 0, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.TxtObservaciones, 1, 0)
        Me.TableLayoutPanel3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(400, 449)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 1
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(360, 103)
        Me.TableLayoutPanel3.TabIndex = 22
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
        'TxtObservaciones
        '
        Me.TxtObservaciones.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtObservaciones.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TxtObservaciones.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtObservaciones.Location = New System.Drawing.Point(126, 3)
        Me.TxtObservaciones.MaxLength = 512
        Me.TxtObservaciones.Name = "TxtObservaciones"
        Me.TxtObservaciones.Size = New System.Drawing.Size(231, 97)
        Me.TxtObservaciones.TabIndex = 2
        Me.TxtObservaciones.Text = ""
        '
        'Timer1
        '
        Me.Timer1.Interval = 5
        '
        'TableLayoutPanel5
        '
        Me.TableLayoutPanel5.ColumnCount = 2
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.55556!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 69.44444!))
        Me.TableLayoutPanel5.Controls.Add(Me.LbResponsable, 0, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.TxtCodigoResponsable, 1, 0)
        Me.TableLayoutPanel5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel5.Location = New System.Drawing.Point(18, 146)
        Me.TableLayoutPanel5.Name = "TableLayoutPanel5"
        Me.TableLayoutPanel5.RowCount = 1
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel5.Size = New System.Drawing.Size(360, 36)
        Me.TableLayoutPanel5.TabIndex = 17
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
        Me.TxtCodigoResponsable.Location = New System.Drawing.Point(113, 7)
        Me.TxtCodigoResponsable.Name = "TxtCodigoResponsable"
        Me.TxtCodigoResponsable.Size = New System.Drawing.Size(244, 25)
        Me.TxtCodigoResponsable.TabIndex = 2
        '
        'LbTitle1
        '
        Me.LbTitle1.AutoSize = True
        Me.LbTitle1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LbTitle1.Location = New System.Drawing.Point(15, 36)
        Me.LbTitle1.Name = "LbTitle1"
        Me.LbTitle1.Size = New System.Drawing.Size(146, 19)
        Me.LbTitle1.TabIndex = 14
        Me.LbTitle1.Text = "Ingreso de Cobertores"
        '
        'TableLayoutPanel6
        '
        Me.TableLayoutPanel6.ColumnCount = 2
        Me.TableLayoutPanel6.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29.72222!))
        Me.TableLayoutPanel6.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70.27778!))
        Me.TableLayoutPanel6.Controls.Add(Me.LbTipoSerial, 0, 0)
        Me.TableLayoutPanel6.Controls.Add(Me.TxtTipoSerial, 1, 0)
        Me.TableLayoutPanel6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel6.Location = New System.Drawing.Point(18, 214)
        Me.TableLayoutPanel6.Name = "TableLayoutPanel6"
        Me.TableLayoutPanel6.RowCount = 1
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel6.Size = New System.Drawing.Size(360, 36)
        Me.TableLayoutPanel6.TabIndex = 19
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
        Me.TxtTipoSerial.Location = New System.Drawing.Point(109, 4)
        Me.TxtTipoSerial.Name = "TxtTipoSerial"
        Me.TxtTipoSerial.Size = New System.Drawing.Size(248, 28)
        Me.TxtTipoSerial.TabIndex = 2
        '
        'LbNombreResponsable
        '
        Me.LbNombreResponsable.AutoSize = True
        Me.LbNombreResponsable.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Italic)
        Me.LbNombreResponsable.ForeColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.LbNombreResponsable.Location = New System.Drawing.Point(133, 182)
        Me.LbNombreResponsable.Name = "LbNombreResponsable"
        Me.LbNombreResponsable.Size = New System.Drawing.Size(85, 13)
        Me.LbNombreResponsable.TabIndex = 18
        Me.LbNombreResponsable.Text = "Info Responsable"
        '
        'TableLayoutPanel7
        '
        Me.TableLayoutPanel7.ColumnCount = 3
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.75084!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.24916!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 64.0!))
        Me.TableLayoutPanel7.Controls.Add(Me.BtnNewMaterial, 2, 3)
        Me.TableLayoutPanel7.Controls.Add(Me.BtnNewEmpalme, 2, 2)
        Me.TableLayoutPanel7.Controls.Add(Me.BtnNewEstilo, 2, 1)
        Me.TableLayoutPanel7.Controls.Add(Me.BtnNewEstremo, 2, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.LbEstremo, 0, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.LbEstilo, 0, 1)
        Me.TableLayoutPanel7.Controls.Add(Me.LbEmpalme, 0, 2)
        Me.TableLayoutPanel7.Controls.Add(Me.LbMaterial, 0, 3)
        Me.TableLayoutPanel7.Controls.Add(Me.TxtEstremo, 1, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.TxtEstilo, 1, 1)
        Me.TableLayoutPanel7.Controls.Add(Me.TxtEmpalme, 1, 2)
        Me.TableLayoutPanel7.Controls.Add(Me.TxtMaterial, 1, 3)
        Me.TableLayoutPanel7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel7.Location = New System.Drawing.Point(400, 72)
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
        Me.TableLayoutPanel7.TabIndex = 24
        '
        'BtnNewMaterial
        '
        Me.BtnNewMaterial.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewMaterial.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewMaterial.Location = New System.Drawing.Point(298, 106)
        Me.BtnNewMaterial.Name = "BtnNewMaterial"
        Me.BtnNewMaterial.Size = New System.Drawing.Size(59, 25)
        Me.BtnNewMaterial.TabIndex = 20
        Me.BtnNewMaterial.Text = "Nuevo"
        Me.BtnNewMaterial.UseVisualStyleBackColor = True
        '
        'BtnNewEmpalme
        '
        Me.BtnNewEmpalme.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewEmpalme.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewEmpalme.Location = New System.Drawing.Point(298, 72)
        Me.BtnNewEmpalme.Name = "BtnNewEmpalme"
        Me.BtnNewEmpalme.Size = New System.Drawing.Size(59, 25)
        Me.BtnNewEmpalme.TabIndex = 19
        Me.BtnNewEmpalme.Text = "Nuevo"
        Me.BtnNewEmpalme.UseVisualStyleBackColor = True
        '
        'BtnNewEstilo
        '
        Me.BtnNewEstilo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewEstilo.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewEstilo.Location = New System.Drawing.Point(298, 38)
        Me.BtnNewEstilo.Name = "BtnNewEstilo"
        Me.BtnNewEstilo.Size = New System.Drawing.Size(59, 25)
        Me.BtnNewEstilo.TabIndex = 18
        Me.BtnNewEstilo.Text = "Nuevo"
        Me.BtnNewEstilo.UseVisualStyleBackColor = True
        '
        'BtnNewEstremo
        '
        Me.BtnNewEstremo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewEstremo.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewEstremo.Location = New System.Drawing.Point(298, 4)
        Me.BtnNewEstremo.Name = "BtnNewEstremo"
        Me.BtnNewEstremo.Size = New System.Drawing.Size(59, 25)
        Me.BtnNewEstremo.TabIndex = 15
        Me.BtnNewEstremo.Text = "Nuevo"
        Me.BtnNewEstremo.UseVisualStyleBackColor = True
        '
        'LbEstremo
        '
        Me.LbEstremo.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbEstremo.AutoSize = True
        Me.LbEstremo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbEstremo.Location = New System.Drawing.Point(3, 7)
        Me.LbEstremo.Name = "LbEstremo"
        Me.LbEstremo.Size = New System.Drawing.Size(59, 19)
        Me.LbEstremo.TabIndex = 4
        Me.LbEstremo.Text = "Estremo"
        '
        'LbEstilo
        '
        Me.LbEstilo.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbEstilo.AutoSize = True
        Me.LbEstilo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbEstilo.Location = New System.Drawing.Point(3, 41)
        Me.LbEstilo.Name = "LbEstilo"
        Me.LbEstilo.Size = New System.Drawing.Size(41, 19)
        Me.LbEstilo.TabIndex = 7
        Me.LbEstilo.Text = "Estilo"
        '
        'LbEmpalme
        '
        Me.LbEmpalme.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbEmpalme.AutoSize = True
        Me.LbEmpalme.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbEmpalme.Location = New System.Drawing.Point(3, 75)
        Me.LbEmpalme.Name = "LbEmpalme"
        Me.LbEmpalme.Size = New System.Drawing.Size(65, 19)
        Me.LbEmpalme.TabIndex = 10
        Me.LbEmpalme.Text = "Empalme"
        '
        'LbMaterial
        '
        Me.LbMaterial.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbMaterial.AutoSize = True
        Me.LbMaterial.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbMaterial.Location = New System.Drawing.Point(3, 109)
        Me.LbMaterial.Name = "LbMaterial"
        Me.LbMaterial.Size = New System.Drawing.Size(59, 19)
        Me.LbMaterial.TabIndex = 13
        Me.LbMaterial.Text = "Material"
        '
        'TxtEstremo
        '
        Me.TxtEstremo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtEstremo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtEstremo.FormattingEnabled = True
        Me.TxtEstremo.Location = New System.Drawing.Point(126, 6)
        Me.TxtEstremo.Name = "TxtEstremo"
        Me.TxtEstremo.Size = New System.Drawing.Size(166, 25)
        Me.TxtEstremo.TabIndex = 14
        '
        'TxtEstilo
        '
        Me.TxtEstilo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtEstilo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtEstilo.FormattingEnabled = True
        Me.TxtEstilo.Location = New System.Drawing.Point(126, 40)
        Me.TxtEstilo.Name = "TxtEstilo"
        Me.TxtEstilo.Size = New System.Drawing.Size(166, 25)
        Me.TxtEstilo.TabIndex = 15
        '
        'TxtEmpalme
        '
        Me.TxtEmpalme.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtEmpalme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtEmpalme.FormattingEnabled = True
        Me.TxtEmpalme.Location = New System.Drawing.Point(126, 74)
        Me.TxtEmpalme.Name = "TxtEmpalme"
        Me.TxtEmpalme.Size = New System.Drawing.Size(166, 25)
        Me.TxtEmpalme.TabIndex = 16
        '
        'TxtMaterial
        '
        Me.TxtMaterial.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtMaterial.FormattingEnabled = True
        Me.TxtMaterial.Location = New System.Drawing.Point(126, 108)
        Me.TxtMaterial.Name = "TxtMaterial"
        Me.TxtMaterial.Size = New System.Drawing.Size(166, 25)
        Me.TxtMaterial.TabIndex = 17
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 3
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36.86007!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 63.13993!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 67.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.BtnNewPeso, 2, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnTipoElemento, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnNewColor, 2, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnNewLongitud, 2, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnNewDiametro, 2, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.LbLongitud, 0, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.LbTipoElemento, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LbCodigo, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.LbClase, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LbColor, 0, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LbDiametro, 0, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtPeso, 1, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.CbTipoElemento, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtLongitud, 1, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtCodigoEpp, 1, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtDiametro, 1, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtClase, 1, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtColor, 1, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LbPeso, 0, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.LbTension, 0, 7)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtTension, 1, 7)
        Me.TableLayoutPanel2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(18, 264)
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
        Me.TableLayoutPanel2.TabIndex = 20
        '
        'BtnNewPeso
        '
        Me.BtnNewPeso.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNewPeso.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Me.BtnNewPeso.Location = New System.Drawing.Point(296, 221)
        Me.BtnNewPeso.Name = "BtnNewPeso"
        Me.BtnNewPeso.Size = New System.Drawing.Size(61, 25)
        Me.BtnNewPeso.TabIndex = 25
        Me.BtnNewPeso.Text = "Nuevo"
        Me.BtnNewPeso.UseVisualStyleBackColor = True
        '
        'LbLongitud
        '
        Me.LbLongitud.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbLongitud.AutoSize = True
        Me.LbLongitud.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbLongitud.Location = New System.Drawing.Point(3, 188)
        Me.LbLongitud.Name = "LbLongitud"
        Me.LbLongitud.Size = New System.Drawing.Size(64, 19)
        Me.LbLongitud.TabIndex = 13
        Me.LbLongitud.Text = "Longitud"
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
        'LbDiametro
        '
        Me.LbDiametro.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbDiametro.AutoSize = True
        Me.LbDiametro.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbDiametro.Location = New System.Drawing.Point(3, 152)
        Me.LbDiametro.Name = "LbDiametro"
        Me.LbDiametro.Size = New System.Drawing.Size(66, 19)
        Me.LbDiametro.TabIndex = 9
        Me.LbDiametro.Text = "Diámetro"
        '
        'TxtPeso
        '
        Me.TxtPeso.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtPeso.BackColor = System.Drawing.SystemColors.Window
        Me.TxtPeso.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtPeso.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtPeso.FormattingEnabled = True
        Me.TxtPeso.Location = New System.Drawing.Point(111, 223)
        Me.TxtPeso.Name = "TxtPeso"
        Me.TxtPeso.Size = New System.Drawing.Size(179, 25)
        Me.TxtPeso.TabIndex = 17
        '
        'CbTipoElemento
        '
        Me.CbTipoElemento.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CbTipoElemento.BackColor = System.Drawing.SystemColors.Window
        Me.CbTipoElemento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbTipoElemento.Enabled = False
        Me.CbTipoElemento.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CbTipoElemento.FormattingEnabled = True
        Me.CbTipoElemento.Items.AddRange(New Object() {"COBERTOR"})
        Me.CbTipoElemento.Location = New System.Drawing.Point(111, 5)
        Me.CbTipoElemento.Name = "CbTipoElemento"
        Me.CbTipoElemento.Size = New System.Drawing.Size(179, 25)
        Me.CbTipoElemento.TabIndex = 2
        '
        'TxtLongitud
        '
        Me.TxtLongitud.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtLongitud.BackColor = System.Drawing.SystemColors.Window
        Me.TxtLongitud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtLongitud.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtLongitud.FormattingEnabled = True
        Me.TxtLongitud.Location = New System.Drawing.Point(111, 187)
        Me.TxtLongitud.Name = "TxtLongitud"
        Me.TxtLongitud.Size = New System.Drawing.Size(179, 25)
        Me.TxtLongitud.TabIndex = 14
        '
        'TxtCodigoEpp
        '
        Me.TxtCodigoEpp.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCodigoEpp.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCodigoEpp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtCodigoEpp.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCodigoEpp.FormattingEnabled = True
        Me.TxtCodigoEpp.Location = New System.Drawing.Point(111, 41)
        Me.TxtCodigoEpp.Name = "TxtCodigoEpp"
        Me.TxtCodigoEpp.Size = New System.Drawing.Size(179, 25)
        Me.TxtCodigoEpp.TabIndex = 5
        '
        'TxtDiametro
        '
        Me.TxtDiametro.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtDiametro.BackColor = System.Drawing.SystemColors.Window
        Me.TxtDiametro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtDiametro.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtDiametro.FormattingEnabled = True
        Me.TxtDiametro.Location = New System.Drawing.Point(111, 151)
        Me.TxtDiametro.Name = "TxtDiametro"
        Me.TxtDiametro.Size = New System.Drawing.Size(179, 25)
        Me.TxtDiametro.TabIndex = 11
        '
        'TxtClase
        '
        Me.TxtClase.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtClase.BackColor = System.Drawing.SystemColors.Window
        Me.TxtClase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtClase.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtClase.FormattingEnabled = True
        Me.TxtClase.Location = New System.Drawing.Point(111, 79)
        Me.TxtClase.Name = "TxtClase"
        Me.TxtClase.Size = New System.Drawing.Size(179, 25)
        Me.TxtClase.TabIndex = 8
        '
        'TxtColor
        '
        Me.TxtColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtColor.BackColor = System.Drawing.SystemColors.Window
        Me.TxtColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtColor.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtColor.FormattingEnabled = True
        Me.TxtColor.Location = New System.Drawing.Point(111, 115)
        Me.TxtColor.Name = "TxtColor"
        Me.TxtColor.Size = New System.Drawing.Size(179, 25)
        Me.TxtColor.TabIndex = 8
        '
        'LbPeso
        '
        Me.LbPeso.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbPeso.AutoSize = True
        Me.LbPeso.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbPeso.Location = New System.Drawing.Point(3, 224)
        Me.LbPeso.Name = "LbPeso"
        Me.LbPeso.Size = New System.Drawing.Size(37, 19)
        Me.LbPeso.TabIndex = 16
        Me.LbPeso.Text = "Peso"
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
        'TxtTension
        '
        Me.TxtTension.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtTension.BackColor = System.Drawing.SystemColors.Window
        Me.TxtTension.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtTension.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtTension.FormattingEnabled = True
        Me.TxtTension.Location = New System.Drawing.Point(111, 259)
        Me.TxtTension.Name = "TxtTension"
        Me.TxtTension.Size = New System.Drawing.Size(179, 25)
        Me.TxtTension.TabIndex = 20
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31.11111!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68.88889!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.LbCodigoPersona, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtCodigoPersona, 1, 0)
        Me.TableLayoutPanel1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(18, 76)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(360, 36)
        Me.TableLayoutPanel1.TabIndex = 15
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
        'TxtCodigoPersona
        '
        Me.TxtCodigoPersona.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCodigoPersona.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCodigoPersona.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtCodigoPersona.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCodigoPersona.FormattingEnabled = True
        Me.TxtCodigoPersona.Location = New System.Drawing.Point(115, 7)
        Me.TxtCodigoPersona.Name = "TxtCodigoPersona"
        Me.TxtCodigoPersona.Size = New System.Drawing.Size(242, 25)
        Me.TxtCodigoPersona.TabIndex = 2
        '
        'LbNombrePersona
        '
        Me.LbNombrePersona.AutoSize = True
        Me.LbNombrePersona.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Italic)
        Me.LbNombrePersona.ForeColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.LbNombrePersona.Location = New System.Drawing.Point(133, 113)
        Me.LbNombrePersona.Name = "LbNombrePersona"
        Me.LbNombrePersona.Size = New System.Drawing.Size(65, 13)
        Me.LbNombrePersona.TabIndex = 16
        Me.LbNombrePersona.Text = "Info Persona"
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnGuardar.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnGuardar.ForeColor = System.Drawing.Color.White
        Me.BtnGuardar.Location = New System.Drawing.Point(660, 634)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(100, 35)
        Me.BtnGuardar.TabIndex = 23
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = False
        '
        'LbDiametroError
        '
        Me.LbDiametroError.AutoSize = True
        Me.LbDiametroError.Location = New System.Drawing.Point(133, 823)
        Me.LbDiametroError.Name = "LbDiametroError"
        Me.LbDiametroError.Size = New System.Drawing.Size(38, 13)
        Me.LbDiametroError.TabIndex = 42
        Me.LbDiametroError.Text = "Label1"
        Me.LbDiametroError.Visible = False
        '
        'LbColorError
        '
        Me.LbColorError.AutoSize = True
        Me.LbColorError.Location = New System.Drawing.Point(125, 804)
        Me.LbColorError.Name = "LbColorError"
        Me.LbColorError.Size = New System.Drawing.Size(38, 13)
        Me.LbColorError.TabIndex = 41
        Me.LbColorError.Text = "Label1"
        Me.LbColorError.Visible = False
        '
        'LbClaseError
        '
        Me.LbClaseError.AutoSize = True
        Me.LbClaseError.Location = New System.Drawing.Point(133, 777)
        Me.LbClaseError.Name = "LbClaseError"
        Me.LbClaseError.Size = New System.Drawing.Size(38, 13)
        Me.LbClaseError.TabIndex = 40
        Me.LbClaseError.Text = "Label1"
        Me.LbClaseError.Visible = False
        '
        'LbResponsableError
        '
        Me.LbResponsableError.AutoSize = True
        Me.LbResponsableError.Location = New System.Drawing.Point(38, 816)
        Me.LbResponsableError.Name = "LbResponsableError"
        Me.LbResponsableError.Size = New System.Drawing.Size(38, 13)
        Me.LbResponsableError.TabIndex = 39
        Me.LbResponsableError.Text = "Label1"
        Me.LbResponsableError.Visible = False
        '
        'LbPersonaError
        '
        Me.LbPersonaError.AutoSize = True
        Me.LbPersonaError.Location = New System.Drawing.Point(42, 795)
        Me.LbPersonaError.Name = "LbPersonaError"
        Me.LbPersonaError.Size = New System.Drawing.Size(38, 13)
        Me.LbPersonaError.TabIndex = 38
        Me.LbPersonaError.Text = "Label1"
        Me.LbPersonaError.Visible = False
        '
        'LbCodigoError
        '
        Me.LbCodigoError.AutoSize = True
        Me.LbCodigoError.Location = New System.Drawing.Point(36, 772)
        Me.LbCodigoError.Name = "LbCodigoError"
        Me.LbCodigoError.Size = New System.Drawing.Size(38, 13)
        Me.LbCodigoError.TabIndex = 37
        Me.LbCodigoError.Text = "Label1"
        Me.LbCodigoError.Visible = False
        '
        'LbLongitudError
        '
        Me.LbLongitudError.AutoSize = True
        Me.LbLongitudError.Location = New System.Drawing.Point(204, 777)
        Me.LbLongitudError.Name = "LbLongitudError"
        Me.LbLongitudError.Size = New System.Drawing.Size(38, 13)
        Me.LbLongitudError.TabIndex = 43
        Me.LbLongitudError.Text = "Label1"
        Me.LbLongitudError.Visible = False
        '
        'CobertoresFormView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(772, 681)
        Me.Controls.Add(Me.LbLongitudError)
        Me.Controls.Add(Me.LbDiametroError)
        Me.Controls.Add(Me.LbColorError)
        Me.Controls.Add(Me.LbClaseError)
        Me.Controls.Add(Me.LbResponsableError)
        Me.Controls.Add(Me.LbPersonaError)
        Me.Controls.Add(Me.LbCodigoError)
        Me.Controls.Add(Me.Notify)
        Me.Controls.Add(Me.TableLayoutPanel4)
        Me.Controls.Add(Me.TableLayoutPanel3)
        Me.Controls.Add(Me.TableLayoutPanel5)
        Me.Controls.Add(Me.LbTitle1)
        Me.Controls.Add(Me.TableLayoutPanel6)
        Me.Controls.Add(Me.LbNombreResponsable)
        Me.Controls.Add(Me.TableLayoutPanel7)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.LbNombrePersona)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CobertoresFormView"
        Me.Opacity = 0.97R
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Notify.ResumeLayout(False)
        Me.Notify.PerformLayout()
        Me.TableLayoutPanel4.ResumeLayout(False)
        Me.TableLayoutPanel4.PerformLayout()
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.TableLayoutPanel3.PerformLayout()
        Me.TableLayoutPanel5.ResumeLayout(False)
        Me.TableLayoutPanel5.PerformLayout()
        Me.TableLayoutPanel6.ResumeLayout(False)
        Me.TableLayoutPanel6.PerformLayout()
        Me.TableLayoutPanel7.ResumeLayout(False)
        Me.TableLayoutPanel7.PerformLayout()
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel2.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BtnTipoElemento As Button
    Friend WithEvents BtnNewColor As Button
    Friend WithEvents BtnNewLongitud As Button
    Friend WithEvents BtnNewDiametro As Button
    Friend WithEvents Notify As TableLayoutPanel
    Friend WithEvents LbMessage As Label
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents BtnNewEstado As Button
    Friend WithEvents LbNorma As Label
    Friend WithEvents LbLote As Label
    Friend WithEvents LbFechaFabricacion As Label
    Friend WithEvents LbEstado As Label
    Friend WithEvents TxtEstadoEpp As ComboBox
    Friend WithEvents TxtLote As ComboBox
    Friend WithEvents ComboBox13 As ComboBox
    Friend WithEvents TxtMarca As ComboBox
    Friend WithEvents TxtFechaFabricacion As ComboBox
    Friend WithEvents LbMarca As Label
    Friend WithEvents BtnNewMarca As Button
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents LbObservaciones As Label
    Friend WithEvents TxtObservaciones As RichTextBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents LbResponsable As Label
    Friend WithEvents TxtCodigoResponsable As ComboBox
    Friend WithEvents LbTitle1 As Label
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents LbTipoSerial As Label
    Friend WithEvents TxtTipoSerial As ComboBox
    Friend WithEvents LbNombreResponsable As Label
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents LbEstremo As Label
    Friend WithEvents LbEstilo As Label
    Friend WithEvents LbEmpalme As Label
    Friend WithEvents LbMaterial As Label
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents LbLongitud As Label
    Friend WithEvents LbTipoElemento As Label
    Friend WithEvents LbCodigo As Label
    Friend WithEvents LbClase As Label
    Friend WithEvents LbColor As Label
    Friend WithEvents LbDiametro As Label
    Friend WithEvents TxtPeso As ComboBox
    Friend WithEvents CbTipoElemento As ComboBox
    Friend WithEvents TxtLongitud As ComboBox
    Friend WithEvents TxtCodigoEpp As ComboBox
    Friend WithEvents TxtDiametro As ComboBox
    Friend WithEvents TxtClase As ComboBox
    Friend WithEvents TxtColor As ComboBox
    Friend WithEvents LbPeso As Label
    Friend WithEvents LbTension As Label
    Friend WithEvents TxtTension As ComboBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents LbCodigoPersona As Label
    Friend WithEvents TxtCodigoPersona As ComboBox
    Friend WithEvents LbNombrePersona As Label
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnNewPeso As Button
    Friend WithEvents TxtEstremo As ComboBox
    Friend WithEvents TxtEstilo As ComboBox
    Friend WithEvents TxtEmpalme As ComboBox
    Friend WithEvents TxtMaterial As ComboBox
    Friend WithEvents BtnNewMaterial As Button
    Friend WithEvents BtnNewEmpalme As Button
    Friend WithEvents BtnNewEstilo As Button
    Friend WithEvents BtnNewEstremo As Button
    Friend WithEvents LbDiametroError As Label
    Friend WithEvents LbColorError As Label
    Friend WithEvents LbClaseError As Label
    Friend WithEvents LbResponsableError As Label
    Friend WithEvents LbPersonaError As Label
    Friend WithEvents LbCodigoError As Label
    Friend WithEvents LbLongitudError As Label
End Class
