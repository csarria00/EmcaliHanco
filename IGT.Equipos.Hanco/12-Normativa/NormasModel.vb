Imports System.ComponentModel
Imports System.Threading.Tasks
Imports IGT.Equipos.Core

Public Class NormasModel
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

    Private _clase As String
    Public Property Clase() As String
        Get
            Return _clase
        End Get
        Set(value As String)
            _clase = value
            NotifyPropertyChanged("Clase")
        End Set
    End Property

    Private _tension As String
    Public Property Tension() As String
        Get
            Return _tension
        End Get
        Set(value As String)
            _tension = value
            NotifyPropertyChanged("Tension")
        End Set
    End Property

    Private _l280 As String
    Public Property L280() As String
        Get
            Return _l280
        End Get
        Set(value As String)
            _l280 = value
            NotifyPropertyChanged("L280")
        End Set
    End Property

    Private _l360 As String
    Public Property L360() As String
        Get
            Return _l360
        End Get
        Set(value As String)
            _l360 = value
            NotifyPropertyChanged("L360")
        End Set
    End Property

    Private _l410 As String
    Public Property L410() As String
        Get
            Return _l410
        End Get
        Set(value As String)
            _l410 = value
            NotifyPropertyChanged("L410")
        End Set
    End Property

    Private _l460 As String
    Public Property L460() As String
        Get
            Return _l460
        End Get
        Set(value As String)
            _l460 = value
            NotifyPropertyChanged("L460")
        End Set
    End Property

    Private _descripcion As String
    Public Property Descripcion() As String
        Get
            Return _descripcion
        End Get
        Set(value As String)
            _descripcion = value
            NotifyPropertyChanged("Descripcion")
        End Set
    End Property

    Private _active As Boolean = True
    Public Property Active() As Boolean
        Get
            Return _active
        End Get
        Set(value As Boolean)
            _active = value
            NotifyPropertyChanged("Active")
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

#End Region

#Region "Métodos CRUD"
    Public Async Function ObtenerNormaPorIdAsync(id As Integer) As Task(Of Boolean)
        Try
            Dim query = $"SELECT * FROM {App.DatabaseName}tbl_normas WHERE id = {id}"

            If Await Task.Run(Function() _db.Get(query)) AndAlso _db.Count() > 0 Then
                Dim row = _db.Data(0)

                id = Convert.ToInt32(row("id"))
                Clase = row("clase").ToString()
                Tension = row("tension").ToString()
                L280 = If(IsDBNull(row("l280")), "NA", row("l280").ToString())
                L360 = If(IsDBNull(row("l360")), "NA", row("l360").ToString())
                L410 = If(IsDBNull(row("l410")), "NA", row("l410").ToString())
                L460 = If(IsDBNull(row("l460")), "NA", row("l460").ToString())
                Descripcion = If(IsDBNull(row("descripcion")), "", row("descripcion").ToString())
                Active = Convert.ToBoolean(row("active"))
                FechaCreacion = Convert.ToDateTime(row("fcreated"))
                FechaActualizacion = Convert.ToDateTime(row("fupdated"))

                Return True
            End If
            Return False
        Catch ex As Exception
            Throw New Exception("Error al obtener norma: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function CrearNormaAsync() As Task(Of Boolean)
        Try
            Dim fields As New List(Of String) From {
                "clase", "tension", "l280", "l360", "l410", "l460", "descripcion", "active"
            }

            Dim values As New List(Of String) From {
                Clase,
                Tension,
                If(L280 = "NA", DBNull.Value.ToString(), L280),
                If(L360 = "NA", DBNull.Value.ToString(), L360),
                If(L410 = "NA", DBNull.Value.ToString(), L410),
                If(L460 = "NA", DBNull.Value.ToString(), L460),
                Descripcion,
                Active.ToString()
            }

            Dim affectedRows = Await Task.Run(Function()
                                                  Return _db.Insert($"{App.DatabaseName}tbl_normas", fields, values).ExecuteNonQuery()
                                              End Function)

            Return affectedRows > 0
        Catch ex As Exception
            Throw New Exception("Error al crear norma: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function ActualizarNormaAsync() As Task(Of Boolean)
        Try
            Dim db As New DatabaseMySQL()
            Dim query = $"
            UPDATE {App.DatabaseName}tbl_normas SET
            clase = @clase,
            tension = @tension,
            l280 = @l280,
            l360 = @l360,
            l410 = @l410,
            l460 = @l460,
            descripcion = @descripcion,
            active = @active
            WHERE id = @id"

            db.AddParameter("@id", Id)
            db.AddParameter("@clase", Clase)
            db.AddParameter("@tension", Tension)
            db.AddParameter("@l280", If(L280 = "NA", DBNull.Value, L280))
            db.AddParameter("@l360", If(L360 = "NA", DBNull.Value, L360))
            db.AddParameter("@l410", If(L410 = "NA", DBNull.Value, L410))
            db.AddParameter("@l460", If(L460 = "NA", DBNull.Value, L460))
            db.AddParameter("@descripcion", Descripcion)
            db.AddParameter("@active", Active)

            Dim result = Await Task.Run(Function() db.ExecuteNonQuery())
            Return result > 0
        Catch ex As Exception
            Throw New Exception("Error al actualizar norma: " & ex.Message, ex)
        End Try
    End Function

    Public Async Function EliminarNormaAsync() As Task(Of Boolean)
        Try
            Dim db As New DatabaseMySQL()
            Dim query = $"UPDATE {App.DatabaseName}tbl_normas SET active = 0 WHERE id = {Id}"

            Dim result = Await Task.Run(Function() db.ExecuteNonQuery())
            Return result > 0
        Catch ex As Exception
            Throw New Exception("Error al eliminar norma: " & ex.Message, ex)
        End Try
    End Function

#End Region

#Region "Métodos auxiliares"
    Private Sub NotifyPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub

    Public Function ValidarNorma() As (Boolean, String)
        If String.IsNullOrEmpty(Clase) Then
            Return (False, "La clase es requerida")
        End If

        If String.IsNullOrEmpty(Tension) Then
            Return (False, "La tensión es requerida")
        End If

        Return (True, "")
    End Function

    Public Function ObtenerColorPorClase() As Color
        Select Case Clase
            Case "00" : Return Color.Beige
            Case "0" : Return Color.Red
            Case "1" : Return Color.White
            Case "2" : Return Color.Yellow
            Case "3" : Return Color.Green
            Case "4" : Return Color.Orange
            Case Else : Return Color.Blue
        End Select
    End Function

    Public Function ObtenerNombreColorPorClase() As String
        Select Case Clase
            Case "00" : Return "BEIGE"
            Case "0" : Return "ROJO"
            Case "1" : Return "BLANCO"
            Case "2" : Return "AMARILLO"
            Case "3" : Return "VERDE"
            Case "4" : Return "NARANJA"
            Case Else : Return "AZUL"
        End Select
    End Function

#End Region

End Class