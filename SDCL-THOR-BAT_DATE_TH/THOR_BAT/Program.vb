Imports System.Configuration
Imports System.Data.SqlClient
Imports System.Deployment
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports THOR_BAT.Utility
Imports WinSCP

Module Program
    Dim download_path As String = ConfigurationSettings.AppSettings("download_path")
    Dim THORToCBS As String = ConfigurationSettings.AppSettings("THORToCBS")
    Dim THOR_CompRateInfo_BK_day As String = ConfigurationSettings.AppSettings("THOR_CompRateInfo_BK_day")
    Dim THOR_Compound_BK_day As String = ConfigurationSettings.AppSettings("THOR_Compound_BK_day")
    Dim THOR_RateToCBS_BK_day As String = ConfigurationSettings.AppSettings("THOR_RateToCBS_BK_day")
    Dim HostName_Sent_CBS As String = ConfigurationSettings.AppSettings("HostName_Sent_CBS")
    Dim HostName_Get_Holiday As String = ConfigurationSettings.AppSettings("HostName_Get_Holiday")
    Dim UserName_Sent_CBS As String = ConfigurationSettings.AppSettings("UserName_Sent_CBS")
    Dim UserName_Get_Holiday As String = ConfigurationSettings.AppSettings("UserName_Get_Holiday")
    Dim PortNumber As String = ConfigurationSettings.AppSettings("PortNumber")
    Dim SshHostKeyFingerprint_Sent_CBS As String = ConfigurationSettings.AppSettings("SshHostKeyFingerprint_Sent_CBS")
    Dim SshHostKeyFingerprint_Get_Holiday As String = ConfigurationSettings.AppSettings("SshHostKeyFingerprint_Get_Holiday")
    Dim SshPrivateKeyPath_Sent_CBS As String = ConfigurationSettings.AppSettings("SshPrivateKeyPath_Sent_CBS")
    Dim SshPrivateKeyPath_Get_Holiday As String = ConfigurationSettings.AppSettings("SshPrivateKeyPath_Get_Holiday")
    Dim Remote_Holiday_path As String = ConfigurationSettings.AppSettings("Remote_Holiday_path")
    Dim Remote_THORToCBS As String = ConfigurationSettings.AppSettings("Remote_THORToCBS")
    Dim Holiday_file As String = ConfigurationSettings.AppSettings("Holiday_file")
    Dim House_keeping_Holiday_file As String = ConfigurationSettings.AppSettings("House_keeping_Holiday_file")
    Dim House_keeping_Sent_CBS_File As String = ConfigurationSettings.AppSettings("House_keeping_Sent_CBS_File")
    Dim House_keeping_Sent_CBS_File_On_SFTP As String = ConfigurationSettings.AppSettings("House_keeping_Sent_CBS_File_On_SFTP")
    Dim House_keeping_File_LOG As String = ConfigurationSettings.AppSettings("House_keeping_File_LOG")
    Dim House_keeping_File_LOG_Error_Path As String = ConfigurationSettings.AppSettings("House_keeping_File_LOG_Error_Path")
    Dim House_keeping_File_LOG_Trace_Path As String = ConfigurationSettings.AppSettings("House_keeping_File_LOG_Trace_Path")
    Dim con As String = ConfigurationManager.ConnectionStrings("constr").ConnectionString
    Private ReadOnly ErrorLogger_holiday As log4net.ILog = log4net.LogManager.GetLogger("ErrorLog_Import_holiday")
    Private ReadOnly TraceLogger_holiday As log4net.ILog = log4net.LogManager.GetLogger("TraceLog_Import_holiday")
    Private ReadOnly ErrorLogger_update_PaymentDate As log4net.ILog = log4net.LogManager.GetLogger("ErrorLog_update_PaymentDate")
    Private ReadOnly TraceLogger_update_PaymentDate As log4net.ILog = log4net.LogManager.GetLogger("TraceLog_update_PaymentDate")
    Private ReadOnly ErrorLogger_calc_rate_sent_cbs As log4net.ILog = log4net.LogManager.GetLogger("ErrorLogger_calc_rate_sent_cbs")
    Private ReadOnly TraceLogger_calc_rate_sent_cbs As log4net.ILog = log4net.LogManager.GetLogger("TraceLogger_calc_rate_sent_cbs")
    Private ReadOnly ErrorLogger_mng_THOR_CompRateInfo As log4net.ILog = log4net.LogManager.GetLogger("ErrorLogger_mng_THOR_CompRateInfo")
    Private ReadOnly TraceLogger_mng_THOR_CompRateInfo As log4net.ILog = log4net.LogManager.GetLogger("TraceLogger_mng_THOR_CompRateInfo")
    Dim winscptimeout_hr As String = ConfigurationSettings.AppSettings("winscptimeout_hr")
    Dim winscptimeout_min As String = ConfigurationSettings.AppSettings("winscptimeout_min")
    Dim winscptimeout_sec As String = ConfigurationSettings.AppSettings("winscptimeout_sec")
    Dim winscptimeout_millisec As String = ConfigurationSettings.AppSettings("winscptimeout_millisec")


    Dim calc_startdate, calc_startdate_not_business, calc_backword_date_start, calc_end_date, calc_end_date_business _
        , calc_end_date_not_business, calc_end_date_shift, calc_backword_date_end, calc_backward_firstdate _
        , calc_business_firstdate, InstallIntNo As String
    Dim dt_Result_Daily_Accrued As New DataTable
    Dim dt_Result_CBS As New DataTable
    Dim dt_date_withdraw As New DataTable
    Dim dt_date_prinpay As New DataTable
    Dim dt As New System.Data.DataTable
    Dim dt_Result_Daily_Accrued_to_DB As New System.Data.DataTable
    Dim dt_Result_CBS_to_DB As New System.Data.DataTable
    Dim dr_Result_Daily_Accrued_to_DB As DataRow()
    Dim dr_Result_CBS_to_DB As DataRow()
    Dim returnValue As String()
    Dim argcmd As String


    Sub Main(args As String())

        ' log4net.Config.XmlConfigurator.Configure()
        CultureInfo.DefaultThreadCurrentCulture = New CultureInfo("th-TH")
        CultureInfo.DefaultThreadCurrentUICulture = New CultureInfo("th-TH")

        args = System.Environment.GetCommandLineArgs()


        If args(1) = "Holiday" Then
            Manage_THOR_BatchDataControl()
            GetFile_Holiday()
            Import_Holiday()
        End If
        If args(1) = "update_PaymentDate" Then
            Manage_THOR_BatchDataControl()
            update_PaymentDate_THOR_PayPrincipleInfo()
        End If
        If args(1) = "calc_rate_sent_cbs" Then
            argcmd = ""
            Manage_THOR_BatchDataControl()
            P2_THOR_CompRateInfo()
            calc_rate_sent_cbs()
            House_keeping_File_Log_()
        End If
        If args(1) = "calc_rate_sent_cbs_oper" Then
            argcmd = "calc_rate_sent_cbs_oper"
            Manage_THOR_BatchDataControl()
            P2_THOR_CompRateInfo()
            calc_rate_sent_cbs()
            House_keeping_File_Log_()
        End If

        ' calc_rate_sent_cbs()


        'argcmd = ""
        'Manage_THOR_BatchDataControl()
        'P2_THOR_CompRateInfo()
        'calc_rate_sent_cbs()
        'House_keeping_File_Log_()


    End Sub
    Public Sub delete_data_THOR_CompoundDaily()
        TraceLogger_calc_rate_sent_cbs.Debug("...delete_data_THOR_CompoundDaily Start...")
        Dim myConn As SqlConnection = New SqlConnection(con)
        myConn.Open()
        Try
            Dim sqlstring As String = "delete from THOR_CompoundDaily"

            Dim cmd As New SqlCommand

            cmd = New SqlCommand(sqlstring, myConn)

            cmd.ExecuteNonQuery()
            TraceLogger_calc_rate_sent_cbs.Debug("delete_data_THOR_CompoundDaily Processing")
        Catch ex As Exception
            ErrorLogger_calc_rate_sent_cbs.Error(ex.Message + " " + ex.StackTrace)
        Finally
            myConn.Close()
            TraceLogger_calc_rate_sent_cbs.Debug("...delete_data_THOR_CompoundDaily End...")
        End Try


    End Sub
    Public Sub gen_txt_file_sent_CBS()
        TraceLogger_calc_rate_sent_cbs.Debug("...Create txt File To CBS Start...")
        Try
            Dim dt As New System.Data.DataTable

            Dim strsql As [String] = "select " &
                                        "ISNULL(a.AccountNo,'') AccountNo,    " &
                                        "ISNULL(a.RateToCBS,0) RateToCBS      " &
                                        "from THOR_CompoundDaily a   " &
                                        "inner join THOR_AccInfo b   " &
                                        "on a.AccountNo = b.AccountNo   " &
                                        "where b.SendCBSFlag = '1' and b.AccStatus = 'A'  "


            dt = DatabaseConn.getData(strsql)

            Dim txt As String = ""
            txt += "CID|Spread|"
            txt += vbCr & vbLf
            TraceLogger_calc_rate_sent_cbs.Debug("ชื่อ txt file : " + "RateTHOR_" & clscheckDatetime.ConvertDateDBTh(Date.Now.Date))
            'TraceLogger_calc_rate_sent_cbs.Debug(txt)

            If dt.Rows.Count > 0 Then

                For i As Integer = 0 To dt.Rows.Count - 1
                    txt += dt.Rows(i)("AccountNo").ToString + "|" + dt.Rows(i)("RateToCBS").ToString + "|"
                    txt += vbCr & vbLf
                    'TraceLogger_calc_rate_sent_cbs.Debug(txt)

                Next
            Else
                txt += vbCr & vbLf
                ' TraceLogger_calc_rate_sent_cbs.Debug(txt)
            End If

            File.WriteAllText(THORToCBS & "RateTHOR_" & clscheckDatetime.ConvertDateDBTh(Date.Now.Date) & ".txt", txt)

            Dim date_file_del As String = clscheckDatetime.ConvertDateDBTh(Date.Now.Date.AddDays(-CInt(House_keeping_Sent_CBS_File)))
            TraceLogger_calc_rate_sent_cbs.Debug("...ลบไฟล์ RateTHOR ที่มีวันที่มากกว่า " + House_keeping_Sent_CBS_File + " วัน Start...")
            For Each file As IO.FileInfo In New IO.DirectoryInfo(THORToCBS).GetFiles

                'Console.WriteLine((Now - file.LastWriteTime).Days)
                'Console.WriteLine("File Name: {0}", file.Name)
                'Console.WriteLine("Last Accessed: {0}", file.LastWriteTime)
                'If (Now - file.LastWriteTime).Days > CInt(House_keeping_Sent_CBS_File) Then
                If CInt(file.Name.Substring(9, 8).ToString) < CInt(date_file_del) Then
                    TraceLogger_calc_rate_sent_cbs.Debug("ลบไฟล์ : " + file.Name.ToString + "")
                    file.Delete()

                End If
            Next
            TraceLogger_calc_rate_sent_cbs.Debug("...ลบไฟล์ RateTHOR ที่มีวันที่มากกว่า " + House_keeping_Sent_CBS_File + " วัน End...")



        Catch ex As Exception
            ErrorLogger_calc_rate_sent_cbs.Error(ex.Message + " " + ex.StackTrace)
            update_StepBatch_fail(ex.Message + " " + ex.StackTrace)
        Finally
            TraceLogger_calc_rate_sent_cbs.Debug("...Create txt File To CBS End...")
        End Try

    End Sub
    Public Function check_data_THOR_CompoundDaily(trandate As String, accountNo As String) As Boolean
        Dim dt_THOR_Compound As New System.Data.DataTable
        Dim strsql_THOR_Compound As [String]
        Dim param As SqlParameter() = New SqlParameter(2) {}
        strsql_THOR_Compound = "select * " &
                                        "from THOR_Compound  where TranDate = @TranDate and AccountNo=@AccountNo "

        param(0) = New SqlParameter("@TranDate", trandate)
        param(1) = New SqlParameter("@AccountNo", accountNo)
        dt_THOR_Compound = DatabaseConn.getData(strsql_THOR_Compound, param)
        If dt_THOR_Compound.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If


    End Function
    Public Function check_data_THOR_CompRateInfo_BK(THORDate As String) As Boolean
        Dim dt_THOR_CompRateInfo_BK As New System.Data.DataTable
        Dim strsql_THOR_CompRateInfo_BK As [String]
        Dim param As SqlParameter() = New SqlParameter(2) {}
        strsql_THOR_CompRateInfo_BK = "select * " &
                                        "from THOR_CompRateInfo_BK  where THORDate = @THORDate"

        param(0) = New SqlParameter("@THORDate", THORDate)

        dt_THOR_CompRateInfo_BK = DatabaseConn.getData(strsql_THOR_CompRateInfo_BK, param)
        If dt_THOR_CompRateInfo_BK.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If


    End Function
    Public Function check_data_THOR_Compound_BK(trandate As String, accountNo As String) As Boolean
        Dim dt_THOR_Compound As New System.Data.DataTable
        Dim strsql_THOR_Compound As [String]
        Dim param As SqlParameter() = New SqlParameter(2) {}
        strsql_THOR_Compound = "select * " &
                                        "from THOR_Compound_BK  where TranDate = @TranDate and AccountNo=@AccountNo "

        param(0) = New SqlParameter("@TranDate", trandate)
        param(1) = New SqlParameter("@AccountNo", accountNo)
        dt_THOR_Compound = DatabaseConn.getData(strsql_THOR_Compound, param)
        If dt_THOR_Compound.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If



    End Function
    Public Function check_data_THOR_RateToCBS_BK(busniess_day As String, accountNo As String) As Boolean
        Dim dt_THOR_RateToCBS_BK As New System.Data.DataTable
        Dim strsql_THOR_RateToCBS_BK As [String]
        Dim param As SqlParameter() = New SqlParameter(2) {}
        strsql_THOR_RateToCBS_BK = "select * " &
                                        "from THOR_RateToCBS_BK  where busniess_day = @busniess_day and AccountNo=@AccountNo "

        param(0) = New SqlParameter("@busniess_day", busniess_day)
        param(1) = New SqlParameter("@AccountNo", accountNo)
        dt_THOR_RateToCBS_BK = DatabaseConn.getData(strsql_THOR_RateToCBS_BK, param)
        If dt_THOR_RateToCBS_BK.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If


    End Function
    Public Sub move_data_THOR_CompoundDaily_to_THOR_Compound()
        TraceLogger_calc_rate_sent_cbs.Debug("...move_data_THOR_CompoundDaily_to_THOR_Compound Start...")
        Try
            Dim paraminsert_THOR_Compound As SqlParameter() = New SqlParameter(7) {}
            Dim paramupdate_THOR_Compound As SqlParameter() = New SqlParameter(5) {}
            Dim paramwhere_THOR_Compound As SqlParameter() = New SqlParameter(2) {}
            Dim dt_THOR_CompoundDaily As New System.Data.DataTable


            Dim strsql_THOR_CompoundDaily As [String] = "select * " &
                                        "from THOR_CompoundDaily   "





            dt_THOR_CompoundDaily = DatabaseConn.getData(strsql_THOR_CompoundDaily)


            If dt_THOR_CompoundDaily.Rows.Count > 0 Then
                For i As Integer = 0 To dt_THOR_CompoundDaily.Rows.Count - 1

                    If check_data_THOR_CompoundDaily(dt_THOR_CompoundDaily.Rows(i)("TranDate").ToString, dt_THOR_CompoundDaily.Rows(i)("AccountNo").ToString) Then

                        'paramupdate_THOR_Compound(0) = New SqlParameter("@THORDate", dt_THOR_CompoundDaily.Rows(i)("THORDate").ToString)
                        'paramupdate_THOR_Compound(1) = New SqlParameter("@CompoundRate", dt_THOR_CompoundDaily.Rows(i)("CompoundRate").ToString)
                        'paramupdate_THOR_Compound(2) = New SqlParameter("@CompoundRateSpread", dt_THOR_CompoundDaily.Rows(i)("CompoundRateSpread").ToString)
                        'paramupdate_THOR_Compound(3) = New SqlParameter("@NumDayAccrual", dt_THOR_CompoundDaily.Rows(i)("NumDayAccrual").ToString)
                        'paramupdate_THOR_Compound(4) = New SqlParameter("@RateToCBS", dt_THOR_CompoundDaily.Rows(i)("RateToCBS").ToString)

                        'paramwhere_THOR_Compound(0) = New SqlParameter("@AccountNo1", dt_THOR_CompoundDaily.Rows(i)("AccountNo").ToString)
                        'paramwhere_THOR_Compound(1) = New SqlParameter("@TranDate1", dt_THOR_CompoundDaily.Rows(i)("TranDate").ToString)
                        'Utility.DatabaseConn.updateData("THOR_Compound", paramupdate_THOR_Compound, " where AccountNo = @AccountNo1 and TranDate = @TranDate1 ", paramwhere_THOR_Compound)

                        'TraceLogger_calc_rate_sent_cbs.Debug("Update AccountNo : " + dt_THOR_CompoundDaily.Rows(i)("AccountNo").ToString)
                        'TraceLogger_calc_rate_sent_cbs.Debug("Update TranDate : " + dt_THOR_CompoundDaily.Rows(i)("TranDate").ToString)
                        'TraceLogger_calc_rate_sent_cbs.Debug("Update THORDate : " + dt_THOR_CompoundDaily.Rows(i)("THORDate").ToString)
                        'TraceLogger_calc_rate_sent_cbs.Debug("Update CompoundRate : " + dt_THOR_CompoundDaily.Rows(i)("CompoundRate").ToString)
                        'TraceLogger_calc_rate_sent_cbs.Debug("Update CompoundRateSpread : " + dt_THOR_CompoundDaily.Rows(i)("CompoundRateSpread").ToString)
                        'TraceLogger_calc_rate_sent_cbs.Debug("Update NumDayAccrual : " + dt_THOR_CompoundDaily.Rows(i)("NumDayAccrual").ToString)
                        'TraceLogger_calc_rate_sent_cbs.Debug("Update RateToCBS : " + dt_THOR_CompoundDaily.Rows(i)("RateToCBS").ToString)
                        'TraceLogger_calc_rate_sent_cbs.Debug("==============================================================")

                    Else
                        paraminsert_THOR_Compound(0) = New SqlParameter("@AccountNo", dt_THOR_CompoundDaily.Rows(i)("AccountNo").ToString)
                        paraminsert_THOR_Compound(1) = New SqlParameter("@TranDate", dt_THOR_CompoundDaily.Rows(i)("TranDate").ToString)
                        paraminsert_THOR_Compound(2) = New SqlParameter("@THORDate", dt_THOR_CompoundDaily.Rows(i)("THORDate").ToString)
                        paraminsert_THOR_Compound(3) = New SqlParameter("@CompoundRate", dt_THOR_CompoundDaily.Rows(i)("CompoundRate").ToString)
                        paraminsert_THOR_Compound(4) = New SqlParameter("@CompoundRateSpread", dt_THOR_CompoundDaily.Rows(i)("CompoundRateSpread").ToString)
                        paraminsert_THOR_Compound(5) = New SqlParameter("@NumDayAccrual", dt_THOR_CompoundDaily.Rows(i)("NumDayAccrual").ToString)
                        paraminsert_THOR_Compound(6) = New SqlParameter("@RateToCBS", dt_THOR_CompoundDaily.Rows(i)("RateToCBS").ToString)

                        DatabaseConn.insertData("THOR_Compound", paraminsert_THOR_Compound)

                        TraceLogger_calc_rate_sent_cbs.Debug("Insert AccountNo : " + dt_THOR_CompoundDaily.Rows(i)("AccountNo").ToString)
                        TraceLogger_calc_rate_sent_cbs.Debug("Insert TranDate : " + dt_THOR_CompoundDaily.Rows(i)("TranDate").ToString)
                        TraceLogger_calc_rate_sent_cbs.Debug("Insert THORDate : " + dt_THOR_CompoundDaily.Rows(i)("THORDate").ToString)
                        TraceLogger_calc_rate_sent_cbs.Debug("Insert CompoundRate : " + dt_THOR_CompoundDaily.Rows(i)("CompoundRate").ToString)
                        TraceLogger_calc_rate_sent_cbs.Debug("Insert CompoundRateSpread : " + dt_THOR_CompoundDaily.Rows(i)("CompoundRateSpread").ToString)
                        TraceLogger_calc_rate_sent_cbs.Debug("Insert NumDayAccrual : " + dt_THOR_CompoundDaily.Rows(i)("NumDayAccrual").ToString)
                        TraceLogger_calc_rate_sent_cbs.Debug("Insert RateToCBS : " + dt_THOR_CompoundDaily.Rows(i)("RateToCBS").ToString)
                        TraceLogger_calc_rate_sent_cbs.Debug("==============================================================")
                    End If

                Next
            Else

                TraceLogger_calc_rate_sent_cbs.Debug("ไม่มีข้อมูลใน THOR_CompoundDaily")
            End If


        Catch ex As Exception
            ErrorLogger_calc_rate_sent_cbs.Error(ex.Message + " " + ex.StackTrace)
        Finally
            TraceLogger_calc_rate_sent_cbs.Debug("...move_data_THOR_CompoundDaily_to_THOR_Compound End...")
        End Try

    End Sub
    Public Sub move_data_THOR_Compound_to_THOR_Compound_BK()
        '================== Move THOR_Compound more than 365 to THOR_Compound_BK ==================
        TraceLogger_calc_rate_sent_cbs.Debug("...Move THOR_Compound more than 365 to THOR_Compound_BK Start...")
        Dim date_365 As Date = Date.Now.Date.AddDays(-CInt(THOR_Compound_BK_day))
        Try
            Dim dt_THOR_Compound As New System.Data.DataTable
            Dim param_THOR_Compound As SqlParameter() = New SqlParameter(1) {}

            Dim strsql_THOR_Compound As [String] = "select * from THOR_Compound where TranDate < @TranDate  "
            param_THOR_Compound(0) = New SqlParameter("@TranDate", clscheckDatetime.ConvertDateDBTh(date_365))

            dt_THOR_Compound = DatabaseConn.getData(strsql_THOR_Compound, param_THOR_Compound)
            Dim paraminsert_THOR_Compound_BK As SqlParameter() = New SqlParameter(7) {}
            Dim paramupdate_THOR_Compound_BK As SqlParameter() = New SqlParameter(5) {}
            Dim paramwhere_update As SqlParameter() = New SqlParameter(2) {}
            Dim paramwhere_del As SqlParameter() = New SqlParameter(1) {}
            If dt_THOR_Compound.Rows.Count > 0 Then
                For i As Integer = 0 To dt_THOR_Compound.Rows.Count - 1
                    If check_data_THOR_Compound_BK(dt_THOR_Compound.Rows(i)("TranDate").ToString, dt_THOR_Compound.Rows(i)("AccountNo").ToString) Then

                        paramupdate_THOR_Compound_BK(0) = New SqlParameter("@THORDate", dt_THOR_Compound.Rows(i)("THORDate").ToString)
                        paramupdate_THOR_Compound_BK(1) = New SqlParameter("@CompoundRate", dt_THOR_Compound.Rows(i)("CompoundRate").ToString)
                        paramupdate_THOR_Compound_BK(2) = New SqlParameter("@CompoundRateSpread", dt_THOR_Compound.Rows(i)("CompoundRateSpread").ToString)
                        paramupdate_THOR_Compound_BK(3) = New SqlParameter("@NumDayAccrual", dt_THOR_Compound.Rows(i)("NumDayAccrual").ToString)
                        paramupdate_THOR_Compound_BK(4) = New SqlParameter("@RateToCBS", dt_THOR_Compound.Rows(i)("RateToCBS").ToString)

                        paramwhere_update(0) = New SqlParameter("@AccountNo1", dt_THOR_Compound.Rows(i)("AccountNo").ToString)
                        paramwhere_update(1) = New SqlParameter("@TranDate1", dt_THOR_Compound.Rows(i)("TranDate").ToString)
                        Utility.DatabaseConn.updateData("THOR_Compound_BK", paramupdate_THOR_Compound_BK, " where AccountNo = @AccountNo1 and TranDate = @TranDate1 ", paramwhere_update)

                    Else
                        paraminsert_THOR_Compound_BK(0) = New SqlParameter("@AccountNo", dt_THOR_Compound.Rows(i)("AccountNo").ToString)
                        paraminsert_THOR_Compound_BK(1) = New SqlParameter("@TranDate", dt_THOR_Compound.Rows(i)("TranDate").ToString)
                        paraminsert_THOR_Compound_BK(2) = New SqlParameter("@THORDate", dt_THOR_Compound.Rows(i)("THORDate").ToString)
                        paraminsert_THOR_Compound_BK(3) = New SqlParameter("@CompoundRate", dt_THOR_Compound.Rows(i)("CompoundRate").ToString)
                        paraminsert_THOR_Compound_BK(4) = New SqlParameter("@CompoundRateSpread", dt_THOR_Compound.Rows(i)("CompoundRateSpread").ToString)
                        paraminsert_THOR_Compound_BK(5) = New SqlParameter("@NumDayAccrual", dt_THOR_Compound.Rows(i)("NumDayAccrual").ToString)
                        paraminsert_THOR_Compound_BK(6) = New SqlParameter("@RateToCBS", dt_THOR_Compound.Rows(i)("RateToCBS").ToString)


                        DatabaseConn.insertData("THOR_Compound_BK", paraminsert_THOR_Compound_BK)
                    End If





                    paramwhere_del(0) = New SqlParameter("@TranDate", dt_THOR_Compound.Rows(i)("TranDate").ToString)
                    DatabaseConn.deleteData("THOR_Compound", paramwhere_del)

                    TraceLogger_calc_rate_sent_cbs.Debug("=====================================================")
                    TraceLogger_calc_rate_sent_cbs.Debug("AccountNo : " + dt_THOR_Compound.Rows(i)("AccountNo").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("TranDate : " + dt_THOR_Compound.Rows(i)("TranDate").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("THORDate : " + dt_THOR_Compound.Rows(i)("THORDate").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("CompoundRate : " + dt_THOR_Compound.Rows(i)("CompoundRate").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("CompoundRateSpread : " + dt_THOR_Compound.Rows(i)("CompoundRateSpread").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("NumDayAccrual : " + dt_THOR_Compound.Rows(i)("NumDayAccrual").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("RateToCBS : " + dt_THOR_Compound.Rows(i)("RateToCBS").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("=====================================================")
                Next
            Else
                TraceLogger_calc_rate_sent_cbs.Debug("ไม่มีข้อมูลที่ Move ไป THOR_Compound_BK")

            End If
        Catch ex As Exception
            ErrorLogger_calc_rate_sent_cbs.Error(ex.Message + " " + ex.StackTrace)

        Finally
            TraceLogger_calc_rate_sent_cbs.Debug("...Move THOR_Compound more than 365 to THOR_Compound_BK End...")

        End Try
    End Sub
    Public Sub move_dataTHOR_RateToCBS_to_THOR_RateToCBS_BK()
        '================== Move THOR_Compound more than 365 to THOR_Compound_BK ==================
        TraceLogger_calc_rate_sent_cbs.Debug("...Move THOR_RateToCBS more than 365 to THOR_RateToCBS_BK Start...")
        Dim date_365 As Date = Date.Now.Date.AddDays(-CInt(THOR_RateToCBS_BK_day))
        Try
            Dim dt_THOR_RateToCBS As New System.Data.DataTable
            Dim param_THOR_RateToCBS As SqlParameter() = New SqlParameter(1) {}

            Dim strsql_THOR_RateToCBS As [String] = "select * from THOR_RateToCBS where busniess_day < @busniess_day  "
            param_THOR_RateToCBS(0) = New SqlParameter("@busniess_day", clscheckDatetime.ConvertDateDBTh(date_365))

            dt_THOR_RateToCBS = DatabaseConn.getData(strsql_THOR_RateToCBS, param_THOR_RateToCBS)
            Dim paraminsert_THOR_RateToCBS_BK As SqlParameter() = New SqlParameter(9) {}
            Dim paramupdate_THOR_RateToCBS_BK As SqlParameter() = New SqlParameter(7) {}
            Dim paramwhere_update As SqlParameter() = New SqlParameter(2) {}
            Dim paramwhere_del As SqlParameter() = New SqlParameter(1) {}
            If dt_THOR_RateToCBS.Rows.Count > 0 Then
                For i As Integer = 0 To dt_THOR_RateToCBS.Rows.Count - 1

                    If check_data_THOR_RateToCBS_BK(dt_THOR_RateToCBS.Rows(i)("busniess_day").ToString, dt_THOR_RateToCBS.Rows(i)("AccountNo").ToString) Then
                        paramupdate_THOR_RateToCBS_BK(0) = New SqlParameter("@THOR_Date", dt_THOR_RateToCBS.Rows(i)("THOR_Date").ToString)
                        paramupdate_THOR_RateToCBS_BK(1) = New SqlParameter("@Compounded_THOR_Spread", dt_THOR_RateToCBS.Rows(i)("Compounded_THOR_Spread").ToString)
                        paramupdate_THOR_RateToCBS_BK(2) = New SqlParameter("@Observation_Period", dt_THOR_RateToCBS.Rows(i)("Observation_Period").ToString)
                        paramupdate_THOR_RateToCBS_BK(3) = New SqlParameter("@money_balance", dt_THOR_RateToCBS.Rows(i)("money_balance").ToString)
                        paramupdate_THOR_RateToCBS_BK(4) = New SqlParameter("@Accrued_Interest", dt_THOR_RateToCBS.Rows(i)("Accrued_Interest").ToString)
                        paramupdate_THOR_RateToCBS_BK(5) = New SqlParameter("@Accrued_Interest_real", dt_THOR_RateToCBS.Rows(i)("Accrued_Interest_real").ToString)
                        paramupdate_THOR_RateToCBS_BK(6) = New SqlParameter("@RateToCBS", dt_THOR_RateToCBS.Rows(i)("RateToCBS").ToString)


                        paramwhere_update(0) = New SqlParameter("@AccountNo1", dt_THOR_RateToCBS.Rows(i)("AccountNo").ToString)
                        paramwhere_update(1) = New SqlParameter("@busniess_day1", dt_THOR_RateToCBS.Rows(i)("busniess_day").ToString)
                        Utility.DatabaseConn.updateData("THOR_RateToCBS_BK", paramupdate_THOR_RateToCBS_BK, " where AccountNo = @AccountNo1 and busniess_day = @busniess_day1 ", paramwhere_update)


                    Else

                        paraminsert_THOR_RateToCBS_BK(0) = New SqlParameter("@AccountNo", dt_THOR_RateToCBS.Rows(i)("AccountNo").ToString)
                        paraminsert_THOR_RateToCBS_BK(1) = New SqlParameter("@busniess_day", dt_THOR_RateToCBS.Rows(i)("busniess_day").ToString)
                        paraminsert_THOR_RateToCBS_BK(2) = New SqlParameter("@THOR_Date", dt_THOR_RateToCBS.Rows(i)("THOR_Date").ToString)
                        paraminsert_THOR_RateToCBS_BK(3) = New SqlParameter("@Compounded_THOR_Spread", dt_THOR_RateToCBS.Rows(i)("Compounded_THOR_Spread").ToString)
                        paraminsert_THOR_RateToCBS_BK(4) = New SqlParameter("@Observation_Period", dt_THOR_RateToCBS.Rows(i)("Observation_Period").ToString)
                        paraminsert_THOR_RateToCBS_BK(5) = New SqlParameter("@money_balance", dt_THOR_RateToCBS.Rows(i)("money_balance").ToString)
                        paraminsert_THOR_RateToCBS_BK(6) = New SqlParameter("@Accrued_Interest", dt_THOR_RateToCBS.Rows(i)("Accrued_Interest").ToString)
                        paraminsert_THOR_RateToCBS_BK(7) = New SqlParameter("@Accrued_Interest_real", dt_THOR_RateToCBS.Rows(i)("Accrued_Interest_real").ToString)
                        paraminsert_THOR_RateToCBS_BK(8) = New SqlParameter("@RateToCBS", dt_THOR_RateToCBS.Rows(i)("RateToCBS").ToString)


                        DatabaseConn.insertData("THOR_RateToCBS_BK", paraminsert_THOR_RateToCBS_BK)
                    End If





                    paramwhere_del(0) = New SqlParameter("@busniess_day", dt_THOR_RateToCBS.Rows(i)("busniess_day").ToString)
                    DatabaseConn.deleteData("THOR_RateToCBS", paramwhere_del)

                    TraceLogger_calc_rate_sent_cbs.Debug("=====================================================")
                    TraceLogger_calc_rate_sent_cbs.Debug("AccountNo : " + dt_THOR_RateToCBS.Rows(i)("AccountNo").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("busniess_day : " + dt_THOR_RateToCBS.Rows(i)("busniess_day").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("THOR_Date : " + dt_THOR_RateToCBS.Rows(i)("THOR_Date").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("Compounded_THOR_Spread : " + dt_THOR_RateToCBS.Rows(i)("Compounded_THOR_Spread").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("Observation_Period : " + dt_THOR_RateToCBS.Rows(i)("Observation_Period").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("money_balance : " + dt_THOR_RateToCBS.Rows(i)("money_balance").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("Accrued_Interest : " + dt_THOR_RateToCBS.Rows(i)("Accrued_Interest").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("Accrued_Interest_real : " + dt_THOR_RateToCBS.Rows(i)("Accrued_Interest_real").ToString)
                    TraceLogger_calc_rate_sent_cbs.Debug("RateToCBS : " + dt_THOR_RateToCBS.Rows(i)("RateToCBS").ToString)

                    TraceLogger_calc_rate_sent_cbs.Debug("=====================================================")
                Next
            Else
                TraceLogger_calc_rate_sent_cbs.Debug("ไม่มีข้อมูลที่ Move ไป THOR_RateToCBS_BK")

            End If
        Catch ex As Exception
            ErrorLogger_calc_rate_sent_cbs.Error(ex.Message + " " + ex.StackTrace)

        Finally
            TraceLogger_calc_rate_sent_cbs.Debug("...Move THOR_RateToCBS more than 365 to THOR_RateToCBS_BK END...")

        End Try
    End Sub
    Public Sub calc_rate_sent_cbs()

        TraceLogger_calc_rate_sent_cbs.Debug("...Calculate Rate Sent CBS Start...")
        Try
            ' Create Column Header dt_date_prinpay
            dt_date_prinpay.Columns.Add(New DataColumn("i", GetType(String)))
            dt_date_prinpay.Columns.Add(New DataColumn("PaymentDate", GetType(String)))
            dt_date_prinpay.Columns.Add(New DataColumn("PaymentDate_backword", GetType(String)))
            dt_date_prinpay.Columns.Add(New DataColumn("percent", GetType(String)))

            ' Create Column Header dt_date_withdraw
            dt_date_withdraw.Columns.Add(New DataColumn("i", GetType(String)))
            dt_date_withdraw.Columns.Add(New DataColumn("WithdrawDate", GetType(String)))
            dt_date_withdraw.Columns.Add(New DataColumn("WithdrawDate_backword", GetType(String)))
            dt_date_withdraw.Columns.Add(New DataColumn("money_withdraw", GetType(String)))

            ' Create Column Header dt_Result_Daily_Accrued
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
            'dt_Result_Daily_Accrued.Columns.Add(New DataColumn("percent_prin_pay", GetType(String)))
            dt_Result_Daily_Accrued.Columns.Add(New DataColumn("money_balance", GetType(String)))
            dt_Result_Daily_Accrued.Columns.Add(New DataColumn("money_prin_pay", GetType(String)))
            dt_Result_Daily_Accrued.Columns.Add(New DataColumn("money_withdraw", GetType(String)))

            ' Create Column Header dt_Result_CBS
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
            ' dt_Result_CBS.Columns.Add(New DataColumn("percent_prin_pay", GetType(String)))
            dt_Result_CBS.Columns.Add(New DataColumn("money_prin_pay", GetType(String)))
            dt_Result_CBS.Columns.Add(New DataColumn("money_balance", GetType(String)))
            dt_Result_CBS.Columns.Add(New DataColumn("rate_cbs", GetType(String)))
            dt_Result_CBS.Columns.Add(New DataColumn("Daily_Accrued_CBS", GetType(String)))
            dt_Result_CBS.Columns.Add(New DataColumn("Accrued_Interest_real_CBS", GetType(String)))
            dt_Result_CBS.Columns.Add(New DataColumn("Recheck", GetType(String)))
            Dim yesterday As Date

            If argcmd = "calc_rate_sent_cbs_oper" Then
                yesterday = Date.Now.Date.AddDays(-1)
            Else
                yesterday = Date.Now.Date
            End If



            Dim accountNo, TranDate, thor_date, LastPaymentDate, LastPaymentDate_not_business,
                 NextIntDueDate, NextIntDueDate_not_business, NextPrinDueDate,
                    NextPrinDueDate_not_business As String
            Dim RateToCBS, CompoundRate, CompoundRateSpread,
               InterestRate, DrawnLoanAMT, BalanceAMT,
               AccuredDaily, AccuredInterest As Double
            Dim NumDayAccrual, WithdrawNo, InstallIntNo, InstallPrinNo As Integer

            Dim paraminsert_THOR_CompoundDaily As SqlParameter() = New SqlParameter(7) {}
            Dim paramupdate_THOR_AccInfo As SqlParameter() = New SqlParameter(15) {}
            Dim paramwhere_THOR_AccInfo As SqlParameter() = New SqlParameter(1) {}
            delete_data_THOR_CompoundDaily()
            If data_acc_for_calc().Rows.Count > 0 Then
                For i As Integer = 0 To data_acc_for_calc().Rows.Count - 1
                    accountNo = data_acc_for_calc().Rows(i)("AccountNo").ToString
                    TraceLogger_calc_rate_sent_cbs.Debug("เริ่มการคำนวณบัญชีที่ : " + CStr(i + 1) + " ==> เลขที่บัญชี : " + accountNo)
                    calc_date_pay_int(accountNo)
                    calc_rate(accountNo)

                    'calc_date_pay_int("800147106978")
                    'calc_rate("800147106978")




                    '============================ Insert to THOR_CompoundDaily =================================


                    TranDate = clscheckDatetime.ConvertDateDBTh(Date.Now.Date)

                    If check_THOR_RateToCBS(accountNo, yesterday) = False Then
                        TraceLogger_calc_rate_sent_cbs.Debug("ไม่พบข้อมูลการคำนวณของเลขที่บัญชีนี้")

                    Else
                        thor_date = Get_Value_THOR_RateToCBS(accountNo, yesterday).Rows(0)("THOR_Date").ToString

                        CompoundRate = CDbl(Get_Value_THOR_RateToCBS(accountNo, yesterday).Rows(0)("Compounded_THOR_Spread").ToString()) _
                        - CDbl(dt.Rows(0)("Spread").ToString())
                        CompoundRateSpread = CDbl(Get_Value_THOR_RateToCBS(accountNo, yesterday).Rows(0)("Compounded_THOR_Spread").ToString())
                        NumDayAccrual = Integer.Parse(Get_Value_THOR_RateToCBS(accountNo, yesterday).Rows(0)("Observation_Period").ToString())
                        RateToCBS = CDbl(Get_Value_THOR_RateToCBS(accountNo, yesterday).Rows(0)("RateToCBS").ToString())

                        BalanceAMT = CDbl(Get_Value_THOR_RateToCBS(accountNo, yesterday).Rows(0)("money_balance").ToString())
                        AccuredDaily = CDbl(Get_Value_THOR_RateToCBS(accountNo, yesterday).Rows(0)("Accrued_Interest").ToString())
                        AccuredInterest = CDbl(Get_Value_THOR_RateToCBS(accountNo, yesterday).Rows(0)("Accrued_Interest_real").ToString())

                        paraminsert_THOR_CompoundDaily(0) = New SqlParameter("@AccountNo", accountNo)
                        paraminsert_THOR_CompoundDaily(1) = New SqlParameter("@TranDate", TranDate)
                        paraminsert_THOR_CompoundDaily(2) = New SqlParameter("@THORDate", thor_date)
                        paraminsert_THOR_CompoundDaily(3) = New SqlParameter("@CompoundRate", CompoundRate)
                        paraminsert_THOR_CompoundDaily(4) = New SqlParameter("@CompoundRateSpread", CompoundRateSpread)
                        paraminsert_THOR_CompoundDaily(5) = New SqlParameter("@NumDayAccrual", NumDayAccrual)
                        paraminsert_THOR_CompoundDaily(6) = New SqlParameter("@RateToCBS", RateToCBS)


                        DatabaseConn.insertData("THOR_CompoundDaily", paraminsert_THOR_CompoundDaily)


                        '============================ end =================================

                        '============================ Update to THOR_AccInfo =================================
                        InterestRate = CompoundRate
                        DrawnLoanAMT = get_DrawnLoanAMT(accountNo, yesterday)(0)("DrawnLoanAMT").ToString
                        WithdrawNo = get_DrawnLoanAMT(accountNo, yesterday)(0)("WithdrawNo").ToString


                        If BalanceAMT < 0 Then
                            BalanceAMT = 0
                        End If
                        If AccuredDaily < 0 Then
                            AccuredDaily = 0
                        End If
                        If AccuredInterest < 0 Then
                            AccuredInterest = 0
                        End If

                        If get_NextPrinDueDate(accountNo, CStr(yesterday)).Rows.Count > 0 Then
                            InstallPrinNo = CInt(get_NextPrinDueDate(accountNo, CStr(yesterday)).Rows(0)("PayNo").ToString)
                        Else
                            InstallPrinNo = 0
                        End If

                        If (InstallPrinNo - 1) <= 0 Then
                            InstallPrinNo = 0
                        Else
                            InstallPrinNo -= 1
                        End If
                        LastPaymentDate = clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate))
                        LastPaymentDate_not_business = clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate_not_business))
                        NextIntDueDate = clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date))
                        NextIntDueDate_not_business = clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date_not_business))
                        If get_NextPrinDueDate(accountNo, CStr(yesterday)).Rows.Count > 0 Then
                            NextPrinDueDate = get_NextPrinDueDate(accountNo, CStr(yesterday)).Rows(0)("PaymentDate").ToString
                            NextPrinDueDate_not_business = get_NextPrinDueDate(accountNo, CStr(yesterday)).Rows(0)("PayContractDate1").ToString

                        Else
                            NextPrinDueDate = DBNull.Value.ToString
                            NextPrinDueDate_not_business = DBNull.Value.ToString
                        End If


                        paramupdate_THOR_AccInfo(0) = New SqlParameter("@InterestRate", InterestRate)
                        paramupdate_THOR_AccInfo(1) = New SqlParameter("@DrawnLoanAMT", DrawnLoanAMT)
                        paramupdate_THOR_AccInfo(2) = New SqlParameter("@WithdrawNo", WithdrawNo)
                        paramupdate_THOR_AccInfo(3) = New SqlParameter("@BalanceAMT", BalanceAMT)
                        paramupdate_THOR_AccInfo(4) = New SqlParameter("@AccuredDaily", AccuredDaily)
                        paramupdate_THOR_AccInfo(5) = New SqlParameter("@AccuredInterest", AccuredInterest)
                        paramupdate_THOR_AccInfo(6) = New SqlParameter("@InstallIntNo", InstallIntNo)
                        paramupdate_THOR_AccInfo(7) = New SqlParameter("@InstallPrinNo", InstallPrinNo)
                        paramupdate_THOR_AccInfo(8) = New SqlParameter("@LastPaymentDate", LastPaymentDate)
                        paramupdate_THOR_AccInfo(9) = New SqlParameter("@LastPaymentDate_not_business", LastPaymentDate_not_business)
                        paramupdate_THOR_AccInfo(10) = New SqlParameter("@NextIntDueDate", NextIntDueDate)
                        paramupdate_THOR_AccInfo(11) = New SqlParameter("@NextIntDueDate_not_business", NextIntDueDate_not_business)
                        If NextPrinDueDate = "" Then
                            paramupdate_THOR_AccInfo(12) = New SqlParameter("@NextPrinDueDate", DBNull.Value)

                        Else
                            paramupdate_THOR_AccInfo(12) = New SqlParameter("@NextPrinDueDate", NextPrinDueDate)

                        End If

                        If NextPrinDueDate_not_business = "" Then
                            paramupdate_THOR_AccInfo(13) = New SqlParameter("@NextPrinDueDate_not_business", DBNull.Value)

                        Else
                            paramupdate_THOR_AccInfo(13) = New SqlParameter("@NextPrinDueDate_not_business", NextPrinDueDate_not_business)

                        End If

                        paramupdate_THOR_AccInfo(14) = New SqlParameter("@FlagComplete", "1")


                        paramwhere_THOR_AccInfo(0) = New SqlParameter("@AccountNo1", accountNo)
                        Utility.DatabaseConn.updateData("THOR_AccInfo", paramupdate_THOR_AccInfo, " where AccountNo = @AccountNo1 ", paramwhere_THOR_AccInfo)

                        '============================ end =================================
                        TraceLogger_calc_rate_sent_cbs.Debug("Rate CBS : " + CStr(RateToCBS))

                    End If


                    dt_date_withdraw.Rows.Clear()
                    dt_date_prinpay.Rows.Clear()
                    dt_Result_Daily_Accrued.Rows.Clear()
                    dt_Result_CBS.Rows.Clear()


                    TraceLogger_calc_rate_sent_cbs.Debug("เสร็จสิ้นการคำนวณบัญชีที่ : " + CStr(i + 1) + " ==> เลขที่บัญชี : " + accountNo)




                Next



            End If
            gen_txt_file_sent_CBS()
            move_data_THOR_CompoundDaily_to_THOR_Compound()
            move_data_THOR_Compound_to_THOR_Compound_BK()
            move_dataTHOR_RateToCBS_to_THOR_RateToCBS_BK()
            PutFile_THORToCBS()
            House_keeping_File_THORToCBS()
            update_StepBatch_true()

        Catch ex As Exception
            ErrorLogger_calc_rate_sent_cbs.Error(ex.Message + " " + ex.StackTrace)
            update_StepBatch_fail(ex.Message + " " + ex.StackTrace)
        Finally
            TraceLogger_calc_rate_sent_cbs.Debug("...Calculate Rate Sent CBS End...")
        End Try
    End Sub
    Public Sub update_StepBatch_true()
        Dim paramupdate As SqlParameter() = New SqlParameter(3) {}


        paramupdate(0) = New SqlParameter("@BatchStatus", "P")
        paramupdate(1) = New SqlParameter("@StepBatch", "3")
        paramupdate(3) = New SqlParameter("@WorkStatus", "O")

        DatabaseConn.updateData("THOR_BatchDataControl", paramupdate, "  ")


    End Sub
    Public Sub update_StepBatch_fail(error_bat As String)
        Dim paramupdate As SqlParameter() = New SqlParameter(4) {}


        paramupdate(0) = New SqlParameter("@BatchStatus", "E")
        paramupdate(1) = New SqlParameter("@StepBatch", "1")
        paramupdate(3) = New SqlParameter("@ErrorBatch", error_bat)
        paramupdate(4) = New SqlParameter("@WorkStatus", "C")

        DatabaseConn.updateData("THOR_BatchDataControl", paramupdate, "  ")

    End Sub
    Public Function get_DrawnLoanAMT(acc As String, business_day As String) As DataTable

        Dim dt_withdraw As New System.Data.DataTable
        Dim param_withdraw As SqlParameter() = New SqlParameter(2) {}

        Dim strsql_withdraw As [String] = "select " &
                                    "WithdrawNo = (select COUNT(WithdrawNo) from THOR_WithdrawPrincipalInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and WithdrawDate <= @WithdrawDate),  " &
                                    "isnull(sum(WithdrawAMT),0) DrawnLoanAMT   " &
                                    "from THOR_WithdrawPrincipalInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and WithdrawDate <= @WithdrawDate   "

        param_withdraw(0) = New SqlParameter("@AccountNo", acc)
        param_withdraw(1) = New SqlParameter("@WithdrawDate", clscheckDatetime.ConvertDateDBTh(business_day))

        dt_withdraw = DatabaseConn.getData(strsql_withdraw, param_withdraw)

        Return dt_withdraw
    End Function
    Public Function get_NextPrinDueDate(acc As String, business_day As String) As DataTable

        Dim dt_NextPrinDueDate As New System.Data.DataTable
        Dim param_NextPrinDueDate As SqlParameter() = New SqlParameter(2) {}

        Dim strsql_NextPrinDueDate As [String] = "select top 1 " &
                                        "ISNULL(PayNo,0) PayNo, " &
                                        "ISNULL(PayContractDate,'') PayContractDate1, " &
                                        "ISNULL(PaymentDate,'') PaymentDate " &
                                        "from THOR_PayPrincipleInfo " &
                                        "where PayContractDate > @PayContractDate and AccountNo = @AccountNo  " &
                                        "order by PayContractDate1 "


        param_NextPrinDueDate(0) = New SqlParameter("@AccountNo", acc)
        param_NextPrinDueDate(1) = New SqlParameter("@PayContractDate", clscheckDatetime.ConvertDateDBTh(business_day))

        dt_NextPrinDueDate = DatabaseConn.getData(strsql_NextPrinDueDate, param_NextPrinDueDate)

        Return dt_NextPrinDueDate
    End Function
    Private Function data_acc_for_calc() As DataTable
        '"where StartDate <= @StartDate and AccStatus = 'A' "
        '"where AccountNo = '863085967470' "863054153912
        Dim dt As New System.Data.DataTable
        Try
            Dim strsql As [String] = "select  " &
                                            "ISNULL(a.AccountNo,'') AccountNo  " &
                                            "from THOR_AccInfo a  " &
                                             "where StartDate <= @StartDate and AccStatus = 'A' "







            Dim param As SqlParameter() = New SqlParameter(1) {}

            param(0) = New SqlParameter("@StartDate", clscheckDatetime.ConvertDateDBTh(Date.Now.Date))


            dt = DatabaseConn.getData(strsql, param)

        Catch ex As Exception
            ErrorLogger_calc_rate_sent_cbs.Error(ex.Message + " " + ex.StackTrace)

        End Try



        Return dt

    End Function
    Private Sub calc_date_pay_int(acc As String)

        Try


            Dim strsql As [String] = "select  " &
                                "ISNULL(AccountNo,'') AccountNo, " &
                                "ISNULL(StartContractDate,'') StartContractDate, " &
                                "case when  EndContractDate is null  " &
                                "then ''  " &
                                "else right(isnull(EndContractDate,''),2)+'/'+SUBSTRING(isnull(EndContractDate,''),5,2)+'/'+LEFT(isnull(EndContractDate,''),4) end as EndContractDate,  " &
                                "ISNULL(StartDate,'') StartDate, " &
                                "ISNULL(MethodCode,'') MethodCode, " &
                                "ISNULL(ShiftDate,0) ShiftDate, " &
                                "ISNULL(InstallIntNo,0) InstallIntNo, " &
                                "ISNULL(InstallPrinNo,0) InstallPrinNo, " &
                                "ISNULL(ConventionCode,'') ConventionCode, " &
                                "ISNULL(BalanceAMT,0) BalanceAMT, " &
                                "ISNULL(AccuredInterest,0) AccuredInterest, " &
                                "ISNULL(LastPaymentDate,'') LastPaymentDate, " &
                                "ISNULL(LastPaymentDate_not_business,'') LastPaymentDate_not_business, " &
                                "ISNULL(Spread,0) Spread, " &
                                "case when  FirstIntPayDate is null  " &
                                "then ''  " &
                                "else right(isnull(FirstIntPayDate,''),2)+'/'+SUBSTRING(isnull(FirstIntPayDate,''),5,2)+'/'+LEFT(isnull(FirstIntPayDate,''),4) end as FirstIntPayDate,  " &
                                "ISNULL(IntPayCycleType,'') IntPayCycleType, " &
                                "ISNULL(IntPaymentCycle,'') IntPaymentCycle, " &
                                "ISNULL(PayDayCycleType,'') PayDayCycleType, " &
                                "ISNULL(PaymentDayCycle,'') PaymentDayCycle " &
                                "from THOR_AccInfo " &
                                "where LTRIM(RTRIM(AccountNo)) = @AccountNo "






            Dim param As SqlParameter() = New SqlParameter(1) {}

            If data_acc_for_calc.Rows.Count > 0 Then
                param(0) = New SqlParameter("@AccountNo", acc)

            Else
                param(0) = New SqlParameter("@AccountNo", "")
            End If



            dt = DatabaseConn.getData(strsql, param)
            Dim start_date As String

            Dim pay_int_temp, pay_int, pay_int_business, pay_int_modified As String
            Dim dt_date_pay_int As New System.Data.DataTable
            dt_date_pay_int.Columns.Add(New DataColumn("i", GetType(String)))
            dt_date_pay_int.Columns.Add(New DataColumn("not_business_day", GetType(String)))
            dt_date_pay_int.Columns.Add(New DataColumn("business_day_not_modi", GetType(String)))
            dt_date_pay_int.Columns.Add(New DataColumn("business_day_modi", GetType(String)))

            Dim dt_day_not_business_pay_int As New System.Data.DataTable
            dt_day_not_business_pay_int.Columns.Add(New DataColumn("i", GetType(String)))
            dt_day_not_business_pay_int.Columns.Add(New DataColumn("not_business_day", GetType(String)))



            If dt.Rows.Count > 0 Then


                '=================================== วันที่ชำดอกเบี้ยงวดแรก)=======================

                If dt.Rows(0)("LastPaymentDate_not_business").ToString = "" Then

                    If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน


                        If dt.Rows(0)("PayDayCycleType").ToString = "AD" Then 'จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ เป็นค่าระบุวันที่

                            start_date = dt.Rows(0)("StartDate").Substring(6, 2).ToString & "/" & dt.Rows(0)("StartDate").Substring(4, 2).ToString & "/" & dt.Rows(0)("StartDate").ToString.Substring(0, 4)



                        ElseIf dt.Rows(0)("PayDayCycleType").ToString = "EM" Then 'จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ เป็นค่าทุกวันสิ้นเดือน
                            Dim lastday_mo As Integer = Date.DaysInMonth(CInt(dt.Rows(0)("StartDate").ToString.Substring(0, 4)) - 543, CInt(dt.Rows(0)("StartDate").Substring(4, 2)).ToString).ToString



                            If CInt(dt.Rows(0)("StartDate").Substring(6, 2).ToString) = lastday_mo Then
                                start_date = dt.Rows(0)("StartDate").Substring(6, 2).ToString & "/" & CInt(dt.Rows(0)("StartDate").Substring(4, 2)).ToString & "/" & dt.Rows(0)("StartDate").ToString.Substring(0, 4)
                            Else
                                start_date = dt.Rows(0)("StartDate").Substring(6, 2).ToString & "/" & CInt(dt.Rows(0)("StartDate").Substring(4, 2)) - 1.ToString & "/" & dt.Rows(0)("StartDate").ToString.Substring(0, 4)

                            End If


                        Else 'จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ ไม่ระบุวัน

                            start_date = dt.Rows(0)("StartDate").ToString.Substring(6, 2) & "/" & dt.Rows(0)("StartDate").ToString.Substring(4, 2) & "/" & dt.Rows(0)("StartDate").ToString.Substring(0, 4)


                        End If

                    Else 'รอบจ่ายดอกเบี้ยเป็นวัน
                        start_date = dt.Rows(0)("StartDate").ToString.Substring(6, 2) & "/" & dt.Rows(0)("StartDate").ToString.Substring(4, 2) & "/" & dt.Rows(0)("StartDate").ToString.Substring(0, 4)

                    End If

                    dt_day_not_business_pay_int.Rows.Add("1",
                                                                             start_date
                                            )

                Else
                    If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน
                        If dt.Rows(0)("PayDayCycleType").ToString = "AD" Then
                            start_date = dt.Rows(0)("PaymentDayCycle").ToString & "/" & dt.Rows(0)("LastPaymentDate_not_business").ToString.Substring(4, 2) & "/" & dt.Rows(0)("LastPaymentDate_not_business").ToString.Substring(0, 4)

                        Else
                            start_date = dt.Rows(0)("LastPaymentDate_not_business").ToString.Substring(6, 2) & "/" & dt.Rows(0)("LastPaymentDate_not_business").ToString.Substring(4, 2) & "/" & dt.Rows(0)("LastPaymentDate_not_business").ToString.Substring(0, 4)

                        End If
                        dt_day_not_business_pay_int.Rows.Add("1",
                                                                             start_date
                                            )

                    Else
                        start_date = dt.Rows(0)("LastPaymentDate_not_business").ToString.Substring(6, 2) & "/" & dt.Rows(0)("LastPaymentDate_not_business").ToString.Substring(4, 2) & "/" & dt.Rows(0)("LastPaymentDate_not_business").ToString.Substring(0, 4)

                        dt_day_not_business_pay_int.Rows.Add("1",
                                                                             start_date
                                            )


                    End If
                End If


                '============== หาวันที่เริ่มต้นคำนวณจ่ายดอกเบี้ยงวดล่าสุด ================

                Dim for_loop As Integer
                Dim date_with_backword_shift As Date = Date.Now.Date.AddDays(CInt(dt.Rows(0)("ShiftDate").ToString))

                Try
                    start_date = CDate(start_date)

                Catch ex As Exception
                    Dim dateString As String = start_date
                    Dim parts() As String = dateString.Split("/"c)
                    start_date = "1" & "/" & CStr(CInt(parts(1))) & "/" & parts(2)
                    If CInt(CDate(start_date).Month) = 2 Then
                        If IsLeapYear(CInt(CDate(start_date).Year)) Then

                            start_date = "29" & start_date.Substring(1, 7)
                        Else
                            start_date = "28" & start_date.Substring(1, 7)
                        End If
                    Else
                        start_date = "1" & start_date.Substring(1, 7)
                        start_date = CStr(Date.DaysInMonth(CInt(CDate(start_date).Date.Year), CInt(CDate(start_date).Date.Month))) & start_date.Substring(2, 7)

                    End If


                End Try

                If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'จ่ายดอกเบี้ยเป็นรายเดือน

                    for_loop = (((Date.Now.Date.Year - CDate(start_date).Year) * 12) + Date.Now.Date.Month - CDate(start_date).Month) / CInt(dt.Rows(0)("IntPaymentCycle").ToString)


                Else

                    for_loop = CDbl(DateDiff(DateInterval.Day, CDate(start_date), Date.Now.Date)) / CInt(dt.Rows(0)("IntPaymentCycle").ToString)


                End If

                If for_loop <= 0 Then

                    pay_int = start_date

                    If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน

                        If CInt(CDate(pay_int).Date.Day) < 31 And dt.Rows(0)("PayDayCycleType").ToString <> "EM" Then 'ถ้าจ่ายดอกเบี้ยระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31


                            If CInt(clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) >= CInt(clscheckDatetime.ConvertDateDBTh(CDate(start_date).AddMonths(CInt(dt.Rows(0)("IntPaymentCycle").ToString)))) Then
                                pay_int = dt.Rows(0)("PaymentDayCycle").ToString _
                                        & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543
                            Else
                                pay_int = CDate(pay_int).Date.Day _
                                        & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543

                            End If


                        Else 'ถ้าจ่ายดอกเบี้ยทุกวันสิ้นเดือน หรือวันเท่ากับ 31
                            pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) _
                                  & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543

                            If CInt(clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) >= CInt(clscheckDatetime.ConvertDateDBTh(CDate(pay_int).AddMonths(CInt(dt.Rows(0)("IntPaymentCycle").ToString)))) Then
                                pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) _
                                  & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543
                            Else
                                pay_int = CDate(start_date).Date.Day _
                                        & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543

                            End If


                        End If


                        'Try
                        '    pay_int = clscheckDatetime.ConvertDateToShow1(CDate(pay_int))
                        'Catch ex As Exception
                        '    pay_int = "28" & pay_int.Substring(2, 7)
                        'End Try

                        Try
                            pay_int = clscheckDatetime.ConvertDateToShow1(CDate(pay_int))
                        Catch ex As Exception
                            Dim dateString As String = pay_int
                            Dim parts() As String = dateString.Split("/"c)
                            pay_int = "1" & "/" & parts(1) & "/" & parts(2)
                            If CInt(CDate(pay_int).Month) = 2 Then
                                If IsLeapYear(CInt(CDate(pay_int).Year)) Then

                                    pay_int = "29" & pay_int.Substring(1, 7)
                                Else
                                    pay_int = "28" & pay_int.Substring(1, 7)
                                End If
                            Else
                                pay_int = "1" & pay_int.Substring(1, 7)
                                pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) & pay_int.Substring(2, 7)

                            End If



                        End Try

                        If check_holiday(CDate(pay_int)) Then 'เช็ควันหยุด
                            pay_int_business = CalculateBusinessDays_pay_int(CDate(pay_int), 1, CInt(dt.Rows(0)("ConventionCode").ToString))
                        Else
                            pay_int_business = pay_int
                        End If


                        If CDate(pay_int).Date.Month = CDate(pay_int_business).Date.Month Or 'ตรวจสอบว่า business day เลยเดือนหรือไม่
                            CInt(dt.Rows(0)("ConventionCode").ToString) = 3 Or 'ไม่ปรับวันหยุด
                            CInt(dt.Rows(0)("ConventionCode").ToString) = 4 Or 'following
                            CInt(dt.Rows(0)("ConventionCode").ToString) = 5 Then 'preceding 
                            pay_int_modified = pay_int_business
                        Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                            If CInt(dt.Rows(0)("ConventionCode").ToString) = 1 Then 'modified following
                                pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
                            ElseIf CInt(dt.Rows(0)("ConventionCode").ToString) = 2 Then 'modified preceding
                                pay_int_modified = CalculateBusinessDays_modified_preceding(pay_int_business, 1)

                            End If

                        End If





                    Else 'รอบจ่ายดอกเบี้ยเป็นวัน



                        pay_int = start_date



                        If check_holiday(CDate(pay_int)) Then
                            pay_int_business = CalculateBusinessDays_next_for_pay_int_day_business(CDate(pay_int), 1)
                            'pay_int_business = CalculateBusinessDays_pay_int(CDate(pay_int), 1, CInt(dt.Rows(0)("ConventionCode").ToString))
                        Else
                            pay_int_business = pay_int
                        End If
                        pay_int_modified = pay_int_business


                    End If

                    'ตรวจสอบว่างวดถัดไปมากกว่าวันที่ปัจจุบันหรือไม่
                    If CInt(clscheckDatetime.ConvertDateDBTh(CDate(pay_int))) <=
                               CInt(clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) Then
                        dt_date_pay_int.Rows.Add("1",
                                                pay_int,
                                                            pay_int_business,
                                                            pay_int_modified)
                    End If


                Else
                    'If dt.Rows(0)("LastPaymentDate_not_business").ToString = "" Then
                    For j As Integer = CInt(dt.Rows(0)("IntPaymentCycle").ToString) To CInt(dt.Rows(0)("IntPaymentCycle").ToString) * for_loop Step CInt(dt.Rows(0)("IntPaymentCycle").ToString)

                        If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน

                            pay_int = CDate(start_date).AddMonths(CInt(j))
                            ' pay_int = start_date


                            If CInt(CDate(pay_int).Date.Day) < 31 And dt.Rows(0)("PayDayCycleType").ToString <> "EM" Then 'ถ้าจ่ายดอกเบี้ยระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31


                                pay_int = dt.Rows(0)("PaymentDayCycle").ToString _
                                            & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543
                            Else 'ถ้าจ่ายดอกเบี้ยทุกวันสิ้นเดือน หรือวันเท่ากับ 31
                                pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) _
                                                                      & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543

                            End If


                            'Try
                            '    pay_int = clscheckDatetime.ConvertDateToShow1(CDate(pay_int))
                            'Catch ex As Exception
                            '    pay_int = "28" & pay_int.Substring(2, 7)
                            'End Try
                            Try
                                pay_int = clscheckDatetime.ConvertDateToShow1(CDate(pay_int))
                            Catch ex As Exception
                                Dim dateString As String = pay_int
                                Dim parts() As String = dateString.Split("/"c)
                                pay_int = "1" & "/" & parts(1) & "/" & parts(2)
                                If CInt(CDate(pay_int).Month) = 2 Then
                                    If IsLeapYear(CInt(CDate(pay_int).Year)) Then

                                        pay_int = "29" & pay_int.Substring(1, 7)
                                    Else
                                        pay_int = "28" & pay_int.Substring(1, 7)
                                    End If
                                Else
                                    pay_int = "1" & pay_int.Substring(1, 7)
                                    pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) & pay_int.Substring(2, 7)

                                End If



                            End Try

                            If check_holiday(CDate(pay_int)) Then 'เช็ควันหยุด
                                pay_int_business = CalculateBusinessDays_pay_int(CDate(pay_int), 1, CInt(dt.Rows(0)("ConventionCode").ToString))
                            Else
                                pay_int_business = pay_int
                            End If


                            If CDate(pay_int).Date.Month = CDate(pay_int_business).Date.Month Or 'ตรวจสอบว่า business day เลยเดือนหรือไม่
                                CInt(dt.Rows(0)("ConventionCode").ToString) = 3 Or 'ไม่ปรับวันหยุด
                                CInt(dt.Rows(0)("ConventionCode").ToString) = 4 Or 'following
                                CInt(dt.Rows(0)("ConventionCode").ToString) = 5 Then 'preceding 
                                pay_int_modified = pay_int_business
                            Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                                'pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
                                If CInt(dt.Rows(0)("ConventionCode").ToString) = 1 Then 'modified following
                                    pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
                                ElseIf CInt(dt.Rows(0)("ConventionCode").ToString) = 2 Then 'modified preceding
                                    pay_int_modified = CalculateBusinessDays_modified_preceding(pay_int_business, 1)
                                End If
                            End If


                        Else 'รอบจ่ายดอกเบี้ยเป็นวัน

                            If j <= CInt(dt.Rows(0)("IntPaymentCycle").ToString) Then



                                If CInt(clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) < CInt(clscheckDatetime.ConvertDateDBTh(CDate(dt.Rows(0)("FirstIntPayDate").ToString))) Then

                                    pay_int = start_date
                                Else
                                    pay_int = dt.Rows(0)("FirstIntPayDate").ToString
                                End If
                            Else
                                If dt_date_pay_int.Rows.Count > 0 Then
                                    For a As Integer = 0 To dt_date_pay_int.Rows.Count - 1

                                        pay_int = CalculateBusinessDays_next_for_pay_int_day(CDate(dt_date_pay_int.Rows(a)("not_business_day").ToString), CInt(dt.Rows(0)("IntPaymentCycle").ToString), dt.Rows(0)("EndContractDate").ToString)

                                    Next

                                End If

                            End If


                            If check_holiday(CDate(pay_int)) Then
                                pay_int_business = CalculateBusinessDays_next_for_pay_int_day_business(CDate(pay_int), 1)
                                ' pay_int_business = CalculateBusinessDays_pay_int(CDate(pay_int), 1, CInt(dt.Rows(0)("ConventionCode").ToString))
                            Else
                                pay_int_business = pay_int
                            End If
                            pay_int_modified = pay_int_business
                        End If


                        'ตรวจสอบว่างวดถัดไปมากกว่าวันที่ปัจจุบันหรือไม่
                        If CInt(clscheckDatetime.ConvertDateDBTh(CDate(pay_int))) <=
                             CInt(clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) Then

                            dt_date_pay_int.Rows.Add(j,
                                        pay_int,
                                                    pay_int_business,
                                                    pay_int_modified
                            )
                        End If



                    Next



                End If

                'next
            End If
            If dt_date_pay_int.Rows.Count <= 0 Then
                pay_int = CDate(pay_int).AddMonths(-CInt(dt.Rows(0)("IntPaymentCycle").ToString))

                If CInt(CDate(pay_int).Date.Day) < 31 And dt.Rows(0)("PayDayCycleType").ToString <> "EM" Then 'ถ้าจ่ายดอกเบี้ยระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31


                    pay_int = dt.Rows(0)("PaymentDayCycle").ToString _
                                                & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543

                    Try
                        pay_int = clscheckDatetime.ConvertDateToShow1(CDate(pay_int))
                    Catch ex As Exception
                        Dim dateString As String = pay_int
                        Dim parts() As String = dateString.Split("/"c)
                        pay_int = "1" & "/" & parts(1) & "/" & parts(2)
                        If CInt(CDate(pay_int).Month) = 2 Then
                            If IsLeapYear(CInt(CDate(pay_int).Year)) Then

                                pay_int = "29" & pay_int.Substring(1, 7)
                            Else
                                pay_int = "28" & pay_int.Substring(1, 7)
                            End If
                        Else
                            pay_int = "1" & pay_int.Substring(1, 7)
                            pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) & pay_int.Substring(2, 7)

                        End If



                    End Try
                Else 'ถ้าจ่ายดอกเบี้ยทุกวันสิ้นเดือน หรือวันเท่ากับ 31
                    pay_int = CStr(Date.DaysInMonth(CInt(CDate(pay_int).Date.Year), CInt(CDate(pay_int).Date.Month))) _
                                                                  & "/" & CDate(pay_int).Date.Month & "/" & CInt(CDate(pay_int).Date.Year) + 543


                End If


                If check_holiday(CDate(pay_int)) Then
                    'pay_int_business = CalculateBusinessDays_next_for_pay_int_day_business(CDate(pay_int), 1)
                    pay_int_business = CalculateBusinessDays_pay_int(CDate(pay_int), 1, CInt(dt.Rows(0)("ConventionCode").ToString))
                Else
                    pay_int_business = pay_int
                End If


                If CDate(pay_int).Date.Month = CDate(pay_int_business).Date.Month Or 'ตรวจสอบว่า business day เลยเดือนหรือไม่
                    CInt(dt.Rows(0)("ConventionCode").ToString) = 3 Or 'ไม่ปรับวันหยุด
                    CInt(dt.Rows(0)("ConventionCode").ToString) = 4 Or 'following
                    CInt(dt.Rows(0)("ConventionCode").ToString) = 5 Then 'preceding
                    pay_int_modified = pay_int_business
                Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                    'pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
                    If CInt(dt.Rows(0)("ConventionCode").ToString) = 1 Then 'modified following
                        pay_int_modified = CalculateBusinessDays_modified_following(pay_int_business, 1)
                    ElseIf CInt(dt.Rows(0)("ConventionCode").ToString) = 2 Then 'modified preceding
                        pay_int_modified = CalculateBusinessDays_modified_preceding(pay_int_business, 1)
                    End If
                End If




                dt_date_pay_int.Rows.Add("1",
                                        pay_int,
                                                pay_int_business,
                                                pay_int_modified
                        )
            End If

            InstallIntNo = CStr(dt_date_pay_int.Rows.Count)

            Dim index_dt_date_pay_int As Integer = dt_date_pay_int.Rows.Count
            If index_dt_date_pay_int > 1 Then
                ' index_dt_date_pay_int = 2
                index_dt_date_pay_int = 1
            Else
                index_dt_date_pay_int = 1
            End If

            If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน
                calc_startdate = dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - index_dt_date_pay_int)("business_day_modi").ToString

            Else

                calc_startdate = dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - index_dt_date_pay_int)("business_day_modi").ToString

            End If

            If CInt(clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate))) < CInt(dt.Rows(0)("StartDate").ToString) Then
                calc_startdate = dt.Rows(0)("StartDate").substring(6, 2).ToString & "/" & dt.Rows(0)("StartDate").substring(4, 2).ToString & "/" & dt.Rows(0)("StartDate").substring(0, 4).ToString
            End If
            'calc_startdate_not_business = calc_startdate

            calc_backword_date_start = CalculateBusinessDaysFromInputDate_backword(calc_startdate, CInt(dt.Rows(0)("ShiftDate").ToString))
            If dt.Rows(0)("IntPayCycleType").ToString = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน
                calc_end_date = CalculateBusinessDays_next_due(dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - index_dt_date_pay_int)("not_business_day").ToString _
                                                                    , CInt(dt.Rows(0)("IntPaymentCycle").ToString) _
                                                                    , dt.Rows(0)("IntPayCycleType").ToString _
                                                                    , dt.Rows(0)("PayDayCycleType").ToString _
                                                                    , CInt(dt.Rows(0)("ConventionCode").ToString) _
                                                                    , dt.Rows(0)("EndContractDate").ToString)




                If CInt(CDate(pay_int).Date.Day) < 31 And dt.Rows(0)("PayDayCycleType").ToString <> "EM" Then 'ถ้าจ่ายดอกเบี้ยระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31

                    calc_end_date = dt.Rows(0)("PaymentDayCycle").ToString & "/" & CDate(calc_end_date).Date.Month & "/" & CDate(calc_end_date).Date.Year + 543
                    Try
                        calc_end_date = clscheckDatetime.ConvertDateToShow1(CDate(calc_end_date))
                    Catch ex As Exception
                        Dim dateString As String = calc_end_date
                        Dim parts() As String = dateString.Split("/"c)
                        calc_end_date = "1" & "/" & parts(1) & "/" & parts(2)

                        If CInt(CDate(calc_end_date).Month) = 2 Then
                            If IsLeapYear(CInt(CDate(calc_end_date).Year)) Then

                                calc_end_date = "29" & calc_end_date.Substring(1, 7)
                            Else
                                calc_end_date = "28" & calc_end_date.Substring(1, 7)
                            End If
                        Else
                            calc_end_date = "1" & calc_end_date.Substring(1, 7)
                            calc_end_date = CStr(Date.DaysInMonth(CInt(CDate(calc_end_date).Date.Year), CInt(CDate(calc_end_date).Date.Month))) & calc_end_date.Substring(2, 7)

                        End If



                    End Try

                Else 'ถ้าจ่ายดอกเบี้ยทุกวันสิ้นเดือน หรือวันเท่ากับ 31
                    If CInt(dt.Rows(0)("ConventionCode").ToString) <> 4 And CInt(dt.Rows(0)("ConventionCode").ToString) <> 5 Then 'following & preceding
                        calc_end_date = CStr(Date.DaysInMonth(CInt(CDate(calc_end_date).Date.Year), CInt(CDate(calc_end_date).Date.Month))) _
                                        & "/" & CDate(calc_end_date).Date.Month & "/" & CDate(calc_end_date).Date.Year + 543

                    End If
                End If

                calc_end_date_not_business = calc_end_date
                ' calc_end_date_business = calc_end_date

                If check_holiday(calc_end_date) Then
                    If CInt(dt.Rows(0)("ConventionCode").ToString) <> 4 And CInt(dt.Rows(0)("ConventionCode").ToString) <> 5 Then 'following & preceding
                        calc_end_date_business = CalculateBusinessDays_next_due(dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - index_dt_date_pay_int)("not_business_day").ToString _
                                                                    , CInt(dt.Rows(0)("IntPaymentCycle").ToString) _
                                                                    , dt.Rows(0)("IntPayCycleType").ToString _
                                                                    , dt.Rows(0)("PayDayCycleType").ToString _
                                                                    , CInt(dt.Rows(0)("ConventionCode").ToString) _
                                                                    , dt.Rows(0)("EndContractDate").ToString)
                    Else
                        calc_end_date_business = CalculateBusinessDays_pay_int(calc_end_date, 1, CInt(dt.Rows(0)("ConventionCode").ToString))

                    End If

                Else
                    calc_end_date_business = calc_end_date
                End If
                calc_end_date = calc_end_date_business


                If CDate(calc_end_date).Date.Month = CDate(calc_end_date_business).Date.Month Or 'ตรวจสอบว่า business day เลยเดือนหรือไม่
                    CInt(dt.Rows(0)("ConventionCode").ToString) = 3 Or 'ไม่ปรับวันหยุด
                    CInt(dt.Rows(0)("ConventionCode").ToString) = 4 Or 'following
                    CInt(dt.Rows(0)("ConventionCode").ToString) = 5 Then 'preceding
                    calc_end_date = calc_end_date_business
                Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                    'calc_end_date = CalculateBusinessDays_modified_following(calc_end_date_business, 1)
                    If CInt(dt.Rows(0)("ConventionCode").ToString) = 1 Then 'modified following
                        calc_end_date = CalculateBusinessDays_modified_following(calc_end_date_business, 1)
                    ElseIf CInt(dt.Rows(0)("ConventionCode").ToString) = 2 Then 'modified preceding
                        calc_end_date = CalculateBusinessDays_modified_preceding(calc_end_date_business, 1)
                    End If
                End If




                calc_end_date_shift = CalculateBusinessDaysFromInputDate_forward_shift(CDate(calc_end_date), CInt(dt.Rows(0)("ShiftDate").ToString))

            Else

                If CInt(clscheckDatetime.ConvertDateDBTh(CDate(dt.Rows(0)("FirstIntPayDate").ToString))) _
                       < CInt(clscheckDatetime.ConvertDateDBTh(CDate(dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - index_dt_date_pay_int)("not_business_day").ToString))) Then
                    calc_end_date = CalculateBusinessDays_next_due(dt_date_pay_int.Rows(dt_date_pay_int.Rows.Count - index_dt_date_pay_int)("not_business_day").ToString _
                                                                   , CInt(dt.Rows(0)("IntPaymentCycle").ToString) _
                                                                   , dt.Rows(0)("IntPayCycleType").ToString _
                                                                   , dt.Rows(0)("PayDayCycleType").ToString _
                                                                    , CInt(dt.Rows(0)("ConventionCode").ToString) _
                                                                    , dt.Rows(0)("EndContractDate").ToString)
                Else
                    calc_end_date = CalculateBusinessDays_next_for_pay_int_day_business(dt.Rows(0)("FirstIntPayDate").ToString, 0)
                End If


                calc_end_date_shift = CalculateBusinessDaysFromInputDate_forward_shift(CDate(calc_end_date), CInt(dt.Rows(0)("ShiftDate").ToString))
            End If
            calc_backword_date_end = CalculateBusinessDaysFromInputDate_backword(calc_end_date, CInt(dt.Rows(0)("ShiftDate").ToString))

            'calc_startdate_not_business = calc_startdate
            If CInt(dt.Rows(0)("ConventionCode").ToString) = 4 Or CInt(dt.Rows(0)("ConventionCode").ToString) = 5 Then 'following & preceding
                calc_startdate_not_business = calc_end_date_not_business
            Else
                calc_startdate_not_business = calc_end_date
            End If

            'If dt.Rows(0)("FirstIntPayDate").ToString <> "" Then
            '    calc_backward_firstdate = CalculateBusinessDaysFromInputDate_backword(dt.Rows(0)("FirstIntPayDate").ToString, CInt(dt.Rows(0)("ShiftDate").ToString))
            '    calc_business_firstdate = CalculateBusinessDays_next_for_pay_int_day_business(dt.Rows(0)("FirstIntPayDate").ToString, 0)
            'Else
            '    calc_backward_firstdate = ""
            '    calc_business_firstdate = ""
            'End If

        Catch ex As Exception
            ErrorLogger_calc_rate_sent_cbs.Error(ex.Message + " " + ex.StackTrace)
            update_StepBatch_fail(ex.Message + " " + ex.StackTrace)
        End Try
    End Sub
    Private Sub calc_rate(acc As String)
        '========================= Result_Daily_Accrued in Excel ========================
        Try


            get_dt_date_prin_pay(acc)
            get_dt_date_withdraw(acc)
            Dim dr_prinpay_backword As DataRow()
            Dim dr_withdraw_backword As DataRow()
            Dim dr_prinpay As DataRow()
            Dim dr_withdraw As DataRow()
            Dim dr_sum_multiply_Accrued_Daily_Compounding_full As DataRow()

            Dim business_day As String



            Dim business_day_forward_shift As String
            Dim next_business_day_forward_shift As String
            Dim end_date As String = calc_end_date_shift
            Dim next_business_day_1 As String
            Dim thor_rate As String
            If dt.Rows(0)("MethodCode").ToString = "1" Or dt.Rows(0)("MethodCode").ToString = "3" Then 'วิธีการคำนวณ withobs , plain
                business_day = calc_backword_date_start
                thor_rate = get_thor_rate(CDate(business_day))
            ElseIf dt.Rows(0)("MethodCode").ToString = "2" Then 'วิธีคำนวณ without
                business_day = calc_startdate
                thor_rate = get_thor_rate(CDate(calc_backword_date_start))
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
            Dim money_balance As Double
            Dim Accrued_Interest As Double
            Dim Daily_Accrued As Double
            Dim Accrued_Interest_real As Double
            Dim pay_interest As Double
            Dim money_prin_pay As Double
            Dim full_withdraw_AMT As Double
            Dim money_balance_1 As Double
            Dim Accrued_Interest_real_1 As Double
            Dim day_th As String
            Dim paraminsert_THOR_RateToCBS As SqlParameter() = New SqlParameter(9) {}
            Dim paramupdate As SqlParameter() = New SqlParameter(7) {}
            Dim paramwhere1 As SqlParameter() = New SqlParameter(2) {}





            day_th = clscheckDatetime.ConvertTodayTH(CDate(business_day).DayOfWeek)
            'เอา business_day , next_business_day_1 + backwardshift แล้วหา diffdate แล้วส่ง diffdate ไปคำนวณ เพื่อให้รองรับวิธี without
            business_day = CalculateBusinessDays_next_for_pay_int_day_business(business_day, 0)
            next_business_day_1 = CalculateBusinessDays_next_for_pay_int_day_business(business_day, 1)
            dif_business_day1_business_day = datedif_bd_bd(CDate(business_day), CDate(next_business_day_1)) 'จำนวณวันที่ใช้ rate Thor
            dif_business_day1_business_day_calc = datedif_bd_bd(CDate(business_day), CDate(next_business_day_1)) 'เอาไปคำนวณตามวิธี without , withobs



            If thor_rate = "" Then
                Accrued_Daily_Compounding = 0
                sum_multiply_Accrued_Daily_Compounding = calc_Accrued_Daily_Compounding(0, CInt(dif_business_day1_business_day_calc))

            Else
                Accrued_Daily_Compounding = calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))
                sum_multiply_Accrued_Daily_Compounding = calc_Accrued_Daily_Compounding(CDbl(thor_rate), CInt(dif_business_day1_business_day_calc))

            End If


            Observation_Period = dif_business_day1_business_day

            If clscheckDatetime.ConvertDateDBTh(CDate(business_day)) >= clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate)) Then

                compound_thor = compound_thor_spread(sum_multiply_Accrued_Daily_Compounding, dif_business_day1_business_day_calc, CDbl(dt.Rows(0)("Spread").ToString))
                Try
                    compound_thor_spread1 = compound_thor + CDbl(dt.Rows(0)("Spread").ToString)

                Catch ex As Exception
                    compound_thor_spread1 = compound_thor + 0

                End Try
                Accrual_Period = dif_business_day1_business_day

                dr_prinpay = dt_date_prinpay.[Select]("PaymentDate='" + clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")
                dr_withdraw = dt_date_withdraw.[Select]("WithdrawDate='" + clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")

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
                full_withdraw_AMT = get_dt_full_withdrawAMT(acc, clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
                money_balance = full_withdraw_AMT - CDbl(get_dt_payPrinmoney(acc, business_day))
                money_prin_pay = percent_prinpay
                money_balance_1 = money_balance
                Accrued_Interest = FormatNumber((compound_thor_spread1 / 100) * money_balance * (Accrual_Period / 365), 5)
                Daily_Accrued = Accrued_Interest

                Accrued_Interest_real += Daily_Accrued
                Accrued_Interest_real_1 = Accrued_Interest_real

                If clscheckDatetime.ConvertDateDBTh(CDate(business_day)) = clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date)) Then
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
                                    String.Format("{0:#,##0.00000}", money_prin_pay),
                                    String.Format("{0:#,##0.00000}", money_withdraw)
    )

            'เช็คว่าการคำนวณใช้ convention แบบไหน
            If dt.Rows(0)("ConventionCode").ToString = "3" Then 'ไม่ปรับวันหยุด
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


            Dim dt_max_thor_date As New DataTable
            Dim strsql As [String] = "select max(thor_date) as max_thor_date from tbl_thor "

            dt_max_thor_date = DatabaseConn.getData(strsql)


            Dim i As Integer = 1
            While CInt(clscheckDatetime.ConvertDateDBTh(CDate(business_day))) <=
                CInt(clscheckDatetime.ConvertDateDBTh(CDate(end_date)))

                day_th = clscheckDatetime.ConvertTodayTH(CDate(business_day).DayOfWeek)
                If dt.Rows(0)("MethodCode").ToString = "1" Or dt.Rows(0)("MethodCode").ToString = "3" Then 'วิธีคำนวณ withobs , plain
                    thor_rate = get_thor_rate(CDate(business_day))
                ElseIf dt.Rows(0)("MethodCode").ToString = "2" Then 'วิธีคำนวณ without
                    thor_rate = get_thor_rate(CalculateBusinessDaysFromInputDate_backword(business_day, CInt(dt.Rows(0)("ShiftDate").ToString)))

                End If


                'เอา business_day , next_business_day_1 + backwardshift แล้วหา diffdate แล้วส่ง diffdate ไปคำนวณ เพื่อให้รองรับวิธี without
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

                If dt.Rows(0)("MethodCode").ToString = "1" Then
                    dr_prinpay_backword = dt_date_prinpay.[Select]("PaymentDate_backword='" + business_day + "'")
                    dr_withdraw_backword = dt_date_withdraw.[Select]("WithdrawDate_backword='" + business_day + "'")
                ElseIf dt.Rows(0)("MethodCode").ToString = "2" Or dt.Rows(0)("MethodCode").ToString = "3" Then
                    dr_prinpay_backword = dt_date_prinpay.[Select]("PaymentDate='" + business_day + "'")
                    dr_withdraw_backword = dt_date_withdraw.[Select]("WithdrawDate='" + business_day + "'")
                End If


                If dt.Rows(0)("MethodCode").ToString = "1" Then 'withobs
                    If calc_backward_firstdate <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                        If dr_prinpay_backword.Count > 0 Or dr_withdraw_backword.Count > 0 Or calc_backword_date_end = business_day Or calc_backward_firstdate = business_day Then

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
                        If dr_prinpay_backword.Count > 0 Or dr_withdraw_backword.Count > 0 Or calc_backword_date_end = business_day Then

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
                ElseIf dt.Rows(0)("MethodCode").ToString = "2" Or dt.Rows(0)("MethodCode").ToString = "3" Then 'without and plain
                    If calc_backward_firstdate <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                        If dr_prinpay_backword.Count > 0 Or dr_withdraw_backword.Count > 0 Or calc_end_date = business_day Then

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
                        If dr_prinpay_backword.Count > 0 Or dr_withdraw_backword.Count > 0 Or calc_end_date = business_day Then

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

                If clscheckDatetime.ConvertDateDBTh(CDate(business_day)) >= clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate)) Then

                    If dt.Rows(0)("MethodCode").ToString = "1" Then 'withobs
                        dr_sum_multiply_Accrued_Daily_Compounding_full = dt_Result_Daily_Accrued.[Select]("business_day='" + clscheckDatetime.ConvertDateToShow(CDate(CalculateBusinessDaysFromInputDate_backword(CDate(business_day), CInt(dt.Rows(0)("ShiftDate").ToString)))) + "'")
                        'dt_Result_Daily_Accrued(i - CInt(dt.Rows(0)("ShiftDate").ToString))("sum_multiply_Accrued_Daily_Compounding_full") <> "0"
                        If dr_sum_multiply_Accrued_Daily_Compounding_full(0)("sum_multiply_Accrued_Daily_Compounding_full").ToString <> "0" Then
                            compound_thor = compound_thor_spread(CDbl(dr_sum_multiply_Accrued_Daily_Compounding_full(0)("sum_multiply_Accrued_Daily_Compounding_full").ToString),
                                                             CDbl(dr_sum_multiply_Accrued_Daily_Compounding_full(0)("Observation_Period").ToString),
                                                             CDbl(dt.Rows(0)("Spread").ToString))

                            Try
                                compound_thor_spread1 = compound_thor + CDbl(dt.Rows(0)("Spread").ToString)

                            Catch ex As Exception
                                compound_thor_spread1 = compound_thor + 0
                            End Try
                        Else
                            compound_thor = 0
                            compound_thor_spread1 = 0

                        End If
                    ElseIf dt.Rows(0)("MethodCode").ToString = "2" Or dt.Rows(0)("MethodCode").ToString = "3" Then 'without , plain
                        If sum_multiply_Accrued_Daily_Compounding <> "0" Then
                            compound_thor = compound_thor_spread(CDbl(sum_multiply_Accrued_Daily_Compounding),
                                                             CDbl(Observation_Period),
                                                             CDbl(dt.Rows(0)("Spread").ToString))

                            Try
                                compound_thor_spread1 = compound_thor + CDbl(dt.Rows(0)("Spread").ToString)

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



                    dr_prinpay = dt_date_prinpay.[Select]("PaymentDate='" + clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")
                    dr_withdraw = dt_date_withdraw.[Select]("WithdrawDate='" + clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")


                    If calc_business_firstdate <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                        If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Or calc_business_firstdate = business_day Then
                            If dt.Rows(0)("ConventionCode").ToString = "3" Then 'ไม่ปรับวันหยุด
                                Accrual_Period = 1
                            Else 'แบบอื่นๆ
                                Accrual_Period = dif_business_day1_business_day
                            End If

                        Else

                            If dt.Rows(0)("ConventionCode").ToString = "3" Then 'ไม่ปรับวันหยุด
                                Accrual_Period += 1
                            Else 'แบบอื่นๆ
                                Accrual_Period += dif_business_day1_business_day
                            End If
                        End If
                    Else
                        If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Then

                            If dt.Rows(0)("ConventionCode").ToString = "3" Then 'ไม่ปรับวันหยุด
                                Accrual_Period = 1
                            Else 'แบบอื่นๆ
                                Accrual_Period = dif_business_day1_business_day
                            End If
                        Else
                            If dt.Rows(0)("ConventionCode").ToString = "3" Then 'ไม่ปรับวันหยุด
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
                    full_withdraw_AMT = get_dt_full_withdrawAMT(acc, clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
                    money_balance = full_withdraw_AMT - CDbl(get_dt_payPrinmoney(acc, business_day))
                    money_prin_pay = percent_prinpay
                    money_balance_1 = money_balance
                    Accrued_Interest = FormatNumber((compound_thor_spread1 / 100) * money_balance * (Accrual_Period / 365), 5)

                    If calc_business_firstdate <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                        If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Or calc_business_firstdate = business_day Then


                            Daily_Accrued = Accrued_Interest
                        Else
                            If Accrued_Interest = 0 Then
                                Daily_Accrued = 0
                            Else
                                Daily_Accrued = Accrued_Interest - CDbl(dt_Result_Daily_Accrued(i - 1)("Accrued_Interest").ToString)

                            End If
                        End If
                    Else
                        If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Then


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
                        If clscheckDatetime.ConvertDateDBTh(CDate(business_day)) = clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date)) Then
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

                    'เพิ่มลบดอกเบี้ยที่ต้องชำระ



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
                                    String.Format("{0:#,##0.00000}", money_prin_pay),
                                    String.Format("{0:#,##0.00000}", money_withdraw)
    )

                i += 1

                'เช็คว่าการคำนวณใช้ convention แบบไหน
                If dt.Rows(0)("ConventionCode").ToString = "3" Then 'ไม่ปรับวันหยุด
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
                'Threading.Thread.CurrentThread.Join(10)

            End While
            '================================================================================

            '========================= Result_CBS in Excel ========================
            Dim rate_sent_cbs As Double
            Dim daily_accured_cbs As Double
            Dim Accrued_Interest_real_CBS As Double
            Dim Accrued_Interest_real_CBS_1 As Double
            Dim calc_recheck_cbs_1 As Double



            business_day = clscheckDatetime.ConvertDateToShow(CDate(calc_startdate))

            money_balance = 0
            Accrued_Interest_real = 0
            Accrued_Interest_real_CBS = 0
            Observation_Period = 1


            day_th = clscheckDatetime.ConvertTodayTH(CDate(business_day).DayOfWeek)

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

            dr_prinpay = dt_date_prinpay.[Select]("PaymentDate='" + clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")
            dr_withdraw = dt_date_withdraw.[Select]("WithdrawDate='" + clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")

            If dr_prinpay.Count > 0 Then
                percent_prinpay = CDbl(dr_prinpay(0)("percent").ToString)
            Else
                percent_prinpay = 0
            End If



            full_withdraw_AMT = get_dt_full_withdrawAMT(acc, clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
            money_balance = full_withdraw_AMT - CDbl(get_dt_payPrinmoney(acc, business_day))
            money_prin_pay = percent_prinpay
            money_balance_1 = money_balance
            Accrued_Interest = FormatNumber((compound_thor_spread1 / 100) * money_balance * (Observation_Period / 365), 5)

            If calc_business_firstdate <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Or calc_business_firstdate = business_day Then
                    'If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Then
                    Daily_Accrued = Accrued_Interest

                Else
                    If Accrued_Interest = 0 Then
                        Daily_Accrued = 0
                    Else
                        'Daily_Accrued = FormatNumber(Accrued_Interest - cdbl(dt_Result_CBS(i - 1)("Accrued_Interest").ToString), 5)
                        Daily_Accrued = Accrued_Interest
                    End If
                End If
            Else
                If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Then
                    'If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Then
                    Daily_Accrued = Accrued_Interest

                Else
                    If Accrued_Interest = 0 Then
                        Daily_Accrued = 0
                    Else
                        'Daily_Accrued = FormatNumber(Accrued_Interest - cdbl(dt_Result_CBS(i - 1)("Accrued_Interest").ToString), 5)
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
                If clscheckDatetime.ConvertDateDBTh(CDate(business_day)) = clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date)) Then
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
                                String.Format("{0:#,##0.00000}", money_withdraw),
                                String.Format("{0:#,##0.00000}", Accrued_Interest),
                                String.Format("{0:#,##0.00000}", Daily_Accrued),
                                String.Format("{0:#,##0.00000}", Accrued_Interest_real_1),
                                String.Format("{0:#,##0.00000}", pay_interest),
                                String.Format("{0:#,##0.00000}", money_prin_pay),
                                String.Format("{0:#,##0.00000}", money_balance_1),
                                String.Format("{0:#,##0.00000}", rate_sent_cbs),
                                String.Format("{0:#,##0.00000}", daily_accured_cbs),
                                String.Format("{0:#,##0.00000}", Accrued_Interest_real_CBS_1),
                                String.Format("{0:#,##0.00000}", calc_recheck_cbs_1)
    )

            If CDbl(compound_thor_spread1) > 0 Then
                If check_THOR_RateToCBS(acc, business_day) = False Then

                    paraminsert_THOR_RateToCBS(0) = New SqlParameter("@AccountNo", acc)
                    paraminsert_THOR_RateToCBS(1) = New SqlParameter("@busniess_day", clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
                    paraminsert_THOR_RateToCBS(2) = New SqlParameter("@Compounded_THOR_Spread", compound_thor_spread1)
                    paraminsert_THOR_RateToCBS(3) = New SqlParameter("@Observation_Period", Observation_Period)
                    paraminsert_THOR_RateToCBS(4) = New SqlParameter("@money_balance", money_balance_1)
                    paraminsert_THOR_RateToCBS(5) = New SqlParameter("@Accrued_Interest", Accrued_Interest)
                    paraminsert_THOR_RateToCBS(6) = New SqlParameter("@Accrued_Interest_real", Accrued_Interest_real_1)
                    paraminsert_THOR_RateToCBS(7) = New SqlParameter("@RateToCBS", rate_sent_cbs)
                    paraminsert_THOR_RateToCBS(8) = New SqlParameter("@THOR_Date", clscheckDatetime.ConvertDateDBTh(CDate(CalculateBusinessDaysFromInputDate_backword(CDate(business_day), CInt(dt.Rows(0)("ShiftDate").ToString)))))

                    DatabaseConn.insertData("THOR_RateToCBS", paraminsert_THOR_RateToCBS)
                Else

                    paramupdate(0) = New SqlParameter("@Compounded_THOR_Spread", compound_thor_spread1)
                    paramupdate(1) = New SqlParameter("@Observation_Period", Observation_Period)
                    paramupdate(2) = New SqlParameter("@money_balance", money_balance_1)
                    paramupdate(3) = New SqlParameter("@Accrued_Interest", Accrued_Interest)
                    paramupdate(4) = New SqlParameter("@Accrued_Interest_real", Accrued_Interest_real_1)
                    paramupdate(5) = New SqlParameter("@RateToCBS", rate_sent_cbs)
                    paramupdate(6) = New SqlParameter("@THOR_Date", clscheckDatetime.ConvertDateDBTh(CDate(CalculateBusinessDaysFromInputDate_backword(CDate(business_day), CInt(dt.Rows(0)("ShiftDate").ToString)))))

                    paramwhere1(0) = New SqlParameter("@AccountNo", acc)
                    paramwhere1(1) = New SqlParameter("@busniess_day", clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
                    DatabaseConn.updateData("THOR_RateToCBS", paramupdate, " where AccountNo = @AccountNo and busniess_day=@busniess_day ", paramwhere1)

                End If
            End If


            business_day = CDate(business_day).AddDays(1)
            Dim b As Integer = 1
            While CInt(clscheckDatetime.ConvertDateDBTh(CDate(business_day))) <=
    CInt(clscheckDatetime.ConvertDateDBTh(CDate(end_date)))

                day_th = clscheckDatetime.ConvertTodayTH(CDate(business_day).DayOfWeek)

                If get_value_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, business_day, 0, "compound_thor_spread") = "" Then

                    compound_thor_spread1 = CDbl(dt_Result_CBS.Rows(b - 1)("Compounded_THOR_Spread").ToString)

                Else
                    compound_thor_spread1 = CDbl(get_value_from_dt_Result_Daily_Accrued(dt_Result_Daily_Accrued, business_day, 0, "compound_thor_spread"))

                End If


                dr_prinpay = dt_date_prinpay.[Select]("PaymentDate='" + clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")
                dr_withdraw = dt_date_withdraw.[Select]("WithdrawDate='" + clscheckDatetime.ConvertDateToShow1(CDate(business_day)) + "'")

                If calc_business_firstdate <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                    If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Or calc_business_firstdate = business_day Then
                        Observation_Period = 1
                    Else
                        Observation_Period += 1
                    End If
                Else
                    If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Then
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
                full_withdraw_AMT = get_dt_full_withdrawAMT(acc, clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
                money_balance = full_withdraw_AMT - CDbl(get_dt_payPrinmoney(acc, business_day))
                money_prin_pay = percent_prinpay
                money_balance_1 = money_balance
                Accrued_Interest = FormatNumber((compound_thor_spread1 / 100) * money_balance * (Observation_Period / 365), 5)

                If calc_business_firstdate <> "" Then 'วันที่ชำระดอกเบี้ยครั้งแรก
                    If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Or calc_business_firstdate = business_day Then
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
                    If dr_prinpay.Count > 0 Or dr_withdraw.Count > 0 Or calc_end_date = business_day Then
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
                    If clscheckDatetime.ConvertDateDBTh(CDate(business_day)) = clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date)) Then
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
                                    String.Format("{0:#,##0.00000}", money_withdraw),
                                    String.Format("{0:#,##0.00000}", Accrued_Interest),
                                    String.Format("{0:#,##0.00000}", Daily_Accrued),
                                    String.Format("{0:#,##0.00000}", Accrued_Interest_real_1),
                                    String.Format("{0:#,##0.00000}", pay_interest),
                                    String.Format("{0:#,##0.00000}", money_prin_pay),
                                    String.Format("{0:#,##0.00000}", money_balance_1),
                                    String.Format("{0:#,##0.00000}", rate_sent_cbs),
                                    String.Format("{0:#,##0.00000}", daily_accured_cbs),
                                    String.Format("{0:#,##0.00000}", Accrued_Interest_real_CBS_1),
                                    String.Format("{0:#,##0.00000}", calc_recheck_cbs_1)
                )

                '========================= Insert THOR_RateToCBS =======================

                If CDbl(compound_thor_spread1) > 0 Then
                    If check_THOR_RateToCBS(acc, business_day) = False Then 'ถ้ายังไม่มีการคำนวณวันที่วันนี้ ให้ Insert

                        paraminsert_THOR_RateToCBS(0) = New SqlParameter("@AccountNo", acc)
                        paraminsert_THOR_RateToCBS(1) = New SqlParameter("@busniess_day", clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
                        paraminsert_THOR_RateToCBS(2) = New SqlParameter("@Compounded_THOR_Spread", compound_thor_spread1)
                        paraminsert_THOR_RateToCBS(3) = New SqlParameter("@Observation_Period", Observation_Period)
                        paraminsert_THOR_RateToCBS(4) = New SqlParameter("@money_balance", money_balance_1)
                        paraminsert_THOR_RateToCBS(5) = New SqlParameter("@Accrued_Interest", Accrued_Interest)
                        paraminsert_THOR_RateToCBS(6) = New SqlParameter("@Accrued_Interest_real", Accrued_Interest_real_1)
                        paraminsert_THOR_RateToCBS(7) = New SqlParameter("@RateToCBS", rate_sent_cbs)
                        paraminsert_THOR_RateToCBS(8) = New SqlParameter("@THOR_Date", clscheckDatetime.ConvertDateDBTh(CDate(CalculateBusinessDaysFromInputDate_backword(CDate(business_day), CInt(dt.Rows(0)("ShiftDate").ToString)))))

                        DatabaseConn.insertData("THOR_RateToCBS", paraminsert_THOR_RateToCBS)
                    Else 'ถ้ามีการคำนวณวันที่วันนี้แล้ว ให้ Update


                        paramupdate(0) = New SqlParameter("@Compounded_THOR_Spread", compound_thor_spread1)
                        paramupdate(1) = New SqlParameter("@Observation_Period", Observation_Period)
                        paramupdate(2) = New SqlParameter("@money_balance", money_balance_1)
                        paramupdate(3) = New SqlParameter("@Accrued_Interest", Accrued_Interest)
                        paramupdate(4) = New SqlParameter("@Accrued_Interest_real", Accrued_Interest_real_1)
                        paramupdate(5) = New SqlParameter("@RateToCBS", rate_sent_cbs)
                        paramupdate(6) = New SqlParameter("@THOR_Date", clscheckDatetime.ConvertDateDBTh(CDate(CalculateBusinessDaysFromInputDate_backword(CDate(business_day), CInt(dt.Rows(0)("ShiftDate").ToString)))))

                        paramwhere1(0) = New SqlParameter("@AccountNo", acc)
                        paramwhere1(1) = New SqlParameter("@busniess_day", clscheckDatetime.ConvertDateDBTh(CDate(business_day)))
                        DatabaseConn.updateData("THOR_RateToCBS", paramupdate, " where AccountNo = @AccountNo and busniess_day=@busniess_day ", paramwhere1)
                    End If
                End If


                business_day = CDate(business_day).AddDays(1)


                b += 1
                'System.Threading.Thread.CurrentThread.Join(10)
            End While


            'Dim a As Integer = 1



        Catch ex As Exception

            ErrorLogger_calc_rate_sent_cbs.Error(ex.Message + " " + ex.StackTrace)
            update_StepBatch_fail(ex.Message + " " + ex.StackTrace)
        End Try


        '================================================================================
        Threading.Thread.CurrentThread.Join(10)
    End Sub
    Public Function Get_Value_THOR_RateToCBS(acc As String, business_day As String) As DataTable

        Dim dt_THOR_RateToCBS As New System.Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        Dim strsql As [String] = "select  " &
                                "ISNULL(AccountNo,'') AccountNo, " &
                                "ISNULL(busniess_day,'') busniess_day, " &
                                "ISNULL(THOR_Date,'') THOR_Date, " &
                                "ISNULL(Compounded_THOR_Spread,0) Compounded_THOR_Spread, " &
                                "ISNULL(Observation_Period,0) Observation_Period, " &
                                "ISNULL(money_balance,0) money_balance, " &
                                "ISNULL(Accrued_Interest,0) Accrued_Interest, " &
                                "ISNULL(Accrued_Interest_real,0) Accrued_Interest_real, " &
                                "ISNULL(RateToCBS,0) RateToCBS " &
                                "from THOR_RateToCBS " &
                                "where LTRIM(RTRIM(AccountNo)) = @AccountNo and busniess_day = @busniess_day "




        param(0) = New SqlParameter("@AccountNo", acc)
        param(1) = New SqlParameter("@busniess_day", clscheckDatetime.ConvertDateDBTh(CDate(business_day)))

        dt_THOR_RateToCBS = DatabaseConn.getData(strsql, param)

        If dt_THOR_RateToCBS.Rows.Count > 0 Then

            Return dt_THOR_RateToCBS

        End If

    End Function
    Public Function check_THOR_RateToCBS(acc As String, business_day As String) As Boolean

        Dim dt As New System.Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        Dim strsql As [String] = "select  " &
                                "ISNULL(AccountNo,'') AccountNo " &
                                "from THOR_RateToCBS " &
                                "where LTRIM(RTRIM(AccountNo)) = @AccountNo and busniess_day = @busniess_day "



        param(0) = New SqlParameter("@AccountNo", acc)
        param(1) = New SqlParameter("@busniess_day", clscheckDatetime.ConvertDateDBTh(CDate(business_day)))

        dt = DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then

            Return True

        Else
            Return False
        End If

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
        param_pay(1) = New SqlParameter("@PaymentDate1", clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate)))
        param_pay(2) = New SqlParameter("@PaymentDate2", clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date)))

        dt_pay = DatabaseConn.getData(strsql_pay, param_pay)
        Dim backword_date As String
        If dt_pay.Rows.Count > 0 Then

            For i As Integer = 0 To dt_pay.Rows.Count - 1
                backword_date = CalculateBusinessDaysFromInputDate_backword(CDate(dt_pay.Rows(i)("PaymentDate").ToString), CInt(dt.Rows(0)("ShiftDate").ToString))

                dt_date_prinpay.Rows.Add(i,
                                         dt_pay.Rows(i)("PaymentDate").ToString,
                                         backword_date,
                                         dt_pay.Rows(i)("PercentPayment").ToString
                )
            Next


        End If
    End Function
    Public Function get_dt_date_withdraw(acc As String) As System.Data.DataTable


        Dim dt_withdraw As New System.Data.DataTable
        Dim param_withdraw As SqlParameter() = New SqlParameter(3) {}

        Dim strsql_withdraw As [String] = "select " &
                                    "case when WithdrawDate is null " &
                                    "then ''   " &
                                    "else right(isnull(WithdrawDate,''),2)+'/'+SUBSTRING(isnull(WithdrawDate,''),5,2)+'/'+LEFT(isnull(WithdrawDate,''),4) end as WithdrawDate, " &
                                    "isnull(WithdrawAMT,0) WithdrawAMT  " &
                                    " from THOR_WithdrawPrincipalInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and WithdrawDate between @WithdrawDate1 and @WithdrawDate2 "

        param_withdraw(0) = New SqlParameter("@AccountNo", acc)
        param_withdraw(1) = New SqlParameter("@WithdrawDate1", clscheckDatetime.ConvertDateDBTh(CDate(calc_startdate)))
        param_withdraw(2) = New SqlParameter("@WithdrawDate2", clscheckDatetime.ConvertDateDBTh(CDate(calc_end_date)))

        dt_withdraw = DatabaseConn.getData(strsql_withdraw, param_withdraw)
        Dim backword_date As String
        If dt_withdraw.Rows.Count > 0 Then

            For i As Integer = 0 To dt_withdraw.Rows.Count - 1
                backword_date = CalculateBusinessDaysFromInputDate_backword(CDate(dt_withdraw.Rows(i)("WithdrawDate").ToString), CInt(dt.Rows(0)("ShiftDate").ToString))

                dt_date_withdraw.Rows.Add(i,
                                         dt_withdraw.Rows(i)("WithdrawDate").ToString,
                                         backword_date,
                                         dt_withdraw.Rows(i)("WithdrawAMT").ToString
                )
            Next


        End If
    End Function
    Public Function get_thor_rate(date1 As Date) As String
        Dim thor_rate As String
        Dim dt As New System.Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select thor_rate from tbl_thor where thor_date = @thor_date  "
        param(0) = New SqlParameter("@thor_date", clscheckDatetime.ConvertDateDBTh(date1))

        dt = DatabaseConn.getData(strsql, param)
        '===============================

        If dt.Rows.Count > 0 Then
            thor_rate = dt.Rows(0)("thor_rate").ToString
        Else
            thor_rate = ""
        End If
        Return thor_rate
    End Function
    Public Function calc_Accrued_Daily_Compounding(thor_rate As Double, date_dif As Integer) As Double
        Dim Accrued_Daily_Compounding_return As Double
        Accrued_Daily_Compounding_return = 1 + ((thor_rate / 100) * date_dif / 365)
        Return Accrued_Daily_Compounding_return
    End Function
    Public Function get_dt_full_withdrawAMT(acc As String, business_day As String) As String
        Dim withdraw_AMT As String
        Dim dt_withdraw As New System.Data.DataTable
        Dim param_withdraw As SqlParameter() = New SqlParameter(2) {}

        Dim strsql_withdraw As [String] = "select " &
                                    "isnull(sum(WithdrawAMT),0) WithdrawAMT  " &
                                    " from THOR_WithdrawPrincipalInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and WithdrawDate <= @WithdrawDate "

        param_withdraw(0) = New SqlParameter("@AccountNo", acc)
        param_withdraw(1) = New SqlParameter("@WithdrawDate", business_day)

        dt_withdraw = DatabaseConn.getData(strsql_withdraw, param_withdraw)
        If dt_withdraw.Rows.Count > 0 Then

            withdraw_AMT = dt_withdraw.Rows(0)("WithdrawAMT").ToString
        Else
            withdraw_AMT = "0"
        End If
        Return withdraw_AMT
    End Function
    Public Function get_dt_PayPrincipleInfo(acc As String, business_day As String) As String
        Dim withdraw_AMT As String
        Dim dt_withdraw As New System.Data.DataTable
        Dim param_withdraw As SqlParameter() = New SqlParameter(2) {}

        Dim strsql_withdraw As [String] = "select " &
                                    "isnull(sum(WithdrawAMT),0) WithdrawAMT  " &
                                    " from THOR_WithdrawPrincipalInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and WithdrawDate <= @WithdrawDate "

        param_withdraw(0) = New SqlParameter("@AccountNo", acc)
        param_withdraw(1) = New SqlParameter("@WithdrawDate", business_day)

        dt_withdraw = DatabaseConn.getData(strsql_withdraw, param_withdraw)
        If dt_withdraw.Rows.Count > 0 Then

            withdraw_AMT = dt_withdraw.Rows(0)("WithdrawAMT").ToString
        Else
            withdraw_AMT = "0"
        End If
        Return withdraw_AMT
    End Function
    Public Function calc_daily_accrued_cbs(rate_cbs As Double, money_bal As Double) As Double
        Dim daily_accrued_cbs As Double = (rate_cbs / 100) * money_bal / 365
        Return daily_accrued_cbs
    End Function
    Public Function calc_recheck_cbs(daily_accrued_thor As Double, daily_accrued_cbs As Double) As Double
        Dim recheck As Double = daily_accrued_thor - daily_accrued_cbs
        Return recheck
    End Function
    Public Function calc_rate_cbs(compund_thor As Double, compund_thor_1 As Double, day As Integer) As Double
        Dim rate_sent_cbs As Double = compund_thor + ((compund_thor - compund_thor_1) * day)
        Return rate_sent_cbs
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
    Public Function datedif_bd_bd(date1 As Date, date2 As Date) As String
        Dim datedif As String
        datedif = DateDiff(DateInterval.Day, date1, date2)
        Return datedif
    End Function
    Public Function compound_thor_spread(sum_multiply_Accrued_Daily_Compounding As Double, Observation_Period As Double, spread As Double) As Double
        Dim compound_thor_spread_return As Double
        'If Observation_Period <= 0 Then
        '    compound_thor_spread_return = 0
        'Else
        '    compound_thor_spread_return = (FormatNumber((sum_multiply_Accrued_Daily_Compounding - 1.0) * 365 / Observation_Period, 7)) * 100


        'End If
        compound_thor_spread_return = (FormatNumber((sum_multiply_Accrued_Daily_Compounding - 1.0) * 365 / Observation_Period, 7)) * 100

        Return compound_thor_spread_return
        ' + (spread / 100)) * 100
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
    Public Function CalculateBusinessDays_next_due(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer, ByVal IntPayCycleType As String, ByVal PayDayCycleType As String, ByVal ConventionCode As Integer, ByVal EndContractDate As String) As String
        Dim next_due_business, next_due_modified As Date

        If IntPayCycleType = "M" Then 'รอบจ่ายดอกเบี้ยเป็นเดือน

            StartDate = StartDate.AddMonths(NumberOfBusinessDays)


            If CInt(StartDate.Date.Day) < 31 And PayDayCycleType <> "EM" Then 'ถ้าจ่ายเงินต้นระบุวันที่ หรือไม่ระบุ และวันน้อยกว่า 31


                StartDate = StartDate.Date.Day _
                    & "/" & StartDate.Date.Month & "/" & CInt(StartDate.Date.Year) + 543

            Else 'ถ้าจ่ายเงินต้นทุกวันสิ้นเดือน หรือวันเท่ากับ 31
                StartDate = CStr(Date.DaysInMonth(CInt(StartDate.Date.Year), CInt(StartDate.Date.Month))) _
                & "/" & StartDate.Date.Month & "/" & CInt(StartDate.Date.Year) + 543

            End If

            If CInt(dt.Rows(0)("ConventionCode").ToString) <> 4 And CInt(dt.Rows(0)("ConventionCode").ToString) <> 5 Then 'following & preceding
                If check_holiday(StartDate) Then 'เช็ควันหยุด
                    next_due_business = CalculateBusinessDays_pay_int(StartDate, 1, ConventionCode)
                Else
                    next_due_business = StartDate
                End If
            Else
                next_due_business = StartDate
            End If



            If StartDate.Date.Month = next_due_business.Date.Month Or 'ตรวจสอบว่า business day เลยเดือนหรือไม่
                CInt(dt.Rows(0)("ConventionCode").ToString) = 3 Or 'ไม่ปรับวันหยุด
                CInt(dt.Rows(0)("ConventionCode").ToString) = 4 Or 'following
                CInt(dt.Rows(0)("ConventionCode").ToString) = 5 Then 'preceding


                next_due_modified = next_due_business
            Else 'ถ้าเลยเดือนให้เลื่อนกลับมาวันทำการของเดือนก่อนหน้า
                'next_due_modified = CalculateBusinessDays_modified_following(next_due_business, 1)
                If CInt(dt.Rows(0)("ConventionCode").ToString) = 1 Then 'modified following
                    next_due_modified = CalculateBusinessDays_modified_following(next_due_business, 1)
                ElseIf CInt(dt.Rows(0)("ConventionCode").ToString) = 2 Then 'modified preceding and preceding
                    next_due_modified = CalculateBusinessDays_modified_preceding(next_due_business, 1)
                End If
            End If



        Else 'รอบจ่ายดอกเบี้ยเป็นวัน



            StartDate = CalculateBusinessDays_next_for_pay_int_day(StartDate, NumberOfBusinessDays, EndContractDate)
            calc_end_date_not_business = StartDate

            If check_holiday(CDate(StartDate)) Then
                next_due_business = CalculateBusinessDays_next_for_pay_int_day_business(CDate(StartDate), 1)
                'next_due_business = CalculateBusinessDays_pay_int(CDate(StartDate), 1, CInt(dt.Rows(0)("ConventionCode").ToString))
            Else
                next_due_business = StartDate
            End If

            next_due_modified = next_due_business
        End If
        Return next_due_modified

    End Function
    Public Function CalculateBusinessDays_next_for_pay_int_day(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer, ByVal EndContractDate As String) As String



        StartDate = StartDate.AddDays(NumberOfBusinessDays)

        If clscheckDatetime.ConvertDateDBTh(StartDate) > clscheckDatetime.ConvertDateDBTh(CDate(EndContractDate)) Then
            StartDate = CDate(EndContractDate)

        End If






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
    Public Function CalculateBusinessDays_pay_int(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer, ByVal ConventionCode As Integer) As String

        If ConventionCode = 1 Or ConventionCode = 4 Then 'modified following or following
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

        ElseIf ConventionCode = 2 Or ConventionCode = 5 Then 'modified preceding or preceding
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
        ElseIf ConventionCode = 3 Then 'ไม่ปรับวันหยุด
            StartDate = StartDate
        End If


        Return StartDate

    End Function

    Private Sub Manage_THOR_BatchDataControl()

        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        Dim strsql As [String] = "select " &
                                " ISNULL(BatchRunDate,'') BatchRunDate,  " &
                                " ISNULL(BatchStatus,'') BatchStatus, " &
                                " ISNULL(StepBatch,-1) StepBatch, " &
                                " ISNULL(ErrorBatch,'') ErrorBatch, " &
                                " case when WorkStatus is null then '' " &
                                " when WorkStatus = 'O' then 'เปิดให้ทำงาน' " &
                                " else 'ปิดไม่ให้ทำงาน' end as WorkStatus " &
                                " from THOR_BatchDataControl "

        dt = DatabaseConn.getData(strsql)



        Dim myConn As SqlConnection = New SqlConnection(con)
        myConn.Open()
        TraceLogger_calc_rate_sent_cbs.Debug("...Delete Data THOR_BatchDataControl Start...")
        Try
            Dim sqlstring As String = "delete from THOR_BatchDataControl"

            Dim cmd As New SqlCommand

            cmd = New SqlCommand(sqlstring, myConn)

            cmd.ExecuteNonQuery()

            If dt.Rows.Count > 0 Then
                TraceLogger_calc_rate_sent_cbs.Debug("BatchRunDate : " + dt.Rows(0)("BatchRunDate").ToString)
                TraceLogger_calc_rate_sent_cbs.Debug("BatchStatus : " + dt.Rows(0)("BatchStatus").ToString)
                TraceLogger_calc_rate_sent_cbs.Debug("StepBatch : " + dt.Rows(0)("StepBatch").ToString)
                TraceLogger_calc_rate_sent_cbs.Debug("ErrorBatch :  " + dt.Rows(0)("ErrorBatch").ToString)
                TraceLogger_calc_rate_sent_cbs.Debug("WorkStatus :  " + dt.Rows(0)("WorkStatus").ToString)
            Else
                TraceLogger_calc_rate_sent_cbs.Debug("ไม่มีข้อมูลใน THOR_BatchDataControl")
            End If


        Catch ex As Exception
            ErrorLogger_calc_rate_sent_cbs.Error(ex.Message + " " + ex.StackTrace)
        Finally
            TraceLogger_calc_rate_sent_cbs.Debug("...Delete Data THOR_BatchDataControl End...")
            myConn.Close()
        End Try


        TraceLogger_calc_rate_sent_cbs.Debug("...Insert Data THOR_BatchDataControl Start...")
        Try


            Dim paraminsert As SqlParameter() = New SqlParameter(5) {}
            paraminsert(0) = New SqlParameter("@BatchRunDate", clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
            paraminsert(1) = New SqlParameter("@BatchStatus", DBNull.Value)
            paraminsert(2) = New SqlParameter("@StepBatch", 0)
            paraminsert(3) = New SqlParameter("@ErrorBatch", DBNull.Value)
            paraminsert(4) = New SqlParameter("@WorkStatus", "C")
            DatabaseConn.insertData("THOR_BatchDataControl", paraminsert)

            TraceLogger_calc_rate_sent_cbs.Debug("BatchRunDate : " + clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
            TraceLogger_calc_rate_sent_cbs.Debug("BatchStatus : " + DBNull.Value)
            TraceLogger_calc_rate_sent_cbs.Debug("StepBatch : " + CStr(0))
            TraceLogger_calc_rate_sent_cbs.Debug("ErrorBatch : " + DBNull.Value)
            TraceLogger_calc_rate_sent_cbs.Debug("WorkStatus : C")

        Catch ex As Exception
            ErrorLogger_calc_rate_sent_cbs.Error(ex.Message + " " + ex.StackTrace)
        Finally
            TraceLogger_calc_rate_sent_cbs.Debug("...Insert Data THOR_BatchDataControl End...")
        End Try



    End Sub


    Private Sub Import_Holiday()


        TraceLogger_holiday.Debug("...Import_Holiday Start...")

        delete_temp_holiday()
        Dim Con1 As SqlConnection = New SqlConnection(con)
        Con1.Open()
        Try
            Dim dt As DataTable = New DataTable()
            Dim day_1 As String = clscheckDatetime.ConvertDateEnShow(Date.Now.Date.AddDays(-1))

            Dim path_name As String = "Holiday_" + day_1 + ".txt"

            Dim path As String = download_path + path_name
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
                TraceLogger_holiday.Debug("Read from File txt Holiday" + dt.Rows.Count.ToString + " Row")
            Else
                TraceLogger_holiday.Debug("ไม่พบไฟล์ : " + path_name)
            End If


            '===========================================================================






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
                TraceLogger_holiday.Debug("Insert : " + dt.Rows(i)(1).ToString)
            Next
            TraceLogger_holiday.Debug("Insert tbl_holidays_temp " + dt.Rows.Count.ToString + " Row")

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

            TraceLogger_holiday.Debug("...ลบข้อมูล tbl_holidays ที่ไม่มีใน tbl_holidays_temp...")

            If dt_temp.Rows.Count > 0 Then
                For i As Integer = 0 To dt_temp.Rows.Count - 1
                    sql_delete_main_ho = "delete from tbl_holidays where HO_date = " + dt_temp.Rows(i)("b_date").ToString + ""

                    cmd_delete_main_ho = New SqlCommand(sql_delete_main_ho, Con1)

                    cmd_delete_main_ho.ExecuteNonQuery()
                    TraceLogger_holiday.Debug("Delete tbl_holidays " + dt_temp.Rows(i)("b_date").ToString)
                Next
            Else
                TraceLogger_holiday.Debug("Delete tbl_holidays 0 Row")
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
            TraceLogger_holiday.Debug("...เพิ่มข้อมูลใน tbl_holidays ที่ไม่มีใน tbl_holidays แต่มีใน tbl_holidays_temp...")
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
                    TraceLogger_holiday.Debug("Insert tbl_holidays " + dt_main.Rows(i)("a_date").ToString)
                Next
            Else
                TraceLogger_holiday.Debug("Insert tbl_holidays 0 Row")
            End If


            Dim date_del_file As String = clscheckDatetime.ConvertDateDBEn(Date.Now.Date.AddDays(-CInt(House_keeping_Holiday_file)))
            Dim filename_date As String
            TraceLogger_holiday.Debug("...ลบไฟล์ Holiday ที่มีวันที่มากกว่า " + House_keeping_Holiday_file + " วัน Start...")
            For Each file As IO.FileInfo In New IO.DirectoryInfo(download_path).GetFiles
                filename_date = file.Name.Substring(12, 4).ToString & file.Name.Substring(10, 2).ToString & file.Name.Substring(8, 2).ToString

                If file.Name.Substring(0, 7).Equals("Holiday") AndAlso CInt(filename_date) <= CInt(date_del_file) Then
                    TraceLogger_holiday.Debug("ลบไฟล์ : " + file.Name.ToString + "")
                    file.Delete()

                End If
            Next
            TraceLogger_holiday.Debug("...ลบไฟล์ Holiday ที่มีวันที่มากกว่า " + House_keeping_Holiday_file + " วัน End...")

        Catch ex As Exception
            ErrorLogger_holiday.Error(ex.Message + " " + ex.StackTrace)
            update_StepBatch_fail(ex.Message + " " + ex.StackTrace)
        Finally
            TraceLogger_holiday.Debug("...Import Holiday End...")
            Con1.Close()
        End Try






    End Sub
    Private Sub delete_temp_holiday()
        TraceLogger_holiday.Debug("...Delete Temp Holiday Start...")
        Dim myConn As SqlConnection = New SqlConnection(con)
        myConn.Open()

        Try

            Dim dt As New Data.DataTable

            Dim strsql As [String] = "select count(Holiday_id) as count_Holiday_id from tbl_holidays_temp"

            dt = DatabaseConn.getData(strsql)
            TraceLogger_holiday.Debug("Query tbl_holidays_temp " + dt.Rows(0)("count_Holiday_id").ToString + " Row")



            Dim sqlstring As String = "delete from tbl_holidays_temp"

            Dim cmd As New SqlCommand

            cmd = New SqlCommand(sqlstring, myConn)

            cmd.ExecuteNonQuery()
            TraceLogger_holiday.Debug("Delete tbl_holidays_temp " + dt.Rows(0)("count_Holiday_id").ToString + " Row")

        Catch ex As Exception
            ErrorLogger_holiday.Error(ex.Message + " " + ex.StackTrace)
        Finally
            TraceLogger_holiday.Debug("...Delete Temp Holiday End...")
            myConn.Close()
        End Try



    End Sub
    Public Function max_id_holiday() As String
        Dim Con1 As SqlConnection = New SqlConnection(con)
        Con1.Open()
        Dim max_no_cus As String = ""
        Try

            Dim dt As New Data.DataTable

            Dim objCmd As New SqlCommand()
            Dim dtAdapter As New SqlDataAdapter()
            Dim ds As New DataSet()
            Dim strsql As [String] = "select isnull(max(Holiday_id),0) as max_id from tbl_holidays_temp "

            objCmd = New SqlCommand(strsql, Con1)

            dtAdapter.SelectCommand = objCmd

            dtAdapter.Fill(ds)
            dt = ds.Tables(0)
            dtAdapter = Nothing

            max_no_cus = dt.Rows(0)("max_id").ToString
        Catch ex As Exception
            ErrorLogger_holiday.Error(ex.Message + " " + ex.StackTrace)
        Finally
            Con1.Close()
        End Try


        Return max_no_cus
    End Function
    Public Function max_id_holiday_main() As String
        Dim max_no_cus As String = ""
        Dim dt As New Data.DataTable
        Dim Con1 As SqlConnection = New SqlConnection(con)
        Con1.Open()
        Try
            Dim objCmd As New SqlCommand()
            Dim dtAdapter As New SqlDataAdapter()
            Dim ds As New DataSet()
            Dim strsql As [String] = "select isnull(max(Holiday_id),0) as max_id from tbl_holidays "

            objCmd = New SqlCommand(strsql, Con1)

            dtAdapter.SelectCommand = objCmd

            dtAdapter.Fill(ds)
            dt = ds.Tables(0)
            dtAdapter = Nothing

            max_no_cus = dt.Rows(0)("max_id").ToString
        Catch ex As Exception
            ErrorLogger_holiday.Error(ex.Message + " " + ex.StackTrace)
        Finally
            Con1.Close()
        End Try


        Return max_no_cus
    End Function


    Private Sub update_PaymentDate_THOR_PayPrincipleInfo()
        Dim Con1 As SqlConnection = New SqlConnection(con)
        Con1.Open()
        TraceLogger_update_PaymentDate.Debug("...update_PaymentDate_THOR_PayPrincipleInfo Start...")
        Try
            Dim objCmd As New SqlCommand()
            Dim dt As DataTable = New DataTable()
            Dim dtAdapter As New SqlDataAdapter()
            Dim ds As New DataSet()
            Dim strsql As [String] = "select  " &
                                        "ISNULL(a.AccountNo ,'') AccountNo, " &
                                        "isnull(b.PrinPayCycleType,'') PrinPayCycleType, " &
                                        "isnull(PaymentDate,'') PaymentDate1, " &
                                        "isnull(ConventionCode,'') ConventionCode, " &
                                        "case when  PaymentDate is null  " &
                                        "then ''     " &
                                        "else right(isnull(PaymentDate,''),2)+'/'+SUBSTRING(isnull(PaymentDate,''),5,2)+'/'+LEFT(isnull(PaymentDate,''),4) end as PaymentDate     " &
                                        "from THOR_PayPrincipleInfo a " &
                                        "left join THOR_AccInfo b " &
                                        "on a.AccountNo = b.AccountNo " &
                                        "where  left(a.PayContractDate,4) >= YEAR(GETDATE())+543 "



            objCmd = New SqlCommand(strsql, Con1)

            dtAdapter.SelectCommand = objCmd

            dtAdapter.Fill(ds)
            dt = ds.Tables(0)
            dtAdapter = Nothing


            Dim paramupdate As SqlParameter() = New SqlParameter(1) {}
            Dim paramwhere1 As SqlParameter() = New SqlParameter(2) {}
            If dt.Rows.Count > 0 Then
                For i As Integer = 0 To dt.Rows.Count - 1

                    paramupdate(0) = New SqlParameter("@PaymentDate", clscheckDatetime.ConvertDateDBTh(CalculateBusinessDays_date_real_pay(CDate(dt.Rows(i)("PaymentDate").ToString), 0, dt.Rows(i)("PrinPayCycleType").ToString, dt.Rows(i)("ConventionCode").ToString)))


                    paramwhere1(0) = New SqlParameter("@AccountNo", dt.Rows(i)("AccountNo").ToString)
                    paramwhere1(1) = New SqlParameter("@PaymentDate1", dt.Rows(i)("PaymentDate1").ToString)
                    DatabaseConn.updateData("THOR_PayPrincipleInfo", paramupdate, " where AccountNo = @AccountNo and PaymentDate=@PaymentDate1 ", paramwhere1)
                Next
            End If
            TraceLogger_update_PaymentDate.Debug("กำลังประมวลผล...")
        Catch ex As Exception
            ErrorLogger_update_PaymentDate.Error(ex.Message + " " + ex.StackTrace)
            update_StepBatch_fail(ex.Message + " " + ex.StackTrace)
        Finally
            TraceLogger_update_PaymentDate.Debug("...update_PaymentDate_THOR_PayPrincipleInfo End...")
            Con1.Close()
        End Try


    End Sub
    Public Function CalculateBusinessDays_date_real_pay(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer, ByVal type As String, ByVal ConventionCode As String) As String


        Dim startdate_month As String = StartDate.Month.ToString
        If ConventionCode = 1 Then 'modified following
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

            End While
            If type = "M" Then
                If startdate_month <> StartDate.Month.ToString Then
                    StartDate = CalculateBusinessDays_modified_following(StartDate, 1)
                End If
            End If
        ElseIf ConventionCode = 2 Then 'modified preceding
            'StartDate = StartDate.AddDays(-1)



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
            If type = "M" Then
                If startdate_month <> StartDate.Month.ToString Then
                    StartDate = CalculateBusinessDays_modified_preceding(StartDate, 1)
                End If
            End If
        ElseIf ConventionCode = 3 Then 'ไม่ปรับวันหยุด
            StartDate = StartDate
        ElseIf ConventionCode = 4 Then 'Following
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

            End While
        ElseIf ConventionCode = 5 Then 'preceding
            'StartDate = StartDate.AddDays(1)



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
        End If
        Return StartDate
    End Function
    Public Function check_holiday(date1 As Date) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select HO_date from tbl_holidays where HO_date = @HO_date  "
        param(0) = New SqlParameter("@HO_date", clscheckDatetime.ConvertDateDBTh(date1))

        dt = DatabaseConn.getData(strsql, param)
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
    Public Function check_sat_sun(date1 As Date) As Boolean

        '===============================
        '===== เช็คว่าตรงกับวันหยุดหรือไม่ 6 = เสาร์ ,0 = อาทิตย์ ======
        Dim date_sat_sun As String = CStr(date1.DayOfWeek)
        '===============================



        If (date_sat_sun = "6" Or date_sat_sun = "0") Then
            Return True

        Else
            Return False

        End If
        Return True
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

    Public Function check_data_THOR_CompRateInfo() As Boolean
        Dim dt_THOR_CompRateInfo As New System.Data.DataTable
        Dim param_THOR_CompRateInfo As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql_THOR_CompRateInfo As [String] = "select * from THOR_CompRateInfo where THORDate = @THORDate  "
        If argcmd = "calc_rate_sent_cbs_oper" Then
            param_THOR_CompRateInfo(0) = New SqlParameter("@THORDate", clscheckDatetime.ConvertDateDBTh((Date.Now.Date.AddDays(-1))))

        Else
            param_THOR_CompRateInfo(0) = New SqlParameter("@THORDate", clscheckDatetime.ConvertDateDBTh((Date.Now.Date)))

        End If

        dt_THOR_CompRateInfo = DatabaseConn.getData(strsql_THOR_CompRateInfo, param_THOR_CompRateInfo)

        If dt_THOR_CompRateInfo.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub P2_THOR_CompRateInfo()
        Dim con1 As New SqlConnection
        '================== Insert THOR_CompRateInfo ==================
        TraceLogger_mng_THOR_CompRateInfo.Debug("...Insert THOR_CompRateInfo Start...")

        If check_data_THOR_CompRateInfo() Then
            Dim paramwhere_del As SqlParameter() = New SqlParameter(1) {}
            paramwhere_del(0) = New SqlParameter("@THORDate", clscheckDatetime.ConvertDateDBTh(Date.Now.Date))
            DatabaseConn.deleteData("THOR_CompRateInfo", paramwhere_del)
        End If


        Try
            Dim dt As New DataTable
            ' Create Column Header dt
            dt.Columns.Add(New DataColumn("THORDate", GetType(String)))
            dt.Columns.Add(New DataColumn("NextBusinessDate", GetType(String)))
            dt.Columns.Add(New DataColumn("THORRate", GetType(String)))
            dt.Columns.Add(New DataColumn("THORNumDay", GetType(String)))
            dt.Columns.Add(New DataColumn("THORCompound", GetType(String)))
            dt.Columns.Add(New DataColumn("FlagHoliday", GetType(String)))

            Dim THORDate, NextBusinessDate As String
            Dim THORRate As String
            Dim THORNumDay As String
            Dim THORCompound As Double
            Dim FlagHoliday As String

            If argcmd = "calc_rate_sent_cbs_oper" Then
                THORDate = CStr(Date.Now.Date.AddDays(-1))
            Else
                THORDate = CStr(Date.Now.Date)
            End If


            NextBusinessDate = CalculateBusinessDays_next_for_pay_int_day_business_not_holiday(CDate(THORDate), 1)
            THORRate = get_thor_rate(CDate(THORDate))
            If THORRate = "" Then
                THORRate = get_last_bd_thor_rate()
                FlagHoliday = "1"
            Else
                THORRate = get_thor_rate(CDate(THORDate))
                FlagHoliday = "0"
            End If
            THORNumDay = datedif_bd_bd(CDate(THORDate), CDate(NextBusinessDate))
            THORCompound = calc_Accrued_Daily_Compounding(CDbl(THORRate), CInt(THORNumDay))


            dt.Rows.Add(clscheckDatetime.ConvertDateDBTh(CDate(THORDate)),
                                       clscheckDatetime.ConvertDateDBTh(CDate(NextBusinessDate)),
                                       THORRate,
                                       THORNumDay,
                                       String.Format("{0:0.00000000}", THORCompound),
                                       FlagHoliday
       )

            Dim paraminsert As SqlParameter() = New SqlParameter(6) {}

            If dt.Rows.Count > 0 Then
                paraminsert(0) = New SqlParameter("@THORDate", dt.Rows(0)("THORDate").ToString)
                paraminsert(1) = New SqlParameter("@NextBusinessDate", dt.Rows(0)("NextBusinessDate").ToString)
                paraminsert(2) = New SqlParameter("@THORRate", dt.Rows(0)("THORRate").ToString)
                paraminsert(3) = New SqlParameter("@THORNumDay", dt.Rows(0)("THORNumDay").ToString)
                paraminsert(4) = New SqlParameter("@THORCompound", dt.Rows(0)("THORCompound").ToString)
                paraminsert(5) = New SqlParameter("@FlagHoliday", dt.Rows(0)("FlagHoliday").ToString)


                DatabaseConn.insertData("THOR_CompRateInfo", paraminsert)

                TraceLogger_mng_THOR_CompRateInfo.Debug("THORDate : " + dt.Rows(0)("THORDate").ToString)
                TraceLogger_mng_THOR_CompRateInfo.Debug("NextBusinessDate : " + dt.Rows(0)("NextBusinessDate").ToString)
                TraceLogger_mng_THOR_CompRateInfo.Debug("THORRate : " + dt.Rows(0)("THORRate").ToString)
                TraceLogger_mng_THOR_CompRateInfo.Debug("THORNumDay : " + dt.Rows(0)("THORNumDay").ToString)
                TraceLogger_mng_THOR_CompRateInfo.Debug("THORCompound : " + dt.Rows(0)("THORCompound").ToString)
                TraceLogger_mng_THOR_CompRateInfo.Debug("FlagHoliday : " + dt.Rows(0)("FlagHoliday").ToString)
            End If
        Catch ex As Exception
            ErrorLogger_mng_THOR_CompRateInfo.Error(ex.Message + " " + ex.StackTrace)
            update_StepBatch_fail(ex.Message + " " + ex.StackTrace)
        Finally
            TraceLogger_mng_THOR_CompRateInfo.Debug("...Insert THOR_CompRateInfo End...")
        End Try

        '================== Move THOR_CompRateInfo more than 365 to THOR_CompRateInfo_BK ==================
        TraceLogger_mng_THOR_CompRateInfo.Debug("...Move THOR_CompRateInfo more than 365 to THOR_CompRateInfo_BK Start...")
        Dim date_365 As Date = Date.Now.Date.AddDays(-CInt(THOR_CompRateInfo_BK_day))
        Try
            Dim dt_THOR_CompRateInfo As New System.Data.DataTable
            Dim param_THOR_CompRateInfo As SqlParameter() = New SqlParameter(1) {}
            '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
            Dim strsql_THOR_CompRateInfo As [String] = "select * from THOR_CompRateInfo where THORDate < @THORDate  "
            param_THOR_CompRateInfo(0) = New SqlParameter("@THORDate", clscheckDatetime.ConvertDateDBTh(date_365))

            dt_THOR_CompRateInfo = DatabaseConn.getData(strsql_THOR_CompRateInfo, param_THOR_CompRateInfo)
            Dim paraminsert_THOR_CompRateInfo_BK As SqlParameter() = New SqlParameter(6) {}
            Dim paramwhere_del As SqlParameter() = New SqlParameter(1) {}
            If dt_THOR_CompRateInfo.Rows.Count > 0 Then
                For i As Integer = 0 To dt_THOR_CompRateInfo.Rows.Count - 1

                    If check_data_THOR_CompRateInfo_BK(dt_THOR_CompRateInfo.Rows(i)("THORDate").ToString) Then

                    Else

                        paraminsert_THOR_CompRateInfo_BK(0) = New SqlParameter("@THORDate", dt_THOR_CompRateInfo.Rows(i)("THORDate").ToString)
                        paraminsert_THOR_CompRateInfo_BK(1) = New SqlParameter("@NextBusinessDate", dt_THOR_CompRateInfo.Rows(i)("NextBusinessDate").ToString)
                        paraminsert_THOR_CompRateInfo_BK(2) = New SqlParameter("@THORRate", dt_THOR_CompRateInfo.Rows(i)("THORRate").ToString)
                        paraminsert_THOR_CompRateInfo_BK(3) = New SqlParameter("@THORNumDay", dt_THOR_CompRateInfo.Rows(i)("THORNumDay").ToString)
                        paraminsert_THOR_CompRateInfo_BK(4) = New SqlParameter("@THORCompound", dt_THOR_CompRateInfo.Rows(i)("THORCompound").ToString)
                        paraminsert_THOR_CompRateInfo_BK(5) = New SqlParameter("@FlagHoliday", dt_THOR_CompRateInfo.Rows(i)("FlagHoliday").ToString)


                        DatabaseConn.insertData("THOR_CompRateInfo_BK", paraminsert_THOR_CompRateInfo_BK)


                    End If






                    TraceLogger_mng_THOR_CompRateInfo.Debug("=====================================================")
                    TraceLogger_mng_THOR_CompRateInfo.Debug("THORDate : " + dt_THOR_CompRateInfo.Rows(i)("THORDate").ToString)
                    TraceLogger_mng_THOR_CompRateInfo.Debug("NextBusinessDate : " + dt_THOR_CompRateInfo.Rows(i)("NextBusinessDate").ToString)
                    TraceLogger_mng_THOR_CompRateInfo.Debug("THORRate : " + dt_THOR_CompRateInfo.Rows(i)("THORRate").ToString)
                    TraceLogger_mng_THOR_CompRateInfo.Debug("THORNumDay : " + dt_THOR_CompRateInfo.Rows(i)("THORNumDay").ToString)
                    TraceLogger_mng_THOR_CompRateInfo.Debug("THORCompound : " + dt_THOR_CompRateInfo.Rows(i)("THORCompound").ToString)
                    TraceLogger_mng_THOR_CompRateInfo.Debug("FlagHoliday : " + dt_THOR_CompRateInfo.Rows(i)("FlagHoliday").ToString)
                    TraceLogger_mng_THOR_CompRateInfo.Debug("=====================================================")
                Next
            End If


            Dim cmd As New SqlCommand
            con1.ConnectionString = con
            con1.Open()
            cmd.Connection = con1
            cmd.CommandText = "Delete From THOR_CompRateInfo where THORDate < @THORDate"
            cmd.Parameters.Add(New SqlParameter("@THORDate", clscheckDatetime.ConvertDateDBTh(date_365)))
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            ErrorLogger_mng_THOR_CompRateInfo.Error(ex.Message + " " + ex.StackTrace)
            update_StepBatch_fail(ex.Message + " " + ex.StackTrace)
        Finally
            TraceLogger_mng_THOR_CompRateInfo.Debug("...Move THOR_CompRateInfo more than 365 to THOR_CompRateInfo_BK End...")
            con1.Close()
        End Try






    End Sub
    Public Function get_last_bd_thor_rate() As String
        Dim thor_rate As String
        Dim dt As New System.Data.DataTable
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select b.thor_date,a.thor_rate  " &
                                "from tbl_thor a  " &
                                "join (select max(thor_date) as thor_date from tbl_thor) b  " &
                                "on a.thor_date = b.thor_date  "

        dt = DatabaseConn.getData(strsql)
        '===============================

        If dt.Rows.Count > 0 Then
            thor_rate = dt.Rows(0)("thor_rate").ToString
        Else
            thor_rate = ""
        End If
        Return thor_rate
    End Function
    Public Function CalculateBusinessDays_next_for_pay_int_day_business_not_holiday(ByVal StartDate As Date, ByVal NumberOfBusinessDays As Integer) As String


        StartDate = StartDate.AddDays(NumberOfBusinessDays)


        While check_sat_sun(StartDate)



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
    Public Function GetFile_Holiday() As Integer
        TraceLogger_holiday.Debug("...Get File Holiday Start...")
        Dim session As New Session
        Try
            ' Setup session options
            Dim sessionOptions As New SessionOptions
            With sessionOptions
                .Protocol = Protocol.Sftp
                .HostName = HostName_Get_Holiday
                .UserName = UserName_Get_Holiday
                .PortNumber = PortNumber
                .SshHostKeyFingerprint = SshHostKeyFingerprint_Get_Holiday
                .SshPrivateKeyPath = SshPrivateKeyPath_Get_Holiday
                .Timeout = New TimeSpan(CInt(winscptimeout_hr), CInt(winscptimeout_min), CInt(winscptimeout_sec))
                .TimeoutInMilliseconds = CInt(winscptimeout_millisec)
            End With

            ' Using session As New Session

            ' Connect

            session.Open(sessionOptions)
            TraceLogger_holiday.Debug("Connect to : " + sessionOptions.HostName)

            Dim transferOptions As New TransferOptions
            transferOptions.TransferMode = TransferMode.Binary

            Dim holiday_file_str As String() = Holiday_file.Split("_")
            Dim holiday_file_type As String() = Holiday_file.Split(".")


            Holiday_file = holiday_file_str(0) + "_" + CStr(clscheckDatetime.ConvertDateEnShow(Date.Now.Date.AddDays(-1))) + "." + holiday_file_type(1)
            Remote_Holiday_path = Remote_Holiday_path & Holiday_file

            Dim transferResult As TransferOperationResult
            transferResult =
                session.GetFiles(Remote_Holiday_path, download_path, False, transferOptions)

            ' Throw on any error
            transferResult.Check()



            ' Print results
            For Each transfer In transferResult.Transfers
                Console.WriteLine("Download of {0} succeeded", transfer.FileName)
                TraceLogger_holiday.Debug("Download " + transfer.FileName + " succeeded")
            Next



            Return 0
        Catch e As Exception
            ErrorLogger_holiday.Error("Error: {0}", e)
            Console.WriteLine("Error: {0}", e)
            update_StepBatch_fail(e.Message + " " + e.StackTrace)
            Return 1

        Finally
            session.Dispose()
            TraceLogger_holiday.Debug("...Get File Holiday End...")
        End Try

    End Function
    Public Function PutFile_THORToCBS() As Integer
        TraceLogger_calc_rate_sent_cbs.Debug("...Put File THORToCBS Start...")
        Dim session As New Session
        Try
            ' Setup session options
            Dim sessionOptions As New SessionOptions
            With sessionOptions
                .Protocol = Protocol.Sftp
                .HostName = HostName_Sent_CBS
                .UserName = UserName_Sent_CBS
                .PortNumber = PortNumber
                .SshHostKeyFingerprint = SshHostKeyFingerprint_Sent_CBS
                .SshPrivateKeyPath = SshPrivateKeyPath_Sent_CBS
                .Timeout = New TimeSpan(CInt(winscptimeout_hr), CInt(winscptimeout_min), CInt(winscptimeout_sec))
                .TimeoutInMilliseconds = CInt(winscptimeout_millisec)
            End With

            'Using session As New Session

            ' Connect

            session.Open(sessionOptions)
            TraceLogger_calc_rate_sent_cbs.Debug("Connect to : " + sessionOptions.HostName)

            Dim transferOptions As New TransferOptions
            transferOptions.TransferMode = TransferMode.Binary
            transferOptions.ResumeSupport.State = TransferResumeSupportState.Off

            THORToCBS = THORToCBS & "RateTHOR_" & clscheckDatetime.ConvertDateDBTh(Date.Now.Date) & ".txt"

            Dim transferResult As TransferOperationResult
            transferResult =
                session.PutFiles(THORToCBS, Remote_THORToCBS, False, transferOptions)

            ' Throw on any error
            transferResult.Check()

            ' Print results
            For Each transfer In transferResult.Transfers
                Console.WriteLine("Upload of {0} succeeded", transfer.FileName)
                TraceLogger_calc_rate_sent_cbs.Debug("Upload " + transfer.FileName + " succeeded")
            Next






            Return 0
        Catch e As Exception
            ErrorLogger_calc_rate_sent_cbs.Error("Error: {0}", e)
            Console.WriteLine("Error: {0}", e)
            update_StepBatch_fail(e.Message + " " + e.StackTrace)
            Return 1

        Finally
            session.Dispose()
            TraceLogger_calc_rate_sent_cbs.Debug("...Put File THORToCBS End...")
        End Try

    End Function

    Public Function House_keeping_File_THORToCBS() As Integer
        TraceLogger_calc_rate_sent_cbs.Debug("...House_keeping_File_THORToCBS Start...")
        Dim session As New Session
        Try
            ' Setup session options
            Dim sessionOptions As New SessionOptions
            With sessionOptions
                .Protocol = Protocol.Sftp
                .HostName = HostName_Sent_CBS
                .UserName = UserName_Sent_CBS
                .PortNumber = PortNumber
                .SshHostKeyFingerprint = SshHostKeyFingerprint_Sent_CBS
                .SshPrivateKeyPath = SshPrivateKeyPath_Sent_CBS
                .Timeout = New TimeSpan(CInt(winscptimeout_hr), CInt(winscptimeout_min), CInt(winscptimeout_sec))
                .TimeoutInMilliseconds = CInt(winscptimeout_millisec)
            End With

            'Using session As New Session

            ' Connect

            session.Open(sessionOptions)
            TraceLogger_calc_rate_sent_cbs.Debug("Connect to : " + sessionOptions.HostName)

            Dim day_del_file As String = clscheckDatetime.ConvertDateDBTh(Date.Now.Date.AddDays(-CInt(House_keeping_Sent_CBS_File_On_SFTP)))
            Dim file_name_del As String = "RateTHOR_" + day_del_file + ".txt"

            Dim directory As RemoteDirectoryInfo = session.ListDirectory(Remote_THORToCBS)

            For Each fileInfo As RemoteFileInfo In directory.Files

                If (fileInfo.Name <> ".") AndAlso (fileInfo.Name <> "..") Then

                    If fileInfo.Name.Substring(9, 8) <= CInt(day_del_file) Then
                        session.RemoveFile(Remote_THORToCBS + fileInfo.Name)
                        Console.WriteLine(String.Format("'{0}'", fileInfo.Name))
                        TraceLogger_calc_rate_sent_cbs.Debug("Delete File : " + fileInfo.Name)
                    End If

                End If
            Next

            ' Console.ReadKey()

            'End Using

            Return 0
        Catch e As Exception

            ErrorLogger_calc_rate_sent_cbs.Error("Error: {0}", e)
            Console.WriteLine("Error: {0}", e)
            update_StepBatch_fail(e.Message + " " + e.StackTrace)
            ' Console.ReadKey()
            Return 1

        Finally
            session.Dispose()
            TraceLogger_calc_rate_sent_cbs.Debug("...House_keeping_File_THORToCBS End...")
        End Try

    End Function
    Public Sub House_keeping_File_Log_()
        Dim date_file_del As String = clscheckDatetime.ConvertDateDBTh(Date.Now.Date.AddDays(-CInt(House_keeping_File_LOG)))
        date_file_del = CStr(CInt(date_file_del.Substring(0, 4))) - 543 & date_file_del.Substring(4, 4)
        '  TraceLogger_calc_rate_sent_cbs.Debug("...ลบไฟล์ LOG ที่มีวันที่มากกว่า " + House_keeping_File_LOG + " วัน Start...")
        '===================file_Error_Calc_Rate_CBS 
        For Each file_Error_Calc_Rate_CBS As IO.FileInfo In New IO.DirectoryInfo(House_keeping_File_LOG_Error_Path + "\Calc_Rate_CBS").GetFiles

            If CInt(file_Error_Calc_Rate_CBS.Name.Substring(0, 8).ToString) < CInt(date_file_del) Then
                ' TraceLogger_calc_rate_sent_cbs.Debug("ลบไฟล์ : " + file_Error_Calc_Rate_CBS.Name.ToString + "")
                file_Error_Calc_Rate_CBS.Delete()

            End If
        Next

        '===================file_Error_Holiday
        For Each file_Error_Holiday As IO.FileInfo In New IO.DirectoryInfo(House_keeping_File_LOG_Error_Path + "\Holiday").GetFiles

            If CInt(file_Error_Holiday.Name.Substring(0, 8).ToString) < CInt(date_file_del) Then
                ' TraceLogger_calc_rate_sent_cbs.Debug("ลบไฟล์ : " + file_Error_Holiday.Name.ToString + "")
                file_Error_Holiday.Delete()

            End If
        Next

        '===================file_Error_mng_THOR_CompRateInfo
        For Each file_Error_mng_THOR_CompRateInfo As IO.FileInfo In New IO.DirectoryInfo(House_keeping_File_LOG_Error_Path + "\mng_THOR_CompRateInfo").GetFiles

            If CInt(file_Error_mng_THOR_CompRateInfo.Name.Substring(0, 8).ToString) < CInt(date_file_del) Then
                '   TraceLogger_calc_rate_sent_cbs.Debug("ลบไฟล์ : " + file_Error_mng_THOR_CompRateInfo.Name.ToString + "")
                file_Error_mng_THOR_CompRateInfo.Delete()

            End If
        Next

        '===================file_Error_PaymentDate
        For Each file_Error_PaymentDate As IO.FileInfo In New IO.DirectoryInfo(House_keeping_File_LOG_Error_Path + "\PaymentDate").GetFiles

            If CInt(file_Error_PaymentDate.Name.Substring(0, 8).ToString) < CInt(date_file_del) Then
                '  TraceLogger_calc_rate_sent_cbs.Debug("ลบไฟล์ : " + file_Error_PaymentDate.Name.ToString + "")
                file_Error_PaymentDate.Delete()

            End If
        Next

        '===================file_Trace_Calc_Rate_CBS
        For Each file_Trace_Calc_Rate_CBS As IO.FileInfo In New IO.DirectoryInfo(House_keeping_File_LOG_Trace_Path + "\Calc_Rate_CBS").GetFiles

            If CInt(file_Trace_Calc_Rate_CBS.Name.Substring(0, 8).ToString) < CInt(date_file_del) Then
                '    TraceLogger_calc_rate_sent_cbs.Debug("ลบไฟล์ : " + file_Trace_Calc_Rate_CBS.Name.ToString + "")
                file_Trace_Calc_Rate_CBS.Delete()

            End If
        Next

        '===================file_Trace_Holiday
        For Each file_Trace_Holiday As IO.FileInfo In New IO.DirectoryInfo(House_keeping_File_LOG_Trace_Path + "\Holiday").GetFiles

            If CInt(file_Trace_Holiday.Name.Substring(0, 8).ToString) < CInt(date_file_del) Then
                '    TraceLogger_calc_rate_sent_cbs.Debug("ลบไฟล์ : " + file_Trace_Calc_Rate_CBS.Name.ToString + "")
                file_Trace_Holiday.Delete()

            End If
        Next


        '===================file_Trace_mng_THOR_CompRateInfo
        For Each file_Trace_mng_THOR_CompRateInfo As IO.FileInfo In New IO.DirectoryInfo(House_keeping_File_LOG_Trace_Path + "\mng_THOR_CompRateInfo").GetFiles

            If CInt(file_Trace_mng_THOR_CompRateInfo.Name.Substring(0, 8).ToString) < CInt(date_file_del) Then
                '    TraceLogger_calc_rate_sent_cbs.Debug("ลบไฟล์ : " + file_Trace_Calc_Rate_CBS.Name.ToString + "")
                file_Trace_mng_THOR_CompRateInfo.Delete()

            End If
        Next


        '===================file_Trace_PaymentDate
        For Each file_Trace_PaymentDate As IO.FileInfo In New IO.DirectoryInfo(House_keeping_File_LOG_Trace_Path + "\PaymentDate").GetFiles

            If CInt(file_Trace_PaymentDate.Name.Substring(0, 8).ToString) < CInt(date_file_del) Then
                '    TraceLogger_calc_rate_sent_cbs.Debug("ลบไฟล์ : " + file_Trace_Calc_Rate_CBS.Name.ToString + "")
                file_Trace_PaymentDate.Delete()

            End If
        Next


        '  TraceLogger_calc_rate_sent_cbs.Debug("...ลบไฟล์ LOG ที่มีวันที่มากกว่า " + House_keeping_Sent_CBS_File + " วัน End...")

    End Sub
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
End Module
