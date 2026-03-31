
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports ClosedXML.Excel
Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    'เปลี่ยนเฉพาะ conStr ให้สอดคล้องกับ Web.config
    Public con As String = ConfigurationManager.ConnectionStrings("AppConnectionString").ConnectionString
    'แสดงชื่อฐานข้อมูลที่ Setting ไว้ใน web.config
    Public Builder As SqlConnectionStringBuilder = New SqlConnectionStringBuilder(con)
    Public Database As String = Builder.InitialCatalog 'ตัวแปรเก็บชื่อฐานข้อมูล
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

        If Not IsPostBack Then
            lblDB.Text = Database 'แสดงชื่อฐานข้อมูล
            Me.BindGrid() 'แสดงตารางทั้งหมดที่อยู่ในฐานข้อมูล
        End If

    End Sub
    Public Function TableBackup(ByVal table1 As String)

        Using con1 As New SqlConnection(con)
            Using cmd As New SqlCommand("SELECT * FROM  " & table1 & "")
                Using da As New SqlDataAdapter()
                    Dim dt As New DataTable()
                    cmd.CommandType = CommandType.Text
                    cmd.Connection = con1
                    da.SelectCommand = cmd
                    da.Fill(dt)

                    Return dt

                End Using
            End Using
        End Using
    End Function

    Protected Sub btnBackup_Click(sender As Object, e As EventArgs) Handles btnBackup.Click
        Dim SelectTable As String 'ตัวแปรเก็บชื่อตาราง

        Dim ds As New DataSet()

        For Each grow As GridViewRow In dgv.Rows

            Dim chk As CheckBox = DirectCast(grow.FindControl("ItemCheckBox"), CheckBox) 'checkbox ใน dgv

            If chk.Checked Then


                SelectTable = (grow.Cells(2).Text) 'ชื่อตารางที่เลือก
                Dim dt As New DataTable(SelectTable)
                dt = TableBackup(SelectTable) 'เรียกใช้งาน Function เพื่อ Query ข้อมูลของตารางที่เลือก
                dt.TableName = SelectTable

                ds.Tables.Add(dt)


            End If

        Next

        '------------------------------Generate ข้อมูลที่ได้เป็น Excel File------------------------------

        If ds.Tables.Count <= 0 Then 'ตรวจสอบใน dataset ว่ามี datatable หรือไม่
            Page.RegisterClientScriptBlock("OnLoad", "<script>alert('กรุณาเลือก Table ที่ต้องการจะ Backup ข้อมูล')</script>")
            Exit Sub
        Else 'ถ้าใน dataset มี datatable ให้ Generate Excel File
            Using wb As New XLWorkbook()
                wb.Worksheets.Add(ds)
                wb.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                wb.Style.Font.Bold = True

                Response.Clear()
                Response.Buffer = True
                Response.Charset = ""
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"

                'ชื่อไฟล์ Excel ตัวอย่าง BackupExample.xlsx
                Response.AddHeader("content-disposition", "attachment;filename= Backup_THOR.xlsx")

                Using MyMemoryStream As New MemoryStream()
                    wb.SaveAs(MyMemoryStream)
                    MyMemoryStream.WriteTo(Response.OutputStream)

                    Response.Flush()
                    Response.[End]()
                End Using
            End Using

        End If



    End Sub

    Protected Sub dgv_SelectedIndexChanged(sender As Object, e As EventArgs) Handles dgv.SelectedIndexChanged

    End Sub
    Public Overrides Sub VerifyRenderingInServerForm(ByVal control As Control)
    End Sub
    Private Sub dgv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles dgv.PageIndexChanging
        Me.dgv.PageIndex = e.NewPageIndex
        Me.dgv.SelectedIndex = Nothing
        Me.BindGrid() 'เรียกใช้ Function แสดงตารางทั้งหมดในฐานข้อมูลเมื่อมีการกดเปลี่ยนหน้า

    End Sub
    Public Sub BindGrid()
        Using con1 As New SqlConnection(con)
            Using cmd As New SqlCommand()
                'sql แสดงตารางทั้งหมดในฐานข้อมูล
                cmd.CommandText = "SELECT TABLE_NAME as Tablename FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' order by Tablename"


                cmd.Connection = con1

                Using sda As New SqlDataAdapter()

                    sda.SelectCommand = cmd
                    Using dt As New DataTable()
                        sda.Fill(dt)

                        If dt.Rows.Count > 0 Then


                            dgv.DataSource = dt 'datagridview
                            dgv.DataBind()
                            btnBackup.Visible = True 'ปุ่ม Backup

                        Else

                            btnBackup.Visible = False 'ปุ่ม Backup

                            Page.RegisterClientScriptBlock("OnLoad", "<script>alert('ฐานข้อมูลนี้ยังไม่มี Table')</script>")
                            dgv.DataSource = dt
                            dgv.DataBind()
                        End If



                    End Using
                End Using








            End Using
        End Using
    End Sub

End Class
