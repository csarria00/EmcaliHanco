Imports System.ComponentModel
Imports System.Text
Imports System.Threading.Tasks
Imports IGT.Equipos.Core

Public Class EnsayosModel
    Implements INotifyPropertyChanged

    Private _db As New DatabaseMySQL()
    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

#Region "Propiedades"
    ' Propiedades básicas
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

    Private _solicitudId As Integer
    Public Property SolicitudId() As Integer
        Get
            Return _solicitudId
        End Get
        Set(value As Integer)
            _solicitudId = value
            NotifyPropertyChanged("SolicitudId")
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

    Private _estadoId As Integer = 2 ' PENDIENTE por defecto
    Public Property EstadoId() As Integer
        Get
            Return _estadoId
        End Get
        Set(value As Integer)
            _estadoId = value
            NotifyPropertyChanged("EstadoId")
        End Set
    End Property

    ' Propiedades de nodos
    Private _na As Integer?
    Public Property Na() As Integer?
        Get
            Return _na
        End Get
        Set(value As Integer?)
            _na = value
            NotifyPropertyChanged("Na")
        End Set
    End Property

    Private _nb As Integer?
    Public Property Nb() As Integer?
        Get
            Return _nb
        End Get
        Set(value As Integer?)
            _nb = value
            NotifyPropertyChanged("Nb")
        End Set
    End Property

    Private _ima As Decimal?
    Public Property Ima() As Decimal?
        Get
            Return _ima
        End Get
        Set(value As Decimal?)
            _ima = value
            NotifyPropertyChanged("Ima")
        End Set
    End Property

    Private _imb As Decimal?
    Public Property Imb() As Decimal?
        Get
            Return _imb
        End Get
        Set(value As Decimal?)
            _imb = value
            NotifyPropertyChanged("Imb")
        End Set
    End Property

    Private _isda As Decimal?
    Public Property Isda() As Decimal?
        Get
            Return _isda
        End Get
        Set(value As Decimal?)
            _isda = value
            NotifyPropertyChanged("Isda")
        End Set
    End Property

    Private _isdb As Decimal?
    Public Property Isdb() As Decimal?
        Get
            Return _isdb
        End Get
        Set(value As Decimal?)
            _isdb = value
            NotifyPropertyChanged("Isdb")
        End Set
    End Property

    Private _ra As String
    Public Property Ra() As String
        Get
            Return _ra
        End Get
        Set(value As String)
            _ra = value
            NotifyPropertyChanged("Ra")
        End Set
    End Property

    Private _rb As String
    Public Property Rb() As String
        Get
            Return _rb
        End Get
        Set(value As String)
            _rb = value
            NotifyPropertyChanged("Rb")
        End Set
    End Property

    Private _oa As String
    Public Property Oa() As String
        Get
            Return _oa
        End Get
        Set(value As String)
            _oa = value
            NotifyPropertyChanged("Oa")
        End Set
    End Property

    Private _ob As String
    Public Property Ob() As String
        Get
            Return _ob
        End Get
        Set(value As String)
            _ob = value
            NotifyPropertyChanged("Ob")
        End Set
    End Property

    Private _vm As Decimal?
    Public Property Vm() As Decimal?
        Get
            Return _vm
        End Get
        Set(value As Decimal?)
            _vm = value
            NotifyPropertyChanged("Vm")
        End Set
    End Property

    Private _vsd As Decimal?
    Public Property Vsd() As Decimal?
        Get
            Return _vsd
        End Get
        Set(value As Decimal?)
            _vsd = value
            NotifyPropertyChanged("Vsd")
        End Set
    End Property

    Private _tm As Decimal?
    Public Property Tm() As Decimal?
        Get
            Return _tm
        End Get
        Set(value As Decimal?)
            _tm = value
            NotifyPropertyChanged("Tm")
        End Set
    End Property

    Private _tsd As Decimal?
    Public Property Tsd() As Decimal?
        Get
            Return _tsd
        End Get
        Set(value As Decimal?)
            _tsd = value
            NotifyPropertyChanged("Tsd")
        End Set
    End Property

    Private _hm As Decimal?
    Public Property Hm() As Decimal?
        Get
            Return _hm
        End Get
        Set(value As Decimal?)
            _hm = value
            NotifyPropertyChanged("Hm")
        End Set
    End Property

    Private _hsd As Decimal?
    Public Property Hsd() As Decimal?
        Get
            Return _hsd
        End Get
        Set(value As Decimal?)
            _hsd = value
            NotifyPropertyChanged("Hsd")
        End Set
    End Property

    Private _tensionAplicada As Decimal?
    Public Property TensionAplicada() As Decimal?
        Get
            Return _tensionAplicada
        End Get
        Set(value As Decimal?)
            _tensionAplicada = value
            NotifyPropertyChanged("TensionAplicada")
        End Set
    End Property

    Private _tensionLimite As Decimal?
    Public Property TensionLimite() As Decimal?
        Get
            Return _tensionLimite
        End Get
        Set(value As Decimal?)
            _tensionLimite = value
            NotifyPropertyChanged("TensionLimite")
        End Set
    End Property

    Private _corrienteLimite As Decimal?
    Public Property CorrienteLimite() As Decimal?
        Get
            Return _corrienteLimite
        End Get
        Set(value As Decimal?)
            _corrienteLimite = value
            NotifyPropertyChanged("CorrienteLimite")
        End Set
    End Property

    Private _duracion As Integer?
    Public Property Duracion() As Integer?
        Get
            Return _duracion
        End Get
        Set(value As Integer?)
            _duracion = value
            NotifyPropertyChanged("Duracion")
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

    ' Propiedades de visualización (no se persisten directamente)
    Private _codigoSolicitud As String
    Public Property CodigoSolicitud() As String
        Get
            Return _codigoSolicitud
        End Get
        Set(value As String)
            _codigoSolicitud = value
            NotifyPropertyChanged("CodigoSolicitud")
        End Set
    End Property

    Private _codigoElemento As String
    Public Property CodigoElemento() As String
        Get
            Return _codigoElemento
        End Get
        Set(value As String)
            _codigoElemento = value
            NotifyPropertyChanged("CodigoElemento")
        End Set
    End Property

    Private _estadoEnsayo As String
    Public Property EstadoEnsayo() As String
        Get
            Return _estadoEnsayo
        End Get
        Set(value As String)
            _estadoEnsayo = value
            NotifyPropertyChanged("EstadoEnsayo")
        End Set
    End Property

    Private _tipoEPP As String
    Public Property TipoEPP() As String
        Get
            Return _tipoEPP
        End Get
        Set(value As String)
            _tipoEPP = value
            NotifyPropertyChanged("TipoEPP")
        End Set
    End Property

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

    Private _atributoEspecifico As String
    Public Property AtributoEspecifico() As String
        Get
            Return _atributoEspecifico
        End Get
        Set(value As String)
            _atributoEspecifico = value
            NotifyPropertyChanged("AtributoEspecifico")
        End Set
    End Property

    Private _corrienteFalla As String
    Public Property CorrienteFalla() As String
        Get
            Return _corrienteFalla
        End Get
        Set(value As String)
            _corrienteFalla = value
            NotifyPropertyChanged("CorrienteFalla")
        End Set
    End Property

    Private _marcaElemento As String
    Public Property MarcaElemento() As String
        Get
            Return _marcaElemento
        End Get
        Set(value As String)
            _marcaElemento = value
            NotifyPropertyChanged("MarcaElemento")
        End Set
    End Property


    Public ReadOnly Property ColumnsEnsayos As List(Of Object())
        Get
            Dim cols As New List(Of Object())
            cols.Add({"ID", 50, True}) ' Oculto por defecto
            cols.Add({"ÚLTIMA ACTUALIZACIÓN", 120, True})
            cols.Add({"CÓDIGO DEL ENSAYO", 120, True})
            cols.Add({"ID DE LA SOLICITUD", 50, False}) ' Oculto por defecto
            cols.Add({"CÓDIGO DE LA SOLICITUD", 120, True})
            cols.Add({"ESTADO DEL ENSAYO", 100, True})
            cols.Add({"ID DEL ELEMENTO", 50, False}) ' Oculto por defecto
            cols.Add({"CÓDIGO DEL ELEMENTO", 120, True})
            cols.Add({"CLASE DEL ELEMENTO", 100, True})
            cols.Add({"TENSIÓN DEL ELEMENTO", 100, True})
            cols.Add({"TIPO_ELEMENTO", 100, False}) ' Oculto (ya lo filtramos por el combo)
            cols.Add({"ATRIBUTO ESPECÍFICO", 120, True})
            cols.Add({"CORRIENTE DE FALLA", 100, True})
            cols.Add({"POSICIÓN NODO A", 80, True})
            cols.Add({"CORRIENTE NODO A", 100, True})
            cols.Add({"ISD. CORRIENTE NODO A", 120, False}) ' Oculto por defecto
            cols.Add({"RESULTADO NODO A", 120, True})
            cols.Add({"OBSERVACIÓN NODO A", 150, False}) ' Oculto por defecto
            cols.Add({"POSICIÓN NODO B", 80, True})
            cols.Add({"CORRIENTE NODO B", 100, True})
            cols.Add({"ISD. CORRIENTE NODO B", 120, False}) ' Oculto por defecto
            cols.Add({"RESULTADO NODO B", 120, True})
            cols.Add({"OBSERVACIÓN NODO B", 150, False}) ' Oculto por defecto
            cols.Add({"TENSIÓN", 80, True})
            cols.Add({"ISD. TENSIÓN", 100, False}) ' Oculto por defecto
            cols.Add({"TEMPERATURA", 100, True})
            cols.Add({"ISD. TEMPERATURA", 120, False}) ' Oculto por defecto
            cols.Add({"HUMEDAD", 100, True})
            cols.Add({"ISD. HUMEDAD", 120, False}) ' Oculto por defecto
            cols.Add({"TENSIÓN APLICADA", 120, True})
            cols.Add({"TENSIÓN LÍMITE", 120, True})
            cols.Add({"CORRIENTE LÍMITE", 120, True})
            cols.Add({"DURACIÓN", 80, True})
            cols.Add({"COMENTARIO", 200, False}) ' Oculto por defecto
            cols.Add({"FECHA DE CREACIÓN", 120, True})
            Return cols
        End Get
    End Property

#End Region

#Region "Métodos ToString y ToJson"

    Public Overrides Function ToString() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("=== MODELO DE ENSAYO ===")
        sb.AppendLine($"ID: {Id}")
        sb.AppendLine($"Código: {Codigo}")
        sb.AppendLine($"ID de Solicitud: {SolicitudId}")
        sb.AppendLine($"ID de Elemento: {ElementoId}")
        sb.AppendLine($"ID de Estado: {EstadoId}")
        sb.AppendLine($"Estado: {EstadoEnsayo}")

        ' Información de nodos
        sb.AppendLine()
        sb.AppendLine("CONFIGURACIÓN DE NODOS:")
        sb.AppendLine($"Nodo A: {If(Na.HasValue, Na.Value.ToString(), "No asignado")}")
        sb.AppendLine($"Nodo B: {If(Nb.HasValue, Nb.Value.ToString(), "No asignado")}")

        ' Mediciones nodo A
        sb.AppendLine()
        sb.AppendLine("MEDICIONES NODO A:")
        sb.AppendLine($"Corriente (Ima): {If(Ima.HasValue, Ima.Value.ToString("F2"), "N/A")} A")
        sb.AppendLine($"ISD Corriente (Isda): {If(Isda.HasValue, Isda.Value.ToString("F2"), "N/A")} A")
        sb.AppendLine($"Resultado (Ra): {If(String.IsNullOrEmpty(Ra), "N/A", Ra)}")
        sb.AppendLine($"Observación (Oa): {If(String.IsNullOrEmpty(Oa), "N/A", Oa)}")

        ' Mediciones nodo B
        sb.AppendLine()
        sb.AppendLine("MEDICIONES NODO B:")
        sb.AppendLine($"Corriente (Imb): {If(Imb.HasValue, Imb.Value.ToString("F2"), "N/A")} A")
        sb.AppendLine($"ISD Corriente (Isdb): {If(Isdb.HasValue, Isdb.Value.ToString("F2"), "N/A")} A")
        sb.AppendLine($"Resultado (Rb): {If(String.IsNullOrEmpty(Rb), "N/A", Rb)}")
        sb.AppendLine($"Observación (Ob): {If(String.IsNullOrEmpty(Ob), "N/A", Ob)}")

        ' Mediciones ambientales
        sb.AppendLine()
        sb.AppendLine("MEDICIONES AMBIENTALES:")
        sb.AppendLine($"Tensión (Vm): {If(Vm.HasValue, Vm.Value.ToString("F1"), "N/A")} V")
        sb.AppendLine($"ISD Tensión (Vsd): {If(Vsd.HasValue, Vsd.Value.ToString("F1"), "N/A")} V")
        sb.AppendLine($"Temperatura (Tm): {If(Tm.HasValue, Tm.Value.ToString("F1"), "N/A")} °C")
        sb.AppendLine($"ISD Temperatura (Tsd): {If(Tsd.HasValue, Tsd.Value.ToString("F1"), "N/A")} °C")
        sb.AppendLine($"Humedad (Hm): {If(Hm.HasValue, Hm.Value.ToString("F1"), "N/A")} %")
        sb.AppendLine($"ISD Humedad (Hsd): {If(Hsd.HasValue, Hsd.Value.ToString("F1"), "N/A")} %")

        ' Parámetros de prueba
        sb.AppendLine()
        sb.AppendLine("PARÁMETROS DE PRUEBA:")
        sb.AppendLine($"Tensión Aplicada: {If(TensionAplicada.HasValue, TensionAplicada.Value.ToString("F1"), "N/A")} V")
        sb.AppendLine($"Tensión Límite: {If(TensionLimite.HasValue, TensionLimite.Value.ToString("F1"), "N/A")} V")
        sb.AppendLine($"Corriente Límite: {If(CorrienteLimite.HasValue, CorrienteLimite.Value.ToString("F2"), "N/A")} A")
        sb.AppendLine($"Duración: {If(Duracion.HasValue, Duracion.Value.ToString(), "N/A")} s")

        ' Información del elemento
        sb.AppendLine()
        sb.AppendLine("INFORMACIÓN DEL ELEMENTO:")
        sb.AppendLine($"Código Solicitud: {CodigoSolicitud}")
        sb.AppendLine($"Código Elemento: {CodigoElemento}")
        sb.AppendLine($"Tipo EPP: {TipoEPP}")
        sb.AppendLine($"Clase: {ClaseElemento}")
        sb.AppendLine($"Tensión: {TensionElemento}")
        sb.AppendLine($"Atributo Específico: {AtributoEspecifico}")
        sb.AppendLine($"Corriente de Falla: {CorrienteFalla}")
        sb.AppendLine($"Marca: {MarcaElemento}")

        ' Comentarios
        sb.AppendLine()
        sb.AppendLine($"Comentario: {If(String.IsNullOrEmpty(Comentario), "Ninguno", Comentario)}")

        Return sb.ToString()
    End Function

    Public Function ToJson() As String
        Dim culture As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        Return $"{{" &
           $"""id"": {Id}," &
           $"""codigo"": ""{EscapeJsonString(Codigo)}""," &
           $"""solicitudId"": {SolicitudId}," &
           $"""elementoId"": {ElementoId}," &
           $"""estadoId"": {EstadoId}," &
           $"""estadoEnsayo"": ""{EscapeJsonString(EstadoEnsayo)}""," &
           $"""na"": {If(Na.HasValue, Na.Value.ToString(), "null")}," &
           $"""nb"": {If(Nb.HasValue, Nb.Value.ToString(), "null")}," &
           $"""ima"": {If(Ima.HasValue, Ima.Value.ToString("F2", culture), "null")}," &
           $"""isda"": {If(Isda.HasValue, Isda.Value.ToString("F2", culture), "null")}," &
           $"""ra"": ""{EscapeJsonString(Ra)}""," &
           $"""oa"": ""{EscapeJsonString(Oa)}""," &
           $"""imb"": {If(Imb.HasValue, Imb.Value.ToString("F2", culture), "null")}," &
           $"""isdb"": {If(Isdb.HasValue, Isdb.Value.ToString("F2", culture), "null")}," &
           $"""rb"": ""{EscapeJsonString(Rb)}""," &
           $"""ob"": ""{EscapeJsonString(Ob)}""," &
           $"""vm"": {If(Vm.HasValue, Vm.Value.ToString("F1", culture), "null")}," &
           $"""vsd"": {If(Vsd.HasValue, Vsd.Value.ToString("F1", culture), "null")}," &
           $"""tm"": {If(Tm.HasValue, Tm.Value.ToString("F1", culture), "null")}," &
           $"""tsd"": {If(Tsd.HasValue, Tsd.Value.ToString("F1", culture), "null")}," &
           $"""hm"": {If(Hm.HasValue, Hm.Value.ToString("F1", culture), "null")}," &
           $"""hsd"": {If(Hsd.HasValue, Hsd.Value.ToString("F1", culture), "null")}," &
           $"""tensionAplicada"": {If(TensionAplicada.HasValue, TensionAplicada.Value.ToString("F1", culture), "null")}," &
           $"""tensionLimite"": {If(TensionLimite.HasValue, TensionLimite.Value.ToString("F1", culture), "null")}," &
           $"""corrienteLimite"": {If(CorrienteLimite.HasValue, CorrienteLimite.Value.ToString("F2", culture), "null")}," &
           $"""duracion"": {If(Duracion.HasValue, Duracion.Value.ToString(), "null")}," &
           $"""comentario"": ""{EscapeJsonString(Comentario)}""," &
           $"""codigoSolicitud"": ""{EscapeJsonString(CodigoSolicitud)}""," &
           $"""codigoElemento"": ""{EscapeJsonString(CodigoElemento)}""," &
           $"""tipoEPP"": ""{EscapeJsonString(TipoEPP)}""," &
           $"""claseElemento"": ""{EscapeJsonString(ClaseElemento)}""," &
           $"""tensionElemento"": ""{EscapeJsonString(TensionElemento)}""," &
           $"""atributoEspecifico"": ""{EscapeJsonString(AtributoEspecifico)}""," &
           $"""corrienteFalla"": ""{EscapeJsonString(CorrienteFalla)}""," &
           $"""marcaElemento"": ""{EscapeJsonString(MarcaElemento)}""" &
           $"}}"
    End Function

    Private Function EscapeJsonString(value As String) As String
        If String.IsNullOrEmpty(value) Then Return ""
        Return value.Replace("""", "\""").Replace(vbCr, "\r").Replace(vbLf, "\n").Replace(vbTab, "\t")
    End Function

#End Region

#Region "Métodos CRUD"
    Public Function GenerarCodigoEnsayo() As String
        Const PREFIX As String = "DEG"
        Dim fechaActual As DateTime = DateTime.Now
        Dim fechaPart As String = fechaActual.ToString("yyMMdd")

        ' Obtener el último código de la base de datos
        Dim query As String = $"SELECT codigo FROM {App.DatabaseName}tbl_ensayos ORDER BY id DESC LIMIT 1"
        Dim lastConsecutivo As Integer = 0

        If _db.Get(query) AndAlso _db.Count() > 0 Then
            Dim lastCodigo As String = _db.Data(0)("codigo").ToString()
            If lastCodigo.StartsWith(PREFIX & "-") AndAlso lastCodigo.Length >= 14 Then
                Dim parts() As String = lastCodigo.Split("-"c)
                If parts.Length = 3 AndAlso parts(2).Length = 5 Then
                    Integer.TryParse(parts(2), lastConsecutivo)
                End If
            End If
        End If

        ' Generar nuevo consecutivo
        Dim newConsecutivo As Integer = lastConsecutivo + 1
        Return $"{PREFIX}-{fechaPart}-{newConsecutivo.ToString("00000")}"
    End Function

    Public Async Function CrearEnsayoAsync() As Task(Of Boolean)
        Try
            Me.Codigo = GenerarCodigoEnsayo()

            Dim fields As New List(Of String) From {
                "codigo", "solicitud_id", "elemento_id", "estado_id"
            }
            '"na", "nb", "Ima", "Imb", "Isda", "Isdb", "Ra", "Rb",
            '"Oa", "Ob", "Vm", "Vsd", "Tm", "Tsd", "Hm", "Hsd",
            '"tension_aplicada", "tension_limite", "corriente_limite",
            '"duracion", "comentario"
            '}

            Dim values As New List(Of String) From {
                Codigo,
                SolicitudId.ToString(),
                ElementoId.ToString(),
                EstadoId.ToString()
            }
            'If(Na.HasValue, Na.Value.ToString(), DBNull.Value.ToString()),
            'If(Nb.HasValue, Nb.Value.ToString(), DBNull.Value.ToString()),
            'If(Ima.HasValue, Ima.Value.ToString(), DBNull.Value.ToString()),
            'If(Imb.HasValue, Imb.Value.ToString(), DBNull.Value.ToString()),
            'If(Isda.HasValue, Isda.Value.ToString(), DBNull.Value.ToString()),
            'If(Isdb.HasValue, Isdb.Value.ToString(), DBNull.Value.ToString()),
            'If(Not String.IsNullOrEmpty(Ra), Ra, DBNull.Value.ToString()),
            'If(Not String.IsNullOrEmpty(Rb), Rb, DBNull.Value.ToString()),
            'If(Not String.IsNullOrEmpty(Oa), Oa, DBNull.Value.ToString()),
            'If(Not String.IsNullOrEmpty(Ob), Ob, DBNull.Value.ToString()),
            'If(Vm.HasValue, Vm.Value.ToString(), DBNull.Value.ToString()),
            'If(Vsd.HasValue, Vsd.Value.ToString(), DBNull.Value.ToString()),
            'If(Tm.HasValue, Tm.Value.ToString(), DBNull.Value.ToString()),
            'If(Tsd.HasValue, Tsd.Value.ToString(), DBNull.Value.ToString()),
            'If(Hm.HasValue, Hm.Value.ToString(), DBNull.Value.ToString()),
            'If(Hsd.HasValue, Hsd.Value.ToString(), DBNull.Value.ToString()),
            'If(TensionAplicada.HasValue, TensionAplicada.Value.ToString(), DBNull.Value.ToString()),
            'If(TensionLimite.HasValue, TensionLimite.Value.ToString(), DBNull.Value.ToString()),
            'If(CorrienteLimite.HasValue, CorrienteLimite.Value.ToString(), DBNull.Value.ToString()),
            'If(Duracion.HasValue, Duracion.Value.ToString(), DBNull.Value.ToString()),
            'If(Not String.IsNullOrEmpty(Comentario), Comentario, DBNull.Value.ToString())
            '}


            Dim affectedRows = Await Task.Run(Function()
                                                  Return _db.Insert($"{App.DatabaseName}tbl_ensayos", fields, values).ExecuteNonQuery()
                                              End Function)

            If affectedRows > 0 Then
                _db.Select($"{App.DatabaseName}tbl_ensayos").Where("codigo", "=", Codigo).Get()
                If _db.Count() > 0 Then
                    Me.Id = Convert.ToInt32(_db.Data(0)("id"))
                    Return True
                End If
            End If

            Return False
        Catch ex As Exception
            Throw New Exception("Error al crear el ensayo: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function ObtenerEnsayoPorIdAsync(id As Integer) As Task(Of Boolean)
        Try
            Dim ensayoId As Integer = id ' evitar reasignar el parámetro
            Dim query As String = $"
            SELECT e.*, 
                   s.codigo AS codigo_solicitud,
                   el.codigo AS codigo_elemento,
                   ee.nombre AS estado_ensayo,
                   te.nombre AS tipo_epp,
                   n.clase AS clase_elemento,
                   n.tension AS tension_elemento,
                   CASE 
                       WHEN te.nombre = 'Guantes' THEN 
                           (SELECT valor FROM {App.DatabaseName}tbl_atributos_elemento 
                            WHERE elemento_id = e.elemento_id 
                              AND atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud' LIMIT 1)
                            ORDER BY id DESC LIMIT 1)
                       WHEN te.nombre = 'Mantas' THEN 
                           CONCAT(
                               (SELECT valor FROM {App.DatabaseName}tbl_atributos_elemento 
                                WHERE elemento_id = e.elemento_id 
                                  AND atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'largo' LIMIT 1)
                                ORDER BY id DESC LIMIT 1),
                               ' x ',
                               (SELECT valor FROM {App.DatabaseName}tbl_atributos_elemento 
                                WHERE elemento_id = e.elemento_id 
                                  AND atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'ancho' LIMIT 1)
                                ORDER BY id DESC LIMIT 1))
                       WHEN te.nombre = 'Botas' THEN 
                           (SELECT valor FROM {App.DatabaseName}tbl_atributos_elemento 
                            WHERE elemento_id = e.elemento_id 
                              AND atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'talla' LIMIT 1)
                            ORDER BY id DESC LIMIT 1)
                       WHEN te.nombre = 'Cobertores' THEN 
                           CONCAT(
                               (SELECT valor FROM {App.DatabaseName}tbl_atributos_elemento 
                                WHERE elemento_id = e.elemento_id 
                                  AND atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'diametro' LIMIT 1)
                                ORDER BY id DESC LIMIT 1),
                               ' x ',
                               (SELECT valor FROM {App.DatabaseName}tbl_atributos_elemento 
                                WHERE elemento_id = e.elemento_id 
                                  AND atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud' LIMIT 1)
                                ORDER BY id DESC LIMIT 1))
                   END AS atributo_especifico,
                   CASE 
                       WHEN n.l460 IS NOT NULL THEN n.l460 
                       WHEN n.l410 IS NOT NULL THEN n.l410 
                       WHEN n.l360 IS NOT NULL THEN n.l360 
                       WHEN n.l280 IS NOT NULL THEN n.l280 
                       ELSE 'NA' 
                   END AS corriente_falla
            FROM {App.DatabaseName}tbl_ensayos e
            LEFT JOIN {App.DatabaseName}tbl_solicitudes s ON e.solicitud_id = s.id
            LEFT JOIN {App.DatabaseName}tbl_elementos el ON e.elemento_id = el.id
            LEFT JOIN {App.DatabaseName}tbl_tipos_elemento te ON el.tipo_elemento_id = te.id
            LEFT JOIN {App.DatabaseName}tbl_normas n ON el.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_estados_ensayo ee ON e.estado_id = ee.id
            WHERE e.id = {ensayoId}
            LIMIT 1"

            Debug.WriteLine($"ObtenerEnsayoPorIdAsync: query para id={ensayoId}")
            Try
                Logger.Instance.Write($"ObtenerEnsayoPorIdAsync: id={ensayoId} query={query}", LogModel.LogType.Info)
            Catch
            End Try

            Dim got As Boolean = Await Task.Run(Function() _db.Get(query))

            If Not got OrElse _db.Count() = 0 Then
                Dim msg = $"ObtenerEnsayoPorIdAsync: la consulta no devolvió filas para id={ensayoId}."
                Debug.WriteLine(msg)
                Try
                    Logger.Instance.Write(msg & If(_db.Exception IsNot Nothing, (" - " & _db.Exception.Message), ""), LogModel.LogType.Info)
                Catch
                End Try
                Return False
            End If

            Dim row = _db.Data(0)

            ' Propiedades básicas
            Me.Id = If(IsDBNull(row("id")), 0, Convert.ToInt32(row("id")))
            Me.Codigo = If(IsDBNull(row("codigo")), String.Empty, row("codigo").ToString())
            Me.SolicitudId = If(IsDBNull(row("solicitud_id")), 0, Convert.ToInt32(row("solicitud_id")))
            Me.ElementoId = If(IsDBNull(row("elemento_id")), 0, Convert.ToInt32(row("elemento_id")))
            Me.EstadoId = If(IsDBNull(row("estado_id")), 0, Convert.ToInt32(row("estado_id")))

            ' Configuración de nodos
            Me.Na = If(IsDBNull(row("na")), Nothing, CType(Convert.ToInt32(row("na")), Integer?))
            Me.Nb = If(IsDBNull(row("nb")), Nothing, CType(Convert.ToInt32(row("nb")), Integer?))

            ' Mediciones nodo A
            Me.Ima = If(IsDBNull(row("Ima")), Nothing, CType(Convert.ToDecimal(row("Ima")), Decimal?))
            Me.Isda = If(IsDBNull(row("Isda")), Nothing, CType(Convert.ToDecimal(row("Isda")), Decimal?))
            Me.Ra = If(IsDBNull(row("Ra")), String.Empty, row("Ra").ToString())
            Me.Oa = If(IsDBNull(row("Oa")), String.Empty, row("Oa").ToString())

            ' Mediciones nodo B
            Me.Imb = If(IsDBNull(row("Imb")), Nothing, CType(Convert.ToDecimal(row("Imb")), Decimal?))
            Me.Isdb = If(IsDBNull(row("Isdb")), Nothing, CType(Convert.ToDecimal(row("Isdb")), Decimal?))
            Me.Rb = If(IsDBNull(row("Rb")), String.Empty, row("Rb").ToString())
            Me.Ob = If(IsDBNull(row("Ob")), String.Empty, row("Ob").ToString())

            ' Mediciones ambientales
            Me.Vm = If(IsDBNull(row("Vm")), Nothing, CType(Convert.ToDecimal(row("Vm")), Decimal?))
            Me.Vsd = If(IsDBNull(row("Vsd")), Nothing, CType(Convert.ToDecimal(row("Vsd")), Decimal?))
            Me.Tm = If(IsDBNull(row("Tm")), Nothing, CType(Convert.ToDecimal(row("Tm")), Decimal?))
            Me.Tsd = If(IsDBNull(row("Tsd")), Nothing, CType(Convert.ToDecimal(row("Tsd")), Decimal?))
            Me.Hm = If(IsDBNull(row("Hm")), Nothing, CType(Convert.ToDecimal(row("Hm")), Decimal?))
            Me.Hsd = If(IsDBNull(row("Hsd")), Nothing, CType(Convert.ToDecimal(row("Hsd")), Decimal?))

            ' Parámetros de prueba
            Me.TensionAplicada = If(IsDBNull(row("tension_aplicada")), Nothing, CType(Convert.ToDecimal(row("tension_aplicada")), Decimal?))
            Me.TensionLimite = If(IsDBNull(row("tension_limite")), Nothing, CType(Convert.ToDecimal(row("tension_limite")), Decimal?))
            Me.CorrienteLimite = If(IsDBNull(row("corriente_limite")), Nothing, CType(Convert.ToDecimal(row("corriente_limite")), Decimal?))
            Me.Duracion = If(IsDBNull(row("duracion")), Nothing, CType(Convert.ToInt32(row("duracion")), Integer?))

            ' Comentarios
            Me.Comentario = If(IsDBNull(row("comentario")), String.Empty, row("comentario").ToString())

            ' Propiedades de visualización
            Me.CodigoSolicitud = If(IsDBNull(row("codigo_solicitud")), String.Empty, row("codigo_solicitud").ToString())
            Me.CodigoElemento = If(IsDBNull(row("codigo_elemento")), String.Empty, row("codigo_elemento").ToString())
            Me.EstadoEnsayo = If(IsDBNull(row("estado_ensayo")), String.Empty, row("estado_ensayo").ToString())
            Me.TipoEPP = If(IsDBNull(row("tipo_epp")), String.Empty, row("tipo_epp").ToString())
            Me.ClaseElemento = If(IsDBNull(row("clase_elemento")), String.Empty, row("clase_elemento").ToString())
            Me.TensionElemento = If(IsDBNull(row("tension_elemento")), String.Empty, row("tension_elemento").ToString())
            Me.AtributoEspecifico = If(IsDBNull(row("atributo_especifico")), String.Empty, row("atributo_especifico").ToString())
            Me.CorrienteFalla = If(IsDBNull(row("corriente_falla")), String.Empty, row("corriente_falla").ToString())

            Return True
        Catch ex As Exception
            Dim msg = $"Error en ObtenerEnsayoPorIdAsync: {ex.Message}"
            Debug.WriteLine(msg)
            Try
                Logger.Instance.Write(msg & Environment.NewLine & ex.StackTrace, LogModel.LogType.Error)
            Catch
            End Try
            Return False
        End Try
    End Function

#End Region

#Region "Métodos auxiliares"
    Private Sub NotifyPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub

    Public Async Function CargarDatosElemento(elementoId As Integer) As Task
        Try
            Dim query = $"
            SELECT 
                e.codigo, 
                n.clase, 
                n.tension, 
                m.nombre AS marca,
                te.nombre AS tipo_epp,
                CASE 
                    WHEN te.nombre = 'Guantes' THEN ae_longitud.valor
                    WHEN te.nombre = 'Mantas' THEN CONCAT(ae_largo.valor, ' x ', ae_ancho.valor)
                    WHEN te.nombre = 'Botas' THEN ae_talla.valor
                    WHEN te.nombre = 'Cobertores' THEN CONCAT(ae_diametro.valor, ' x ', ae_longitud.valor)
                END AS atributo_especifico,
                -- Obtener la longitud específica para guantes
                CASE 
                    WHEN te.nombre = 'Guantes' THEN CAST(ae_longitud.valor AS UNSIGNED)
                    ELSE NULL
                END AS longitud_valor
            FROM {App.DatabaseName}tbl_elementos e
            JOIN {App.DatabaseName}tbl_normas n ON e.norma_id = n.id
            LEFT JOIN {App.DatabaseName}tbl_marcas m ON e.marca_id = m.id
            JOIN {App.DatabaseName}tbl_tipos_elemento te ON e.tipo_elemento_id = te.id
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_longitud ON ae_longitud.elemento_id = e.id 
                AND ae_longitud.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'longitud' LIMIT 1)
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_largo ON ae_largo.elemento_id = e.id 
                AND ae_largo.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'largo' LIMIT 1)
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_ancho ON ae_ancho.elemento_id = e.id 
                AND ae_ancho.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'ancho' LIMIT 1)
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_talla ON ae_talla.elemento_id = e.id 
                AND ae_talla.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'talla' LIMIT 1)
            LEFT JOIN {App.DatabaseName}tbl_atributos_elemento ae_diametro ON ae_diametro.elemento_id = e.id 
                AND ae_diametro.atributo_tipo_id = (SELECT id FROM {App.DatabaseName}tbl_tipos_atributo WHERE nombre = 'diametro' LIMIT 1)
            WHERE e.id = {elementoId}"

            If Await Task.Run(Function() _db.Get(query)) AndAlso _db.Count() > 0 Then
                Dim row = _db.Data(0)
                CodigoElemento = row("codigo").ToString()
                ClaseElemento = row("clase").ToString()
                TensionElemento = row("tension").ToString()
                MarcaElemento = If(IsDBNull(row("marca")), "", row("marca").ToString())
                TipoEPP = row("tipo_epp").ToString()
                AtributoEspecifico = If(IsDBNull(row("atributo_especifico")), "", row("atributo_especifico").ToString())

                ' Determinar corriente de falla basado en la longitud (solo para guantes)
                If TipoEPP = "Guantes" AndAlso Not IsDBNull(row("longitud_valor")) Then
                    Dim longitud As Integer = Convert.ToInt32(row("longitud_valor"))
                    CorrienteFalla = Await DeterminarCorrienteFalla(ClaseElemento, TensionElemento, longitud)
                Else
                    ' Para otros tipos de EPP, usar el valor directo de la norma
                    CorrienteFalla = Await ObtenerCorrienteFallaDirecta(ClaseElemento, TensionElemento)
                End If
            End If
        Catch ex As Exception
            Throw New Exception("Error al cargar datos del elemento: " & ex.Message, ex)
        End Try
    End Function

    Private Async Function DeterminarCorrienteFalla(clase As String, tension As String, longitud As Integer) As Task(Of String)
        Try
            ' Consultar las normas para esta clase y tensión
            Dim query = $"
            SELECT l280, l360, l410, l460
            FROM {App.DatabaseName}tbl_normas 
            WHERE clase = '{clase}' AND tension = '{tension}'
            LIMIT 1"

            If Await Task.Run(Function() _db.Get(query)) AndAlso _db.Count() > 0 Then
                Dim row = _db.Data(0)

                ' Obtener los valores de corriente para diferentes longitudes
                Dim corriente280 = If(IsDBNull(row("l280")), Nothing, row("l280").ToString())
                Dim corriente360 = If(IsDBNull(row("l360")), Nothing, row("l360").ToString())
                Dim corriente410 = If(IsDBNull(row("l410")), Nothing, row("l410").ToString())
                Dim corriente460 = If(IsDBNull(row("l460")), Nothing, row("l460").ToString())

                ' Determinar la corriente basado en la longitud
                Return DeterminarCorrientePorLongitud(longitud, corriente280, corriente360, corriente410, corriente460)
            End If

            Return "NA"
        Catch ex As Exception
            Return "Error"
        End Try
    End Function

    Private Function DeterminarCorrientePorLongitud(longitud As Integer, corriente280 As String, corriente360 As String, corriente410 As String, corriente460 As String) As String
        ' Lógica para determinar la corriente basado en la longitud
        If longitud >= 460 AndAlso corriente460 IsNot Nothing Then
            Return corriente460
        ElseIf longitud >= 410 AndAlso corriente410 IsNot Nothing Then
            Return corriente410
        ElseIf longitud >= 360 AndAlso corriente360 IsNot Nothing Then
            Return corriente360
        ElseIf longitud >= 280 AndAlso corriente280 IsNot Nothing Then
            Return corriente280
        Else
            ' Si no cumple con ningún rango exacto, buscar el valor más cercano inferior
            If corriente460 IsNot Nothing AndAlso longitud < 460 Then Return corriente460
            If corriente410 IsNot Nothing AndAlso longitud < 410 Then Return corriente410
            If corriente360 IsNot Nothing AndAlso longitud < 360 Then Return corriente360
            If corriente280 IsNot Nothing AndAlso longitud < 280 Then Return corriente280

            ' Si no hay ningún valor disponible
            Return "NA"
        End If
    End Function

    Private Async Function ObtenerCorrienteFallaDirecta(clase As String, tension As String) As Task(Of String)
        Try
            ' Para EPP que no son guantes, obtener la corriente directamente de la norma
            Dim query = $"
            SELECT 
                COALESCE(l460, l410, l360, l280, 'NA') AS corriente_falla
            FROM {App.DatabaseName}tbl_normas 
            WHERE clase = '{clase}' AND tension = '{tension}'
            LIMIT 1"

            If Await Task.Run(Function() _db.Get(query)) AndAlso _db.Count() > 0 Then
                Return _db.Data(0)("corriente_falla").ToString()
            End If

            Return "NA"
        Catch ex As Exception
            Return "Error"
        End Try
    End Function

#End Region

End Class