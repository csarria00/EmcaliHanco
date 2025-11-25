Imports System.Threading
Imports IGT.Equipos.Core

Public Class RealHardwareCommunication
    Implements IHardwareCommunication
    Implements IDisposable

    ' Campos privados
    Private _isConnected As Boolean = False
    Private _readTimeout As Integer = 3000
    Private _writeTimeout As Integer = 3000
    Private _disposedValue As Boolean = False
    Private ReadOnly _syncLock As New Object()

    ' Eventos
    Public Event ConnectionStatusChanged As EventHandler(Of ConnectionStatusEventArgs)
    Public Event DataReceived As EventHandler(Of DataReceivedEventArgs)
    Public Event ErrorOccurred As EventHandler(Of ErrorEventArgs)

#Region "Propiedades Públicas"

    Public ReadOnly Property IsConnected As Boolean Implements IHardwareCommunication.IsConnected
        Get
            SyncLock _syncLock
                Return _isConnected AndAlso SiUSBXp.IsOpen
            End SyncLock
        End Get
    End Property

    Public Property ReadTimeout As Integer
        Get
            Return _readTimeout
        End Get
        Set(value As Integer)
            _readTimeout = Math.Max(100, value)
            If IsConnected Then
                SetTimeouts(_readTimeout, _writeTimeout)
            End If
        End Set
    End Property

    Public Property WriteTimeout As Integer
        Get
            Return _writeTimeout
        End Get
        Set(value As Integer)
            _writeTimeout = Math.Max(100, value)
            If IsConnected Then
                SetTimeouts(_readTimeout, _writeTimeout)
            End If
        End Set
    End Property

    Public ReadOnly Property BytesAvailable As Integer
        Get
            If Not IsConnected Then Return 0

            SyncLock _syncLock
                Try
                    If SiUSBXp.CanRead() Then
                        Dim numBytes As UInt32 = 0
                        Dim queueStatus As UInt32 = 0
                        Dim status = SiUSBXp.SI_CheckRXQueue(SiUSBXp.hUSBDevice, numBytes, queueStatus)
                        If status = SiUSBXp.SI_SUCCESS Then
                            Return CInt(numBytes)
                        End If
                    End If
                Catch ex As Exception
                    ' Silenciar errores en la consulta
                End Try
                Return 0
            End SyncLock
        End Get
    End Property

#End Region

#Region "Constructor y Destructor"

    Public Sub New()
        ' Inicializar con timeouts por defecto
        _readTimeout = 3000
        _writeTimeout = 3000
    End Sub

    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not _disposedValue Then
            If disposing Then
                ' Liberar recursos administrados
                If _isConnected Then
                    Disconnect()
                End If
            End If
            _disposedValue = True
        End If
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub

#End Region

#Region "Métodos Principales de IHardwareCommunication"

    Public Function Connect() As Boolean Implements IHardwareCommunication.Connect
        SyncLock _syncLock
            If _isConnected Then Return True

            Try
                ' Verificar que la DLL existe
                Dim path As String = $"{Routes.Instance.Folder.Main}\SiUSBXp.dll"
                If Not SiUSBXp.DLLExist(path) Then
                    RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"No se encuentra la librería SiUSBXp.dll en: {path}"))
                    Return False
                End If

                ' Verificar que hay dispositivos disponibles
                Dim deviceCount As Integer = GetNumDevices()
                If deviceCount = 0 Then
                    RaiseEvent ErrorOccurred(Me, New ErrorEventArgs("No se encontraron dispositivos USB conectados"))
                    Return False
                End If

                ' Configurar timeouts
                SiUSBXp.Status = SiUSBXp.SI_SetTimeouts(_readTimeout, _writeTimeout)
                If SiUSBXp.Status <> SiUSBXp.SI_SUCCESS Then
                    RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Error configurando timeouts: {SiUSBXp.Message}"))
                    Return False
                End If

                ' Intentar conexión
                If SiUSBXp.Connect() Then
                    _isConnected = True
                    RaiseEvent ConnectionStatusChanged(Me, New ConnectionStatusEventArgs(True, "Conexión exitosa"))
                    Return True
                Else
                    RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Error en conexión: {SiUSBXp.Message}"))
                    Return False
                End If

            Catch ex As Exception
                _isConnected = False
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Excepción en Connect: {ex.Message}"))
                Return False
            End Try
        End SyncLock
    End Function

    Public Function Disconnect() As Boolean Implements IHardwareCommunication.Disconnect
        SyncLock _syncLock
            If Not _isConnected Then Return True

            Try
                If SiUSBXp.Disconect() Then
                    _isConnected = False
                    RaiseEvent ConnectionStatusChanged(Me, New ConnectionStatusEventArgs(False, "Desconexión exitosa"))
                    Return True
                Else
                    RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Error en desconexión: {SiUSBXp.Message}"))
                    Return False
                End If
            Catch ex As Exception
                _isConnected = False
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Excepción en Disconnect: {ex.Message}"))
                Return False
            End Try
        End SyncLock
    End Function

    Public Function Write(buffer() As Byte) As Boolean Implements IHardwareCommunication.Write
        SyncLock _syncLock
            If Not _isConnected Then
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs("No hay conexión establecida"))
                Return False
            End If

            If buffer Is Nothing OrElse buffer.Length = 0 Then
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs("Buffer de escritura vacío"))
                Return False
            End If

            Try
                ' Limpiar buffers antes de escribir
                FlushBuffers()

                ' Realizar escritura
                If SiUSBXp.Write(buffer) Then
                    ' Éxito en la escritura
                    Return True
                Else
                    RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Error en escritura: {SiUSBXp.Message}"))
                    Return False
                End If

            Catch ex As Exception
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Excepción en Write: {ex.Message}"))
                Return False
            End Try
        End SyncLock
    End Function

    Public Function Read() As Byte() Implements IHardwareCommunication.Read
        SyncLock _syncLock
            If Not _isConnected Then
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs("No hay conexión establecida"))
                Return New Byte() {}
            End If

            Try
                ' Verificar si hay datos disponibles
                If Not SiUSBXp.CanRead() Then
                    Return New Byte() {}
                End If

                ' Leer datos
                Dim data = SiUSBXp.Read()

                If data IsNot Nothing AndAlso data.Length > 0 Then
                    ' Disparar evento de datos recibidos
                    RaiseEvent DataReceived(Me, New DataReceivedEventArgs(data))
                    Return data
                Else
                    Return New Byte() {}
                End If

            Catch ex As Exception
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Excepción en Read: {ex.Message}"))
                Return New Byte() {}
            End Try
        End SyncLock
    End Function

    Public Function CanRead() As Boolean Implements IHardwareCommunication.CanRead
        SyncLock _syncLock
            If Not _isConnected Then Return False

            Try
                Return SiUSBXp.CanRead()
            Catch ex As Exception
                Return False
            End Try
        End SyncLock
    End Function

    Public Function GetNumDevices() As Integer Implements IHardwareCommunication.GetNumDevices
        SyncLock _syncLock
            Try
                Return SiUSBXp.NumDevices
            Catch ex As Exception
                Return 0
            End Try
        End SyncLock
    End Function

    Public Sub SetTimeouts(readTimeout As Integer, writeTimeout As Integer) Implements IHardwareCommunication.SetTimeouts
        SyncLock _syncLock
            _readTimeout = readTimeout
            _writeTimeout = writeTimeout

            If _isConnected Then
                SiUSBXp.Status = SiUSBXp.SI_SetTimeouts(_readTimeout, _writeTimeout)
                If SiUSBXp.Status <> SiUSBXp.SI_SUCCESS Then
                    RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Error configurando timeouts: {SiUSBXp.Message}"))
                End If
            End If
        End SyncLock
    End Sub

#End Region

#Region "Métodos Adicionales Específicos"

    Public Function FlushBuffers() As Boolean
        SyncLock _syncLock
            If Not _isConnected Then Return False

            Try
                Return SiUSBXp.FlushBuffers()
            Catch ex As Exception
                RaiseEvent ErrorOccurred(Me, New ErrorEventArgs($"Error flushing buffers: {ex.Message}"))
                Return False
            End Try
        End SyncLock
    End Function

    Public Function GetDeviceInfo(deviceIndex As Integer) As DeviceInfo
        SyncLock _syncLock
            Try
                Dim info As New DeviceInfo()

                ' Obtener descripción del dispositivo
                Dim descBuffer(SiUSBXp.SI_MAX_DEVICE_STRLEN - 1) As Byte
                SiUSBXp.Status = SiUSBXp.SI_GetProductString(deviceIndex, descBuffer(0), SiUSBXp.SI_RETURN_DESCRIPTION)
                If SiUSBXp.Status = SiUSBXp.SI_SUCCESS Then
                    info.Description = SiUSBXp.ConvertToVBString(descBuffer)
                End If

                ' Obtener número de serie
                Dim serialBuffer(SiUSBXp.SI_MAX_DEVICE_STRLEN - 1) As Byte
                SiUSBXp.Status = SiUSBXp.SI_GetProductString(deviceIndex, serialBuffer(0), SiUSBXp.SI_RETURN_SERIAL_NUMBER)
                If SiUSBXp.Status = SiUSBXp.SI_SUCCESS Then
                    info.SerialNumber = SiUSBXp.ConvertToVBString(serialBuffer)
                End If

                info.DeviceIndex = deviceIndex
                info.IsValid = True

                Return info

            Catch ex As Exception
                Return New DeviceInfo() With {.IsValid = False, .Error = ex.Message}
            End Try
        End SyncLock
    End Function

    Public Function GetConnectionStatus() As ConnectionStatus
        SyncLock _syncLock
            Return New ConnectionStatus() With {
                .IsConnected = _isConnected,
                .BytesAvailable = BytesAvailable,
                .ReadTimeout = _readTimeout,
                .WriteTimeout = _writeTimeout,
                .LastError = SiUSBXp.Message
            }
        End SyncLock
    End Function

#End Region

#Region "Métodos de Utilidad"

    Private Function WaitForData(timeoutMs As Integer) As Boolean
        Dim startTime = Environment.TickCount

        While (Environment.TickCount - startTime) < timeoutMs
            If CanRead() Then Return True
            Thread.Sleep(10)
        End While

        Return False
    End Function

    Public Function ReadWithTimeout(Optional timeoutMs As Integer = -1) As Byte()
        If timeoutMs = -1 Then timeoutMs = _readTimeout

        If WaitForData(timeoutMs) Then
            Return Read()
        Else
            RaiseEvent ErrorOccurred(Me, New ErrorEventArgs("Timeout esperando datos"))
            Return New Byte() {}
        End If
    End Function

    Public Function WriteAndRead(buffer() As Byte, Optional readTimeoutMs As Integer = -1) As Byte()
        If Write(buffer) Then
            Return ReadWithTimeout(readTimeoutMs)
        Else
            Return New Byte() {}
        End If
    End Function

#End Region

End Class

#Region "Clases de Eventos y Datos"

Public Class ConnectionStatusEventArgs
    Inherits EventArgs

    Public Property IsConnected As Boolean
    Public Property Message As String
    Public Property Timestamp As DateTime

    Public Sub New(isConnected As Boolean, message As String)
        Me.IsConnected = isConnected
        Me.Message = message
        Me.Timestamp = DateTime.Now
    End Sub
End Class

Public Class DataReceivedEventArgs
    Inherits EventArgs

    Public Property Data As Byte()
    Public Property Timestamp As DateTime
    Public Property Length As Integer

    Public Sub New(data As Byte())
        Me.Data = data
        Me.Timestamp = DateTime.Now
        Me.Length = If(data IsNot Nothing, data.Length, 0)
    End Sub
End Class

Public Class ErrorEventArgs
    Inherits EventArgs

    Public Property ErrorMessage As String
    Public Property Timestamp As DateTime
    Public Property Severity As ErrorSeverity

    Public Sub New(message As String, Optional severity As ErrorSeverity = ErrorSeverity.Error)
        Me.ErrorMessage = message
        Me.Timestamp = DateTime.Now
        Me.Severity = severity
    End Sub
End Class

Public Class DeviceInfo
    Public Property DeviceIndex As Integer
    Public Property Description As String
    Public Property SerialNumber As String
    Public Property IsValid As Boolean
    Public Property [Error] As String

    Public Sub New()
        Description = "N/A"
        SerialNumber = "N/A"
        IsValid = False
        [Error] = ""
    End Sub
End Class

Public Class ConnectionStatus
    Public Property IsConnected As Boolean
    Public Property BytesAvailable As Integer
    Public Property ReadTimeout As Integer
    Public Property WriteTimeout As Integer
    Public Property LastError As String

    Public Sub New()
        IsConnected = False
        BytesAvailable = 0
        ReadTimeout = 3000
        WriteTimeout = 3000
        LastError = ""
    End Sub
End Class

Public Enum ErrorSeverity
    Information
    Warning
    [Error]
    Critical
End Enum

#End Region