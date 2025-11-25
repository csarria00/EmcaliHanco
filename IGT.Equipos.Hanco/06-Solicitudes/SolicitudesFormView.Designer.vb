<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SolicitudesFormView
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SolicitudesFormView))
        Me.Label7 = New System.Windows.Forms.Label()
        Me.CbEstado = New System.Windows.Forms.ComboBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.LbClase = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.CbEntrega = New System.Windows.Forms.ComboBox()
        Me.TableLayoutPanel5 = New System.Windows.Forms.TableLayoutPanel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.LbEmpresa = New System.Windows.Forms.Label()
        Me.LbEntregaNombre = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.DtFechaIngreso = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.LbTension = New System.Windows.Forms.Label()
        Me.LbAtributo1 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.LbAtributo2 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.TxtObservaciones = New System.Windows.Forms.RichTextBox()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.BtnAdelante = New System.Windows.Forms.Button()
        Me.BtnTodos = New System.Windows.Forms.Button()
        Me.BtnEste = New System.Windows.Forms.Button()
        Me.CbElementos = New System.Windows.Forms.ComboBox()
        Me.TableLayoutPanel5.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(3, 5)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(56, 19)
        Me.Label7.TabIndex = 1
        Me.Label7.Text = "Entrega"
        '
        'CbEstado
        '
        Me.CbEstado.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CbEstado.BackColor = System.Drawing.SystemColors.MenuBar
        Me.CbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbEstado.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.CbEstado.FormattingEnabled = True
        Me.CbEstado.Location = New System.Drawing.Point(121, 153)
        Me.CbEstado.Name = "CbEstado"
        Me.CbEstado.Size = New System.Drawing.Size(236, 25)
        Me.CbEstado.TabIndex = 6
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label20.Location = New System.Drawing.Point(3, 180)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(98, 19)
        Me.Label20.TabIndex = 12
        Me.Label20.Text = "Observaciones"
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label2.Location = New System.Drawing.Point(3, 5)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Elementos"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label3.Location = New System.Drawing.Point(3, 35)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(41, 19)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Clase"
        '
        'LbClase
        '
        Me.LbClase.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LbClase.AutoSize = True
        Me.LbClase.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbClase.Location = New System.Drawing.Point(231, 35)
        Me.LbClase.Name = "LbClase"
        Me.LbClase.Size = New System.Drawing.Size(15, 19)
        Me.LbClase.TabIndex = 4
        Me.LbClase.Text = "-"
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label4.Location = New System.Drawing.Point(3, 65)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(83, 19)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Tensión [kV]"
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.BtnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnGuardar.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold)
        Me.BtnGuardar.ForeColor = System.Drawing.Color.White
        Me.BtnGuardar.Location = New System.Drawing.Point(272, 486)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(100, 35)
        Me.BtnGuardar.TabIndex = 6
        Me.BtnGuardar.Text = "Aceptar"
        Me.BtnGuardar.UseVisualStyleBackColor = False
        '
        'CbEntrega
        '
        Me.CbEntrega.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CbEntrega.BackColor = System.Drawing.SystemColors.MenuBar
        Me.CbEntrega.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbEntrega.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.CbEntrega.FormattingEnabled = True
        Me.CbEntrega.Location = New System.Drawing.Point(121, 3)
        Me.CbEntrega.Name = "CbEntrega"
        Me.CbEntrega.Size = New System.Drawing.Size(236, 25)
        Me.CbEntrega.TabIndex = 2
        '
        'TableLayoutPanel5
        '
        Me.TableLayoutPanel5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel5.BackColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel5.ColumnCount = 2
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.96399!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67.03601!))
        Me.TableLayoutPanel5.Controls.Add(Me.Label10, 0, 3)
        Me.TableLayoutPanel5.Controls.Add(Me.LbEmpresa, 1, 2)
        Me.TableLayoutPanel5.Controls.Add(Me.CbEntrega, 1, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.LbEntregaNombre, 1, 1)
        Me.TableLayoutPanel5.Controls.Add(Me.Label7, 0, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.Label8, 0, 1)
        Me.TableLayoutPanel5.Controls.Add(Me.Label9, 0, 2)
        Me.TableLayoutPanel5.Controls.Add(Me.DtFechaIngreso, 1, 3)
        Me.TableLayoutPanel5.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.TableLayoutPanel5.ForeColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel5.Location = New System.Drawing.Point(12, 342)
        Me.TableLayoutPanel5.Margin = New System.Windows.Forms.Padding(10, 3, 3, 3)
        Me.TableLayoutPanel5.Name = "TableLayoutPanel5"
        Me.TableLayoutPanel5.RowCount = 4
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel5.Size = New System.Drawing.Size(360, 120)
        Me.TableLayoutPanel5.TabIndex = 10
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(3, 95)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(112, 19)
        Me.Label10.TabIndex = 7
        Me.Label10.Text = "Fecha de ingreso"
        '
        'LbEmpresa
        '
        Me.LbEmpresa.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbEmpresa.AutoSize = True
        Me.LbEmpresa.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbEmpresa.ForeColor = System.Drawing.Color.Black
        Me.LbEmpresa.Location = New System.Drawing.Point(121, 65)
        Me.LbEmpresa.Name = "LbEmpresa"
        Me.LbEmpresa.Size = New System.Drawing.Size(15, 19)
        Me.LbEmpresa.TabIndex = 6
        Me.LbEmpresa.Text = "-"
        '
        'LbEntregaNombre
        '
        Me.LbEntregaNombre.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbEntregaNombre.AutoSize = True
        Me.LbEntregaNombre.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbEntregaNombre.ForeColor = System.Drawing.Color.Black
        Me.LbEntregaNombre.Location = New System.Drawing.Point(121, 35)
        Me.LbEntregaNombre.Name = "LbEntregaNombre"
        Me.LbEntregaNombre.Size = New System.Drawing.Size(15, 19)
        Me.LbEntregaNombre.TabIndex = 4
        Me.LbEntregaNombre.Text = "-"
        '
        'Label8
        '
        Me.Label8.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(3, 35)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(59, 19)
        Me.Label8.TabIndex = 3
        Me.Label8.Text = "Nombre"
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(3, 65)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(61, 19)
        Me.Label9.TabIndex = 5
        Me.Label9.Text = "Empresa"
        '
        'DtFechaIngreso
        '
        Me.DtFechaIngreso.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DtFechaIngreso.CustomFormat = "yyyy-MM-dd HH:mm:ss"
        Me.DtFechaIngreso.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.DtFechaIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DtFechaIngreso.Location = New System.Drawing.Point(121, 93)
        Me.DtFechaIngreso.Name = "DtFechaIngreso"
        Me.DtFechaIngreso.Size = New System.Drawing.Size(236, 25)
        Me.DtFechaIngreso.TabIndex = 8
        Me.DtFechaIngreso.Value = New Date(2022, 3, 23, 0, 0, 0, 0)
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label5.Location = New System.Drawing.Point(3, 95)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(47, 19)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Marca"
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label6.Location = New System.Drawing.Point(3, 125)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(64, 19)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "Longitud"
        '
        'LbTension
        '
        Me.LbTension.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LbTension.AutoSize = True
        Me.LbTension.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbTension.Location = New System.Drawing.Point(231, 65)
        Me.LbTension.Name = "LbTension"
        Me.LbTension.Size = New System.Drawing.Size(15, 19)
        Me.LbTension.TabIndex = 6
        Me.LbTension.Text = "-"
        '
        'LbAtributo1
        '
        Me.LbAtributo1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LbAtributo1.AutoSize = True
        Me.LbAtributo1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbAtributo1.Location = New System.Drawing.Point(231, 95)
        Me.LbAtributo1.Name = "LbAtributo1"
        Me.LbAtributo1.Size = New System.Drawing.Size(15, 19)
        Me.LbAtributo1.TabIndex = 8
        Me.LbAtributo1.Text = "-"
        '
        'Timer1
        '
        Me.Timer1.Interval = 500
        '
        'LbAtributo2
        '
        Me.LbAtributo2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LbAtributo2.AutoSize = True
        Me.LbAtributo2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.LbAtributo2.Location = New System.Drawing.Point(231, 125)
        Me.LbAtributo2.Name = "LbAtributo2"
        Me.LbAtributo2.Size = New System.Drawing.Size(15, 19)
        Me.LbAtributo2.TabIndex = 10
        Me.LbAtributo2.Text = "-"
        '
        'Label16
        '
        Me.Label16.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label16.Location = New System.Drawing.Point(3, 155)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(50, 19)
        Me.Label16.TabIndex = 11
        Me.Label16.Text = "Estado"
        '
        'TxtObservaciones
        '
        Me.TxtObservaciones.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TxtObservaciones.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TxtObservaciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtObservaciones.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TxtObservaciones.Location = New System.Drawing.Point(3, 3)
        Me.TxtObservaciones.MaxLength = 512
        Me.TxtObservaciones.Name = "TxtObservaciones"
        Me.TxtObservaciones.Size = New System.Drawing.Size(230, 96)
        Me.TxtObservaciones.TabIndex = 13
        Me.TxtObservaciones.Text = ""
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel2.BackColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel2.ColumnCount = 2
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.96399!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67.03601!))
        Me.TableLayoutPanel2.Controls.Add(Me.Panel1, 1, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.CbElementos, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.CbEstado, 1, 5)
        Me.TableLayoutPanel2.Controls.Add(Me.Label20, 0, 6)
        Me.TableLayoutPanel2.Controls.Add(Me.Label2, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.Label3, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.LbClase, 1, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.Label4, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.Label5, 0, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.Label6, 0, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.LbTension, 1, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LbAtributo1, 1, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LbAtributo2, 1, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.Label16, 0, 5)
        Me.TableLayoutPanel2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(12, 12)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 7
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(360, 324)
        Me.TableLayoutPanel2.TabIndex = 9
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Controls.Add(Me.TxtObservaciones)
        Me.Panel1.Location = New System.Drawing.Point(121, 183)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(236, 138)
        Me.Panel1.TabIndex = 11
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Controls.Add(Me.BtnAdelante, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnTodos, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnEste, 1, 0)
        Me.TableLayoutPanel1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 105)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(230, 30)
        Me.TableLayoutPanel1.TabIndex = 17
        '
        'BtnAdelante
        '
        Me.BtnAdelante.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnAdelante.Location = New System.Drawing.Point(155, 3)
        Me.BtnAdelante.Name = "BtnAdelante"
        Me.BtnAdelante.Size = New System.Drawing.Size(72, 24)
        Me.BtnAdelante.TabIndex = 16
        Me.BtnAdelante.Text = "Adelante"
        Me.BtnAdelante.UseVisualStyleBackColor = True
        '
        'BtnTodos
        '
        Me.BtnTodos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnTodos.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.BtnTodos.Location = New System.Drawing.Point(3, 3)
        Me.BtnTodos.Name = "BtnTodos"
        Me.BtnTodos.Size = New System.Drawing.Size(70, 24)
        Me.BtnTodos.TabIndex = 14
        Me.BtnTodos.Text = "Todos"
        Me.BtnTodos.UseVisualStyleBackColor = True
        '
        'BtnEste
        '
        Me.BtnEste.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEste.Location = New System.Drawing.Point(79, 3)
        Me.BtnEste.Name = "BtnEste"
        Me.BtnEste.Size = New System.Drawing.Size(70, 24)
        Me.BtnEste.TabIndex = 15
        Me.BtnEste.Text = "Este"
        Me.BtnEste.UseVisualStyleBackColor = True
        '
        'CbElementos
        '
        Me.CbElementos.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CbElementos.BackColor = System.Drawing.SystemColors.MenuBar
        Me.CbElementos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbElementos.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.CbElementos.FormattingEnabled = True
        Me.CbElementos.Location = New System.Drawing.Point(121, 3)
        Me.CbElementos.Name = "CbElementos"
        Me.CbElementos.Size = New System.Drawing.Size(236, 25)
        Me.CbElementos.TabIndex = 11
        '
        'SolicitudesFormView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(384, 533)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Controls.Add(Me.TableLayoutPanel5)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "SolicitudesFormView"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "    Generación de solicitudes"
        Me.TableLayoutPanel5.ResumeLayout(False)
        Me.TableLayoutPanel5.PerformLayout()
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label7 As Label
    Friend WithEvents CbEstado As ComboBox
    Friend WithEvents Label20 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents LbClase As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents CbEntrega As ComboBox
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents Label10 As Label
    Friend WithEvents LbEmpresa As Label
    Friend WithEvents LbEntregaNombre As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents DtFechaIngreso As DateTimePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents LbTension As Label
    Friend WithEvents LbAtributo1 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents LbAtributo2 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents TxtObservaciones As RichTextBox
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents CbElementos As ComboBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents BtnAdelante As Button
    Friend WithEvents BtnTodos As Button
    Friend WithEvents BtnEste As Button
End Class
