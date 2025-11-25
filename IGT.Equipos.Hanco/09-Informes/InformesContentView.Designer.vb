<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InformesContentView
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(InformesContentView))
        Me.BtnActualizar = New System.Windows.Forms.Button()
        Me.LbContentTitle = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.CrearNuevoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GenerarUnicoToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.GenerarMultiplesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AprobarInformeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VisualizarInformeToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.EntregarInformeToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ExportarToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ArchivoTextToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ArchivoTextSelectedToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ArchivoCSVToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ArchivoCSVSelectedToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.CopiarToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EliminarToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.DetallesToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.BtnNuevo = New System.Windows.Forms.Button()
        Me.TbBuscar = New System.Windows.Forms.TextBox()
        Me.LbBucar = New System.Windows.Forms.Label()
        Me.LbLinkRoute = New System.Windows.Forms.LinkLabel()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnActualizar
        '
        Me.BtnActualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnActualizar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnActualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnActualizar.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnActualizar.ForeColor = System.Drawing.Color.White
        Me.BtnActualizar.Location = New System.Drawing.Point(906, 13)
        Me.BtnActualizar.Name = "BtnActualizar"
        Me.BtnActualizar.Size = New System.Drawing.Size(70, 25)
        Me.BtnActualizar.TabIndex = 4
        Me.BtnActualizar.Text = "Actualizar"
        Me.BtnActualizar.UseVisualStyleBackColor = False
        Me.BtnActualizar.Visible = False
        '
        'LbContentTitle
        '
        Me.LbContentTitle.AutoSize = True
        Me.LbContentTitle.BackColor = System.Drawing.Color.White
        Me.LbContentTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LbContentTitle.ForeColor = System.Drawing.Color.Black
        Me.LbContentTitle.Location = New System.Drawing.Point(12, 9)
        Me.LbContentTitle.Name = "LbContentTitle"
        Me.LbContentTitle.Size = New System.Drawing.Size(64, 19)
        Me.LbContentTitle.TabIndex = 1
        Me.LbContentTitle.Text = "Informes"
        Me.LbContentTitle.Visible = False
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.ColumnHeadersHeight = 65
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView1.ContextMenuStrip = Me.ContextMenuStrip1
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(12, 50)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.DataGridView1.RowsDefaultCellStyle = DataGridViewCellStyle5
        Me.DataGridView1.RowTemplate.Height = 24
        Me.DataGridView1.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(1040, 380)
        Me.DataGridView1.TabIndex = 6
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CrearNuevoToolStripMenuItem, Me.GenerarUnicoToolStrip, Me.GenerarMultiplesToolStripMenuItem, Me.AprobarInformeToolStripMenuItem, Me.VisualizarInformeToolStrip, Me.EntregarInformeToolStrip, Me.ToolStripSeparator1, Me.ExportarToolStrip, Me.ToolStripSeparator2, Me.CopiarToolStrip, Me.EditarToolStripMenuItem, Me.EliminarToolStrip, Me.ToolStripSeparator3, Me.DetallesToolStrip})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(192, 264)
        '
        'CrearNuevoToolStripMenuItem
        '
        Me.CrearNuevoToolStripMenuItem.Enabled = False
        Me.CrearNuevoToolStripMenuItem.Name = "CrearNuevoToolStripMenuItem"
        Me.CrearNuevoToolStripMenuItem.Size = New System.Drawing.Size(191, 22)
        Me.CrearNuevoToolStripMenuItem.Text = "Crear nuevo elemento"
        Me.CrearNuevoToolStripMenuItem.Visible = False
        '
        'GenerarUnicoToolStrip
        '
        Me.GenerarUnicoToolStrip.Enabled = False
        Me.GenerarUnicoToolStrip.Name = "GenerarUnicoToolStrip"
        Me.GenerarUnicoToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.GenerarUnicoToolStrip.Text = "Generar solicitud"
        Me.GenerarUnicoToolStrip.Visible = False
        '
        'GenerarMultiplesToolStripMenuItem
        '
        Me.GenerarMultiplesToolStripMenuItem.Enabled = False
        Me.GenerarMultiplesToolStripMenuItem.Name = "GenerarMultiplesToolStripMenuItem"
        Me.GenerarMultiplesToolStripMenuItem.Size = New System.Drawing.Size(191, 22)
        Me.GenerarMultiplesToolStripMenuItem.Text = "Generar solicitudes"
        Me.GenerarMultiplesToolStripMenuItem.Visible = False
        '
        'AprobarInformeToolStripMenuItem
        '
        Me.AprobarInformeToolStripMenuItem.Name = "AprobarInformeToolStripMenuItem"
        Me.AprobarInformeToolStripMenuItem.Size = New System.Drawing.Size(191, 22)
        Me.AprobarInformeToolStripMenuItem.Text = "Aprobar informe"
        '
        'VisualizarInformeToolStrip
        '
        Me.VisualizarInformeToolStrip.Name = "VisualizarInformeToolStrip"
        Me.VisualizarInformeToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.VisualizarInformeToolStrip.Text = "Visualizar informe"
        '
        'EntregarInformeToolStrip
        '
        Me.EntregarInformeToolStrip.Enabled = False
        Me.EntregarInformeToolStrip.Name = "EntregarInformeToolStrip"
        Me.EntregarInformeToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.EntregarInformeToolStrip.Text = "Entregar informe"
        Me.EntregarInformeToolStrip.Visible = False
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(188, 6)
        '
        'ExportarToolStrip
        '
        Me.ExportarToolStrip.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ArchivoTextToolStrip, Me.ArchivoTextSelectedToolStrip, Me.ArchivoCSVToolStrip, Me.ArchivoCSVSelectedToolStrip})
        Me.ExportarToolStrip.Name = "ExportarToolStrip"
        Me.ExportarToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.ExportarToolStrip.Text = "Exportar"
        '
        'ArchivoTextToolStrip
        '
        Me.ArchivoTextToolStrip.Name = "ArchivoTextToolStrip"
        Me.ArchivoTextToolStrip.Size = New System.Drawing.Size(333, 22)
        Me.ArchivoTextToolStrip.Text = "Archivo de texto *.txt"
        '
        'ArchivoTextSelectedToolStrip
        '
        Me.ArchivoTextSelectedToolStrip.Name = "ArchivoTextSelectedToolStrip"
        Me.ArchivoTextSelectedToolStrip.Size = New System.Drawing.Size(333, 22)
        Me.ArchivoTextSelectedToolStrip.Text = "Archivo de texto *.txt (seleccionado)"
        '
        'ArchivoCSVToolStrip
        '
        Me.ArchivoCSVToolStrip.Name = "ArchivoCSVToolStrip"
        Me.ArchivoCSVToolStrip.Size = New System.Drawing.Size(333, 22)
        Me.ArchivoCSVToolStrip.Text = "Archivo separado por comas *.csv"
        '
        'ArchivoCSVSelectedToolStrip
        '
        Me.ArchivoCSVSelectedToolStrip.Name = "ArchivoCSVSelectedToolStrip"
        Me.ArchivoCSVSelectedToolStrip.Size = New System.Drawing.Size(333, 22)
        Me.ArchivoCSVSelectedToolStrip.Text = "Archivo separado por comas *.csv (seleccionado)"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(188, 6)
        '
        'CopiarToolStrip
        '
        Me.CopiarToolStrip.Name = "CopiarToolStrip"
        Me.CopiarToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.CopiarToolStrip.Text = "Copiar"
        '
        'EditarToolStripMenuItem
        '
        Me.EditarToolStripMenuItem.Name = "EditarToolStripMenuItem"
        Me.EditarToolStripMenuItem.Size = New System.Drawing.Size(191, 22)
        Me.EditarToolStripMenuItem.Text = "Editar"
        '
        'EliminarToolStrip
        '
        Me.EliminarToolStrip.Enabled = False
        Me.EliminarToolStrip.Name = "EliminarToolStrip"
        Me.EliminarToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.EliminarToolStrip.Text = "Eliminar"
        Me.EliminarToolStrip.Visible = False
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(188, 6)
        Me.ToolStripSeparator3.Visible = False
        '
        'DetallesToolStrip
        '
        Me.DetallesToolStrip.Enabled = False
        Me.DetallesToolStrip.Name = "DetallesToolStrip"
        Me.DetallesToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.DetallesToolStrip.Text = "Detalles"
        Me.DetallesToolStrip.Visible = False
        '
        'BtnNuevo
        '
        Me.BtnNuevo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNuevo.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnNuevo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnNuevo.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnNuevo.ForeColor = System.Drawing.Color.White
        Me.BtnNuevo.Location = New System.Drawing.Point(982, 13)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.Size = New System.Drawing.Size(70, 25)
        Me.BtnNuevo.TabIndex = 5
        Me.BtnNuevo.Text = "Nuevo"
        Me.BtnNuevo.UseVisualStyleBackColor = False
        Me.BtnNuevo.Visible = False
        '
        'TbBuscar
        '
        Me.TbBuscar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TbBuscar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TbBuscar.Location = New System.Drawing.Point(600, 13)
        Me.TbBuscar.Name = "TbBuscar"
        Me.TbBuscar.Size = New System.Drawing.Size(300, 25)
        Me.TbBuscar.TabIndex = 3
        Me.TbBuscar.Visible = False
        '
        'LbBucar
        '
        Me.LbBucar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LbBucar.AutoSize = True
        Me.LbBucar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbBucar.Location = New System.Drawing.Point(542, 16)
        Me.LbBucar.Name = "LbBucar"
        Me.LbBucar.Size = New System.Drawing.Size(52, 19)
        Me.LbBucar.TabIndex = 2
        Me.LbBucar.Text = "Buscar:"
        Me.LbBucar.Visible = False
        '
        'LbLinkRoute
        '
        Me.LbLinkRoute.AutoSize = True
        Me.LbLinkRoute.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.LbLinkRoute.Location = New System.Drawing.Point(12, 31)
        Me.LbLinkRoute.Name = "LbLinkRoute"
        Me.LbLinkRoute.Size = New System.Drawing.Size(23, 15)
        Me.LbLinkRoute.TabIndex = 12
        Me.LbLinkRoute.TabStop = True
        Me.LbLinkRoute.Text = "C:/"
        Me.LbLinkRoute.Visible = False
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"Guantes", "Mantas", "Cobertores", "Botas"})
        Me.ComboBox1.Location = New System.Drawing.Point(96, 9)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(154, 21)
        Me.ComboBox1.TabIndex = 16
        '
        'InformesView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1064, 441)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.LbLinkRoute)
        Me.Controls.Add(Me.BtnActualizar)
        Me.Controls.Add(Me.LbContentTitle)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.TbBuscar)
        Me.Controls.Add(Me.LbBucar)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "InformesView"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EnsayosInformesContentView"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnActualizar As Button
    Friend WithEvents LbContentTitle As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents CrearNuevoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GenerarUnicoToolStrip As ToolStripMenuItem
    Friend WithEvents GenerarMultiplesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AprobarInformeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualizarInformeToolStrip As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ExportarToolStrip As ToolStripMenuItem
    Friend WithEvents ArchivoTextToolStrip As ToolStripMenuItem
    Friend WithEvents ArchivoTextSelectedToolStrip As ToolStripMenuItem
    Friend WithEvents ArchivoCSVToolStrip As ToolStripMenuItem
    Friend WithEvents ArchivoCSVSelectedToolStrip As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents CopiarToolStrip As ToolStripMenuItem
    Friend WithEvents EditarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EliminarToolStrip As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents DetallesToolStrip As ToolStripMenuItem
    Friend WithEvents BtnNuevo As Button
    Friend WithEvents TbBuscar As TextBox
    Friend WithEvents LbBucar As Label
    Friend WithEvents EntregarInformeToolStrip As ToolStripMenuItem
    Friend WithEvents LbLinkRoute As LinkLabel
    Friend WithEvents ComboBox1 As ComboBox
End Class
