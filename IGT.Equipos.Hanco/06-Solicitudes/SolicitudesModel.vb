Imports System.ComponentModel
Imports System.Text
Imports System.Threading.Tasks
Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.EPPModel

Public Class SolicitudesModel
    Implements INotifyPropertyChanged


    Dim db As New DatabaseMySQL
    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged


#Region "Propiedades"
    Private _id As Integer
    Public Property Id() As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
            NotifyPropertyChanged("Id")
        End Set
    End Property

    Private _codigo As String
    Public Property Codigo() As String
        Get
            Return _codigo
        End Get
        Set(value As String)
            _codigo = value
            NotifyPropertyChanged("Codigo")
        End Set
    End Property

    Private _ingreso As DateTime
    Public Property Ingreso() As DateTime
        Get
            Return _ingreso
        End Get
        Set(value As DateTime)
            _ingreso = value
            NotifyPropertyChanged("Ingreso")
        End Set
    End Property

    Private _elementoId As Integer
    Public Property ElementoId() As Integer
        Get
            Return _elementoId
        End Get
        Set(value As Integer)
            _elementoId = value
            NotifyPropertyChanged("ElementoId")
        End Set
    End Property

    Private _responsableId As Integer
    Public Property ResponsableId() As Integer
        Get
            Return _responsableId
        End Get
        Set(value As Integer)
            _responsableId = value
            NotifyPropertyChanged("ResponsableId")
        End Set
    End Property

    Private _funcionarioId As Integer
    Public Property FuncionarioId() As Integer
        Get
            Return _funcionarioId
        End Get
        Set(value As Integer)
            _funcionarioId = value
            NotifyPropertyChanged("FuncionarioId")
        End Set
    End Property

    Private _estadoId As Integer
    Public Property EstadoId() As Integer
        Get
            Return _estadoId
        End Get
        Set(value As Integer)
            _estadoId = value
            NotifyPropertyChanged("EstadoId")
        End Set
    End Property

    Private _comentario As String
    Public Property Comentario() As String
        Get
            Return _comentario
        End Get
        Set(value As String)
            _comentario = value
            NotifyPropertyChanged("Comentario")
        End Set
    End Property

    Private _grupo As String
    Public Property Grupo() As String
        Get
            Return _grupo
        End Get
        Set(value As String)
            _grupo = value
            NotifyPropertyChanged("Grupo")
        End Set
    End Property

    ' Propiedades relacionadas para mostrar información
    Private _claseElemento As String
    Public Property ClaseElemento() As String
        Get
            Return _claseElemento
        End Get
        Set(value As String)
            _claseElemento = value
            NotifyPropertyChanged("ClaseElemento")
        End Set
    End Property

    Private _tensionElemento As String
    Public Property TensionElemento() As String
        Get
            Return _tensionElemento
        End Get
        Set(value As String)
            _tensionElemento = value
            NotifyPropertyChanged("TensionElemento")
        End Set
    End Property

    Private _atributo1 As String
    Public Property Atributo1() As String
        Get
            Return _atributo1
        End Get
        Set(value As String)
            _atributo1 = value
            NotifyPropertyChanged("Atributo1")
        End Set
    End Property

    Private _atributo2 As String
    Public Property Atributo2() As String
        Get
            Return _atributo2
        End Get
        Set(value As String)
            _atributo2 = value
            NotifyPropertyChanged("Atributo2")
        End Set
    End Property

    Private _nombreFuncionario As String
    Public Property NombreFuncionario() As String
        Get
            Return _nombreFuncionario
        End Get
        Set(value As String)
            _nombreFuncionario = value
            NotifyPropertyChanged("NombreFuncionario")
        End Set
    End Property

    Private _empresaFuncionario As String
    Public Property EmpresaFuncionario() As String
        Get
            Return _empresaFuncionario
        End Get
        Set(value As String)
            _empresaFuncionario = value
            NotifyPropertyChanged("EmpresaFuncionario")
        End Set
    End Property


    Public Overrides Function ToString() As String
        Dim sb As New StringBuilder()

        sb.AppendLine($"ID: {Id}")
        sb.AppendLine($"Código: {Codigo}")
        sb.AppendLine($"Fecha Ingreso: {Ingreso.ToString("yyyy-MM-dd HH:mm:ss")}")
        sb.AppendLine($"Elemento ID: {ElementoId}")
        sb.AppendLine($"Responsable ID: {ResponsableId}")
        sb.AppendLine($"Funcionario ID: {FuncionarioId}")
        sb.AppendLine($"Estado ID: {EstadoId}")
        sb.AppendLine($"Comentario: {Comentario}")
        sb.AppendLine($"Grupo: {Grupo}")
        sb.AppendLine($"Clase Elemento: {ClaseElemento}")
        sb.AppendLine($"Tensión Elemento: {TensionElemento}")
        sb.AppendLine($"Atributo 1: {Atributo1}")
        sb.AppendLine($"Atributo 2: {Atributo2}")
        sb.AppendLine($"Nombre Funcionario: {NombreFuncionario}")
        sb.AppendLine($"Empresa Funcionario: {EmpresaFuncionario}")

        Return sb.ToString()
    End Function

#End Region

#Region "Métodos CRUD"

    Public Async Function ValidarSolicitudesAbiertasAsync(elementoId As Integer) As Task(Of Tuple(Of Boolean, String))
        Try
            Dim db As New DatabaseMySQL()
            Dim q = $"
            SELECT s.id,
                   (SELECT nombre FROM {App.DatabaseName}tbl_estados_solicitud es WHERE es.id = s.estado_id) AS estado_nombre
            FROM {App.DatabaseName}tbl_solicitudes s
            WHERE s.elemento_id = {elementoId}
            ORDER BY s.fecha_actualizacion DESC
            LIMIT 1"
            If Await Task.Run(Function() db.Get(q)) Then
                Dim dt = db.Data()
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    Dim estadoNombre = Convert.ToString(dt.Rows(0)("estado_nombre")).Trim()
                    If String.Equals(estadoNombre, "CERRADA", StringComparison.OrdinalIgnoreCase) Then
                        Return Tuple.Create(False, String.Empty)
                    Else
                        Return Tuple.Create(True, $"La última solicitud está en estado '{estadoNombre}'. No se puede crear una nueva hasta que esté cerrada.")
                    End If
                End If
            End If
            ' Sin solicitudes previas: permitir crear
            Return Tuple.Create(False, String.Empty)
        Catch ex As Exception
            Logger.Instance.Write($"ValidarSolicitudesAbiertasAsync error: {ex.Message}", LogModel.LogType.Error)
            ' En caso de error, evitar crear para no introducir inconsistencias
            Return Tuple.Create(True, "No se pudo validar el estado de la última solicitud (error de validación).")
        End Try
    End Function

    Public Async Function CrearSolicitudAsync() As Task(Of Boolean)
        Try
            ' Campos comunes para la solicitud
            Dim fields As New List(Of String) From {
                "codigo", "ingreso", "elemento_id", "responsable_id",
                "funcionario_id", "estado_id", "comentario", "grupo"
            }

            Dim values As New List(Of String) From {
                GenerarCodigoSolicitud(),
                Ingreso.ToString("yyyy-MM-dd HH:mm:ss"),
                ElementoId.ToString(),
                ResponsableId.ToString(),
                FuncionarioId.ToString(),
                EstadoId.ToString(),
                Comentario,
                Grupo
            }

            ' Insertar la solicitud
            Dim affectedRows = Await Task.Run(Function()
                                                  Return db.Insert($"{App.DatabaseName}tbl_solicitudes", fields, values).ExecuteNonQuery()
                                              End Function)

            If affectedRows > 0 Then
                ' Obtener el ID de la solicitud recién creada
                db.Select($"{App.DatabaseName}tbl_solicitudes").Where("codigo", "=", values(0)).Get()
                If db.Count() > 0 Then
                    Me.Id = Convert.ToInt32(db.Data(0)("id"))

                    ' Actualizar el estado del elemento asociado
                    Await ActualizarEstadoElemento()

                    Return True
                End If
            End If

            Return False
        Catch ex As Exception
            Throw New Exception("Error al crear la solicitud: " & ex.Message, ex)
        End Try
    End Function

    Private Async Function ActualizarEstadoElemento() As Task(Of Boolean)
        Try
            ' Actualizar el estado del elemento en tbl_elementos
            Dim affectedRows = Await Task.Run(Function()
                                                  Return db.Update($"{App.DatabaseName}tbl_elementos").
                                                  Set("estado_id", EstadoId.ToString()).
                                                  Where("id", "=", ElementoId.ToString()).
                                                  ExecuteNonQuery()
                                              End Function)

            Return affectedRows > 0
        Catch ex As Exception
            Throw New Exception("Error al actualizar estado del elemento: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function ActualizarEstadoEPPAsync(elementoId As Integer, estadoId As Integer) As Task(Of Boolean)
        Dim db As New DatabaseMySQL()
        Dim query = $"UPDATE {App.DatabaseName}tbl_elementos SET estado_id = {estadoId} WHERE id = {elementoId}"
        Return Await Task.Run(Function() db.ExecuteNonQuery() > 0)
    End Function

    Public Async Function ActualizarSolicitudAsync() As Task(Of Boolean)
        Dim db As New DatabaseMySQL()
        Dim query = $"
        UPDATE {App.DatabaseName}tbl_solicitudes SET
        elemento_id = @elemento_id,
        responsable_id = @responsable_id,
        funcionario_id = @funcionario_id,
        estado_id = @estado_id,
        comentario = @comentario
        WHERE id = @id"

        db.AddParameter("@id", Id)
        db.AddParameter("@elemento_id", ElementoId)
        db.AddParameter("@responsable_id", ResponsableId)
        db.AddParameter("@funcionario_id", FuncionarioId)
        db.AddParameter("@estado_id", EstadoId)
        db.AddParameter("@comentario", Comentario)

        Dim result = Await Task.Run(Function() db.ExecuteNonQuery())
        Return result > 0
    End Function

    Public Async Function ObtenerSolicitudPorIdAsync(id As Integer) As Task(Of Boolean)
        Dim db As New DatabaseMySQL()
        Dim query = $"
        SELECT s.*, 
               e.codigo AS elemento_codigo,
               n.clase AS clase_elemento,
               n.tension AS tension_elemento,
               CONCAT(p.nombres, ' ', p.apellidos) AS nombre_funcionario,
               emp.empresa AS empresa_funcionario,
               (SELECT nombre FROM tbl_estados_solicitud WHERE id = s.estado_id) AS estado_nombre
        FROM {App.DatabaseName}tbl_solicitudes s
        LEFT JOIN tbl_elementos e ON s.elemento_id = e.id
        LEFT JOIN tbl_normas n ON e.norma_id = n.id
        LEFT JOIN tbl_personas p ON s.funcionario_id = p.id
        LEFT JOIN tbl_empresas emp ON p.empresa_id = emp.id
        WHERE s.id = {id}"

        If Await Task.Run(Function() db.Get(query)) AndAlso db.Count() > 0 Then
            Dim row = db.Data(0)
            id = Convert.ToInt32(row("id"))
            Codigo = row("codigo").ToString()
            Ingreso = Convert.ToDateTime(row("ingreso"))
            ElementoId = Convert.ToInt32(row("elemento_id"))
            ResponsableId = Convert.ToInt32(row("responsable_id"))
            FuncionarioId = Convert.ToInt32(row("funcionario_id"))
            EstadoId = Convert.ToInt32(row("estado_id"))
            Comentario = row("comentario").ToString()
            Grupo = row("grupo").ToString()

            ' Información adicional
            ClaseElemento = row("clase_elemento").ToString()
            TensionElemento = row("tension_elemento").ToString()
            NombreFuncionario = row("nombre_funcionario").ToString()
            EmpresaFuncionario = row("empresa_funcionario").ToString()

            ' Obtener atributos específicos del elemento
            Await CargarAtributosElemento(ElementoId)

            Return True
        End If
        Return False
    End Function

    Public Async Function ObtenerEnsayoPorSolicitudElementoAsync(codigoSolicitud As String, codigoElemento As String) As Task(Of Boolean)

    End Function


    Private Async Function CargarAtributosElemento(elementoId As Integer) As Task
        Dim db As New DatabaseMySQL()
        Dim query = $"
        SELECT ta.nombre, ae.valor 
        FROM {App.DatabaseName}tbl_atributos_elemento ae
        JOIN tbl_tipos_atributo ta ON ae.atributo_tipo_id = ta.id
        WHERE ae.elemento_id = {elementoId}"

        If Await Task.Run(Function() db.Get(query)) Then
            For Each row As DataRow In db.Data().Rows
                Dim nombreAtributo = row("nombre").ToString()
                Dim valor = row("valor").ToString()

                Select Case nombreAtributo
                    Case "marca"
                        Atributo1 = valor
                    Case "longitud", "largo", "ancho", "talla", "diametro"
                        Atributo2 = valor
                End Select
            Next
        End If
    End Function

    Public Function GenerarCodigoSolicitud() As String
        Const PREFIX As String = "SPG"
        Dim fechaActual As DateTime = DateTime.Now
        Dim fechaPart As String = fechaActual.ToString("yyMMdd")

        ' Obtener el último código de la base de datos
        Dim db As New DatabaseMySQL()
        Dim query As String = $"SELECT codigo FROM {App.DatabaseName}tbl_solicitudes ORDER BY id DESC LIMIT 1"

        Dim lastConsecutivo As Integer = 0

        If db.Get(query) AndAlso db.Count() > 0 Then
            Dim lastCodigo As String = db.Data(0)("codigo").ToString()

            ' Extraer el consecutivo del último código
            If lastCodigo.StartsWith(PREFIX & "-") AndAlso lastCodigo.Length >= 14 Then
                Dim parts() As String = lastCodigo.Split("-"c)
                If parts.Length = 3 AndAlso parts(2).Length = 5 Then
                    Integer.TryParse(parts(2), lastConsecutivo)
                End If
            End If
        End If

        ' Generar nuevo consecutivo
        Dim newConsecutivo As Integer = lastConsecutivo + 1

        ' Formatear el código final
        Return $"{PREFIX}-{fechaPart}-{newConsecutivo.ToString("00000")}"
    End Function
#End Region

#Region "Métodos auxiliares"
    Private Sub NotifyPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub
#End Region


End Class