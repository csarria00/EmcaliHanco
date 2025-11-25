<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SensoresContentView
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SensoresContentView))
        Me.LbLinkRoute = New System.Windows.Forms.LinkLabel()
        Me.BtnToday = New System.Windows.Forms.Button()
        Me.DetallesToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.EliminarToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CopiarToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ArchivoCSVSelectedToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ArchivoCSVToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.LbBucar = New System.Windows.Forms.Label()
        Me.ArchivoTextSelectedToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportarToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ArchivoTextToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.VisualizarInformeToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.AprobarInformeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GenerarMultiplesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GenerarUnicoToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.CrearNuevoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.LbContentTitle = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.BtnActualizar = New System.Windows.Forms.Button()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.BtnSearch = New System.Windows.Forms.Button()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LbLinkRoute
        '
        Me.LbLinkRoute.AutoSize = True
        Me.LbLinkRoute.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.LbLinkRoute.Location = New System.Drawing.Point(12, 32)
        Me.LbLinkRoute.Name = "LbLinkRoute"
        Me.LbLinkRoute.Size = New System.Drawing.Size(23, 15)
        Me.LbLinkRoute.TabIndex = 17
        Me.LbLinkRoute.TabStop = True
        Me.LbLinkRoute.Text = "C:/"
        Me.LbLinkRoute.Visible = False
        '
        'BtnToday
        '
        Me.BtnToday.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnToday.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnToday.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnToday.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnToday.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnToday.ForeColor = System.Drawing.Color.White
        Me.BtnToday.Location = New System.Drawing.Point(982, 14)
        Me.BtnToday.Name = "BtnToday"
        Me.BtnToday.Size = New System.Drawing.Size(70, 25)
        Me.BtnToday.TabIndex = 15
        Me.BtnToday.Text = "Hoy"
        Me.BtnToday.UseVisualStyleBackColor = False
        '
        'DetallesToolStrip
        '
        Me.DetallesToolStrip.Enabled = False
        Me.DetallesToolStrip.Name = "DetallesToolStrip"
        Me.DetallesToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.DetallesToolStrip.Text = "Detalles"
        Me.DetallesToolStrip.Visible = False
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(188, 6)
        Me.ToolStripSeparator3.Visible = False
        '
        'EliminarToolStrip
        '
        Me.EliminarToolStrip.Enabled = False
        Me.EliminarToolStrip.Name = "EliminarToolStrip"
        Me.EliminarToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.EliminarToolStrip.Text = "Eliminar"
        Me.EliminarToolStrip.Visible = False
        '
        'EditarToolStripMenuItem
        '
        Me.EditarToolStripMenuItem.Enabled = False
        Me.EditarToolStripMenuItem.Name = "EditarToolStripMenuItem"
        Me.EditarToolStripMenuItem.Size = New System.Drawing.Size(191, 22)
        Me.EditarToolStripMenuItem.Text = "Editar"
        Me.EditarToolStripMenuItem.Visible = False
        '
        'CopiarToolStrip
        '
        Me.CopiarToolStrip.Name = "CopiarToolStrip"
        Me.CopiarToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.CopiarToolStrip.Text = "Copiar"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(188, 6)
        '
        'ArchivoCSVSelectedToolStrip
        '
        Me.ArchivoCSVSelectedToolStrip.Name = "ArchivoCSVSelectedToolStrip"
        Me.ArchivoCSVSelectedToolStrip.Size = New System.Drawing.Size(333, 22)
        Me.ArchivoCSVSelectedToolStrip.Text = "Archivo separado por comas *.csv (seleccionado)"
        '
        'ArchivoCSVToolStrip
        '
        Me.ArchivoCSVToolStrip.Name = "ArchivoCSVToolStrip"
        Me.ArchivoCSVToolStrip.Size = New System.Drawing.Size(333, 22)
        Me.ArchivoCSVToolStrip.Text = "Archivo separado por comas *.csv"
        '
        'LbBucar
        '
        Me.LbBucar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LbBucar.AutoSize = True
        Me.LbBucar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbBucar.Location = New System.Drawing.Point(390, 17)
        Me.LbBucar.Name = "LbBucar"
        Me.LbBucar.Size = New System.Drawing.Size(50, 19)
        Me.LbBucar.TabIndex = 12
        Me.LbBucar.Text = "Desde:"
        '
        'ArchivoTextSelectedToolStrip
        '
        Me.ArchivoTextSelectedToolStrip.Name = "ArchivoTextSelectedToolStrip"
        Me.ArchivoTextSelectedToolStrip.Size = New System.Drawing.Size(333, 22)
        Me.ArchivoTextSelectedToolStrip.Text = "Archivo de texto *.txt (seleccionado)"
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
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(188, 6)
        '
        'VisualizarInformeToolStrip
        '
        Me.VisualizarInformeToolStrip.Enabled = False
        Me.VisualizarInformeToolStrip.Name = "VisualizarInformeToolStrip"
        Me.VisualizarInformeToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.VisualizarInformeToolStrip.Text = "Visualizar informe"
        Me.VisualizarInformeToolStrip.Visible = False
        '
        'AprobarInformeToolStripMenuItem
        '
        Me.AprobarInformeToolStripMenuItem.Enabled = False
        Me.AprobarInformeToolStripMenuItem.Name = "AprobarInformeToolStripMenuItem"
        Me.AprobarInformeToolStripMenuItem.Size = New System.Drawing.Size(191, 22)
        Me.AprobarInformeToolStripMenuItem.Text = "Aprobar informe"
        Me.AprobarInformeToolStripMenuItem.Visible = False
        '
        'GenerarMultiplesToolStripMenuItem
        '
        Me.GenerarMultiplesToolStripMenuItem.Enabled = False
        Me.GenerarMultiplesToolStripMenuItem.Name = "GenerarMultiplesToolStripMenuItem"
        Me.GenerarMultiplesToolStripMenuItem.Size = New System.Drawing.Size(191, 22)
        Me.GenerarMultiplesToolStripMenuItem.Text = "Generar solicitudes"
        Me.GenerarMultiplesToolStripMenuItem.Visible = False
        '
        'GenerarUnicoToolStrip
        '
        Me.GenerarUnicoToolStrip.Enabled = False
        Me.GenerarUnicoToolStrip.Name = "GenerarUnicoToolStrip"
        Me.GenerarUnicoToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.GenerarUnicoToolStrip.Text = "Generar solicitud"
        Me.GenerarUnicoToolStrip.Visible = False
        '
        'CrearNuevoToolStripMenuItem
        '
        Me.CrearNuevoToolStripMenuItem.Enabled = False
        Me.CrearNuevoToolStripMenuItem.Name = "CrearNuevoToolStripMenuItem"
        Me.CrearNuevoToolStripMenuItem.Size = New System.Drawing.Size(191, 22)
        Me.CrearNuevoToolStripMenuItem.Text = "Crear nuevo elemento"
        Me.CrearNuevoToolStripMenuItem.Visible = False
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CrearNuevoToolStripMenuItem, Me.GenerarUnicoToolStrip, Me.GenerarMultiplesToolStripMenuItem, Me.AprobarInformeToolStripMenuItem, Me.VisualizarInformeToolStrip, Me.ToolStripSeparator1, Me.ExportarToolStrip, Me.ToolStripSeparator2, Me.CopiarToolStrip, Me.EditarToolStripMenuItem, Me.EliminarToolStrip, Me.ToolStripSeparator3, Me.DetallesToolStrip})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(192, 242)
        '
        'LbContentTitle
        '
        Me.LbContentTitle.AutoSize = True
        Me.LbContentTitle.BackColor = System.Drawing.Color.White
        Me.LbContentTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.LbContentTitle.ForeColor = System.Drawing.Color.Black
        Me.LbContentTitle.Location = New System.Drawing.Point(12, 10)
        Me.LbContentTitle.Name = "LbContentTitle"
        Me.LbContentTitle.Size = New System.Drawing.Size(76, 21)
        Me.LbContentTitle.TabIndex = 11
        Me.LbContentTitle.Text = "Sensores"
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
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 8.0!)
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
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(12, 51)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 8.0!)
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
        Me.DataGridView1.TabIndex = 16
        '
        'BtnActualizar
        '
        Me.BtnActualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnActualizar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnActualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnActualizar.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnActualizar.ForeColor = System.Drawing.Color.White
        Me.BtnActualizar.Location = New System.Drawing.Point(906, 14)
        Me.BtnActualizar.Name = "BtnActualizar"
        Me.BtnActualizar.Size = New System.Drawing.Size(70, 25)
        Me.BtnActualizar.TabIndex = 14
        Me.BtnActualizar.Text = "Todos"
        Me.BtnActualizar.UseVisualStyleBackColor = False
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm:ss"
        Me.DateTimePicker1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker1.Location = New System.Drawing.Point(446, 14)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(158, 25)
        Me.DateTimePicker1.TabIndex = 18
        Me.DateTimePicker1.Value = New Date(2022, 3, 23, 0, 0, 0, 0)
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DateTimePicker2.CustomFormat = "yyyy-MM-dd HH:mm:ss"
        Me.DateTimePicker2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker2.Location = New System.Drawing.Point(666, 14)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(158, 25)
        Me.DateTimePicker2.TabIndex = 19
        Me.DateTimePicker2.Value = New Date(2022, 3, 23, 0, 0, 0, 0)
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label1.Location = New System.Drawing.Point(613, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 19)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Hasta:"
        '
        'BtnSearch
        '
        Me.BtnSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnSearch.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnSearch.ForeColor = System.Drawing.Color.White
        Me.BtnSearch.Location = New System.Drawing.Point(830, 14)
        Me.BtnSearch.Name = "BtnSearch"
        Me.BtnSearch.Size = New System.Drawing.Size(70, 25)
        Me.BtnSearch.TabIndex = 21
        Me.BtnSearch.Text = "Buscar"
        Me.BtnSearch.UseVisualStyleBackColor = False
        '
        'SensoresContentView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1064, 441)
        Me.Controls.Add(Me.BtnSearch)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DateTimePicker2)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.LbLinkRoute)
        Me.Controls.Add(Me.BtnToday)
        Me.Controls.Add(Me.LbBucar)
        Me.Controls.Add(Me.LbContentTitle)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.BtnActualizar)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SensoresContentView"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SensoresView"
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LbLinkRoute As LinkLabel
    Friend WithEvents BtnToday As Button
    Friend WithEvents DetallesToolStrip As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents EliminarToolStrip As ToolStripMenuItem
    Friend WithEvents EditarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CopiarToolStrip As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents ArchivoCSVSelectedToolStrip As ToolStripMenuItem
    Friend WithEvents ArchivoCSVToolStrip As ToolStripMenuItem
    Friend WithEvents LbBucar As Label
    Friend WithEvents ArchivoTextSelectedToolStrip As ToolStripMenuItem
    Friend WithEvents ExportarToolStrip As ToolStripMenuItem
    Friend WithEvents ArchivoTextToolStrip As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents VisualizarInformeToolStrip As ToolStripMenuItem
    Friend WithEvents AprobarInformeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GenerarMultiplesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GenerarUnicoToolStrip As ToolStripMenuItem
    Friend WithEvents CrearNuevoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents LbContentTitle As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents BtnActualizar As Button
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents DateTimePicker2 As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnSearch As Button
End Class
