
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Services

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee

    Public Sub ErrorMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,}).then(function() {window.location = '" + url + "';});", True)

    End Sub
    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub
    Private Sub edit_withdraw()
        hdstatus_btnsave.Value = "edit"


        Dim sqlstr1 As String = ""
        Dim dt1 As DataTable = Nothing

        sqlstr1 = "select " &
                    " isnull(WithdrawDate,'') WithdrawDate1 , " &
                    "case when  WithdrawDate is null   " &
                    "then ''  " &
                    "else right(isnull(WithdrawDate,''),2)+'/'+SUBSTRING(isnull(WithdrawDate,''),5,2)+'/'+LEFT(isnull(WithdrawDate,''),4) end as WithdrawDate, " &
                    "ISNULL(WithdrawAMT,0) WithdrawAMT " &
                    "from THOR_WithdrawPrincipalInfo where  AccountNo=@AccountNo and WithdrawNo=@WithdrawNo "


        Dim param As SqlParameter() = New SqlParameter(2) {}

        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
        param(1) = New SqlParameter("@WithdrawNo", hdrow_id.Value)

        dt1 = Utility.DatabaseConn.getData(sqlstr1, param)
        Dim txt_log As String

        Dim min_date_withdraw As String = Right(get_min_date_withdraw(txt_acc_no.Text), 2) & "/" & get_min_date_withdraw(txt_acc_no.Text).Substring(4, 2) & "/" & Left(get_min_date_withdraw(txt_acc_no.Text), 4)

        If dt1.Rows.Count > 0 Then
            txt_date_berk.Text = dt1.Rows(0)("WithdrawDate").ToString
            hd_date_berk.Value = dt1.Rows(0)("WithdrawDate1").ToString
            txt_money_berk.Text = String.Format("{0:#,##0.00}", CDbl(dt1.Rows(0)("WithdrawAMT").ToString))
            hd_money_berk.Value = dt1.Rows(0)("WithdrawAMT").ToString
            txt_log = " แก้ไขข้อมูลการเบิกเงินต้นของบัญชีเลขที่ : " + txt_acc_no.Text
            txt_log += " วันที่เบิกเงินต้น : " + dt1.Rows(0)("WithdrawDate").ToString
            txt_log += " จำนวนเงินต้นที่เบิก : " + String.Format("{0:#,##0.00}", CDbl(dt1.Rows(0)("WithdrawAMT").ToString))
            txt_log += " ยอดเงินกู้ทั้งหมดที่เบิกล่าสุด : " + String.Format("{0:#,##0.00}", get_sum_withdraw(txt_acc_no.Text))
            txt_log += " จำนวนเงินต้นคงเหลือล่าสุดตามสัญญา : " + String.Format("{0:#,##0.00}", get_BalanceAMT(txt_acc_no.Text))
            txt_log += " วันที่เริ่มต้นคำนวณ : " + min_date_withdraw

            beforeUpdate.Value = txt_log
        End If
    End Sub
    Protected Sub edit_withdraw(ByVal sender As Object, ByVal e As EventArgs)
        hdrow_id.Value = CType(sender, ImageButton).CommandArgument
        edit_withdraw()

    End Sub
    Private Sub cls_save()
        hdstatus_btnsave.Value = "save"
        txt_date_berk.Text = ""
        txt_money_berk.Text = ""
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
            Session("request_p") = Request.QueryString("p")
            initDDL_THOR_ProductType()
            initDDL_THOR_ComputeMethod()
            initDDL_THOR_Convention()
            'dt_berk = Nothing
            hdstatus_btnsave.Value = "save"
            If Request.QueryString("m") = "e" Then

                hdrow_index_dgv.Value = ""
                hdrow_acc.Value = Session("row_id_acc")
                hdrow_cif.Value = Session("row_id_cif")
                data_acc_for_edit()
                txt_date_berk.Text = ""


            End If


        End If



        txt_date_berk.Attributes.Add("readonly", "readonly")
        txt_date_berk.BackColor = System.Drawing.Color.White



    End Sub



    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        If Request.QueryString("p") = "withdraw" Then
            Response.Redirect("~/uctr/Customer_withdraw.aspx?p=b")
        ElseIf Request.QueryString("p") = "acc" Then
            Response.Redirect("~/uctr/Customer_Loan.aspx?p=b")
        End If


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
            ddl_rorb_pay.SelectedValue = dt.Rows(0)("PrinPayCycleType").ToString
            ddl_sent_cbs.SelectedValue = dt.Rows(0)("SendCBSFlag").ToString
            ddl_acc_status.SelectedValue = dt.Rows(0)("AccStatus").ToString



            bind_dgv_berk()



        Catch ex As Exception
            lblerror.Text = ex.Message
            dmsg.Visible = True
        End Try

    End Sub
    Private Sub bind_dgv_berk()
        Dim param_withdraw As SqlParameter() = New SqlParameter(1) {}


        Dim strsql_withdraw As [String] = "select " &
                                            "ISNULL(WithdrawNo,0) WithdrawNo, " &
                                            "ISNULL(WithdrawDate,'') WithdrawDate1, " &
                                            "case when  WithdrawDate is null   " &
                                            "then ''  " &
                                            "else right(isnull(WithdrawDate,''),2)+'/'+SUBSTRING(isnull(WithdrawDate,''),5,2)+'/'+LEFT(isnull(WithdrawDate,''),4) end as WithdrawDate, " &
                                            "ISNULL(WithdrawAMT,0) WithdrawAMT " &
                                            "from THOR_WithdrawPrincipalInfo where AccountNo=@AccountNo "
        strsql_withdraw += " order by WithdrawDate1 "

        param_withdraw(0) = New SqlParameter("@AccountNo", hdrow_acc.Value)
        Dim dt_berk As New DataTable
        dt_berk = Utility.DatabaseConn.getData(strsql_withdraw, param_withdraw)
        'ViewState("dt_berk") = dt_berk




        If dt_berk.Rows.Count > 0 Then
            dmsg.Visible = False
            lblrow.Text = "จำนวน " + String.Format("{0:#,##0}", dt_berk.Rows.Count) + " รายการ"

        Else
            lblrow.Text = "จำนวน 0 รายการ"

        End If

        dgv_berk.DataSource = dt_berk
        dgv_berk.DataBind()
    End Sub

    Private Function checkBeforeSave() As String
        Dim r As String = ""


        If txt_date_berk.Text.ToString.Trim = "" Then
            r = "กรุณากรอกวันที่เบิกเงินต้น"
        ElseIf txt_money_berk.Text.Trim = "" Then
            r = "กรุณากรอกจำนวนเงินต้นที่เบิก"

        End If
        Return r
    End Function
    Private Function check_money_amt() As String
        Dim str_return As String
        Dim dt_amt As New DataTable
        Dim dt_withdraw As New DataTable

        Dim param_withdraw As SqlParameter() = New SqlParameter(1) {}
        Dim param_amt As SqlParameter() = New SqlParameter(1) {}

        Dim strsql_withdraw As [String] = "select " &
                                "AccountNo, " &
                                "sum(WithdrawAMT) sum_WithdrawAMT " &
                                "from THOR_WithdrawPrincipalInfo " &
                                "where AccountNo = @AccountNo " &
                                "group by AccountNo "


        param_withdraw(0) = New SqlParameter("@AccountNo", hdrow_acc.Value)


        Dim strsql_amt As [String] = "select " &
                                "isnull(LoanAMT,0) LoanAMT " &
                                "from THOR_AccInfo " &
                                "where AccountNo = @AccountNo "



        param_amt(0) = New SqlParameter("@AccountNo", hdrow_acc.Value)


        dt_withdraw = Utility.DatabaseConn.getData(strsql_withdraw, param_withdraw)
        dt_amt = Utility.DatabaseConn.getData(strsql_amt, param_amt)

        Dim loan_bal As Double
        If dt_withdraw.Rows.Count > 0 Then
            If hdstatus_btnsave.Value = "save" Then
                loan_bal = CDbl(dt_amt.Rows(0)("LoanAMT").ToString) -
                                       CDbl(dt_withdraw.Rows(0)("sum_WithdrawAMT").ToString)
            Else
                loan_bal = CDbl(dt_amt.Rows(0)("LoanAMT").ToString) -
                                       CDbl(dt_withdraw.Rows(0)("sum_WithdrawAMT").ToString) + CDbl(hd_money_berk.Value)
            End If


        Else
            loan_bal = CDbl(dt_amt.Rows(0)("LoanAMT").ToString)
        End If


        If CDbl(txt_money_berk.Text) > loan_bal Then
            Return "ไม่สามารถบันทึกจำนวนเงินที่เบิกนี้ได้ เนื่องจากมีวงเงินคงเหลือให้เบิกอีก " & String.Format("{0:#,##0.00}", loan_bal) & " บาท"
        Else
            Return ""
        End If
        Return str_return
    End Function
    Private Function check_money_amt_boolean() As Boolean
        Dim str_return As String
        Dim dt_amt As New DataTable
        Dim dt_withdraw As New DataTable

        Dim param_withdraw As SqlParameter() = New SqlParameter(1) {}
        Dim param_amt As SqlParameter() = New SqlParameter(1) {}

        Dim strsql_withdraw As [String] = "select " &
                                "AccountNo, " &
                                "sum(WithdrawAMT) sum_WithdrawAMT " &
                                "from THOR_WithdrawPrincipalInfo " &
                                "where AccountNo = @AccountNo " &
                                "group by AccountNo "


        param_withdraw(0) = New SqlParameter("@AccountNo", hdrow_acc.Value)


        Dim strsql_amt As [String] = "select " &
                                "isnull(LoanAMT,0) LoanAMT " &
                                "from THOR_AccInfo " &
                                "where AccountNo = @AccountNo "



        param_amt(0) = New SqlParameter("@AccountNo", hdrow_acc.Value)


        dt_withdraw = Utility.DatabaseConn.getData(strsql_withdraw, param_withdraw)
        dt_amt = Utility.DatabaseConn.getData(strsql_amt, param_amt)

        Dim loan_bal As Double
        If dt_withdraw.Rows.Count > 0 Then
            If hdstatus_btnsave.Value = "save" Then
                loan_bal = CDbl(dt_amt.Rows(0)("LoanAMT").ToString) -
                        CDbl(dt_withdraw.Rows(0)("sum_WithdrawAMT").ToString)
            Else
                loan_bal = CDbl(dt_amt.Rows(0)("LoanAMT").ToString) -
                                       CDbl(dt_withdraw.Rows(0)("sum_WithdrawAMT").ToString) + CDbl(hd_money_berk.Value)

            End If


        Else
            loan_bal = CDbl(dt_amt.Rows(0)("LoanAMT").ToString)
        End If


        If CDbl(txt_money_berk.Text) > loan_bal Then
            Return True
        Else
            Return False
        End If

    End Function
    Public Shared Function get_sum_withdraw(id As String) As Double
        Dim sum_withdraw As Double
        Dim dt As New DataTable

        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select " &
                                "AccountNo, " &
                                "isnull(sum(WithdrawAMT),0) sum_WithdrawAMT " &
                                "from THOR_WithdrawPrincipalInfo " &
                                "where AccountNo = @AccountNo " &
                                "group by AccountNo "


        param(0) = New SqlParameter("@AccountNo", id)
        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            sum_withdraw = CDbl(dt.Rows(0)("sum_WithdrawAMT").ToString)
        End If

        Return sum_withdraw
    End Function
    Private Function get_LoanAMT() As Double
        Dim loanamt As Double

        Dim dt As New DataTable

        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select " &
                                "isnull(LoanAMT,0) LoanAMT " &
                                "from THOR_AccInfo " &
                                "where AccountNo = @AccountNo "


        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            loanamt = CDbl(dt.Rows(0)("LoanAMT").ToString)
        Else
            loanamt = 0
        End If

        Return loanamt

    End Function
    Public Shared Function get_BalanceAMT(id As String) As Double
        Dim balamt As Double

        Dim dt As New DataTable

        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select " &
                                "isnull(BalanceAMT,0) BalanceAMT " &
                                "from THOR_AccInfo " &
                                "where AccountNo = @AccountNo "


        param(0) = New SqlParameter("@AccountNo", id)
        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            balamt = CDbl(dt.Rows(0)("BalanceAMT").ToString)
        Else
            balamt = 0
        End If

        Return balamt

    End Function

    Private Sub btnsave()
        Dim ok As String = checkBeforeSave()
        If ok <> "" Then 'ตรวจสอบช่องว่าง
            ErrorMessage_error(Me, "", ok, "", "error")
            Exit Sub
        End If

        If check_money_amt_boolean() Then 'ตรวจสอบว่าวงเงินคงเหลือพอเบิกหรือไม่
            ErrorMessage_error(Me, "", check_money_amt(), "", "error")
            Exit Sub
        End If


        Dim loginfo As New clsLog
        Try



            loginfo = getLog()





            If hdstatus_btnsave.Value = "save" Then

                loginfo.Log_LogAction = "Insert"
                If check_dup_withdraw_money() Then
                    ErrorMessage_error(Me, "", "วันที่นี้เคยมีการบันทึกเบิกเงินต้นแล้ว", "", "error")
                    Exit Sub
                End If


                If get_LoanAMT() < get_sum_withdraw(txt_acc_no.Text) + CDbl(txt_money_berk.Text) Then

                    ErrorMessage_error(Me, "", "ไม่สามารถบันทึกรายการได้ ยอดเงินเบิกที่สามารถระบุได้ คือ : " + get_LoanAMT() - get_sum_withdraw(txt_acc_no.Text), "", "error")

                    Exit Sub
                End If

                '============== Insert THOR_WithdrawPrincipalInfo=============
                Dim paraminsert As SqlParameter() = New SqlParameter(6) {}
                paraminsert(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
                paraminsert(1) = New SqlParameter("@WithdrawNo", CInt(max_id()) + 1)
                paraminsert(2) = New SqlParameter("@WithdrawDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_berk.Text)))
                paraminsert(3) = New SqlParameter("@WithdrawAMT", CDbl(txt_money_berk.Text.Replace(",", "")))
                paraminsert(4) = New SqlParameter("@UserInsert", oUser.LoginName)
                paraminsert(5) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
                Utility.DatabaseConn.insertData("THOR_WithdrawPrincipalInfo", paraminsert)





                Dim url As String = "../uctr/add_withdraw_money.aspx?p=" + Request.QueryString("p") + "&m=" + Request.QueryString("m")
                ErrorMessage(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว", "", "success", url)

            ElseIf hdstatus_btnsave.Value = "edit" Then
                If check_dup_withdraw_money_edit() Then
                    ErrorMessage_error(Me, "", "วันที่นี้เคยมีการบันทึกเบิกเงินต้นแล้ว", "", "error")
                    Exit Sub
                End If


                If get_LoanAMT() < get_sum_withdraw(txt_acc_no.Text) - CDbl(hd_money_berk.Value) Then

                    ErrorMessage_error(Me, "", "ไม่สามารถบันทึกรายการได้ ยอดเงินเบิกที่สามารถระบุได้ คือ : " + get_LoanAMT() - (get_sum_withdraw(txt_acc_no.Text) - CDbl(hd_money_berk.Value)), "", "error")

                    Exit Sub
                End If

                loginfo.Log_LogAction = "Update"
                '================ Update THOR_WithdrawPrincipalInfo =====================
                Dim paramupdate As SqlParameter() = New SqlParameter(4) {}

                paramupdate(0) = New SqlParameter("@WithdrawDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_berk.Text)))
                paramupdate(1) = New SqlParameter("@WithdrawAMT", CDbl(txt_money_berk.Text.Replace(",", "")))
                paramupdate(2) = New SqlParameter("@UserUpdate", oUser.LoginName)
                paramupdate(3) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))



                Dim paramwhere1 As SqlParameter() = New SqlParameter(2) {}
                paramwhere1(0) = New SqlParameter("@AccountNo1", txt_acc_no.Text)
                paramwhere1(1) = New SqlParameter("@WithdrawNo1", hdrow_id.Value)
                Utility.DatabaseConn.updateData("THOR_WithdrawPrincipalInfo", paramupdate, " where AccountNo = @AccountNo1 and WithdrawNo=@WithdrawNo1 ", paramwhere1)
                '=============================================================

                'lblerror.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว "
                'Response.Redirect("~/uctr/Customer_Loan.aspx?p=ee")

                Dim url As String = "../uctr/add_withdraw_money.aspx?p=" + Request.QueryString("p") + "&m=" + Request.QueryString("m")
                ErrorMessage(Me, "", "แก้ไขข้อมูลเรียบร้อยแล้ว", "", "success", url)


            End If

            '============== Update THOR_AccInfo=============
            Dim paramupdate_AccInfo As SqlParameter() = New SqlParameter(5) {}

            paramupdate_AccInfo(0) = New SqlParameter("@DrawnLoanAMT", get_sum_withdraw(txt_acc_no.Text))
            If hdstatus_btnsave.Value = "save" Then
                paramupdate_AccInfo(1) = New SqlParameter("@BalanceAMT", get_BalanceAMT(txt_acc_no.Text) + CDbl(txt_money_berk.Text))

            Else
                paramupdate_AccInfo(1) = New SqlParameter("@BalanceAMT", get_BalanceAMT(txt_acc_no.Text) + CDbl(txt_money_berk.Text) - CDbl(hd_money_berk.Value))

            End If

            paramupdate_AccInfo(2) = New SqlParameter("@UserUpdate", oUser.LoginName)
            paramupdate_AccInfo(3) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
            paramupdate_AccInfo(4) = New SqlParameter("@StartDate", get_min_date_withdraw(txt_acc_no.Text))



            Dim paramwhere As SqlParameter() = New SqlParameter(1) {}
            paramwhere(0) = New SqlParameter("@AccountNo1", txt_acc_no.Text)
            Utility.DatabaseConn.updateData("THOR_AccInfo", paramupdate_AccInfo, " where AccountNo = @AccountNo1 ", paramwhere)

            '=========================================================

            If hdstatus_btnsave.Value = "save" Then
                loginfo.Log_LogCondition = getCurrent()
            Else
                loginfo.Log_LogCondition = beforeUpdate.Value + " | " + getCurrent()
            End If


            loginfo.insertData()
            cls_save()



        Catch ex As Exception
            lblerror.Text = ex.Message
            dmsg.Visible = True
            loginfo.insertData()


        End Try
    End Sub
    Public Shared Function get_min_date_withdraw(acc As String) As String
        Dim min_withdraw_date As String
        Dim dt As New DataTable

        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select min(WithdrawDate) WithdrawDate from THOR_WithdrawPrincipalInfo " &
                                "where AccountNo = @AccountNo "


        param(0) = New SqlParameter("@AccountNo", acc)
        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            min_withdraw_date = dt.Rows(0)("WithdrawDate").ToString
        Else
            min_withdraw_date = Convert.ToString(DBNull.Value)
        End If

        Return min_withdraw_date
    End Function

    Protected Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        btnsave()

    End Sub

    Protected Sub txt_money_berk_TextChanged(sender As Object, e As EventArgs) Handles txt_money_berk.TextChanged
        Try
            txt_money_berk.Text = String.Format("{0:#,##0.00}", CDbl(txt_money_berk.Text))

        Catch ex As Exception
            txt_money_berk.Text = ""

        End Try
    End Sub

    Protected Sub dgv_berk_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgv_berk.PageIndexChanging

        Me.dgv_berk.PageIndex = e.NewPageIndex
        bind_dgv_berk()
        'dgv_berk.DataSource = DirectCast(ViewState("dt_berk"), DataTable)
        'dgv_berk.DataBind()

    End Sub

    Protected Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        dgv_berk.PageIndex = 0
        'hdstatus_btnsave.Value = "save"
        hdrow_index_dgv.Value = ""
        hdrow_acc.Value = Session("row_id_acc")
        hdrow_cif.Value = Session("row_id_cif")

        If hdstatus_btnsave.Value = "save" Then
            txt_date_berk.Text = ""
            txt_money_berk.Text = ""
        Else
            edit_withdraw()
        End If



        'dgv_berk.DataSource = dt_berk
        'dgv_berk.DataBind()
    End Sub


    Public Function max_id() As String
        Dim max_no_cus As String = ""
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select isnull(max(WithdrawNo),0) as max_id from THOR_WithdrawPrincipalInfo where AccountNo = @AccountNo "
        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)

        dt = Utility.DatabaseConn.getData(strsql, param)
        max_no_cus = dt.Rows(0)("max_id").ToString
        Return max_no_cus
    End Function
    Public Shared Function getLog() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = HttpContext.Current.Session("loginname")
            .Log_UserRole = HttpContext.Current.Session("UserRole")
            .Log_CostCenter = HttpContext.Current.Session("costcenter")
            .Log_LogAction = ""
            .Log_LogTable = "THOR_WithdrawPrincipalInfo,THOR_AccInfo"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลการเบิกเงินต้น"



        End With
        Return loginfo
    End Function
    Private Function getCurrent() As String
        Dim txt_log As [String] = ""

        Dim min_date_withdraw As String = Right(get_min_date_withdraw(txt_acc_no.Text), 2) & "/" & get_min_date_withdraw(txt_acc_no.Text).Substring(4, 2) & "/" & Left(get_min_date_withdraw(txt_acc_no.Text), 4)

        txt_log = " บันทึกข้อมูลการเบิกเงินต้นของเลขที่บัญชี : " + txt_acc_no.Text
        txt_log += " วันที่เบิกเงินต้น : " + txt_date_berk.Text
        txt_log += " จำนวนเงินต้นที่เบิก : " + txt_money_berk.Text
        txt_log += " ยอดเงินกู้ทั้งหมดที่เบิกล่าสุด : " + String.Format("{0:#,##0.00}", get_sum_withdraw(txt_acc_no.Text))
        txt_log += " จำนวนเงินต้นคงเหลือล่าสุดตามสัญญา : " + String.Format("{0:#,##0.00}", get_BalanceAMT(txt_acc_no.Text))
        txt_log += " วันที่เริ่มต้นคำนวณ : " + min_date_withdraw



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
    Protected Sub txt_date_berk_TextChanged(sender As Object, e As EventArgs) Handles txt_date_berk.TextChanged

        If CDate(txt_date_berk.Text) < Date.Now.Date Then
            ErrorMessage_error(Me, "", "วันที่เบิกเงินต้น ต้องมากกว่าหรือเท่ากับวันที่ปัจจุบันเท่านั้น", "", "error")
            txt_date_berk.Text = ""
            Exit Sub
        End If
        'If ddl_way_holiday.SelectedValue.ToString <> "3" Then
        If check_holiday(CDate(txt_date_berk.Text)) Then 'ตรวจสอบวันหยุด
                ErrorMessage_error(Me, "", "วันที่เบิกเงินต้น ต้องเป็นวันทำการเท่านั้น", "", "error")
                'txt_date_berk.Text = CalculateBusinessDays_next_start_date(CDate(txt_date_berk.Text), 1)
                txt_date_berk.Text = ""
                Exit Sub
            End If
        ' End If


        If check_dup_withdraw_money() Then 'ตรวจสอบว่าเคยบันทึกวันที่นี้หรือยัง
            ErrorMessage_error(Me, "", "วันที่นี้เคยมีการบันทึกเบิกเงินต้นแล้ว", "", "error")
            txt_date_berk.Text = ""
            Exit Sub
        End If

        If check_withdraw_date_via_contract_date() Then 'ตรวจสอบว่าวันที่เบิกมีค่าน้อยกว่าวันที่เริ่มต้นสัญญาหรือไม่
            ErrorMessage_error(Me, "", "วันที่เบิกเงินต้นต้องมีค่ามากกว่าหรือเท่ากับวันที่เริ่มต้นสัญญา", "", "error")
            txt_date_berk.Text = ""
            Exit Sub
        End If

        If check_first_pay_money_date() = "วันที่เบิกเงินต้นมีค่ามากกว่าวันที่ชำระเงินต้นงวดแรก" Then 'ตรวจสอบว่าวันที่บันทึกเบิกมีค่ามากกว่าวันที่ชำระเงินต้นงวดแรกหรือไม่
            ErrorMessage_error(Me, "", "วันที่เบิกเงินต้นมีค่ามากกว่าวันที่ชำระเงินต้นงวดแรก", "", "error")
            txt_date_berk.Text = ""
            Exit Sub
        ElseIf check_first_pay_money_date() = "บัญชีนี้ยังไม่ได้ระบุวันที่ชำระเงินต้นงวดแรก" Then
            ErrorMessage_error(Me, "", "บัญชีนี้ยังไม่ได้ระบุวันที่ชำระเงินต้นงวดแรก", "", "error")
            txt_date_berk.Text = ""
            Exit Sub

        End If

        If check_round_withdraw_in_month() Then
            ErrorMessage_error(Me, "", "บัญชีนี้มีการเบิกเงินต้นภายในเดือน 6 รอบแล้ว", "", "error")
            txt_date_berk.Text = ""
            Exit Sub
        End If





    End Sub
    Public Function check_round_withdraw_in_month() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}


        Dim strsql As [String] = "select count(*) count_round " &
                                "from THOR_WithdrawPrincipalInfo " &
                                " where ltrim(RTRIM(AccountNo)) = @AccountNo " &
                                " and LEFT(WithdrawDate,6) = @WithdrawDate "


        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
        param(1) = New SqlParameter("@WithdrawDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_berk.Text)))

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            If CInt(dt.Rows(0)("count_round").ToString) >= 6 Then
                Return True
            Else
                Return False
            End If

        Else
            Return True
        End If

    End Function

    Public Function check_first_pay_money_date() As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}


        Dim strsql As [String] = "select  " &
                                " count(AccountNo) AccountNo " &
                                " from THOR_PayPrincipleInfo where AccountNo=@AccountNo "


        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows(0)("AccountNo").ToString > 0 Then



            Dim dt_payprin As New Data.DataTable
            Dim param_payprin As SqlParameter() = New SqlParameter(1) {}


            Dim strsql_payprin As [String] = "select  " &
                                    " min(PayContractDate) min_PayContractDate " &
                                    " from THOR_PayPrincipleInfo where AccountNo=@AccountNo "


            param_payprin(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)

            dt_payprin = Utility.DatabaseConn.getData(strsql_payprin, param_payprin)

            If dt_payprin.Rows.Count > 0 Then

                If CInt(dt_payprin.Rows(0)("min_PayContractDate").ToString) <
                    CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_berk.Text))) Then
                    Return "วันที่เบิกเงินต้นต้องมีค่าน้อยกว่าหรือเท่ากับวันที่ชำระเงินต้นงวดแรก"

                End If

            Else
                Return "บัญชีนี้ยังไม่ได้ระบุวันที่ชำระเงินต้นงวดแรก"
            End If
        Else
            Return "บัญชีนี้ยังไม่ได้ระบุวันที่ชำระเงินต้นงวดแรก"
        End If

    End Function
    Public Function check_withdraw_date_via_contract_date() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}


        Dim strsql As [String] = "select isnull(StartContractDate,'') StartContractDate from THOR_AccInfo where AccountNo=@AccountNo "



        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            If CInt(dt.Rows(0)("StartContractDate").ToString) <= CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_berk.Text))) Then
                Return False
            Else
                Return True
            End If

        Else
            Return True
        End If

    End Function
    Public Function check_dup_withdraw_money() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}


        Dim strsql As [String] = "select isnull(WithdrawDate,'') WithdrawDate from THOR_WithdrawPrincipalInfo where WithdrawDate=@WithdrawDate and AccountNo=@AccountNo "



        param(0) = New SqlParameter("@WithdrawDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_berk.Text)))
        param(1) = New SqlParameter("@AccountNo", txt_acc_no.Text)

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function
    Public Function check_dup_withdraw_money_edit() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(3) {}


        Dim strsql As [String] = "select isnull(WithdrawDate,'') WithdrawDate from THOR_WithdrawPrincipalInfo where (WithdrawDate=@WithdrawDate and AccountNo=@AccountNo) and (WithdrawDate!=@WithdrawDate1 and AccountNo=@AccountNo) "



        param(0) = New SqlParameter("@WithdrawDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_berk.Text)))
        param(1) = New SqlParameter("@AccountNo", txt_acc_no.Text)
        param(2) = New SqlParameter("@WithdrawDate1", hd_date_berk.Value)

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function
    Public Function CalculateBusinessDays_next_start_date(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String


        StartDate = StartDate.AddDays(1)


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





        End While






        Return StartDate

    End Function
    <WebMethod()>
    Public Shared Function deletewithdraw(id As String) As String

        Dim loginfo As New clsLog



        loginfo = getLog()

        Dim txt_log As [String] = ""





        loginfo.Log_LogAction = "Delete"
        loginfo.Log_LogCondition = getDel_log_withdraw(id)


        Try
            Dim money_withdraw_del As Double = get_money_withdraw_del(id)

            Dim paramwhere1 As SqlParameter() = New SqlParameter(2) {}
            paramwhere1(0) = New SqlParameter("@WithdrawNo", id)
            paramwhere1(1) = New SqlParameter("@AccountNo", HttpContext.Current.Session("row_id_acc"))
            Utility.DatabaseConn.deleteData("THOR_WithdrawPrincipalInfo", paramwhere1)

            '============== Update THOR_AccInfo=============
            Dim paramupdate_AccInfo As SqlParameter() = New SqlParameter(5) {}

            paramupdate_AccInfo(0) = New SqlParameter("@DrawnLoanAMT", get_sum_withdraw(HttpContext.Current.Session("row_id_acc")))
            paramupdate_AccInfo(1) = New SqlParameter("@BalanceAMT", get_BalanceAMT(HttpContext.Current.Session("row_id_acc")) - money_withdraw_del)
            paramupdate_AccInfo(2) = New SqlParameter("@UserUpdate", HttpContext.Current.Session("loginname"))
            paramupdate_AccInfo(3) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
            paramupdate_AccInfo(4) = New SqlParameter("@StartDate", get_min_date_withdraw(HttpContext.Current.Session("row_id_acc")))




            Dim paramwhere As SqlParameter() = New SqlParameter(1) {}
            paramwhere(0) = New SqlParameter("@AccountNo1", HttpContext.Current.Session("row_id_acc"))
            Utility.DatabaseConn.updateData("THOR_AccInfo", paramupdate_AccInfo, " where AccountNo = @AccountNo1 ", paramwhere)

            '=========================================================



            loginfo.insertData()
            Return "success"

        Catch ex As Exception



        End Try



    End Function
    Public Shared Function get_money_withdraw_del(id As String) As Double
        Dim money_withdraw_del As Double

        Dim strsql As [String] = "select " &
                               "ISNULL(WithdrawAMT,0) WithdrawAMT " &
                               "from THOR_WithdrawPrincipalInfo where AccountNo=@AccountNo and WithdrawNo=@WithdrawNo "






        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        param(0) = New SqlParameter("@AccountNo", HttpContext.Current.Session("row_id_acc"))
        param(1) = New SqlParameter("@WithdrawNo", id)

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            money_withdraw_del = CDbl(dt.Rows(0)("WithdrawAMT").ToString)
        Else
            money_withdraw_del = 0
        End If

        Return money_withdraw_del

    End Function
    Public Shared Function getDel_log_withdraw(id As String) As String
        Dim strsql As [String] = "select " &
                                "case when  WithdrawDate is null   " &
                                "then ''  " &
                                "else right(isnull(WithdrawDate,''),2)+'/'+SUBSTRING(isnull(WithdrawDate,''),5,2)+'/'+LEFT(isnull(WithdrawDate,''),4) end as WithdrawDate, " &
                                "ISNULL(WithdrawAMT,0) WithdrawAMT " &
                                "from THOR_WithdrawPrincipalInfo where AccountNo=@AccountNo and WithdrawNo=@WithdrawNo "






        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        param(0) = New SqlParameter("@AccountNo", HttpContext.Current.Session("row_id_acc"))
        param(1) = New SqlParameter("@WithdrawNo", id)

        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Try
            txt_log = "ลบการเบิกเงินต้นของบัญชี : " + HttpContext.Current.Session("row_id_acc")
            txt_log += " วันที่เบิกเงินต้น : " + dt.Rows(0)("WithdrawDate").ToString
            txt_log += " จำนวนเงินต้นที่เบิก : " + String.Format("{0:#,##0.00}", CDbl(dt.Rows(0)("WithdrawAMT").ToString))
            txt_log += " ยอดเงินกู้ทั้งหมดที่เบิกล่าสุด : " + String.Format("{0:#,##0.00}", get_sum_withdraw(HttpContext.Current.Session("row_id_acc")) - CDbl(dt.Rows(0)("WithdrawAMT").ToString))
            txt_log += " จำนวนเงินต้นคงเหลือล่าสุดตามสัญญา : " + String.Format("{0:#,##0.00}", get_BalanceAMT(HttpContext.Current.Session("row_id_acc")) - CDbl(dt.Rows(0)("WithdrawAMT").ToString))




        Catch ex As Exception
            'lblError.Text = ex.Message
            'dmsg.Visible = True
        End Try




        Return txt_log
    End Function
End Class
