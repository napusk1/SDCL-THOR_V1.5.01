
Imports System.Data
Imports System.Data.SqlClient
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
    'Private Sub cal_prinpay()

    'End Sub
    Private Sub initddl_pay_day()
        ddl_pay_day.Items.Clear()
        ddl_pay_day.Items.Add(New ListItem("กรุณาเลือก", "0"))
        ddl_pay_day.Items.Add(New ListItem("ระบุวันที่", "AD"))
        ddl_pay_day.Items.Add(New ListItem("ทุกสิ้นเดือน", "EM"))
    End Sub
    Private Sub initddl_pay_rorb_money_month()
        Dim dt As DataTable = Nothing
        ddl_pay_rorb_money.Items.Clear()
        '*** Default Value ***'
        ddl_pay_rorb_money.Items.Add(New ListItem("กรุณาเลือก", "0"))
        Dim ddl_value As String
        For i As Integer = 1 To 12
            'If CStr(i).Length = 1 Then
            '    ddl_value = "0" + CStr(i)
            'Else
            '    ddl_value = CStr(i)
            'End If
            ddl_value = CStr(i)
            ddl_pay_rorb_money.Items.Add(New ListItem(ddl_value, ddl_value))
        Next
    End Sub
    Private Sub initddl_pay_rorb_money_day()
        Dim dt As DataTable = Nothing
        ddl_pay_rorb_money.Items.Clear()
        '*** Default Value ***'
        ddl_pay_rorb_money.Items.Add(New ListItem("กรุณาเลือก", "0"))
        Dim ddl_value As String
        For i As Integer = CInt(ddl_pay_rorb_int.SelectedValue) To CInt(ddl_pay_rorb_int.SelectedValue) * 6 Step CInt(ddl_pay_rorb_int.SelectedValue)
            'If CStr(i).Length = 1 Then
            '    ddl_value = "0" + CStr(i)
            'Else
            '    ddl_value = CStr(i)
            'End If
            ddl_value = CStr(i)
            ddl_pay_rorb_money.Items.Add(New ListItem(ddl_value, ddl_value))
        Next

        'For i As Integer = 1 To 27
        '    'If CStr(i).Length = 1 Then
        '    '    ddl_value = "0" + CStr(i)
        '    'Else
        '    '    ddl_value = CStr(i)
        '    'End If
        '    ddl_value = CStr(i)
        '    ddl_pay_rorb_money.Items.Add(New ListItem(ddl_value, ddl_value))
        'Next

    End Sub
    Private Sub initddl_pay_rorb_int_month()
        Dim dt As DataTable = Nothing
        ddl_pay_rorb_int.Items.Clear()
        '*** Default Value ***'
        'ddl_type_loan.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        Dim ddl_value As String
        For i As Integer = 1 To 12
            'If CStr(i).Length = 1 Then
            '    ddl_value = "0" + CStr(i)
            'Else
            '    ddl_value = CStr(i)
            'End If
            ddl_value = CStr(i)
            ddl_pay_rorb_int.Items.Add(New ListItem(ddl_value, ddl_value))
        Next
    End Sub
    Private Sub initddl_pay_rorb_int_day()
        Dim dt As DataTable = Nothing
        ddl_pay_rorb_int.Items.Clear()
        '*** Default Value ***'
        'ddl_type_loan.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        Dim ddl_value As String
        For i As Integer = 1 To 27
            'If CStr(i).Length = 1 Then
            '    ddl_value = "0" + CStr(i)
            'Else
            '    ddl_value = CStr(i)
            'End If
            ddl_value = CStr(i)
            ddl_pay_rorb_int.Items.Add(New ListItem(ddl_value, ddl_value))
        Next
    End Sub
    Private Sub initddl_pay_date()
        Dim dt As DataTable = Nothing
        ddl_pay_date.Items.Clear()
        ddl_pay_date.Items.Add(New ListItem("กรุณาเลือก", "0"))
        '*** Default Value ***'
        'ddl_type_loan.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        Dim ddl_value As String
        For i As Integer = 1 To 30
            'If CStr(i).Length = 1 Then
            '    ddl_value = "0" + CStr(i)
            'Else
            '    ddl_value = CStr(i)
            'End If
            ddl_value = CStr(i)
            ddl_pay_date.Items.Add(New ListItem(ddl_value, ddl_value))
        Next
    End Sub
    Private Sub initDDL_THOR_ComputeMethod()
        Dim sqlstr As String = ""
        Dim dt As DataTable = Nothing

        sqlstr = "select isnull(MethodCode,'') MethodCode,isnull(MethodName,'') MethodName from THOR_ComputeMethod order by MethodCode"
        dt = clsCommand.SQL_exec(sqlstr)
        ddl_way_cal.Items.Clear()
        '*** Default Value ***'
        ddl_way_cal.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        For Each datar In dt.Rows
            ddl_way_cal.Items.Add(New ListItem(datar.Item("MethodName").ToString(), datar.Item("MethodCode").ToString()))
        Next
    End Sub
    Private Sub initDDL_THOR_way_withdraw()
        Dim sqlstr As String = ""
        Dim dt As DataTable = Nothing

        sqlstr = "select isnull(MethodWithdrawCode,'') MethodWithdrawCode,isnull(MethodWithdrawName,'') MethodWithdrawName from THOR_WithdrawMethod order by MethodWithdrawCode"
        dt = clsCommand.SQL_exec(sqlstr)
        ddl_way_withdraw.Items.Clear()
        '*** Default Value ***'
        ddl_way_withdraw.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        For Each datar In dt.Rows
            ddl_way_withdraw.Items.Add(New ListItem(datar.Item("MethodWithdrawName").ToString(), datar.Item("MethodWithdrawCode").ToString()))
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
    Private Sub condition_pay_money()

        '===================================ค่าใน วันที่ชำระเงินต้นครั้งแรก (งวดแรก)=======================
        If ddl_rorb_interest.SelectedValue = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน

            If chk_PayPrinLastPeriod.Checked Then
                start_date = CDate(txt_end_prom_date.Text).Date.Day & "/" & CDate(txt_end_prom_date.Text).Date.Month & "/" & CInt(CDate(txt_end_prom_date.Text).Date.Year) + 543

            Else
                If ddl_pay_day.SelectedValue = "AD" Then 'จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ เป็นค่าระบุวันที่
                    'start_date = ddl_pay_date.SelectedValue.ToString & "/" & CDate(txt_start_prom_date.Text).Date.Month & "/" & CInt(CDate(txt_start_prom_date.Text).Date.Year) + 543
                    ' start_date = "1" & "/" & CDate(txt_start_prom_date.Text).Date.Month & "/" & CInt(CDate(txt_start_prom_date.Text).Date.Year) + 543
                    start_date = "1" & "/" & CDate(txt_first_payint.Text).Date.Month & "/" & CInt(CDate(txt_first_payint.Text).Date.Year) + 543

                    'Try
                    '    start_date = CDate(start_date)
                    'Catch ex As Exception
                    '    start_date = CStr(Date.DaysInMonth(CInt(CDate(txt_start_prom_date.Text).Date.Year), CInt(CDate(txt_start_prom_date.Text).Date.Month))) _
                    '& "/" & CDate(txt_start_prom_date.Text).Date.Month & "/" & CInt(CDate(txt_start_prom_date.Text).Date.Year) + 543

                    'End Try


                ElseIf ddl_pay_day.SelectedValue = "EM" Then 'จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ เป็นค่าทุกวันสิ้นเดือน

                    'start_date = CStr(Date.DaysInMonth(CInt(CDate(txt_start_prom_date.Text).Date.Year), CInt(CDate(txt_start_prom_date.Text).Date.Month))) _
                    '& "/" & CDate(txt_start_prom_date.Text).Date.Month & "/" & CInt(CDate(txt_start_prom_date.Text).Date.Year) + 543
                    start_date = CStr(Date.DaysInMonth(CInt(CDate(txt_first_payint.Text).Date.Year), CInt(CDate(txt_first_payint.Text).Date.Month))) _
                    & "/" & CDate(txt_first_payint.Text).Date.Month & "/" & CInt(CDate(txt_first_payint.Text).Date.Year) + 543

                Else 'จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ ไม่ระบุวัน

                    start_date = CDate(txt_first_payint.Text).Date.Day & "/" & CDate(txt_first_payint.Text).Date.Month & "/" & CInt(CDate(txt_first_payint.Text).Date.Year) + 543


                End If
            End If



        Else 'รอบจ่ายดอกเบี้ยเป็นวัน
            ' start_date = CDate(txt_start_date.Text)
            ' start_date = CDate(txt_first_payment.Text)
            start_date = CDate(txt_start_prom_date.Text)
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
            If chk_PayPrinLastPeriod.Checked Then
                for_loop = 1

            Else
                for_loop = Math.Ceiling((((CDate(txt_end_prom_date.Text).Year - CDate(start_date).Year) * 12) + CDate(txt_end_prom_date.Text).Month - CDate(start_date).Month) / CInt(ddl_pay_rorb_money.SelectedValue.ToString))

            End If

        Else
            for_loop = Math.Ceiling(CDbl(DateDiff(DateInterval.Day, CDate(start_date), CDate(txt_end_prom_date.Text))) / CInt(ddl_pay_rorb_money.SelectedValue.ToString))


        End If

        If chk_PayPrinLastPeriod.Checked Then
            If ddl_rorb_interest.SelectedValue = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน

                pay_money = CDate(start_date).AddMonths(CInt(0))
                Dim yearLoop As String = CInt(CDate(pay_money).Date.Year.ToString) + 543
                Dim monthLoop As String = CDate(pay_money).Date.Month.ToString
                Try
                    pay_money = CDate(pay_money).Date.Day.ToString & "/" & CDate(pay_money).Date.Month.ToString & "/" & CInt(CDate(pay_money).Date.Year.ToString) + 543
                    pay_money = CDate(pay_money)
                Catch ex As Exception

                    pay_money = "1" & "/" & monthLoop & "/" & yearLoop

                    pay_money = CStr(Date.DaysInMonth(CInt(CDate(pay_money).Date.Year), CInt(CDate(pay_money).Date.Month))) _
                    & "/" & CDate(pay_money).Date.Month & "/" & CInt(CDate(pay_money).Date.Year.ToString) + 543

                End Try


                If Utility.clscheckDatetime.ConvertDateDBTh(CDate(pay_money)) > Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_end_prom_date.Text)) Then
                    pay_money = txt_end_prom_date.Text
                Else
                    If CInt(CDate(pay_money).Date.Day) < 31 And ddl_pay_day.SelectedValue <> "EM" Then 'ถ้าจ่ายเงินต้นระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31


                        pay_money = CDate(pay_money).Date.Day _
                            & "/" & CDate(pay_money).Date.Month & "/" & CInt(CDate(pay_money).Date.Year) + 543

                    Else 'ถ้าจ่ายเงินต้นทุกวันสิ้นเดือน หรือวันเท่ากับ 31
                        If chk_PayPrinLastPeriod.Checked Then
                            pay_money = txt_end_prom_date.Text
                        Else
                            pay_money = CStr(Date.DaysInMonth(CInt(CDate(pay_money).Date.Year), CInt(CDate(pay_money).Date.Month))) _
                       & "/" & CDate(pay_money).Date.Month & "/" & CInt(CDate(pay_money).Date.Year) + 543
                        End If



                    End If
                End If



                If check_holiday(CDate(pay_money)) Then 'เช็ควันหยุด
                    pay_money_business = CalculateBusinessDays_first_pay_money(CDate(pay_money), 1)
                Else
                    pay_money_business = pay_money
                End If


                'If CDate(pay_money).Date.Month = CDate(pay_money_business).Date.Month Then 'ตรวจสอบว่า business day เลยเดือนหรือไม่
                '    pay_money_modified = pay_money_business
                'Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                '    pay_money_modified = CalculateBusinessDays_modified_following(pay_money_business, 1)
                'End If
                'ตรวจสอบว่า business day เลยเดือนหรือไม่
                If CDate(pay_money).Date.Month = CDate(pay_money_business).Date.Month Or
                    ddl_way_holiday.SelectedValue = "3" Or
                    ddl_way_holiday.SelectedValue = "4" Or
                    ddl_way_holiday.SelectedValue = "5" Then '3 ไม่ปรับวันหยุด 4 following 5 preceding
                    pay_money_modified = pay_money_business

                Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                    If ddl_way_holiday.SelectedValue = "1" Then
                        pay_money_modified = CalculateBusinessDays_modified_following(pay_money_business, 1)
                    ElseIf ddl_way_holiday.SelectedValue = "2" Then
                        pay_money_modified = CalculateBusinessDays_modified_preceding(pay_money_business, 1)
                    End If

                End If


                'Else 'รอบจ่ายดอกเบี้ยเป็นวัน
                '    If i <= CInt(ddl_pay_rorb_money.SelectedValue) Then
                '        'firstdate_pay_money = CDate(start_date).AddDays(CInt(i))
                '        pay_money = CDate(start_date).AddDays(CInt(ddl_pay_rorb_money.SelectedValue.ToString))
                '    Else
                '        If dt_pay_money.Rows.Count > 0 Then
                '            For a As Integer = 0 To dt_pay_money.Rows.Count - 1
                '                pay_money = CalculateBusinessDays_next_for_First_pay_money_day(CDate(dt_pay_money.Rows(a)("not_business_day").ToString), CInt(ddl_pay_rorb_money.SelectedValue.ToString))

                '            Next

                '        End If

                '    End If

                '    If check_holiday(CDate(pay_money)) Then
                '        pay_money_business = CalculateBusinessDays_next_for_First_pay_money_day_business(CDate(pay_money), 1)
                '    Else
                '        pay_money_business = pay_money
                '    End If

                '    pay_money_modified = pay_money_business
            End If




            dt_pay_money.Rows.Add(0,
                pay_money,
                            pay_money_business,
                            pay_money_modified
    )
        Else
            Dim ii As Integer
            start_date = CDate(start_date).AddMonths(-CInt(ddl_pay_rorb_money.SelectedValue.ToString))
            For i As Integer = CInt(ddl_pay_rorb_money.SelectedValue) To CInt(ddl_pay_rorb_money.SelectedValue) * for_loop Step CInt(ddl_pay_rorb_money.SelectedValue)

                If ddl_rorb_interest.SelectedValue = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน


                    pay_money = CDate(start_date).AddMonths(i)
                    Dim yearLoop As String = CInt(CDate(pay_money).Date.Year.ToString) + 543
                    Dim monthLoop As String = CDate(pay_money).Date.Month.ToString
                    Try
                        If i = CInt(ddl_pay_rorb_money.SelectedValue.ToString) Then
                            pay_money = CDate(txt_first_payint.Text).Date.Day.ToString & "/" & CDate(pay_money).Date.Month.ToString & "/" & CInt(CDate(pay_money).Date.Year.ToString) + 543

                        Else
                            pay_money = ddl_pay_date.SelectedValue.ToString & "/" & CDate(pay_money).Date.Month.ToString & "/" & CInt(CDate(pay_money).Date.Year.ToString) + 543

                        End If
                        pay_money = CDate(pay_money)
                    Catch ex As Exception

                        pay_money = "1" & "/" & monthLoop & "/" & yearLoop

                        pay_money = CStr(Date.DaysInMonth(CInt(CDate(pay_money).Date.Year), CInt(CDate(pay_money).Date.Month))) _
                        & "/" & CDate(pay_money).Date.Month & "/" & CInt(CDate(pay_money).Date.Year.ToString) + 543

                    End Try


                    If Utility.clscheckDatetime.ConvertDateDBTh(CDate(pay_money)) > Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_end_prom_date.Text)) Then
                        pay_money = txt_end_prom_date.Text
                    Else
                        If CInt(CDate(pay_money).Date.Day) < 31 And ddl_pay_day.SelectedValue <> "EM" Then 'ถ้าจ่ายเงินต้นระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31


                            pay_money = CDate(pay_money).Date.Day _
                                & "/" & CDate(pay_money).Date.Month & "/" & CInt(CDate(pay_money).Date.Year) + 543

                        Else 'ถ้าจ่ายเงินต้นทุกวันสิ้นเดือน หรือวันเท่ากับ 31
                            If i = CInt(ddl_pay_rorb_money.SelectedValue.ToString) Then
                                pay_money = CDate(txt_first_payint.Text).Date.Day.ToString & "/" & CDate(pay_money).Date.Month.ToString & "/" & CInt(CDate(pay_money).Date.Year.ToString) + 543

                            Else
                                pay_money = CStr(Date.DaysInMonth(CInt(CDate(pay_money).Date.Year), CInt(CDate(pay_money).Date.Month))) _
                                & "/" & CDate(pay_money).Date.Month & "/" & CInt(CDate(pay_money).Date.Year) + 543



                            End If


                        End If
                        End If



                    If check_holiday(CDate(pay_money)) Then 'เช็ควันหยุด
                        pay_money_business = CalculateBusinessDays_first_pay_money(CDate(pay_money), 1)
                    Else
                        pay_money_business = pay_money
                    End If


                    'If CDate(pay_money).Date.Month = CDate(pay_money_business).Date.Month Then 'ตรวจสอบว่า business day เลยเดือนหรือไม่
                    '    pay_money_modified = pay_money_business
                    'Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                    '    pay_money_modified = CalculateBusinessDays_modified_following(pay_money_business, 1)
                    'End If
                    'ตรวจสอบว่า business day เลยเดือนหรือไม่
                    If CDate(pay_money).Date.Month = CDate(pay_money_business).Date.Month Or
                        ddl_way_holiday.SelectedValue = "3" Or
                        ddl_way_holiday.SelectedValue = "4" Or
                        ddl_way_holiday.SelectedValue = "5" Then '3 ไม่ปรับวันหยุด 4 following 5 preceding
                        pay_money_modified = pay_money_business

                    Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                        If ddl_way_holiday.SelectedValue = "1" Then
                            pay_money_modified = CalculateBusinessDays_modified_following(pay_money_business, 1)
                        ElseIf ddl_way_holiday.SelectedValue = "2" Then
                            pay_money_modified = CalculateBusinessDays_modified_preceding(pay_money_business, 1)
                        End If

                    End If


                Else 'รอบจ่ายดอกเบี้ยเป็นวัน
                    If i <= CInt(ddl_pay_rorb_money.SelectedValue) Then
                        'firstdate_pay_money = CDate(start_date).AddDays(CInt(i))
                        pay_money = CDate(start_date).AddDays(CInt(ddl_pay_rorb_money.SelectedValue.ToString))
                    Else
                        If dt_pay_money.Rows.Count > 0 Then
                            For a As Integer = 0 To dt_pay_money.Rows.Count - 1
                                pay_money = CalculateBusinessDays_next_for_First_pay_money_day(CDate(dt_pay_money.Rows(a)("not_business_day").ToString), CInt(ddl_pay_rorb_money.SelectedValue.ToString))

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

                ii = i
            Next

            If ddl_rorb_interest.SelectedValue = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน

                pay_money = CDate(txt_end_prom_date.Text)
                Dim yearLoop As String = CInt(CDate(pay_money).Date.Year.ToString) + 543
                Dim monthLoop As String = CDate(pay_money).Date.Month.ToString
                Try
                    pay_money = CDate(pay_money).Date.Day.ToString & "/" & CDate(pay_money).Date.Month.ToString & "/" & CInt(CDate(pay_money).Date.Year.ToString) + 543
                    pay_money = CDate(pay_money)
                Catch ex As Exception

                    pay_money = "1" & "/" & monthLoop & "/" & yearLoop

                    pay_money = CStr(Date.DaysInMonth(CInt(CDate(pay_money).Date.Year), CInt(CDate(pay_money).Date.Month))) _
                    & "/" & CDate(pay_money).Date.Month & "/" & CInt(CDate(pay_money).Date.Year.ToString) + 543

                End Try


                If Utility.clscheckDatetime.ConvertDateDBTh(CDate(pay_money)) > Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_end_prom_date.Text)) Then
                    pay_money = txt_end_prom_date.Text
                Else
                    If CInt(CDate(pay_money).Date.Day) < 31 And ddl_pay_day.SelectedValue <> "EM" Then 'ถ้าจ่ายเงินต้นระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31


                        pay_money = CDate(pay_money).Date.Day _
                            & "/" & CDate(pay_money).Date.Month & "/" & CInt(CDate(pay_money).Date.Year) + 543

                    Else 'ถ้าจ่ายเงินต้นทุกวันสิ้นเดือน หรือวันเท่ากับ 31



                        'pay_money = CStr(Date.DaysInMonth(CInt(CDate(pay_money).Date.Year), CInt(CDate(pay_money).Date.Month))) _
                        '& "/" & CDate(pay_money).Date.Month & "/" & CInt(CDate(pay_money).Date.Year) + 543

                        pay_money = txt_end_prom_date.Text
                    End If
                End If



                If check_holiday(CDate(pay_money)) Then 'เช็ควันหยุด
                    pay_money_business = CalculateBusinessDays_first_pay_money(CDate(pay_money), 1)
                Else
                    pay_money_business = pay_money
                End If


                'If CDate(pay_money).Date.Month = CDate(pay_money_business).Date.Month Then 'ตรวจสอบว่า business day เลยเดือนหรือไม่
                '    pay_money_modified = pay_money_business
                'Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                '    pay_money_modified = CalculateBusinessDays_modified_following(pay_money_business, 1)
                'End If
                'ตรวจสอบว่า business day เลยเดือนหรือไม่
                If CDate(pay_money).Date.Month = CDate(pay_money_business).Date.Month Or
                    ddl_way_holiday.SelectedValue = "3" Or
                    ddl_way_holiday.SelectedValue = "4" Or
                    ddl_way_holiday.SelectedValue = "5" Then '3 ไม่ปรับวันหยุด 4 following 5 preceding
                    pay_money_modified = pay_money_business

                Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                    If ddl_way_holiday.SelectedValue = "1" Then
                        pay_money_modified = CalculateBusinessDays_modified_following(pay_money_business, 1)
                    ElseIf ddl_way_holiday.SelectedValue = "2" Then
                        pay_money_modified = CalculateBusinessDays_modified_preceding(pay_money_business, 1)
                    End If

                End If


                'Else 'รอบจ่ายดอกเบี้ยเป็นวัน
                '    If i <= CInt(ddl_pay_rorb_money.SelectedValue) Then
                '        'firstdate_pay_money = CDate(start_date).AddDays(CInt(i))
                '        pay_money = CDate(start_date).AddDays(CInt(ddl_pay_rorb_money.SelectedValue.ToString))
                '    Else
                '        If dt_pay_money.Rows.Count > 0 Then
                '            For a As Integer = 0 To dt_pay_money.Rows.Count - 1
                '                pay_money = CalculateBusinessDays_next_for_First_pay_money_day(CDate(dt_pay_money.Rows(a)("not_business_day").ToString), CInt(ddl_pay_rorb_money.SelectedValue.ToString))

                '            Next

                '        End If

                '    End If

                '    If check_holiday(CDate(pay_money)) Then
                '        pay_money_business = CalculateBusinessDays_next_for_First_pay_money_day_business(CDate(pay_money), 1)
                '    Else
                '        pay_money_business = pay_money
                '    End If

                '    pay_money_modified = pay_money_business
            End If

            Dim rows As DataRow() = dt_pay_money.Select("not_business_day = '" + pay_money + "'")
            If rows.Count <= 0 Then
                dt_pay_money.Rows.Add(ii + CInt(ddl_pay_rorb_money.SelectedValue.ToString),
                               pay_money,
                                           pay_money_business,
                                           pay_money_modified
                   )
            End If

        End If




        'If dt.Rows.Count > 0 Then
        '    For i As Integer = 0 To dt.Rows.Count - 1
        '        ddl_first_pay_money.Items.Add(New ListItem(dt.Rows(i)("business_day_modi").ToString, Utility.clscheckDatetime.ConvertDateDBTh(CDate(dt.Rows(i)("business_day_modi").ToString))))
        '    Next

        'End If




    End Sub


    Private Sub cls_save()
        ' initddl_pay_day()
        hdstatus_btnsave.Value = "save"
        txt_cif.Text = Session("cif_no")
        hdbtn_status.Value = "save"
        hdrow_id.Value = ""
        txt_acc_no.Text = ""
        txt_acc_name.Text = ""
        'txt_start_date.Text = Date.Now.Date
        'If check_holiday(Date.Now.Date) Then
        '    'ErrorMessage_error(Me, "", "วันที่เริ่มต้นคำนวณ ต้องเป็นวันทำการเท่านั้น", "", "error")
        '    txt_start_date.Text = CalculateBusinessDays_next_start_date(CDate(txt_start_date.Text), 1)
        '    'txt_start_date.Text = ""
        'Else
        '    txt_start_date.Text = Date.Now.Date
        'End If
        txt_start_prom_date.Text = ""
        txt_end_prom_date.Text = ""
        txt_start_date.Text = ""
        txt_first_payint.Text = ""




        'txt_start_date.Text = ""
        txt_money.Text = ""
        txt_shift.Text = ""
        txt_spread.Text = ""
        initddl_pay_rorb_int_month()
        ddl_pay_rorb_int.SelectedValue = "1"
        ddl_rorb_interest.SelectedValue = "M"
        txt_first_payment.Text = ""
        txt_first_payment.Enabled = False
        ddl_pay_rorb_money.SelectedValue = "1"
        'ddl_first_pay_money.Items.Clear()
        'ddl_first_pay_money.ClearSelection()
        initddl_pay_rorb_money_month()
        'condition_first_pay_money()
        ddl_rorb_money.SelectedValue = "M"
        initddl_pay_rorb_money_month()
        ddl_sent_cbs.SelectedValue = "0"
        ddl_acc_status.SelectedValue = "A"
        txt_close_date.Text = ""
        txt_close_date.Enabled = False

    End Sub
    Private Function check_use_acc_no() As Boolean
        Dim strsql As [String] = "select AccountNo from THOR_WithdrawPrincipalInfo where AccountNo = @AccountNo "
        Dim strsql1 As [String] = "select AccountNo from THOR_PayPrincipleInfo where AccountNo = @AccountNo "


        Dim dt, dt1 As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        Dim param1 As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", hdrow_id.Value)
        param1(0) = New SqlParameter("@AccountNo", hdrow_id.Value)

        dt = Utility.DatabaseConn.getData(strsql, param)
        dt1 = Utility.DatabaseConn.getData(strsql1, param1)

        If dt.Rows.Count > 0 Or dt1.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function
    Private Function check_first_withdraw(accno As String) As String
        Dim strsql As [String] = "select WithdrawDate from THOR_WithdrawPrincipalInfo where AccountNo = @AccountNo and WithdrawNo = 1 "

        Dim first_date_withdraw As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", hdrow_id.Value)

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            first_date_withdraw = dt.Rows(0)("WithdrawDate").ToString
        Else
            first_date_withdraw = ""
        End If
        Return first_date_withdraw
    End Function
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
                                "ISNULL(a.MethodWithdrawCode,'') MethodWithdrawCode,  " &
                                "ISNULL(a.ShiftDate,0) ShiftDate,  " &
                                "ISNULL(a.ConventionCode,'') ConventionCode,  " &
                                "ISNULL(a.Spread,0) Spread,  " &
                                "ISNULL(a.IntPaymentCycle,0) IntPaymentCycle,  " &
                                "ISNULL(a.IntPayCycleType,'') IntPayCycleType,  " &
                                "ISNULL(a.PrinPaymentCycle,0) PrinPaymentCycle,  " &
                                "ISNULL(a.PayDayCycleType,'') PayDayCycleType,  " &
                                "ISNULL(a.PaymentDayCycle,0) PaymentDayCycle,  " &
                                "ISNULL(a.Remark,'') Remark,  " &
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

        param(0) = New SqlParameter("@AccountNo", hdrow_id.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)

        Try
            txt_cif.Text = dt.Rows(0)("CIF").ToString
            txt_acc_no.ReadOnly = True
            'If check_use_acc_no() Then
            '    txt_acc_no.ReadOnly = True
            'Else
            '    txt_acc_no.ReadOnly = False
            'End If
            txt_acc_no.Text = dt.Rows(0)("AccountNo").ToString

            txt_acc_name.Text = dt.Rows(0)("AccountName").ToString
            txt_start_prom_date.Text = dt.Rows(0)("StartContractDate").ToString
            txt_end_prom_date.Text = dt.Rows(0)("EndContractDate").ToString
            hd_EndContractDate.Value = dt.Rows(0)("EndContractDate").ToString
            txt_start_date.Text = dt.Rows(0)("StartDate").ToString
            txt_first_payint.Text = dt.Rows(0)("LastPaymentDate_not_business").ToString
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
            ddl_way_withdraw.SelectedValue = dt.Rows(0)("MethodWithdrawCode").ToString
            txt_shift.Text = dt.Rows(0)("ShiftDate").ToString
            ddl_way_holiday.SelectedValue = dt.Rows(0)("ConventionCode").ToString
            txt_spread.Text = dt.Rows(0)("Spread").ToString


            ddl_rorb_interest.SelectedValue = dt.Rows(0)("IntPayCycleType").ToString

            If ddl_rorb_interest.SelectedValue = "M" Then 'รอบการจ่ายดอกเบี้ยเป็นเดือน
                initddl_pay_rorb_int_month()
                ddl_pay_day.Enabled = True
                ddl_pay_date.Enabled = True
                txt_first_payment.Enabled = False
                txt_first_payment.BackColor = System.Drawing.ColorTranslator.FromHtml("#e9ecef")
                txt_first_payment.Text = ""
                initddl_pay_rorb_money_month()

            Else 'รอบการจ่ายดอกเบี้ยเป็นวัน
                initddl_pay_rorb_int_day()
                ddl_pay_day.Enabled = False
                ddl_pay_date.Enabled = False
                txt_first_payment.Enabled = True
                txt_first_payment.BackColor = System.Drawing.Color.White
                txt_first_payment.Text = dt.Rows(0)("FirstIntPayDate").ToString
                initddl_pay_rorb_money_day()
            End If

            ddl_pay_rorb_int.SelectedValue = dt.Rows(0)("IntPaymentCycle").ToString



            If ddl_rorb_interest.SelectedValue = "M" Then 'รอบการจ่ายดอกเบี้ยเป็นเดือน

                initddl_pay_rorb_money_month()

            Else 'รอบการจ่ายดอกเบี้ยเป็นวัน

                initddl_pay_rorb_money_day()
            End If

            Try
                ddl_pay_day.SelectedValue = dt.Rows(0)("PayDayCycleType").ToString

            Catch ex As Exception
                ddl_pay_day.SelectedValue = "0"
            End Try
            If dt.Rows(0)("PayDayCycleType").ToString = "AD" Then
                initddl_pay_date()
                ddl_pay_date.SelectedValue = dt.Rows(0)("PaymentDayCycle").ToString
                ddl_pay_date.Enabled = True
            Else
                'ddl_pay_date.Enabled = False
                ddl_pay_date.ClearSelection()
                ddl_pay_date.Items.Clear()
            End If

            hd_chk_PayPrinLastPeriod.Value = dt.Rows(0)("PrinPaymentCycle").ToString

            If dt.Rows(0)("PrinPaymentCycle").ToString = "0" Then

                ddl_pay_rorb_money.SelectedValue = 0
                chk_PayPrinLastPeriod.Checked = True
                ddl_pay_rorb_money.Enabled = False
                ' ddl_rorb_money.Enabled = False
            Else
                ddl_pay_rorb_money.SelectedValue = dt.Rows(0)("PrinPaymentCycle").ToString
                chk_PayPrinLastPeriod.Checked = False
                ddl_pay_rorb_money.Enabled = True
                '  ddl_rorb_money.Enabled = True

            End If

            ddl_rorb_money.SelectedValue = dt.Rows(0)("PrinPayCycleType").ToString


            'condition_first_pay_money()
            'ddl_first_pay_money.SelectedValue = dt.Rows(0)("FirstPrinPayDate").ToString
            ddl_sent_cbs.SelectedValue = dt.Rows(0)("SendCBSFlag").ToString
            ddl_acc_status.SelectedValue = dt.Rows(0)("AccStatus").ToString
            txt_remark.Text = dt.Rows(0)("Remark").ToString

            If dt.Rows(0)("AccStatus").ToString = "A" Then
                btn_mng_prinpay.Visible = True
                txt_close_date.Text = ""
                txt_close_date.Enabled = False
                txt_close_date.BackColor = System.Drawing.ColorTranslator.FromHtml("#e9ecef")

            Else
                btn_mng_prinpay.Visible = False
                txt_close_date.Text = dt.Rows(0)("CloseAccDate").ToString
                txt_close_date.Enabled = True
                txt_close_date.BackColor = System.Drawing.Color.White
            End If




            If oUser.USRGroup = "C" Or oUser.USRGroup = "A|C" Then
                If dt.Rows(0)("StartDate").ToString() = "" Then
                    unreadonly_item_for_edit()
                Else
                    If Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date) >
                                    Utility.clscheckDatetime.ConvertDateDBTh(CDate(dt.Rows(0)("StartDate").ToString())) Then
                        readonly_item_for_edit()



                    Else
                        unreadonly_item_for_edit()

                    End If
                End If

                'ddl_first_pay_money.Enabled = True
                ddl_acc_status.Enabled = True
                txt_close_date.ReadOnly = False
                ddl_sent_cbs.Enabled = True
                txt_spread.ReadOnly = False
            Else
                If dt.Rows(0)("StartDate").ToString() = "" Then
                    unreadonly_item_for_edit()
                Else
                    If Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date) >
                                    Utility.clscheckDatetime.ConvertDateDBTh(CDate(dt.Rows(0)("StartDate").ToString())) Then
                        readonly_item_for_edit()
                    Else
                        unreadonly_item_for_edit()



                    End If
                End If

                'ddl_first_pay_money.Enabled = True
                ddl_acc_status.Enabled = False
                txt_close_date.ReadOnly = True
                ddl_sent_cbs.Enabled = False
                'ddl_sent_cbs.SelectedValue = "0"

            End If


        Catch ex As Exception
            lblerror.Text = ex.Message
            dmsg.Visible = True
        End Try

    End Sub
    Private Sub readonly_item_for_edit()
        ' txt_acc_no.ReadOnly = True
        txt_acc_name.ReadOnly = True
        txt_start_prom_date.BackColor = System.Drawing.ColorTranslator.FromHtml("#e9ecef")
        txt_start_prom_date.Enabled = False
        txt_first_payint.BackColor = System.Drawing.ColorTranslator.FromHtml("#e9ecef")
        txt_first_payint.Enabled = False
        txt_end_prom_date.BackColor = System.Drawing.ColorTranslator.FromHtml("#e9ecef")
        txt_end_prom_date.Enabled = False

        'txt_start_date.Enabled = False
        ddl_type_loan.Enabled = False
        ddl_subtype_loan.Enabled = False
        ddl_market_code.Enabled = False
        txt_money.ReadOnly = True
        ddl_way_cal.Enabled = False
        ddl_way_withdraw.Enabled = False
        txt_shift.ReadOnly = True
        ddl_way_holiday.Enabled = False
        txt_spread.ReadOnly = True
        ddl_pay_rorb_int.Enabled = False
        ddl_rorb_interest.Enabled = False
        chk_PayPrinLastPeriod.Enabled = False
        ddl_pay_day.Enabled = False
        ddl_pay_date.Enabled = False
        txt_first_payment.Enabled = False
        ddl_pay_rorb_money.Enabled = False
        ddl_rorb_money.Enabled = False
        'ddl_first_pay_money.Enabled = False
        'ddl_sent_cbs.Enabled = False
        'ddl_acc_status.Enabled = False
        'txt_close_date.Enabled = False
    End Sub
    Private Sub unreadonly_item_for_edit()
        ' txt_acc_no.ReadOnly = False
        txt_acc_name.ReadOnly = False
        txt_start_prom_date.BackColor = System.Drawing.Color.White
        txt_first_payint.BackColor = System.Drawing.Color.White
        txt_end_prom_date.BackColor = System.Drawing.Color.White
        'txt_start_date.Enabled = True
        ddl_type_loan.Enabled = True
        ddl_subtype_loan.Enabled = True
        ddl_market_code.Enabled = True
        txt_money.ReadOnly = False
        ddl_way_cal.Enabled = True
        ddl_way_withdraw.Enabled = True
        txt_shift.ReadOnly = False
        ddl_way_holiday.Enabled = True
        txt_spread.ReadOnly = False
        ddl_pay_rorb_int.Enabled = True
        ' ddl_rorb_interest.Enabled = true
        ddl_rorb_interest.Enabled = False

        'ddl_pay_day.Enabled = True
        'ddl_pay_date.Enabled = True

        'txt_first_payment.Enabled = True
        'ddl_pay_rorb_money.Enabled = True
        chk_PayPrinLastPeriod.Enabled = True
        'ddl_rorb_money.Enabled = True
        'ddl_first_pay_money.Enabled = True
        'ddl_sent_cbs.Enabled = True
        'ddl_acc_status.Enabled = True
        'txt_close_date.Enabled = True
    End Sub
    Private Sub cls_edit()
        ' initddl_pay_day()
        initddl_pay_day()
        If oUser.USRGroup = "C" Or oUser.USRGroup = "A|C" Then
            ddl_acc_status.Enabled = True
            txt_close_date.ReadOnly = True
            ddl_sent_cbs.Enabled = True
        Else
            ddl_acc_status.Enabled = False
            ddl_sent_cbs.Enabled = False
            txt_close_date.ReadOnly = True
            ddl_sent_cbs.SelectedValue = "0"
        End If

        'hdrow_id_cif.Value = Session("row_id_cif")
        initDDL_THOR_ProductType()
        initDDL_THOR_ComputeMethod()
        initDDL_THOR_way_withdraw()
        initDDL_THOR_Convention()



        hdstatus_btnsave.Value = "edit"
        data_acc_for_edit()
        beforeUpdate.Value = getOld_log()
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

            If oUser.USRGroup = "C" Or oUser.USRGroup = "A|C" Then
                ddl_acc_status.Enabled = True
                txt_close_date.ReadOnly = True
                ddl_sent_cbs.Enabled = True
            Else
                ddl_acc_status.Enabled = False
                ddl_sent_cbs.Enabled = False
                txt_close_date.ReadOnly = True
                ddl_sent_cbs.SelectedValue = "0"
            End If

            hdrow_id_cif.Value = Session("row_id_cif")
            initDDL_THOR_ProductType()
            initDDL_THOR_ComputeMethod()
            initDDL_THOR_way_withdraw()
            initDDL_THOR_Convention()

            If Request.QueryString("m") = "e" Then
                hdrow_id.Value = Session("row_id_acc")
                hdstatus_btnsave.Value = "edit"
                data_acc_for_edit()

                beforeUpdate.Value = getOld_log()
            Else

                hdstatus_btnsave.Value = "save"
                btn_mng_prinpay.Visible = False
                hdrow_id.Value = ""
                cls_save()
                txt_start_prom_date.BackColor = System.Drawing.Color.White
                txt_first_payint.BackColor = System.Drawing.Color.White
                txt_end_prom_date.BackColor = System.Drawing.Color.White
            End If

        End If

        txt_start_prom_date.Attributes.Add("readonly", "readonly")
        txt_first_payint.Attributes.Add("readonly", "readonly")
        txt_end_prom_date.Attributes.Add("readonly", "readonly")

        txt_start_date.Attributes.Add("readonly", "readonly")
        ' txt_start_date.BackColor = System.Drawing.Color.White
        txt_close_date.Attributes.Add("readonly", "readonly")
        txt_first_payment.Attributes.Add("readonly", "readonly")



    End Sub
    Private Function getOld_log() As String
        Dim strsql As [String] = "Select    " &
                                "ISNULL(a.AccountNo,'') AccountNo,    " &
                                "ISNULL(a.CIF,'') CIF,    " &
                                "ISNULL(a.AccountName,'') AccountName,    " &
                                "TypeName = (select isnull(TypeName,'') TypeName from THOR_ProductType where TypeCode = a.typecode),  " &
                                "SubTypeName = (select isnull(SubTypeName,'') SubTypeName from THOR_ProductSubType where TypeCode+SubTypeCode = a.TypeCode+a.SubTypeCode),  " &
                                "MarketCodeName = (select isnull(MarketCodeName,'') MarketCodeName from THOR_MarketCode where TypeCode+SubTypeCode+MarketCode = a.TypeCode+a.SubTypeCode+a.MarketCode),  " &
                                "case when  a.StartDate is null    " &
                                "then ''    " &
                                "else right(isnull(a.StartDate,''),2)+'/'+SUBSTRING(isnull(a.StartDate,''),5,2)+'/'+LEFT(isnull(a.StartDate,''),4) end as StartDate,    " &
                                "ISNULL(a.LoanAMT,0) LoanAMT,  " &
                                "ISNULL(b.MethodName,'') MethodName,    " &
                                "ISNULL(a.ShiftDate,0) ShiftDate,    " &
                                "ISNULL(c.ConventionName,'') ConventionName,    " &
                                "ISNULL(a.Spread,0) Spread,    " &
                                "ISNULL(cast(a.IntPaymentCycle as varchar),0) + ' '+  " &
                                "case when a.IntPayCycleType is null then ''   " &
                                "when a.IntPayCycleType = 'M' then 'เดือน'   " &
                                "when a.IntPayCycleType = 'D' then 'วัน'   " &
                                "end as IntPayCycleType,   " &
                                "ISNULL(cast(a.PrinPaymentCycle as varchar),'') + ' '+  " &
                                "case when a.PrinPayCycleType is null then ''   " &
                                "when a.PrinPayCycleType = 'M' then 'เดือน'   " &
                                "when a.PrinPayCycleType = 'D' then 'วัน'   " &
                                "end as PrinPayCycleType,   " &
                                "case when a.PayDayCycleType is null then ''   " &
                                "when a.PayDayCycleType = 'AD' then 'ทุกวันที่'   " &
                                "when a.PayDayCycleType = 'EM' then 'ทุกสิ้นเดือน'  " &
                                "when a.PayDayCycleType = 'NO' then 'ไม่ระบุ'  " &
                                "end as PayDayCycleType,   " &
                                "ISNULL(cast(a.PaymentDayCycle as varchar),'') PaymentDayCycle,  " &
                                "case when  a.FirstIntPayDate is null    " &
                                "then ''    " &
                                "else right(isnull(a.FirstIntPayDate,''),2)+'/'+SUBSTRING(isnull(a.FirstIntPayDate,''),5,2)+'/'+LEFT(isnull(a.FirstIntPayDate,''),4) end as FirstIntPayDate,    " &
                                "case when a.AccStatus is null then ''   " &
                                "when a.AccStatus = 'C' then 'ปิดบัญชี'   " &
                                "when a.AccStatus = 'A' then 'ยังไม่ปิดบัญชี'   " &
                                "end as AccStatus,   " &
                                "case when  a.CloseAccDate is null    " &
                                "then ''    " &
                                "else right(isnull(a.CloseAccDate,''),2)+'/'+SUBSTRING(isnull(a.CloseAccDate,''),5,2)+'/'+LEFT(isnull(a.CloseAccDate,''),4) end as CloseAccDate  ,  " &
                                "case when a.SendCBSFlag is null then ''   " &
                                "when a.SendCBSFlag = '1' then 'ส่ง'   " &
                                "when a.SendCBSFlag = '0' then 'ไม่ส่ง'   " &
                                "end as SendCBSFlag,   " &
                                "ISNULL(a.InterestRate,0) InterestRate,  " &
                                "ISNULL(a.DrawnLoanAMT,0) DrawnLoanAMT,  " &
                                "ISNULL(a.BalanceAMT,0) BalanceAMT,  " &
                                "ISNULL(a.AccuredInterest,0) AccuredInterest,  " &
                                "case when  a.LastPaymentDate is null    " &
                                "then ''    " &
                                "else right(isnull(a.LastPaymentDate,''),2)+'/'+SUBSTRING(isnull(a.LastPaymentDate,''),5,2)+'/'+LEFT(isnull(a.LastPaymentDate,''),4) end as LastPaymentDate  ,  " &
                                "case when  a.NextIntDueDate is null    " &
                                "then ''    " &
                                "else right(isnull(a.NextIntDueDate,''),2)+'/'+SUBSTRING(isnull(a.NextIntDueDate,''),5,2)+'/'+LEFT(isnull(a.NextIntDueDate,''),4) end as NextIntDueDate  ,  " &
                                "case when  a.NextPrinDueDate is null    " &
                                "then ''    " &
                                "else right(isnull(a.NextPrinDueDate,''),2)+'/'+SUBSTRING(isnull(a.NextPrinDueDate,''),5,2)+'/'+LEFT(isnull(a.NextPrinDueDate,''),4) end as NextPrinDueDate  ,  " &
                                "ISNULL(a.UserInsert,'') UserInsert,  " &
                                "case when  a.InsertDateTime is null    " &
                                "then ''    " &
                                "else right(isnull(left(a.InsertDateTime,8),''),2)+'/'+SUBSTRING(isnull(left(a.InsertDateTime,8),''),5,2)+'/'+LEFT(isnull(left(a.InsertDateTime,8),''),4) end  " &
                                "+'-'+  " &
                                "case when  a.InsertDateTime is null    " &
                                "then ''    " &
                                "else left(isnull(right(a.InsertDateTime,6),''),2)+':'+SUBSTRING(isnull(right(a.InsertDateTime,6),''),3,2)+':'+right(isnull(right(a.InsertDateTime,6),''),2) end as InsertDateTime,  " &
                                "ISNULL(a.UserUpdate,'') UserUpdate,  " &
                                "case when  a.UpdateDateTime is null    " &
                                "then ''    " &
                                "else right(isnull(left(a.UpdateDateTime,8),''),2)+'/'+SUBSTRING(isnull(left(a.UpdateDateTime,8),''),5,2)+'/'+LEFT(isnull(left(a.UpdateDateTime,8),''),4) end  " &
                                "+'-'+  " &
                                "case when  a.UpdateDateTime is null    " &
                                "then '' " &
                                "else left(isnull(right(a.UpdateDateTime,6),''),2)+'/'+SUBSTRING(isnull(left(a.UpdateDateTime,6),''),3,2)+'/'+right(isnull(right(a.UpdateDateTime,6),''),2) end  " &
                                "as UpdateDateTime " &
                                "from THOR_AccInfo a " &
                                "left join THOR_ComputeMethod b " &
                                "on b.MethodCode = a.MethodCode " &
                                "left join THOR_Convention c " &
                                "on c.ConventionCode = a.ConventionCode " &
                                "where a.AccountNo = @AccountNo "




        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", hdrow_id.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""

        Try



            txt_log = " บัญชีสินเชื่อ CIF : " + dt.Rows(0)("CIF").ToString
            txt_log += " เลขที่บัญชีสินเชื่อ : " + dt.Rows(0)("AccountNo").ToString
            txt_log += " ชื่อบัญชีลูกค้า : " + dt.Rows(0)("AccountName").ToString
            txt_log += " ประเภทสินเชื่อหลัก : " + dt.Rows(0)("TypeName").ToString
            txt_log += " ประเภทสินเชื่อ : " + dt.Rows(0)("SubTypeName").ToString
            txt_log += " ผลิตภัณฑ์ : " + dt.Rows(0)("MarketCodeName").ToString
            txt_log += " วันที่เริ่มต้นคำนวณ : " + dt.Rows(0)("StartDate").ToString
            txt_log += " วงเงินกู้ทั้งหมด : " + dt.Rows(0)("LoanAMT").ToString
            txt_log += " วิธีการคำนวณ : " + dt.Rows(0)("MethodName").ToString
            txt_log += " จำนวนวันในการ Shift : " + dt.Rows(0)("ShiftDate").ToString
            txt_log += " วิธีการปรับวันหยุด : " + dt.Rows(0)("ConventionName").ToString
            txt_log += " ส่วนต่างอัตราดอกเบี้ย : " + dt.Rows(0)("Spread").ToString
            txt_log += " รอบการจ่ายดอกเบี้ย : " + dt.Rows(0)("IntPayCycleType").ToString
            txt_log += " รอบการชำระเงินต้น : " + dt.Rows(0)("PrinPayCycleType").ToString
            txt_log += " ประเภทการชำระดอกเบี้ย/เงินต้น : " + dt.Rows(0)("PayDayCycleType").ToString
            txt_log += " ชำระดอกเบี้ย/เงินต้นทุกวันที่ : " + dt.Rows(0)("PaymentDayCycle").ToString
            txt_log += " วันที่ชำระดอกเบี้ยครั้งแรก : " + dt.Rows(0)("FirstIntPayDate").ToString
            txt_log += " สถานะบัญชี : " + dt.Rows(0)("AccStatus").ToString
            txt_log += " วันที่ปิดบัญชี : " + dt.Rows(0)("CloseAccDate").ToString
            txt_log += " นำส่งข้อมูลให้ระบบ CBS : " + dt.Rows(0)("SendCBSFlag").ToString
            txt_log += " อัตราดอกเบี้ย Compounded THOR ปัจจุบัน : " + dt.Rows(0)("InterestRate").ToString
            txt_log += " วงเงินกู้ที่ได้เบิกใช้ไปล่าสุด : " + dt.Rows(0)("DrawnLoanAMT").ToString
            txt_log += " จำนวนเงินต้นคงเหลือล่าสุดตามสัญญา : " + dt.Rows(0)("BalanceAMT").ToString
            txt_log += " ดอกเบี้ยค้างรับสะสมล่าสุดตามสัญญา : " + dt.Rows(0)("AccuredInterest").ToString
            txt_log += " วันที่ชำระครั้งสุดท้าย : " + dt.Rows(0)("LastPaymentDate").ToString
            txt_log += " วันที่ครบกำหนดชำระดอกเบี้ยครั้งถัดไป : " + dt.Rows(0)("NextIntDueDate").ToString
            txt_log += " วันที่ครบกำหนดชำระเงินต้นครั้งถัดไป : " + dt.Rows(0)("NextPrinDueDate").ToString
            ' txt_log += " จำนวนเงินต้นที่ต้องชำระในงวดถัดไป : " + dt.Rows(0)("NextPaymentAMT").ToString
            txt_log += " รหัสส่วนบุคคล ที่บันทึกข้อมูล : " + dt.Rows(0)("UserInsert").ToString
            txt_log += " วันที่บันทึกข้อมูล : " + dt.Rows(0)("InsertDateTime").ToString
            txt_log += " รหัสส่วนบุคคล ที่ปรับปรุงข้อมูลครั้งล่าสุด : " + dt.Rows(0)("UserUpdate").ToString
            txt_log += " วันที่ปรับปรุงข้อมูลครั้งล่าสุด : " + dt.Rows(0)("UpdateDateTime").ToString



        Catch ex As Exception
            lblerror.Text = ex.Message
            dmsg.Visible = True
        End Try




        Return txt_log
    End Function
    Private Function checkBeforeSave() As String
        Dim r As String = ""


        If txt_acc_no.Text.ToString.Trim = "" Then
            r = "กรุณากรอกเลขที่บัญชีสินเชื่อ"
        ElseIf txt_acc_name.Text.ToString.Trim = "" Then
            r = "กรุณากรอกชื่อบัญชีลูกค้า"
        ElseIf txt_start_prom_date.Text.ToString.Trim = "" Then
            r = "กรุณากรอกวันที่เริ่มต้นสัญญา"
        ElseIf txt_end_prom_date.Text.ToString.Trim = "" Then
            r = "กรุณากรอกวันที่สิ้นสุดสัญญา"
        ElseIf ddl_type_loan.SelectedValue.ToString = "" Then
            r = "กรุณาเลือกประเภทสินเชื่อ Type"
        ElseIf ddl_subtype_loan.SelectedValue.ToString = "" Then
            r = "กรุณาเลือกประเภทสินเชื่อ Sub Type"
        ElseIf ddl_market_code.SelectedValue.ToString = "" Then
            r = "กรุณาเลือกประเภทสินเชื่อ Market Code"
        ElseIf txt_money.Text.Trim = "" Then
            r = "กรุณากรอกวงเงินที่ขอกู้"
        ElseIf ddl_way_withdraw.SelectedValue.ToString = "" Then
            r = "กรุณาเลือกวิธีคำนวณการเบิกเงินต้น"
        ElseIf ddl_way_cal.SelectedValue.ToString = "" Then
            r = "กรุณาเลือกวิธีที่ใช้ในการคำนวณ"
        ElseIf txt_shift.Text.Trim = "" Then
            r = "กรุณากรอกจำนวนในการ Shift"
        ElseIf ddl_way_cal.SelectedValue.ToString <> "3" And CInt(txt_shift.Text.Trim) <= 0 Then
            'r = "จำนวนในการ Shift ต้องมีค่ามากกว่าหรือเท่ากับ 0"

            r = "จำนวนในการ Shift ต้องมีค่ามากกว่า 0"

        ElseIf ddl_way_cal.SelectedValue.ToString = "3" And CInt(txt_shift.Text.Trim) <> 0 Then

            r = "จำนวนในการ Shift ต้องมีค่าเท่ากับ 0"

        ElseIf txt_spread.Text.Trim = "" Then
            r = "กรุณากรอกส่วนต่างอัตราดอกเบี้ยที่คิดกับลูกค้า (Spread)"
        ElseIf ddl_pay_day.SelectedValue.ToString = "0" And ddl_rorb_interest.SelectedValue = "M" Then
            r = "กรุณาเลือก จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่"
        ElseIf ddl_pay_day.SelectedValue.ToString = "AD" And ddl_pay_date.SelectedValue = "0" Then
            r = "กรุณาเลือก จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่"
        ElseIf txt_shift.Text.Trim <> "" And CInt(txt_shift.Text.Trim) > 15 Then

            r = "ไม่สามารถกรอกจำนวนในการ Shift มากกว่า 15 วัน หรือเป็นค่าว่าง"
        ElseIf txt_first_payint.Text.ToString.Trim = "" Then
            r = "ระบุวันที่ชำระดอกเบี้ยงวดถัดไปตามสัญญา"
        ElseIf ddl_pay_rorb_money.SelectedValue = 0 And chk_PayPrinLastPeriod.Checked = False Then
            r = "กรุณาเลือกรอบการชำระเงินต้น"
        End If
        Return r
    End Function
    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Response.Redirect("~/uctr/Customer_Loan.aspx?p=bb")
    End Sub
    Protected Sub ddl_acc_status_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_acc_status.SelectedIndexChanged
        If ddl_acc_status.SelectedValue.ToString = "A" Then
            txt_close_date.Text = ""

        Else

            txt_close_date.Text = Date.Now.Date

        End If
        txt_close_date.Enabled = False
        txt_close_date.BackColor = System.Drawing.ColorTranslator.FromHtml("#e9ecef")
    End Sub
    Protected Sub ddl_type_loan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_type_loan.SelectedIndexChanged

        initDDL_THOR_ProductSubType()


    End Sub
    Protected Sub ddl_subtype_loan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_subtype_loan.SelectedIndexChanged
        initDDL_THOR_MarketCode()


    End Sub
    Protected Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click

        btnsave()


    End Sub
    Private Sub btnsave()


        Dim ok As String = checkBeforeSave()
        If ok <> "" Then
            'dmsg.Visible = True
            'lblerror.Text = ok
            ErrorMessage_error(Me, "", ok, "", "error")
            Exit Sub
        End If



        dmsg.Visible = False
        lblerror.Text = ""
        Dim loginfo As New clsLog
        Try



            loginfo = getLog()





            If hdstatus_btnsave.Value = "save" Then


                condition_pay_money() 'gen วันที่ชำระเงินต้น
                '============== delete THOR_PayPrincipleInfo=============

                Dim paramwhere2 As SqlParameter() = New SqlParameter(1) {}
                paramwhere2(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
                Utility.DatabaseConn.deleteData("THOR_PayPrincipleInfo", paramwhere2)

                '===============================================================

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


                '===============================================================




                loginfo.Log_LogCondition = getCurrent()
                loginfo.Log_LogAction = "Insert"
                If check_acc_dup() Then
                    'dmsg.Visible = True
                    'lblerror.Text = "เลขที่บัญชีสินเชื่อที่ระบุเคยมีการบันทึกข้อมูลแล้ว"
                    ErrorMessage_error(Me, "", "ไม่สามารถบันทึกข้อมูลเลขที่บัญชีนี้ได้ มีเลขที่บัญชีนี้แล้ว", "", "error")
                    Exit Sub
                End If
                '============== Insert THOR_AccInfo=============
                Dim paraminsert As SqlParameter() = New SqlParameter(31) {}
                paraminsert(0) = New SqlParameter("@CIF", hdrow_id_cif.Value)
                paraminsert(1) = New SqlParameter("@AccountNo", txt_acc_no.Text)
                paraminsert(2) = New SqlParameter("@AccountName", txt_acc_name.Text)
                paraminsert(3) = New SqlParameter("@TypeCode", ddl_type_loan.SelectedValue.ToString)
                paraminsert(4) = New SqlParameter("@SubTypeCode", ddl_subtype_loan.SelectedValue.ToString)
                paraminsert(5) = New SqlParameter("@MarketCode", ddl_market_code.SelectedValue.ToString)
                paraminsert(6) = New SqlParameter("@StartContractDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_start_prom_date.Text)))
                paraminsert(7) = New SqlParameter("@EndContractDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_end_prom_date.Text)))
                paraminsert(8) = New SqlParameter("@LoanAMT", txt_money.Text.Replace(",", ""))
                paraminsert(9) = New SqlParameter("@MethodCode", ddl_way_cal.SelectedValue.ToString)
                paraminsert(10) = New SqlParameter("@ShiftDate", CInt(txt_shift.Text))
                paraminsert(11) = New SqlParameter("@ConventionCode", ddl_way_holiday.SelectedValue.ToString)
                paraminsert(12) = New SqlParameter("@Spread", txt_spread.Text)
                paraminsert(13) = New SqlParameter("@IntPaymentCycle", CInt(ddl_pay_rorb_int.SelectedValue.ToString))
                paraminsert(14) = New SqlParameter("@IntPayCycleType", ddl_rorb_interest.SelectedValue.ToString)

                If ddl_pay_day.SelectedValue = "EM" Or ddl_pay_day.SelectedValue = "" Then
                    If ddl_pay_day.SelectedValue = "EM" Then
                        paraminsert(15) = New SqlParameter("@PayDayCycleType", ddl_pay_day.SelectedValue.ToString)
                    ElseIf ddl_pay_day.SelectedValue = "" Then
                        paraminsert(15) = New SqlParameter("@PayDayCycleType", DBNull.Value)

                    End If
                    paraminsert(16) = New SqlParameter("@PaymentDayCycle", DBNull.Value)

                ElseIf ddl_pay_day.SelectedValue = "AD" Then
                    paraminsert(15) = New SqlParameter("@PayDayCycleType", ddl_pay_day.SelectedValue.ToString)
                    paraminsert(16) = New SqlParameter("@PaymentDayCycle", CInt(ddl_pay_date.SelectedValue.ToString))

                End If
                If txt_first_payment.Text.Trim = "" Then
                    paraminsert(17) = New SqlParameter("@FirstIntPayDate", DBNull.Value)

                Else
                    paraminsert(17) = New SqlParameter("@FirstIntPayDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_first_payment.Text)))

                End If
                If chk_PayPrinLastPeriod.Checked Then
                    paraminsert(18) = New SqlParameter("@PrinPaymentCycle", DBNull.Value)
                    paraminsert(19) = New SqlParameter("@PrinPayCycleType", "M")

                Else
                    paraminsert(18) = New SqlParameter("@PrinPaymentCycle", CInt(ddl_pay_rorb_money.SelectedValue.ToString))
                    paraminsert(19) = New SqlParameter("@PrinPayCycleType", ddl_rorb_money.SelectedValue.ToString)

                End If

                'paraminsert(19) = New SqlParameter("@FirstPrinPayDate", ddl_first_pay_money.SelectedValue.ToString)
                paraminsert(20) = New SqlParameter("@SendCBSFlag", "0")
                paraminsert(21) = New SqlParameter("@AccStatus", "A")
                paraminsert(22) = New SqlParameter("@UserInsert", oUser.LoginName)
                paraminsert(23) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
                paraminsert(24) = New SqlParameter("@CloseAccDate", DBNull.Value)

                paraminsert(25) = New SqlParameter("@CostCenter", oUser.COSTCENTER)


                paraminsert(26) = New SqlParameter("@FlagStartCal", "0")
                paraminsert(27) = New SqlParameter("@MethodWithdrawCode", ddl_way_withdraw.SelectedValue.ToString)
                paraminsert(28) = New SqlParameter("@LastPaymentDate_not_business", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_first_payint.Text)))
                paraminsert(29) = New SqlParameter("@CostCenter_1", DBNull.Value)
                paraminsert(30) = New SqlParameter("@Remark", txt_remark.Text)
                Utility.DatabaseConn.insertData("THOR_AccInfo", paraminsert)

                '=========================================================
                hdrow_id.Value = txt_acc_no.Text
                'hdstatus_btnsave.Value = "edit"
                ' cls_save()
                'Dim url As String = "../uctr/Customer_Loan.aspx?p=ss"
                Dim url As String = "../uctr/add_loan_acc.aspx?p=e"
                ErrorMessage_error(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว", "", "success")
                cls_edit()

            ElseIf hdstatus_btnsave.Value = "edit" Then
                'If check_cif_dup_edit() Then
                '    dmsg.Visible = True
                '    lblerror.Text = "เลขที่ CIF ที่ระบุเคยมีการบันทึกข้อมูลแล้ว"
                '    Exit Sub
                'End If
                loginfo.Log_LogCondition = beforeUpdate.Value + " | " + getCurrent()
                loginfo.Log_LogAction = "Update"

                If (Utility.clscheckDatetime.ConvertDateDBTh(CDate(hd_EndContractDate.Value)) <>
                    Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_end_prom_date.Text))) Or (hd_chk_PayPrinLastPeriod.Value <> ddl_pay_rorb_money.SelectedValue.ToString) Then

                    condition_pay_money() 'gen วันที่ชำระเงินต้น
                    '============== delete THOR_PayPrincipleInfo=============

                    Dim paramwhere2 As SqlParameter() = New SqlParameter(1) {}
                    paramwhere2(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
                    Utility.DatabaseConn.deleteData("THOR_PayPrincipleInfo", paramwhere2)

                    '===============================================================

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


                    '===============================================================

                End If

                '================ Update THOR_AccInfo =====================
                Dim paramupdate As SqlParameter() = New SqlParameter(28) {}
                paramupdate(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
                paramupdate(1) = New SqlParameter("@AccountName", txt_acc_name.Text)
                paramupdate(2) = New SqlParameter("@TypeCode", ddl_type_loan.SelectedValue.ToString)
                paramupdate(3) = New SqlParameter("@SubTypeCode", ddl_subtype_loan.SelectedValue.ToString)
                paramupdate(4) = New SqlParameter("@MarketCode", ddl_market_code.SelectedValue.ToString)
                paramupdate(5) = New SqlParameter("@StartContractDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_start_prom_date.Text)))
                paramupdate(6) = New SqlParameter("@EndContractDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_end_prom_date.Text)))
                paramupdate(7) = New SqlParameter("@LoanAMT", txt_money.Text.Replace(",", ""))
                paramupdate(8) = New SqlParameter("@MethodCode", ddl_way_cal.SelectedValue.ToString)
                paramupdate(9) = New SqlParameter("@ShiftDate", CInt(txt_shift.Text))
                paramupdate(10) = New SqlParameter("@ConventionCode", ddl_way_holiday.SelectedValue.ToString)
                paramupdate(11) = New SqlParameter("@Spread", txt_spread.Text)
                paramupdate(12) = New SqlParameter("@IntPaymentCycle", CInt(ddl_pay_rorb_int.SelectedValue.ToString))
                paramupdate(13) = New SqlParameter("@IntPayCycleType", ddl_rorb_interest.SelectedValue.ToString)


                If ddl_pay_day.SelectedValue = "EM" Or ddl_pay_day.SelectedValue = "" Then
                    If ddl_pay_day.SelectedValue = "EM" Then
                        paramupdate(14) = New SqlParameter("@PayDayCycleType", ddl_pay_day.SelectedValue.ToString)
                    ElseIf ddl_pay_day.SelectedValue = "" Then
                        paramupdate(14) = New SqlParameter("@PayDayCycleType", DBNull.Value)
                    End If

                    paramupdate(15) = New SqlParameter("@PaymentDayCycle", DBNull.Value)

                ElseIf ddl_pay_day.SelectedValue = "AD" Then
                    paramupdate(14) = New SqlParameter("@PayDayCycleType", ddl_pay_day.SelectedValue.ToString)
                    paramupdate(15) = New SqlParameter("@PaymentDayCycle", CInt(ddl_pay_date.SelectedValue.ToString))

                End If

                If txt_first_payment.Text.Trim = "" Then
                    paramupdate(16) = New SqlParameter("@FirstIntPayDate", DBNull.Value)

                Else
                    paramupdate(16) = New SqlParameter("@FirstIntPayDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_first_payment.Text)))

                End If

                If chk_PayPrinLastPeriod.Checked Then
                    paramupdate(17) = New SqlParameter("@PrinPaymentCycle", DBNull.Value)
                    paramupdate(18) = New SqlParameter("@PrinPayCycleType", "M")

                Else
                    paramupdate(17) = New SqlParameter("@PrinPaymentCycle", CInt(ddl_pay_rorb_money.SelectedValue.ToString))
                    paramupdate(18) = New SqlParameter("@PrinPayCycleType", ddl_rorb_money.SelectedValue.ToString)

                End If



                'paramupdate(18) = New SqlParameter("@FirstPrinPayDate", ddl_first_pay_money.SelectedValue.ToString)

                If oUser.USRGroup = "C" Or oUser.USRGroup = "A|C" Then
                    paramupdate(19) = New SqlParameter("@SendCBSFlag", ddl_sent_cbs.SelectedValue.ToString)
                    paramupdate(20) = New SqlParameter("@AccStatus", ddl_acc_status.SelectedValue.ToString)

                    If txt_close_date.Text.Trim = "" Then
                        paramupdate(21) = New SqlParameter("@CloseAccDate", DBNull.Value)

                    Else
                        paramupdate(21) = New SqlParameter("@CloseAccDate", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_close_date.Text)))

                    End If
                Else
                    paramupdate(19) = New SqlParameter("@SendCBSFlag", "0")
                    paramupdate(20) = New SqlParameter("@AccStatus", "A")
                    paramupdate(21) = New SqlParameter("@CloseAccDate", DBNull.Value)
                End If
                paramupdate(22) = New SqlParameter("@UserUpdate", oUser.LoginName)
                paramupdate(23) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
                If oUser.USRGroup = "M" Then
                    paramupdate(24) = New SqlParameter("@CostCenter", oUser.COSTCENTER)
                Else
                    paramupdate(24) = New SqlParameter("@CostCenter_1", oUser.COSTCENTER)
                End If

                paramupdate(25) = New SqlParameter("@MethodWithdrawCode", ddl_way_withdraw.SelectedValue.ToString)
                paramupdate(26) = New SqlParameter("@LastPaymentDate_not_business", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_first_payint.Text)))
                paramupdate(27) = New SqlParameter("@Remark", txt_remark.Text)

                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@AccountNo1", hdrow_id.Value)
                Utility.DatabaseConn.updateData("THOR_AccInfo", paramupdate, " where AccountNo = @AccountNo1 ", paramwhere1)




                '=============================================================
                cls_edit()
                'lblerror.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว "
                'Response.Redirect("~/uctr/Customer_Loan.aspx?p=ee")

                Dim url As String = "../uctr/Customer_Loan.aspx?p=ee"
                ErrorMessage(Me, "", "แก้ไขข้อมูลเรียบร้อยแล้ว", "", "success", url)


            End If





            loginfo.insertData()




            'dmsg.Visible = True

        Catch ex As Exception
            lblerror.Text = ex.Message
            dmsg.Visible = True
            loginfo.insertData()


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
    Public Function check_acc_dup() As Boolean

        '============= check acc dup==================
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select AccountNo from THOR_AccInfo where AccountNo = @AccountNo  "
        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================





        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function
    Public Function check_acc_dup_edit() As Boolean
        '============= check acc dup==================
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        Dim strsql As [String] = "select AccountNo from THOR_AccInfo where AccountNo = @AccountNo and AccountNo != @AccountNo1 "
        param(0) = New SqlParameter("@AccountNo", txt_acc_no.Text)
        param(1) = New SqlParameter("@AccountNo1", hd_cid_edit.Value)

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================





        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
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
            .Log_LogTable = "THOR_AccInfo"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลบัญชีลูกค้า"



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

        End If
        Dim type_cust As String
        Dim cust_detail As String

        txt_log = status_btnsave + "ข้อมูลบัญชีสินเชื่อของ CIF : " + txt_cif.Text
        txt_log += " เลขที่บัญชีสินเชื่อ : " + txt_acc_no.Text
        txt_log += " ชื่อบัญชีลูกค้า : " + txt_acc_name.Text
        txt_log += " วันที่เริ่มต้นสัญญา : " + txt_start_prom_date.Text
        txt_log += " วันที่สิ้นสุดสัญญา : " + txt_end_prom_date.Text
        txt_log += " วันที่เริ่มต้นคำนวณ : " + txt_start_date.Text
        txt_log += " ประเภทสินเชื่อ : " + ddl_type_loan.SelectedItem.ToString + ddl_subtype_loan.SelectedItem.ToString + ddl_market_code.SelectedItem.ToString
        txt_log += " วงเงินที่ขอกู้ทั้งหมด : " + txt_money.Text
        txt_log += " วิธีคำนวณการเบิกเงินต้น : " + ddl_way_withdraw.SelectedItem.Text
        txt_log += " วิธีที่ใช้ในการคำนวณ : " + ddl_way_cal.SelectedItem.Text
        txt_log += " จำนวนในการ Shift : " + txt_shift.Text
        txt_log += " วิธีการปรับวันหยุด : " + ddl_way_holiday.SelectedItem.ToString
        txt_log += " ส่วนต่างอัตราดอกเบี้ยที่คิดกับลูกค้า (Spread) : " + txt_spread.Text

        txt_log += " รอบการจ่ายดอกเบี้ย : " + ddl_pay_rorb_int.SelectedItem.ToString + " " + ddl_rorb_interest.SelectedItem.ToString
        If ddl_pay_date.Items.Count = 0 Then
            txt_log += " จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ : " + ddl_pay_day.SelectedItem.ToString

        Else
            txt_log += " จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ : " + ddl_pay_day.SelectedItem.ToString + " " + ddl_pay_date.SelectedItem.ToString

        End If

        txt_log += " วันที่ First Payment : " + txt_first_payment.Text

        If chk_PayPrinLastPeriod.Checked Then
            txt_log += " รอบการชำระเงินต้น : ชำระคืนต้นเงินกู้ทั้งจำนวนเมื่อครบกำหนดอายุเงินกู้ "
        Else
            txt_log += " รอบการชำระเงินต้น : " + ddl_pay_rorb_money.SelectedItem.ToString + " " + ddl_rorb_money.SelectedItem.ToString

        End If

        'txt_log += " วันที่ชำระเงินต้นครั้งแรก (งวดแรก) : " + ddl_first_pay_money.SelectedItem.ToString
        txt_log += " ส่งอัตราดอกเบี้ย THOR ให้ CBS : " + ddl_sent_cbs.SelectedItem.ToString
        txt_log += " สถานะบัญชี : " + ddl_acc_status.SelectedItem.ToString
        txt_log += " วันที่ปิดบัญชี : " + txt_close_date.Text




        Return txt_log
    End Function

    Protected Sub txt_money_TextChanged(sender As Object, e As EventArgs) Handles txt_money.TextChanged
        Try
            txt_money.Text = String.Format("{0:#,##0.00}", CDbl(txt_money.Text))

        Catch ex As Exception
            txt_money.Text = ""

        End Try
    End Sub
    Protected Sub txt_spread_TextChanged(sender As Object, e As EventArgs) Handles txt_spread.TextChanged
        Try
            txt_spread.Text = String.Format("{0:#,##0.00000}", CDbl(txt_spread.Text))

        Catch ex As Exception
            txt_spread.Text = ""

        End Try
    End Sub

    Protected Sub ddl_pay_day_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_pay_day.SelectedIndexChanged

        If ddl_pay_day.SelectedValue = "EM" Then
            ddl_pay_date.ClearSelection()
            ddl_pay_date.Items.Clear()
        ElseIf ddl_pay_day.SelectedValue = "AD" Then

            initddl_pay_date()
            Try
                'ddl_pay_date.SelectedValue = CInt(Right(Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_start_prom_date.Text)), 2))
                ddl_pay_date.SelectedValue = 0
            Catch ex As Exception
                ddl_pay_date.Items.Clear()
            End Try
        Else
            ddl_pay_date.ClearSelection()
            ddl_pay_date.Items.Clear()
        End If


        'condition_first_pay_money()
    End Sub
    Protected Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click

        If hdstatus_btnsave.Value = "edit" Then
            cls_edit()
        Else
            cls_save()
        End If


    End Sub
    Protected Sub txt_start_prom_date_TextChanged(sender As Object, e As EventArgs) Handles txt_start_prom_date.TextChanged



        If CDate(txt_start_prom_date.Text) < Date.Now.Date Then
            ErrorMessage_error(Me, "", "วันที่เริ่มต้นสัญญา ต้องมากกว่าหรือเท่ากับวันที่ปัจจุบันเท่านั้น", "", "error")
            txt_start_prom_date.Text = ""
            Exit Sub
        End If

        If check_holiday(CDate(txt_start_prom_date.Text)) Then 'ตรวจสอบวันหยุด
            ErrorMessage_error(Me, "", "วันที่เริ่มต้นสัญญา ต้องเป็นวันทำการเท่านั้น", "", "error")
            'txt_start_date.Text = CalculateBusinessDays_next_start_date(CDate(txt_start_date.Text), 1)
            txt_start_prom_date.Text = ""

            'If ddl_rorb_interest.SelectedValue = "M" Then 'หน่วยรอบการจ่ายดอกเบี้ยเดือน
            '    ddl_pay_date.SelectedValue = CInt(Right(Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_start_prom_date.Text)), 2))





            'Else 'หน่วยรอบการจ่ายดอกเบี้ยวัน
            '    txt_first_payment.Text = CDate(txt_start_prom_date.Text).AddDays(CDbl(ddl_pay_rorb_int.SelectedValue.ToString))


            'End If

        Else
            If ddl_rorb_interest.SelectedValue = "M" Then 'หน่วยรอบการจ่ายดอกเบี้ยเดือน

                If ddl_pay_day.SelectedValue = "AD" Then
                    initddl_pay_date()
                Else
                    ddl_pay_date.Items.Clear()
                End If
                'ddl_pay_date.SelectedValue = CInt(Right(Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_start_prom_date.Text)), 2))
                ddl_pay_date.SelectedValue = 0

            Else 'หน่วยรอบการจ่ายดอกเบี้ยเป็นวัน
                txt_first_payment.Text = CDate(txt_start_prom_date.Text).AddDays(CDbl(ddl_pay_rorb_int.SelectedValue.ToString))


            End If
        End If
        'condition_first_pay_money()


    End Sub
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

    Protected Sub ddl_rorb_interest_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_rorb_interest.SelectedIndexChanged


        If ddl_rorb_interest.SelectedValue = "M" Then 'รอบการจ่ายดอกเบี้ยเป็นเดือน
            initddl_pay_rorb_int_month()
            ddl_pay_day.Enabled = True
            ddl_pay_day.ClearSelection()
            ddl_pay_date.Enabled = True
            ddl_pay_date.ClearSelection()
            txt_first_payment.Enabled = False
            txt_first_payment.BackColor = System.Drawing.ColorTranslator.FromHtml("#e9ecef")
            txt_first_payment.Text = ""
            initddl_pay_rorb_money_month()

        Else 'รอบการจ่ายดอกเบี้ยเป็นวัน
            initddl_pay_rorb_int_day()
            ddl_pay_day.Enabled = False
            ddl_pay_day.ClearSelection()
            ddl_pay_date.Enabled = False
            ddl_pay_date.Items.Clear()
            ddl_pay_date.ClearSelection()
            txt_first_payment.Enabled = True
            txt_first_payment.BackColor = System.Drawing.Color.White
            Try
                txt_first_payment.Text = CDate(txt_start_prom_date.Text).AddDays(CDbl(ddl_pay_rorb_int.SelectedValue.ToString))

            Catch ex As Exception
                txt_first_payment.Text = ""

            End Try

            initddl_pay_rorb_money_day()
        End If
        ddl_rorb_money.SelectedValue = ddl_rorb_interest.SelectedValue

        'condition_first_pay_money()
    End Sub




    Protected Sub ddl_pay_rorb_int_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_pay_rorb_int.SelectedIndexChanged

        If ddl_rorb_interest.SelectedValue = "M" Then
            initddl_pay_rorb_money_month()
        Else
            initddl_pay_rorb_money_day()
            txt_first_payment.Text = CDate(txt_start_prom_date.Text).AddDays(CDbl(ddl_pay_rorb_int.SelectedValue.ToString))
        End If


        'condition_first_pay_money()
    End Sub
    Protected Sub txt_first_payment_TextChanged(sender As Object, e As EventArgs) Handles txt_first_payment.TextChanged
        'Or CDate(txt_first_payment.Text) <= CDate(txt_start_date.Text)
        If CDate(txt_first_payment.Text) <= Date.Now.Date Then
            ErrorMessage_error(Me, "", "วันที่ First Payment ต้องมากกว่าวันที่ปัจจุบัน", "", "error")
            txt_first_payment.Text = CDate(txt_start_prom_date.Text).AddDays(CDbl(ddl_pay_rorb_int.SelectedValue.ToString))

        End If
        'condition_first_pay_money()
    End Sub


    Protected Sub btn_mng_prinpay_Click(sender As Object, e As EventArgs) Handles btn_mng_prinpay.Click
        Session("row_id_acc") = txt_acc_no.Text
        Response.Redirect("~/uctr/add_pay_money.aspx?p=acc&m=e")
    End Sub
    Protected Sub txt_end_prom_date_TextChanged(sender As Object, e As EventArgs) Handles txt_end_prom_date.TextChanged

        If txt_start_prom_date.Text.Trim <> "" Then
            If CDate(txt_end_prom_date.Text) <= CDate(txt_start_prom_date.Text) Then
                ErrorMessage_error(Me, "", "วันที่สิ้นสุดสัญญา ต้องมากกว่าวันที่เริ่มต้นสัญญา", "", "error")
                txt_end_prom_date.Text = ""
                Exit Sub
            End If

            If check_holiday(CDate(txt_end_prom_date.Text)) Then 'ตรวจสอบวันหยุด
                ErrorMessage_error(Me, "", "วันที่สิ้นสุดสัญญา ต้องเป็นวันทำการเท่านั้น", "", "error")
                txt_end_prom_date.Text = ""


            End If
        Else
            ErrorMessage_error(Me, "", "กรุณาระบุวันที่เริ่มต้นสัญญา", "", "error")
            txt_end_prom_date.Text = ""
        End If




        'condition_pay_money()
    End Sub


    Protected Sub txt_first_payint_TextChanged(sender As Object, e As EventArgs) Handles txt_first_payint.TextChanged
        If txt_first_payint.Text.Trim <> "" And txt_start_prom_date.Text.Trim <> "" And txt_end_prom_date.Text.Trim <> "" Then
            If CDate(txt_first_payint.Text) <= CDate(txt_start_prom_date.Text) Then
                ErrorMessage_error(Me, "", "วันที่ชำระดอกเบี้ยงวดถัดไปตามสัญญา ต้องมากกว่าวันที่เริ่มต้นสัญญา", "", "error")
                txt_first_payint.Text = ""
                Exit Sub
            End If

            If CDate(txt_first_payint.Text) > CDate(txt_end_prom_date.Text) Then
                ErrorMessage_error(Me, "", "วันที่ชำระดอกเบี้ยงวดถัดไปตามสัญญา ต้องน้อยกว่าหรือเท่ากับวันที่สิ้นสุดสัญญา", "", "error")
                txt_first_payint.Text = ""
                Exit Sub
            End If

            If check_first_withdraw(txt_acc_no.Text.Trim) <> "" Then
                If check_first_withdraw(txt_acc_no.Text.Trim) >= Utility.clscheckDatetime.ConvertDateDBTh(CDate(txt_first_payint.Text)) Then 'ตรวจสอบวันที่เบิกเงินต้นงวดถัดไป
                    ErrorMessage_error(Me, "", "วันที่ชำระดอกเบี้ยถัดไปตามสัญญา ต้องมากกว่าวันที่เบิกเงินต้นถัดไป", "", "error")
                    txt_first_payint.Text = ""
                    Exit Sub

                End If
            End If

        Else
            ErrorMessage_error(Me, "", "กรุณาระบุวันที่เริ่มต้นสัญญา และวันที่สิ้นสุดสัญญา", "", "error")
            txt_first_payint.Text = ""
        End If
    End Sub
    Protected Sub chk_PayPrinLastPeriod_CheckedChanged(sender As Object, e As EventArgs) Handles chk_PayPrinLastPeriod.CheckedChanged
        If chk_PayPrinLastPeriod.Checked Then
            ddl_pay_rorb_money.Enabled = False

            'ddl_rorb_money.Enabled = False
        Else
            ddl_pay_rorb_money.Enabled = True
            ' ddl_rorb_money.Enabled = True
        End If
        ddl_pay_rorb_money.SelectedValue = "0"
    End Sub
End Class
