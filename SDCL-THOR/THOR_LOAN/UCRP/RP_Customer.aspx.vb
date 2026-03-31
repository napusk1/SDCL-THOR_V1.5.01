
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
            clear_screen()
            Session("rp_cus_cif") = ""
        End If




    End Sub
    Public Sub clear_screen()
        ddl_search.SelectedValue = "0"
        txt_cif.ReadOnly = True
    End Sub
    Protected Sub btn_show_RP_Click(sender As Object, e As EventArgs) Handles btn_show_RP.Click

        If ddl_search.SelectedValue <> "0" Then
            If txt_cif.Text.Trim = "" Then
                ErrorMessage_error(Me, "", "กรุณาระบุ CIF", "", "error")
                Exit Sub
            End If

        End If

        If check_exist_data() Then
            ErrorMessage_error(Me, "", "ไม่พบข้อมูลลูกค้า", "", "error")
            Exit Sub
        End If
        Session("rp_cus_search_by") = ddl_search.SelectedValue.ToString
        Session("rp_cus_cif") = txt_cif.Text
        Dim url As String = "../UCRP/RP_Customer_Show.aspx"
        Dim s As String = "window.open('" & url + "', 'popup_window', 'scrollbars=yes,titlebar=yes,status=no,toolbar=no,menubar=no,left=0px,top=0px,width=' + window.screen.width + ',height=' + window.screen.height + ',resizable=no');"
        ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)
    End Sub
    Public Function check_exist_data() As Boolean
        Dim strsql As [String] = "Select   " &
                                    "ISNULL(CIF,'') CIF " &
                                    "from THOR_CIFInfo  " &
                                    "where 1 = 1  "

        If ddl_search.SelectedValue = "1" Then
            strsql += " and CIF = @CIF "
        End If

        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@CIF", txt_cif.Text)


        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            Return False
        Else
            Return True
        End If

    End Function

    Protected Sub ddl_search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_search.SelectedIndexChanged
        If ddl_search.SelectedValue = "0" Then
            txt_cif.ReadOnly = True

        Else
            txt_cif.ReadOnly = False
        End If
        txt_cif.Text = ""
    End Sub
    Protected Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        clear_screen()
    End Sub
End Class
