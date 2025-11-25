<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PersonaFormView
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PersonaFormView))
        Me.Notify = New System.Windows.Forms.TableLayoutPanel()
        Me.LbMessage = New System.Windows.Forms.Label()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TxtPais = New System.Windows.Forms.ComboBox()
        Me.TxtDepartamento = New System.Windows.Forms.ComboBox()
        Me.TxtCiudad = New System.Windows.Forms.ComboBox()
        Me.LbPais = New System.Windows.Forms.Label()
        Me.LbDepto = New System.Windows.Forms.Label()
        Me.LBCiudad = New System.Windows.Forms.Label()
        Me.LbCodigo = New System.Windows.Forms.Label()
        Me.LbNombres = New System.Windows.Forms.Label()
        Me.LbApellidos = New System.Windows.Forms.Label()
        Me.LbCedula = New System.Windows.Forms.Label()
        Me.LbCargo = New System.Windows.Forms.Label()
        Me.LbEmail = New System.Windows.Forms.Label()
        Me.LbTelefono = New System.Windows.Forms.Label()
        Me.LbCelular = New System.Windows.Forms.Label()
        Me.TxtCodigo = New System.Windows.Forms.ComboBox()
        Me.TxtNombres = New System.Windows.Forms.ComboBox()
        Me.TxtApellidos = New System.Windows.Forms.ComboBox()
        Me.TxtDocumento = New System.Windows.Forms.ComboBox()
        Me.TxtCargo = New System.Windows.Forms.ComboBox()
        Me.TxtEmail = New System.Windows.Forms.ComboBox()
        Me.TxtTelefono = New System.Windows.Forms.ComboBox()
        Me.TxtCelular = New System.Windows.Forms.ComboBox()
        Me.CbEmpresa = New System.Windows.Forms.ComboBox()
        Me.LbCodigoEmpresa = New System.Windows.Forms.Label()
        Me.LbTitle1 = New System.Windows.Forms.Label()
        Me.LbInfoCliente = New System.Windows.Forms.Label()
        Me.TxtEmailError = New System.Windows.Forms.Label()
        Me.TxtDocumentoError = New System.Windows.Forms.Label()
        Me.TxtApellidosError = New System.Windows.Forms.Label()
        Me.TxtNombresError = New System.Windows.Forms.Label()
        Me.TxtCodigoError = New System.Windows.Forms.Label()
        Me.TxtCelularError = New System.Windows.Forms.Label()
        Me.Notify.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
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
        Me.Notify.Size = New System.Drawing.Size(484, 22)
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
        'BtnGuardar
        '
        Me.BtnGuardar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnGuardar.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnGuardar.ForeColor = System.Drawing.Color.White
        Me.BtnGuardar.Location = New System.Drawing.Point(372, 465)
        Me.BtnGuardar.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(100, 35)
        Me.BtnGuardar.TabIndex = 5
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = False
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29.29515!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70.70485!))
        Me.TableLayoutPanel1.Controls.Add(Me.TxtPais, 1, 10)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtDepartamento, 1, 9)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtCiudad, 1, 8)
        Me.TableLayoutPanel1.Controls.Add(Me.LbPais, 0, 10)
        Me.TableLayoutPanel1.Controls.Add(Me.LbDepto, 0, 9)
        Me.TableLayoutPanel1.Controls.Add(Me.LBCiudad, 0, 8)
        Me.TableLayoutPanel1.Controls.Add(Me.LbCodigo, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.LbNombres, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.LbApellidos, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.LbCedula, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.LbCargo, 0, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.LbEmail, 0, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.LbTelefono, 0, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.LbCelular, 0, 7)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtCodigo, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtNombres, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtApellidos, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtDocumento, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtCargo, 1, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtEmail, 1, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtTelefono, 1, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtCelular, 1, 7)
        Me.TableLayoutPanel1.Controls.Add(Me.CbEmpresa, 1, 11)
        Me.TableLayoutPanel1.Controls.Add(Me.LbCodigoEmpresa, 0, 11)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(18, 60)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 12
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333335!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(454, 356)
        Me.TableLayoutPanel1.TabIndex = 3
        '
        'TxtPais
        '
        Me.TxtPais.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtPais.BackColor = System.Drawing.SystemColors.Window
        Me.TxtPais.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtPais.FormattingEnabled = True
        Me.TxtPais.Location = New System.Drawing.Point(135, 294)
        Me.TxtPais.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtPais.Name = "TxtPais"
        Me.TxtPais.Size = New System.Drawing.Size(316, 25)
        Me.TxtPais.TabIndex = 22
        '
        'TxtDepartamento
        '
        Me.TxtDepartamento.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtDepartamento.BackColor = System.Drawing.SystemColors.Window
        Me.TxtDepartamento.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtDepartamento.FormattingEnabled = True
        Me.TxtDepartamento.Location = New System.Drawing.Point(135, 265)
        Me.TxtDepartamento.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtDepartamento.Name = "TxtDepartamento"
        Me.TxtDepartamento.Size = New System.Drawing.Size(316, 25)
        Me.TxtDepartamento.TabIndex = 20
        '
        'TxtCiudad
        '
        Me.TxtCiudad.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCiudad.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCiudad.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCiudad.FormattingEnabled = True
        Me.TxtCiudad.Location = New System.Drawing.Point(135, 236)
        Me.TxtCiudad.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtCiudad.Name = "TxtCiudad"
        Me.TxtCiudad.Size = New System.Drawing.Size(316, 25)
        Me.TxtCiudad.TabIndex = 18
        '
        'LbPais
        '
        Me.LbPais.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbPais.AutoSize = True
        Me.LbPais.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbPais.Location = New System.Drawing.Point(3, 295)
        Me.LbPais.Name = "LbPais"
        Me.LbPais.Size = New System.Drawing.Size(33, 19)
        Me.LbPais.TabIndex = 21
        Me.LbPais.Text = "País"
        '
        'LbDepto
        '
        Me.LbDepto.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbDepto.AutoSize = True
        Me.LbDepto.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbDepto.Location = New System.Drawing.Point(3, 266)
        Me.LbDepto.Name = "LbDepto"
        Me.LbDepto.Size = New System.Drawing.Size(98, 19)
        Me.LbDepto.TabIndex = 19
        Me.LbDepto.Text = "Departamento"
        '
        'LBCiudad
        '
        Me.LBCiudad.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LBCiudad.AutoSize = True
        Me.LBCiudad.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBCiudad.Location = New System.Drawing.Point(3, 237)
        Me.LBCiudad.Name = "LBCiudad"
        Me.LBCiudad.Size = New System.Drawing.Size(52, 19)
        Me.LBCiudad.TabIndex = 17
        Me.LBCiudad.Text = "Ciudad"
        '
        'LbCodigo
        '
        Me.LbCodigo.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbCodigo.AutoSize = True
        Me.LbCodigo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbCodigo.Location = New System.Drawing.Point(3, 5)
        Me.LbCodigo.Name = "LbCodigo"
        Me.LbCodigo.Size = New System.Drawing.Size(53, 19)
        Me.LbCodigo.TabIndex = 1
        Me.LbCodigo.Text = "Código"
        '
        'LbNombres
        '
        Me.LbNombres.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbNombres.AutoSize = True
        Me.LbNombres.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbNombres.Location = New System.Drawing.Point(3, 34)
        Me.LbNombres.Name = "LbNombres"
        Me.LbNombres.Size = New System.Drawing.Size(65, 19)
        Me.LbNombres.TabIndex = 3
        Me.LbNombres.Text = "Nombres"
        '
        'LbApellidos
        '
        Me.LbApellidos.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbApellidos.AutoSize = True
        Me.LbApellidos.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbApellidos.Location = New System.Drawing.Point(3, 63)
        Me.LbApellidos.Name = "LbApellidos"
        Me.LbApellidos.Size = New System.Drawing.Size(64, 19)
        Me.LbApellidos.TabIndex = 5
        Me.LbApellidos.Text = "Apellidos"
        '
        'LbCedula
        '
        Me.LbCedula.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbCedula.AutoSize = True
        Me.LbCedula.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbCedula.Location = New System.Drawing.Point(3, 92)
        Me.LbCedula.Name = "LbCedula"
        Me.LbCedula.Size = New System.Drawing.Size(51, 19)
        Me.LbCedula.TabIndex = 7
        Me.LbCedula.Text = "Cédula"
        '
        'LbCargo
        '
        Me.LbCargo.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbCargo.AutoSize = True
        Me.LbCargo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbCargo.Location = New System.Drawing.Point(3, 121)
        Me.LbCargo.Name = "LbCargo"
        Me.LbCargo.Size = New System.Drawing.Size(46, 19)
        Me.LbCargo.TabIndex = 9
        Me.LbCargo.Text = "Cargo"
        '
        'LbEmail
        '
        Me.LbEmail.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbEmail.AutoSize = True
        Me.LbEmail.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbEmail.Location = New System.Drawing.Point(3, 150)
        Me.LbEmail.Name = "LbEmail"
        Me.LbEmail.Size = New System.Drawing.Size(41, 19)
        Me.LbEmail.TabIndex = 11
        Me.LbEmail.Text = "Email"
        '
        'LbTelefono
        '
        Me.LbTelefono.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbTelefono.AutoSize = True
        Me.LbTelefono.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbTelefono.Location = New System.Drawing.Point(3, 179)
        Me.LbTelefono.Name = "LbTelefono"
        Me.LbTelefono.Size = New System.Drawing.Size(60, 19)
        Me.LbTelefono.TabIndex = 13
        Me.LbTelefono.Text = "Teléfono"
        '
        'LbCelular
        '
        Me.LbCelular.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbCelular.AutoSize = True
        Me.LbCelular.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbCelular.Location = New System.Drawing.Point(3, 208)
        Me.LbCelular.Name = "LbCelular"
        Me.LbCelular.Size = New System.Drawing.Size(51, 19)
        Me.LbCelular.TabIndex = 15
        Me.LbCelular.Text = "Celular"
        '
        'TxtCodigo
        '
        Me.TxtCodigo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCodigo.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCodigo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCodigo.FormattingEnabled = True
        Me.TxtCodigo.ItemHeight = 17
        Me.TxtCodigo.Location = New System.Drawing.Point(135, 4)
        Me.TxtCodigo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtCodigo.Name = "TxtCodigo"
        Me.TxtCodigo.Size = New System.Drawing.Size(316, 25)
        Me.TxtCodigo.TabIndex = 2
        '
        'TxtNombres
        '
        Me.TxtNombres.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtNombres.BackColor = System.Drawing.SystemColors.Window
        Me.TxtNombres.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtNombres.FormattingEnabled = True
        Me.TxtNombres.Location = New System.Drawing.Point(135, 33)
        Me.TxtNombres.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtNombres.Name = "TxtNombres"
        Me.TxtNombres.Size = New System.Drawing.Size(316, 25)
        Me.TxtNombres.TabIndex = 4
        '
        'TxtApellidos
        '
        Me.TxtApellidos.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtApellidos.BackColor = System.Drawing.SystemColors.Window
        Me.TxtApellidos.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtApellidos.FormattingEnabled = True
        Me.TxtApellidos.Location = New System.Drawing.Point(135, 62)
        Me.TxtApellidos.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtApellidos.Name = "TxtApellidos"
        Me.TxtApellidos.Size = New System.Drawing.Size(316, 25)
        Me.TxtApellidos.TabIndex = 6
        '
        'TxtDocumento
        '
        Me.TxtDocumento.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtDocumento.BackColor = System.Drawing.SystemColors.Window
        Me.TxtDocumento.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtDocumento.FormattingEnabled = True
        Me.TxtDocumento.Location = New System.Drawing.Point(135, 91)
        Me.TxtDocumento.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtDocumento.Name = "TxtDocumento"
        Me.TxtDocumento.Size = New System.Drawing.Size(316, 25)
        Me.TxtDocumento.TabIndex = 8
        '
        'TxtCargo
        '
        Me.TxtCargo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCargo.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCargo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCargo.FormattingEnabled = True
        Me.TxtCargo.Location = New System.Drawing.Point(135, 120)
        Me.TxtCargo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtCargo.Name = "TxtCargo"
        Me.TxtCargo.Size = New System.Drawing.Size(316, 25)
        Me.TxtCargo.TabIndex = 10
        '
        'TxtEmail
        '
        Me.TxtEmail.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtEmail.BackColor = System.Drawing.SystemColors.Window
        Me.TxtEmail.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtEmail.FormattingEnabled = True
        Me.TxtEmail.Location = New System.Drawing.Point(135, 149)
        Me.TxtEmail.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtEmail.Name = "TxtEmail"
        Me.TxtEmail.Size = New System.Drawing.Size(316, 25)
        Me.TxtEmail.TabIndex = 12
        '
        'TxtTelefono
        '
        Me.TxtTelefono.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtTelefono.BackColor = System.Drawing.SystemColors.Window
        Me.TxtTelefono.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtTelefono.FormattingEnabled = True
        Me.TxtTelefono.Location = New System.Drawing.Point(135, 178)
        Me.TxtTelefono.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtTelefono.Name = "TxtTelefono"
        Me.TxtTelefono.Size = New System.Drawing.Size(316, 25)
        Me.TxtTelefono.TabIndex = 14
        '
        'TxtCelular
        '
        Me.TxtCelular.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCelular.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCelular.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCelular.FormattingEnabled = True
        Me.TxtCelular.Location = New System.Drawing.Point(135, 207)
        Me.TxtCelular.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtCelular.Name = "TxtCelular"
        Me.TxtCelular.Size = New System.Drawing.Size(316, 25)
        Me.TxtCelular.TabIndex = 16
        '
        'CbEmpresa
        '
        Me.CbEmpresa.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CbEmpresa.BackColor = System.Drawing.SystemColors.Window
        Me.CbEmpresa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbEmpresa.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CbEmpresa.FormattingEnabled = True
        Me.CbEmpresa.Location = New System.Drawing.Point(135, 327)
        Me.CbEmpresa.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.CbEmpresa.Name = "CbEmpresa"
        Me.CbEmpresa.Size = New System.Drawing.Size(316, 25)
        Me.CbEmpresa.TabIndex = 24
        '
        'LbCodigoEmpresa
        '
        Me.LbCodigoEmpresa.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbCodigoEmpresa.AutoSize = True
        Me.LbCodigoEmpresa.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbCodigoEmpresa.Location = New System.Drawing.Point(3, 328)
        Me.LbCodigoEmpresa.Name = "LbCodigoEmpresa"
        Me.LbCodigoEmpresa.Size = New System.Drawing.Size(109, 19)
        Me.LbCodigoEmpresa.TabIndex = 23
        Me.LbCodigoEmpresa.Text = "Código Empresa"
        '
        'LbTitle1
        '
        Me.LbTitle1.AutoSize = True
        Me.LbTitle1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LbTitle1.Location = New System.Drawing.Point(15, 30)
        Me.LbTitle1.Name = "LbTitle1"
        Me.LbTitle1.Size = New System.Drawing.Size(139, 19)
        Me.LbTitle1.TabIndex = 2
        Me.LbTitle1.Text = "Registro de Personas"
        '
        'LbInfoCliente
        '
        Me.LbInfoCliente.AutoSize = True
        Me.LbInfoCliente.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Italic)
        Me.LbInfoCliente.ForeColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.LbInfoCliente.Location = New System.Drawing.Point(156, 415)
        Me.LbInfoCliente.Name = "LbInfoCliente"
        Me.LbInfoCliente.Size = New System.Drawing.Size(61, 13)
        Me.LbInfoCliente.TabIndex = 4
        Me.LbInfoCliente.Text = "Info Cliente"
        '
        'TxtEmailError
        '
        Me.TxtEmailError.AutoSize = True
        Me.TxtEmailError.Location = New System.Drawing.Point(103, 572)
        Me.TxtEmailError.Name = "TxtEmailError"
        Me.TxtEmailError.Size = New System.Drawing.Size(49, 19)
        Me.TxtEmailError.TabIndex = 15
        Me.TxtEmailError.Text = "Label1"
        Me.TxtEmailError.Visible = False
        '
        'TxtDocumentoError
        '
        Me.TxtDocumentoError.AutoSize = True
        Me.TxtDocumentoError.Location = New System.Drawing.Point(111, 545)
        Me.TxtDocumentoError.Name = "TxtDocumentoError"
        Me.TxtDocumentoError.Size = New System.Drawing.Size(49, 19)
        Me.TxtDocumentoError.TabIndex = 14
        Me.TxtDocumentoError.Text = "Label1"
        Me.TxtDocumentoError.Visible = False
        '
        'TxtApellidosError
        '
        Me.TxtApellidosError.AutoSize = True
        Me.TxtApellidosError.Location = New System.Drawing.Point(16, 584)
        Me.TxtApellidosError.Name = "TxtApellidosError"
        Me.TxtApellidosError.Size = New System.Drawing.Size(49, 19)
        Me.TxtApellidosError.TabIndex = 13
        Me.TxtApellidosError.Text = "Label1"
        Me.TxtApellidosError.Visible = False
        '
        'TxtNombresError
        '
        Me.TxtNombresError.AutoSize = True
        Me.TxtNombresError.Location = New System.Drawing.Point(20, 563)
        Me.TxtNombresError.Name = "TxtNombresError"
        Me.TxtNombresError.Size = New System.Drawing.Size(49, 19)
        Me.TxtNombresError.TabIndex = 12
        Me.TxtNombresError.Text = "Label1"
        Me.TxtNombresError.Visible = False
        '
        'TxtCodigoError
        '
        Me.TxtCodigoError.AutoSize = True
        Me.TxtCodigoError.Location = New System.Drawing.Point(14, 540)
        Me.TxtCodigoError.Name = "TxtCodigoError"
        Me.TxtCodigoError.Size = New System.Drawing.Size(49, 19)
        Me.TxtCodigoError.TabIndex = 11
        Me.TxtCodigoError.Text = "Label1"
        Me.TxtCodigoError.Visible = False
        '
        'TxtCelularError
        '
        Me.TxtCelularError.AutoSize = True
        Me.TxtCelularError.Location = New System.Drawing.Point(111, 591)
        Me.TxtCelularError.Name = "TxtCelularError"
        Me.TxtCelularError.Size = New System.Drawing.Size(49, 19)
        Me.TxtCelularError.TabIndex = 16
        Me.TxtCelularError.Text = "Label1"
        Me.TxtCelularError.Visible = False
        '
        'PersonaFormView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(484, 513)
        Me.Controls.Add(Me.TxtCelularError)
        Me.Controls.Add(Me.TxtEmailError)
        Me.Controls.Add(Me.TxtDocumentoError)
        Me.Controls.Add(Me.TxtApellidosError)
        Me.Controls.Add(Me.TxtNombresError)
        Me.Controls.Add(Me.TxtCodigoError)
        Me.Controls.Add(Me.LbInfoCliente)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.LbTitle1)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Controls.Add(Me.Notify)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "PersonaFormView"
        Me.Opacity = 0.97R
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Notify.ResumeLayout(False)
        Me.Notify.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Notify As TableLayoutPanel
    Friend WithEvents LbMessage As Label
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents LbCodigo As Label
    Friend WithEvents LbNombres As Label
    Friend WithEvents LbApellidos As Label
    Friend WithEvents LbCedula As Label
    Friend WithEvents LbCargo As Label
    Friend WithEvents LbEmail As Label
    Friend WithEvents LbTelefono As Label
    Friend WithEvents LbCelular As Label
    Friend WithEvents TxtCodigo As ComboBox
    Friend WithEvents TxtNombres As ComboBox
    Friend WithEvents TxtApellidos As ComboBox
    Friend WithEvents TxtDocumento As ComboBox
    Friend WithEvents TxtCargo As ComboBox
    Friend WithEvents TxtEmail As ComboBox
    Friend WithEvents TxtTelefono As ComboBox
    Friend WithEvents TxtCelular As ComboBox
    Friend WithEvents LbTitle1 As Label
    Friend WithEvents LbCodigoEmpresa As Label
    Friend WithEvents CbEmpresa As ComboBox
    Friend WithEvents LbInfoCliente As Label
    Friend WithEvents LBCiudad As Label
    Friend WithEvents LbDepto As Label
    Friend WithEvents LbPais As Label
    Friend WithEvents TxtPais As ComboBox
    Friend WithEvents TxtDepartamento As ComboBox
    Friend WithEvents TxtCiudad As ComboBox
    Friend WithEvents TxtEmailError As Label
    Friend WithEvents TxtDocumentoError As Label
    Friend WithEvents TxtApellidosError As Label
    Friend WithEvents TxtNombresError As Label
    Friend WithEvents TxtCodigoError As Label
    Friend WithEvents TxtCelularError As Label
End Class
