Public Class clscheckDatetime
    Public Shared Function ConvertDateDBTh(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("yyyyMMdd", System.Globalization.CultureInfo.CreateSpecificCulture("th").DateTimeFormat)

        ' RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function
    Public Shared Function ConvertDateDBEn(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("yyyyMMdd", System.Globalization.CultureInfo.CreateSpecificCulture("en").DateTimeFormat)

        ' RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function
    Public Shared Function ConvertDateToShow(ByVal DateTime As Date) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("d/M/yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("Th").DateTimeFormat)

        Return RetDateTime
    End Function
    Public Shared Function ConvertDateToShow1(ByVal DateTime As Date) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("Th").DateTimeFormat)

        Return RetDateTime
    End Function
    Public Shared Function ConvertDateDBThLong(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String
        'yyyymmddhhmiss
        RetDateTime = DateTime.ToString("yyyyMMdd-HHmmss", System.Globalization.CultureInfo.CreateSpecificCulture("th").DateTimeFormat)
        ' RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function
    Public Shared Function ConvertDateEnShow(ByVal DateTime As Date) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("ddMMyyyy", System.Globalization.CultureInfo.CreateSpecificCulture("en").DateTimeFormat)

        Return RetDateTime

    End Function
    Public Shared Function ConvertTodayTH(ByVal day As String) As String
        'digit month to thaiMonth ex:01 to ���Ҥ�
        Dim thday As String = ""
        Select Case day
            Case "1"
                day = "จันทร์"
            Case "2"
                day = "อังคาร"
            Case "3"
                day = "พุธ"
            Case "4"
                day = "พฤหัสบดี"
            Case "5"
                day = "ศุกร์"
            Case "6"
                day = "เสาร์"
            Case "0"
                day = "อาทิตย์"
        End Select
        Return day
    End Function
End Class
