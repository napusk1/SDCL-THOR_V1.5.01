
Partial Class UCMA_ManageData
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

#Region "Page Load"

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        If IsNothing(Session("USER")) Then
            Session("ERROR") = "หมดเวลากรุณา Login ใหม่"
            Response.Redirect("~/SignInPage.aspx")
            Return
        Else
            oUser = Session("USER")
            If (oUser.LoginName.ToString.ToUpper <> System.Configuration.ConfigurationManager.AppSettings("sysUSER1").ToString.ToUpper) Then
                If (oUser.LoginName.ToString.ToUpper <> System.Configuration.ConfigurationManager.AppSettings("sysUSER2").ToString.ToUpper) Then
                    Response.Redirect("~/SignInPage.aspx")
                    Return
                End If
            End If
        End If

        If Not IsPostBack Then
            Try
                btnRun.Attributes("disabled") = "disabled"
            Catch ex As Exception
                txtQuery.Text = ""
            End Try

        End If

    End Sub

#End Region

    Sub binddata()
        Dim sql As String = ""
        Dim result As String = ""
        Dim dt As New Data.DataTable

        sql = txtQuery.Text.Trim

        Try
            dt = clsCommand.SQL_exec(sql)

            GridView1.DataSource = dt
            GridView1.DataBind()

            btnRun.Attributes("disabled") = "disabled"
        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
        End Try

    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnRun.Click
        binddata()
    End Sub

    Protected Sub btnCheck_Click(sender As Object, e As EventArgs) Handles btnCheck.Click
        Try
            txtQuery.Text = txtQuery.Text.ToLower.Replace("insert", "")
            txtQuery.Text = txtQuery.Text.ToLower.Replace("delete", "")
            txtQuery.Text = txtQuery.Text.ToLower.Replace("update", "")

            btnRun.Attributes.Remove("disabled")
            lblError.Text = ""
        Catch ex As Exception
            txtQuery.Text = ""
        End Try
    End Sub

    Protected Sub GridView1_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles GridView1.PageIndexChanging
        GridView1.PageIndex = e.NewPageIndex
        binddata()
    End Sub
End Class
