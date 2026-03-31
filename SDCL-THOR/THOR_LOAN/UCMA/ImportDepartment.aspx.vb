Imports System.IO
Imports System.Data
Imports System.Threading
Imports System.Data.SqlClient

Partial Class UCMA_ImportDepartment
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
            cls()
        End If
    End Sub


    Private Sub cls()
        lblError.Text = ""
        dmsg.Visible = False
    End Sub


    Protected Sub UploadButton_Click(sender As Object, e As EventArgs) Handles UploadButton.Click

        If FileUpload1.HasFile Then
            Try
                Dim filename As String = Path.GetFileName(FileUpload1.FileName)

                If filename.ToString.ToUpper <> "HRCOMPANYREL.TXT" Then
                    lblError.Text = "ชื่อไฟล์ไม่ถูกต้อง (HRCOMPANYREL.TXT)"
                    dmsg.Visible = True
                    Exit Sub
                Else
                    FileUpload1.SaveAs(Server.MapPath("~/UCMA/DepartmentHR/") & filename)
                    'lblError.Text = "Upload status: File uploaded!"
                    'dmsg.Visible = True

                    'Create a DataTable.
                    Dim dt As New DataTable()
                    dt.Columns.AddRange(New DataColumn(14) {New DataColumn("fullcode64", GetType(String)), New DataColumn("bank_code", GetType(String)), New DataColumn("group_code", GetType(String)), New DataColumn("division_code", GetType(String)), New DataColumn("reg_code", GetType(String)), New DataColumn("zone_code", GetType(String)), New DataColumn("branch_code", GetType(String)), New DataColumn("unit_code", GetType(String)), New DataColumn("sub_unit_code", GetType(String)), New DataColumn("costcenter", GetType(String)), New DataColumn("description3", GetType(String)), New DataColumn("description1", GetType(String)), New DataColumn("Affiliation_degree", GetType(String)), New DataColumn("degree", GetType(String)), New DataColumn("sub_degree", GetType(String))})

                    'Read the contents of CSV file.
                    ' Dim csvDataList As List(Of String) = File.ReadAllLines(Server.MapPath("~/UCMA/DepartmentHR/") & filename).Skip(1).ToList()
                    Dim csvData As String = File.ReadAllText(Server.MapPath("~/UCMA/DepartmentHR/") & filename, Encoding.GetEncoding(874))

                    'Execute a loop over the rows.
                    For Each row As String In csvData.Split(ControlChars.Lf)
                        If Not String.IsNullOrEmpty(row) Then
                            dt.Rows.Add()

                            Dim i As Integer = 0
                            'Execute a loop over the columns.
                            For Each cell As String In row.Split("|")
                                If i = 0 Then
                                    If cell.Trim.ToString = "" Then

                                    End If
                                End If
                                dt.Rows(dt.Rows.Count - 1)(i) = cell
                                i += 1
                                If i = 15 Then
                                    Exit For
                                End If
                            Next
                        End If
                    Next

                    'insert data
                    Dim result1 As String = ""
                    Dim result2 As String = ""
                    Dim result3 As String = ""
                    Dim result4 As String = ""
                    Dim result5 As String = ""
                    Dim dtre As DataTable = clsCommand.SQL_exec("select * from mas_unit_role")
                    Try
                        clsCommand.SQL_cmd2("Delete from mas_unit_role")
                        result1 = clsCommand.sql_bulk(dt)
                        clsCommand.SQL_cmd2("delete From mas_unit_role Where Left(fullcode64, 5) = 'Total'")
                        clsCommand.SQL_cmd2("delete From mas_unit_role Where bank_code Is null")

                        'cleaning mas_user_OTH who not in new department
                        result2 = clsCommand.SQL_cmd2("DELETE FROM mas_user_OTH" &
                                            " WHERE fullcode64 not in" &
                                            " (" &
                                            " SELECT fullcode64 FROM mas_unit_role" &
                                            " )")

                        Dim sql As String = ""
                        Dim dtck As Data.DataTable = Nothing
                        Dim SQLinsert As String = ""
                        Dim SQLupdate As String = ""

                        'update mas_region
                        SQLupdate = " UPDATE"
                        SQLupdate &= "    mas_region"
                        SQLupdate &= " SET"
                        SQLupdate &= "    mas_region.reg_name = mas_unit_role.description1"
                        SQLupdate &= " FROM"
                        SQLupdate &= "    mas_region"
                        SQLupdate &= " INNER JOIN"
                        SQLupdate &= "    mas_unit_role"
                        SQLupdate &= " ON"
                        SQLupdate &= "    mas_region.cost_center = right(mas_unit_role.costcenter,4)"
                        SQLupdate &= " where mas_unit_role.description1 like 'ธนาคารออมสินภาค%';"
                        result3 = clsCommand.SQL_cmd2(SQLupdate)

                        dtck = Nothing
                        SQLinsert = ""
                        SQLupdate = ""
                        '===============================================================================

                        'update mas_zone
                        sql = " select ' INSERT INTO mas_zone (zone_code,zone_name,reg_code) VALUES ('''"
                        sql &= " + BB.zone_code + ''',''' + BB.zone_name + ''',''' +  BB.reg_code + ''');' "
                        sql &= " as txt"
                        sql &= " from"
                        sql &= " ( "
                        sql &= " SELECT fullcode64 "
                        sql &= " ,(SELECT g.reg_code from mas_unit_role r"
                        sql &= " inner join mas_region g"
                        sql &= " on right(r.costcenter,4) = g.cost_center "
                        sql &= " where r.reg_code = aa.reg_code "
                        sql &= " AND r.zone_code = '00000000' and r.branch_code = '00000000'"
                        sql &= " AND r.unit_code = '00000000' and r.sub_unit_code = '00000000' ) as reg_code"
                        sql &= " ,right(costcenter,4) as zone_code, description1 as zone_name"
                        sql &= " FROM mas_unit_role aa "
                        sql &= " WHERE description1 like 'ธนาคารออมสินเขต%'"
                        sql &= " AND right(costcenter,4) not in"
                        sql &= " (SELECT zone_code from mas_zone) "
                        sql &= " ) BB "
                        dtck = clsCommand.SQL_exec(sql)

                        If dtck.Rows.Count > 0 Then
                            For i As Integer = 0 To dtck.Rows.Count - 1
                                SQLinsert &= dtck.Rows(i).Item("txt").ToString
                            Next
                        End If

                        SQLupdate = " UPDATE"
                        SQLupdate &= "    mas_zone"
                        SQLupdate &= " SET"
                        SQLupdate &= "    mas_zone.zone_name = mas_unit_role.description1"
                        SQLupdate &= " FROM"
                        SQLupdate &= "    mas_zone"
                        SQLupdate &= " INNER JOIN"
                        SQLupdate &= "    mas_unit_role"
                        SQLupdate &= " ON"
                        SQLupdate &= "    mas_zone.zone_code = right(mas_unit_role.costcenter,4)"
                        SQLupdate &= " where mas_unit_role.description1 like 'ธนาคารออมสินเขต%';"

                        result4 = clsCommand.SQL_cmd2(SQLinsert & SQLupdate)

                        dtck = Nothing
                        SQLinsert = ""
                        SQLupdate = ""
                        '===============================================================================

                        'update mas_branch
                        sql = " select ' INSERT INTO mas_branch (reg_code,zone_code,branch_code,branch_name) VALUES ('''"
                        sql &= " + BB.reg_code + ''',''' + BB.zone_code + ''',''' +  BB.branch_code + ''',''' + BB.branch_name + ''');' "
                        sql &= " as txt"
                        sql &= " from"
                        sql &= " ( "
                        sql &= " SELECT fullcode64 "
                        sql &= " ,(SELECT g.reg_code from mas_unit_role r"
                        sql &= " inner join mas_region g"
                        sql &= " on right(r.costcenter,4) = g.cost_center "
                        sql &= " where r.reg_code = aa.reg_code "
                        sql &= " AND r.zone_code = '00000000' and r.branch_code = '00000000'"
                        sql &= " AND r.unit_code = '00000000' and r.sub_unit_code = '00000000' ) as reg_code"
                        sql &= " ,(SELECT right(costcenter,4) from mas_unit_role where reg_code = aa.reg_code"
                        sql &= " AND zone_code = aa.zone_code and branch_code = '00000000'"
                        sql &= " AND unit_code = '00000000' and sub_unit_code = '00000000' ) as zone_code"
                        sql &= " ,right(costcenter,4) as branch_code, description1 as branch_name"
                        sql &= " FROM mas_unit_role aa "
                        sql &= " WHERE description1 like 'ธนาคารออมสินสาขา%'"
                        sql &= " AND right(costcenter,4) not in"
                        sql &= " (SELECT branch_code from mas_branch) "
                        sql &= " ) BB "
                        dtck = clsCommand.SQL_exec(sql)

                        If dtck.Rows.Count > 0 Then
                            For i As Integer = 0 To dtck.Rows.Count - 1
                                SQLinsert &= dtck.Rows(i).Item("txt").ToString
                            Next
                        End If
                        dtck = Nothing
                        SQLupdate = " UPDATE"
                        SQLupdate &= "    mas_branch"
                        SQLupdate &= " SET"
                        SQLupdate &= "    mas_branch.branch_name = mas_unit_role.description1"
                        SQLupdate &= " FROM"
                        SQLupdate &= "    mas_branch"
                        SQLupdate &= " INNER JOIN"
                        SQLupdate &= "    mas_unit_role"
                        SQLupdate &= " ON"
                        SQLupdate &= "    mas_branch.branch_code = right(mas_unit_role.costcenter,4)"
                        SQLupdate &= " where mas_unit_role.description1 like 'ธนาคารออมสินสาขา%';"

                        result5 = clsCommand.SQL_cmd2(SQLinsert & SQLupdate)

                        dtck = Nothing
                        SQLinsert = ""
                        SQLupdate = ""
                        '===============================================================================


                        If ((result1 = "") And (result2 = "") And (result3 = "") And (result4 = "") And (result5 = "")) Then
                            lblError.Text = "นำเข้าข้อมูลเรียบร้อยแล้ว"
                            dmsg.Visible = True
                        End If
                    Catch ex As Exception
                        lblError.Text = ex.Message
                        dmsg.Visible = True
                        clsCommand.sql_bulk(dtre)
                    End Try

                End If
            Catch ex As Exception
                lblError.Text = ex.Message
                dmsg.Visible = True
            End Try
        Else
            lblError.Text = "ไม่พบไฟล์นำเข้า"
            dmsg.Visible = True
        End If
    End Sub

    Private Sub showPercent(ByVal YourPercentage As Integer)
        ' Set your minimum/maximum percentages
        pgb.Attributes("aria-valuemin") = "0"
        pgb.Attributes("aria-valuemax") = "100"
        ' Set the current percentage
        pgb.Attributes("aria-valuenow") = YourPercentage.ToString() 'Should be between 0-100
        ' Set the actual styled width
        pgb.Style("width") = String.Format("{0}%;", YourPercentage)
        ' Display your Label on the Progress bar (as a percentage)
        'pgb.Controls.Add(New LiteralControl(String.Format("{0}%;", YourPercentage)))
        lblpgb.Text = String.Format("{0}%", YourPercentage)
    End Sub

End Class
