
Imports System.Data
Imports System.Data.SqlClient

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Dim dt_percent_pay As DataTable = New DataTable()
    Dim dt_withdraw_money As DataTable = New DataTable()
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load



        If Not IsPostBack Then
            clearscreen()
            If Request.QueryString("r") <> "" Then
                hdrow_no.Value = Request.QueryString("r")
                data_cus_for_edit()
                beforeUpdate.Value = getOld_log()
                btnadd.Text = "แก้ไข"
                hdstatus_btnsave.Value = "1"
                btnDel.Attributes.Add("enable", "enable")
            Else
                btnDel.Attributes.Add("disabled", "disabled")
                btnadd.Text = "บันทึก"
                hdstatus_btnsave.Value = "0"
            End If
        End If

        If IsNothing(Session("USER")) Then
            Session("ERROR") = "หมดเวลากรุณา Login ใหม่"
            Response.Redirect("~/SignInPage.aspx")
            Return
        Else
            oUser = Session("USER")
            If oUser.USRGroup = "M" Then
                ddl_open_close.Enabled = False
                ddl_sent_cbs.Enabled = False
                If checkstatus_RM_save() Then
                    btnadd.Enabled = False
                Else
                    btnadd.Enabled = True

                End If
            Else
                If hdstatus_btnsave.Value = "0" Then
                    btnadd.Enabled = False
                Else
                    btnadd.Enabled = True

                End If
                ddl_open_close.Enabled = True
                ddl_sent_cbs.Enabled = True


            End If
        End If

        txt_date_cal_int.Attributes.Add("readonly", "readonly")
        txt_end_promise.Attributes.Add("readonly", "readonly")
        txt_pay_date.Attributes.Add("readonly", "readonly")

    End Sub
    Private Function checkstatus_RM_save() As Boolean
        Dim strsql As [String] = "select  " &
                                "row_no,Status  " &
                                "from tbl_Loan_ACC acc   " &
                                "where acc.row_no = @row_no "



        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@row_no", hdrow_no.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            If dt.Rows(0)("Status").ToString = "1" Then
                Return True

            Else
                Return False
            End If
        Else
            Return False
        End If


    End Function
    Private Sub data_cus_for_edit()
        Dim dt_acd As New Data.DataTable
        Dim dt_wd As New Data.DataTable
        '=============ผู้กู้==================
        Dim strsql As [String] = "select  " &
                                "row_no,   " &
                                "ISNULL(acc.title_name,'') title_name , ISNULL(acc.Firstname,'') fname ,ISNULL(acc.lastname,'') lname,   " &
                                "ISNULL(acc.CID,'') cid,   " &
                                "ISNULL(acc.Amount_money,0) Amount_money,   " &
                                "case when  acc.settlementdate is null    " &
                                "then ''    " &
                                "else right(isnull(acc.settlementdate,''),2)+'/'+SUBSTRING(isnull(acc.settlementdate,''),5,2)+'/'+LEFT(isnull(acc.settlementdate,''),4) end as settlementdate,   " &
                                "ISNULL(acc.BackWordShiftDay,'') BackWordShiftDay, " &
                                "ISNULL(acc.spread,'') spread, " &
                                "status, " &
                                "ISNULL(acc.Pay_Interest_Every,'0') Pay_Interest_Every, " &
                                "case when  acc.date_end_promise is null    " &
                                "then ''    " &
                                "else right(isnull(acc.date_end_promise,''),2)+'/'+SUBSTRING(isnull(acc.date_end_promise,''),5,2)+'/'+LEFT(isnull(acc.date_end_promise,''),4) end as date_end_promise, " &
                                "status_can_sent_cbs, " &
                                "pay_month_date " &
                                "from tbl_Loan_ACC acc   " &
                                "where acc.row_no = @row_no "



        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@row_no", hdrow_no.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)
        '=============================================================
        '======================ข้อมูลการชำระเงินต้น==============================
        Dim str_sql_detail As [String] = "select " &
                                    "case when  acd.Pay_date is null    " &
                                    "then ''    " &
                                    "else right(isnull(acd.Pay_date,''),2)+'/'+SUBSTRING(isnull(acd.Pay_date,''),5,2)+'/'+LEFT(isnull(acd.Pay_date,''),4) end as Pay_date1 , " &
                                    "ISNULL(acd.Percent_Pay,'') Percent_Pay " &
                                    "from tbl_Loan_ACC_Detail acd " &
                                    "where acd.Row_NO = @row_no order by Pay_date "





        Dim param_acd As SqlParameter() = New SqlParameter(1) {}

        param_acd(0) = New SqlParameter("@row_no", hdrow_no.Value)


        dt_acd = Utility.DatabaseConn.getData(str_sql_detail, param_acd)
        '=============================================================

        '======================ข้อมูลการเบิกเงินต้น ==============================
        Dim str_sql_withdraw As [String] = "select  " &
                                    "case when  wd.withdraw_date is null    " &
                                    "then ''    " &
                                    "else right(isnull(wd.withdraw_date,''),2)+'/'+SUBSTRING(isnull(wd.withdraw_date,''),5,2)+'/'+LEFT(isnull(wd.withdraw_date,''),4) end as withdraw_date1 , " &
                                    "ISNULL(wd.withdraw_money,'') withdraw_money " &
                                    "from tbl_Loan_ACC_withdraw_Detail wd " &
                                    "where wd.Row_NO = @row_no order by withdraw_date "





        Dim param_wd As SqlParameter() = New SqlParameter(1) {}

        param_wd(0) = New SqlParameter("@row_no", hdrow_no.Value)


        dt_wd = Utility.DatabaseConn.getData(str_sql_withdraw, param_wd)
        '=============================================================


        '=======================ใส่ข้อมูลใน txt , ddl=====================
        Try
            old_cid.Value = dt.Rows(0)("cid").ToString
            txt_cid.Text = dt.Rows(0)("cid").ToString
            txt_title_name.Text = dt.Rows(0)("title_name").ToString
            txt_Fname.Text = dt.Rows(0)("fname").ToString
            txt_Lname.Text = dt.Rows(0)("lname").ToString
            ' txt_amount_money.Text = dt.Rows(0)("Amount_money").ToString
            txt_date_cal_int.Text = dt.Rows(0)("settlementdate").ToString
            txt_backwordshift.Text = dt.Rows(0)("BackWordShiftDay").ToString
            txt_spread.Text = dt.Rows(0)("spread").ToString
            txt_pay_int_every.Text = dt.Rows(0)("Pay_Interest_Every").ToString
            'txt_pay_int_every_date.Text = dt.Rows(0)("Pay_Interest_Every_date").ToString
            ddl_month_day.SelectedValue = dt.Rows(0)("pay_month_date").ToString
            txt_end_promise.Text = dt.Rows(0)("date_end_promise").ToString

            ddl_open_close.SelectedValue = dt.Rows(0)("status").ToString
            ddl_sent_cbs.SelectedValue = dt.Rows(0)("status_can_sent_cbs").ToString

            If dt_acd.Rows.Count > 0 Then
                ViewState("dt_percent_pay") = dt_acd
                dgv_percent.DataSource = TryCast(ViewState("dt_percent_pay"), DataTable)
                dgv_percent.DataBind()


            End If

            If dt_wd.Rows.Count > 0 Then
                ViewState("dt_withdraw_money") = dt_wd
                dgv_money.DataSource = TryCast(ViewState("dt_withdraw_money"), DataTable)
                dgv_money.DataBind()
            End If

        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
        End Try

    End Sub
    Private Sub clearscreen()

        lblError.Text = ""
        dmsg.Visible = False

        'btnadd.Enabled = True


        btnadd.Text = "บันทึก"
        txt_date_cal_int.Text = CStr(Utility.clscheckDatetime.ConvertDateToShow(Date.Now.Date))
        txt_end_promise.Text = CStr(Utility.clscheckDatetime.ConvertDateToShow(Date.Now.Date))
        txt_pay_date.Text = CStr(Utility.clscheckDatetime.ConvertDateToShow(Date.Now.Date))
        hdstatus_btnsave.Value = "0"
        hdrow_cid.Value = ""
        hdrow_cid_edit.Value = ""
        beforeUpdate.Value = ""
        hdrow_no.Value = ""

        txt_search.Text = ""
        txt_cid.Text = ""
        txt_title_name.Text = ""
        txt_Fname.Text = ""
        txt_Lname.Text = ""
        'txt_amount_money.Text = ""
        txt_backwordshift.Text = ""
        txt_spread.Text = ""
        txt_pay_int_every.Text = ""
        'txt_pay_int_every_date.Text = ""
        ddl_month_day.SelectedValue = "1"
        ddl_type_detail.SelectedValue = "0"
        ddl_open_close.SelectedIndex = 0
        txt_pay_percent.Text = ""

        lbl_date.Text = "วันที่ที่ชำระเงินต้น"
        lbl_percent_money.Text = "เปอร์เซ็นต์ที่ชำระเงินต้น"

        ViewState("dt_percent_pay") = dt_percent_pay
        dgv_percent.DataSource = TryCast(ViewState("dt_percent_pay"), DataTable)
        dgv_percent.DataBind()
        ViewState("dt_withdraw_money") = dt_withdraw_money
        dgv_money.DataSource = TryCast(ViewState("dt_withdraw_money"), DataTable)
        dgv_money.DataBind()
        dgv_money.Visible = False


        If oUser.USRGroup = "M" Then
            ddl_open_close.Enabled = False
            ddl_sent_cbs.Enabled = False
            If checkstatus_RM_save() Then
                btnadd.Enabled = False
            Else
                btnadd.Enabled = True

            End If
        Else
            If hdstatus_btnsave.Value = "0" Then
                btnadd.Enabled = False
            Else
                btnadd.Enabled = True

            End If
            ddl_open_close.Enabled = True
            ddl_sent_cbs.Enabled = True


        End If
    End Sub
    Private Function checkBeforeSave() As String
        Dim r As String = ""

        If txt_cid.Text.ToString.Trim = "" Then
            r = "กรุณากรอกเลขที่บัญชีสินเชื่อ"
        ElseIf txt_title_name.Text.ToString.Trim = "" Then
            r = "กรุณากรอกคำนำหน้าชื่อ"
        ElseIf txt_Fname.Text.ToString.Trim = "" Then
            r = "กรุณากรอกชื่อ"
        ElseIf txt_Lname.Text.ToString.Trim = "" Then
            r = "กรุณากรอกนามสกุล"
            'ElseIf txt_amount_money.Text = "0" Then
            '    r = "กรุณากรอกยอดเงินต้นคงเหลือ"
        ElseIf CInt(txt_backwordshift.Text) <= 0 Then
            r = "กรุณากรอก Lookback with observation shift ต้องมากกว่า 0"
        ElseIf txt_spread.Text = "" Then
            r = "กรุณากรอก Spread"
        ElseIf txt_pay_int_every.Text <= "0" Then
            r = "รอบจ่ายดอกเบี้ยต้องมากกว่า 0"
            'ElseIf txt_pay_int_every_date.Text <= "0" Then
            '    r = "กรุณากรอกวันชำระดอกเบี้ยทุกวันที่"
            'ElseIf dgv.Rows.Count <= 0 Then
            '    r = "กรอกรายละเอียดการชำระเงินต้น"
        ElseIf Utility.clscheckDatetime.ConvertDateDBTh(txt_date_cal_int.Text) >= Utility.clscheckDatetime.ConvertDateDBTh(txt_end_promise.Text) Then
            r = "วันที่สิ้นสุดสัญญา ต้องมีค่ามากกว่าวันที่เริ่มต้นคำนวณ หรือวันที่เริ่มต้นใช้อัตราดอกเบี้ย THOR ในการคำนวณ"
        End If

        Return r
    End Function
    Function check_duplicate_cid(cid As String) As String
        Dim dt = New DataTable()
        Dim return_text As String
        Dim strsql As [String] = "select isnull(count(acc.CID),0) as CID " &
                                                "from tbl_Loan_ACC acc where 1=1 "


        If hdstatus_btnsave.Value = 1 Then
            strsql += " and   acc.CID != @CID and acc.CID = @CID1"
        Else
            strsql += " and acc.CID = @CID "

        End If



        Dim param As SqlParameter() = New SqlParameter(2) {}

        If hdstatus_btnsave.Value = 1 Then
            param(0) = New SqlParameter("@CID", old_cid.Value)
            param(1) = New SqlParameter("@CID1", Trim(txt_cid.Text))
        Else
            param(0) = New SqlParameter("@CID", Trim(txt_cid.Text))

        End If

        dt = Utility.DatabaseConn.getData(strsql, param)

        If CInt(dt.Rows(0)("CID").ToString) > 0 Then
            return_text = txt_cid.Text
            lblError.Text = "เลขที่บัญชีสินเชื่อ : " + return_text + " มีในระบบแล้ว ไม่สามารถบันทึกซ้ำได้"
            dmsg.Visible = True
        Else
            return_text = ""
        End If
        Return return_text
    End Function
    Private Function getOld_log() As String
        '=============ผู่้กู้หลักและรายละเอียดสัญญา==================
        Dim strsql As [String] = "select  " &
                                "row_no,   " &
                                "ISNULL(acc.title_name,'') title_name , ISNULL(acc.Firstname,'') fname ,ISNULL(acc.lastname,'') lname,   " &
                                "ISNULL(acc.CID,'') cid,   " &
                                "ISNULL(acc.Amount_money,0) Amount_money,   " &
                                "case when  acc.settlementdate is null    " &
                                "then ''    " &
                                "else right(isnull(acc.settlementdate,''),2)+'/'+SUBSTRING(isnull(acc.settlementdate,''),5,2)+'/'+LEFT(isnull(acc.settlementdate,''),4) end as settlementdate,   " &
                                "ISNULL(acc.BackWordShiftDay,'') BackWordShiftDay, " &
                                "ISNULL(acc.spread,'') spread, " &
                                "status, " &
                                "ISNULL(acc.Pay_Interest_Every,'0') Pay_Interest_Every, " &
                                "case when  acc.date_end_promise is null    " &
                                "then ''    " &
                                "else right(isnull(acc.date_end_promise,''),2)+'/'+SUBSTRING(isnull(acc.date_end_promise,''),5,2)+'/'+LEFT(isnull(acc.date_end_promise,''),4) end as date_end_promise, " &
                                "status_can_sent_cbs, " &
                                "pay_month_date " &
                                "from tbl_Loan_ACC acc   " &
                                "where acc.row_no = @row_no "


        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        param(0) = New SqlParameter("@row_no", hdrow_no.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)
        '=============================================================
        '======================รายละเอียดการชำระเงินต้น==============================
        Dim str_sql_acd As [String] = "select " &
                                     "case when  acd.Pay_date is null    " &
                                    "then ''    " &
                                    "else right(isnull(acd.Pay_date,''),2)+'/'+SUBSTRING(isnull(acd.Pay_date,''),5,2)+'/'+LEFT(isnull(acd.Pay_date,''),4) end as Pay_date , " &
                                    "ISNULL(acd.Percent_Pay,'') Percent_Pay " &
                                    "from tbl_Loan_ACC_Detail acd " &
                                    "where acd.Row_NO = @row_no "



        Dim dt_acd As New Data.DataTable
        Dim param_acd As SqlParameter() = New SqlParameter(1) {}

        param_acd(0) = New SqlParameter("@row_no", hdrow_no.Value)


        dt_acd = Utility.DatabaseConn.getData(str_sql_acd, param_acd)
        '=============================================================
        Dim pay_month_day As String
        If dt.Rows(0)("Pay_Interest_Every").ToString = "1" Then
            pay_month_day = "เดือน"
        Else
            pay_month_day = "วัน"
        End If
        Dim txt_log As [String] = ""
        Try
            txt_log += "row_no เลขที่ : " + hdrow_no.Value
            txt_log += " คำนำหน้า ชื่อ สกุล : " + dt.Rows(0)("title_name").ToString + dt.Rows(0)("fname").ToString + " " + dt.Rows(0)("lname").ToString
            txt_log += "ยอดเงินต้นคงเหลือ : " + dt.Rows(0)("Amount_money").ToString
            txt_log += "วันที่เริ่มต้นคำนวณ หรือวันที่เริ่มต้นใช้อัตราดอกเบี้ย THOR ในการคำนวณ : " + dt.Rows(0)("settlementdate").ToString
            txt_log += "Lookback with observation shift : " + dt.Rows(0)("BackWordShiftDay").ToString
            txt_log += "Spread : " + dt.Rows(0)("spread").ToString
            txt_log += "รอบการจ่ายดอกเบี้ย : " + dt.Rows(0)("Pay_Interest_Every").ToString + " " + pay_month_day
            'txt_log += "ชำระดอกเบี้ยทุกวันที่ : " + dt.Rows(0)("Pay_Interest_Every_date").ToString
            txt_log += "วันที่สิ้นสุดสัญญา : " + dt.Rows(0)("date_end_promise").ToString
            txt_log += "RM ผู้แก้ไข : " + oUser.FullNameTH
            txt_log += "Costcenter : " + oUser.COSTCENTER
            txt_log += "รหัสหน่วยงาน 8 หลัก : " + Left(oUser.Affiliation_degree, 8)


            'If dt_acd.Rows.Count > 0 Then
            '    For i As Integer = 0 To dt_acd.Rows.Count - 1
            '        txt_log += " รายการชำระเงินต้น " + CStr(i + 1) + " วันที่ : " + dt_acd.Rows(i)("Pay_date").ToString + "เปอร์เซ็นต์ชำระ" + dt_acd.Rows(i)("Percent_Pay").ToString

            '    Next
            'Else
            '    txt_log += " ไม่ได้บันทึกรายละเอียดการชำระเงินต้น "
            'End If

        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
        End Try




        Return txt_log
    End Function
    Public Function getLog() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_User = oUser.LoginName & ":" & oUser.FullNameTH
            .Log_Branch = oUser.DEPARTMENTDESC
            .Log_Screen = "Customer_Loan"
            .Log_Action = "Insert,Update,Delete"
            .Log_Old = beforeUpdate.Value
            .Log_New = ""
            .Log_Time = Format(Now.Hour, "00") & ":" & Format(Now.Minute, "00")
            .Log_Date = Utility.clscheckDatetime.ConvertDateDBTh(Now.Date)



        End With
        Return loginfo
    End Function
    Private Function getCurrent() As String
        Dim txt_log As [String] = ""
        Dim status_btn As String
        If hdstatus_btnsave.Value = "0" Then
            status_btn = "บันทึกรายการ"
        Else
            status_btn = "แก้ไขรายการ"

        End If
        Dim pay_month_date As String
        If ddl_month_day.SelectedValue.ToString = "1" Then
            pay_month_date = "เดือน"
        Else
            pay_month_date = "วัน"
        End If

        txt_log += status_btn + " "
        txt_log += "เลขที่บัญชีสินเชื่อ : " + txt_cid.Text
        txt_log += "ชื่อ - สกุล : " + txt_title_name.Text + txt_Fname.Text + " " + txt_Lname.Text
        'txt_log += "ยอดเงินต้นคงเหลือ : " + txt_amount_money.Text
        txt_log += "วันที่เริ่มต้นคำนวณ หรือวันที่เริ่มต้นใช้อัตราดอกเบี้ย THOR ในการคำนวณ : " + txt_date_cal_int.Text
        txt_log += "Lookback with observation shift : " + txt_backwordshift.Text
        txt_log += "Spread : " + txt_spread.Text
        txt_log += "รอบการจ่ายดอกเบี้ย : " + txt_pay_int_every.Text + " " + pay_month_date
        ' txt_log += "ชำระดอกเบี้ยทุกวันที่ : " + txt_pay_int_every_date.Text
        txt_log += "วันที่สิ้นสุดสัญญา : " + txt_end_promise.Text
        txt_log += "RM ผู้บันทึก : " + oUser.FullNameTH
        txt_log += "Costcenter : " + oUser.COSTCENTER
        txt_log += "รหัสหน่วยงาน 8 หลัก : " + Left(oUser.Affiliation_degree, 8)




        Return txt_log
    End Function
    Public Function max_id() As String
        Dim max_no_cus As String = ""
        Dim dt As New Data.DataTable

        Dim strsql As [String] = "select isnull(max(Row_NO),0) as max_id from tbl_Loan_ACC "

        dt = Utility.DatabaseConn.getData(strsql)
        max_no_cus = dt.Rows(0)("max_id").ToString
        Return max_no_cus
    End Function
    Protected Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        dmsg.Visible = False
        If checkBeforeSave() <> "" Then
            dmsg.Visible = True
            lblError.Text = checkBeforeSave()
            Exit Sub
        End If

        Dim loginfo As New clsLog
        Try
            If check_duplicate_cid(txt_cid.Text) <> "" Then
                Exit Sub
            End If


            loginfo = getLog()
            loginfo.Log_New = getCurrent()

            If hdstatus_btnsave.Value = 0 Then
                loginfo.Log_Action = "Insert"

            ElseIf hdstatus_btnsave.Value = 1 Then
                loginfo.Log_Action = "Update"
            End If




            If hdstatus_btnsave.Value = 0 Then
                If hdrow_no.Value = "" Then
                    hdrow_no.Value = max_id() + 1
                End If
                Dim paraminsert As SqlParameter() = New SqlParameter(16) {}
                paraminsert(0) = New SqlParameter("@Row_NO", hdrow_no.Value)
                paraminsert(1) = New SqlParameter("@CID", txt_cid.Text)
                paraminsert(2) = New SqlParameter("@title_name", txt_title_name.Text)
                paraminsert(3) = New SqlParameter("@Firstname", txt_Fname.Text)
                paraminsert(4) = New SqlParameter("@Lastname", txt_Lname.Text)
                'paraminsert(5) = New SqlParameter("@Amount_money", txt_amount_money.Text)
                paraminsert(5) = New SqlParameter("@settlementdate", Utility.clscheckDatetime.ConvertDateDBTh(txt_date_cal_int.Text))
                paraminsert(6) = New SqlParameter("@BackWordShiftDay", txt_backwordshift.Text)
                paraminsert(7) = New SqlParameter("@Spread", txt_spread.Text)
                paraminsert(8) = New SqlParameter("@RM_Costcenter", oUser.COSTCENTER)
                paraminsert(9) = New SqlParameter("@RM_affliation", Left(oUser.Affiliation_degree, 8))
                paraminsert(10) = New SqlParameter("@Status", ddl_open_close.SelectedValue.ToString)
                paraminsert(11) = New SqlParameter("@Pay_Interest_Every", txt_pay_int_every.Text)
                paraminsert(12) = New SqlParameter("@date_end_promise", Utility.clscheckDatetime.ConvertDateDBTh(txt_end_promise.Text))
                paraminsert(13) = New SqlParameter("@status_can_sent_cbs", ddl_sent_cbs.SelectedValue.ToString)
                paraminsert(14) = New SqlParameter("@pay_month_date", ddl_month_day.SelectedValue.ToString)
                'paraminsert(15) = New SqlParameter("@Pay_Interest_Every_date", txt_pay_int_every_date.Text)
                Utility.DatabaseConn.insertData("tbl_Loan_ACC", paraminsert)


            Else

                Dim paramupdate As SqlParameter() = New SqlParameter(17) {}
                paramupdate(0) = New SqlParameter("@CID", txt_cid.Text)
                paramupdate(1) = New SqlParameter("@title_name", txt_title_name.Text)
                paramupdate(2) = New SqlParameter("@Firstname", txt_Fname.Text)
                paramupdate(3) = New SqlParameter("@Lastname", txt_Lname.Text)
                'paramupdate(4) = New SqlParameter("@Amount_money", txt_amount_money.Text)
                paramupdate(4) = New SqlParameter("@settlementdate", Utility.clscheckDatetime.ConvertDateDBTh(txt_date_cal_int.Text))
                paramupdate(5) = New SqlParameter("@BackWordShiftDay", txt_backwordshift.Text)
                paramupdate(6) = New SqlParameter("@Spread", txt_spread.Text)
                paramupdate(7) = New SqlParameter("@RM_Costcenter", oUser.COSTCENTER)
                paramupdate(8) = New SqlParameter("@RM_affliation", Left(oUser.Affiliation_degree, 8))
                paramupdate(9) = New SqlParameter("@Status", ddl_open_close.SelectedValue.ToString)
                paramupdate(10) = New SqlParameter("@Pay_Interest_Every", txt_pay_int_every.Text)
                paramupdate(11) = New SqlParameter("@date_end_promise", Utility.clscheckDatetime.ConvertDateDBTh(txt_end_promise.Text))
                paramupdate(12) = New SqlParameter("@status_can_sent_cbs", ddl_sent_cbs.SelectedValue.ToString)
                If oUser.USRGroup <> "M" Then
                    paramupdate(13) = New SqlParameter("@Acc_loan_Costcenter", oUser.COSTCENTER)
                    paramupdate(14) = New SqlParameter("@Acc_loan_affliation", Left(oUser.Affiliation_degree, 8))
                End If

                paramupdate(15) = New SqlParameter("@pay_month_date", ddl_month_day.SelectedValue.ToString)
                'paramupdate(16) = New SqlParameter("@Pay_Interest_Every_date", txt_pay_int_every_date.Text)

                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@Row_NO", hdrow_no.Value)
                Utility.DatabaseConn.updateData("tbl_Loan_ACC", paramupdate, " where Row_NO = @Row_NO ", paramwhere1)
                '=============================================================






            End If


            Dim paramwhere_del As SqlParameter() = New SqlParameter(1) {}
            paramwhere_del(0) = New SqlParameter("@Row_NO", hdrow_no.Value)
            Utility.DatabaseConn.deleteData("tbl_Loan_ACC_Detail", paramwhere_del)

            Dim paramwhere_del_wd As SqlParameter() = New SqlParameter(1) {}
            paramwhere_del_wd(0) = New SqlParameter("@Row_NO", hdrow_no.Value)
            Utility.DatabaseConn.deleteData("tbl_Loan_ACC_withdraw_Detail", paramwhere_del_wd)

            '================= dgv การชำระเงินต้น ===================
            Dim dt As New DataTable()

            dt = GetDataTable(dgv_percent)
            Dim real_pay_date As String
            Dim paraminsert1 As SqlParameter() = New SqlParameter(5) {}
            If dgv_percent.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1
                    real_pay_date = CalculateBusinessDays_date_real_pay(CDate(dt.Rows(i)("วันที่ชำระเงินต้น").ToString), 0)
                    paraminsert1(0) = New SqlParameter("@Row_NO", hdrow_no.Value)
                    paraminsert1(1) = New SqlParameter("@CID", txt_cid.Text)
                    paraminsert1(2) = New SqlParameter("@Pay_date", Utility.clscheckDatetime.ConvertDateDBTh(dt.Rows(i)("วันที่ชำระเงินต้น").ToString))
                    paraminsert1(3) = New SqlParameter("@Percent_Pay", dt.Rows(i)("เปอร์เซ็นต์ที่ชำระเงินต้น (%)").ToString.Replace(",", ""))
                    paraminsert1(4) = New SqlParameter("@Pay_Real_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(real_pay_date)))


                    Utility.DatabaseConn.insertData("tbl_Loan_ACC_Detail", paraminsert1)

                Next

            End If

            '====================================
            '================= dgv การเบิกเงินต้น ===================
            Dim dt_withdraw_money As New DataTable()

            dt_withdraw_money = GetDataTable(dgv_money)
            Dim real_withdraw_date As String
            Dim paraminsert_withdraw As SqlParameter() = New SqlParameter(5) {}
            If dgv_money.Rows.Count > 0 Then
                For i As Integer = 0 To dt_withdraw_money.Rows.Count - 1
                    real_withdraw_date = CalculateBusinessDays_date_real_pay(CDate(dt_withdraw_money.Rows(i)("วันที่เริ่มคำนวณเบิกจ่ายเงินต้น").ToString), 0)
                    paraminsert_withdraw(0) = New SqlParameter("@Row_NO", hdrow_no.Value)
                    paraminsert_withdraw(1) = New SqlParameter("@CID", txt_cid.Text)
                    paraminsert_withdraw(2) = New SqlParameter("@withdraw_date", Utility.clscheckDatetime.ConvertDateDBTh(dt_withdraw_money.Rows(i)("วันที่เริ่มคำนวณเบิกจ่ายเงินต้น").ToString))
                    paraminsert_withdraw(3) = New SqlParameter("@withdraw_money", dt_withdraw_money.Rows(i)("จำนวนเงินที่เบิก").ToString.Replace(",", ""))
                    paraminsert_withdraw(4) = New SqlParameter("@withdraw_Real_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(real_withdraw_date)))


                    Utility.DatabaseConn.insertData("tbl_Loan_ACC_withdraw_Detail", paraminsert_withdraw)

                Next

            End If







            '====================================


            loginfo.insertData()



            ' btnCancel_click(sender, e)
            clearscreen()

            lblError.Text = "บันทึกรายการเรียบร้อยแล้ว "
            dmsg.Visible = True
        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            loginfo.insertData()


        End Try

    End Sub
    Public Function check_holiday(date1 As Date) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select HO_date from tbl_holidays where HO_date = @HO_date  "
        param(0) = New SqlParameter("@HO_date", Utility.clscheckDatetime.ConvertDateDBTh(date1))

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================
        '===== เช็คว่าตรงกับวันหยุดหรือไม่ 6 = เสาร์ ,0 = อาทิตย์ ======
        Dim date_sat_sun As String = CStr(date1.DayOfWeek)
        '===============================



        If dt.Rows.Count > 0 Or (date_sat_sun = "6" Or date_sat_sun = "0") Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function
    Public Function check_holiday1(date1 As Date) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select HO_date from tbl_holidays where HO_date = @HO_date  "
        param(0) = New SqlParameter("@HO_date", Utility.clscheckDatetime.ConvertDateDBTh(date1))

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================




        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function
    Public Function CalculateBusinessDaysFromInputDate_backword(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String
        'Knock the start date down one day if it is on a weekend.

        'If check_holiday(StartDate) Then
        '    StartDate = StartDate.AddDays(-1)
        'End If

        'If StartDate.DayOfWeek = DayOfWeek.Saturday Or StartDate.DayOfWeek =
        'DayOfWeek.Sunday Then
        '    NumberOfBusinessDays -= 1
        'End If

        'For index = 0 To NumberOfBusinessDays
        '    Select Case StartDate.DayOfWeek
        '        Case DayOfWeek.Sunday
        '            StartDate = StartDate.AddDays(-2)
        '        Case DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
        '                DayOfWeek.Thursday, DayOfWeek.Friday
        '            StartDate = StartDate.AddDays(-1)
        '        Case DayOfWeek.Saturday
        '            StartDate = StartDate.AddDays(-3)

        '    End Select

        'Next

        ''check to see if the end date is on a weekend.
        ''If so move it ahead to Monday.
        ''You could also bump it back to the Friday before if you desired to. 
        ''Just change the code to -2 and -1.
        'If StartDate.DayOfWeek = DayOfWeek.Saturday Then
        '    StartDate = StartDate.AddDays(-2)
        'ElseIf StartDate.DayOfWeek = DayOfWeek.Sunday Then
        '    StartDate = StartDate.AddDays(-1)
        'End If

        'If check_holiday(StartDate) Then
        '    StartDate = StartDate.AddDays(-1)
        'End If


        Dim i As Integer = 0
        While i < NumberOfBusinessDays
            StartDate = StartDate.AddDays(-1)
            While check_holiday(StartDate)


                '    If StartDate.DayOfWeek = DayOfWeek.Saturday Or StartDate.DayOfWeek =
                'DayOfWeek.Sunday Then
                '        NumberOfBusinessDays -= 1
                '    End If

                For index = 1 To NumberOfBusinessDays
                    Select Case StartDate.DayOfWeek
                        Case DayOfWeek.Sunday
                            StartDate = StartDate.AddDays(-2)
                    'Case DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                    '    DayOfWeek.Thursday, DayOfWeek.Friday
                    '    StartDate = StartDate.AddDays(0)
                        Case DayOfWeek.Saturday
                            StartDate = StartDate.AddDays(-1)

                    End Select

                Next

                'check to see if the end date is on a weekend.
                'If so move it ahead to Monday.
                'You could also bump it back to the Friday before if you desired to. 
                'Just change the code to -2 and -1.
                If StartDate.DayOfWeek = DayOfWeek.Saturday Then
                    StartDate = StartDate.AddDays(-1)
                ElseIf StartDate.DayOfWeek = DayOfWeek.Sunday Then
                    StartDate = StartDate.AddDays(-2)
                End If

                If check_holiday1(StartDate) Then
                    StartDate = StartDate.AddDays(-1)
                End If
                ' i += 1
            End While

            i += 1
        End While



        Return StartDate

    End Function
    Public Function CalculateBusinessDays_date_real_pay(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String
        'If type_pay_month_day = "1" Then
        '    StartDate = StartDate.AddMonths(CInt(txt_int_date.Text) * row)
        'Else
        '    StartDate = StartDate.AddDays(CInt(txt_int_date.Text) * row)

        'End If
        Dim startdate_month As String = StartDate.Month.ToString
        While check_holiday(StartDate)
            'If check_holiday(StartDate) Then
            '    StartDate = StartDate.AddDays(1)
            'End If

            If StartDate.DayOfWeek = DayOfWeek.Saturday Or StartDate.DayOfWeek =
            DayOfWeek.Sunday Then
                NumberOfBusinessDays -= 1
            End If

            For index = 1 To NumberOfBusinessDays
                Select Case StartDate.DayOfWeek
                    Case DayOfWeek.Sunday
                        StartDate = StartDate.AddDays(1)
                    'Case DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                    '    DayOfWeek.Thursday, DayOfWeek.Friday
                    '    StartDate = StartDate.AddDays(0)
                    Case DayOfWeek.Saturday
                        StartDate = StartDate.AddDays(2)

                End Select

            Next

            'check to see if the end date is on a weekend.
            'If so move it ahead to Monday.
            'You could also bump it back to the Friday before if you desired to. 
            'Just change the code to -2 and -1.
            If StartDate.DayOfWeek = DayOfWeek.Saturday Then
                StartDate = StartDate.AddDays(2)
            ElseIf StartDate.DayOfWeek = DayOfWeek.Sunday Then
                StartDate = StartDate.AddDays(1)
            End If

            If check_holiday1(StartDate) Then
                StartDate = StartDate.AddDays(1)
            End If
            ' i += 1
        End While
        If startdate_month <> StartDate.Month.ToString Then
            StartDate = CalculateBusinessDaysFromInputDate_backword(StartDate, 1)
        End If


        Return StartDate
    End Function
    'Knock the start date down one day if it is on a weekend.

    Private Function GetDataTable(ByVal dtg As GridView) As DataTable
        Dim dt As DataTable = New DataTable()

        If dtg.HeaderRow IsNot Nothing Then

            For i As Integer = 0 To dtg.HeaderRow.Cells.Count - 1
                dt.Columns.Add(dtg.HeaderRow.Cells(i).Text)
            Next
        End If

        For Each row As GridViewRow In dtg.Rows
            Dim dr As DataRow
            dr = dt.NewRow()

            For i As Integer = 0 To row.Cells.Count - 1
                ' dr(i) = row.Cells(i).Text.Replace(" ", "")
                dr(i) = row.Cells(i).Text
            Next

            dt.Rows.Add(dr)
        Next

        Return dt
    End Function
    Private Sub btnCancel_click(sender As Object, e As EventArgs)
        Throw New NotImplementedException()
    End Sub

    Protected Sub btnadd_pay_Click(sender As Object, e As EventArgs) Handles btnadd_pay.Click
        If ddl_type_detail.SelectedValue.ToString = "0" Then
            Dim pay_date As String = Utility.clscheckDatetime.ConvertDateDBTh(txt_pay_date.Text)
            ' Try

            If txt_pay_percent.Text <> "" Then
                If CDbl(txt_pay_percent.Text) < 0 Then
                    dmsg.Visible = True
                    lblError.Text = "เปอร์เซ็นต์ที่ชำระเงินต้น ต้องมีค่ามากกว่า 0%"
                    Exit Sub
                ElseIf Utility.clscheckDatetime.ConvertDateDBTh(txt_pay_date.Text) > Utility.clscheckDatetime.ConvertDateDBTh(txt_end_promise.Text) Then
                    dmsg.Visible = True
                    lblError.Text = "วันที่ชำระเงินต้น ต้องมีค่าน้อยกว่าหรือเท่ากับวันที่สิ้นสุดสัญญา"
                    Exit Sub
                ElseIf CDbl(txt_pay_percent.Text) > 100 Then
                    dmsg.Visible = True
                    lblError.Text = "เปอร์เซ็นต์ที่ชำระเงินต้น ต้องมีค่าน้อยกว่า 100%"
                    Exit Sub
                End If

                dmsg.Visible = False
                lblError.Text = ""
                If dt_percent_pay.Columns.Count <= 0 And dgv_percent.Rows.Count <= 0 Then
                    dt_percent_pay.Columns.AddRange(New DataColumn() {
                                                            New DataColumn("Pay_date1", GetType(String)),
                                                            New DataColumn("Percent_Pay", GetType(Double))
                        })

                Else
                    dt_percent_pay = DirectCast(ViewState("dt_percent_pay"), DataTable)

                End If

                'Else


                'End If
                If dt_percent_pay.Rows.Count > 0 Then
                    For i As Integer = 0 To dt_percent_pay.Rows.Count - 1

                        If txt_pay_date.Text = dt_percent_pay.Rows(i)("Pay_date1").ToString Then
                            lblError.Text = "วันที่ ที่ระบุเคยมีการเพิ่มข้อมูลรายละเอียดการชำระเงินต้นแล้ว"
                            dmsg.Visible = True
                            Exit Sub
                        End If



                    Next
                End If
                dt_percent_pay.Rows.Add(txt_pay_date.Text, CDbl(txt_pay_percent.Text))
                'dt_percent_pay.DefaultView.Sort = "Pay_date asc"
                ViewState("dt_percent_pay") = dt_percent_pay
                dgv_percent.DataSource = DirectCast(ViewState("dt_percent_pay"), DataTable)
                dgv_percent.DataBind()
                txt_pay_date.Text = CStr(Utility.clscheckDatetime.ConvertDateToShow(Date.Now.Date))
                txt_pay_percent.Text = ""

            Else
                dmsg.Visible = True
                lblError.Text = "กรุณากรอกเปอร์เซ็นต์ที่ชำระเงินต้น"
            End If
        Else
            Dim withdraw_date As String = Utility.clscheckDatetime.ConvertDateDBTh(txt_pay_date.Text)
            ' Try

            If txt_pay_percent.Text <> "" Then
                If CDbl(txt_pay_percent.Text) < 0 Then
                    dmsg.Visible = True
                    lblError.Text = "จำนวนเงินที่เบิก ต้องมีค่ามากกว่า 0"
                    Exit Sub
                ElseIf Utility.clscheckDatetime.ConvertDateDBTh(txt_pay_date.Text) > Utility.clscheckDatetime.ConvertDateDBTh(txt_end_promise.Text) Then
                    dmsg.Visible = True
                    lblError.Text = "วันที่เริ่มคำนวณเบิกจ่ายเงินต้น ต้องมีค่าน้อยกว่าหรือเท่ากับวันที่สิ้นสุดสัญญา"
                    Exit Sub
                End If

                dmsg.Visible = False
                lblError.Text = ""
                'hdstatus_btnsave.Value = "0" And'
                If dt_withdraw_money.Columns.Count <= 0 And dgv_money.Rows.Count <= 0 Then
                    dt_withdraw_money.Columns.AddRange(New DataColumn() {
                                                            New DataColumn("withdraw_date1", GetType(String)),
                                                            New DataColumn("withdraw_money", GetType(Double))
                        })

                Else
                    dt_withdraw_money = DirectCast(ViewState("dt_withdraw_money"), DataTable)

                End If

                'Else


                'End If
                If dt_withdraw_money.Rows.Count > 0 Then
                    For i As Integer = 0 To dt_withdraw_money.Rows.Count - 1

                        If txt_pay_date.Text = dt_withdraw_money.Rows(i)("withdraw_date1").ToString Then
                            lblError.Text = "วันที่คำนวณเบิกจ่ายเงินต้นที่เลือก เคยมีการระบุข้อมูลแล้ว"
                            dmsg.Visible = True
                            Exit Sub
                        End If



                    Next
                End If
                dt_withdraw_money.Rows.Add(txt_pay_date.Text, CDbl(txt_pay_percent.Text))
                ' dt_withdraw_money.DefaultView.Sort = "withdraw_date asc"
                ViewState("dt_withdraw_money") = dt_withdraw_money
                dgv_money.DataSource = DirectCast(ViewState("dt_withdraw_money"), DataTable)
                dgv_money.DataBind()
                txt_pay_date.Text = CStr(Utility.clscheckDatetime.ConvertDateToShow(Date.Now.Date))
                txt_pay_percent.Text = ""

            Else
                dmsg.Visible = True
                lblError.Text = "กรุณากรอกจำนวนเงินที่เบิก"
            End If
        End If



    End Sub
    Protected Sub OnRowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        Dim index As Integer = Convert.ToInt32(e.RowIndex)
        Dim dt As DataTable = TryCast(ViewState("dt_percent_pay"), DataTable)



        dt.Rows.RemoveAt(index)





        ViewState("dt_percent_pay") = dt

        dgv_percent.DataSource = TryCast(ViewState("dt_percent_pay"), DataTable)
        dgv_percent.DataBind()


    End Sub
    Protected Sub OnRowDeleting_money(sender As Object, e As GridViewDeleteEventArgs)

        Dim index As Integer = Convert.ToInt32(e.RowIndex)
        Dim dt As DataTable = TryCast(ViewState("dt_withdraw_money"), DataTable)



        dt.Rows.RemoveAt(index)





        ViewState("dt_withdraw_money") = dt
        dgv_money.DataSource = TryCast(ViewState("dt_withdraw_money"), DataTable)
        dgv_money.DataBind()


    End Sub


    Protected Sub img_search_Click(sender As Object, e As ImageClickEventArgs) Handles img_search.Click
        If Trim(txt_search.Text) = "" Then
            lblError.Text = "กรุณาระบุ เลขที่บัญชีสินเชื่อเพื่อค้นหาข้อมูล"
            dmsg.Visible = True
        Else
            lblError.Text = ""
            dmsg.Visible = False
            Dim word As String = txt_search.Text


            Dim url As String = "../UCTR/cus_popup.aspx?word=" + word + "&p=cus_loan"


            Response.Redirect(url)




        End If

    End Sub
    Protected Sub btnCancel_Click1(sender As Object, e As EventArgs) Handles btnCancel.Click
        'clearscreen()
        Dim url As String = "../UCTR/Customer_Loan.aspx"

        Response.Redirect(url)
    End Sub

    Protected Sub ddl_type_detail_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_type_detail.SelectedIndexChanged
        If ddl_type_detail.SelectedValue.ToString = "0" Then
            lbl_date.Text = "วันที่ที่ชำระเงินต้น"
            lbl_percent_money.Text = "เปอร์เซ็นต์ที่ชำระเงินต้น"
            dgv_money.Visible = False
            dgv_percent.Visible = True
        Else
            lbl_date.Text = "วันที่เริ่มคำนวณเบิกจ่ายเงินต้น"
            lbl_percent_money.Text = "จำนวนเงินที่เบิก"
            dgv_money.Visible = True
            dgv_percent.Visible = False
        End If
    End Sub

End Class
