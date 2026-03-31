
Imports System.Net
Imports System.Web.Services

Partial Class Logout
    Inherits System.Web.UI.Page

    <WebMethod()>
    Public Shared Function logout(id As String) As String
        Dim oUser As Employee
        oUser = HttpContext.Current.Session("USER")
        Dim loginfo As New clsLog
        With loginfo
            .Log_emp_id = oUser.ID
            .Log_user_ad = oUser.LoginName
            .Log_emp_fullname = oUser.FullNameTH
            .Log_action_date_time = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_ip = GetIPAddress()
            .Log_type = "LOGOUT"
            .Log_status = "SUCCESS"
            .insertData_login()


        End With

        HttpContext.Current.Session.RemoveAll()
        'HttpContext.Current.Response.Redirect("SignInPage.aspx")
        VirtualPathUtility.ToAbsolute("~/SignInPage.aspx")


        Return ""


    End Function
    Public Shared Function GetIPAddress() As String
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
End Class
