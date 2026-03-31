
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Net
Imports log4net

Partial Class SignInPage
    Inherits System.Web.UI.Page
    Dim pwd_fail As String = ConfigurationSettings.AppSettings("pwd_fail")
    Dim pwd_fail_min As String = ConfigurationSettings.AppSettings("pwd_fail_min")
    ' ReadOnly WebLog As ILog = LogManager.GetLogger("RollingFile")
    'Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(GetType(myWebForm))
    'Private Shared ReadOnly log As log4net.ILog = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub



    Protected Sub Btn_Login_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Login.Click
        'MsgBox(Session.SessionID)



        Dim oUser As Employee
        Dim loginfo As New clsLog
        If check_browser_version() Then



            Dim User As String = Me.txtU.Text
            Dim Password As String = Me.txtp.Text

            If Trim(User) = "" Or Trim(Password) = "" Then
                'LblShowError.Text = "กรุณาระบุข้อมูลให้ครบถ้วน"
                ErrorMessage(Me, "", "กรุณาระบุข้อมูลให้ครบถ้วน", "", "error")
                Exit Sub
            End If

            Dim ConLog As New ActiveDirectoryCTL

            With ConLog
                .S_Address = ConfigurationSettings.AppSettings("AD_SERVER")
                .S_Domain = ConfigurationSettings.AppSettings("AD_DOMAIN")
                .S_Port = ConfigurationSettings.AppSettings("AD_PORT")
            End With
            Dim Status As String = "0"



            If check_user_login_exist_db() Then  '======== ตรวจสอบ User ว่ามีในระบบหรือไม่ ===========
                If count_login_fail() < CInt(pwd_fail) Or CInt(get_diff_time()) <= 0 Then
                    If ConLog.AuthenticateAD(User.ToLower, Password) Then ' Connect AD
                        '  If ConLog.Authenticate(User.ToLower, Password) Then ' Not Connect AD
                        update_count_login_success()

                        Try

                            '0 ผ่าน     'มีข้อความแสดงตามนั้น
                            Status = ConLog.LoadUserDetails(ConLog.R_Employee)

                            If Status <> "0" And Len(Status) = 1 Then
                                'เช็คและตรวจสอบสิทธิเรียบร้อยแล้ว
                                ConLog.R_Employee.INFO = LblShowError.Text
                                Session.Add("USER", ConLog.R_Employee)
                                'Response.Redirect("~/Master/Menu.aspx")

                                'Login ผ่าน เก็บลง LogInfo

                                oUser = Session("USER")


                                With loginfo
                                    .Log_emp_id = oUser.ID
                                    .Log_user_ad = oUser.LoginName
                                    .Log_emp_fullname = oUser.FullNameTH
                                    .Log_action_date_time = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
                                    .Log_ip = GetIPAddress()
                                    .Log_type = "LOGIN"
                                    .Log_status = "SUCCESS"



                                    If .insertData_login <> "" Then

                                        ErrorMessage(Me, "", "พบข้อผิดพลาดเกี่ยวกับการจัดการฐานข้อมูล", "", "error")
                                    Else
                                        Response.Redirect("Menu/Menu.aspx")
                                    End If

                                End With


                                'Return
                            ElseIf Status = "0" Or Len(Status) > 1 Then
                                'LblShowError.Text = "ท่านไม่มีสิทธิ์เข้าสู่ระบบงาน"
                                ErrorMessage(Me, "", "ท่านไม่มีสิทธิ์เข้าสู่ระบบงาน", "", "error")
                                Exit Sub
                            End If
                        Catch ex As Exception
                            ErrorMessage(Me, "", "ไม่พบสิทธิ์ท่าน หรือ มีข้อผิดพลาดเกี่ยวกับการจัดการฐานข้อมูล", "", "error")
                            Exit Sub
                        End Try

                    Else
                        update_count_login_fail()
                        If count_login_fail() >= CInt(pwd_fail) Then
                            'LblShowError.Text = "รหัสของท่านถูก Lock กรุณา Login อีกครั้งหลังจาก " + get_diff_time() + " นาที "
                            ErrorMessage(Me, "", "รหัสของท่านถูก Lock กรุณา Login อีกครั้งหลังจาก " + get_diff_time() + " นาที ", "", "error")

                        Else
                            'LblShowError.Text = "รหัสผ่านผิดพลาด ครั้งที่ : " + CStr(count_login_fail())
                            ErrorMessage(Me, "", "รหัสผ่านผิดพลาด ครั้งที่ : " + CStr(count_login_fail()), "", "error")


                        End If

                        With loginfo
                            .Log_emp_id = ""
                            .Log_user_ad = txtU.Text
                            .Log_emp_fullname = ""
                            .Log_action_date_time = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
                            .Log_ip = GetIPAddress()
                            .Log_type = "LOGIN"
                            .Log_status = "FAILURE"
                            .insertData_login()
                        End With


                    End If
                Else
                    'LblShowError.Text = "รหัสของท่านถูก Lock กรุณา Login อีกครั้งหลังจาก " + get_diff_time() + " นาที "
                    ErrorMessage(Me, "", "รหัสของท่านถูก Lock กรุณา Login อีกครั้งหลังจาก " + get_diff_time() + " นาที ", "", "error")
                End If
            Else
                'LblShowError.Text = "ท่านไม่มีสิทธิ์เข้าใช้งานระบบ"
                ErrorMessage(Me, "", "ท่านไม่มีสิทธิ์เข้าใช้งานระบบ", "", "error")

            End If

        Else
            Exit Sub
        End If

    End Sub
    Public Function GetIPAddress() As String
        'Dim Host As IPHostEntry = Nothing
        'Dim Hostname As String = Nothing
        'Dim IPAddress As String
        'Hostname = System.Environment.MachineName
        'Host = Dns.GetHostEntry(Hostname)

        'For Each IP As IPAddress In Host.AddressList

        '    If IP.AddressFamily = System.Net.Sockets.AddressFamily.InterNetwork Then
        '        IPAddress = Convert.ToString(IP)
        '    End If
        'Next

        'Return IPAddress


        Dim ip = System.Web.HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")
        If String.IsNullOrEmpty(ip) Then
            ip = System.Web.HttpContext.Current.Request.ServerVariables("REMOTE_ADDR")
        End If

        Return ip
    End Function
    Public Function get_diff_time() As String
        Dim duration As TimeSpan
        Dim dif_time As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "Select isnull(login_fail_time,'') as login_fail_time from mas_users where upper(user_name) = @user_name  "
        param(0) = New SqlParameter("@user_name", txtU.Text.ToUpper)

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            duration = Date.Now - CDate(dt.Rows(0)("login_fail_time").ToString)
            dif_time = CStr(CInt(pwd_fail_min) - duration.Minutes)
        End If
        Return dif_time
    End Function
    Public Function update_count_login_success() As Integer
        Dim paramupdate As SqlParameter() = New SqlParameter(2) {}



        paramupdate(0) = New SqlParameter("@login_fail_count", 0)
        paramupdate(1) = New SqlParameter("@login_fail_time", DBNull.Value)


        Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
        paramwhere1(0) = New SqlParameter("@user_name", txtU.Text.ToUpper)
        Utility.DatabaseConn.updateData("mas_users", paramupdate, " where upper(user_name) = @user_name ", paramwhere1)
    End Function
    Public Function update_count_login_fail() As Integer
        Dim paramupdate As SqlParameter() = New SqlParameter(2) {}

        Dim count_login As Integer = count_login_fail() + 1

        If count_login <= CInt(pwd_fail) Then
            paramupdate(0) = New SqlParameter("@login_fail_count", count_login)
            paramupdate(1) = New SqlParameter("@login_fail_time", Date.Now)

        Else
            paramupdate(0) = New SqlParameter("@login_fail_count", 1)
            'paramupdate(1) = New SqlParameter("@login_fail_time", DBNull.Value)


        End If


        Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
        paramwhere1(0) = New SqlParameter("@user_name", txtU.Text.ToUpper)
        Utility.DatabaseConn.updateData("mas_users", paramupdate, " where upper(user_name) = @user_name ", paramwhere1)
    End Function
    Public Function count_login_fail() As Integer
        Dim count_login As Integer
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select isnull(login_fail_count,0) as login_fail_count from mas_users where upper(user_name) = @user_name  "
        param(0) = New SqlParameter("@user_name", txtU.Text.ToUpper)

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            count_login = CInt(dt.Rows(0)("login_fail_count"))

        Else
            count_login = 0

        End If
        Return count_login
    End Function
    Public Function check_user_login_exist_db() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select user_name from mas_users where upper(user_name) = @user_name  "
        param(0) = New SqlParameter("@user_name", txtU.Text.ToUpper)

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
    End Function

    Private Function check_browser_version() As Boolean
        Dim browser_version As Double = CDbl(Request.Browser.Version)
        If Request.Browser.Browser.ToLower = "internetexplorer" Then
            If browser_version < 11.0 Then
                'LblShowError.Text = "กรุณาใช้ Browser IE V.11 ขึ้นไป , Google Chrome หรือ Firefox"
                ErrorMessage(Me, "", "กรุณาใช้ Browser IE V.11 ขึ้นไป , Google Chrome หรือ Firefox", "", "error")
                Return False
            End If
            Return True
        End If
        Return True
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        Dim versionName As String
        versionName = ConfigurationSettings.AppSettings("SYSTEM_VERSION")
        lblVersion.Text = versionName
        lblVersion.Visible = True

        Me.txtU.Focus()

        If Not IsPostBack Then
            If Request.QueryString("p") = "logout" Then
                Session.RemoveAll()
            End If

        End If

        If check_browser_version() <> True Then
            Exit Sub
        End If

    End Sub

    Protected Sub Btn_Cancel_Click(sender As Object, e As System.EventArgs) Handles btn_cancel.Click

        Session.RemoveAll()
        ' ClearScreen()
        Response.Redirect("~/SignInPage.aspx")

    End Sub
    Public Sub ErrorMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub
    Private Sub SignInPage_Init(sender As Object, e As EventArgs) Handles Me.Init

    End Sub
    'Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    Response.ContentType = "application/pdf"
    '    Response.AppendHeader("Content-Disposition", "attachment; filename=MyFile.pdf")
    '    Response.TransmitFile(Server.MapPath("~/USM/LNSP-SMEC_USM V1.0.00.pdf"))
    '    Response.End()
    'End Sub

End Class
