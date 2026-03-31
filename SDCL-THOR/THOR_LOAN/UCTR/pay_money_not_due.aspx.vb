
Imports System.Data
Imports System.Data.SqlClient

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Public Sub ErrorMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,}).then(function() {window.location = '" + url + "';});", True)

    End Sub
    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub
    Private Sub edit_pay_not_due()


        hdstatus_btnsave.Value = "edit"
        Dim sqlstr1 As String = ""
        Dim dt1 As DataTable = Nothing

        sqlstr1 = "select " &
                    " isnull(PayNo,0) PayNo , " &
                    " isnull(PayContractDate,'') PayContractDate1 , " &
                    "case when  PayContractDate is null   " &
                    "then ''  " &
                    "else right(isnull(PayContractDate,''),2)+'/'+SUBSTRING(isnull(PayContractDate,''),5,2)+'/'+LEFT(isnull(PayContractDate,''),4) end as PayContractDate, " &
                    "case when  PaymentDate is null   " &
                    "then ''  " &
                    "else right(isnull(PaymentDate,''),2)+'/'+SUBSTRING(isnull(PaymentDate,''),5,2)+'/'+LEFT(isnull(PaymentDate,''),4) end as PaymentDate, " &
                    "ISNULL(PercentPayment,0) PercentPayment " &
                    "from THOR_PayPrincipleInfo where  AccountNo=@AccountNo and PayNo=@PayNo "


        Dim param As SqlParameter() = New SqlParameter(2) {}

        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
        param(1) = New SqlParameter("@PayNo", hdrow_id.Value)

        dt1 = Utility.DatabaseConn.getData(sqlstr1, param)
        Dim txt_log As String
        If dt1.Rows.Count > 0 Then
            txt_pay_no.Text = dt1.Rows(0)("PayNo").ToString
            'txt_pay_no.ReadOnly = True
            txt_date_pay.Text = dt1.Rows(0)("PayContractDate").ToString
            txt_date_payment.Text = dt1.Rows(0)("PaymentDate").ToString
            'hd_date_pay.Value = dt1.Rows(0)("PayContractDate1").ToString
            'txt_percent_pay.Text = String.Format("{0:#,##0.00}", CDbl(dt1.Rows(0)("PercentPayment").ToString))
            'hd_percent_pay.Value = dt1.Rows(0)("PercentPayment").ToString

            txt_log = " แก้ไขข้อมูลการชำระเงินต้นของบัญชีเลขที่ : " + txt_acc_no.Text
            txt_log += " งวดที่ชำระ : " + dt1.Rows(0)("PayNo").ToString
            txt_log += " วันที่ชำระเงินต้นตามสัญญา : " + dt1.Rows(0)("PayContractDate").ToString
            txt_log += " วันที่ชำระเงินต้นที่แท้จริง : " + dt1.Rows(0)("PaymentDate").ToString
            txt_log += " เปอร์เซ็นต์ที่ชำระเงินต้น : " + String.Format("{0:#,##0.00}", CDbl(dt1.Rows(0)("PercentPayment").ToString)) & "%"

            beforeupdate.Value = txt_log
        End If
    End Sub
    Public Shared Function check_PaymentDate_over(id) As Boolean
        Dim sqlstr1 As String = ""
        Dim dt1 As DataTable = Nothing

        sqlstr1 = "select " &
                    " isnull(PaymentDate,'') PaymentDate  " &
                    "from THOR_PayPrincipleInfo where  AccountNo=@AccountNo and PayNo=@PayNo "


        Dim param As SqlParameter() = New SqlParameter(2) {}

        param(0) = New SqlParameter("@AccountNo", HttpContext.Current.Session("row_id_acc"))
        param(1) = New SqlParameter("@PayNo", id)

        dt1 = Utility.DatabaseConn.getData(sqlstr1, param)

        If dt1.Rows.Count > 0 Then
            If dt1.Rows(0)("PaymentDate").ToString = "" Then
                Return False
            Else
                If CInt(dt1.Rows(0)("PaymentDate").ToString) _
                    <= CInt(Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) Then
                    Return True

                Else
                    Return False
                End If
            End If



        Else
            Return False

        End If
    End Function
    Protected Sub edit_pay_not_due(ByVal sender As Object, ByVal e As EventArgs)



        hdrow_id.Value = CType(sender, ImageButton).CommandArgument


        If check_PaymentDate_over(hdrow_id.Value) Then
            ErrorMessage_error(Me, "", "ไม่สามารถแก้ไขรายการนี้ได้", "", "error")
            Exit Sub
        End If

        edit_pay_not_due()

    End Sub
    Private Sub initddl_pay_day()
        ddl_pay_day.Items.Clear()
        ddl_pay_day.Items.Add(New ListItem("ไม่ระบุ", ""))
        ddl_pay_day.Items.Add(New ListItem("ระบุวันที่", "AD"))
        ddl_pay_day.Items.Add(New ListItem("ทุกสิ้นเดือน", "EM"))
    End Sub
    Private Sub initDDL_THOR_ComputeMethod()
        Dim sqlstr As String = ""
        Dim dt As DataTable = Nothing

        sqlstr = "select isnull(MethodCode,'') MethodCode,isnull(MethodName,'') MethodName from THOR_ComputeMethod order by MethodCode"
        dt = clsCommand.SQL_exec(sqlstr)
        ddl_way_cal.Items.Clear()
        '*** Default Value ***'
        'ddl_type_loan.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        For Each datar In dt.Rows
            ddl_way_cal.Items.Add(New ListItem(datar.Item("MethodName").ToString(), datar.Item("MethodCode").ToString()))
        Next
    End Sub
    Private Sub initDDL_THOR_Convention()
        Dim sqlstr As String = ""
        Dim dt As DataTable = Nothing

        sqlstr = "select isnull(ConventionCode,'') ConventionCode,isnull(ConventionName,'') ConventionName from THOR_Convention order by ConventionCode"
        dt = clsCommand.SQL_exec(sqlstr)
        ddl_way_holiday.Items.Clear()
        '*** Default Value ***'
        'ddl_type_loan.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        For Each datar In dt.Rows
            ddl_way_holiday.Items.Add(New ListItem(datar.Item("ConventionName").ToString(), datar.Item("ConventionCode").ToString()))
        Next
    End Sub
    Private Sub initDDL_THOR_ProductType()
        Dim sqlstr As String = ""
        Dim dt As DataTable = Nothing

        sqlstr = "select isnull(TypeCode,'') TypeCode, isnull(TypeName,'') TypeName from THOR_ProductType order by TypeName"
        dt = clsCommand.SQL_exec(sqlstr)
        ddl_type_loan.Items.Clear()
        '*** Default Value ***'
        ddl_type_loan.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        For Each datar In dt.Rows
            ddl_type_loan.Items.Add(New ListItem(datar.Item("TypeCode").ToString() + "==>" + datar.Item("TypeName").ToString(), datar.Item("TypeCode").ToString()))
        Next
    End Sub
    Private Sub initDDL_THOR_ProductSubType()
        '======================= Sub Type ==========================
        Dim sqlstr1 As String = ""
        Dim dt1 As DataTable = Nothing

        sqlstr1 = "select isnull(SubTypeCode,'') SubTypeCode, isnull(SubTypeName,'') SubTypeName from THOR_ProductSubType where TypeCode = @TypeCode order by SubTypeName"

        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@TypeCode", ddl_type_loan.SelectedValue.ToString)


        dt1 = Utility.DatabaseConn.getData(sqlstr1, param)


        'dt1 = clsCommand.SQL_exec(sqlstr1)

        ddl_subtype_loan.Items.Clear()
        '*** Default Value ***'
        ddl_subtype_loan.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        For Each datar In dt1.Rows
            ddl_subtype_loan.Items.Add(New ListItem(datar.Item("SubTypeCode").ToString() + "==>" + datar.Item("SubTypeName").ToString(), datar.Item("SubTypeCode").ToString()))
        Next
        ddl_market_code.Items.Clear()
        ddl_market_code.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
    End Sub
    Private Sub initDDL_THOR_MarketCode()
        '======================= Sub Type ==========================
        Dim sqlstr1 As String = ""
        Dim dt1 As DataTable = Nothing

        sqlstr1 = "select isnull(MarketCode,'') MarketCode, isnull(MarketCodeName,'') MarketCodeName from THOR_MarketCode where SubTypeCode = @SubTypeCode order by MarketCodeName"

        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@SubTypeCode", ddl_subtype_loan.SelectedValue.ToString)


        dt1 = Utility.DatabaseConn.getData(sqlstr1, param)

        'dt1 = clsCommand.SQL_exec(sqlstr1)
        ddl_market_code.Items.Clear()
        '*** Default Value ***'
        ddl_market_code.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        For Each datar In dt1.Rows
            ddl_market_code.Items.Add(New ListItem(datar.Item("MarketCode").ToString() + "==>" + datar.Item("MarketCodeName").ToString(), datar.Item("MarketCode").ToString()))
        Next
    End Sub
    Private Sub initDDL_THOR_ProductSubType_edit(type_loan As String)
        '======================= Sub Type ==========================
        Dim sqlstr1 As String = ""
        Dim dt1 As DataTable = Nothing

        sqlstr1 = "select isnull(SubTypeCode,'') SubTypeCode, isnull(SubTypeName,'') SubTypeName from THOR_ProductSubType where TypeCode=@TypeCode order by SubTypeName"

        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@TypeCode", type_loan)


        dt1 = Utility.DatabaseConn.getData(sqlstr1, param)


        'dt1 = clsCommand.SQL_exec(sqlstr1)


        ddl_subtype_loan.Items.Clear()
        '*** Default Value ***'
        ddl_subtype_loan.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        For Each datar In dt1.Rows
            ddl_subtype_loan.Items.Add(New ListItem(datar.Item("SubTypeCode").ToString() + "==>" + datar.Item("SubTypeName").ToString(), datar.Item("SubTypeCode").ToString()))
        Next
    End Sub
    Private Sub initDDL_THOR_MarketCode_edit(sub_stype_loan As String)
        '======================= Sub Type ==========================
        Dim sqlstr1 As String = ""
        Dim dt1 As DataTable = Nothing

        sqlstr1 = "select isnull(MarketCode,'') MarketCode, isnull(MarketCodeName,'') MarketCodeName from THOR_MarketCode where SubTypeCode=@SubTypeCode order by MarketCodeName"

        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@SubTypeCode", sub_stype_loan)


        dt1 = Utility.DatabaseConn.getData(sqlstr1, param)

        'dt1 = clsCommand.SQL_exec(sqlstr1)



        ddl_market_code.Items.Clear()
        '*** Default Value ***'
        ddl_market_code.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        For Each datar In dt1.Rows
            ddl_market_code.Items.Add(New ListItem(datar.Item("MarketCode").ToString() + "==>" + datar.Item("MarketCodeName").ToString(), datar.Item("MarketCode").ToString()))
        Next
    End Sub
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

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
            initddl_pay_day()

            Session("request_m") = Request.QueryString("m")
            ' Session("request_p") = Request.QueryString("p")
            initDDL_THOR_ProductType()
            initDDL_THOR_ComputeMethod()
            initDDL_THOR_Convention()
            'dt_berk = Nothing
            hdstatus_btnsave.Value = "save"
            If Request.QueryString("m") = "e" Then
                ' txt_pay_no.Text = max_id() + 1
                'txt_pay_no.ReadOnly = True
                hdrow_index_dgv.Value = ""
                hdrow_acc.Value = Session("row_id_acc")
                hdrow_cif.Value = Session("row_id_cif")
                data_acc_for_edit()
                txt_date_pay.Text = ""


            End If


        End If



        txt_date_pay.Attributes.Add("readonly", "readonly")
        'txt_date_pay.BackColor = System.Drawing.Color.White




    End Sub



    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Response.Redirect("~/uctr/Customer_money_not_due.aspx?p=b")



    End Sub
    Private Sub data_acc_for_edit()
        Dim strsql As [String] = "select  " &
                                "ISNULL(a.CIF,'') CIF,  " &
                                "ISNULL(a.AccountNo,'') AccountNo,  " &
                                "ISNULL(a.AccountName,'') AccountName,  " &
                                "case when  a.StartContractDate is null  " &
                                "then ''  " &
                                "else right(isnull(a.StartContractDate,''),2)+'/'+SUBSTRING(isnull(a.StartContractDate,''),5,2)+'/'+LEFT(isnull(a.StartContractDate,''),4) end as StartContractDate,  " &
                                "case when  a.EndContractDate is null  " &
                                "then ''  " &
                                "else right(isnull(a.EndContractDate,''),2)+'/'+SUBSTRING(isnull(a.EndContractDate,''),5,2)+'/'+LEFT(isnull(a.EndContractDate,''),4) end as EndContractDate,  " &
                                "case when  a.StartDate is null  " &
                                "then ''  " &
                                "else right(isnull(a.StartDate,''),2)+'/'+SUBSTRING(isnull(a.StartDate,''),5,2)+'/'+LEFT(isnull(a.StartDate,''),4) end as StartDate,  " &
                                "ISNULL(a.TypeCode,'') TypeCode,  " &
                                "ISNULL(a.SubTypeCode,'') SubTypeCode,  " &
                                "ISNULL(a.MarketCode,'') MarketCode,  " &
                                "ISNULL(a.LoanAMT,0) LoanAMT,  " &
                                "ISNULL(a.MethodCode,'') MethodCode,  " &
                                "ISNULL(a.ShiftDate,0) ShiftDate,  " &
                                "ISNULL(a.ConventionCode,'') ConventionCode,  " &
                                "ISNULL(a.Spread,0) Spread,  " &
                                "ISNULL(a.IntPaymentCycle,'') IntPaymentCycle,  " &
                                "ISNULL(a.IntPayCycleType,'') IntPayCycleType,  " &
                                "ISNULL(a.PrinPaymentCycle,'') PrinPaymentCycle,  " &
                                "ISNULL(a.PayDayCycleType,'') PayDayCycleType,  " &
                                "ISNULL(a.PaymentDayCycle,'') PaymentDayCycle,  " &
                                "case when  a.FirstIntPayDate is null  " &
                                "then ''  " &
                                "else right(isnull(a.FirstIntPayDate,''),2)+'/'+SUBSTRING(isnull(a.FirstIntPayDate,''),5,2)+'/'+LEFT(isnull(a.FirstIntPayDate,''),4) end as FirstIntPayDate,  " &
                                "case when  a.LastPaymentDate_not_business is null  " &
                                "then ''  " &
                                "else right(isnull(a.LastPaymentDate_not_business,''),2)+'/'+SUBSTRING(isnull(a.LastPaymentDate_not_business,''),5,2)+'/'+LEFT(isnull(a.LastPaymentDate_not_business,''),4) end as LastPaymentDate_not_business,  " &
                                "ISNULL(a.PrinPayCycleType,'') PrinPayCycleType,  " &
                                "ISNULL(a.SendCBSFlag,'') SendCBSFlag,  " &
                                "ISNULL(a.AccStatus,'') AccStatus,  " &
                                "case when  a.CloseAccDate is null  " &
                                "then ''  " &
                                "else right(isnull(a.CloseAccDate,''),2)+'/'+SUBSTRING(isnull(a.CloseAccDate,''),5,2)+'/'+LEFT(isnull(a.CloseAccDate,''),4) end as CloseAccDate  " &
                                "from THOR_AccInfo a  " &
                                "left join THOR_CIFInfo b  " &
                                "on a.CIF = b.CIF " &
                                "where a.AccountNo = @AccountNo "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", hdrow_acc.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)

        Try
            txt_cif.Text = dt.Rows(0)("CIF").ToString
            txt_acc_no.Text = dt.Rows(0)("AccountNo").ToString

            txt_acc_name.Text = dt.Rows(0)("AccountName").ToString
            txt_start_prom_date.Text = dt.Rows(0)("StartContractDate").ToString
            txt_end_prom_date.Text = dt.Rows(0)("EndContractDate").ToString
            txt_start_date.Text = dt.Rows(0)("StartDate").ToString

            Try
                initDDL_THOR_ProductSubType_edit(dt.Rows(0)("TypeCode").ToString)
                ddl_type_loan.SelectedValue = dt.Rows(0)("TypeCode").ToString

            Catch ex As Exception
                ddl_type_loan.SelectedValue = ""
            End Try

            Try
                initDDL_THOR_MarketCode_edit(dt.Rows(0)("SubTypeCode").ToString)
                ddl_subtype_loan.SelectedValue = dt.Rows(0)("SubTypeCode").ToString

            Catch ex As Exception
                ddl_subtype_loan.SelectedValue = ""
            End Try

            Try
                ddl_market_code.SelectedValue = dt.Rows(0)("MarketCode").ToString

            Catch ex As Exception
                ddl_market_code.SelectedValue = ""

            End Try

            txt_money.Text = String.Format("{0:#,##0.00}", CDbl(dt.Rows(0)("LoanAMT").ToString))
            ddl_way_cal.SelectedValue = dt.Rows(0)("MethodCode").ToString
            txt_shift.Text = dt.Rows(0)("ShiftDate").ToString
            ddl_way_holiday.SelectedValue = dt.Rows(0)("ConventionCode").ToString
            txt_spread.Text = dt.Rows(0)("Spread").ToString
            ddl_rorb_interest.SelectedValue = dt.Rows(0)("IntPayCycleType").ToString
            txt_first_payment.Text = dt.Rows(0)("FirstIntPayDate").ToString
            txt_first_payint.Text = dt.Rows(0)("LastPaymentDate_not_business").ToString
            txt_rorb_interest.Text = dt.Rows(0)("IntPaymentCycle").ToString

            Try
                ddl_pay_day.SelectedValue = dt.Rows(0)("PayDayCycleType").ToString

            Catch ex As Exception
                ddl_pay_day.SelectedValue = ""
            End Try

            If dt.Rows(0)("PaymentDayCycle").ToString = "0" Then
                txt_pay_date.Text = ""
            Else
                txt_pay_date.Text = dt.Rows(0)("PaymentDayCycle").ToString
            End If

            If dt.Rows(0)("PrinPaymentCycle").ToString = "0" Then
                txt_rorb_pay.Text = ""
                chk_PayPrinLastPeriod.Checked = True
            Else
                txt_rorb_pay.Text = dt.Rows(0)("PrinPaymentCycle").ToString
                chk_PayPrinLastPeriod.Checked = False
            End If


            'txt_rorb_pay.Text = dt.Rows(0)("PrinPaymentCycle").ToString
            ddl_rorb_pay.SelectedValue = dt.Rows(0)("PrinPayCycleType").ToString
            ddl_sent_cbs.SelectedValue = dt.Rows(0)("SendCBSFlag").ToString
            ddl_acc_status.SelectedValue = dt.Rows(0)("AccStatus").ToString



            bind_dgv_prinpay()



        Catch ex As Exception
            lblerror.Text = ex.Message
            dmsg.Visible = True
        End Try

    End Sub
    Private Sub bind_dgv_prinpay()
        Dim param_pay As SqlParameter() = New SqlParameter(1) {}


        Dim strsql_pay As [String] = "select " &
                                            "ISNULL(PayNo,0) PayNo, " &
                                            "ISNULL(PayContractDate,'') PayContractDate1, " &
                                            "case when  PayContractDate is null   " &
                                            "then ''  " &
                                            "else right(isnull(PayContractDate,''),2)+'/'+SUBSTRING(isnull(PayContractDate,''),5,2)+'/'+LEFT(isnull(PayContractDate,''),4) end as PayContractDate, " &
                                            "case when  PaymentDate is null or PaymentDate=PayContractDate  " &
                                            "then ''  " &
                                            "else right(isnull(PaymentDate,''),2)+'/'+SUBSTRING(isnull(PaymentDate,''),5,2)+'/'+LEFT(isnull(PaymentDate,''),4) end as PaymentDate, " &
                                            "ISNULL(PercentPayment,0) PercentPayment " &
                                            "from THOR_PayPrincipleInfo where AccountNo=@AccountNo "
        strsql_pay += " order by PayContractDate1 "

        param_pay(0) = New SqlParameter("@AccountNo", hdrow_acc.Value)
        Dim dt_pay As New DataTable
        dt_pay = Utility.DatabaseConn.getData(strsql_pay, param_pay)
        'ViewState("dt_berk") = dt_berk




        If dt_pay.Rows.Count > 0 Then
            dmsg.Visible = False
            lblrow.Text = "จำนวน " + String.Format("{0:#,##0}", dt_pay.Rows.Count) + " รายการ"

        Else
            lblrow.Text = "จำนวน 0 รายการ"

        End If

        dgv_prinpay.DataSource = dt_pay
        dgv_prinpay.DataBind()
    End Sub
    Private Function checkBeforeSave() As String
        Dim r As String = ""
        If txt_pay_no.Text.Trim = "" Then
            r = "กรุณาเลือกงวดที่ต้องการแก้ไขวันที่ชำระเงินต้นตามจริง"

        ElseIf txt_date_payment.Text.Trim = "" Then
            r = "กรุณากรอกวันที่ชำระเงินต้นตามจริง"

        End If
        Return r
    End Function
    Protected Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click


        btnsave()

    End Sub



    Protected Sub dgv_prinpay_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgv_prinpay.PageIndexChanging

        Me.dgv_prinpay.PageIndex = e.NewPageIndex
        Me.bind_dgv_prinpay()
        'dgv_prinpay.DataSource = DirectCast(ViewState("dt_berk"), DataTable)
        'dgv_prinpay.DataBind()

    End Sub

    Protected Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        dgv_prinpay.PageIndex = 0
        ' hdstatus_btnsave.Value = "save"
        hdrow_index_dgv.Value = ""
        hdrow_acc.Value = Session("row_id_acc")
        hdrow_cif.Value = Session("row_id_cif")

        edit_pay_not_due()

    End Sub

    Private Sub btnsave()
        Dim ok As String = checkBeforeSave()
        If ok <> "" Then 'ตรวจสอบช่องว่าง
            ErrorMessage_error(Me, "", ok, "", "error")
            Exit Sub
        End If

        Dim loginfo As New clsLog
        Try



            loginfo = getLog()




            Dim paymentdate As String = CalculateBusinessDays(CDate(txt_date_payment.Text), 1)

            If hdstatus_btnsave.Value = "edit" Then
                'If check_dup_pay_money_edit() Then
                '    ErrorMessage_error(Me, "", "วันที่นี้เคยมีการบันทึกชำระเงินต้นแล้ว", "", "error")
                '    Exit Sub
                'End If


                loginfo.Log_LogCondition = beforeupdate.Value + " | " + getCurrent()
                loginfo.Log_LogAction = "Update"
                '================ Update THOR_PayPrincipleInfo =====================
                Dim paramupdate As SqlParameter() = New SqlParameter(3) {}

                paramupdate(0) = New SqlParameter("@PaymentDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(paymentdate)))
                paramupdate(1) = New SqlParameter("@UserUpdate", oUser.LoginName)
                paramupdate(2) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))



                Dim paramwhere1 As SqlParameter() = New SqlParameter(2) {}
                paramwhere1(0) = New SqlParameter("@AccountNo1", txt_acc_no.Text)
                paramwhere1(1) = New SqlParameter("@PayNo1", hdrow_id.Value)
                Utility.DatabaseConn.updateData("THOR_PayPrincipleInfo", paramupdate, " where AccountNo = @AccountNo1 and PayNo=@PayNo1 ", paramwhere1)
                '=============================================================

                'lblerror.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว "
                'Response.Redirect("~/uctr/Customer_Loan.aspx?p=ee")

                Dim url As String = "../uctr/pay_money_not_due.aspx?m=" + Request.QueryString("m")
                ErrorMessage(Me, "", "แก้ไขข้อมูลเรียบร้อยแล้ว", "", "success", url)


            End If





            loginfo.insertData()

            txt_pay_no.Text = ""
            txt_date_pay.Text = ""
            txt_date_payment.Text = ""
            bind_dgv_prinpay()


        Catch ex As Exception
            lblerror.Text = ex.Message
            dmsg.Visible = True
            ' loginfo.insertData()


        End Try
    End Sub
    Public Function CalculateBusinessDays(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String

        Dim startDate_old As Date = StartDate
        If ddl_way_holiday.SelectedValue = "1" Then 'modified following
            'StartDate = StartDate.AddDays(1)


            While check_holiday(StartDate)


                StartDate = StartDate.AddDays(1)

                If StartDate.DayOfWeek = DayOfWeek.Saturday Or StartDate.DayOfWeek =
            DayOfWeek.Sunday Then
                    NumberOfBusinessDays -= 1
                End If

                For index = 1 To NumberOfBusinessDays
                    Select Case StartDate.DayOfWeek
                        Case DayOfWeek.Sunday
                            StartDate = StartDate.AddDays(1)

                        Case DayOfWeek.Saturday
                            StartDate = StartDate.AddDays(2)

                    End Select

                Next

                If StartDate.DayOfWeek = DayOfWeek.Saturday Then
                    StartDate = StartDate.AddDays(2)
                ElseIf StartDate.DayOfWeek = DayOfWeek.Sunday Then
                    StartDate = StartDate.AddDays(1)
                End If

                If ddl_rorb_interest.SelectedValue = "M" Then
                    If StartDate.Date.Month <> startDate_old.Date.Month Then
                        StartDate = CalculateBusinessDays_modified_following(StartDate, 1)

                    End If
                End If




            End While

        End If





        Return StartDate

    End Function
    Public Function CalculateBusinessDays_modified_following(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As Date


        Dim i As Integer = 0



        While i < NumberOfBusinessDays
            StartDate = StartDate.AddDays(-1)
            While check_holiday(StartDate)
                StartDate = StartDate.AddDays(-1)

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


            End While

            i += 1
        End While













        'StartDate = StartDate.AddDays(-1)
        'While check_holiday(StartDate)

        '    StartDate = StartDate.AddDays(-1)
        '    If StartDate.DayOfWeek = DayOfWeek.Saturday Then
        '        StartDate = StartDate.AddDays(-1)
        '    ElseIf StartDate.DayOfWeek = DayOfWeek.Sunday Then
        '        StartDate = StartDate.AddDays(-2)
        '    End If


        'End While




        Return StartDate

    End Function
    Public Function getLog() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = HttpContext.Current.Session("loginname")
            .Log_UserRole = HttpContext.Current.Session("UserRole")
            .Log_CostCenter = HttpContext.Current.Session("costcenter")
            .Log_LogAction = ""
            .Log_LogTable = "THOR_PayPrincipleInfo"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลการชำระเงินต้นที่ไม่ตรง Due"




        End With
        Return loginfo
    End Function
    Private Function getCurrent() As String
        Dim txt_log As [String] = ""


        txt_log = " จัดการข้อมูลการชำระเงินต้นที่ไม่ตรง Due ของบัญชีเลขที่ : " + txt_acc_no.Text
        txt_log += " งวดที่ชำระ : " + txt_pay_no.Text
        txt_log += " วันที่ชำระเงินต้นตามสัญญา : " + txt_date_pay.Text
        txt_log += " วันที่ชำระเงินต้นตามจริง : " + txt_date_payment.Text




        Return txt_log
    End Function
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
    Protected Sub txt_date_payment_TextChanged(sender As Object, e As EventArgs) Handles txt_date_payment.TextChanged
        Try
            If CDate(txt_date_payment.Text) < Date.Now.Date Then
                ErrorMessage_error(Me, "", "วันที่ชำระเงินต้นตามจริง ต้องมากกว่าหรือเท่ากับวันที่ปัจจุบันเท่านั้น", "", "error")
                ' txt_date_payment.Text = ""
                edit_pay_not_due()
                Exit Sub
            End If

            If ddl_way_holiday.SelectedValue.ToString <> "3" Then
                If check_holiday(CDate(txt_date_payment.Text)) Then 'ตรวจสอบวันหยุด
                    ErrorMessage_error(Me, "", "วันที่ชำระเงินต้นตามจริง ต้องเป็นวันทำการเท่านั้น", "", "error")
                    'txt_date_berk.Text = CalculateBusinessDays_next_start_date(CDate(txt_date_berk.Text), 1)
                    'txt_date_payment.Text = ""
                    edit_pay_not_due()
                    Exit Sub
                End If
            End If


            'If check_dup_pay_money() Then 'ตรวจสอบว่าเคยบันทึกวันที่นี้หรือยัง
            '    ErrorMessage_error(Me, "", "วันที่นี้เคยมีการบันทึกชำระเงินต้นแล้ว", "", "error")
            '    txt_date_pay.Text = ""
            '    Exit Sub
            'End If

            'If check_date_payno_money().ToString.Trim <> "" Then 'ตรวจสอบว่างวดที่บันทึกมีค่าวันที่มากกว่าหรือน้อยกว่างวดก่อนหน้าหรืองวดถัดไปหรือไม่
            '    ErrorMessage_error(Me, "", check_date_payno_money(), "", "error")
            '    txt_date_pay.Text = ""
            '    Exit Sub


            'End If
            If txt_pay_no.Text = "1" Then 'ตรวจสอบว่าวันที่ชำระเงินต้นงวดแรก มากกว่าวันที่เบิกเงินต้น
                If check_first_prinpay_more_withdraw() Then
                    ErrorMessage_error(Me, "", "วันที่ชำระเงินต้นงวดแรกตามจริง มีค่ามากกว่าวันที่เบิกเงินต้น", "", "error")
                    txt_date_pay.Text = ""
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            txt_date_payment.Text = ""
        End Try




    End Sub
    Public Function check_first_prinpay_more_withdraw() As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}


        Dim strsql As [String] = "select  " &
                                    "max(WithdrawDate) WithdrawDate  " &
                                    "from THOR_WithdrawPrincipalInfo " &
                                    "where AccountNo = @AccountNo "
        '"and PayNo < '1' "



        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)


        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 And Trim(dt.Rows(0)("WithdrawDate").ToString) <> "" Then
            If CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_payment.Text))) <
                CInt(dt.Rows(0)("WithdrawDate").ToString) Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function
End Class
