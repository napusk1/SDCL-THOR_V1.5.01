
Imports System.Data.SqlClient
Imports System.Web.Services

Partial Class UCMA_ManageUser
    Inherits System.Web.UI.Page


    Dim oUser As New Employee
    Dim username, userid, name, role As String
    Dim cost_center_M As String = ConfigurationSettings.AppSettings("cost_center_M")
    Dim cost_center_C As String = ConfigurationSettings.AppSettings("cost_center_C")
    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub
    Public Sub ErrorMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,}).then(function() {window.location = '" + url + "';});", True)

    End Sub


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If IsNothing(Session("USER")) Then
                Session("ERROR") = "หมดเวลากรุณา Login ใหม่"
                Response.Redirect("~/SignInPage.aspx")
                Return
            Else
                oUser = Session("USER")
                If oUser.USRGroup <> "A" And oUser.USRGroup <> "A|C" Then
                    Response.Redirect("~/SignInPage.aspx")
                    Session.Clear()
                    Return
                End If
            End If

            If Not IsPostBack Then
                check_action.Value = "1"
                add_ddlUserGroup()
                clearscreen()
            End If

            txtUserID.Attributes.Add("onkeydown", "return chkEvent('" & txtUserID.ClientID & "');")
            txtName.Attributes.Add("onkeydown", "return chkEvent('" & txtUserID.ClientID & "');")
        Catch ex As Exception
            dmsg.Visible = True
            lblError.Text = ex.Message
            'ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try

    End Sub

    Sub add_ddlUserGroup()


        Dim dt As New Data.DataTable
        dt = clsTblMaster.getUserGroup()
        ddlUserGroupID.DataSource = dt
        ddlUserGroupID.DataTextField = "UserGroupName"
        ddlUserGroupID.DataValueField = "UserGroupID"
        ddlUserGroupID.DataBind()

        Utility.Utill.insertDefaultDDL("เลือก", "0", ddlUserGroupID)

    End Sub

    'Add ค่า drowdoonlist userclass


    Sub clearscreen()
        dmsg.Visible = False ' div message alert
        lblStatus.Text = "1" 'เอาไว้ตรวจสอบ ว่าดึงข้อมูลจาก gridview สามารถลบได้
        txtUserID.Text = ""
        txtName.Text = ""
        txtUsername.Text = ""
        txtUsername.Attributes.Remove("readonly")
        txtUserID.Attributes("readonly") = "true"
        txtName.Attributes("readonly") = "true"
        ddlUserGroupID.ClearSelection()

        lblCondition.Text = ""
        txtUsername.ReadOnly = False

        ' data row
        dRow.Visible = True
        bindData()
    End Sub

    Sub bindData(Optional ByRef dtData As Data.DataTable = Nothing, Optional ByVal username As String = "")

        Try
            Dim dt As New Data.DataTable
            Dim clsU As New clsUser
            With clsU

                If username <> "" Then
                    dt = .getData(username)
                Else
                    dt = .getData()
                End If

                dtData = dt
                lblRow.Text = dt.Rows.Count
                If dt.Rows.Count > 0 Then
                    dmsg.Visible = False
                    GridView1.DataSource = dt
                    GridView1.DataBind()
                    GridView1.Visible = True

                Else
                    ' dRow.Visible = False


                    'GridView1.Visible = False
                    'dmsg.Visible = True
                    ' lblError.Text = "ชื่อผู้ใช้นี้ในระบบ"
                    'ErrorMessage_error(Me, "", "ไม่พบชื่อผู้ใช้นี้ในระบบ", "", "error")
                End If
            End With
        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            ' ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try

    End Sub
    Sub bindData_Admin(Optional ByRef dtData As Data.DataTable = Nothing, Optional ByVal username As String = "")

        Try
            Dim dt As New Data.DataTable
            Dim clsU As New clsUser
            With clsU

                If username <> "" Then
                    dt = .getDataAdmin(username)
                Else
                    dt = .getDataAdmin()
                End If

                dtData = dt
                lblRow.Text = dt.Rows.Count
                If dt.Rows.Count > 0 Then
                    'dmsg.Visible = False
                    'GridView1.DataSource = dt
                    'GridView1.DataBind()
                    'GridView1.Visible = True

                Else
                    ' dRow.Visible = False


                    'GridView1.Visible = False
                    'dmsg.Visible = True
                    ' lblError.Text = "ชื่อผู้ใช้นี้ในระบบ"
                    'ErrorMessage_error(Me, "", "ไม่พบชื่อผู้ใช้นี้ในระบบ", "", "error")
                End If
            End With
        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            ' ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try

    End Sub
    Public Function getDataAdmin(Optional ByVal uname As String = "",
                                   Optional ByVal uid As String = "") As Data.DataTable

        Dim dt As New Data.DataTable
        Dim sql As String = ""
        sql = " select user_name,user_id,full_name,u.usergroupid, "
        sql &= " UserGroupName, "
        sql &= " REPLACE(user_id, '-', '') user_id11 "
        sql &= " From mas_users u inner join UserGroup g on "
        sql &= " u.usergroupid = g.usergroupid and u.usergroupid = 'A' "
        sql &= " where 1=1 "

        If uname <> "" Then
            sql &= " and user_name Like '%" & uname & "%'"
        End If

        If uid <> "" Then
            sql &= " and User_Id='" & uid & "'"
        End If

        sql &= " Order by User_Name,User_Id"

        dt = clsCommand.SQL_exec(sql)

        Return dt

    End Function
    Sub bindDataAdmin(Optional ByRef dtData As Data.DataTable = Nothing, Optional ByVal username As String = "")

        Try
            Dim dt As New Data.DataTable
            Dim clsU As New clsUser
            With clsU

                If username <> "" Then
                    dt = .getDataAdmin(username)
                Else
                    dt = .getDataAdmin()
                End If

                dtData = dt
                ' lblRow.Text = dt.Rows.Count
                If dt.Rows.Count > 0 Then
                    'dmsg.Visible = False
                    'GridView1.DataSource = dt
                    'GridView1.DataBind()
                    'GridView1.Visible = True

                Else
                    ' dRow.Visible = False


                    'GridView1.Visible = False
                    'dmsg.Visible = True
                    ' lblError.Text = "ชื่อผู้ใช้นี้ในระบบ"
                    'ErrorMessage_error(Me, "", "ไม่พบชื่อผู้ใช้นี้ในระบบ", "", "error")
                End If
            End With
        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            ' ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try

    End Sub
    Protected Sub GridView1_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GridView1.PageIndexChanging
        GridView1.PageIndex = e.NewPageIndex
        bindData()
    End Sub

    'Protected Sub GridView1_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GridView1.RowCommand
    '    Dim log_detail_old As String
    '    Try
    '        If e.CommandName.ToLower = "bedit" Then
    '            check_action.Value = "2"
    '            Dim dt As New Data.DataTable
    '            txtUsername.Text = ""
    '            'bindData(dt, e.CommandArgument)
    '            Dim clsU As New clsUser
    '            dt = clsU.getDataByPrimarykey(e.CommandArgument)
    '            If dt.Rows.Count > 0 Then
    '                clearscreen()

    '                txtUsername.Attributes("reaonly") = "true"

    '                lblStatus.Text = "1" 'เอาไว้ตรวจสอบ ว่าดึงข้อมูลจาก gridview สามารถลบได้
    '                txtUsername.Text = clsCommand.SQL_result(dt, "user_name", 0)

    '                If Not IsDBNull(clsCommand.SQL_result(dt, "user_id", 0)) Then
    '                    txtUserID.Text = Utility.Utill.FormatID(clsCommand.SQL_result(dt, "user_id", 0))
    '                End If

    '                txtName.Text = clsCommand.SQL_result(dt, "full_name", 0)

    '                If Not IsDBNull(dt.Rows(0)("UserGroupID")) Then
    '                    ddlUserGroupID.SelectedValue = clsCommand.SQL_result(dt, "UserGroupID", 0)

    '                End If


    '                If Not IsDBNull(dt.Rows(0)("UserGroupID")) Then
    '                    log_detail_old = "สิทธิ์ :" + clsCommand.SQL_result(dt, "UserGroupID", 0)

    '                Else
    '                    log_detail_old = "สิทธิ์ : -"

    '                End If

    '                log_detail_old += "รหัสส่วนบุคคล :" + clsCommand.SQL_result(dt, "user_name", 0)

    '                If Not IsDBNull(clsCommand.SQL_result(dt, "user_id", 0)) Then
    '                    log_detail_old += "รหัสพนักงาน :" + clsCommand.SQL_result(dt, "user_id", 0)
    '                Else
    '                    log_detail_old += "รหัสพนักงาน : -"

    '                End If

    '                If Not IsDBNull(dt.Rows(0)("UserGroupID")) Then
    '                    log_detail_old += "ชื่อ - นามสกุล :" + clsCommand.SQL_result(dt, "full_name", 0)
    '                Else
    '                    log_detail_old += "ชื่อ - นามสกุล : -"

    '                End If
    '                before_update.Value = log_detail_old
    '                txtUsername.Attributes("readonly") = "true"
    '                txtUserID.Attributes("readonly") = "true"
    '                txtName.Attributes("readonly") = "true"
    '            End If
    '        ElseIf e.CommandName.ToLower = "bdel" Then
    '            check_action.Value = "3"
    '            If e.CommandArgument.ToLower = oUser.LoginName.ToLower Then
    '                ' ห้ามลบตัวเอง
    '                clearscreen()
    '                'lblError.Text = "ผู้ใช้งานไม่สามารถลบรหัสตนเองได้"
    '                'dmsg.Visible = True
    '                ErrorMessage_error(Me, "", "ผู้ใช้งานไม่สามารถลบรหัสตนเองได้", "", "error")
    '                Exit Sub
    '            End If

    '            Dim dt As New Data.DataTable
    '            txtUsername.Text = ""
    '            'bindData(dt, e.CommandArgument)
    '            Dim clsU As New clsUser
    '            dt = clsU.getDataByPrimarykey(e.CommandArgument)
    '            If dt.Rows.Count > 0 Then


    '                username = clsCommand.SQL_result(dt, "user_name", 0)
    '                If Not IsDBNull(clsCommand.SQL_result(dt, "user_id", 0)) Then
    '                    userid = Utility.Utill.FormatID(clsCommand.SQL_result(dt, "user_id", 0))
    '                End If

    '                name = clsCommand.SQL_result(dt, "full_name", 0)

    '                role = clsCommand.SQL_result(dt, "UserGroupID", 0)
    '            End If

    '            Dim loginfo As New clsLog
    '            loginfo = getLog()
    '            loginfo.Log_New = getCurrent()
    '            loginfo.Log_Action = "Delete"

    '            With clsU
    '                Dim msg As String = ""
    '                msg = .delData(oUser, e.CommandArgument.ToString)
    '                clearscreen()
    '                If msg = "" Then
    '                    lblError.Text = "ลบข้อมูลชื่อผู้ใช้เรียบร้อยแล้ว"
    '                    dmsg.Visible = True
    '                    check_action.Value = "1"
    '                    loginfo.insertData()
    '                    username = ""
    '                    userid = ""
    '                    name = ""
    '                    role = ""
    '                Else
    '                    lblError.Text = msg
    '                    dmsg.Visible = True
    '                End If
    '            End With
    '        End If




    '    Catch ex As Exception
    '        lblError.Text = ex.Message.ToString
    '        dmsg.Visible = True
    '    End Try
    'End Sub

    Sub searchAD()
        ' ตรวจสอบ AD
        Try
            Dim clsAD As New ActiveDirectoryCTL
            With clsAD
                .S_Address = ConfigurationSettings.AppSettings("AD_SERVER")
                .S_Domain = ConfigurationSettings.AppSettings("AD_DOMAIN")
                .S_Port = ConfigurationSettings.AppSettings("AD_PORT")
            End With

            Dim newEmp As New Employee
            'Dim cost_center_array_M() As String = cost_center_M.Split(",")
            'Dim cost_center_array_C() As String = cost_center_C.Split(",")


            If clsAD.IsExistInAD(oUser, txtUsername.Text, newEmp) Then ' Connect AD

                Dim dt As New Data.DataTable
                Dim param As SqlParameter() = New SqlParameter(1) {}

                Dim strsql As [String] = "select  " &
                                    "ISNULL(RoleCode,'') RoleCode,  " &
                                    "ISNULL(RoleName,'') RoleName,  " &
                                    "ISNULL(CostCenter,'') CostCenter  " &
                                    "from THOR_RoleUser where  CostCenter=@CostCenter and RoleCode <> 'A' "

                param(0) = New SqlParameter("@CostCenter", newEmp.COSTCENTER)
                dt = Utility.DatabaseConn.getData(strsql, param)

                'If cost_center_array_M.Contains(newEmp.COSTCENTER) = False And cost_center_array_C.Contains(newEmp.COSTCENTER) = False Then
                '    ErrorMessage_error(Me, "", "Costcenter ของ User ที่ท่านระบุไม่สามารถใช้งานระบบได้", "", "error")
                '    Exit Sub
                'End If

                If dt.Rows.Count <= 0 Then
                    ErrorMessage_error(Me, "", "Costcenter ของ User ที่ท่านระบุไม่สามารถใช้งานระบบได้", "", "error")
                    Exit Sub
                End If

                ddlUserGroupID.SelectedValue = dt.Rows(0)("RoleCode").ToString

                'If cost_center_array_M.Contains(newEmp.COSTCENTER) Then
                '    ddlUserGroupID.SelectedValue = "M"

                'End If

                'If cost_center_array_C.Contains(newEmp.COSTCENTER) Then
                '    ddlUserGroupID.SelectedValue = "C"

                'End If

                txtUsername.ReadOnly = True
                dmsg.Visible = False
                txtUsername.Text = newEmp.LoginName
                txtUserID.Text = Utility.Utill.FormatID(newEmp.ID)
                txtName.Text = newEmp.FullNameTH
                bindData()

            Else

                'lblError.Text = "ไม่พบชื่อผู้ใช้นี้"
                'dmsg.Visible = True
                ErrorMessage_error(Me, "", "ไม่พบชื่อผู้ใช้นี้", "", "error")
                txtUserID.Text = ""
                txtName.Text = ""
                ddlUserGroupID.SelectedValue = "0"
            End If
        Catch ex As Exception
            lblError.Text = ex.Message.ToString
            dmsg.Visible = True
            'ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try

    End Sub

    Sub showCondition()
        lblCondition.Text = "เงือนไขการค้นหา ชื่อผู้ใช้ : " & txtUsername.Text.Trim

    End Sub

    Protected Sub imgBSearch_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles imgBSearch.Click
        txtUserID.Text = ""
        txtName.Text = ""
        ddlUserGroupID.ClearSelection()
        ' ตรวจสอบข้อมูลในฐานข้อมูล EFRMtbl_User ก่อน ถ้ามีให้แสดงข้อมูล
        ' ถ้าไม่มีให้ดึงข้อมูลจาก AD มาแสดง 
        ' แต่ถ้าไม่มีข้อมูลทั้งคู่ให้ แสดง msg 
        Dim dt As New Data.DataTable
        Dim username As String = ""

        If txtUsername.Text <> "" Then
            username = txtUsername.Text
        Else
            username = ""
        End If

        showCondition()
        If txtUsername.Text <> "" Then
            GridView1.PageIndex = 0
            bindData(dt, username)
            If dt.Rows.Count = 0 Then

                searchAD()

            End If

        Else
            lblCondition.Text = ""
            'lblError.Text = "กรุณาระบุข้อมูล"
            'dmsg.Visible = True
            ErrorMessage_error(Me, "", "กรุณาระบุข้อมูล", "", "error")
        End If
    End Sub

    Function checkForSave() As String
        Dim msg As String = ""
        If txtUsername.Text = "" Then
            msg += " รหัสส่วนบุคคล, "
        End If

        If txtUserID.Text = "" Then
            msg += " รหัสพนักงาน, "
        End If

        If txtName.Text = "" Then
            msg += " ชื่อ-สกุล, "
        End If

        If ddlUserGroupID.SelectedValue = "0" Then
            msg += " ระดับการทำงาน "
        End If

        If msg <> "" Then
            'lblError.Text = "กรุณาระบุข้อมูล" & msg
            'dmsg.Visible = True
            ErrorMessage_error(Me, "", "กรุณาระบุข้อมูล" & msg, "", "error")
        End If

        Return msg
    End Function

    Private Function check_dup_user() As String
        Dim rt As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        Dim strsql As [String]

        strsql = "select " &
                              "u.UserGroupName as UserGroupName " &
                              "from mas_users m " &
                              "left join UserGroup u " &
                              "on u.UserGroupID = m.usergroupid " &
                              "where upper(m.user_name) = @user_name "



        param(0) = New SqlParameter("@user_name", txtUsername.Text.ToUpper)

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            rt = dt.Rows(0)("UserGroupName").ToString

        Else
            rt = ""

        End If
        Return rt
    End Function
    Private Function check_dup_user_edit() As String
        Dim rt As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        Dim strsql As [String]

        strsql = "select " &
                              "u.UserGroupName as UserGroupName " &
                              "from mas_users m " &
                              "left join UserGroup u " &
                              "on u.UserGroupID = m.usergroupid " &
                              "where upper(m.user_name) = @user_name and "



        param(0) = New SqlParameter("@user_name", txtUsername.Text.ToUpper)

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            rt = dt.Rows(0)("UserGroupName").ToString

        Else
            rt = ""

        End If
        Return rt
    End Function
    Protected Sub btnAdd_Click(sender As Object, e As System.EventArgs) Handles btnAdd.Click

        ' Try
        If checkForSave() <> "" Then
            Exit Sub
        End If
        If check_action.Value = "1" Then
            If check_dup_user() <> "" Then
                'ErrorMessage_error(Me, "", "รหัสส่วนบุคคล " + txtUsername.Text.ToUpper + " นี้มีในระบบแล้ว สิทธิ์การทำงาน คือ : " + check_dup_user(), "", "error")
                'Exit Sub
            End If
            ' ElseIf check_action.Value = "2" Then

        End If



        lblError.Text = ""
        dmsg.Visible = False

        Dim tbluser As New Hashtable
        tbluser.Add("user_name", txtUsername.Text)
        tbluser.Add("user_id", txtUserID.Text)
        tbluser.Add("full_name", txtName.Text)
        tbluser.Add("UserGroupID", ddlUserGroupID.SelectedValue)
        tbluser.Add("UserGroupID_TH", ddlUserGroupID.SelectedItem.ToString)

        Dim arrp As New ArrayList

        Dim clsU As New clsUser
        Dim username As String = ""

        If txtUsername.Text <> "" Then
            username = txtUsername.Text
        Else
            username = ""
        End If

        With clsU
            Dim msg As String = ""
            Dim dt As New Data.DataTable
            Dim dt_admin As New Data.DataTable
            bindData(dt, username)
            bindData_Admin(dt_admin, username)
            If dt.Rows.Count = 0 And dt_admin.Rows.Count = 0 Then
                msg = .insertData(tbluser, oUser, arrp)


            Else
                msg = .updateData(tbluser, oUser, arrp)


            End If


            If msg = "" Then
                clearscreen()
                Dim url As String = "../ucma/manageuser.aspx"
                ErrorMessage(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว", "", "success", url)

            Else

                ErrorMessage_error(Me, "", msg, "", "error")
            End If

        End With




        ' Catch ex As Exception

        'ErrorMessage_error(Me, "", ex.Message, "", "error")
        ' End Try

    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As System.EventArgs) Handles btnCancel.Click
        GridView1.PageIndex = 0
        clearscreen()

    End Sub



    Public Function getLog() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = HttpContext.Current.Session("loginname")
            .Log_UserRole = HttpContext.Current.Session("UserRole")
            .Log_CostCenter = HttpContext.Current.Session("costcenter")
            .Log_LogAction = ""
            .Log_LogTable = "mas_users"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)



        End With
        Return loginfo
    End Function
    Private Function getCurrent() As String
        Dim txt_log As [String] = ""
        Dim btn As String

        If check_action.Value = "1" Then
            btn = "บันทึก"
            username = txtUsername.Text
            userid = txtUserID.Text
            name = txtName.Text
            role = ddlUserGroupID.SelectedItem.ToString
        ElseIf check_action.Value = "2" Then
            btn = "แก้ไข"

        End If

        txt_log = btn + "สิทธิ์ " + role + " รหัสส่วนบุคคล : " + username
        txt_log += "รหัสพนักงาน : " + userid
        txt_log += "ชื่อ - นามสกุล : " + name


        Return txt_log
    End Function
    Protected Sub edit_user(ByVal sender As Object, ByVal e As EventArgs)

        Dim log_detail_old As String

        hd_user.Value = CType(sender, ImageButton).CommandArgument



        check_action.Value = "2"
        Dim dt As New Data.DataTable
        txtUsername.Text = ""
        Dim clsU As New clsUser
        dt = clsU.getDataByPrimarykey(hd_user.Value)
        If dt.Rows.Count > 0 Then
            clearscreen()

            txtUsername.Attributes("readonly") = "true"

            lblStatus.Text = "1" 'เอาไว้ตรวจสอบ ว่าดึงข้อมูลจาก gridview สามารถลบได้
            txtUsername.Text = clsCommand.SQL_result(dt, "user_name", 0)

            If Not IsDBNull(clsCommand.SQL_result(dt, "user_id", 0)) Then
                txtUserID.Text = Utility.Utill.FormatID(clsCommand.SQL_result(dt, "user_id", 0))
            End If

            txtName.Text = clsCommand.SQL_result(dt, "full_name", 0)

            If Not IsDBNull(dt.Rows(0)("UserGroupID")) Then
                ddlUserGroupID.SelectedValue = clsCommand.SQL_result(dt, "UserGroupID", 0)

            End If


            If Not IsDBNull(dt.Rows(0)("UserGroupID")) Then
                log_detail_old = "สิทธิ์ :" + clsCommand.SQL_result(dt, "UserGroupID", 0)

            Else
                log_detail_old = "สิทธิ์ : -"

            End If

            log_detail_old += "รหัสส่วนบุคคล :" + clsCommand.SQL_result(dt, "user_name", 0)

            If Not IsDBNull(clsCommand.SQL_result(dt, "user_id", 0)) Then
                log_detail_old += "รหัสพนักงาน :" + clsCommand.SQL_result(dt, "user_id", 0)
            Else
                log_detail_old += "รหัสพนักงาน : -"

            End If

            If Not IsDBNull(dt.Rows(0)("UserGroupID")) Then
                log_detail_old += "ชื่อ - นามสกุล :" + clsCommand.SQL_result(dt, "full_name", 0)
            Else
                log_detail_old += "ชื่อ - นามสกุล : -"

            End If
            before_update.Value = log_detail_old
            txtUsername.Attributes("readonly") = "true"
            txtUserID.Attributes("readonly") = "true"
            txtName.Attributes("readonly") = "true"
        End If




    End Sub
    <WebMethod()>
    Public Shared Function deleteuser1(id As String) As String
        Dim user_name1 As String = getuser_name(id)

        Dim username, userid, name, role As String
        Dim ouser As New Employee
        ouser = HttpContext.Current.Session("USER")

        If user_name1.ToLower = ouser.LoginName.ToLower Then
            ' ห้ามลบตัวเอง
            Return "del_self"
        Else
            Dim dt As New Data.DataTable

            Dim clsU As New clsUser
            dt = clsU.getDataByPrimarykey(user_name1)
            If dt.Rows.Count > 0 Then


                username = clsCommand.SQL_result(dt, "user_name", 0)
                If Not IsDBNull(clsCommand.SQL_result(dt, "user_id", 0)) Then
                    userid = Utility.Utill.FormatID(clsCommand.SQL_result(dt, "user_id", 0))
                End If

                name = clsCommand.SQL_result(dt, "full_name", 0)

                role = clsCommand.SQL_result(dt, "UserGroupID", 0)
            End If

            Dim loginfo As New clsLog
            loginfo = getLog_del()
            loginfo.Log_LogCondition = getCurrent_del(user_name1)
            loginfo.Log_LogAction = "Delete"

            With clsU
                Dim msg As String = ""
                msg = .delData(ouser, user_name1, "user")

                If msg = "" Then

                    loginfo.insertData()
                    username = ""
                    userid = ""
                    name = ""
                    role = ""
                    Return "success"
                Else
                    'lblError.Text = msg
                    'dmsg.Visible = True
                    Return msg
                End If
            End With
        End If




    End Function
    Public Shared Function getLog_del() As clsLog
        Dim ouser As New Employee
        ouser = HttpContext.Current.Session("USER")
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = HttpContext.Current.Session("loginname")
            .Log_UserRole = HttpContext.Current.Session("UserRole")
            .Log_CostCenter = HttpContext.Current.Session("costcenter")
            .Log_LogAction = "Delete"
            .Log_LogTable = "mas_users"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลผู้ใช้งานระบบ"

        End With
        Return loginfo
    End Function
    Public Shared Function getCurrent_del(id As String) As String

        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}


        Dim strsql As [String] = "select " &
                                "ISNULL(a.[user_name],'') user_name, " &
                                "ISNULL(a.[user_id],'') user_id, " &
                                "ISNULL(a.full_name,'') full_name, " &
                                "ISNULL(a.usergroupid,'') usergroupid, " &
                                "ISNULL(b.UserGroupName,'') UserGroupName " &
                                "from mas_users a " &
                                "left join UserGroup b " &
                                "on a.usergroupid = b.UserGroupID where 1=1"

        strsql += " and user_name = @user_name "


        param(0) = New SqlParameter("@user_name", id)




        dt = Utility.DatabaseConn.getData(strsql, param)



        Dim txt_log As [String] = ""

        If dt.Rows(0)("usergroupid").ToString = "A|C" Then
            txt_log = "ลบสิทธิ์ผู้บันทึกข้อมูลหลัก รหัสส่วนบุคคล : " + dt.Rows(0)("user_name").ToString
        Else
            txt_log = "ลบสิทธิ์ " + dt.Rows(0)("UserGroupName").ToString + " รหัสส่วนบุคคล : " + dt.Rows(0)("user_name").ToString

        End If

        txt_log += "รหัสพนักงาน : " + dt.Rows(0)("user_id").ToString
        txt_log += "ชื่อ - นามสกุล : " + dt.Rows(0)("full_name").ToString


        Return txt_log
    End Function

    Public Shared Function getuser_name(id As String) As String

        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}


        Dim strsql As [String] = "select " &
                                "ISNULL(a.[user_name],'') user_name " &
                                "from mas_users a where 1=1 "

        strsql += " and replace([user_id],'-','') = @user_id "


        param(0) = New SqlParameter("@user_id", id)




        dt = Utility.DatabaseConn.getData(strsql, param)



        Return dt.Rows(0)("user_name").ToString
    End Function


End Class
