Imports System.ComponentModel
Imports System.IO
Imports System.Text
Imports System.Linq
Imports System.Drawing
Imports System.Threading.Tasks
Imports IGT.Equipos.Core
Imports IGT.Equipos.Hanco.HancoDomain

Public Class EnsayosContentView
    Private dbEnsayos As DatabaseMySQL = New DatabaseMySQL()
    Private currentFilter As String = String.Empty
    Private currentSortColumn As String = String.Empty
    Private currentSortDirection As SortOrder = SortOrder.None

    Private _codeFont As Font = Nothing
    Private ReadOnly _codeForeColor As Color = Color.Blue

    Private Async Sub EnsayosContentView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If DataGridView1 IsNot Nothing Then
            _codeFont = New Font(DataGridView1.Font, FontStyle.Bold)
            AddHandler DataGridView1.DataError, AddressOf DataGridView1_DataError
        Else
            _codeFont = New Font(Me.Font, FontStyle.Bold)
        End If

        CargarTiposEPP()
        Await CargarEnsayosAsync(False)
    End Sub

    Private Sub CargarTiposEPP()
        CbTipoEPP.Items.Clear()
        CbTipoEPP.Items.AddRange({"Guantes", "Mantas", "Botas", "Cobertores"})
        CbTipoEPP.SelectedIndex = 0
    End Sub

    Private Async Sub CbTipoEPP_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbTipoEPP.SelectedIndexChanged
        If CbTipoEPP.SelectedItem IsNot Nothing Then
            Await CargarEnsayosAsync(False)
        End If
    End Sub

    ''' <summary>
    ''' Carga datos desde la BD. Si mantenerEstado = True reaplica filtro/orden/selección/scroll.
    ''' </summary>
    Private Async Function CargarEnsayosAsync(Optional mantenerEstado As Boolean = False) As Task
        Try
            Dim selectedIds As New List(Of Integer)
            Dim firstDisplayed As Integer = -1
            Dim sortColName As String = String.Empty
            Dim sortDir As SortOrder = SortOrder.None

            If DataGridView1 IsNot Nothing Then
                selectedIds = GetSelectedIds()
                Try
                    firstDisplayed = If(DataGridView1.FirstDisplayedScrollingRowIndex >= 0, DataGridView1.FirstDisplayedScrollingRowIndex, -1)
                Catch
                    firstDisplayed = -1
                End Try
                If DataGridView1.SortedColumn IsNot Nothing Then
                    sortColName = DataGridView1.SortedColumn.Name
                    sortDir = DataGridView1.SortOrder
                End If
            End If

            If Not mantenerEstado Then
                currentFilter = String.Empty
                currentSortColumn = "ÚLTIMA ACTUALIZACIÓN"
                currentSortDirection = SortOrder.Descending
            End If

            Dim tipoSeleccionado = If(CbTipoEPP.SelectedItem IsNot Nothing, CbTipoEPP.SelectedItem.ToString(), "Guantes")

            dbEnsayos = New DatabaseMySQL()
            Dim ok As Boolean = False
            Dim dt As DataTable = Nothing
            Await Task.Run(Sub()
                               ' Si el wrapper soporta Where(...) se usa; si no, se puede cambiar a SQL manual
                               ok = dbEnsayos.Select($"{App.DatabaseName}vw_ensayos").Where("TIPO_ELEMENTO", "=", tipoSeleccionado).Get()
                               If ok Then dt = dbEnsayos.Data()
                           End Sub)

            If Not ok OrElse dt Is Nothing Then
                Dim detalle = If(dbEnsayos.Exception IsNot Nothing, dbEnsayos.Exception.Message, "Desconocido")
                MessageBox.Show($"Error al cargar ensayos: {detalle}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If DataGridView1 IsNot Nothing Then
                DataGridView1.SuspendLayout()
                Try
                    DataGridView1.DataSource = Nothing
                    DataGridView1.DataSource = dt.DefaultView
                    ConfigurarColumnas()
                Finally
                    DataGridView1.ResumeLayout()
                End Try

                If mantenerEstado AndAlso Not String.IsNullOrWhiteSpace(currentFilter) Then
                    Try
                        Dim dv = DirectCast(DataGridView1.DataSource, DataView)
                        dv.RowFilter = currentFilter
                    Catch
                    End Try
                End If
            End If

            ' Reaplicar orden (cliente-side) con fallback a Última actualización descendente
            Dim applyCol = If(Not String.IsNullOrEmpty(sortColName), sortColName, If(DataGridView1 IsNot Nothing AndAlso DataGridView1.Columns.Contains("ÚLTIMA ACTUALIZACIÓN"), "ÚLTIMA ACTUALIZACIÓN", String.Empty))
            If Not String.IsNullOrEmpty(applyCol) AndAlso DataGridView1.Columns.Contains(applyCol) Then
                Dim col = DataGridView1.Columns(applyCol)
                Try
                    If sortDir = SortOrder.Ascending Then
                        DataGridView1.Sort(col, ListSortDirection.Ascending)
                        currentSortColumn = applyCol
                        currentSortDirection = SortOrder.Ascending
                    ElseIf sortDir = SortOrder.Descending Then
                        DataGridView1.Sort(col, ListSortDirection.Descending)
                        currentSortColumn = applyCol
                        currentSortDirection = SortOrder.Descending
                    Else
                        If String.Equals(currentSortColumn, "ÚLTIMA ACTUALIZACIÓN", StringComparison.OrdinalIgnoreCase) AndAlso DataGridView1.Columns.Contains("ÚLTIMA ACTUALIZACIÓN") Then
                            Dim lastCol = DataGridView1.Columns("ÚLTIMA ACTUALIZACIÓN")
                            DataGridView1.Sort(lastCol, ListSortDirection.Descending)
                            currentSortColumn = "ÚLTIMA ACTUALIZACIÓN"
                            currentSortDirection = SortOrder.Descending
                        End If
                    End If
                Catch
                End Try
            End If

            ' Restaurar selección y scroll
            RestoreSelection(selectedIds)
            If firstDisplayed >= 0 AndAlso DataGridView1.Rows.Count > 0 AndAlso firstDisplayed < DataGridView1.Rows.Count Then
                Try
                    DataGridView1.FirstDisplayedScrollingRowIndex = firstDisplayed
                Catch
                End Try
            End If

        Catch ex As Exception
            MessageBox.Show("Error al cargar ensayos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Sub ConfigurarColumnas()
        If DataGridView1 Is Nothing Then Return

        Dim cols As New List(Of Object())
        cols.Add({"ID", 50, False})
        cols.Add({"ÚLTIMA ACTUALIZACIÓN", 140, True})
        cols.Add({"CÓDIGO DEL ENSAYO", 140, True})
        cols.Add({"ID DE LA SOLICITUD", 50, False})
        cols.Add({"CÓDIGO DE LA SOLICITUD", 140, True})
        cols.Add({"ESTADO DEL ENSAYO", 120, True})
        cols.Add({"ID DEL ELEMENTO", 50, False})
        cols.Add({"CÓDIGO DEL ELEMENTO", 140, True})
        cols.Add({"CLASE DEL ELEMENTO", 100, True})
        cols.Add({"TENSIÓN DEL ELEMENTO", 100, True})
        cols.Add({"TIPO_ELEMENTO", 100, False})
        cols.Add({"ATRIBUTO ESPECÍFICO", 120, True})
        cols.Add({"CORRIENTE DE FALLA", 100, True})
        cols.Add({"POSICIÓN NODO A", 80, True})
        cols.Add({"RESULTADO NODO A", 120, True})
        cols.Add({"POSICIÓN NODO B", 80, True})
        cols.Add({"RESULTADO NODO B", 120, True})
        cols.Add({"TENSIÓN", 80, True})
        cols.Add({"FECHA DE CREACIÓN", 120, True})

        For Each colDef In cols
            If DataGridView1.Columns.Contains(colDef(0)) Then
                With DataGridView1.Columns(colDef(0))
                    .HeaderText = CStr(colDef(0))
                    .Visible = CBool(colDef(2))
                    If CInt(colDef(1)) > 0 Then .Width = CInt(colDef(1))
                End With
            End If
        Next

        If DataGridView1.Columns.Contains("ÚLTIMA ACTUALIZACIÓN") Then
            DataGridView1.Columns("ÚLTIMA ACTUALIZACIÓN").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
            DataGridView1.Columns("ÚLTIMA ACTUALIZACIÓN").SortMode = DataGridViewColumnSortMode.Automatic
        End If

        For Each keyCol In {"CÓDIGO DEL ENSAYO", "CÓDIGO DE LA SOLICITUD", "CÓDIGO DEL ELEMENTO"}
            If DataGridView1.Columns.Contains(keyCol) Then
                DataGridView1.Columns(keyCol).SortMode = DataGridViewColumnSortMode.Automatic
            End If
        Next

        ' Ocultar columnas de ID (primarias/foráneas) de forma robusta:
        For Each dgvc As DataGridViewColumn In DataGridView1.Columns
            Try
                Dim colName = If(dgvc.Name, String.Empty)
                Dim hdr = If(dgvc.HeaderText, String.Empty).ToUpperInvariant()

                ' 1) Name contiene "_id" o termina en "id" (ej. solicitud_id, elemento_id)
                If Not String.IsNullOrWhiteSpace(colName) Then
                    Dim ln = colName.ToLowerInvariant()
                    If String.Equals(colName, "ID", StringComparison.OrdinalIgnoreCase) OrElse ln.Contains("_id") OrElse ln.EndsWith("id") Then
                        dgvc.Visible = False
                        Continue For
                    End If
                End If

                ' 2) Header contiene la palabra independiente "ID" (ej. "ID DE LA SOLICITUD", "ID")
                Dim headerParts = hdr.Split(New Char() {" "c, "_"c, "-"c}, StringSplitOptions.RemoveEmptyEntries)
                If headerParts.Any(Function(p) String.Equals(p, "ID", StringComparison.OrdinalIgnoreCase)) Then
                    dgvc.Visible = False
                    Continue For
                End If

            Catch
            End Try
        Next
    End Sub

    Private Sub DataGridView1_DataError(sender As Object, e As DataGridViewDataErrorEventArgs)
        Try
            e.ThrowException = False
            e.Cancel = True
        Catch
        End Try
    End Sub

    Private Function GetSelectedIds() As List(Of Integer)
        Dim ids As New List(Of Integer)
        Try
            If DataGridView1 Is Nothing Then Return ids
            For Each r As DataGridViewRow In DataGridView1.SelectedRows
                If r Is Nothing OrElse r.IsNewRow Then Continue For
                If DataGridView1.Columns.Contains("ID") Then
                    Dim v = r.Cells("ID").Value
                    If v IsNot Nothing AndAlso Not IsDBNull(v) Then
                        Dim id As Integer
                        If Integer.TryParse(Convert.ToString(v), id) Then ids.Add(id)
                    End If
                End If
            Next
        Catch
        End Try
        Return ids
    End Function

    Private Sub RestoreSelection(ids As List(Of Integer))
        Try
            If DataGridView1 Is Nothing OrElse ids Is Nothing OrElse ids.Count = 0 Then Return
            DataGridView1.ClearSelection()
            For Each row As DataGridViewRow In DataGridView1.Rows
                If row Is Nothing OrElse row.IsNewRow Then Continue For
                If DataGridView1.Columns.Contains("ID") Then
                    Dim v = row.Cells("ID").Value
                    If v IsNot Nothing AndAlso Not IsDBNull(v) Then
                        Dim id As Integer
                        If Integer.TryParse(Convert.ToString(v), id) AndAlso ids.Contains(id) Then
                            row.Selected = True
                        End If
                    End If
                End If
            Next
        Catch
        End Try
    End Sub

    Private Sub TbBuscar_TextChanged(sender As Object, e As EventArgs) Handles TbBuscar.TextChanged
        AplicarFiltro(TbBuscar.Text.Trim())
    End Sub

    Private Sub AplicarFiltro(textoBusqueda As String)
        If DataGridView1 Is Nothing OrElse DataGridView1.DataSource Is Nothing Then Return

        If String.IsNullOrEmpty(textoBusqueda) Then
            currentFilter = String.Empty
            If TypeOf DataGridView1.DataSource Is DataView Then
                DirectCast(DataGridView1.DataSource, DataView).RowFilter = String.Empty
            End If
            Return
        End If

        Dim filterExp As New StringBuilder()
        For Each col As DataGridViewColumn In DataGridView1.Columns
            If col Is Nothing Then Continue For
            If col.ValueType Is GetType(String) AndAlso col.Visible Then
                If filterExp.Length > 0 Then filterExp.Append(" OR ")
                filterExp.AppendFormat("[{0}] LIKE '%{1}%'", col.HeaderText, textoBusqueda.Replace("'", "''"))
            End If
        Next

        currentFilter = filterExp.ToString()
        If TypeOf DataGridView1.DataSource Is DataView Then
            Try
                DirectCast(DataGridView1.DataSource, DataView).RowFilter = currentFilter
            Catch ex As Exception
                Debug.WriteLine("AplicarFiltro RowFilter error: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting
        Try
            Dim dgv = DirectCast(sender, DataGridView)
            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.ColumnIndex >= dgv.Columns.Count Then Return

            Dim hdr = dgv.Columns(e.ColumnIndex).HeaderText

            If String.Equals(hdr, "CÓDIGO DEL ENSAYO", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(hdr, "CÓDIGO DE LA SOLICITUD", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(hdr, "CÓDIGO DEL ELEMENTO", StringComparison.OrdinalIgnoreCase) Then
                If _codeFont IsNot Nothing Then e.CellStyle.Font = _codeFont
                e.CellStyle.ForeColor = _codeForeColor
            End If

            If String.Equals(hdr, "ESTADO DEL ENSAYO", StringComparison.OrdinalIgnoreCase) Then
                Dim val = Convert.ToString(dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value)
                If String.Equals(val, "PENDIENTE", StringComparison.OrdinalIgnoreCase) Then
                    e.CellStyle.BackColor = App.BackColorWarning
                    e.CellStyle.ForeColor = App.ForeColorWarning
                ElseIf String.Equals(val, "REALIZADO", StringComparison.OrdinalIgnoreCase) Then
                    e.CellStyle.BackColor = App.BackColorSuccess
                    e.CellStyle.ForeColor = App.ForeColorSuccess
                End If
            End If

            If String.Equals(hdr, "RESULTADO NODO A", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(hdr, "RESULTADO NODO B", StringComparison.OrdinalIgnoreCase) Then
                Dim val = Convert.ToString(dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value).Trim().ToUpper()
                If val = "C" Then
                    e.CellStyle.BackColor = App.BackColorSuccess
                    e.CellStyle.ForeColor = App.ForeColorSuccess
                ElseIf val = "NC" Then
                    e.CellStyle.BackColor = App.BackColorError
                    e.CellStyle.ForeColor = App.ForeColorError
                End If
            End If

            ' Llamada helper para colorear "última actualización" si existe (extensión en proyecto)
            Try
                dgv.LastUpdateColor("ÚLTIMA ACTUALIZACIÓN", sender, e)
            Catch
            End Try

        Catch
        End Try
    End Sub

    Private Async Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        Await CargarEnsayosAsync(True)
    End Sub

    ' Apertura del formulario de configuración desde el menú contextual (BtnConfigEnsayo)
    Private Async Sub BtnConfigEnsayo_Click(sender As Object, e As EventArgs) Handles BtnConfigEnsayo.Click
        Try
            If DataGridView1 Is Nothing OrElse DataGridView1.SelectedRows.Count = 0 Then
                MessageBox.Show("Seleccione un ensayo para configurar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            For Each row As DataGridViewRow In DataGridView1.SelectedRows
                If Not DataGridView1.Columns.Contains("ID") Then
                    MessageBox.Show("No se encontró la columna ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                Dim idVal = row.Cells("ID").Value
                If idVal Is Nothing OrElse IsDBNull(idVal) Then
                    MessageBox.Show("ID inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
                Dim ensayoId As Integer = Convert.ToInt32(idVal)

                ' Extraer código de solicitud directamente desde la fila si existe (seguro y fiable)
                Dim codigoSolicitudRow As String = String.Empty
                If DataGridView1.Columns.Contains("CÓDIGO DE LA SOLICITUD") Then
                    Try
                        Dim c = row.Cells("CÓDIGO DE LA SOLICITUD").Value
                        If c IsNot Nothing Then codigoSolicitudRow = c.ToString().Trim()
                    Catch
                    End Try
                End If

                Dim model As New EnsayosModel()
                Dim loaded As Boolean = False
                Try
                    Logger.Instance.Write($"EnsayosContentView: intentando cargar ensayo Id={ensayoId}", LogModel.LogType.Info)
                    loaded = Await model.ObtenerEnsayoPorIdAsync(ensayoId)
                Catch ex As Exception
                    Dim msg = $"Error obteniendo ensayo Id={ensayoId}: {ex.Message}"
                    Debug.WriteLine(msg)
                    Logger.Instance.Write(msg & Environment.NewLine & ex.StackTrace, LogModel.LogType.Error)
                    MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End Try

                If Not loaded Then
                    Dim msg = $"No se pudo cargar el ensayo (ID={ensayoId}). La consulta no devolvió filas."
                    Debug.WriteLine(msg)
                    Logger.Instance.Write(msg, LogModel.LogType.Info)
                    MessageBox.Show($"{msg}{Environment.NewLine}Verifica que el ID coincide con la base de datos o que la vista vw_ensayos contiene ese registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                If model.EstadoId = 5 Then
                    MessageBox.Show("Este ensayo ya está marcado como REALIZADO y no puede configurarse.", "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Dim currentModulo = HancoModel.Instance.currentModulo
                Dim tipo = model.TipoEPP?.Trim()
                Dim permitido As Boolean = False
                Try
                    Select Case currentModulo
                        Case ModuloModel.Selector.Guantes
                            If String.Equals(tipo, "Guantes", StringComparison.OrdinalIgnoreCase) Then permitido = True
                        Case ModuloModel.Selector.Mantas
                            If String.Equals(tipo, "Mantas", StringComparison.OrdinalIgnoreCase) OrElse
                               String.Equals(tipo, "Botas", StringComparison.OrdinalIgnoreCase) OrElse
                               String.Equals(tipo, "Cobertores", StringComparison.OrdinalIgnoreCase) Then
                                permitido = True
                            End If
                        Case Else
                            permitido = False
                    End Select
                Catch
                    permitido = False
                End Try

                If Not permitido Then
                    MessageBox.Show($"No se puede configurar un ensayo de tipo '{tipo}' con el módulo actual '{currentModulo}'. Cambia el módulo del equipo o selecciona otro ensayo.", "Módulo incompatible", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' preparar lista de nodos ocupados
                Dim nodosOcupados As New List(Of Integer)
                For i As Integer = 0 To HancoModel.Instance.nodos.Count - 1
                    Dim n = HancoModel.Instance.nodos(i)
                    If n IsNot Nothing AndAlso n.EnsayoConfig IsNot Nothing AndAlso n.EnsayoConfig.Epp IsNot Nothing AndAlso Not String.IsNullOrEmpty(n.EnsayoConfig.Epp.CodigoCompleto) Then
                        nodosOcupados.Add(i + 1)
                    End If
                Next

                ' Si todos los nodos están ocupados no continuar
                If nodosOcupados.Count >= HancoModel.Instance.nodos.Count Then
                    MessageBox.Show("Todos los nodos están ocupados. No es posible asignar más EPPs.", "Nodos ocupados", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Using f As New EnsayosFormView(model, nodosOcupados)
                    If f.ShowDialog() = DialogResult.OK Then
                        Dim mainForm = Application.OpenForms.OfType(Of Main)().FirstOrDefault()
                        Dim chartContent As ChartContentView = Nothing
                        Dim hancoContent As HancoContentView = Nothing
                        If mainForm IsNot Nothing Then
                            chartContent = DirectCast(mainForm.contents(Main.Content.ChartCorrientes), ChartContentView)
                            hancoContent = DirectCast(mainForm.contents(Main.Content.Hanco), HancoContentView)
                        End If

                        Dim na = f.NodoASelected
                        Dim nb = f.NodoBSelected

                        If String.Equals(model.TipoEPP, "Guantes", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(model.TipoEPP, "Botas", StringComparison.OrdinalIgnoreCase) Then
                            If Not na.HasValue OrElse Not nb.HasValue OrElse na.Value = nb.Value Then
                                MessageBox.Show("Para pares debe seleccionar dos nodos diferentes", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Return
                            End If

                            Dim nodoA = na.Value
                            Dim nodoB = nb.Value
                            Dim aEsIzq = nodoA < nodoB

                            Dim cfgA As New EnsayoConfigModel() With {
                                .Id = model.Id,
                                .Codigo = model.Codigo,
                                .SolicitudId = model.SolicitudId,
                                .ElementoId = model.ElementoId,
                                .NodoA = nodoA,
                                .NodoB = nodoB,
                                .Epp = New HancoDomain.EppModel() With {
                                    .Codigo = model.CodigoElemento,
                                    .Tipo = model.TipoEPP,
                                    .Clase = model.ClaseElemento,
                                    .Tension = model.TensionElemento,
                                    .Marca = model.MarcaElemento,
                                    .AtributoEspecifico = model.AtributoEspecifico,
                                    .CorrienteFalla = model.CorrienteFalla
                                }
                            }

                            ' Usar primero el código de solicitud proveniente de la fila (DataGridView)
                            If Not String.IsNullOrWhiteSpace(codigoSolicitudRow) Then
                                cfgA.SolicitudCodigo = codigoSolicitudRow
                            Else
                                ' Fallback: intentar propiedades comunes del modelo
                                Dim sol = String.Empty
                                Try
                                    sol = If(ReflectPropertyValue(model, "CodigoSolicitud"), String.Empty)
                                    If String.IsNullOrWhiteSpace(sol) Then sol = If(ReflectPropertyValue(model, "SolicitudCodigo"), String.Empty)
                                Catch
                                End Try
                                cfgA.SolicitudCodigo = If(String.IsNullOrWhiteSpace(sol), model.SolicitudId.ToString(), sol)
                            End If

                            Dim cfgB = cfgA.Clone()
                            cfgB.NodoA = nodoA
                            cfgB.NodoB = nodoB
                            cfgB.Epp = New HancoDomain.EppModel() With {
                                .Codigo = model.CodigoElemento,
                                .Tipo = model.TipoEPP,
                                .Clase = model.ClaseElemento,
                                .Tension = model.TensionElemento,
                                .Marca = model.MarcaElemento,
                                .AtributoEspecifico = model.AtributoEspecifico,
                                .CorrienteFalla = model.CorrienteFalla
                            }

                            If aEsIzq Then
                                cfgA.Epp.CodigoCompleto = $"{model.CodigoElemento}-I"
                                cfgB.Epp.CodigoCompleto = $"{model.CodigoElemento}-D"
                            Else
                                cfgA.Epp.CodigoCompleto = $"{model.CodigoElemento}-D"
                                cfgB.Epp.CodigoCompleto = $"{model.CodigoElemento}-I"
                            End If

                            HancoModel.Instance.nodos(nodoA - 1).EnsayoConfig = cfgA
                            HancoModel.Instance.nodos(nodoA - 1).isBusy = True
                            HancoModel.Instance.nodos(nodoA - 1).hasEpp = True

                            HancoModel.Instance.nodos(nodoB - 1).EnsayoConfig = cfgB
                            HancoModel.Instance.nodos(nodoB - 1).isBusy = True
                            HancoModel.Instance.nodos(nodoB - 1).hasEpp = True

                            ' Establecer targets
                            Dim corrienteTarget As Single = 0.0F
                            Dim tensionTarget As Single = 0.0F
                            Try
                                If Not String.IsNullOrWhiteSpace(model.CorrienteFalla) Then
                                    Dim tmp As Single
                                    If Single.TryParse(model.CorrienteFalla, tmp) Then corrienteTarget = tmp / 10
                                End If
                            Catch
                            End Try
                            Try
                                If Not String.IsNullOrWhiteSpace(model.TensionElemento) Then
                                    Dim tmp2 As Single
                                    If Single.TryParse(model.TensionElemento, tmp2) Then tensionTarget = tmp2 / 10
                                End If
                            Catch
                            End Try

                            If corrienteTarget > 0 Then
                                HancoModel.Instance.nodos(nodoA - 1).corriente.target = corrienteTarget
                                HancoModel.Instance.nodos(nodoB - 1).corriente.target = corrienteTarget
                            End If
                            If tensionTarget > 0 Then
                                HancoModel.Instance.tension.target = tensionTarget
                            End If

                            ' Refrescar UI
                            If Application.OpenForms.OfType(Of Main)().Any() Then
                                Dim main = Application.OpenForms.OfType(Of Main)().First()
                                main.ActualizarInfoNodos()
                            End If

                            If chartContent IsNot Nothing Then
                                chartContent.SetNodeTitle(nodoA, cfgA.Epp.CodigoCompleto)
                                chartContent.SetNodeTitle(nodoB, cfgB.Epp.CodigoCompleto)
                            End If

                        Else
                            ' individuales
                            If na.HasValue Then
                                Dim nodo = na.Value
                                Dim cfg As New EnsayoConfigModel() With {
                                    .Id = model.Id,
                                    .Codigo = model.Codigo,
                                    .SolicitudId = model.SolicitudId,
                                    .ElementoId = model.ElementoId,
                                    .NodoA = nodo,
                                    .Epp = New HancoDomain.EppModel() With {
                                        .Codigo = model.CodigoElemento,
                                        .CodigoCompleto = model.CodigoElemento,
                                        .Tipo = model.TipoEPP,
                                        .Clase = model.ClaseElemento,
                                        .Tension = model.TensionElemento,
                                        .Marca = model.MarcaElemento,
                                        .AtributoEspecifico = model.AtributoEspecifico,
                                        .CorrienteFalla = model.CorrienteFalla
                                    }
                                }

                                If Not String.IsNullOrWhiteSpace(codigoSolicitudRow) Then
                                    cfg.SolicitudCodigo = codigoSolicitudRow
                                Else
                                    Dim sol = String.Empty
                                    Try
                                        sol = If(ReflectPropertyValue(model, "CodigoSolicitud"), String.Empty)
                                        If String.IsNullOrWhiteSpace(sol) Then sol = If(ReflectPropertyValue(model, "SolicitudCodigo"), String.Empty)
                                    Catch
                                    End Try
                                    cfg.SolicitudCodigo = If(String.IsNullOrWhiteSpace(sol), model.SolicitudId.ToString(), sol)
                                End If

                                HancoModel.Instance.nodos(nodo - 1).EnsayoConfig = cfg
                                HancoModel.Instance.nodos(nodo - 1).isBusy = True
                                HancoModel.Instance.nodos(nodo - 1).hasEpp = True
                                If chartContent IsNot Nothing Then chartContent.SetNodeTitle(nodo, cfg.Epp.CodigoCompleto)
                            End If

                            If nb.HasValue AndAlso (Not na.HasValue OrElse nb.Value <> na.Value) Then
                                Dim nodo = nb.Value
                                Dim cfg As New EnsayoConfigModel() With {
                                    .Id = model.Id,
                                    .Codigo = model.Codigo,
                                    .SolicitudId = model.SolicitudId,
                                    .ElementoId = model.ElementoId,
                                    .NodoA = nodo,
                                    .Epp = New HancoDomain.EppModel() With {
                                        .Codigo = model.CodigoElemento,
                                        .CodigoCompleto = model.CodigoElemento,
                                        .Tipo = model.TipoEPP,
                                        .Clase = model.ClaseElemento,
                                        .Tension = model.TensionElemento,
                                        .Marca = model.MarcaElemento,
                                        .AtributoEspecifico = model.AtributoEspecifico,
                                        .CorrienteFalla = model.CorrienteFalla
                                    }
                                }

                                If Not String.IsNullOrWhiteSpace(codigoSolicitudRow) Then
                                    cfg.SolicitudCodigo = codigoSolicitudRow
                                Else
                                    Dim sol = String.Empty
                                    Try
                                        sol = If(ReflectPropertyValue(model, "CodigoSolicitud"), String.Empty)
                                        If String.IsNullOrWhiteSpace(sol) Then sol = If(ReflectPropertyValue(model, "SolicitudCodigo"), String.Empty)
                                    Catch
                                    End Try
                                    cfg.SolicitudCodigo = If(String.IsNullOrWhiteSpace(sol), model.SolicitudId.ToString(), sol)
                                End If

                                HancoModel.Instance.nodos(nodo - 1).EnsayoConfig = cfg
                                HancoModel.Instance.nodos(nodo - 1).isBusy = True
                                HancoModel.Instance.nodos(nodo - 1).hasEpp = True
                                If chartContent IsNot Nothing Then chartContent.SetNodeTitle(nodo, cfg.Epp.CodigoCompleto)
                            End If
                        End If

                        ' Forzar refresco de HancoContentView (colores/valores)
                        If hancoContent IsNot Nothing Then
                            hancoContent.UpdateAllDisplays()
                        End If

                        ' refrescar etiquetas en Main
                        If Application.OpenForms.OfType(Of Main)().Any() Then
                            Dim main = Application.OpenForms.OfType(Of Main)().First()
                            main.ActualizarInfoNodos()
                        End If

                        App.Toast("Asignación completada")
                    End If
                End Using
            Next

            MessageBox.Show("Configuración de ensayos completada", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"Error al abrir configuración del ensayo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Helper reflectivo simple para obtener string property
    Private Function ReflectPropertyValue(obj As Object, propName As String) As String
        Try
            If obj Is Nothing Then Return String.Empty
            Dim pi = obj.GetType().GetProperty(propName)
            If pi Is Nothing Then Return String.Empty
            Dim val = pi.GetValue(obj)
            Return If(val IsNot Nothing, val.ToString(), String.Empty)
        Catch
            Return String.Empty
        End Try
    End Function

    Private Sub DataGridView1_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.ColumnHeaderMouseClick
        Try
            Dim col = DataGridView1.Columns(e.ColumnIndex)
            currentSortColumn = col.Name
            currentSortDirection = DataGridView1.SortOrder
        Catch
        End Try
    End Sub

End Class

