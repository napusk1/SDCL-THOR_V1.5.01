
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
            init_ddl_usergrpup()

        End If




    End Sub
    Protected Sub btn_show_RP_Click(sender As Object, e As EventArgs) Handles btn_show_RP.Click
        If check_exist_data() Then
            ErrorMessage_error(Me, "", "ไม่มีข้อมูลผู้ใช้ในสิทธิ์ที่ท่านเลือก", "", "error")
            Exit Sub
        End If
        Session("rp_usergroup") = ddl_usergroup.SelectedValue.ToString
        Dim url As String = "../UCRP/RP_User_Show.aspx"
        Dim s As String = "window.open('" & url + "', 'popup_window', 'scrollbars=yes,titlebar=yes,status=no,toolbar=no,menubar=no,left=0px,top=0px,width=' + window.screen.width + ',height=' + window.screen.height + ',resizable=no');"
        ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)
    End Sub
    Public Function check_exist_data() As Boolean
        Dim strsql As [String] = "Select   " &
                                "ISNULL(a.user_name,'') user_name, " &
                                "ISNULL(a.user_id,'') user_id, " &
                                "ISNULL(a.full_name,'') full_name, " &
                                "ISNULL(replace(b.UserGroupName,'|','และ'),'') UserGroupName " &
                                "from mas_users a " &
                                "left join UserGroup b " &
                                "on a.usergroupid = b.UserGroupID where 1=1 "

        If ddl_usergroup.SelectedValue <> "0" Then
            strsql += " and a.UserGroupID = @UserGroupID "
        End If


        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@UserGroupID", ddl_usergroup.SelectedValue.ToString)


        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            Return False
        Else
            Return True
        End If

    End Function
    Private Sub init_ddl_usergrpup()
        Dim strsql As [String] = "Select   distinct " &
                                "isnull(UserGroupID,'') UserGroupID, " &
                                "isnull(replace(UserGroupName,'|','และ'),'') UserGroupName " &
                                "from UserGroup "





        Dim dt As New Data.DataTable



        dt = Utility.DatabaseConn.getData(strsql)


        ddl_usergroup.Items.Clear()
        '*** Default Value ***'
        ddl_usergroup.Items.Add(New ListItem("แสดงทั้งหมด", "0"))
        For Each datar In dt.Rows
            ddl_usergroup.Items.Add(New ListItem(datar.Item("UserGroupName").ToString(), datar.Item("UserGroupID").ToString()))
        Next
    End Sub
End Class
