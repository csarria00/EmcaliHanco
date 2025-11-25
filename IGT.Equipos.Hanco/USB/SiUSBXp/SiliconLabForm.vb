Public Class SiliconLabForm
    Implements ISiUSBXpView


    Public usb As SiUSBController = Nothing

    Sub New()

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Me.usb = New SiUSBController(Me)
    End Sub

    Public WriteOnly Property IsConnected As Boolean Implements ISiUSBXpView.IsConnected
        Set(value As Boolean)
            Dim this = Me
            Me.Invoke(Sub()
                          If value = True Then
                              this.Button1.Text = "Desconectar"
                          Else
                              this.Button1.Text = "Conectar"
                          End If
                      End Sub)

        End Set
    End Property

    Public WriteOnly Property Status As SiUSBModel.ComStatus Implements ISiUSBXpView.Status
        Set(value As SiUSBModel.ComStatus)
            Dim this = Me

            Me.Invoke(Sub()
                          Select Case value
                              Case SiUSBModel.ComStatus.OnIdle
                                  this.Label1.Text = $"Estado: Idle"

                              Case SiUSBModel.ComStatus.OnConnect
                                  this.Label1.Text = $"Estado: Conectado"

                              Case SiUSBModel.ComStatus.OnDisconnect
                                  this.Label1.Text = $"Estado: Desconectado"

                              Case SiUSBModel.ComStatus.OnWrite
                                  this.Label1.Text = $"Estado: Enviando"

                              Case SiUSBModel.ComStatus.OnRead
                                  this.Label1.Text = $"Estado: Leyendo"
                          End Select
                      End Sub)
        End Set
    End Property

    Public WriteOnly Property TxBuffer As Byte() Implements ISiUSBXpView.TxBuffer
        Set(value As Byte())
            'Throw New NotImplementedException()
        End Set
    End Property

    Public WriteOnly Property RxBuffer As Byte() Implements ISiUSBXpView.RxBuffer
        Set(value As Byte())
            Dim this = Me

            Me.Invoke(Sub()
                          Dim bstrs As String = ""
                          For Each b In value
                              bstrs += $"{b.ToString("X2")}    "
                          Next

                          this.RichTextBox1.Text += bstrs.TrimEnd(vbTab) + vbNewLine
                      End Sub)
        End Set
    End Property

    Private Sub SiliconLabForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Me.usb.IsConnected = False Then
            Me.usb.Connect()

        Else
            Me.usb.Disconnect()
        End If
    End Sub

End Class