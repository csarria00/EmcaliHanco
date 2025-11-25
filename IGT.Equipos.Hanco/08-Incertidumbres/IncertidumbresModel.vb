Imports System.Threading
Imports Microsoft.Office.Interop
Imports System.Runtime.InteropServices
Imports IGT.Equipos.Core

Public Class IncertidumbresModel
	Inherits Model

	Public ensayoid As String
	'Public ensayoCodigo As String
	'Public solicitudid As String
	'Public solicitudCodigo As String
	'Public elementoid As String
	'Public elementoCodigo As String

	Public na As Integer
    Public ia1 As Single
    Public ia2 As Single
    Public ia3 As Single
    Public ia4 As Single
    Public ia5 As Single
    Public ia6 As Single
    Public ia7 As Single
    Public ia8 As Single
    Public ia9 As Single
    Public ia10 As Single
	Public Ima As Single
	Public Isda As Single

	Public nb As Integer
	Public ib1 As Single
	Public ib2 As Single
	Public ib3 As Single
	Public ib4 As Single
	Public ib5 As Single
	Public ib6 As Single
	Public ib7 As Single
	Public ib8 As Single
	Public ib9 As Single
	Public ib10 As Single
	Public Imb As Single
	Public Isdb As Single

	Public v1 As Single
	Public v2 As Single
	Public v3 As Single
	Public v4 As Single
	Public v5 As Single
	Public v6 As Single
	Public v7 As Single
	Public v8 As Single
	Public v9 As Single
	Public v10 As Single
	Public Vm As Single
	Public Vsd As Single

	Public t1 As Single
	Public t2 As Single
	Public t3 As Single
	Public t4 As Single
	Public t5 As Single
	Public Tm As Single
	Public Tsd As Single

	Public h1 As Single
	Public h2 As Single
	Public h3 As Single
	Public h4 As Single
	Public h5 As Single
	Public Hm As Single
	Public Hsd As Single


	Public filein As String
	Public fileout As String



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
		cols.Add({"CÓDIGO DEL ENSAYO", 120, True})
		cols.Add({"Posición Nodo A", 60, True})
		cols.Add({"Ia1", 50, True})
		cols.Add({"Ia2", 50, True})
		cols.Add({"Ia3", 50, True})
		cols.Add({"Ia4", 50, True})
		cols.Add({"Ia5", 50, True})
		cols.Add({"Ia6", 50, True})
		cols.Add({"Ia7", 50, True})
		cols.Add({"Ia8", 50, True})
		cols.Add({"Ia9", 50, True})
		cols.Add({"Ia10", 50, True})
		cols.Add({"Ima", 50, True})
		cols.Add({"Isda", 50, True})
		cols.Add({"Posición Nodo B", 50, True})
		cols.Add({"Ib1", 50, True})
		cols.Add({"Ib2", 50, True})
		cols.Add({"Ib3", 50, True})
		cols.Add({"Ib4", 50, True})
		cols.Add({"Ib5", 50, True})
		cols.Add({"Ib6", 50, True})
		cols.Add({"Ib7", 50, True})
		cols.Add({"Ib8", 50, True})
		cols.Add({"Ib9", 50, True})
		cols.Add({"Ib10", 50, True})
		cols.Add({"Imb", 50, True})
		cols.Add({"Isdb", 50, True})
		cols.Add({"v1", 50, True})
		cols.Add({"v2", 50, True})
		cols.Add({"v3", 50, True})
		cols.Add({"v4", 50, True})
		cols.Add({"v5", 50, True})
		cols.Add({"v6", 50, True})
		cols.Add({"v7", 50, True})
		cols.Add({"v8", 50, True})
		cols.Add({"v9", 50, True})
		cols.Add({"v10", 50, True})
		cols.Add({"Vm", 50, True})
		cols.Add({"Vsd", 50, True})
		cols.Add({"T1", 50, True})
		cols.Add({"T2", 50, True})
		cols.Add({"T3", 50, True})
		cols.Add({"T4", 50, True})
		cols.Add({"T5", 50, True})
		cols.Add({"Tm", 50, True})
		cols.Add({"Tsd", 50, True})
		cols.Add({"h1", 50, True})
		cols.Add({"h2", 50, True})
		cols.Add({"h3", 50, True})
		cols.Add({"h4", 50, True})
		cols.Add({"h5", 50, True})
		cols.Add({"Hm", 50, True})
		cols.Add({"Hsd", 50, True})
		cols.Add({"FECHA DE CREACIÓN", 120, True})
	End Sub


	Public Overrides Sub Reset()
	End Sub


	Public Overrides Function Descripcion() As String
		Return Nothing
	End Function


	Public Function CrearParaGuantes() As Boolean
		Dim model = Me

		Dim fields = New List(Of String)
		fields.Add("ensayoid")
		'fields.Add("solicitudid")
		'fields.Add("elementoid")

		fields.Add("na")
		fields.Add("ia1")
		fields.Add("ia2")
		fields.Add("ia3")
		fields.Add("ia4")
		fields.Add("ia5")
		fields.Add("ia6")
		fields.Add("ia7")
		fields.Add("ia8")
		fields.Add("ia9")
		fields.Add("ia10")
		fields.Add("Ima")
		fields.Add("Isda")

		fields.Add("nb")
		fields.Add("ib1")
		fields.Add("ib2")
		fields.Add("ib3")
		fields.Add("ib4")
		fields.Add("ib5")
		fields.Add("ib6")
		fields.Add("ib7")
		fields.Add("ib8")
		fields.Add("ib9")
		fields.Add("ib10")
		fields.Add("Imb")
		fields.Add("Isdb")

		fields.Add("v1")
		fields.Add("v2")
		fields.Add("v3")
		fields.Add("v4")
		fields.Add("v5")
		fields.Add("v6")
		fields.Add("v7")
		fields.Add("v8")
		fields.Add("v9")
		fields.Add("v10")
		fields.Add("Vm")
		fields.Add("Vsd")

		fields.Add("t1")
		fields.Add("t2")
		fields.Add("t3")
		fields.Add("t4")
		fields.Add("t5")
		fields.Add("Tm")
		fields.Add("Tsd")

		fields.Add("h1")
		fields.Add("h2")
		fields.Add("h3")
		fields.Add("h4")
		fields.Add("h5")
		fields.Add("Hm")
		fields.Add("Hsd")


		Dim values = New List(Of String)
		values.Add(model.ensayoid)
		'values.Add(model.solicitudid)
		'values.Add(model.elementoid)

		values.Add(model.na)
		values.Add(model.ia1.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia2.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia3.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia4.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia5.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia6.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia7.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia8.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia9.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia10.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Ima.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Isda.ConvertFloatToString(HancoModel.N_DECIMALS))

		values.Add(model.nb)
		values.Add(model.ib1.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib2.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib3.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib4.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib5.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib6.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib7.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib8.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib9.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib10.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Imb.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Isdb.ConvertFloatToString(HancoModel.N_DECIMALS))

		values.Add(model.v1.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v2.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v3.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v4.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v5.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v6.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v7.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v8.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v9.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v10.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Vm.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Vsd.ConvertFloatToString(HancoModel.N_DECIMALS))

		values.Add(model.t1.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.t2.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.t3.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.t4.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.t5.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Tm.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Tsd.ConvertFloatToString(HancoModel.N_DECIMALS))

		values.Add(model.h1.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.h2.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.h3.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.h4.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.h5.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Hm.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Hsd.ConvertFloatToString(HancoModel.N_DECIMALS))


		Dim db As IDatabase = New DatabaseMySQL
		Return db.Insert("tbl_ensayos__incertidumbres", fields, values).Get()
	End Function

	Public Function CrearParaMantas() As Boolean
		Dim model = Me

		Dim fields = New List(Of String)
		fields.Add("ensayoid")
		'fields.Add("solicitudid")
		'fields.Add("elementoid")

		fields.Add("na")
		fields.Add("ia1")
		fields.Add("ia2")
		fields.Add("ia3")
		fields.Add("ia4")
		fields.Add("ia5")
		fields.Add("ia6")
		fields.Add("ia7")
		fields.Add("ia8")
		fields.Add("ia9")
		fields.Add("ia10")
		fields.Add("Ima")
		fields.Add("Isda")

		fields.Add("nb")
		fields.Add("ib1")
		fields.Add("ib2")
		fields.Add("ib3")
		fields.Add("ib4")
		fields.Add("ib5")
		fields.Add("ib6")
		fields.Add("ib7")
		fields.Add("ib8")
		fields.Add("ib9")
		fields.Add("ib10")
		fields.Add("Imb")
		fields.Add("Isdb")

		fields.Add("v1")
		fields.Add("v2")
		fields.Add("v3")
		fields.Add("v4")
		fields.Add("v5")
		fields.Add("v6")
		fields.Add("v7")
		fields.Add("v8")
		fields.Add("v9")
		fields.Add("v10")
		fields.Add("Vm")
		fields.Add("Vsd")

		fields.Add("t1")
		fields.Add("t2")
		fields.Add("t3")
		fields.Add("t4")
		fields.Add("t5")
		fields.Add("Tm")
		fields.Add("Tsd")

		fields.Add("h1")
		fields.Add("h2")
		fields.Add("h3")
		fields.Add("h4")
		fields.Add("h5")
		fields.Add("Hm")
		fields.Add("Hsd")


		Dim values = New List(Of String)
		values.Add(model.ensayoid)
		'values.Add(model.solicitudid)
		'values.Add(model.elementoid)

		values.Add(model.na)
		values.Add(model.ia1.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia2.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia3.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia4.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia5.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia6.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia7.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia8.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia9.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ia10.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Ima.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Isda.ConvertFloatToString(HancoModel.N_DECIMALS))

		values.Add(model.nb)
		values.Add(model.ib1.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib2.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib3.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib4.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib5.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib6.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib7.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib8.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib9.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.ib10.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Imb.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Isdb.ConvertFloatToString(HancoModel.N_DECIMALS))

		values.Add(model.v1.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v2.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v3.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v4.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v5.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v6.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v7.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v8.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v9.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.v10.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Vm.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Vsd.ConvertFloatToString(HancoModel.N_DECIMALS))

		values.Add(model.t1.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.t2.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.t3.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.t4.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.t5.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Tm.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Tsd.ConvertFloatToString(HancoModel.N_DECIMALS))

		values.Add(model.h1.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.h2.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.h3.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.h4.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.h5.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Hm.ConvertFloatToString(HancoModel.N_DECIMALS))
		values.Add(model.Hsd.ConvertFloatToString(HancoModel.N_DECIMALS))


		Dim db As IDatabase = New DatabaseMySQL
		Return db.Insert("tbl_mantas__incertidumbres", fields, values).Get()
	End Function



	Public Function ReadAsync() As DataTable
		Dim sql As String = $"
			SELECT 
				t0.id 					as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t1.codigo 		as ensayoid,
				t2.codigo 		as solicitudid,
				t3.codigo 		as elementoid,
				t0.na 		as na,
				t0.ia1 		as ia1,
				t0.ia2 		as ia2,
				t0.ia3 		as ia3,
				t0.ia4 		as ia4,
				t0.ia5 		as ia5,
				t0.ia6 		as ia6,
				t0.ia7 		as ia7,
				t0.ia8 		as ia8,
				t0.ia9 		as ia9,
				t0.ia10 		as ia10,
				t0.mia 		as mia,
				t0.eia 		as eia,
				t0.nb 		as nb,
				t0.ib1 		as ib1,
				t0.ib2 		as ib2,
				t0.ib3 		as ib3,
				t0.ib4 		as ib4,
				t0.ib5 		as ib5,
				t0.ib6 		as ib6,
				t0.ib7 		as ib7,
				t0.ib8 		as ib8,
				t0.ib9 		as ib9,
				t0.ib10 		as ib10,
				t0.mib 		as mib,
				t0.eib 		as eib,
				t0.sib 		as sib,
				t0.v1 		as v1,
				t0.v2 		as v2,
				t0.v3 		as v3,
				t0.v4 		as v4,
				t0.v5 		as v5,
				t0.v6 		as v6,
				t0.v7 		as v7,
				t0.v8 		as v8,
				t0.v9 		as v9,
				t0.v10 		as v10,
				t0.mv 		as mv,
				t0.ev 		as ev,
				t0.sv 		as sv,
				t0.t1 		as t1,
				t0.t2 		as t2,
				t0.t3 		as t3,
				t0.t4 		as t4,
				t0.t5 		as t5,
				t0.mt 		as mt,
				t0.et 		as et,
				t0.st 		as st,
				t0.h1 		as h1,
				t0.h2 		as h2,
				t0.h3 		as h3,
				t0.h4 		as h4,
				t0.h5 		as h5,
				t0.mh 		as mh,
				t0.eh 		as eh,
				t0.sh 		as sh,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos__incertidumbres t0
			INNER JOIN tbl_ensayos t1 ON t1.id = t0.ensayoid
			INNER JOIN tbl_solicitudes t2 ON t2.id = t0.solicitudid
			INNER JOIN tbl_solicitudes t3 ON t3.id = t0.elementoid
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
				t1.codigo 		as ensayoid,
				t2.codigo 		as solicitudid,
				t3.codigo 		as elementoid,
				t0.na 		as na,
				t0.ia1 		as ia1,
				t0.ia2 		as ia2,
				t0.ia3 		as ia3,
				t0.ia4 		as ia4,
				t0.ia5 		as ia5,
				t0.ia6 		as ia6,
				t0.ia7 		as ia7,
				t0.ia8 		as ia8,
				t0.ia9 		as ia9,
				t0.ia10 		as ia10,
				t0.mia 		as mia,
				t0.eia 		as eia,
				t0.nb 		as nb,
				t0.ib1 		as ib1,
				t0.ib2 		as ib2,
				t0.ib3 		as ib3,
				t0.ib4 		as ib4,
				t0.ib5 		as ib5,
				t0.ib6 		as ib6,
				t0.ib7 		as ib7,
				t0.ib8 		as ib8,
				t0.ib9 		as ib9,
				t0.ib10 		as ib10,
				t0.mib 		as mib,
				t0.eib 		as eib,
				t0.sib 		as sib,
				t0.v1 		as v1,
				t0.v2 		as v2,
				t0.v3 		as v3,
				t0.v4 		as v4,
				t0.v5 		as v5,
				t0.v6 		as v6,
				t0.v7 		as v7,
				t0.v8 		as v8,
				t0.v9 		as v9,
				t0.v10 		as v10,
				t0.mv 		as mv,
				t0.ev 		as ev,
				t0.sv 		as sv,
				t0.t1 		as t1,
				t0.t2 		as t2,
				t0.t3 		as t3,
				t0.t4 		as t4,
				t0.t5 		as t5,
				t0.mt 		as mt,
				t0.et 		as et,
				t0.st 		as st,
				t0.h1 		as h1,
				t0.h2 		as h2,
				t0.h3 		as h3,
				t0.h4 		as h4,
				t0.h5 		as h5,
				t0.mh 		as mh,
				t0.eh 		as eh,
				t0.sh 		as sh,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos__incertidumbres t0
			INNER JOIN tbl_ensayos t1 ON t1.id = t0.ensayoid
			INNER JOIN tbl_solicitudes t2 ON t2.id = t0.solicitudid
			INNER JOIN tbl_solicitudes t3 ON t3.id = t0.elementoid
			WHERE t0.id = {id}"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		rows = db.Data()
		Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
	End Function


	Public Function GetByField(field As String, value As String) As DataRow
		Dim leftJoin As String = ""
		Select Case Main.hanco.Instance.currentModulo
		    Case ModuloModel.Selector.Guantes : 
				leftJoin = "LEFT JOIN tbl_ensayos t1 ON t1.id = t0.ensayoid "


		    Case ModuloModel.Selector.Mantas : 
				leftJoin = "LEFT JOIN tbl_mantas__ensayos t1 ON t1.id = t0.ensayoid "


		    Case ModuloModel.Selector.Botas : 
				leftJoin = "LEFT JOIN tbl_botas__ensayos t1 ON t1.id = t0.ensayoid "


		    Case ModuloModel.Selector.Cobertores : 
				leftJoin = "LEFT JOIN tbl_cobertores__ensayos t1 ON t1.id = t0.ensayoid "
				
		End Select


		Dim sql As String = $"
			SELECT 
				t0.id		as id,
				date_format(str_to_date(t0.fupdated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fupdated,
				t1.codigo 	as ensayoid,
				t0.na 		as na,
				t0.ia1 		as ia1,
				t0.ia2 		as ia2,
				t0.ia3 		as ia3,
				t0.ia4 		as ia4,
				t0.ia5 		as ia5,
				t0.ia6 		as ia6,
				t0.ia7 		as ia7,
				t0.ia8 		as ia8,
				t0.ia9 		as ia9,
				t0.ia10 	as ia10,
				t0.Ima 		as mia,
				t0.Isda		as eia,
				t0.nb 		as nb,
				t0.ib1 		as ib1,
				t0.ib2 		as ib2,
				t0.ib3 		as ib3,
				t0.ib4 		as ib4,
				t0.ib5 		as ib5,
				t0.ib6 		as ib6,
				t0.ib7 		as ib7,
				t0.ib8 		as ib8,
				t0.ib9 		as ib9,
				t0.ib10 	as ib10,
				t0.Imb 		as mib,
				t0.Isdb		as eib,
				t0.v1 		as v1,
				t0.v2 		as v2,
				t0.v3 		as v3,
				t0.v4 		as v4,
				t0.v5 		as v5,
				t0.v6 		as v6,
				t0.v7 		as v7,
				t0.v8 		as v8,
				t0.v9 		as v9,
				t0.v10 		as v10,
				t0.Vm 		as mv,
				t0.Vsd 		as ev,
				t0.t1 		as t1,
				t0.t2 		as t2,
				t0.t3 		as t3,
				t0.t4 		as t4,
				t0.t5 		as t5,
				t0.Tm 		as mt,
				t0.Tsd 		as et,
				t0.h1 		as h1,
				t0.h2 		as h2,
				t0.h3 		as h3,
				t0.h4 		as h4,
				t0.h5 		as h5,
				t0.Hm 		as mh,
				t0.Hsd 		as eh,
				date_format(str_to_date(t0.fcreated,'%Y-%m-%d %H:%i:%s'),'%Y-%m-%d %H:%i:%s') as fcreated
			FROM
				tbl_ensayos__incertidumbres t0
			{leftJoin}
			WHERE t0.{field} = '{value}'"
		Dim db As IDatabase = New DatabaseMySQL
		Dim result = db.Get(sql)
		rows = db.Data()
		Return If(rows.Rows.Count > 0, rows.Rows(0), Nothing)
	End Function



	Dim _done As Boolean = False
	Dim _error As Boolean = False
	Public ReadOnly Property IsDone As Boolean
		Get
			Return _done
		End Get
	End Property
	Public Sub Calcular2()
		'_done = False
		'_error = False

		'Dim pw = New ProcessWorker(AddressOf Me.Run)

		'While (_done = False)
		'	Await Task.Delay(50)
		'End While

		'Return If(_error, False, True)
	End Sub


	Private Sub Run()
		Dim sheet = ExcelModel.DATASHEETNAME
		'Dim filein = $"{Main.Routes.template.Incertidumbres}"
		'Dim fileout = $"{Main.Routes.folder.Informes}{Me.elementoCodigo}\{Me.ensayoCodigo.Replace("EPR", "ISD")}.xlsx"
		Dim xapp As Excel.Application = Nothing
		Dim workbook As Excel.Workbook = Nothing


		If filein Is Nothing Then
			App.Toast($"El nombre de la plantilla está vacío.")
			_done = True
			Return
		End If


		If IO.File.Exists(filein) = False Then
			App.Toast($"No se encuentra la plantilla en {filein}")
			_done = True
			Return
		End If


		Try
			xapp = New Excel.Application
			workbook = xapp.Workbooks.Open(filein)
			xapp.Visible = False
			Dim model = Me


			'Corrientes nodo 1
			Dim C1 As String = Chr(66 + 2 * (Me.na - 1))
			Dim C2 As String = Chr(66 + 2 * (Me.nb - 1))
            Dim C1m As String = Chr(66 + 2 * (Me.na - 1) + 1)
            Dim C2m As String = Chr(66 + 2 * (Me.nb - 1) + 1)
			Dim C3 = "R"
			Dim C4 = "T"
			Dim C5 = "V"
            xapp.Sheets(sheet).Range("B4:W13").Value2 = ""

            'Corrientes ndoo 1
            xapp.Sheets(sheet).Range($"{C1}4").Value2 = model.ia1
			xapp.Sheets(sheet).Range($"{C1}5").Value2 = model.ia2
			xapp.Sheets(sheet).Range($"{C1}6").Value2 = model.ia3
			xapp.Sheets(sheet).Range($"{C1}7").Value2 = model.ia4
			xapp.Sheets(sheet).Range($"{C1}8").Value2 = model.ia5
			xapp.Sheets(sheet).Range($"{C1}9").Value2 = model.ia6
			xapp.Sheets(sheet).Range($"{C1}10").Value2 = model.ia7
			xapp.Sheets(sheet).Range($"{C1}11").Value2 = model.ia8
			xapp.Sheets(sheet).Range($"{C1}12").Value2 = model.ia9
			xapp.Sheets(sheet).Range($"{C1}13").Value2 = model.ia10


			'Corrientes nodo 2
			xapp.Sheets(sheet).Range($"{C2}4").Value2 = model.ib1
			xapp.Sheets(sheet).Range($"{C2}5").Value2 = model.ib2
			xapp.Sheets(sheet).Range($"{C2}6").Value2 = model.ib3
			xapp.Sheets(sheet).Range($"{C2}7").Value2 = model.ib4
			xapp.Sheets(sheet).Range($"{C2}8").Value2 = model.ib5
			xapp.Sheets(sheet).Range($"{C2}9").Value2 = model.ib6
			xapp.Sheets(sheet).Range($"{C2}10").Value2 = model.ib7
			xapp.Sheets(sheet).Range($"{C2}11").Value2 = model.ib8
			xapp.Sheets(sheet).Range($"{C2}12").Value2 = model.ib9
			xapp.Sheets(sheet).Range($"{C2}13").Value2 = model.ib10


			'Tension
			xapp.Sheets(sheet).Range($"{C3}4").Value2 = model.v1
			xapp.Sheets(sheet).Range($"{C3}5").Value2 = model.v2
			xapp.Sheets(sheet).Range($"{C3}6").Value2 = model.v3
			xapp.Sheets(sheet).Range($"{C3}7").Value2 = model.v4
			xapp.Sheets(sheet).Range($"{C3}8").Value2 = model.v5
			xapp.Sheets(sheet).Range($"{C3}9").Value2 = model.v6
			xapp.Sheets(sheet).Range($"{C3}10").Value2 = model.v7
			xapp.Sheets(sheet).Range($"{C3}11").Value2 = model.v8
			xapp.Sheets(sheet).Range($"{C3}12").Value2 = model.v9
			xapp.Sheets(sheet).Range($"{C3}13").Value2 = model.v10


			'Temperatura
			xapp.Sheets(sheet).Range($"{C4}4").Value2 = model.t1
			xapp.Sheets(sheet).Range($"{C4}5").Value2 = model.t2
			xapp.Sheets(sheet).Range($"{C4}6").Value2 = model.t3
			xapp.Sheets(sheet).Range($"{C4}7").Value2 = model.t4
			xapp.Sheets(sheet).Range($"{C4}8").Value2 = model.t4 + 0.01


			'Humedad
			xapp.Sheets(sheet).Range($"{C5}4").Value2 = model.h1
			xapp.Sheets(sheet).Range($"{C5}5").Value2 = model.h2
			xapp.Sheets(sheet).Range($"{C5}6").Value2 = model.h3
			xapp.Sheets(sheet).Range($"{C5}7").Value2 = model.h4
			xapp.Sheets(sheet).Range($"{C5}8").Value2 = model.h5 + 0.01


			Thread.Sleep(1)
			model.Ima = xapp.Sheets(sheet).Range($"{C1}3").Value2
			model.Isda = xapp.Sheets(sheet).Range($"{C1m}3").Value2
			model.Imb = xapp.Sheets(sheet).Range($"{C2}3").Value2
			model.Isdb = xapp.Sheets(sheet).Range($"{C2m}3").Value2
			model.Vm = xapp.Sheets(sheet).Range($"R3").Value2
			model.Vsd = xapp.Sheets(sheet).Range($"S3").Value2
			model.Tm = xapp.Sheets(sheet).Range($"T3").Value2
			model.Tsd = xapp.Sheets(sheet).Range($"U3").Value2
			model.Hm = xapp.Sheets(sheet).Range($"V3").Value2
			model.Hsd = xapp.Sheets(sheet).Range($"W3").Value2


			workbook.SaveAs(fileout)
            'app.Sheets(sheet).Range("B4:W13").Value2 = ""
            Thread.Sleep(1)
            workbook.Save()


        Catch ex As Exception
			App.Toast(ex, Me)

		Finally
			workbook.Close(False)
			xapp.Quit()
			Marshal.ReleaseComObject(workbook)
			Marshal.ReleaseComObject(xapp)
			workbook = Nothing
			xapp = Nothing
			GC.Collect()
		End Try

		_done = True
	End Sub



	Public Async Function CalcularParaGuantes() As Task

		'Corrección para resultados de incertidumbres
		'Carlos Sarria
		'Feberero 09 2024

		'1. Pregunta si la plantilla tiene texto
		If filein Is Nothing Then
			App.Toast($"El nombre de la plantilla está vacío.")
			Return
		End If


		'3. Pregunta si la plantilla existe en la ruta
		If IO.File.Exists(filein) = False Then
			App.Toast($"No se encuentra la plantilla en {filein}")
			Return
		End If



		Dim xapp As Excel.Application = New Excel.Application
		Dim workbook As Excel.Workbook = xapp.Workbooks.Open(filein)
		xapp.DisplayAlerts = False
		xapp.Visible = False
		Await Task.Delay(10000)


		Try
			Dim sheet = ExcelModel.DATASHEETNAME


			'Corrientes nodo 1
			Dim C1 As String = Chr(66 + 2 * (Me.na - 1))
			Dim C2 As String = Chr(66 + 2 * (Me.nb - 1))
			Dim C1m As String = Chr(66 + 2 * (Me.na - 1) + 1)
			Dim C2m As String = Chr(66 + 2 * (Me.nb - 1) + 1)
			Dim C3 = "R"
			Dim C4 = "T"
			Dim C5 = "V"
			Dim model = Me
			xapp.Sheets(sheet).Range("B4:W13").Value2 = ""

			'Corrientes ndoo 1
			xapp.Sheets(sheet).Range($"{C1}4").Value2 = model.ia1
			xapp.Sheets(sheet).Range($"{C1}5").Value2 = model.ia2
			xapp.Sheets(sheet).Range($"{C1}6").Value2 = model.ia3
			xapp.Sheets(sheet).Range($"{C1}7").Value2 = model.ia4
			xapp.Sheets(sheet).Range($"{C1}8").Value2 = model.ia5
			xapp.Sheets(sheet).Range($"{C1}9").Value2 = model.ia6
			xapp.Sheets(sheet).Range($"{C1}10").Value2 = model.ia7
			xapp.Sheets(sheet).Range($"{C1}11").Value2 = model.ia8
			xapp.Sheets(sheet).Range($"{C1}12").Value2 = model.ia9
			xapp.Sheets(sheet).Range($"{C1}13").Value2 = model.ia10


			'Corrientes nodo 2
			Select Case Main.hanco.Instance.currentModulo
				Case ModuloModel.Selector.Guantes
					xapp.Sheets(sheet).Range($"{C2}4").Value2 = model.ib1
					xapp.Sheets(sheet).Range($"{C2}5").Value2 = model.ib2
					xapp.Sheets(sheet).Range($"{C2}6").Value2 = model.ib3
					xapp.Sheets(sheet).Range($"{C2}7").Value2 = model.ib4
					xapp.Sheets(sheet).Range($"{C2}8").Value2 = model.ib5
					xapp.Sheets(sheet).Range($"{C2}9").Value2 = model.ib6
					xapp.Sheets(sheet).Range($"{C2}10").Value2 = model.ib7
					xapp.Sheets(sheet).Range($"{C2}11").Value2 = model.ib8
					xapp.Sheets(sheet).Range($"{C2}12").Value2 = model.ib9
					xapp.Sheets(sheet).Range($"{C2}13").Value2 = model.ib10

				Case ModuloModel.Selector.Mantas


				Case ModuloModel.Selector.Botas
					xapp.Sheets(sheet).Range($"{C2}4").Value2 = model.ib1
					xapp.Sheets(sheet).Range($"{C2}5").Value2 = model.ib2
					xapp.Sheets(sheet).Range($"{C2}6").Value2 = model.ib3
					xapp.Sheets(sheet).Range($"{C2}7").Value2 = model.ib4
					xapp.Sheets(sheet).Range($"{C2}8").Value2 = model.ib5
					xapp.Sheets(sheet).Range($"{C2}9").Value2 = model.ib6
					xapp.Sheets(sheet).Range($"{C2}10").Value2 = model.ib7
					xapp.Sheets(sheet).Range($"{C2}11").Value2 = model.ib8
					xapp.Sheets(sheet).Range($"{C2}12").Value2 = model.ib9
					xapp.Sheets(sheet).Range($"{C2}13").Value2 = model.ib10

				Case ModuloModel.Selector.Cobertores

			End Select



			'Tension
			xapp.Sheets(sheet).Range($"{C3}4").Value2 = model.v1
			xapp.Sheets(sheet).Range($"{C3}5").Value2 = model.v2
			xapp.Sheets(sheet).Range($"{C3}6").Value2 = model.v3
			xapp.Sheets(sheet).Range($"{C3}7").Value2 = model.v4
			xapp.Sheets(sheet).Range($"{C3}8").Value2 = model.v5
			xapp.Sheets(sheet).Range($"{C3}9").Value2 = model.v6
			xapp.Sheets(sheet).Range($"{C3}10").Value2 = model.v7
			xapp.Sheets(sheet).Range($"{C3}11").Value2 = model.v8
			xapp.Sheets(sheet).Range($"{C3}12").Value2 = model.v9
			xapp.Sheets(sheet).Range($"{C3}13").Value2 = model.v10


			'Temperatura
			xapp.Sheets(sheet).Range($"{C4}4").Value2 = model.t1
			xapp.Sheets(sheet).Range($"{C4}5").Value2 = model.t2
			xapp.Sheets(sheet).Range($"{C4}6").Value2 = model.t3
			xapp.Sheets(sheet).Range($"{C4}7").Value2 = model.t4
			xapp.Sheets(sheet).Range($"{C4}8").Value2 = model.t4 + 0.01


			'Humedad
			xapp.Sheets(sheet).Range($"{C5}4").Value2 = model.h1
			xapp.Sheets(sheet).Range($"{C5}5").Value2 = model.h2
			xapp.Sheets(sheet).Range($"{C5}6").Value2 = model.h3
			xapp.Sheets(sheet).Range($"{C5}7").Value2 = model.h4
			xapp.Sheets(sheet).Range($"{C5}8").Value2 = model.h5 + 0.01


			Await Task.Delay(50)
			'Leer de la hoja de excel los resultados
			Dim Ima = xapp.Sheets(sheet).Range($"{C1}3").Value2
			Dim Isda = xapp.Sheets(sheet).Range($"{C1m}3").Value2
			Dim Imb = xapp.Sheets(sheet).Range($"{C2}3").Value2
			Dim Isdb = xapp.Sheets(sheet).Range($"{C2m}3").Value2
			Dim Vm = xapp.Sheets(sheet).Range($"R3").Value2
			Dim Vsd = xapp.Sheets(sheet).Range($"S3").Value2
			Dim Tm = xapp.Sheets(sheet).Range($"T3").Value2
			Dim Tsd = xapp.Sheets(sheet).Range($"U3").Value2
			Dim Hm = xapp.Sheets(sheet).Range($"V3").Value2
			Dim Hsd = xapp.Sheets(sheet).Range($"W3").Value2


			model.Ima = If(IsNumeric(Ima), Ima, 0.0)
			model.Isda = If(IsNumeric(Isda), Isda, 0.0)
			Select Case Main.hanco.Instance.currentModulo
				Case ModuloModel.Selector.Guantes
					model.Imb = If(IsNumeric(Imb), Imb, 0.0)
					model.Isdb = If(IsNumeric(Isdb), Isdb, 0.0)

				Case ModuloModel.Selector.Botas
					model.Imb = If(IsNumeric(Imb), Imb, 0.0)
					model.Isdb = If(IsNumeric(Isdb), Isdb, 0.0)

			End Select
			model.Vm = If(IsNumeric(Vm), Vm, 0.0)
			model.Vsd = If(IsNumeric(Vsd), Vsd, 0.0)
			model.Tm = If(IsNumeric(Tm), Tm, 0.0)
			model.Tsd = If(IsNumeric(Tsd), Tsd, 0.0)
			model.Hm = If(IsNumeric(Hm), Hm, 0.0)
			model.Hsd = If(IsNumeric(Hsd), Hsd, 0.0)

			Await Task.Delay(50)
			workbook.SaveAs(fileout)
		Catch ex As Exception
			App.Toast(ex, Me)
		End Try


		Await Task.Delay(500)
		workbook.Close(False)
		xapp.Quit()
		workbook = Nothing
		xapp = Nothing

		MemoryManager.Flush()
	End Function




	Public Async Function CalcularParaMantas() As Task

		'Corrección para resultados de incertidumbres
		'Carlos Sarria
		'Feberero 09 2024

		'1. Pregunta si la plantilla tiene texto
		If filein Is Nothing Then
			App.Toast($"El nombre de la plantilla está vacío.")
			Return
		End If


		'3. Pregunta si la plantilla existe en la ruta
		If IO.File.Exists(filein) = False Then
			App.Toast($"No se encuentra la plantilla en {filein}")
			Return
		End If



		Dim xapp As Excel.Application = New Excel.Application
		Dim workbook As Excel.Workbook = xapp.Workbooks.Open(filein)
		xapp.DisplayAlerts = False
		xapp.Visible = False
		Await Task.Delay(10000)


		Try
			Dim sheet = ExcelModel.DATASHEETNAME


			'Corrientes nodo 1
			Dim C1 As String = Chr(66 + 2 * (Me.na - 1))
			Dim C1m As String = Chr(66 + 2 * (Me.na - 1) + 1)
			Dim C3 = "R"
			Dim C4 = "T"
			Dim C5 = "V"
			Dim model = Me
			xapp.Sheets(sheet).Range("B4:W13").Value2 = ""

			'Corrientes ndoo 1
			xapp.Sheets(sheet).Range($"{C1}4").Value2 = model.ia1
			xapp.Sheets(sheet).Range($"{C1}5").Value2 = model.ia2
			xapp.Sheets(sheet).Range($"{C1}6").Value2 = model.ia3
			xapp.Sheets(sheet).Range($"{C1}7").Value2 = model.ia4
			xapp.Sheets(sheet).Range($"{C1}8").Value2 = model.ia5
			xapp.Sheets(sheet).Range($"{C1}9").Value2 = model.ia6
			xapp.Sheets(sheet).Range($"{C1}10").Value2 = model.ia7
			xapp.Sheets(sheet).Range($"{C1}11").Value2 = model.ia8
			xapp.Sheets(sheet).Range($"{C1}12").Value2 = model.ia9
			xapp.Sheets(sheet).Range($"{C1}13").Value2 = model.ia10


			'Tension
			xapp.Sheets(sheet).Range($"{C3}4").Value2 = model.v1
			xapp.Sheets(sheet).Range($"{C3}5").Value2 = model.v2
			xapp.Sheets(sheet).Range($"{C3}6").Value2 = model.v3
			xapp.Sheets(sheet).Range($"{C3}7").Value2 = model.v4
			xapp.Sheets(sheet).Range($"{C3}8").Value2 = model.v5
			xapp.Sheets(sheet).Range($"{C3}9").Value2 = model.v6
			xapp.Sheets(sheet).Range($"{C3}10").Value2 = model.v7
			xapp.Sheets(sheet).Range($"{C3}11").Value2 = model.v8
			xapp.Sheets(sheet).Range($"{C3}12").Value2 = model.v9
			xapp.Sheets(sheet).Range($"{C3}13").Value2 = model.v10


			'Temperatura
			xapp.Sheets(sheet).Range($"{C4}4").Value2 = model.t1
			xapp.Sheets(sheet).Range($"{C4}5").Value2 = model.t2
			xapp.Sheets(sheet).Range($"{C4}6").Value2 = model.t3
			xapp.Sheets(sheet).Range($"{C4}7").Value2 = model.t4
			xapp.Sheets(sheet).Range($"{C4}8").Value2 = model.t4 + 0.01


			'Humedad
			xapp.Sheets(sheet).Range($"{C5}4").Value2 = model.h1
			xapp.Sheets(sheet).Range($"{C5}5").Value2 = model.h2
			xapp.Sheets(sheet).Range($"{C5}6").Value2 = model.h3
			xapp.Sheets(sheet).Range($"{C5}7").Value2 = model.h4
			xapp.Sheets(sheet).Range($"{C5}8").Value2 = model.h5 + 0.01


			Await Task.Delay(50)
			model.Ima = xapp.Sheets(sheet).Range($"{C1}3").Value2
			model.Isda = xapp.Sheets(sheet).Range($"{C1m}3").Value2
			model.Vm = xapp.Sheets(sheet).Range($"R3").Value2
			model.Vsd = xapp.Sheets(sheet).Range($"S3").Value2
			model.Tm = xapp.Sheets(sheet).Range($"T3").Value2
			model.Tsd = xapp.Sheets(sheet).Range($"U3").Value2
			model.Hm = xapp.Sheets(sheet).Range($"V3").Value2
			model.Hsd = xapp.Sheets(sheet).Range($"W3").Value2

			Await Task.Delay(50)
			workbook.SaveAs(fileout)
		Catch ex As Exception
			App.Toast(ex, Me)
		End Try


		Await Task.Delay(500)
		workbook.Close(False)
		xapp.Quit()
		workbook = Nothing
		xapp = Nothing

		MemoryManager.Flush()
	End Function



End Class
