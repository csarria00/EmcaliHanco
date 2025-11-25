Imports System.IO
Imports System.Net


Public Class App

    Public Enum ExportTableAs
        None = 0
        Txt
        Csv
        Xls
        Xlsm
    End Enum


    Public Enum AlertType
        None = 0
        Success
        Warning
        [Error]
    End Enum


    Public Enum CrudType
        None = 0
        Create
        Edit
        Read
        Delete
    End Enum


    Public Shared DefaultLabelForeColor As Color = Color.FromArgb(48, 48, 48)
    Public Shared BackColorSuccess As Color = Color.FromArgb(220, 255, 220)
    Public Shared BackColorWarning As Color = Color.FromArgb(255, 255, 128)
    Public Shared BackColorError As Color = Color.FromArgb(255, 220, 220)
    Public Shared ForeColorSuccess As Color = Color.FromArgb(0, 100, 0)
    Public Shared ForeColorWarning As Color = Color.FromArgb(200, 100, 0)
    Public Shared ForeColorError As Color = Color.FromArgb(192, 0, 0)
    Public Shared ForeColorLink As Color = Color.FromArgb(20, 20, 200)

    Public Shared BackColorPrimary As Color = Color.FromArgb(50, 76, 150)
    Public Shared ForeColorPrimary As Color = Color.FromArgb(50, 76, 150)
    Public Shared BackColorSelectedPrimary As Color = Color.FromArgb(80, 106, 180)
    Public Shared BackColorInfo As Color = Color.FromArgb(220, 255, 255)
    Public Shared ForeColorInfo As Color = Color.FromArgb(0, 80, 80)


    Public Shared ReadOnly Property DatabaseName As String
        Get
            Return "db_hancoeppmodel_app__pc_emcali__export."
        End Get
    End Property


    Public Shared ReadOnly Property Title() As String
        Get
            Return " SGEEPP - v3.0.0.58"
        End Get
    End Property


    Public Shared ReadOnly Property FileRoutes
        Get
            Return "routes.conf"
        End Get
    End Property





    Public Shared Sub XamppInit()
        Dim running = False
        Dim procs = Process.GetProcesses()
        For Each p In procs
            If p.ProcessName.ToLower() = "xampp-control" Then
                running = True
                Exit For
            End If
        Next


        If running = False Then
            Try
                Process.Start("C:\xampp\xampp-control.exe")
            Catch ex As Exception
                'App.Toast(ex.StackTrace)
            End Try
        End If
    End Sub


    Public Shared Sub OpenModal(form As System.Windows.Forms.Form)
        Try
            form.Show()
        Catch ex As Exception
        End Try
    End Sub


    Public Shared Function OpenModalDialog(form As System.Windows.Forms.Form) As DialogResult
        Dim result As DialogResult = DialogResult.None

        Try
            Using f As System.Windows.Forms.Form = form
                result = f.ShowDialog()
            End Using
        Catch ex As Exception
        End Try

        Return result
    End Function

    Public Shared Sub Toast(message As String, Optional classname As Object = Nothing)
        If classname Is Nothing Then
            MsgBox(message, vbInformation, App.Title)
        Else
            MsgBox($"{classname}: {vbNewLine}{vbNewLine}{message}", vbInformation, App.Title)
        End If
    End Sub

    Public Shared Sub Toast(ex As Exception, Optional classname As Object = Nothing)
        If classname Is Nothing Then
            MsgBox(
                    ex.Message &
                    vbNewLine & vbNewLine &
                    ex.StackTrace,
                    vbInformation,
                    App.Title
                )
        Else
            MsgBox(
                    classname.ToString() + ": " &
                    vbNewLine & vbNewLine &
                    ex.Message &
                    vbNewLine & vbNewLine &
                    ex.StackTrace,
                    vbInformation,
                    App.Title
                )
        End If
    End Sub


    Public Shared Function FileExists(filename As String) As Boolean
        If IO.File.Exists(filename) = False Then
            Dim file = IO.Path.GetFileName(filename)
            Dim dir = IO.Path.GetDirectoryName(filename)
            App.Toast($"No se pudo encontrar el archivo {file} en {vbNewLine}{dir}")
            Return False
        End If

        Return True
    End Function




    'Public Shared Async Function InvokeNotify(notifyLayout As TableLayoutPanel, text As String, type As App.AlertType) As Task
    '    App.Toast(text)
    '    Await Task.Delay(1)
    '    App.ShowMessage(notifyLayout, Nothing, App.AlertType.None)
    '    Await Task.Delay(100)

    '    App.ShowMessage(notifyLayout, text, type)
    '    Await Task.Delay(6000)
    '    App.ShowMessage(notifyLayout, Nothing, App.AlertType.None)
    'End Function

    'Public Shared Function ShowMessage(notifyLayout As TableLayoutPanel, text As String, messageType As App.AlertType) As String
    '    notifyLayout.Visible = False

    '    If Not text Is Nothing Then
    '        Dim nlines = text.Split(vbNewLine).Length
    '        Dim size = notifyLayout.Size
    '        notifyLayout.Size = New Size(size.Width, 20 * nlines)
    '    End If


    '    Select Case messageType
    '        Case App.AlertType.None
    '            notifyLayout.Visible = False


    '        Case App.AlertType.Success
    '            notifyLayout.BackColor = App.BackColorSuccess
    '            If notifyLayout.Controls.Count Then
    '                Dim control = notifyLayout.Controls(0)
    '                control.ForeColor = App.ForeColorSuccess
    '                If TypeOf control Is LinkLabel Then
    '                    Dim link As LinkLabel = control
    '                    link.LinkColor = App.ForeColorSuccess
    '                End If
    '                notifyLayout.Controls(0).Text = text
    '            End If
    '            notifyLayout.Visible = True


    '        Case App.AlertType.Error
    '            notifyLayout.BackColor = App.BackColorError
    '            If notifyLayout.Controls.Count Then
    '                Dim control = notifyLayout.Controls(0)
    '                control.ForeColor = App.ForeColorError
    '                If TypeOf control Is LinkLabel Then
    '                    Dim link As LinkLabel = control
    '                    link.LinkColor = App.ForeColorError
    '                End If
    '                notifyLayout.Controls(0).Text = text
    '            End If
    '            notifyLayout.Visible = True


    '        Case App.AlertType.Warning
    '            notifyLayout.BackColor = App.BackColorWarning
    '            If notifyLayout.Controls.Count Then
    '                Dim control = notifyLayout.Controls(0)
    '                control.ForeColor = App.ForeColorWarning
    '                If TypeOf control Is LinkLabel Then
    '                    Dim link As LinkLabel = control
    '                    link.LinkColor = Color.FromArgb(200, 100, 0)
    '                End If
    '                notifyLayout.Controls(0).Text = text
    '            End If
    '            notifyLayout.Visible = True

    '    End Select

    '    Return text
    'End Function



    'Public Shared Sub AddClickHandlerToAnyControl(mCtrl As Control)

    '    If mCtrl IsNot Nothing Then
    '        AddHandler mCtrl.Click, Sub(sender As Object, e As EventArgs)
    '                                    Dim currentCtrl As Object = sender

    '                                    Dim xLeft As Integer = 0
    '                                    Dim yTop As Integer = 0

    '                                    While (currentCtrl IsNot Nothing)
    '                                        xLeft += CType(currentCtrl, Control).Location.X
    '                                        yTop += CType(currentCtrl, Control).Location.Y
    '                                        currentCtrl = CType(currentCtrl, Control).Parent
    '                                    End While

    '                                    MsgBox("X : " & xLeft & " Y : " & yTop)

    '                                    Console.WriteLine("Left from Form = " & xLeft)
    '                                    Console.WriteLine("Top  from Form = " & yTop)
    '                                End Sub



    '        If mCtrl.Controls.Count > 0 Then
    '            For Each child In mCtrl.Controls
    '                AddClickHandlerToAnyControl(child)
    '            Next
    '        End If

    '    End If


    'End Sub


End Class

