
Imports System.Data

Partial Class Menu_Menu
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Dim fn_detail As String = ConfigurationSettings.AppSettings("fn_detail")

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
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
            Try
                If check_batch_control().Rows(0)("ErrorBatch").ToString <> "" Then
                    lbl_warn.Text = "การ Run Batch ไม่สมบูรณ์ โปรดตรวจสอบ Log โดยแสดง Error : " + check_batch_control().Rows(0)("ErrorBatch").ToString
                ElseIf check_batch_control().Rows(0)("ErrorBatch").ToString <> "" Then
                    lbl_warn.Text = "การ Run Batch ทำงานไม่สมบูรณ์ กรุณาตรวจสอบ Log"
                Else

                    lbl_warn.Text = "การ Run Batch ทำงานถูกต้องสมบูรณ์"
                End If
            Catch ex As Exception
                lbl_warn.Text = "การ Run Batch ทำงานถูกต้องสมบูรณ์"
            End Try
            lbl_fn_detail.Text = fn_detail

        End If
    End Sub
    Private Function check_batch_control() As DataTable
        Dim sqlstr1 As String = ""
        Dim dt1 As DataTable = Nothing

        sqlstr1 = "select ISNULL(WorkStatus,'') WorkStatus,ISNULL(ErrorBatch,'') ErrorBatch  from THOR_BatchDataControl "

        dt1 = Utility.DatabaseConn.getData(sqlstr1)


        Return dt1
    End Function
End Class
