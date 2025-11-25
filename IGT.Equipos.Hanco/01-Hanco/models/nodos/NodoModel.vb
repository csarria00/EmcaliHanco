
Imports IGT.Equipos.Core

Public Class NodoModel
    Inherits Model


    Public Enum Posicion
        Uno = 0
        Dos
        Tres
        Cuatro
        Cinco
        Seis
        Siete
        Ocho
    End Enum


    Public isOn As Boolean
    'Utilizar isBusy para la asignación de los epp
    Public hasEpp As Boolean
    Public isBusy As Boolean
    Public isLeakageCurrent As Boolean
    Public isLeakageCurrentMaximum As Boolean
    Public isOverCurrent As Boolean
    Public isOverCurrentMaximum As Boolean
    Public corriente As CorrienteModel
    Public tension As TensionModel
    Public temperatura As TemperaturaModel
    Public humedad As HumedadModel


    Public ensayoGuantes As Object 'EPP.Guantes.EnsayoPruebaModel
    Public ensayoMantas As Object 'EPP.Mantas.EnsayoPruebaModel
    Public ensayoBotas As Object 'EPP.Botas.EnsayoPruebaModel
    Public ensayoCobertores As Object 'EPP.Cobertores.EnsayoPruebaModel

    'Public ensayo As EnsayoModel
    'Public misEnsayos As List(Of EnsayoModel)

    Sub New()
        Me.isOn = False
        Me.isLeakageCurrent = False
        Me.isLeakageCurrentMaximum = False
        Me.isOverCurrent = False
        Me.isOverCurrentMaximum = False
        Me.corriente = New CorrienteModel()
        Me.tension = New TensionModel()
        Me.temperatura = New TemperaturaModel()
        Me.humedad = New HumedadModel()

        Me.ensayoGuantes = New Object 'EPP.Guantes.EnsayoPruebaModel
        Me.ensayoMantas = New Object 'EPP.Mantas.EnsayoPruebaModel
        Me.ensayoBotas = New Object 'EPP.Botas.EnsayoPruebaModel
        Me.ensayoCobertores = New Object 'EPP.Cobertores.EnsayoPruebaModel
        'Me.ensayo = New EnsayoModel()
        'misEnsayos = New List(Of EnsayoModel)
    End Sub



    Public Overrides Sub Reset()
        Me.isOn = False
        Me.isLeakageCurrent = False
        Me.isLeakageCurrentMaximum = False
        'Me.isOverCurrent = False

        Me.corriente.Reset()
        Me.tension.Reset()
        Me.temperatura.Reset()
        Me.humedad.Reset()
        'Me.ensayoGuantes.Reset()

        'Me.ensayo = New EnsayoModel()
    End Sub


    Public Sub Reset2()
        Me.isLeakageCurrent = False
        Me.isLeakageCurrentMaximum = False
        Me.isOverCurrent = False

        Me.corriente.Reset()
        Me.tension.Reset()
        Me.temperatura.Reset()
        Me.humedad.Reset()
    End Sub


    Public Sub Copy(nodo As NodoModel)
        Me.isOn = nodo.isOn
        'Utilizar isBusy para la asignación de los epp
        Me.isBusy = nodo.isBusy
        Me.isLeakageCurrent = nodo.isLeakageCurrent
        Me.isOverCurrent = nodo.isOverCurrent
        Me.corriente = nodo.corriente
        Me.tension = nodo.tension
        Me.temperatura = nodo.temperatura
        Me.humedad = nodo.humedad

        'Me.ensayo = nodo.ensayo
        'Me.misEnsayos = nodo.misEnsayos
    End Sub


    Public Overrides Function Descripcion() As String
        Dim str As String = ""

        str += "Nodo " + Me.id.ToString() + vbNewLine
        str += "=========================================================="
        str += vbNewLine
        str += "Sobrecorriente " + Me.isOverCurrent.ToString() + vbNewLine
        str += "Falla " + Me.isLeakageCurrent.ToString() + vbNewLine
        str += Me.corriente.Descripcion()
        'str += Me.tension.GetDescription()
        'str += Me.temperatura.GetDescription()
        'str += Me.humedad.GetDescription()
        str += vbNewLine

        Return str
    End Function


End Class
