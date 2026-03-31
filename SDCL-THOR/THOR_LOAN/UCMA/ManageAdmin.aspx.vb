
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Services

Partial Class UCMA_ManageUser
    Inherits System.Web.UI.Page


    Dim oUser As New Employee
    Dim username, userid, name As String
    Dim cost_center_A As String = ConfigurationSettings.AppSettings("cost_center_A")
    Dim cost_center_M As String = ConfigurationSettings.AppSettings("cost_center_M")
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



    'Add ค่า drowdoonlist userclass


    Sub clearscreen()
        dmsg.Visible = False ' div message alert
        lblStatus.Text = "" 'เอาไว้ตรวจสอบ ว่าดึงข้อมูลจาก gridview สามารถลบได้
        txtUserID.Text = ""
        txtName.Text = ""
        txtUsername.Text = ""
        txtUsername.Attributes.Remove("readonly")
        txtUserID.Attributes("readonly") = "true"
        txtName.Attributes("readonly") = "true"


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
                    dt = .getDataAdmin(username)
                Else
                    dt = .getDataAdmin()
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
                    'lblError.Text = "ชื่อผู้ใช้นี้ในระบบ"
                End If
            End With
        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            'ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try

    End Sub
    Sub bindData_no_admin(Optional ByRef dtData As Data.DataTable = Nothing, Optional ByVal username As String = "")

        Try
            Dim dt As New Data.DataTable
            Dim clsU As New clsUser
            With clsU

                If username <> "" Then
                    dt = .getDataNoAdmin(username)
                Else
                    dt = .getDataNoAdmin()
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
                    'lblError.Text = "ชื่อผู้ใช้นี้ในระบบ"
                End If
            End With
        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            'ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try

    End Sub
    Protected Sub GridView1_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GridView1.PageIndexChanging
        GridView1.PageIndex = e.NewPageIndex
        bindData()
    End Sub
    Protected Sub edit_admin(ByVal sender As Object, ByVal e As EventArgs)
        check_action.Value = "2"
        Dim log_detail_old As String
        Dim dt As New Data.DataTable
        hd_admin.Value = CType(sender, ImageButton).CommandArgument
        txtUsername.Text = ""
        'bindData(dt, e.CommandArgument)
        Dim clsU As New clsUser
        dt = clsU.getDataByPrimarykey(hd_admin.Value)
        If dt.Rows.Count > 0 Then
            clearscreen()

            txtUsername.Attributes("reaonly") = "true"

            lblStatus.Text = "1" 'เอาไว้ตรวจสอบ ว่าดึงข้อมูลจาก gridview สามารถลบได้
            txtUsername.Text = clsCommand.SQL_result(dt, "user_name", 0)
            If Not IsDBNull(clsCommand.SQL_result(dt, "user_id", 0)) Then
                txtUserID.Text = Utility.Utill.FormatID(clsCommand.SQL_result(dt, "user_id", 0))
            End If

            txtName.Text = clsCommand.SQL_result(dt, "full_name", 0)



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
            beforeupdate.Value = log_detail_old

            txtUsername.Attributes("readonly") = "true"
            txtUserID.Attributes("readonly") = "true"
            txtName.Attributes("readonly") = "true"
        End If




    End Sub


    Sub searchAD()
        ' ตรวจสอบ AD
        Try
            Dim clsAD As New ActiveDirectoryCTL
            With clsAD
                .S_Address = ConfigurationSettings.AppSettings("AD_SERVER")
                .S_Domain = ConfigurationSettings.AppSettings("AD_DOMAIN")
                .S_Port = ConfigurationSettings.AppSettings("AD_PORT")
            End With
            'Dim cost_center_a_array() As String = cost_center_A.Split(",")
            'Dim cost_center_M_array() As String = cost_center_M.Split(",")
            Dim newEmp As New Employee
            If clsAD.IsExistInAD(oUser, txtUsername.Text, newEmp) Then ' Connect AD


                Dim dt As New Data.DataTable
                Dim param As SqlParameter() = New SqlParameter(1) {}

                Dim strsql As [String] = "select  " &
                                    "ISNULL(RoleCode,'') RoleCode,  " &
                                    "ISNULL(RoleName,'') RoleName,  " &
                                    "ISNULL(CostCenter,'') CostCenter  " &
                                    "from THOR_RoleUser where  CostCenter=@CostCenter "

                param(0) = New SqlParameter("@CostCenter", newEmp.COSTCENTER)
                dt = Utility.DatabaseConn.getData(strsql, param)

                'If cost_center_a_array.Contains(newEmp.COSTCENTER) = False And cost_center_M_array.Contains(newEmp.COSTCENTER) = True Then
                '    ErrorMessage_error(Me, "", "Costcenter ของ User ที่ท่านระบุไม่สามารถเป็นสิทธิ์ผู้ดูแลระบบได้", "", "error")
                '    Exit Sub
                'ElseIf cost_center_a_array.Contains(newEmp.COSTCENTER) = False And cost_center_M_array.Contains(newEmp.COSTCENTER) = False Then
                '    ErrorMessage_error(Me, "", "Costcenter ของ User ที่ท่านระบุไม่สามารถใช้งานระบบได้", "", "error")
                '    Exit Sub
                'End If

                If dt.Rows.Count <= 0 Then
                    ErrorMessage_error(Me, "", "Costcenter ของ User ที่ท่านระบุไม่สามารถใช้งานระบบได้", "", "error")
                    Exit Sub
                Else
                    Dim dt_row As DataRow() = Nothing
                    dt_row = dt.Select("RoleCode='A'")

                    If dt_row.Count <= 0 Then
                        ErrorMessage_error(Me, "", "Costcenter ของ User ที่ท่านระบุไม่สามารถเป็นสิทธิ์ผู้ดูแลระบบได้", "", "error")
                        Exit Sub
                    End If
                End If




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

    Protected Sub btnAdd_Click(sender As Object, e As System.EventArgs) Handles btnAdd.Click
        Dim loginfo As New clsLog
        loginfo = getLog()
        loginfo.Log_LogCondition = getCurrent()
        loginfo.Log_LogAction = "Insert"
        Try
            If checkForSave() = "" Then
                If lblStatus.Text <> "1" Then

                    'If check_dup_user() <> "" Then
                    'lblError.Text = "รหัสส่วนบุคคล " + txtUsername.Text.ToUpper + " นี้มีในระบบแล้ว สิทธิ์การทำงาน คือ : " + check_dup_user()
                    'dmsg.Visible = True
                    'ErrorMessage_error(Me, "", "รหัสส่วนบุคคล " + txtUsername.Text.ToUpper + " นี้มีในระบบแล้ว สิทธิ์การทำงาน คือ : " + check_dup_user(), "", "error")
                    'Exit Sub

                    'If get_usergroupid() <> "" Then

                    'Else

                    'End If

                    'End If
                End If

                lblError.Text = ""
                dmsg.Visible = False

                Dim tbluser As New Hashtable
                tbluser.Add("user_name", txtUsername.Text)
                tbluser.Add("user_id", txtUserID.Text)
                tbluser.Add("full_name", txtName.Text)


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
                    Dim dt_no_admin As New Data.DataTable
                    bindData(dt, username)
                    bindData_no_admin(dt_no_admin, username)
                    If dt.Rows.Count = 0 And dt_no_admin.Rows.Count = 0 Then

                        msg = .insertDataAdmin(tbluser, oUser, arrp)

                    Else

                        msg = .updateDataAdmin(tbluser, oUser, arrp)
                    End If

                    clearscreen()
                    If msg = "" Then
                        clearscreen()

                        Dim url As String = "../ucma/manageadmin.aspx"
                        ErrorMessage(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว", "", "success", url)

                    Else

                        ErrorMessage_error(Me, "", msg, "", "error")
                    End If

                End With


            End If
        Catch ex As Exception
            lblError.Text = ex.Message.ToString
            dmsg.Visible = True
            'ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try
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
            .Log_LogAction = "Delete"
            .Log_LogTable = ""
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
        Else
            btn = "ลบ"

        End If

        txt_log = btn + "สิทธิ์ผู้ดูแลระบบ รหัสส่วนบุคคล : " + username
        txt_log += "รหัสพนักงาน : " + userid
        txt_log += "ชื่อ - นามสกุล : " + name


        Return txt_log
    End Function
    <WebMethod()>
    Public Shared Function deleteadmin(id As String) As String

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


            End If

            Dim loginfo As New clsLog
            loginfo = getLog_del()
            loginfo.Log_LogCondition = getCurrent_del(user_name1)
            loginfo.Log_LogAction = "Delete"

            With clsU
                Dim msg As String = ""

                msg = .delData(ouser, user_name1, "admin")



                If msg = "" Then

                    loginfo.insertData()
                    username = ""
                    userid = ""
                    name = ""
                    Return "success"
                Else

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
            .Log_Menu = "จัดการข้อมูลผู้ดูแลระบบ"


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
                                "ISNULL(b.UserGroupName,'') UserGroupName " &
                                "from mas_users a " &
                                "left join UserGroup b " &
                                "on a.usergroupid = b.UserGroupID where 1=1"

        strsql += " and user_name = @user_name "


        param(0) = New SqlParameter("@user_name", id)




        dt = Utility.DatabaseConn.getData(strsql, param)



        Dim txt_log As [String] = ""


        txt_log = "ลบสิทธิ์ผู้ดูแลระบบรหัสส่วนบุคคล : " + dt.Rows(0)("user_name").ToString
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
