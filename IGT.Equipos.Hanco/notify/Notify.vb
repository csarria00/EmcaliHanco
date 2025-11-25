Imports System.Runtime.CompilerServices
Imports IGT.Equipos.Core

Public Class Notify

    Public Shared height As Integer = 0

    Sub New(text As String, type As App.AlertType)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Me.Location = New Point(Screen.PrimaryScreen.Bounds.Width - Me.Size.Width, Notify.height)
        Me.ShowMessage(Me.TableLayoutPanel1, text, type)
    End Sub


    Private Sub Notify_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Notify.height += Me.Size.Height
    End Sub


    Sub ShowMessage(notifyLayout As TableLayoutPanel, text As String, messageType As App.AlertType)
        notifyLayout.Visible = False

        If Not text Is Nothing Then
            Dim nlines = text.Split(vbNewLine).Length
            Dim size = notifyLayout.Size
            notifyLayout.Size = New Size(size.Width, 20 * nlines)
        End If


        Select Case messageType
            Case App.AlertType.None
                notifyLayout.Visible = False


            Case App.AlertType.Success
                notifyLayout.BackColor = App.BackColorSuccess
                If notifyLayout.Controls.Count Then
                    Dim control = notifyLayout.Controls(0)
                    control.ForeColor = App.ForeColorSuccess
                    If TypeOf control Is LinkLabel Then
                        Dim link As LinkLabel = control
                        link.LinkColor = App.ForeColorSuccess
                    End If
                    notifyLayout.Controls(0).Text = text
                End If
                notifyLayout.Visible = True


            Case App.AlertType.Error
                notifyLayout.BackColor = App.BackColorError
                If notifyLayout.Controls.Count Then
                    Dim control = notifyLayout.Controls(0)
                    control.ForeColor = App.ForeColorError
                    If TypeOf control Is LinkLabel Then
                        Dim link As LinkLabel = control
                        link.LinkColor = App.ForeColorError
                    End If
                    notifyLayout.Controls(0).Text = text
                End If
                notifyLayout.Visible = True


            Case App.AlertType.Warning
                notifyLayout.BackColor = App.BackColorWarning
                If notifyLayout.Controls.Count Then
                    Dim control = notifyLayout.Controls(0)
                    control.ForeColor = App.ForeColorWarning
                    If TypeOf control Is LinkLabel Then
                        Dim link As LinkLabel = control
                        link.LinkColor = Color.FromArgb(200, 100, 0)
                    End If
                    notifyLayout.Controls(0).Text = text
                End If
                notifyLayout.Visible = True

        End Select
    End Sub




End Class