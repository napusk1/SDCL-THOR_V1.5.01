Public Class clscheckDatetime
    Public Shared Function ConvertDateDBTh(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("yyyyMMdd", System.Globalization.CultureInfo.CreateSpecificCulture("th").DateTimeFormat)

        ' RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function
End Class
