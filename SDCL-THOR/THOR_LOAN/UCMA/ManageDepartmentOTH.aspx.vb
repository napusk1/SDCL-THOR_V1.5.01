Imports System.Data
Imports System.Web.Script.Serialization

Partial Class UCMA_ManageDepartmentOTH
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

    Private Sub cls()
        GridViewF.DataSource = New List(Of String)
        GridViewF.DataBind()
        GridViewS.DataSource = New List(Of String)
        GridViewS.DataBind()
        GridViewW.DataSource = New List(Of String)
        GridViewW.DataBind()
        GridViewN.DataSource = New List(Of String)
        GridViewN.DataBind()
        GridViewY.DataSource = New List(Of String)
        GridViewY.DataBind()

        lblError.Text = ""
        dmsg.Visible = True

        btnAdd.Attributes.Add("disabled", "true")

    End Sub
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
            'dataTableDepartMent = ConvertDataTabletoString(getDT())
            Dim sql As String = ""
            Dim dt As Data.DataTable = Nothing
            sql = "select description1,fullcode64 from mas_unit_role"
            sql &= " where degree Not in ('10','20','30')" 'ไม่เอาธนาคาร กลุ่ม สายงาน
            sql &= " And degree + sub_degree <> '40A2'" 'ไม่เอาภาค
            sql &= " And degree + sub_degree <> '50B2'" 'ไม่เอาเขต
            sql &= " And left(description1,16) <> 'ธนาคารออมสินสาขา'" 'ไม่เอาสาขา
            sql &= " And description1 Like 'ฝ่าย%'"
            sql &= " Or description1 Like 'ธนาคารออมสินภาค%'"
            sql &= " order by description1"
            dt = clsCommand.SQL_exec(sql)
            '*** Default Value ***'
            ddldescription1.Items.Add(New ListItem("=====เลือก=====", "0"))
            For Each datar In dt.Rows
                ddldescription1.Items.Add(New ListItem(datar.Item("description1").ToString(), datar.Item("fullcode64").ToString()))
            Next

            cls()
        Else
            'เมื่อ postback สั่งให้ Script autocomplete ทำงานอีกรอบ
            'ClientScript.RegisterStartupScript([GetType](), "runscript", "autocomplete(document.getElementById('myInput') , " & dataTableDepartMent & " );", True)
        End If
    End Sub

    Protected Sub BtnSearch_Click(sender As Object, e As EventArgs) Handles BtnSearch.Click

        If ddldescription1.SelectedValue = "0" Then
            lblError.Text = "กรุณาระบุหน่วยงานที่ต้องการค้นหา"
            dmsg.Visible = True
            Exit Sub
        End If

        search()



    End Sub

#Region "Get Datatable to array 2d for AutoComplete"
    'Public Function ConvertDataTabletoString(ByVal dt As DataTable) As String
    '    Dim serializer As JavaScriptSerializer = New JavaScriptSerializer()
    '    Dim rows As List(Of List(Of Object)) = New List(Of List(Of Object))()
    '    Dim row As List(Of Object)

    '    For Each dr As DataRow In dt.Rows
    '        row = New List(Of Object)()

    '        For Each col As DataColumn In dt.Columns
    '            row.Add(dr(col))
    '        Next

    '        rows.Add(row)
    '    Next

    '    Return serializer.Serialize(rows)
    'End Function
    'Public Function getDT() As DataTable
    '    Dim dt As DataTable = New DataTable()
    '    Dim sql As String = ""

    '    sql = "select description1,fullcode64 from mas_unit_role"
    '    sql &= " where degree Not in ('10','20','30')" 'ไม่เอาธนาคาร กลุ่ม สายงาน
    '    sql &= " And degree + sub_degree <> '40A2'" 'ไม่เอาภาค
    '    sql &= " And degree + sub_degree <> '50B2'" 'ไม่เอาเขต
    '    sql &= " And left(description1,16) <> 'ธนาคารออมสินสาขา';" 'ไม่เอาสาขา

    '    dt = clsCommand.SQL_exec(sql)

    '    Return dt
    'End Function
#End Region

#Region "procress"
    Private Sub search()
        Dim sql As String = ""
        Dim dt As Data.DataTable = Nothing

        sql = "SELECT [fullcode64],[bank_code],[group_code],[division_code]"
        sql &= " ,[reg_code],[zone_code],[branch_code]"
        sql &= " ,[unit_code],[sub_unit_code]"
        sql &= " ,right([costcenter],4) as costcenter,[description3],[description1]"
        sql &= " ,[Affiliation_degree],[degree],[sub_degree]"
        sql &= " FROM mas_unit_role"
        sql &= " WHERE [fullcode64] = '" & ddldescription1.SelectedValue & "'"
        Try
            dt = clsCommand.SQL_exec(sql)
            If dt.Rows.Count > 0 Then

                'เปิดปุ่ม save
                btnAdd.Attributes.Remove("disabled")

                'ตัด string
                Dim bank_code As String = dt.Rows(0).Item("fullcode64").ToString.Substring(0, 8)
                Dim group_code As String = dt.Rows(0).Item("fullcode64").ToString.Substring(8, 8)
                Dim division_code As String = dt.Rows(0).Item("fullcode64").ToString.Substring(16, 8)
                Dim reg_code As String = dt.Rows(0).Item("fullcode64").ToString.Substring(24, 8)
                Dim zone_code As String = dt.Rows(0).Item("fullcode64").ToString.Substring(32, 8)
                Dim branch_code As String = dt.Rows(0).Item("fullcode64").ToString.Substring(40, 8)
                Dim unit_code As String = dt.Rows(0).Item("fullcode64").ToString.Substring(48, 8)
                Dim sub_unit_code As String = dt.Rows(0).Item("fullcode64").ToString.Substring(56, 8)

                'หาฝ่าย degree 40 sub_degree A1
                sql = "SELECT isnull(ug.[UserGroupName],'ยังไม่ได้บันทึกสิทธิ์') as Role_ID"
                sql &= " ,mur.[fullcode64],mur.[bank_code],mur.[group_code],mur.[division_code]"
                sql &= " ,mur.[reg_code],mur.[zone_code],mur.[branch_code]"
                sql &= " ,mur.[unit_code],mur.[sub_unit_code]"
                sql &= " ,right(mur.[costcenter],4) as costcenter,mur.[description3],mur.[description1]"
                sql &= " ,mur.[Affiliation_degree],mur.[degree],mur.[sub_degree]"
                sql &= " ,CASE WHEN muo.fullcode64 is NULL THEN 'false'"
                sql &= " Else 'true' END as ckStatus"
                sql &= " FROM mas_unit_role mur"
                sql &= " LEFT JOIN mas_user_OTH muo"
                sql &= " ON mur.fullcode64 = muo.fullcode64"
                sql &= " left join UserGroup ug"
                sql &= " ON muo.role_id = ug.UserGroupID"
                sql &= " WHERE mur.[fullcode64] = '" & ddldescription1.SelectedValue & "'"
                sql &= " and mur.[degree] = '40'"
                dt = clsCommand.SQL_exec(sql)
                GridViewF.DataSource = dt
                GridViewF.DataBind()

                'หาส่วน degree 50 sub_degree B1/ สำนัก degree 50 sub_degree B3
                sql = "SELECT isnull(ug.[UserGroupName],'ยังไม่ได้บันทึกสิทธิ์') as Role_ID"
                sql &= " ,mur.[fullcode64],mur.[bank_code],mur.[group_code],mur.[division_code]"
                sql &= " ,mur.[reg_code],mur.[zone_code],mur.[branch_code]"
                sql &= " ,mur.[unit_code],mur.[sub_unit_code]"
                sql &= " ,right(mur.[costcenter],4) as costcenter,mur.[description3],mur.[description1]"
                sql &= " ,mur.[Affiliation_degree],mur.[degree],mur.[sub_degree]"
                sql &= " ,CASE WHEN muo.fullcode64 is NULL THEN 'false'"
                sql &= " Else 'true' END as ckStatus"
                sql &= " FROM mas_unit_role mur"
                sql &= " LEFT JOIN mas_user_OTH muo"
                sql &= " ON mur.fullcode64 = muo.fullcode64"
                sql &= " left join UserGroup ug"
                sql &= " ON muo.role_id = ug.UserGroupID"
                sql &= " WHERE mur.[bank_code] = '" & bank_code & "'"
                sql &= " and mur.[group_code] = '" & group_code & "'"
                sql &= " and mur.[division_code] = '" & division_code & "'"
                sql &= " and mur.[reg_code] = '" & reg_code & "'"
                sql &= " and mur.[degree] = '50'"
                dt = clsCommand.SQL_exec(sql)
                GridViewS.DataSource = dt
                GridViewS.DataBind()

                'หา ศูนย์ degree 60 sub_degree C1
                sql = "SELECT isnull(ug.[UserGroupName],'ยังไม่ได้บันทึกสิทธิ์') as Role_ID"
                sql &= " ,mur.[fullcode64],mur.[bank_code],mur.[group_code],mur.[division_code]"
                sql &= " ,mur.[reg_code],mur.[zone_code],mur.[branch_code]"
                sql &= " ,mur.[unit_code],mur.[sub_unit_code]"
                sql &= " ,right(mur.[costcenter],4) as costcenter,mur.[description3],mur.[description1]"
                sql &= " ,mur.[Affiliation_degree],mur.[degree],mur.[sub_degree]"
                sql &= " ,CASE WHEN muo.fullcode64 is NULL THEN 'false'"
                sql &= " Else 'true' END as ckStatus"
                sql &= " FROM mas_unit_role mur"
                sql &= " LEFT JOIN mas_user_OTH muo"
                sql &= " ON mur.fullcode64 = muo.fullcode64"
                sql &= " left join UserGroup ug"
                sql &= " ON muo.role_id = ug.UserGroupID"
                sql &= " WHERE mur.[bank_code] = '" & bank_code & "'"
                sql &= " and mur.[group_code] = '" & group_code & "'"
                sql &= " and mur.[division_code] = '" & division_code & "'"
                sql &= " and mur.[reg_code] = '" & reg_code & "'"
                sql &= " and mur.[degree] = '60'"
                dt = clsCommand.SQL_exec(sql)
                GridViewW.DataSource = dt
                GridViewW.DataBind()

                'หาหน่วย degree 65
                sql = "SELECT isnull(ug.[UserGroupName],'ยังไม่ได้บันทึกสิทธิ์') as Role_ID"
                sql &= " ,mur.[fullcode64],mur.[bank_code],mur.[group_code],mur.[division_code]"
                sql &= " ,mur.[reg_code],mur.[zone_code],mur.[branch_code]"
                sql &= " ,mur.[unit_code],mur.[sub_unit_code]"
                sql &= " ,right(mur.[costcenter],4) as costcenter,mur.[description3],mur.[description1]"
                sql &= " ,mur.[Affiliation_degree],mur.[degree],mur.[sub_degree]"
                sql &= " ,CASE WHEN muo.fullcode64 is NULL THEN 'false'"
                sql &= " Else 'true' END as ckStatus"
                sql &= " FROM mas_unit_role mur"
                sql &= " LEFT JOIN mas_user_OTH muo"
                sql &= " ON mur.fullcode64 = muo.fullcode64"
                sql &= " left join UserGroup ug"
                sql &= " ON muo.role_id = ug.UserGroupID"
                sql &= " WHERE mur.[bank_code] = '" & bank_code & "'"
                sql &= " and mur.[group_code] = '" & group_code & "'"
                sql &= " and mur.[division_code] = '" & division_code & "'"
                sql &= " and mur.[reg_code] = '" & reg_code & "'"
                sql &= " and mur.[degree] = '65'"
                dt = clsCommand.SQL_exec(sql)
                GridViewN.DataSource = dt
                GridViewN.DataBind()

                'หาหน่วยย่อย degree 70
                sql = "SELECT isnull(ug.[UserGroupName],'ยังไม่ได้บันทึกสิทธิ์') as Role_ID"
                sql &= " ,mur.[fullcode64],mur.[bank_code],mur.[group_code],mur.[division_code]"
                sql &= " ,mur.[reg_code],mur.[zone_code],mur.[branch_code]"
                sql &= " ,mur.[unit_code],mur.[sub_unit_code]"
                sql &= " ,right(mur.[costcenter],4) as costcenter,mur.[description3],mur.[description1]"
                sql &= " ,mur.[Affiliation_degree],mur.[degree],mur.[sub_degree]"
                sql &= " ,CASE WHEN muo.fullcode64 is NULL THEN 'false'"
                sql &= " Else 'true' END as ckStatus"
                sql &= " FROM mas_unit_role mur"
                sql &= " LEFT JOIN mas_user_OTH muo"
                sql &= " ON mur.fullcode64 = muo.fullcode64"
                sql &= " left join UserGroup ug"
                sql &= " ON muo.role_id = ug.UserGroupID"
                sql &= " WHERE mur.[bank_code] = '" & bank_code & "'"
                sql &= " and mur.[group_code] = '" & group_code & "'"
                sql &= " and mur.[division_code] = '" & division_code & "'"
                sql &= " and mur.[reg_code] = '" & reg_code & "'"
                sql &= " and mur.[degree] = '70'"
                dt = clsCommand.SQL_exec(sql)
                GridViewY.DataSource = dt
                GridViewY.DataBind()

            End If
        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
        End Try
    End Sub
#End Region

#Region "Event GridView"
    'Protected Sub GridViewF_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles GridViewF.PageIndexChanging
    '    GridViewF.PageIndex = e.NewPageIndex
    '    search()
    'End Sub
    'Protected Sub GridViewS_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles GridViewS.PageIndexChanging
    '    GridViewS.PageIndex = e.NewPageIndex
    '    search()
    'End Sub
    'Protected Sub GridViewW_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles GridViewW.PageIndexChanging
    '    GridViewW.PageIndex = e.NewPageIndex
    '    search()
    'End Sub
    'Protected Sub GridViewN_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles GridViewN.PageIndexChanging
    '    GridViewN.PageIndex = e.NewPageIndex
    '    search()
    'End Sub
    'Protected Sub GridViewY_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles GridViewY.PageIndexChanging
    '    GridViewY.PageIndex = e.NewPageIndex
    '    search()
    'End Sub

    Private Sub GridViewF_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridViewF.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Attributes.Add("onmouseover", "MouseEvents(this, event)")
            e.Row.Attributes.Add("onmouseout", "MouseEvents(this, event)")
        End If
    End Sub
    Private Sub GridViewS_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridViewS.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Attributes.Add("onmouseover", "MouseEvents(this, event)")
            e.Row.Attributes.Add("onmouseout", "MouseEvents(this, event)")
        End If
    End Sub
    Private Sub GridViewW_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridViewW.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Attributes.Add("onmouseover", "MouseEvents(this, event)")
            e.Row.Attributes.Add("onmouseout", "MouseEvents(this, event)")
        End If
    End Sub
    Private Sub GridViewN_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridViewN.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Attributes.Add("onmouseover", "MouseEvents(this, event)")
            e.Row.Attributes.Add("onmouseout", "MouseEvents(this, event)")
        End If
    End Sub
    Private Sub GridViewY_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridViewY.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Attributes.Add("onmouseover", "MouseEvents(this, event)")
            e.Row.Attributes.Add("onmouseout", "MouseEvents(this, event)")
        End If
    End Sub
#End Region

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If ddldescription1.SelectedValue = "0" Then
            lblError.Text = "กรุณาเลือกรายการ"
            dmsg.Visible = True
            Exit Sub
        Else
            Dim sql As String = ""
            Dim result As String = ""
            Dim ck As New CheckBox
            Try
                'gvf
                For i As Integer = 0 To GridViewF.Rows.Count - 1
                    ck = GridViewF.Rows(i).FindControl("ckF")
                    If ck.Checked = True Then
                        sql = "DELETE FROM mas_user_OTH"
                        sql &= " WHERE fullcode64 = '" & GridViewF.Rows(i).Cells(2).Text & "';"
                        sql &= " INSERT INTO mas_user_OTH"
                        sql &= " ([Role_ID]"
                        sql &= " ,[fullcode64],[bank_code],[group_code],[division_code]"
                        sql &= " ,[reg_code],[zone_code],[branch_code]"
                        sql &= " ,[unit_code],[sub_unit_code]"
                        sql &= " ,[costcenter],[description3],[description1]"
                        sql &= " ,[Affiliation_degree],[degree],[sub_degree])"
                        sql &= " select 'F' as Role_ID"
                        sql &= " ,[fullcode64],[bank_code],[group_code],[division_code]"
                        sql &= " ,[reg_code],[zone_code],[branch_code]"
                        sql &= " ,[unit_code],[sub_unit_code]"
                        sql &= " ,[costcenter],[description3],[description1]"
                        sql &= " ,[Affiliation_degree],[degree],[sub_degree]"
                        sql &= " FROM mas_unit_role"
                        sql &= " WHERE fullcode64 = '" & GridViewF.Rows(i).Cells(2).Text & "';"
                        clsCommand.SQL_cmd2(sql)
                    Else
                        sql = "DELETE FROM mas_user_OTH"
                        sql &= " WHERE fullcode64 = '" & GridViewF.Rows(i).Cells(2).Text & "'"
                        clsCommand.SQL_cmd2(sql)
                    End If
                Next

                'gvs
                For i As Integer = 0 To GridViewS.Rows.Count - 1
                    ck = GridViewS.Rows(i).FindControl("ckS")
                    If ck.Checked = True Then
                        sql = "DELETE FROM mas_user_OTH"
                        sql &= " WHERE fullcode64 = '" & GridViewS.Rows(i).Cells(2).Text & "';"
                        sql &= " INSERT INTO mas_user_OTH"
                        sql &= " ([Role_ID]"
                        sql &= " ,[fullcode64],[bank_code],[group_code],[division_code]"
                        sql &= " ,[reg_code],[zone_code],[branch_code]"
                        sql &= " ,[unit_code],[sub_unit_code]"
                        sql &= " ,[costcenter],[description3],[description1]"
                        sql &= " ,[Affiliation_degree],[degree],[sub_degree])"
                        sql &= " select"
                        'degree 50 sub_degree B1 ส่วน
                        If GridViewS.Rows(i).Cells(7).Text = "50" And GridViewS.Rows(i).Cells(8).Text = "B1" Then
                            sql &= " 'S' as Role_ID"
                            'degree 50 sub_degree B3 สำนัก
                        ElseIf GridViewS.Rows(i).Cells(7).Text = "50" And GridViewS.Rows(i).Cells(8).Text = "B3" Then
                            sql &= " 'Q' as Role_ID"
                        Else
                            lblError.Text = "error:to save ส่วน/สำนัก"
                            dmsg.Visible = True
                            Exit Sub
                        End If
                        sql &= " ,[fullcode64],[bank_code],[group_code],[division_code]"
                        sql &= " ,[reg_code],[zone_code],[branch_code]"
                        sql &= " ,[unit_code],[sub_unit_code]"
                        sql &= " ,[costcenter],[description3],[description1]"
                        sql &= " ,[Affiliation_degree],[degree],[sub_degree]"
                        sql &= " FROM mas_unit_role"
                        sql &= " WHERE fullcode64 = '" & GridViewS.Rows(i).Cells(2).Text & "'"
                        clsCommand.SQL_cmd2(sql)
                    Else
                        sql = "DELETE FROM mas_user_OTH"
                        sql &= " WHERE fullcode64 = '" & GridViewS.Rows(i).Cells(2).Text & "'"
                        clsCommand.SQL_cmd2(sql)
                    End If
                Next

                'gvw
                For i As Integer = 0 To GridViewW.Rows.Count - 1
                    ck = GridViewW.Rows(i).FindControl("ckW")
                    If ck.Checked = True Then
                        sql = "DELETE FROM mas_user_OTH"
                        sql &= " WHERE fullcode64 = '" & GridViewW.Rows(i).Cells(2).Text & "';"
                        sql &= " INSERT INTO mas_user_OTH"
                        sql &= " ([Role_ID]"
                        sql &= " ,[fullcode64],[bank_code],[group_code],[division_code]"
                        sql &= " ,[reg_code],[zone_code],[branch_code]"
                        sql &= " ,[unit_code],[sub_unit_code]"
                        sql &= " ,[costcenter],[description3],[description1]"
                        sql &= " ,[Affiliation_degree],[degree],[sub_degree])"
                        sql &= " select 'W' as Role_ID"
                        sql &= " ,[fullcode64],[bank_code],[group_code],[division_code]"
                        sql &= " ,[reg_code],[zone_code],[branch_code]"
                        sql &= " ,[unit_code],[sub_unit_code]"
                        sql &= " ,[costcenter],[description3],[description1]"
                        sql &= " ,[Affiliation_degree],[degree],[sub_degree]"
                        sql &= " FROM mas_unit_role"
                        sql &= " WHERE fullcode64 = '" & GridViewW.Rows(i).Cells(2).Text & "'"
                        clsCommand.SQL_cmd2(sql)
                    Else
                        sql = "DELETE FROM mas_user_OTH"
                        sql &= " WHERE fullcode64 = '" & GridViewW.Rows(i).Cells(2).Text & "'"
                        clsCommand.SQL_cmd2(sql)
                    End If
                Next

                'gvn
                For i As Integer = 0 To GridViewN.Rows.Count - 1
                    ck = GridViewN.Rows(i).FindControl("ckN")
                    If ck.Checked = True Then
                        sql = "DELETE FROM mas_user_OTH"
                        sql &= " WHERE fullcode64 = '" & GridViewN.Rows(i).Cells(2).Text & "';"
                        sql &= " INSERT INTO mas_user_OTH"
                        sql &= " ([Role_ID]"
                        sql &= " ,[fullcode64],[bank_code],[group_code],[division_code]"
                        sql &= " ,[reg_code],[zone_code],[branch_code]"
                        sql &= " ,[unit_code],[sub_unit_code]"
                        sql &= " ,[costcenter],[description3],[description1]"
                        sql &= " ,[Affiliation_degree],[degree],[sub_degree])"
                        sql &= " select 'N' as Role_ID"
                        sql &= " ,[fullcode64],[bank_code],[group_code],[division_code]"
                        sql &= " ,[reg_code],[zone_code],[branch_code]"
                        sql &= " ,[unit_code],[sub_unit_code]"
                        sql &= " ,[costcenter],[description3],[description1]"
                        sql &= " ,[Affiliation_degree],[degree],[sub_degree]"
                        sql &= " FROM mas_unit_role"
                        sql &= " WHERE fullcode64 = '" & GridViewN.Rows(i).Cells(2).Text & "'"
                        clsCommand.SQL_cmd2(sql)
                    Else
                        sql = "DELETE FROM mas_user_OTH"
                        sql &= " WHERE fullcode64 = '" & GridViewN.Rows(i).Cells(2).Text & "'"
                        clsCommand.SQL_cmd2(sql)
                    End If
                Next

                'gvy
                For i As Integer = 0 To GridViewY.Rows.Count - 1
                    ck = GridViewY.Rows(i).FindControl("ckY")
                    If ck.Checked = True Then
                        sql = "DELETE FROM mas_user_OTH"
                        sql &= " WHERE fullcode64 = '" & GridViewY.Rows(i).Cells(2).Text & "';"
                        sql &= " INSERT INTO mas_user_OTH"
                        sql &= " ([Role_ID]"
                        sql &= " ,[fullcode64],[bank_code],[group_code],[division_code]"
                        sql &= " ,[reg_code],[zone_code],[branch_code]"
                        sql &= " ,[unit_code],[sub_unit_code]"
                        sql &= " ,[costcenter],[description3],[description1]"
                        sql &= " ,[Affiliation_degree],[degree],[sub_degree])"
                        sql &= " select 'Y' as Role_ID"
                        sql &= " ,[fullcode64],[bank_code],[group_code],[division_code]"
                        sql &= " ,[reg_code],[zone_code],[branch_code]"
                        sql &= " ,[unit_code],[sub_unit_code]"
                        sql &= " ,[costcenter],[description3],[description1]"
                        sql &= " ,[Affiliation_degree],[degree],[sub_degree]"
                        sql &= " FROM mas_unit_role"
                        sql &= " WHERE fullcode64 = '" & GridViewY.Rows(i).Cells(2).Text & "'"
                        clsCommand.SQL_cmd2(sql)
                    Else
                        sql = "DELETE FROM mas_user_OTH"
                        sql &= " WHERE fullcode64 = '" & GridViewY.Rows(i).Cells(2).Text & "'"
                        clsCommand.SQL_cmd2(sql)
                    End If
                Next

                cls()
                lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว"
                dmsg.Visible = True
            Catch ex As Exception
                cls()
                lblError.Text = ex.Message
                dmsg.Visible = True
            End Try
        End If
    End Sub
    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        cls()
    End Sub
End Class
