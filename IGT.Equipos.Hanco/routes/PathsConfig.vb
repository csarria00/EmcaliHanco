Imports System.IO
Imports System.Xml.Serialization

Public Class PathsConfig
    Private Shared ReadOnly ConfigFilePath As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "TuAplicacion",
        "paths_config.xml")

    ''' <summary>
    ''' Guarda las rutas en un archivo de configuración
    ''' </summary>
    Public Shared Sub SavePaths(paths As AppPaths)
        Try
            ' Crear directorio si no existe
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigFilePath))

            Dim serializer As New XmlSerializer(GetType(AppPaths))
            Using writer As New StreamWriter(ConfigFilePath)
                serializer.Serialize(writer, paths)
            End Using
        Catch ex As Exception
            ' Manejar error (loggear, mostrar mensaje, etc.)
            Throw New Exception("Error al guardar la configuración de rutas", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Carga las rutas desde el archivo de configuración
    ''' </summary>
    Public Shared Function LoadPaths() As AppPaths
        If Not File.Exists(ConfigFilePath) Then
            Return New AppPaths() ' Retorna uno nuevo con valores por defecto
        End If

        Try
            Dim serializer As New XmlSerializer(GetType(AppPaths))
            Using reader As New StreamReader(ConfigFilePath)
                Return DirectCast(serializer.Deserialize(reader), AppPaths)
            End Using
        Catch ex As Exception
            ' Manejar error (loggear, mostrar mensaje, etc.)
            Throw New Exception("Error al cargar la configuración de rutas", ex)
        End Try
    End Function
End Class