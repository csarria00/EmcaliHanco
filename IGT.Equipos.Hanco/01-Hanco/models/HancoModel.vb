Imports System.Object
Imports System.Reflection
Imports IGT.Equipos.Core

Public Class HancoModel
    Inherits Model

    Public Const N_SAMPLES_CURRENT As Integer = 10
    Public Const N_SAMPLES_TENSION As Integer = 10
    Public Const N_SAMPLES_SENSORS As Integer = 5
    Public Const N_DECIMALS As Integer = 2

    Public Enum ModoOperacion
        Local = 0
        Remoto
    End Enum

    Private MODULE_COUNT As Integer = 4
    Private SENSOR_COUNT As Integer = 2
    Private NODE_COUNTS() As Integer = {8, 8, 8, 8}

    Public isOn As Boolean
    Public isReady As Boolean
    Public isRunning As Boolean
    Public initialized As Boolean
    Public modo As HancoModel.ModoOperacion
    Public currentModulo As ModuloModel.Selector
    Public modulos As List(Of ModuloModel)
    Public tension As TensionModel
    Public tempo As TempoModel
    Public sensors As List(Of SensorModel)
    Public [event] As EventosModel

    Sub New()
        Me.isOn = True
        Me.isReady = True
        Me.isRunning = False
        Me.modo = ModoOperacion.Local


        Me.modulos = New List(Of ModuloModel)
        For i = 1 To Me.MODULE_COUNT
            Dim n = Me.NODE_COUNTS(i - 1)
            Dim modulo As New ModuloModel(n)

            modulo.id = i
            Me.modulos.Add(modulo)
        Next
        Me.currentModulo = ModuloModel.Selector.Guantes
        Me.modulos(currentModulo).isSelected = True
        Me.modulos(currentModulo).selectedIndex = ModuloModel.Selector.Guantes


        Me.tension = New TensionModel()
        Me.tempo = New TempoModel()


        Me.sensors = New List(Of SensorModel)
        For i = 1 To Me.SENSOR_COUNT
            Dim sensor As New SensorModel()
            Me.sensors.Add(sensor)
        Next


        Me.event = New EventosModel()


        Me.isOn = True
        Me.isReady = True
        Me.isRunning = False
        Me.modo = ModoOperacion.Local
        Me.currentModulo = ModuloModel.Selector.Guantes

        For i = 0 To Me.modulos.Count - 1
            Me.modulos(i).Reset()
        Next
        Me.tension.Reset()
        Me.tempo.Reset()
        Me.event.Reset()
    End Sub


    Public Sub Init()
        Dim model = Me
        For m = 0 To model.modulos.Count - 1
            Dim mIndex = m
            Dim NCOUNT = model.modulos(mIndex).nodos.Count - 1
            Dim SCOUNT = model.sensors.Count - 1
            Dim nodos = model.modulos(mIndex).nodos
            Dim sensors = model.sensors

            model.Reset()
            model.initialized = False
            model.event.parada = EventosModel.ParadaPor.None
            For i = 0 To NCOUNT
                nodos(i).id = (i + 1)
                nodos(i).corriente.samples.Clear()
            Next
            model.tension.samples.Clear()
            For i = 0 To SCOUNT
                sensors(i).temperatura.samples.Clear()
                sensors(i).humedad.samples.Clear()
            Next

            model.event.parada = EventosModel.ParadaPor.None
        Next


        model.modulos(0).isSelected = True
        model.modulos(0).selectedIndex = ModuloModel.Selector.Guantes



        'Try
        '    Dim file = "sensores.dat"
        '    Dim dir = Routes.FolderDatos
        '    Dim path = $"{dir}{file}"

        '    If IO.File.Exists(path) Then
        '        Dim lines = IO.File.ReadAllLines(path)
        '        Dim len = lines.Length - 1
        '        Dim start = lines.Length - 6
        '        If start > 0 Then
        '            For i = start To len
        '                Dim data = lines(i).Replace(".", ",").Split(vbTab)

        '                sensors(0).temperatura.samples.Add(CSng(data(0)))
        '                sensors(0).humedad.samples.Add(CSng(data(1)))
        '                sensors(1).temperatura.samples.Add(CSng(data(2)))
        '                sensors(1).humedad.samples.Add(CSng(data(3)))
        '            Next
        '        End If
        '    Else
        '        App.Toast($"No se encuentra el archivo {file} en la ruta {path}")
        '    End If
        'Catch ex As Exception
        '    App.Toast(ex.Message)
        'End Try

    End Sub

    Public Overrides Sub Reset()
        Dim hanco = Me
        '
        'Corrientes
        '
        For m = 0 To hanco.modulos.Count - 1
            For n = 0 To hanco.modulos(m).nodos.Count - 1
                hanco.modulos(m).nodos(n).corriente.Reset()
            Next
        Next
        '
        'Tensión
        '
        hanco.tension.Reset()
        '
        'Temporizador
        '
        hanco.tempo.Reset()
        '
        'Sensores
        '
        For s = 0 To hanco.sensors.Count - 1
            '
            'Temperatura
            '
            hanco.sensors(s).temperatura.Reset()
            '
            'Humedada
            '
            hanco.sensors(s).humedad.Reset()
        Next
    End Sub

    'Public Overrides Function GetDescription() As String
    '    Dim str As String = ""

    '    str += "HANCO " + vbNewLine
    '    str += "=========================================================="
    '    str += vbNewLine
    '    str += vbTab + "Running: " + vbTab + " => " + Me.isRunning.ToString() + vbNewLine
    '    str += vbTab + "Modo OP: " + vbTab + " => " + [Enum].GetName(GetType(HancoModel.ModoOperacion), Me.modo) + vbNewLine
    '    str += vbTab + "Modulo: " + vbTab + " => " + [Enum].GetName(GetType(ModuloModel.Selector), Me.currentModulo) + vbNewLine
    '    str += vbNewLine
    '    str += vbNewLine



    '    str += "NODOS" + vbNewLine
    '    str += "=========================================================="
    '    str += vbNewLine
    '    For i = 1 To Me.modulos(Me.currentModulo).nodos.Count
    '        Dim n = i - 1
    '        Dim nodo = Me.modulos(Me.currentModulo).nodos(n)

    '        str += vbTab + "Nodo " + i.ToString() + vbNewLine
    '        str += vbTab + vbTab + "Current: " + vbTab + " => " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine
    '        str += vbTab + vbTab + "Target: " + vbTab + " => " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine
    '        str += vbTab + vbTab + "Maximum: " + vbTab + " => " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine

    '        str += vbTab + vbTab + "Samples: " + vbTab + nodo.corriente.samples.Count.ToString() + vbNewLine
    '        For j = 1 To nodo.corriente.samples.Count
    '            Dim s = j - 1
    '            str += vbTab + vbTab + vbTab + "Sample" + j.ToString("0000") + vbTab + " => " + nodo.corriente.samples(s).ConvertToFloatString(2) + vbNewLine
    '        Next
    '        str += vbNewLine
    '    Next
    '    str += vbNewLine



    '    str += "TENSIÓN" + vbNewLine
    '    str += "=========================================================="
    '    str += vbNewLine
    '    str += vbTab + "Current: " + vbTab + " => " + Me.tension.value.ConvertToFloatString(2) + vbNewLine
    '    str += vbTab + "Target: " + vbTab + " => " + Me.tension.target.ConvertToFloatString(2) + vbNewLine
    '    str += vbTab + "Maximum: " + vbTab + " => " + Me.tension.maximum.ConvertToFloatString(2) + vbNewLine
    '    str += vbTab + vbTab + "Samples: " + vbTab + Me.tension.samples.Count.ToString() + vbNewLine
    '    For j = 1 To Me.tension.samples.Count
    '        Dim s = j - 1
    '        str += vbTab + vbTab + "Sample" + j.ToString("0000") + vbTab + " => " + Me.tension.samples(s).ConvertToFloatString(2) + vbNewLine
    '    Next
    '    str += vbNewLine
    '    str += vbNewLine



    '    str += "SENSORES" + vbNewLine
    '    str += "=========================================================="
    '    str += vbNewLine
    '    For i = 1 To Me.sensors.Count
    '        Dim n = i - 1
    '        Dim sensor = Me.sensors(n)

    '        str += vbTab + "Sensor " + i.ToString() + vbNewLine
    '        str += vbTab + vbTab + "Temperatura: " + vbTab + " => " + sensor.temperatura.value.ConvertToFloatString(2) + vbNewLine
    '        str += vbTab + vbTab + "Samples: " + vbTab + sensor.temperatura.samples.Count.ToString() + vbNewLine
    '        For j = 1 To sensor.temperatura.samples.Count
    '            Dim s = j - 1
    '            str += vbTab + vbTab + vbTab + "Sample" + j.ToString("0000") + vbTab + " => " + sensor.temperatura.samples(s).ConvertToFloatString(2) + vbNewLine
    '        Next


    '        str += vbTab + vbTab + "Humedad Rel: " + vbTab + " => " + sensor.humedad.value.ConvertToFloatString(2) + vbNewLine
    '        str += vbTab + vbTab + "Samples: " + vbTab + sensor.humedad.samples.Count.ToString() + vbNewLine
    '        For j = 1 To sensor.temperatura.samples.Count
    '            Dim s = j - 1
    '            str += vbTab + vbTab + vbTab + "Sample" + j.ToString("0000") + vbTab + " => " + sensor.humedad.samples(s).ConvertToFloatString(2) + vbNewLine
    '        Next

    '        str += vbNewLine
    '    Next


    '    Return str
    'End Function

    '  Public Async Function GetDataSensors() As Task(Of DataTable)
    '      Dim table = Nothing
    '      Dim db As New Database

    '      Dim ff = Date.Now()
    '      Dim yy = ff.Year.ToString("00")
    '      Dim mm = ff.Month.ToString("00")
    '      Dim dd = ff.Day.ToString("00")
    '      Dim freg As String = yy + "-" + mm + "-" + dd + " " + "00:00:00"

    '      Dim sql As String =
    '              "SELECT 
    '                  tc.freg as `Fecha`,
    '			tc.temperatura1 as `Temperatura 1`,
    '			tc.humedad1 as `Humedad Relativa 1`,
    '			tc.temperatura2 as `Temperatura 2`,
    '			tc.humedad2 as `Humedad Relativa 2` 
    '		FROM 
    '			tbl_preparacion tc 
    '		WHERE 
    '		    tc.active = 1 AND tc.deleted = 0 AND freg >= '" + freg + "'"

    '      table = Await db.QueryAsync(sql)
    '      If IsNothing(table) Then
    '          sql = "ALTER TABLE tbl_preparacion AUTO_INCREMENT = 1"
    '          Await db.QueryAsync(sql)
    '      End If

    '      Return table
    '  End Function

    '  Public Async Function GetDataSensors(from As String, [to] As String) As Task(Of DataTable)
    '      Dim table = Nothing
    '      Dim db As New Database

    '      Dim ff = Date.Now()
    '      Dim yy = ff.Year.ToString("00")
    '      Dim mm = ff.Month.ToString("00")
    '      Dim dd = ff.Day.ToString("00")
    '      Dim freg As String = yy + "-" + mm + "-" + dd + " " + "00:00:00"

    '      Dim sql As String =
    '              "SELECT 
    '                  tc.freg as `Fecha`,
    '			tc.temperatura1 as `Temperatura 1`,
    '			tc.humedad1 as `Humedad Relativa 1`,
    '			tc.temperatura2 as `Temperatura 2`,
    '			tc.humedad2 as `Humedad Relativa 2` 
    '		FROM 
    '			tbl_preparacion tc 
    '		WHERE 
    '		    tc.active = 1 AND tc.deleted = 0 AND freg >= '" + from + "' AND freg <= '" + [to] + "'"

    '      table = Await db.QueryAsync(sql)
    '      If IsNothing(table) Then
    '          sql = "ALTER TABLE tbl_preparacion AUTO_INCREMENT = 1"
    '          Await db.QueryAsync(sql)
    '      End If

    '      Return table
    '  End Function

    '  Public Async Function SaveDataSensors() As Task(Of DataTable)
    '      Dim table = Nothing
    '      Dim db As New Database

    '      Dim sql As String =
    '      "INSERT INTO tbl_preparacion 
    '(
    '	temperatura1,
    '	humedad1,
    '	temperatura2,
    '	humedad2
    ') 
    'VALUES 
    '(
    '	'" + Me.sensors(0).temperatura.value.ConvertToFloatString(1) + "',
    '	'" + Me.sensors(0).humedad.value.ConvertToFloatString(1) + "',
    '	'" + Me.sensors(1).temperatura.value.ConvertToFloatString(1) + "',
    '	'" + Me.sensors(1).humedad.value.ConvertToFloatString(1) + "' 
    ')"

    '      table = Await db.QueryAsync(sql)
    '      If IsNothing(table) Then
    '          sql = "ALTER TABLE tbl_preparacion AUTO_INCREMENT = 1"
    '          Await db.QueryAsync(sql)
    '      End If

    '      Return table
    '  End Function

    '  Public Overrides Function GetDescription() As String
    '      Dim str As String = ""

    '      str += $"{Chr(34)}hanco{Chr(34)}:" + vbNewLine
    '      str += "{" + vbNewLine
    '      str += vbTab + $"{Chr(34)}Running{Chr(34)}: " + Me.isRunning.ToString() + vbNewLine
    '      str += vbTab + $"{Chr(34)}Modo OP{Chr(34)}: " + [Enum].GetName(GetType(HancoModel.ModoOperacion), Me.modo) + vbNewLine
    '      str += vbTab + $"{Chr(34)}Modulo{Chr(34)}: " + [Enum].GetName(GetType(ModuloModel.Selector), Me.currentModulo) + vbNewLine


    '      'CORRIENTE
    '      '==================================================================================================================================
    '      str += vbTab + $"{Chr(34)}nodos{Chr(34)}:" + vbNewLine
    '      str += vbTab + $"[" + vbNewLine
    '      For i = 1 To Me.modulos(Me.currentModulo).nodos.Count
    '          Dim n = i - 1
    '          Dim nodo = Me.modulos(Me.currentModulo).nodos(n)

    '          str += vbTab + vbTab + "{" + vbNewLine

    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}nodo{Chr(34)}: " + i.ToString() + vbNewLine
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}current{Chr(34)}: " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}target{Chr(34)}: " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}maximum{Chr(34)}: " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}datalength{Chr(34)}: " + nodo.corriente.samples.Count.ToString() + vbNewLine
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}samples{Chr(34)}: "
    '          If nodo.corriente.samples.Count = 0 Then
    '              str += "[]" + vbNewLine
    '          Else
    '              str += vbTab + vbTab + "[" + vbNewLine
    '              For j = 1 To nodo.corriente.samples.Count
    '                  Dim s = j - 1
    '                  'str += vbTab + vbTab + vbTab + vbTab + nodo.corriente.samples(s).ConvertToFloatString(2) + "," + vbNewLine
    '                  str += vbTab + vbTab + vbTab + vbTab + nodo.corriente.samples(s).ConvertToFloatString(2) + "," + vbNewLine
    '              Next
    '              str += vbTab + vbTab + "]" + vbNewLine
    '          End If


    '          str += vbTab + vbTab + "}," + vbNewLine
    '      Next
    '      str += vbTab + "]," + vbNewLine
    '      str += vbNewLine


    '      'TENSION
    '      '==================================================================================================================================
    '      str += vbTab + $"{Chr(34)}tension{Chr(34)}:" + vbNewLine
    '      str += vbTab + "{" + vbNewLine
    '      str += vbTab + vbTab + $"{Chr(34)}current{Chr(34)}: " + Me.tension.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + $"{Chr(34)}target{Chr(34)}: " + Me.tension.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + $"{Chr(34)}maximum{Chr(34)}: " + Me.tension.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + $"{Chr(34)}datalength{Chr(34)}: " + Me.tension.samples.Count.ToString() + vbNewLine
    '      str += vbTab + vbTab + $"{Chr(34)}samples{Chr(34)}: "
    '      If Me.tension.samples.Count = 0 Then
    '          str += "[]" + vbNewLine
    '      Else
    '          str += vbTab + "[" + vbNewLine
    '          For j = 1 To Me.tension.samples.Count
    '              Dim s = j - 1
    '              str += vbTab + vbTab + Me.tension.samples(s).ConvertToFloatString(2) + "," + vbNewLine
    '          Next
    '          str += vbTab + "]" + vbNewLine
    '      End If
    '      str += vbTab + "}," + vbNewLine
    '      str += vbNewLine


    '      'SENSORES
    '      '==================================================================================================================================
    '      str += vbTab + $"{Chr(34)}sensores{Chr(34)}:" + vbNewLine
    '      str += vbTab + "[" + vbNewLine
    '      str += vbNewLine
    '      For i = 1 To Me.sensors.Count
    '          Dim n = i - 1
    '          Dim sensor = Me.sensors(n)

    '          str += vbTab + vbTab + "{" + vbNewLine

    '          'Id
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}nodo{Chr(34)}: " + i.ToString() + vbNewLine

    '          'Temepratura            
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}temperatura{Chr(34)}: " + sensor.temperatura.value.ConvertToFloatString(2) + vbNewLine
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}datalength{Chr(34)}: " + sensor.temperatura.samples.Count.ToString() + vbNewLine
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}samples{Chr(34)}: " '+ vbTab + sensor.temperatura.samples.Count.ToString() + vbNewLine
    '          If sensor.temperatura.samples.Count = 0 Then
    '              str += "[]" + vbNewLine
    '          Else
    '              str += vbTab + vbTab + "[" + vbNewLine
    '              For j = 1 To sensor.temperatura.samples.Count
    '                  Dim s = j - 1
    '                  str += vbTab + vbTab + vbTab + vbTab + sensor.temperatura.samples(s).ConvertToFloatString(2) + "," + vbNewLine
    '              Next
    '              str += vbTab + vbTab + "]" + vbNewLine
    '          End If

    '          'Humedad
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}humedad{Chr(34)}: " + sensor.humedad.value.ConvertToFloatString(2) + vbNewLine
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}datalength{Chr(34)}: " + sensor.humedad.samples.Count.ToString() + vbNewLine
    '          str += vbTab + vbTab + vbTab + $"{Chr(34)}samples{Chr(34)}: "
    '          If sensor.humedad.samples.Count = 0 Then
    '              str += "[]" + vbNewLine
    '          Else
    '              str += vbTab + vbTab + "[" + vbNewLine
    '              For j = 1 To sensor.humedad.samples.Count
    '                  Dim s = j - 1
    '                  str += vbTab + vbTab + vbTab + vbTab + sensor.humedad.samples(s).ConvertToFloatString(2) + "," + vbNewLine
    '              Next
    '              str += vbTab + vbTab + "]" + vbNewLine
    '          End If

    '          str += vbTab + vbTab + "}," + vbNewLine
    '      Next
    '      str += vbTab + "]," + vbNewLine
    '      str += vbNewLine


    '      str += "}" + vbNewLine
    '      Return str
    '  End Function

    '  Public Async Function GetDescriptionNode(codigoSolicitud As String, codigoElemento As String, a As Integer, b As Integer) As Task(Of String)
    '      Dim str As String = ""
    '      Dim nodo = Me.modulos(Me.currentModulo).nodos(a)

    '      str += "hanco:" + vbNewLine
    '      str += "{" + vbNewLine
    '      str += vbTab + "Running: " + Me.isRunning.ToString() + vbNewLine
    '      str += vbTab + "Modo OP: " + [Enum].GetName(GetType(HancoModel.ModoOperacion), Me.modo) + vbNewLine
    '      str += vbTab + "Modulo: " + [Enum].GetName(GetType(ModuloModel.Selector), Me.currentModulo) + vbNewLine
    '      str += vbTab + "Solicitud: " + codigoSolicitud + vbNewLine
    '      str += vbTab + "Ensayo: " + nodo.ensayo.codigo + vbNewLine
    '      str += vbTab + "Elemento: " + codigoElemento + vbNewLine


    '      'CORRIENTE
    '      '==================================================================================================================================
    '      str += vbTab + "nodos:" + vbNewLine
    '      str += vbTab + "[" + vbNewLine
    '      'For i = 1 To Me.modulos(Me.currentModulo).nodos.Count
    '      'Dim n = i - 1


    '      'NODO A
    '      '=============================================================================================================================
    '      str += vbTab + vbTab + "{" + vbNewLine

    '      str += vbTab + vbTab + vbTab + "nodo: " + (a + 1).ToString() + vbNewLine
    '      str += vbTab + vbTab + vbTab + "current: " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + vbTab + "target: " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + vbTab + "maximum: " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + vbTab + "datalength: " + nodo.corriente.samples.Count.ToString() + vbNewLine
    '      str += vbTab + vbTab + vbTab + "samples: "
    '      If nodo.corriente.samples.Count = 0 Then
    '          str += "[]" + vbNewLine
    '      Else
    '          str += vbTab + vbTab + "[" + vbNewLine
    '          str += nodo.corriente.GetToJSON()
    '          'For j = 1 To nodo.corriente.samples.Count
    '          '    Dim s = j - 1
    '          '    str += vbTab + vbTab + vbTab + vbTab + nodo.corriente.samples(s).ConvertToFloatString(2) + "," + vbNewLine
    '          'Next
    '          str += vbTab + vbTab + "]" + vbNewLine
    '      End If
    '      str += vbTab + vbTab + "}," + vbNewLine




    '      'NODO B
    '      '=============================================================================================================================
    '      nodo = Me.modulos(Me.currentModulo).nodos(b)

    '      str += vbTab + vbTab + "{" + vbNewLine

    '      str += vbTab + vbTab + vbTab + "nodo: " + (b + 1).ToString() + vbNewLine
    '      str += vbTab + vbTab + vbTab + "current: " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + vbTab + "target: " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + vbTab + "maximum: " + nodo.corriente.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + vbTab + "datalength: " + nodo.corriente.samples.Count.ToString() + vbNewLine
    '      str += vbTab + vbTab + vbTab + "samples: "
    '      If nodo.corriente.samples.Count = 0 Then
    '          str += "[]" + vbNewLine
    '      Else
    '          str += vbTab + vbTab + "[" + vbNewLine
    '          'For j = 1 To nodo.corriente.samples.Count
    '          '    Dim s = j - 1
    '          '    str += vbTab + vbTab + vbTab + vbTab + nodo.corriente.samples(s).ConvertToFloatString(2) + "," + vbNewLine
    '          'Next
    '          str += nodo.corriente.GetToJSON()
    '          str += vbTab + vbTab + "]" + vbNewLine
    '      End If
    '      str += vbTab + vbTab + "}," + vbNewLine
    '      'Next




    '      str += vbTab + "]," + vbNewLine
    '      str += vbNewLine


    '      'TENSION
    '      '==================================================================================================================================
    '      str += vbTab + "tension:" + vbNewLine
    '      str += vbTab + "{" + vbNewLine
    '      str += vbTab + vbTab + "current: " + Me.tension.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + "target: " + Me.tension.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + "maximum: " + Me.tension.value.ConvertToFloatString(2) + vbNewLine
    '      str += vbTab + vbTab + vbTab + "datalength: " + Me.tension.samples.Count.ToString() + vbNewLine
    '      str += vbTab + vbTab + "samples: "
    '      If Me.tension.samples.Count = 0 Then
    '          str += "[]" + vbNewLine
    '      Else
    '          str += vbTab + "[" + vbNewLine
    '          'For j = 1 To Me.tension.samples.Count
    '          '    Dim s = j - 1
    '          '    str += vbTab + vbTab + Me.tension.samples(s).ConvertToFloatString(2) + "," + vbNewLine
    '          'Next
    '          str += Me.tension.GetToJSON()
    '          str += vbTab + "]" + vbNewLine
    '      End If
    '      str += vbTab + "}," + vbNewLine
    '      str += vbNewLine


    '      'SENSORES
    '      '==================================================================================================================================
    '      str += vbTab + "sensores:" + vbNewLine
    '      str += vbTab + "[" + vbNewLine
    '      str += vbNewLine
    '      For i = 1 To Me.sensors.Count
    '          Dim n = i - 1
    '          Dim sensor = Me.sensors(n)

    '          str += vbTab + vbTab + "{" + vbNewLine

    '          'Id
    '          str += vbTab + vbTab + vbTab + "nodo: " + i.ToString() + vbNewLine

    '          'Temepratura            
    '          str += vbTab + vbTab + vbTab + "temperatura: " + sensor.temperatura.value.ConvertToFloatString(2) + vbNewLine
    '          str += vbTab + vbTab + vbTab + "datalength: " + sensor.temperatura.samples.Count.ToString() + vbNewLine
    '          str += vbTab + vbTab + vbTab + "samples: " '+ vbTab + sensor.temperatura.samples.Count.ToString() + vbNewLine
    '          If sensor.temperatura.samples.Count = 0 Then
    '              str += "[]" + vbNewLine
    '          Else
    '              str += vbTab + vbTab + "[" + vbNewLine
    '              'For j = 1 To sensor.temperatura.samples.Count
    '              '    Dim s = j - 1
    '              '    str += vbTab + vbTab + vbTab + vbTab + sensor.temperatura.samples(s).ConvertToFloatString(2) + "," + vbNewLine
    '              'Next
    '              str += sensor.temperatura.GetToJSON()
    '              str += vbTab + vbTab + "]" + vbNewLine
    '          End If

    '          'Humedad
    '          str += vbTab + vbTab + vbTab + "humedad: " + sensor.humedad.value.ConvertToFloatString(2) + vbNewLine
    '          str += vbTab + vbTab + vbTab + "datalength: " + sensor.humedad.samples.Count.ToString() + vbNewLine
    '          str += vbTab + vbTab + vbTab + "samples: "
    '          If sensor.humedad.samples.Count = 0 Then
    '              str += "[]" + vbNewLine
    '          Else
    '              str += vbTab + vbTab + "[" + vbNewLine
    '              'For j = 1 To sensor.humedad.samples.Count
    '              '    Dim s = j - 1
    '              '    str += vbTab + vbTab + vbTab + vbTab + sensor.humedad.samples(s).ConvertToFloatString(2) + "," + vbNewLine
    '              'Next
    '              str += sensor.humedad.GetToJSON()
    '              str += vbTab + vbTab + "]" + vbNewLine
    '          End If

    '          str += vbTab + vbTab + "}," + vbNewLine
    '          Await Task.Delay(0)
    '      Next
    '      str += vbTab + "]," + vbNewLine
    '      str += vbNewLine


    '      str += "}" + vbNewLine
    '      Return str
    '  End Function


    '  Public Function ToTextFile(a As Integer, b As Integer) As String
    '      Dim nodos As List(Of NodoModel) = Me.modulos(Me.currentModulo).nodos
    '      Dim nodo As NodoModel = nodos(a)
    '      Dim na As NodoModel = nodos(a)
    '      Dim nb As NodoModel = nodos(b)
    '      Dim str As String = ""


    '      'Solicitud
    '      '====================================================================================
    '      str += $"SOLICITUD{vbNewLine}"
    '      str += $"Código de solicitud{vbTab}{nodo.ensayo.solicitud.codigo}{vbNewLine}"
    '      str += $"Cliente ID de la solicitud{vbTab}{nodo.ensayo.solicitud.cliente_id}{vbNewLine}"
    '      str += $"Fecha de ingreso{vbTab}{nodo.ensayo.solicitud.fecha}{vbNewLine}"
    '      str += $"Funcionario en la solicitud{vbTab}{nodo.ensayo.solicitud.funcionario_id}{vbNewLine}"
    '      str += $"Responsable en la solicitud{vbTab}{nodo.ensayo.solicitud.responsable_id}{vbNewLine}"
    '      str += $"Comentario de la solicitud{vbTab}{nodo.ensayo.solicitud.comentario}{vbNewLine}"
    '      str += $"Descripción de la solicitud{vbTab}{nodo.ensayo.solicitud.descr}{vbNewLine}"
    '      str += $"{vbNewLine}"
    '      str += $"{vbNewLine}"


    '      'Ensayo
    '      '====================================================================================
    '      str += $"ENSAYO{vbNewLine}"
    '      str += $"ID del ensayo{vbTab}{nodo.ensayo.codigo}{vbNewLine}"
    '      str += $"Descripción del ensayo{vbTab}{nodo.ensayo.descr}{vbNewLine}"
    '      str += $"Corriente límite{vbTab}{nodo.ensayo.corrientelimite}{vbNewLine}"
    '      str += $"Duración del ensayo{vbTab}{nodo.ensayo.duracion}{vbNewLine}"

    '      str += $"Corte Corriente A{vbTab}{nodo.corriente.corte}{vbNewLine}" 'Quitar
    '      str += $"Posición Nodo A{vbTab}{a + 1}{vbNewLine}"
    '      str += $"Corriente Nodo A{vbTab}{nodo.ensayo.corriente_a}{vbNewLine}"
    '      str += $"Corriente Incertidumbre Nodo A{vbTab}{nodo.ensayo.ecorriente_a}{vbNewLine}"
    '      str += $"Aceptación Nodo A{vbTab}{nodo.ensayo.resultado_a}{vbNewLine}"
    '      str += $"Comentario Nodo A{vbTab}{na.ensayo.descr}{vbNewLine}"
    '      str += $"Observación Nodo A{vbTab}{nodo.ensayo.observacion_a}{vbNewLine}"
    '      str += $"Corrientes Nodo A{vbTab}"
    '      For i = 1 To HancoModel.N_SAMPLES_CURRENT
    '          Dim n = nodo.corriente.corte + i
    '          str += $"{nb.corriente.samples(n)}{vbTab}"
    '      Next
    '      str += $"{vbNewLine}"
    '      str += $"Corte Corriente B{vbTab}{nodo.corriente.corte}{vbNewLine}" 'Quitar
    '      str += $"Posición Nodo B{vbTab}{b + 1}{vbNewLine}"
    '      str += $"Corriente Nodo B{vbTab}{nodo.ensayo.corriente_b}{vbNewLine}"
    '      str += $"Corriente Incertidumbre Nodo B{vbTab}{nodo.ensayo.ecorriente_b}{vbNewLine}"
    '      str += $"Aceptación Nodo B{vbTab}{nodo.ensayo.resultado_b}{vbNewLine}"
    '      str += $"Comentario Nodo B{vbTab}{nb.ensayo.descr}{vbNewLine}"
    '      str += $"Observación Nodo B{vbTab}{nodo.ensayo.observacion_b}{vbNewLine}"
    '      str += $"Corrientes Nodo B{vbTab}"
    '      For i = 1 To HancoModel.N_SAMPLES_CURRENT
    '          Dim n = nodo.corriente.corte + i
    '          str += $"{na.corriente.samples(n)}{vbTab}"
    '      Next
    '      str += $"{vbNewLine}"
    '      str += $"Tensión límite{vbTab}{nodo.ensayo.tensionlimite}{vbNewLine}"
    '      str += $"Tensión aplicada (promedio){vbTab}{nodo.ensayo.tensionaplicada}{vbNewLine}"
    '      str += $"Tensión Incertidumbre{vbTab}{nodo.ensayo.etemperatura}{vbNewLine}"
    '      str += $"Temperatura{vbTab}{nodo.ensayo.temperatura}{vbNewLine}"
    '      str += $"Temperatura Incertidumbre{vbTab}{nodo.ensayo.etemperatura}{vbNewLine}"
    '      str += $"Temperaturas{vbTab}"
    '      Dim ini = (Me.sensors(0).temperatura.samples.Count - (HancoModel.N_SAMPLES_SENSORS + 1))
    '      Dim fin = (Me.sensors(0).temperatura.samples.Count - 1)
    '      For i = ini To fin
    '          str += $"{Me.sensors(0).temperatura.samples(i)}{vbTab}"
    '      Next
    '      str += $"{vbNewLine}"
    '      str += $"Humedad{vbTab}{nodo.ensayo.humedad }{vbNewLine}"
    '      str += $"Humedad Incertidumbre{vbTab}{nodo.ensayo.ehumedad}{vbNewLine}"
    '      str += $"Humedades{vbTab}"
    '      ini = (Me.sensors(0).humedad.samples.Count - 6)
    '      fin = (Me.sensors(0).humedad.samples.Count - 1)
    '      For i = ini To fin
    '          str += $"{Me.sensors(0).humedad.samples(i)}{vbTab}"
    '      Next
    '      str += $"{vbNewLine}"
    '      str += $"{vbNewLine}"
    '      str += $"{vbNewLine}"


    '      'Incertidumbres
    '      '====================================================================================
    '      str += $"INCERTIDUMBRES{vbNewLine}"
    '      str += $"Código de ensayo:{vbTab}{nodo.ensayo.incertidumbre.ensayo_id}{vbNewLine}"
    '      str += $"Código de la solicitud:{vbTab}{nodo.ensayo.incertidumbre.solicitud_id}{vbNewLine}"
    '      str += $"Código del elemento:{vbTab}{nodo.ensayo.incertidumbre.elemento_id}{vbNewLine}"
    '      str += $"Posición A:{vbTab}{nodo.ensayo.incertidumbre.posicion_a}{vbNewLine}"
    '      str += $"Corriente Nodo A:{vbTab}{nodo.ensayo.incertidumbre.mcorriente_a}{vbNewLine}"
    '      str += $"Incertidumbre Nodo A:{vbTab}{nodo.ensayo.incertidumbre.ecorriente_a}{vbNewLine}"
    '      str += $"Desviación Nodo A:{vbTab}{nodo.ensayo.incertidumbre.scorriente_a}{vbNewLine}"
    '      str += $"Corrientes Nodo A{vbTab}"
    '      For i = 0 To nodo.ensayo.incertidumbre.corrientesA.Count - 1
    '          str += $"{nodo.ensayo.incertidumbre.corrientesA(i)}{vbTab}"
    '      Next
    '      str += $"{vbNewLine}"
    '      str += $"Posición B:{vbTab}{nodo.ensayo.incertidumbre.posicion_b}{vbNewLine}"
    '      str += $"Corriente Nodo B:{vbTab}{nodo.ensayo.incertidumbre.mcorriente_b}{vbNewLine}"
    '      str += $"Incertidumbre Nodo B:{vbTab}{nodo.ensayo.incertidumbre.ecorriente_b}{vbNewLine}"
    '      str += $"Desviación Nodo B:{vbTab}{nodo.ensayo.incertidumbre.scorriente_b}{vbNewLine}"
    '      str += $"Corrientes Nodo B{vbTab}"
    '      For i = 0 To nodo.ensayo.incertidumbre.corrientesB.Count - 1
    '          str += $"{nodo.ensayo.incertidumbre.corrientesB(i)}{vbTab}"
    '      Next
    '      str += $"{vbNewLine}"
    '      str += $"Tensión:{vbTab}{nodo.ensayo.incertidumbre.mtension}{vbNewLine}"
    '      str += $"Incertidumbre Tensión:{vbTab}{nodo.ensayo.incertidumbre.etension}{vbNewLine}"
    '      str += $"Desviación Tensión:{vbTab}{nodo.ensayo.incertidumbre.stension}{vbNewLine}"
    '      str += $"Tensiones{vbTab}"
    '      For i = 0 To nodo.ensayo.incertidumbre.tension.Count - 1
    '          str += $"{nodo.ensayo.incertidumbre.tension(i)}{vbTab}"
    '      Next
    '      str += $"{vbNewLine}"
    '      str += $"Temperatra:{vbTab}{nodo.ensayo.incertidumbre.mtemperatura}{vbNewLine}"
    '      str += $"Incertidumbre Temperatura:{vbTab}{nodo.ensayo.incertidumbre.etemperatura}{vbNewLine}"
    '      str += $"Desviación Temperatura:{vbTab}{nodo.ensayo.incertidumbre.stemperatura}{vbNewLine}"
    '      str += $"Temperaturas{vbTab}"
    '      For i = 0 To nodo.ensayo.incertidumbre.temperaturas.Count - 1
    '          str += $"{nodo.ensayo.incertidumbre.temperaturas(i)}{vbTab}"
    '      Next
    '      str += $"{vbNewLine}"
    '      str += $"Humedad:{vbTab}{nodo.ensayo.incertidumbre.mhumedad}{vbNewLine}"
    '      str += $"Incertidumbre Humedad:{vbTab}{nodo.ensayo.incertidumbre.ehumedad}{vbNewLine}"
    '      str += $"Desviación Humedad:{vbTab}{nodo.ensayo.incertidumbre.shumedad}{vbNewLine}"
    '      str += $"Humedades{vbTab}"
    '      For i = 0 To nodo.ensayo.incertidumbre.humedades.Count - 1
    '          str += $"{nodo.ensayo.incertidumbre.humedades(i)}{vbTab}"
    '      Next
    '      str += $"{vbNewLine}"
    '      str += $"{vbNewLine}"
    '      str += $"{vbNewLine}"


    '      'Elemento
    '      '====================================================================================
    '      str += $"ELEMENTO{vbNewLine}"
    '      str += $"Código del elemento{vbTab}{nodo.ensayo.elemento.codigo.Replace("-I", "").Replace("-D", "")}{vbNewLine}"
    '      str += $"Cliente del elemento{vbTab}{na.ensayo.elemento.cliente_id}{vbNewLine}"
    '      str += $"Código del elemento Nodo A{vbTab}{na.ensayo.elemento.codigo}{vbNewLine}"
    '      str += $"Tipo de elemento Nodo A{vbTab}{na.ensayo.elemento.tipo_id}{vbNewLine}"
    '      str += $"Corriente de falla del elemento Nodo B{vbTab}{na.ensayo.elemento.corriente_id}{vbNewLine}"
    '      str += $"Clase del elemento Nodo A{vbTab}{na.ensayo.elemento.clase_id}{vbNewLine}"
    '      str += $"Tensión del elemento Nodo A{vbTab}{na.ensayo.elemento.tension_id}{vbNewLine}"
    '      str += $"Comentario del elemento Nodo A{vbTab}{na.ensayo.elemento.comentario}{vbNewLine}"
    '      str += $"Código del elemento Nodo B{vbTab}{nb.ensayo.elemento.codigo}{vbNewLine}"
    '      str += $"Tipo de elemento Nodo B{vbTab}{nb.ensayo.elemento.tipo_id}{vbNewLine}"
    '      str += $"Corriente de falla del elemento Nodo B{vbTab}{nb.ensayo.elemento.corriente_id}{vbNewLine}"
    '      str += $"Clase del elemento Nodo B{vbTab}{nb.ensayo.elemento.clase_id}{vbNewLine}"
    '      str += $"Tensión del elemento Nodo B{vbTab}{nb.ensayo.elemento.tension_id}{vbNewLine}"
    '      str += $"Comentario del elemento Nodo B{vbTab}{nb.ensayo.elemento.comentario}{vbNewLine}"
    '      str += $"{vbNewLine}"
    '      str += $"{vbNewLine}"



    '      'Informe
    '      '====================================================================================
    '      str += $"INFORME{vbNewLine}"
    '      str += $"Código de informe:{vbTab}{nodo.ensayo.informe.codigo}{vbNewLine}"
    '      str += $"Código de la solicitud:{vbTab}{nodo.ensayo.informe.solicitud_id}{vbNewLine}"
    '      str += $"Código del ensayo:{vbTab}{nodo.ensayo.informe.ensayo_id}{vbNewLine}"
    '      str += $"Código del elemento:{vbTab}{nodo.ensayo.informe.elemento_id}{vbNewLine}"
    '      str += $"Aprobación del ensayo:{vbTab}{nodo.ensayo.informe.aprobacion}{vbNewLine}"
    '      str += $"Fecha de expedición:{vbTab}{nodo.ensayo.informe.fechaExpedicion}{vbNewLine}"
    '      str += $"Fecha de ingreso:{vbTab}{nodo.ensayo.informe.fechaIngreso}{vbNewLine}"

    '      Return str
    '  End Function

    Public Overrides Function Descripcion() As String
        Dim str As String = ""

        str += $"{Chr(34)}hanco{Chr(34)}:" + vbNewLine
        str += "{" + vbNewLine
        str += vbTab + $"{Chr(34)}Running{Chr(34)}: " + Me.isRunning.ToString() + vbNewLine
        str += vbTab + $"{Chr(34)}Modo OP{Chr(34)}: " + [Enum].GetName(GetType(HancoModel.ModoOperacion), Me.modo) + vbNewLine
        str += vbTab + $"{Chr(34)}Modulo{Chr(34)}: " + [Enum].GetName(GetType(ModuloModel.Selector), Me.currentModulo) + vbNewLine


        'CORRIENTE
        '==================================================================================================================================
        str += vbTab + $"{Chr(34)}nodos{Chr(34)}:" + vbNewLine
        str += vbTab + $"[" + vbNewLine
        For i = 1 To Me.modulos(Me.currentModulo).nodos.Count
            Dim n = i - 1
            Dim nodo = Me.modulos(Me.currentModulo).nodos(n)

            str += vbTab + vbTab + "{" + vbNewLine

            str += vbTab + vbTab + vbTab + $"{Chr(34)}nodo{Chr(34)}: " + i.ToString() + vbNewLine
            str += vbTab + vbTab + vbTab + $"{Chr(34)}current{Chr(34)}: " + nodo.corriente.value.ConvertFloatToString(2) + vbNewLine
            str += vbTab + vbTab + vbTab + $"{Chr(34)}target{Chr(34)}: " + nodo.corriente.value.ConvertFloatToString(2) + vbNewLine
            str += vbTab + vbTab + vbTab + $"{Chr(34)}maximum{Chr(34)}: " + nodo.corriente.value.ConvertFloatToString(2) + vbNewLine
            str += vbTab + vbTab + vbTab + $"{Chr(34)}datalength{Chr(34)}: " + nodo.corriente.samples.Count.ToString() + vbNewLine
            str += vbTab + vbTab + vbTab + $"{Chr(34)}samples{Chr(34)}: "
            If nodo.corriente.samples.Count = 0 Then
                str += "[]" + vbNewLine
            Else
                str += vbTab + vbTab + "[" + vbNewLine
                For j = 1 To nodo.corriente.samples.Count
                    Dim s = j - 1
                    'str += vbTab + vbTab + vbTab + vbTab + nodo.corriente.samples(s).ConvertToFloatString(2) + "," + vbNewLine
                    str += vbTab + vbTab + vbTab + vbTab + nodo.corriente.samples(s).ConvertFloatToString(2) + "," + vbNewLine
                Next
                str += vbTab + vbTab + "]" + vbNewLine
            End If


            str += vbTab + vbTab + "}," + vbNewLine
        Next
        str += vbTab + "]," + vbNewLine
        str += vbNewLine


        'TENSION
        '==================================================================================================================================
        str += vbTab + $"{Chr(34)}tension{Chr(34)}:" + vbNewLine
        str += vbTab + "{" + vbNewLine
        str += vbTab + vbTab + $"{Chr(34)}current{Chr(34)}: " + Me.tension.value.ConvertFloatToString(2) + vbNewLine
        str += vbTab + vbTab + $"{Chr(34)}target{Chr(34)}: " + Me.tension.value.ConvertFloatToString(2) + vbNewLine
        str += vbTab + vbTab + $"{Chr(34)}maximum{Chr(34)}: " + Me.tension.value.ConvertFloatToString(2) + vbNewLine
        str += vbTab + vbTab + $"{Chr(34)}datalength{Chr(34)}: " + Me.tension.samples.Count.ToString() + vbNewLine
        str += vbTab + vbTab + $"{Chr(34)}samples{Chr(34)}: "
        If Me.tension.samples.Count = 0 Then
            str += "[]" + vbNewLine
        Else
            str += vbTab + "[" + vbNewLine
            For j = 1 To Me.tension.samples.Count
                Dim s = j - 1
                str += vbTab + vbTab + Me.tension.samples(s).ConvertFloatToString(2) + "," + vbNewLine
            Next
            str += vbTab + "]" + vbNewLine
        End If
        str += vbTab + "}," + vbNewLine
        str += vbNewLine


        'SENSORES
        '==================================================================================================================================
        str += vbTab + $"{Chr(34)}sensores{Chr(34)}:" + vbNewLine
        str += vbTab + "[" + vbNewLine
        str += vbNewLine
        For i = 1 To Me.sensors.Count
            Dim n = i - 1
            Dim sensor = Me.sensors(n)

            str += vbTab + vbTab + "{" + vbNewLine

            'Id
            str += vbTab + vbTab + vbTab + $"{Chr(34)}nodo{Chr(34)}: " + i.ToString() + vbNewLine

            'Temepratura            
            str += vbTab + vbTab + vbTab + $"{Chr(34)}temperatura{Chr(34)}: " + sensor.temperatura.value.ConvertFloatToString(2) + vbNewLine
            str += vbTab + vbTab + vbTab + $"{Chr(34)}datalength{Chr(34)}: " + sensor.temperatura.samples.Count.ToString() + vbNewLine
            str += vbTab + vbTab + vbTab + $"{Chr(34)}samples{Chr(34)}: " '+ vbTab + sensor.temperatura.samples.Count.ToString() + vbNewLine
            If sensor.temperatura.samples.Count = 0 Then
                str += "[]" + vbNewLine
            Else
                str += vbTab + vbTab + "[" + vbNewLine
                For j = 1 To sensor.temperatura.samples.Count
                    Dim s = j - 1
                    str += vbTab + vbTab + vbTab + vbTab + sensor.temperatura.samples(s).ConvertFloatToString(2) + "," + vbNewLine
                Next
                str += vbTab + vbTab + "]" + vbNewLine
            End If

            'Humedad
            str += vbTab + vbTab + vbTab + $"{Chr(34)}humedad{Chr(34)}: " + sensor.humedad.value.ConvertFloatToString(2) + vbNewLine
            str += vbTab + vbTab + vbTab + $"{Chr(34)}datalength{Chr(34)}: " + sensor.humedad.samples.Count.ToString() + vbNewLine
            str += vbTab + vbTab + vbTab + $"{Chr(34)}samples{Chr(34)}: "
            If sensor.humedad.samples.Count = 0 Then
                str += "[]" + vbNewLine
            Else
                str += vbTab + vbTab + "[" + vbNewLine
                For j = 1 To sensor.humedad.samples.Count
                    Dim s = j - 1
                    str += vbTab + vbTab + vbTab + vbTab + sensor.humedad.samples(s).ConvertFloatToString(2) + "," + vbNewLine
                Next
                str += vbTab + vbTab + "]" + vbNewLine
            End If

            str += vbTab + vbTab + "}," + vbNewLine
        Next
        str += vbTab + "]," + vbNewLine
        str += vbNewLine


        str += "}" + vbNewLine
        Return str
    End Function



End Class
