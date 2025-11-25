Public Class LogPresenter

    Private model As Dictionary(Of String, LogModel)
    'Private oldValue As String = Date.Now.ToString()

    Sub New(filename As String)
        Me.model = New Dictionary(Of String, LogModel)
        Dim log = New LogModel(filename)
        model.Add(filename, log)
    End Sub

    Public Function Write(filename As String, datetime As String, username As String, typeOfLog As Integer, content As String) As String
        Dim d = Date.Now
        datetime =
            d.Year.ToString("0000") + "-" +
            d.Month.ToString("00") + "-" +
            d.Day.ToString("00") + " " +
            d.Hour.ToString("00") + ":" +
            d.Minute.ToString("00") + ":" +
            d.Second.ToString("00") + "." +
            d.Millisecond.ToString("000")

        Dim message = datetime + vbTab + username + vbTab + typeOfLog.ToString() + vbTab + content
        model(filename).Add(message)
        Return datetime

        'Temporalmente calcular la diferencia entre el dato actual y el dato enterior
        'Dim d1 = CDate(datetime)
        'Dim d2 = CDate(oldValue)
        'Dim time As System.TimeSpan = d1.Subtract(d2)
        'Me.oldValue = datetime
        'model(filename).Add("DIFF => " + time.Milliseconds.ToString() + vbTab + vbTab + message)
    End Function

    Public Sub Write(content As String, typeOfLog As Integer)
        Dim d = Date.Now
        Dim dateTime =
            d.Year.ToString("0000") + "-" +
            d.Month.ToString("00") + "-" +
            d.Day.ToString("00") + " " +
            d.Hour.ToString("00") + ":" +
            d.Minute.ToString("00") + ":" +
            d.Second.ToString("00") + "." +
            d.Millisecond.ToString("000")

        Dim usuario = $"{SessionManager.CurrentSession.NombreCompeto}"
        Dim message = $"{dateTime}{vbTab}{usuario}{vbTab}{typeOfLog}{vbTab}{content}{vbNewLine}"
        model(LogModel.Filename1).Add(message)
    End Sub

End Class
