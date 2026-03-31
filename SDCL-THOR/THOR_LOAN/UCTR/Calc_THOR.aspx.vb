
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms
Imports DocumentFormat.OpenXml.Drawing.Charts
Imports DocumentFormat.OpenXml.Spreadsheet
Imports OfficeOpenXml
Imports OfficeOpenXml.Style
Imports Utility

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Dim dt_Result_Daily_Accrued As New System.Data.DataTable
    Dim dt_Result_CBS As New System.Data.DataTable
    Dim dt_date_withdraw As New System.Data.DataTable
    Dim dt_date_prinpay As New System.Data.DataTable
    Private Sub cls_screen()
        ' initddl_pay_day()

        txt_cif.Text = ""
        txt_acc_no.Text = ""
        txt_acc_name.Text = ""
        txt_start_prom_date.Text = ""
        txt_end_prom_date.Text = ""
        txt_start_date.Text = ""
        ddl_type_loan.ClearSelection()
        ddl_subtype_loan.ClearSelection()
        ddl_market_code.ClearSelection()
        txt_money.Text = ""
        ddl_pay_day.ClearSelection()
        txt_pay_date.Text = ""
        txt_shift.Text = ""
        txt_spread.Text = ""
        txt_rorb_interest.Text = ""
        ddl_rorb_interest.SelectedValue = "M"
        txt_first_payment.Text = ""
        txt_rorb_pay.Text = ""
        ddl_rorb_pay.SelectedValue = "M"
        ddl_sent_cbs.SelectedValue = "0"
        ddl_acc_status.SelectedValue = "A"
        txt_close_date.Text = ""
        Dim dt As New System.Data.DataTable
        dgv_berk.DataSource = dt
        dgv_berk.DataBind()
        dgv_prinpay.DataSource = dt
        dgv_prinpay.DataBind()
        lblrow_withdraw.Text = "จำนวน 0 รายการ"
        lblrow_prinpay.Text = "จำนวน 0 รายการ"
    End Sub
    Public Sub ErrorMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,}).then(function() {window.location = '" + url + "';});", True)

    End Sub
    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub
    Private Sub initddl_pay_day()
        ddl_pay_day.Items.Clear()
        ddl_pay_day.Items.Add(New ListItem("ไม่ระบุ", ""))
        ddl_pay_day.Items.Add(New ListItem("ระบุวันที่", "AD"))
        ddl_pay_day.Items.Add(New ListItem("ทุกสิ้นเดือน", "EM"))
    End Sub
    Private Sub initDDL_THOR_ComputeMethod()
        Dim sqlstr As String = ""
        Dim dt As System.Data.DataTable = Nothing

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
        Dim dt As System.Data.DataTable = Nothing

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
        Dim dt As System.Data.DataTable = Nothing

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
        Dim dt1 As System.Data.DataTable = Nothing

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
        Dim dt1 As System.Data.DataTable = Nothing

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
        Dim dt1 As System.Data.DataTable = Nothing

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
        Dim dt1 As System.Data.DataTable = Nothing

        sqlstr1 = "select isnull(MarketCode,'') MarketCode, isnull(MarketCodeName,'') MarketCodeName from THOR_MarketCode where SubTypeCode=@SubTypeCode order by MarketCodeName"

        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@SubTypeCode", sub_stype_loan)


        dt1 = Utility.DatabaseConn.getData(sqlstr1, param)




        ddl_market_code.Items.Clear()
        '*** Default Value ***'
        ddl_market_code.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        For Each datar In dt1.Rows
            ddl_market_code.Items.Add(New ListItem(datar.Item("MarketCode").ToString() + "==>" + datar.Item("MarketCodeName").ToString(), datar.Item("MarketCode").ToString()))
        Next
    End Sub

    Protected Sub dgv_prinpay_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgv_prinpay.PageIndexChanging

        Me.dgv_prinpay.PageIndex = e.NewPageIndex
        bind_dgv_prinpay()

    End Sub

    Protected Sub dgv_berk_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgv_berk.PageIndexChanging

        Me.dgv_berk.PageIndex = e.NewPageIndex
        bind_dgv_berk()

    End Sub

    Protected Sub img_search_Click(sender As Object, e As ImageClickEventArgs) Handles img_search.Click
        If Trim(txt_search.Text) = "" Then

            ErrorMessage_error(Me, "", "กรุณาระบุเลขที่บัญชีสินเชื่อ", "", "error")

        Else


            If check_exist_data().Trim <> "" Then
                ErrorMessage_error(Me, "", check_exist_data, "", "error")
                cls_screen()
                Exit Sub
            End If
            cls_screen()
            data_acc_for_calc()
        End If
    End Sub
    Private Function check_exist_data() As String
        Dim rt_str As String
        Dim strsql As [String] = "select  " &
                                "ISNULL(a.AccountNo,'') AccountNo,  " &
                                "ISNULL(a.StartDate,'') StartDate,  " &
                                "ISNULL(a.AccStatus,'') AccStatus  " &
                                "from THOR_AccInfo a  " &
                                "where LTRIM(RTRIM(a.AccountNo)) = @AccountNo "





        Dim dt As New System.Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", txt_search.Text.Trim)


        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            If dt.Rows(0)("AccStatus").ToString = "C" Then
                rt_str = "บัญชีที่ท่านระบุ มีสถานะบัญชีเป็นปิดบัญชีแล้ว"
            ElseIf dt.Rows(0)("StartDate").ToString = "" Then
                rt_str = "บัญชีที่ท่านระบุ ยังไม่ได้ระบุวันที่เบิกเงินต้น"
            Else

                rt_str = ""
            End If


        Else
            rt_str = "ไม่พบเลขที่บัญชีที่ท่านระบุ"


        End If
        Return rt_str
    End Function
    Private Sub data_acc_for_calc()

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
                                "case when  a.FirstIntPayDate is null  " &
                                "then ''  " &
                                "else right(isnull(a.FirstIntPayDate,''),2)+'/'+SUBSTRING(isnull(a.FirstIntPayDate,''),5,2)+'/'+LEFT(isnull(a.FirstIntPayDate,''),4) end as FirstIntPayDate,  " &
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
                                "ISNULL(a.PrinPayCycleType,'') PrinPayCycleType,  " &
                                "ISNULL(a.SendCBSFlag,'') SendCBSFlag,  " &
                                "ISNULL(a.AccStatus,'') AccStatus,  " &
                                "case when  a.CloseAccDate is null  " &
                                "then ''  " &
                                "else right(isnull(a.CloseAccDate,''),2)+'/'+SUBSTRING(isnull(a.CloseAccDate,''),5,2)+'/'+LEFT(isnull(a.CloseAccDate,''),4) end as CloseAccDate  " &
                                "from THOR_AccInfo a  " &
                                "left join THOR_CIFInfo b  " &
                                "on a.CIF = b.CIF " &
                                "where LTRIM(RTRIM(a.AccountNo)) = @AccountNo "





        Dim dt As New System.Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", txt_search.Text.Trim)


        dt = Utility.DatabaseConn.getData(strsql, param)

        'Try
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

        txt_money.Text = String.Format("{0:#,##0.00000}", CDbl(dt.Rows(0)("LoanAMT").ToString))
        ddl_way_cal.SelectedValue = dt.Rows(0)("MethodCode").ToString
        txt_shift.Text = dt.Rows(0)("ShiftDate").ToString
        ddl_way_holiday.SelectedValue = dt.Rows(0)("ConventionCode").ToString
        txt_spread.Text = dt.Rows(0)("Spread").ToString
        ddl_rorb_interest.SelectedValue = dt.Rows(0)("IntPayCycleType").ToString
        txt_first_payment.Text = dt.Rows(0)("FirstIntPayDate").ToString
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

        ' txt_rorb_pay.Text = dt.Rows(0)("PrinPaymentCycle").ToString
        ddl_rorb_pay.SelectedValue = dt.Rows(0)("PrinPayCycleType").ToString
        ddl_sent_cbs.SelectedValue = dt.Rows(0)("SendCBSFlag").ToString
        ddl_acc_status.SelectedValue = dt.Rows(0)("AccStatus").ToString


        bind_dgv_berk()
        bind_dgv_prinpay()
        '  calc_date_pay_int()



    End Sub
    Private Sub calc_date_pay_int()


        Dim strsql As [String] = "select  " &
                                "ISNULL(StartContractDate,'') StartContractDate, " &
                                "ISNULL(EndContractDate,'') EndContractDate, " &
                                "ISNULL(StartDate,'') StartDate, " &
                                "ISNULL(MethodCode,'') MethodCode, " &
                                "ISNULL(ShiftDate,0) ShiftDate, " &
                                "ISNULL(ConventionCode,'') ConventionCode, " &
                                "ISNULL(LastPaymentDate,'') LastPaymentDate, " &
                                "ISNULL(LastPaymentDate_not_business,'') LastPaymentDate_not_business, " &
                                "case when  FirstIntPayDate is null  " &
                                "then ''  " &
                                "else right(isnull(FirstIntPayDate,''),2)+'/'+SUBSTRING(isnull(FirstIntPayDate,''),5,2)+'/'+LEFT(isnull(FirstIntPayDate,''),4) end as FirstIntPayDate,  " &
                                "ISNULL(IntPayCycleType,'') IntPayCycleType, " &
                                "ISNULL(IntPaymentCycle,'') IntPaymentCycle, " &
                                "ISNULL(PayDayCycleType,'') PayDayCycleType, " &
                                "ISNULL(PaymentDayCycle,'') PaymentDayCycle " &
                                "from THOR_AccInfo " &
                                "where LTRIM(RTRIM(AccountNo)) = @AccountNo "





        Dim dt As New System.Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", txt_search.Text.Trim)


        dt = Utility.DatabaseConn.getData(strsql, param)
        Dim start_date As String

        Dim pay_int, pay_int_business, pay_int_modified, pay_int_backword, pay_int_next_due As String
        Dim dt_date_pay_int As New System.Data.DataTable
        dt_date_pay_int.Columns.Add(New DataColumn("i", GetType(String)))
        dt_date_pay_int.Columns.Add(New DataColumn("not_business_day", GetType(String)))
        dt_date_pay_int.Columns.Add(New DataColumn("business_day_not_modi", GetType(String)))
        dt_date_pay_int.Columns.Add(New DataColumn("business_day_modi", GetType(String)))

        Dim dt_day_not_business_pay_int As New System.Data.DataTable
        dt_day_not_business_pay_int.Columns.Add(New DataColumn("i", GetType(String)))
        dt_day_not_business_pay_int.Columns.Add(New DataColumn("not_business_day", GetType(String)))



        If dt.Rows.Count > 0 Then
            If CInt(dt.Rows(0)("StartDate").ToString) > CInt(Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) Then
                Dim url As String = "../uctr/calc_thor.aspx"
                ErrorMessage(Me, "", "บัญชีนี้ยังไม่ถึงวันที่เริ่มต้นในการคำนวณ", "", "error", url)
                Exit Sub
            End If


            calc_startdate.Value = txt_startCalc_date.Text
            calc_end_date.Value = txt_endCalc_date.Text

            If ddl_way_holiday.SelectedValue <> "3" Then
                If check_holiday(CDate(calc_startdate.Value)) Then 'เช็ควันหยุด
                    calc_startdate.Value = CalculateBusinessDays_pay_int(CDate(calc_startdate.Value), 1)

                End If
            End If

            If ddl_way_holiday.SelectedValue <> "3" Then
                If check_holiday(CDate(calc_end_date.Value)) Then 'เช็ควันหยุด
                    pay_int_business = CalculateBusinessDays_pay_int(CDate(calc_end_date.Value), 1)
                Else
                    pay_int_business = calc_end_date.Value
                End If
            Else
                pay_int_business = calc_end_date.Value
            End If


            'ตรวจสอบว่า business day เลยเดือนหรือไม่
            If CDate(calc_end_date.Value).Date.Month = CDate(pay_int_business).Date.Month Or
            ddl_way_holiday.SelectedValue = "3" Or
            ddl_way_holiday.SelectedValue = "4" Or
            ddl_way_holiday.SelectedValue = "5" Then '3 ไม่ปรับวันหยุด 4 following 5 preceding
                pay_int_modified = pay_int_business
            Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                'pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
                If ddl_way_holiday.SelectedValue = "1" Then
                    pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
                ElseIf ddl_way_holiday.SelectedValue = "2" Then
                    pay_int_modified = CalculateBusinessDays_modified_preceding(pay_int_business, 1)
                End If
            End If


            calc_backword_date_start.Value = CalculateBusinessDaysFromInputDate_backword(calc_startdate.Value, CInt(dt.Rows(0)("ShiftDate").ToString))

            calc_backword_date_end.Value = CalculateBusinessDaysFromInputDate_backword(calc_end_date.Value, CInt(dt.Rows(0)("ShiftDate").ToString))

            dt_date_pay_int.Rows.Add("1",
                                            txt_endCalc_date.Text,
                                                        pay_int_business,
                                                        pay_int_modified)


            '============== หาวันที่เริ่มต้นคำนวณจ่ายดอกเบี้ยงวดล่าสุด ================

            'Dim for_loop As Integer
            'Dim date_with_backword_shift As Date = Date.Now.Date.AddDays(CInt(dt.Rows(0)("ShiftDate").ToString))

            'If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'จ่ายดอกเบี้ยเป็นรายเดือน
            '    for_loop = (((Date.Now.Date.Year - CDate(start_date).Year) * 12) + Date.Now.Date.Month - CDate(start_date).Month) / CInt(dt.Rows(0)("IntPaymentCycle").ToString)

            'Else

            '    for_loop = CDbl(DateDiff(DateInterval.Day, CDate(start_date), Date.Now.Date)) / CInt(dt.Rows(0)("IntPaymentCycle").ToString)


            'End If

            'If for_loop <= 0 Then

            '    pay_int = start_date

            '    If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน

            '        If CInt(CDate(pay_int).Date.Day) < 31 And dt.Rows(0)("PayDayCycleType").ToString <> "EM" Then 'ถ้าจ่ายดอกเบี้ยระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31

            '            If CInt(Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) >= CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(start_date).AddMonths(CInt(dt.Rows(0)("IntPaymentCycle").ToString)))) Then
            '                pay_int = dt.Rows(0)("PaymentDayCycle").ToString _
            '                            & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543
            '            Else
            '                pay_int = CDate(pay_int).Date.Day _
            '                            & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543

            '            End If



            '        Else 'ถ้าจ่ายดอกเบี้ยทุกวันสิ้นเดือน หรือวันเท่ากับ 31
            '            pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) _
            '                      & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543

            '            If CInt(Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) >= CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(pay_int).AddMonths(CInt(dt.Rows(0)("IntPaymentCycle").ToString)))) Then
            '                pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) _
            '                      & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543
            '            Else
            '                pay_int = CDate(start_date).Date.Day _
            '                            & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543

            '            End If

            '        End If


            '        Try
            '            pay_int = clscheckDatetime.ConvertDateToShow1(CDate(pay_int))
            '        Catch ex As Exception
            '            Dim dateString As String = pay_int
            '            Dim parts() As String = dateString.Split("/"c)
            '            pay_int = "1" & "/" & parts(1) & "/" & parts(2)
            '            If CInt(CDate(pay_int).Month) = 2 Then
            '                If IsLeapYear(CInt(CDate(pay_int).Year)) Then

            '                    pay_int = "29" & pay_int.Substring(1, 7)
            '                Else
            '                    pay_int = "28" & pay_int.Substring(1, 7)
            '                End If
            '            Else
            '                pay_int = "1" & pay_int.Substring(1, 7)
            '                pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) & pay_int.Substring(2, 7)

            '            End If



            '        End Try


            '        If check_holiday(CDate(pay_int)) Then 'เช็ควันหยุด
            '            pay_int_business = CalculateBusinessDays_pay_int(CDate(pay_int), 1)
            '        Else
            '            pay_int_business = pay_int
            '        End If

            '        'ตรวจสอบว่า business day เลยเดือนหรือไม่
            '        If CDate(pay_int).Date.Month = CDate(pay_int_business).Date.Month Or
            '            ddl_way_holiday.SelectedValue = "3" Or
            '            ddl_way_holiday.SelectedValue = "4" Or
            '            ddl_way_holiday.SelectedValue = "5" Then '3 ไม่ปรับวันหยุด 4 following 5 preceding
            '            pay_int_modified = pay_int_business
            '        Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
            '            If ddl_way_holiday.SelectedValue = "1" Then
            '                pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
            '            ElseIf ddl_way_holiday.SelectedValue = "2" Then
            '                pay_int_modified = CalculateBusinessDays_modified_preceding(pay_int_business, 1)
            '            End If

            '        End If




            '    Else 'รอบจ่ายดอกเบี้ยเป็นวัน



            '        pay_int = start_date




            '        If check_holiday(CDate(pay_int)) Then
            '            pay_int_business = CalculateBusinessDays_next_for_pay_int_day_business(CDate(pay_int), 1)
            '            'pay_int_business = CalculateBusinessDays_pay_int(CDate(pay_int), 1)
            '        Else
            '            pay_int_business = pay_int
            '        End If
            '        pay_int_modified = pay_int_business


            '    End If

            '    'ตรวจสอบว่างวดถัดไปมากกว่าวันที่ปัจจุบันหรือไม่
            '    If CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(pay_int))) <=
            '               CInt(Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) Then
            '        dt_date_pay_int.Rows.Add("1",
            '                                pay_int,
            '                                            pay_int_business,
            '                                            pay_int_modified)
            '    End If


            'Else
            '    For i As Integer = CInt(dt.Rows(0)("IntPaymentCycle").ToString) To CInt(dt.Rows(0)("IntPaymentCycle").ToString) * for_loop Step CInt(dt.Rows(0)("IntPaymentCycle").ToString)

            '        If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน

            '            pay_int = CDate(start_date).AddMonths(CInt(i))


            '            If CInt(CDate(pay_int).Date.Day) < 31 And ddl_pay_day.SelectedValue <> "EM" Then 'ถ้าจ่ายดอกเบี้ยระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31


            '                pay_int = dt.Rows(0)("PaymentDayCycle").ToString _
            '                                    & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543

            '            Else 'ถ้าจ่ายดอกเบี้ยทุกวันสิ้นเดือน หรือวันเท่ากับ 31
            '                pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) _
            '                                                  & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543

            '            End If

            '            Try
            '                pay_int = clscheckDatetime.ConvertDateToShow1(CDate(pay_int))
            '            Catch ex As Exception
            '                Dim dateString As String = pay_int
            '                Dim parts() As String = dateString.Split("/"c)
            '                pay_int = "1" & "/" & parts(1) & "/" & parts(2)
            '                If CInt(CDate(pay_int).Month) = 2 Then
            '                    If IsLeapYear(CInt(CDate(pay_int).Year)) Then

            '                        pay_int = "29" & pay_int.Substring(1, 7)
            '                    Else
            '                        pay_int = "28" & pay_int.Substring(1, 7)
            '                    End If
            '                Else
            '                    pay_int = "1" & pay_int.Substring(1, 7)
            '                    pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) & pay_int.Substring(2, 7)

            '                End If



            '            End Try

            '            If check_holiday(CDate(pay_int)) Then 'เช็ควันหยุด
            '                pay_int_business = CalculateBusinessDays_pay_int(CDate(pay_int), 1)
            '            Else
            '                pay_int_business = pay_int
            '            End If

            '            'ตรวจสอบว่า business day เลยเดือนหรือไม่
            '            If CDate(pay_int).Date.Month = CDate(pay_int_business).Date.Month Or
            '            ddl_way_holiday.SelectedValue = "3" Or
            '            ddl_way_holiday.SelectedValue = "4" Or
            '            ddl_way_holiday.SelectedValue = "5" Then '3 ไม่ปรับวันหยุด 4 following 5 preceding
            '                pay_int_modified = pay_int_business
            '            Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
            '                'pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
            '                If ddl_way_holiday.SelectedValue = "1" Then
            '                    pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
            '                ElseIf ddl_way_holiday.SelectedValue = "2" Then
            '                    pay_int_modified = CalculateBusinessDays_modified_preceding(pay_int_business, 1)
            '                End If
            '            End If

            '        Else 'รอบจ่ายดอกเบี้ยเป็นวัน

            '            If i <= CInt(dt.Rows(0)("IntPaymentCycle").ToString) Then



            '                If CInt(Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) < CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(dt.Rows(0)("FirstIntPayDate").ToString))) Then

            '                    pay_int = start_date
            '                Else
            '                    pay_int = dt.Rows(0)("FirstIntPayDate").ToString
            '                    'pay_int = CDate(start_date).AddDays(CInt(dt.Rows(0)("IntPaymentCycle").ToString))
            '                End If
            '            Else
            '                If dt_date_pay_int.Rows.Count > 0 Then
            '                    For a As Integer = 0 To dt_date_pay_int.Rows.Count - 1

            '                        pay_int = CalculateBusinessDays_next_for_pay_int_day(CDate(dt_date_pay_int.Rows(a)("not_business_day").ToString), CInt(dt.Rows(0)("IntPaymentCycle").ToString))

            '                    Next

            '                End If

            '            End If



            '            If check_holiday(CDate(pay_int)) Then
            '                pay_int_business = CalculateBusinessDays_next_for_pay_int_day_business(CDate(pay_int), 1)
            '                'pay_int_business = CalculateBusinessDays_pay_int(CDate(pay_int), 1)
            '            Else
            '                pay_int_business = pay_int
            '            End If
            '            pay_int_modified = pay_int_business
            '        End If


            '        'ตรวจสอบว่างวดถัดไปมากกว่าวันที่ปัจจุบันหรือไม่
            '        If CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(pay_int))) <=
            '         CInt(Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) Then

            '            dt_date_pay_int.Rows.Add(i,
            '                pay_int,
            '                            pay_int_business,
            '                            pay_int_modified
            '    )
            '        End If



            '    Next



            'End If


        End If

        'If dt_date_pay_int.Rows.Count <= 0 Then
        '    pay_int = CDate(pay_int).AddMonths(-CInt(dt.Rows(0)("IntPaymentCycle").ToString))

        '    If CInt(CDate(pay_int).Date.Day) < 31 And ddl_pay_day.SelectedValue <> "EM" Then 'ถ้าจ่ายดอกเบี้ยระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31


        '        pay_int = dt.Rows(0)("PaymentDayCycle").ToString _
        '                                        & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543

        '        Try
        '            pay_int = clscheckDatetime.ConvertDateToShow1(CDate(pay_int))
        '        Catch ex As Exception
        '            Dim dateString As String = pay_int
        '            Dim parts() As String = dateString.Split("/"c)
        '            pay_int = "1" & "/" & parts(1) & "/" & parts(2)
        '            If CInt(CDate(pay_int).Month) = 2 Then
        '                If IsLeapYear(CInt(CDate(pay_int).Year)) Then

        '                    pay_int = "29" & pay_int.Substring(1, 7)
        '                Else
        '                    pay_int = "28" & pay_int.Substring(1, 7)
        '                End If
        '            Else
        '                pay_int = "1" & pay_int.Substring(1, 7)
        '                pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) & pay_int.Substring(2, 7)

        '            End If



        '        End Try
        '    Else 'ถ้าจ่ายดอกเบี้ยทุกวันสิ้นเดือน หรือวันเท่ากับ 31
        '        pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) _
        '                                                          & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543


        '    End If


        'If ddl_way_holiday.SelectedValue <> "3" Then
        '    If check_holiday(CDate(pay_int)) Then
        '        ' pay_int_business = CalculateBusinessDays_next_for_pay_int_day_business(CDate(pay_int), 1)
        '        pay_int_business = CalculateBusinessDays_pay_int(CDate(pay_int), 1)
        '    Else
        '        pay_int_business = pay_int
        '    End If
        'End If



        ''ตรวจสอบว่า business day เลยเดือนหรือไม่
        'If CDate(pay_int).Date.Month = CDate(pay_int_business).Date.Month Or
        '    ddl_way_holiday.SelectedValue = "3" Or
        '    ddl_way_holiday.SelectedValue = "4" Or
        '    ddl_way_holiday.SelectedValue = "5" Then '3 ไม่ปรับวันหยุด 4 following 5 preceding 
        '    pay_int_modified = pay_int_business
        'Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
        '    'pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
        '    If ddl_way_holiday.SelectedValue = "1" Then
        '        pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
        '    ElseIf ddl_way_holiday.SelectedValue = "2" Then
        '        pay_int_modified = CalculateBusinessDays_modified_preceding(pay_int_business, 1)
        '    End If
        'End If
        'dt_date_pay_int.Rows.Add("1",
        '                            pay_int,
        '                                    pay_int_business,
        '                                    pay_int_modified
        '            )
        'End If

        'If dt_date_pay_int.Rows.Count <= 0 Then
        '    Dim url As String = "../uctr/calc_thor.aspx"
        '    ErrorMessage(Me, "", "บัญชีนี้ยังไม่ถึงวันที่เริ่มต้นในการคำนวณ", "", "error", url)
        'Else
        '    If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน
        '        calc_startdate.Value = dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - 1)("business_day_modi").ToString

        '    Else

        '        'calc_startdate.Value = CalculateBusinessDays_next_for_pay_int_day_business(start_date, 0)
        '        calc_startdate.Value = dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - 1)("business_day_modi").ToString

        '    End If

        '    If CInt(clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate.Value))) < CInt(dt.Rows(0)("StartDate").ToString) Then
        '        calc_startdate.Value = dt.Rows(0)("StartDate").ToString.Substring(6, 2) & "/" & dt.Rows(0)("StartDate").ToString.Substring(4, 2) & "/" & dt.Rows(0)("StartDate").ToString.Substring(0, 4)
        '    End If

        '    calc_backword_date_start.Value = CalculateBusinessDaysFromInputDate_backword(calc_startdate.Value, CInt(dt.Rows(0)("ShiftDate").ToString))
        '    'Dim calc_end_date_str As String
        '    If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน
        '        calc_end_date.Value = CalculateBusinessDays_next_due(dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - 1)("not_business_day").ToString _
        '                                                   , CInt(dt.Rows(0)("IntPaymentCycle").ToString) _
        '                                                   , dt.Rows(0)("IntPayCycleType").ToString _
        '                                                   , dt.Rows(0)("PayDayCycleType").ToString)

        '        If CInt(CDate(pay_int).Date.Day) < 31 And ddl_pay_day.SelectedValue <> "EM" Then 'ถ้าจ่ายดอกเบี้ยระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31

        '            calc_end_date.Value = dt.Rows(0)("PaymentDayCycle").ToString & "/" & CDate(calc_end_date.Value).Date.Month & "/" & CDate(calc_end_date.Value).Date.Year + 543
        '            Try
        '                calc_end_date.Value = clscheckDatetime.ConvertDateToShow1(CDate(calc_end_date.Value))
        '            Catch ex As Exception
        '                Dim dateString As String = calc_end_date.Value
        '                Dim parts() As String = dateString.Split("/"c)
        '                calc_end_date.Value = "1" & "/" & parts(1) & "/" & parts(2)

        '                If CInt(CDate(calc_end_date.Value).Month) = 2 Then
        '                    If IsLeapYear(CInt(CDate(calc_end_date.Value).Year)) Then

        '                        calc_end_date.Value = "29" & calc_end_date.Value.Substring(1, 7)
        '                    Else
        '                        calc_end_date.Value = "28" & calc_end_date.Value.Substring(1, 7)
        '                    End If
        '                Else
        '                    calc_end_date.Value = "1" & calc_end_date.Value.Substring(1, 7)
        '                    calc_end_date.Value = CStr(Date.DaysInMonth(CInt(CDate(calc_end_date.Value).Date.Year), CInt(CDate(calc_end_date.Value).Date.Month))) & calc_end_date.Value.Substring(2, 7)

        '                End If



        '            End Try

        '        Else 'ถ้าจ่ายดอกเบี้ยทุกวันสิ้นเดือน หรือวันเท่ากับ 31
        '            If CInt(dt.Rows(0)("ConventionCode").ToString) <> 4 And CInt(dt.Rows(0)("ConventionCode").ToString) <> 5 Then
        '                calc_end_date.Value = CStr(Date.DaysInMonth(CInt(CDate(calc_end_date.Value).Date.Year), CInt(CDate(calc_end_date.Value).Date.Month))) _
        '                           & "/" & CDate(calc_end_date.Value).Date.Month & "/" & CDate(calc_end_date.Value).Date.Year + 543
        '            End If



        '        End If


        '        If check_holiday(calc_end_date.Value) Then
        '            If CInt(dt.Rows(0)("ConventionCode").ToString) <> 4 And CInt(dt.Rows(0)("ConventionCode").ToString) <> 5 Then
        '                calc_end_date_business.Value = CalculateBusinessDays_next_due(dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - 1)("not_business_day").ToString _
        '                                                  , CInt(dt.Rows(0)("IntPaymentCycle").ToString) _
        '                                                  , dt.Rows(0)("IntPayCycleType").ToString _
        '                                                  , dt.Rows(0)("PayDayCycleType").ToString)
        '            Else
        '                calc_end_date_business.Value = CalculateBusinessDays_pay_int(calc_end_date.Value, 1)
        '            End If


        '        Else
        '            calc_end_date_business.Value = calc_end_date.Value
        '        End If
        '        calc_end_date = calc_end_date_business


        '        'ตรวจสอบว่า business day เลยเดือนหรือไม่
        '        If CDate(calc_end_date.Value).Date.Month = CDate(calc_end_date_business.Value).Date.Month Or
        '        ddl_way_holiday.SelectedValue = "3" Or
        '        ddl_way_holiday.SelectedValue = "4" Or
        '        ddl_way_holiday.SelectedValue = "5" Then '3 ไม่ปรับวันหยุด 4 following 5 preceding 
        '            calc_end_date.Value = calc_end_date_business.Value
        '        Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
        '            'calc_end_date.Value = CalculateBusinessDays_modified_following(CDate(calc_end_date_business.Value), 1)
        '            If ddl_way_holiday.SelectedValue = "1" Then
        '                calc_end_date.Value = CalculateBusinessDays_modified_following(CDate(calc_end_date_business.Value), 1)
        '            ElseIf ddl_way_holiday.SelectedValue = "2" Then
        '                calc_end_date.Value = CalculateBusinessDays_modified_preceding(CDate(calc_end_date_business.Value), 1)
        '            End If
        '        End If



        '        'calc_end_date_shift.Value = CalculateBusinessDays_next_for_pay_int_day_business(CDate(calc_end_date.Value), CInt(txt_shift.Text))
        '        calc_end_date_shift.Value = CalculateBusinessDaysFromInputDate_forward_shift(CDate(calc_end_date.Value), CInt(txt_shift.Text))

        '    Else

        '        If CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(dt.Rows(0)("FirstIntPayDate").ToString))) _
        '           < CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - 1)("not_business_day").ToString))) Then
        '            calc_end_date.Value = CalculateBusinessDays_next_due(dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - 1)("not_business_day").ToString _
        '                                                       , CInt(dt.Rows(0)("IntPaymentCycle").ToString) _
        '                                                       , dt.Rows(0)("IntPayCycleType").ToString _
        '                                                       , dt.Rows(0)("PayDayCycleType").ToString)
        '        Else
        '            calc_end_date.Value = CalculateBusinessDays_next_for_pay_int_day_business(dt.Rows(0)("FirstIntPayDate").ToString, 0)
        '        End If


        '        'calc_end_date_shift.Value = CalculateBusinessDays_next_for_pay_int_day_business(CDate(calc_end_date.Value), CInt(txt_shift.Text))
        '        calc_end_date_shift.Value = CalculateBusinessDaysFromInputDate_forward_shift(CDate(calc_end_date.Value), CInt(txt_shift.Text))
        '    End If
        '    calc_backword_date_end.Value = CalculateBusinessDaysFromInputDate_backword(calc_end_date.Value, CInt(dt.Rows(0)("ShiftDate").ToString))


        'End If

        'If dt.Rows(0)("FirstIntPayDate").ToString <> "" Then
        '    calc_backward_firstdate.Value = CalculateBusinessDaysFromInputDate_backword(dt.Rows(0)("FirstIntPayDate").ToString, CInt(dt.Rows(0)("ShiftDate").ToString))
        '    calc_business_firstdate.Value = CalculateBusinessDays_next_for_pay_int_day_business(dt.Rows(0)("FirstIntPayDate").ToString, 0)
        'Else
        '    calc_backward_firstdate.Value = ""
        '    calc_business_firstdate.Value = ""
        'End If

    End Sub

    Public Function CalculateBusinessDays_next_due(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer, ByVal IntPayCycleType As String, ByVal PayDayCycleType As String) As String
        Dim next_due_business, next_due_modified As Date

        If ddl_rorb_interest.SelectedValue = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน

            StartDate = StartDate.AddMonths(NumberOfBusinessDays)

            If CInt(StartDate.Date.Day) < 31 And PayDayCycleType <> "EM" Then 'ถ้าจ่ายเงินต้นระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31


                StartDate = StartDate.Date.Day _
                    & "/" & StartDate.Date.Month & "/" & CInt(StartDate.Date.Year) + 543

            Else 'ถ้าจ่ายเงินต้นทุกวันสิ้นเดือน หรือวันเท่ากับ 31
                StartDate = CStr(Date.DaysInMonth(CInt(StartDate.Date.Year), CInt(StartDate.Date.Month))) _
                & "/" & StartDate.Date.Month & "/" & CInt(StartDate.Date.Year) + 543


            End If

            If CInt(ddl_way_holiday.SelectedValue) <> 4 And CInt(ddl_way_holiday.SelectedValue) <> 5 Then
                If check_holiday(StartDate) Then 'เช็ควันหยุด
                    next_due_business = CalculateBusinessDays_pay_int(StartDate, 1)
                Else
                    next_due_business = StartDate
                End If
            Else
                next_due_business = StartDate
            End If


            'ตรวจสอบว่า business day เลยเดือนหรือไม่
            If StartDate.Date.Month = next_due_business.Date.Month Or
                ddl_way_holiday.SelectedValue = "3" Or
                ddl_way_holiday.SelectedValue = "4" Or
                ddl_way_holiday.SelectedValue = "5" Then '3 ไม่ปรับวันหยุด 4 following 5 preceding 
                next_due_modified = next_due_business
            Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                'next_due_modified = CalculateBusinessDays_modified_following(next_due_business, 1)
                If ddl_way_holiday.SelectedValue = "1" Then
                    next_due_modified = CalculateBusinessDays_modified_following(next_due_business, 1)
                ElseIf ddl_way_holiday.SelectedValue = "2" Then
                    next_due_modified = CalculateBusinessDays_modified_preceding(next_due_business, 1)
                End If
            End If


        Else 'รอบจ่ายดอกเบี้ยเป็นวัน



            StartDate = CalculateBusinessDays_next_for_pay_int_day(StartDate, NumberOfBusinessDays)


            If check_holiday(CDate(StartDate)) Then
                next_due_business = CalculateBusinessDays_next_for_pay_int_day_business(CDate(StartDate), 1)
                ' next_due_business = CalculateBusinessDays_pay_int(CDate(StartDate), 1)
            Else
                next_due_business = StartDate
            End If

            next_due_modified = next_due_business
        End If
        Return next_due_modified

    End Function
    Public Function CalculateBusinessDays_modified_following(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As Date


        Dim i As Integer = 0



        While i < NumberOfBusinessDays
            StartDate = StartDate.AddDays(-1)
            While check_holiday(StartDate)
                StartDate = StartDate.AddDays(-1)

                For index = 1 To NumberOfBusinessDays
                    Select Case StartDate.DayOfWeek
                        Case DayOfWeek.Sunday
                            StartDate = StartDate.AddDays(-2)
                        Case DayOfWeek.Saturday
                            StartDate = StartDate.AddDays(-1)

                    End Select

                Next
                If StartDate.DayOfWeek = DayOfWeek.Saturday Then
                    StartDate = StartDate.AddDays(-1)
                ElseIf StartDate.DayOfWeek = DayOfWeek.Sunday Then
                    StartDate = StartDate.AddDays(-2)
                End If


            End While

            i += 1
        End While
















        Return StartDate

    End Function
    Public Function CalculateBusinessDays_modified_preceding(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As Date


        Dim i As Integer = 0



        While i < NumberOfBusinessDays
            StartDate = StartDate.AddDays(1)
            While check_holiday(StartDate)
                StartDate = StartDate.AddDays(1)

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

            i += 1
        End While














        Return StartDate

    End Function
    Public Function CalculateBusinessDays_pay_int(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String

        If ddl_way_holiday.SelectedValue = "1" Or ddl_way_holiday.SelectedValue = "4" Then 'modified following or following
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
        ElseIf ddl_way_holiday.SelectedValue = "2" Or ddl_way_holiday.SelectedValue = "5" Then 'modified preceding or preceding
            StartDate = StartDate.AddDays(-1)



            While check_holiday(StartDate)

                StartDate = StartDate.AddDays(-1)

                If StartDate.DayOfWeek = DayOfWeek.Saturday Or StartDate.DayOfWeek =
            DayOfWeek.Sunday Then
                    NumberOfBusinessDays -= 1
                End If

                For index = 1 To NumberOfBusinessDays
                    Select Case StartDate.DayOfWeek
                        Case DayOfWeek.Sunday
                            StartDate = StartDate.AddDays(-2)

                        Case DayOfWeek.Saturday
                            StartDate = StartDate.AddDays(-1)

                    End Select

                Next

                If StartDate.DayOfWeek = DayOfWeek.Saturday Then
                    StartDate = StartDate.AddDays(-1)
                ElseIf StartDate.DayOfWeek = DayOfWeek.Sunday Then
                    StartDate = StartDate.AddDays(-2)
                End If







            End While
        ElseIf ddl_way_holiday.SelectedValue = "3" Then 'ไม่ปรับวันหยุด
            StartDate = StartDate
        End If





        Return StartDate

    End Function
    Public Function CalculateBusinessDaysFromInputDate_backword(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String



        Dim i As Integer = 0
        While i < NumberOfBusinessDays
            StartDate = StartDate.AddDays(-1)
            While check_holiday(StartDate)

                StartDate = StartDate.AddDays(-1)

                For index = 1 To NumberOfBusinessDays
                    Select Case StartDate.DayOfWeek
                        Case DayOfWeek.Sunday
                            StartDate = StartDate.AddDays(-2)
                        Case DayOfWeek.Saturday
                            StartDate = StartDate.AddDays(-1)

                    End Select

                Next

                If StartDate.DayOfWeek = DayOfWeek.Saturday Then
                    StartDate = StartDate.AddDays(-1)
                ElseIf StartDate.DayOfWeek = DayOfWeek.Sunday Then
                    StartDate = StartDate.AddDays(-2)
                End If
            End While

            i += 1
        End While



        Return StartDate

    End Function
    Public Function CalculateBusinessDaysFromInputDate_forward_shift(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String



        Dim i As Integer = 0
        While i < NumberOfBusinessDays
            StartDate = StartDate.AddDays(1)
            While check_holiday(StartDate)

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

                If check_holiday(StartDate) Then
                    StartDate = StartDate.AddDays(1)
                End If
                ' i += 1
            End While

            i += 1
        End While



        Return StartDate

    End Function
    Public Function CalculateBusinessDays_next_for_pay_int_day_business(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String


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
    Public Function check_holiday(date1 As Date) As Boolean
        Dim dt As New System.Data.DataTable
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
    Public Function CalculateBusinessDays_next_for_pay_int_day(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String



        StartDate = StartDate.AddDays(NumberOfBusinessDays)

        If Utility.clscheckDatetime.ConvertDateDBTh(StartDate) > Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_end_prom_date.Text)) Then
            StartDate = CDate(txt_end_prom_date.Text)

        End If






        Return StartDate

    End Function
    Private Sub date_pay_int()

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
                                            "from THOR_WithdrawPrincipalInfo where LTRIM(RTRIM(AccountNo))=@AccountNo "
        strsql_withdraw += " order by WithdrawDate1 "

        param_withdraw(0) = New SqlParameter("@AccountNo", txt_search.Text.Trim)
        Dim dt_berk As New System.Data.DataTable
        dt_berk = Utility.DatabaseConn.getData(strsql_withdraw, param_withdraw)
        'ViewState("dt_berk") = dt_berk




        If dt_berk.Rows.Count > 0 Then
            dmsg.Visible = False
            lblrow_withdraw.Text = "จำนวน " + String.Format("{0:#,##0}", dt_berk.Rows.Count) + " รายการ"

        Else
            lblrow_withdraw.Text = "จำนวน 0 รายการ"

        End If

        dgv_berk.DataSource = dt_berk
        dgv_berk.DataBind()
    End Sub
    Private Sub bind_dgv_prinpay()
        Dim param_pay As SqlParameter() = New SqlParameter(1) {}


        Dim strsql_pay As [String] = "select " &
                                            "ISNULL(PayNo,0) PayNo, " &
                                            "ISNULL(PayContractDate,'') PayContractDate1, " &
                                            "case when  PayContractDate is null   " &
                                            "then ''  " &
                                            "else right(isnull(PayContractDate,''),2)+'/'+SUBSTRING(isnull(PayContractDate,''),5,2)+'/'+LEFT(isnull(PayContractDate,''),4) end as PayContractDate, " &
                                            "ISNULL(PercentPayment,0) PercentPayment " &
                                            "from THOR_PayPrincipleInfo where LTRIM(RTRIM(AccountNo))=@AccountNo "
        strsql_pay += " order by PayContractDate1 "

        param_pay(0) = New SqlParameter("@AccountNo", txt_search.Text.Trim)
        Dim dt_pay As New System.Data.DataTable
        dt_pay = Utility.DatabaseConn.getData(strsql_pay, param_pay)
        'ViewState("dt_berk") = dt_berk




        If dt_pay.Rows.Count > 0 Then
            dmsg.Visible = False
            lblrow_prinpay.Text = "จำนวน " + String.Format("{0:#,##0}", dt_pay.Rows.Count) + " รายการ"

        Else
            lblrow_prinpay.Text = "จำนวน 0 รายการ"

        End If

        dgv_prinpay.DataSource = dt_pay
        dgv_prinpay.DataBind()
    End Sub
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If IsNothing(Session("USER")) Then
            Session("ERROR") = "หมดเวลากรุณา Login ใหม่"
            Response.Redirect("~/SignInPage.aspx")
            Return
        Else
            oUser = Session("USER")

        End If

        If Not Me.IsPostBack Then
            initddl_pay_day()

            initDDL_THOR_ProductType()
            initDDL_THOR_ComputeMethod()
            initDDL_THOR_Convention()
            'txt_startCalc_date.Text = Utility.clscheckDatetime.ConvertDateDBToShowTH(Date.Now.Date)
            'txt_endCalc_date.Text = Utility.clscheckDatetime.ConvertDateDBToShowTH(Date.Now.Date)
            txt_startCalc_date.BackColor = System.Drawing.Color.White
            txt_endCalc_date.BackColor = System.Drawing.Color.White
        End If

        txt_startCalc_date.Attributes.Add("readonly", "readonly")
        txt_endCalc_date.Attributes.Add("readonly", "readonly")




    End Sub
    Public Function get_thor_rate(date1 As Date) As String
        Dim thor_rate As String
        Dim dt As New System.Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select thor_rate from tbl_thor where thor_date = @thor_date  "
        param(0) = New SqlParameter("@thor_date", Utility.clscheckDatetime.ConvertDateDBTh(date1))

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================

        If dt.Rows.Count > 0 Then
            thor_rate = dt.Rows(0)("thor_rate").ToString
        Else
            thor_rate = ""
        End If
        Return thor_rate
    End Function
    Public Function datedif_bd_bd(date1 As Date, date2 As Date) As String
        Dim datedif As String
        datedif = DateDiff(DateInterval.Day, date1, date2)
        Return datedif
    End Function
    Public Function calc_Accrued_Daily_Compounding(thor_rate As Double, date_dif As Integer) As Double
        Dim Accrued_Daily_Compounding_return As Double
        Accrued_Daily_Compounding_return = 1 + ((thor_rate / 100) * date_dif / 365)
        Return Accrued_Daily_Compounding_return
    End Function
    Public Function CalculateBusinessDays_date_real_pay(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String

        Dim startdate_month As String = StartDate.Month.ToString
        While check_holiday(StartDate)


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

            If check_holiday(StartDate) Then
                StartDate = StartDate.AddDays(1)
            End If
            ' i += 1
        End While

        If ddl_rorb_interest.SelectedValue.ToString = "M" Then
            If startdate_month <> StartDate.Month.ToString Then
                StartDate = CalculateBusinessDaysFromInputDate_backword(StartDate, 1)
            End If

        End If




        Return StartDate
    End Function
    Public Sub update_business_day_prinpay()
        '===== Update วันทำการ ชำระเงินต้น ====
        Dim dt_pay As New System.Data.DataTable
        Dim param_pay As SqlParameter() = New SqlParameter(1) {}

        Dim strsql_pay As [String] = "select " &
                                    "case when PaymentDate is null " &
                                    "then ''   " &
                                    "else right(isnull(PaymentDate,''),2)+'/'+SUBSTRING(isnull(PaymentDate,''),5,2)+'/'+LEFT(isnull(PaymentDate,''),4) end as PaymentDate " &
                                    "from THOR_PayPrincipleInfo " &
                                    "where PaymentDate >= concat(left(convert(varchar, getdate(), 112),4)+543,right(convert(varchar, getdate(), 112),4)) " &
                                    "and AccountNo = @AccountNo  "

        param_pay(0) = New SqlParameter("@AccountNo", txt_acc_no.Text.Trim)

        dt_pay = Utility.DatabaseConn.getData(strsql_pay, param_pay)


        Dim paramupdate As SqlParameter() = New SqlParameter(1) {}
        Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
        If dt_pay.Rows.Count > 0 Then
            For i As Integer = 0 To dt_pay.Rows.Count - 1

                paramupdate(0) = New SqlParameter("@PaymentDate", Utility.clscheckDatetime.ConvertDateDBTh(CalculateBusinessDays_date_real_pay(CDate(dt_pay.Rows(i)("PaymentDate").ToString), 0)))


                paramwhere1(0) = New SqlParameter("@PaymentDate1", dt_pay.Rows(i)("PaymentDate").ToString)
                Utility.DatabaseConn.updateData("THOR_PayPrincipleInfo", paramupdate, " where PaymentDate = @PaymentDate1 ", paramwhere1)
            Next
        End If

        '===============================



    End Sub
    Public Function check_pay_withdraw_due(date1 As Date) As Boolean 'ตรวจสอบว่าวันตรงกับวันที่เบิกเงินต้น ชำระเงินต้น และวันครบ due หรือไม่
        '===== เช็คว่าตรงกับวันที่ชำระเงินต้นหรือไม่ ====
        Dim dt_pay As New System.Data.DataTable
        Dim param_pay As SqlParameter() = New SqlParameter(2) {}

        Dim strsql_pay As [String] = "select PaymentDate from THOR_PayPrincipleInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and PaymentDate=@PaymentDate  "
        param_pay(0) = New SqlParameter("@AccountNo", txt_acc_no.Text.Trim)
        param_pay(1) = New SqlParameter("@PaymentDate", Utility.clscheckDatetime.ConvertDateDBTh(date1))

        dt_pay = Utility.DatabaseConn.getData(strsql_pay, param_pay)
        '===============================


        '===== เช็คว่าตรงกับวันที่เบิกเงินต้นหรือไม่ ====
        Dim dt_withdraw As New System.Data.DataTable
        Dim param_withdraw As SqlParameter() = New SqlParameter(2) {}

        Dim strsql_withdraw As [String] = "select WithdrawDate from THOR_WithdrawPrincipalInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and WithdrawDate =@WithdrawDate "
        param_withdraw(0) = New SqlParameter("@AccountNo", txt_acc_no.Text.Trim)
        param_withdraw(1) = New SqlParameter("@WithdrawDate", Utility.clscheckDatetime.ConvertDateDBTh(date1))

        dt_withdraw = Utility.DatabaseConn.getData(strsql_withdraw, param_withdraw)
        '===============================






    End Function
    Public Function get_dt_date_prin_pay() As System.Data.DataTable
        dt_date_prinpay.Columns.Add(New DataColumn("i", GetType(String)))
        dt_date_prinpay.Columns.Add(New DataColumn("PaymentDate", GetType(String)))
        dt_date_prinpay.Columns.Add(New DataColumn("PaymentDate_backword", GetType(String)))
        dt_date_prinpay.Columns.Add(New DataColumn("percent", GetType(String)))

        Dim dt_pay As New System.Data.DataTable
        Dim param_pay As SqlParameter() = New SqlParameter(3) {}

        Dim strsql_pay As [String] = "select " &
                                    "case when PaymentDate is null " &
                                    "then ''   " &
                                    "else right(isnull(PaymentDate,''),2)+'/'+SUBSTRING(isnull(PaymentDate,''),5,2)+'/'+LEFT(isnull(PaymentDate,''),4) end as PaymentDate, " &
                                    "isnull(PercentPayment,0) PercentPayment " &
                                    " from THOR_PayPrincipleInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and PaymentDate between @PaymentDate1 and @PaymentDate2 "

        param_pay(0) = New SqlParameter("@AccountNo", txt_acc_no.Text.Trim)
        param_pay(1) = New SqlParameter("@PaymentDate1", Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate.Value)))
        param_pay(2) = New SqlParameter("@PaymentDate2", Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date.Value)))

        dt_pay = Utility.DatabaseConn.getData(strsql_pay, param_pay)
        Dim backword_date As String
        If dt_pay.Rows.Count > 0 Then

            For i As Integer = 0 To dt_pay.Rows.Count - 1
                backword_date = CalculateBusinessDaysFromInputDate_backword(CDate(dt_pay.Rows(i)("PaymentDate").ToString), CInt(txt_shift.Text))

                dt_date_prinpay.Rows.Add(i,
                                         dt_pay.Rows(i)("PaymentDate").ToString,
                                         backword_date,
                                         dt_pay.Rows(i)("PercentPayment").ToString
                )
            Next


        End If
    End Function
    Public Function get_dt_date_withdraw() As System.Data.DataTable
        dt_date_withdraw.Columns.Add(New DataColumn("i", GetType(String)))
        dt_date_withdraw.Columns.Add(New DataColumn("WithdrawDate", GetType(String)))
        dt_date_withdraw.Columns.Add(New DataColumn("WithdrawDate_backword", GetType(String)))
        dt_date_withdraw.Columns.Add(New DataColumn("money_withdraw", GetType(String)))

        Dim dt_withdraw As New System.Data.DataTable
        Dim param_withdraw As SqlParameter() = New SqlParameter(3) {}

        Dim strsql_withdraw As [String] = "select " &
                                    "case when WithdrawDate is null " &
                                    "then ''   " &
                                    "else right(isnull(WithdrawDate,''),2)+'/'+SUBSTRING(isnull(WithdrawDate,''),5,2)+'/'+LEFT(isnull(WithdrawDate,''),4) end as WithdrawDate, " &
                                    "isnull(WithdrawAMT,0) WithdrawAMT  " &
                                    " from THOR_WithdrawPrincipalInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and WithdrawDate between @WithdrawDate1 and @WithdrawDate2 "

        param_withdraw(0) = New SqlParameter("@AccountNo", txt_acc_no.Text.Trim)
        param_withdraw(1) = New SqlParameter("@WithdrawDate1", Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate.Value)))
        param_withdraw(2) = New SqlParameter("@WithdrawDate2", Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date.Value)))

        dt_withdraw = Utility.DatabaseConn.getData(strsql_withdraw, param_withdraw)
        Dim backword_date As String
        If dt_withdraw.Rows.Count > 0 Then

            For i As Integer = 0 To dt_withdraw.Rows.Count - 1
                backword_date = CalculateBusinessDaysFromInputDate_backword(CDate(dt_withdraw.Rows(i)("WithdrawDate").ToString), CInt(txt_shift.Text))

                dt_date_withdraw.Rows.Add(i,
                                         dt_withdraw.Rows(i)("WithdrawDate").ToString,
                                         backword_date,
                                         dt_withdraw.Rows(i)("WithdrawAMT").ToString
                )
            Next


        End If
    End Function
    Public Function get_dt_withdrawAMT() As String
        Dim withdraw_AMT As String
        Dim dt_withdraw As New System.Data.DataTable
        Dim param_withdraw As SqlParameter() = New SqlParameter(2) {}

        Dim strsql_withdraw As [String] = "select " &
                                    "isnull(sum(WithdrawAMT),0) WithdrawAMT  " &
                                    " from THOR_WithdrawPrincipalInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and WithdrawDate < @WithdrawDate1  "

        param_withdraw(0) = New SqlParameter("@AccountNo", txt_acc_no.Text.Trim)
        param_withdraw(1) = New SqlParameter("@WithdrawDate1", Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate.Value)))

        dt_withdraw = Utility.DatabaseConn.getData(strsql_withdraw, param_withdraw)
        If dt_withdraw.Rows.Count > 0 Then

            withdraw_AMT = dt_withdraw.Rows(0)("WithdrawAMT").ToString
        Else
            withdraw_AMT = "0"
        End If
        Return withdraw_AMT
    End Function
    Public Function get_dt_full_withdrawAMT(business_day As String) As String
        Dim withdraw_AMT As String
        Dim dt_withdraw As New System.Data.DataTable
        Dim param_withdraw As SqlParameter() = New SqlParameter(2) {}

        Dim strsql_withdraw As [String] = "select " &
                                    "isnull(sum(WithdrawAMT),0) WithdrawAMT  " &
                                    " from THOR_WithdrawPrincipalInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and WithdrawDate <= @WithdrawDate "



        param_withdraw(0) = New SqlParameter("@AccountNo", txt_acc_no.Text.Trim)
        param_withdraw(1) = New SqlParameter("@WithdrawDate", business_day)

        dt_withdraw = Utility.DatabaseConn.getData(strsql_withdraw, param_withdraw)
        If dt_withdraw.Rows.Count > 0 Then

            withdraw_AMT = dt_withdraw.Rows(0)("WithdrawAMT").ToString
        Else
            withdraw_AMT = "0"
        End If
        Return withdraw_AMT
    End Function
    Public Function compound_thor_spread(sum_multiply_Accrued_Daily_Compounding As Double, Observation_Period As Double, spread As Double) As Double
        Dim compound_thor_spread_return As Double = (FormatNumber((sum_multiply_Accrued_Daily_Compounding - 1.0) * 365 / Observation_Period, 7)) * 100
        Return compound_thor_spread_return
    End Function
    Private Function checkBeforeCalc() As String
        Dim r As String = ""

        If txt_cif.Text.ToString.Trim = "" Then
            r = "กรุณาค้นหาเลขที่บัญชีสินเชื่อ เพื่อนำข้อมูลมาใช้ในการคำนวณ"

        ElseIf txt_startCalc_date.Text.ToString.Trim = "" Then
            r = "กรุณาระบุวันที่เริ่มคำนวณ"
        ElseIf txt_endCalc_date.Text.ToString.Trim = "" Then
            r = "กรุณาระบุวันที่สิ้นสุดการคำนวณ"
            'ElseIf txt_last_int.Text.ToString.Trim = "" Then
            '    r = "กรุณากรอกดอกเบี้ยค้างรับสะสม ณ วันสิ้นงวดล่าสุด"
        ElseIf txt_last_bal.Text.ToString.Trim = "" Then
            r = "กรุณากรอกยอดเงินต้นคงเหลือ ณ วันสิ้นงวดล่าสุด"
        End If
        Return r
    End Function
    Public Function get_value_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued As System.Data.DataTable, day As String, index As Integer, field As String) As String
        Dim dt_row As DataRow() = Nothing
        dt_row = dt_Result_Daily_Accrued.Select("business_day='" + day + "'")
        Dim str_return As String

        If dt_row.Count <= 0 Then
            str_return = ""
        Else
            If IsDBNull(dt_row(index)(field).ToString) Then
                str_return = ""
            Else
                str_return = dt_row(index)(field).ToString
            End If




        End If


        Return str_return
    End Function
    Public Function calc_rate_cbs(compund_thor As Double, compund_thor_1 As Double, day As Integer) As Double
        Dim rate_sent_cbs As Double = compund_thor + ((compund_thor - compund_thor_1) * day)
        Return rate_sent_cbs
    End Function
    Public Function calc_daily_accrued_cbs(rate_cbs As Double, money_bal As Double) As Double
        Dim daily_accrued_cbs As Double = (rate_cbs / 100) * money_bal / 365
        Return daily_accrued_cbs
    End Function
    Public Function calc_recheck_cbs(daily_accrued_thor As Double, daily_accrued_cbs As Double) As Double
        Dim recheck As Double = daily_accrued_thor - daily_accrued_cbs
        Return recheck
    End Function
    Protected Sub btncalc_Click(sender As Object, e As EventArgs) Handles btncalc.Click
        btncal()
    End Sub
    Private Sub btncal()


        If checkBeforeCalc() <> "" Then
            ErrorMessage_error(Me, "", checkBeforeCalc, "", "error")
            Exit Sub
        End If

        If clscheckDatetime.ConvertDateDBTh(CDate(txt_start_date.Text)) > clscheckDatetime.ConvertDateDBTh(Date.Now.Date) Then
            Dim url As String = "../uctr/calc_thor.aspx"
            ErrorMessage(Me, "", "บัญชีนี้ยังไม่ถึงวันที่เริ่มต้นในการคำนวณ", "", "error", url)
            Exit Sub
        End If
        calc_date_pay_int()
        '========================= Result_Daily_Accrued in Excel ========================
        get_dt_date_prin_pay()
        get_dt_date_withdraw()
        Dim dr_prinpay_backword As DataRow()
        Dim dr_withdraw_backword As DataRow()
        Dim dr_prinpay As DataRow()
        Dim dr_withdraw As DataRow()
        Dim business_day As String = calc_backword_date_start.Value
        Dim dr_sum_multiply_Accrued_Daily_Compounding_full As DataRow()


        Dim business_day_forward_shift As String
        Dim next_business_day_forward_shift As String
        Dim end_date As String = calc_end_date_shift.Value
        Dim next_business_day_1 As String
        Dim thor_rate As String = get_thor_rate(CDate(business_day))

        If ddl_way_cal.SelectedValue.ToString = "1" Or ddl_way_cal.SelectedValue.ToString = "3" Then
            business_day = calc_backword_date_start.Value
            thor_rate = get_thor_rate(CDate(business_day))
        ElseIf ddl_way_cal.SelectedValue.ToString = "2" Then
            business_day = calc_startdate.Value
            thor_rate = get_thor_rate(CDate(calc_backword_date_start.Value))
        End If



        Dim dif_business_day1_business_day As String
        Dim dif_business_day1_business_day_calc As String
        Dim Accrued_Daily_Compounding As Double
        Dim sum_multiply_Accrued_Daily_Compounding As Double
        Dim Observation_Period As Integer
        Dim compound_thor As Double
        Dim compound_thor_spread1 As Double
        Dim Accrual_Period As Integer
        Dim money_withdraw As Double
        Dim percent_prinpay As Double
        Dim money_balance As Double = CDbl(txt_last_bal.Text.Replace(",", ""))
        Dim Accrued_Interest As Double
        Dim Daily_Accrued As Double
        Dim Accrued_Interest_real As Double = CDbl(txt_last_int.Text.Replace(",", ""))
        Dim pay_interest As Double
        Dim money_prin_pay As Double
        Dim full_withdraw_AMT As Double
        Dim money_balance_1 As Double
        Dim Accrued_Interest_real_1 As Double
        Dim day_th As String



        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("i", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("day_th", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("business_day", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("business_day_1", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("THOR", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("dif_business_day_1-busniess_day", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("Accrued_Daily_Compounding", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("Accrued_Daily_Compounding_full", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("Observation_Period", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("sum_multiply_Accrued_Daily_Compounding", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("sum_multiply_Accrued_Daily_Compounding_full", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("compound_thor", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("compound_thor_full", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("compound_thor_spread", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("compound_thor_spread_full", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("Accrual_Period", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("Accrued_Interest", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("Daily_Accrued", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("Accrued_Interest_real", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("pay_interest", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("money_balance", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("money_prin_pay", GetType(String)))
        dt_Result_Daily_Accrued.Columns.Add(New DataColumn("money_withdraw", GetType(String)))


        day_th = Utility.clscheckDatetime.ConvertTodayTH(CDate(business_day).DayOfWeek)
        'เอา business_day , next_business_day_1 + backwardshift เพื่อให้รองรับวิธี without
        business_day = CalculateBusinessDays_next_for_pay_int_day_business(business_day, 0)
        next_business_day_1 = CalculateBusinessDays_next_for_pay_int_day_business(business_day, 1)
        dif_business_day1_business_day = datedif_bd_bd(CDate(business_day), CDate(next_business_day_1))

        dif_business_day1_business_day_calc = datedif_bd_bd(CDate(business_day), CDate(next_business_day_1))

        If thor_rate = "" Then
            Accrued_Daily_Compounding = 0
            sum_multiply_Accrued_Daily_Compounding = calc_Accrued_Daily_Compounding(0, CInt(dif_business_day1_business_day_calc))

        Else
            Accrued_Daily_Compounding = calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))
            sum_multiply_Accrued_Daily_Compounding = calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))

        End If


        Observation_Period = dif_business_day1_business_day

        If Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day)) >= Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate.Value)) Then

            compound_thor = compound_thor_spread(sum_multiply_Accrued_Daily_Compounding, dif_business_day1_business_day_calc, CDbl(txt_spread.Text))
            Try
                compound_thor_spread1 = compound_thor + CDbl(txt_spread.Text)

            Catch ex As Exception
                compound_thor_spread1 = compound_thor + 0

            End Try
            Accrual_Period = dif_business_day1_business_day

            dr_prinpay = dt_date_prinpay.[Select]("PaymentDate='" + Utility.clscheckDatetime.ConvertDateToShow(CDate(business_day)) + "'")
            dr_withdraw = dt_date_withdraw.[Select]("WithdrawDate='" + Utility.clscheckDatetime.ConvertDateToShow(CDate(business_day)) + "'")

            If dr_prinpay.Count > 0 Then
                percent_prinpay = CDbl(dr_prinpay(0)("percent").ToString)
            Else
                percent_prinpay = 0
            End If


            If dr_withdraw.Count > 0 Then
                money_withdraw = CDbl(dr_withdraw(0)("money_withdraw").ToString)

            Else
                money_withdraw = 0

            End If
            full_withdraw_AMT = get_dt_full_withdrawAMT(Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
            'money_balance = full_withdraw_AMT - CDbl(get_dt_payPrinmoney(txt_acc_no.Text, business_day))
            money_prin_pay = percent_prinpay
            money_balance_1 = money_balance
            Accrued_Interest = FormatNumber((compound_thor_spread1 / 100) * money_balance * (Accrual_Period / 365), 5)
            Daily_Accrued = Accrued_Interest

            Accrued_Interest_real += Daily_Accrued
            Accrued_Interest_real_1 = Accrued_Interest_real

            If Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day)) = Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date.Value)) Then
                pay_interest = pay_interest + Accrued_Interest_real
            Else
                pay_interest = 0
            End If

        Else
            compound_thor = 0
            compound_thor_spread1 = 0
            Accrual_Period = 0
            percent_prinpay = 0
            money_withdraw = 0
            'money_balance = 0
            money_balance_1 = 0
            Accrued_Interest = 0
            Daily_Accrued = 0
            Accrued_Interest_real_1 = 0
            pay_interest = 0
        End If



        dt_Result_Daily_Accrued.Rows.Add(0,
                                         day_th,
                                business_day,
                                next_business_day_1,
                                thor_rate,
                                dif_business_day1_business_day,
                                String.Format("{0:0.00000000}", Accrued_Daily_Compounding),
                                Accrued_Daily_Compounding,
                                Observation_Period,
                                String.Format("{0:0.00000000}", sum_multiply_Accrued_Daily_Compounding),
                                sum_multiply_Accrued_Daily_Compounding,
                                String.Format("{0:0.00000}", compound_thor),
                                compound_thor,
                                String.Format("{0:0.00000}", compound_thor_spread1),
                                compound_thor_spread1,
                                Accrual_Period,
                                String.Format("{0:#,##0.00000}", Accrued_Interest),
                                String.Format("{0:#,##0.00000}", Daily_Accrued),
                                String.Format("{0:#,##0.00000}", Accrued_Interest_real_1),
                                String.Format("{0:#,##0.00000}", pay_interest),
                                String.Format("{0:#,##0.00000}", money_balance_1),
                                String.Format("{0:#,##0.00000}", 0),
                                String.Format("{0:#,##0.00000}", 0)
)


        'เช็คว่าการคำนวณใช้ convention แบบไหน
        If ddl_way_holiday.SelectedValue.ToString = "3" Then 'ไม่ปรับวันหยุด
            Dim datedif As String = datedif_bd_bd(CDate(business_day), CDate(next_business_day_1)) 'หาส่วนต่างจำนวนวัน วันนี้กับวันถัดไป
            If CInt(datedif) > 1 Then
                business_day = clscheckDatetime.ConvertDateToShow(CDate(business_day).AddDays(1).ToString)
                next_business_day_1 = clscheckDatetime.ConvertDateToShow(CDate(business_day).AddDays(1).ToString)
            Else
                business_day = next_business_day_1
                next_business_day_1 = CalculateBusinessDays_next_for_pay_int_day_business(business_day, 1)
            End If
        Else ' Convention นอกเหนือจากวิธีปรับวันหยุด
            business_day = next_business_day_1
            next_business_day_1 = CalculateBusinessDays_next_for_pay_int_day_business(business_day, 1)
        End If

        Dim dt_max_thor_date As New System.Data.DataTable
        Dim strsql As [String] = "select max(thor_date) as max_thor_date from tbl_thor "

        dt_max_thor_date = DatabaseConn.getData(strsql)



        Dim i As Integer = 1
        While CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day))) <=
            CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date.Value)))


            day_th = Utility.clscheckDatetime.ConvertTodayTH(CDate(business_day).DayOfWeek)




            If ddl_way_cal.SelectedValue.ToString = "1" Or ddl_way_cal.SelectedValue.ToString = "3" Then
                thor_rate = get_thor_rate(CDate(business_day))
            ElseIf ddl_way_cal.SelectedValue.ToString = "2" Then
                thor_rate = get_thor_rate(CalculateBusinessDaysFromInputDate_backword(business_day, CInt(txt_shift.Text)))
            End If

            next_business_day_1 = CalculateBusinessDays_next_for_pay_int_day_business(business_day, 1)
            dif_business_day1_business_day = datedif_bd_bd(CDate(business_day), CDate(next_business_day_1))
            dif_business_day1_business_day_calc = datedif_bd_bd(CDate(business_day), CDate(next_business_day_1))



            If thor_rate = "" Then
                If CInt(clscheckDatetime.ConvertDateDBTh(business_day)) > CInt(dt_max_thor_date(0)("max_thor_date").ToString) Then
                    thor_rate = ""
                Else
                    thor_rate = dt_Result_Daily_Accrued.Rows(i - 1)("THOR").ToString
                End If
                If check_holiday(CDate(business_day)) Then
                    dif_business_day1_business_day = "0"

                End If
                Accrued_Daily_Compounding = 0
            Else
                Accrued_Daily_Compounding = calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))

            End If

            If ddl_way_cal.SelectedValue.ToString = "1" Then
                dr_prinpay_backword = dt_date_prinpay.[Select]("PaymentDate_backword='" + business_day + "'")
                dr_withdraw_backword = dt_date_withdraw.[Select]("WithdrawDate_backword='" + business_day + "'")
            ElseIf ddl_way_cal.SelectedValue.ToString = "2" Or ddl_way_cal.SelectedValue.ToString = "3" Then
                dr_prinpay_backword = dt_date_prinpay.[Select]("PaymentDate='" + business_day + "'")
                dr_withdraw_backword = dt_date_withdraw.[Select]("WithdrawDate='" + business_day + "'")
            End If


            If ddl_way_cal.SelectedValue.ToString = "1" Then
                If calc_backward_firstdate.Value <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                    If dr_prinpay_backword.Count > 0 Or dr_withdraw_backword.Count > 0 Or calc_backword_date_end.Value = business_day Or calc_backward_firstdate.Value = business_day Then

                        If thor_rate = "" Then
                            sum_multiply_Accrued_Daily_Compounding = 0
                        Else
                            sum_multiply_Accrued_Daily_Compounding = 1 * calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))

                        End If
                        If CInt(clscheckDatetime.ConvertDateDBTh(business_day)) > CInt(dt_max_thor_date(0)("max_thor_date").ToString) Then
                            Observation_Period = 0
                        Else
                            Observation_Period = dif_business_day1_business_day
                        End If


                    Else
                        If thor_rate = "" Then
                            sum_multiply_Accrued_Daily_Compounding = 0

                        Else
                            sum_multiply_Accrued_Daily_Compounding *= calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))

                        End If
                        If CInt(clscheckDatetime.ConvertDateDBTh(business_day)) > CInt(dt_max_thor_date(0)("max_thor_date").ToString) Then
                            Observation_Period = 0
                        Else
                            Observation_Period += dif_business_day1_business_day
                        End If
                    End If
                Else
                    If dr_prinpay_backword.Count > 0 Or dr_withdraw_backword.Count > 0 Or calc_backword_date_end.Value = business_day Then

                        If thor_rate = "" Then
                            sum_multiply_Accrued_Daily_Compounding = 0
                        Else
                            sum_multiply_Accrued_Daily_Compounding = 1 * calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))

                        End If
                        If CInt(clscheckDatetime.ConvertDateDBTh(business_day)) > CInt(dt_max_thor_date(0)("max_thor_date").ToString) Then
                            Observation_Period = 0
                        Else
                            Observation_Period = dif_business_day1_business_day
                        End If

                    Else
                        If thor_rate = "" Then
                            sum_multiply_Accrued_Daily_Compounding = 0

                        Else
                            sum_multiply_Accrued_Daily_Compounding *= calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))

                        End If
                        If CInt(clscheckDatetime.ConvertDateDBTh(business_day)) > CInt(dt_max_thor_date(0)("max_thor_date").ToString) Then
                            Observation_Period = 0
                        Else
                            Observation_Period += dif_business_day1_business_day
                        End If
                    End If
                End If
            ElseIf ddl_way_cal.SelectedValue.ToString = "2" Or ddl_way_cal.SelectedValue.ToString = "3" Then
                If calc_backward_firstdate.Value <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                    If dr_prinpay_backword.Count > 0 Or dr_withdraw_backword.Count > 0 Or calc_end_date.Value = business_day Then

                        If thor_rate = "" Then
                            sum_multiply_Accrued_Daily_Compounding = 0
                        Else
                            sum_multiply_Accrued_Daily_Compounding = 1 * calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))

                        End If
                        'If CInt(clscheckDatetime.ConvertDateDBTh(business_day)) > CInt(dt_max_thor_date(0)("max_thor_date").ToString) Then
                        '    Observation_Period = 0
                        'Else
                        '    Observation_Period = dif_business_day1_business_day
                        'End If
                        Observation_Period = dif_business_day1_business_day
                    Else
                        If thor_rate = "" Then
                            sum_multiply_Accrued_Daily_Compounding = 0

                        Else
                            sum_multiply_Accrued_Daily_Compounding *= calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))

                        End If
                        'If CInt(clscheckDatetime.ConvertDateDBTh(business_day)) > CInt(dt_max_thor_date(0)("max_thor_date").ToString) Then
                        '    Observation_Period = 0
                        'Else
                        '    Observation_Period += dif_business_day1_business_day
                        'End If
                        Observation_Period += dif_business_day1_business_day
                    End If
                Else
                    If dr_prinpay_backword.Count > 0 Or dr_withdraw_backword.Count > 0 Or calc_end_date.Value = business_day Then

                        If thor_rate = "" Then
                            sum_multiply_Accrued_Daily_Compounding = 0
                        Else
                            sum_multiply_Accrued_Daily_Compounding = 1 * calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))

                        End If
                        'If CInt(clscheckDatetime.ConvertDateDBTh(business_day)) > CInt(dt_max_thor_date(0)("max_thor_date").ToString) Then
                        '    Observation_Period = 0
                        'Else
                        '    Observation_Period = dif_business_day1_business_day
                        'End If
                        Observation_Period = dif_business_day1_business_day
                    Else
                        If thor_rate = "" Then
                            sum_multiply_Accrued_Daily_Compounding = 0

                        Else
                            sum_multiply_Accrued_Daily_Compounding *= calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))

                        End If
                        'If CInt(clscheckDatetime.ConvertDateDBTh(business_day)) > CInt(dt_max_thor_date(0)("max_thor_date").ToString) Then
                        '    Observation_Period = 0
                        'Else
                        '    Observation_Period += dif_business_day1_business_day
                        'End If
                        Observation_Period += dif_business_day1_business_day
                    End If
                End If
            End If


            If dif_business_day1_business_day = "0" Then 'รองรับแบบไม่ปรับวันหยุด
                If CInt(clscheckDatetime.ConvertDateDBTh(business_day)) > CInt(dt_max_thor_date(0)("max_thor_date").ToString) Then
                    sum_multiply_Accrued_Daily_Compounding = 0
                Else
                    sum_multiply_Accrued_Daily_Compounding = dt_Result_Daily_Accrued(i - 1)("sum_multiply_Accrued_Daily_Compounding_full").ToString

                End If
            End If


            compound_thor = 0
            compound_thor_spread1 = 0




            If Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day)) >= Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate.Value)) Then

                If ddl_way_cal.SelectedValue.ToString = "1" Then
                    dr_sum_multiply_Accrued_Daily_Compounding_full = dt_Result_Daily_Accrued.[Select]("business_day='" + clscheckDatetime.ConvertDateToShow(CDate(CalculateBusinessDaysFromInputDate_backword(CDate(business_day), CInt(txt_shift.Text)))) + "'")

                    If dr_sum_multiply_Accrued_Daily_Compounding_full(0)("sum_multiply_Accrued_Daily_Compounding_full").ToString <> "0" Then
                        compound_thor = compound_thor_spread(CDbl(dr_sum_multiply_Accrued_Daily_Compounding_full(0)("sum_multiply_Accrued_Daily_Compounding_full").ToString),
                                                         CDbl(dr_sum_multiply_Accrued_Daily_Compounding_full(0)("Observation_Period").ToString),
                                                         CDbl(txt_spread.Text))

                        Try
                            compound_thor_spread1 = compound_thor + CDbl(txt_spread.Text)

                        Catch ex As Exception
                            compound_thor_spread1 = compound_thor + 0
                        End Try
                    Else
                        compound_thor = 0
                        compound_thor_spread1 = 0

                    End If

                ElseIf ddl_way_cal.SelectedValue.ToString = "2" Or ddl_way_cal.SelectedValue.ToString = "3" Then
                    If sum_multiply_Accrued_Daily_Compounding <> "0" Then
                        compound_thor = compound_thor_spread(CDbl(sum_multiply_Accrued_Daily_Compounding),
                                                         CDbl(Observation_Period),
                                                         CDbl(txt_spread.Text))

                        Try
                            compound_thor_spread1 = compound_thor + CDbl(txt_spread.Text)

                        Catch ex As Exception
                            compound_thor_spread1 = compound_thor + 0
                        End Try
                    Else
                        compound_thor = 0
                        compound_thor_spread1 = 0

                    End If

                End If

                If dif_business_day1_business_day = "0" Then 'รองรับแบบไม่ปรับวันหยุด

                    compound_thor = CDbl(dt_Result_Daily_Accrued(i - 1)("compound_thor_full").ToString())
                    compound_thor_spread1 = CDbl(dt_Result_Daily_Accrued(i - 1)("compound_thor_spread_full").ToString())
                End If


                dr_prinpay = dt_date_prinpay.[Select]("PaymentDate='" + Utility.clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")
                dr_withdraw = dt_date_withdraw.[Select]("WithdrawDate='" + Utility.clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")


                If calc_business_firstdate.Value <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                    If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date.Value = business_day Or calc_business_firstdate.Value = business_day Then

                        If ddl_way_holiday.SelectedValue.ToString = "3" Then 'ไม่ปรับวันหยุด
                            Accrual_Period = 1
                        Else 'แบบอื่นๆ
                            Accrual_Period = dif_business_day1_business_day
                        End If
                    Else
                        If ddl_way_holiday.SelectedValue.ToString = "3" Then 'ไม่ปรับวันหยุด
                            Accrual_Period += 1
                        Else 'แบบอื่นๆ
                            Accrual_Period += dif_business_day1_business_day
                        End If
                    End If
                Else
                    If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date.Value = business_day Then

                        If ddl_way_holiday.SelectedValue.ToString = "3" Then 'ไม่ปรับวันหยุด
                            Accrual_Period = 1
                        Else 'แบบอื่นๆ
                            Accrual_Period = dif_business_day1_business_day
                        End If
                    Else
                        If ddl_way_holiday.SelectedValue.ToString = "3" Then 'ไม่ปรับวันหยุด
                            Accrual_Period += 1
                        Else 'แบบอื่นๆ
                            Accrual_Period += dif_business_day1_business_day
                        End If
                    End If
                End If



                If dr_prinpay.Count > 0 Then
                    percent_prinpay = CDbl(dr_prinpay(0)("percent").ToString)
                Else
                    percent_prinpay = 0
                End If

                If dr_withdraw.Count > 0 Then
                    money_withdraw = CDbl(dr_withdraw(0)("money_withdraw").ToString)
                Else
                    money_withdraw = 0
                End If
                full_withdraw_AMT = get_dt_full_withdrawAMT(Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
                'money_balance = full_withdraw_AMT - CDbl(get_dt_payPrinmoney(txt_acc_no.Text, business_day))
                money_prin_pay = percent_prinpay
                money_balance_1 = money_balance
                Accrued_Interest = FormatNumber((compound_thor_spread1 / 100) * money_balance * (Accrual_Period / 365), 5)

                If calc_business_firstdate.Value <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                    If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date.Value = business_day Or calc_business_firstdate.Value = business_day Then


                        Daily_Accrued = Accrued_Interest
                    Else
                        If Accrued_Interest = 0 Then
                            Daily_Accrued = 0
                        Else
                            Daily_Accrued = Accrued_Interest - CDbl(dt_Result_Daily_Accrued(i - 1)("Accrued_Interest").ToString)

                        End If
                    End If
                Else
                    If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date.Value = business_day Then


                        Daily_Accrued = Accrued_Interest
                    Else
                        If Accrued_Interest = 0 Then
                            Daily_Accrued = 0
                        Else
                            Daily_Accrued = Accrued_Interest - CDbl(dt_Result_Daily_Accrued(i - 1)("Accrued_Interest").ToString)

                        End If
                    End If
                End If




                If Accrued_Interest <> 0 Then
                    If Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day)) = Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date.Value)) Then
                        pay_interest = CDbl(dt_Result_Daily_Accrued.Rows(i - 1)("Accrued_Interest_real").ToString)
                        Accrued_Interest_real = Accrued_Interest_real + Daily_Accrued - pay_interest
                    Else
                        pay_interest = 0
                        Accrued_Interest_real = Accrued_Interest_real + Daily_Accrued
                    End If

                Else
                    pay_interest = 0
                    Accrued_Interest_real = 0
                End If

                Accrued_Interest_real_1 = Accrued_Interest_real




            Else
                compound_thor = 0
                compound_thor_spread1 = 0
                Accrual_Period = 0
                percent_prinpay = 0
                money_withdraw = 0
                money_balance_1 = 0
                Accrued_Interest = 0
                Daily_Accrued = 0
                Accrued_Interest_real_1 = 0
                pay_interest = 0
            End If




            dt_Result_Daily_Accrued.Rows.Add(CStr(i),
                                             day_th,
                                business_day,
                                next_business_day_1,
                                thor_rate,
                                dif_business_day1_business_day,
                                String.Format("{0:0.00000000}", Accrued_Daily_Compounding),
                                Accrued_Daily_Compounding,
                                Observation_Period,
                                String.Format("{0:0.00000000}", sum_multiply_Accrued_Daily_Compounding),
                                sum_multiply_Accrued_Daily_Compounding,
                                String.Format("{0:0.00000}", compound_thor),
                                compound_thor,
                                String.Format("{0:0.00000}", compound_thor_spread1),
                                compound_thor_spread1,
                                Accrual_Period,
                                String.Format("{0:#,##0.00000}", Accrued_Interest),
                                String.Format("{0:#,##0.00000}", Daily_Accrued),
                                String.Format("{0:#,##0.00000}", Accrued_Interest_real_1),
                                String.Format("{0:#,##0.00000}", pay_interest),
                                String.Format("{0:#,##0.00000}", money_balance_1),
                                String.Format("{0:#,##0.00000}", 0),
                                String.Format("{0:#,##0.00000}", 0)
)

            i += 1
            'เช็คว่าการคำนวณใช้ convention แบบไหน
            If ddl_way_holiday.SelectedValue.ToString = "3" Then 'ไม่ปรับวันหยุด
                Dim datedif As String = datedif_bd_bd(CDate(business_day), CDate(next_business_day_1)) 'หาส่วนต่างจำนวนวัน วันนี้กับวันถัดไป
                If CInt(datedif) > 1 Then
                    business_day = clscheckDatetime.ConvertDateToShow(CDate(business_day).AddDays(1).ToString)
                    next_business_day_1 = clscheckDatetime.ConvertDateToShow(CDate(business_day).AddDays(1).ToString)
                Else
                    business_day = next_business_day_1
                    next_business_day_1 = CalculateBusinessDays_next_for_pay_int_day_business(business_day, 1)
                End If
            Else ' Convention นอกเหนือจากวิธีปรับวันหยุด
                business_day = next_business_day_1
                next_business_day_1 = CalculateBusinessDays_next_for_pay_int_day_business(business_day, 1)
            End If
        End While
        '================================================================================

        '========================= Result_CBS in Excel ========================
        Dim rate_sent_cbs As Double
        Dim daily_accured_cbs As Double
        Dim Accrued_Interest_real_CBS As Double
        Dim Accrued_Interest_real_CBS_1 As Double
        Dim calc_recheck_cbs_1 As Double

        ' Create Column Header
        dt_Result_CBS.Columns.Add(New DataColumn("row", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("day_th", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("busniess_day", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("Compounded_THOR_Spread", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("dif_day", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("Observation_Period", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("money_withdraw", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("Accrued_Interest", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("Daily_Accrued", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("Accrued_Interest_real", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("pay_interest", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("money_prin_pay", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("money_balance", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("rate_cbs", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("Daily_Accrued_CBS", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("Accrued_Interest_real_CBS", GetType(String)))
        dt_Result_CBS.Columns.Add(New DataColumn("Recheck", GetType(String)))

        business_day = Utility.clscheckDatetime.ConvertDateToShow1(CDate(calc_startdate.Value))

        money_balance = CDbl(txt_last_bal.Text.Replace(",", ""))
        Accrued_Interest_real = CDbl(txt_last_int.Text.Replace(",", ""))
        Accrued_Interest_real_CBS = CDbl(txt_last_int.Text.Replace(",", ""))
        Observation_Period = 1


        day_th = Utility.clscheckDatetime.ConvertTodayTH(CDate(business_day).DayOfWeek)

        business_day = CDate(business_day)

        If get_value_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, business_day, 0, "compound_thor_spread") = "" Then

            compound_thor_spread1 = 0

        Else
            compound_thor_spread1 = CDbl(get_value_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, business_day, 0, "compound_thor_spread"))

        End If



        If get_value_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, business_day, 0, "money_withdraw") = "" Then
            money_withdraw = 0

        Else
            money_withdraw = get_value_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, business_day, 0, "money_withdraw")

        End If

        dr_prinpay = dt_date_prinpay.[Select]("PaymentDate='" + Utility.clscheckDatetime.ConvertDateToShow(CDate(business_day)) + "'")
        dr_withdraw = dt_date_withdraw.[Select]("WithdrawDate='" + Utility.clscheckDatetime.ConvertDateToShow(CDate(business_day)) + "'")

        If dr_prinpay.Count > 0 Then
            percent_prinpay = CDbl(dr_prinpay(0)("percent").ToString)
        Else
            percent_prinpay = 0
        End If



        full_withdraw_AMT = get_dt_full_withdrawAMT(Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
        'money_balance = full_withdraw_AMT - CDbl(get_dt_payPrinmoney(txt_acc_no.Text, business_day))
        money_prin_pay = percent_prinpay
        money_balance_1 = money_balance
        Accrued_Interest = FormatNumber((compound_thor_spread1 / 100) * money_balance * (Observation_Period / 365), 5)

        If calc_business_firstdate.Value <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
            If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date.Value = business_day Or calc_business_firstdate.Value = business_day Then
                Daily_Accrued = Accrued_Interest

            Else
                If Accrued_Interest = 0 Then
                    Daily_Accrued = 0
                Else
                    'Daily_Accrued = FormatNumber(Accrued_Interest - Cdbl(dt_Result_CBS(i - 1)("Accrued_Interest").ToString), 5)
                    Daily_Accrued = Accrued_Interest
                End If
            End If
        Else
            If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date.Value = business_day Then
                Daily_Accrued = Accrued_Interest

            Else
                If Accrued_Interest = 0 Then
                    Daily_Accrued = 0
                Else
                    'Daily_Accrued = FormatNumber(Accrued_Interest - Cdbl(dt_Result_CBS(i - 1)("Accrued_Interest").ToString), 5)
                    Daily_Accrued = Accrued_Interest
                End If
            End If
        End If


        If compound_thor_spread1 = 0 Then
            rate_sent_cbs = 0

        Else
            rate_sent_cbs = compound_thor_spread1

        End If

        daily_accured_cbs = calc_daily_accrued_cbs(rate_sent_cbs, money_balance)

        If Accrued_Interest <> 0 Then
            If Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day)) = Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date.Value)) Then
                pay_interest = FormatNumber(CDbl(dt_Result_CBS.Rows(i - 1)("Accrued_Interest_real").ToString), 5)
                Accrued_Interest_real = FormatNumber(Accrued_Interest_real + Daily_Accrued - pay_interest, 5)
                Accrued_Interest_real_CBS = FormatNumber(Accrued_Interest_real_CBS + daily_accured_cbs - pay_interest, 5)
            Else
                pay_interest = 0
                Accrued_Interest_real = FormatNumber(Accrued_Interest_real + Daily_Accrued, 5)
                Accrued_Interest_real_CBS = FormatNumber(Accrued_Interest_real_CBS + daily_accured_cbs - pay_interest, 5)


            End If

        Else
            pay_interest = 0
            Accrued_Interest_real = 0
            Accrued_Interest_real_CBS = 0

        End If

        Accrued_Interest_real_1 = Accrued_Interest_real
        Accrued_Interest_real_CBS_1 = Accrued_Interest_real_CBS
        calc_recheck_cbs_1 = calc_recheck_cbs(Daily_Accrued, daily_accured_cbs)




        dt_Result_CBS.Rows.Add(0,
                            day_th,
                            business_day,
                            String.Format("{0:0.00000}", compound_thor_spread1),
                            "1",
                            Observation_Period,
                            String.Format("{0:#,##0.00000}", 0),
                            String.Format("{0:#,##0.00000}", Accrued_Interest),
                            String.Format("{0:#,##0.00000}", Daily_Accrued),
                            String.Format("{0:#,##0.00000}", Accrued_Interest_real_1),
                            String.Format("{0:#,##0.00000}", pay_interest),
                            String.Format("{0:#,##0.00000}", 0),
                            String.Format("{0:#,##0.00000}", money_balance_1),
                            String.Format("{0:#,##0.00000}", rate_sent_cbs),
                            String.Format("{0:#,##0.00000}", daily_accured_cbs),
                            String.Format("{0:#,##0.00000}", Accrued_Interest_real_CBS_1),
                            String.Format("{0:#,##0.00000}", calc_recheck_cbs_1)
)


        business_day = CDate(business_day).AddDays(1)
        Dim b As Integer = 1
        While CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day))) <=
CInt(Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date.Value)))

            day_th = Utility.clscheckDatetime.ConvertTodayTH(CDate(business_day).DayOfWeek)

            If get_value_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, business_day, 0, "compound_thor_spread") = "" Then

                compound_thor_spread1 = CDbl(dt_Result_CBS.Rows(b - 1)("Compounded_THOR_Spread").ToString)

            Else
                compound_thor_spread1 = CDbl(get_value_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, business_day, 0, "compound_thor_spread"))

            End If


            dr_prinpay = dt_date_prinpay.[Select]("PaymentDate='" + Utility.clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")
            dr_withdraw = dt_date_withdraw.[Select]("WithdrawDate='" + Utility.clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")

            If calc_business_firstdate.Value <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date.Value = business_day Or calc_business_firstdate.Value = business_day Then
                    Observation_Period = 1
                Else
                    Observation_Period += 1
                End If
            Else
                If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date.Value = business_day Then
                    Observation_Period = 1
                Else
                    Observation_Period += 1
                End If
            End If




            If get_value_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, business_day, 0, "money_withdraw") = "" Then
                money_withdraw = 0

            Else
                money_withdraw = get_value_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, business_day, 0, "money_withdraw")

            End If

            If dr_prinpay.Count > 0 Then
                percent_prinpay = CDbl(dr_prinpay(0)("percent").ToString)
            Else
                percent_prinpay = 0
            End If
            full_withdraw_AMT = get_dt_full_withdrawAMT(Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
            'money_balance = full_withdraw_AMT - CDbl(get_dt_payPrinmoney(txt_acc_no.Text, business_day))
            money_prin_pay = percent_prinpay
            money_balance_1 = money_balance
            Accrued_Interest = FormatNumber((compound_thor_spread1 / 100) * money_balance * (Observation_Period / 365), 5)

            If calc_business_firstdate.Value <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date.Value = business_day Or calc_business_firstdate.Value = business_day Then
                    Daily_Accrued = Accrued_Interest
                    If compound_thor_spread1 = 0 Then
                        rate_sent_cbs = 0

                    Else
                        rate_sent_cbs = compound_thor_spread1

                    End If

                Else
                    If Accrued_Interest = 0 Then
                        Daily_Accrued = 0
                    Else
                        Daily_Accrued = FormatNumber(Accrued_Interest - CDbl(dt_Result_CBS(b - 1)("Accrued_Interest").ToString), 5)

                    End If

                    If compound_thor_spread1 = 0 Then
                        rate_sent_cbs = 0

                    Else
                        rate_sent_cbs = calc_rate_cbs(compound_thor_spread1, CDbl(dt_Result_CBS(b - 1)("Compounded_THOR_Spread").ToString), CInt(dt_Result_CBS(b - 1)("Observation_Period").ToString))

                    End If

                End If
            Else
                If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date.Value = business_day Then
                    Daily_Accrued = Accrued_Interest
                    If compound_thor_spread1 = 0 Then
                        rate_sent_cbs = 0

                    Else
                        rate_sent_cbs = compound_thor_spread1

                    End If

                Else
                    If Accrued_Interest = 0 Then
                        Daily_Accrued = 0
                    Else
                        Daily_Accrued = FormatNumber(Accrued_Interest - CDbl(dt_Result_CBS(b - 1)("Accrued_Interest").ToString), 5)

                    End If

                    If compound_thor_spread1 = 0 Then
                        rate_sent_cbs = 0

                    Else
                        rate_sent_cbs = calc_rate_cbs(compound_thor_spread1, CDbl(dt_Result_CBS(b - 1)("Compounded_THOR_Spread").ToString), CInt(dt_Result_CBS(b - 1)("Observation_Period").ToString))

                    End If

                End If
            End If

            daily_accured_cbs = calc_daily_accrued_cbs(rate_sent_cbs, money_balance)


            If Accrued_Interest <> 0 Then
                If Utility.clscheckDatetime.ConvertDateDBTh(CDate(business_day)) = Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date.Value)) Then
                    pay_interest = FormatNumber(CDbl(dt_Result_CBS.Rows(b - 1)("Accrued_Interest_real").ToString), 5)
                    Accrued_Interest_real = FormatNumber(Accrued_Interest_real + Daily_Accrued - pay_interest, 5)
                    Accrued_Interest_real_CBS = FormatNumber(Accrued_Interest_real_CBS + daily_accured_cbs - pay_interest, 5)

                Else
                    pay_interest = 0
                    Accrued_Interest_real = FormatNumber(Accrued_Interest_real + Daily_Accrued, 5)
                    Accrued_Interest_real_CBS = FormatNumber(Accrued_Interest_real_CBS + daily_accured_cbs - pay_interest, 5)

                End If

            Else
                pay_interest = 0
                Accrued_Interest_real = 0
                Accrued_Interest_real_CBS = 0
            End If

            Accrued_Interest_real_1 = Accrued_Interest_real
            Accrued_Interest_real_CBS_1 = Accrued_Interest_real_CBS
            calc_recheck_cbs_1 = calc_recheck_cbs(Daily_Accrued, daily_accured_cbs)

            dt_Result_CBS.Rows.Add(b,
                                day_th,
                                business_day,
                                String.Format("{0:0.00000}", compound_thor_spread1),
                                "1",
                                Observation_Period,
                                String.Format("{0:#,##0.00000}", 0),
                                String.Format("{0:#,##0.00000}", Accrued_Interest),
                                String.Format("{0:#,##0.00000}", Daily_Accrued),
                                String.Format("{0:#,##0.00000}", Accrued_Interest_real_1),
                                String.Format("{0:#,##0.00000}", pay_interest),
                                String.Format("{0:#,##0.00000}", 0),
                                String.Format("{0:#,##0.00000}", money_balance_1),
                                String.Format("{0:#,##0.00000}", rate_sent_cbs),
                                String.Format("{0:#,##0.00000}", daily_accured_cbs),
                                String.Format("{0:#,##0.00000}", Accrued_Interest_real_CBS_1),
                                String.Format("{0:#,##0.00000}", calc_recheck_cbs_1)
            )

            business_day = CDate(business_day).AddDays(1)
            b += 1

        End While


        '================================================================================
        '================== Export Excel ==================
        If dt_Result_Daily_Accrued.Rows.Count > 0 Then
            Using package = New ExcelPackage()
                Dim workbook = package.Workbook




                Dim Result_Daily_Accrued = workbook.Worksheets.Add("Result_Daily_Accrued")

                '*** FONT
                Result_Daily_Accrued.Cells("A1:Q1").Style.Font.Size = 14
                Result_Daily_Accrued.Cells("A1:Q1").Style.Font.Name = "TH SarabunPSK"
                Result_Daily_Accrued.Cells("A1:Q1").Style.Font.Bold = True
                Result_Daily_Accrued.Cells("A1:Q1").Style.VerticalAlignment = ExcelVerticalAlignment.Center
                Result_Daily_Accrued.Cells("A1:Q1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                Result_Daily_Accrued.Cells("A1:Q1").Style.WrapText = True



                '*** เนื้อหาส่วนหัว    
                '*** Column Detail
                Result_Daily_Accrued.Cells("A1:Q1").Style.Border.Top.Style = ExcelBorderStyle.Thin
                Result_Daily_Accrued.Cells("A1:Q1").Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                Result_Daily_Accrued.Cells("A1:Q1").Style.Border.Left.Style = ExcelBorderStyle.Thin
                Result_Daily_Accrued.Cells("A1:Q1").Style.Border.Right.Style = ExcelBorderStyle.Thin
                Result_Daily_Accrued.Cells("A1:Q1").Style.Border.Top.Color.SetColor(System.Drawing.Color.Black)
                Result_Daily_Accrued.Cells("A1:Q1").Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black)
                Result_Daily_Accrued.Cells("A1:Q1").Style.Border.Left.Color.SetColor(System.Drawing.Color.Black)
                Result_Daily_Accrued.Cells("A1:Q1").Style.Border.Right.Color.SetColor(System.Drawing.Color.Black)
                Result_Daily_Accrued.Cells("A1").Value = "วัน"
                Result_Daily_Accrued.Cells("B1").Value = "วันทำการ i"
                Result_Daily_Accrued.Cells("C1").Value = "วันทำการ i + 1BD"


                Result_Daily_Accrued.Cells("D1").RichText.Add("THOR").Color = System.Drawing.Color.White
                subscript_text(Result_Daily_Accrued, "D1", "i").Color = System.Drawing.Color.White
                Result_Daily_Accrued.Cells("D1").RichText.Add(" (%)").Color = System.Drawing.Color.White

                Result_Daily_Accrued.Cells("E1").RichText.Add("จำนวนวันปฏิทินที่ใช้ THOR").Color = System.Drawing.Color.White
                subscript_text(Result_Daily_Accrued, "E1", "i").Color = System.Drawing.Color.White
                Result_Daily_Accrued.Cells("E1").RichText.Add(" (n").Color = System.Drawing.Color.White
                subscript_text(Result_Daily_Accrued, "E1", "i").Color = System.Drawing.Color.White



                Result_Daily_Accrued.Cells("F1").Value = "Accrued Daily Compounding (No Rounding)"
                Result_Daily_Accrued.Cells("G1").Value = "จำนวนวันปฏิทินสะสมใน Observation Period"

                Result_Daily_Accrued.Cells("H1").RichText.Add("Compounded THOR")
                subscript_text(Result_Daily_Accrued, "H1", "i_๐")
                superscript_text(Result_Daily_Accrued, "H1", "1 ")
                Result_Daily_Accrued.Cells("H1").RichText.Add("(Obs. Period)")

                Result_Daily_Accrued.Cells("I1").RichText.Add("Compounded THOR")
                subscript_text(Result_Daily_Accrued, "I1", "i_๐")
                Result_Daily_Accrued.Cells("I1").RichText.Add(" + Spread (Obs. Period)")



                Result_Daily_Accrued.Cells("J1").Value = "จำนวนวันปฏิทินสะสมในงวดดอกเบี้ย (Accrual Period)"

                Result_Daily_Accrued.Cells("K1").RichText.Add("ดอกเบี้ยค้างรับ (Accrued Interest ถึงวันทำการที่ i)").Color = System.Drawing.Color.White
                superscript_text(Result_Daily_Accrued, "K1", "2").Color = System.Drawing.Color.White


                Result_Daily_Accrued.Cells("L1").Value = "ดอกเบี้ยค้างรับรายวัน (Daily Accrued)"
                Result_Daily_Accrued.Cells("M1").Value = "ดอกเบี้ยค้างรับสะสมที่แท้จริง"
                Result_Daily_Accrued.Cells("N1").Value = "ดอกเบี้ยที่ต้องชำระ"
                Result_Daily_Accrued.Cells("O1").Value = "ยอดเงินคงเหลือ"
                Result_Daily_Accrued.Cells("P1").Value = "เงินต้นที่ต้องชำระ"
                Result_Daily_Accrued.Cells("Q1").Value = "เงินกู้ที่เบิก"

                Dim startRows As Integer = 2
                For z As Integer = 0 To dt_Result_Daily_Accrued.Rows.Count - 1

                    '    '*** font
                    '    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":M" + CStr((z + startRows))).Style.Font.Size = 16
                    '    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":M" + CStr((z + startRows))).Style.Font.Name = "TH SarabunPSK"

                    '*** Data
                    '---- วัน
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows))).Value = dt_Result_Daily_Accrued(z)("day_th").ToString

                    '---- วันทำการ i
                    Result_Daily_Accrued.Cells("B" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    Result_Daily_Accrued.Cells("B" + CStr((z + startRows))).Value = dt_Result_Daily_Accrued(z)("business_day").ToString

                    '---- วันทำการ z + 1BD
                    Result_Daily_Accrued.Cells("C" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    Result_Daily_Accrued.Cells("C" + CStr((z + startRows))).Value = dt_Result_Daily_Accrued(z)("business_day_1").ToString


                    '---- THORi (%)
                    Result_Daily_Accrued.Cells("D" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00000"
                    Result_Daily_Accrued.Cells("D" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    Result_Daily_Accrued.Cells("D" + CStr((z + startRows))).Value = dt_Result_Daily_Accrued(z)("THOR").ToString


                    '---- จำนวนวันปฏิทินที่ใช้ THORi(ni)
                    Result_Daily_Accrued.Cells("E" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    Result_Daily_Accrued.Cells("E" + CStr((z + startRows))).Value = dt_Result_Daily_Accrued(z)("dif_business_day_1-busniess_day").ToString


                    '---- Accrued Daily Compounding (No Rounding)
                    Result_Daily_Accrued.Cells("F" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00000000"
                    Result_Daily_Accrued.Cells("F" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    If dt_Result_Daily_Accrued(z)("Accrued_Daily_Compounding").ToString = "0.00000000" Then
                        Result_Daily_Accrued.Cells("F" + CStr((z + startRows))).Value = ""

                    Else
                        Result_Daily_Accrued.Cells("F" + CStr((z + startRows))).Value = dt_Result_Daily_Accrued(z)("Accrued_Daily_Compounding").ToString

                    End If


                    '---- จำนวนวันปฏิทินสะสมใน Observation Period
                    Result_Daily_Accrued.Cells("G" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    Result_Daily_Accrued.Cells("G" + CStr((z + startRows))).Value = dt_Result_Daily_Accrued(z)("Observation_Period").ToString


                    '---- Compounded THORi_o1 (Obs. Period)
                    Result_Daily_Accrued.Cells("H" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00000"
                    Result_Daily_Accrued.Cells("H" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    If dt_Result_Daily_Accrued(z)("compound_thor").ToString = "0.00000" Then
                        Result_Daily_Accrued.Cells("H" + CStr((z + startRows))).Value = ""
                        Result_Daily_Accrued.Cells("I" + CStr((z + startRows))).Value = ""
                        Result_Daily_Accrued.Cells("J" + CStr((z + startRows))).Value = ""
                        Result_Daily_Accrued.Cells("K" + CStr((z + startRows))).Value = ""
                        Result_Daily_Accrued.Cells("L" + CStr((z + startRows))).Value = ""
                        Result_Daily_Accrued.Cells("M" + CStr((z + startRows))).Value = ""
                        Result_Daily_Accrued.Cells("N" + CStr((z + startRows))).Value = ""

                    Else
                        Result_Daily_Accrued.Cells("H" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00000}", CDbl(dt_Result_Daily_Accrued(z)("compound_thor").ToString))
                        Result_Daily_Accrued.Cells("I" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00000}", CDbl(dt_Result_Daily_Accrued(z)("compound_thor_spread").ToString))
                        Result_Daily_Accrued.Cells("J" + CStr((z + startRows))).Value = dt_Result_Daily_Accrued(z)("Accrual_Period").ToString
                        Result_Daily_Accrued.Cells("K" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_Daily_Accrued(z)("Accrued_Interest").ToString))
                        Result_Daily_Accrued.Cells("L" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_Daily_Accrued(z)("Daily_Accrued").ToString))
                        Result_Daily_Accrued.Cells("M" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_Daily_Accrued(z)("Accrued_Interest_real").ToString))
                        Result_Daily_Accrued.Cells("N" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_Daily_Accrued(z)("pay_interest").ToString))

                    End If


                    '---- Compounded THORi_o + Spread (Obs. Period)
                    Result_Daily_Accrued.Cells("I" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00000"
                    Result_Daily_Accrued.Cells("I" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right


                    '---- จำนวนวันปฏิทินสะสมในงวดดอกเบี้ย (Accrual Period)
                    Result_Daily_Accrued.Cells("J" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center


                    '---- ดอกเบี้ยค้างรับ (Accrued Interest ถึงวันทำการที่ i)^2
                    Result_Daily_Accrued.Cells("K" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_Daily_Accrued.Cells("K" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    '---- ดอกเบี้ยค้างรับรายวัน (Daily Accrued)
                    Result_Daily_Accrued.Cells("L" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_Daily_Accrued.Cells("L" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    '---- ดอกเบี้ยค้างรับสะสมที่แท้จริง
                    Result_Daily_Accrued.Cells("M" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_Daily_Accrued.Cells("M" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    '---- ดอกเบี้ยที่ต้องชำระ
                    Result_Daily_Accrued.Cells("N" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_Daily_Accrued.Cells("N" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right



                    If Utility.clscheckDatetime.ConvertDateDBTh(CDate(dt_Result_Daily_Accrued(z)("business_day").ToString)) >= Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate.Value)) Then
                        Result_Daily_Accrued.Cells("O" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_Daily_Accrued(z)("money_balance").ToString))
                        Result_Daily_Accrued.Cells("P" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_Daily_Accrued(z)("money_prin_pay").ToString))
                        Result_Daily_Accrued.Cells("Q" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_Daily_Accrued(z)("money_withdraw").ToString))

                    Else
                        Result_Daily_Accrued.Cells("O" + CStr((z + startRows))).Value = ""
                        Result_Daily_Accrued.Cells("P" + CStr((z + startRows))).Value = ""
                        Result_Daily_Accrued.Cells("Q" + CStr((z + startRows))).Value = ""

                    End If




                    '---- ยอดเงินคงเหลือ
                    Result_Daily_Accrued.Cells("O" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_Daily_Accrued.Cells("O" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right


                    '---- เงินต้นที่ต้องชำระ
                    Result_Daily_Accrued.Cells("P" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_Daily_Accrued.Cells("P" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right


                    '---- เงินกู้ที่เบิก
                    Result_Daily_Accrued.Cells("Q" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_Daily_Accrued.Cells("Q" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right


                    '*** Border
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":Q" + CStr((z + startRows))).Style.Border.Top.Style = ExcelBorderStyle.Thin
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":Q" + CStr((z + startRows))).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":Q" + CStr((z + startRows))).Style.Border.Left.Style = ExcelBorderStyle.Thin
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":Q" + CStr((z + startRows))).Style.Border.Right.Style = ExcelBorderStyle.Thin
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":Q" + CStr((z + startRows))).Style.Border.Top.Color.SetColor(System.Drawing.Color.Black)
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":Q" + CStr((z + startRows))).Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black)
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":Q" + CStr((z + startRows))).Style.Border.Left.Color.SetColor(System.Drawing.Color.Black)
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":Q" + CStr((z + startRows))).Style.Border.Right.Color.SetColor(System.Drawing.Color.Black)

                    '==== font
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":Q" + CStr((z + startRows))).Style.Font.Size = 14
                    Result_Daily_Accrued.Cells("A" + CStr((z + startRows)) + ":Q" + CStr((z + startRows))).Style.Font.Name = "TH SarabunPSK"
                Next

                Result_Daily_Accrued.Cells("A1:Q1").Style.Fill.PatternType = ExcelFillStyle.Solid
                Result_Daily_Accrued.Cells("A1:G1").Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#1F4E78"))
                Result_Daily_Accrued.Cells("A1:G1").Style.Font.Color.SetColor(System.Drawing.Color.White)
                Result_Daily_Accrued.Cells("H1:J1").Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFD966"))
                Result_Daily_Accrued.Cells("K1:Q1").Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#1F4E78"))
                Result_Daily_Accrued.Cells("K1:Q1").Style.Font.Color.SetColor(System.Drawing.Color.White)


                '*** autofit
                Result_Daily_Accrued.Cells(Result_Daily_Accrued.Dimension.Address).AutoFitColumns()
                '=======================================================================================
                '===================================Result_CBS================================================
                Dim Result_CBS = workbook.Worksheets.Add("Result_CBS")

                '*** FONT
                Result_CBS.Cells("A1:P1").Style.Font.Size = 14
                Result_CBS.Cells("A1:P1").Style.Font.Name = "TH SarabunPSK"
                Result_CBS.Cells("A1:P1").Style.Font.Bold = True
                Result_CBS.Cells("A1:P1").Style.VerticalAlignment = ExcelVerticalAlignment.Center
                Result_CBS.Cells("A1:P1").Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                Result_CBS.Cells("A1:P1").Style.WrapText = True



                '*** เนื้อหาส่วนหัว    
                '*** Column Detail
                Result_CBS.Cells("A1:P1").Style.Border.Top.Style = ExcelBorderStyle.Thin
                Result_CBS.Cells("A1:P1").Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                Result_CBS.Cells("A1:P1").Style.Border.Left.Style = ExcelBorderStyle.Thin
                Result_CBS.Cells("A1:P1").Style.Border.Right.Style = ExcelBorderStyle.Thin
                Result_CBS.Cells("A1:P1").Style.Border.Top.Color.SetColor(System.Drawing.Color.Black)
                Result_CBS.Cells("A1:P1").Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black)
                Result_CBS.Cells("A1:P1").Style.Border.Left.Color.SetColor(System.Drawing.Color.Black)
                Result_CBS.Cells("A1:P1").Style.Border.Right.Color.SetColor(System.Drawing.Color.Black)

                Result_CBS.Cells("A1").Value = "วัน"
                Result_CBS.Cells("B1").Value = "วันที่"

                Result_CBS.Cells("C1").RichText.Add("Compounded THOR").Color = System.Drawing.Color.White
                subscript_text(Result_CBS, "C1", "i_๐").Color = System.Drawing.Color.White
                Result_CBS.Cells("C1").RichText.Add(" + Spread (Obs. Period)").Color = System.Drawing.Color.White

                Result_CBS.Cells("D1").Value = "จำนวนวัน"
                Result_CBS.Cells("E1").Value = "จำนวนวันสะสม"
                Result_CBS.Cells("F1").Value = "เงินกู้ที่เบิก"

                Result_CBS.Cells("G1").RichText.Add("ดอกเบี้ยค้างรับ (Accrued Interest ถึงวันทำการที่ i)").Color = System.Drawing.Color.White
                superscript_text(Result_CBS, "G1", "2").Color = System.Drawing.Color.White

                Result_CBS.Cells("H1").Value = "ดอกเบี้ยค้างรับรายวัน (Daily Accrued)"
                Result_CBS.Cells("I1").Value = "ดอกเบี้ยค้างรับสะสมที่แท้จริง"
                Result_CBS.Cells("J1").Value = "ดอกเบี้ยที่ต้องชำระ"
                Result_CBS.Cells("K1").Value = "เงินต้นที่ต้องชำระ"
                Result_CBS.Cells("L1").Value = "ยอดเงินต้นคงเหลือ"
                Result_CBS.Cells("M1").Value = "อัตราดอกเบี้ยเตรียมนำส่ง CBS สูตร : ดบ.วันนี้ + ((ดบ.วันนี้ - ดบ.เมื่อวาน) * จำนวนวันที่ผ่านมา)"
                Result_CBS.Cells("N1").Value = "ดอกเบี้ยค้างรับรายวัน (Daily Accured) บน CBS"
                Result_CBS.Cells("O1").Value = "ดอกเบี้ยค้างรับสะสมบน CBS"
                Result_CBS.Cells("P1").Value = "ReCheck"





                For z As Integer = 0 To dt_Result_CBS.Rows.Count - 1

                    '*** font
                    Result_CBS.Cells("A" + CStr((z + startRows)) + ":P" + CStr((z + startRows))).Style.Font.Size = 14
                    Result_CBS.Cells("A" + CStr((z + startRows)) + ":P" + CStr((z + startRows))).Style.Font.Name = "TH SarabunPSK"

                    '*** Data
                    '---- วัน
                    Result_CBS.Cells("A" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    Result_CBS.Cells("A" + CStr((z + startRows))).Value = dt_Result_CBS(z)("day_th").ToString

                    '---- วันที่
                    Result_CBS.Cells("B" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    Result_CBS.Cells("B" + CStr((z + startRows))).Value = dt_Result_CBS(z)("busniess_day").ToString

                    '---- Compounded THORi_๐ + Spread (Obs. Period)
                    Result_CBS.Cells("F" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00000"
                    Result_CBS.Cells("C" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    If dt_Result_CBS(z)("Compounded_THOR_Spread").ToString = "0.00000" Then
                        Result_CBS.Cells("C" + CStr((z + startRows))).Value = ""
                        Result_CBS.Cells("G" + CStr((z + startRows))).Value = ""
                        Result_CBS.Cells("H" + CStr((z + startRows))).Value = ""
                        Result_CBS.Cells("I" + CStr((z + startRows))).Value = ""
                        Result_CBS.Cells("J" + CStr((z + startRows))).Value = ""
                        Result_CBS.Cells("M" + CStr((z + startRows))).Value = ""
                        Result_CBS.Cells("N" + CStr((z + startRows))).Value = ""
                        Result_CBS.Cells("O" + CStr((z + startRows))).Value = ""
                        Result_CBS.Cells("P" + CStr((z + startRows))).Value = ""

                    Else
                        Result_CBS.Cells("C" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00000}", CDbl(dt_Result_CBS(z)("Compounded_THOR_Spread").ToString))
                        Result_CBS.Cells("G" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_CBS(z)("Accrued_Interest").ToString))
                        Result_CBS.Cells("H" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_CBS(z)("Daily_Accrued").ToString))
                        Result_CBS.Cells("I" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_CBS(z)("Accrued_Interest_real").ToString))
                        Result_CBS.Cells("J" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_CBS(z)("pay_interest").ToString))
                        Result_CBS.Cells("M" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00000}", CDbl(dt_Result_CBS(z)("rate_cbs").ToString))
                        Result_CBS.Cells("N" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_CBS(z)("Daily_Accrued_CBS").ToString))
                        Result_CBS.Cells("O" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_CBS(z)("Accrued_Interest_real_CBS").ToString))
                        Result_CBS.Cells("P" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_CBS(z)("Recheck").ToString))

                    End If


                    '---- จำนวนวัน
                    Result_CBS.Cells("D" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    Result_CBS.Cells("D" + CStr((z + startRows))).Value = dt_Result_CBS(z)("dif_day").ToString


                    '---- จำนวนวันสะสม
                    Result_CBS.Cells("E" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    Result_CBS.Cells("E" + CStr((z + startRows))).Value = dt_Result_CBS(z)("Observation_Period").ToString


                    '---- เงินกู้ที่เบิก
                    Result_CBS.Cells("F" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_CBS.Cells("F" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    Result_CBS.Cells("F" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_CBS(z)("money_withdraw").ToString))


                    '---- ดอกเบี้ยค้างรับ (Accrued Interest ถึงวันทำการที่ i)2
                    Result_CBS.Cells("G" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_CBS.Cells("G" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right


                    '---- ดอกเบี้ยค้างรับรายวัน (Daily Accrued)
                    Result_CBS.Cells("H" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_CBS.Cells("H" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right


                    '---- ดอกเบี้ยค้างรับสะสมที่แท้จริง
                    Result_CBS.Cells("I" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_CBS.Cells("I" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right


                    '---- ดอกเบี้ยที่ต้องชำระ
                    Result_CBS.Cells("J" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_CBS.Cells("J" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right




                    '---- เงินต้นที่ต้องชำระ
                    Result_CBS.Cells("K" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_CBS.Cells("K" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    Result_CBS.Cells("K" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_CBS(z)("money_prin_pay").ToString))


                    '---- ยอดเงินต้นคงเหลือ
                    Result_CBS.Cells("L" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_CBS.Cells("L" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right
                    Result_CBS.Cells("L" + CStr((z + startRows))).Value = String.Format("{0:#,##0.00}", CDbl(dt_Result_CBS(z)("money_balance").ToString))

                    '---- อัตราดอกเบี้ยเตรียมนำส่ง CBS สูตร : ดบ.วันนี้ + ((ดบ.วันนี้ - ดบ.เมื่อวาน) * จำนวนวันที่ผ่านมา)
                    Result_CBS.Cells("M" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00000"
                    Result_CBS.Cells("M" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    '---- ดอกเบี้ยค้างรับรายวัน (Daily Accured) บน CBS
                    Result_CBS.Cells("N" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_CBS.Cells("N" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    '---- ดอกเบี้ยค้างรับสะสมบน CBS
                    Result_CBS.Cells("O" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_CBS.Cells("O" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right

                    '---- ReCheck
                    Result_CBS.Cells("P" + CStr((z + startRows))).Style.Numberformat.Format = "#,##0.00"
                    Result_CBS.Cells("P" + CStr((z + startRows))).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right



                    '*** Border
                    Result_CBS.Cells("A" + CStr((z + startRows)) + ":P" + CStr((z + startRows))).Style.Border.Top.Style = ExcelBorderStyle.Thin
                    Result_CBS.Cells("A" + CStr((z + startRows)) + ":P" + CStr((z + startRows))).Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                    Result_CBS.Cells("A" + CStr((z + startRows)) + ":P" + CStr((z + startRows))).Style.Border.Left.Style = ExcelBorderStyle.Thin
                    Result_CBS.Cells("A" + CStr((z + startRows)) + ":P" + CStr((z + startRows))).Style.Border.Right.Style = ExcelBorderStyle.Thin
                    Result_CBS.Cells("A" + CStr((z + startRows)) + ":P" + CStr((z + startRows))).Style.Border.Top.Color.SetColor(System.Drawing.Color.Black)
                    Result_CBS.Cells("A" + CStr((z + startRows)) + ":P" + CStr((z + startRows))).Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black)
                    Result_CBS.Cells("A" + CStr((z + startRows)) + ":P" + CStr((z + startRows))).Style.Border.Left.Color.SetColor(System.Drawing.Color.Black)
                    Result_CBS.Cells("A" + CStr((z + startRows)) + ":P" + CStr((z + startRows))).Style.Border.Right.Color.SetColor(System.Drawing.Color.Black)


                Next

                Result_CBS.Cells("A1:P1").Style.Fill.PatternType = ExcelFillStyle.Solid
                Result_CBS.Cells("A1:L1").Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#1F4E78"))
                Result_CBS.Cells("A1:P1").Style.Font.Color.SetColor(System.Drawing.Color.White)
                Result_CBS.Cells("N1:O1").Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#9BC2E6"))
                Result_CBS.Cells("P1").Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#1F4E78"))


                '*** autofit
                Result_CBS.Cells(Result_CBS.Dimension.Address).AutoFitColumns()
                '=======================================================================================
                Dim filename As String


                filename = "Result_" + txt_acc_no.Text.Trim + "_" + Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now) + ".xlsx"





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
    Public Function subscript_text(sheet As ExcelWorksheet, cell As String, input_text As String) As ExcelRichText
        Dim str_text = sheet.Cells(cell).RichText.Add(input_text)
        str_text.VerticalAlign = ExcelVerticalAlignmentFont.Subscript
        Return str_text
    End Function
    Public Function superscript_text(sheet As ExcelWorksheet, cell As String, input_text As String) As ExcelRichText
        Dim str_text = sheet.Cells(cell).RichText.Add(input_text)
        str_text.VerticalAlign = ExcelVerticalAlignmentFont.Superscript
        Return str_text
    End Function
    Public Function get_dt_payPrinmoney(acc As String, business_day As String) As String
        Dim sum_prin_payment As String
        Dim dt_pay As New System.Data.DataTable
        Dim param_pay As SqlParameter() = New SqlParameter(2) {}



        Dim strsql_pay As [String] = "select " &
                                    "a.AccountNo, " &
                                    "sum(PercentPayment) sum_prin_payment " &
                                    "from " &
                                    "( " &
                                    "select  " &
                                    " AccountNo,  " &
                                    " PaymentDate,  " &
                                    "isnull(PercentPayment,0) PercentPayment    " &
                                    " from THOR_PayPrincipleInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and PaymentDate <= @PaymentDate) a " &
                                    " group by AccountNo "


        param_pay(0) = New SqlParameter("@AccountNo", acc)
        param_pay(1) = New SqlParameter("@PaymentDate", clscheckDatetime.ConvertDateDBTh(CDate(business_day)))

        dt_pay = DatabaseConn.getData(strsql_pay, param_pay)

        If dt_pay.Rows.Count > 0 Then

            sum_prin_payment = dt_pay.Rows(0)("sum_prin_payment").ToString

        Else
            sum_prin_payment = "0"
        End If
        Return sum_prin_payment
    End Function
    Public Function get_dt_date_prin_pay(acc As String) As System.Data.DataTable


        Dim dt_pay As New System.Data.DataTable
        Dim param_pay As SqlParameter() = New SqlParameter(3) {}

        Dim strsql_pay As [String] = "select " &
                                    "case when PaymentDate is null " &
                                    "then ''   " &
                                    "else right(isnull(PaymentDate,''),2)+'/'+SUBSTRING(isnull(PaymentDate,''),5,2)+'/'+LEFT(isnull(PaymentDate,''),4) end as PaymentDate, " &
                                    "isnull(PercentPayment,0) PercentPayment " &
                                    " from THOR_PayPrincipleInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and PaymentDate between @PaymentDate1 and @PaymentDate2 "

        param_pay(0) = New SqlParameter("@AccountNo", acc)
        param_pay(1) = New SqlParameter("@PaymentDate1", Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate.Value)))
        param_pay(2) = New SqlParameter("@PaymentDate2", Utility.clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date.Value)))

        dt_pay = DatabaseConn.getData(strsql_pay, param_pay)
        Dim backword_date As String
        If dt_pay.Rows.Count > 0 Then

            For i As Integer = 0 To dt_pay.Rows.Count - 1
                backword_date = CalculateBusinessDaysFromInputDate_backword(CDate(dt_pay.Rows(i)("PaymentDate").ToString), CInt(txt_shift.Text))

                dt_date_prinpay.Rows.Add(i,
                                         dt_pay.Rows(i)("PaymentDate").ToString,
                                         backword_date,
                                         dt_pay.Rows(i)("PercentPayment").ToString
                )
            Next


        End If
    End Function
    Protected Sub txt_last_bal_TextChanged(sender As Object, e As EventArgs) Handles txt_last_bal.TextChanged
        Try
            txt_last_bal.Text = String.Format("{0:#,##0.00}", CDbl(txt_last_bal.Text))

        Catch ex As Exception
            txt_last_bal.Text = ""

        End Try
    End Sub
    Protected Sub txt_last_int_TextChanged(sender As Object, e As EventArgs) Handles txt_last_int.TextChanged
        Try
            txt_last_int.Text = String.Format("{0:#,##0.00}", CDbl(txt_last_int.Text))

        Catch ex As Exception
            txt_last_int.Text = ""

        End Try
    End Sub
    Public Function get_2_dec(number As Double) As Double

        number = Math.Truncate(number * 100) / 100


        Return number
    End Function
    Function IsLeapYear(year As Integer) As Boolean
        If year Mod 4 = 0 Then
            If year Mod 100 = 0 Then
                If year Mod 400 = 0 Then
                    Return True ' Divisible by 400, leap year
                Else
                    Return False ' Divisible by 100 but not by 400, not a leap year
                End If
            Else
                Return True ' Divisible by 4 but not by 100, leap year
            End If
        Else
            Return False ' Not divisible by 4, not a leap year
        End If
    End Function

    Protected Sub txt_startCalc_date_TextChanged(sender As Object, e As EventArgs) Handles txt_startCalc_date.TextChanged
        Try
            If CDate(txt_startCalc_date.Text) > CDate(txt_endCalc_date.Text) Then
                ErrorMessage_error(Me, "", "วันที่เริ่มต้นคำนวณ ต้องมีค่าน้อยกว่าหรือเท่ากับวันที่สิ้นสุดการคำนวณ", "", "error")
                txt_startCalc_date.Text = Utility.clscheckDatetime.ConvertDateDBToShowTH(Date.Now.Date)
                txt_endCalc_date.Text = Utility.clscheckDatetime.ConvertDateDBToShowTH(Date.Now.Date)
                Exit Sub
            End If
        Catch ex As Exception

        End Try

    End Sub
    Protected Sub txt_endCalc_date_TextChanged(sender As Object, e As EventArgs) Handles txt_endCalc_date.TextChanged
        Try
            If CDate(txt_startCalc_date.Text) > CDate(txt_endCalc_date.Text) Then
                ErrorMessage_error(Me, "", "วันที่เริ่มต้นคำนวณ ต้องมีค่าน้อยกว่าหรือเท่ากับวันที่สิ้นสุดการคำนวณ", "", "error")
                txt_startCalc_date.Text = Utility.clscheckDatetime.ConvertDateDBToShowTH(Date.Now.Date)
                txt_endCalc_date.Text = Utility.clscheckDatetime.ConvertDateDBToShowTH(Date.Now.Date)
                Exit Sub
            End If
        Catch ex As Exception

        End Try

    End Sub
End Class
