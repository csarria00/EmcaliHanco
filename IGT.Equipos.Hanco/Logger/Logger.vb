Imports System.IO
Imports IGT.Equipos.Core
Imports System.Threading
Imports System.Diagnostics

''' <summary>
''' Singleton responsable de enrutar mensajes a archivos de log (LogModel).
''' Añadido:
'''  - Propiedad Enabled para activar/desactivar logging en tiempo de ejecución.
'''  - Propiedad DebugOutput para emitir también Debug.WriteLine.
'''  - Manejo defensivo al resolver carpeta de logs y creación de directorios.
'''  - Mejor manejo de excepciones (no lanzar desde el logger).
''' </summary>
Public NotInheritable Class Logger
    Private Shared ReadOnly _instance As New Lazy(Of Logger)(Function() New Logger())
    Private ReadOnly _logModels As New Dictionary(Of String, LogModel)
    Private ReadOnly _modelsLock As New Object()

    ' Ruta base para logs. Se inicializa en el constructor con fallback seguro.
    Private ReadOnly _logFolder As String

    ' Configuración runtime
    Public Property Enabled As Boolean = True
    Public Property DebugOutput As Boolean = False

    ' Constructor privado para Singleton
    Private Sub New()
        ' Intentar obtener ruta desde Routes, con fallback a carpeta "logs" en BaseDirectory
        Dim folder As String = AppDomain.CurrentDomain.BaseDirectory
        Try
            Dim cfgFolder = Nothing
            Try
                cfgFolder = Routes.Instance?.Folder?.Logs
            Catch
                cfgFolder = Nothing
            End Try

            If Not String.IsNullOrWhiteSpace(cfgFolder) Then
                folder = cfgFolder
            Else
                folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs")
            End If
        Catch ex As Exception
            Try
                Debug.WriteLine($"Logger ctor: fallo al resolver carpeta logs: {ex.Message}")
            Catch
            End Try
            folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs")
        End Try

        _logFolder = folder

        ' Asegurar directorio (no debe lanzar)
        Try
            If Not Directory.Exists(_logFolder) Then
                Directory.CreateDirectory(_logFolder)
            End If
        Catch ex As Exception
            Try
                Debug.WriteLine($"Logger ctor: no se pudo crear folder logs '{_logFolder}': {ex.Message}")
            Catch
            End Try
            ' fallback a base directory
            _logFolder = AppDomain.CurrentDomain.BaseDirectory
        End Try

        ' Inicializar con el log principal (silencioso en caso de fallo)
        Try
            GetLog(LogModel.Filename1)
        Catch ex As Exception
            Try
                Debug.WriteLine($"Logger ctor: GetLog fallo: {ex.Message}")
            Catch
            End Try
        End Try
    End Sub

    ' Instancia global
    Public Shared ReadOnly Property Instance As Logger
        Get
            Return _instance.Value
        End Get
    End Property

    ''' <summary>
    ''' Escribe un mensaje al log principal. No lanza excepciones.
    ''' </summary>
    Public Sub Write(content As String, typeOfLog As LogModel.LogType)
        If Not Enabled Then
            If DebugOutput Then Debug.WriteLine($"Logger disabled - skip: {content}")
            Return
        End If

        Try
            Dim log = GetLog(LogModel.Filename1)
            Dim timestamp = GetTimestamp()
            Dim usuario = TryGetUsuario()

            Dim message = $"{timestamp}{vbTab}{usuario}{vbTab}{CInt(typeOfLog)}{vbTab}{content}{vbNewLine}"
            log.Add(message)

            If DebugOutput Then
                Debug.WriteLine($"LOG [{timestamp}] [{usuario}] [{typeOfLog}] {content}")
            End If
        Catch ex As Exception
            ' No interrumpir la aplicación por problemas de logging
            Try
                Debug.WriteLine($"Logger.Write fallo: {ex.ToString()}")
            Catch
            End Try
        End Try
    End Sub

    ''' <summary>
    ''' Escribe en un log específico (nombre de archivo). Devuelve timestamp usado.
    ''' </summary>
    Public Function WriteToFile(filename As String, content As String, typeOfLog As LogModel.LogType) As String
        If Not Enabled Then
            If DebugOutput Then Debug.WriteLine($"Logger disabled - skip WriteToFile: {filename} {content}")
            Return GetTimestamp()
        End If

        Try
            Dim log = GetLog(filename)
            Dim timestamp = GetTimestamp()
            Dim usuario = TryGetUsuario()

            Dim message = $"{timestamp}{vbTab}{usuario}{vbTab}{CInt(typeOfLog)}{vbTab}{content}{vbNewLine}"
            log.Add(message)

            If DebugOutput Then
                Debug.WriteLine($"LOGFILE:{filename} [{timestamp}] [{usuario}] [{typeOfLog}] {content}")
            End If

            Return timestamp
        Catch ex As Exception
            Try
                Debug.WriteLine($"Logger.WriteToFile fallo: {ex.ToString()}")
            Catch
            End Try
            Return GetTimestamp()
        End Try
    End Function

    ' Obtener o crear un LogModel específico (thread-safe)
    Private Function GetLog(filename As String) As LogModel
        SyncLock _modelsLock
            If Not _logModels.ContainsKey(filename) Then
                Try
                    ' Asegurar ruta del folder antes de crear LogModel
                    Try
                        If Not Directory.Exists(_logFolder) Then Directory.CreateDirectory(_logFolder)
                    Catch
                    End Try

                    _logModels(filename) = New LogModel(filename, _logFolder)
                Catch ex As Exception
                    Try
                        Debug.WriteLine($"Logger.GetLog: no se pudo crear LogModel para {filename}: {ex.Message}")
                    Catch
                    End Try
                    ' fallback: intentar con carpeta por defecto
                    _logModels(filename) = New LogModel(filename, AppDomain.CurrentDomain.BaseDirectory)
                End Try
            End If
            Return _logModels(filename)
        End SyncLock
    End Function

    ' Helper: obtiene nombre de usuario de sesión si está disponible (seguro)
    Private Function TryGetUsuario() As String
        Try
            If SessionManager.CurrentSession IsNot Nothing Then
                Return SessionManager.CurrentSession.NombreCompeto
            End If
        Catch
        End Try
        Return "Sistema"
    End Function

    ' Generar timestamp consistente
    Private Shared Function GetTimestamp() As String
        Dim d = Date.Now
        Return $"{d.Year:0000}-{d.Month:00}-{d.Day:00} {d.Hour:00}:{d.Minute:00}:{d.Second:00}.{d.Millisecond:000}"
    End Function
End Class
