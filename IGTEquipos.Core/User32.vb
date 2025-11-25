Imports System.Diagnostics
Imports System.Runtime.InteropServices

Public Module User32
    <DllImport("USER32.DLL")>
    Public Function SetParent(hwc As IntPtr, hwp As IntPtr) As IntPtr
    End Function

    <DllImport("USER32.DLL")>
    Public Function ShowWindow(ByVal handle As IntPtr, ByVal nCmdShow As Integer) As IntPtr
    End Function
End Module
