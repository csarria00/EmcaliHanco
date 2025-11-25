<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AtributoFormView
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AtributoFormView))
        Me.TxtAtributoValue = New System.Windows.Forms.ComboBox()
        Me.LbAtributo = New System.Windows.Forms.Label()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.Notify = New System.Windows.Forms.TableLayoutPanel()
        Me.LbMessage = New System.Windows.Forms.Label()
        Me.TxtDescripcion = New System.Windows.Forms.RichTextBox()
        Me.LbDescripcion = New System.Windows.Forms.Label()
        Me.Notify.SuspendLayout()
        Me.SuspendLayout()
        '
        'TxtAtributoValue
        '
        Me.TxtAtributoValue.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtAtributoValue.BackColor = System.Drawing.SystemColors.Window
        Me.TxtAtributoValue.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TxtAtributoValue.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TxtAtributoValue.FormattingEnabled = True
        Me.TxtAtributoValue.Location = New System.Drawing.Point(128, 36)
        Me.TxtAtributoValue.Name = "TxtAtributoValue"
        Me.TxtAtributoValue.Size = New System.Drawing.Size(200, 25)
        Me.TxtAtributoValue.TabIndex = 3
        '
        'LbAtributo
        '
        Me.LbAtributo.AutoSize = True
        Me.LbAtributo.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbAtributo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbAtributo.Location = New System.Drawing.Point(12, 36)
        Me.LbAtributo.Name = "LbAtributo"
        Me.LbAtributo.Size = New System.Drawing.Size(47, 19)
        Me.LbAtributo.TabIndex = 2
        Me.LbAtributo.Text = "Marca"
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnGuardar.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnGuardar.ForeColor = System.Drawing.Color.White
        Me.BtnGuardar.Location = New System.Drawing.Point(228, 154)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(100, 35)
        Me.BtnGuardar.TabIndex = 6
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = False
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
        Me.Notify.Size = New System.Drawing.Size(344, 22)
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
        'TxtDescripcion
        '
        Me.TxtDescripcion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtDescripcion.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TxtDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtDescripcion.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TxtDescripcion.Location = New System.Drawing.Point(128, 67)
        Me.TxtDescripcion.MaxLength = 50
        Me.TxtDescripcion.Name = "TxtDescripcion"
        Me.TxtDescripcion.Size = New System.Drawing.Size(200, 75)
        Me.TxtDescripcion.TabIndex = 5
        Me.TxtDescripcion.Text = ""
        '
        'LbDescripcion
        '
        Me.LbDescripcion.AutoSize = True
        Me.LbDescripcion.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbDescripcion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LbDescripcion.Location = New System.Drawing.Point(12, 67)
        Me.LbDescripcion.Name = "LbDescripcion"
        Me.LbDescripcion.Size = New System.Drawing.Size(79, 19)
        Me.LbDescripcion.TabIndex = 4
        Me.LbDescripcion.Text = "Descripción"
        '
        'AtributoFormView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(344, 201)
        Me.Controls.Add(Me.LbDescripcion)
        Me.Controls.Add(Me.TxtDescripcion)
        Me.Controls.Add(Me.Notify)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Controls.Add(Me.TxtAtributoValue)
        Me.Controls.Add(Me.LbAtributo)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "AtributoFormView"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Marca de EPP"
        Me.Notify.ResumeLayout(False)
        Me.Notify.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TxtAtributoValue As ComboBox
    Friend WithEvents LbAtributo As Label
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents Notify As TableLayoutPanel
    Friend WithEvents LbMessage As Label
    Friend WithEvents TxtDescripcion As RichTextBox
    Friend WithEvents LbDescripcion As Label
End Class
