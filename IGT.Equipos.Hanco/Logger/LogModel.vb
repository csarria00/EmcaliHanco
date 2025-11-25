' Clase LogModel modificada para trabajar con el Singleton
Imports System.IO
Imports System.Text
Imports System.Diagnostics
Imports IGT.Equipos.Core

Public Class LogModel
    Public Const Filename1 As String = "hanco.app"

    Public Enum LogType
        AppModel = 0
        Sesion
        Database
        Hanco
        Com
        [Event]
        [Error]
        Info
    End Enum

    Private ReadOnly _fullPath As String
    Private ReadOnly _fileLock As New Object()

    Public Sub New(filename As String, logFolder As String)
        ' Construir ruta del fichero (formato: logFolder\filename.yyyy.MM.dd.log)
        Dim safeFolder = If(String.IsNullOrWhiteSpace(logFolder), AppDomain.CurrentDomain.BaseDirectory, logFolder)
        Dim datePart As String = Date.Now.ToString("yyyy.MM.dd")
        _fullPath = Path.Combine(safeFolder, $"{filename}.{datePart}.log")
        EnsureFileExists()
    End Sub

    Public Sub Add(content As String)
        Dim attempts As Integer = 3
        Dim delayMs As Integer = 120

        Try
            Directory.CreateDirectory(Path.GetDirectoryName(_fullPath))
        Catch ex As Exception
            Debug.WriteLine($"LogModel: no se pudo crear carpeta de logs: {ex.Message}")
            ' continuar, el intento de escritura gestionará el error
        End Try

        For attempt As Integer = 1 To attempts
            Try
                SyncLock _fileLock
                    ' Abrir en Append y permitir que otros procesos lean/escriban (sharing)
                    Using fs As New FileStream(_fullPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite)
                        Using sw As New StreamWriter(fs, Encoding.UTF8)
                            sw.Write(content)
                            sw.Flush()
                        End Using
                    End Using
                End SyncLock
                Exit For
            Catch ex As IOException
                ' Reintentar en caso de bloqueo por otro proceso
                If attempt >= attempts Then
                    Debug.WriteLine($"LogModel: fallo al escribir log (IO). Intentos={attempts}. Error={ex.Message}")
                Else
                    Threading.Thread.Sleep(delayMs)
                End If
            Catch ex As Exception
                ' No interrumpir la aplicación por el logger
                Debug.WriteLine($"LogModel: excepción inesperada al escribir log: {ex.ToString()}")
                Exit For
            End Try
        Next
    End Sub

    Private Sub EnsureFileExists()
        Try
            Dim dir = Path.GetDirectoryName(_fullPath)
            If Not String.IsNullOrEmpty(dir) Then
                Directory.CreateDirectory(dir)
            End If
            If Not File.Exists(_fullPath) Then
                ' Crear el fichero y cerrarlo inmediatamente (compartible)
                Using fs As FileStream = File.Create(_fullPath)
                End Using
            End If
        Catch ex As Exception
            Debug.WriteLine($"LogModel: error asegurando archivo de log: {ex.Message}")
        End Try
    End Sub

End Class
