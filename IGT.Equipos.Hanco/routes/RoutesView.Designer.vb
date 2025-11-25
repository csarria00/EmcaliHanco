<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RoutesView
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(RoutesView))
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.BtnSeleccionarCobertores = New System.Windows.Forms.Button()
        Me.BtnSeleccionarMantas = New System.Windows.Forms.Button()
        Me.txtCobertores = New System.Windows.Forms.ComboBox()
        Me.txtBotas = New System.Windows.Forms.ComboBox()
        Me.txtMantas = New System.Windows.Forms.ComboBox()
        Me.BtnSeleccionarBotas = New System.Windows.Forms.Button()
        Me.Label47 = New System.Windows.Forms.Label()
        Me.BtnSeleccionarMangas = New System.Windows.Forms.Button()
        Me.BtnSeleccionarGuantes = New System.Windows.Forms.Button()
        Me.btnSeleccionarSolicitudes = New System.Windows.Forms.Button()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtSolicitudesGuantes = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtGuantes = New System.Windows.Forms.ComboBox()
        Me.txtMangas = New System.Windows.Forms.ComboBox()
        Me.txtIncertidumbres = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtClientes = New System.Windows.Forms.ComboBox()
        Me.Label48 = New System.Windows.Forms.Label()
        Me.Label49 = New System.Windows.Forms.Label()
        Me.BtnSeleccionarIncertidumbres = New System.Windows.Forms.Button()
        Me.BtnSeleccionarClientes = New System.Windows.Forms.Button()
        Me.LbTitle1 = New System.Windows.Forms.Label()
        Me.BtnCerrar = New System.Windows.Forms.Button()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.BtnSeleccionarTemp = New System.Windows.Forms.Button()
        Me.BtnSeleccionarLogs = New System.Windows.Forms.Button()
        Me.BtnSeleccionarExportaciones = New System.Windows.Forms.Button()
        Me.BtnSeleccionarInformes = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtInformes = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtExportaciones = New System.Windows.Forms.ComboBox()
        Me.txtLogs = New System.Windows.Forms.ComboBox()
        Me.txtTemporales = New System.Windows.Forms.ComboBox()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Timer1
        '
        Me.Timer1.Interval = 5
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel2.ColumnCount = 3
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 144.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 53.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.BtnSeleccionarCobertores, 2, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnSeleccionarMantas, 2, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.txtCobertores, 1, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.txtBotas, 1, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.txtMantas, 1, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnSeleccionarBotas, 2, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.Label47, 0, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnSeleccionarMangas, 2, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnSeleccionarGuantes, 2, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.btnSeleccionarSolicitudes, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.Label17, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.Label9, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.txtSolicitudesGuantes, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.Label10, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.txtGuantes, 1, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.txtMangas, 1, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.txtIncertidumbres, 1, 7)
        Me.TableLayoutPanel2.Controls.Add(Me.Label6, 0, 7)
        Me.TableLayoutPanel2.Controls.Add(Me.Label11, 0, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.txtClientes, 1, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.Label48, 0, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.Label49, 0, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnSeleccionarIncertidumbres, 2, 7)
        Me.TableLayoutPanel2.Controls.Add(Me.BtnSeleccionarClientes, 2, 6)
        Me.TableLayoutPanel2.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(12, 31)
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
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(760, 243)
        Me.TableLayoutPanel2.TabIndex = 39
        '
        'BtnSeleccionarCobertores
        '
        Me.BtnSeleccionarCobertores.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarCobertores.Location = New System.Drawing.Point(710, 153)
        Me.BtnSeleccionarCobertores.Name = "BtnSeleccionarCobertores"
        Me.BtnSeleccionarCobertores.Size = New System.Drawing.Size(47, 24)
        Me.BtnSeleccionarCobertores.TabIndex = 55
        Me.BtnSeleccionarCobertores.Text = "Abrir"
        Me.BtnSeleccionarCobertores.UseVisualStyleBackColor = True
        '
        'BtnSeleccionarMantas
        '
        Me.BtnSeleccionarMantas.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarMantas.Location = New System.Drawing.Point(710, 93)
        Me.BtnSeleccionarMantas.Name = "BtnSeleccionarMantas"
        Me.BtnSeleccionarMantas.Size = New System.Drawing.Size(47, 24)
        Me.BtnSeleccionarMantas.TabIndex = 53
        Me.BtnSeleccionarMantas.Text = "Abrir"
        Me.BtnSeleccionarMantas.UseVisualStyleBackColor = True
        '
        'txtCobertores
        '
        Me.txtCobertores.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCobertores.BackColor = System.Drawing.SystemColors.Window
        Me.txtCobertores.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtCobertores.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtCobertores.FormattingEnabled = True
        Me.txtCobertores.Location = New System.Drawing.Point(147, 154)
        Me.txtCobertores.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtCobertores.Name = "txtCobertores"
        Me.txtCobertores.Size = New System.Drawing.Size(557, 21)
        Me.txtCobertores.TabIndex = 52
        '
        'txtBotas
        '
        Me.txtBotas.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtBotas.BackColor = System.Drawing.SystemColors.Window
        Me.txtBotas.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtBotas.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtBotas.FormattingEnabled = True
        Me.txtBotas.Location = New System.Drawing.Point(147, 124)
        Me.txtBotas.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtBotas.Name = "txtBotas"
        Me.txtBotas.Size = New System.Drawing.Size(557, 21)
        Me.txtBotas.TabIndex = 51
        '
        'txtMantas
        '
        Me.txtMantas.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtMantas.BackColor = System.Drawing.SystemColors.Window
        Me.txtMantas.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtMantas.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtMantas.FormattingEnabled = True
        Me.txtMantas.Location = New System.Drawing.Point(147, 94)
        Me.txtMantas.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtMantas.Name = "txtMantas"
        Me.txtMantas.Size = New System.Drawing.Size(557, 21)
        Me.txtMantas.TabIndex = 50
        '
        'BtnSeleccionarBotas
        '
        Me.BtnSeleccionarBotas.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarBotas.Location = New System.Drawing.Point(710, 123)
        Me.BtnSeleccionarBotas.Name = "BtnSeleccionarBotas"
        Me.BtnSeleccionarBotas.Size = New System.Drawing.Size(47, 24)
        Me.BtnSeleccionarBotas.TabIndex = 54
        Me.BtnSeleccionarBotas.Text = "Abrir"
        Me.BtnSeleccionarBotas.UseVisualStyleBackColor = True
        '
        'Label47
        '
        Me.Label47.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label47.AutoSize = True
        Me.Label47.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label47.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label47.Location = New System.Drawing.Point(3, 95)
        Me.Label47.Name = "Label47"
        Me.Label47.Size = New System.Drawing.Size(107, 19)
        Me.Label47.TabIndex = 47
        Me.Label47.Text = "Informe Mantas"
        '
        'BtnSeleccionarMangas
        '
        Me.BtnSeleccionarMangas.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarMangas.Location = New System.Drawing.Point(710, 63)
        Me.BtnSeleccionarMangas.Name = "BtnSeleccionarMangas"
        Me.BtnSeleccionarMangas.Size = New System.Drawing.Size(47, 24)
        Me.BtnSeleccionarMangas.TabIndex = 44
        Me.BtnSeleccionarMangas.Text = "Abrir"
        Me.BtnSeleccionarMangas.UseVisualStyleBackColor = True
        '
        'BtnSeleccionarGuantes
        '
        Me.BtnSeleccionarGuantes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarGuantes.Location = New System.Drawing.Point(710, 33)
        Me.BtnSeleccionarGuantes.Name = "BtnSeleccionarGuantes"
        Me.BtnSeleccionarGuantes.Size = New System.Drawing.Size(47, 24)
        Me.BtnSeleccionarGuantes.TabIndex = 44
        Me.BtnSeleccionarGuantes.Text = "Abrir"
        Me.BtnSeleccionarGuantes.UseVisualStyleBackColor = True
        '
        'btnSeleccionarSolicitudes
        '
        Me.btnSeleccionarSolicitudes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSeleccionarSolicitudes.Location = New System.Drawing.Point(710, 3)
        Me.btnSeleccionarSolicitudes.Name = "btnSeleccionarSolicitudes"
        Me.btnSeleccionarSolicitudes.Size = New System.Drawing.Size(47, 24)
        Me.btnSeleccionarSolicitudes.TabIndex = 43
        Me.btnSeleccionarSolicitudes.Text = "Abrir"
        Me.btnSeleccionarSolicitudes.UseVisualStyleBackColor = True
        '
        'Label17
        '
        Me.Label17.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label17.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label17.Location = New System.Drawing.Point(3, 5)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(73, 19)
        Me.Label17.TabIndex = 17
        Me.Label17.Text = "Solicitudes"
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label9.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label9.Location = New System.Drawing.Point(3, 35)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(112, 19)
        Me.Label9.TabIndex = 19
        Me.Label9.Text = "Informe Guantes"
        '
        'txtSolicitudesGuantes
        '
        Me.txtSolicitudesGuantes.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSolicitudesGuantes.BackColor = System.Drawing.SystemColors.Window
        Me.txtSolicitudesGuantes.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtSolicitudesGuantes.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtSolicitudesGuantes.FormattingEnabled = True
        Me.txtSolicitudesGuantes.Location = New System.Drawing.Point(147, 4)
        Me.txtSolicitudesGuantes.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtSolicitudesGuantes.Name = "txtSolicitudesGuantes"
        Me.txtSolicitudesGuantes.Size = New System.Drawing.Size(557, 21)
        Me.txtSolicitudesGuantes.TabIndex = 18
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label10.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label10.Location = New System.Drawing.Point(3, 65)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(110, 19)
        Me.Label10.TabIndex = 21
        Me.Label10.Text = "Informe Mangas"
        '
        'txtGuantes
        '
        Me.txtGuantes.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtGuantes.BackColor = System.Drawing.SystemColors.Window
        Me.txtGuantes.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtGuantes.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtGuantes.FormattingEnabled = True
        Me.txtGuantes.Location = New System.Drawing.Point(147, 34)
        Me.txtGuantes.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtGuantes.Name = "txtGuantes"
        Me.txtGuantes.Size = New System.Drawing.Size(557, 21)
        Me.txtGuantes.TabIndex = 20
        '
        'txtMangas
        '
        Me.txtMangas.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtMangas.BackColor = System.Drawing.SystemColors.Window
        Me.txtMangas.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtMangas.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtMangas.FormattingEnabled = True
        Me.txtMangas.Location = New System.Drawing.Point(147, 64)
        Me.txtMangas.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtMangas.Name = "txtMangas"
        Me.txtMangas.Size = New System.Drawing.Size(557, 21)
        Me.txtMangas.TabIndex = 22
        '
        'txtIncertidumbres
        '
        Me.txtIncertidumbres.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtIncertidumbres.BackColor = System.Drawing.SystemColors.Window
        Me.txtIncertidumbres.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtIncertidumbres.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtIncertidumbres.FormattingEnabled = True
        Me.txtIncertidumbres.Location = New System.Drawing.Point(147, 216)
        Me.txtIncertidumbres.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtIncertidumbres.Name = "txtIncertidumbres"
        Me.txtIncertidumbres.Size = New System.Drawing.Size(557, 21)
        Me.txtIncertidumbres.TabIndex = 46
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(3, 217)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(101, 19)
        Me.Label6.TabIndex = 45
        Me.Label6.Text = "Incertidumbres"
        '
        'Label11
        '
        Me.Label11.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label11.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label11.Location = New System.Drawing.Point(3, 185)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(114, 19)
        Me.Label11.TabIndex = 23
        Me.Label11.Text = "Entrega Informes"
        '
        'txtClientes
        '
        Me.txtClientes.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtClientes.BackColor = System.Drawing.SystemColors.Window
        Me.txtClientes.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtClientes.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtClientes.FormattingEnabled = True
        Me.txtClientes.Location = New System.Drawing.Point(147, 184)
        Me.txtClientes.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtClientes.Name = "txtClientes"
        Me.txtClientes.Size = New System.Drawing.Size(557, 21)
        Me.txtClientes.TabIndex = 24
        '
        'Label48
        '
        Me.Label48.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label48.AutoSize = True
        Me.Label48.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label48.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label48.Location = New System.Drawing.Point(3, 125)
        Me.Label48.Name = "Label48"
        Me.Label48.Size = New System.Drawing.Size(95, 19)
        Me.Label48.TabIndex = 48
        Me.Label48.Text = "Informe Botas"
        '
        'Label49
        '
        Me.Label49.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label49.AutoSize = True
        Me.Label49.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label49.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label49.Location = New System.Drawing.Point(3, 155)
        Me.Label49.Name = "Label49"
        Me.Label49.Size = New System.Drawing.Size(129, 19)
        Me.Label49.TabIndex = 49
        Me.Label49.Text = "Informe Cobertores"
        '
        'BtnSeleccionarIncertidumbres
        '
        Me.BtnSeleccionarIncertidumbres.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarIncertidumbres.Location = New System.Drawing.Point(710, 213)
        Me.BtnSeleccionarIncertidumbres.Name = "BtnSeleccionarIncertidumbres"
        Me.BtnSeleccionarIncertidumbres.Size = New System.Drawing.Size(47, 27)
        Me.BtnSeleccionarIncertidumbres.TabIndex = 45
        Me.BtnSeleccionarIncertidumbres.Text = "Abrir"
        Me.BtnSeleccionarIncertidumbres.UseVisualStyleBackColor = True
        '
        'BtnSeleccionarClientes
        '
        Me.BtnSeleccionarClientes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarClientes.Location = New System.Drawing.Point(710, 183)
        Me.BtnSeleccionarClientes.Name = "BtnSeleccionarClientes"
        Me.BtnSeleccionarClientes.Size = New System.Drawing.Size(47, 24)
        Me.BtnSeleccionarClientes.TabIndex = 44
        Me.BtnSeleccionarClientes.Text = "Abrir"
        Me.BtnSeleccionarClientes.UseVisualStyleBackColor = True
        '
        'LbTitle1
        '
        Me.LbTitle1.AutoSize = True
        Me.LbTitle1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LbTitle1.Location = New System.Drawing.Point(12, 9)
        Me.LbTitle1.Name = "LbTitle1"
        Me.LbTitle1.Size = New System.Drawing.Size(70, 19)
        Me.LbTitle1.TabIndex = 38
        Me.LbTitle1.Text = "Plantillas "
        '
        'BtnCerrar
        '
        Me.BtnCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnCerrar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnCerrar.Enabled = False
        Me.BtnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnCerrar.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnCerrar.ForeColor = System.Drawing.Color.White
        Me.BtnCerrar.Location = New System.Drawing.Point(566, 457)
        Me.BtnCerrar.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(100, 35)
        Me.BtnCerrar.TabIndex = 41
        Me.BtnCerrar.Text = "Cerrar"
        Me.BtnCerrar.UseVisualStyleBackColor = False
        Me.BtnCerrar.Visible = False
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnGuardar.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnGuardar.ForeColor = System.Drawing.Color.White
        Me.BtnGuardar.Location = New System.Drawing.Point(672, 457)
        Me.BtnGuardar.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(100, 35)
        Me.BtnGuardar.TabIndex = 40
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(12, 293)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(88, 19)
        Me.Label1.TabIndex = 43
        Me.Label1.Text = "Documentos"
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 139.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 54.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.BtnSeleccionarTemp, 2, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnSeleccionarLogs, 2, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnSeleccionarExportaciones, 2, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnSeleccionarInformes, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label2, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label3, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.txtInformes, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label4, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Label5, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.txtExportaciones, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.txtLogs, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.txtTemporales, 1, 3)
        Me.TableLayoutPanel1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(12, 315)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 4
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(760, 110)
        Me.TableLayoutPanel1.TabIndex = 44
        '
        'BtnSeleccionarTemp
        '
        Me.BtnSeleccionarTemp.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarTemp.Location = New System.Drawing.Point(709, 84)
        Me.BtnSeleccionarTemp.Name = "BtnSeleccionarTemp"
        Me.BtnSeleccionarTemp.Size = New System.Drawing.Size(48, 23)
        Me.BtnSeleccionarTemp.TabIndex = 44
        Me.BtnSeleccionarTemp.Text = "Abrir"
        Me.BtnSeleccionarTemp.UseVisualStyleBackColor = True
        '
        'BtnSeleccionarLogs
        '
        Me.BtnSeleccionarLogs.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarLogs.Location = New System.Drawing.Point(709, 57)
        Me.BtnSeleccionarLogs.Name = "BtnSeleccionarLogs"
        Me.BtnSeleccionarLogs.Size = New System.Drawing.Size(48, 21)
        Me.BtnSeleccionarLogs.TabIndex = 44
        Me.BtnSeleccionarLogs.Text = "Abrir"
        Me.BtnSeleccionarLogs.UseVisualStyleBackColor = True
        '
        'BtnSeleccionarExportaciones
        '
        Me.BtnSeleccionarExportaciones.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarExportaciones.Location = New System.Drawing.Point(709, 30)
        Me.BtnSeleccionarExportaciones.Name = "BtnSeleccionarExportaciones"
        Me.BtnSeleccionarExportaciones.Size = New System.Drawing.Size(48, 21)
        Me.BtnSeleccionarExportaciones.TabIndex = 44
        Me.BtnSeleccionarExportaciones.Text = "Abrir"
        Me.BtnSeleccionarExportaciones.UseVisualStyleBackColor = True
        '
        'BtnSeleccionarInformes
        '
        Me.BtnSeleccionarInformes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarInformes.Location = New System.Drawing.Point(709, 3)
        Me.BtnSeleccionarInformes.Name = "BtnSeleccionarInformes"
        Me.BtnSeleccionarInformes.Size = New System.Drawing.Size(48, 21)
        Me.BtnSeleccionarInformes.TabIndex = 43
        Me.BtnSeleccionarInformes.Text = "Abrir"
        Me.BtnSeleccionarInformes.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(3, 4)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 19)
        Me.Label2.TabIndex = 17
        Me.Label2.Text = "Informes"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(3, 31)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(93, 19)
        Me.Label3.TabIndex = 19
        Me.Label3.Text = "Exportaciones"
        '
        'txtInformes
        '
        Me.txtInformes.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtInformes.BackColor = System.Drawing.SystemColors.Window
        Me.txtInformes.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtInformes.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtInformes.FormattingEnabled = True
        Me.txtInformes.Location = New System.Drawing.Point(142, 4)
        Me.txtInformes.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtInformes.Name = "txtInformes"
        Me.txtInformes.Size = New System.Drawing.Size(561, 21)
        Me.txtInformes.TabIndex = 18
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label4.Location = New System.Drawing.Point(3, 58)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 19)
        Me.Label4.TabIndex = 21
        Me.Label4.Text = "Logs"
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label5.Location = New System.Drawing.Point(3, 86)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(83, 19)
        Me.Label5.TabIndex = 23
        Me.Label5.Text = "Temportales"
        '
        'txtExportaciones
        '
        Me.txtExportaciones.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtExportaciones.BackColor = System.Drawing.SystemColors.Window
        Me.txtExportaciones.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtExportaciones.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtExportaciones.FormattingEnabled = True
        Me.txtExportaciones.Location = New System.Drawing.Point(142, 31)
        Me.txtExportaciones.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtExportaciones.Name = "txtExportaciones"
        Me.txtExportaciones.Size = New System.Drawing.Size(561, 21)
        Me.txtExportaciones.TabIndex = 20
        '
        'txtLogs
        '
        Me.txtLogs.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtLogs.BackColor = System.Drawing.SystemColors.Window
        Me.txtLogs.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtLogs.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtLogs.FormattingEnabled = True
        Me.txtLogs.Location = New System.Drawing.Point(142, 58)
        Me.txtLogs.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtLogs.Name = "txtLogs"
        Me.txtLogs.Size = New System.Drawing.Size(561, 21)
        Me.txtLogs.TabIndex = 22
        '
        'txtTemporales
        '
        Me.txtTemporales.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTemporales.BackColor = System.Drawing.SystemColors.Window
        Me.txtTemporales.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtTemporales.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtTemporales.FormattingEnabled = True
        Me.txtTemporales.Location = New System.Drawing.Point(142, 85)
        Me.txtTemporales.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtTemporales.Name = "txtTemporales"
        Me.txtTemporales.Size = New System.Drawing.Size(561, 21)
        Me.txtTemporales.TabIndex = 24
        '
        'RoutesView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(784, 505)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Controls.Add(Me.LbTitle1)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "RoutesView"
        Me.Opacity = 0.97R
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SGEEPP - Rutas"
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel2.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Timer1 As Timer
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Label17 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtSolicitudesGuantes As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtGuantes As ComboBox
    Friend WithEvents txtMangas As ComboBox
    Friend WithEvents txtClientes As ComboBox
    Friend WithEvents LbTitle1 As Label
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnSeleccionarClientes As Button
    Friend WithEvents BtnSeleccionarMangas As Button
    Friend WithEvents BtnSeleccionarGuantes As Button
    Friend WithEvents btnSeleccionarSolicitudes As Button
    Friend WithEvents FolderBrowserDialog1 As FolderBrowserDialog
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents Label1 As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents BtnSeleccionarTemp As Button
    Friend WithEvents BtnSeleccionarLogs As Button
    Friend WithEvents BtnSeleccionarExportaciones As Button
    Friend WithEvents BtnSeleccionarInformes As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtInformes As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtExportaciones As ComboBox
    Friend WithEvents txtLogs As ComboBox
    Friend WithEvents txtTemporales As ComboBox
    Friend WithEvents BtnSeleccionarIncertidumbres As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents txtIncertidumbres As ComboBox
    Friend WithEvents BtnSeleccionarCobertores As Button
    Friend WithEvents BtnSeleccionarBotas As Button
    Friend WithEvents BtnSeleccionarMantas As Button
    Friend WithEvents txtCobertores As ComboBox
    Friend WithEvents txtBotas As ComboBox
    Friend WithEvents txtMantas As ComboBox
    Friend WithEvents Label47 As Label
    Friend WithEvents Label48 As Label
    Friend WithEvents Label49 As Label
End Class
