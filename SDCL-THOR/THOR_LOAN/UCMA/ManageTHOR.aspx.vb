
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Services

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee


    Public Shared Sub ConfirmMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{buttons: {confirm: 'ใช่',cancel: 'ไม่ใช่'},closeOnEsc: false,closeOnClickOutside: false,}).then(function (confirm) {if (confirm) {$('[id$=hd_cf_del]').val(1);} else {document.getElementById('hd_cf_del').value = '0';}});", True)

    End Sub


    Private Sub initDDL_year()
        Dim sqlstr As String = ""
        Dim dt As DataTable = Nothing

        'drowdownlist mas_internal_credit_rating db ---------------------------------------------------------------------------------- 
        sqlstr = "select distinct ISNULL(LEFT(thor_date,4),'') thor_date_year from tbl_thor"
        dt = clsCommand.SQL_exec(sqlstr)
        ddl_year.Items.Clear()
        '*** Default Value ***'
        'ddl_year.Items.Add(New ListItem("=====แสดงทั้งหมด=====", ""))
        For Each datar In dt.Rows
            ddl_year.Items.Add(New ListItem(datar.Item("thor_date_year").ToString(), datar.Item("thor_date_year").ToString()))
        Next
    End Sub
    Private Sub cls()
        btnDel.Attributes.Add("disabled", "disabled")
        btnadd.Text = "บันทึก"
        hdstatus_btnsave.Value = "save"
        'txtdate_thor.Text = Date.Now.Date
        'txt_thor_rate.Text = ""
        'bind_data_date()
        hdthor_id.Value = ""
        initDDL_year()
        Try
            ddl_year.SelectedValue = Date.Now.Year + 543

        Catch ex As Exception

        End Try
        ddl_month.SelectedValue = Format(Now, "MM")
    End Sub
    Protected Sub dgvthor_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgvthor.PageIndexChanging

        Me.dgvthor.PageIndex = e.NewPageIndex
        bind_data_date()
    End Sub

    Private Sub init_page_from_addthor()
        initDDL_year()
        bind_data_date()
        ddl_year.SelectedValue = Session("ddl_year")
        ddl_month.SelectedValue = Session("ddl_month")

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


            If Request.QueryString("p") = "b" Then
                init_page_from_addthor()
            ElseIf Request.QueryString("p") = "s" Then
                init_page_from_addthor()
            ElseIf Request.QueryString("p") = "e" Then
                init_page_from_addthor()
            Else
                cls()

            End If

            Session("ddl_year") = ddl_year.SelectedValue.ToString
            Session("ddl_month") = ddl_month.SelectedValue.ToString

        End If





    End Sub

    Protected Sub edit_thor(ByVal sender As Object, ByVal e As EventArgs)


        hdthor_id.Value = CType(sender, ImageButton).CommandArgument
        Session("row_id_thor") = hdthor_id.Value
        Response.Redirect("~/ucma/addTHOR.aspx?m=e")






    End Sub

    'Private Sub dgvthor_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles dgvthor.RowCommand
    '    Dim index = Convert.ToInt32(e.CommandArgument)
    '    'hd_cf_del.Value = ""
    '    dmsg.Visible = False
    '    lblError.Text = ""




    '    hdthor_id = getVal(hdthor_id, index, "thor_ID")
    '    hdthor_date = getVal(hdthor_date, index, "thor_date")
    '    hdthor = getVal(hdthor, index, "thor")



    '    If e.CommandName = "bEdit" Then

    '        Session("row_id_thor") = hdthor_id.Value
    '        Response.Redirect("~/ucma/addTHOR.aspx?m=e")
    '        'data_thor_for_edit()

    '        'btnadd.Text = "แก้ไข"
    '        'hdstatus_btnsave.Value = "edit"
    '        'btnDel.Attributes.Add("enable", "enable")
    '        'beforeUpdate.Value = getOld_log()
    '    ElseIf e.CommandName = "bDel" Then

    '        'If hd_cf_del.Value = "" Then
    '        '    ConfirmMessage(Me, "", "ต้องการลบข้อมูลใช่หรือไม่", "", "warning")
    '        'Else
    '        '    If hd_cf_del.Value = "0" Then
    '        '        Exit Sub
    '        '    End If
    '        'End If





    '        Dim loginfo As New clsLog
    '        hdstatus_btnsave.Value = "delete"
    '        loginfo = getLog()

    '        Dim txt_log As [String] = ""
    '        Dim status_btnsave As String
    '        If hdstatus_btnsave.Value = "save" Then
    '            status_btnsave = "บันทึก"
    '        ElseIf hdstatus_btnsave.Value = "edit" Then

    '            status_btnsave = "แก้ไข"
    '        Else
    '            status_btnsave = "ลบ"
    '        End If


    '        txt_log = status_btnsave + " วันที่ : " + hdthor_date.Value
    '        txt_log += " อัตราดอกเบี้ย THOR : " + hdthor.Value


    '        loginfo.Log_New = txt_log
    '        loginfo.Log_Action = "Delete"



    '        Try
    '            Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
    '            paramwhere1(0) = New SqlParameter("@thor_ID", hdthor_id.Value)
    '            'Utility.DatabaseConn.deleteData("tbl_thor", paramwhere1)


    '            ErrorMessage(Me, "", "ลบข้อมูลเรียบร้อย", "", "success")

    '            'cls()
    '            bind_data_date()
    '            hdstatus_btnsave.Value = "save"

    '            loginfo.insertData()



    '            'btncancel_Click(sender, e)
    '            ' dmsg.Visible = True

    '        Catch ex As Exception
    '            ' lblError.Text = ex.Message
    '            'lblError.Text += ex.StackTrace
    '            ErrorMessage(Me, "", ex.Message, "", "error")
    '            'dmsg.Visible = True
    '            loginfo.insertData()


    '        End Try


    '    End If
    '    'End If




    'End Sub
    Public Shared Function get_log_del(id As String) As String

        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}


        Dim strsql As [String] = "select thor_ID," &
                                "case when thor_date is null " &
                                "then ''  " &
                                "else right(isnull(thor_date,''),2)+'/'+SUBSTRING(isnull(thor_date,''),5,2)+'/'+LEFT(isnull(thor_date,''),4) end as thor_date1,  " &
                                "ISNULL(thor_rate,'') thor_rate " &
                                "From tbl_thor where 1=1 "

        strsql += " and thor_ID = @thor_ID "


        param(0) = New SqlParameter("@thor_ID", id)




        dt = Utility.DatabaseConn.getData(strsql, param)

        Dim txt_log As String



        If dt.Rows.Count > 0 Then
            txt_log = "ลบข้อมูลอัตราดอกเบี้ย THOR วันที่ : " + dt.Rows(0)("thor_date1").ToString
            txt_log += " อัตราดอกเบี้ย THOR : " + dt.Rows(0)("thor_rate").ToString

            Return txt_log
        End If

    End Function
    Public Shared Function get_date_thor(id As String) As String

        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}


        Dim strsql As [String] = "select thor_ID," &
                                "ISNULL(thor_date,'') thor_date " &
                                "From tbl_thor where 1=1 "

        strsql += " and thor_ID = @thor_ID "


        param(0) = New SqlParameter("@thor_ID", id)




        dt = Utility.DatabaseConn.getData(strsql, param)





        If dt.Rows.Count > 0 Then


            Return dt.Rows(0)("thor_date").ToString
        End If

    End Function
    Public Shared Function check_date_del(id As String) As Boolean
        If get_date_thor(id) <> Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date) Then
            Return False
        Else
            Return True
        End If


    End Function

    Public Shared Function getLog_service() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = HttpContext.Current.Session("loginname")
            .Log_UserRole = HttpContext.Current.Session("UserRole")
            .Log_CostCenter = HttpContext.Current.Session("costcenter")
            .Log_LogAction = "Delete"
            .Log_LogTable = "tbl_thor"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลอัตราดอกเบี้ย THOR"



        End With
        Return loginfo
    End Function

    <WebMethod()>
    Public Shared Function deletethor(id As String) As String
        If check_date_del(id) = False Then
            Return "faild"
        Else
            Dim loginfo As New clsLog



            loginfo = getLog_service()

            Dim txt_log As [String] = ""





            loginfo.Log_LogCondition = get_log_del(id)




            Try
                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@thor_ID", id)

                Utility.DatabaseConn.deleteData("tbl_thor", paramwhere1)


                loginfo.insertData()
                Return "success"

            Catch ex As Exception

                loginfo.insertData()


            End Try
        End If


    End Function

    Public Function bind_data_date() As String

        Try



            Dim dt As New Data.DataTable
            Dim param As SqlParameter() = New SqlParameter(2) {}


            Dim strsql As [String] = "select thor_ID," &
                                "ISNULL(thor_date,'') thor_date, " &
                                "case when thor_date is null " &
                                "then ''  " &
                                "else right(isnull(thor_date,''),2)+'/'+SUBSTRING(isnull(thor_date,''),5,2)+'/'+LEFT(isnull(thor_date,''),4) end as thor_date1,  " &
                                "ISNULL(thor_rate,'') thor_rate " &
                                "From tbl_thor where 1=1 "

            strsql += " and left(thor_date,6) = @year_month "



            strsql += " order by thor_date "


            param(0) = New SqlParameter("@year_month", Session("ddl_year") + Session("ddl_month"))




            dt = Utility.DatabaseConn.getData(strsql, param)





            If dt.Rows.Count > 0 Then
                dmsg.Visible = False
                lblrow.Text = "จำนวน " + String.Format("{0:#,##0}", dt.Rows.Count) + " รายการ"

            Else
                lblrow.Text = "จำนวน 0 รายการ"

            End If

            dgvthor.DataSource = dt
            dgvthor.DataBind()











        Catch ex As Exception
            lblError.Text = ex.Message.ToString
            dmsg.Visible = True
        End Try
    End Function

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        cls()
    End Sub

    Protected Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click

        Session("ddl_year") = ddl_year.SelectedValue.ToString
        Session("ddl_month") = ddl_month.SelectedValue.ToString

        bind_data_date()
    End Sub
    Protected Sub btnsearch_all_Click(sender As Object, e As EventArgs) Handles btnsearch_all.Click
        bind_data_date()
    End Sub

    Protected Sub btnadd_thor_Click(sender As Object, e As EventArgs) Handles btnadd_thor.Click
        Response.Redirect("~/ucma/addTHOR.aspx")
    End Sub
End Class
