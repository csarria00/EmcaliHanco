<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ConsultasContentView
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ConsultasContentView))
        Me.LbLinkRoute = New System.Windows.Forms.LinkLabel()
        Me.DetallesToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.EliminarToolStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CopiarToolStrip = New System.Windows.Forms.ToolStripMenuItem()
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
        Me.CbConsultaItems = New System.Windows.Forms.ComboBox()
        Me.LbDescr = New System.Windows.Forms.RichTextBox()
        Me.CbClases = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CbMarcas = New System.Windows.Forms.ComboBox()
        Me.BtnEjecutar = New System.Windows.Forms.Button()
        Me.BtnExportar = New System.Windows.Forms.Button()
        Me.BtnLimpiar = New System.Windows.Forms.Button()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LbLinkRoute
        '
        Me.LbLinkRoute.AutoSize = True
        Me.LbLinkRoute.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.LbLinkRoute.Location = New System.Drawing.Point(91, 14)
        Me.LbLinkRoute.Name = "LbLinkRoute"
        Me.LbLinkRoute.Size = New System.Drawing.Size(23, 15)
        Me.LbLinkRoute.TabIndex = 17
        Me.LbLinkRoute.TabStop = True
        Me.LbLinkRoute.Text = "C:/"
        Me.LbLinkRoute.Visible = False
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
        Me.LbBucar.AutoSize = True
        Me.LbBucar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbBucar.Location = New System.Drawing.Point(12, 45)
        Me.LbBucar.Name = "LbBucar"
        Me.LbBucar.Size = New System.Drawing.Size(52, 19)
        Me.LbBucar.TabIndex = 12
        Me.LbBucar.Text = "Buscar:"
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
        Me.VisualizarInformeToolStrip.Name = "VisualizarInformeToolStrip"
        Me.VisualizarInformeToolStrip.Size = New System.Drawing.Size(191, 22)
        Me.VisualizarInformeToolStrip.Text = "Visualizar informe"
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
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CrearNuevoToolStripMenuItem, Me.GenerarUnicoToolStrip, Me.GenerarMultiplesToolStripMenuItem, Me.AprobarInformeToolStripMenuItem, Me.VisualizarInformeToolStrip, Me.ExportarToolStrip, Me.ToolStripSeparator1, Me.CopiarToolStrip, Me.EditarToolStripMenuItem, Me.EliminarToolStrip, Me.ToolStripSeparator3, Me.DetallesToolStrip})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(192, 236)
        '
        'LbContentTitle
        '
        Me.LbContentTitle.AutoSize = True
        Me.LbContentTitle.BackColor = System.Drawing.Color.White
        Me.LbContentTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.LbContentTitle.ForeColor = System.Drawing.Color.Black
        Me.LbContentTitle.Location = New System.Drawing.Point(12, 10)
        Me.LbContentTitle.Name = "LbContentTitle"
        Me.LbContentTitle.Size = New System.Drawing.Size(73, 21)
        Me.LbContentTitle.TabIndex = 11
        Me.LbContentTitle.Text = "Consulta"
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
        Me.DataGridView1.Location = New System.Drawing.Point(12, 162)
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
        Me.DataGridView1.Size = New System.Drawing.Size(1040, 287)
        Me.DataGridView1.TabIndex = 19
        '
        'CbConsultaItems
        '
        Me.CbConsultaItems.BackColor = System.Drawing.SystemColors.Window
        Me.CbConsultaItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbConsultaItems.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.CbConsultaItems.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CbConsultaItems.FormattingEnabled = True
        Me.CbConsultaItems.Location = New System.Drawing.Point(70, 45)
        Me.CbConsultaItems.Name = "CbConsultaItems"
        Me.CbConsultaItems.Size = New System.Drawing.Size(884, 21)
        Me.CbConsultaItems.TabIndex = 20
        '
        'LbDescr
        '
        Me.LbDescr.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LbDescr.BackColor = System.Drawing.Color.Ivory
        Me.LbDescr.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.LbDescr.ForeColor = System.Drawing.Color.DarkRed
        Me.LbDescr.Location = New System.Drawing.Point(12, 114)
        Me.LbDescr.Name = "LbDescr"
        Me.LbDescr.Size = New System.Drawing.Size(1040, 42)
        Me.LbDescr.TabIndex = 22
        Me.LbDescr.Text = ""
        '
        'CbClases
        '
        Me.CbClases.BackColor = System.Drawing.SystemColors.Window
        Me.CbClases.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbClases.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CbClases.FormattingEnabled = True
        Me.CbClases.Location = New System.Drawing.Point(70, 73)
        Me.CbClases.Name = "CbClases"
        Me.CbClases.Size = New System.Drawing.Size(220, 21)
        Me.CbClases.TabIndex = 23
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label1.Location = New System.Drawing.Point(12, 73)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 19)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "Clase:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label2.Location = New System.Drawing.Point(296, 73)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 19)
        Me.Label2.TabIndex = 26
        Me.Label2.Text = "Marca:"
        '
        'CbMarcas
        '
        Me.CbMarcas.BackColor = System.Drawing.SystemColors.Window
        Me.CbMarcas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbMarcas.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CbMarcas.FormattingEnabled = True
        Me.CbMarcas.Location = New System.Drawing.Point(354, 73)
        Me.CbMarcas.Name = "CbMarcas"
        Me.CbMarcas.Size = New System.Drawing.Size(220, 21)
        Me.CbMarcas.TabIndex = 25
        '
        'BtnEjecutar
        '
        Me.BtnEjecutar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEjecutar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnEjecutar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnEjecutar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnEjecutar.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnEjecutar.ForeColor = System.Drawing.Color.White
        Me.BtnEjecutar.Location = New System.Drawing.Point(982, 14)
        Me.BtnEjecutar.Name = "BtnEjecutar"
        Me.BtnEjecutar.Size = New System.Drawing.Size(70, 25)
        Me.BtnEjecutar.TabIndex = 27
        Me.BtnEjecutar.Text = "Consultar"
        Me.BtnEjecutar.UseVisualStyleBackColor = False
        '
        'BtnExportar
        '
        Me.BtnExportar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnExportar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnExportar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnExportar.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnExportar.ForeColor = System.Drawing.Color.White
        Me.BtnExportar.Location = New System.Drawing.Point(982, 45)
        Me.BtnExportar.Name = "BtnExportar"
        Me.BtnExportar.Size = New System.Drawing.Size(70, 25)
        Me.BtnExportar.TabIndex = 29
        Me.BtnExportar.Text = "Exportar"
        Me.BtnExportar.UseVisualStyleBackColor = False
        '
        'BtnLimpiar
        '
        Me.BtnLimpiar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnLimpiar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnLimpiar.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnLimpiar.ForeColor = System.Drawing.Color.White
        Me.BtnLimpiar.Location = New System.Drawing.Point(982, 76)
        Me.BtnLimpiar.Name = "BtnLimpiar"
        Me.BtnLimpiar.Size = New System.Drawing.Size(70, 25)
        Me.BtnLimpiar.TabIndex = 30
        Me.BtnLimpiar.Text = "Exportar"
        Me.BtnLimpiar.UseVisualStyleBackColor = False
        '
        'ConsultasContentView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1064, 461)
        Me.Controls.Add(Me.BtnLimpiar)
        Me.Controls.Add(Me.BtnExportar)
        Me.Controls.Add(Me.BtnEjecutar)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.CbMarcas)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CbClases)
        Me.Controls.Add(Me.LbDescr)
        Me.Controls.Add(Me.CbConsultaItems)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.LbLinkRoute)
        Me.Controls.Add(Me.LbBucar)
        Me.Controls.Add(Me.LbContentTitle)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ConsultasContentView"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ConsultasView"
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LbLinkRoute As LinkLabel
    Friend WithEvents DetallesToolStrip As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents EliminarToolStrip As ToolStripMenuItem
    Friend WithEvents EditarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CopiarToolStrip As ToolStripMenuItem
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
    Friend WithEvents CbConsultaItems As ComboBox
    Friend WithEvents CbClases As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents CbMarcas As ComboBox
    Friend WithEvents BtnEjecutar As Button
    Friend WithEvents BtnExportar As Button
    Friend WithEvents LbDescr As RichTextBox
    Friend WithEvents BtnLimpiar As Button
End Class
