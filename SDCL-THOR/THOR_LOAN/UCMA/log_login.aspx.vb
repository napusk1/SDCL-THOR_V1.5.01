
Imports System.Data
Imports System.Data.SqlClient
Imports OfficeOpenXml
Imports OfficeOpenXml.Style

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        If IsNothing(Session("USER")) Then
            Session("ERROR") = "หมดเวลากรุณา Login ใหม่"
            Response.Redirect("~/SignInPage.aspx")
            Return
        Else
            oUser = Session("USER")
            'If oUser.USRGroup <> "C" Then
            '    Response.Redirect("~/SignInPage.aspx")
            '    Session.Clear()
            '    Return
            'End If
        End If


        If Not Me.IsPostBack Then
            txtdate_start.Text = CStr(Utility.clscheckDatetime.ConvertDateToShow(Date.Now.Date))
            txtdate_end.Text = CStr(Utility.clscheckDatetime.ConvertDateToShow(Date.Now.Date))




        End If

        txtdate_start.Attributes.Add("readonly", "readonly")
        txtdate_start.BackColor = System.Drawing.Color.White
        txtdate_end.Attributes.Add("readonly", "readonly")
        txtdate_end.BackColor = System.Drawing.Color.White

    End Sub


    Private Sub show()

        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(3) {}


        Dim strsql As [String] = "select  " &
                                "isnull(emp_id,'') emp_id,  " &
                                "isnull(user_ad,'') user_ad,  " &
                                "isnull(emp_fullname,'') emp_fullname,  " &
                                "case when left(Action_Date_Time,8) is null " &
                                "then ''   " &
                                "else right(isnull(left(Action_Date_Time,8),''),2)+'/'+SUBSTRING(isnull(left(Action_Date_Time,8),''),5,2)+'/'+LEFT(isnull(left(Action_Date_Time,8),''),4) +' '+  " &
                                "ISNULL(substring(Action_Date_Time,10,2),'')+':'+ISNULL(substring(Action_Date_Time,12,2),'')+':'+ISNULL(substring(Action_Date_Time,14,2),'') end as Action_Date_Time, " &
                                "isnull(ip,'') ip,  " &
                                "isnull(type,'') type,  " &
                                "isnull(status,'') status  " &
                                "from tbl_log_login where 1=1 "




        strsql += " and left(Action_Date_Time,8) >= @action_date_start "
        strsql += " and left(Action_Date_Time,8) <= @action_date_end "

        If Trim(txt_username.Text) <> "" Then
            strsql += " and user_ad like '%'+@user_ad+'%'  "
        End If

        strsql += "order by left(Action_Date_Time,8) , right(Action_Date_Time,6)  "


        param(0) = New SqlParameter("@action_date_start", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_start.Text)))
        param(1) = New SqlParameter("@action_date_end", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_end.Text)))
        param(2) = New SqlParameter("@user_ad", Trim(txt_username.Text))



        dt = Utility.DatabaseConn.getData(strsql, param)

        '================== Export Excel ==================

        If dt.Rows.Count > 0 Then
            Using package = New ExcelPackage()
                Dim workbook = package.Workbook




                Dim xls = workbook.Worksheets.Add("ประวัติการเข้าใช้งานระบบ")

                '*** FONT
                'xls.Cells("A1:M1").Style.Font.Size = 16
                'xls.Cells("A1:M1").Style.Font.Name = "TH SarabunPSK"
                'xls.Cells("A1:M1").Style.Font.Bold = True


                '*** เนื้อหาส่วนหัว    
                '*** Column Detail
                'xls.Cells("A1:M1").Style.Border.Top.Style = ExcelBorderStyle.Thin
                'xls.Cells("A1:M1").Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                'xls.Cells("A1:M1").Style.Border.Left.Style = ExcelBorderStyle.Thin
                'xls.Cells("A1:M1").Style.Border.Right.Style = ExcelBorderStyle.Thin
                'xls.Cells("A1:M1").Style.Border.Top.Color.SetColor(System.Drawing.Color.Black)
                'xls.Cells("A1:M1").Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black)
                'xls.Cells("A1:M1").Style.Border.Left.Color.SetColor(System.Drawing.Color.Black)
                'xls.Cells("A1:M1").Style.Border.Right.Color.SetColor(System.Drawing.Color.Black)
                xls.Cells("A1").Value = "ลำดับที่"
                xls.Cells("B1").Value = "รหัสพนักงาน"
                xls.Cells("C1").Value = "User Login"

                '                RichText.Text = "R100-0.06"
                '                ExcelFont Font = workbook.CreateFont()
                'Font.IsSubscript = True
                '                Range.RichText.SetFont(4, 8, Font)

                xls.Cells("D1").Value = "ชื่อผู้ใช้งาน"
                xls.Cells("E1").Value = "วันและเวลาที่เข้าใช้งาน"
                xls.Cells("F1").Value = "เข้าใช้งานจาก IP"
                xls.Cells("G1").Value = "ประเภทการเข้าใช้งาน"
                xls.Cells("H1").Value = "สถานะ LogOn/LogOut"

                Dim startRows As Integer = 2
                For i As Integer = 0 To dt.Rows.Count - 1

                    '*** font
                    'xls.Cells("A" + CStr((i + startRows)) + ":i" + CStr((i + startRows))).Style.Font.Size = 16
                    'xls.Cells("A" + CStr((i + startRows)) + ":i" + CStr((i + startRows))).Style.Font.Name = "TH SarabunPSK"

                    '*** Data
                    '---- ลำดับที่
                    'xls.Cells("A" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    xls.Cells("A" + CStr((i + startRows))).Value = CStr(i + 1)

                    '---- รหัสพนักงาน
                    'xls.Cells("B" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    xls.Cells("B" + CStr((i + startRows))).Value = dt(i)("emp_id").ToString

                    '---- User Login
                    'xls.Cells("C" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    xls.Cells("C" + CStr((i + startRows))).Value = dt(i)("user_ad").ToString


                    '---- ชื่อผู้ใช้งาน
                    'xls.Cells("D" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    xls.Cells("D" + CStr((i + startRows))).Value = dt(i)("emp_fullname").ToString


                    '---- วันที่ และเวลาที่เข้าใช้งาน
                    ' xls.Cells("E" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    xls.Cells("E" + CStr((i + startRows))).Value = dt(i)("Action_Date_Time").ToString


                    '---- เข้าใช้งานจาก IP
                    'xls.Cells("G" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    xls.Cells("F" + CStr((i + startRows))).Value = dt(i)("ip").ToString


                    '---- ประเภทการเข้าใช้งาน
                    'xls.Cells("H" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    xls.Cells("G" + CStr((i + startRows))).Value = dt(i)("type").ToString


                    '---- สถานะ LogIn/LogOut
                    'xls.Cells("I" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    xls.Cells("H" + CStr((i + startRows))).Value = dt(i)("status").ToString






                    '*** Border
                    'xls.Cells("A" + CStr((i + startRows)) + ":M" + CStr((i + startRows))).Style.Border.Top.Style = ExcelBorderStyle.Thin
                    'xls.Cells("A" + CStr((i + startRows)) + ":M" + CStr((i + startRows))).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                    'xls.Cells("A" + CStr((i + startRows)) + ":M" + CStr((i + startRows))).Style.Border.Left.Style = ExcelBorderStyle.Thin
                    'xls.Cells("A" + CStr((i + startRows)) + ":M" + CStr((i + startRows))).Style.Border.Right.Style = ExcelBorderStyle.Thin
                    'xls.Cells("A" + CStr((i + startRows)) + ":M" + CStr((i + startRows))).Style.Border.Top.Color.SetColor(System.Drawing.Color.Black)
                    'xls.Cells("A" + CStr((i + startRows)) + ":M" + CStr((i + startRows))).Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black)
                    'xls.Cells("A" + CStr((i + startRows)) + ":M" + CStr((i + startRows))).Style.Border.Left.Color.SetColor(System.Drawing.Color.Black)
                    'xls.Cells("A" + CStr((i + startRows)) + ":M" + CStr((i + startRows))).Style.Border.Right.Color.SetColor(System.Drawing.Color.Black)


                Next



                '*** autofit
                xls.Cells(xls.Dimension.Address).AutoFitColumns()

                Dim filename As String


                filename = "ประวัติการเข้าใช้งานระบบ_" + Date.Now.ToLongDateString + ".xlsx"


                'package.SaveAs(New FileInfo(Server.MapPath(xlsx_path + filename)))



                Response.Clear()
                Response.ContentType = "application/vnd.ms-excel"
                Response.AddHeader(
                        "content-disposition",
                        String.Format("attachment;  filename={0}", filename))
                Response.BinaryWrite(package.GetAsByteArray())
                Response.End()

            End Using
        End If

    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        txt_username.Text = ""
    End Sub


    Protected Sub btnshow_Click(sender As Object, e As EventArgs) Handles btnshow.Click
        If check_for_show() Then
            ErrorMessage_error(Me, "", "ช่องวันที่เข้าใช้ระบบ ต้องมีค่าน้อยกว่าหรือเท่ากับช่องถึงวันที่", "", "error")
            Exit Sub
        End If
        show()
    End Sub
    Private Function check_for_show() As Boolean
        Dim start_date As String = Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_start.Text))
        Dim end_date As String = Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_end.Text))
        If CInt(start_date) > CInt(end_date) Then
            Return True
        Else
            Return False
        End If


    End Function
    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub

End Class
