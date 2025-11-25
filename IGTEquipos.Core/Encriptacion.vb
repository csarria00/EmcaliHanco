Imports System.Net
Imports System.Security.Cryptography

Public Class Encriptacion
    Dim ue As New System.Text.UTF8Encoding
    Dim sec As New RSACryptoServiceProvider
    Dim byteString(), byteCifrar(), byteDescifrar() As Byte

    Public Function Cifrar(password As String) As String
        Dim strEncript As String = ""

        If password <> "" Then
            byteString = ue.GetBytes(password)
            byteCifrar = sec.Encrypt(byteString, False)
            strEncript = Convert.ToBase64String(byteString)
        End If

        Return strEncript
    End Function

    Public Function Descifrar(value As String) As String
        Dim strDesencript As String = ""

        If value <> "" Then
            byteDescifrar = sec.Decrypt(Convert.FromBase64String(value), False)
            strDesencript = ue.GetString(byteDescifrar)
        End If

        Return strDesencript
    End Function

End Class
