
Imports System.Data
Imports System.Data.SqlClient
Imports log4net

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    'ReadOnly WebLog As ILog = LogManager.GetLogger("RollingFile")
    Public Sub ErrorMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,}).then(function() {window.location = '" + url + "';});", True)

    End Sub
    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub

    Private Sub initDDL_type_customer()
        Dim sqlstr As String = ""
        Dim dt As DataTable = Nothing

        sqlstr = "select isnull(row_id,'') row_id, isnull(type_cust_desc,'') type_cust_desc from mas_type_customer order by row_id"
        dt = clsCommand.SQL_exec(sqlstr)
        ddl_type_cust.Items.Clear()
        '*** Default Value ***'
        'ddl_year.Items.Add(New ListItem("=====แสดงทั้งหมด=====", ""))
        For Each datar In dt.Rows
            ddl_type_cust.Items.Add(New ListItem(datar.Item("type_cust_desc").ToString(), datar.Item("row_id").ToString()))
        Next
        If hdstatus_btnsave.Value = "save" Then
            ddl_type_cust.SelectedValue = "1"

        End If

    End Sub
    Private Sub data_cif_for_edit()

        Dim strsql As [String] = "select  " &
                                "ISNULL(a.CIF,'') CIF, " &
                                "ISNULL(a.CusType,'') CusType, " &
                                "ISNULL(b.type_cust_desc,'') type_cust_desc, " &
                                "ISNULL(a.CusTitle,'') CusTitle, " &
                                "ISNULL(a.CusName,'') CusName, " &
                                "ISNULL(a.CusSurName,'') CusSurName, " &
                                "ISNULL(a.CoperateName,'') CoperateName, " &
                                "count_acc = (select count(CIF) from THOR_AccInfo where CIF = a.CIF) " &
                                "from THOR_CIFInfo a " &
                                "left join mas_type_customer b " &
                                "on a.CusType = b.row_id " &
                                "where a.CIF = @CIF "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@CIF", hdcif.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)

        Try
            If CInt(dt.Rows(0)("count_acc").ToString) > 0 Then
                txt_cif.ReadOnly = True
            Else
                txt_cif.ReadOnly = False
            End If


            txt_cif.Text = dt.Rows(0)("CIF").ToString
            txt_cif.ReadOnly = True
            hdrow_cif_edit.Value = dt.Rows(0)("CIF").ToString
            If hd_ddl_change.Value = "0" Then
                ddl_type_cust.SelectedValue = dt.Rows(0)("CusType").ToString

            End If

            txt_title_name.Text = dt.Rows(0)("CusTitle").ToString
            txt_fname.Text = dt.Rows(0)("CusName").ToString
            txt_lname.Text = dt.Rows(0)("CusSurName").ToString
            txt_coname.Text = dt.Rows(0)("CoperateName").ToString

            If dt.Rows(0)("CusType").ToString = "1" Then
                txt_title_name.ReadOnly = False
                txt_fname.ReadOnly = False
                txt_lname.ReadOnly = False
                txt_coname.ReadOnly = True

            ElseIf dt.Rows(0)("CusType").ToString = "2" Then
                txt_title_name.ReadOnly = True
                txt_fname.ReadOnly = True
                txt_lname.ReadOnly = True
                txt_coname.ReadOnly = False


            End If

        Catch ex As Exception
            lblerror.Text = ex.Message
            dmsg.Visible = True
            'ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try

    End Sub
    Private Function getOld_log() As String
        Dim strsql As [String] = "select  " &
                                    "ISNULL(a.CIF,'') CIF, " &
                                    "ISNULL(a.CusType,'') CusType, " &
                                    "ISNULL(b.type_cust_desc,'') type_cust_desc, " &
                                    "ISNULL(a.CusTitle,'') CusTitle, " &
                                    "ISNULL(a.CusName,'') CusName, " &
                                    "ISNULL(a.CusSurName,'') CusSurName, " &
                                    "ISNULL(a.CoperateName,'') CoperateName " &
                                    "from THOR_CIFInfo a " &
                                    "left join mas_type_customer b " &
                                    "on a.CusType = b.row_id " &
                                    "where a.CIF = @CIF "




        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@CIF", hdcif.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Dim type_cust, cust_detail As String
        Try

            If dt.Rows(0)("CusType").ToString = "1" Then
                type_cust = "บุคคลธรรมดา"
                cust_detail = "ชื่อ - นามสกุล บุคคลธรรมดา : " + dt.Rows(0)("CusTitle").ToString + " " + dt.Rows(0)("CusName").ToString + " " + dt.Rows(0)("CusSurName").ToString
            ElseIf dt.Rows(0)("CusType").ToString = "2" Then
                type_cust = "นิติบุุคคล"
                cust_detail = "ชื่อนิติบุคคล : " + dt.Rows(0)("CoperateName").ToString
            End If


            txt_log = " CIF : " + dt.Rows(0)("CIF").ToString
            txt_log += " ประเภทลูกค้า : " + type_cust
            txt_log += cust_detail





        Catch ex As Exception
            lblerror.Text = ex.Message
            dmsg.Visible = True
            'ErrorMessage_error(Me, "", ex.Message, "", "error")
        End Try




        Return txt_log
    End Function
    Private Sub cls_edit()
        hdstatus_btnsave.Value = "edit"
        hd_ddl_change.Value = "0"
        data_cif_for_edit()
    End Sub
    Private Sub cls_save()
        hdstatus_btnsave.Value = "save"
        hdcif.Value = ""
        txt_cif.Text = ""
        txt_title_name.Text = ""
        txt_fname.Text = ""
        txt_lname.Text = ""
        txt_coname.Text = ""
    End Sub
    Protected Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click

        btnsave()


    End Sub
    Private Function checkBeforeSave() As String
        Dim r As String = ""


        If txt_cif.Text.ToString.Trim = "" Then
            r = "กรุณากรอกเลขที่ CIF"
        ElseIf ddl_type_cust.SelectedValue.ToString = "1" Then
            If txt_title_name.Text.ToString.Trim = "" Then
                r = "กรุณากรอกคำนำหน้าชื่อ"
            ElseIf txt_fname.Text.ToString.Trim = "" Then
                r = "กรุณากรอกชื่อ"
            ElseIf txt_lname.Text.ToString.Trim = "" Then
                r = "กรุณากรอกนามสกุล"

            End If
        ElseIf ddl_type_cust.SelectedValue.ToString = "2" Then
            If txt_coname.Text.ToString.Trim = "" Then
                r = "กรุณากรอกชื่อนิติบุคคล"
            End If
        End If
        Return r
    End Function
    Private Sub btnsave()


        Dim ok As String = checkBeforeSave()
        If ok <> "" Then
            'dmsg.Visible = True
            'lblerror.Text = ok
            ErrorMessage_error(Me, "", ok, "", "error")
            Exit Sub
        End If



        dmsg.Visible = False
        lblerror.Text = ""
        Dim loginfo As New clsLog
        Try


            'If hdcif.Value = "" Then
            '    hdcif.Value = max_id() + 1
            'End If

            loginfo = getLog()





            If hdstatus_btnsave.Value = "save" Then
                loginfo.Log_LogCondition = getCurrent()
                loginfo.Log_LogAction = "Insert"
                If check_cif_dup() Then
                    'dmsg.Visible = True
                    'lblerror.Text = "เลขที่ CIF ที่ระบุเคยมีการบันทึกข้อมูลแล้ว"
                    ErrorMessage_error(Me, "", "ไม่สามารถบันทึกข้อมูล CIF นี้ได้ มีเลขที่ CIF นี้แล้ว", "", "error")
                    Exit Sub
                End If
                '============== Insert THOR_CIFInfo=============
                Dim paraminsert As SqlParameter() = New SqlParameter(8) {}
                paraminsert(0) = New SqlParameter("@CIF", txt_cif.Text)
                If ddl_type_cust.SelectedValue = "1" Then
                    paraminsert(1) = New SqlParameter("@CusTitle", txt_title_name.Text)
                    paraminsert(2) = New SqlParameter("@CusName", txt_fname.Text)
                    paraminsert(3) = New SqlParameter("@CusSurName", txt_lname.Text)
                    paraminsert(4) = New SqlParameter("@CoperateName", DBNull.Value)
                ElseIf ddl_type_cust.SelectedValue = "2" Then
                    paraminsert(1) = New SqlParameter("@CusTitle", DBNull.Value)
                    paraminsert(2) = New SqlParameter("@CusName", DBNull.Value)
                    paraminsert(3) = New SqlParameter("@CusSurName", DBNull.Value)
                    paraminsert(4) = New SqlParameter("@CoperateName", txt_coname.Text)
                End If



                paraminsert(5) = New SqlParameter("@CusType", ddl_type_cust.SelectedValue.ToString)
                paraminsert(6) = New SqlParameter("@UserInsert", oUser.LoginName)
                paraminsert(7) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))

                Utility.DatabaseConn.insertData("THOR_CIFInfo", paraminsert)

                '=========================================================
                cls_save()
                Dim url As String = "../uctr/Customer_Loan.aspx?p=s"
                ErrorMessage(Me, "", "บันทึกข้อมูลเรียบร้อยแล้ว", "", "success", url)



            ElseIf hdstatus_btnsave.Value = "edit" Then
                loginfo.Log_LogAction = "Update"
                loginfo.Log_LogCondition = beforeUpdate.Value + " | " + getCurrent()
                If check_cif_dup_edit() Then
                    'dmsg.Visible = True
                    'lblerror.Text = "เลขที่ CIF ที่ระบุเคยมีการบันทึกข้อมูลแล้ว"
                    ErrorMessage_error(Me, "", "เลขที่ CIF ที่ระบุเคยมีการบันทึกข้อมูลแล้ว", "", "error")

                    Exit Sub
                End If

                '================ Update THOR_CIFInfo =====================
                Dim paramupdate As SqlParameter() = New SqlParameter(7) {}
                If ddl_type_cust.SelectedValue = "1" Then
                    paramupdate(0) = New SqlParameter("@CusTitle", txt_title_name.Text)
                    paramupdate(1) = New SqlParameter("@CusName", txt_fname.Text)
                    paramupdate(2) = New SqlParameter("@CusSurName", txt_lname.Text)
                    paramupdate(3) = New SqlParameter("@CoperateName", DBNull.Value)
                ElseIf ddl_type_cust.SelectedValue = "2" Then
                    paramupdate(0) = New SqlParameter("@CusTitle", DBNull.Value)
                    paramupdate(1) = New SqlParameter("@CusName", DBNull.Value)
                    paramupdate(2) = New SqlParameter("@CusSurName", DBNull.Value)
                    paramupdate(3) = New SqlParameter("@CoperateName", txt_coname.Text)
                End If


                paramupdate(4) = New SqlParameter("@CusType", ddl_type_cust.SelectedValue.ToString)
                paramupdate(5) = New SqlParameter("@UserUpdate", oUser.LoginName)
                paramupdate(6) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))


                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@CIF1", hdcif.Value)
                Utility.DatabaseConn.updateData("THOR_CIFInfo", paramupdate, " where CIF = @CIF1 ", paramwhere1)
                '=============================================================
                cls_edit()
                'lblerror.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว "
                Dim url As String = "../uctr/Customer_Loan.aspx?p=e"
                ErrorMessage(Me, "", "แก้ไขข้อมูลเรียบร้อยแล้ว", "", "success", url)

            End If





            loginfo.insertData()




            ' dmsg.Visible = True

        Catch ex As Exception
            lblerror.Text = ex.Message
            dmsg.Visible = True
            ' loginfo.insertData()
            ' ErrorMessage_error(Me, "", ex.Message, "", "error")



        End Try
    End Sub
    Public Function check_cif_dup() As Boolean

        '============= check cif dup==================
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select CIF from THOR_CIFInfo where CIF = @CIF  "
        param(0) = New SqlParameter("@CIF", txt_cif.Text)

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================





        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function
    Public Function check_cif_dup_edit() As Boolean
        '============= check cif dup==================
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        Dim strsql As [String] = "select CIF from THOR_CIFInfo where CIF = @CIF and CIF != @CIF1 "
        param(0) = New SqlParameter("@CIF", txt_cif.Text)
        param(1) = New SqlParameter("@CIF1", hdrow_cif_edit.Value)

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================





        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function

    Public Function getLog() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = oUser.LoginName
            .Log_UserRole = oUser.USRGroup
            .Log_CostCenter = oUser.COSTCENTER
            .Log_LogAction = ""
            .Log_LogTable = "THOR_CIFInfo"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลลูกค้า (CIF)"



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
        Dim type_cust As String
        Dim cust_detail As String

        If ddl_type_cust.SelectedValue.ToString = "1" Then
            type_cust = "บุคคลธรรมดา"
            cust_detail = "ชื่อ - นามสกุล บุคคลธรรมดา : " + txt_title_name.Text + " " + txt_fname.Text + " " + txt_lname.Text
        ElseIf ddl_type_cust.SelectedValue.ToString = "2" Then
            type_cust = "นิติบุุคคล"
            cust_detail = "ชื่อนิติบุคคล : " + txt_coname.Text
        End If


        txt_log = status_btnsave + " CIF : " + txt_cif.Text
        txt_log += " ประเภทลูกค้า : " + type_cust
        txt_log += cust_detail



        Return txt_log
    End Function
    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If hdstatus_btnsave.Value = "edit" Then
            cls_edit()
        Else
            cls_save()
        End If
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
                hdcif.Value = Session("row_id_cif")
                'hdrow_cif_edit.Value = Session("cif_customer_edit")
                txt_cif.ReadOnly = True
                hd_ddl_change.Value = "0"
                hdstatus_btnsave.Value = "edit"
                initDDL_type_customer()
                data_cif_for_edit()

                beforeUpdate.Value = getOld_log()
            Else
                hdstatus_btnsave.Value = "save"
                initDDL_type_customer()
                txt_coname.ReadOnly = True
                hdcif.Value = ""
                cls_save()

            End If



        End If





    End Sub
    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Response.Redirect("~/uctr/Customer_Loan.aspx?p=b")
    End Sub
    Protected Sub ddl_type_cust_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_type_cust.SelectedIndexChanged
        If hdstatus_btnsave.Value = "save" Then
            hd_ddl_change.Value = "0"
            If ddl_type_cust.SelectedValue = "1" Then
                txt_title_name.ReadOnly = False
                txt_fname.ReadOnly = False
                txt_lname.ReadOnly = False
                txt_coname.ReadOnly = True

            ElseIf ddl_type_cust.SelectedValue = "2" Then
                txt_title_name.ReadOnly = True
                txt_fname.ReadOnly = True
                txt_lname.ReadOnly = True
                txt_coname.ReadOnly = False


            End If
            txt_title_name.Text = ""
            txt_fname.Text = ""
            txt_lname.Text = ""
            txt_coname.Text = ""
        Else
            hd_ddl_change.Value = "1"
            data_cif_for_edit()
            If ddl_type_cust.SelectedValue = "1" Then
                txt_title_name.ReadOnly = False
                txt_fname.ReadOnly = False
                txt_lname.ReadOnly = False
                txt_coname.ReadOnly = True
                txt_coname.Text = ""
            ElseIf ddl_type_cust.SelectedValue = "2" Then
                txt_title_name.ReadOnly = True
                txt_fname.ReadOnly = True
                txt_lname.ReadOnly = True
                txt_coname.ReadOnly = False
                txt_title_name.Text = ""
                txt_fname.Text = ""
                txt_lname.Text = ""

            End If
        End If



    End Sub

End Class
