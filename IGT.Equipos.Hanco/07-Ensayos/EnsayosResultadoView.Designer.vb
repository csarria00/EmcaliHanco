<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EnsayosResultadoView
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EnsayosResultadoView))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.LbCodeSolicitud = New System.Windows.Forms.Label()
        Me.LbCodeEnsayo = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.LbGenTension = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.LbGenDuracion = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.LbGenTemperatura = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.LbGenHumedad = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel7 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.LbNodo1 = New System.Windows.Forms.Label()
        Me.LbElemento1 = New System.Windows.Forms.Label()
        Me.LbClase1 = New System.Windows.Forms.Label()
        Me.LbTension1 = New System.Windows.Forms.Label()
        Me.LbFalla1 = New System.Windows.Forms.Label()
        Me.PnCorriente1 = New System.Windows.Forms.Panel()
        Me.LbCorriente1 = New System.Windows.Forms.TextBox()
        Me.LbComment1 = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel()
        Me.LbTitle = New System.Windows.Forms.Label()
        Me.TableLayoutPanel5 = New System.Windows.Forms.TableLayoutPanel()
        Me.LbComment2 = New System.Windows.Forms.TextBox()
        Me.LbNodo2 = New System.Windows.Forms.Label()
        Me.LbElemento2 = New System.Windows.Forms.Label()
        Me.LbClase2 = New System.Windows.Forms.Label()
        Me.LbTension2 = New System.Windows.Forms.Label()
        Me.LbFalla2 = New System.Windows.Forms.Label()
        Me.PnCorriente2 = New System.Windows.Forms.Panel()
        Me.LbCorriente2 = New System.Windows.Forms.TextBox()
        Me.LineHeader = New System.Windows.Forms.Panel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.LbComment = New System.Windows.Forms.RichTextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.NotifyLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.LbMessage = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.TableLayoutPanel7.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.PnCorriente1.SuspendLayout()
        Me.TableLayoutPanel4.SuspendLayout()
        Me.TableLayoutPanel5.SuspendLayout()
        Me.PnCorriente2.SuspendLayout()
        Me.NotifyLayout.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(3, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(52, 19)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Ensayo"
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(3, 3)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Solicitud"
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28.67924!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 71.32076!))
        Me.TableLayoutPanel1.Controls.Add(Me.LbCodeSolicitud, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label1, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Label2, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.LbCodeEnsayo, 1, 1)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(12, 35)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(265, 50)
        Me.TableLayoutPanel1.TabIndex = 2
        '
        'LbCodeSolicitud
        '
        Me.LbCodeSolicitud.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LbCodeSolicitud.AutoSize = True
        Me.LbCodeSolicitud.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbCodeSolicitud.ForeColor = System.Drawing.Color.Black
        Me.LbCodeSolicitud.Location = New System.Drawing.Point(246, 2)
        Me.LbCodeSolicitud.Name = "LbCodeSolicitud"
        Me.LbCodeSolicitud.Size = New System.Drawing.Size(16, 21)
        Me.LbCodeSolicitud.TabIndex = 2
        Me.LbCodeSolicitud.Text = "-"
        '
        'LbCodeEnsayo
        '
        Me.LbCodeEnsayo.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LbCodeEnsayo.AutoSize = True
        Me.LbCodeEnsayo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbCodeEnsayo.ForeColor = System.Drawing.Color.Black
        Me.LbCodeEnsayo.Location = New System.Drawing.Point(246, 27)
        Me.LbCodeEnsayo.Name = "LbCodeEnsayo"
        Me.LbCodeEnsayo.Size = New System.Drawing.Size(16, 21)
        Me.LbCodeEnsayo.TabIndex = 4
        Me.LbCodeEnsayo.Text = "-"
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label7.Location = New System.Drawing.Point(3, 4)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(57, 19)
        Me.Label7.TabIndex = 1
        Me.Label7.Text = "Tensión"
        '
        'LbGenTension
        '
        Me.LbGenTension.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LbGenTension.AutoSize = True
        Me.LbGenTension.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbGenTension.Location = New System.Drawing.Point(226, 3)
        Me.LbGenTension.Name = "LbGenTension"
        Me.LbGenTension.Size = New System.Drawing.Size(16, 21)
        Me.LbGenTension.TabIndex = 2
        Me.LbGenTension.Text = "-"
        '
        'Label16
        '
        Me.Label16.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label16.Location = New System.Drawing.Point(3, 86)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(66, 19)
        Me.Label16.TabIndex = 3
        Me.Label16.Text = "Duración"
        '
        'LbGenDuracion
        '
        Me.LbGenDuracion.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LbGenDuracion.AutoSize = True
        Me.LbGenDuracion.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbGenDuracion.Location = New System.Drawing.Point(226, 85)
        Me.LbGenDuracion.Name = "LbGenDuracion"
        Me.LbGenDuracion.Size = New System.Drawing.Size(16, 21)
        Me.LbGenDuracion.TabIndex = 4
        Me.LbGenDuracion.Text = "-"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(64, 20)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 19)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Elemento"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(160, 20)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(42, 19)
        Me.Label6.TabIndex = 3
        Me.Label6.Text = "Clase"
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel3.ColumnCount = 2
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43.49593!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56.50407!))
        Me.TableLayoutPanel3.Controls.Add(Me.LbGenTension, 1, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.Label7, 0, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.Label11, 0, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.LbGenTemperatura, 1, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.LbGenDuracion, 1, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.Label16, 0, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.Label23, 0, 2)
        Me.TableLayoutPanel3.Controls.Add(Me.LbGenHumedad, 1, 2)
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(526, 35)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 4
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(245, 110)
        Me.TableLayoutPanel3.TabIndex = 3
        '
        'Label11
        '
        Me.Label11.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label11.Location = New System.Drawing.Point(3, 31)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(87, 19)
        Me.Label11.TabIndex = 5
        Me.Label11.Text = "Temperatura"
        '
        'LbGenTemperatura
        '
        Me.LbGenTemperatura.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LbGenTemperatura.AutoSize = True
        Me.LbGenTemperatura.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbGenTemperatura.Location = New System.Drawing.Point(226, 30)
        Me.LbGenTemperatura.Name = "LbGenTemperatura"
        Me.LbGenTemperatura.Size = New System.Drawing.Size(16, 21)
        Me.LbGenTemperatura.TabIndex = 6
        Me.LbGenTemperatura.Text = "-"
        '
        'Label23
        '
        Me.Label23.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label23.Location = New System.Drawing.Point(3, 58)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(69, 19)
        Me.Label23.TabIndex = 7
        Me.Label23.Text = "Humedad"
        '
        'LbGenHumedad
        '
        Me.LbGenHumedad.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LbGenHumedad.AutoSize = True
        Me.LbGenHumedad.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbGenHumedad.Location = New System.Drawing.Point(226, 57)
        Me.LbGenHumedad.Name = "LbGenHumedad"
        Me.LbGenHumedad.Size = New System.Drawing.Size(16, 21)
        Me.LbGenHumedad.TabIndex = 8
        Me.LbGenHumedad.Text = "-"
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(4, 20)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(31, 19)
        Me.Label9.TabIndex = 1
        Me.Label9.Text = "Pos"
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(368, 20)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(63, 19)
        Me.Label10.TabIndex = 6
        Me.Label10.Text = "Inc [mA]"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label12
        '
        Me.Label12.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(280, 11)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(58, 38)
        Me.Label12.TabIndex = 5
        Me.Label12.Text = "In Falla  [mA]"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label14
        '
        Me.Label14.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(211, 11)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(57, 38)
        Me.Label14.TabIndex = 4
        Me.Label14.Text = "Tensión  [kV]"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label20
        '
        Me.Label20.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label20.ForeColor = System.Drawing.Color.Black
        Me.Label20.Location = New System.Drawing.Point(556, 20)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(101, 19)
        Me.Label20.TabIndex = 7
        Me.Label20.Text = "Observaciones"
        '
        'TableLayoutPanel7
        '
        Me.TableLayoutPanel7.ColumnCount = 7
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.263158!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.26316!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.578948!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.815789!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.605263!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.07895!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.26316!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel7.Controls.Add(Me.Label20, 6, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.Label9, 0, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.Label10, 5, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.Label14, 3, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.Label6, 2, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.Label3, 1, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.Label12, 4, 0)
        Me.TableLayoutPanel7.Location = New System.Drawing.Point(12, 160)
        Me.TableLayoutPanel7.Name = "TableLayoutPanel7"
        Me.TableLayoutPanel7.RowCount = 1
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.TableLayoutPanel7.Size = New System.Drawing.Size(760, 60)
        Me.TableLayoutPanel7.TabIndex = 4
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 7
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.394737!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.13158!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.18421!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.078947!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.736842!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.07895!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.26316!))
        Me.TableLayoutPanel2.Controls.Add(Me.LbNodo1, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LbElemento1, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LbClase1, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LbTension1, 3, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LbFalla1, 4, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.PnCorriente1, 5, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LbComment1, 6, 0)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(12, 223)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 1
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(760, 30)
        Me.TableLayoutPanel2.TabIndex = 6
        '
        'LbNodo1
        '
        Me.LbNodo1.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LbNodo1.AutoSize = True
        Me.LbNodo1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbNodo1.Location = New System.Drawing.Point(22, 4)
        Me.LbNodo1.Name = "LbNodo1"
        Me.LbNodo1.Size = New System.Drawing.Size(16, 21)
        Me.LbNodo1.TabIndex = 1
        Me.LbNodo1.Text = "-"
        '
        'LbElemento1
        '
        Me.LbElemento1.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbElemento1.AutoSize = True
        Me.LbElemento1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbElemento1.Location = New System.Drawing.Point(44, 4)
        Me.LbElemento1.Name = "LbElemento1"
        Me.LbElemento1.Size = New System.Drawing.Size(16, 21)
        Me.LbElemento1.TabIndex = 2
        Me.LbElemento1.Text = "-"
        '
        'LbClase1
        '
        Me.LbClase1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LbClase1.AutoSize = True
        Me.LbClase1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbClase1.Location = New System.Drawing.Point(171, 4)
        Me.LbClase1.Name = "LbClase1"
        Me.LbClase1.Size = New System.Drawing.Size(16, 21)
        Me.LbClase1.TabIndex = 3
        Me.LbClase1.Text = "-"
        '
        'LbTension1
        '
        Me.LbTension1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LbTension1.AutoSize = True
        Me.LbTension1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbTension1.Location = New System.Drawing.Point(229, 4)
        Me.LbTension1.Name = "LbTension1"
        Me.LbTension1.Size = New System.Drawing.Size(16, 21)
        Me.LbTension1.TabIndex = 4
        Me.LbTension1.Text = "-"
        '
        'LbFalla1
        '
        Me.LbFalla1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LbFalla1.AutoSize = True
        Me.LbFalla1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbFalla1.Location = New System.Drawing.Point(301, 4)
        Me.LbFalla1.Name = "LbFalla1"
        Me.LbFalla1.Size = New System.Drawing.Size(16, 21)
        Me.LbFalla1.TabIndex = 5
        Me.LbFalla1.Text = "-"
        '
        'PnCorriente1
        '
        Me.PnCorriente1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PnCorriente1.BackColor = System.Drawing.Color.LightGray
        Me.PnCorriente1.Controls.Add(Me.LbCorriente1)
        Me.PnCorriente1.Location = New System.Drawing.Point(349, 3)
        Me.PnCorriente1.Name = "PnCorriente1"
        Me.PnCorriente1.Size = New System.Drawing.Size(100, 24)
        Me.PnCorriente1.TabIndex = 6
        '
        'LbCorriente1
        '
        Me.LbCorriente1.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LbCorriente1.BackColor = System.Drawing.Color.LightGray
        Me.LbCorriente1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.LbCorriente1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbCorriente1.ForeColor = System.Drawing.Color.DimGray
        Me.LbCorriente1.Location = New System.Drawing.Point(4, 1)
        Me.LbCorriente1.Name = "LbCorriente1"
        Me.LbCorriente1.ReadOnly = True
        Me.LbCorriente1.Size = New System.Drawing.Size(92, 22)
        Me.LbCorriente1.TabIndex = 0
        Me.LbCorriente1.Text = "-"
        Me.LbCorriente1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LbComment1
        '
        Me.LbComment1.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LbComment1.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.LbComment1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.LbComment1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbComment1.Location = New System.Drawing.Point(456, 4)
        Me.LbComment1.MaxLength = 512
        Me.LbComment1.Name = "LbComment1"
        Me.LbComment1.Size = New System.Drawing.Size(301, 22)
        Me.LbComment1.TabIndex = 7
        '
        'TableLayoutPanel4
        '
        Me.TableLayoutPanel4.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.TableLayoutPanel4.ColumnCount = 1
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel4.Controls.Add(Me.LbTitle, 0, 0)
        Me.TableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.TableLayoutPanel4.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.TableLayoutPanel4.ForeColor = System.Drawing.Color.Transparent
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel4.Margin = New System.Windows.Forms.Padding(10, 3, 3, 3)
        Me.TableLayoutPanel4.Name = "TableLayoutPanel4"
        Me.TableLayoutPanel4.RowCount = 1
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel4.Size = New System.Drawing.Size(784, 0)
        Me.TableLayoutPanel4.TabIndex = 1
        Me.TableLayoutPanel4.Visible = False
        '
        'LbTitle
        '
        Me.LbTitle.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LbTitle.AutoSize = True
        Me.LbTitle.BackColor = System.Drawing.Color.Transparent
        Me.LbTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.LbTitle.ForeColor = System.Drawing.Color.White
        Me.LbTitle.Location = New System.Drawing.Point(322, 0)
        Me.LbTitle.Name = "LbTitle"
        Me.LbTitle.Size = New System.Drawing.Size(139, 1)
        Me.LbTitle.TabIndex = 0
        Me.LbTitle.Text = "DEG-220001-0005"
        '
        'TableLayoutPanel5
        '
        Me.TableLayoutPanel5.ColumnCount = 7
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.394737!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.13158!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.18421!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.078947!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.736842!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.07895!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.26316!))
        Me.TableLayoutPanel5.Controls.Add(Me.LbComment2, 6, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.LbNodo2, 0, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.LbElemento2, 1, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.LbClase2, 2, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.LbTension2, 3, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.LbFalla2, 4, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.PnCorriente2, 5, 0)
        Me.TableLayoutPanel5.Location = New System.Drawing.Point(12, 255)
        Me.TableLayoutPanel5.Name = "TableLayoutPanel5"
        Me.TableLayoutPanel5.RowCount = 1
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel5.Size = New System.Drawing.Size(760, 30)
        Me.TableLayoutPanel5.TabIndex = 7
        '
        'LbComment2
        '
        Me.LbComment2.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LbComment2.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.LbComment2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.LbComment2.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbComment2.Location = New System.Drawing.Point(456, 4)
        Me.LbComment2.MaxLength = 512
        Me.LbComment2.Name = "LbComment2"
        Me.LbComment2.Size = New System.Drawing.Size(301, 22)
        Me.LbComment2.TabIndex = 10
        '
        'LbNodo2
        '
        Me.LbNodo2.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LbNodo2.AutoSize = True
        Me.LbNodo2.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbNodo2.Location = New System.Drawing.Point(22, 4)
        Me.LbNodo2.Name = "LbNodo2"
        Me.LbNodo2.Size = New System.Drawing.Size(16, 21)
        Me.LbNodo2.TabIndex = 1
        Me.LbNodo2.Text = "-"
        '
        'LbElemento2
        '
        Me.LbElemento2.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbElemento2.AutoSize = True
        Me.LbElemento2.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbElemento2.Location = New System.Drawing.Point(44, 4)
        Me.LbElemento2.Name = "LbElemento2"
        Me.LbElemento2.Size = New System.Drawing.Size(16, 21)
        Me.LbElemento2.TabIndex = 2
        Me.LbElemento2.Text = "-"
        '
        'LbClase2
        '
        Me.LbClase2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LbClase2.AutoSize = True
        Me.LbClase2.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbClase2.Location = New System.Drawing.Point(171, 4)
        Me.LbClase2.Name = "LbClase2"
        Me.LbClase2.Size = New System.Drawing.Size(16, 21)
        Me.LbClase2.TabIndex = 3
        Me.LbClase2.Text = "-"
        '
        'LbTension2
        '
        Me.LbTension2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LbTension2.AutoSize = True
        Me.LbTension2.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbTension2.Location = New System.Drawing.Point(229, 4)
        Me.LbTension2.Name = "LbTension2"
        Me.LbTension2.Size = New System.Drawing.Size(16, 21)
        Me.LbTension2.TabIndex = 4
        Me.LbTension2.Text = "-"
        '
        'LbFalla2
        '
        Me.LbFalla2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LbFalla2.AutoSize = True
        Me.LbFalla2.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbFalla2.Location = New System.Drawing.Point(301, 4)
        Me.LbFalla2.Name = "LbFalla2"
        Me.LbFalla2.Size = New System.Drawing.Size(16, 21)
        Me.LbFalla2.TabIndex = 5
        Me.LbFalla2.Text = "-"
        '
        'PnCorriente2
        '
        Me.PnCorriente2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PnCorriente2.BackColor = System.Drawing.Color.LightGray
        Me.PnCorriente2.Controls.Add(Me.LbCorriente2)
        Me.PnCorriente2.Location = New System.Drawing.Point(349, 3)
        Me.PnCorriente2.Name = "PnCorriente2"
        Me.PnCorriente2.Size = New System.Drawing.Size(100, 24)
        Me.PnCorriente2.TabIndex = 6
        '
        'LbCorriente2
        '
        Me.LbCorriente2.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LbCorriente2.BackColor = System.Drawing.Color.LightGray
        Me.LbCorriente2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.LbCorriente2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbCorriente2.ForeColor = System.Drawing.Color.DimGray
        Me.LbCorriente2.Location = New System.Drawing.Point(4, 1)
        Me.LbCorriente2.Name = "LbCorriente2"
        Me.LbCorriente2.ReadOnly = True
        Me.LbCorriente2.Size = New System.Drawing.Size(92, 22)
        Me.LbCorriente2.TabIndex = 0
        Me.LbCorriente2.Text = "-"
        Me.LbCorriente2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LineHeader
        '
        Me.LineHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(143, Byte), Integer))
        Me.LineHeader.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.LineHeader.ForeColor = System.Drawing.Color.Black
        Me.LineHeader.Location = New System.Drawing.Point(12, 220)
        Me.LineHeader.Name = "LineHeader"
        Me.LineHeader.Size = New System.Drawing.Size(760, 1)
        Me.LineHeader.TabIndex = 5
        '
        'Timer1
        '
        Me.Timer1.Interval = 3000
        '
        'LbComment
        '
        Me.LbComment.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LbComment.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.LbComment.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.LbComment.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.LbComment.Location = New System.Drawing.Point(12, 320)
        Me.LbComment.Margin = New System.Windows.Forms.Padding(0)
        Me.LbComment.Name = "LbComment"
        Me.LbComment.Size = New System.Drawing.Size(759, 69)
        Me.LbComment.TabIndex = 10
        Me.LbComment.Text = ""
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(15, 290)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(82, 19)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Comentario"
        '
        'NotifyLayout
        '
        Me.NotifyLayout.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.NotifyLayout.ColumnCount = 1
        Me.NotifyLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.NotifyLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.NotifyLayout.Controls.Add(Me.LbMessage, 0, 0)
        Me.NotifyLayout.Dock = System.Windows.Forms.DockStyle.Top
        Me.NotifyLayout.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.NotifyLayout.ForeColor = System.Drawing.Color.Transparent
        Me.NotifyLayout.Location = New System.Drawing.Point(0, 0)
        Me.NotifyLayout.Name = "NotifyLayout"
        Me.NotifyLayout.RowCount = 1
        Me.NotifyLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.NotifyLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.NotifyLayout.Size = New System.Drawing.Size(784, 25)
        Me.NotifyLayout.TabIndex = 33
        Me.NotifyLayout.Visible = False
        '
        'LbMessage
        '
        Me.LbMessage.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LbMessage.AutoSize = True
        Me.LbMessage.BackColor = System.Drawing.Color.Transparent
        Me.LbMessage.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LbMessage.ForeColor = System.Drawing.Color.DarkGreen
        Me.LbMessage.Location = New System.Drawing.Point(3, 3)
        Me.LbMessage.Name = "LbMessage"
        Me.LbMessage.Padding = New System.Windows.Forms.Padding(50, 0, 0, 0)
        Me.LbMessage.Size = New System.Drawing.Size(188, 19)
        Me.LbMessage.TabIndex = 1
        Me.LbMessage.Text = "Mensajes de eventos"
        '
        'EnsayosResultadoView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(784, 401)
        Me.Controls.Add(Me.NotifyLayout)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.LbComment)
        Me.Controls.Add(Me.LineHeader)
        Me.Controls.Add(Me.TableLayoutPanel5)
        Me.Controls.Add(Me.TableLayoutPanel4)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Controls.Add(Me.TableLayoutPanel7)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.TableLayoutPanel3)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "EnsayosResultadoView"
        Me.Opacity = 0.96R
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.TableLayoutPanel3.PerformLayout()
        Me.TableLayoutPanel7.ResumeLayout(False)
        Me.TableLayoutPanel7.PerformLayout()
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel2.PerformLayout()
        Me.PnCorriente1.ResumeLayout(False)
        Me.PnCorriente1.PerformLayout()
        Me.TableLayoutPanel4.ResumeLayout(False)
        Me.TableLayoutPanel4.PerformLayout()
        Me.TableLayoutPanel5.ResumeLayout(False)
        Me.TableLayoutPanel5.PerformLayout()
        Me.PnCorriente2.ResumeLayout(False)
        Me.PnCorriente2.PerformLayout()
        Me.NotifyLayout.ResumeLayout(False)
        Me.NotifyLayout.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents LbGenTension As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents LbCodeSolicitud As Label
    Friend WithEvents LbCodeEnsayo As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents LbGenDuracion As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents LbGenHumedad As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents LbGenTemperatura As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents LbNodo1 As Label
    Friend WithEvents LbElemento1 As Label
    Friend WithEvents LbClase1 As Label
    Friend WithEvents LbTension1 As Label
    Friend WithEvents LbFalla1 As Label
    Friend WithEvents PnCorriente1 As Panel
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents LbTitle As Label
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents LbNodo2 As Label
    Friend WithEvents LbElemento2 As Label
    Friend WithEvents LbClase2 As Label
    Friend WithEvents LbTension2 As Label
    Friend WithEvents LbFalla2 As Label
    Friend WithEvents PnCorriente2 As Panel
    Friend WithEvents LineHeader As Panel
    Friend WithEvents LbComment1 As TextBox
    Friend WithEvents LbComment2 As TextBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents LbCorriente1 As TextBox
    Friend WithEvents LbCorriente2 As TextBox
    Friend WithEvents LbComment As RichTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents NotifyLayout As TableLayoutPanel
    Friend WithEvents LbMessage As Label
End Class
