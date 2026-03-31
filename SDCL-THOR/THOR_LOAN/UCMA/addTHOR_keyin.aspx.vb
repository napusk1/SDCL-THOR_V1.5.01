
Imports System.Data
Imports System.Data.SqlClient

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Private Sub cls()
        btnDel.Attributes.Add("disabled", "disabled")
        btnadd.Text = "บันทึก"
        hdstatus_btnsave.Value = "save"
        txtdate_thor.Text = Date.Now.Date
        txt_thor_rate.Text = ""

        hdthor_id.Value = ""
    End Sub

    Private Sub data_thor_for_edit()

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

        Try
            txtdate_thor.Text = dt.Rows(0)("thor_date").ToString
            hddate_thor_edit.Value = dt.Rows(0)("thor_date").ToString
            txt_thor_rate.Text = dt.Rows(0)("thor_rate").ToString


        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
        End Try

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
            txtdate_thor.Text = CStr(Utility.clscheckDatetime.ConvertDateToShow(Date.Now.Date))

            If Request.QueryString("m") = "e" Then
                hdthor_id.Value = Session("row_id_thor")
                data_thor_for_edit()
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

        txtdate_thor.Attributes.Add("readonly", "readonly")
        txtdate_thor.BackColor = System.Drawing.Color.White
        ' txtdate_thor.Enabled = False

    End Sub
    Protected Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        btnsave()
    End Sub
    Private Function checkBeforeSave() As String
        Dim r As String = ""


        If txt_thor_rate.Text.ToString.Trim = "" Then
            r = "กรุณากรอกอัตราดอกเบี้ย THOR"
        ElseIf Decimal.Parse(txt_thor_rate.Text) > 100 Then
            r = "อัตราดอกเบี้ย THOR ต้องไม่เกิน 100"
        End If

        Return r
    End Function
    Private Sub btnsave()

        If check_nonbusiness_day() Then
            ' dmsg.Visible = True
            'lblError.Text = " วันที่เลือกตรงกันวันหยุด หรือมากกว่าวันที่ปัจจุบัน "
            ErrorMessage_error(Me, "", "วันที่เลือกตรงกับวันหยุด หรือมากกว่าวันที่ปัจจุบัน", "", "error")
            Exit Sub
        End If

        Dim ok As String = checkBeforeSave()
        If ok <> "" Then
            'dmsg.Visible = True
            'lblError.Text = ok
            ErrorMessage_error(Me, "", ok, "", "error")
            Exit Sub
        End If


        'dmsg.Visible = False
        lblError.Text = ""
        Dim loginfo As New clsLog
        Try


            If hdthor_id.Value = "" Then
                hdthor_id.Value = max_id() + 1
            End If

            loginfo = getLog()
            loginfo.Log_LogCondition = getCurrent()




            If hdstatus_btnsave.Value = "save" Then
                loginfo.Log_LogAction = "Insert"
                If check_date_thor_dup() Then
                    ' dmsg.Visible = True
                    'lblError.Text = "วันที่ดังกล่าวเคยมีการบันทึกแล้ว"
                    ErrorMessage_error(Me, "", "วันที่ดังกล่าวเคยมีการบันทึกแล้ว", "", "error")
                    Exit Sub
                End If
                '============== Insert tbl_primary_dept=============
                Dim paraminsert As SqlParameter() = New SqlParameter(5) {}
                paraminsert(0) = New SqlParameter("@thor_ID", hdthor_id.Value)
                paraminsert(1) = New SqlParameter("@thor_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_thor.Text)))
                paraminsert(2) = New SqlParameter("@thor_rate", CStr(txt_thor_rate.Text))
                paraminsert(3) = New SqlParameter("@UserInsert", oUser.LoginName)
                paraminsert(4) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
                Utility.DatabaseConn.insertData("tbl_thor", paraminsert)

                '=========================================================

                'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว "
                Dim url As String = "../ucma/managethor.aspx?p=s"
                ErrorMessage(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว", "", "success", url)



            ElseIf hdstatus_btnsave.Value = "edit" Then
                If check_date_ho_dup_edit() Then
                    'dmsg.Visible = True
                    'lblError.Text = "วันที่ดังกล่าวเคยมีการบันทึกแล้ว"

                    ErrorMessage_error(Me, "", "วันที่ดังกล่าวเคยมีการบันทึกแล้ว", "", "error")
                    Exit Sub
                End If
                loginfo.Log_LogAction = "Update"
                '================ Update tbl_primary_dept =====================
                Dim paramupdate As SqlParameter() = New SqlParameter(4) {}
                paramupdate(0) = New SqlParameter("@thor_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_thor.Text)))
                paramupdate(1) = New SqlParameter("@thor_rate", CStr(txt_thor_rate.Text))
                paramupdate(2) = New SqlParameter("@UserUpdate", oUser.LoginName)
                paramupdate(3) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))


                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@thor_ID", hdthor_id.Value)
                Utility.DatabaseConn.updateData("tbl_thor", paramupdate, " where thor_ID = @thor_ID ", paramwhere1)
                '=============================================================
                ' lblError.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว "

                Dim url As String = "../ucma/managethor.aspx?p=e"
                ErrorMessage(Me, "", "แก้ไขข้อมูลเรียบร้อยแล้ว", "", "success", url)



            End If





            loginfo.insertData()

            cls()


            'dmsg.Visible = True

        Catch ex As Exception
            lblError.Text = ex.Message
            'ErrorMessage_error(Me, "", ex.Message, "", "error")
            dmsg.Visible = True

            loginfo.insertData()


        End Try
    End Sub

    Public Function check_nonbusiness_day() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select HO_date from tbl_holidays where HO_date = @HO_date  "
        param(0) = New SqlParameter("@HO_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_thor.Text)))

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================
        '===== เช็คว่าตรงกับวันหยุดหรือไม่ 6 = เสาร์ ,0 = อาทิตย์ ======
        Dim date_sat_sun As String = CStr(CDate(txtdate_thor.Text).DayOfWeek)
        '===============================



        If dt.Rows.Count > 0 Or date_sat_sun = "6" _
            Or date_sat_sun = "0" Or Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_thor.Text)) >
            Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date) Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function


    Public Function check_date_thor_dup() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select thor_ID as count_thor_id from tbl_thor where thor_date = @thor_date  "
        param(0) = New SqlParameter("@thor_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_thor.Text)))

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
    End Function
    Public Function check_date_ho_dup_edit() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        Dim strsql As [String] = "select thor_ID as count_thor_id from tbl_thor where thor_date = @thor_date  and thor_date <> @thor_date_edit"
        param(0) = New SqlParameter("@thor_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_thor.Text)))
        param(1) = New SqlParameter("@thor_date_edit", Utility.clscheckDatetime.ConvertDateDBTh(CDate(hddate_thor_edit.Value)))

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
    End Function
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


        txt_log = status_btnsave + " วันที่ : " + txtdate_thor.Text
        txt_log += " อัตราดอกเบี้ย THOR : " + txt_thor_rate.Text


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

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If Request.QueryString("m") = "e" Then
            data_thor_for_edit()
        Else
            cls()

        End If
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
