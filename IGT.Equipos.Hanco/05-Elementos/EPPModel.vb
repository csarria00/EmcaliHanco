Imports System.ComponentModel
Imports System.Data
Imports System.Text
Imports IGT.Equipos.Core
Imports MySql.Data.MySqlClient

Public Class EPPModel
    Implements INotifyPropertyChanged
    Implements IDataErrorInfo


    Public Enum TipoEpp
        Guante = 1
        Manta
        Bota
        Cobertor
    End Enum


    Public Enum TipoAtributo
        ' Tipos de atributos para EPP
        ' Guantes
        Longitud
        Talla
        Contorno

        ' Mantas
        Largo
        Ancho
        Separacion
        Forma
        Espesor
        Estilo
        Elongacion
        Calibre

        ' Botas
        Especimen
        Impedancia
        Material

        ' Cobertores
        Diametro
        Peso
        Estremo
        Empalme

        ' Tipos especiales (no son atributos pero usan el mismo formulario)
        Color
        Marca
        EstadoEPP
    End Enum


    Private db As New DatabaseMySQL()
    Private _currentFilter As String = String.Empty
    Private _lastData As DataTable = Nothing
    Private _currentTipoEPP As String = "Guantes" ' Valor por defecto

    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

#Region "Propiedades comunes a todos los EPP"
    Public Property Id As Integer
    Public Property TipoElementoId As Integer
    Public Property EmpresaId As Integer
    Public Property ResponsableId As Integer
    Public Property NormaId As Integer
    Public Property ColorId As Integer?
    Public Property MarcaId As Integer?
    Public Property EstadoId As Integer?
    Public Property Codigo As String
    Public Property Lote As String
    Public Property Fabricacion As String
    Public Property TipoSerial As String
    Public Property Comentario As String
    Public Property FechaCreacion As DateTime
    Public Property FechaActualizacion As DateTime

    ' Propiedades de relación (para mostrar en UI)
    Public Property EmpresaNombre As String
    Public Property ResponsableNombre As String
    Public Property NormaClase As String
    Public Property NormaTension As String
    Public Property ColorNombre As String
    Public Property MarcaNombre As String
    Public Property EstadoNombre As String
#End Region

#Region "Propiedades específicas por tipo de EPP"
    ' Guantes
    Public Property Longitud As String
    Public Property Talla As String
    Public Property Contorno As String

    ' Mantas
    Public Property Largo As String
    Public Property Ancho As String
    Public Property Separacion As String
    Public Property Forma As String
    Public Property Espesor As String
    Public Property Estilo As String
    Public Property Elongacion As String
    Public Property Calibre As String

    ' Botas
    Public Property Especimen As String
    Public Property Impedancia As String
    Public Property MaterialBotas As String

    ' Cobertores
    Public Property Diametro As String
    Public Property Peso As String
    Public Property Estremo As String
    Public Property Empalme As String
    Public Property MaterialCobertores As String



    Public Overrides Function ToString() As String
        Dim sb As New StringBuilder()

        sb.AppendLine("=== DATOS DEL ELEMENTO DE PROTECCIÓN PERSONAL ===")
        sb.AppendLine($"ID: {Id}")
        sb.AppendLine($"Tipo EPP: {CurrentTipoEPP}")
        sb.AppendLine($"Código: {Codigo}")
        sb.AppendLine($"Empresa ID: {EmpresaId}")
        sb.AppendLine($"Responsable ID: {ResponsableId}")
        sb.AppendLine($"Tipo Elemento ID: {TipoElementoId}")
        sb.AppendLine($"Norma ID: {NormaId}")
        sb.AppendLine($"Color ID: {If(ColorId.HasValue, ColorId.Value.ToString(), "N/A")}")
        sb.AppendLine($"Marca ID: {If(MarcaId.HasValue, MarcaId.Value.ToString(), "N/A")}")
        sb.AppendLine($"Estado ID: {If(EstadoId.HasValue, EstadoId.Value.ToString(), "N/A")}")
        sb.AppendLine($"Lote: {Lote}")
        sb.AppendLine($"Fabricación: {Fabricacion}")
        sb.AppendLine($"Tipo Serial: {TipoSerial}")
        sb.AppendLine($"Comentario: {Comentario}")
        sb.AppendLine($"Fecha Creación: {FechaCreacion:yyyy-MM-dd HH:mm:ss}")
        sb.AppendLine($"Última Actualización: {FechaActualizacion:yyyy-MM-dd HH:mm:ss}")

        ' Campos específicos por tipo de EPP
        Select Case CurrentTipoEPP.ToLower()
            Case "guantes"
                sb.AppendLine("=== ATRIBUTOS ESPECÍFICOS DE GUANTES ===")
                sb.AppendLine($"Longitud: {Longitud}")
                sb.AppendLine($"Talla: {Talla}")
                sb.AppendLine($"Contorno: {Contorno}")

            Case "mantas"
                sb.AppendLine("=== ATRIBUTOS ESPECÍFICOS DE MANTAS ===")
                sb.AppendLine($"Largo: {Largo}")
                sb.AppendLine($"Ancho: {Ancho}")
                sb.AppendLine($"Separación: {Separacion}")
                sb.AppendLine($"Espesor: {Espesor}")
                sb.AppendLine($"Forma: {Forma}")
                sb.AppendLine($"Estilo: {Estilo}")
                sb.AppendLine($"Elongación: {Elongacion}")
                sb.AppendLine($"Calibre: {Calibre}")

            Case "botas"
                sb.AppendLine("=== ATRIBUTOS ESPECÍFICOS DE BOTAS ===")
                sb.AppendLine($"Talla: {Talla}")
                sb.AppendLine($"Especimen: {Especimen}")
                sb.AppendLine($"Impedancia: {Impedancia}")
                sb.AppendLine($"Material: {MaterialBotas}")

            Case "cobertores"
                sb.AppendLine("=== ATRIBUTOS ESPECÍFICOS DE COBERTOES ===")
                sb.AppendLine($"Diámetro: {Diametro}")
                sb.AppendLine($"Longitud: {Longitud}")
                sb.AppendLine($"Peso: {Peso}")
                sb.AppendLine($"Estremo: {Estremo}")
                sb.AppendLine($"Estilo: {Estilo}")
                sb.AppendLine($"Empalme: {Empalme}")
                sb.AppendLine($"Material: {MaterialCobertores}")
        End Select

        Return sb.ToString()
    End Function

    Public Function ToJson() As String
        Dim json As New StringBuilder()
        json.Append("{")

        ' Campos comunes
        json.Append($"""id"": {Id},")
        json.Append($"""tipoEpp"": ""{CurrentTipoEPP}"",")
        json.Append($"""codigo"": ""{Codigo}"",")
        json.Append($"""empresaId"": {EmpresaId},")
        json.Append($"""responsableId"": {ResponsableId},")
        json.Append($"""tipoElementoId"": {TipoElementoId},")
        json.Append($"""normaId"": {NormaId},")
        json.Append($"""colorId"": {If(ColorId.HasValue, ColorId.Value.ToString(), "null")},")
        json.Append($"""marcaId"": {If(MarcaId.HasValue, MarcaId.Value.ToString(), "null")},")
        json.Append($"""estadoId"": {If(EstadoId.HasValue, EstadoId.Value.ToString(), "null")},")
        json.Append($"""lote"": ""{Lote}"",")
        json.Append($"""fabricacion"": ""{Fabricacion}"",")
        json.Append($"""tipoSerial"": ""{TipoSerial}"",")
        json.Append($"""comentario"": ""{Comentario}"",")
        json.Append($"""fechaCreacion"": ""{FechaCreacion:yyyy-MM-ddTHH:mm:ss}"",")
        json.Append($"""fechaActualizacion"": ""{FechaActualizacion:yyyy-MM-ddTHH:mm:ss}""")

        ' Campos específicos por tipo de EPP
        Select Case CurrentTipoEPP.ToLower()
            Case "guantes"
                json.Append($",""longitud"": ""{Longitud}"",")
                json.Append($"""talla"": ""{Talla}"",")
                json.Append($"""contorno"": ""{Contorno}""")

            Case "mantas"
                json.Append($",""largo"": ""{Largo}"",")
                json.Append($"""ancho"": ""{Ancho}"",")
                json.Append($"""separacion"": ""{Separacion}"",")
                json.Append($"""espesor"": ""{Espesor}"",")
                json.Append($"""forma"": ""{Forma}"",")
                json.Append($"""estilo"": ""{Estilo}"",")
                json.Append($"""elongacion"": ""{Elongacion}"",")
                json.Append($"""calibre"": ""{Calibre}""")

            Case "botas"
                json.Append($",""talla"": ""{Talla}"",")
                json.Append($"""especimen"": ""{Especimen}"",")
                json.Append($"""impedancia"": ""{Impedancia}"",")
                json.Append($"""material"": ""{MaterialBotas}""")

            Case "cobertores"
                json.Append($",""diametro"": ""{Diametro}"",")
                json.Append($"""longitud"": ""{Longitud}"",")
                json.Append($"""peso"": ""{Peso}"",")
                json.Append($"""estremo"": ""{Estremo}"",")
                json.Append($"""estilo"": ""{Estilo}"",")
                json.Append($"""empalme"": ""{Empalme}"",")
                json.Append($"""material"": ""{MaterialCobertores}""")
        End Select

        json.Append("}")

        ' Escapar caracteres especiales para JSON
        Return json.ToString().
        Replace(vbCr, "\r").
        Replace(vbLf, "\n").
        Replace(vbTab, "\t").
        Replace("""", "\""")
    End Function

#End Region



    Public Property CurrentTipoEPP As String
        Get
            Return _currentTipoEPP
        End Get
        Set(value As String)
            If _currentTipoEPP <> value Then
                _currentTipoEPP = value
                OnPropertyChanged(NameOf(CurrentTipoEPP))
            End If
        End Set
    End Property

    Public ReadOnly Property Columns As List(Of Object)
        Get
            Dim cols As New List(Of Object)

            ' Columnas comunes a todos los EPP
            cols.Add({"ID", 50, True})
            cols.Add({"ÚLTIMA ACTUALIZACIÓN", 120, True})
            cols.Add({"CÓDIGO", 100, True})
            cols.Add({"EMPRESA", 150, True})
            cols.Add({"RESPONSABLE", 150, True})
            cols.Add({"CLASE", 80, True})
            cols.Add({"TENSIÓN", 80, True})
            cols.Add({"CORRIENTE", 80, True})
            cols.Add({"COLOR", 100, True})
            cols.Add({"MARCA", 100, True})
            cols.Add({"ESTADO", 100, True})
            cols.Add({"LOTE", 100, True})
            cols.Add({"FABRICACIÓN", 100, True})
            cols.Add({"TIPO_SERIAL", 100, True})
            cols.Add({"OBSERVACIONES", 200, True})
            cols.Add({"FECHA DE CREACIÓN", 120, True})

            ' Columnas específicas por tipo
            Select Case _currentTipoEPP
                Case "Guantes"
                    cols.Add({"LONGITUD", 80, True})
                    cols.Add({"TALLA", 80, True})
                    cols.Add({"CONTORNO", 80, True})
                    ' IDs de relaciones (ocultos)
                    cols.Add({"EMPRESA_ID", 0, False})
                    cols.Add({"RESPONSABLE_ID", 0, False})
                    cols.Add({"NORMA_ID", 0, False})
                    cols.Add({"COLOR_ID", 0, False})
                    cols.Add({"MARCA_ID", 0, False})
                    cols.Add({"ESTADO_ID", 0, False})

                Case "Mantas"
                    cols.Add({"LARGO", 80, True})
                    cols.Add({"ANCHO", 80, True})
                    cols.Add({"SEPARACIÓN", 80, True})
                    cols.Add({"FORMA", 80, True})
                    cols.Add({"ESPESOR", 80, True})
                    cols.Add({"ESTILO", 80, True})
                    cols.Add({"ELONGACIÓN", 80, True})
                    cols.Add({"CALIBRE", 80, True})
                    ' IDs de relaciones (ocultos)
                    cols.Add({"EMPRESA_ID", 0, False})
                    cols.Add({"RESPONSABLE_ID", 0, False})
                    cols.Add({"NORMA_ID", 0, False})
                    cols.Add({"COLOR_ID", 0, False})
                    cols.Add({"MARCA_ID", 0, False})
                    cols.Add({"ESTADO_ID", 0, False})

                Case "Botas"
                    cols.Add({"TALLA", 80, True})
                    cols.Add({"ESPECIMEN", 100, True})
                    cols.Add({"IMPEDANCIA", 100, True})
                    cols.Add({"MATERIAL", 100, True})
                    ' IDs de relaciones (ocultos)
                    cols.Add({"EMPRESA_ID", 0, False})
                    cols.Add({"RESPONSABLE_ID", 0, False})
                    cols.Add({"NORMA_ID", 0, False})
                    cols.Add({"COLOR_ID", 0, False})
                    cols.Add({"MARCA_ID", 0, False})
                    cols.Add({"ESTADO_ID", 0, False})

                Case "Cobertores"
                    cols.Add({"DIÁMETRO", 80, True})
                    cols.Add({"LONGITUD", 80, True})
                    cols.Add({"PESO", 80, True})
                    cols.Add({"ESTREMO", 80, True})
                    cols.Add({"ESTILO", 80, True})
                    cols.Add({"EMPALME", 80, True})
                    cols.Add({"MATERIAL", 100, True})
                    ' IDs de relaciones (ocultos)
                    cols.Add({"EMPRESA_ID", 0, False})
                    cols.Add({"RESPONSABLE_ID", 0, False})
                    cols.Add({"NORMA_ID", 0, False})
                    cols.Add({"COLOR_ID", 0, False})
                    cols.Add({"MARCA_ID", 0, False})
                    cols.Add({"ESTADO_ID", 0, False})
            End Select

            Return cols
        End Get
    End Property

#Region "CRUD Operations"
    Public Async Function CargarEPPAsync(Optional filter As String = "") As Task(Of DataTable)
        _currentFilter = If(filter, _currentFilter)
        Try
            Dim vista = $"vw_{_currentTipoEPP.ToLower()}"
            Dim query = $"SELECT * FROM {App.DatabaseName}{vista} WHERE 1=1"

            If Not String.IsNullOrWhiteSpace(_currentFilter) Then
                query += " AND (Código_del_Elemento LIKE @filter OR Empresa LIKE @filter OR " &
                         "Responsable LIKE @filter OR Lote LIKE @filter)"
                db.AddParameter("@filter", $"%{_currentFilter}%")
            End If

            query += " ORDER BY Código_del_Elemento"

            Await Task.Run(Sub() db.Get(query))
            _lastData = db.Data()
            Return _lastData
        Catch ex As Exception
            Throw New Exception($"Error al cargar {_currentTipoEPP}: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function CrearEPPAsync() As Task(Of Boolean)
        Try
            ' Campos comunes
            Dim fields As New List(Of String) From {
                "tipo_elemento_id", "empresa_id", "responsable_id", "norma_id",
                "color_id", "marca_id", "estado_id", "codigo", "lote",
                "fabricacion", "tipo_serial", "comentario"
            }

            Dim values As New List(Of String) From {
                TipoElementoId.ToString(), EmpresaId.ToString(), ResponsableId.ToString(), NormaId.ToString(),
                If(ColorId.HasValue, ColorId.Value.ToString(), Nothing),
                If(MarcaId.HasValue, MarcaId.Value.ToString(), Nothing),
                If(EstadoId.HasValue, EstadoId.Value.ToString(), Nothing),
                Codigo, Lote, Fabricacion, TipoSerial, Comentario
            }

            ' Insertar el elemento principal
            Dim affectedRows = Await Task.Run(Function()
                                                  Return db.Insert($"{App.DatabaseName}tbl_elementos", fields, values).ExecuteNonQuery()
                                              End Function)

            If affectedRows > 0 Then
                ' Obtener el ID del elemento recién creado
                db.Select($"{App.DatabaseName}tbl_elementos").Where("codigo", "=", Codigo).Get()
                If db.Count() > 0 Then
                    Me.Id = Convert.ToInt32(db.Data(0)("id"))

                    ' Insertar atributos específicos
                    Return Await InsertarAtributosEspecificos()
                End If
            End If

            Return False
        Catch ex As Exception
            Throw New Exception($"Error al crear {_currentTipoEPP}: " & ex.Message, ex)
        End Try
    End Function

    Private Async Function InsertarAtributosEspecificos() As Task(Of Boolean)
        Dim atributos As New Dictionary(Of String, String)

        Select Case _currentTipoEPP
            Case "Guantes"
                If Not String.IsNullOrEmpty(Longitud) Then atributos.Add("longitud", Longitud)
                If Not String.IsNullOrEmpty(Talla) Then atributos.Add("talla", Talla)
                If Not String.IsNullOrEmpty(Contorno) Then atributos.Add("contorno", Contorno)

            Case "Mantas"
                If Not String.IsNullOrEmpty(Largo) Then atributos.Add("largo", Largo)
                If Not String.IsNullOrEmpty(Ancho) Then atributos.Add("ancho", Ancho)
                If Not String.IsNullOrEmpty(Separacion) Then atributos.Add("separacion", Separacion)
                If Not String.IsNullOrEmpty(Forma) Then atributos.Add("forma", Forma)
                If Not String.IsNullOrEmpty(Espesor) Then atributos.Add("espesor", Espesor)
                If Not String.IsNullOrEmpty(Estilo) Then atributos.Add("estilo", Estilo)
                If Not String.IsNullOrEmpty(Elongacion) Then atributos.Add("elongacion", Elongacion)
                If Not String.IsNullOrEmpty(Calibre) Then atributos.Add("calibre", Calibre)

            Case "Botas"
                If Not String.IsNullOrEmpty(Talla) Then atributos.Add("talla", Talla)
                If Not String.IsNullOrEmpty(Especimen) Then atributos.Add("especimen", Especimen)
                If Not String.IsNullOrEmpty(Impedancia) Then atributos.Add("impedancia", Impedancia)
                If Not String.IsNullOrEmpty(MaterialBotas) Then atributos.Add("material", MaterialBotas)

            Case "Cobertores"
                If Not String.IsNullOrEmpty(Diametro) Then atributos.Add("diametro", Diametro)
                If Not String.IsNullOrEmpty(Longitud) Then atributos.Add("longitud", Longitud)
                If Not String.IsNullOrEmpty(Peso) Then atributos.Add("peso", Peso)
                If Not String.IsNullOrEmpty(Estremo) Then atributos.Add("estremo", Estremo)
                If Not String.IsNullOrEmpty(Empalme) Then atributos.Add("empalme", Empalme)
                If Not String.IsNullOrEmpty(MaterialCobertores) Then atributos.Add("material", MaterialCobertores)
        End Select

        ' Insertar cada atributo
        For Each attr In atributos
            Dim fields As New List(Of String) From {"elemento_id", "atributo_tipo_id", "valor"}
            Dim tipoAtributoId = Await ObtenerIdTipoAtributo(attr.Key)

            If tipoAtributoId > 0 Then
                Dim values As New List(Of String) From {
                    Id.ToString(), tipoAtributoId.ToString(), attr.Value
                }

                Dim result = Await Task.Run(Function()
                                                Return db.Insert($"{App.DatabaseName}tbl_atributos_elemento", fields, values).ExecuteNonQuery()
                                            End Function)

                If result <= 0 Then Return False
            End If
        Next

        Return True
    End Function

    Private Async Function ObtenerIdTipoAtributo(nombreAtributo As String) As Task(Of Integer)
        Try
            db.Select($"{App.DatabaseName}tbl_tipos_atributo").
               Where("nombre", "=", nombreAtributo).
               Where("tipo_elemento_id", "=", TipoElementoId.ToString()).
               Get()

            If db.Count() > 0 Then
                Return Convert.ToInt32(db.Data(0)("id"))
            End If
            Return 0
        Catch
            Return 0
        End Try
    End Function

    Public Async Function ActualizarEPPAsync() As Task(Of Boolean)
        Try
            ' Actualizar campos comunes
            db.Update($"{App.DatabaseName}tbl_elementos").
               Set("empresa_id", EmpresaId.ToString()).
               Set("responsable_id", ResponsableId.ToString()).
               Set("norma_id", NormaId.ToString()).
               Set("color_id", If(ColorId.HasValue, ColorId.Value.ToString(), Nothing)).
               Set("marca_id", If(MarcaId.HasValue, MarcaId.Value.ToString(), Nothing)).
               Set("estado_id", If(EstadoId.HasValue, EstadoId.Value.ToString(), Nothing)).
               Set("lote", Lote).
               Set("fabricacion", Fabricacion).
               Set("tipo_serial", TipoSerial).
               Set("comentario", Comentario).
               Where("id", "=", Id.ToString())

            Dim affectedRows = Await Task.Run(Function() db.ExecuteNonQuery())

            If affectedRows > 0 Then
                ' Actualizar atributos específicos
                Return Await ActualizarAtributosEspecificos()
            End If

            Return False
        Catch ex As Exception
            Throw New Exception($"Error al actualizar {_currentTipoEPP}: " & ex.Message, ex)
        End Try
    End Function

    Private Async Function ActualizarAtributosEspecificos() As Task(Of Boolean)
        Dim atributos As New Dictionary(Of String, String)

        Select Case _currentTipoEPP
            Case "Guantes"
                If Not String.IsNullOrEmpty(Longitud) Then atributos.Add("longitud", Longitud)
                If Not String.IsNullOrEmpty(Talla) Then atributos.Add("talla", Talla)
                If Not String.IsNullOrEmpty(Contorno) Then atributos.Add("contorno", Contorno)

            Case "Mantas"
                If Not String.IsNullOrEmpty(Largo) Then atributos.Add("largo", Largo)
                If Not String.IsNullOrEmpty(Ancho) Then atributos.Add("ancho", Ancho)
                If Not String.IsNullOrEmpty(Separacion) Then atributos.Add("separacion", Separacion)
                If Not String.IsNullOrEmpty(Forma) Then atributos.Add("forma", Forma)
                If Not String.IsNullOrEmpty(Espesor) Then atributos.Add("espesor", Espesor)
                If Not String.IsNullOrEmpty(Estilo) Then atributos.Add("estilo", Estilo)
                If Not String.IsNullOrEmpty(Elongacion) Then atributos.Add("elongacion", Elongacion)
                If Not String.IsNullOrEmpty(Calibre) Then atributos.Add("calibre", Calibre)

            Case "Botas"
                If Not String.IsNullOrEmpty(Talla) Then atributos.Add("talla", Talla)
                If Not String.IsNullOrEmpty(Especimen) Then atributos.Add("especimen", Especimen)
                If Not String.IsNullOrEmpty(Impedancia) Then atributos.Add("impedancia", Impedancia)
                If Not String.IsNullOrEmpty(MaterialBotas) Then atributos.Add("material", MaterialBotas)

            Case "Cobertores"
                If Not String.IsNullOrEmpty(Diametro) Then atributos.Add("diametro", Diametro)
                If Not String.IsNullOrEmpty(Longitud) Then atributos.Add("longitud", Longitud)
                If Not String.IsNullOrEmpty(Peso) Then atributos.Add("peso", Peso)
                If Not String.IsNullOrEmpty(Estremo) Then atributos.Add("estremo", Estremo)
                If Not String.IsNullOrEmpty(Empalme) Then atributos.Add("empalme", Empalme)
                If Not String.IsNullOrEmpty(MaterialCobertores) Then atributos.Add("material", MaterialCobertores)
        End Select

        ' Actualizar cada atributo
        For Each attr In atributos
            Dim tipoAtributoId = Await ObtenerIdTipoAtributo(attr.Key)

            If tipoAtributoId > 0 Then
                ' Verificar si el atributo ya existe
                db.Select($"{App.DatabaseName}tbl_atributos_elemento").
                   Where("elemento_id", "=", Id.ToString()).
                   Where("atributo_tipo_id", "=", tipoAtributoId.ToString()).
                   Get()

                If db.Count() > 0 Then
                    ' Actualizar atributo existente
                    db.Update($"{App.DatabaseName}tbl_atributos_elemento").
                       Set("valor", attr.Value).
                       Where("elemento_id", "=", Id.ToString()).
                       Where("atributo_tipo_id", "=", tipoAtributoId.ToString())

                    Dim result = Await Task.Run(Function() db.ExecuteNonQuery())
                    If result <= 0 Then Return False
                Else
                    ' Insertar nuevo atributo
                    Dim fields As New List(Of String) From {"elemento_id", "atributo_tipo_id", "valor"}
                    Dim values As New List(Of String) From {
                        Id.ToString(), tipoAtributoId.ToString(), attr.Value
                    }

                    Dim result = Await Task.Run(Function()
                                                    Return db.Insert($"{App.DatabaseName}tbl_atributos_elemento", fields, values).ExecuteNonQuery()
                                                End Function)

                    If result <= 0 Then Return False
                End If
            End If
        Next

        Return True
    End Function

    Public Async Function ObtenerEPPPorIdAsync(id As Integer) As Task(Of Boolean)
        Try
            ' Limpiar el modelo primero
            Me.Limpiar()

            Dim vista = $"vw_{_currentTipoEPP.ToLower()}"
            db.Select($"{App.DatabaseName}{vista}").
           Where("ID", "=", id.ToString()).
           Get()

            If db.Count() > 0 Then
                Dim row = db.Data(0)

                ' Campos comunes
                Me.Id = Convert.ToInt32(row.Item("ID"))
                Me.EmpresaId = Convert.ToInt32(row.Item("EMPRESA_ID"))
                Me.ResponsableId = Convert.ToInt32(row.Item("RESPONSABLE_ID"))
                Me.NormaId = Convert.ToInt32(row.Item("NORMA_ID"))
                Me.ColorId = If(row.Item("COLOR_ID") Is DBNull.Value, Nothing, Convert.ToInt32(row.Item("COLOR_ID")))
                Me.MarcaId = If(row.Item("MARCA_ID") Is DBNull.Value, Nothing, Convert.ToInt32(row.Item("MARCA_ID")))
                Me.EstadoId = If(row.Item("ESTADO_ID") Is DBNull.Value, Nothing, Convert.ToInt32(row.Item("ESTADO_ID")))
                Me.Codigo = Convert.ToString(row.Item("CÓDIGO"))
                Me.Lote = Convert.ToString(row.Item("LOTE"))
                Me.Fabricacion = Convert.ToString(row.Item("FABRICACIÓN"))
                Me.TipoSerial = Convert.ToString(row.Item("TIPO_SERIAL"))
                Me.Comentario = Convert.ToString(row.Item("OBSERVACIONES"))
                Me.FechaCreacion = Convert.ToDateTime(row.Item("FECHA DE CREACIÓN"))
                Me.FechaActualizacion = Convert.ToDateTime(row.Item("ÚLTIMA ACTUALIZACIÓN"))

                ' Campos de relación
                Me.EmpresaNombre = Convert.ToString(row.Item("EMPRESA"))
                Me.ResponsableNombre = Convert.ToString(row.Item("RESPONSABLE"))
                Me.NormaClase = Convert.ToString(row.Item("CLASE"))
                Me.NormaTension = Convert.ToString(row.Item("TENSIÓN"))
                Me.ColorNombre = If(row.Item("COLOR") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("COLOR")))
                Me.MarcaNombre = If(row.Item("MARCA") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("MARCA")))
                Me.EstadoNombre = If(row.Item("ESTADO") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("ESTADO")))

                ' Campos específicos por tipo
                Select Case _currentTipoEPP
                    Case "Guantes"
                        Me.Longitud = If(row.Item("LONGITUD") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("LONGITUD")))
                        Me.Talla = If(row.Item("TALLA") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("TALLA")))
                        Me.Contorno = If(row.Item("CONTORNO") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("CONTORNO")))

                    Case "Mantas"
                        Me.Largo = If(row.Item("LARGO") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("LARGO")))
                        Me.Ancho = If(row.Item("ANCHO") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("ANCHO")))
                        Me.Separacion = If(row.Item("SEPARACIÓN") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("SEPARACIÓN")))
                        Me.Forma = If(row.Item("FORMA") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("FORMA")))
                        Me.Espesor = If(row.Item("ESPESOR") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("ESPESOR")))
                        Me.Estilo = If(row.Item("ESTILO") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("ESTILO")))
                        Me.Elongacion = If(row.Item("ELONGACIÓN") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("ELONGACIÓN")))
                        Me.Calibre = If(row.Item("CALIBRE") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("CALIBRE")))

                    Case "Botas"
                        Me.Talla = If(row.Item("TALLA") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("TALLA")))
                        Me.Especimen = If(row.Item("ESPECIMEN") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("ESPECIMEN")))
                        Me.Impedancia = If(row.Item("IMPEDANCIA") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("IMPEDANCIA")))
                        Me.MaterialBotas = If(row.Item("MATERIAL") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("MATERIAL")))

                    Case "Cobertores"
                        Me.Diametro = If(row.Item("DIÁMETRO") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("DIÁMETRO")))
                        Me.Longitud = If(row.Item("LONGITUD") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("LONGITUD")))
                        Me.Peso = If(row.Item("PESO") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("PESO")))
                        Me.Estremo = If(row.Item("ESTREMO") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("ESTREMO")))
                        Me.Empalme = If(row.Item("EMPALME") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("EMPALME")))
                        Me.MaterialCobertores = If(row.Item("MATERIAL") Is DBNull.Value, String.Empty, Convert.ToString(row.Item("MATERIAL")))
                End Select

                Return True
            End If

            Return False
        Catch ex As Exception
            Throw New Exception($"Error al obtener {_currentTipoEPP}: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function VerificarExistenciaAsync(campo As String, valor As String, Optional idExcluir As Integer = 0) As Task(Of Boolean)
        Try
            db.Select($"{App.DatabaseName}tbl_elementos").Where(campo, "=", valor)
            If idExcluir > 0 Then
                db.Where("id", "<>", idExcluir.ToString()).Get()
            End If
            Return db.Count() > 0
        Catch ex As Exception
            Throw New Exception("Error al verificar existencia: " & ex.Message, ex)
        End Try
    End Function
#End Region

#Region "Validación"
    Public ReadOnly Property [Error] As String Implements IDataErrorInfo.Error
        Get
            Return String.Empty
        End Get
    End Property

    Default Public ReadOnly Property Item(columnName As String) As String Implements IDataErrorInfo.Item
        Get
            Select Case columnName
                Case NameOf(Codigo)
                    If String.IsNullOrWhiteSpace(Codigo) Then Return "El código es requerido"
                Case NameOf(EmpresaId)
                    If EmpresaId <= 0 Then Return "La empresa es requerida"
                Case NameOf(ResponsableId)
                    If ResponsableId <= 0 Then Return "El responsable es requerido"
                Case NameOf(NormaId)
                    If NormaId <= 0 Then Return "La norma es requerida"
            End Select
            Return String.Empty
        End Get
    End Property

    Public Function Validar() As Boolean
        Return String.IsNullOrEmpty(Me(NameOf(Codigo))) AndAlso
               String.IsNullOrEmpty(Me(NameOf(EmpresaId))) AndAlso
               String.IsNullOrEmpty(Me(NameOf(ResponsableId))) AndAlso
               String.IsNullOrEmpty(Me(NameOf(NormaId)))
    End Function
#End Region

#Region "Helpers"
    Protected Sub OnPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub

    Public Sub Limpiar()
        Id = 0
        TipoElementoId = 0
        EmpresaId = 0
        ResponsableId = 0
        NormaId = 0
        ColorId = Nothing
        MarcaId = Nothing
        EstadoId = Nothing
        Codigo = String.Empty
        Lote = String.Empty
        Fabricacion = String.Empty
        TipoSerial = String.Empty
        Comentario = String.Empty

        ' Limpiar propiedades específicas
        Longitud = String.Empty
        Talla = String.Empty
        Contorno = String.Empty
        Largo = String.Empty
        Ancho = String.Empty
        Separacion = String.Empty
        Forma = String.Empty
        Espesor = String.Empty
        Estilo = String.Empty
        Elongacion = String.Empty
        Calibre = String.Empty
        Especimen = String.Empty
        Impedancia = String.Empty
        MaterialBotas = String.Empty
        Diametro = String.Empty
        Peso = String.Empty
        Estremo = String.Empty
        Empalme = String.Empty
        MaterialCobertores = String.Empty
    End Sub
#End Region
End Class
