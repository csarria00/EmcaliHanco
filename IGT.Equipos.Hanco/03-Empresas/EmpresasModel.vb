Imports System.ComponentModel
Imports System.Data
Imports System.Text
Imports System.Diagnostics
Imports IGT.Equipos.Core
Imports MySql.Data.MySqlClient

''' <summary>
''' Modelo para la entidad Empresas con logging para diagnóstico.
''' </summary>
Public Class EmpresasModel
    Implements INotifyPropertyChanged
    Implements IDataErrorInfo

    Private db As New DatabaseMySQL()
    Private _currentFilter As String = String.Empty
    Private _lastData As DataTable = Nothing

    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

#Region "Propiedades con notificación de cambio"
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

    Private _empresa As String
    Public Property Empresa As String
        Get
            Return _empresa
        End Get
        Set(value As String)
            If _empresa <> value Then
                _empresa = value
                OnPropertyChanged(NameOf(Empresa))
            End If
        End Set
    End Property

    Private _razonSocial As String
    Public Property RazonSocial As String
        Get
            Return _razonSocial
        End Get
        Set(value As String)
            If _razonSocial <> value Then
                _razonSocial = value
                OnPropertyChanged(NameOf(RazonSocial))
            End If
        End Set
    End Property

    Private _nit As String
    Public Property Nit As String
        Get
            Return _nit
        End Get
        Set(value As String)
            If _nit <> value Then
                _nit = value
                OnPropertyChanged(NameOf(Nit))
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

    Private _direccion As String
    Public Property Direccion As String
        Get
            Return _direccion
        End Get
        Set(value As String)
            If _direccion <> value Then
                _direccion = value
                OnPropertyChanged(NameOf(Direccion))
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

#End Region

#Region "CRUD Operations"
    ''' <summary>
    ''' Carga empresas (async). Añadido logging para diagnóstico.
    ''' </summary>
    Public Async Function CargarEmpresasAsync(Optional filter As String = "") As Task(Of DataTable)
        _currentFilter = If(String.IsNullOrEmpty(filter), _currentFilter, filter)

        Try
            Debug.WriteLine($"CargarEmpresasAsync inicio. filtro='{_currentFilter}'")
            Logger.Instance.Write($"CargarEmpresasAsync inicio. filtro='{_currentFilter}'", LogModel.LogType.Database)

            Dim query = "SELECT id, fupdated, codigo, empresa, razonsocial, nit, nombres, " &
                         "apellidos, telefono, direccion, ciudad, departamento, pais, fcreated " &
                         "FROM tbl_empresas WHERE active = 1"

            If Not String.IsNullOrWhiteSpace(_currentFilter) Then
                query += " AND (codigo LIKE @filter OR empresa LIKE @filter OR " &
                          "razonsocial LIKE @filter OR nit LIKE @filter)"
                db.AddParameter("@filter", $"%{_currentFilter}%")
            End If

            query += " ORDER BY codigo"

            Await Task.Run(Sub() db.Get(query))
            _lastData = db.Data()

            Logger.Instance.Write($"CargarEmpresasAsync: {_lastData.Rows.Count} registros obtenidos", LogModel.LogType.Database)
            Debug.WriteLine($"CargarEmpresasAsync fin. registros={_lastData.Rows.Count}")

            Return _lastData
        Catch ex As Exception
            Logger.Instance.Write($"CargarEmpresasAsync error: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine($"CargarEmpresasAsync excepción: {ex}")
            Throw New Exception("Error al cargar empresas: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function CrearEmpresaAsync() As Task(Of Boolean)
        Try
            Dim fields As New List(Of String) From {
                "codigo", "empresa", "razonsocial", "nit",
                "nombres", "apellidos", "telefono", "direccion",
                "ciudad", "departamento", "pais"
            }

            Dim values As New List(Of String) From {
                Codigo, Empresa, RazonSocial, Nit,
                Nombres, Apellidos, Telefono, Direccion,
                Ciudad, Departamento, Pais
            }

            Logger.Instance.Write("CrearEmpresaAsync: preparando INSERT", LogModel.LogType.Database)
            Debug.WriteLine("CrearEmpresaAsync: preparando INSERT")

            Dim affectedRows = Await Task.Run(Function()
                                                  Return db.Insert("tbl_empresas", fields, values).ExecuteNonQuery()
                                              End Function)

            Logger.Instance.Write($"CrearEmpresaAsync: filas afectadas={affectedRows}", LogModel.LogType.Database)
            Return affectedRows > 0
        Catch ex As Exception
            Logger.Instance.Write($"CrearEmpresaAsync error: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine($"CrearEmpresaAsync excepción: {ex}")
            Throw New Exception("Error al crear empresa: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function ActualizarEmpresaAsync() As Task(Of Boolean)
        Try
            db.Update("tbl_empresas").
               Set("empresa", Empresa).
               Set("razonsocial", RazonSocial).
               Set("nombres", Nombres).
               Set("apellidos", Apellidos).
               Set("telefono", Telefono).
               Set("direccion", Direccion).
               Set("ciudad", Ciudad).
               Set("departamento", Departamento).
               Set("pais", Pais).
               Where("id", "=", Id.ToString())

            Dim sqlText = db.GetSql()
            Logger.Instance.Write("ActualizarEmpresaAsync: SQL -> " & sqlText, LogModel.LogType.Database)
            Debug.WriteLine("ActualizarEmpresaAsync: SQL -> " & sqlText)

            Dim affectedRows = Await Task.Run(Function() db.ExecuteNonQuery())
            Logger.Instance.Write($"ActualizarEmpresaAsync: filas afectadas={affectedRows}", LogModel.LogType.Database)
            Return affectedRows > 0
        Catch ex As Exception
            Logger.Instance.Write($"ActualizarEmpresaAsync error: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine($"ActualizarEmpresaAsync excepción: {ex}")
            Throw New Exception("Error al actualizar empresa: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function ObtenerEmpresaPorIdAsync(id As Integer) As Task(Of Boolean)
        Try
            db.Select("tbl_empresas").
               Where("id", "=", id.ToString()).
               Get()

            If db.Count() > 0 Then
                Dim row = db.Data(0)
                Me.Id = Convert.ToInt32(row("id"))
                Me.Codigo = Convert.ToString(row("codigo"))
                Me.Empresa = Convert.ToString(row("empresa"))
                Me.RazonSocial = Convert.ToString(row("razonsocial"))
                Me.Nit = Convert.ToString(row("nit"))
                Me.Nombres = Convert.ToString(row("nombres"))
                Me.Apellidos = Convert.ToString(row("apellidos"))
                Me.Telefono = Convert.ToString(row("telefono"))
                Me.Direccion = Convert.ToString(row("direccion"))
                Me.Ciudad = Convert.ToString(row("ciudad"))
                Me.Departamento = Convert.ToString(row("departamento"))
                Me.Pais = Convert.ToString(row("pais"))
                Me.FechaCreacion = If(row("fcreated") IsNot Nothing AndAlso Not IsDBNull(row("fcreated")), Convert.ToDateTime(row("fcreated")), DateTime.MinValue)
                Me.FechaActualizacion = If(row("fupdated") IsNot Nothing AndAlso Not IsDBNull(row("fupdated")), Convert.ToDateTime(row("fupdated")), DateTime.MinValue)
                Logger.Instance.Write($"ObtenerEmpresaPorIdAsync: empresa id={id} cargada", LogModel.LogType.Database)
                Return True
            End If
            Logger.Instance.Write($"ObtenerEmpresaPorIdAsync: id={id} no encontrado", LogModel.LogType.Database)
            Return False
        Catch ex As Exception
            Logger.Instance.Write($"ObtenerEmpresaPorIdAsync error: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine($"ObtenerEmpresaPorIdAsync excepción: {ex}")
            Throw New Exception("Error al obtener empresa: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function VerificarExistenciaAsync(campo As String, valor As String, Optional idExcluir As Integer = 0) As Task(Of Boolean)
        Try
            db.Select("tbl_empresas").Where(campo, "=", valor)

            If idExcluir > 0 Then
                db.Where("id", "<>", idExcluir.ToString())
            End If

            ' Ejecutar la consulta antes de comprobar Count
            db.Get()

            Dim exists = db.Count() > 0
            Logger.Instance.Write($"VerificarExistenciaAsync empresa: campo={campo} valor={valor} existe={exists}", LogModel.LogType.Database)
            Debug.WriteLine($"VerificarExistenciaAsync empresa: campo={campo} valor={valor} existe={exists}")
            Return exists
        Catch ex As Exception
            Logger.Instance.Write($"VerificarExistenciaAsync empresa error: {ex.Message}", LogModel.LogType.Error)
            Debug.WriteLine($"VerificarExistenciaAsync empresa excepción: {ex}")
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
                Case NameOf(Empresa)
                    If String.IsNullOrWhiteSpace(Empresa) Then Return "El nombre es requerido"
                Case NameOf(RazonSocial)
                    If String.IsNullOrWhiteSpace(RazonSocial) Then Return "La razón social es requerida"
                Case NameOf(Nit)
                    If String.IsNullOrWhiteSpace(Nit) Then Return "El NIT es requerido"
            End Select
            Return String.Empty
        End Get
    End Property

    Public Function Validar() As Boolean
        Return String.IsNullOrEmpty(Me(NameOf(Codigo))) AndAlso
               String.IsNullOrEmpty(Me(NameOf(Empresa))) AndAlso
               String.IsNullOrEmpty(Me(NameOf(RazonSocial))) AndAlso
               String.IsNullOrEmpty(Me(NameOf(Nit)))
    End Function
#End Region

#Region "Helpers"
    Protected Sub OnPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub

    Public Sub Limpiar()
        Id = 0
        Codigo = String.Empty
        Empresa = String.Empty
        RazonSocial = String.Empty
        Nit = String.Empty
        Nombres = String.Empty
        Apellidos = String.Empty
        Telefono = String.Empty
        Direccion = String.Empty
        Ciudad = String.Empty
        Departamento = String.Empty
        Pais = String.Empty
    End Sub
#End Region

End Class
