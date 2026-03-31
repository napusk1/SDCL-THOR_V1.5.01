
Imports System.Data
Imports System.Data.SqlClient

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Private Sub cls()
        initDDL_year()
        btnDel.Attributes.Add("disabled", "disabled")
        btnadd.Text = "บันทึก"
        hdstatus_btnsave.Value = "save"
        txtdate_ho.Text = Date.Now.Date
        txtdes_ho.Text = ""
        bind_data()
        hdho_id.Value = ""
    End Sub
    Private Sub initDDL_year()
        Dim sqlstr As String = ""
        Dim dt As Data.DataTable = Nothing

        'drowdownlist mas_internal_credit_rating db ---------------------------------------------------------------------------------- 
        sqlstr = "select distinct ISNULL(LEFT(HO_date,4),'') HO_date_year from tbl_holidays"
        dt = clsCommand.SQL_exec(sqlstr)
        ddl_ho_year.Items.Clear()
        '*** Default Value ***'
        ddl_ho_year.Items.Add(New ListItem("=====แสดงทั้งหมด=====", ""))
        For Each datar In dt.Rows
            ddl_ho_year.Items.Add(New ListItem(datar.Item("HO_date_year").ToString(), datar.Item("HO_date_year").ToString()))
        Next
    End Sub
    Private Sub data_holiday_for_edit()

        Dim strsql As [String] = "select " &
                                "case when HO_date is null " &
                                "then ''  " &
                                "else right(isnull(HO_date,''),2)+'/'+SUBSTRING(isnull(HO_date,''),5,2)+'/'+LEFT(isnull(HO_date,''),4) end as HO_date,  " &
                                "ISNULL(HO_Des,'') HO_Des " &
                                "From tbl_holidays  " &
                                "where Holiday_id = @Holiday_id  "




        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@Holiday_id", hdho_id.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)

        Try
            txtdate_ho.Text = dt.Rows(0)("HO_date").ToString
            hddate_ho_edit.Value = dt.Rows(0)("HO_date").ToString
            txtdes_ho.Text = dt.Rows(0)("HO_Des").ToString


        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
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

            txtdate_ho.Text = CStr(Utility.clscheckDatetime.ConvertDateToShow(Date.Now.Date))
            cls()
            ' bind_data()



        End If

        txtdate_ho.Attributes.Add("readonly", "readonly")

    End Sub
    Protected Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        btnsave()
    End Sub
    Private Sub btnsave()
        'Dim ok As String = check_txt_dept()
        'If ok <> "" Then
        '    dmsg.Visible = True
        '    lblError.Text = ok
        '    Exit Sub
        'End If



        dmsg.Visible = False
        lblError.Text = ""
        Dim loginfo As New clsLog
        Try


            If hdho_id.Value = "" Then
                hdho_id.Value = max_id() + 1
            End If

            loginfo = getLog()
            loginfo.Log_New = getCurrent()




            If hdstatus_btnsave.Value = "save" Then
                loginfo.Log_Action = "Insert"
                If check_date_ho_dup() Then
                    dmsg.Visible = True
                    lblError.Text = "วันที่ดังกล่าวเคยมีการบันทึกแล้ว"
                    Exit Sub
                End If
                '============== Insert tbl_primary_dept=============
                Dim paraminsert As SqlParameter() = New SqlParameter(3) {}
                paraminsert(0) = New SqlParameter("@Holiday_id", hdho_id.Value)
                paraminsert(1) = New SqlParameter("@HO_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_ho.Text)))
                paraminsert(2) = New SqlParameter("@HO_Des", txtdes_ho.Text)
                Utility.DatabaseConn.insertData("tbl_holidays", paraminsert)

                '=========================================================

                lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว "



            ElseIf hdstatus_btnsave.Value = "edit" Then
                If check_date_ho_dup_edit() Then
                    dmsg.Visible = True
                    lblError.Text = "วันที่ดังกล่าวเคยมีการบันทึกแล้ว"
                    Exit Sub
                End If
                loginfo.Log_Action = "Update"
                '================ Update tbl_primary_dept =====================
                Dim paramupdate As SqlParameter() = New SqlParameter(2) {}
                paramupdate(0) = New SqlParameter("@HO_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_ho.Text)))
                paramupdate(1) = New SqlParameter("@HO_Des", txtdes_ho.Text)



                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@Holiday_id", hdho_id.Value)
                Utility.DatabaseConn.updateData("tbl_holidays", paramupdate, " where Holiday_id = @Holiday_id ", paramwhere1)
                '=============================================================
                lblError.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว "


            End If





            loginfo.insertData()

            cls()


            dmsg.Visible = True

        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            loginfo.insertData()


        End Try
    End Sub
    Private Sub dgvho_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles dgvho.RowCommand
        Dim index = Convert.ToInt32(e.CommandArgument)


        dmsg.Visible = False
        lblError.Text = ""




        hdho_id = getVal(hdho_id, index, "Holiday_id")



        If e.CommandName = "bEdit" Then
            data_holiday_for_edit()

            btnadd.Text = "แก้ไข"
            hdstatus_btnsave.Value = "edit"
            btnDel.Attributes.Add("enable", "enable")
            beforeUpdate.Value = getOld_log()
        ElseIf e.CommandName = "bDel" Then

            Dim loginfo As New clsLog
            loginfo = getLog()
            loginfo.Log_New = getCurrent()
            loginfo.Log_Action = "Delete"



            Try
                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@Holiday_id", hdho_id.Value)
                Utility.DatabaseConn.deleteData("tbl_holidays", paramwhere1)




                lblError.Text = "ลบข้อมูลเรียบร้อย "
                cls()



                loginfo.insertData()



                'btncancel_Click(sender, e)
                dmsg.Visible = True

            Catch ex As Exception
                lblError.Text = ex.Message
                lblError.Text += ex.StackTrace
                dmsg.Visible = True
                loginfo.insertData()


            End Try


        End If
        '   End If




    End Sub
    Private Function getVal(ByVal obj As Object, index As Integer, field As String) As Object
        Dim row = dgvho.Rows(index)
        Dim HdTemp = CType(row.FindControl(field), HiddenField).Value


        If (TypeOf obj Is TextBox) Then
            Dim temp As TextBox = TryCast(obj, TextBox)
            temp.Text = HdTemp
            Return temp
        ElseIf (TypeOf obj Is RadioButtonList) Then
            Dim temp As RadioButtonList = TryCast(obj, RadioButtonList)
            temp.DataBind()
            If temp.Items.Count > 0 Then
                Dim selectedListItem As ListItem = Nothing
                selectedListItem = temp.Items.FindByValue(HdTemp)
                If selectedListItem IsNot Nothing Then
                    temp.SelectedValue = selectedListItem.Value
                End If
            End If
            Return temp
        ElseIf (TypeOf obj Is DropDownList) Then
            Dim temp As DropDownList = TryCast(obj, DropDownList)
            temp.DataBind()
            If temp.Items.Count > 0 Then
                Dim selectedListItem As ListItem = Nothing
                selectedListItem = temp.Items.FindByValue(HdTemp)
                If selectedListItem IsNot Nothing Then
                    temp.SelectedValue = selectedListItem.Value
                End If
            End If
            Return temp
        ElseIf (TypeOf obj Is HiddenField) Then
            Dim temp As HiddenField = TryCast(obj, HiddenField)
            temp.Value = HdTemp
            Return temp
        End If
        Return ""
    End Function
    Public Function bind_data() As String

        Try



            Dim dt As New Data.DataTable
            Dim param As SqlParameter() = New SqlParameter(2) {}


            Dim strsql As [String] = "select Holiday_id," &
                                "HO_date as HO_date1, " &
                                "case when HO_date is null " &
                                "then ''  " &
                                "else right(isnull(HO_date,''),2)+'/'+SUBSTRING(isnull(HO_date,''),5,2)+'/'+LEFT(isnull(HO_date,''),4) end as HO_date,  " &
                                "ISNULL(HO_Des,'') HO_Des " &
                                "From tbl_holidays where 1=1 "


            If ddl_ho_year.SelectedValue <> "" Then
                strsql += " and LEFT(HO_date,4) = @HO_year "
            End If

            strsql += " order by HO_date1 "


            param(0) = New SqlParameter("@HO_year", ddl_ho_year.SelectedValue.ToString)

            dt = Utility.DatabaseConn.getData(strsql, param)





            If dt.Rows.Count > 0 Then
                dmsg.Visible = False
                lblrow.Text = "จำนวน " + String.Format("{0:#,##0}", dt.Rows.Count) + " รายการ"

            Else
                lblrow.Text = "จำนวน 0 รายการ"

            End If

            dgvho.DataSource = dt
            dgvho.DataBind()











        Catch ex As Exception
            lblError.Text = ex.Message.ToString
            dmsg.Visible = True
        End Try
    End Function
    Public Function check_date_ho_dup() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select Holiday_id as count_ho_id from tbl_holidays where HO_date = @HO_date  "
        param(0) = New SqlParameter("@HO_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_ho.Text)))

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
    End Function
    Public Function check_date_ho_dup_edit() As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        Dim strsql As [String] = "select Holiday_id as count_ho_id from tbl_holidays where HO_date = @HO_date  and HO_date <> @HO_date_edit"
        param(0) = New SqlParameter("@HO_date", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_ho.Text)))
        param(1) = New SqlParameter("@HO_date_edit", Utility.clscheckDatetime.ConvertDateDBTh(CDate(hddate_ho_edit.Value)))

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
    End Function
    Public Function max_id() As String
        Dim max_no_cus As String = ""
        Dim dt As New Data.DataTable

        Dim strsql As [String] = "select isnull(max(Holiday_id),0) as max_id from tbl_holidays "

        dt = Utility.DatabaseConn.getData(strsql)
        max_no_cus = dt.Rows(0)("max_id").ToString
        Return max_no_cus
    End Function
    Public Function getLog() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_User = oUser.LoginName & ":" & oUser.FullNameTH
            .Log_Branch = oUser.DEPARTMENTDESC
            .Log_Screen = "ManageHoliday"
            .Log_Action = "Insert,Update,Delete"
            .Log_Old = beforeUpdate.Value
            .Log_New = ""
            .Log_Time = Format(Now.Hour, "00") & ":" & Format(Now.Minute, "00")
            .Log_Date = Utility.clscheckDatetime.ConvertDateDBTh(Now.Date)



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
        Else
            status_btnsave = "ลบ"
        End If


        txt_log = status_btnsave + " วันที่ : " + txtdate_ho.Text
        txt_log += " รายละเอียด : " + txtdes_ho.Text


        Return txt_log
    End Function
    Private Function getOld_log() As String
        Dim strsql As [String] = "select " &
                                "case when HO_date is null " &
                                "then ''  " &
                                "else right(isnull(HO_date,''),2)+'/'+SUBSTRING(isnull(HO_date,''),5,2)+'/'+LEFT(isnull(HO_date,''),4) end as HO_date,  " &
                                "ISNULL(HO_Des,'') HO_Des " &
                                "From tbl_holidays  " &
                                "where Holiday_id = @Holiday_id  "




        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@Holiday_id", hdho_id.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Try
            txt_log = " วันที่ : " + dt.Rows(0)("HO_date").ToString
            txt_log += " รายละเอียด : " + dt.Rows(0)("HO_Des").ToString





        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
        End Try




        Return txt_log
    End Function
    'Protected Sub OnRowDeleting(sender As Object, e As GridViewDeleteEventArgs)
    '    Dim index As Integer = Convert.ToInt32(e.RowIndex)
    '    Dim dt As DataTable = TryCast(ViewState("dt_co"), DataTable)



    '    dt.Rows.RemoveAt(index)




    '    ViewState("dt_co") = dt
    '    dgvho.DataSource = TryCast(ViewState("dt_co"), DataTable)
    '    dgvho.DataBind()
    'End Sub
    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        cls()
    End Sub
    Protected Sub ddl_ho_year_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ho_year.SelectedIndexChanged
        bind_data()
    End Sub
End Class
