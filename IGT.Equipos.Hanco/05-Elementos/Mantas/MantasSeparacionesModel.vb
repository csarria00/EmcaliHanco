Imports IGT.Equipos.Core

Public Class MantasSeparacionesModel
	Inherits Model

	Public name As String = ""
	Public descr As String = ""



	Private cols As New List(Of Object)
	ReadOnly Property Columns As List(Of Object)
		Get
			Return cols
		End Get
	End Property


	Private rows As DataTable
	ReadOnly Property Table As DataTable
		Get
			Return rows
		End Get
	End Property


	Sub New()
		cols.Add({"ID", 50, True})
		cols.Add({"FECHA ACTUALIZACIÓN", 120, True})
		cols.Add({"LONGITUD", 50, True})
		cols.Add({"DESCRIPCIÓN", 50, True})
		cols.Add({"FECHA DE CREACIÓN", 120, True})

		Me.Reset()
	End Sub

	Public Overrides Sub Reset()
		Me.name = ""
		Me.descr = ""
	End Sub


	Public Overrides Function Descripcion() As String
		Return Nothing
	End Function


	Public Function CreateAsync() As Boolean
		Dim model = Me

		Dim fields = New List(Of String)
		fields.Add("name")
		fields.Add("descr")

		Dim values = New List(Of String)
		values.Add(model.name.ToUpper())
		values.Add(model.descr)

		Dim db As IDatabase = New DatabaseMySQL
		Return db.Insert("tbl_mantas__separaciones", fields, values).Get()
	End Function


	Public Function ReadAsync() As DataTable
		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 		as name,
				t0.descr 		as descr,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__separaciones t0
			WHERE t0.id > 0 ORDER BY t0.id"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		rows = db.Data()
		Return rows
	End Function


	Public Function GetById(id As Integer) As DataRow
		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 		as name,
				t0.descr 		as descr,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__separaciones t0
			WHERE t0.id = {id}"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		rows = db.Data()
		Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
	End Function


	Public Function GetByField(field As String, value As String) As DataRow
		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t0.name 		as name,
				t0.descr 		as descr,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_mantas__separaciones t0
			WHERE t0.{field} = '{value}'"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		rows = db.Data()
		Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
	End Function

End Class
