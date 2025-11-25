Imports System.ComponentModel

Public Interface ISiUSBXp
    ReadOnly Property IsConnected As Boolean

    'Function Connect() As Boolean
    'Function Disconnect() As Boolean
    'Sub Send(buffer As Byte())
    'Sub Finish()
End Interface


Public Interface ISiUSBXpView
    WriteOnly Property IsConnected As Boolean
    WriteOnly Property Status As SiUSBModel.ComStatus
    WriteOnly Property TxBuffer As Byte()
    WriteOnly Property RxBuffer As Byte()

    'Function IComView_WriteLine(control As RichTextBox, message As String, datetime As String, color As Color) As String
End Interface
