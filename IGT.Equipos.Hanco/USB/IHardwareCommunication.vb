Public Interface IHardwareCommunication
    ReadOnly Property IsConnected As Boolean
    Function Connect() As Boolean
    Function Disconnect() As Boolean
    Function Write(buffer() As Byte) As Boolean
    Function Read() As Byte()
    Function CanRead() As Boolean
    Function GetNumDevices() As Integer
    Sub SetTimeouts(readTimeout As Integer, writeTimeout As Integer)
End Interface