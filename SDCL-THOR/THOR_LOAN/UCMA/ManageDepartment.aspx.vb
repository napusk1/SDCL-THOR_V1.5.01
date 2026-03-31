Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Partial Class UCMA_ManageDepartment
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
    Dim oUser As New Employee

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If IsNothing(Session("USER")) Then
            Session("ERROR") = "หมดเวลากรุณา Login ใหม่"
            Response.Redirect("~/SignInPage.aspx")
            Return
        Else
            oUser = Session("USER")
            If oUser.USRGroup <> "A" Then
                Response.Redirect("~/SignInPage.aspx")
                Session.Clear()
                Return
            End If
        End If

        If Not IsPostBack Then
            btnCancel_Click(sender, e)
        End If

    End Sub

    Sub bindData()
        Dim dt As New Data.DataTable()
        Dim param As SqlParameter() = New SqlParameter(10) {}
        Dim textSearch As String = ""


        Dim sql As [String] = " SELECT   b.reg_code ,b.zone_code ,b.branch_code  ,b.branch_name ,b.prv_code ,b.amp_code, " &
                                " r.reg_name ,z.zone_name,p.prv_name,a.amp_name " &
                                "  FROM  mas_branch b  " &
                                "   inner join mas_region r on b.reg_code = r.reg_code " &
                                "   inner join mas_zone z on b.zone_code = z.zone_code " &
                                "   left join mas_province p on b.prv_code = p.prv_code " &
                                "   left join mas_amphur a on b.amp_code = a.amp_code where '1'='1'  "


        If ddlRegion.SelectedValue.Trim.Length > 0 Then
            sql += " and b.reg_code = @reg_code "
            param(0) = New SqlParameter("reg_code", ddlRegion.SelectedValue.Trim())
            textSearch += "ธนาคารออมสินภาค : " + ddlRegion.SelectedItem.Text.Trim() + "<br />  "
        End If

        If ddlZone.SelectedValue.Trim.Length > 0 Then
            sql += " and b.zone_code = @zone_code "
            param(1) = New SqlParameter("zone_code", ddlZone.SelectedValue.Trim())
            textSearch += "ธนาคารออมสินเขต : " + ddlZone.SelectedItem.Text.Trim() + "<br />  "
        End If

        If ddlProv.SelectedValue.Trim.Length > 0 Then
            sql += " and b.prv_code = @prv_code "
            param(2) = New SqlParameter("prv_code", ddlProv.SelectedValue.Trim())
            textSearch += "จังหวัด : " + ddlProv.SelectedItem.Text.Trim() + "<br />  "
        End If


        If ddlAmp.SelectedValue.Trim.Length > 0 Then
            sql += " and b.amp_code = @amp_code "
            param(3) = New SqlParameter("amp_code", ddlAmp.SelectedValue.Trim())
            textSearch += "อำเภอ : " + ddlAmp.SelectedItem.Text.Trim() + "<br />  "
        End If

        If txtBranchCode.Text.Trim.Length > 0 Then
            sql += " and b.branch_code = @branch_code "
            param(4) = New SqlParameter("branch_code", txtBranchCode.Text.Trim())
            textSearch += "รหัสสาขา : " + (txtBranchCode.Text.Trim()) + "<br />  "
        End If

        If txtBranchName.Text.Trim.Length > 0 Then
            sql += " and b.branch_name = @branch_name "
            param(5) = New SqlParameter("branch_name", txtBranchName.Text.Trim())
            textSearch += "ชื่อสาขา  : " + (txtBranchName.Text.Trim()) + "<br />  "
        End If

        sql += " Order by r.reg_name ,z.zone_name,p.prv_name,a.amp_name "

        dt = Utility.DatabaseConn.getData(sql, param)
        lblTextSearch.Text = textSearch
        ViewState("dt") = dt

        GridView1.DataSource = ViewState("dt")
        GridView1.AllowPaging = False
        GridView1.DataBind()

        lblRow.Text = GridView1.Rows.Count
        If lblRow.Text = "0" Then
            lblError.Text = "ไม่พบข้อมูล"
            dmsg.Visible = True
        Else
            dmsg.Visible = False
        End If

        GridView1.AllowPaging = True
        GridView1.DataBind()

        setpage()
    End Sub


    Protected Sub imgBSearch_Click(sender As Object, e As ImageClickEventArgs) Handles imgBSearch.Click
        bindData()
    End Sub

    Private Sub setpage()

        GridView1.DataSource = ViewState("dt")
        GridView1.DataBind()
    End Sub


    Public Function GetStringCheck(txtError As String, txtTemp As Object, txtTexlLabel As String) As String
        Dim txtValue As String = ""
        If (TypeOf txtTemp Is TextBox) Then
            Dim NEWTEXT As TextBox = TryCast(txtTemp, TextBox)
            txtValue = NEWTEXT.Text
        ElseIf (TypeOf txtTemp Is RadioButtonList) Then
            Dim NEWTEXT As RadioButtonList = TryCast(txtTemp, RadioButtonList)
            txtValue = NEWTEXT.SelectedValue
        End If

        If txtTemp.Text = "" Then
            If txtError.Trim.Length > 0 Then
                txtError += "<br />"
            End If
            txtError += txtTexlLabel
        End If

        Return txtError 'Nothing to return
    End Function

    Public Function getLog() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_User = oUser.LoginName & ":" & oUser.FullNameTH
            .Log_Branch = oUser.DEPARTMENTDESC
            .Log_Screen = "Add Register"
            .Log_Action = "Insert,Update"
            .Log_Old = beforeUpdate.Value
            .Log_New = ""
            .Log_Time = Format(Now.Hour, "00") & ":" & Format(Now.Minute, "00")
            .Log_Date = Utility.clscheckDatetime.ConvertDateDBTh(Now.Date)



        End With
        Return loginfo
    End Function

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim loginfo As New clsLog
        loginfo = getLog()
        loginfo.Log_New = getCurrent()
        If hdBranchCode.Value.Length > 0 Then
            loginfo.Log_Action = "Insert"

        Else
            loginfo.Log_Action = "Update"
        End If
        Try
            Dim txtError As String = ""

            txtError = GetStringCheck(txtError, ddlRegion, "กรุณาระบุข้อมูลธนาคารออมสินภาค")
            txtError = GetStringCheck(txtError, ddlZone, "กรุณาระบุข้อมูลธนาคารออมสินเขต")
            txtError = GetStringCheck(txtError, ddlProv, "กรุณาระบุข้อมูลจังหวัด")
            txtError = GetStringCheck(txtError, ddlAmp, "กรุณาระบุข้อมูลอำเภอ")
            txtError = GetStringCheck(txtError, txtBranchCode, "กรุณาระบุข้อมูลรหัสสาขา")
            txtError = GetStringCheck(txtError, txtBranchName, "กรุณาระบุข้อมูลชื่อสาขา")



            If txtError.Trim.Length > 0 Then
                lblError.Text = txtError
                dmsg.Visible = True
                Return
            End If

            Dim param As SqlParameter() = New SqlParameter(10) {}
            param(0) = New SqlParameter("@branch_code", txtBranchCode.Text.Trim())


            If Utility.DatabaseConn.checkData("mas_branch", param, hdBranchCode.Value) Then
                txtError = "ข้อมูลนี้ได้มีกาารบันทึกแล้ว"
                lblError.Text = txtError
                dmsg.Visible = True
                Return
            End If
            param = New SqlParameter(10) {}
            param(0) = New SqlParameter("@reg_code", ddlRegion.SelectedValue.Trim())
            param(1) = New SqlParameter("@zone_code", ddlZone.SelectedValue.Trim())
            param(2) = New SqlParameter("@prv_code", ddlProv.SelectedValue.Trim())
            param(3) = New SqlParameter("@amp_code", ddlAmp.SelectedValue.Trim())
            param(4) = New SqlParameter("@branch_code", txtBranchCode.Text.Trim())
            param(5) = New SqlParameter("@branch_name", txtBranchName.Text.Trim())

            If hdBranchCode.Value.Length > 0 Then
                Dim paramwhere As SqlParameter() = New SqlParameter(10) {}
                paramwhere(0) = New SqlParameter("@branchCode", hdBranchCode.Value.Trim())
                Utility.DatabaseConn.updateData("mas_branch", param, " where branch_code = @branchCode ", paramwhere)
            Else
                Utility.DatabaseConn.insertData("mas_branch", param)

            End If


            loginfo.insertData()

            btnCancel_Click(sender, e)
            lblError.Text = "บันทึกข้อมูลเรียบร้อย"
            dmsg.Visible = True

        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            loginfo.insertData()
        End Try




    End Sub

    Private Function getVal(ByVal obj As Object, index As Integer, field As String) As Object
        Dim row = GridView1.Rows(index)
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

    Protected Sub GridView1_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles GridView1.RowCommand
        If e.CommandName = "bEdit" Then

            Dim index = Convert.ToInt32(e.CommandArgument)


            ddlRegion = getVal(ddlRegion, index, "reg_code")
            ddlZone = getVal(ddlZone, index, "zone_code")
            ddlProv = getVal(ddlProv, index, "prov_code")
            ddlAmp = getVal(ddlAmp, index, "amp_code")
            txtBranchCode = getVal(txtBranchCode, index, "branch_code")
            txtBranchName = getVal(txtBranchName, index, "branch_name")
            hdBranchCode = getVal(hdBranchCode, index, "branch_code")
            beforeUpdate.Value = getCurrent()

        End If
    End Sub




    Protected Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        Dim loginfo As New clsLog
        loginfo = getLog()
        loginfo.Log_Action = "Delete"
        Try

            If hdBranchCode.Value.Length > 0 Then
                Dim paramwhere As SqlParameter() = New SqlParameter(10) {}
                paramwhere(0) = New SqlParameter("@branch_code", hdBranchCode.Value.Trim())
                Utility.DatabaseConn.deleteData("mas_branch", paramwhere)
                loginfo.insertData()
                btnCancel_Click(sender, e)
                lblError.Text = "ลบข้อมูลเรียบร้อยแล้ว"
                dmsg.Visible = True
            Else
                lblError.Text = "กรุณาเลือกข้อมูลที่ต้องการลบ"
                dmsg.Visible = True
            End If

        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            loginfo.insertData()
        End Try
    End Sub

    Private Function getCurrent() As String
        Dim textSearch As [String] = ""
        If ddlRegion.Text.Trim.Length > 0 Then
            textSearch += "ธนาคารออมสินภาค : " + ddlRegion.SelectedValue.Trim() + "  "
        End If

        If ddlZone.Text.Trim.Length > 0 Then
            textSearch += "ธนาคารออมสินเขต : " + ddlZone.SelectedValue.Trim() + "  "
        End If

        If ddlProv.Text.Trim.Length > 0 Then
            textSearch += "จังหวัด : " + ddlProv.SelectedValue.Trim() + "  "
        End If


        If ddlAmp.Text.Trim.Length > 0 Then
            textSearch += "อำเภอ : " + ddlAmp.SelectedValue.Trim() + "  "
        End If
        If txtBranchCode.Text.Trim.Length > 0 Then
            textSearch += "รหัสสาขา : " + (txtBranchCode.Text.Trim()) + "  "
        End If

        If txtBranchName.Text.Trim.Length > 0 Then
            textSearch += "ชื่อสาขา  : " + (txtBranchName.Text.Trim()) + "  "
        End If

        Return textSearch
    End Function

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        dmsg.Visible = False
        lblTextSearch.Text = ""
        lblRow.Text = ""
        ddlRegion.DataBind()
        ddlZone.DataBind()
        ddlProv.DataBind()
        ddlAmp.DataBind()
        txtBranchCode.Text = ""
        txtBranchName.Text = ""
        hdBranchCode.Value = ""
        beforeUpdate.Value = ""
        Dim dt As New Data.DataTable
        ViewState("dt") = dt
        setpage()
    End Sub

    Protected Sub GV1_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles GridView1.PageIndexChanging
        GridView1.PageIndex = e.NewPageIndex
        setpage()
    End Sub
End Class
