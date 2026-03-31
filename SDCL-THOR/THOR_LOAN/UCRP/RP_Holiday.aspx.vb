
Imports System.Data.SqlClient

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Public Sub ErrorMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,}).then(function() {window.location = '" + url + "';});", True)

    End Sub

    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub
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

        End If


        If Not Me.IsPostBack Then
            init_ddl_year()

        End If




    End Sub
    Protected Sub btn_show_RP_Click(sender As Object, e As EventArgs) Handles btn_show_RP.Click
        If check_exist_data() Then
            ErrorMessage_error(Me, "", "ไม่มีข้อมูลวันหยุดในปีที่ท่านเลือก", "", "error")
            Exit Sub
        End If
        Session("year_holiday") = ddl_ho_year.SelectedValue.ToString
        Dim url As String = "../UCRP/RP_Holiday_Show.aspx"
        Dim s As String = "window.open('" & url + "', 'popup_window', 'scrollbars=yes,titlebar=yes,status=no,toolbar=no,menubar=no,left=0px,top=0px,width=' + window.screen.width + ',height=' + window.screen.height + ',resizable=no');"
        ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)
    End Sub
    Public Function check_exist_data() As Boolean
        Dim strsql As [String] = "Select   " &
                                         "case when  HO_date is null     " &
                                        "then ''     " &
                                        "else right(isnull(HO_date,''),2)+'/'+SUBSTRING(isnull(HO_date,''),5,2)+'/'+LEFT(isnull(HO_date,''),4) end as HO_date1    " &
                                        "from tbl_holidays " &
                                        "where LEFT(HO_date,4)= @HO_date " &
                                        "order by HO_date "


        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@HO_date", ddl_ho_year.SelectedValue.ToString)


        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            Return False
        Else
            Return True
        End If

    End Function
    Private Sub init_ddl_year()
        Dim strsql As [String] = "Select   distinct " &
                                "LEFT(HO_date,4) HO_date    " &
                                "from tbl_holidays  order by LEFT(HO_date,4)   "




        Dim dt As New Data.DataTable



        dt = Utility.DatabaseConn.getData(strsql)


        ddl_ho_year.Items.Clear()
        '*** Default Value ***'
        'ddl_subtype_loan.Items.Add(New ListItem("=====กรุณาเลือก=====", ""))
        For Each datar In dt.Rows
            ddl_ho_year.Items.Add(New ListItem(datar.Item("HO_date").ToString(), datar.Item("HO_date").ToString()))
        Next
    End Sub
End Class
