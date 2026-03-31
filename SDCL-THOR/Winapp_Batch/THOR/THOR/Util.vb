Imports System.Configuration
Imports System.Globalization
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient

Public Class Util


    Public Shared Function FileNameEncoder(ByVal filename As String) As String
        ' If HttpContext.Current.Request.Browser. = "IE" Then
        filename = Uri.EscapeDataString(Path.GetFileNameWithoutExtension(filename)).Replace("%20", " ") + Path.GetExtension(filename)
        ' End If

        Return filename
    End Function
    Public Shared Sub CreateDatatable(ByVal dt As DataTable, ByVal colName As String, ByVal colType As Object, ByVal value As String, ByVal dr As DataRow)
        Dim col As New DataColumn(colName, colType)
        dt.Columns.Add(col)
        dr(colName) = value
    End Sub

    Public Shared Sub SetCalendar(ByRef objForClick As Object, ByVal objForShow As Object, Optional ByVal objClear As Object = Nothing)
        objForClick.Attributes.Add("onclick", "showCalendar('" & objForShow.ClientID & "');")
        objForClick.Style.Add("cursor", "hand")

        If Not IsNothing(objClear) Then
            objClear.Attributes.Add("onclick", "document.all." & objForShow.ClientID & ".value='';")
            objClear.Style.Add("cursor", "hand")
        End If
    End Sub


    Public Shared Function cutComma(ByVal str As String) As String
        Dim sTmp As String = ""
        If str <> "" Then
            If str <> "0" Then
                Dim sStr() As String
                sStr = str.Split(",")
                For a As Integer = 0 To sStr.Length - 1
                    sTmp = sTmp + sStr(a)
                Next
            Else
                sTmp = "0"
            End If
        Else
            sTmp = "0"
        End If

        Return (sTmp)
    End Function




    'เช็คเลขบัตรประชาชน
    Public Shared Function CheckDigit(ByVal StrIdCard As String) As Boolean
        Dim IdCard As String = StrIdCard

        Dim Num(12) As Integer
        Dim SumNum As Integer

        For i As Integer = 0 To 12
            Num(i) = IdCard.Substring(i, 1)
            If i <> 12 Then
                Num(i) = Num(i) * (13 - i)
                SumNum += Num(i)
            End If
        Next
        SumNum = 11 - (SumNum Mod 11)
        If SumNum >= 10 Then
            SumNum = (SumNum Mod 10)
        End If
        If Num(12) <> SumNum Then
            Return False
        Else
            Return True
        End If

    End Function

    'เช็คเลขที่บัญชี
    Public Shared Function CheckDigitAcc(ByVal sAccNo As String, Optional ByVal lDigit As Boolean = False) As String

        Dim i As Integer, j As Integer, k As Integer, m As Integer, nLen As Integer, sDigit As String, strAccNo As String
        nLen = IIf(lDigit, Len(Trim(sAccNo)) - 1, Len(Trim(sAccNo)))
        strAccNo = Trim(sAccNo)
        'Support Accno 12 digit.-- CBS

        For i = 1 To nLen
            j = IIf(j = 2, 1, 2)
            m = Str(Val(Mid(strAccNo, i, 1)) * j)
            If nLen = 11 And Val(m) >= 10 Then m = Val(Right(m, 1)) + 1
            k = k + Val(Right(m, 1))
        Next i

        sDigit = Str(10 - Val(Right(Str(k), 1)))
        CheckDigitAcc = Right(sDigit, 1)

        Return CheckDigitAcc

        'µÑÇÍÂèÒ§
        '-------------------------
        'Dim ChkD As String
        '
        'ChkD = CheckDigitAcc(Str_Account, True)
        '
        'If ChkD <> Right(Trim(Str_Account), 1) Then
        '    LblShowError.Visible = True
        '    LblShowError.Text = MessageCTL.infoMessage(Me.ImgShowError, "W008", "")
        '    Exit Function
        'End If
        '--------------------------

    End Function




    Public Shared Function ImageToBase64(ByVal Images As Bitmap, ByVal format As System.Drawing.Imaging.ImageFormat) As String

        Using ms As MemoryStream = New MemoryStream()
            'Convert Image to byte()
            Images.Save(ms, format)
            Dim imageBytes As Byte() = ms.ToArray()

            'Convert byte[] to Base64 String
            Dim base64String As String = Convert.ToBase64String(imageBytes)
            Return base64String
        End Using
    End Function

    Public Shared Function ImageToByte(ByVal Images As Image, ByVal format As System.Drawing.Imaging.ImageFormat) As Byte()

        Using ms As MemoryStream = New MemoryStream()
            'Convert Image to byte()
            Images.Save(ms, format)
            Dim imageBytes As Byte() = ms.ToArray()

            'Convert byte[] to Base64 String
            ' Dim base64String As String = Convert.ToBase64String(imageBytes)
            Return imageBytes
        End Using
    End Function

    Public Shared Function Base64StringToBitmap(base64String As String) As Bitmap
        Dim bmpReturn As Bitmap = Nothing

        Dim byteBuffer As Byte() = Convert.FromBase64String(base64String)
        Dim memoryStream As New MemoryStream(byteBuffer)

        memoryStream.Position = 0

        bmpReturn = DirectCast(Bitmap.FromStream(memoryStream), Bitmap)

        memoryStream.Close()
        memoryStream = Nothing
        byteBuffer = Nothing

        Return bmpReturn
    End Function

    Public Shared Function Base64ToImage(ByVal base64String As String) As Bitmap

        'Dim img As New System.Drawing.Bitmap(base64String)
        'img.Save(Response.OutputStream, System.Drawing.Imaging.ImageFormat.Jpeg)

        'Convert Base64 String to byte[]
        Dim imageBytes As Byte() = Convert.FromBase64String(base64String)
        Dim ms As MemoryStream = New MemoryStream(imageBytes, 0, imageBytes.Length)

        'Convert byte[] to Image
        ms.Write(imageBytes, 0, imageBytes.Length)
        Dim images As New Bitmap(ms)

        Return images
    End Function

    Public Shared Function ImageToByte(img As Image) As Byte()
        Dim converter As New ImageConverter()
        Return DirectCast(converter.ConvertTo(img, GetType(Byte())), Byte())
    End Function

    Public Shared Function GetResizedImage(ByRef oldImage As Bitmap, ByVal maxWidth As Integer, ByVal maxHeight As Integer) As Bitmap
        Dim newImage As Bitmap = Nothing
        If oldImage.Width > maxWidth And oldImage.Height > maxHeight Then
            Dim imgRatio As Decimal = CType(oldImage.Width, Decimal) / CType(oldImage.Height, Decimal)
            Dim maxRatio As Decimal = CType(maxWidth, Decimal) / CType(maxHeight, Decimal)
            If imgRatio = maxRatio Then
                newImage = New Bitmap(oldImage, maxWidth, maxHeight)
            ElseIf imgRatio < maxRatio Then
                Dim newRatio As Decimal = CType(maxHeight, Decimal) / CType(oldImage.Height, Decimal)
                Dim newWidth As Int32 = Decimal.Round(newRatio * oldImage.Width)
                If maxWidth <= 150 And maxHeight <= 150 Then
                    newImage = oldImage.GetThumbnailImage(newWidth, maxHeight, Nothing, New IntPtr())
                Else
                    newImage = New Bitmap(oldImage, newWidth, maxHeight)
                End If
            Else
                Dim newRatio As Decimal = CType(maxWidth, Decimal) / CType(oldImage.Width, Decimal)
                Dim newHeight As Int32 = CType(Decimal.Round(newRatio * oldImage.Height), Int32)
                If maxWidth <= 150 And maxHeight <= 150 Then
                    newImage = oldImage.GetThumbnailImage(maxWidth, newHeight, Nothing, New IntPtr())
                Else
                    newImage = New Bitmap(oldImage, maxWidth, newHeight)
                End If
            End If
        Else
            newImage = New Bitmap(oldImage)
        End If
        Return newImage
    End Function





    Public Shared Function getFileContentType(ByVal filename As String) As String

        Dim spFilename As String()
        Dim name As String = ""
        If filename.Trim <> "" Then
            spFilename = Split(filename, ".")
            name = spFilename(1)
        End If
        Return name
    End Function





    Public Shared Function GetPhysicalPath(ByVal virtualPath As String) As String
        'string rootpath = Server.MapPath("~/");
        'physicalPath = physicalPath.Replace(rootpath, "");
        'physicalPath = physicalPath.Replace("\\", "/");
        'return "~/" + physicalPath;
        Dim physicalPath As String = virtualPath.Replace("~/", "\")
        physicalPath = physicalPath.Replace("/", "\")

        Return physicalPath

    End Function


    Public Shared Function GetMonthThai(ByVal monthNo As Integer) As String

        Dim mMonthName As String = Nothing
        Select Case monthNo
            Case "1" : mMonthName = "มกราคม"
            Case "2" : mMonthName = "กุมภาพันธ์"
            Case "3" : mMonthName = "มีนาคม"
            Case "4" : mMonthName = "เมษายน"
            Case "5" : mMonthName = "พฤษภาคม"
            Case "6" : mMonthName = "มิถุนายน"
            Case "7" : mMonthName = "กรกฏาคม"
            Case "8" : mMonthName = "สิงหาคม"
            Case "9" : mMonthName = "กันยายน"
            Case "10" : mMonthName = "ตุลาคม"
            Case "11" : mMonthName = "พฤศจิกายน"
            Case "12" : mMonthName = "ธันวาคม"
            Case "0" : mMonthName = "-"
            Case Else : mMonthName = monthNo
        End Select

        GetMonthThai = mMonthName

    End Function

    Public Shared Function GetDateThai(ByVal sDate As Date) As String
        Dim dateThai As String = ""
        If Not IsDBNull(sDate) Then
            dateThai = sDate.Day & "&nbsp;" &
                                       GetMonthThai(sDate.Month) & "&nbsp;" &
                                       IIf(sDate.Year > 2500, sDate.Year, Int(sDate.Year) + 543)
        End If


        'GetDateThai = Right("00" & sDate.Day, 2) & "&nbsp;" & _
        '              GetMonthThai(sDate.Month) & "&nbsp;" & _
        '              IIf(sDate.Year > 2500, sDate.Year, Int(sDate.Year) + 543)

        Return dateThai
    End Function

    Public Shared Function FormatID(ByVal UserID As String) As String
        Dim NewID As String = ""
        If UserID.Length < 8 Then
            Dim id1 As String = Left(UserID, 2)
            Dim id2 As String = Mid(UserID, 3, 4)
            Dim id3 As String = Right(UserID, 1)

            NewID = id1 & "-" & id2 & "-" & id3
        Else
            NewID = UserID
        End If

        Return NewID
    End Function



    Public Shared Function ConvertDateThShow(ByVal sDate As String, ByVal sDateFormat As String) As String
        Dim dateString As String = String.Empty
        If Not String.IsNullOrEmpty(sDate) Then
            Dim dateFormat As New DateTimeFormatInfo()
            dateFormat.ShortDatePattern = "dd/MM/yyyy"
            dateFormat.DateSeparator = "/"
            Dim objDate As DateTime = Convert.ToDateTime(sDate, dateFormat)
            dateString = objDate.ToString(sDateFormat)
        End If
        Return dateString
    End Function
End Class


Public Class clsReadPathConfig
    Public Shared Function PathUploadsFile() As String
        Dim strPathUploadsImage As String
        strPathUploadsImage = ConfigurationManager.AppSettings("PathFile")
        Return strPathUploadsImage
    End Function
    Public Shared Function PathUploadsImage() As String
        Dim strPathUploadsImage As String
        strPathUploadsImage = ConfigurationManager.AppSettings("PathImg")
        Return strPathUploadsImage
    End Function
    Public Shared Function ChangeFileNameImage(ByVal strInputFileName As String) As String

        Dim strGetFileName As String
        Dim strNewFileName As String

        strGetFileName = System.IO.Path.GetFileName(strInputFileName)
        strNewFileName = Format(Now, "yyyy_MM_dd_HH_mm_ss") & strGetFileName

        Return strNewFileName

    End Function

    Public Shared Function ConvertDateTimeDBEng(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en").DateTimeFormat)
        ' RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function
    Public Shared Function ConvertDateDBToShowTH(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String = ""

        Try
            RetDateTime = DateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("th").DateTimeFormat)
            Dim c As String = Right(RetDateTime, 4)
            If c > 3000 Then
                c = CInt(c) - 543
            End If

            RetDateTime = Replace(RetDateTime, Right(RetDateTime, 4), c)
        Catch ex As Exception

        End Try

        Return RetDateTime

    End Function
    Public Shared Function ConvertDateDBFromACtoBC(ByVal Text As String) As String
        Dim RetDateTime As String = ""

        'Dim year As String = (Text).Substring(0, 4)
        'Dim month As String = (Text).Substring(4, 2)
        'Dim day As String = (Text).Substring(6, 2)
        'Dim Hr As String = (Text).Substring(9, 2)
        'Dim Mn As String = (Text).Substring(11, 2)
        If Text.Length = 10 Then
            Dim tx() As String
            Dim year As String
            Dim month As String
            Dim day As String
            tx = Text.Split("/")
            year = tx(2)
            month = tx(1)
            day = tx(0)

            If CInt(year) < 2500 Then
                year = CInt(year) + 543
            End If

            RetDateTime = year & month & day '& "  " & Hr & ":" & Mn
        End If

        Return RetDateTime
    End Function
    Public Shared Function ConvertDateDBEng(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("yyyyMMdd", System.Globalization.CultureInfo.CreateSpecificCulture("en").DateTimeFormat)
        ' RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function

    Public Shared Function ConvertDateEng(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("en").DateTimeFormat)
        ' RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function



    Public Shared Function ConvertDateDBThForUploadFilePage(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("yyyyMMdd", System.Globalization.CultureInfo.CreateSpecificCulture("th").DateTimeFormat)
        Dim c As String = Left(RetDateTime, 4)
        If c > 3000 Then
            c = CInt(c) - 543
        End If

        RetDateTime = Replace(RetDateTime, Left(RetDateTime, 4), c)

        ' RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function

    Public Shared Function ConvertDateDBThNoGlobal(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String
        RetDateTime = DateTime.ToString("yyyyMMdd")
        'RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function

    Public Shared Function ConvertDateDBThLong(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String
        'yyyymmddhhmiss
        RetDateTime = DateTime.ToString("yyyyMMddhhmmss", System.Globalization.CultureInfo.CreateSpecificCulture("th").DateTimeFormat)
        ' RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function

    Public Shared Function ConvertDateThShow(ByVal DateTime As Date) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("ddMMyyyy", System.Globalization.CultureInfo.CreateSpecificCulture("Th").DateTimeFormat)

        Return RetDateTime

    End Function

    Public Shared Function ConvertDateEnShow(ByVal DateTime As Date) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("ddMMyyyy", System.Globalization.CultureInfo.CreateSpecificCulture("en").DateTimeFormat)

        Return RetDateTime

    End Function

    Public Shared Function ConvertDateToShow(ByVal DateTime As Date) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("Th").DateTimeFormat)

        Return RetDateTime
    End Function


    Public Shared Function ConvertDateTimeDBEngSearch(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en").DateTimeFormat)
        'RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function

    Public Shared Function ConvertDateDBTHSearch(ByVal Text As String) As String
        Dim RetDateTime As String = ""

        'Dim year As String = (Text).Substring(0, 4)
        'Dim month As String = (Text).Substring(4, 2)
        'Dim day As String = (Text).Substring(6, 2)
        'Dim Hr As String = (Text).Substring(9, 2)
        'Dim Mn As String = (Text).Substring(11, 2)
        If Text.Length = 10 Then
            Dim year As String = (Text).Substring(6, 4)
            Dim month As String = (Text).Substring(3, 2)
            Dim day As String = (Text).Substring(0, 2)
            RetDateTime = year & month & day '& "  " & Hr & ":" & Mn
        End If

        Return RetDateTime
    End Function

    Public Shared Function ConvertDateExcelToDB(ByVal Text As String) As String
        Dim RetDateTime As String = ""
        Dim a As String() = Split(Text, "/")
        Dim y As String = a(2)
        Dim m As String = a(1)
        Dim d As String = a(0)

        If m.Length <> 2 Then
            m = "0" & m
        End If
        If d.Length <> 2 Then
            d = "0" & d
        End If

        If y.Length < 4 Then
            If Left(y, 1) > 5 Then
                y = "25" & y
            Else
                y = "20" & y
            End If
        End If

        If y > 2500 Then
            y = y
        Else
            y = y + 543
        End If

        RetDateTime = y & m & d '& "  " & Hr & ":" & Mn

        Return RetDateTime
    End Function

    Public Shared Function ConvertDateDBTH_ToShow(ByVal Text As String) As String
        Dim RetDateTime As String

        Dim year As String = (Text).Substring(0, 4)
        Dim month As String = (Text).Substring(4, 2)
        Dim day As String = (Text).Substring(6, 2)
        'Dim Hr As String = (Text).Substring(9, 2)
        'Dim Mn As String = (Text).Substring(11, 2)

        RetDateTime = day & "/" & month & "/" & year '& "  " & Hr & ":" & Mn

        Return RetDateTime
    End Function
    Public Shared Function getData(_sql As [String]) As DataTable
        Dim dt As New DataTable()
        dt = New DataTable()
        Dim _ConnectionString As [String] = ConfigurationManager.ConnectionStrings("constr").ConnectionString

        Using conn = New SqlConnection(_ConnectionString)
            conn.Open()
            Dim cmd As New SqlCommand(_sql, conn)
            Dim daPath As New SqlDataAdapter(cmd)
            daPath.Fill(dt)
            conn.Close()
        End Using
        Return dt
    End Function
    Public Shared Function ConvertDateDBTh(ByVal DateTime As DateTime) As String
        Dim RetDateTime As String

        RetDateTime = DateTime.ToString("yyyyMMdd", System.Globalization.CultureInfo.CreateSpecificCulture("th").DateTimeFormat)

        ' RetDateTime = RetDateTime & " " & DateTime.Hour.ToString & ":" & DateTime.Minute.ToString & ":" & DateTime.Second.ToString
        'Format(Cdate(Me.txtRegDate.Text),"yyyy-MM-dd")
        Return RetDateTime

    End Function
    Public Shared Function ConvertYMtoMYtoShow(ByVal DateTime As String) As String

        'DateTime = format YYYYMM
        Dim RetDateTime As String  'RetDateTime = format MM/YYYY
        Dim LenText As Integer = DateTime.Length
        LenText = LenText - 4

        Dim year As String = (DateTime).Substring(0, 4)
        Dim month As String = (DateTime).Substring(4, LenText)
        If month.Length = 1 Then
            month = "0" & month
        End If

        RetDateTime = month & "/" & year

        Return RetDateTime

        ' วิธีใช้ Dim s As String = Utility.clscheckDatetime.ConvertYMtoMYtoShow("25549")

    End Function

    '==== create by Cheamchit 14-10-2554        
    Public Shared Function ConvertToThaiMonth(ByVal month As String) As String
        'digit month to thaiMonth ex:01 to มกราคม
        Dim thMonth As String = ""
        Select Case month
            Case "01"
                thMonth = "มกราคม"
            Case "02"
                thMonth = "กุมภาพันธ์"
            Case "03"
                thMonth = "มีนาคม"
            Case "04"
                thMonth = "เมษายน"
            Case "05"
                thMonth = "พฤษภาคม"
            Case "06"
                thMonth = "มิถุนายน"
            Case "07"
                thMonth = "กรกฏาคม"
            Case "08"
                thMonth = "สิงหาคม"
            Case "09"
                thMonth = "กันยายน"
            Case "10"
                thMonth = "ตุลาคม"
            Case "11"
                thMonth = "พฤศจิกายน"
            Case "12"
                thMonth = "ธันวาคม"
        End Select
        Return thMonth
    End Function


    Public Shared Function convertDateThaiLong(ByVal DateTime As Date) As String
        Dim year As String
        Dim day As String
        Dim month As String
        Dim DateT As String = ConvertDateTimeDBEngSearch(DateTime)
        year = Left(DateT, 4) + 543
        day = Right(DateT, 2)
        month = ConvertToThaiMonth(Mid(DateT, 6, 2))

        Return day & " " & month & " " & year
    End Function

    'คำนวณอายุกรมธรรม์หรือคำนวณวันเกิด วันเดือนปี
    Public Shared Function CalAgeYMD(ByVal SDate As Date, ByVal Edate As Date) As String
        Dim intYear As Integer
        Dim intMonth As Integer, intDay As Integer
        Dim strDate As String = ""
        Dim strDateY As String = ""
        Dim strDateM As String = ""
        Dim strDateD As String = ""
        If SDate < Edate Then
            intMonth = DateDiff("m", SDate, Edate)
            intDay = DateDiff("d", DateAdd("m", intMonth, SDate), Edate)
            If intDay < 0 Then
                intMonth = intMonth - 1
                intDay = DateDiff("d", DateAdd("m", intMonth, SDate), Edate)
            End If
            intYear = intMonth \ 12
            intMonth = intMonth Mod 12

            If intYear <> 0 Then
                strDateY = intYear & " ปี "
            End If
            If intMonth <> 0 Then
                strDateM = intMonth & " เดือน "
            End If
            If intDay <> 0 Then
                strDateD = intDay & " วัน"
            End If
            strDate = strDateY & strDateM & strDateD

        Else
            strDate = "0" ' ("จำนวนวันที่เริ่มต้องน้อยกว่าวันที่สิ้นสุด")
        End If

        Return strDate
    End Function

    Public Shared Function CalAgeYear(ByVal SDate As Date, ByVal Edate As Date) As Integer
        Dim intYear As Integer
        Dim intMonth As Integer, intDay As Integer
        Dim strDate As String = ""
        Dim strDateY As Integer = 0
        Dim strDateM As String = ""
        Dim strDateD As String = ""
        If SDate < Edate Then
            intMonth = DateDiff("m", SDate, Edate)
            intDay = DateDiff("d", DateAdd("m", intMonth, SDate), Edate)
            If intDay < 0 Then
                intMonth = intMonth - 1
                intDay = DateDiff("d", DateAdd("m", intMonth, SDate), Edate)
            End If
            intYear = intMonth \ 12
            intMonth = intMonth Mod 12

            If intYear <> 0 Then
                strDateY = intYear
            End If
            'If intMonth <> 0 Then
            '    strDateM = intMonth
            'End If
            'If intDay <> 0 Then
            '    strDateD = intDay
            'End If

            strDate = strDateY '& strDateM & strDateD

        Else
            strDate = 0 ' ("จำนวนวันที่เริ่มต้องน้อยกว่าวันที่สิ้นสุด")
        End If

        Return strDate
    End Function

    Public Shared Function getDateNoWeekend(ByVal dateFrom As Date, ByVal dayTo As Integer) As Date

        Try
            For i As Integer = 1 To dayTo
                dateFrom = DateAdd(DateInterval.Day, 1, dateFrom)

                Select Case Weekday(dateFrom)
                    Case 1
                        dateFrom = DateAdd(DateInterval.Day, 1, dateFrom)

                    Case 7
                        dateFrom = DateAdd(DateInterval.Day, 2, dateFrom)

                End Select
            Next
        Catch ex As Exception

        End Try

        Return dateFrom
    End Function

End Class

