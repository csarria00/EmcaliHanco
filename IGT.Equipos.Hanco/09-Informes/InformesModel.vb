Imports System.ComponentModel
Imports System.Text
Imports IGT.Equipos.Core

Public Class InformesModel
    Implements INotifyPropertyChanged

    Private _db As New DatabaseMySQL()
    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

#Region "Propiedades del Informe"
    Private _idInforme As Integer
    Public Property IdInforme() As Integer
        Get
            Return _idInforme
        End Get
        Set(value As Integer)
            _idInforme = value
            NotifyPropertyChanged("IdInforme")
        End Set
    End Property

    Private _codigoInforme As String
    Public Property CodigoInforme() As String
        Get
            Return _codigoInforme
        End Get
        Set(value As String)
            _codigoInforme = value
            NotifyPropertyChanged("CodigoInforme")
        End Set
    End Property

    Private _fechaGeneracion As DateTime
    Public Property FechaGeneracion() As DateTime
        Get
            Return _fechaGeneracion
        End Get
        Set(value As DateTime)
            _fechaGeneracion = value
            NotifyPropertyChanged("FechaGeneracion")
        End Set
    End Property

    Private _aprobacion As String
    Public Property Aprobacion() As String
        Get
            Return _aprobacion
        End Get
        Set(value As String)
            _aprobacion = value
            NotifyPropertyChanged("Aprobacion")
        End Set
    End Property

    Private _comentarioAdicional As String
    Public Property ComentarioAdicional() As String
        Get
            Return _comentarioAdicional
        End Get
        Set(value As String)
            _comentarioAdicional = value
            NotifyPropertyChanged("ComentarioAdicional")
        End Set
    End Property
#End Region

#Region "Propiedades del Ensayo"
    Private _codigoEnsayo As String
    Public Property CodigoEnsayo() As String
        Get
            Return _codigoEnsayo
        End Get
        Set(value As String)
            _codigoEnsayo = value
            NotifyPropertyChanged("CodigoEnsayo")
        End Set
    End Property

    Private _fechaEnsayo As DateTime
    Public Property FechaEnsayo() As DateTime
        Get
            Return _fechaEnsayo
        End Get
        Set(value As DateTime)
            _fechaEnsayo = value
            NotifyPropertyChanged("FechaEnsayo")
        End Set
    End Property

    ' Nodo A
    Private _nodoA As Integer?
    Public Property NodoA() As Integer?
        Get
            Return _nodoA
        End Get
        Set(value As Integer?)
            _nodoA = value
            NotifyPropertyChanged("NodoA")
        End Set
    End Property

    Private _corrienteMediaA As Decimal?
    Public Property CorrienteMediaA() As Decimal?
        Get
            Return _corrienteMediaA
        End Get
        Set(value As Decimal?)
            _corrienteMediaA = value
            NotifyPropertyChanged("CorrienteMediaA")
        End Set
    End Property

    Private _incertidumbreA As Decimal?
    Public Property IncertidumbreA() As Decimal?
        Get
            Return _incertidumbreA
        End Get
        Set(value As Decimal?)
            _incertidumbreA = value
            NotifyPropertyChanged("IncertidumbreA")
        End Set
    End Property

    Private _resultadoA As String
    Public Property ResultadoA() As String
        Get
            Return _resultadoA
        End Get
        Set(value As String)
            _resultadoA = value
            NotifyPropertyChanged("ResultadoA")
        End Set
    End Property

    Private _observacionA As String
    Public Property ObservacionA() As String
        Get
            Return _observacionA
        End Get
        Set(value As String)
            _observacionA = value
            NotifyPropertyChanged("ObservacionA")
        End Set
    End Property

    ' Nodo B
    Private _nodoB As Integer?
    Public Property NodoB() As Integer?
        Get
            Return _nodoB
        End Get
        Set(value As Integer?)
            _nodoB = value
            NotifyPropertyChanged("NodoB")
        End Set
    End Property

    Private _corrienteMediaB As Decimal?
    Public Property CorrienteMediaB() As Decimal?
        Get
            Return _corrienteMediaB
        End Get
        Set(value As Decimal?)
            _corrienteMediaB = value
            NotifyPropertyChanged("CorrienteMediaB")
        End Set
    End Property

    Private _incertidumbreB As Decimal?
    Public Property IncertidumbreB() As Decimal?
        Get
            Return _incertidumbreB
        End Get
        Set(value As Decimal?)
            _incertidumbreB = value
            NotifyPropertyChanged("IncertidumbreB")
        End Set
    End Property

    Private _resultadoB As String
    Public Property ResultadoB() As String
        Get
            Return _resultadoB
        End Get
        Set(value As String)
            _resultadoB = value
            NotifyPropertyChanged("ResultadoB")
        End Set
    End Property

    Private _observacionB As String
    Public Property ObservacionB() As String
        Get
            Return _observacionB
        End Get
        Set(value As String)
            _observacionB = value
            NotifyPropertyChanged("ObservacionB")
        End Set
    End Property

    ' Mediciones ambientales
    Private _tensionMedia As Decimal?
    Public Property TensionMedia() As Decimal?
        Get
            Return _tensionMedia
        End Get
        Set(value As Decimal?)
            _tensionMedia = value
            NotifyPropertyChanged("TensionMedia")
        End Set
    End Property

    Private _incertidumbreTension As Decimal?
    Public Property IncertidumbreTension() As Decimal?
        Get
            Return _incertidumbreTension
        End Get
        Set(value As Decimal?)
            _incertidumbreTension = value
            NotifyPropertyChanged("IncertidumbreTension")
        End Set
    End Property

    Private _temperaturaMedia As Decimal?
    Public Property TemperaturaMedia() As Decimal?
        Get
            Return _temperaturaMedia
        End Get
        Set(value As Decimal?)
            _temperaturaMedia = value
            NotifyPropertyChanged("TemperaturaMedia")
        End Set
    End Property

    Private _incertidumbreTemperatura As Decimal?
    Public Property IncertidumbreTemperatura() As Decimal?
        Get
            Return _incertidumbreTemperatura
        End Get
        Set(value As Decimal?)
            _incertidumbreTemperatura = value
            NotifyPropertyChanged("IncertidumbreTemperatura")
        End Set
    End Property

    Private _humedadMedia As Decimal?
    Public Property HumedadMedia() As Decimal?
        Get
            Return _humedadMedia
        End Get
        Set(value As Decimal?)
            _humedadMedia = value
            NotifyPropertyChanged("HumedadMedia")
        End Set
    End Property

    Private _incertidumbreHumedad As Decimal?
    Public Property IncertidumbreHumedad() As Decimal?
        Get
            Return _incertidumbreHumedad
        End Get
        Set(value As Decimal?)
            _incertidumbreHumedad = value
            NotifyPropertyChanged("IncertidumbreHumedad")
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
#End Region

#Region "Propiedades del Elemento"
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

    Private _tipoElemento As String
    Public Property TipoElemento() As String
        Get
            Return _tipoElemento
        End Get
        Set(value As String)
            _tipoElemento = value
            NotifyPropertyChanged("TipoElemento")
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

    Private _loteElemento As String
    Public Property LoteElemento() As String
        Get
            Return _loteElemento
        End Get
        Set(value As String)
            _loteElemento = value
            NotifyPropertyChanged("LoteElemento")
        End Set
    End Property

    Private _longitudElemento As String
    Public Property LongitudElemento() As String
        Get
            Return _longitudElemento
        End Get
        Set(value As String)
            _longitudElemento = value
            NotifyPropertyChanged("LongitudElemento")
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
#End Region

#Region "Propiedades de la Empresa"
    Private _razonSocialEmpresa As String
    Public Property RazonSocialEmpresa() As String
        Get
            Return _razonSocialEmpresa
        End Get
        Set(value As String)
            _razonSocialEmpresa = value
            NotifyPropertyChanged("RazonSocialEmpresa")
        End Set
    End Property

    Private _nitEmpresa As String
    Public Property NitEmpresa() As String
        Get
            Return _nitEmpresa
        End Get
        Set(value As String)
            _nitEmpresa = value
            NotifyPropertyChanged("NitEmpresa")
        End Set
    End Property

    Private _direccionEmpresa As String
    Public Property DireccionEmpresa() As String
        Get
            Return _direccionEmpresa
        End Get
        Set(value As String)
            _direccionEmpresa = value
            NotifyPropertyChanged("DireccionEmpresa")
        End Set
    End Property

    Private _ciudadEmpresa As String
    Public Property CiudadEmpresa() As String
        Get
            Return _ciudadEmpresa
        End Get
        Set(value As String)
            _ciudadEmpresa = value
            NotifyPropertyChanged("CiudadEmpresa")
        End Set
    End Property

    Private _departamentoEmpresa As String
    Public Property DepartamentoEmpresa() As String
        Get
            Return _departamentoEmpresa
        End Get
        Set(value As String)
            _departamentoEmpresa = value
            NotifyPropertyChanged("DepartamentoEmpresa")
        End Set
    End Property

    Private _paisEmpresa As String
    Public Property PaisEmpresa() As String
        Get
            Return _paisEmpresa
        End Get
        Set(value As String)
            _paisEmpresa = value
            NotifyPropertyChanged("PaisEmpresa")
        End Set
    End Property
#End Region

#Region "Propiedades del Responsable"
    Private _nombreResponsable As String
    Public Property NombreResponsable() As String
        Get
            Return _nombreResponsable
        End Get
        Set(value As String)
            _nombreResponsable = value
            NotifyPropertyChanged("NombreResponsable")
        End Set
    End Property

    Private _documentoResponsable As String
    Public Property DocumentoResponsable() As String
        Get
            Return _documentoResponsable
        End Get
        Set(value As String)
            _documentoResponsable = value
            NotifyPropertyChanged("DocumentoResponsable")
        End Set
    End Property

    Private _emailResponsable As String
    Public Property EmailResponsable() As String
        Get
            Return _emailResponsable
        End Get
        Set(value As String)
            _emailResponsable = value
            NotifyPropertyChanged("EmailResponsable")
        End Set
    End Property

    Private _telefonoResponsable As String
    Public Property TelefonoResponsable() As String
        Get
            Return _telefonoResponsable
        End Get
        Set(value As String)
            _telefonoResponsable = value
            NotifyPropertyChanged("TelefonoResponsable")
        End Set
    End Property
#End Region

#Region "Propiedades de Archivos"
    Private _rutaPdf As String
    Public Property RutaPdf() As String
        Get
            Return _rutaPdf
        End Get
        Set(value As String)
            _rutaPdf = value
            NotifyPropertyChanged("RutaPdf")
        End Set
    End Property

    Private _fechaAprobacion As DateTime?
    Public Property FechaAprobacion() As DateTime?
        Get
            Return _fechaAprobacion
        End Get
        Set(value As DateTime?)
            _fechaAprobacion = value
            NotifyPropertyChanged("FechaAprobacion")
        End Set
    End Property

    Private _usuarioApruebaId As Integer?
    Public Property UsuarioApruebaId() As Integer?
        Get
            Return _usuarioApruebaId
        End Get
        Set(value As Integer?)
            _usuarioApruebaId = value
            NotifyPropertyChanged("UsuarioApruebaId")
        End Set
    End Property
#End Region

#Region "Columnas para DataGridView"
    Public ReadOnly Property ColumnsInformes As List(Of Object())
        Get
            Dim cols As New List(Of Object())

            ' Informe
            cols.Add({"ID_INFORME", 60, False}) ' Oculto por defecto
            cols.Add({"CODIGO_INFORME", 120, True})
            cols.Add({"FECHA_GENERACION", 120, True})
            cols.Add({"APROBACION", 100, True})
            cols.Add({"COMENTARIO_ADICIONAL", 150, False}) ' Oculto por defecto

            ' Ensayo
            cols.Add({"CODIGO_ENSAYO", 120, True})
            cols.Add({"FECHA_ENSAYO", 120, True})

            ' Nodo A
            cols.Add({"NODO_A", 80, True})
            cols.Add({"CORRIENTE_MEDIA_A", 100, True})
            cols.Add({"INCERTIDUMBRE_A", 100, False}) ' Oculto por defecto
            cols.Add({"RESULTADO_A", 100, True})
            cols.Add({"OBSERVACION_A", 150, False}) ' Oculto por defecto

            ' Nodo B
            cols.Add({"NODO_B", 80, True})
            cols.Add({"CORRIENTE_MEDIA_B", 100, True})
            cols.Add({"INCERTIDUMBRE_B", 100, False}) ' Oculto por defecto
            cols.Add({"RESULTADO_B", 100, True})
            cols.Add({"OBSERVACION_B", 150, False}) ' Oculto por defecto

            ' Mediciones ambientales
            cols.Add({"TENSION_MEDIA", 100, True})
            cols.Add({"INCERTIDUMBRE_TENSION", 120, False}) ' Oculto por defecto
            cols.Add({"TEMPERATURA_MEDIA", 100, True})
            cols.Add({"INCERTIDUMBRE_TEMPERATURA", 120, False}) ' Oculto por defecto
            cols.Add({"HUMEDAD_MEDIA", 100, True})
            cols.Add({"INCERTIDUMBRE_HUMEDAD", 120, False}) ' Oculto por defecto

            ' Parámetros de prueba
            cols.Add({"TENSION_APLICADA", 100, True})
            cols.Add({"TENSION_LIMITE", 100, True})
            cols.Add({"CORRIENTE_LIMITE", 100, True})
            cols.Add({"DURACION", 80, True})

            ' Elemento
            cols.Add({"CODIGO_ELEMENTO", 120, True})
            cols.Add({"TIPO_ELEMENTO", 100, True})
            cols.Add({"CLASE_ELEMENTO", 80, True})
            cols.Add({"TENSION_ELEMENTO", 80, True})
            cols.Add({"MARCA_ELEMENTO", 100, True})
            cols.Add({"LOTE_ELEMENTO", 80, True})
            cols.Add({"LONGITUD_ELEMENTO", 100, True})
            cols.Add({"ATRIBUTO_ESPECIFICO", 120, True})

            ' Empresa
            cols.Add({"RAZON_SOCIAL_EMPRESA", 150, True})
            cols.Add({"NIT_EMPRESA", 100, True})
            cols.Add({"DIRECCION_EMPRESA", 150, False}) ' Oculto por defecto
            cols.Add({"CIUDAD_EMPRESA", 100, False}) ' Oculto por defecto
            cols.Add({"DEPARTAMENTO_EMPRESA", 100, False}) ' Oculto por defecto
            cols.Add({"PAIS_EMPRESA", 100, False}) ' Oculto por defecto

            ' Responsable
            cols.Add({"NOMBRE_RESPONSABLE", 150, True})
            cols.Add({"DOCUMENTO_RESPONSABLE", 100, True})
            cols.Add({"EMAIL_RESPONSABLE", 120, False}) ' Oculto por defecto
            cols.Add({"TELEFONO_RESPONSABLE", 100, False}) ' Oculto por defecto

            ' Archivos y aprobación
            cols.Add({"RUTA_PDF", 200, False}) ' Oculto por defecto
            cols.Add({"USUARIO_APRUEBA_ID", 80, False}) ' Oculto por defecto
            cols.Add({"FECHA_APROBACION", 120, True})
            cols.Add({"ACTIVO", 60, False}) ' Oculto por defecto

            Return cols
        End Get
    End Property
#End Region

#Region "Métodos CRUD"
    Public Function CargarInformePorId(idInforme As Integer) As Boolean
        Try
            Dim query = $"
                SELECT * 
                FROM {App.DatabaseName}vw_epr_informes 
                WHERE ID_INFORME = {idInforme}"

            If _db.Get(query) AndAlso _db.Count() > 0 Then
                Dim row = _db.Data(0)
                MapearDesdeDataRow(row)
                Return True
            End If

            Return False
        Catch ex As Exception
            Throw New Exception("Error al cargar el informe: " & ex.Message, ex)
        End Try
    End Function

    Private Sub MapearDesdeDataRow(row As System.Data.DataRow)
        ' Informe
        IdInforme = GetSafeInteger(row, "ID_INFORME")
        CodigoInforme = GetSafeString(row, "CODIGO_INFORME")
        FechaGeneracion = GetSafeDateTime(row, "FECHA_GENERACION")
        Aprobacion = GetSafeString(row, "APROBACION")
        ComentarioAdicional = GetSafeString(row, "COMENTARIO_ADICIONAL")

        ' Ensayo
        CodigoEnsayo = GetSafeString(row, "CODIGO_ENSAYO")
        FechaEnsayo = GetSafeDateTime(row, "FECHA_ENSAYO")

        ' Nodo A
        NodoA = GetSafeInteger(row, "NODO_A")
        CorrienteMediaA = GetSafeDecimal(row, "CORRIENTE_MEDIA_A")
        IncertidumbreA = GetSafeDecimal(row, "INCERTIDUMBRE_A")
        ResultadoA = GetSafeString(row, "RESULTADO_A")
        ObservacionA = GetSafeString(row, "OBSERVACION_A")

        ' Nodo B
        NodoB = GetSafeInteger(row, "NODO_B")
        CorrienteMediaB = GetSafeDecimal(row, "CORRIENTE_MEDIA_B")
        IncertidumbreB = GetSafeDecimal(row, "INCERTIDUMBRE_B")
        ResultadoB = GetSafeString(row, "RESULTADO_B")
        ObservacionB = GetSafeString(row, "OBSERVACION_B")

        ' Mediciones ambientales
        TensionMedia = GetSafeDecimal(row, "TENSION_MEDIA")
        IncertidumbreTension = GetSafeDecimal(row, "INCERTIDUMBRE_TENSION")
        TemperaturaMedia = GetSafeDecimal(row, "TEMPERATURA_MEDIA")
        IncertidumbreTemperatura = GetSafeDecimal(row, "INCERTIDUMBRE_TEMPERATURA")
        HumedadMedia = GetSafeDecimal(row, "HUMEDAD_MEDIA")
        IncertidumbreHumedad = GetSafeDecimal(row, "INCERTIDUMBRE_HUMEDAD")

        ' Parámetros de prueba
        TensionAplicada = GetSafeDecimal(row, "TENSION_APLICADA")
        TensionLimite = GetSafeDecimal(row, "TENSION_LIMITE")
        CorrienteLimite = GetSafeDecimal(row, "CORRIENTE_LIMITE")
        Duracion = GetSafeInteger(row, "DURACION")

        ' Elemento
        CodigoElemento = GetSafeString(row, "CODIGO_ELEMENTO")
        TipoElemento = GetSafeString(row, "TIPO_ELEMENTO")
        ClaseElemento = GetSafeString(row, "CLASE_ELEMENTO")
        TensionElemento = GetSafeString(row, "TENSION_ELEMENTO")
        MarcaElemento = GetSafeString(row, "MARCA_ELEMENTO")
        LoteElemento = GetSafeString(row, "LOTE_ELEMENTO")
        LongitudElemento = GetSafeString(row, "LONGITUD_ELEMENTO")
        AtributoEspecifico = GetSafeString(row, "ATRIBUTO_ESPECIFICO")

        ' Empresa
        RazonSocialEmpresa = GetSafeString(row, "RAZON_SOCIAL_EMPRESA")
        NitEmpresa = GetSafeString(row, "NIT_EMPRESA")
        DireccionEmpresa = GetSafeString(row, "DIRECCION_EMPRESA")
        CiudadEmpresa = GetSafeString(row, "CIUDAD_EMPRESA")
        DepartamentoEmpresa = GetSafeString(row, "DEPARTAMENTO_EMPRESA")
        PaisEmpresa = GetSafeString(row, "PAIS_EMPRESA")

        ' Responsable
        NombreResponsable = GetSafeString(row, "NOMBRE_RESPONSABLE")
        DocumentoResponsable = GetSafeString(row, "DOCUMENTO_RESPONSABLE")
        EmailResponsable = GetSafeString(row, "EMAIL_RESPONSABLE")
        TelefonoResponsable = GetSafeString(row, "TELEFONO_RESPONSABLE")

        ' Archivos y aprobación
        RutaPdf = GetSafeString(row, "RUTA_PDF")
        UsuarioApruebaId = GetSafeInteger(row, "USUARIO_APRUEBA_ID")
        FechaAprobacion = GetSafeDateTime(row, "FECHA_APROBACION")
    End Sub
#End Region

#Region "Métodos auxiliares"
    Private Sub NotifyPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub

    Private Function GetSafeString(row As System.Data.DataRow, columnName As String) As String
        Try
            If row.IsNull(columnName) Then Return String.Empty
            Return row(columnName).ToString()
        Catch
            Return String.Empty
        End Try
    End Function

    Private Function GetSafeDecimal(row As System.Data.DataRow, columnName As String) As Decimal?
        Try
            If row.IsNull(columnName) Then Return Nothing
            Return Convert.ToDecimal(row(columnName))
        Catch
            Return Nothing
        End Try
    End Function

    Private Function GetSafeInteger(row As System.Data.DataRow, columnName As String) As Integer?
        Try
            If row.IsNull(columnName) Then Return Nothing
            Return Convert.ToInt32(row(columnName))
        Catch
            Return Nothing
        End Try
    End Function

    Private Function GetSafeDateTime(row As System.Data.DataRow, columnName As String) As DateTime
        Try
            If row.IsNull(columnName) Then Return DateTime.MinValue
            Return Convert.ToDateTime(row(columnName))
        Catch
            Return DateTime.MinValue
        End Try
    End Function
#End Region

#Region "Métodos ToString y ToJson"
    Public Overrides Function ToString() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("=== MODELO DE INFORME ===")
        sb.AppendLine()

        sb.AppendLine("INFORME:")
        sb.AppendLine($"  ID: {IdInforme}")
        sb.AppendLine($"  Código: {CodigoInforme}")
        sb.AppendLine($"  Fecha Generación: {FechaGeneracion:yyyy-MM-dd HH:mm:ss}")
        sb.AppendLine($"  Aprobación: {Aprobacion}")
        sb.AppendLine($"  Comentario: {ComentarioAdicional}")
        sb.AppendLine()

        sb.AppendLine("ENSAYO:")
        sb.AppendLine($"  Código: {CodigoEnsayo}")
        sb.AppendLine($"  Fecha: {FechaEnsayo:yyyy-MM-dd HH:mm:ss}")
        sb.AppendLine()

        sb.AppendLine("NODO A:")
        sb.AppendLine($"  Número: {If(NodoA.HasValue, NodoA.Value.ToString(), "N/A")}")
        sb.AppendLine($"  Corriente Media: {If(CorrienteMediaA.HasValue, CorrienteMediaA.Value.ToString("F2"), "N/A")} A")
        sb.AppendLine($"  Incertidumbre: {If(IncertidumbreA.HasValue, IncertidumbreA.Value.ToString("F2"), "N/A")} A")
        sb.AppendLine($"  Resultado: {ResultadoA}")
        sb.AppendLine($"  Observación: {ObservacionA}")
        sb.AppendLine()

        If NodoB.HasValue Then
            sb.AppendLine("NODO B:")
            sb.AppendLine($"  Número: {NodoB.Value}")
            sb.AppendLine($"  Corriente Media: {If(CorrienteMediaB.HasValue, CorrienteMediaB.Value.ToString("F2"), "N/A")} A")
            sb.AppendLine($"  Incertidumbre: {If(IncertidumbreB.HasValue, IncertidumbreB.Value.ToString("F2"), "N/A")} A")
            sb.AppendLine($"  Resultado: {ResultadoB}")
            sb.AppendLine($"  Observación: {ObservacionB}")
            sb.AppendLine()
        End If

        sb.AppendLine("MEDICIONES AMBIENTALES:")
        sb.AppendLine($"  Tensión Media: {If(TensionMedia.HasValue, TensionMedia.Value.ToString("F1"), "N/A")} V")
        sb.AppendLine($"  Incertidumbre Tensión: {If(IncertidumbreTension.HasValue, IncertidumbreTension.Value.ToString("F1"), "N/A")} V")
        sb.AppendLine($"  Temperatura Media: {If(TemperaturaMedia.HasValue, TemperaturaMedia.Value.ToString("F1"), "N/A")} °C")
        sb.AppendLine($"  Incertidumbre Temperatura: {If(IncertidumbreTemperatura.HasValue, IncertidumbreTemperatura.Value.ToString("F1"), "N/A")} °C")
        sb.AppendLine($"  Humedad Media: {If(HumedadMedia.HasValue, HumedadMedia.Value.ToString("F1"), "N/A")} %")
        sb.AppendLine($"  Incertidumbre Humedad: {If(IncertidumbreHumedad.HasValue, IncertidumbreHumedad.Value.ToString("F1"), "N/A")} %")
        sb.AppendLine()

        sb.AppendLine("PARÁMETROS DE PRUEBA:")
        sb.AppendLine($"  Tensión Aplicada: {If(TensionAplicada.HasValue, TensionAplicada.Value.ToString("F1"), "N/A")} V")
        sb.AppendLine($"  Tensión Límite: {If(TensionLimite.HasValue, TensionLimite.Value.ToString("F1"), "N/A")} V")
        sb.AppendLine($"  Corriente Límite: {If(CorrienteLimite.HasValue, CorrienteLimite.Value.ToString("F2"), "N/A")} A")
        sb.AppendLine($"  Duración: {If(Duracion.HasValue, Duracion.Value.ToString(), "N/A")} s")
        sb.AppendLine()

        sb.AppendLine("ELEMENTO:")
        sb.AppendLine($"  Código: {CodigoElemento}")
        sb.AppendLine($"  Tipo: {TipoElemento}")
        sb.AppendLine($"  Clase: {ClaseElemento}")
        sb.AppendLine($"  Tensión: {TensionElemento}")
        sb.AppendLine($"  Marca: {MarcaElemento}")
        sb.AppendLine($"  Lote: {LoteElemento}")
        sb.AppendLine($"  Longitud: {LongitudElemento}")
        sb.AppendLine($"  Atributo Específico: {AtributoEspecifico}")
        sb.AppendLine()

        sb.AppendLine("EMPRESA:")
        sb.AppendLine($"  Razón Social: {RazonSocialEmpresa}")
        sb.AppendLine($"  NIT: {NitEmpresa}")
        sb.AppendLine($"  Dirección: {DireccionEmpresa}")
        sb.AppendLine($"  Ciudad: {CiudadEmpresa}")
        sb.AppendLine($"  Departamento: {DepartamentoEmpresa}")
        sb.AppendLine($"  País: {PaisEmpresa}")
        sb.AppendLine()

        sb.AppendLine("RESPONSABLE:")
        sb.AppendLine($"  Nombre: {NombreResponsable}")
        sb.AppendLine($"  Documento: {DocumentoResponsable}")
        sb.AppendLine($"  Email: {EmailResponsable}")
        sb.AppendLine($"  Teléfono: {TelefonoResponsable}")
        sb.AppendLine()

        sb.AppendLine("ARCHIVOS:")
        sb.AppendLine($"  PDF: {RutaPdf}")
        sb.AppendLine($"  Usuario Aprueba ID: {If(UsuarioApruebaId.HasValue, UsuarioApruebaId.Value.ToString(), "N/A")}")
        sb.AppendLine($"  Fecha Aprobación: {If(FechaAprobacion.HasValue, FechaAprobacion.Value.ToString("yyyy-MM-dd HH:mm:ss"), "N/A")}")

        Return sb.ToString()
    End Function

    Public Function ToJson() As String
        Dim culture As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        Return $"{{" &
           $"""idInforme"": {IdInforme}," &
           $"""codigoInforme"": ""{EscapeJsonString(CodigoInforme)}""," &
           $"""fechaGeneracion"": ""{FechaGeneracion:yyyy-MM-dd HH:mm:ss}""," &
           $"""aprobacion"": ""{EscapeJsonString(Aprobacion)}""," &
           $"""comentarioAdicional"": ""{EscapeJsonString(ComentarioAdicional)}""," &
           $"""codigoEnsayo"": ""{EscapeJsonString(CodigoEnsayo)}""," &
           $"""fechaEnsayo"": ""{FechaEnsayo:yyyy-MM-dd HH:mm:ss}""," &
           $"""nodoA"": {If(NodoA.HasValue, NodoA.Value.ToString(), "null")}," &
           $"""corrienteMediaA"": {If(CorrienteMediaA.HasValue, CorrienteMediaA.Value.ToString("F2", culture), "null")}," &
           $"""incertidumbreA"": {If(IncertidumbreA.HasValue, IncertidumbreA.Value.ToString("F2", culture), "null")}," &
           $"""resultadoA"": ""{EscapeJsonString(ResultadoA)}""," &
           $"""observacionA"": ""{EscapeJsonString(ObservacionA)}""," &
           $"""nodoB"": {If(NodoB.HasValue, NodoB.Value.ToString(), "null")}," &
           $"""corrienteMediaB"": {If(CorrienteMediaB.HasValue, CorrienteMediaB.Value.ToString("F2", culture), "null")}," &
           $"""incertidumbreB"": {If(IncertidumbreB.HasValue, IncertidumbreB.Value.ToString("F2", culture), "null")}," &
           $"""resultadoB"": ""{EscapeJsonString(ResultadoB)}""," &
           $"""observacionB"": ""{EscapeJsonString(ObservacionB)}""," &
           $"""tensionMedia"": {If(TensionMedia.HasValue, TensionMedia.Value.ToString("F1", culture), "null")}," &
           $"""incertidumbreTension"": {If(IncertidumbreTension.HasValue, IncertidumbreTension.Value.ToString("F1", culture), "null")}," &
           $"""temperaturaMedia"": {If(TemperaturaMedia.HasValue, TemperaturaMedia.Value.ToString("F1", culture), "null")}," &
           $"""incertidumbreTemperatura"": {If(IncertidumbreTemperatura.HasValue, IncertidumbreTemperatura.Value.ToString("F1", culture), "null")}," &
           $"""humedadMedia"": {If(HumedadMedia.HasValue, HumedadMedia.Value.ToString("F1", culture), "null")}," &
           $"""incertidumbreHumedad"": {If(IncertidumbreHumedad.HasValue, IncertidumbreHumedad.Value.ToString("F1", culture), "null")}," &
           $"""tensionAplicada"": {If(TensionAplicada.HasValue, TensionAplicada.Value.ToString("F1", culture), "null")}," &
           $"""tensionLimite"": {If(TensionLimite.HasValue, TensionLimite.Value.ToString("F1", culture), "null")}," &
           $"""corrienteLimite"": {If(CorrienteLimite.HasValue, CorrienteLimite.Value.ToString("F2", culture), "null")}," &
           $"""duracion"": {If(Duracion.HasValue, Duracion.Value.ToString(), "null")}," &
           $"""codigoElemento"": ""{EscapeJsonString(CodigoElemento)}""," &
           $"""tipoElemento"": ""{EscapeJsonString(TipoElemento)}""," &
           $"""claseElemento"": ""{EscapeJsonString(ClaseElemento)}""," &
           $"""tensionElemento"": ""{EscapeJsonString(TensionElemento)}""," &
           $"""marcaElemento"": ""{EscapeJsonString(MarcaElemento)}""," &
           $"""loteElemento"": ""{EscapeJsonString(LoteElemento)}""," &
           $"""longitudElemento"": ""{EscapeJsonString(LongitudElemento)}""," &
           $"""atributoEspecifico"": ""{EscapeJsonString(AtributoEspecifico)}""," &
           $"""razonSocialEmpresa"": ""{EscapeJsonString(RazonSocialEmpresa)}""," &
           $"""nitEmpresa"": ""{EscapeJsonString(NitEmpresa)}""," &
           $"""direccionEmpresa"": ""{EscapeJsonString(DireccionEmpresa)}""," &
           $"""ciudadEmpresa"": ""{EscapeJsonString(CiudadEmpresa)}""," &
           $"""departamentoEmpresa"": ""{EscapeJsonString(DepartamentoEmpresa)}""," &
           $"""paisEmpresa"": ""{EscapeJsonString(PaisEmpresa)}""," &
           $"""nombreResponsable"": ""{EscapeJsonString(NombreResponsable)}""," &
           $"""documentoResponsable"": ""{EscapeJsonString(DocumentoResponsable)}""," &
           $"""emailResponsable"": ""{EscapeJsonString(EmailResponsable)}""," &
           $"""telefonoResponsable"": ""{EscapeJsonString(TelefonoResponsable)}""," &
           $"""rutaPdf"": ""{EscapeJsonString(RutaPdf)}""," &
           $"""usuarioApruebaId"": {If(UsuarioApruebaId.HasValue, UsuarioApruebaId.Value.ToString(), "null")}," &
           $"""fechaAprobacion"": ""{If(FechaAprobacion.HasValue, FechaAprobacion.Value.ToString("yyyy-MM-dd HH:mm:ss"), "")}""" &
           $"}}"
    End Function

    Private Function EscapeJsonString(value As String) As String
        If String.IsNullOrEmpty(value) Then Return ""
        Return value.Replace("""", "\""").Replace(vbCr, "\r").Replace(vbLf, "\n").Replace(vbTab, "\t")
    End Function
#End Region
End Class