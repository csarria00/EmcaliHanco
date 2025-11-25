'Public Class EmpresaFormPresenter
'    Inherits Presenter

'    Private model As EmpresaModel
'    Private view As IEmpresaFormView

'    Sub New(view As IEmpresaFormView)
'        Me.model = New EmpresaModel
'        Me.view = view
'    End Sub

'    Public Overrides Sub Init()

'    End Sub

'    Public Async Function Validar(view As EmpresaFormView, model As EmpresaModel) As Task(Of Boolean)
'        Dim this = view
'        Dim flag As Boolean = True
'        Dim message As String = "Campos requeridos"


'        If model.codigo = "" Then
'            this.Label17.ForeColor = App.ForeColorError
'            flag = False
'        Else
'            this.Label17.ForeColor = App.DefaultLabelForeColor
'        End If

'        If model.empresa = "" Then
'            this.Label9.ForeColor = App.ForeColorError
'            flag = False
'        Else
'            this.Label9.ForeColor = App.DefaultLabelForeColor
'        End If

'        If model.razonsocial = "" Then
'            this.Label10.ForeColor = App.ForeColorError
'            flag = False
'        Else
'            this.Label10.ForeColor = App.DefaultLabelForeColor
'        End If

'        If model.nit = "" Then
'            this.Label11.ForeColor = App.ForeColorError
'            flag = False
'        Else
'            this.Label11.ForeColor = App.DefaultLabelForeColor
'        End If

'        If model.telefono2 = "" Then
'            this.Label12.ForeColor = App.ForeColorError
'            flag = False
'        Else
'            this.Label12.ForeColor = App.DefaultLabelForeColor
'        End If

'        If model.direccion = "" Then
'            this.Label13.ForeColor = App.ForeColorError
'            flag = False
'        Else
'            this.Label13.ForeColor = App.DefaultLabelForeColor
'        End If

'        If model.ciudad = "" Then
'            this.Label14.ForeColor = App.ForeColorError
'            flag = False
'        Else
'            this.Label14.ForeColor = App.DefaultLabelForeColor
'        End If

'        If model.departamento = "" Then
'            this.Label15.ForeColor = App.ForeColorError
'            flag = False
'        Else
'            this.Label15.ForeColor = App.DefaultLabelForeColor
'        End If

'        If model.pais = "" Then
'            this.Label16.ForeColor = App.ForeColorError
'            flag = False
'        Else
'            this.Label16.ForeColor = App.DefaultLabelForeColor
'        End If

'        Await Task.Delay(1)
'        If flag = False Then App.ShowMessage(this.NotifyLayout, message, App.MessageType.Error)
'        Return flag
'    End Function

'    Public Async Function Crear(view As EmpresaFormView, model As EmpresaModel) As Task(Of Boolean)
'        Dim this = view
'        Dim db As New Database
'        Dim table As String = "tbl_empresas"


'        'Si el código de empresa ya existe NO se puede guardar el nuevo item
'        If (Await db.Exists(table, "codigo", model.codigo)) Then
'            this.Label17.ForeColor = App.ForeColorError
'            App.ShowMessage(this.NotifyLayout, "El código de la empresa " + ChrW(34) + model.codigo + ChrW(34) + " ya se encuentra registrado", App.MessageType.Error)
'            Return False
'        Else
'            this.Label17.ForeColor = App.DefaultLabelForeColor
'        End If


'        'Si el NIT de empresa ya existe NO se puede guardar el nuevo item
'        If (Await db.Exists(table, "nit", model.nit)) = True Then
'            this.Label11.ForeColor = App.ForeColorError
'            App.ShowMessage(this.NotifyLayout, "El NIT " + ChrW(34) + model.nit + ChrW(34) + " ya se encuentra registrado", App.MessageType.Error)
'            Return False
'        Else
'            this.Label11.ForeColor = App.DefaultLabelForeColor
'        End If


'        Dim fields As New List(Of String)
'        Dim values As New List(Of String)

'        fields.Add("codigo")
'        values.Add(model.codigo)
'        fields.Add("empresa")
'        values.Add(model.empresa)
'        fields.Add("razonsocial")
'        values.Add(model.razonsocial)
'        fields.Add("nit")
'        values.Add(model.nit)
'        fields.Add("telefono")
'        values.Add(model.telefono2)
'        fields.Add("ciudad")
'        values.Add(model.ciudad)
'        fields.Add("direccion")
'        values.Add(model.direccion)
'        fields.Add("departamento")
'        values.Add(model.departamento)
'        fields.Add("pais")
'        values.Add(model.pais)

'        Dim result = db.Insert(table, fields, values).Get()
'        Dim s As String = ""
'        If db.Success = True Then
'            's = GlobalModel.ShowMessage(
'            '                                this.NotifyLayout,
'            '                                "Se ha creado la empresa " + ChrW(34) + model.codigo + ChrW(34) + " correctamente",
'            '                                GlobalModel.MessageType.Success
'            '                                )

'            's = GlobalModel.ShowMessage(
'            '                                Main.adminContent.NotifyLayout,
'            '                                "Se ha creado la empresa " + ChrW(34) + model.codigo + ChrW(34) + " correctamente",
'            '                                GlobalModel.MessageType.Success
'            '                                )

'            'Main.log.Write(
'            '                LogModel.Filename1,
'            '                DateTimeManager.GetDateTimeMiliseconds(),
'            '                Main.user.nombreCompleto,
'            '                LogModel.Type.Database,
'            '                s + vbNewLine
'            '              )

'            Return True

'        Else
'            's = GlobalModel.ShowMessage(
'            '                                Main.adminContent.NotifyLayout,
'            '                                db.Message,
'            '                                GlobalModel.MessageType.Error
'            '                                )

'            'Main.log.Write(
'            '                LogModel.Filename1,
'            '                DateTimeManager.GetDateTimeMiliseconds(),
'            '                Main.user.nombreCompleto,
'            '                LogModel.Type.Database,
'            '                s + vbNewLine
'            '              )

'            Return False
'        End If
'    End Function

'    Public Async Function Leer() As Task(Of DataTable)
'        'Datos del elemento seleccionado en la tabla
'        Dim db As New Database
'        Dim table As String = "vempresas"
'        Dim fields As List(Of String) = Nothing

'        Dim result = Await db.Select(table, fields).Where("id", ">", "0").Get()
'        If db.Success = False Then
'            'Dim s = GlobalModel.ShowMessage(
'            '                                Main.adminContent.NotifyLayout,
'            '                                db.Message,
'            '                                GlobalModel.MessageType.Error
'            '                                )

'            'Main.log.Write(
'            '                LogModel.Filename1,
'            '                DateTimeManager.GetDateTimeMiliseconds(),
'            '                Main.user.nombreCompleto,
'            '                LogModel.Type.Database,
'            '                s + vbNewLine
'            '              )
'        End If

'        Return db.Data()
'    End Function

'    Public Async Function Leer(keyword As String, from As String, [to] As String) As Task(Of DataTable)
'        'Datos del elemento seleccionado en la tabla
'        Dim db As New Database
'        Dim table As String = "vempresas"
'        Dim fields As List(Of String) = Nothing


'        If keyword.Trim() = "" Then
'            Dim result = Await db.Select(table, fields).Where("`Fecha de Creación`", ">=", from).And().Where("`Fecha de Creación`", "<=", [to]).Get()
'        Else
'            Dim result = Await db.Select(table, fields).
'                                    Like("ID", keyword).Or().
'                                    Like("Código", keyword).Or().
'                                    Like("Última Actualización", keyword).Or().
'                                    Like("Nombre de la Empresa", keyword).Or().
'                                    Like("Razón Social", keyword).Or().
'                                    Like("NIT", keyword).Or().
'                                    Like("Teléfono", keyword).Or().
'                                    Like("Ciudad", keyword).Or().
'                                    Like("Dirección", keyword).Or().
'                                    Like("Departamento", keyword).Or().
'                                    Like("País", keyword).And().
'                                    Begin().
'                                    Where("`Fecha de Creación`", ">=", from).And.
'                                    Where("`Fecha de Creación`", "<=", [to]).
'                                    End().
'                                    Get()
'        End If


'        If db.Success = False Then
'            'Dim s = GlobalModel.ShowMessage(
'            '                                Main.adminContent.NotifyLayout,
'            '                                db.Message,
'            '                                GlobalModel.MessageType.Error
'            '                                )

'            'Main.log.Write(
'            '                LogModel.Filename1,
'            '                DateTimeManager.GetDateTimeMiliseconds(),
'            '                Main.user.nombreCompleto,
'            '                LogModel.Type.Database,
'            '                s + vbNewLine
'            '              )
'        End If

'        Return db.Data()
'    End Function

'    Public Async Function Editar(view As EmpresaFormView, model As EmpresaModel) As Task
'        Dim this = view

'        'Datos del elemento seleccionado en la tabla
'        Dim db As New Database
'        Dim table As String = "tbl_empresas"
'        Dim fields As New List(Of String)
'        fields.Add("codigo")
'        fields.Add("empresa")
'        fields.Add("razonsocial")
'        fields.Add("nit")
'        fields.Add("telefono")
'        fields.Add("direccion")
'        fields.Add("ciudad")
'        fields.Add("departamento")
'        fields.Add("pais")

'        Dim result = Await db.
'                            Select(table, fields).
'                            Where("codigo", "=", model.codigo).And().
'                            Where("active", "=", "1").And().
'                            Where("deleted", "=", "0").
'                            Get()
'        If db.Success = False Then
'            'Dim s = GlobalModel.ShowMessage(
'            '                                Main.adminContent.NotifyLayout,
'            '                                db.Message,
'            '                                GlobalModel.MessageType.Error
'            '                                )

'            'Main.log.Write(
'            '                LogModel.Filename1,
'            '                DateTimeManager.GetDateTimeMiliseconds(),
'            '                Main.user.nombreCompleto,
'            '                LogModel.Type.Database,
'            '                s + vbNewLine
'            '              )
'        End If


'        If db.Count() > 0 Then
'            this.ComboBox1.Items.Add(db.Data(0).Item("codigo"))
'            this.ComboBox2.Items.Add(db.Data(0).Item("empresa"))
'            this.ComboBox3.Items.Add(db.Data(0).Item("razonsocial"))
'            this.ComboBox4.Items.Add(db.Data(0).Item("nit"))
'            this.ComboBox5.Items.Add(db.Data(0).Item("telefono"))
'            this.ComboBox6.Items.Add(db.Data(0).Item("direccion"))
'            this.ComboBox7.Items.Add(db.Data(0).Item("ciudad"))
'            this.ComboBox8.Items.Add(db.Data(0).Item("departamento"))
'            this.ComboBox9.Items.Add(db.Data(0).Item("pais"))

'            this.ComboBox1.SelectedIndex = 0
'        End If

'    End Function

'    Public Async Function Actualizar(view As EmpresaFormView, model As EmpresaModel) As Task(Of Boolean)
'        Dim this = view
'        Dim db As New Database
'        Dim table As String = "tbl_empresas"


'        Dim result = Await db.Update(table).
'                        Set("empresa", model.empresa).
'                        Set("razonsocial", model.razonsocial).
'                        Set("nit", model.nit).
'                        Set("telefono", model.telefono2).
'                        Set("ciudad", model.ciudad).
'                        Set("direccion", model.direccion).
'                        Set("departamento", model.departamento).
'                        Set("pais", model.pais).
'                        Where("codigo", "=", model.codigo).
'                        Get()


'        Dim s As String = ""
'        If db.Success = True Then
'            's = GlobalModel.ShowMessage(
'            '                                this.NotifyLayout,
'            '                                "Se ha actualizado la empresa " + ChrW(34) + model.empresa + ChrW(34) + " (" + model.codigo + ")" + " correctamente",
'            '                                GlobalModel.MessageType.Success
'            '                                )

'            's = GlobalModel.ShowMessage(
'            '                                Main.adminContent.NotifyLayout,
'            '                                "Se ha actualizado la empresa " + ChrW(34) + model.empresa + ChrW(34) + " (" + model.codigo + ")" + " correctamente",
'            '                                GlobalModel.MessageType.Success
'            '                            )

'            'Main.log.Write(
'            '                LogModel.Filename1,
'            '                DateTimeManager.GetDateTimeMiliseconds(),
'            '                Main.user.nombreCompleto,
'            '                LogModel.Type.Database,
'            '                s + vbNewLine
'            '              )

'            Return True
'        Else
'            's = GlobalModel.ShowMessage(
'            '                                Main.adminContent.NotifyLayout,
'            '                                db.Message,
'            '                                GlobalModel.MessageType.Error
'            '                            )

'            'Main.log.Write(
'            '                LogModel.Filename1,
'            '                DateTimeManager.GetDateTimeMiliseconds(),
'            '                Main.user.nombreCompleto,
'            '                LogModel.Type.Database,
'            '                s + vbNewLine
'            '              )

'            Return False
'        End If

'    End Function

'    Public Async Function Filter(keyword As String) As Task(Of DataTable)
'        'Datos del elemento seleccionado en la tabla
'        Dim db As New Database
'        Dim table As String = "vempresas"
'        Dim fields As List(Of String) = Nothing


'        Dim result = Await db.Select(table, fields).
'                                Like("ID", keyword).Or().
'                                Like("Código", keyword).Or().
'                                Like("Última Actualización", keyword).Or().
'                                Like("Nombre de la Empresa", keyword).Or().
'                                Like("Razón Social", keyword).Or().
'                                Like("NIT", keyword).Or().
'                                Like("Teléfono", keyword).Or().
'                                Like("Dirección", keyword).Or().
'                                Like("Ciudad", keyword).Or().
'                                Like("Departamento", keyword).Or().
'                                Like("País", keyword).Or().
'                                Like("Fecha de Creación", keyword).
'                                Get()


'        If db.Success = False Then
'            'Dim s = GlobalModel.ShowMessage(
'            '                                Main.adminContent.NotifyLayout,
'            '                                db.Message,
'            '                                GlobalModel.MessageType.Error
'            '                                )

'            'Main.log.Write(
'            '                LogModel.Filename1,
'            '                DateTimeManager.GetDateTimeMiliseconds(),
'            '                Main.user.nombreCompleto,
'            '                LogModel.Type.Database,
'            '                s + vbNewLine
'            '              )
'        End If

'        Return db.Data()
'    End Function

'    Public Async Function Codigos(view As ComboBox, info As List(Of String)) As Task(Of DataTable)
'        'Datos del elemento seleccionado en la tabla
'        Dim db As New Database
'        Dim table As String = "tbl_empresas"
'        Dim fields As New List(Of String)
'        fields.Add("codigo")
'        fields.Add("empresa")

'        Dim result = Await db.Select(table, fields).Where("id", ">", "0").OrderBy("codigo", "ASC", Nothing).Get()
'        If db.Success = False Then
'            'Dim s = GlobalModel.ShowMessage(
'            '                                Main.adminContent.NotifyLayout,
'            '                                db.Message,
'            '                                GlobalModel.MessageType.Error
'            '                                )

'            'Main.log.Write(
'            '                LogModel.Filename1,
'            '                DateTimeManager.GetDateTimeMiliseconds(),
'            '                Main.user.nombreCompleto,
'            '                LogModel.Type.Database,
'            '                s + vbNewLine
'            '              )
'        End If

'        If db.Count() > 0 Then
'            For i = 0 To db.Count() - 1
'                If IsNothing(view) = False Then view.Items.Add(db.Data(i)("codigo"))
'                info.Add(db.Data(i)("empresa"))
'            Next

'            If IsNothing(view) = False Then view.SelectedIndex = 0
'        End If

'        Return db.Data()
'    End Function

'End Class
