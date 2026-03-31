
Imports System.Data
Imports System.Data.SqlClient
Imports OfficeOpenXml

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



    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

    End Sub

    Private Sub show()

        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}


        Dim strsql As [String] = "select " &
                                "ISNULL(a.LogID,'') LogID, " &
                                "ISNULL(b.UserGroupName,'') UserGroupName, " &
                                "ISNULL(a.UserName,'') UserName, " &
                                "ISNULL(a.CostCenter,'') CostCenter, " &
                                "ISNULL(a.LogAction,'') LogAction, " &
                                "ISNULL(a.LogTable,'') LogTable, " &
                                "ISNULL(a.LogCondition,'') LogCondition, " &
                                "case when left(a.UpdDateTime,8) is null " &
                                "then ''  " &
                                "else right(isnull(left(a.UpdDateTime,8),''),2)+'/'+SUBSTRING(isnull(left(a.UpdDateTime,8),''),5,2)+'/'+LEFT(isnull(left(a.UpdDateTime,8),''),4) +' '+ " &
                                "ISNULL(substring(a.UpdDateTime,10,2),'')+':'+ISNULL(substring(a.UpdDateTime,12,2),'')+':'+ISNULL(substring(a.UpdDateTime,14,2),'') end as Log_Date_Time, " &
                                "ISNULL(a.LogMenu,'') LogMenu " &
                                "from THOR_LogInfo a " &
                                "left join UserGroup b " &
                                "on a.UserRole = b.UserGroupID where 1=1 "


        strsql += " and left(a.UpdDateTime,8) >= @Log_Date_start "
        strsql += " and left(a.UpdDateTime,8) <= @Log_Date_end "

        strsql += " order by left(a.UpdDateTime,8) , right(a.UpdDateTime,6)   "


        param(0) = New SqlParameter("@Log_Date_start", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_start.Text)))
        param(1) = New SqlParameter("@Log_Date_end", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_end.Text)))



        dt = Utility.DatabaseConn.getData(strsql, param)

        '================== Export Excel ==================

        If dt.Rows.Count > 0 Then
            Using package = New ExcelPackage()
                Dim workbook = package.Workbook




                Dim xls = workbook.Worksheets.Add("LOG ระบบงาน")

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
                xls.Cells("B1").Value = "ลำดับรายการ LOG"
                xls.Cells("C1").Value = "รหัสส่วนบุคคล"
                xls.Cells("D1").Value = "สิทธิ์การเข้าใช้งาน"

                '                RichText.Text = "R100-0.06"
                '                ExcelFont Font = workbook.CreateFont()
                'Font.IsSubscript = True
                '                Range.RichText.SetFont(4, 8, Font)

                xls.Cells("E1").Value = "CostCenter หน่วยงาน"
                xls.Cells("F1").Value = "Action"
                xls.Cells("G1").Value = "เมนูการทำงาน"
                xls.Cells("H1").Value = "ตารางข้อมูลที่ปรับปรุง"
                xls.Cells("I1").Value = "เงื่อนไขที่ปรับปรุงข้อมูล"
                xls.Cells("J1").Value = "วันที่ปรับปรุงข้อมูล"


                Dim startRows As Integer = 2
                For i As Integer = 0 To dt.Rows.Count - 1

                    '*** font
                    'xls.Cells("A" + CStr((i + startRows)) + ":i" + CStr((i + startRows))).Style.Font.Size = 16
                    'xls.Cells("A" + CStr((i + startRows)) + ":i" + CStr((i + startRows))).Style.Font.Name = "TH SarabunPSK"

                    '*** Data
                    '---- ลำดับที่
                    'xls.Cells("A" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    xls.Cells("A" + CStr((i + startRows))).Value = CStr(i + 1)

                    '---- ลำดับรายการ LOG
                    'xls.Cells("A" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    xls.Cells("B" + CStr((i + startRows))).Value = dt(i)("LogID").ToString

                    '---- รหัสส่วนบุคคล
                    'xls.Cells("B" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    xls.Cells("C" + CStr((i + startRows))).Value = dt(i)("UserName").ToString

                    '---- สิทธิ์การเข้าใช้งาน
                    'xls.Cells("C" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    xls.Cells("D" + CStr((i + startRows))).Value = dt(i)("UserGroupName").ToString


                    '---- Costcenter
                    'xls.Cells("D" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    xls.Cells("E" + CStr((i + startRows))).Value = dt(i)("CostCenter").ToString



                    '---- Action
                    'xls.Cells("F" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    xls.Cells("F" + CStr((i + startRows))).Value = dt(i)("LogAction").ToString



                    '---- เมนูที่ใช้งาน
                    'xls.Cells("H" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    xls.Cells("G" + CStr((i + startRows))).Value = dt(i)("LogMenu").ToString

                    '---- ตารางข้อมูลที่ปรับปรุง
                    'xls.Cells("H" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    xls.Cells("H" + CStr((i + startRows))).Value = dt(i)("LogTable").ToString

                    '---- เงื่อนไขข้อมูลที่ปรับปรุง
                    'xls.Cells("H" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    xls.Cells("I" + CStr((i + startRows))).Value = dt(i)("LogCondition").ToString

                    '---- วันที่ปรับปรุงข้อมูล
                    'xls.Cells("H" + CStr((i + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    xls.Cells("J" + CStr((i + startRows))).Value = dt(i)("Log_Date_time").ToString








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


                filename = "LOG_ระบบงาน_" + Date.Now.ToLongDateString + ".xlsx"


                'package.SaveAs(New FileInfo(Server.MapPath(xlsx_path + filename)))



                Response.Clear()
                Response.ContentType = "application/vnd.ms-excel"
                Response.AddHeader(
                        "content-disposition",
                        String.Format("attachment;  filename={0}", filename))
                Response.BinaryWrite(package.GetAsByteArray())
                Response.End()

            End Using
        Else
            ErrorMessage_error(Me, "", "ไม่มีข้อมูล LOG ในวันที่เลือก", "", "error")

        End If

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

    Protected Sub btnshow_Click(sender As Object, e As EventArgs) Handles btnshow.Click
        If check_for_show() Then
            ErrorMessage_error(Me, "", "ช่องวันที่เข้าใช้ระบบ ต้องมีค่าน้อยกว่าหรือเท่ากับช่องถึงวันที่", "", "error")
            Exit Sub
        End If
        show()
    End Sub
End Class
