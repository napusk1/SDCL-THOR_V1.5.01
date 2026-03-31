
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Services
Imports log4net

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Dim start_date As String
    Dim dt_pay_money As System.Data.DataTable = New System.Data.DataTable("dt_pay_money")
    'ReadOnly WebLog As ILog = LogManager.GetLogger("RollingFile")

    Public Sub ErrorMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,}).then(function() {window.location = '" + url + "';});", True)

    End Sub
    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub
    Private Sub edit_prin_pay()


        hdstatus_btnsave.Value = "edit"
        Dim sqlstr1 As String = ""
        Dim dt1 As DataTable = Nothing

        sqlstr1 = "select " &
                    " isnull(PayNo,0) PayNo , " &
                    " isnull(PayContractDate,'') PayContractDate1 , " &
                    "case when  PayContractDate is null   " &
                    "then ''  " &
                    "else right(isnull(PayContractDate,''),2)+'/'+SUBSTRING(isnull(PayContractDate,''),5,2)+'/'+LEFT(isnull(PayContractDate,''),4) end as PayContractDate, " &
                    "ISNULL(PercentPayment,0) PercentPayment " &
                    "from THOR_PayPrincipleInfo where  AccountNo=@AccountNo and PayNo=@PayNo "


        Dim param As SqlParameter() = New SqlParameter(2) {}

        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
        param(1) = New SqlParameter("@PayNo", hdrow_id.Value)

        dt1 = Utility.DatabaseConn.getData(sqlstr1, param)
        Dim txt_log As String
        If dt1.Rows.Count > 0 Then
            txt_pay_no.Text = dt1.Rows(0)("PayNo").ToString
            txt_pay_no.ReadOnly = True
            txt_date_pay.Text = dt1.Rows(0)("PayContractDate").ToString
            hd_date_pay.Value = dt1.Rows(0)("PayContractDate1").ToString
            txt_percent_pay.Text = String.Format("{0:#,##0.00}", CDbl(dt1.Rows(0)("PercentPayment").ToString))
            hd_percent_pay.Value = dt1.Rows(0)("PercentPayment").ToString

            txt_log = " แก้ไขข้อมูลการชำระเงินต้นของบัญชีเลขที่ : " + txt_acc_no.Text
            txt_log += " งวดที่ชำระเงินต้น : " + dt1.Rows(0)("PayNo").ToString
            txt_log += " วันที่ชำระเงินต้นตามสัญญา : " + dt1.Rows(0)("PayContractDate").ToString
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
                    < CInt(Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) Then
                    Return True

                Else
                    Return False
                End If
            End If



        Else
            Return False

        End If
    End Function
    Protected Sub edit_prin_pay(ByVal sender As Object, ByVal e As EventArgs)



        hdrow_id.Value = CType(sender, ImageButton).CommandArgument


        If check_PaymentDate_over(hdrow_id.Value) Then
            ErrorMessage_error(Me, "", "ไม่สามารถแก้ไขรายการนี้ได้", "", "error")
            Exit Sub
        End If

        edit_prin_pay()

    End Sub
    Private Sub cls_save()
        hdstatus_btnsave.Value = "save"
        txt_pay_no.Text = ""
        txt_date_pay.Text = ""
        txt_percent_pay.Text = ""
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
        txt_date_pay.BackColor = System.Drawing.Color.White



    End Sub



    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        If Request.QueryString("p") = "pay" Then
            Response.Redirect("~/uctr/Customer_pay.aspx?p=b")
        ElseIf Request.QueryString("p") = "acc" Then
            Response.Redirect("~/uctr/add_loan_acc.aspx?m=e")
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
                                            "ISNULL(PercentPayment,0) PercentPayment, " &
                                            "isnull(FORMAT(PercentPayment, 'N'),0.00) PercentPayment1, " &
                                            "ISNULL(format(PayNo,'N0'),0) PayNo1 " &
                                            "from THOR_PayPrincipleInfo where AccountNo=@AccountNo "
        strsql_pay += " order by PayContractDate1 "

        param_pay(0) = New SqlParameter("@AccountNo", hdrow_acc.Value)
        Dim dt_pay As New DataTable
        dt_pay = Utility.DatabaseConn.getData(strsql_pay, param_pay)
        'ViewState("dt_berk") = dt_berk
        Dim sum_prin_money As Double = 0



        If dt_pay.Rows.Count > 0 Then
            dmsg.Visible = False
            lblrow.Text = "จำนวน " + String.Format("{0:#,##0}", dt_pay.Rows.Count) + " รายการ"
            For i As Integer = 0 To dt_pay.Rows.Count - 1
                sum_prin_money += CDbl(dt_pay.Rows(i)("PercentPayment").ToString)
            Next
            sum_prin_money = CDbl(txt_money.Text) - sum_prin_money
            lbl_prin_money.Text = "สามารถบันทึกชำระเงินต้นได้อีก " + String.Format("{0:#,##0.00}", sum_prin_money) + " บาท"
        Else
            lblrow.Text = "จำนวน 0 รายการ"

        End If

        dgv_prinpay.DataSource = dt_pay
        dgv_prinpay.DataBind()
    End Sub

    Private Function checkBeforeSave() As String
        Dim r As String = ""

        If txt_pay_no.Text.Trim = "" Then
            r = "กรุณากรอกงวดที่ชำระเงินต้น"

        ElseIf txt_date_pay.Text.ToString.Trim = "" Then
            r = "กรุณากรอกวันที่ชำระเงินต้น"
        ElseIf txt_percent_pay.Text.Trim = "" Then
            r = "กรุณากรอกเปอร์เซ็นต์ที่ชำระเงินต้น"

        End If
        Return r
    End Function
    Private Function check_percent_amt() As String
        Dim str_return As String
        Dim dt_percent As New DataTable

        Dim param_withdraw As SqlParameter() = New SqlParameter(1) {}

        Dim strsql_withdraw As [String] = "select " &
                                "AccountNo, " &
                                "isnull(sum(PercentPayment),0) sum_PercentPayment " &
                                "from THOR_PayPrincipleInfo " &
                                "where AccountNo = @AccountNo " &
                                "group by AccountNo "


        param_withdraw(0) = New SqlParameter("@AccountNo", hdrow_acc.Value)

        dt_percent = Utility.DatabaseConn.getData(strsql_withdraw, param_withdraw)


        Dim percent_bal As Double
        If dt_percent.Rows.Count > 0 Then
            If hdstatus_btnsave.Value = "save" Then
                percent_bal = get_loan_amt() - CDbl(dt_percent.Rows(0)("sum_PercentPayment").ToString)
            Else
                percent_bal = get_loan_amt() - CDbl(dt_percent.Rows(0)("sum_PercentPayment").ToString) + CDbl(hd_percent_pay.Value)
            End If


        Else
            percent_bal = get_loan_amt()
        End If


        If CDbl(txt_percent_pay.Text) > percent_bal Then
            Return "ไม่สามารถบันทึกเงินต้นที่ต้องชำระนี้ได้ เนื่องจากเงินต้นที่สามารถระบุได้ คือ " & String.Format("{0:#,##0.00}", percent_bal) & " บาท"
        Else
            Return ""
        End If
        Return str_return
    End Function
    Private Function get_loan_amt() As Double

        Dim dt_loan_amt As New DataTable

        Dim param_loan_amt As SqlParameter() = New SqlParameter(1) {}

        Dim strsql_loan_amt As [String] = "select " &
                                "isnull(LoanAMT,0) LoanAMT " &
                                "from THOR_AccInfo " &
                                "where AccountNo = @AccountNo "


        param_loan_amt(0) = New SqlParameter("@AccountNo", hdrow_acc.Value)

        dt_loan_amt = Utility.DatabaseConn.getData(strsql_loan_amt, param_loan_amt)


        Dim loan_amt As Double
        If dt_loan_amt.Rows.Count > 0 Then

            loan_amt = CDbl(dt_loan_amt(0)("LoanAMT").ToString)
        Else
            loan_amt = 0
        End If



        Return loan_amt
    End Function
    Private Function check_percent_amt_boolean() As Boolean
        Dim dt_percent As New DataTable

        Dim param_withdraw As SqlParameter() = New SqlParameter(1) {}

        Dim strsql_withdraw As [String] = "select " &
                                "AccountNo, " &
                                "isnull(sum(PercentPayment),0) sum_PercentPayment " &
                                "from THOR_PayPrincipleInfo " &
                                "where AccountNo = @AccountNo " &
                                "group by AccountNo "


        param_withdraw(0) = New SqlParameter("@AccountNo", hdrow_acc.Value)

        dt_percent = Utility.DatabaseConn.getData(strsql_withdraw, param_withdraw)


        Dim percent_bal As Double
        If dt_percent.Rows.Count > 0 Then
            If hdstatus_btnsave.Value = "save" Then
                percent_bal = get_loan_amt() - CDbl(dt_percent.Rows(0)("sum_PercentPayment").ToString)
            Else
                percent_bal = get_loan_amt() - CDbl(dt_percent.Rows(0)("sum_PercentPayment").ToString) + CDbl(hd_percent_pay.Value)
            End If


        Else
            percent_bal = get_loan_amt()
        End If


        If CDbl(txt_percent_pay.Text) > percent_bal Then
            Return True
        Else
            Return False
        End If


    End Function
    Private Sub condition_pay_money()

        '===================================ค่าใน วันที่ชำระเงินต้นครั้งแรก (งวดแรก)=======================
        If ddl_rorb_interest.SelectedValue = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน


            If ddl_pay_day.SelectedValue = "AD" Then 'จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ เป็นค่าระบุวันที่

                start_date = txt_pay_date.Text & "/" & CDate(txt_date_pay.Text).Date.Month & "/" & CInt(CDate(txt_date_pay.Text).Date.Year) + 543
                ' start_date = CDate(txt_date_pay.Text)


            ElseIf ddl_pay_day.SelectedValue = "EM" Then 'จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ เป็นค่าทุกวันสิ้นเดือน

                start_date = CStr(Date.DaysInMonth(CInt(CDate(txt_date_pay.Text).Date.Year), CInt(CDate(txt_date_pay.Text).Date.Month))) _
                & "/" & CDate(txt_date_pay.Text).Date.Month & "/" & CInt(CDate(txt_date_pay.Text).Date.Year) + 543

            Else 'จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ ไม่ระบุวัน

                ' start_date = CDate(txt_start_prom_date.Text).Date.Day & "/" & CDate(txt_start_prom_date.Text).Date.Month & "/" & CInt(CDate(txt_start_prom_date.Text).Date.Year) + 543
                start_date = CDate(txt_date_pay.Text)

            End If

        Else 'รอบจ่ายดอกเบี้ยเป็นวัน
            ' start_date = CDate(txt_start_date.Text)
            ' start_date = CDate(txt_first_payment.Text)
            'start_date = CDate(txt_start_prom_date.Text)
            start_date = CDate(txt_date_pay.Text)
        End If

        first_pay_money()
        '===================================
    End Sub
    Private Sub first_pay_money()
        Dim pay_money, pay_money_business, pay_money_modified As String

        'ddl_first_pay_money.Items.Clear()


        dt_pay_money.Columns.Add(New DataColumn("i", GetType(String)))
        dt_pay_money.Columns.Add(New DataColumn("not_business_day", GetType(String)))
        dt_pay_money.Columns.Add(New DataColumn("business_day_not_modi", GetType(String)))
        dt_pay_money.Columns.Add(New DataColumn("business_day_modi", GetType(String)))
        Dim for_loop As Integer

        If ddl_rorb_interest.SelectedValue = "M" Then
            for_loop = Math.Ceiling((((CDate(txt_end_prom_date.Text).Year - CDate(start_date).Year) * 12) + CDate(txt_end_prom_date.Text).Month - CDate(start_date).Month) / CInt(txt_rorb_pay.Text))

        Else
            for_loop = Math.Ceiling(CDbl(DateDiff(DateInterval.Day, CDate(start_date), CDate(txt_end_prom_date.Text))) / CInt(txt_rorb_pay.Text))


        End If

        For i As Integer = CInt(txt_rorb_pay.Text) To CInt(txt_rorb_pay.Text) * for_loop Step CInt(txt_rorb_pay.Text)

            If ddl_rorb_interest.SelectedValue = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน

                pay_money = CDate(start_date).AddMonths(CInt(i))

                If Utility.clscheckDatetime.ConvertDateDBTh(CDate(pay_money)) > Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_end_prom_date.Text)) Then
                    pay_money = txt_end_prom_date.Text
                Else
                    If CInt(CDate(pay_money).Date.Day) < 31 And ddl_pay_day.SelectedValue <> "EM" Then 'ถ้าจ่ายเงินต้นระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31


                        pay_money = CDate(pay_money).Date.Day _
                            & "/" & CDate(pay_money).Date.Month & "/" & CInt(CDate(pay_money).Date.Year) + 543

                    Else 'ถ้าจ่ายเงินต้นทุกวันสิ้นเดือน หรือวันเท่ากับ 31
                        pay_money = CStr(Date.DaysInMonth(CInt(CDate(pay_money).Date.Year), CInt(CDate(pay_money).Date.Month))) _
                        & "/" & CDate(pay_money).Date.Month & "/" & CInt(CDate(pay_money).Date.Year) + 543


                    End If
                End If



                If check_holiday(CDate(pay_money)) Then 'เช็ควันหยุด
                    pay_money_business = CalculateBusinessDays_first_pay_money(CDate(pay_money), 1)
                Else
                    pay_money_business = pay_money
                End If


                If CDate(pay_money).Date.Month = CDate(pay_money_business).Date.Month Then 'ตรวจสอบว่า business day เลยเดือนหรือไม่
                    pay_money_modified = pay_money_business
                Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                    pay_money_modified = CalculateBusinessDays_modified_following(pay_money_business, 1)
                End If


            Else 'รอบจ่ายดอกเบี้ยเป็นวัน
                If i <= CInt(txt_rorb_pay.Text) Then
                    'firstdate_pay_money = CDate(start_date).AddDays(CInt(i))
                    pay_money = CDate(start_date).AddDays(CInt(txt_rorb_pay.Text))
                Else
                    If dt_pay_money.Rows.Count > 0 Then
                        For a As Integer = 0 To dt_pay_money.Rows.Count - 1
                            pay_money = CalculateBusinessDays_next_for_First_pay_money_day(CDate(dt_pay_money.Rows(a)("not_business_day").ToString), CInt(txt_rorb_pay.Text))

                        Next

                    End If

                End If

                If check_holiday(CDate(pay_money)) Then
                    pay_money_business = CalculateBusinessDays_next_for_First_pay_money_day_business(CDate(pay_money), 1)
                Else
                    pay_money_business = pay_money
                End If

                pay_money_modified = pay_money_business
            End If




            dt_pay_money.Rows.Add(i,
                pay_money,
                            pay_money_business,
                            pay_money_modified
    )


        Next


        'If dt.Rows.Count > 0 Then
        '    For i As Integer = 0 To dt.Rows.Count - 1
        '        ddl_first_pay_money.Items.Add(New ListItem(dt.Rows(i)("business_day_modi").ToString, Utility.clscheckDatetime.ConvertDateDBTh(CDate(dt.Rows(i)("business_day_modi").ToString))))
        '    Next

        'End If




    End Sub
    Public Function CalculateBusinessDays_next_for_First_pay_money_day_business(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String


        StartDate = StartDate.AddDays(NumberOfBusinessDays)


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
    Public Function CalculateBusinessDays_next_for_First_pay_money_day(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String



        StartDate = StartDate.AddDays(NumberOfBusinessDays)

        If Utility.clscheckDatetime.ConvertDateDBTh(StartDate) > Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_end_prom_date.Text)) Then
            StartDate = CDate(txt_end_prom_date.Text)

        End If
        'While check_holiday(StartDate)


        '    StartDate = StartDate.AddDays(1)

        '    If StartDate.DayOfWeek = DayOfWeek.Saturday Or StartDate.DayOfWeek =
        'DayOfWeek.Sunday Then
        '        NumberOfBusinessDays -= 1
        '    End If

        '    For index = 1 To NumberOfBusinessDays
        '        Select Case StartDate.DayOfWeek
        '            Case DayOfWeek.Sunday
        '                StartDate = StartDate.AddDays(1)

        '            Case DayOfWeek.Saturday
        '                StartDate = StartDate.AddDays(2)

        '        End Select

        '    Next

        '    If StartDate.DayOfWeek = DayOfWeek.Saturday Then
        '        StartDate = StartDate.AddDays(2)
        '    ElseIf StartDate.DayOfWeek = DayOfWeek.Sunday Then
        '        StartDate = StartDate.AddDays(1)
        '    End If



        'End While







        Return StartDate

    End Function
    Public Function CalculateBusinessDays_first_pay_money(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String
        Dim startDate_old As Date = start_date

        If ddl_way_holiday.SelectedValue = "1" Then 'modified following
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

        End If





        Return StartDate

    End Function
    Private Sub btnsave()
        Dim ok As String = checkBeforeSave()
        If ok <> "" Then 'ตรวจสอบช่องว่าง
            ErrorMessage_error(Me, "", ok, "", "error")
            Exit Sub
        End If

        If check_percent_amt_boolean() Then 'ตรวจสอบว่าเปอร์เซ็นต์ชำระเงินต้นคงเหลือพอหรือไม่
            ErrorMessage_error(Me, "", check_percent_amt(), "", "error")
            Exit Sub
        End If


        Dim loginfo As New clsLog
        Try



            loginfo = getLog()




            Dim paymentdate As String = CalculateBusinessDays(CDate(txt_date_pay.Text), 1)

            If txt_pay_no.Text = "1" And hd_date_pay.Value <> Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_pay.Text)) Then
                hdstatus_btnsave.Value = "save"
            End If

            If hdstatus_btnsave.Value = "save" Then
                loginfo.Log_LogCondition = getCurrent()
                loginfo.Log_LogAction = "Insert"


                If txt_pay_no.Text <> "1" Then
                    If check_dup_pay_money() Then
                        ErrorMessage_error(Me, "", "วันที่นี้เคยมีการบันทึกชำระเงินต้นแล้ว", "", "error")
                        Exit Sub
                    End If
                    If check_dup_pay_no_money() Then
                        ErrorMessage_error(Me, "", "งวดชำระเงินต้นนี้เคยมีการบันทึกแล้ว", "", "error")
                        Exit Sub
                    End If
                End If

                '============== delete THOR_PayPrincipleInfo=============

                If txt_pay_no.Text = "1" And hd_date_pay.Value <> Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_pay.Text)) Then
                    Dim paramwhere2 As SqlParameter() = New SqlParameter(1) {}
                    paramwhere2(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
                    Utility.DatabaseConn.deleteData("THOR_PayPrincipleInfo", paramwhere2)
                End If



                '===============================================================

                '============== Insert THOR_PayPrincipleInfo=============
                Dim paraminsert As SqlParameter() = New SqlParameter(7) {}
                paraminsert(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
                paraminsert(1) = New SqlParameter("@PayNo", CInt(txt_pay_no.Text))
                paraminsert(2) = New SqlParameter("@PayContractDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_pay.Text)))
                paraminsert(3) = New SqlParameter("@PercentPayment", CDbl(txt_percent_pay.Text))
                paraminsert(4) = New SqlParameter("@PaymentDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(paymentdate)))
                paraminsert(5) = New SqlParameter("@UserInsert", oUser.LoginName)
                paraminsert(6) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))

                Utility.DatabaseConn.insertData("THOR_PayPrincipleInfo", paraminsert)

                '=========================================================






                '===============================================================


                Dim url As String = "../uctr/add_pay_money.aspx?p=" + Request.QueryString("p") + "&m=" + Request.QueryString("m")
                ErrorMessage(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว", "", "success", url)

            ElseIf hdstatus_btnsave.Value = "edit" Then
                If check_dup_pay_money_edit() Then
                    ErrorMessage_error(Me, "", "วันที่นี้เคยมีการบันทึกชำระเงินต้นแล้ว", "", "error")
                    Exit Sub
                End If


                loginfo.Log_LogCondition = beforeupdate.Value + " | " + getCurrent()
                loginfo.Log_LogAction = "Update"


                '================ Update THOR_PayPrincipleInfo =====================

                Dim paramupdate As SqlParameter() = New SqlParameter(5) {}

                paramupdate(0) = New SqlParameter("@PayContractDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_pay.Text)))
                paramupdate(1) = New SqlParameter("@PercentPayment", CDbl(txt_percent_pay.Text))
                paramupdate(2) = New SqlParameter("@PaymentDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(paymentdate)))
                paramupdate(3) = New SqlParameter("@UserUpdate", oUser.LoginName)
                paramupdate(4) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))



                Dim paramwhere1 As SqlParameter() = New SqlParameter(2) {}
                paramwhere1(0) = New SqlParameter("@AccountNo1", txt_acc_no.Text)
                paramwhere1(1) = New SqlParameter("@PayNo1", hdrow_id.Value)
                Utility.DatabaseConn.updateData("THOR_PayPrincipleInfo", paramupdate, " where AccountNo = @AccountNo1 and PayNo=@PayNo1 ", paramwhere1)
                '=============================================================

                'lblerror.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว "
                'Response.Redirect("~/uctr/Customer_Loan.aspx?p=ee")

                Dim url As String = "../uctr/add_pay_money.aspx?p=" + Request.QueryString("p") + "&m=" + Request.QueryString("m")
                ErrorMessage(Me, "", "แก้ไขข้อมูลเรียบร้อยแล้ว", "", "success", url)


            End If

            If txt_pay_no.Text = "1" And hd_date_pay.Value <> Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_pay.Text)) Then
                condition_pay_money() 'gen วันที่ชำระเงินต้น


                '============== insert THOR_PayPrincipleInfo=============

                Dim paraminsert_prin As SqlParameter() = New SqlParameter(6) {}

                For i As Integer = 0 To dt_pay_money.Rows.Count - 1
                    paraminsert_prin(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
                    paraminsert_prin(1) = New SqlParameter("@PayNo", CInt(get_max_pay_no()) + 1)
                    paraminsert_prin(2) = New SqlParameter("@PayContractDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(dt_pay_money.Rows(i)("not_business_day").ToString)))
                    paraminsert_prin(3) = New SqlParameter("@PaymentDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(dt_pay_money.Rows(i)("business_day_modi").ToString)))
                    paraminsert_prin(4) = New SqlParameter("@UserInsert", oUser.LoginName)
                    paraminsert_prin(5) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))


                    Utility.DatabaseConn.insertData("THOR_PayPrincipleInfo", paraminsert_prin)
                Next
            End If



            loginfo.insertData()
            cls_save()



        Catch ex As Exception
            lblerror.Text = ex.Message
            dmsg.Visible = True
            ' loginfo.insertData()


        End Try
    End Sub
    Public Function get_max_pay_no() As String
        Dim max_pay_no As String = ""
        Dim dt As New Data.DataTable

        Dim strsql As [String] = "select isnull(max(PayNo),0) as max_id from THOR_PayPrincipleInfo where AccountNo=@AccountNo "

        Dim param As SqlParameter() = New SqlParameter(1) {}
        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
        dt = Utility.DatabaseConn.getData(strsql, param)
        max_pay_no = dt.Rows(0)("max_id").ToString
        Return max_pay_no
    End Function

    Protected Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        btnsave()

    End Sub

    Protected Sub txt_percent_pay_TextChanged(sender As Object, e As EventArgs) Handles txt_percent_pay.TextChanged
        Try
            txt_percent_pay.Text = String.Format("{0:#,##0.00}", CDbl(txt_percent_pay.Text))

        Catch ex As Exception
            txt_percent_pay.Text = ""

        End Try
    End Sub

    'Protected Sub dgv_prinpay_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgv_prinpay.PageIndexChanging

    '    Me.dgv_prinpay.PageIndex = e.NewPageIndex
    '    bind_dgv_prinpay()
    '    'dgv_berk.DataSource = DirectCast(ViewState("dt_berk"), DataTable)
    '    'dgv_berk.DataBind()

    'End Sub

    Protected Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        dgv_prinpay.PageIndex = 0
        ' hdstatus_btnsave.Value = "save"
        hdrow_index_dgv.Value = ""
        hdrow_acc.Value = Session("row_id_acc")
        hdrow_cif.Value = Session("row_id_cif")

        If hdstatus_btnsave.Value = "save" Then
            txt_date_pay.Text = ""
            txt_percent_pay.Text = ""
        Else
            edit_prin_pay()

        End If

        'dgv_berk.DataSource = dt_berk
        'dgv_berk.DataBind()
    End Sub


    Public Function max_id() As String
        Dim max_no_cus As String = ""
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select isnull(max(PayNo),0) as max_id from THOR_PayPrincipleInfo where AccountNo = @AccountNo "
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
            .Log_LogTable = "THOR_PayPrincipleInfo"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลการชำระเงินต้น"



        End With
        Return loginfo
    End Function
    Private Function getCurrent() As String
        Dim txt_log As [String] = ""


        txt_log = " บันทึกข้อมูลการชำระเงินต้นของเลขที่บัญชี : " + txt_acc_no.Text
        txt_log += " งวดที่ชำระเงินต้น : " + txt_pay_no.Text
        txt_log += " วันที่ชำระเงินต้นตามสัญญา : " + txt_date_pay.Text
        txt_log += " เปอร์เซ็นต์ที่ชำระเงินต้น : " + txt_percent_pay.Text + "%"




        Return txt_log
    End Function
    Private Function getCurrent_save_all() As String
        Dim txt_log As [String] = ""


        txt_log = " บันทึกข้อมูลการชำระเงินต้นของเลขที่บัญชี : " + txt_acc_no.Text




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
    Protected Sub txt_date_pay_TextChanged(sender As Object, e As EventArgs) Handles txt_date_pay.TextChanged

        Try

            If CDate(txt_date_pay.Text) < Date.Now.Date Then
                ErrorMessage_error(Me, "", "วันที่ชำระเงินต้น ต้องมากกว่าหรือเท่ากับวันที่ปัจจุบันเท่านั้น", "", "error")
                txt_date_pay.Text = ""
                Exit Sub
            End If

            If txt_pay_no.Text <> "1" And ddl_way_holiday.SelectedValue.ToString <> "3" Then
                If check_holiday(CDate(txt_date_pay.Text)) Then 'ตรวจสอบวันหยุด
                    ErrorMessage_error(Me, "", "วันที่ชำระเงินต้น ต้องเป็นวันทำการเท่านั้น", "", "error")
                    'txt_date_berk.Text = CalculateBusinessDays_next_start_date(CDate(txt_date_berk.Text), 1)
                    txt_date_pay.Text = ""
                    Exit Sub
                End If

                If check_dup_pay_money() Then 'ตรวจสอบว่าเคยบันทึกวันที่นี้หรือยัง
                    ErrorMessage_error(Me, "", "วันที่นี้เคยมีการบันทึกชำระเงินต้นแล้ว", "", "error")
                    txt_date_pay.Text = ""
                    Exit Sub
                End If

                If oUser.USRGroup = "M" Then
                    If check_date_payno_money().ToString.Trim <> "" Then 'ตรวจสอบว่างวดที่บันทึกมีค่าวันที่มากกว่าหรือน้อยกว่างวดก่อนหน้าหรืองวดถัดไปหรือไม่
                        ErrorMessage_error(Me, "", check_date_payno_money(), "", "error")
                        txt_date_pay.Text = ""
                        Exit Sub


                    End If
                End If


            End If




            If txt_pay_no.Text = "1" Then 'ตรวจสอบว่าวันที่ชำระเงินต้นงวดแรก มากกว่าวันที่เบิกเงินต้น
                If check_first_prinpay_more_withdraw() Then
                    ErrorMessage_error(Me, "", "วันที่ชำระเงินต้นงวดแรก ต้องมีค่ามากกว่าวันที่เบิกเงินต้นงวดแรก", "", "error")
                    txt_date_pay.Text = ""
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            txt_date_pay.Text = ""
        End Try





    End Sub
    Public Function check_first_prinpay_more_withdraw() As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}


        Dim strsql As [String] = "select  " &
                                    "max(WithdrawDate) WithdrawDate  " &
                                    "from THOR_WithdrawPrincipalInfo " &
                                    "where LTRIM(RTRIM(AccountNo)) = @AccountNo "
        '"and WithdrawNo < '1' "



        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text.Trim)


        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            If IsDBNull(dt.Rows(0)("WithdrawDate").ToString) Or dt.Rows(0)("WithdrawDate").ToString.Trim = "" Then
                Return False
            Else
                If CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_pay.Text))) <
                              CInt(dt.Rows(0)("WithdrawDate").ToString) Then
                    Return True
                Else
                    Return False
                End If
            End If

        Else
            Return False
        End If
    End Function

    Public Function check_date_payno_money() As String
        Dim dt_pre, dt_next As New Data.DataTable
        Dim param_pre As SqlParameter() = New SqlParameter(1) {}


        Dim strsql_pre As [String] = "select  " &
                                    "PayContractDate  " &
                                    "from THOR_PayPrincipleInfo " &
                                    "where LTRIM(RTRIM(AccountNo)) = @AccountNo " &
                                    "and PayNo < @PayNo "



        param_pre(0) = New SqlParameter("@AccountNo", txt_acc_no.Text.Trim)
        param_pre(1) = New SqlParameter("@PayNo", txt_pay_no.Text)

        dt_pre = Utility.DatabaseConn.getData(strsql_pre, param_pre)


        Dim param_next As SqlParameter() = New SqlParameter(1) {}


        Dim strsql_next As [String] = "select  " &
                                    "PayContractDate  " &
                                    "from THOR_PayPrincipleInfo " &
                                    "where LTRIM(RTRIM(AccountNo)) = @AccountNo " &
                                    "and PayNo > @PayNo "


        param_next(0) = New SqlParameter("@AccountNo", txt_acc_no.Text.Trim)
        param_next(1) = New SqlParameter("@PayNo", txt_pay_no.Text)

        dt_next = Utility.DatabaseConn.getData(strsql_next, param_next)

        Dim check_pre As Integer = 0
        Dim check_next As Integer = 0


        If dt_pre.Rows.Count > 0 Then
            For i As Integer = 0 To dt_pre.Rows.Count - 1
                If CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_pay.Text))) <
                        CInt(dt_pre.Rows(i)("PayContractDate").ToString) Then
                    check_pre = 1
                    Exit For
                End If

            Next
        End If


        If dt_next.Rows.Count > 0 Then
            For i As Integer = 0 To dt_next.Rows.Count - 1
                If CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_pay.Text))) >
                        CInt(dt_next.Rows(i)("PayContractDate").ToString) Then
                    check_next = 1
                    Exit For
                End If

            Next
        End If

        Dim str_return As String

        If check_pre = 1 Then

            str_return = "วันที่ชำระเงินต้นงวดที่ระบุ มีวันที่น้อยกว่าวันที่ของงวดก่อนหน้า"

        Else
            str_return = ""
        End If

        If check_next = 1 Then

            str_return += "วันที่ชำระเงินต้นงวดที่ระบุ มีวันที่มากกว่าวันที่ของงวดถัดไป"
        Else
            str_return += ""
        End If

        Return str_return

    End Function

    Public Function check_dup_pay_no_money() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}


        Dim strsql As [String] = "select isnull(PayNo,'') PayNo from THOR_PayPrincipleInfo where PayNo=@PayNo and AccountNo=@AccountNo "



        param(0) = New SqlParameter("@PayNo", txt_pay_no.Text)
        param(1) = New SqlParameter("@AccountNo", txt_acc_no.Text)

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function
    Public Function check_dup_pay_money() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}


        Dim strsql As [String] = "select isnull(PayContractDate,'') PayContractDate from THOR_PayPrincipleInfo where PayContractDate=@PayContractDate and AccountNo=@AccountNo "



        param(0) = New SqlParameter("@PayContractDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_pay.Text)))
        param(1) = New SqlParameter("@AccountNo", txt_acc_no.Text)

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function
    Public Function check_dup_pay_money_edit() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(3) {}


        Dim strsql As [String] = "select isnull(PayContractDate,'') PayContractDate from THOR_PayPrincipleInfo where (PayContractDate=@PayContractDate and AccountNo=@AccountNo) and (PayContractDate!=@PayContractDate1 and AccountNo=@AccountNo) "



        param(0) = New SqlParameter("@PayContractDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_date_pay.Text)))
        param(1) = New SqlParameter("@AccountNo", txt_acc_no.Text)
        param(2) = New SqlParameter("@PayContractDate1", hd_date_pay.Value)

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function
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
    <WebMethod()>
    Public Shared Function deletepay(id As String) As String

        If check_PaymentDate_over(id) Then
            Return "faild"
        Else
            Dim loginfo As New clsLog



            loginfo = getLog()

            Dim txt_log As [String] = ""





            loginfo.Log_LogCondition = getDel_log_pay(id)
            loginfo.Log_LogAction = "Delete"



            Try
                Dim paramwhere1 As SqlParameter() = New SqlParameter(2) {}
                paramwhere1(0) = New SqlParameter("@PayNo", id)
                paramwhere1(1) = New SqlParameter("@AccountNo", HttpContext.Current.Session("row_id_acc"))
                Utility.DatabaseConn.deleteData("THOR_PayPrincipleInfo", paramwhere1)


                loginfo.insertData()
                Return "success"

            Catch ex As Exception



            End Try
        End If





    End Function
    Public Shared Function getDel_log_pay(id As String) As String
        Dim strsql As [String] = "select " &
                                "isnull(PayNo,0) PayNo,  " &
                                "case when  PayContractDate is null   " &
                                "then ''  " &
                                "else right(isnull(PayContractDate,''),2)+'/'+SUBSTRING(isnull(PayContractDate,''),5,2)+'/'+LEFT(isnull(PayContractDate,''),4) end as PayContractDate, " &
                                "ISNULL(PercentPayment,0) PercentPayment " &
                                "from THOR_PayPrincipleInfo where AccountNo=@AccountNo and PayNo=@PayNo "






        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        param(0) = New SqlParameter("@AccountNo", HttpContext.Current.Session("row_id_acc"))
        param(1) = New SqlParameter("@PayNo", id)

        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Try
            txt_log = "ลบรายการชำระเงินต้นของบัญชี : " + HttpContext.Current.Session("row_id_acc")
            txt_log += " งวดที่ชำระเงินต้น : " + dt.Rows(0)("PayNo").ToString
            txt_log += " วันที่ชำระเงินต้นตามสัญญา : " + dt.Rows(0)("PayContractDate").ToString
            txt_log += " เปอร์เซ็นต์ชำระเงินต้น : " + String.Format("{0:#,##0.00}", CDbl(dt.Rows(0)("PercentPayment").ToString))




        Catch ex As Exception
            'lblError.Text = ex.Message
            'dmsg.Visible = True
        End Try




        Return txt_log
    End Function

    Protected Sub btn_save_pay_mn_all_Click(sender As Object, e As EventArgs) Handles btn_save_pay_mn_all.Click
        Dim dt As DataTable = New DataTable()
        Dim paramupdate As SqlParameter() = New SqlParameter(3) {}
        Dim paramwhere1 As SqlParameter() = New SqlParameter(2) {}
        Dim sum_pay_prin As Double = 0
        Dim pay_prin As Double = 0
        Dim loginfo As New clsLog
        loginfo = getLog()
        loginfo.Log_LogCondition = getCurrent_save_all()
        loginfo.Log_LogAction = "Update"

        For Each gvr As GridViewRow In dgv_prinpay.Rows


            Dim prin_money As TextBox = CType(gvr.FindControl("txtPercentPayment"), TextBox)
            sum_pay_prin += CDbl(prin_money.Text)

            If sum_pay_prin > CDbl(txt_money.Text) Then
                ErrorMessage_error(Me, "", "เงินต้นที่ต้องชำระทั้งหมดรวมกัน มีค่ามากกว่าวงเงินที่ขอกู้", "", "error")
                bind_dgv_prinpay()
                Exit Sub
            End If
        Next

        For i As Integer = 0 To dgv_prinpay.Rows.Count - 1

            Dim pay_no As Label = CType(dgv_prinpay.Rows(i).FindControl("lbl_pay_no"), Label)

            Dim chk_fix_money As CheckBox = dgv_prinpay.Rows(0).FindControl("chk_fix_money")

            Dim prin_money As TextBox

            If chk_fix_money.Checked Then
                prin_money = CType(dgv_prinpay.Rows(0).FindControl("txtPercentPayment"), TextBox)
                If dgv_prinpay.Rows.Count = 1 Then
                    sum_pay_prin = CDbl(prin_money.Text)
                ElseIf dgv_prinpay.Rows.Count > 1 Then
                    sum_pay_prin = CDbl(prin_money.Text) * CInt(dgv_prinpay.Rows.Count - 1)
                Else
                    sum_pay_prin = 0
                End If


                If i = dgv_prinpay.Rows.Count - 1 Then
                    ' If sum_pay_prin + CDbl(prin_money.Text) > CDbl(txt_money.Text) Then
                    prin_money.Text = CDbl(txt_money.Text) - sum_pay_prin
                    'Else

                    'End If
                End If
            Else
                prin_money = CType(dgv_prinpay.Rows(i).FindControl("txtPercentPayment"), TextBox)
                sum_pay_prin += CDbl(prin_money.Text)
            End If


            If CDbl(prin_money.Text) < 0 Then
                prin_money.Text = 0
            End If



            'If sum_pay_prin > CDbl(txt_money.Text) Then
            '    ErrorMessage_error(Me, "", "เงินต้นที่ต้องชำระทั้งหมดรวมกัน มีค่ามากกว่าวงเงินที่ขอกู้", "", "error")
            '    Exit Sub
            'End If




            paramupdate(0) = New SqlParameter("@PercentPayment", CDbl(prin_money.Text.Replace(",", "")))
            paramupdate(1) = New SqlParameter("@UserUpdate", oUser.LoginName)
            paramupdate(2) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))



            paramwhere1(0) = New SqlParameter("@AccountNo1", txt_acc_no.Text)
            paramwhere1(1) = New SqlParameter("@PayNo1", pay_no.Text)
            Utility.DatabaseConn.updateData("THOR_PayPrincipleInfo", paramupdate, " where AccountNo = @AccountNo1 and PayNo=@PayNo1 ", paramwhere1)

        Next


        loginfo.insertData()
        bind_dgv_prinpay()

        Dim url As String = "../uctr/add_pay_money.aspx?p=" + Request.QueryString("p") + "&m=" + Request.QueryString("m")
        ErrorMessage(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว", "", "success", url)
    End Sub
End Class
