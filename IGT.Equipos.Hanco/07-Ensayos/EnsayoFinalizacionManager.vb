Imports System.Threading.Tasks
Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.HancoDomain

Public Class EnsayoFinalizacionManager
    Private ReadOnly _hancoModel As HancoModel = HancoModel.Instance
    Private _random As New Random()

    Private ReadOnly _mainForm As Form ' Referencia al formulario principal

    ' Constructor que recibe el formulario principal
    Public Sub New(mainForm As Form)
        _mainForm = mainForm
    End Sub


    Public Async Function ProcesarFinalizacionEnsayo() As Task
        Try
            ' 1. Verificar sobrecorrientes
            Dim existeSobrecorriente = VerificarSobrecorrientes()

            ' 2. Obtener datos ambientales de la BD (simulado por ahora)
            Await ObtenerDatosAmbientales()

            ' 3. Procesar resultados según el tipo de módulo
            Select Case _hancoModel.currentModulo
                Case ModuloModel.Selector.Guantes
                    Await ProcesarEnsayoConPares()


                Case ModuloModel.Selector.Mantas
                    Await ProcesarEnsayoIndividual()


                Case Else
                    Debug.WriteLine("Tipo de módulo no reconocido")
            End Select

            '' 4. Guardar reporte JSON
            'GuardarReporteJSON()

            ' 5. Mostrar mensaje final
            App.Toast("El ensayo ha terminado satisfactoriamente")

        Catch ex As Exception
            Debug.WriteLine($"Error en finalización: {ex.Message}")
            App.Toast("Error en el procesamiento de resultados", App.AlertType.Error)
        End Try
    End Function

    Private Function VerificarSobrecorrientes() As Boolean
        Dim tieneSobrecorriente = False

        For Each nodo In _hancoModel.nodos
            If nodo.isOverCurrent Then
                tieneSobrecorriente = True
                nodo.hasEpp = False ' Marcar EPP como fallado

                ' Registrar en el modelo
                ' (Aquí necesitarías tener un diccionario o lista para tracking)
            End If
        Next

        Return tieneSobrecorriente
    End Function

    Private Async Function ObtenerDatosAmbientales() As Task
        ' Simulación - en tu implementación real leerías de la BD

        For i = 0 To 4
            _hancoModel.sensors(0).temperatura.Add(22.5F + CSng(_random.NextDouble()))
            _hancoModel.sensors(0).humedad.Add(45.0F + CSng(_random.NextDouble()))
            _hancoModel.sensors(1).temperatura.Add(20.0F + CSng(_random.NextDouble()))
            _hancoModel.sensors(1).humedad.Add(50.0F + CSng(_random.NextDouble()))
        Next

        Await Task.Delay(100) ' Simular operación async
    End Function



    Private Async Function ProcesarEnsayoConPares() As Task
        Dim paresProcesados As New List(Of (Integer, Integer))()
        Dim elementosFalladosA As New List(Of Boolean)()
        Dim elementosFalladosB As New List(Of Boolean)()
        Dim codigosEnsayos As New List(Of String)()
        Dim m As Integer = -1

        ' Buscar pares de nodos con el mismo código de EPP
        For i = 0 To _hancoModel.nodos.Count - 1
            If i = m Then Continue For

            If _hancoModel.nodos(i).EnsayoConfig Is Nothing Then Continue For

            For j = i + 1 To _hancoModel.nodos.Count - 1
                If _hancoModel.nodos(j).EnsayoConfig Is Nothing Then Continue For

                If _hancoModel.nodos(i).EnsayoConfig.Epp.Codigo = _hancoModel.nodos(j).EnsayoConfig.Epp.Codigo Then
                    m = j

                    'MsgBox($"Resultado(nodos):= ({i}, {j})")

                    ' Encontrado un par
                    paresProcesados.Add((i, j))
                    elementosFalladosA.Add(_hancoModel.nodos(i).isOverCurrent)
                    elementosFalladosB.Add(_hancoModel.nodos(j).isOverCurrent)

                    ' Mostrar ventana de resultados para este par
                    Await MostrarResultadosPar(i, j,
                                             _hancoModel.nodos(i).isOverCurrent,
                                             _hancoModel.nodos(j).isOverCurrent)



                    ' Esperar entre ventanas
                    Await Task.Delay(200)
                End If
            Next
        Next

        ' Procesar informes si hay pares
        If paresProcesados.Count > 0 Then
            For i = 0 To paresProcesados.Count - 1
                Dim r = paresProcesados(i)
                Dim codigoEnsayo = _hancoModel.nodos(r.Item1).EnsayoConfig.Codigo

                Dim informeView = New EnsayosInformeView(codigoEnsayo, True)
                informeView.elementoFalladoA = elementosFalladosA(i)
                informeView.elementoFalladoB = elementosFalladosB(i)
                informeView.ShowDialog()

                Await Task.Delay(300)
            Next
        Else
            App.Toast("No se encontraron pares de elementos para mostrar resultados")
        End If

    End Function

    Private Async Function ProcesarEnsayoIndividual() As Task
        'Dim elementosProcesados As New List(Of Integer)()
        'Dim elementosFallados As New List(Of Boolean)()

        '' Procesar cada nodo individualmente
        'For i = 0 To _hancoModel.nodos.Count - 1
        '    If _hancoModel.nodos(i).EnsayoConfig.Epp IsNot Nothing Then
        '        elementosProcesados.Add(i)
        '        elementosFallados.Add(_hancoModel.nodos(i).isOverCurrent)

        '        ' Mostrar ventana de resultados individual
        '        Await MostrarResultadosIndividual(i, _hancoModel.nodos(i).isOverCurrent)

        '        Await Task.Delay(1000)
        '    End If
        'Next

        '' Procesar informes individuales
        'If elementosProcesados.Count > 0 Then
        '    For i = 0 To elementosProcesados.Count - 1
        '        Dim nodoIndex = elementosProcesados(i)
        '        Dim codigoEnsayo = _hancoModel.nodos(nodoIndex).EnsayoConfig.Codigo

        '        'Dim informeView = New EnsayosInformeView(codigoEnsayo, False)
        '        'informeView.elementoFalladoA = elementosFallados(i)
        '        'informeView.ShowDialog()

        '        Await Task.Delay(300)
        '    Next
        'Else
        '    App.Toast("No se encontraron elementos para mostrar resultados")
        'End If


        Dim paresProcesados As New List(Of (Integer, Integer))()
        Dim elementosFalladosA As New List(Of Boolean)()
        Dim elementosFalladosB As New List(Of Boolean)()
        Dim codigosEnsayos As New List(Of String)()
        Dim m As Integer = -1

        ' Buscar pares de nodos con el mismo código de EPP
        For i = 0 To _hancoModel.nodos.Count - 1
            If i = m Then Continue For

            If _hancoModel.nodos(i).EnsayoConfig Is Nothing Then Continue For


            'MsgBox($"Resultado(nodos):= ({i}, {j})")

            ' Encontrado un par
            paresProcesados.Add((i, -1))
            elementosFalladosA.Add(_hancoModel.nodos(i).isOverCurrent)

            ' Mostrar ventana de resultados para este par
            Await MostrarResultadosPar(i, -1,
                                             _hancoModel.nodos(i).isOverCurrent,
                                             False)



            ' Esperar entre ventanas
            Await Task.Delay(200)
        Next


        ' Procesar informes si hay pares
        If paresProcesados.Count > 0 Then
            For i = 0 To paresProcesados.Count - 1
                Dim r = paresProcesados(i)
                Dim codigoEnsayo = _hancoModel.nodos(r.Item1).EnsayoConfig.Codigo

                Dim informeView = New EnsayosInformeView(codigoEnsayo, True)
                informeView.elementoFalladoA = elementosFalladosA(i)
                informeView.elementoFalladoB = False
                informeView.ShowDialog()

                Await Task.Delay(300)
            Next
        Else
            App.Toast("No se encontraron pares de elementos para mostrar resultados")
        End If

    End Function

    Private Async Function MostrarResultadosPar(nodoA As Integer, nodoB As Integer, fallaA As Boolean, fallaB As Boolean) As Task
        Await Task.Run(Sub()
                           If _mainForm.IsHandleCreated AndAlso Not _mainForm.IsDisposed Then
                               _mainForm.Invoke(Sub()
                                                    Try
                                                        Dim resultadoView = New EnsayosResultadoView(nodoA, nodoB, fallaA, fallaB)
                                                        resultadoView.StartPosition = FormStartPosition.CenterScreen
                                                        resultadoView.ShowDialog()
                                                    Catch ex As Exception
                                                        MessageBox.Show($"Error mostrando resultados: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                                    End Try
                                                End Sub)
                           Else
                               ' Fallback: crear un nuevo formulario si el principal no está disponible
                               Dim resultadoView = New EnsayosResultadoView(nodoA, nodoB, fallaA, fallaB)
                               resultadoView.StartPosition = FormStartPosition.CenterScreen
                               resultadoView.ShowDialog()
                           End If
                       End Sub)
    End Function

    Private Async Function MostrarResultadosIndividual(nodo As Integer, falla As Boolean) As Task
        Await Task.Run(Sub()
                           ' Usar Invoke del formulario principal
                           If _mainForm.IsHandleCreated AndAlso Not _mainForm.IsDisposed Then
                               _mainForm.Invoke(Sub()
                                                    Dim resultadoView = New EnsayosResultadoView(nodo, -1, falla, False)
                                                    resultadoView.ShowDialog()
                                                End Sub)
                           Else
                               Debug.WriteLine("Formulario principal no disponible para Invoke")
                           End If
                       End Sub)
    End Function

    Private Sub GuardarReporteJSON()
        Try
            Dim jsonContent = _hancoModel.ToJson()
            ' Tu implementación existente de guardado JSON
        Catch ex As Exception
            Debug.WriteLine($"Error guardando JSON: {ex.Message}")
        End Try
    End Sub

End Class