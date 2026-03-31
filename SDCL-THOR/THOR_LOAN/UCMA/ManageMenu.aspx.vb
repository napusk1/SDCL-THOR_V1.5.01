
Partial Class UCMA_ManageMenu
    Inherits System.Web.UI.Page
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

#Region "parameter"
    Dim oUser As New Employee

#End Region

#Region "Page Load"
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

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
            hd_btn.Value = "0"
            clearscreen()
            loadGroup()
            bindData()

        End If
    End Sub
    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub
    Public Sub ErrorMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,}).then(function() {window.location = '" + url + "';});", True)

    End Sub

    Sub clearscreen()
        dmsg.Visible = False ' div message alert
        ddlUserG.ClearSelection()
        ddlUserG.Enabled = True
        beforeUpdate.Value = ""
        dRow.Visible = True

    End Sub

    Sub loadGroup()
        Dim sql As String = ""
        Dim dt As New Data.DataTable
        sql = " SELECT UserGroupName , UserGroupID from UserGroup where UserGroupID!='A|C' order by sortid"
        dt = clsCommand.SQL_exec(sql)

        ddlUserG.DataSource = dt
        ddlUserG.DataTextField = "UserGroupName"
        ddlUserG.DataValueField = "UserGroupID"
        ddlUserG.DataBind()

        Utility.Utill.insertDefaultDDL("เลือก", "0", ddlUserG)
        Dim cnt As Integer = 0
        cnt = dt.Rows.Count

    End Sub

    Sub bindData()
        Try
            Dim dt As New Data.DataTable

            dt = clsTblMaster.getMenu()

            If dt.Rows.Count > 0 Then
                dmsg.Visible = False
                lblRow.Text = dt.Rows.Count
            End If

            GridView1.DataSource = dt
            GridView1.DataBind()


            Dim user_group As String = ""

            If ddlUserG.SelectedValue <> "0" Then
                user_group = ddlUserG.SelectedValue
            End If

            If user_group <> "" Then
                Dim dtM As New Data.DataTable
                dtM = clsTblMaster.getMenu_and_Group(user_group, "", "")


                For j As Int16 = 0 To dtM.Rows.Count - 1
                    For Each row As GridViewRow In GridView1.Rows
                        If row.RowType = DataControlRowType.DataRow Then

                            Dim chkRow As CheckBox = TryCast(row.Cells(0).FindControl("chkSelect"), CheckBox)
                            Dim lblmenu_code As Label = TryCast(row.Cells(0).FindControl("lblmenu_code"), Label)

                            If lblmenu_code.Text = dtM.Rows(j)("menu_code") Then
                                chkRow.Checked = dtM.Rows(j)("menu_status")
                            End If

                        End If
                    Next

                Next


            End If


        Catch ex As Exception
            'lblError.Text = ex.Message.ToString
            'dmsg.Visible = True
            ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try
    End Sub

#End Region

#Region "button Event"

    Protected Sub imgBSearch_Click(sender As Object, e As ImageClickEventArgs) Handles imgBSearch.Click
        If ddlUserG.SelectedValue.ToString = "0" Then
            ErrorMessage_error(Me, "", "กรุณาตรวจสอบกลุ่มผู้ใช้งาน", "", "error")
        Else
            'hd_btn.Value = "1"
            bindData()
        End If

    End Sub

    Function checkForSave() As String
        Dim msg As String = ""

        Try
            If ddlUserG.SelectedValue = "0" Then
                msg += " กลุ่มผู้ใช้งาน"
            End If

            If GridView1.Rows.Count = 0 Then
                msg += " ไม่พบเมนูที่ต้องการบันทึก "
            End If

            If msg <> "" Then
                'lblError.Text = "กรุณาตรวจสอบ " & msg
                'dmsg.Visible = True
                ErrorMessage_error(Me, "", "กรุณาตรวจสอบ " & msg, "", "error")
            End If


        Catch ex As Exception
            'lblError.Text = ex.Message.ToString
            'dmsg.Visible = True
            ErrorMessage_error(Me, "", ex.Message.ToString, "", "error")
        End Try

        Return msg
    End Function

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        'If hd_btn.Value = "0" Then
        '    ErrorMessage_error(Me, "", "กรุณากดปุ่ม Icon ค้นหา ก่อนกดปุ่มบันทึก", "", "error")
        '    Exit Sub
        'End If
        Dim loginfo As New clsLog
        loginfo = getLog()
        loginfo.Log_LogCondition = getCurrent()
        loginfo.Log_LogAction = "Insert"
        Try
            Dim rs As String = ""
            If checkForSave() = "" Then


                rs = clsTblMaster.insertMenuGroup(ddlUserG.SelectedValue, GridView1, "")

                If rs = "" Then
                    clearscreen()
                    bindData()
                    loginfo.insertData()
                    'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว"
                    'dmsg.Visible = True
                    Dim url As String = "../ucma/ManageMenu.aspx"
                    ErrorMessage(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว", "", "success", url)
                    hd_btn.Value = "0"
                Else
                    'lblError.Text = rs.ToString
                    'dmsg.Visible = True
                    ErrorMessage_error(Me, "", rs.ToString, "", "error")
                End If
            End If

        Catch ex As Exception
            'lblError.Text = ex.Message.ToString
            'dmsg.Visible = True
            loginfo.insertData()
            ErrorMessage_error(Me, "", ex.Message.ToString, "", "error")
        End Try
    End Sub
    Private Function getCurrent() As String

        Dim txt_log As [String] = ""

        txt_log = " บันทึกให้สิทธิ์ : " + ddlUserG.SelectedItem.ToString
        txt_log += " สามารถใช้งานหน้าจอได้ ดังนี้ "

        For i As Integer = 0 To GridView1.Rows.Count - 1
            Dim chkSelect As CheckBox = GridView1.Rows(i).FindControl("chkSelect")
            Dim hd_menu_name As HiddenField = GridView1.Rows(i).FindControl("hd_menu_name")

            If Not IsNothing(chkSelect) Then

                If chkSelect.Checked Then

                    txt_log += hd_menu_name.Value + ","


                End If

            End If

        Next






        Return txt_log
    End Function
    Public Function getLog() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = HttpContext.Current.Session("loginname")
            .Log_UserRole = HttpContext.Current.Session("UserRole")
            .Log_CostCenter = HttpContext.Current.Session("costcenter")
            .Log_LogAction = "Insert"
            .Log_LogTable = "mas_menu_usergroup"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลเมนู"

        End With
        Return loginfo
    End Function

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        clearscreen()
        bindData()
    End Sub

#End Region


    Protected Sub ddlUserG_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlUserG.SelectedIndexChanged
        'hd_btn.Value = "0"
        bindData()
    End Sub
End Class
