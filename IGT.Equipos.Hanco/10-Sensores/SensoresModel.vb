Imports System.ComponentModel
Imports System.Globalization
Imports System.Threading.Tasks
Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.Main

Public Class SensoresModel
    Implements INotifyPropertyChanged

    Private _db As New DatabaseMySQL()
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

    Private _fechaCreacion As DateTime
    Public Property FechaCreacion() As DateTime
        Get
            Return _fechaCreacion
        End Get
        Set(value As DateTime)
            _fechaCreacion = value
            NotifyPropertyChanged("FechaCreacion")
        End Set
    End Property

    Private _temperatura1 As Single
    Public Property Temperatura1() As Single
        Get
            Return _temperatura1
        End Get
        Set(value As Single)
            _temperatura1 = value
            NotifyPropertyChanged("Temperatura1")
        End Set
    End Property

    Private _humedad1 As Single
    Public Property Humedad1() As Single
        Get
            Return _humedad1
        End Get
        Set(value As Single)
            _humedad1 = value
            NotifyPropertyChanged("Humedad1")
        End Set
    End Property

    Private _temperatura2 As Single
    Public Property Temperatura2() As Single
        Get
            Return _temperatura2
        End Get
        Set(value As Single)
            _temperatura2 = value
            NotifyPropertyChanged("Temperatura2")
        End Set
    End Property

    Private _humedad2 As Single
    Public Property Humedad2() As Single
        Get
            Return _humedad2
        End Get
        Set(value As Single)
            _humedad2 = value
            NotifyPropertyChanged("Humedad2")
        End Set
    End Property

    Private _fechaActualizacion As DateTime
    Public Property FechaActualizacion() As DateTime
        Get
            Return _fechaActualizacion
        End Get
        Set(value As DateTime)
            _fechaActualizacion = value
            NotifyPropertyChanged("FechaActualizacion")
        End Set
    End Property

    Public ReadOnly Property ColumnsSensores As List(Of Object())
        Get
            Dim cols As New List(Of Object())
            cols.Add({"ID", 50, False}) ' Oculto por defecto
            cols.Add({"FECHA CREACIÓN", 150, True})
            cols.Add({"TEMPERATURA 1 (°C)", 120, True})
            cols.Add({"HUMEDAD 1 (%)", 120, True})
            cols.Add({"TEMPERATURA 2 (°C)", 120, True})
            cols.Add({"HUMEDAD 2 (%)", 120, True})
            cols.Add({"ÚLTIMA ACTUALIZACIÓN", 150, True})
            Return cols
        End Get
    End Property

#End Region

#Region "Métodos CRUD"
    Public Async Function CargarSensoresAsync(Optional fechaInicio As DateTime? = Nothing, Optional fechaFin As DateTime? = Nothing) As Task(Of DataTable)
        Try
            Dim query As String = $"SELECT * FROM {App.DatabaseName}vw_sensores"
            Dim whereClause As String = ""

            If fechaInicio.HasValue AndAlso fechaFin.HasValue Then
                whereClause = $" WHERE `FECHA CREACIÓN` BETWEEN '{fechaInicio.Value:yyyy-MM-dd 00:00:00}' AND '{fechaFin.Value:yyyy-MM-dd 23:59:59}'"
            ElseIf fechaInicio.HasValue Then
                whereClause = $" WHERE `FECHA CREACIÓN` >= '{fechaInicio.Value:yyyy-MM-dd 00:00:00}'"
            ElseIf fechaFin.HasValue Then
                whereClause = $" WHERE `FECHA CREACIÓN` <= '{fechaFin.Value:yyyy-MM-dd 23:59:59}'"
            End If

            query += whereClause + " ORDER BY `FECHA CREACIÓN` DESC"

            Return Await Task.Run(Function()
                                      If _db.Get(query) Then
                                          Return _db.Data()
                                      Else
                                          Return New DataTable()
                                      End If
                                  End Function)

        Catch ex As Exception
            Throw New Exception("Error al cargar datos de sensores: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function CargarSensoresHoyAsync() As Task(Of DataTable)
        Dim hoy As DateTime = DateTime.Today
        Return Await CargarSensoresAsync(hoy, hoy)
    End Function

    Public Async Function CargarTodosSensoresAsync() As Task(Of DataTable)
        Return Await CargarSensoresAsync()
    End Function

    Public Async Function InsertarSensorAsync(temperatura1 As Single, humedad1 As Single, temperatura2 As Single, humedad2 As Single) As Task(Of Boolean)
        Try
            Dim fields As New List(Of String) From {
                "temperatura1", "humedad1", "temperatura2", "humedad2"
            }

            Dim values As New List(Of String) From
                {
                    temperatura1.ToString("F2", CultureInfo.InvariantCulture), ' Usar cultura invariante
                    humedad1.ToString("F2", CultureInfo.InvariantCulture),
                    temperatura2.ToString("F2", CultureInfo.InvariantCulture),
                    humedad2.ToString("F2", CultureInfo.InvariantCulture)
                }

            Dim affectedRows = Await Task.Run(Function()
                                                  Return _db.Insert($"{App.DatabaseName}tbl_sensores", fields, values).ExecuteNonQuery()
                                              End Function)
            Return affectedRows > 0
        Catch ex As Exception
            Throw New Exception("Error al insertar datos del sensor: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function ObtenerUltimosRegistrosAsync(cantidad As Integer) As Task(Of DataTable)
        Try
            Dim query = $"SELECT * FROM {App.DatabaseName}vw_sensores ORDER BY `FECHA CREACIÓN` DESC LIMIT {cantidad}"

            Return Await Task.Run(Function()
                                      If _db.Get(query) Then
                                          Return _db.Data()
                                      Else
                                          Return New DataTable()
                                      End If
                                  End Function)

        Catch ex As Exception
            Throw New Exception("Error al obtener últimos registros: " & ex.Message, ex)
        End Try
    End Function

    Public Shared Function ObtenerUltimos10Registros() As DataTable
        Dim db As New DatabaseMySQL()
        Dim query = "SELECT temperatura1, humedad1, temperatura2, humedad2, fcreated " &
                       "FROM tbl_sensores " &
                       "WHERE (temperatura1 <> 0.0 OR humedad1 <> 0.0 OR temperatura2 <> 0.0 OR humedad2 <> 0.0) " &
                       "AND active = 1 " &
                       "ORDER BY fcreated DESC " &
                       "LIMIT 10"

        If db.Get(query) AndAlso db.Count() > 0 Then
            Return db.Data
        Else
            Return New DataTable()
        End If
    End Function
#End Region

#Region "Métodos auxiliares"
    Private Sub NotifyPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub

    Public Function CalcularPromedios(dt As DataTable) As (temp1Prom As Single, hum1Prom As Single, temp2Prom As Single, hum2Prom As Single)
        If dt.Rows.Count = 0 Then Return (0, 0, 0, 0)

        Dim temp1Sum As Single = 0
        Dim hum1Sum As Single = 0
        Dim temp2Sum As Single = 0
        Dim hum2Sum As Single = 0

        For Each row As DataRow In dt.Rows
            temp1Sum += Convert.ToSingle(row("TEMPERATURA 1 (°C)"))
            hum1Sum += Convert.ToSingle(row("HUMEDAD 1 (%)"))
            temp2Sum += Convert.ToSingle(row("TEMPERATURA 2 (°C)"))
            hum2Sum += Convert.ToSingle(row("HUMEDAD 2 (%)"))
        Next

        Return (temp1Sum / dt.Rows.Count, hum1Sum / dt.Rows.Count, temp2Sum / dt.Rows.Count, hum2Sum / dt.Rows.Count)
    End Function

    Public Function ObtenerMaximos(dt As DataTable) As (temp1Max As Single, hum1Max As Single, temp2Max As Single, hum2Max As Single)
        If dt.Rows.Count = 0 Then Return (0, 0, 0, 0)

        Dim temp1Max As Single = Convert.ToSingle(dt.Rows(0)("TEMPERATURA 1 (°C)"))
        Dim hum1Max As Single = Convert.ToSingle(dt.Rows(0)("HUMEDAD 1 (%)"))
        Dim temp2Max As Single = Convert.ToSingle(dt.Rows(0)("TEMPERATURA 2 (°C)"))
        Dim hum2Max As Single = Convert.ToSingle(dt.Rows(0)("HUMEDAD 2 (%)"))

        For Each row As DataRow In dt.Rows
            temp1Max = Math.Max(temp1Max, Convert.ToSingle(row("TEMPERATURA 1 (°C)")))
            hum1Max = Math.Max(hum1Max, Convert.ToSingle(row("HUMEDAD 1 (%)")))
            temp2Max = Math.Max(temp2Max, Convert.ToSingle(row("TEMPERATURA 2 (°C)")))
            hum2Max = Math.Max(hum2Max, Convert.ToSingle(row("HUMEDAD 2 (%)")))
        Next

        Return (temp1Max, hum1Max, temp2Max, hum2Max)
    End Function

    Public Function ObtenerMinimos(dt As DataTable) As (temp1Min As Single, hum1Min As Single, temp2Min As Single, hum2Min As Single)
        If dt.Rows.Count = 0 Then Return (0, 0, 0, 0)

        Dim temp1Min As Single = Convert.ToSingle(dt.Rows(0)("TEMPERATURA 1 (°C)"))
        Dim hum1Min As Single = Convert.ToSingle(dt.Rows(0)("HUMEDAD 1 (%)"))
        Dim temp2Min As Single = Convert.ToSingle(dt.Rows(0)("TEMPERATURA 2 (°C)"))
        Dim hum2Min As Single = Convert.ToSingle(dt.Rows(0)("HUMEDAD 2 (%)"))

        For Each row As DataRow In dt.Rows
            temp1Min = Math.Min(temp1Min, Convert.ToSingle(row("TEMPERATURA 1 (°C)")))
            hum1Min = Math.Min(hum1Min, Convert.ToSingle(row("HUMEDAD 1 (%)")))
            temp2Min = Math.Min(temp2Min, Convert.ToSingle(row("TEMPERATURA 2 (°C)")))
            hum2Min = Math.Min(hum2Min, Convert.ToSingle(row("HUMEDAD 2 (%)")))
        Next

        Return (temp1Min, hum1Min, temp2Min, hum2Min)
    End Function

#End Region

End Class