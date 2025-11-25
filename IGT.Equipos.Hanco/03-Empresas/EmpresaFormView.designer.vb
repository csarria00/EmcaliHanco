<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EmpresaFormView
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpresaFormView))
        Me.LbPais = New System.Windows.Forms.Label()
        Me.LbDepto = New System.Windows.Forms.Label()
        Me.TxtPais = New System.Windows.Forms.ComboBox()
        Me.LBCiudad = New System.Windows.Forms.Label()
        Me.LbDireccion = New System.Windows.Forms.Label()
        Me.TxtDepartamento = New System.Windows.Forms.ComboBox()
        Me.TxtCiudad = New System.Windows.Forms.ComboBox()
        Me.LbTelefono = New System.Windows.Forms.Label()
        Me.LbNit = New System.Windows.Forms.Label()
        Me.LbRSocial = New System.Windows.Forms.Label()
        Me.LbEmpresa = New System.Windows.Forms.Label()
        Me.TxtDireccion = New System.Windows.Forms.ComboBox()
        Me.TxtTelefono = New System.Windows.Forms.ComboBox()
        Me.TxtNit = New System.Windows.Forms.ComboBox()
        Me.TxtRazonSocial = New System.Windows.Forms.ComboBox()
        Me.TxtEmpresa = New System.Windows.Forms.ComboBox()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.LbTitle1 = New System.Windows.Forms.Label()
        Me.TxtCodigo = New System.Windows.Forms.ComboBox()
        Me.LbCodigo = New System.Windows.Forms.Label()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.TxtApellidos = New System.Windows.Forms.ComboBox()
        Me.TxtNombres = New System.Windows.Forms.ComboBox()
        Me.LbApellidos = New System.Windows.Forms.Label()
        Me.LbNombres = New System.Windows.Forms.Label()
        Me.Notify = New System.Windows.Forms.TableLayoutPanel()
        Me.LbMessage = New System.Windows.Forms.Label()
        Me.TxtCodigoError = New System.Windows.Forms.Label()
        Me.TxtEmpresaError = New System.Windows.Forms.Label()
        Me.TxtRazonSocialError = New System.Windows.Forms.Label()
        Me.TxtNitError = New System.Windows.Forms.Label()
        Me.TxtTelefonoError = New System.Windows.Forms.Label()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.Notify.SuspendLayout()
        Me.SuspendLayout()
        '
        'LbPais
        '
        Me.LbPais.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbPais.AutoSize = True
        Me.LbPais.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbPais.Location = New System.Drawing.Point(3, 316)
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
        Me.LbDepto.Location = New System.Drawing.Point(3, 285)
        Me.LbDepto.Name = "LbDepto"
        Me.LbDepto.Size = New System.Drawing.Size(98, 19)
        Me.LbDepto.TabIndex = 19
        Me.LbDepto.Text = "Departamento"
        '
        'TxtPais
        '
        Me.TxtPais.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtPais.BackColor = System.Drawing.SystemColors.Window
        Me.TxtPais.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtPais.FormattingEnabled = True
        Me.TxtPais.Location = New System.Drawing.Point(139, 314)
        Me.TxtPais.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtPais.Name = "TxtPais"
        Me.TxtPais.Size = New System.Drawing.Size(318, 25)
        Me.TxtPais.TabIndex = 22
        '
        'LBCiudad
        '
        Me.LBCiudad.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LBCiudad.AutoSize = True
        Me.LBCiudad.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBCiudad.Location = New System.Drawing.Point(3, 254)
        Me.LBCiudad.Name = "LBCiudad"
        Me.LBCiudad.Size = New System.Drawing.Size(52, 19)
        Me.LBCiudad.TabIndex = 17
        Me.LBCiudad.Text = "Ciudad"
        '
        'LbDireccion
        '
        Me.LbDireccion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbDireccion.AutoSize = True
        Me.LbDireccion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbDireccion.Location = New System.Drawing.Point(3, 223)
        Me.LbDireccion.Name = "LbDireccion"
        Me.LbDireccion.Size = New System.Drawing.Size(65, 19)
        Me.LbDireccion.TabIndex = 15
        Me.LbDireccion.Text = "Dirección"
        '
        'TxtDepartamento
        '
        Me.TxtDepartamento.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtDepartamento.BackColor = System.Drawing.SystemColors.Window
        Me.TxtDepartamento.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtDepartamento.FormattingEnabled = True
        Me.TxtDepartamento.Location = New System.Drawing.Point(139, 283)
        Me.TxtDepartamento.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtDepartamento.Name = "TxtDepartamento"
        Me.TxtDepartamento.Size = New System.Drawing.Size(318, 25)
        Me.TxtDepartamento.TabIndex = 20
        '
        'TxtCiudad
        '
        Me.TxtCiudad.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCiudad.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCiudad.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCiudad.FormattingEnabled = True
        Me.TxtCiudad.Location = New System.Drawing.Point(139, 252)
        Me.TxtCiudad.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtCiudad.Name = "TxtCiudad"
        Me.TxtCiudad.Size = New System.Drawing.Size(318, 25)
        Me.TxtCiudad.TabIndex = 18
        '
        'LbTelefono
        '
        Me.LbTelefono.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbTelefono.AutoSize = True
        Me.LbTelefono.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbTelefono.Location = New System.Drawing.Point(3, 192)
        Me.LbTelefono.Name = "LbTelefono"
        Me.LbTelefono.Size = New System.Drawing.Size(116, 19)
        Me.LbTelefono.TabIndex = 13
        Me.LbTelefono.Text = "Teléfono empresa"
        '
        'LbNit
        '
        Me.LbNit.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbNit.AutoSize = True
        Me.LbNit.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbNit.Location = New System.Drawing.Point(3, 99)
        Me.LbNit.Name = "LbNit"
        Me.LbNit.Size = New System.Drawing.Size(30, 19)
        Me.LbNit.TabIndex = 7
        Me.LbNit.Text = "NIT"
        '
        'LbRSocial
        '
        Me.LbRSocial.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbRSocial.AutoSize = True
        Me.LbRSocial.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbRSocial.Location = New System.Drawing.Point(3, 68)
        Me.LbRSocial.Name = "LbRSocial"
        Me.LbRSocial.Size = New System.Drawing.Size(84, 19)
        Me.LbRSocial.TabIndex = 5
        Me.LbRSocial.Text = "Razón Social"
        '
        'LbEmpresa
        '
        Me.LbEmpresa.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbEmpresa.AutoSize = True
        Me.LbEmpresa.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbEmpresa.Location = New System.Drawing.Point(3, 37)
        Me.LbEmpresa.Name = "LbEmpresa"
        Me.LbEmpresa.Size = New System.Drawing.Size(61, 19)
        Me.LbEmpresa.TabIndex = 3
        Me.LbEmpresa.Text = "Empresa"
        '
        'TxtDireccion
        '
        Me.TxtDireccion.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtDireccion.BackColor = System.Drawing.SystemColors.Window
        Me.TxtDireccion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtDireccion.FormattingEnabled = True
        Me.TxtDireccion.Location = New System.Drawing.Point(139, 221)
        Me.TxtDireccion.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtDireccion.Name = "TxtDireccion"
        Me.TxtDireccion.Size = New System.Drawing.Size(318, 25)
        Me.TxtDireccion.TabIndex = 16
        '
        'TxtTelefono
        '
        Me.TxtTelefono.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtTelefono.BackColor = System.Drawing.SystemColors.Window
        Me.TxtTelefono.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtTelefono.FormattingEnabled = True
        Me.TxtTelefono.Location = New System.Drawing.Point(139, 190)
        Me.TxtTelefono.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtTelefono.Name = "TxtTelefono"
        Me.TxtTelefono.Size = New System.Drawing.Size(318, 25)
        Me.TxtTelefono.TabIndex = 14
        '
        'TxtNit
        '
        Me.TxtNit.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtNit.BackColor = System.Drawing.SystemColors.Window
        Me.TxtNit.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtNit.FormattingEnabled = True
        Me.TxtNit.Location = New System.Drawing.Point(139, 97)
        Me.TxtNit.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtNit.Name = "TxtNit"
        Me.TxtNit.Size = New System.Drawing.Size(318, 25)
        Me.TxtNit.TabIndex = 8
        '
        'TxtRazonSocial
        '
        Me.TxtRazonSocial.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtRazonSocial.BackColor = System.Drawing.SystemColors.Window
        Me.TxtRazonSocial.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtRazonSocial.FormattingEnabled = True
        Me.TxtRazonSocial.Location = New System.Drawing.Point(139, 66)
        Me.TxtRazonSocial.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtRazonSocial.Name = "TxtRazonSocial"
        Me.TxtRazonSocial.Size = New System.Drawing.Size(318, 25)
        Me.TxtRazonSocial.TabIndex = 6
        '
        'TxtEmpresa
        '
        Me.TxtEmpresa.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtEmpresa.BackColor = System.Drawing.SystemColors.Window
        Me.TxtEmpresa.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtEmpresa.FormattingEnabled = True
        Me.TxtEmpresa.Location = New System.Drawing.Point(139, 35)
        Me.TxtEmpresa.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtEmpresa.Name = "TxtEmpresa"
        Me.TxtEmpresa.Size = New System.Drawing.Size(318, 25)
        Me.TxtEmpresa.TabIndex = 4
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnGuardar.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnGuardar.ForeColor = System.Drawing.Color.White
        Me.BtnGuardar.Location = New System.Drawing.Point(372, 433)
        Me.BtnGuardar.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(100, 35)
        Me.BtnGuardar.TabIndex = 5
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = False
        '
        'LbTitle1
        '
        Me.LbTitle1.AutoSize = True
        Me.LbTitle1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LbTitle1.Location = New System.Drawing.Point(8, 30)
        Me.LbTitle1.Name = "LbTitle1"
        Me.LbTitle1.Size = New System.Drawing.Size(142, 19)
        Me.LbTitle1.TabIndex = 1
        Me.LbTitle1.Text = "Registro de Empresas"
        '
        'TxtCodigo
        '
        Me.TxtCodigo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCodigo.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCodigo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCodigo.FormattingEnabled = True
        Me.TxtCodigo.Location = New System.Drawing.Point(139, 4)
        Me.TxtCodigo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtCodigo.Name = "TxtCodigo"
        Me.TxtCodigo.Size = New System.Drawing.Size(318, 25)
        Me.TxtCodigo.TabIndex = 2
        '
        'LbCodigo
        '
        Me.LbCodigo.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbCodigo.AutoSize = True
        Me.LbCodigo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbCodigo.Location = New System.Drawing.Point(3, 6)
        Me.LbCodigo.Name = "LbCodigo"
        Me.LbCodigo.Size = New System.Drawing.Size(53, 19)
        Me.LbCodigo.TabIndex = 1
        Me.LbCodigo.Text = "Código"
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel2.ColumnCount = 2
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29.76939!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70.23061!))
        Me.TableLayoutPanel2.Controls.Add(Me.TxtApellidos, 1, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtNombres, 1, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.LbApellidos, 0, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.LbNombres, 0, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.LbCodigo, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LbEmpresa, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtCodigo, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LbRSocial, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtEmpresa, 1, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtRazonSocial, 1, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtNit, 1, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtPais, 1, 10)
        Me.TableLayoutPanel2.Controls.Add(Me.LbPais, 0, 10)
        Me.TableLayoutPanel2.Controls.Add(Me.LbDepto, 0, 9)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtDepartamento, 1, 9)
        Me.TableLayoutPanel2.Controls.Add(Me.LBCiudad, 0, 8)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtCiudad, 1, 8)
        Me.TableLayoutPanel2.Controls.Add(Me.LbDireccion, 0, 7)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtDireccion, 1, 7)
        Me.TableLayoutPanel2.Controls.Add(Me.LbTelefono, 0, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.TxtTelefono, 1, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.LbNit, 0, 3)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(12, 60)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 11
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.09091!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.09091!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.09091!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.09091!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.09091!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.09091!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.09091!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.09091!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.09091!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.09091!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.09091!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(460, 342)
        Me.TableLayoutPanel2.TabIndex = 2
        '
        'TxtApellidos
        '
        Me.TxtApellidos.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtApellidos.BackColor = System.Drawing.SystemColors.Window
        Me.TxtApellidos.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtApellidos.FormattingEnabled = True
        Me.TxtApellidos.Location = New System.Drawing.Point(139, 159)
        Me.TxtApellidos.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtApellidos.Name = "TxtApellidos"
        Me.TxtApellidos.Size = New System.Drawing.Size(318, 25)
        Me.TxtApellidos.TabIndex = 12
        '
        'TxtNombres
        '
        Me.TxtNombres.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtNombres.BackColor = System.Drawing.SystemColors.Window
        Me.TxtNombres.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtNombres.FormattingEnabled = True
        Me.TxtNombres.Location = New System.Drawing.Point(139, 128)
        Me.TxtNombres.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TxtNombres.Name = "TxtNombres"
        Me.TxtNombres.Size = New System.Drawing.Size(318, 25)
        Me.TxtNombres.TabIndex = 10
        '
        'LbApellidos
        '
        Me.LbApellidos.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbApellidos.AutoSize = True
        Me.LbApellidos.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbApellidos.Location = New System.Drawing.Point(3, 161)
        Me.LbApellidos.Name = "LbApellidos"
        Me.LbApellidos.Size = New System.Drawing.Size(64, 19)
        Me.LbApellidos.TabIndex = 11
        Me.LbApellidos.Text = "Apellidos"
        '
        'LbNombres
        '
        Me.LbNombres.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbNombres.AutoSize = True
        Me.LbNombres.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbNombres.Location = New System.Drawing.Point(3, 130)
        Me.LbNombres.Name = "LbNombres"
        Me.LbNombres.Size = New System.Drawing.Size(65, 19)
        Me.LbNombres.TabIndex = 9
        Me.LbNombres.Text = "Nombres"
        '
        'Notify
        '
        Me.Notify.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.Notify.ColumnCount = 1
        Me.Notify.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.Notify.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.Notify.Controls.Add(Me.LbMessage, 0, 0)
        Me.Notify.Dock = System.Windows.Forms.DockStyle.Top
        Me.Notify.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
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
        'TxtCodigoError
        '
        Me.TxtCodigoError.AutoSize = True
        Me.TxtCodigoError.Location = New System.Drawing.Point(18, 554)
        Me.TxtCodigoError.Name = "TxtCodigoError"
        Me.TxtCodigoError.Size = New System.Drawing.Size(49, 19)
        Me.TxtCodigoError.TabIndex = 6
        Me.TxtCodigoError.Text = "Label1"
        Me.TxtCodigoError.Visible = False
        '
        'TxtEmpresaError
        '
        Me.TxtEmpresaError.AutoSize = True
        Me.TxtEmpresaError.Location = New System.Drawing.Point(18, 573)
        Me.TxtEmpresaError.Name = "TxtEmpresaError"
        Me.TxtEmpresaError.Size = New System.Drawing.Size(49, 19)
        Me.TxtEmpresaError.TabIndex = 7
        Me.TxtEmpresaError.Text = "Label1"
        Me.TxtEmpresaError.Visible = False
        '
        'TxtRazonSocialError
        '
        Me.TxtRazonSocialError.AutoSize = True
        Me.TxtRazonSocialError.Location = New System.Drawing.Point(18, 592)
        Me.TxtRazonSocialError.Name = "TxtRazonSocialError"
        Me.TxtRazonSocialError.Size = New System.Drawing.Size(49, 19)
        Me.TxtRazonSocialError.TabIndex = 8
        Me.TxtRazonSocialError.Text = "Label1"
        Me.TxtRazonSocialError.Visible = False
        '
        'TxtNitError
        '
        Me.TxtNitError.AutoSize = True
        Me.TxtNitError.Location = New System.Drawing.Point(70, 554)
        Me.TxtNitError.Name = "TxtNitError"
        Me.TxtNitError.Size = New System.Drawing.Size(49, 19)
        Me.TxtNitError.TabIndex = 9
        Me.TxtNitError.Text = "Label1"
        Me.TxtNitError.Visible = False
        '
        'TxtTelefonoError
        '
        Me.TxtTelefonoError.AutoSize = True
        Me.TxtTelefonoError.Location = New System.Drawing.Point(70, 573)
        Me.TxtTelefonoError.Name = "TxtTelefonoError"
        Me.TxtTelefonoError.Size = New System.Drawing.Size(49, 19)
        Me.TxtTelefonoError.TabIndex = 10
        Me.TxtTelefonoError.Text = "Label1"
        Me.TxtTelefonoError.Visible = False
        '
        'EmpresaFormView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(484, 481)
        Me.Controls.Add(Me.TxtTelefonoError)
        Me.Controls.Add(Me.TxtNitError)
        Me.Controls.Add(Me.TxtRazonSocialError)
        Me.Controls.Add(Me.TxtEmpresaError)
        Me.Controls.Add(Me.TxtCodigoError)
        Me.Controls.Add(Me.Notify)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Controls.Add(Me.LbTitle1)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ForeColor = System.Drawing.SystemColors.ControlText
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "EmpresaFormView"
        Me.Opacity = 0.97R
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel2.PerformLayout()
        Me.Notify.ResumeLayout(False)
        Me.Notify.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LbPais As Label
    Friend WithEvents LbDepto As Label
    Friend WithEvents TxtPais As ComboBox
    Friend WithEvents LBCiudad As Label
    Friend WithEvents LbDireccion As Label
    Friend WithEvents TxtDepartamento As ComboBox
    Friend WithEvents TxtCiudad As ComboBox
    Friend WithEvents LbTelefono As Label
    Friend WithEvents LbNit As Label
    Friend WithEvents LbRSocial As Label
    Friend WithEvents LbEmpresa As Label
    Friend WithEvents TxtDireccion As ComboBox
    Friend WithEvents TxtTelefono As ComboBox
    Friend WithEvents TxtNit As ComboBox
    Friend WithEvents TxtRazonSocial As ComboBox
    Friend WithEvents TxtEmpresa As ComboBox
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents LbTitle1 As Label
    Friend WithEvents TxtCodigo As ComboBox
    Friend WithEvents LbCodigo As Label
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Notify As TableLayoutPanel
    Friend WithEvents LbMessage As Label
    Friend WithEvents TxtApellidos As ComboBox
    Friend WithEvents TxtNombres As ComboBox
    Friend WithEvents LbApellidos As Label
    Friend WithEvents LbNombres As Label
    Friend WithEvents TxtCodigoError As Label
    Friend WithEvents TxtEmpresaError As Label
    Friend WithEvents TxtRazonSocialError As Label
    Friend WithEvents TxtNitError As Label
    Friend WithEvents TxtTelefonoError As Label
End Class
