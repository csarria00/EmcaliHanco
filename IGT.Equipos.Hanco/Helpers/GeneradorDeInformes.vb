Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.EPP.Guantes

Public Class GeneradorDeInformes

    Sub New()

    End Sub



    Public Async Function GenerarSolicitud(funcionarioid As Integer, codigoQuienEntrega As Integer) As Task(Of String)
        'Dim solicitudForm As New EPP.Guantes.SolicitudFormModel


        'Dim responsableid = solicitudForm.personas(codigoQuienEntrega).id
        'App.Toast("OK1")


        '' 1. Guardar en la base de datos los datos de la solicitud en las tablas tbl_solicitudes
        'Dim solicitudes = solicitudForm.GenerarSolicitudes(funcionarioid, responsableid, codigoQuienEntrega)
        'App.Toast("OK2")


        '' 2. Actualizar el estado del elemento
        'solicitudForm.ActualizarEstadoDeElementos(solicitudes)
        'App.Toast("OK3")


        '' 3. Guardar en la base de datos los datos del informe de solicitud en la tabla tbl_solicitudes
        'solicitudForm.GuardarInformeSolicitud(solicitudes, funcionarioid)
        'App.Toast("OK4")


        '' 4. Visualizar el informe de solicitud
        'solicitudForm.VisualizarInformes(solicitudes)
        'App.Toast("OK5")


        'Await Task.Delay(100)

        'Return ""

        ''Dim sql As String = $"SELECT id FROM tbl_solicitudes WHERE codigo = '{solicitudes(0).solicitudCodigo}'"
        ''Dim db As IDatabase = New DatabaseMySQL
        ''Dim resp = db.Get(sql)
        ''Return If(resp, Convert.ToString(db.Data().Rows(0).Item("id")), "")
    End Function


    Public Sub GenerarEnsayo(solicitudid As String)

    End Sub

End Class
