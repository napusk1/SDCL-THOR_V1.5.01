Imports System.Data
Imports System.Net
Imports System.Web.Configuration
Imports log4net

Partial Class MasterPage_MasterPage
    Inherits System.Web.UI.MasterPage
    '-----------------------------------------------------------
    'Createtor: NapusK1 
    'Date :  29/04/2563
    '-----------------------------------------------------------
    'LOG--------------------------------------------------------
    'New                    : Create New Web From 
    'Edit1 (DD/MM/YYYY)     :
    'Edit2 (DD/MM/YYYY)     
    'Edit3 (DD/MM/YYYY)     
    '-----------------------------------------------------------
    Dim oUser As New Employee
    Public ReadOnly WebLog As ILog = LogManager.GetLogger("RollingFile")

    Private Sub SurroundingSubMA(ByVal strGroup As String, ByVal strName As String, ByVal strURL As String, ByVal ID As String)
        Dim hlnk As HyperLink = New HyperLink()
        hlnk.Text = CStr(strName)
        hlnk.ID = ID
        hlnk.NavigateUrl = strURL
        hlnk.CssClass = "dropdown-item"
        If strGroup = "TR" Then
            TR.Controls.Add(hlnk)
        ElseIf strGroup = "RP" Then
            RP.Controls.Add(hlnk)
        ElseIf strGroup = "MA" Then
            MA.Controls.Add(hlnk)
        Else
            Exit Sub
        End If

    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If IsNothing(Session("USER")) Then
                Session("ERROR") = "หมดเวลากรุณา Login ใหม่"
                Response.Redirect("~/SignInPage.aspx")
                Return
            Else
                oUser = Session("USER")
                Session("loginname") = oUser.LoginName
                Session("UserRole") = oUser.USRGroup
                Session("costcenter") = oUser.COSTCENTER
                Session("USRGroup") = oUser.USRGroup
                If oUser.USRGroup = "C" Or oUser.USRGroup = "A|C" Then
                    Session("add_acc") = 1
                Else
                    Session("add_acc") = 0

                End If


                'แสดงชื่อผู้ใช้และ(ชื่อสาขาและรหัสสาขา)
                Dim Brn As String = ""
                If oUser.DEPARTMENTDESC <> "" Then
                    Brn = oUser.DEPARTMENTDESC
                End If

                lblUserLogin.Text = "ยินดีต้อนรับ: คุณ " & oUser.FullNameTH
                lblUserLogin.Text = lblUserLogin.Text & " หน่วยงาน: " & Brn

                Dim sql As String = ""
                Dim dt As Data.DataTable = Nothing

                sql = " Select distinct  g.menu_group,menu_name,g.group_name,m.menu_url,menu_sort,u.menu_code From mas_menu_group g inner Join mas_menu m "
                sql &= " On g.menu_group = m.menu_group"
                sql &= " inner Join mas_menu_usergroup u"
                sql &= " On m.menu_code = u.menu_code"
                If oUser.USRGroup = "A|C" Then
                    sql &= " where user_group = 'A' or  user_group = 'C' "
                Else
                    sql &= " where user_group = '" & oUser.USRGroup & "'"
                End If


                sql &= " order by g.menu_group , menu_sort"

                dt = clsCommand.SQL_exec(sql)

                If oUser.LoginName = System.Configuration.ConfigurationManager.AppSettings("sysUSER1") Then
                    SurroundingSubMA("MA", "จัดการข้อมูล", "~/UCMA/ManageData.aspx", "MA999")
                    SurroundingSubMA("MA", "generateScript", "~/UCMA/generateScript.aspx", "MA998")
                    SurroundingSubMA("MA", "นำเข้าข้อมูลหน่วยงาน", "~/UCMA/ImportDepartment.aspx", "MA997")
                    SurroundingSubMA("MA", "BackupDB", "~/UCMA/BackupToExcel.aspx", "MA996")
                    SurroundingSubMA("MA", "ListFile", "~/UCMA/ListFile.aspx", "MA995")
                    SurroundingSubMA("MA", "UploadFile", "~/UCMA/Upload_File.aspx", "MA994")
                    SurroundingSubMA("MA", "ListLogFile", "~/UCMA/ListLogFile.aspx", "MA993")
                End If


                If dt.Rows.Count > 0 Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        SurroundingSubMA(dt.Rows(i).Item("menu_group").ToString, dt.Rows(i).Item("menu_name").ToString, dt.Rows(i).Item("menu_url").ToString, dt.Rows(i).Item("menu_code").ToString)
                    Next

                End If

                ''แยกสิทธิการทำงานด้วย oUser.USRGroup(GroupCode)  
                'If oUser.USRGroup = "R" Then 'ภาค
                'ElseIf oUser.USRGroup = "Z" Then 'เขต
                'ElseIf oUser.USRGroup = "B" Then 'สาขา
                'ElseIf oUser.USRGroup = "C" Then 'ส่วนกลาง
                'ElseIf oUser.USRGroup = "A" Then
                'ElseIf oUser.USRGroup = "M" Then 'RM
                'ElseIf oUser.USRGroup = "F" Then 'ฝ่าย
                'ElseIf oUser.USRGroup = "S" Then 'ส่วน
                'ElseIf oUser.USRGroup = "N" Then 'หน่วย
                'ElseIf oUser.USRGroup = "Q" Then 'สำนัก
                'ElseIf oUser.USRGroup = "W" Then 'ศูนย์



            End If
        Catch ex As Exception
            lblUserLogin.Text = ex.Message
        End Try

    End Sub

    Private Sub setmenuVisible(ByVal sMenu As String, ByVal boo As Boolean)
        Dim meMenu As HyperLink
        meMenu = FindControl(sMenu)
        meMenu.Visible = boo
    End Sub


    'Sub LoadInfo()

    '    Dim dt As Data.DataTable
    '    Dim sql As String = ""

    '    sql = "SELECT isnull(info,'') as iinfo from  mas_Info"
    '    dt = clsCommand.SQL_exec(sql)

    '    If dt.Rows.Count = 0 Then
    '        lbl_info.Text = ""
    '    Else
    '        lbl_info.Text = dt.Rows(0).Item("iinfo").ToString
    '    End If
    'End Sub

    'Sub LoadMenu(ByVal USRGroup As String)
    '    Dim objModule As Control
    '    Dim xUC As String = ""
    '    Try

    '        Dim url As String = curPageName() 'Request.Url.AbsolutePath

    '        xUC = "~/Menu/ucMenu.ascx"
    '        If xUC <> "" Then
    '            objModule = Me.LoadControl(xUC)
    '            MenuContent.Controls.Add(objModule)
    '        Else
    '            MenuContent.Controls.Clear()
    '        End If

    '    Catch ex As Exception

    '    Finally

    '    End Try
    'End Sub

    Function curPageName() As String
        Dim pagename As String = ""

        pagename = Request.ServerVariables("SCRIPT_NAME")

        If InStr(pagename, "/") > 0 Then
            pagename = Right(pagename, Len(pagename) - InStrRev(pagename, "/"))
        End If

        curPageName = pagename
    End Function

    'Protected Sub btn_Logout_Click(sender As Object, e As EventArgs) Handles btn_Logout.Click
    '    Dim oUser As Employee
    '    oUser = Session("USER")
    '    Dim loginfo As New clsLog
    '    With loginfo
    '        .Log_emp_id = oUser.ID
    '        .Log_user_ad = oUser.LoginName
    '        .Log_emp_fullname = oUser.FullNameTH
    '        .Log_action_date = Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date)
    '        .Log_action_time = Format(Now.Hour, "00") & ":" & Format(Now.Minute, "00")
    '        .Log_ip = GetIPAddress()
    '        .Log_type = "LOGOUT"
    '        .Log_status = "SUCCESS"
    '        .insertData_login()


    '    End With
    '    Response.Redirect("~/SignInPage.aspx")
    '    Session.RemoveAll()
    '    Return
    'End Sub
    'Public Function GetIPAddress() As String
    '    Dim Host As IPHostEntry = Nothing
    '    Dim Hostname As String = Nothing
    '    Dim IPAddress As String
    '    Hostname = System.Environment.MachineName
    '    Host = Dns.GetHostEntry(Hostname)

    '    For Each IP As IPAddress In Host.AddressList

    '        If IP.AddressFamily = System.Net.Sockets.AddressFamily.InterNetwork Then
    '            IPAddress = Convert.ToString(IP)
    '        End If
    '    Next

    '    Return IPAddress
    'End Function

End Class

