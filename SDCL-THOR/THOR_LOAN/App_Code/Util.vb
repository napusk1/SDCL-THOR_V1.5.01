Imports Microsoft.VisualBasic
Imports System.Data
Imports System.IO
Imports System.Web.Mail
Imports System.Net
Imports System.Drawing
'Imports System.Windows
Imports System.Globalization
Imports System.Drawing.Imaging
Imports System.Runtime.InteropServices

Namespace Utility
    Public Class Utill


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

        Public Shared Sub insertDefaultDDL(ByVal text As String, ByVal value As String, ByRef ddl As DropDownList)
            Dim item As New ListItem(text, value)
            ddl.Items.Insert(0, item)
        End Sub

        Public Shared Sub insertDDL(ByVal indes As Int16, ByVal text As String, ByVal value As String, ByRef ddl As DropDownList)
            Dim item As New ListItem(text, value)
            ddl.Items.Insert(indes, item)
        End Sub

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

        Public Shared Function byteArrayToImage(byteArrayIn As Byte()) As Image
            Dim bitmap As Byte() = byteArrayIn

            Dim img As Image
            Using image1 As Image = Image.FromStream(New MemoryStream(bitmap))
                ' Or Png
                image1.Save("output.jpg", ImageFormat.Jpeg)
                img = image1
            End Using


            Return img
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


        Public Shared Sub FileImageUpload(ByVal page As Page, ByRef FileUpload1 As FileUpload, ByRef strStatusUploads As Boolean _
                                          , ByRef lblFilePath As Label, ByRef lblFileName As Label)

            If FileUpload1.PostedFile.FileName <> "" Then
                'save ÀÒ¾
                Dim strFileInputName As String = FileUpload1.PostedFile.FileName
                Dim strFileInputType As String = FileUpload1.PostedFile.ContentType
                Dim strFileInputSize As Integer = FileUpload1.PostedFile.ContentLength
                Dim strFileName As String = FileUpload1.PostedFile.FileName
                'Dim mydir As IO.Directory

                ' ¡ÓË¹´Ê¶Ò¹Ð¡ÒÃ·Ó§Ò¹·Õè¶Ù¡µéÍ§ ÁÕ 2 Case ¤×Í ÁÕ¡ÒÃàÅ×Í¡ÃÙ»¡ÑºäÁèàÅ×Í¡ÃÙ»
                ' Dim strStatusUploads As Boolean = True

                If strFileInputName <> "" Then
                    ' µÃÇ¨ÊÍº¢¹Ò´¢Í§ä¿Åì ã¹·Õè¹ÕéäÁèà¡Ô¹ 500 K ÊÓËÃÑº¡ÒÃµÃÇ¨ÊÍº¨ÐµÃÇ¨ÊÍº¨Ò¡¨Ó¹Ç¹ byte «Öè§ä´é¨Ò¡ (File*1021)
                    Dim intMaxLimitSize As Integer = 3000
                    If CInt(Math.Floor(strFileInputSize / 1024)) > intMaxLimitSize Then
                        ' àÁ×èÍÁÕ¡ÒÃ Uplaods áÅéÇäÁè¶Ù¡µéÍ§à»ÅÕèÂ¹Ê¶Ò¹ÐãËé False
                        strStatusUploads = False
                        'alert(Me, "¢¹Ò´¢Í§ä¿Åì¨ÐµéÍ§äÁèà¡Ô¹ " & intMaxLimitSize & " KB")
                        ' page.ClientScript.RegisterClientScriptBlock(Me.GetType, "Onload", "<script>alert('¢¹Ò´¢Í§ä¿Åì¨ÐµéÍ§äÁèà¡Ô¹ " & intMaxLimitSize & " KB');</script>")
                        Utility.Js.alert(page, "¢¹Ò´¢Í§ä¿Åì¨ÐµéÍ§äÁèà¡Ô¹ " & intMaxLimitSize & " KB")
                        Exit Sub
                    End If
                    If strFileInputType <> "image/x-png" And strFileInputType <> "image/jpeg" And strFileInputType <> "image/pjpeg" And strFileInputType <> "image/gif" And strFileInputType <> "image/tiff" Then
                        ' àÁ×èÍÁÕ¡ÒÃ Uplaods áÅéÇäÁè¶Ù¡µéÍ§à»ÅÕèÂ¹Ê¶Ò¹ÐãËé False
                        strStatusUploads = False
                        ' alert(Me, "ª¹Ô´¢Í§ä¿ÅìÃÙ»ÀÒ¾¨ÐµéÍ§à»ç¹ GIF,JPG,PNG à·èÒ¹Ñé¹")
                        'page.ClientScript.RegisterClientScriptBlock(Me.GetType, "Onload", "<script>alert('ª¹Ô´¢Í§ä¿ÅìÃÙ»ÀÒ¾¨ÐµéÍ§à»ç¹ GIF,JPG,PNG à·èÒ¹Ñé¹');</script>")
                        Utility.Js.alert(page, "ª¹Ô´¢Í§ä¿ÅìÃÙ»ÀÒ¾¨ÐµéÍ§à»ç¹ GIF,JPG,PNG à·èÒ¹Ñé¹")
                        Exit Sub
                    Else
                        strFileName = System.IO.Path.GetFileName(strFileName)
                        Dim strInputFile As String = strFileName 'clsReadPathConfig.ChangeFileNameImage(strFileName)
                        FileUpload1.PostedFile.SaveAs(page.Server.MapPath("~/" & clsReadPathConfig.PathUploadsImage & "/" & strInputFile))
                        lblFilePath.Text = "~/" & clsReadPathConfig.PathUploadsImage & "/" & strInputFile
                        lblFileName.Text = strInputFile
                        'ImageBtn.ImageUrl = "~/" & clsReadPathConfig.PathUploadsImage & "/" & strInputFile

                    End If
                End If
            Else
                strStatusUploads = False
            End If
        End Sub

        Public Shared Sub FileUpload(ByVal page As Page, ByRef FileUpload1 As FileUpload, ByRef strStatusUploads As Boolean _
                                         , ByRef lblFilePath As Label, ByRef lblFileName As Label, Optional ByVal caseno As String = "")

            If FileUpload1.PostedFile.FileName <> "" Then
                'save file
                Dim strFileInputName As String = FileUpload1.PostedFile.FileName
                Dim strFileInputType As String = FileUpload1.PostedFile.ContentType
                Dim strFileInputSize As Integer = FileUpload1.PostedFile.ContentLength
                Dim strFileName As String = FileUpload1.PostedFile.FileName

                ' ¡ÓË¹´Ê¶Ò¹Ð¡ÒÃ·Ó§Ò¹·Õè¶Ù¡µéÍ§ ÁÕ 2 Case ¤×Í ÁÕ¡ÒÃàÅ×Í¡ä¿Åì áÅÐäÁèÁÕ
                If strFileInputName <> "" Then
                    Dim intMaxLimitSize As Integer = 4000 '2097152 = 2 Mb
                    If CInt(Math.Floor(strFileInputSize / 1024)) > intMaxLimitSize Then
                        ' àÁ×èÍÁÕ¡ÒÃ Uplaods áÅéÇäÁè¶Ù¡µéÍ§à»ÅÕèÂ¹Ê¶Ò¹ÐãËé False
                        strStatusUploads = False
                        'alert(Me, "¢¹Ò´¢Í§ä¿Åì¨ÐµéÍ§äÁèà¡Ô¹ " & intMaxLimitSize & " KB")
                        ' page.ClientScript.RegisterClientScriptBlock(Me.GetType, "Onload", "<script>alert('¢¹Ò´¢Í§ä¿Åì¨ÐµéÍ§äÁèà¡Ô¹ " & intMaxLimitSize & " KB');</script>")
                        Utility.Js.alert(page, "¢¹Ò´¢Í§ä¿Åì¨ÐµéÍ§äÁèà¡Ô¹ " & intMaxLimitSize & " KB")
                        Exit Sub
                    End If

                    If strFileInputType <> "application/pdf" And strFileInputType <> "application/msword" And _
                        strFileInputType <> "application/vnd.ms-excel" And strFileInputType <> "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" And _
                        strFileInputType <> "application/vnd.openxmlformats-officedocument.wordprocessingml.document" And strFileInputType <> "text/plain" And _
                        strFileInputType <> "image/x-png" And strFileInputType <> "image/png" And strFileInputType <> "image/jpeg" And strFileInputType <> "image/pjpeg" Then
                        ' àÁ×èÍÁÕ¡ÒÃ Uplaods áÅéÇäÁè¶Ù¡µéÍ§à»ÅÕèÂ¹Ê¶Ò¹ÐãËé False
                        strStatusUploads = False
                        Utility.Js.alert(page, "ª¹Ô´¢Í§ä¿Åìà»ç¹ PDF,WORD,EXCEL,Text à·èÒ¹Ñé¹")
                        Exit Sub
                    Else
                        strFileName = System.IO.Path.GetFileName(strFileName)
                        Dim strInputFile As String = clsReadPathConfig.ChangeFileNameImage(strFileName)
                        If caseno <> "" Then
                            FileUpload1.PostedFile.SaveAs(page.Server.MapPath("~/" & clsReadPathConfig.PathUploadsFile & "/" & caseno & "_" & strInputFile))
                            lblFilePath.Text = "~/" & clsReadPathConfig.PathUploadsFile & "/" & caseno & "_" & strInputFile
                        Else
                            FileUpload1.PostedFile.SaveAs(page.Server.MapPath("~/" & clsReadPathConfig.PathUploadsFile & "/" & strInputFile))
                            lblFilePath.Text = "~/" & clsReadPathConfig.PathUploadsFile & "/" & strInputFile
                        End If


                        lblFileName.Text = strFileName 'strInputFile
                        'ImageBtn.ImageUrl = "~/" & clsReadPathConfig.PathUploadsImage & "/" & strInputFile

                    End If
                End If
            Else
                strStatusUploads = False
            End If
        End Sub

        Public Shared Function getFileContentType(ByVal filename As String) As String

            Dim spFilename As String()
            Dim name As String = ""
            If filename.Trim <> "" Then
                spFilename = Split(filename, ".")
                name = spFilename(1)
            End If
            Return name
        End Function

        Public Shared Sub Deletefile(ByVal SourcePath As String, Optional ByRef strError As String = "")
            ' Dim myfile As FileIO.FileSystem
            Dim phyPath As String = HttpContext.Current.Server.MapPath("~") & GetPhysicalPath(SourcePath)
            Try
                If File.Exists(phyPath) Then
                    File.Delete(phyPath)
                End If
            Catch ex As Exception
                strError = "ไม่สามารถทำรายการได้เนื่องจากไฟล์ถูกใช้งานอยู่"
            End Try
        End Sub

        Public Shared Function MapPathReverse(ByVal fullServerPath As String) As String
            Return "~\" + fullServerPath.Replace(HttpContext.Current.Request.PhysicalApplicationPath, String.Empty)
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
                dateThai = sDate.Day & "&nbsp;" & _
                                       GetMonthThai(sDate.Month) & "&nbsp;" & _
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

        Public Shared Sub expandTextbox(ByRef textBox1 As TextBox)
            Dim row As Int16 = (textBox1.Text.Split(ControlChars.Lf).Length + 2)
            textBox1.Height = (textBox1.Text.Split(ControlChars.Lf).Length + 2) * textBox1.Height.Value
        End Sub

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
    Public Class Misc
        Public Shared Sub AddModule(ByVal objPane As HtmlTableCell, _
                                    ByVal objModule As Control, _
                                    Optional ByVal strAlignment As String = "", _
                                    Optional ByVal strBorder As String = "")
            objPane.Controls.Add(objModule)
            objPane.Visible = True
        End Sub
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



    End Class

    'Public Class clsSendMail

    '    Public Shared Function SendMail(ByVal subject As String, ByVal toMail As String, ByVal sBody As String) As String

    '        Dim emailaddress As String = System.Configuration.ConfigurationManager.AppSettings("mailaddress")
    '        Dim emailpass As String = System.Configuration.ConfigurationManager.AppSettings("mailpass")
    '        Dim mailhost As String = System.Configuration.ConfigurationManager.AppSettings("mailhost")
    '        Dim mailport As String = System.Configuration.ConfigurationManager.AppSettings("mailport")
    '        Dim maildomain As String = System.Configuration.ConfigurationManager.AppSettings("maildomain")
    '        Dim rs As String = ""

    '        Try
    '            Dim fromAddress = emailaddress
    '            Dim toAddress = toMail
    '            Dim fromPassword As String = emailpass
    '            Dim smtp = New System.Net.Mail.SmtpClient()
    '            If True Then
    '                'smtp.Host = "smtp.gmail.com"
    '                'smtp.Port = 587
    '                smtp.Host = mailhost
    '                smtp.Port = mailport
    '                smtp.EnableSsl = True
    '                smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network
    '                smtp.Credentials = New NetworkCredential(fromAddress, fromPassword, maildomain)

    '                smtp.Timeout = 20000
    '            End If
    '            smtp.Send(fromAddress, toAddress, subject, sBody)

    '            '=======================================================
    '            'Service provided by Telerik (www.telerik.com)
    '            'Conversion powered by NRefactory.
    '            'Twitter: @telerik
    '            'Facebook: facebook.com/telerik
    '            '=======================================================
    '        Catch ex As Exception
    '            rs = ex.Message.ToString
    '        End Try

    '        Return rs
    '    End Function

    'End Class
End Namespace

