Imports System.ComponentModel
Imports System.Data
Imports IGT.Equipos.Core

Public Class AtributoFormView
    Inherits Form

    Private ReadOnly _modo As App.CrudType = App.CrudType.Create
    Private ReadOnly _tipoAtributo As EPPModel.TipoAtributo
    Private ReadOnly _tipoElementoId As Integer
    Private ReadOnly _valorActual As String
    Private _editando As Boolean = False
    Private _idRegistro As Integer = 0

#Region "Constructor"
    Public Sub New(modo As App.CrudType, tipoAtributo As EPPModel.TipoAtributo, tipoElementoId As EPPModel.TipoEpp, Optional valorActual As String = "")
        InitializeComponent()

        _modo = modo
        _tipoAtributo = tipoAtributo
        _tipoElementoId = tipoElementoId
        _valorActual = If(modo = App.CrudType.Create, "", valorActual)
        _editando = If(modo = App.CrudType.Create, False, True)

        ConfigurarFormulario()
    End Sub

    Private Sub ConfigurarFormulario()
        ' Configurar título y etiquetas según el tipo de atributo
        Select Case _tipoAtributo

            ' Guantes
            Case EPPModel.TipoAtributo.Longitud
                Text = If(_editando, "Editar Longitud", "Nueva Longitud")
                LbAtributo.Text = "Longitud (mm):"
                LbDescripcion.Text = "Descripción de la longitud:"
            Case EPPModel.TipoAtributo.Talla
                Text = If(_editando, "Editar Talla", "Nueva Talla")
                LbAtributo.Text = "Talla:"
                LbDescripcion.Text = "Descripción de la talla:"
            Case EPPModel.TipoAtributo.Contorno
                Text = If(_editando, "Editar Contorno", "Nuevo Contorno")
                LbAtributo.Text = "Contorno (cm):"
                LbDescripcion.Text = "Descripción del contorno:"


            ' Mantas
            Case EPPModel.TipoAtributo.Largo
                Text = If(_editando, "Editar Largo", "Nuevo Largo")
                LbAtributo.Text = "Largo (cm):"
                LbDescripcion.Text = "Descripción del largo:"
            Case EPPModel.TipoAtributo.Ancho
                Text = If(_editando, "Editar Ancho", "Nuevo Ancho")
                LbAtributo.Text = "Ancho (cm):"
                LbDescripcion.Text = "Descripción del ancho:"
            Case EPPModel.TipoAtributo.Separacion
                Text = If(_editando, "Editar Separación", "Nueva Separación")
                LbAtributo.Text = "Separación (mm):"
                LbDescripcion.Text = "Descripción de la separación:"
            Case EPPModel.TipoAtributo.Forma
                Text = If(_editando, "Editar Forma", "Nueva Forma")
                LbAtributo.Text = "Forma:"
                LbDescripcion.Text = "Descripción de la forma:"
            Case EPPModel.TipoAtributo.Espesor
                Text = If(_editando, "Editar Espesor", "Nuevo Espesor")
                LbAtributo.Text = "Espesor (mm):"
                LbDescripcion.Text = "Descripción del espesor:"
            Case EPPModel.TipoAtributo.Estilo
                Text = If(_editando, "Editar Estilo", "Nuevo Estilo")
                LbAtributo.Text = "Estilo:"
                LbDescripcion.Text = "Descripción del estilo:"
            Case EPPModel.TipoAtributo.Elongacion
                Text = If(_editando, "Editar Elongación", "Nueva Elongación")
                LbAtributo.Text = "Elongación (%):"
                LbDescripcion.Text = "Descripción de la elongación:"
            Case EPPModel.TipoAtributo.Calibre
                Text = If(_editando, "Editar Calibre", "Nuevo Calibre")
                LbAtributo.Text = "Calibre:"
                LbDescripcion.Text = "Descripción del calibre:"


            ' Botas
            Case EPPModel.TipoAtributo.Especimen
                Text = If(_editando, "Editar Especimen", "Nuevo Especimen")
                LbAtributo.Text = "Especimen:"
                LbDescripcion.Text = "Descripción del especimen:"
            Case EPPModel.TipoAtributo.Impedancia
                Text = If(_editando, "Editar Impedancia", "Nueva Impedancia")
                LbAtributo.Text = "Impedancia (Ω):"
                LbDescripcion.Text = "Descripción de la impedancia:"
            Case EPPModel.TipoAtributo.Material
                Text = If(_editando, "Editar Material", "Nuevo Material")
                LbAtributo.Text = "Material:"
                LbDescripcion.Text = "Descripción del material:"


            ' Cobertores
            Case EPPModel.TipoAtributo.Diametro
                Text = If(_editando, "Editar Diámetro", "Nuevo Diámetro")
                LbAtributo.Text = "Diámetro (mm):"
                LbDescripcion.Text = "Descripción del diámetro:"
            Case EPPModel.TipoAtributo.Peso
                Text = If(_editando, "Editar Peso", "Nuevo Peso")
                LbAtributo.Text = "Peso (kg):"
                LbDescripcion.Text = "Descripción del peso:"
            Case EPPModel.TipoAtributo.Estremo
                Text = If(_editando, "Editar Estremo", "Nuevo Estremo")
                LbAtributo.Text = "Estremo:"
                LbDescripcion.Text = "Descripción del estremo:"
            Case EPPModel.TipoAtributo.Empalme
                Text = If(_editando, "Editar Empalme", "Nuevo Empalme")
                LbAtributo.Text = "Empalme:"
                LbDescripcion.Text = "Descripción del empalme:"


            ' Tipos especiales
            Case EPPModel.TipoAtributo.Color
                Text = If(_editando, "Editar Color", "Nuevo Color")
                LbAtributo.Text = "Color:"
                LbDescripcion.Text = "Descripción del color:"
            Case EPPModel.TipoAtributo.Marca
                Text = If(_editando, "Editar Marca", "Nueva Marca")
                LbAtributo.Text = "Marca:"
                LbDescripcion.Text = "Descripción de la marca:"
            Case EPPModel.TipoAtributo.EstadoEPP
                Text = If(_editando, "Editar Estado", "Nuevo Estado")
                LbAtributo.Text = "Estado:"
                LbDescripcion.Text = "Descripción del estado:"
        End Select

        LbDescripcion.Text = "Descripción:"

        ' Configurar controles según el tipo de atributo
        Select Case _tipoAtributo
            Case EPPModel.TipoAtributo.Longitud, EPPModel.TipoAtributo.Contorno,
                 EPPModel.TipoAtributo.Largo, EPPModel.TipoAtributo.Ancho,
                 EPPModel.TipoAtributo.Separacion, EPPModel.TipoAtributo.Espesor,
                 EPPModel.TipoAtributo.Elongacion, EPPModel.TipoAtributo.Impedancia,
                 EPPModel.TipoAtributo.Diametro, EPPModel.TipoAtributo.Peso
        End Select

        ' Establecer valor actual si estamos editando
        If _editando Then
            TxtAtributoValue.Text = _valorActual
            CargarDescripcion()
        End If

        ' Configurar botones
        BtnGuardar.Text = If(_editando, "Actualizar", "Guardar")
    End Sub
#End Region

#Region "Métodos de carga de datos"
    Private Sub CargarDescripcion()
        Dim db As New DatabaseMySQL()
        Dim query As String = ""

        ' Para atributos especiales (color, marca, estado)
        If _tipoAtributo = EPPModel.TipoAtributo.Color OrElse
           _tipoAtributo = EPPModel.TipoAtributo.Marca OrElse
           _tipoAtributo = EPPModel.TipoAtributo.EstadoEPP Then

            Dim tabla As String = ""
            Select Case _tipoAtributo
                Case EPPModel.TipoAtributo.Color : tabla = "tbl_colores"
                Case EPPModel.TipoAtributo.Marca : tabla = "tbl_marcas"
                Case EPPModel.TipoAtributo.EstadoEPP : tabla = "tbl_estados_elemento"
            End Select

            query = $"SELECT descripcion FROM {App.DatabaseName}{tabla} WHERE nombre = '{_valorActual.Replace("'", "''")}'"

            If db.Get(query) AndAlso db.Count() > 0 Then
                TxtDescripcion.Text = db.Data(0)("descripcion").ToString()
            End If
        Else
            ' Para atributos normales
            query = $"
                SELECT ta.descripcion 
                FROM {App.DatabaseName}tbl_tipos_atributo ta
                WHERE ta.nombre = '{_tipoAtributo.ToString().ToLower()}' 
                AND ta.tipo_elemento_id = {_tipoElementoId}"

            If db.Get(query) AndAlso db.Count() > 0 Then
                TxtDescripcion.Text = db.Data(0)("descripcion").ToString()
            End If
        End If
    End Sub
#End Region

#Region "Eventos del formulario"
    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If ValidarFormulario() Then
            If _tipoAtributo = EPPModel.TipoAtributo.Color OrElse
               _tipoAtributo = EPPModel.TipoAtributo.Marca OrElse
               _tipoAtributo = EPPModel.TipoAtributo.EstadoEPP Then
                GuardarAtributoEspecial()
            Else
                GuardarAtributoNormal()
            End If
        End If
    End Sub

    'Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
    '    DialogResult = DialogResult.Cancel
    '    Close()
    'End Sub
#End Region

#Region "Métodos de guardado"
    Private Sub GuardarAtributoNormal()
        Dim db As New DatabaseMySQL()
        Dim nombreAtributo = _tipoAtributo.ToString().ToLower()
        Dim valor = TxtAtributoValue.Text.Trim()
        Dim descripcion = TxtDescripcion.Text.Trim()

        Try
            ' 1. Verificar si el tipo de atributo ya existe
            Dim queryTipoAtributo = $"
                SELECT id 
                FROM {App.DatabaseName}tbl_tipos_atributo 
                WHERE nombre = '{nombreAtributo}' 
                AND tipo_elemento_id = {_tipoElementoId}"

            Dim tipoAtributoId As Integer = 0

            If db.Get(queryTipoAtributo) AndAlso db.Count() > 0 Then
                tipoAtributoId = Convert.ToInt32(db.Data(0)("id"))

                ' Actualizar descripción del tipo de atributo
                If Not String.IsNullOrEmpty(descripcion) Then
                    Dim updateQuery = $"
                        UPDATE {App.DatabaseName}tbl_tipos_atributo 
                        SET descripcion = '{descripcion.Replace("'", "''")}'
                        WHERE id = {tipoAtributoId}"
                    db.Get(updateQuery)
                End If
            Else
                ' Crear nuevo tipo de atributo
                Dim insertQuery = $"
                    INSERT INTO {App.DatabaseName}tbl_tipos_atributo 
                    (tipo_elemento_id, nombre, descripcion, tipo_dato) 
                    VALUES ({_tipoElementoId}, '{nombreAtributo}', '{descripcion.Replace("'", "''")}', 'texto')"

                If db.Get(insertQuery) Then
                    tipoAtributoId = db.GetLastInsertId()
                Else
                    MessageBox.Show("Error al crear el tipo de atributo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
            End If



            ' 2. Verificar si el valor ya existe para este tipo de atributo
            If _editando Then
                ' En modo edición, permitir guardar con el mismo nombre
                DialogResult = DialogResult.OK
                Close()
            Else
                ' En modo creación, verificar que no exista
                Dim queryValorExistente = $"
                    SELECT id 
                    FROM {App.DatabaseName}tbl_atributos_elemento 
                    WHERE atributo_tipo_id = {tipoAtributoId} 
                    AND valor = '{valor.Replace("'", "''")}'"

                If db.Get(queryValorExistente) AndAlso db.Count() > 0 Then
                    MessageBox.Show($"El valor '{valor}' ya existe para este atributo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    DialogResult = DialogResult.OK
                    Close()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show($"Error al guardar el atributo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GuardarAtributoEspecial()
        Dim db As New DatabaseMySQL()
        Dim nombre = TxtAtributoValue.Text.Trim()
        Dim descripcion = TxtDescripcion.Text.Trim()
        Dim tabla As String = ""
        Dim campoId As String = ""

        Select Case _tipoAtributo
            Case EPPModel.TipoAtributo.Color
                tabla = "tbl_colores"
                campoId = "id"
            Case EPPModel.TipoAtributo.Marca
                tabla = "tbl_marcas"
                campoId = "id"
            Case EPPModel.TipoAtributo.EstadoEPP
                tabla = "tbl_estados_elemento"
                campoId = "id"
        End Select

        Try
            If _editando Then
                ' Modo edición - Actualizar registro existente
                Dim queryActualizar = $"
                    UPDATE {App.DatabaseName}{tabla} 
                    SET nombre = '{nombre.Replace("'", "''")}', 
                        descripcion = '{descripcion.Replace("'", "''")}'
                    WHERE nombre = '{_valorActual.Replace("'", "''")}'"

                If db.Get(queryActualizar) Then
                    DialogResult = DialogResult.OK
                    Close()
                Else
                    MessageBox.Show("Error al actualizar el registro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Else
                ' Modo creación - Insertar nuevo registro
                ' Primero verificar si ya existe
                Dim queryExistente = $"
                    SELECT {campoId} 
                    FROM {App.DatabaseName}{tabla} 
                    WHERE nombre = '{nombre.Replace("'", "''")}'"

                If db.Get(queryExistente) AndAlso db.Count() > 0 Then
                    MessageBox.Show($"El {_tipoAtributo.ToString().ToLower()} '{nombre}' ya existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    Dim queryInsertar = $"
                        INSERT INTO {App.DatabaseName}{tabla} 
                        (nombre, descripcion) 
                        VALUES ('{nombre.Replace("'", "''")}', '{descripcion.Replace("'", "''")}')"

                    If db.Get(queryInsertar) Then
                        DialogResult = DialogResult.OK
                        Close()
                    Else
                        MessageBox.Show("Error al crear el registro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
#End Region

#Region "Validación"
    Private Function ValidarFormulario() As Boolean
        If String.IsNullOrWhiteSpace(TxtAtributoValue.Text) Then
            MessageBox.Show("Debe ingresar un valor para el atributo", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtAtributoValue.Focus()
            Return False
        End If

        ' Validaciones específicas por tipo de atributo
        Select Case _tipoAtributo
            Case EPPModel.TipoAtributo.Longitud, EPPModel.TipoAtributo.Contorno,
                 EPPModel.TipoAtributo.Largo, EPPModel.TipoAtributo.Ancho,
                 EPPModel.TipoAtributo.Separacion, EPPModel.TipoAtributo.Espesor,
                 EPPModel.TipoAtributo.Elongacion, EPPModel.TipoAtributo.Impedancia,
                 EPPModel.TipoAtributo.Diametro, EPPModel.TipoAtributo.Peso

                If Not IsNumeric(TxtAtributoValue.Text) Then
                    MessageBox.Show("Debe ingresar un valor numérico", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    TxtAtributoValue.Focus()
                    Return False
                End If
        End Select

        Return True
    End Function
#End Region

#Region "Propiedades públicas"
    Public ReadOnly Property ValorAtributo As String
        Get
            Return TxtAtributoValue.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property DescripcionAtributo As String
        Get
            Return TxtDescripcion.Text.Trim()
        End Get
    End Property
#End Region
End Class