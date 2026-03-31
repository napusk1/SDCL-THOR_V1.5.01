Imports System.Configuration
Imports System.Data.SqlClient
Imports System.IO
Imports System.Text

Public Class Form1
    Dim Holiday_Path As String = ConfigurationSettings.AppSettings("Holidays_path")
    Dim sent_cbs_path As String = ConfigurationSettings.AppSettings("sent_cbs_path")

    'Dim returnVal As Integer = 0
    Dim con As String = ConfigurationManager.ConnectionStrings("constr").ConnectionString
    Dim returnValue As String()
    Dim date_start, date_end, date_real_pay, date_backword, settlementdate_power, backword_settlementdate As String


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'create_folder_file_holiday()_done
        'create_folder_sent_cbs()_done
        'Import_Holiday()_done
        'update_PaymentDate_THOR_PayPrincipleInfo()_done
        'update_pay_real_date_tbl_Loan_ACC_withdraw_Detail_ไม่ต้องทำ
        ' acc_loan()
        'gen_txt_file_sent_cbs()



        'returnValue = Environment.GetCommandLineArgs()
        'If returnValue.Length > 1 Then
        '    Import_Holiday()
        'Else
        '    MessageBox.Show("Nothing")
        'End If
    End Sub
    Protected Sub update_PaymentDate_THOR_PayPrincipleInfo()
        Dim Con1 As SqlConnection = New SqlConnection(con)
        Con1.Open()

        Dim objCmd As New SqlCommand()
        Dim dt As DataTable = New DataTable()
        Dim dtAdapter As New SqlDataAdapter()
        Dim ds As New DataSet()
        Dim strsql As [String] = "select  " &
                                    "ISNULL(a.AccountNo ,'') AccountNo, " &
                                    "isnull(b.PrinPayCycleType,'') PrinPayCycleType, " &
                                    "isnull(PayContractDate,'') PayContractDate1, " &
                                    "case when  PayContractDate is null  " &
                                    "then ''     " &
                                    "else right(isnull(PayContractDate,''),2)+'/'+SUBSTRING(isnull(PayContractDate,''),5,2)+'/'+LEFT(isnull(PayContractDate,''),4) end as PayContractDate     " &
                                    "from THOR_PayPrincipleInfo a " &
                                    "left join THOR_AccInfo b " &
                                    "on a.AccountNo = b.AccountNo " &
                                    "where  left(a.PayContractDate,4) >= YEAR(GETDATE())+543 "



        objCmd = New SqlCommand(strsql, Con1)

        dtAdapter.SelectCommand = objCmd

        dtAdapter.Fill(ds)
        dt = ds.Tables(0)
        dtAdapter = Nothing
        Con1.Close()

        Dim paramupdate As SqlParameter() = New SqlParameter(1) {}
        Dim paramwhere1 As SqlParameter() = New SqlParameter(2) {}
        If dt.Rows.Count > 0 Then
            For i As Integer = 0 To dt.Rows.Count - 1

                paramupdate(0) = New SqlParameter("@PaymentDate", clscheckDatetime.ConvertDateDBTh(CalculateBusinessDays_date_real_pay(CDate(dt.Rows(i)("Pay_date").ToString), 0, dt.Rows(i)("PrinPayCycleType").ToString)))


                paramwhere1(0) = New SqlParameter("@AccountNo", dt.Rows(i)("AccountNo").ToString)
                paramwhere1(1) = New SqlParameter("@PayContractDate", dt.Rows(i)("PayContractDate1").ToString)
                Utility.DatabaseConn.updateData("THOR_PayPrincipleInfo", paramupdate, " where AccountNo = @AccountNo and PayContractDate=@PayContractDate ", paramwhere1)
            Next
        End If



    End Sub
    Protected Sub update_pay_real_date_tbl_Loan_ACC_withdraw_Detail()
        Dim Con1 As SqlConnection = New SqlConnection(con)
        Con1.Open()

        Dim objCmd As New SqlCommand()
        Dim dt As DataTable = New DataTable()
        Dim dtAdapter As New SqlDataAdapter()
        Dim ds As New DataSet()
        Dim strsql As [String] = "select distinct withdraw_date as withdraw_date1, " &
                                    "case when  withdraw_date is null " &
                                    "then ''    " &
                                    "else right(isnull(withdraw_date,''),2)+'/'+SUBSTRING(isnull(withdraw_date,''),5,2)+'/'+LEFT(isnull(withdraw_date,''),4) end as withdraw_date    " &
                                    "from tbl_Loan_ACC_withdraw_Detail    "



        objCmd = New SqlCommand(strsql, Con1)

        dtAdapter.SelectCommand = objCmd

        dtAdapter.Fill(ds)
        dt = ds.Tables(0)
        dtAdapter = Nothing
        Con1.Close()

        Dim paramupdate As SqlParameter() = New SqlParameter(1) {}
        Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
        If dt.Rows.Count > 0 Then
            For i As Integer = 0 To dt.Rows.Count - 1

                'paramupdate(0) = New SqlParameter("@withdraw_Real_date", clscheckDatetime.ConvertDateDBTh(CalculateBusinessDays_date_real_pay(CDate(dt.Rows(i)("Pay_date").ToString), 0)))


                paramwhere1(0) = New SqlParameter("@withdraw_date", dt.Rows(i)("withdraw_date1").ToString)
                Utility.DatabaseConn.updateData("tbl_Loan_ACC_withdraw_Detail", paramupdate, " where withdraw_date = @withdraw_date ", paramwhere1)
            Next
        End If



    End Sub
    Public Function CalculateBusinessDays_date_real_pay(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer, ByVal type As String) As String
        'If type_pay_month_day = "1" Then
        '    StartDate = StartDate.AddMonths(CInt(txt_int_date.Text) * row)
        'Else
        '    StartDate = StartDate.AddDays(CInt(txt_int_date.Text) * row)

        'End If
        Dim startdate_month As String = StartDate.Month.ToString
        While check_holiday(StartDate)
            'If check_holiday(StartDate) Then
            StartDate = StartDate.AddDays(1)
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

            'If check_holiday1(StartDate) Then
            '    StartDate = StartDate.AddDays(1)
            'End If
            ' i += 1
        End While

        If type = "M" Then
            If startdate_month <> StartDate.Month.ToString Then
                StartDate = CalculateBusinessDaysFromInputDate_backword(StartDate, 1)
            End If
        End If



        Return StartDate
    End Function
    Protected Sub gen_txt_file_sent_cbs()

        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        Dim strsql As [String] = "select " &
                                "ISNULL(CID,'') CID, " &
                                "ISNULL(rate_sent,'0.00000') RATE " &
                                "from tbl_sent_cbs " &
                                "where date_sent_cbs = @date_sent_cbs "

        param(0) = New SqlParameter("@date_sent_cbs", clscheckDatetime.ConvertDateDBTh(Date.Now.Date))

        dt = Utility.DatabaseConn.getData(strsql, param)



        'Build the CSV file data as a Comma separated string.
        Dim txt As String = String.Empty

        'Add the Header row for CSV file.
        For Each column As DataColumn In dt.Columns
            txt += column.ColumnName + "|"c
        Next

        'Add new line.
        txt += vbCr + vbLf

        'Adding the Rows
        For Each row As DataRow In dt.Rows

            'Add the Data rows.
            txt += row("CID") + "|" + row("RATE")


            'Add new line.
            txt += vbCr + vbLf
        Next

        'Exporting to Excel

        Dim day_1 As Date = Date.Now.Date
        Dim path_year As String = CStr(CInt(day_1.Year) + 543)
        Dim path_month As String = CStr(CInt(day_1.Month))

        Dim path As String = sent_cbs_path + "\" + path_year + "\" + path_month

        File.WriteAllText(path + "\THOR_" + path_year + path_month + CStr(Date.Now.Date.Day) + ".txt", txt)
    End Sub
    Protected Sub acc_loan()
        Dim Con1 As SqlConnection = New SqlConnection(con)
        Con1.Open()
        '========================= dt for sent cbs ========================
        Dim dt_for_insert As DataTable = New DataTable("dt_for_insert")

        ' Create Column Header
        dt_for_insert.Columns.Add(New DataColumn("row", GetType(Integer)))
        dt_for_insert.Columns.Add(New DataColumn("date_sent_cbs", GetType(String)))
        dt_for_insert.Columns.Add(New DataColumn("Row_NO", GetType(String)))
        dt_for_insert.Columns.Add(New DataColumn("CID", GetType(String)))
        dt_for_insert.Columns.Add(New DataColumn("rate_real", GetType(String)))
        dt_for_insert.Columns.Add(New DataColumn("rate_sent", GetType(String)))
        '=================================================================
        Dim objCmd_acc As New SqlCommand()
        Dim dt_acc As DataTable = New DataTable()
        Dim dtAdapter_acc As New SqlDataAdapter()
        Dim ds_acc As New DataSet()
        Dim strsql_acc As [String] = "select " &
                                    "ISNULL(CID,'') cid, " &
                                    "ISNULL(Row_NO,'') Row_NO, " &
                                    "case when  settlementdate is null    " &
                                    "then ''    " &
                                    "else right(isnull(settlementdate,''),2)+'/'+SUBSTRING(isnull(settlementdate,''),5,2)+'/'+LEFT(isnull(settlementdate,''),4) end as settlementdate , " &
                                     "case when  date_end_promise is null    " &
                                    "then ''    " &
                                    "else right(isnull(date_end_promise,''),2)+'/'+SUBSTRING(isnull(date_end_promise,''),5,2)+'/'+LEFT(isnull(date_end_promise,''),4) end as date_end_promise , " &
                                    "ISNULL(BackWordShiftDay,'') BackWordShiftDay, " &
                                    "ISNULL(Spread,'') Spread, " &
                                    " isnull(Pay_Interest_Every,'') Pay_Interest_Every, " &
                                    " isnull(pay_month_date,'') pay_month_date " &
                                    "from [dbo].[tbl_Loan_ACC]  " &
                                    "where status_can_sent_cbs = '1' and date_end_promise >= '" + clscheckDatetime.ConvertDateDBTh(Date.Now.Date) + "' " &
                                    "order by CID "



        objCmd_acc = New SqlCommand(strsql_acc, Con1)

        dtAdapter_acc.SelectCommand = objCmd_acc

        dtAdapter_acc.Fill(ds_acc)
        dt_acc = ds_acc.Tables(0)
        dtAdapter_acc = Nothing

        If dt_acc.Rows.Count > 0 Then
            For a As Integer = 0 To dt_acc.Rows.Count - 1
                date_real_pay = CalculateBusinessDaysFromInputDate(CDate(dt_acc.Rows(a)("settlementdate").ToString), 0) 'วันที่ชำระจริง
                date_backword = CalculateBusinessDaysFromInputDate_backword(CDate(date_real_pay), CInt(dt_acc.Rows(a)("BackWordShiftDay").ToString)) 'วันที่ชำระจริง backword
                settlementdate_power = CalculateBusinessDays_pay_inputdate(CDate(dt_acc.Rows(a)("settlementdate").ToString), 0, CInt(dt_acc.Rows(a)("Pay_Interest_Every").ToString), dt_acc.Rows(a)("pay_month_date").ToString) 'settlementdate งวดถัดไป (บวกจำนวนงวดที่จ่าย)
                backword_settlementdate = CalculateBusinessDays_pay_inputdate(CDate(settlementdate_power), 0, CInt(dt_acc.Rows(a)("Pay_Interest_Every").ToString), dt_acc.Rows(a)("pay_month_date").ToString) 'settlementdate งวดถัดไป (บวกจำนวนงวดที่จ่าย) backword


                '===================== Create Datable masterdate sheet2 in excel ===============
                Dim dt_master_date As DataTable = New DataTable("master_date")

                ' Create Column Header
                dt_master_date.Columns.Add(New DataColumn("row", GetType(Integer)))
                dt_master_date.Columns.Add(New DataColumn("settlementdate_backword_shift", GetType(String)))
                dt_master_date.Columns.Add(New DataColumn("pay_date", GetType(String)))

                ' Add Rows
                dt_master_date.Rows.Add(0, date_backword, date_real_pay)
                ' Add Rows
                Dim forloop_dt_master As Integer = (((Date.Now.Date.Year - CDate(date_real_pay).Year) * 12) + Date.Now.Date.Month - CDate(date_real_pay).Month) / CInt(dt_acc.Rows(a)("BackWordShiftDay").ToString)
                Dim settlement_date_new As String = clscheckDatetime.ConvertDateDBTh(CDate(dt_acc.Rows(a)("date_end_promise").ToString))
                settlement_date_new = settlement_date_new.Substring(6, 2) + "/" + clscheckDatetime.ConvertDateDBTh(dt_master_date(0)("pay_date").ToString).Substring(4, 2) + "/" + clscheckDatetime.ConvertDateDBTh(dt_master_date(0)("pay_date").ToString).Substring(0, 4)

                For i = 1 To forloop_dt_master


                    dt_master_date.Rows.Add(i,
                                            CalculateBusinessDaysFromInputDate_backword(CDate(CalculateBusinessDays_pay_inputdate_power(CDate(settlement_date_new), 0, i, CInt(dt_acc.Rows(a)("Pay_Interest_Every").ToString), dt_acc.Rows(a)("pay_month_date").ToString)), CInt(dt_acc.Rows(a)("BackWordShiftDay").ToString)),
                                            CalculateBusinessDays_pay_inputdate_power(CDate(settlement_date_new), 0, i, CInt(dt_acc.Rows(a)("Pay_Interest_Every").ToString), dt_acc.Rows(a)("pay_month_date").ToString))
                Next


                '========================= Result_Daily_Accrued in Excel ========================

                Dim dt_Result_Daily_Accrued As DataTable = New DataTable("Result_Daily_Accrued")

                ' Create Column Header
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("row", GetType(Integer)))
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("busniess_day", GetType(String)))
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("business_day_1", GetType(String)))
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("THOR_rate", GetType(String)))
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("dif_business_day_1-busniess_day", GetType(String)))
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("Accrued_Daily_Compounding", GetType(String)))
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("Accrued_Daily_Compounding_full", GetType(String)))
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("Observation_Period", GetType(String)))
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("sum_multiply_Accrued_Daily_Compounding", GetType(String)))
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("sum_multiply_Accrued_Daily_Compounding_full", GetType(String)))
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("compound_thor_spread", GetType(String)))
                dt_Result_Daily_Accrued.Columns.Add(New DataColumn("compound_thor_spread_full", GetType(String)))



                Dim sum_multiply_Accrued_Daily_Compounding As Double = Accrued_Daily_Compounding(CDbl(get_thor_rate(CDate(dt_master_date(0)("settlementdate_backword_shift")))), CInt(datedif_bd_bd1(CDate(dt_master_date(0)("settlementdate_backword_shift")), CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_master_date(0)("settlementdate_backword_shift")), 1))))
                Dim compound_thor_spread1 As Double = 0
                If clscheckDatetime.ConvertDateDBTh(CDate(dt_master_date(0)("settlementdate_backword_shift"))) >= clscheckDatetime.ConvertDateDBTh(CDate(dt_master_date(0)("pay_date"))) Then
                    compound_thor_spread1 = compound_thor_spread(sum_multiply_Accrued_Daily_Compounding, datedif_bd_bd1(CDate(dt_master_date(0)("settlementdate_backword_shift")), CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_master_date(0)("settlementdate_backword_shift")), 1)), CDbl(dt_acc.Rows(a)("Spread").ToString))
                Else
                    compound_thor_spread1 = 0
                End If
                Dim Observation_Period As Integer = 0
                Observation_Period = datedif_bd_bd1(CDate(dt_master_date(0)("settlementdate_backword_shift")), CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_master_date(0)("settlementdate_backword_shift")), 1))
                ' Add Rows
                dt_Result_Daily_Accrued.Rows.Add(0,
                                         dt_master_date(0)("settlementdate_backword_shift"),
                                         CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_master_date(0)("settlementdate_backword_shift")), 1),
                                         get_thor_rate(CDate(dt_master_date(0)("settlementdate_backword_shift"))),
                                         datedif_bd_bd1(CDate(dt_master_date(0)("settlementdate_backword_shift")), CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_master_date(0)("settlementdate_backword_shift")), 1)),
                                         String.Format("{0:0.00000000}", Accrued_Daily_Compounding(CDbl(get_thor_rate(CDate(dt_master_date(0)("settlementdate_backword_shift")))), CInt(datedif_bd_bd1(CDate(dt_master_date(0)("settlementdate_backword_shift")), CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_master_date(0)("settlementdate_backword_shift")), 1))))),
                                         Accrued_Daily_Compounding(CDbl(get_thor_rate(CDate(dt_master_date(0)("settlementdate_backword_shift")))), CInt(datedif_bd_bd1(CDate(dt_master_date(0)("settlementdate_backword_shift")), CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_master_date(0)("settlementdate_backword_shift")), 1)))),
                                         Observation_Period,
                                         String.Format("{0:0.00000000}", sum_multiply_Accrued_Daily_Compounding),
                                         sum_multiply_Accrued_Daily_Compounding,
                                         String.Format("{0:0.00000}", compound_thor_spread1),
                                         compound_thor_spread1
                                           )
                ' Add Rows

                Dim thor_rate As String


                Dim aa As Integer = 1
                While clscheckDatetime.ConvertDateDBTh(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1))) <=
            clscheckDatetime.ConvertDateDBTh(Date.Now.Date.ToString)

                    '======================= Check Thor_rate =====================
                    If get_thor_rate(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1))) = "" Then

                        ' If check_holiday(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1))) Then
                        thor_rate = dt_Result_Daily_Accrued.Rows(aa - 1)("THOR_rate").ToString
                        'Else
                        ' thor_rate = 
                        'End If



                    Else
                        thor_rate = get_thor_rate(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)))

                    End If
                    '=============================================================
                    '======================= check Observation_Period & sum_multiply_Accrued_Daily_Compounding =====================
                    If check_backword_Observation_Period(dt_master_date, dt_Result_Daily_Accrued, aa - 1, CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)) Then
                        Observation_Period = 1
                        sum_multiply_Accrued_Daily_Compounding = 1 * Accrued_Daily_Compounding(CDbl(thor_rate), CInt(datedif_bd_bd1(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), 1)))))
                    Else
                        Observation_Period += CInt(datedif_bd_bd1(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), 1))))
                        sum_multiply_Accrued_Daily_Compounding *= Accrued_Daily_Compounding(CDbl(thor_rate), CInt(datedif_bd_bd1(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), 1)))))

                    End If
                    '============================================
                    '======================= CALC Compounded THORi_o +Spread =====================
                    compound_thor_spread1 = 0
                    If clscheckDatetime.ConvertDateDBTh(CDate(dt_Result_Daily_Accrued(aa - 1)("business_day_1"))) >= clscheckDatetime.ConvertDateDBTh(CDate(dt_master_date(0)("pay_date"))) Then
                        compound_thor_spread1 = compound_thor_spread(CDbl(dt_Result_Daily_Accrued(aa - CInt(dt_acc.Rows(a)("BackWordShiftDay").ToString))("sum_multiply_Accrued_Daily_Compounding_full")), CDbl(dt_Result_Daily_Accrued(aa - CDbl(dt_acc.Rows(a)("BackWordShiftDay").ToString))("Observation_Period")), CDbl(dt_acc.Rows(a)("Spread").ToString))
                    Else
                        compound_thor_spread1 = 0
                    End If
                    '============================================

                    dt_Result_Daily_Accrued.Rows.Add(aa,
                                    dt_Result_Daily_Accrued(aa - 1)("business_day_1"),
                                    CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("business_day_1")), 1),
                                    thor_rate,
                                    datedif_bd_bd1(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), 1))),
                                     String.Format("{0:0.00000000}", Accrued_Daily_Compounding(CDbl(thor_rate), CInt(datedif_bd_bd1(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), 1)))))),
                                     Accrued_Daily_Compounding(CDbl(thor_rate), CInt(datedif_bd_bd1(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), 1))))),
                                    Observation_Period,
                                    String.Format("{0:0.00000000}", sum_multiply_Accrued_Daily_Compounding),
                                    sum_multiply_Accrued_Daily_Compounding,
                                    String.Format("{0:0.00000}", compound_thor_spread1),
                                    compound_thor_spread1
                                    )

                    aa += 1
                End While

                dt_Result_Daily_Accrued.Rows.Add(dt_Result_Daily_Accrued.Rows.Count,
                                        CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(dt_Result_Daily_Accrued.Rows.Count - 1)("busniess_day")), 1),
                                        CalculateBusinessDays_Result_Daily_Accrued(CDate(CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(aa - 1)("busniess_day")), 1)), 1),
                                        "",
                                        "",
                                        "",
                                        "",
                                        "",
                                        ""
                                       )
                '================================================================================


                '========================= Result_CBS in Excel ========================
                Dim Result_CBS As DataTable = New DataTable("Result_CBS")

                ' Create Column Header
                Result_CBS.Columns.Add(New DataColumn("row", GetType(Integer)))
                Result_CBS.Columns.Add(New DataColumn("busniess_day", GetType(String)))
                Result_CBS.Columns.Add(New DataColumn("Compounded_THOR_Spread", GetType(String)))
                ' Result_CBS.Columns.Add(New DataColumn("Compounded_THOR_Spread_full", GetType(String)))
                Result_CBS.Columns.Add(New DataColumn("Observation_Period", GetType(String)))
                Result_CBS.Columns.Add(New DataColumn("rate_cbs", GetType(String)))
                Result_CBS.Columns.Add(New DataColumn("real_rate_sent_cbs", GetType(String)))



                Result_CBS.Rows.Add(0,
                            dt_master_date(0)("pay_date"),
                            get_Compounded_THOR_Spread_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, dt_master_date, dt_master_date(0)("pay_date"), 0, "pay_date"),
                            "1",
                            String.Format("{0:0.00000}", calc_rate_cbs(CDbl(get_Compounded_THOR_Spread_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, dt_master_date, dt_master_date(0)("pay_date"), 0, "pay_date")), 0, 0)),
                            String.Format("{0:0.00000}", calc_real_rate_sent_cbs(CDbl(get_Compounded_THOR_Spread_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, dt_master_date, dt_master_date(0)("pay_date"), 0, "pay_date")), 0, 0, 0))
)

                Dim Observation_Period_cbs As Integer = 1
                Dim rate_cbs As Double = 0
                Dim real_rate_cbs As Double = 0

                Dim b As Integer = 1
                While clscheckDatetime.ConvertDateDBTh(CDate(next_day_CBS(CDate(Result_CBS(b - 1)("busniess_day"))))) <=
            clscheckDatetime.ConvertDateDBTh(Date.Now.Date.ToString)
                    ' clscheckDatetime.ConvertDateDBTh(CDate(dt_master_date(dt_master_date.Rows.Count - 1)("pay_date")))

                    '======================= check Observation_Period  =====================
                    If check_backword_Observation_Period_1(dt_master_date, next_day_CBS(Result_CBS(b - 1)("busniess_day"))) Then
                        Observation_Period_cbs = 1
                        rate_cbs = get_Compounded_THOR_Spread_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, Result_CBS, next_day_CBS(Result_CBS(b - 1)("busniess_day")), b - 1, "busniess_day")
                        real_rate_cbs = rate_cbs
                    Else
                        Observation_Period_cbs += 1
                        rate_cbs = calc_rate_cbs(CDbl(get_Compounded_THOR_Spread_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, Result_CBS, next_day_CBS(Result_CBS(b - 1)("busniess_day")), b - 1, "busniess_day")), CDbl(Result_CBS(b - 1)("Compounded_THOR_Spread")), CInt(Result_CBS(b - 1)("Observation_Period")))
                        real_rate_cbs = calc_real_rate_sent_cbs(CDbl(get_Compounded_THOR_Spread_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, Result_CBS, next_day_CBS(Result_CBS(b - 1)("busniess_day")), b - 1, "busniess_day")), CDbl(Result_CBS(b - 1)("Compounded_THOR_Spread")), CInt(Result_CBS(b - 1)("Observation_Period")), CDbl(Result_CBS(b - 1)("rate_cbs")))
                    End If


                    '============================================
                    Result_CBS.Rows.Add(b,
                                next_day_CBS(Result_CBS(b - 1)("busniess_day")),
                                get_Compounded_THOR_Spread_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, Result_CBS, next_day_CBS(Result_CBS(b - 1)("busniess_day")), b - 1, "busniess_day"),
                                CStr(Observation_Period_cbs),
                                String.Format("{0:0.00000}", rate_cbs),
                                String.Format("{0:0.00000}", real_rate_cbs)
)
                    b += 1

                End While
                'MsgBox("1")
                Result_CBS.Rows.Add(Result_CBS.Rows.Count,
                            next_day_CBS(CDate(Result_CBS(Result_CBS.Rows.Count - 1)("busniess_day"))),
                            "",
                            "",
                            "",
                            ""
        )
                '================================================================================
                '========================= dt for sent cbs ========================


                dt_for_insert.Rows.Add(a + 1,
                                    clscheckDatetime.ConvertDateDBTh(Date.Now.Date),
                                    dt_acc.Rows(a)("Row_NO").ToString,
                                    dt_acc.Rows(a)("CID").ToString,
                                    Result_CBS.Rows(Result_CBS.Rows.Count - 2)("rate_cbs").ToString,
                                    Result_CBS.Rows(Result_CBS.Rows.Count - 2)("real_rate_sent_cbs").ToString
                )
                '================================================================================


            Next




        End If

        Con1.Close()
        '===================== Insert table tbl_sent_cbs ======================
        If dt_for_insert.Rows.Count > 0 Then

            Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
            paramwhere1(0) = New SqlParameter("@date_sent_cbs", clscheckDatetime.ConvertDateDBTh(Date.Now.Date))
            Utility.DatabaseConn.deleteData("tbl_sent_cbs", paramwhere1)



            Dim paraminsert As SqlParameter() = New SqlParameter(6) {}
            For i As Integer = 0 To dt_for_insert.Rows.Count - 1

                paraminsert(0) = New SqlParameter("@row_id", max_id() + 1)
                paraminsert(1) = New SqlParameter("@date_sent_cbs", clscheckDatetime.ConvertDateDBTh(Date.Now.Date))
                paraminsert(2) = New SqlParameter("@CID", dt_for_insert.Rows(i)("CID").ToString)
                paraminsert(3) = New SqlParameter("@rate_real", dt_for_insert.Rows(i)("rate_real").ToString)
                paraminsert(4) = New SqlParameter("@rate_sent", dt_for_insert.Rows(i)("rate_sent").ToString)
                paraminsert(5) = New SqlParameter("@Row_NO", dt_for_insert.Rows(i)("Row_NO").ToString)
                Utility.DatabaseConn.insertData("tbl_sent_cbs", paraminsert)
            Next
        End If
        '=======================================================================



    End Sub
    Public Function max_id() As String
        Dim max_no_cus As String = ""
        Dim dt As New Data.DataTable

        Dim strsql As [String] = "select isnull(max(row_id),0) as max_id from tbl_sent_cbs "

        dt = Utility.DatabaseConn.getData(strsql)
        max_no_cus = dt.Rows(0)("max_id").ToString
        Return max_no_cus
    End Function
    Public Function next_day_CBS(date1 As Date) As String
        Dim next_day As String
        next_day = date1.AddDays(1)
        Return next_day

    End Function
    Public Function calc_real_rate_sent_cbs(compund_thor As Double, compund_thor_1 As Double, day As Integer, rate_cbs_prev As Double) As Double
        Dim rate_real_sent_cbs As Double = compund_thor + ((compund_thor - compund_thor_1) * day)


        'If rate_real_sent_cbs < 0 Then




        '    rate_real_sent_cbs = 0
        'Else
        If rate_cbs_prev < 0 Then

            rate_real_sent_cbs += rate_cbs_prev
        Else
            rate_real_sent_cbs = compund_thor + ((compund_thor - compund_thor_1) * day)
        End If
        ' End If





        Return rate_real_sent_cbs
    End Function
    Public Function calc_rate_cbs(compund_thor As Double, compund_thor_1 As Double, day As Integer) As Double
        Dim rate_sent_cbs As Double = compund_thor + ((compund_thor - compund_thor_1) * day)
        Return rate_sent_cbs
    End Function
    Public Function get_Compounded_THOR_Spread_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued As DataTable, result_cbs As DataTable, day As String, index_dt As Integer, field As String) As String
        Dim dt_row As DataRow() = Nothing
        dt_row = dt_Result_Daily_Accrued.Select("busniess_day='" + day + "'")
        If dt_row.Count <= 0 Then

            dt_row = result_cbs.Select("busniess_day='" + CDate(result_cbs(index_dt)(field)) + "'")
            Return dt_row(0)("Compounded_THOR_Spread")
        Else
            Return dt_row(0)("compound_thor_spread")

        End If
    End Function
    Public Function check_backword_Observation_Period_1(dt_master_date As DataTable, nextday As String) As Boolean
        Dim dt_row As DataRow() = Nothing
        dt_row = dt_master_date.Select("pay_date='" + CDate(nextday) + "'")
        If dt_row.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Function check_backword_Observation_Period(dt_master_date As DataTable, dt_Result_Daily_Accrued As DataTable, index_dt As Integer, date_backword As String) As Boolean
        Dim dt_row As DataRow() = Nothing
        dt_row = dt_master_date.Select("settlementdate_backword_shift='" + CalculateBusinessDays_Result_Daily_Accrued(CDate(dt_Result_Daily_Accrued(index_dt)("busniess_day")), 1) + "'")
        If dt_row.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Function CalculateBusinessDays_Result_Daily_Accrued(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String
        'Knock the start date down one day if it is on a weekend.
        ' Dim i As Integer = 1

        StartDate = StartDate.AddDays(1)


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



        Return StartDate

    End Function
    Public Function datedif_bd_bd1(date1 As Date, date2 As Date) As String
        Dim datedif As String
        datedif = DateDiff(DateInterval.Day, date1, date2)
        Return datedif
    End Function
    Public Function compound_thor_spread(sum_multiply_Accrued_Daily_Compounding As Double, Observation_Period As Double, spread As Double) As Double
        Dim compound_thor_spread_return As Double = (FormatNumber((sum_multiply_Accrued_Daily_Compounding - 1.0) * 365 / Observation_Period, 7) + (spread / 100)) * 100
        Return compound_thor_spread_return
    End Function
    Public Function get_thor_rate(date1 As Date) As String
        Dim thor_rate As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select thor_rate from tbl_thor where thor_date = @thor_date  "
        param(0) = New SqlParameter("@thor_date", clscheckDatetime.ConvertDateDBTh(date1))

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================




        If dt.Rows.Count > 0 Then
            thor_rate = dt.Rows(0)("thor_rate").ToString
        Else
            thor_rate = ""
        End If
        Return thor_rate
    End Function
    Public Function Accrued_Daily_Compounding(thor_rate As Double, date_dif As Integer) As Double
        Dim Accrued_Daily_Compounding_return As Double
        Accrued_Daily_Compounding_return = 1 + ((thor_rate / 100) * date_dif / 365)
        Return Accrued_Daily_Compounding_return
    End Function
    Public Function check_holiday(date1 As Date) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select HO_date from tbl_holidays where HO_date = @HO_date  "
        param(0) = New SqlParameter("@HO_date", clscheckDatetime.ConvertDateDBTh(date1))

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
        param(0) = New SqlParameter("@HO_date", clscheckDatetime.ConvertDateDBTh(date1))

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================




        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function
    Public Function CalculateBusinessDays_pay_inputdate_power(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer, ByVal row As Integer, ByVal int_date As Integer, ByVal type_pay_month_day As String) As String
        'Knock the start date down one day if it is on a weekend.
        If type_pay_month_day = "1" Then
            StartDate = StartDate.AddMonths(int_date * row)

        Else
            StartDate = StartDate.AddDays(int_date * row)
        End If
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


        'Dim i As Integer = 0
        'While i <= NumberOfBusinessDays
        '    If check_holiday(StartDate) Then
        '        StartDate = StartDate.AddDays(1)
        '    End If

        '    If StartDate.DayOfWeek = DayOfWeek.Saturday Or StartDate.DayOfWeek =
        '    DayOfWeek.Sunday Then
        '        NumberOfBusinessDays -= 1
        '    End If

        '    For index = 1 To NumberOfBusinessDays
        '        Select Case StartDate.DayOfWeek
        '            Case DayOfWeek.Sunday
        '                StartDate = StartDate.AddDays(2)
        '            Case DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
        '                DayOfWeek.Thursday, DayOfWeek.Friday
        '                StartDate = StartDate.AddDays(1)
        '            Case DayOfWeek.Saturday
        '                StartDate = StartDate.AddDays(3)

        '        End Select

        '    Next

        '    'check to see if the end date is on a weekend.
        '    'If so move it ahead to Monday.
        '    'You could also bump it back to the Friday before if you desired to. 
        '    'Just change the code to -2 and -1.
        '    If StartDate.DayOfWeek = DayOfWeek.Saturday Then
        '        StartDate = StartDate.AddDays(2)
        '    ElseIf StartDate.DayOfWeek = DayOfWeek.Sunday Then
        '        StartDate = StartDate.AddDays(1)
        '    End If

        '    If check_holiday(StartDate) Then
        '        StartDate = StartDate.AddDays(1)
        '    End If
        '    i += 1
        'End While



        'Return StartDate

    End Function
    Public Function CalculateBusinessDays_pay_inputdate(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer, ByVal int_date As Integer, ByVal type_pay_month_day As String) As String
        'Knock the start date down one day if it is on a weekend.
        If type_pay_month_day = "1" Then
            StartDate = StartDate.AddMonths(int_date)

        Else
            StartDate = StartDate.AddDays(int_date)

        End If


        Dim i As Integer = 0
        While i <= NumberOfBusinessDays
            If check_holiday(StartDate) Then
                StartDate = StartDate.AddDays(1)
            End If

            If StartDate.DayOfWeek = DayOfWeek.Saturday Or StartDate.DayOfWeek =
            DayOfWeek.Sunday Then
                NumberOfBusinessDays -= 1
            End If

            For index = 1 To NumberOfBusinessDays
                Select Case StartDate.DayOfWeek
                    Case DayOfWeek.Sunday
                        StartDate = StartDate.AddDays(2)
                    Case DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                        DayOfWeek.Thursday, DayOfWeek.Friday
                        StartDate = StartDate.AddDays(1)
                    Case DayOfWeek.Saturday
                        StartDate = StartDate.AddDays(3)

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

            If check_holiday(StartDate) Then
                StartDate = StartDate.AddDays(1)
            End If
            i += 1
        End While



        Return StartDate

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
    Public Function CalculateBusinessDaysFromInputDate(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String
        'Knock the start date down one day if it is on a weekend.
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
    Protected Sub Import_Holiday()



        Dim dt As DataTable = New DataTable()
        Dim day_1 As Date = Date.Now.Date.AddDays(-1)
        Dim path_year As String = CStr(CInt(day_1.Year) + 543)
        Dim path_month As String = CStr(CInt(day_1.Month))
        Dim path_day As String = CStr(CInt(day_1.Day))

        Dim path_name As String = "Holiday_" + path_day + path_month + CStr(CInt(path_year - 543)) + ".txt"


        Dim path As String = Holiday_Path + "\" + path_year + "\" + path_month + "\" + path_name
        If File.Exists(path) Then

            Dim readText As String() = File.ReadAllLines(path, UnicodeEncoding.GetEncoding(874))

            Dim rows As List(Of String) = readText.ToList()
            Dim dc As DataColumn
            Dim headers As String() = rows(0).Split(New String() {"|"}, StringSplitOptions.None)

            dt.Columns.Add(headers(0))
            dt.Columns.Add(headers(1))


            rows.RemoveAt(0)

            Dim dr As DataRow
            Dim switch_year As String
            For Each s As String In rows
                Dim values As String() = s.Split(New String() {"|"}, StringSplitOptions.None)
                If values(0) = "T" Then
                    Exit For
                End If


                If values(0) <> "" And values(0) = "THB" Then
                    dr = dt.NewRow()

                    switch_year = CStr(CInt(values(1).Substring(4, 4) + 543)) + values(1).Substring(2, 2) + values(1).Substring(0, 2)
                    dr(0) = values(0)
                    dr(1) = switch_year




                    dt.Rows.Add(dr)
                End If

            Next
        End If


        '===========================================================================
        delete_temp_holiday()


        Dim Con1 As SqlConnection = New SqlConnection(con)
        Con1.Open()


        Dim strsql As String
        Dim cmd As New SqlCommand
        Dim sucinsert As Integer
        For i As Integer = 0 To dt.Rows.Count - 1
            strsql = " INSERT INTO [tbl_holidays_temp] "
            strsql += " ([Holiday_id] "
            strsql += " ,[HO_date] "
            strsql += " ,[HO_Des]) "
            strsql += " VALUES "
            strsql += " ('" + CStr(CInt(max_id_holiday()) + 1) + "', "
            strsql += " '" + dt.Rows(i)(1).ToString + "', "
            strsql += " '" + DBNull.Value + "') "



            cmd = New SqlCommand(strsql, Con1)

            sucinsert = cmd.ExecuteNonQuery()

        Next

        '===============มีใน หลัก แต่ไม่มีใน temp ให้ delete record นั้นในหลัก==============
        Dim objCmd_temp As New SqlCommand()
        Dim dt_temp As DataTable = New DataTable()
        Dim dtAdapter_temp As New SqlDataAdapter()
        Dim ds_temp As New DataSet()
        Dim strsql_temp As [String] = "select " &
                                    "ISNULL(a.HO_date,'') a_date, " &
                                    "ISNULL(b.HO_date,'') b_date " &
                                    "from tbl_holidays_temp a " &
                                    "right join tbl_holidays b " &
                                    "on a.HO_date = b.HO_date " &
                                    "where a.HO_date is null " &
                                    " and left(b.HO_date,4) in (select distinct left(HO_date,4) from tbl_holidays_temp) "


        objCmd_temp = New SqlCommand(strsql_temp, Con1)

        dtAdapter_temp.SelectCommand = objCmd_temp

        dtAdapter_temp.Fill(ds_temp)
        dt_temp = ds_temp.Tables(0)
        dtAdapter_temp = Nothing

        Dim sql_delete_main_ho As String
        Dim cmd_delete_main_ho As New SqlCommand

        If dt_temp.Rows.Count > 0 Then
            For i As Integer = 0 To dt_temp.Rows.Count - 1
                sql_delete_main_ho = "delete from tbl_holidays where HO_date = " + dt_temp.Rows(i)("b_date").ToString + ""

                cmd_delete_main_ho = New SqlCommand(sql_delete_main_ho, Con1)

                cmd_delete_main_ho.ExecuteNonQuery()
            Next
        End If


        '===============มีใน temp แต่ไม่มีในหลัก ให้ insert record ใน temp ในหลัก==============
        Dim objCmd_main As New SqlCommand()
        Dim dt_main As DataTable = New DataTable()
        Dim dtAdapter_main As New SqlDataAdapter()
        Dim ds_main As New DataSet()
        Dim strsql_main As [String] = "select " &
                                        "ISNULL(a.HO_date,'') a_date, " &
                                        "ISNULL(b.HO_date,'') b_date " &
                                        "from tbl_holidays_temp a " &
                                        "left join tbl_holidays b " &
                                        "on a.HO_date = b.HO_date " &
                                        "where b.HO_date is null "



        objCmd_main = New SqlCommand(strsql_main, Con1)

        dtAdapter_main.SelectCommand = objCmd_main

        dtAdapter_main.Fill(ds_main)
        dt_main = ds_main.Tables(0)
        dtAdapter_main = Nothing


        Dim strsql_insert_main As String
        Dim cmd_main As New SqlCommand
        Dim sucinsert_main As Integer
        If dt_main.Rows.Count > 0 Then

            For i As Integer = 0 To dt_main.Rows.Count - 1
                strsql_insert_main = " INSERT INTO [tbl_holidays] "
                strsql_insert_main += " ([Holiday_id] "
                strsql_insert_main += " ,[HO_date] "
                strsql_insert_main += " ,[HO_Des]) "
                strsql_insert_main += " VALUES "
                strsql_insert_main += " ('" + CStr(CInt(max_id_holiday_main()) + 1) + "', "
                strsql_insert_main += " '" + dt_main.Rows(i)("a_date").ToString + "', "
                strsql_insert_main += " '" + DBNull.Value + "') "



                cmd_main = New SqlCommand(strsql_insert_main, Con1)

                sucinsert_main = cmd_main.ExecuteNonQuery()

            Next
        End If


        Con1.Close()

    End Sub
    Protected Sub delete_temp_holiday()
        Dim myConn As SqlConnection = New SqlConnection(con)
        myConn.Open()

        Dim sqlstring As String = "delete from tbl_holidays_temp"

        Dim cmd As New SqlCommand


        cmd = New SqlCommand(sqlstring, myConn)

        cmd.ExecuteNonQuery()
        myConn.Close()


    End Sub
    Public Function max_id_holiday() As String
        Dim max_no_cus As String = ""
        Dim dt As New Data.DataTable
        Dim Con1 As SqlConnection = New SqlConnection(con)
        Con1.Open()
        Dim objCmd As New SqlCommand()
        Dim dtAdapter As New SqlDataAdapter()
        Dim ds As New DataSet()
        Dim strsql As [String] = "select isnull(max(Holiday_id),0) as max_id from tbl_holidays_temp "

        objCmd = New SqlCommand(strsql, Con1)

        dtAdapter.SelectCommand = objCmd

        dtAdapter.Fill(ds)
        dt = ds.Tables(0)
        dtAdapter = Nothing
        Con1.Close()
        max_no_cus = dt.Rows(0)("max_id").ToString
        Return max_no_cus
    End Function
    Public Function max_id_holiday_main() As String
        Dim max_no_cus As String = ""
        Dim dt As New Data.DataTable
        Dim Con1 As SqlConnection = New SqlConnection(con)
        Con1.Open()
        Dim objCmd As New SqlCommand()
        Dim dtAdapter As New SqlDataAdapter()
        Dim ds As New DataSet()
        Dim strsql As [String] = "select isnull(max(Holiday_id),0) as max_id from tbl_holidays "

        objCmd = New SqlCommand(strsql, Con1)

        dtAdapter.SelectCommand = objCmd

        dtAdapter.Fill(ds)
        dt = ds.Tables(0)
        dtAdapter = Nothing
        Con1.Close()
        max_no_cus = dt.Rows(0)("max_id").ToString
        Return max_no_cus
    End Function
    Protected Sub create_folder_file_holiday()

        Dim day_1 As Date = Date.Now.Date.AddDays(-1)
        Dim path_year As String = CStr(CInt(day_1.Year) + 543)
        Dim path_month As String = CStr(CInt(day_1.Month))

        Dim path As String = Holiday_Path + "\" + path_year + "\" + path_month

        If Not Directory.Exists(path) Then
            Directory.CreateDirectory(path)
        End If
    End Sub
    Protected Sub create_folder_sent_cbs()

        Dim day_1 As Date = Date.Now.Date
        Dim path_year As String = CStr(CInt(day_1.Year) + 543)
        Dim path_month As String = CStr(CInt(day_1.Month))

        Dim path As String = sent_cbs_path + "\" + path_year + "\" + path_month

        If Not Directory.Exists(path) Then
            Directory.CreateDirectory(path)
        End If
    End Sub
End Class
