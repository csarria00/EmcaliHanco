Imports IGT.Equipos.Hanco.HancoDomain

Public Class EnsayosFormView
    Inherits Form

    Private ReadOnly _model As EnsayosModel
    Private ReadOnly _nodosUtilizados As List(Of Integer)
    Private _cargandoDatos As Boolean = False

    Public Property NodoASelected As Integer? = Nothing
    Public Property NodoBSelected As Integer? = Nothing

    Public Sub New(model As EnsayosModel, nodosUtilizados As List(Of Integer))
        InitializeComponent()
        _model = model
        _nodosUtilizados = If(nodosUtilizados, New List(Of Integer)())
        ConfigureForm()
    End Sub

    Private Sub ConfigureForm()
        Text = $"Configurar Ensayo - {_model.Codigo}"

        ' Mostrar datos del EPP
        LbElemento.Text = _model.CodigoElemento
        LbClase.Text = _model.ClaseElemento
        LbTension.Text = _model.TensionElemento
        LbMarca.Text = _model.MarcaElemento
        LbAtributo.Text = _model.AtributoEspecifico

        ' Configurar nodos disponibles y comportamiento según tipo
        CargarNodosDisponibles()

        ' Configurar eventos
        AddHandler BtnGuardar.Click, AddressOf BtnGuardar_Click
        AddHandler BtnCerrar.Click, Sub(s, e) DialogResult = DialogResult.Cancel
    End Sub

    Private Sub CargarNodosDisponibles()
        _cargandoDatos = True
        Try
            CbNodoA.Items.Clear()
            CbNodoB.Items.Clear()

            Dim nodosDisponibles As New List(Of Integer)()
            Dim tipo = _model.TipoEPP?.Trim()

            Select Case tipo
                Case "Guantes", "Botas"
                    ' Todos los nodos del 1 al 8 que no tengan EPP (hasEpp = False)
                    For n = 1 To 8
                        Dim nodoModel = HancoModel.Instance.nodos(n - 1)
                        If nodoModel Is Nothing OrElse Not nodoModel.hasEpp Then
                            nodosDisponibles.Add(n)
                        End If
                    Next
                    ' Mostrar segundo combobox para pares
                    CbNodoB.Visible = True
                    If Me.Controls.ContainsKey("LbNodoBDomain") Then Me.Controls("LbNodoBDomain").Visible = True

                Case "Mantas", "Cobertores"
                    ' Sólo nodos 2 y 6 si no tienen EPP
                    For Each n In New Integer() {2, 6}
                        Dim nodoModel = HancoModel.Instance.nodos(n - 1)
                        If nodoModel Is Nothing OrElse Not nodoModel.hasEpp Then
                            nodosDisponibles.Add(n)
                        End If
                    Next
                    ' Ocultar el segundo combobox para estos tipos
                    CbNodoB.Visible = False
                    If Me.Controls.ContainsKey("LbNodoBDomain") Then Me.Controls("LbNodoBDomain").Visible = False

                Case Else
                    For n = 1 To 8
                        Dim nodoModel = HancoModel.Instance.nodos(n - 1)
                        If nodoModel Is Nothing OrElse Not nodoModel.hasEpp Then
                            nodosDisponibles.Add(n)
                        End If
                    Next
                    CbNodoB.Visible = True
                    If Me.Controls.ContainsKey("LbNodoBDomain") Then Me.Controls("LbNodoBDomain").Visible = True
            End Select

            ' Cargar nodos en ambos combobox (si están ocultos no importa, se rellenan para cuando se muestren)
            nodosDisponibles = nodosDisponibles.OrderBy(Function(x) x).ToList()
            For Each nodo In nodosDisponibles
                CbNodoA.Items.Add(nodo)
                CbNodoB.Items.Add(nodo)
            Next

            ' Selecciones por defecto (con comprobaciones de bounds)
            If tipo = "Guantes" OrElse tipo = "Botas" Then
                If CbNodoA.Items.Count >= 2 Then
                    CbNodoA.SelectedIndex = 0
                    ' elegir el siguiente distinto para B
                    If CbNodoB.Items.Count >= 2 Then
                        CbNodoB.SelectedIndex = 1
                    ElseIf CbNodoB.Items.Count = 1 Then
                        CbNodoB.SelectedIndex = 0
                    Else
                        CbNodoB.SelectedIndex = -1
                    End If
                ElseIf CbNodoA.Items.Count = 1 Then
                    CbNodoA.SelectedIndex = 0
                    CbNodoB.SelectedIndex = -1
                Else
                    CbNodoA.SelectedIndex = -1
                    CbNodoB.SelectedIndex = -1
                End If
            Else
                ' Mantas/Cobertores: seleccionar primer disponible en A y ocultar B
                If CbNodoA.Items.Count > 0 Then CbNodoA.SelectedIndex = 0 Else CbNodoA.SelectedIndex = -1
                CbNodoB.SelectedIndex = -1
            End If

            ' Mapear selecciones iniciales a propiedades
            NodoASelected = If(CbNodoA.SelectedIndex >= 0, CType(CbNodoA.SelectedItem, Integer?), Nothing)
            NodoBSelected = If(CbNodoB.SelectedIndex >= 0 AndAlso CbNodoB.Visible, CType(CbNodoB.SelectedItem, Integer?), Nothing)

            ' Re-registrar eventos de forma segura
            RemoveHandler CbNodoA.SelectedIndexChanged, AddressOf Nodos_SelectedIndexChanged
            RemoveHandler CbNodoB.SelectedIndexChanged, AddressOf Nodos_SelectedIndexChanged
            AddHandler CbNodoA.SelectedIndexChanged, AddressOf Nodos_SelectedIndexChanged
            AddHandler CbNodoB.SelectedIndexChanged, AddressOf Nodos_SelectedIndexChanged
        Finally
            _cargandoDatos = False
        End Try
    End Sub

    Private Sub Nodos_SelectedIndexChanged(sender As Object, e As EventArgs)
        If _cargandoDatos Then Return

        Dim cb As ComboBox = DirectCast(sender, ComboBox)

        If cb Is CbNodoA Then
            NodoASelected = If(cb.SelectedIndex >= 0, CType(cb.SelectedItem, Integer?), Nothing)
        ElseIf cb Is CbNodoB Then
            NodoBSelected = If(cb.SelectedIndex >= 0, CType(cb.SelectedItem, Integer?), Nothing)
        End If

        ' Validar nodos iguales para pares
        If (_model.TipoEPP = "Guantes" OrElse _model.TipoEPP = "Botas") _
           AndAlso NodoASelected.HasValue AndAlso NodoBSelected.HasValue AndAlso NodoASelected = NodoBSelected Then
            MessageBox.Show("Para pares (Guantes/Botas) los nodos A y B deben ser diferentes", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ' reset the last changed combobox
            If cb Is CbNodoA Then
                cb.SelectedIndex = -1
                NodoASelected = Nothing
            Else
                cb.SelectedIndex = -1
                NodoBSelected = Nothing
            End If
        End If
    End Sub

    ' --- cambio principal: asegurar lectura de selección justo antes de validar/aceptar ---
    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs)
        ' Mapear selección actual desde comboboxes para evitar depender de eventos
        NodoASelected = If(CbNodoA.SelectedIndex >= 0, CType(CbNodoA.SelectedItem, Integer?), Nothing)
        NodoBSelected = If(CbNodoB.Visible AndAlso CbNodoB.SelectedIndex >= 0, CType(CbNodoB.SelectedItem, Integer?), Nothing)

        If ValidarFormulario() Then
            DialogResult = DialogResult.OK
            Close()
        End If
    End Sub
    ' -------------------------------------------------------------------------------

    Private Function ValidarFormulario() As Boolean
        ' Validar que al menos un nodo esté seleccionado
        If Not NodoASelected.HasValue AndAlso Not NodoBSelected.HasValue Then
            MessageBox.Show("Debe seleccionar al menos un nodo", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim tipo = _model.TipoEPP

        If tipo = "Guantes" OrElse tipo = "Botas" Then
            If Not NodoASelected.HasValue OrElse Not NodoBSelected.HasValue Then
                MessageBox.Show("Para guantes/botas debe seleccionar ambos nodos", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
            If NodoASelected = NodoBSelected Then
                MessageBox.Show("Los nodos no pueden ser iguales", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        Else
            ' Mantas/Cobertores: sólo NodoA obligatorio
            If Not NodoASelected.HasValue Then
                MessageBox.Show("Debe seleccionar un nodo", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        End If

        Return True
    End Function

    Private Sub EnsayosFormView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub
End Class
