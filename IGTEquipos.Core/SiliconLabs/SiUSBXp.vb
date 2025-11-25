''' <summary>
''' Información de la librería SiUSBXp.dll
''' </summary>
''' <remarks>Fabricante SiLabs</remarks>
Public Module SiUSBXp

    'Masks for the serial number and description
    Public Const SI_RETURN_SERIAL_NUMBER = &H0
    Public Const SI_RETURN_DESCRIPTION = &H1
    'Masks for return values from the device
    Public Const SI_SUCCESS = &H0
    Public Const SI_DEVICE_NOT_FOUND = &HFF
    Public Const SI_INVALID_PARAMETER = &H6
    Public Const SI_INVALID_HANDLE = &H1
    Public Const SI_READ_ERROR = &H2
    Public Const SI_RX_QUEUE_NOT_READY = &H3
    Public Const SI_WRITE_ERROR = &H4
    Public Const SI_RESET_ERROR = &H5
    Public Const SI_INVALID_BUFFER = &H6
    Public Const SI_INVALID_REQUEST_LENGTH = &H7
    Public Const SI_DEVICE_IO_FAILED = &H8
    Public Const SI_INVALID_BAUDRATE = &H9
    Public Const SI_FUNCTION_NOT_SUPPORTED = &HA
    Public Const SI_GLOBAL_DATA_ERROR = &HB
    Public Const SI_SYSTEM_ERROR_CODE = &HC
    Public Const SI_READ_TIMED_OUT = &HD
    Public Const SI_WRITE_TIMED_OUT = &HE
    Public Const SI_IO_PENDING = &HF
    Public Const SI_QUEUE_NO_OVERRUN = &H0
    Public Const SI_QUEUE_OVERRUN = &H1
    Public Const SI_QUEUE_READY = &H2
    Public Const SI_MAX_DEVICE_STRLEN = 256
    Public Const SI_MAX_READ_SIZE = 64
    Public Const SI_MAX_WRITE_SIZE = 64
    Public Const INVALID_HANDLE_VALUE = &H1
    Public Const MAX_PACKET_SIZE = &H40
    Public Const MAX_WRITE_PKTS = &H8
    Public Const FT_READ_MSG = &H0
    Public Const FT_WRITE_MSG = &H1
    Public Const FT_READ_ACK = &H2
    Public Const FT_MSG_SIZE = &H3


    Public Declare Function SI_GetNumDevices Lib "SiUSBXp.dll" (ByRef lpwdNumDevices As Integer) As Integer
    Public Declare Function SI_GetProductString Lib "SiUSBXp.dll" (ByVal dwDeviceNum As Integer, ByRef lpvDeviceString As Byte, ByVal dwFlags As Integer) As Integer
    Public Declare Function SI_Open Lib "SiUSBXp.dll" (ByVal dwDevice As UInt32, ByRef cyHandle As UInt32) As Integer
    Public Declare Function SI_Close Lib "SiUSBXp.dll" (ByVal cyHandle As UInt32) As Integer
    Public Declare Function SI_Read Lib "SiUSBXp.dll" (ByVal cyHandle As UInt32, ByRef lpBuffer As Byte, ByVal dwBytesToRead As Integer, ByRef lpdwBytesReturned As Integer, ByVal lpOverlapped As Integer) As Integer
    Public Declare Function SI_Write Lib "SiUSBXp.dll" (ByVal cyHandle As UInt32, ByRef lpBuffer As Byte, ByVal dwBytesToWrite As Integer, ByRef lpdwBytesWritten As Integer, ByVal lpOverlapped As Integer) As Integer
    Public Declare Function SI_SetTimeouts Lib "SiUSBXp.dll" (ByVal dwReadTimeout As Integer, ByVal dwWriteTimeout As Integer) As Integer
    Public Declare Function SI_GetTimeouts Lib "SiUSBXp.dll" (ByRef lpdwReadTimeout As Integer, ByRef lpdwWriteTimeout As Integer) As Integer
    Public Declare Function SI_CheckRXQueue Lib "SiUSBXp.dll" (ByVal cyHandle As UInt32, ByRef lpdwNumBytesInQueue As UInt32, ByRef lpdwQueueStatus As UInt32) As Integer
    Public Declare Function SI_FlushBuffers Lib "SiUSBXp.dll" (ByVal cyHandle As UInt32, ByRef wpBuffer As Byte, ByRef rpBuffer As Byte) As Integer


    Public Status As Integer
    Public hUSBDevice As UInt32
    Public TempString As String
    Public Const TX_BUFFER_SIZE = 8
    Public Const RX_BUFFER_SIZE = 8

    Private BytesSucceed As UInt32
    Private BytesWriteRequest As UInt32
    Private BytesReadRequest As UInt32
    Private NumBytesInQueue As UInt32

    Public IsOpen As Boolean = False
    Public Message As String = Nothing

    Public Function ConvertToVBString(ByVal Str)
        Dim NewString As String = ""
        Dim i As Integer

        'for the received string array, loop until we get
        'a 0 char, or until the max length has been obtained
        'then add the ascii char value to a vb string
        i = 0
        Do While (i < SI_MAX_DEVICE_STRLEN) And (Str(i) <> 0)
            NewString = NewString + Chr(Str(i))
            i = i + 1
        Loop
        ConvertToVBString = NewString
    End Function

    Public ReadOnly Property NumDevices As Integer
        Get
            Dim DevNum As Integer = 0
            SiUSBXp.Status = SiUSBXp.SI_GetNumDevices(DevNum)
            SiUSBXp.SearchResponse()
            Return DevNum
        End Get
    End Property

    Public Function DLLExist(path As String) As Boolean
        SiUSBXp.ResetMessage()

        'Si se encuentra el archivo SiUSBXp.dll
        If IO.File.Exists(path) = False Then
            Const STR_USB_LIB_NOT_FOUND = "no se puede encontrar el archivo " & Chr(34) & "SiUSBXp.dll" & Chr(34) & "en la ruta "
            SiUSBXp.Message = "No se puede establecer comunicación con el equipo " + vbNewLine + "porque " + STR_USB_LIB_NOT_FOUND + vbNewLine + path
            Return False
        Else
            Return True
        End If
    End Function

    Public Function Connect() As Boolean
        Dim DevNum As Integer = 0
        SiUSBXp.ResetMessage()

        SiUSBXp.Status = SiUSBXp.SI_GetNumDevices(DevNum)
        SiUSBXp.SearchResponse()

        If SiUSBXp.Status = SiUSBXp.SI_SUCCESS Then
            SiUSBXp.Status = SiUSBXp.SI_SetTimeouts(3000, 3000)
            SiUSBXp.SearchResponse()

            If SiUSBXp.Status = SiUSBXp.SI_SUCCESS Then
                SiUSBXp.Status = SiUSBXp.SI_Open(Convert.ToUInt32(0), hUSBDevice)
                SiUSBXp.SearchResponse()

                If SiUSBXp.Status = SiUSBXp.SI_SUCCESS Then
                    SiUSBXp.IsOpen = True
                    Return True
                End If
            End If
        End If

        Return False
    End Function

    Public Function Disconect() As Boolean
        SiUSBXp.Status = SiUSBXp.SI_Close(hUSBDevice)
        SiUSBXp.SearchResponse()

        If SiUSBXp.Status = SiUSBXp.SI_SUCCESS Then
            SiUSBXp.IsOpen = False
            Return True
        End If

        Return False
    End Function

    Public Function Write(buffer() As Byte) As Boolean
        SiUSBXp.BytesSucceed = 0
        SiUSBXp.BytesWriteRequest = buffer.Length

        SiUSBXp.Status = SiUSBXp.SI_Write(hUSBDevice, buffer(0), SiUSBXp.BytesWriteRequest, SiUSBXp.BytesSucceed, 0)
        If SiUSBXp.BytesSucceed <> SiUSBXp.BytesWriteRequest Then Return False

        Select Case SiUSBXp.Status
            Case SI_SUCCESS
                SiUSBXp.Message = "SI_SUCCESS"
                Return True

            Case SI_WRITE_ERROR
                SiUSBXp.Message = "SI_WRITE_ERROR"

            Case SI_INVALID_REQUEST_LENGTH
                SiUSBXp.Message = "SI_INVALID_REQUEST_LENGTH"

            Case SI_INVALID_PARAMETER
                SiUSBXp.Message = "SI_INVALID_PARAMETER"

            Case SI_INVALID_HANDLE
                SiUSBXp.Message = "SI_INVALID_HANDLE"

            Case SI_WRITE_TIMED_OUT
                SiUSBXp.Message = "SI_WRITE_TIMED_OUT"

            Case SI_IO_PENDING
                SiUSBXp.Message = "SI_IO_PENDING"

            Case SI_SYSTEM_ERROR_CODE
                SiUSBXp.Message = "SI_SYSTEM_ERROR_CODE"

            Case SI_DEVICE_IO_FAILED
                SiUSBXp.Message = "SI_DEVICE_IO_FAILED"
        End Select

        Return False
    End Function

    Public wtext As String
    Private NumBytesInQueueOffset As Integer = 0

    Public Function CanRead() As Boolean
        'SiUSBXp.BytesSucceed = 0
        'SiUSBXp.Status = SiUSBXp.SI_CheckRXQueue(hUSBDevice, SiUSBXp.NumBytesInQueue, SiUSBXp.BytesSucceed)
        'SiUSBXp.SearchResponse()
        'Return If(SiUSBXp.NumBytesInQueue = 0, False, True)

        SiUSBXp.BytesSucceed = 0
        Dim result = SiUSBXp.SI_CheckRXQueue(hUSBDevice, SiUSBXp.NumBytesInQueue, SiUSBXp.BytesSucceed)
        If SiUSBXp.NumBytesInQueue = 0 Then Return False

        Return True
    End Function

    Public Function Read() As Byte()
        Dim RxBuffer(SiUSBXp.RX_BUFFER_SIZE - 1) As Byte

        SiUSBXp.BytesSucceed = 0
        SiUSBXp.BytesReadRequest = SiUSBXp.RX_BUFFER_SIZE
        SiUSBXp.Status = SiUSBXp.SI_Read(hUSBDevice, RxBuffer(0), SiUSBXp.BytesReadRequest, SiUSBXp.BytesSucceed, 0)
        SiUSBXp.SearchResponse()
        Return RxBuffer
    End Function

    Public Function FlushBuffers() As Boolean
        Try
            Dim TxBuffer(SiUSBXp.TX_BUFFER_SIZE - 1) As Byte
            Dim RxBuffer(SiUSBXp.RX_BUFFER_SIZE - 1) As Byte

            ' Llenar buffers con valores por defecto
            For i As Integer = 0 To TxBuffer.Length - 1
                TxBuffer(i) = &H0
            Next

            For i As Integer = 0 To RxBuffer.Length - 1
                RxBuffer(i) = &H0
            Next

            SiUSBXp.Status = SiUSBXp.SI_FlushBuffers(hUSBDevice, TxBuffer(0), RxBuffer(0))

            Return (SiUSBXp.Status = SI_SUCCESS)

        Catch ex As Exception
            Debug.WriteLine($"Error en FlushBuffers: {ex.Message}")
            Return False
        End Try
    End Function


    Private Sub ResetMessage()
        SiUSBXp.Message = Nothing
    End Sub

    Private Sub SearchResponse()
        If SiUSBXp.BytesSucceed <> SiUSBXp.BytesWriteRequest Then
            SiUSBXp.Message = "SI_BYTES_WRITE_REQUEST"
            return
        End If

        Select Case SiUSBXp.Status
            Case SI_SUCCESS
                SiUSBXp.Message = "SI_SUCCESS"
            Case SI_DEVICE_NOT_FOUND
                SiUSBXp.Message = "SI_DEVICE_NOT_FOUND"
            Case SI_INVALID_HANDLE
                SiUSBXp.Message = "SI_INVALID_HANDLE"
            Case SI_INVALID_PARAMETER
                SiUSBXp.Message = "SI_INVALID_PARAMETER"
            Case SI_GLOBAL_DATA_ERROR
                SiUSBXp.Message = "SI_GLOBAL_DATA_ERROR"
            Case SI_WRITE_ERROR
                SiUSBXp.Message = "SI_WRITE_ERROR"
            Case SI_INVALID_REQUEST_LENGTH
                SiUSBXp.Message = "SI_INVALID_REQUEST_LENGTH"
            Case SI_WRITE_TIMED_OUT
                SiUSBXp.Message = "SI_WRITE_TIMED_OUT"
            Case SI_IO_PENDING
                SiUSBXp.Message = "SI_IO_PENDING"
            Case SI_SYSTEM_ERROR_CODE
                SiUSBXp.Message = "SI_SYSTEM_ERROR_CODE"
            Case SI_DEVICE_IO_FAILED
                SiUSBXp.Message = "SI_DEVICE_IO_FAILED"
            Case SI_READ_ERROR
                SiUSBXp.Message = "SI_READ_ERROR"
            Case SI_READ_TIMED_OUT
                SiUSBXp.Message = "SI_READ_TIMED_OUT"
            Case SI_INVALID_BUFFER
                SiUSBXp.Message = "SI_INVALID_BUFFER"
            Case SI_INVALID_BAUDRATE
                SiUSBXp.Message = "SI_INVALID_BAUDRATE"
            Case SI_FUNCTION_NOT_SUPPORTED
                SiUSBXp.Message = "SI_FUNCTION_NOT_SUPPORTED"
            Case Else
                SiUSBXp.Message = $"Código de error desconocido: {SiUSBXp.Status}"
        End Select



        'Select Case SiUSBXp.Status
        '    Case SI_SUCCESS
        '        SiUSBXp.Message = "SI_SUCCESS"

        '        'OnConection
        '    Case SI_DEVICE_NOT_FOUND
        '        SiUSBXp.Message = "SI_DEVICE_NOT_FOUND"
        '    Case SI_INVALID_HANDLE
        '        SiUSBXp.Message = "SI_INVALID_HANDLE"
        '    Case SI_INVALID_PARAMETER
        '        SiUSBXp.Message = "SI_INVALID_PARAMETER"
        '    Case SI_GLOBAL_DATA_ERROR
        '        SiUSBXp.Message = "SI_GLOBAL_DATA_ERROR"


        '        'OnDisconection
        '    Case SI_INVALID_HANDLE
        '        SiUSBXp.Message = "SI_INVALID_HANDLE"
        '    Case SI_SYSTEM_ERROR_CODE
        '        SiUSBXp.Message = "SI_SYSTEM_ERROR_CODE"
        '    Case SI_GLOBAL_DATA_ERROR


        '        'OnWrite
        '    Case SI_WRITE_ERROR
        '        SiUSBXp.Message = "SI_WRITE_ERROR"
        '    Case SI_INVALID_REQUEST_LENGTH
        '        SiUSBXp.Message = "SI_INVALID_REQUEST_LENGTH"
        '    Case SI_INVALID_PARAMETER
        '        SiUSBXp.Message = "SI_INVALID_PARAMETER"
        '    Case SI_INVALID_HANDLE
        '        SiUSBXp.Message = "SI_INVALID_HANDLE"
        '    Case SI_WRITE_TIMED_OUT
        '        SiUSBXp.Message = "SI_WRITE_TIMED_OUT"
        '    Case SI_IO_PENDING
        '        SiUSBXp.Message = "SI_IO_PENDING"
        '    Case SI_SYSTEM_ERROR_CODE
        '        SiUSBXp.Message = "SI_SYSTEM_ERROR_CODE"
        '    Case SI_DEVICE_IO_FAILED
        '        SiUSBXp.Message = "SI_DEVICE_IO_FAILED"


        '        'OnRead
        '    Case SI_READ_ERROR
        '        SiUSBXp.Message = "SI_READ_ERROR"
        '    Case SI_INVALID_PARAMETER
        '        SiUSBXp.Message = "SI_INVALID_PARAMETER"
        '    Case SI_INVALID_HANDLE
        '        SiUSBXp.Message = "SI_INVALID_HANDLE"
        '    Case SI_READ_TIMED_OUT
        '        'SiUSBXp.rdtcount = SiUSBXp.rdtcount + 1
        '        SiUSBXp.Message = "SI_READ_TIMED_OUT"
        '    Case SI_IO_PENDING
        '        SiUSBXp.Message = "SI_IO_PENDING"
        '    Case SI_SYSTEM_ERROR_CODE
        '        SiUSBXp.Message = "SI_SYSTEM_ERROR_CODE"
        '    Case SI_INVALID_REQUEST_LENGTH
        '        SiUSBXp.Message = "SI_INVALID_REQUEST_LENGTH"
        '    Case SI_DEVICE_IO_FAILED
        '        SiUSBXp.Message = "SI_DEVICE_IO_FAILED"


        '        'Default
        '    Case Else
        '        SiUSBXp.Message = "SI_DEFAULT"

        'End Select
    End Sub


End Module
