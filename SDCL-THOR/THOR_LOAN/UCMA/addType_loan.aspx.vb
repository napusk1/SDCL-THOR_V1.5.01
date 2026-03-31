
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
    Private Sub cls_save()
        btnDel.Attributes.Add("disabled", "disabled")
        hdstatus_btnsave.Value = "save"
        txt_type_desc.Text = ""
        txt_type.Text = ""
        hdrow_id.Value = ""
        hdtype_edit.Value = ""
    End Sub
    Private Sub cls_edit()
        btnDel.Attributes.Add("disabled", "disabled")
        hdstatus_btnsave.Value = "edit"
        data_type_for_edit()
    End Sub
    Private Sub data_type_for_edit()

        Dim strsql As [String] = "select  " &
                                "isnull(TypeCode,'') TypeCode, " &
                                "ISNULL(TypeName,'') TypeName  " &
                                "from THOR_ProductType  " &
                                "where TypeCode = @TypeCode "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@TypeCode", hdrow_id.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)

        Try
            txt_type.Text = dt.Rows(0)("TypeCode").ToString
            hdtype_edit.Value = dt.Rows(0)("TypeCode").ToString
            txt_type_desc.Text = dt.Rows(0)("TypeName").ToString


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

            If Request.QueryString("m") = "e" Then
                hdrow_id.Value = Session("row_id_type_loan")
                data_type_for_edit()
                txt_type.ReadOnly = True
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


        If txt_type.Text.ToString.Trim = "" Then
            r = "กรุณากรอก Type Code"
        ElseIf txt_type_desc.Text.ToString.Trim = "" Then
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





            If hdstatus_btnsave.Value = "save" Then
                loginfo.Log_LogCondition = getCurrent()
                loginfo.Log_LogAction = "Insert"
                If check_type_dup() Then
                    'dmsg.Visible = True
                    'lblError.Text = "Type Code ที่ระบุเคยมีการบันทึกข้อมูลแล้ว"
                    ErrorMessage_error(Me, "", "Type Code ที่ระบุเคยมีการบันทึกข้อมูลแล้ว", "", "error")
                    Exit Sub
                End If
                '============== Insert tbl_primary_dept=============
                Dim paraminsert As SqlParameter() = New SqlParameter(2) {}
                paraminsert(0) = New SqlParameter("@TypeCode", txt_type.Text)
                paraminsert(1) = New SqlParameter("@TypeName", txt_type_desc.Text)

                Utility.DatabaseConn.insertData("THOR_ProductType", paraminsert)

                '=========================================================

                'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว "
                cls_save()
                Dim url As String = "../ucma/Manage_Type_Loan.aspx?p=s"
                ErrorMessage(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว ", "", "success", url)



            ElseIf hdstatus_btnsave.Value = "edit" Then
                loginfo.Log_LogCondition = beforeUpdate.Value + " | " + getCurrent()
                'If check_type_dup_edit() Then
                '    'dmsg.Visible = True
                '    'lblError.Text = "Type Code ที่ระบุเคยมีการบันทึกข้อมูลแล้ว"
                '    ErrorMessage_error(Me, "", "Type Code ที่ระบุเคยมีการบันทึกข้อมูลแล้ว", "", "error")
                '    Exit Sub
                'End If
                loginfo.Log_LogAction = "Update"
                '================ Update tbl_primary_dept =====================
                Dim paramupdate As SqlParameter() = New SqlParameter(1) {}
                paramupdate(0) = New SqlParameter("@TypeName", txt_type_desc.Text)



                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@TypeCode", hdrow_id.Value)
                Utility.DatabaseConn.updateData("THOR_ProductType", paramupdate, " where TypeCode = @TypeCode ", paramwhere1)
                '=============================================================
                cls_edit()
                'lblError.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว "
                Dim url As String = "../ucma/Manage_Type_Loan.aspx?p=e"
                ErrorMessage(Me, "", "แก้ไขข้อมูลเรียบร้อยแล้ว", "", "success", url)
                'Response.Redirect("~/ucma/Manage_Type_Loan.aspx?p=e")

            End If





            loginfo.insertData()




        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True

            ' ErrorMessage_error(Me, "", ex.Message, "", "error")
            loginfo.insertData()


        End Try
    End Sub

    Public Function check_type_dup() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select TypeCode from THOR_ProductType where TypeCode = @TypeCode  "
        param(0) = New SqlParameter("@TypeCode", txt_type.Text)

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================





        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function


    'Public Function check_type_dup_edit() As Boolean
    '    Dim dt As New Data.DataTable
    '    Dim param As SqlParameter() = New SqlParameter(2) {}

    '    Dim strsql As [String] = "select Type from mas_type_loan where Type = @Type and type != @Type1 "
    '    param(0) = New SqlParameter("@Type", txt_type.Text)
    '    param(1) = New SqlParameter("@Type1", hdtype_edit.Value)

    '    dt = Utility.DatabaseConn.getData(strsql, param)
    '    '===============================





    '    If dt.Rows.Count > 0 Then
    '        Return True

    '    Else
    '        Return False

    '    End If
    '    Return True
    'End Function
    'Public Function max_id() As String
    '    Dim max_no_cus As String = ""
    '    Dim dt As New Data.DataTable

    '    Dim strsql As [String] = "select isnull(max(row_id),0) as max_id from mas_type_loan "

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
            .Log_LogTable = "THOR_ProductType"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลประเภทสินเชื่อ (Type)"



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


        txt_log = status_btnsave + " Type Code : " + txt_type.Text
        txt_log += txt_type_desc.Text


        Return txt_log
    End Function
    Private Function getOld_log() As String
        Dim strsql As [String] = "select  " &
                                "isnull(TypeCode,'') TypeCode, " &
                                "ISNULL(TypeName,'') TypeName  " &
                                "from THOR_ProductType  " &
                                "where TypeCode = @TypeCode "




        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@TypeCode", hdrow_id.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Try
            txt_log = "แก้ไข Type Code : " + dt.Rows(0)("TypeCode").ToString
            txt_log += dt.Rows(0)("TypeName").ToString





        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True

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
        Response.Redirect("~/ucma/Manage_Type_Loan.aspx?p=b")

    End Sub
End Class
