Imports System.IO

''' <summary>
''' Almacena todas las rutas de archivos y directorios de la aplicación
''' </summary>
Public Class AppPaths
    ' Plantillas de documentos
    Public Property SolicitudesPath As String = ""
    Public Property GuantesPath As String = ""
    Public Property MangasPath As String = ""
    Public Property MantasPath As String = ""
    Public Property BotasPath As String = ""
    Public Property CobertoresPath As String = ""
    Public Property EntregaInformesPath As String = ""
    Public Property PlantillaIncertPath As String = ""


    ' Directorios
    Public Property FolderInformes As String = ""
    Public Property FolderExport As String = ""
    Public Property FolderLogs As String = ""
    Public Property FolderTemp As String = ""


    ''' <summary>
    ''' Verifica que todas las rutas requeridas estén configuradas
    ''' </summary>
    Public Function ValidateRequiredPaths() As Boolean
        Return Not (String.IsNullOrWhiteSpace(SolicitudesPath) OrElse
                   String.IsNullOrWhiteSpace(GuantesPath) OrElse
                   String.IsNullOrWhiteSpace(MangasPath) OrElse
                   String.IsNullOrWhiteSpace(MantasPath) OrElse
                   String.IsNullOrWhiteSpace(BotasPath) OrElse
                   String.IsNullOrWhiteSpace(CobertoresPath) OrElse
                   String.IsNullOrWhiteSpace(PlantillaIncertPath) OrElse
                   String.IsNullOrWhiteSpace(FolderInformes) OrElse
                   String.IsNullOrWhiteSpace(FolderExport) OrElse
                   String.IsNullOrWhiteSpace(FolderLogs) OrElse
                   String.IsNullOrWhiteSpace(FolderTemp))
    End Function


    ''' <summary>
    ''' Crea los directorios si no existen
    ''' </summary>
    Public Sub CreateDirectoriesIfNotExist()
        If Not String.IsNullOrWhiteSpace(FolderInformes) AndAlso Not Directory.Exists(FolderInformes) Then
            Directory.CreateDirectory(FolderInformes)
        End If

        If Not String.IsNullOrWhiteSpace(FolderExport) AndAlso Not Directory.Exists(FolderExport) Then
            Directory.CreateDirectory(FolderExport)
        End If

        If Not String.IsNullOrWhiteSpace(FolderLogs) AndAlso Not Directory.Exists(FolderLogs) Then
            Directory.CreateDirectory(FolderLogs)
        End If

        If Not String.IsNullOrWhiteSpace(FolderTemp) AndAlso Not Directory.Exists(FolderTemp) Then
            Directory.CreateDirectory(FolderTemp)
        End If
    End Sub


End Class

