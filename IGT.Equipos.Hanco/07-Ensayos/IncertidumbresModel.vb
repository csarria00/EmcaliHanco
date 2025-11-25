Imports System.ComponentModel
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading.Tasks
Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.HancoDomain
Imports Microsoft.Office.Interop.Excel
Imports MySql.Data.MySqlClient

Public Class IncertidumbresModel
    Implements INotifyPropertyChanged

    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

#Region "Propiedades"


    Private _fileIn As String
    Public Property FileIn() As String
        Get
            Return _fileIn
        End Get
        Set(value As String)
            _fileIn = value
            NotifyPropertyChanged("FileIn")
        End Set
    End Property

    Private _fileOut As String
    Public Property FileOut() As String
        Get
            Return _fileOut
        End Get
        Set(value As String)
            _fileOut = value
            NotifyPropertyChanged("FileOut")
        End Set
    End Property



    Private _id As Integer
    Public Property Id() As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
            NotifyPropertyChanged("Id")
        End Set
    End Property

    Private _ensayoId As Integer
    Public Property EnsayoId() As Integer
        Get
            Return _ensayoId
        End Get
        Set(value As Integer)
            _ensayoId = value
            NotifyPropertyChanged("EnsayoId")
        End Set
    End Property

    Private _codigoEnsayo As String
    Public Property CodigoEnsayo() As String
        Get
            Return _codigoEnsayo
        End Get
        Set(value As String)
            _codigoEnsayo = value
            NotifyPropertyChanged("CodigoEnsayo")
        End Set
    End Property

    ' Propiedades para nodo A
    Public Property Na As Integer
    Public Property Ia1 As Single
    Public Property Ia2 As Single
    Public Property Ia3 As Single
    Public Property Ia4 As Single
    Public Property Ia5 As Single
    Public Property Ia6 As Single
    Public Property Ia7 As Single
    Public Property Ia8 As Single
    Public Property Ia9 As Single
    Public Property Ia10 As Single
    Public Property Ima As Single
    Public Property Isda As Single

    ' Propiedades para nodo B
    Public Property Nb As Integer
    Public Property Ib1 As Single
    Public Property Ib2 As Single
    Public Property Ib3 As Single
    Public Property Ib4 As Single
    Public Property Ib5 As Single
    Public Property Ib6 As Single
    Public Property Ib7 As Single
    Public Property Ib8 As Single
    Public Property Ib9 As Single
    Public Property Ib10 As Single
    Public Property Imb As Single
    Public Property Isdb As Single

    ' Propiedades para tensión
    Public Property V1 As Single
    Public Property V2 As Single
    Public Property V3 As Single
    Public Property V4 As Single
    Public Property V5 As Single
    Public Property V6 As Single
    Public Property V7 As Single
    Public Property V8 As Single
    Public Property V9 As Single
    Public Property V10 As Single
    Public Property Vm As Single
    Public Property Vsd As Single

    ' Propiedades para temperatura
    Public Property T1 As Single
    Public Property T2 As Single
    Public Property T3 As Single
    Public Property T4 As Single
    Public Property T5 As Single
    Public Property Tm As Single
    Public Property Tsd As Single

    ' Propiedades para humedad
    Public Property H1 As Single
    Public Property H2 As Single
    Public Property H3 As Single
    Public Property H4 As Single
    Public Property H5 As Single
    Public Property Hm As Single
    Public Property Hsd As Single

    Private _fechaCreacion As DateTime
    Public Property FechaCreacion() As DateTime
        Get
            Return _fechaCreacion
        End Get
        Set(value As DateTime)
            _fechaCreacion = value
            NotifyPropertyChanged("FechaCreacion")
        End Set
    End Property

    Private _fechaActualizacion As DateTime
    Public Property FechaActualizacion() As DateTime
        Get
            Return _fechaActualizacion
        End Get
        Set(value As DateTime)
            _fechaActualizacion = value
            NotifyPropertyChanged("FechaActualizacion")
        End Set
    End Property



    Public Overrides Function ToString() As String
        Dim sb As New StringBuilder()

        sb.AppendLine("=== DATOS DE INCERTIDUMBRES DE ENSAYO ===")
        sb.AppendLine($"ID: {Id}")
        sb.AppendLine($"Ensayo ID: {EnsayoId}")
        sb.AppendLine($"Código Ensayo: {CodigoEnsayo}")
        sb.AppendLine()

        sb.AppendLine("=== CORRIENTE NODO A ===")
        sb.AppendLine($"Nodo: {Na}")
        sb.AppendLine($"Muestras: {Ia1:F3}, {Ia2:F3}, {Ia3:F3}, {Ia4:F3}, {Ia5:F3}, {Ia6:F3}, {Ia7:F3}, {Ia8:F3}, {Ia9:F3}, {Ia10:F3}")
        sb.AppendLine($"Media: {Ima:F3}")
        sb.AppendLine($"Incertidumbre: {Isda:F3}")
        sb.AppendLine()

        If Nb > 0 Then
            sb.AppendLine("=== CORRIENTE NODO B ===")
            sb.AppendLine($"Nodo: {Nb}")
            sb.AppendLine($"Muestras: {Ib1:F3}, {Ib2:F3}, {Ib3:F3}, {Ib4:F3}, {Ib5:F3}, {Ib6:F3}, {Ib7:F3}, {Ib8:F3}, {Ib9:F3}, {Ib10:F3}")
            sb.AppendLine($"Media: {Imb:F3}")
            sb.AppendLine($"Incertidumbre: {Isdb:F3}")
            sb.AppendLine()
        End If

        sb.AppendLine("=== TENSIÓN ===")
        sb.AppendLine($"Muestras: {V1:F3}, {V2:F3}, {V3:F3}, {V4:F3}, {V5:F3}, {V6:F3}, {V7:F3}, {V8:F3}, {V9:F3}, {V10:F3}")
        sb.AppendLine($"Media: {Vm:F3}")
        sb.AppendLine($"Incertidumbre: {Vsd:F3}")
        sb.AppendLine()

        sb.AppendLine("=== TEMPERATURA ===")
        sb.AppendLine($"Muestras: {T1:F3}, {T2:F3}, {T3:F3}, {T4:F3}, {T5:F3}")
        sb.AppendLine($"Media: {Tm:F3}")
        sb.AppendLine($"Incertidumbre: {Tsd:F3}")
        sb.AppendLine()

        sb.AppendLine("=== HUMEDAD ===")
        sb.AppendLine($"Muestras: {H1:F3}, {H2:F3}, {H3:F3}, {H4:F3}, {H5:F3}")
        sb.AppendLine($"Media: {Hm:F3}")
        sb.AppendLine($"Incertidumbre: {Hsd:F3}")
        sb.AppendLine()

        sb.AppendLine("=== FECHAS ===")
        sb.AppendLine($"Fecha Creación: {FechaCreacion:yyyy-MM-dd HH:mm:ss}")
        sb.AppendLine($"Última Actualización: {FechaActualizacion:yyyy-MM-dd HH:mm:ss}")

        Return sb.ToString()
    End Function

    Public Function ToJson() As String
        Dim json As New StringBuilder()
        json.Append("{")

        ' Usar CultureInfo.InvariantCulture para asegurar punto decimal
        Dim culture As System.Globalization.CultureInfo = System.Globalization.CultureInfo.InvariantCulture

        ' Propiedades básicas
        json.Append($"""id"": {Id},")
        json.Append($"""ensayoId"": {EnsayoId},")
        json.Append($"""codigoEnsayo"": ""{EscapeJsonString(CodigoEnsayo)}"",")

        ' Nodo A - Corrientes
        json.Append($"""na"": {Na},")
        json.Append($"""ia1"": {Ia1.ToString("F2", culture)},")
        json.Append($"""ia2"": {Ia2.ToString("F2", culture)},")
        json.Append($"""ia3"": {Ia3.ToString("F2", culture)},")
        json.Append($"""ia4"": {Ia4.ToString("F2", culture)},")
        json.Append($"""ia5"": {Ia5.ToString("F2", culture)},")
        json.Append($"""ia6"": {Ia6.ToString("F2", culture)},")
        json.Append($"""ia7"": {Ia7.ToString("F2", culture)},")
        json.Append($"""ia8"": {Ia8.ToString("F2", culture)},")
        json.Append($"""ia9"": {Ia9.ToString("F2", culture)},")
        json.Append($"""ia10"": {Ia10.ToString("F2", culture)},")
        json.Append($"""ima"": {Ima.ToString("F2", culture)},")
        json.Append($"""isda"": {Isda.ToString("F2", culture)},")

        ' Nodo B - Corrientes
        json.Append($"""nb"": {Nb},")
        json.Append($"""ib1"": {Ib1.ToString("F2", culture)},")
        json.Append($"""ib2"": {Ib2.ToString("F2", culture)},")
        json.Append($"""ib3"": {Ib3.ToString("F2", culture)},")
        json.Append($"""ib4"": {Ib4.ToString("F2", culture)},")
        json.Append($"""ib5"": {Ib5.ToString("F2", culture)},")
        json.Append($"""ib6"": {Ib6.ToString("F2", culture)},")
        json.Append($"""ib7"": {Ib7.ToString("F2", culture)},")
        json.Append($"""ib8"": {Ib8.ToString("F2", culture)},")
        json.Append($"""ib9"": {Ib9.ToString("F2", culture)},")
        json.Append($"""ib10"": {Ib10.ToString("F2", culture)},")
        json.Append($"""imb"": {Imb.ToString("F2", culture)},")
        json.Append($"""isdb"": {Isdb.ToString("F2", culture)},")

        ' Tensión
        json.Append($"""v1"": {V1.ToString("F2", culture)},")
        json.Append($"""v2"": {V2.ToString("F2", culture)},")
        json.Append($"""v3"": {V3.ToString("F2", culture)},")
        json.Append($"""v4"": {V4.ToString("F2", culture)},")
        json.Append($"""v5"": {V5.ToString("F2", culture)},")
        json.Append($"""v6"": {V6.ToString("F2", culture)},")
        json.Append($"""v7"": {V7.ToString("F2", culture)},")
        json.Append($"""v8"": {V8.ToString("F2", culture)},")
        json.Append($"""v9"": {V9.ToString("F2", culture)},")
        json.Append($"""v10"": {V10.ToString("F2", culture)},")
        json.Append($"""vm"": {Vm.ToString("F2", culture)},")
        json.Append($"""vsd"": {Vsd.ToString("F2", culture)},")

        ' Temperatura
        json.Append($"""t1"": {T1.ToString("F2", culture)},")
        json.Append($"""t2"": {T2.ToString("F2", culture)},")
        json.Append($"""t3"": {T3.ToString("F2", culture)},")
        json.Append($"""t4"": {T4.ToString("F2", culture)},")
        json.Append($"""t5"": {T5.ToString("F2", culture)},")
        json.Append($"""tm"": {Tm.ToString("F2", culture)},")
        json.Append($"""tsd"": {Tsd.ToString("F2", culture)},")

        ' Humedad
        json.Append($"""h1"": {H1.ToString("F2", culture)},")
        json.Append($"""h2"": {H2.ToString("F2", culture)},")
        json.Append($"""h3"": {H3.ToString("F2", culture)},")
        json.Append($"""h4"": {H4.ToString("F2", culture)},")
        json.Append($"""h5"": {H5.ToString("F2", culture)},")
        json.Append($"""hm"": {Hm.ToString("F2", culture)},")
        json.Append($"""hsd"": {Hsd.ToString("F2", culture)},")

        ' Fechas
        json.Append($"""fechaCreacion"": ""{FechaCreacion:yyyy-MM-ddTHH:mm:ss}"",")
        json.Append($"""fechaActualizacion"": ""{FechaActualizacion:yyyy-MM-ddTHH:mm:ss}""")

        json.Append("}")

        Return json.ToString()
    End Function

    ' Función auxiliar para escapar strings en JSON
    Private Function EscapeJsonString(value As String) As String
        If String.IsNullOrEmpty(value) Then Return ""

        Return value.Replace("""", "\""") _
               .Replace("\", "\\") _
               .Replace("/", "\/") _
               .Replace(vbCr, "\r") _
               .Replace(vbLf, "\n") _
               .Replace(vbTab, "\t") _
               .Replace(vbBack, "\b") _
               .Replace(Chr(12), "\f") ' Form feed
    End Function

#End Region

#Region "Constructor"
    Public Sub New()
        FechaCreacion = DateTime.Now
        FechaActualizacion = DateTime.Now

        ' Inicializar propiedades con valores por defecto
        Na = 0
        Nb = 0
    End Sub
#End Region

#Region "Métodos de Carga de Datos"
    Public Sub CargarDesdeNodo(nodo As NodoModel, tipoNodo As String)
        If nodo Is Nothing OrElse nodo.corriente.data Is Nothing Then Return

        Dim muestras = nodo.corriente.data

        If tipoNodo = "A" Then
            CargarMuestrasCorriente(muestras, "A")
        ElseIf tipoNodo = "B" Then
            CargarMuestrasCorriente(muestras, "B")
        End If
    End Sub

    Private Sub CargarMuestrasCorriente(muestras As List(Of Single), tipoNodo As String)
        If muestras Is Nothing Then Return

        ' Tomar las últimas 10 muestras o completar con el último valor disponible
        Dim muestrasArray(9) As Single
        Dim muestrasCount = Math.Min(muestras.Count, 10)

        For i As Integer = 0 To 9
            If i < muestrasCount Then
                muestrasArray(i) = muestras(muestras.Count - muestrasCount + i)
            ElseIf muestras.Count > 0 Then
                ' Completar con el último valor disponible
                muestrasArray(i) = muestras.Last()
            Else
                muestrasArray(i) = 0.0F
            End If
        Next

        If tipoNodo = "A" Then
            Ia1 = muestrasArray(0)
            Ia2 = muestrasArray(1)
            Ia3 = muestrasArray(2)
            Ia4 = muestrasArray(3)
            Ia5 = muestrasArray(4)
            Ia6 = muestrasArray(5)
            Ia7 = muestrasArray(6)
            Ia8 = muestrasArray(7)
            Ia9 = muestrasArray(8)
            Ia10 = muestrasArray(9)
        ElseIf tipoNodo = "B" Then
            Ib1 = muestrasArray(0)
            Ib2 = muestrasArray(1)
            Ib3 = muestrasArray(2)
            Ib4 = muestrasArray(3)
            Ib5 = muestrasArray(4)
            Ib6 = muestrasArray(5)
            Ib7 = muestrasArray(6)
            Ib8 = muestrasArray(7)
            Ib9 = muestrasArray(8)
            Ib10 = muestrasArray(9)
        End If
    End Sub

    Public Sub CargarDesdeTension(tension As TensionModel)
        If tension Is Nothing OrElse tension.data Is Nothing Then Return

        Dim muestras = tension.data
        Dim muestrasArray(9) As Single
        Dim muestrasCount = Math.Min(muestras.Count, 10)

        For i As Integer = 0 To 9
            If i < muestrasCount Then
                muestrasArray(i) = muestras(muestras.Count - muestrasCount + i)
            ElseIf muestras.Count > 0 Then
                muestrasArray(i) = muestras.Last()
            Else
                muestrasArray(i) = 0.0F
            End If
        Next

        V1 = muestrasArray(0)
        V2 = muestrasArray(1)
        V3 = muestrasArray(2)
        V4 = muestrasArray(3)
        V5 = muestrasArray(4)
        V6 = muestrasArray(5)
        V7 = muestrasArray(6)
        V8 = muestrasArray(7)
        V9 = muestrasArray(8)
        V10 = muestrasArray(9)
    End Sub

    Public Sub CargarDesdeSensor(sensor As SensorModel)
        If sensor Is Nothing Then Return

        ' Cargar temperatura (5 muestras)
        If sensor.temperatura.data IsNot Nothing Then
            Dim tempMuestras = sensor.temperatura.data
            Dim tempArray(4) As Single
            Dim tempCount = Math.Min(tempMuestras.Count, 5)

            For i As Integer = 0 To 4
                If i < tempCount Then
                    tempArray(i) = tempMuestras(tempMuestras.Count - tempCount + i)
                ElseIf tempMuestras.Count > 0 Then
                    tempArray(i) = tempMuestras.Last()
                Else
                    tempArray(i) = 0.0F
                End If
            Next

            T1 = tempArray(0)
            T2 = tempArray(1)
            T3 = tempArray(2)
            T4 = tempArray(3)
            T5 = tempArray(4)
        Else

        End If

        ' Cargar humedad (5 muestras)
        If sensor.humedad.data IsNot Nothing Then
            Dim humMuestras = sensor.humedad.data
            Dim humArray(4) As Single
            Dim humCount = Math.Min(humMuestras.Count, 5)

            For i As Integer = 0 To 4
                If i < humCount Then
                    humArray(i) = humMuestras(humMuestras.Count - humCount + i)
                ElseIf humMuestras.Count > 0 Then
                    humArray(i) = humMuestras.Last()
                Else
                    humArray(i) = 0.0F
                End If
            Next

            H1 = humArray(0)
            H2 = humArray(1)
            H3 = humArray(2)
            H4 = humArray(3)
            H5 = humArray(4)
        Else

        End If
    End Sub
#End Region

#Region "Métodos de Cálculo"

    ' --- SIMULADO: Decidir qué método usar ---
    Public Function CalcularIncertidumbresSimulado() As Boolean
        Try
            ' 1. Calcular para nodo A
            Dim muestrasA As Single() = {Ia1, Ia2, Ia3, Ia4, Ia5, Ia6, Ia7, Ia8, Ia9, Ia10}
            Ima = CalcularMedia(muestrasA)
            Isda = CalcularDesviacionEstandar(muestrasA, Ima)

            ' 2. Calcular para nodo B (si existe)
            If Nb > 0 Then
                Dim muestrasB As Single() = {Ib1, Ib2, Ib3, Ib4, Ib5, Ib6, Ib7, Ib8, Ib9, Ib10}
                Imb = CalcularMedia(muestrasB)
                Isdb = CalcularDesviacionEstandar(muestrasB, Imb)
            End If

            ' 3. Calcular para tensión
            Dim muestrasV As Single() = {V1, V2, V3, V4, V5, V6, V7, V8, V9, V10}
            Vm = CalcularMedia(muestrasV)
            Vsd = CalcularDesviacionEstandar(muestrasV, Vm)

            ' 4. Calcular para temperatura
            Dim muestrasT As Single() = {T1, T2, T3, T4, T5}
            Tm = CalcularMedia(muestrasT)
            Tsd = CalcularDesviacionEstandar(muestrasT, Tm)

            ' 5. Calcular para humedad
            Dim muestrasH As Single() = {H1, H2, H3, H4, H5}
            Hm = CalcularMedia(muestrasH)
            Hsd = CalcularDesviacionEstandar(muestrasH, Hm)

            ' 6. Aplicar factor de cobertura (k=2 para 95% de confianza)
            Isda *= 2
            Isdb *= 2
            Vsd *= 2
            Tsd *= 2
            Hsd *= 2

            FechaActualizacion = DateTime.Now
            Return True

        Catch ex As Exception
            Debug.WriteLine($"Error en cálculo de incertidumbres: {ex.Message}")
            Return False
        End Try

    End Function

    Private Function CalcularMedia(muestras As Single()) As Single
        If muestras Is Nothing OrElse muestras.Length = 0 Then Return 0.0F

        Dim suma As Single = 0
        Dim count As Integer = 0

        For Each valor In muestras
            If valor > 0 Then ' Solo considerar valores válidos
                suma += valor
                count += 1
            End If
        Next

        Return If(count > 0, suma / count, 0.0F)
    End Function

    Private Function CalcularDesviacionEstandar(muestras As Single(), media As Single) As Single
        If muestras Is Nothing OrElse muestras.Length < 2 Then Return 0.0F

        Dim sumatoria As Double = 0
        Dim count As Integer = 0

        For Each valor In muestras
            If valor > 0 Then ' Solo considerar valores válidos
                sumatoria += Math.Pow((valor - media), 2)
                count += 1
            End If
        Next

        If count > 1 Then
            Return CSng(Math.Sqrt(sumatoria / (count - 1)))
        Else
            Return 0.0F
        End If
    End Function



    ' --- PLANTILLA EXCEL: Decidir qué método usar ---
    Public Function CalcularIncertidumbresConExcel() As Boolean
        Dim excelApp As Application = Nothing
        Dim workbook As Workbook = Nothing
        Dim sheet As Worksheet = Nothing
        Dim tempFilePath As String = Nothing

        Try
            ' Verificar que la plantilla existe
            If String.IsNullOrEmpty(Routes.Instance.Template.Incertidumbres) OrElse
           Not System.IO.File.Exists(Routes.Instance.Template.Incertidumbres) Then
                Throw New Exception("Plantilla de incertidumbres no encontrada: " & Routes.Instance.Template.Incertidumbres)
            End If

            ' Paso 1: Crear copia temporal de la plantilla
            tempFilePath = CreateTempCopy(Routes.Instance.Template.Incertidumbres)
            If String.IsNullOrEmpty(tempFilePath) Then
                Throw New Exception("No se pudo crear la copia temporal de la plantilla")
            End If

            ' Paso 2: Inicializar Excel
            excelApp = New Application()
            excelApp.Visible = False ' Ocultar Excel para mejor performance
            excelApp.DisplayAlerts = False
            excelApp.ScreenUpdating = False

            ' Paso 3: Abrir la COPIA TEMPORAL
            workbook = excelApp.Workbooks.Open(tempFilePath)
            sheet = workbook.Sheets(1) ' Primera hoja

            ' Paso 4: Escribir datos en la plantilla
            EscribirDatosEnExcel(sheet)

            ' Paso 5: Forzar cálculo de Excel
            workbook.Application.Calculate()
            System.Threading.Thread.Sleep(1000) ' Dar tiempo para que Excel calcule

            ' Paso 6: Leer resultados
            LeerResultadosDesdeExcel(sheet)

            ' Paso 7: Guardar archivo de salida
            GuardarArchivoSalida(workbook)

            Return True

        Catch ex As Exception
            Debug.WriteLine($"Error calculando incertidumbres con Excel: {ex.Message}")
            Return False

        Finally
            ' ⚠️ LIBERACIÓN EN ORDEN CORRECTO - ESTO ES CLAVE ⚠️
            LiberarRecursosExcel(excelApp, workbook, sheet, tempFilePath)
        End Try
    End Function

    ' --- MÉTODOS AUXILIARES PARA EXCEL ---
    Private Function CreateTempCopy(originalPath As String) As String
        Try
            ' Usar carpeta temporal del sistema
            Dim tempDir As String = Path.GetTempPath()
            Dim fileName As String = $"incertidumbre_{Guid.NewGuid().ToString("N")}_{Path.GetFileName(originalPath)}"
            Dim tempFilePath As String = Path.Combine(tempDir, fileName)

            File.Copy(originalPath, tempFilePath, True)
            Return tempFilePath

        Catch ex As Exception
            Debug.WriteLine($"Error creando copia temporal: {ex.Message}")
            Return Nothing
        End Try
    End Function

    Private Sub EscribirDatosEnExcel(sheet As Worksheet)
        ' Determinar las columnas basado en los números de nodo
        Dim colNodoA As String = ObtenerColumnaExcel(Na)
        Dim colNodoB As String = If(Nb > 0, ObtenerColumnaExcel(Nb), "")

        ' Escribir corrientes nodo A
        If Not String.IsNullOrEmpty(colNodoA) Then
            EscribirDatosEnRango(sheet, $"{colNodoA}4", {
                Ia1, Ia2, Ia3, Ia4, Ia5,
                Ia6, Ia7, Ia8, Ia9, Ia10
            })
        End If

        ' Escribir corrientes nodo B (si existe)
        If Not String.IsNullOrEmpty(colNodoB) Then
            EscribirDatosEnRango(sheet, $"{colNodoB}4", {
                Ib1, Ib2, Ib3, Ib4, Ib5,
                Ib6, Ib7, Ib8, Ib9, Ib10
            })
        End If

        ' Escribir tensión
        EscribirDatosEnRango(sheet, "R4", {
            V1, V2, V3, V4, V5,
            V6, V7, V8, V9, V10
        })

        ' Escribir temperatura (5 muestras)
        EscribirDatosEnRango(sheet, "T4", {
            T1, T2, T3, T4, T5
        })

        ' Escribir humedad (5 muestras)
        EscribirDatosEnRango(sheet, "V4", {
            H1, H2, H3, H4, H5
        })
    End Sub

    Private Sub LeerResultadosDesdeExcel(sheet As Worksheet)
        ' Determinar las columnas basado en los números de nodo
        Dim colNodoA As String = ObtenerColumnaExcel(Na)
        Dim colNodoB As String = If(Nb > 0, ObtenerColumnaExcel(Nb), "")

        ' Leer resultados para nodo A
        If Not String.IsNullOrEmpty(colNodoA) Then
            Ima = ObtenerValorCelda(sheet, $"{colNodoA}14") ' Media
            Isda = ObtenerValorCelda(sheet, $"{colNodoA}15") ' Incertidumbre expandida
        End If

        ' Leer resultados para nodo B (si existe)
        If Not String.IsNullOrEmpty(colNodoB) Then
            Imb = ObtenerValorCelda(sheet, $"{colNodoB}14")
            Isdb = ObtenerValorCelda(sheet, $"{colNodoB}15")
        End If

        ' Leer resultados para tensión
        Vm = ObtenerValorCelda(sheet, "R14")
        Vsd = ObtenerValorCelda(sheet, "R15")

        ' Leer resultados para temperatura
        Tm = ObtenerValorCelda(sheet, "T14")
        Tsd = ObtenerValorCelda(sheet, "T15")

        ' Leer resultados para humedad
        Hm = ObtenerValorCelda(sheet, "V14")
        Hsd = ObtenerValorCelda(sheet, "V15")
    End Sub

    Private Sub GuardarArchivoSalida(workbook As Workbook)
        Try
            Dim outputDir = Path.Combine(Routes.Instance.Folder.Exportaciones, "Incertidumbres")
            If Not Directory.Exists(outputDir) Then
                Directory.CreateDirectory(outputDir)
            End If

            Dim outputFile = Path.Combine(outputDir, $"Incertidumbre_{CodigoEnsayo}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx")
            workbook.SaveAs(outputFile)
            FileOut = outputFile

        Catch ex As Exception
            Debug.WriteLine($"Error guardando archivo de salida: {ex.Message}")
        End Try
    End Sub

    Private Sub LiberarRecursosExcel(excelApp As Application, workbook As Workbook, sheet As Worksheet, tempFilePath As String)
        Try
            ' 1. Liberar worksheet
            If sheet IsNot Nothing Then
                Marshal.ReleaseComObject(sheet)
                sheet = Nothing
            End If

            ' 2. Cerrar workbook
            If workbook IsNot Nothing Then
                workbook.Close(False) ' No guardar cambios en el temporal
                Marshal.ReleaseComObject(workbook)
                workbook = Nothing
            End If

            ' 3. Cerrar Excel
            If excelApp IsNot Nothing Then
                excelApp.Quit()
                Marshal.ReleaseComObject(excelApp)
                excelApp = Nothing
            End If

            ' 4. Eliminar archivo temporal
            If Not String.IsNullOrEmpty(tempFilePath) AndAlso File.Exists(tempFilePath) Then
                Try
                    File.Delete(tempFilePath)
                Catch deleteEx As Exception
                    Debug.WriteLine($"Error eliminando archivo temporal: {deleteEx.Message}")
                End Try
            End If

        Catch ex As Exception
            Debug.WriteLine($"Error liberando recursos Excel: {ex.Message}")
        Finally
            ' Forzar garbage collection
            GC.Collect()
            GC.WaitForPendingFinalizers()
            GC.Collect()
        End Try
    End Sub

    Private Function ObtenerColumnaExcel(numeroNodo As Integer) As String
        If numeroNodo <= 0 Then Return ""
        Dim columnas As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
        If numeroNodo <= columnas.Length Then
            Return columnas(numeroNodo - 1).ToString()
        Else
            Dim primeraLetra As Integer = (numeroNodo - 1) \ 26
            Dim segundaLetra As Integer = (numeroNodo - 1) Mod 26
            Return $"{columnas(primeraLetra - 1)}{columnas(segundaLetra)}"
        End If
    End Function

    Private Sub EscribirDatosEnRango(sheet As Worksheet, celdaInicio As String, datos As Single())
        For i As Integer = 0 To datos.Length - 1
            sheet.Range($"{celdaInicio}").Offset(i, 0).Value = datos(i)
        Next
    End Sub

    Private Function ObtenerValorCelda(sheet As Worksheet, direccionCelda As String) As Single
        Try
            Dim rango = sheet.Range(direccionCelda)
            Dim valor = rango.Value
            If valor IsNot Nothing AndAlso IsNumeric(valor) Then
                Return Convert.ToSingle(valor)
            End If
        Catch ex As Exception
            Debug.WriteLine($"Error leyendo celda {direccionCelda}: {ex.Message}")
        End Try
        Return 0.0F
    End Function



#End Region

#Region "Métodos de Base de Datos"
    Public Function Guardar() As Boolean
        Try
            Dim db As New DatabaseMySQL()
            ' Verificar si ya existe un registro para este ensayo
            Dim existe = ExisteRegistroEnsayo(db)

            If existe Then
                ' Actualizar registro existente
                Return ActualizarRegistro(db)
            Else
                ' Insertar nuevo registro
                Return InsertarRegistro(db)
            End If

        Catch ex As Exception
            Debug.WriteLine($"Error guardando incertidumbres en BD: {ex.Message}")
            Return False
        End Try
    End Function

    Private Function ExisteRegistroEnsayo(db As DatabaseMySQL) As Boolean
        Dim query = $"SELECT id FROM tbl_incertidumbres_ensayo WHERE ensayoid = {EnsayoId}"
        Return db.Get(query) AndAlso db.Count() > 0
    End Function

    Private Function InsertarRegistro(db As DatabaseMySQL) As Boolean
        Dim fields As New List(Of String) From {
        "ensayoid", "na", "ia1", "ia2", "ia3", "ia4", "ia5", "ia6", "ia7", "ia8", "ia9", "ia10",
        "Ima", "Isda", "nb", "ib1", "ib2", "ib3", "ib4", "ib5", "ib6", "ib7", "ib8", "ib9", "ib10",
        "Imb", "Isdb", "v1", "v2", "v3", "v4", "v5", "v6", "v7", "v8", "v9", "v10", "Vm", "Vsd",
        "t1", "t2", "t3", "t4", "t5", "Tm", "Tsd", "h1", "h2", "h3", "h4", "h5", "Hm", "Hsd"
    }

        Dim values As New List(Of String) From {
        EnsayoId.ToString(), Na.ToString(),
        Ia1.ToString("F3"), Ia2.ToString("F3"), Ia3.ToString("F3"), Ia4.ToString("F3"), Ia5.ToString("F3"),
        Ia6.ToString("F3"), Ia7.ToString("F3"), Ia8.ToString("F3"), Ia9.ToString("F3"), Ia10.ToString("F3"),
        Ima.ToString("F3"), Isda.ToString("F3"), Nb.ToString(),
        Ib1.ToString("F3"), Ib2.ToString("F3"), Ib3.ToString("F3"), Ib4.ToString("F3"), Ib5.ToString("F3"),
        Ib6.ToString("F3"), Ib7.ToString("F3"), Ib8.ToString("F3"), Ib9.ToString("F3"), Ib10.ToString("F3"),
        Imb.ToString("F3"), Isdb.ToString("F3"),
        V1.ToString("F3"), V2.ToString("F3"), V3.ToString("F3"), V4.ToString("F3"), V5.ToString("F3"),
        V6.ToString("F3"), V7.ToString("F3"), V8.ToString("F3"), V9.ToString("F3"), V10.ToString("F3"),
        Vm.ToString("F3"), Vsd.ToString("F3"),
        T1.ToString("F3"), T2.ToString("F3"), T3.ToString("F3"), T4.ToString("F3"), T5.ToString("F3"),
        Tm.ToString("F3"), Tsd.ToString("F3"),
        H1.ToString("F3"), H2.ToString("F3"), H3.ToString("F3"), H4.ToString("F3"), H5.ToString("F3"),
        Hm.ToString("F3"), Hsd.ToString("F3")
    }

        Dim affectedRows = db.Insert("tbl_incertidumbres_ensayo", fields, values).ExecuteNonQuery()
        Return affectedRows > 0
    End Function

    Private Function ActualizarRegistro(db As DatabaseMySQL) As Boolean
        ' Usar el patrón Fluent de tu DatabaseMySQL para construir el UPDATE
        db.Update("tbl_incertidumbres_ensayo").
            Set("na", Na.ToString()).
            Set("ia1", Ia1.ToString("F3")).
            Set("ia2", Ia2.ToString("F3")).
            Set("ia3", Ia3.ToString("F3")).
            Set("ia4", Ia4.ToString("F3")).
            Set("ia5", Ia5.ToString("F3")).
            Set("ia6", Ia6.ToString("F3")).
            Set("ia7", Ia7.ToString("F3")).
            Set("ia8", Ia8.ToString("F3")).
            Set("ia9", Ia9.ToString("F3")).
            Set("ia10", Ia10.ToString("F3")).
            Set("Ima", Ima.ToString("F3")).
            Set("Isda", Isda.ToString("F3")).
            Set("nb", Nb.ToString()).
            Set("ib1", Ib1.ToString("F3")).
            Set("ib2", Ib2.ToString("F3")).
            Set("ib3", Ib3.ToString("F3")).
            Set("ib4", Ib4.ToString("F3")).
            Set("ib5", Ib5.ToString("F3")).
            Set("ib6", Ib6.ToString("F3")).
            Set("ib7", Ib7.ToString("F3")).
            Set("ib8", Ib8.ToString("F3")).
            Set("ib9", Ib9.ToString("F3")).
            Set("ib10", Ib10.ToString("F3")).
            Set("Imb", Imb.ToString("F3")).
            Set("Isdb", Isdb.ToString("F3")).
            Set("v1", V1.ToString("F3")).
            Set("v2", V2.ToString("F3")).
            Set("v3", V3.ToString("F3")).
            Set("v4", V4.ToString("F3")).
            Set("v5", V5.ToString("F3")).
            Set("v6", V6.ToString("F3")).
            Set("v7", V7.ToString("F3")).
            Set("v8", V8.ToString("F3")).
            Set("v9", V9.ToString("F3")).
            Set("v10", V10.ToString("F3")).
            Set("Vm", Vm.ToString("F3")).
            Set("Vsd", Vsd.ToString("F3")).
            Set("t1", T1.ToString("F3")).
            Set("t2", T2.ToString("F3")).
            Set("t3", T3.ToString("F3")).
            Set("t4", T4.ToString("F3")).
            Set("t5", T5.ToString("F3")).
            Set("Tm", Tm.ToString("F3")).
            Set("Tsd", Tsd.ToString("F3")).
            Set("h1", H1.ToString("F3")).
            Set("h2", H2.ToString("F3")).
            Set("h3", H3.ToString("F3")).
            Set("h4", H4.ToString("F3")).
            Set("h5", H5.ToString("F3")).
            Set("Hm", Hm.ToString("F3")).
            Set("Hsd", Hsd.ToString("F3")).
            Set("fupdated", "NOW()").
            Where("ensayoid", "=", EnsayoId.ToString())

        Dim affectedRows = db.ExecuteNonQuery()
        Return affectedRows > 0
    End Function
#End Region

#Region "Métodos de Utilidad"
    Public Function ObtenerCorrienteFormateada(nodo As String) As String
        Dim media As Single = 0
        Dim incertidumbre As Single = 0

        If nodo = "A" Then
            media = Ima
            incertidumbre = Isda
        ElseIf nodo = "B" Then
            media = Imb
            incertidumbre = Isdb
        End If

        Return $"{media:F2} ± {incertidumbre:F2}"
    End Function

    Public Function ObtenerTensionFormateada() As String
        Return $"{Vm:F1} ± {Vsd:F1} kV"
    End Function

    Public Function ObtenerTemperaturaFormateada() As String
        Return $"{Tm:F1} ± {Tsd:F1} °C"
    End Function

    Public Function ObtenerHumedadFormateada() As String
        Return $"{Hm:F1} ± {Hsd:F1} %"
    End Function

    Private Sub NotifyPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
    End Sub

#End Region

End Class
