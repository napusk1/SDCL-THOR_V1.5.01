
Imports System.Data
Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.IO

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Dim CSV_THOR_Path As String = ConfigurationSettings.AppSettings("CSV_THOR_Path")
    Private Sub cls()
        btnDel.Attributes.Add("disabled", "disabled")
        btnadd.Text = "นำเข้า"
        hdstatus_btnsave.Value = "save"


        hdthor_id.Value = ""
    End Sub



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

            If Request.QueryString("m") = "e" Then
                hdthor_id.Value = Session("row_id_thor")
                hdstatus_btnsave.Value = "edit"
                beforeUpdate.Value = getOld_log()
            Else
                'Session("row_id_thor")

                hdthor_id.Value = ""
                cls()
                hdstatus_btnsave.Value = "save"
            End If
            ' bind_data()



        End If

        ' txtdate_thor.Enabled = False

    End Sub
    Protected Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        btnsave()
    End Sub
    Function CsvCreateDataTable(ByVal strPath, ByVal strFilesName) As DataTable
        Dim objConn As New OleDbConnection
        Dim dtAdapter As OleDbDataAdapter
        Dim dt As New DataTable


        Dim strConnString As String
        strConnString = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Server.MapPath(strPath) &
        ";Extended Properties='TEXT;HDR=Yes;FMT=Delimited;Format=Delimited(,)'"

        objConn = New OleDbConnection(strConnString)
        objConn.Open()

        Dim strSQL As String
        strSQL = "SELECT * FROM " & strFilesName

        dtAdapter = New OleDbDataAdapter(strSQL, objConn)
        dtAdapter.Fill(dt)

        dtAdapter = Nothing

        objConn.Close()
        objConn = Nothing

        Return dt '*** Return DataTable ***'

    End Function

    Private Sub btnsave()

        Dim dt As New DataTable

        Try
            If fiUpload.HasFile Then

                If IO.Path.GetExtension(fiUpload.FileName) = ".csv" Then

                    Me.fiUpload.SaveAs(Server.MapPath(CSV_THOR_Path & fiUpload.FileName))

                    '*** Read CSV to DataTable ***'
                    dt = CsvCreateDataTable(CSV_THOR_Path, fiUpload.FileName)

                    If dt.Rows.Count > 0 Then
                        Dim name(dt.Columns.Count) As String
                        Dim i As Integer = 0
                        For Each column As DataColumn In dt.Columns
                            name(i) = column.ColumnName
                            If i = 0 Then
                                If name(i) <> "As of" Then
                                    ErrorMessage_error(Me, "", "Format File ที่จะนำเข้า ไม่ถูกต้อง", "", "error")
                                    Exit Sub
                                End If
                            End If

                            If i = 3 Then
                                If name(i) <> "Rate" Then
                                    ErrorMessage_error(Me, "", "Format File ที่จะนำเข้า ไม่ถูกต้อง", "", "error")
                                    Exit Sub
                                End If
                            End If
                            i += 1
                        Next
                        Dim dr As DataRow() = dt.[Select]("Tenor='O/N'")
                        Dim date_thor As String = ""
                        Dim thor_rate As String = ""
                        If dr.Count > 0 Then
                            date_thor = dr(0)("As of").ToString.Replace("-", "")
                            Try
                                date_thor = CStr(CInt(Left(date_thor, 4)) + 543) & Right(date_thor, 4)
                            Catch ex As Exception
                                ErrorMessage_error(Me, "", "Format วันที่ของไฟล์นำเข้าไม่ถูกต้อง ต้องเป็น yyyy-mm-dd (ปี ค.ศ.-เดือน-วัน)", "", "error")
                                Exit Sub
                            End Try

                            If check_nonbusiness_day(date_thor) Then
                                ErrorMessage_error(Me, "", "วันที่ในไฟล์ตรงกับวันหยุด หรือมากกว่าวันที่ปัจจุบัน", "", "error")
                                Exit Sub
                            End If

                            thor_rate = dr(0)("Rate").ToString
                        Else
                            ErrorMessage_error(Me, "", "Format File ที่จะนำเข้า ไม่ถูกต้อง", "", "error")
                            Exit Sub
                        End If

                        Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                        paramwhere1(0) = New SqlParameter("@thor_date", date_thor)

                        Utility.DatabaseConn.deleteData("tbl_thor", paramwhere1)


                        ' ============== Insert tbl_primary_dept=============
                        Dim paraminsert As SqlParameter() = New SqlParameter(5) {}
                        paraminsert(0) = New SqlParameter("@thor_ID", CInt(max_id()) + 1)
                        paraminsert(1) = New SqlParameter("@thor_date", date_thor)
                        paraminsert(2) = New SqlParameter("@thor_rate", CStr(thor_rate))
                        paraminsert(3) = New SqlParameter("@UserInsert", oUser.LoginName)
                        paraminsert(4) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
                        Utility.DatabaseConn.insertData("tbl_thor", paraminsert)

                        '=========================================================


                        Dim path As String = Server.MapPath(CSV_THOR_Path & fiUpload.FileName)
                        Dim file As FileInfo = New FileInfo(path)

                        If file.Exists Then
                            file.Delete()

                        End If

                        'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว "
                        Dim url As String = "../ucma/managethor.aspx?p=s"
                        ErrorMessage(Me, "", "นำเข้าข้อมูลเรียบร้อยแล้ว", "", "success", url)



                    End If
                Else
                    ErrorMessage_error(Me, "", "กรุณาเลือกไฟล์ CSV", "", "error")
                    Exit Sub
                End If

            Else
                ErrorMessage_error(Me, "", "กรุณาเลือกไฟล์ CSV ที่ต้องการ Upload", "", "error")
                Exit Sub

            End If
        Catch ex As Exception
            MsgBox(ex.StackTrace + " " + ex.Message)
        End Try








        'Dim ok As String = checkBeforeSave()
        'If ok <> "" Then
        '    'dmsg.Visible = True
        '    'lblError.Text = ok
        '    ErrorMessage_error(Me, "", ok, "", "error")
        '    Exit Sub
        'End If


        ''dmsg.Visible = False
        'lblError.Text = ""
        'Dim loginfo As New clsLog
        'Try


        '    If hdthor_id.Value = "" Then
        '        hdthor_id.Value = max_id() + 1
        '    End If

        '    loginfo = getLog()
        '    loginfo.Log_LogCondition = getCurrent()




        '    If hdstatus_btnsave.Value = "save" Then
        '        loginfo.Log_LogAction = "Insert"
        '        If check_date_thor_dup() Then
        '            ' dmsg.Visible = True
        '            'lblError.Text = "วันที่ดังกล่าวเคยมีการบันทึกแล้ว"
        '            ErrorMessage_error(Me, "", "วันที่ดังกล่าวเคยมีการบันทึกแล้ว", "", "error")
        '            Exit Sub
        '        End If
        '        '============== Insert tbl_primary_dept=============
        '        Dim paraminsert As SqlParameter() = New SqlParameter(5) {}
        '        paraminsert(0) = New SqlParameter("@thor_ID", hdthor_id.Value)
        '        paraminsert(1) = New SqlParameter("@thor_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_thor.Text)))
        '        paraminsert(2) = New SqlParameter("@thor_rate", CStr(txt_thor_rate.Text))
        '        paraminsert(3) = New SqlParameter("@UserInsert", oUser.LoginName)
        '        paraminsert(4) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
        '        Utility.DatabaseConn.insertData("tbl_thor", paraminsert)

        '        '=========================================================

        '        'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว "
        '        Dim url As String = "../ucma/managethor.aspx?p=s"
        '        ErrorMessage(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว", "", "success", url)



        '    ElseIf hdstatus_btnsave.Value = "edit" Then
        '        If check_date_ho_dup_edit() Then
        '            'dmsg.Visible = True
        '            'lblError.Text = "วันที่ดังกล่าวเคยมีการบันทึกแล้ว"

        '            ErrorMessage_error(Me, "", "วันที่ดังกล่าวเคยมีการบันทึกแล้ว", "", "error")
        '            Exit Sub
        '        End If
        '        loginfo.Log_LogAction = "Update"
        '        '================ Update tbl_primary_dept =====================
        '        Dim paramupdate As SqlParameter() = New SqlParameter(4) {}
        '        paramupdate(0) = New SqlParameter("@thor_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_thor.Text)))
        '        paramupdate(1) = New SqlParameter("@thor_rate", CStr(txt_thor_rate.Text))
        '        paramupdate(2) = New SqlParameter("@UserUpdate", oUser.LoginName)
        '        paramupdate(3) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))


        '        Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
        '        paramwhere1(0) = New SqlParameter("@thor_ID", hdthor_id.Value)
        '        Utility.DatabaseConn.updateData("tbl_thor", paramupdate, " where thor_ID = @thor_ID ", paramwhere1)
        '        '=============================================================
        '        ' lblError.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว "

        '        Dim url As String = "../ucma/managethor.aspx?p=e"
        '        ErrorMessage(Me, "", "แก้ไขข้อมูลเรียบร้อยแล้ว", "", "success", url)



        '    End If





        '    loginfo.insertData()

        '    cls()


        '    'dmsg.Visible = True

        'Catch ex As Exception
        '    lblError.Text = ex.Message
        '    'ErrorMessage_error(Me, "", ex.Message, "", "error")
        '    dmsg.Visible = True

        '    loginfo.insertData()


        'End Try
    End Sub


    Public Function max_id() As String
        Dim max_no_cus As String = ""
        Dim dt As New Data.DataTable

        Dim strsql As [String] = "select isnull(max(thor_ID),0) as max_id from tbl_thor "

        dt = Utility.DatabaseConn.getData(strsql)
        max_no_cus = dt.Rows(0)("max_id").ToString
        Return max_no_cus
    End Function
    Public Function getLog() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = oUser.LoginName
            .Log_UserRole = oUser.USRGroup
            .Log_CostCenter = oUser.COSTCENTER
            .Log_LogAction = ""
            .Log_LogTable = "tbl_thor"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลอัตราดอกเบี้ย THOR"



        End With
        Return loginfo
    End Function
    Private Function getCurrent() As String
        Dim txt_log As [String] = ""
        Dim status_btnsave As String
        If hdstatus_btnsave.Value = "save" Then
            status_btnsave = "บันทึก"
        ElseIf hdstatus_btnsave.Value = "edit" Then

            status_btnsave = "แก้ไข"
        Else
            status_btnsave = "ลบ"
        End If


        'txt_log = status_btnsave + " วันที่ : " + txtdate_thor.Text
        'txt_log += " อัตราดอกเบี้ย THOR : " + txt_thor_rate.Text


        Return txt_log
    End Function
    Private Function getOld_log() As String
        Dim strsql As [String] = "select " &
                                "case when thor_date is null " &
                                "then ''  " &
                                "else right(isnull(thor_date,''),2)+'/'+SUBSTRING(isnull(thor_date,''),5,2)+'/'+LEFT(isnull(thor_date,''),4) end as thor_date,  " &
                                "ISNULL(thor_rate,'') thor_rate " &
                                "From tbl_thor  " &
                                "where thor_ID = @thor_ID  "




        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@thor_ID", hdthor_id.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Try
            txt_log = " วันที่ : " + dt.Rows(0)("thor_date").ToString
            txt_log += " อัตราดอกเบี้ย THOR : " + dt.Rows(0)("thor_rate").ToString





        Catch ex As Exception
            lblError.Text = ex.Message
            'ErrorMessage_error(Me, "", ex.Message, "", "error")
            dmsg.Visible = True
        End Try




        Return txt_log
    End Function
    Public Function check_nonbusiness_day(date_thor As String) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select HO_date from tbl_holidays where HO_date = @HO_date  "
        param(0) = New SqlParameter("@HO_date", date_thor)

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================
        '===== เช็คว่าตรงกับวันหยุดหรือไม่ 6 = เสาร์ ,0 = อาทิตย์ ======
        Dim fulldate As Date = Right(date_thor, 2) & "/" & date_thor.Substring(4, 2) & "/" & Left(date_thor, 4)
        Dim date_sat_sun As String = CStr(fulldate.DayOfWeek)
        '===============================



        If dt.Rows.Count > 0 Or date_sat_sun = "6" _
            Or date_sat_sun = "0" Or Utility.clscheckDatetime.ConvertDateDBTh(fulldate) >
            Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date) Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function
    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        'If Request.QueryString("m") = "e" Then
        '    data_thor_for_edit()
        'Else
        cls()

        ' End If
    End Sub


    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Response.Redirect("~/ucma/ManageTHOR.aspx?p=b")
    End Sub
    Public Sub ErrorMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,}).then(function() {window.location = '" + url + "';});", True)

    End Sub
    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub


End Class
