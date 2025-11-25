Imports System.Diagnostics
Imports System.IO
Imports System.Linq
Imports System.ServiceProcess ' Para ServiceController
Imports Microsoft.Win32 ' Para el registro de Windows

Public Class XamppManager
    Private Const XamppControlExe As String = "xampp-control.exe"
    Private Const DefaultXamppPath As String = "C:\xampp\"

    ' Eventos para notificar al UI
    Public Event XamppStarted(sender As Object, e As EventArgs)
    Public Event XamppFailed(sender As Object, e As String)
    Public Event XamppNotFound(sender As Object, e As EventArgs)

    ''' <summary>
    ''' Verifica e inicia XAMPP si no está en ejecución
    ''' </summary>
    ''' <returns>True si XAMPP está funcionando, False si no</returns>
    Public Function InitializeXampp() As Boolean
        ' 1. Verificar si XAMPP ya está corriendo
        If IsXamppRunning() Then
            Return True
        End If

        ' 2. Verificar si XAMPP está instalado
        Dim xamppPath As String = FindXamppPath()
        If String.IsNullOrEmpty(xamppPath) Then
            RaiseEvent XamppNotFound(Me, EventArgs.Empty)
            Return False
        End If

        ' 3. Intentar iniciar XAMPP
        Try
            Dim startInfo As New ProcessStartInfo() With {
                .FileName = Path.Combine(xamppPath, XamppControlExe),
                .UseShellExecute = True,
                .Verb = "runas" ' Intentar ejecutar como administrador si es necesario
            }

            Dim process As Process = Process.Start(startInfo)

            ' Esperar un momento para que el proceso se inicie
            System.Threading.Thread.Sleep(2000)

            ' Verificar si se inició correctamente
            If IsXamppRunning() Then
                RaiseEvent XamppStarted(Me, EventArgs.Empty)
                Return True
            Else
                RaiseEvent XamppFailed(Me, "XAMPP no se pudo iniciar correctamente")
                Return False
            End If

        Catch ex As System.ComponentModel.Win32Exception When ex.NativeErrorCode = 1223
            ' El usuario canceló el UAC (permiso de administrador)
            RaiseEvent XamppFailed(Me, "Se requieren privilegios de administrador para iniciar XAMPP")
            Return False
        Catch ex As Exception
            RaiseEvent XamppFailed(Me, $"Error al iniciar XAMPP: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Verifica si el panel de control de XAMPP está en ejecución
    ''' </summary>
    Public Function IsXamppRunning() As Boolean
        Return Process.GetProcessesByName("xampp-control").Any()
    End Function

    ''' <summary>
    ''' Busca la ruta de instalación de XAMPP en ubicaciones comunes
    ''' </summary>
    Private Function FindXamppPath() As String
        ' 1. Verificar la ubicación por defecto
        Dim defaultPath As String = Path.Combine(DefaultXamppPath, XamppControlExe)
        If File.Exists(defaultPath) Then
            Return DefaultXamppPath
        End If

        ' 2. Buscar en otras unidades (D:, E:, etc.)
        For Each drive As DriveInfo In DriveInfo.GetDrives().Where(Function(d) d.DriveType = DriveType.Fixed)
            Dim path As String = System.IO.Path.Combine(drive.Name, "xampp", XamppControlExe)
            If File.Exists(path) Then
                Return System.IO.Path.Combine(drive.Name, "xampp")
            End If
        Next

        ' 3. Buscar en el PATH del sistema
        Dim paths() As String = Environment.GetEnvironmentVariable("PATH").Split(";"c)
        For Each path As String In paths
            If path.ToLower().Contains("xampp") Then
                Dim fullPath As String = System.IO.Path.Combine(path, XamppControlExe)
                If File.Exists(fullPath) Then
                    Return path
                End If
            End If
        Next

        ' 4. Buscar en el registro de Windows
        Try
            Dim regKey As RegistryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\XAMPP")
            If regKey IsNot Nothing Then
                Dim regPath As String = regKey.GetValue("Install_Dir")?.ToString()

                If Not String.IsNullOrEmpty(regPath) Then
                    Dim fullPath As String = Path.Combine(regPath, XamppControlExe)
                    If File.Exists(fullPath) Then
                        Return regPath
                    End If
                End If
            End If
        Catch ex As Exception
            ' No se pudo acceder al registro
        End Try

        Return String.Empty
    End Function

    ''' <summary>
    ''' Verifica si los servicios principales de XAMPP (Apache y MySQL) están corriendo
    ''' </summary>
    Public Function AreXamppServicesRunning() As Boolean
        Try
            Dim services() As ServiceController = ServiceController.GetServices()
            Dim apacheRunning As Boolean = services.Any(Function(s) s.ServiceName.StartsWith("Apache") AndAlso s.Status = ServiceControllerStatus.Running)
            Dim mysqlRunning As Boolean = services.Any(Function(s) s.ServiceName.StartsWith("mysql") AndAlso s.Status = ServiceControllerStatus.Running)

            Return apacheRunning AndAlso mysqlRunning
        Catch ex As Exception
            Return False
        End Try
    End Function
End Class