Imports System.IO
Imports System.Runtime.Serialization.Formatters.Binary

<Serializable()>
Public Class Routes
    Private Shared ReadOnly _instance As New Lazy(Of Routes)(AddressOf LoadOrCreate)
    Private _template As New TemplatePaths()
    Private _folder As New FolderPaths()

    ' Propiedades públicas
    Public Property Template As TemplatePaths
        Get
            Return _template
        End Get
        Set(value As TemplatePaths)
            _template = value
        End Set
    End Property

    Public Property Folder As FolderPaths
        Get
            Return _folder
        End Get
        Set(value As FolderPaths)
            _folder = value
        End Set
    End Property

    ' Instancia global
    Public Shared ReadOnly Property Instance As Routes
        Get
            Return _instance.Value
        End Get
    End Property

    ' Constructor privado para Singleton
    Private Sub New()
        ' Inicializa con valores por defecto
    End Sub

    ' Cargar o crear nueva instancia
    Private Shared Function LoadOrCreate() As Routes
        Dim configFile = GetConfigFilePath()

        If File.Exists(configFile) Then
            Try
                Using fs As New FileStream(configFile, FileMode.Open)
                    Dim bf As New BinaryFormatter()
                    Return DirectCast(bf.Deserialize(fs), Routes)
                End Using
            Catch ex As Exception
                ' Si hay error al cargar, crea nueva instancia
                Return New Routes()
            End Try
        End If

        Return New Routes()
    End Function

    ' Guardar configuración
    Public Sub Save()
        Dim configFile = GetConfigFilePath()
        Directory.CreateDirectory(Path.GetDirectoryName(configFile))

        Using fs As New FileStream(configFile, FileMode.Create)
            Dim bf As New BinaryFormatter()
            bf.Serialize(fs, Me)
        End Using
    End Sub

    ' Verificar si los archivos de plantilla existen
    Public Function ValidateTemplates() As Boolean
        Return File.Exists(Template.SolicitudesGuantes) AndAlso
               File.Exists(Template.Guantes) AndAlso
               File.Exists(Template.Mangas) AndAlso
               File.Exists(Template.Mantas) AndAlso
               File.Exists(Template.Botas) AndAlso
               File.Exists(Template.Cobertores) AndAlso
               File.Exists(Template.Clientes) AndAlso
               File.Exists(Template.Incertidumbres)
    End Function

    ' Verificar si las carpetas existen
    Public Function ValidateFolders() As Boolean
        Return Directory.Exists(Folder.Informes) AndAlso
               Directory.Exists(Folder.Exportaciones) AndAlso
               Directory.Exists(Folder.Logs) AndAlso
               Directory.Exists(Folder.Temporales)
    End Function

    ' Crear carpetas si no existen
    Public Sub EnsureFoldersExist()
        Directory.CreateDirectory(Folder.Informes)
        Directory.CreateDirectory(Folder.Exportaciones)
        Directory.CreateDirectory(Folder.Logs)
        Directory.CreateDirectory(Folder.Temporales)
    End Sub

    ' Ruta del archivo de configuración
    Private Shared Function GetConfigFilePath() As String
        Return Path.Combine(Application.StartupPath, "conf", "routes.bin")
    End Function

    ' Subclases para organización
    <Serializable()>
    Public Class TemplatePaths
        Public Property SolicitudesGuantes As String = ""
        Public Property Guantes As String = ""
        Public Property Mangas As String = ""
        Public Property Mantas As String = ""
        Public Property Botas As String = ""
        Public Property Cobertores As String = ""
        Public Property Clientes As String = ""
        Public Property Incertidumbres As String = ""
    End Class

    <Serializable()>
    Public Class FolderPaths
        Public Property Main As String = Application.StartupPath
        Public Property Informes As String = Path.Combine(Application.StartupPath, "output", "informes")
        Public Property Exportaciones As String = Path.Combine(Application.StartupPath, "output", "exportes")
        Public Property Logs As String = Path.Combine(Application.StartupPath, "output", "logs")
        Public Property Temporales As String = Path.Combine(Application.StartupPath, "output", "temp")
    End Class
End Class