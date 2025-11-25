Imports IGT.Equipos.Core

Public Class ModuloModel
    Inherits Model

    Public Enum Selector
        None = -1
        [Error] = -2
        Trama = -3
        Guantes = 0
        Mangas = 1
        Mantas = 1
        Botas = 2
        Cobertores = 3
    End Enum

    Public isSelected As Boolean
    Public selectedIndex As Selector
    Public minimum As Single
    Public maximum As Single
    Public Const MIN_VALUE As Single = 0.0
    Public Const MAX_VALUE As Single = 50.0
    Public nodos As List(Of NodoModel)

    Public nodosEnSobreCorriente As List(Of Boolean)

    Sub New()
        Me.isSelected = False
        Me.selectedIndex = Selector.Guantes

        Me.minimum = ModuloModel.MAX_VALUE
        Me.maximum = ModuloModel.MIN_VALUE

        Me.nodos = New List(Of NodoModel)
        Me.nodosEnSobreCorriente = New List(Of Boolean)
    End Sub


    Sub New(nodoCount As Integer)
        Me.isSelected = False
        Me.selectedIndex = Selector.Guantes

        Me.minimum = ModuloModel.MAX_VALUE
        Me.maximum = ModuloModel.MIN_VALUE

        Me.nodos = New List(Of NodoModel)
        Me.nodosEnSobreCorriente = New List(Of Boolean)
        For i = 1 To nodoCount
            Dim nodo As New NodoModel()
            nodo.name = $"Nodo {i}"
            Me.nodos.Add(nodo)
            Me.nodosEnSobreCorriente.Add(False)
        Next
    End Sub

    Public Overrides Sub Reset()
        Me.isSelected = False
        Me.selectedIndex = Selector.Guantes

        Me.minimum = MAX_VALUE
        Me.maximum = MIN_VALUE

        For i = 0 To Me.nodos.Count - 1
            Me.nodos(i).Reset()
        Next
    End Sub


    Public Function busyNodos() As Boolean
        Dim flag = False

        For i = 0 To nodos.Count - 1
            If nodos(i).isBusy = True Then
                flag = True
                Exit For
            End If
        Next

        Return flag
    End Function


    Public Function overCurrentNodos() As Boolean
        Dim flag As Integer = 0

        For i = 0 To nodos.Count - 1
            If nodos(i).isBusy = True Then
                If nodosEnSobreCorriente(i) = True Then
                    nodos(i).isBusy = False
                    flag += 1
                End If
            End If
        Next

        Return If(flag = nodos.Count, True, False)
    End Function


    Public Function overCurrentEmptyNodos() As Boolean
        Dim flag As Integer = 0

        For i = 0 To nodos.Count - 1
            If nodos(i).isBusy = False Then
                flag += 1
            End If
        Next

        Return If(flag = nodos.Count, True, False)
    End Function


    Public Sub ClearNodes()
        For i = 0 To nodos.Count - 1
            For j = i To nodos.Count - 1
                Dim m = nodos(i)
                Dim n = nodos(j)

                If m.ensayoGuantes.uniqueid = n.ensayoGuantes.uniqueid Then
                    m.isBusy = False
                    m.ensayoGuantes.elementoCodigo = Nothing
                    m.ensayoGuantes.elementoLado = Nothing

                    n.isBusy = False
                    n.ensayoGuantes.elementoCodigo = Nothing
                    n.ensayoGuantes.elementoLado = Nothing
                    Exit For
                End If
            Next
        Next
    End Sub


    Public Overrides Function Descripcion() As String
        Dim str As String = ""

        str += "Modulo " + vbNewLine
        str += "=========================================================="
        str += vbNewLine
        str += "Activo " + Me.name + vbNewLine
        str += "Activo " + Me.isSelected.ToString() + vbNewLine
        For i = 0 To Me.nodos.Count - 1
            str += Me.nodos(i).Descripcion()
        Next
        str += vbNewLine

        Return str
    End Function


End Class
