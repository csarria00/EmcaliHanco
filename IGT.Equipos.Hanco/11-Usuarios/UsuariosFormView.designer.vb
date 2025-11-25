<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UsuariosFormView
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UsuariosFormView))
        Me.TxtUsuario = New System.Windows.Forms.ComboBox()
        Me.LbUsername = New System.Windows.Forms.Label()
        Me.LbPerfilUsuario = New System.Windows.Forms.Label()
        Me.CbPerfiles = New System.Windows.Forms.ComboBox()
        Me.LbCodigoPersona = New System.Windows.Forms.Label()
        Me.TxtCodigo = New System.Windows.Forms.ComboBox()
        Me.LbPassword1 = New System.Windows.Forms.Label()
        Me.LbPassword2 = New System.Windows.Forms.Label()
        Me.BtnCancelar = New System.Windows.Forms.Button()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.TxtPassword1 = New System.Windows.Forms.TextBox()
        Me.TxtPassword2 = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.LbInfoPersona = New System.Windows.Forms.Label()
        Me.Notify = New System.Windows.Forms.TableLayoutPanel()
        Me.LbMessage = New System.Windows.Forms.Label()
        Me.LbTitle1 = New System.Windows.Forms.Label()
        Me.LbInfoPassword = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Notify.SuspendLayout()
        Me.SuspendLayout()
        '
        'TxtUsuario
        '
        Me.TxtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtUsuario.BackColor = System.Drawing.SystemColors.Window
        Me.TxtUsuario.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TxtUsuario.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtUsuario.FormattingEnabled = True
        Me.TxtUsuario.Location = New System.Drawing.Point(148, 4)
        Me.TxtUsuario.Name = "TxtUsuario"
        Me.TxtUsuario.Size = New System.Drawing.Size(282, 25)
        Me.TxtUsuario.TabIndex = 64
        '
        'LbUsername
        '
        Me.LbUsername.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbUsername.AutoSize = True
        Me.LbUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbUsername.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbUsername.Location = New System.Drawing.Point(3, 8)
        Me.LbUsername.Name = "LbUsername"
        Me.LbUsername.Size = New System.Drawing.Size(127, 19)
        Me.LbUsername.TabIndex = 63
        Me.LbUsername.Text = "Nombre de usuario"
        '
        'LbPerfilUsuario
        '
        Me.LbPerfilUsuario.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbPerfilUsuario.AutoSize = True
        Me.LbPerfilUsuario.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbPerfilUsuario.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbPerfilUsuario.Location = New System.Drawing.Point(3, 43)
        Me.LbPerfilUsuario.Name = "LbPerfilUsuario"
        Me.LbPerfilUsuario.Size = New System.Drawing.Size(106, 19)
        Me.LbPerfilUsuario.TabIndex = 67
        Me.LbPerfilUsuario.Text = "Perfil de usuario"
        '
        'CbPerfiles
        '
        Me.CbPerfiles.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CbPerfiles.BackColor = System.Drawing.SystemColors.Window
        Me.CbPerfiles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbPerfiles.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.CbPerfiles.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CbPerfiles.FormattingEnabled = True
        Me.CbPerfiles.Location = New System.Drawing.Point(148, 39)
        Me.CbPerfiles.Name = "CbPerfiles"
        Me.CbPerfiles.Size = New System.Drawing.Size(282, 25)
        Me.CbPerfiles.TabIndex = 68
        '
        'LbCodigoPersona
        '
        Me.LbCodigoPersona.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbCodigoPersona.AutoSize = True
        Me.LbCodigoPersona.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbCodigoPersona.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbCodigoPersona.Location = New System.Drawing.Point(3, 78)
        Me.LbCodigoPersona.Name = "LbCodigoPersona"
        Me.LbCodigoPersona.Size = New System.Drawing.Size(121, 19)
        Me.LbCodigoPersona.TabIndex = 69
        Me.LbCodigoPersona.Text = "Código de usuario"
        '
        'TxtCodigo
        '
        Me.TxtCodigo.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtCodigo.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCodigo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtCodigo.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TxtCodigo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtCodigo.FormattingEnabled = True
        Me.TxtCodigo.Location = New System.Drawing.Point(148, 74)
        Me.TxtCodigo.Name = "TxtCodigo"
        Me.TxtCodigo.Size = New System.Drawing.Size(282, 25)
        Me.TxtCodigo.TabIndex = 70
        '
        'LbPassword1
        '
        Me.LbPassword1.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbPassword1.AutoSize = True
        Me.LbPassword1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbPassword1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbPassword1.Location = New System.Drawing.Point(3, 148)
        Me.LbPassword1.Name = "LbPassword1"
        Me.LbPassword1.Size = New System.Drawing.Size(79, 19)
        Me.LbPassword1.TabIndex = 71
        Me.LbPassword1.Text = "Contraseña"
        '
        'LbPassword2
        '
        Me.LbPassword2.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbPassword2.AutoSize = True
        Me.LbPassword2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbPassword2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbPassword2.Location = New System.Drawing.Point(3, 183)
        Me.LbPassword2.Name = "LbPassword2"
        Me.LbPassword2.Size = New System.Drawing.Size(136, 19)
        Me.LbPassword2.TabIndex = 73
        Me.LbPassword2.Text = "Confirme contraseña"
        '
        'BtnCancelar
        '
        Me.BtnCancelar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnCancelar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnCancelar.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnCancelar.ForeColor = System.Drawing.Color.White
        Me.BtnCancelar.Location = New System.Drawing.Point(352, 302)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(100, 35)
        Me.BtnCancelar.TabIndex = 76
        Me.BtnCancelar.Text = "Cancelar"
        Me.BtnCancelar.UseVisualStyleBackColor = False
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnGuardar.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnGuardar.ForeColor = System.Drawing.Color.White
        Me.BtnGuardar.Location = New System.Drawing.Point(246, 302)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(100, 35)
        Me.BtnGuardar.TabIndex = 75
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = False
        '
        'TxtPassword1
        '
        Me.TxtPassword1.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtPassword1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TxtPassword1.Location = New System.Drawing.Point(148, 145)
        Me.TxtPassword1.Name = "TxtPassword1"
        Me.TxtPassword1.Size = New System.Drawing.Size(282, 25)
        Me.TxtPassword1.TabIndex = 77
        Me.TxtPassword1.UseSystemPasswordChar = True
        '
        'TxtPassword2
        '
        Me.TxtPassword2.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtPassword2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TxtPassword2.Location = New System.Drawing.Point(148, 180)
        Me.TxtPassword2.Name = "TxtPassword2"
        Me.TxtPassword2.Size = New System.Drawing.Size(282, 25)
        Me.TxtPassword2.TabIndex = 78
        Me.TxtPassword2.UseSystemPasswordChar = True
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.4873!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66.5127!))
        Me.TableLayoutPanel1.Controls.Add(Me.LbUsername, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.LbInfoPersona, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtPassword2, 1, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtPassword1, 1, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.LbPassword1, 0, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.LbPassword2, 0, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtUsuario, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.LbPerfilUsuario, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.CbPerfiles, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.LbCodigoPersona, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtCodigo, 1, 2)
        Me.TableLayoutPanel1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(16, 60)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 6
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(433, 210)
        Me.TableLayoutPanel1.TabIndex = 79
        '
        'LbInfoPersona
        '
        Me.LbInfoPersona.AutoSize = True
        Me.LbInfoPersona.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Italic)
        Me.LbInfoPersona.ForeColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.LbInfoPersona.Location = New System.Drawing.Point(148, 105)
        Me.LbInfoPersona.Name = "LbInfoPersona"
        Me.LbInfoPersona.Size = New System.Drawing.Size(61, 13)
        Me.LbInfoPersona.TabIndex = 81
        Me.LbInfoPersona.Text = "Info Cliente"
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
        Me.Notify.Size = New System.Drawing.Size(464, 22)
        Me.Notify.TabIndex = 80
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
        'LbTitle1
        '
        Me.LbTitle1.AutoSize = True
        Me.LbTitle1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LbTitle1.Location = New System.Drawing.Point(15, 30)
        Me.LbTitle1.Name = "LbTitle1"
        Me.LbTitle1.Size = New System.Drawing.Size(138, 19)
        Me.LbTitle1.TabIndex = 82
        Me.LbTitle1.Text = "Registro de Usuarios"
        '
        'LbInfoPassword
        '
        Me.LbInfoPassword.AutoSize = True
        Me.LbInfoPassword.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Italic)
        Me.LbInfoPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.LbInfoPassword.Location = New System.Drawing.Point(164, 268)
        Me.LbInfoPassword.Name = "LbInfoPassword"
        Me.LbInfoPassword.Size = New System.Drawing.Size(65, 13)
        Me.LbInfoPassword.TabIndex = 83
        Me.LbInfoPassword.Text = "Contraseñas"
        '
        'UsuariosFormView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(464, 361)
        Me.Controls.Add(Me.LbInfoPassword)
        Me.Controls.Add(Me.LbTitle1)
        Me.Controls.Add(Me.Notify)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.BtnCancelar)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Font = New System.Drawing.Font("Segoe UI Semibold", 8.25!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "UsuariosFormView"
        Me.Opacity = 0.96R
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.Notify.ResumeLayout(False)
        Me.Notify.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TxtUsuario As ComboBox
    Friend WithEvents LbUsername As Label
    Friend WithEvents LbPerfilUsuario As Label
    Friend WithEvents CbPerfiles As ComboBox
    Friend WithEvents LbCodigoPersona As Label
    Friend WithEvents TxtCodigo As ComboBox
    Friend WithEvents LbPassword1 As Label
    Friend WithEvents LbPassword2 As Label
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents TxtPassword1 As TextBox
    Friend WithEvents TxtPassword2 As TextBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Notify As TableLayoutPanel
    Friend WithEvents LbMessage As Label
    Friend WithEvents LbInfoPersona As Label
    Friend WithEvents LbTitle1 As Label
    Friend WithEvents LbInfoPassword As Label
End Class
