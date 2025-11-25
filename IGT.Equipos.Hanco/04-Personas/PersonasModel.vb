Imports System.ComponentModel
Imports System.Data
Imports System.Text
Imports System.Diagnostics
Imports IGT.Equipos.Core
Imports MySql.Data.MySqlClient

''' <summary>
''' Modelo de datos para la entidad Personas.
''' Proporciona operaciones CRUD asíncronas y validación.
''' Añadido logging (Debug + Logger.Instance) para diagnóstico.
''' </summary>
Public Class PersonasModel
    Implements INotifyPropertyChanged
    Implements IDataErrorInfo

    Private db As New DatabaseMySQL()
    Private _currentFilter As String = String.Empty
    Private _lastData As DataTable = Nothing

    ' Nueva propiedad para diagnosticar errores de ejecución SQL
    Public Property LastExceptionMessage As String = String.Empty

    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

#Region "Propiedades"
    Private _id As Integer
    Public Property Id As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            If _id <> value Then
                _id = value
                OnPropertyChanged(NameOf(Id))
            End If
        End Set
    End Property

    Private _empresaId As Integer
    Public Property EmpresaId As Integer
        Get
            Return _empresaId
        End Get
        Set(value As Integer)
            If _empresaId <> value Then
                _empresaId = value
                OnPropertyChanged(NameOf(EmpresaId))
            End If
        End Set
    End Property

    Private _codigo As String
    Public Property Codigo As String
        Get
            Return _codigo
        End Get
        Set(value As String)
            If _codigo <> value Then
                _codigo = value
                OnPropertyChanged(NameOf(Codigo))
            End If
        End Set
    End Property

    Private _nombres As String
    Public Property Nombres As String
        Get
            Return _nombres
        End Get
        Set(value As String)
            If _nombres <> value Then
                _nombres = value
                OnPropertyChanged(NameOf(Nombres))
            End If
        End Set
    End Property

    Private _apellidos As String
    Public Property Apellidos As String
        Get
            Return _apellidos
        End Get
        Set(value As String)
            If _apellidos <> value Then
                _apellidos = value
                OnPropertyChanged(NameOf(Apellidos))
            End If
        End Set
    End Property

    Private _documento As String
    Public Property Documento As String
        Get
            Return _documento
        End Get
        Set(value As String)
            If _documento <> value Then
                _documento = value
                OnPropertyChanged(NameOf(Documento))
            End If
        End Set
    End Property

    Private _cargo As String
    Public Property Cargo As String
        Get
            Return _cargo
        End Get
        Set(value As String)
            If _cargo <> value Then
                _cargo = value
                OnPropertyChanged(NameOf(Cargo))
            End If
        End Set
    End Property

    Private _email As String
    Public Property Email As String
        Get
            Return _email
        End Get
        Set(value As String)
            If _email <> value Then
                _email = value
                OnPropertyChanged(NameOf(Email))
            End If
        End Set
    End Property

    Private _telefono As String
    Public Property Telefono As String
        Get
            Return _telefono
        End Get
        Set(value As String)
            If _telefono <> value Then
                _telefono = value
                OnPropertyChanged(NameOf(Telefono))
            End If
        End Set
    End Property

    Private _celular As String
    Public Property Celular As String
        Get
            Return _celular
        End Get
        Set(value As String)
            If _celular <> value Then
                _celular = value
                OnPropertyChanged(NameOf(Celular))
            End If
        End Set
    End Property

    Private _ciudad As String
    Public Property Ciudad As String
        Get
            Return _ciudad
        End Get
        Set(value As String)
            If _ciudad <> value Then
                _ciudad = value
                OnPropertyChanged(NameOf(Ciudad))
            End If
        End Set
    End Property

    Private _departamento As String
    Public Property Departamento As String
        Get
            Return _departamento
        End Get
        Set(value As String)
            If _departamento <> value Then
                _departamento = value
                OnPropertyChanged(NameOf(Departamento))
            End If
        End Set
    End Property

    Private _pais As String
    Public Property Pais As String
        Get
            Return _pais
        End Get
        Set(value As String)
            If _pais <> value Then
                _pais = value
                OnPropertyChanged(NameOf(Pais))
            End If
        End Set
    End Property

    Private _fechaCreacion As DateTime
    Public Property FechaCreacion As DateTime
        Get
            Return _fechaCreacion
        End Get
        Set(value As DateTime)
            If _fechaCreacion <> value Then
                _fechaCreacion = value
                OnPropertyChanged(NameOf(FechaCreacion))
            End If
        End Set
    End Property

    Private _fechaActualizacion As DateTime
    Public Property FechaActualizacion As DateTime
        Get
            Return _fechaActualizacion
        End Get
        Set(value As DateTime)
            If _fechaActualizacion <> value Then
                _fechaActualizacion = value
                OnPropertyChanged(NameOf(FechaActualizacion))
            End If
        End Set
    End Property

    Public ReadOnly Property Columns As List(Of Object)
        Get
            Dim cols = New List(Of Object)
            cols.Add({"ID", 50, True})
            cols.Add({"ÚLTIMA ACTUALIZACIÓN", 120, True})
            cols.Add({"EMPRESA", 100, True})
            cols.Add({"CÓDIGO", 100, True})
            cols.Add({"NOMBRES", 100, True})
            cols.Add({"APELLIDOS", 100, True})
            cols.Add({"DOCUMENTO", 100, True})
            cols.Add({"CARGO", 180, True})
            cols.Add({"CORREO ELECTRÓNICO", 200, True})
            cols.Add({"TELÉFONO", 100, True})
            cols.Add({"CELULAR", 100, True})
            cols.Add({"CIUDAD", 120, True})
            cols.Add({"DEPARTAMENTO", 120, True})
            cols.Add({"PAÍS", 120, True})
            cols.Add({"FECHA DE CREACIÓN", 120, True})
            Return cols
        End Get
    End Property

    Public Overrides Function ToString() As String
        Dim sb As New StringBuilder()

        sb.AppendLine("=== DATOS DE LA PERSONA ===")
        sb.AppendLine($"ID: {Id}")
        sb.AppendLine($"Empresa ID: {EmpresaId}")
        sb.AppendLine($"Código: {Codigo}")
        sb.AppendLine($"Nombres: {Nombres}")
        sb.AppendLine($"Apellidos: {Apellidos}")
        sb.AppendLine($"Documento: {Documento}")
        sb.AppendLine($"Cargo: {Cargo}")
        sb.AppendLine($"Email: {Email}")
        sb.AppendLine($"Teléfono: {Telefono}")
        sb.AppendLine($"Celular: {Celular}")
        sb.AppendLine($"Ubicación: {Ciudad}, {Departamento}, {Pais}")
        sb.AppendLine($"Fecha Creación: {FechaCreacion:yyyy-MM-dd HH:mm:ss}")
        sb.AppendLine($"Última Actualización: {FechaActualizacion:yyyy-MM-dd HH:mm:ss}")

        Return sb.ToString()
    End Function

    Public Function ToJson() As String
        Dim json As New StringBuilder()
        json.Append("{")
        json.Append($"""id"": {Id},")
        json.Append($"""empresaId"": {EmpresaId},")
        json.Append($"""codigo"": ""{Codigo}"",")
        json.Append($"""nombres"": ""{Nombres}"",")
        json.Append($"""apellidos"": ""{Apellidos}"",")
        json.Append($"""documento"": ""{Documento}"",")
        json.Append($"""cargo"": ""{Cargo}"",")
        json.Append($"""email"": ""{Email}"",")
        json.Append($"""telefono"": ""{Telefono}"",")
        json.Append($"""celular"": ""{Celular}"",")
        json.Append($"""ciudad"": ""{Ciudad}"",")
        json.Append($"""departamento"": ""{Departamento}"",")
        json.Append($"""pais"": ""{Pais}"",")
        json.Append($"""fechaCreacion"": ""{FechaCreacion:yyyy-MM-ddTHH:mm:ss}"",")
        json.Append($"""fechaActualizacion"": ""{FechaActualizacion:yyyy-MM-ddTHH:mm:ss}""")
        json.Append("}")

        ' Escapar caracteres especiales para JSON
        Return json.ToString().
           Replace(vbCr, "\r").
           Replace(vbLf, "\n").
           Replace(vbTab, "\t").
           Replace("""", "\""")
    End Function

#End Region

#Region "CRUD Operations"
    ''' <summary>
    ''' Carga personas (async). Guarda últimos datos en _lastData.
    ''' </summary>
    Public Async Function CargarPersonasAsync(Optional filter As String = "") As Task(Of DataTable)
        _currentFilter = If(filter, _currentFilter)
        Try
            Debug.WriteLine($"CargarPersonasAsync: iniciando. filtro='{_currentFilter}'")
            Logger.Instance.Write($"CargarPersonasAsync inicio. filter='{_currentFilter}'", LogModel.LogType.Database)

            Dim query = $"SELECT * FROM {App.DatabaseName}vw_personas WHERE 1=1"

            If Not String.IsNullOrWhiteSpace(_currentFilter) Then
                query += " AND (CÓDIGO LIKE @filter OR NOMBRES LIKE @filter OR " &
                         "APELLIDOS LIKE @filter OR DOCUMENTO LIKE @filter OR " &
                         "CORREO ELECTRÓNICO LIKE @filter)"
                db.AddParameter("@filter", $"%{_currentFilter}%")
            End If

            query += " ORDER BY APELLIDOS, NOMBRES"

            Await Task.Run(Sub() db.Get(query))
            _lastData = db.Data()

            Logger.Instance.Write($"CargarPersonasAsync: obtenidos {_lastData.Rows.Count} registros", LogModel.LogType.Database)
            Debug.WriteLine($"CargarPersonasAsync: finalizado. registros={_lastData.Rows.Count}")

            Return _lastData
        Catch ex As Exception
            LastExceptionMessage = ex.ToString()
            Logger.Instance.Write($"CargarPersonasAsync error: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine($"CargarPersonasAsync excepción: {ex}")
            Throw New Exception("Error al cargar personas: " & ex.Message, ex)
        End Try
    End Function

    ''' <summary>
    ''' Crea una nueva persona (async). Rellena Id en caso de éxito.
    ''' </summary>
    Public Async Function CrearPersonaAsync() As Task(Of Boolean)
        Try
            Dim fields As New List(Of String) From {
                "empresa_id", "codigo", "nombres", "apellidos",
                "nidentificacion", "cargo", "email", "telefono",
                "celular", "ciudad", "departamento", "pais"
            }

            Dim values As New List(Of String) From {
                EmpresaId.ToString(), Codigo, Nombres, Apellidos,
                Documento, Cargo, Email, Telefono,
                Celular, Ciudad, Departamento, Pais
            }

            ' Reset diagnóstico
            LastExceptionMessage = String.Empty

            ' Log inicio
            Debug.WriteLine("CrearPersonaAsync: preparando INSERT")
            Logger.Instance.Write($"CrearPersonaAsync: INSERT into {App.DatabaseName}tbl_personas", LogModel.LogType.Database)

            Dim affectedRows As Integer = -1
            Try
                affectedRows = Await Task.Run(Function()
                                                  Return db.Insert($"{App.DatabaseName}tbl_personas", fields, values).ExecuteNonQuery()
                                              End Function)
            Catch ex As Exception
                LastExceptionMessage = ex.ToString()
                Logger.Instance.Write($"CrearPersonaAsync - ExecuteNonQuery excepción: {ex.Message}", LogModel.LogType.Error)
                Debug.WriteLine("CrearPersonaAsync - excepción en ExecuteNonQuery: " & ex.ToString())
                Return False
            End Try

            If affectedRows > 0 Then
                Dim lastId = db.GetLastInsertId()
                If lastId > 0 Then Me.Id = lastId
                LastExceptionMessage = String.Empty
                Logger.Instance.Write($"CrearPersonaAsync: éxito filas={affectedRows} id={Me.Id}", LogModel.LogType.Database)
                Debug.WriteLine($"CrearPersonaAsync: filas afectadas={affectedRows}, id={Me.Id}")
                Return True
            End If

            LastExceptionMessage = $"INSERT ejecutado sin filas afectadas. SQL: {db.GetSql()}"
            Logger.Instance.Write("CrearPersonaAsync: " & LastExceptionMessage, LogModel.LogType.Error)
            Debug.WriteLine("CrearPersonaAsync: " & LastExceptionMessage)
            Return False
        Catch ex As Exception
            LastExceptionMessage = ex.ToString()
            Logger.Instance.Write($"CrearPersonaAsync excepción general: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine("CrearPersonaAsync - excepción: " & ex.ToString())
            Throw New Exception("Error al crear persona: " & ex.Message, ex)
        End Try
    End Function

    ''' <summary>
    ''' Actualiza persona existente.
    ''' </summary>
    Public Async Function ActualizarPersonaAsync() As Task(Of Boolean)
        Try
            ' Validar Id antes de construir la consulta
            If Me.Id <= 0 Then
                LastExceptionMessage = "Id inválido. No se puede actualizar un registro sin Id válido."
                Logger.Instance.Write("ActualizarPersonaAsync: Id inválido", LogModel.LogType.Error)
                Debug.WriteLine("ActualizarPersonaAsync: Id inválido")
                Return False
            End If

            LastExceptionMessage = String.Empty

            db.Update($"{App.DatabaseName}tbl_personas").
               Set("empresa_id", EmpresaId.ToString()).
               Set("nombres", Nombres).
               Set("apellidos", Apellidos).
               Set("nidentificacion", Documento).
               Set("cargo", Cargo).
               Set("email", Email).
               Set("telefono", Telefono).
               Set("celular", Celular).
               Set("ciudad", Ciudad).
               Set("departamento", Departamento).
               Set("pais", Pais).
               Where("id", "=", Id.ToString())

            ' Log SQL para diagnóstico
            Dim sqlText = db.GetSql()
            Logger.Instance.Write("ActualizarPersonaAsync: SQL -> " & sqlText, LogModel.LogType.Database)
            Debug.WriteLine("ActualizarPersonaAsync: SQL -> " & sqlText)

            Dim affectedRows As Integer = -1
            Try
                affectedRows = Await Task.Run(Function() db.ExecuteNonQuery())
            Catch ex As Exception
                ' Excepción al ejecutar (driver, timeout, etc.)
                LastExceptionMessage = $"Excepción al ejecutar UPDATE: {ex.Message}"
                Logger.Instance.Write("ActualizarPersonaAsync - ExecuteNonQuery excepción: " & ex.Message, LogModel.LogType.Error)
                Debug.WriteLine("ActualizarPersonaAsync - excepción en ExecuteNonQuery: " & ex.ToString())
                ' Si DatabaseMySQL almacenó excepción, anexarla
                If db.Exception IsNot Nothing Then
                    LastExceptionMessage &= $"{Environment.NewLine}DB Exception: {db.Exception.Message}"
                End If
                LastExceptionMessage &= $"{Environment.NewLine}SQL: {sqlText}"
                Return False
            End Try

            ' Si ExecuteNonQuery devolvió -1, puede que DatabaseMySQL haya guardado excepción
            If affectedRows = -1 Then
                If db.Exception IsNot Nothing Then
                    LastExceptionMessage = $"Error en ejecución: {db.Exception.Message}. SQL: {sqlText}"
                Else
                    LastExceptionMessage = $"ExecuteNonQuery devolvió -1. SQL: {sqlText}"
                End If
                Logger.Instance.Write("ActualizarPersonaAsync: " & LastExceptionMessage, LogModel.LogType.Error)
                Debug.WriteLine("ActualizarPersonaAsync: " & LastExceptionMessage)
                Return False
            End If

            If affectedRows = 0 Then
                ' No se afectaron filas. Esto puede ser porque no hubo cambios o WHERE no encontró registro.
                LastExceptionMessage = $"UPDATE ejecutado sin filas afectadas. SQL: {sqlText}"
                Logger.Instance.Write("ActualizarPersonaAsync: " & LastExceptionMessage, LogModel.LogType.Database)
                Debug.WriteLine("ActualizarPersonaAsync: " & LastExceptionMessage)
                Return False
            End If

            ' Éxito
            LastExceptionMessage = String.Empty
            Logger.Instance.Write($"ActualizarPersonaAsync: filas afectadas={affectedRows}", LogModel.LogType.Database)
            Debug.WriteLine($"ActualizarPersonaAsync: filas afectadas={affectedRows}")
            Return True

        Catch ex As Exception
            LastExceptionMessage = ex.ToString()
            Logger.Instance.Write("ActualizarPersonaAsync - excepción general: " & ex.Message, LogModel.LogType.Error)
            Debug.WriteLine("ActualizarPersonaAsync - excepción general: " & ex.ToString())
            Throw New Exception("Error al actualizar persona: " & ex.Message, ex)
        End Try
    End Function

    ''' <summary>
    ''' Obtiene persona por Id y mapea los campos al modelo.
    ''' </summary>
    Public Async Function ObtenerPersonaPorIdAsync(id As Integer) As Task(Of Boolean)
        Try
            ' Limpiar el modelo primero
            Me.Limpiar()

            ' Debug: Mostrar el ID que estamos buscando
            Debug.WriteLine($"ObtenerPersonaPorIdAsync: Buscando persona con ID: {id}")
            Logger.Instance.Write($"ObtenerPersonaPorIdAsync: ID={id}", LogModel.LogType.Database)

            db.Select($"{App.DatabaseName}vw_personas").
           Where("ID", "=", id.ToString()).
           Get()

            ' Debug: Mostrar cuántos registros encontramos
            Debug.WriteLine($"ObtenerPersonaPorIdAsync: registros encontrados: {db.Count()}")
            Logger.Instance.Write($"ObtenerPersonaPorIdAsync: registros={db.Count()}", LogModel.LogType.Database)

            If db.Count() > 0 Then
                Dim row = db.Data(0)


                ' Debug: Mostrar los valores obtenidos
                Debug.WriteLine($"ObtenerPersonaPorIdAsync: Datos encontrados - Nombre: {row.Item("NOMBRES")} {row.Item("APELLIDOS")}")

                Me.Id = Convert.ToInt32(row.Item("ID"))
                Me.EmpresaId = If(row.Item("EMPRESA_ID") Is DBNull.Value, 0, Convert.ToInt32(row.Item("EMPRESA_ID")))
                Me.Codigo = Convert.ToString(row.Item("CÓDIGO"))
                Me.Nombres = Convert.ToString(row.Item("NOMBRES"))
                Me.Apellidos = Convert.ToString(row.Item("APELLIDOS"))
                Me.Documento = Convert.ToString(row.Item("DOCUMENTO"))
                Me.Cargo = Convert.ToString(row.Item("CARGO"))
                Me.Email = Convert.ToString(row.Item("CORREO ELECTRÓNICO"))
                Me.Telefono = Convert.ToString(row.Item("TELÉFONO"))
                Me.Celular = Convert.ToString(row.Item("CELULAR"))
                Me.Ciudad = Convert.ToString(row.Item("CIUDAD"))
                Me.Departamento = Convert.ToString(row.Item("DEPARTAMENTO"))
                Me.Pais = Convert.ToString(row.Item("PAÍS"))
                Me.FechaCreacion = Convert.ToDateTime(row.Item("FECHA DE CREACIÓN"))
                Me.FechaActualizacion = Convert.ToDateTime(row.Item("ÚLTIMA ACTUALIZACIÓN"))

                Return True
            Else
                Debug.WriteLine("ObtenerPersonaPorIdAsync: No se encontraron registros para el ID proporcionado")
                Logger.Instance.Write("ObtenerPersonaPorIdAsync: no encontrado", LogModel.LogType.Database)
                Return False
            End If
        Catch ex As Exception
            LastExceptionMessage = ex.ToString()
            Logger.Instance.Write($"ObtenerPersonaPorIdAsync error: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine($"Error en ObtenerPersonaPorIdAsync: {ex.ToString()}")
            Throw New Exception("Error al obtener persona: " & ex.Message, ex)
        End Try
    End Function

    ''' <summary>
    ''' Verifica existencia de valores únicos (codigo, email, documento).
    ''' </summary>
    Public Async Function VerificarExistenciaAsync(campo As String, valor As String, Optional idExcluir As Integer = 0) As Task(Of Boolean)
        Try
            ' Construir la consulta
            db.Select($"{App.DatabaseName}tbl_personas").Where(campo, "=", valor)
            If idExcluir > 0 Then
                db.Where("id", "<>", idExcluir.ToString())
            End If

            ' Ejecutar la consulta siempre
            Dim ok = db.Get()
            If Not ok Then
                LastExceptionMessage = If(db.Exception IsNot Nothing, db.Exception.Message, "Error desconocido al ejecutar VerificarExistenciaAsync")
                Logger.Instance.Write($"VerificarExistenciaAsync fallo: {LastExceptionMessage}", LogModel.LogType.Error)
                Debug.WriteLine("VerificarExistenciaAsync: " & LastExceptionMessage)
                Return False
            End If

            Dim exists = db.Count() > 0
            Logger.Instance.Write($"VerificarExistenciaAsync: campo={campo} valor={valor} existe={exists}", LogModel.LogType.Database)
            Debug.WriteLine($"VerificarExistenciaAsync: campo={campo} valor={valor} existe={exists}")
            Return exists
        Catch ex As Exception
            LastExceptionMessage = ex.ToString()
            Logger.Instance.Write($"VerificarExistenciaAsync excepción: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine("VerificarExistenciaAsync - excepción: " & ex.ToString())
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
                Case NameOf(Nombres)
                    If String.IsNullOrWhiteSpace(Nombres) Then Return "Los nombres son requeridos"
                Case NameOf(Apellidos)
                    If String.IsNullOrWhiteSpace(Apellidos) Then Return "Los apellidos son requeridos"
                Case NameOf(Documento)
                    If String.IsNullOrWhiteSpace(Documento) Then Return "El documento es requerido"
                Case NameOf(Email)
                    If Not String.IsNullOrWhiteSpace(Email) AndAlso Not Email.Contains("@") Then
                        Return "Correo electrónico inválido"
                    End If
            End Select
            Return String.Empty
        End Get
    End Property

    Public Function Validar() As Boolean
        Return String.IsNullOrEmpty(Me(NameOf(Codigo))) AndAlso
               String.IsNullOrEmpty(Me(NameOf(Nombres))) AndAlso
               String.IsNullOrEmpty(Me(NameOf(Apellidos))) AndAlso
               String.IsNullOrEmpty(Me(NameOf(Documento)))
    End Function
#End Region

#Region "Helpers"
    Protected Sub OnPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub

    Public Sub Limpiar()
        Id = 0
        EmpresaId = 0
        Codigo = String.Empty
        Nombres = String.Empty
        Apellidos = String.Empty
        Documento = String.Empty
        Cargo = String.Empty
        Email = String.Empty
        Telefono = String.Empty
        Celular = String.Empty
        Ciudad = String.Empty
        Departamento = String.Empty
        Pais = String.Empty
    End Sub
#End Region
End Class