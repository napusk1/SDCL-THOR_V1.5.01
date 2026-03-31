
Imports System.Data
Imports System.IO
Imports System.Windows.Forms

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Dim error_log_Calc_Rate_CBS As String = ConfigurationSettings.AppSettings("Log_Error_Calc_Rate_CBS")
    Dim error_log_Holiday As String = ConfigurationSettings.AppSettings("Log_Error_Holiday")
    Dim error_log_mng_THOR_CompRateInfo As String = ConfigurationSettings.AppSettings("Log_Error_mng_THOR_CompRateInfo")
    Dim error_log_PaymentDate As String = ConfigurationSettings.AppSettings("Log_Error_PaymentDate")
    Dim trace_log_Calc_Rate_CBS As String = ConfigurationSettings.AppSettings("Log_Trace_Calc_Rate_CBS")
    Dim trace_log_Holiday As String = ConfigurationSettings.AppSettings("Log_Trace_Holiday")
    Dim trace_log_mng_THOR_CompRateInfo As String = ConfigurationSettings.AppSettings("Log_Trace_mng_THOR_CompRateInfo")
    Dim trace_log_PaymentDate As String = ConfigurationSettings.AppSettings("Log_Trace_PaymentDate")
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

            txtdate_start.Text = Date.Now.Date
        End If
        txtdate_start.Attributes.Add("readonly", "readonly")
    End Sub
    Private Function SortByDate(X As FileInfo, Y As FileInfo) As Integer
        Return Y.CreationTime.CompareTo(X.CreationTime)
    End Function
    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)
        Dim day_1 As Date = CDate(txtdate_start.Text)
        Dim path_year As String = CStr(CInt(day_1.Year) + 543)
        Dim path_month As String = CStr(day_1.Month)

        Dim root_path As String
        If ddl_path.SelectedValue.ToString = "0" And ddl_sub_path.SelectedValue.ToString = "0" Then
            root_path = error_log_Calc_Rate_CBS
        ElseIf ddl_path.SelectedValue.ToString = "0" And ddl_sub_path.SelectedValue.ToString = "1" Then
            root_path = error_log_Holiday
        ElseIf ddl_path.SelectedValue.ToString = "0" And ddl_sub_path.SelectedValue.ToString = "2" Then
            root_path = error_log_mng_THOR_CompRateInfo
        ElseIf ddl_path.SelectedValue.ToString = "0" And ddl_sub_path.SelectedValue.ToString = "3" Then
            root_path = error_log_PaymentDate
        ElseIf ddl_path.SelectedValue.ToString = "1" And ddl_sub_path.SelectedValue.ToString = "0" Then
            root_path = trace_log_Calc_Rate_CBS
        ElseIf ddl_path.SelectedValue.ToString = "1" And ddl_sub_path.SelectedValue.ToString = "1" Then
            root_path = trace_log_Holiday
        ElseIf ddl_path.SelectedValue.ToString = "1" And ddl_sub_path.SelectedValue.ToString = "2" Then
            root_path = trace_log_mng_THOR_CompRateInfo
        ElseIf ddl_path.SelectedValue.ToString = "1" And ddl_sub_path.SelectedValue.ToString = "3" Then
            root_path = trace_log_PaymentDate
        End If

        Dim filePath As String = CType(sender, ImageButton).CommandArgument
        Response.ContentType = ContentType
        Response.AppendHeader("Content-Disposition", ("attachment; filename=" + Path.GetFileName(filePath)))
        Response.WriteFile(root_path + "\" + filePath)
        Response.End()
    End Sub
    Sub listfile_xlsx()
        Dim day_1 As Date = CDate(txtdate_start.Text)
        Dim path_year As String = CStr(CInt(day_1.Year) + 543)
        Dim path_month As String = CStr(day_1.Month)

        Dim root_path As String
        If ddl_path.SelectedValue.ToString = "0" And ddl_sub_path.SelectedValue.ToString = "0" Then
            root_path = error_log_Calc_Rate_CBS
        ElseIf ddl_path.SelectedValue.ToString = "0" And ddl_sub_path.SelectedValue.ToString = "1" Then
            root_path = error_log_Holiday
        ElseIf ddl_path.SelectedValue.ToString = "0" And ddl_sub_path.SelectedValue.ToString = "2" Then
            root_path = error_log_mng_THOR_CompRateInfo
        ElseIf ddl_path.SelectedValue.ToString = "0" And ddl_sub_path.SelectedValue.ToString = "3" Then
            root_path = error_log_PaymentDate
        ElseIf ddl_path.SelectedValue.ToString = "1" And ddl_sub_path.SelectedValue.ToString = "0" Then
            root_path = trace_log_Calc_Rate_CBS
        ElseIf ddl_path.SelectedValue.ToString = "1" And ddl_sub_path.SelectedValue.ToString = "1" Then
            root_path = trace_log_Holiday
        ElseIf ddl_path.SelectedValue.ToString = "1" And ddl_sub_path.SelectedValue.ToString = "2" Then
            root_path = trace_log_mng_THOR_CompRateInfo
        ElseIf ddl_path.SelectedValue.ToString = "1" And ddl_sub_path.SelectedValue.ToString = "3" Then
            root_path = trace_log_PaymentDate
        End If

        Dim di As DirectoryInfo = New DirectoryInfo(Server.MapPath(root_path))
        Dim files As List(Of FileInfo)
        Try
            files = di.GetFiles().ToList()
            files.Sort(AddressOf SortByDate)


            'files.OrderBy(Function(f) f.CreationTime)
            'files.OrderBy(Function(F) F.CreationTime)



            lblrow.Text = "จำนวน " + String.Format("{0:#,##0}", di.EnumerateFiles().Count()) + " รายการ"
        Catch ex As Exception

        End Try

        GridView1.DataSource = files
        GridView1.DataBind()

    End Sub

    Protected Sub GridView1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GridView1.PageIndexChanging

        GridView1.PageIndex = e.NewPageIndex
        listfile_xlsx()
    End Sub
    Protected Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        listfile_xlsx()
    End Sub
End Class
