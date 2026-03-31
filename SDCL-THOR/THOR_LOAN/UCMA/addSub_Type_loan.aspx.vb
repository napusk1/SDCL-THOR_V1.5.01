
Imports System.Data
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


    Private Sub initDDL_type()
        Dim sqlstr As String = ""
        Dim dt As DataTable = Nothing

        sqlstr = "select isnull(TypeCode,'') TypeCode, isnull(TypeName,'') TypeName from THOR_ProductType order by TypeName"
        dt = clsCommand.SQL_exec(sqlstr)
        ddl_type.Items.Clear()
        '*** Default Value ***'
        'ddl_year.Items.Add(New ListItem("=====แสดงทั้งหมด=====", ""))
        For Each datar In dt.Rows
            ddl_type.Items.Add(New ListItem(datar.Item("TypeCode").ToString() + "==>" + datar.Item("TypeName").ToString(), datar.Item("TypeCode").ToString()))
        Next
    End Sub
    Private Sub cls_save()
        btnDel.Attributes.Add("disabled", "disabled")
        hdstatus_btnsave.Value = "save"
        txt_desc.Text = ""
        txt_sub_type.Text = ""
        hdrow_id.Value = ""
        hdmarket_edit.Value = ""
    End Sub
    Private Sub cls_edit()
        btnDel.Attributes.Add("disabled", "disabled")
        hdstatus_btnsave.Value = "edit"
        data_sub_type_for_edit()
    End Sub
    Private Sub data_sub_type_for_edit()

        Dim strsql As [String] = "select  " &
                                "isnull(TypeCode,'') TypeCode, " &
                                "isnull(SubTypeCode,'') SubTypeCode, " &
                                "ISNULL(SubTypeName,'') SubTypeName  " &
                                "from THOR_ProductSubType  " &
                                "where SubTypeCode = @SubTypeCode "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@SubTypeCode", hdrow_id.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)

        Try

            ddl_type.SelectedValue = dt.Rows(0)("TypeCode").ToString
            hdddl_type.Value = dt.Rows(0)("TypeCode").ToString
            txt_sub_type.Text = dt.Rows(0)("SubTypeCode").ToString
            hdmarket_edit.Value = dt.Rows(0)("SubTypeCode").ToString
            txt_desc.Text = dt.Rows(0)("SubTypeName").ToString


        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            'ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try

    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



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
            initDDL_type()

            If Request.QueryString("m") = "e" Then
                hdrow_id.Value = Session("row_id_sub_type_loan")
                txt_sub_type.ReadOnly = True
                ddl_type.Enabled = False
                data_sub_type_for_edit()
                hdstatus_btnsave.Value = "edit"
                beforeUpdate.Value = getOld_log()
            Else


                hdrow_id.Value = ""
                cls_save()
                hdstatus_btnsave.Value = "save"
            End If



        End If





    End Sub
    Protected Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        btnsave()
    End Sub
    Private Function checkBeforeSave() As String
        Dim r As String = ""

        If ddl_type.SelectedValue.ToString = "" Then
            r = "กรุณาเลือก Type"
        ElseIf txt_sub_type.Text.ToString.Trim = "" Then
            r = "กรุณากรอก Sub Type Code"
        ElseIf txt_desc.Text.ToString.Trim = "" Then
            r = "กรุณากรอกคำอธิบาย"
        End If

        Return r
    End Function
    Private Sub btnsave()


        Dim ok As String = checkBeforeSave()
        If ok <> "" Then
            'dmsg.Visible = True
            'lblError.Text = ok
            ErrorMessage_error(Me, "", ok, "", "error")
            Exit Sub
        End If


        dmsg.Visible = False
        lblError.Text = ""
        Dim loginfo As New clsLog
        Try


            'If hdrow_id.Value = "" Then
            '    hdrow_id.Value = max_id() + 1
            'End If

            loginfo = getLog()



            'Dim row_id As String = get_row_id_type()

            If hdstatus_btnsave.Value = "save" Then
                loginfo.Log_LogCondition = getCurrent()
                loginfo.Log_LogAction = "Insert"
                If check_sub_type_dup() Then
                    'dmsg.Visible = True
                    'lblError.Text = "Sub Type Code ที่ระบุเคยมีการบันทึกข้อมูลแล้ว"
                    ErrorMessage_error(Me, "", "Sub Type Code ที่ระบุเคยมีการบันทึกข้อมูลแล้ว", "", "error")
                    Exit Sub
                End If
                '============== Insert =============
                Dim paraminsert As SqlParameter() = New SqlParameter(3) {}

                paraminsert(0) = New SqlParameter("@TypeCode", ddl_type.SelectedValue.ToString)
                paraminsert(1) = New SqlParameter("@SubTypeCode", txt_sub_type.Text)
                paraminsert(2) = New SqlParameter("@SubTypeName", txt_desc.Text)
                Utility.DatabaseConn.insertData("THOR_ProductSubType", paraminsert)

                '=========================================================
                cls_save()
                'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว "
                Dim url As String = "../ucma/Manage_Type_Loan.aspx?p=ss"
                ErrorMessage(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว", "", "success", url)



            ElseIf hdstatus_btnsave.Value = "edit" Then
                loginfo.Log_LogCondition = beforeUpdate.Value + " | " + getCurrent()
                loginfo.Log_LogAction = "Update"
                If check_sub_type_dup_edit() Then
                    'dmsg.Visible = True
                    'lblError.Text = "Sub Type Code ที่ระบุเคยมีการบันทึกข้อมูลแล้ว"
                    ErrorMessage_error(Me, "", "ข้อมูลที่ระบุเคยมีการบันทึกข้อมูลแล้ว", "", "error")
                    Exit Sub
                End If

                '================ Update =====================
                Dim paramupdate As SqlParameter() = New SqlParameter(3) {}
                paramupdate(0) = New SqlParameter("@TypeCode", ddl_type.SelectedValue.ToString)
                paramupdate(1) = New SqlParameter("@SubTypeCode", txt_sub_type.Text)
                paramupdate(2) = New SqlParameter("@SubTypeName", txt_desc.Text)


                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@SubTypeCode1", hdddl_type.Value & hdrow_id.Value)
                Utility.DatabaseConn.updateData("THOR_ProductSubType", paramupdate, " where TypeCode+SubTypeCode = @SubTypeCode1 ", paramwhere1)
                '=============================================================
                cls_edit()
                Dim url As String = "../ucma/Manage_Type_Loan.aspx?p=ee"
                ' lblError.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว "
                ErrorMessage(Me, "", "แก้ไขข้อมูลเรียบร้อยแล้ว", "", "success", url)

            End If





            loginfo.insertData()



        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            loginfo.insertData()
            ' ErrorMessage_error(Me, "", ex.Message, "", "error")

        End Try
    End Sub
    Public Function get_row_id_type() As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        Dim row_id As String
        Dim strsql As [String] = "select TypeCode from THOR_ProductType where TypeCode = @TypeCode  "
        param(0) = New SqlParameter("@TypeCode", ddl_type.SelectedValue.ToString)

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================





        If dt.Rows.Count > 0 Then
            row_id = dt.Rows(0)("TypeCode").ToString

        Else
            row_id = DBNull.Value.ToString

        End If
        Return row_id
    End Function
    Public Function check_sub_type_dup() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select SubTypeCode from THOR_ProductSubType where TypeCode+SubTypeCode = @SubTypeCode  "
        param(0) = New SqlParameter("@SubTypeCode", ddl_type.SelectedValue.ToString & txt_sub_type.Text)

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================





        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function

    Public Function check_sub_type_dup_edit() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        Dim strsql As [String] = "select SubTypeCode from THOR_ProductSubType where TypeCode+SubTypeCode = @SubTypeCode and TypeCode+SubTypeCode != @SubTypeCode1 "
        param(0) = New SqlParameter("@SubTypeCode", ddl_type.SelectedValue.ToString & txt_sub_type.Text)
        param(1) = New SqlParameter("@SubTypeCode1", hdddl_type.Value & hdmarket_edit.Value)

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================





        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function
    'Public Function max_id() As String
    '    Dim max_no_cus As String = ""
    '    Dim dt As New Data.DataTable

    '    Dim strsql As [String] = "select isnull(max(row_id),0) as max_id from mas_sub_type_loan "

    '    dt = Utility.DatabaseConn.getData(strsql)
    '    max_no_cus = dt.Rows(0)("max_id").ToString
    '    Return max_no_cus
    'End Function
    Public Function getLog() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = HttpContext.Current.Session("loginname")
            .Log_UserRole = HttpContext.Current.Session("UserRole")
            .Log_CostCenter = HttpContext.Current.Session("costcenter")
            .Log_LogAction = ""
            .Log_LogTable = "THOR_ProductSubType"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลประเภทสินเชื่อ (Sub Type)"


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


        txt_log = status_btnsave + " Type Code : " + ddl_type.SelectedValue.ToString
        txt_log += " Sub Type Code : " + txt_sub_type.Text
        txt_log += txt_desc.Text


        Return txt_log
    End Function
    Private Function getOld_log() As String
        Dim strsql As [String] = "select  " &
                                "isnull(TypeCode,'') TypeCode, " &
                                "isnull(SubTypeCode,'') SubTypeCode, " &
                                "ISNULL(SubTypeName,'') SubTypeName  " &
                                "from THOR_ProductSubType  " &
                                "where SubTypeCode = @SubTypeCode "




        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@SubTypeCode", hdrow_id.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Try
            txt_log = " Type Code : " + dt.Rows(0)("TypeCode").ToString
            txt_log += " Sub Type Code : " + dt.Rows(0)("SubTypeCode").ToString
            txt_log += dt.Rows(0)("SubTypeName").ToString





        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True

            txt_log = ex.Message
            'ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try




        Return txt_log
    End Function
    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If hdstatus_btnsave.Value = "edit" Then
            cls_edit()
        Else
            cls_save()
        End If
    End Sub


    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Response.Redirect("~/ucma/Manage_Type_Loan.aspx?p=bb")
    End Sub
End Class
