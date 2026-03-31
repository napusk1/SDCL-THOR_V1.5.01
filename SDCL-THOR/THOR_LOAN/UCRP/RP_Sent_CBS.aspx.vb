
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

            txtdate_start.Text = CStr(Utility.clscheckDatetime.ConvertDateToShow(Date.Now.Date))
            txtdate_end.Text = CStr(Utility.clscheckDatetime.ConvertDateToShow(Date.Now.Date))

        End If

        txtdate_start.Attributes.Add("readonly", "readonly")
        txtdate_start.BackColor = System.Drawing.Color.White
        txtdate_end.Attributes.Add("readonly", "readonly")
        txtdate_end.BackColor = System.Drawing.Color.White


    End Sub
    Protected Sub btn_show_RP_Click(sender As Object, e As EventArgs) Handles btn_show_RP.Click
        If check_for_show() Then
            ErrorMessage_error(Me, "", "ช่องวันที่เข้าใช้ระบบ ต้องมีค่าน้อยกว่าหรือเท่ากับช่องถึงวันที่", "", "error")
            Exit Sub
        End If
        If check_exist_data() Then
            ErrorMessage_error(Me, "", "ไม่มีข้อมูลรายงานข้อมูลอัตราดอกเบี้ยที่นำส่งให้ระบบงาน CBS ในช่วงวันที่ ที่ท่านเลือก", "", "error")
            Exit Sub
        End If
        Session("RP_sent_CBS_date_start") = Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_start.Text))
        Session("RP_sent_CBS_date_end") = Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_end.Text))
        Session("RP_sent_CBS_date_start_toshow") = txtdate_start.Text
        Session("RP_sent_CBS_date_end_toshow") = txtdate_end.Text
        Dim url As String = "../UCRP/RP_Sent_CBS_Show.aspx"
        Dim s As String = "window.open('" & url + "', 'popup_window', 'scrollbars=yes,titlebar=yes,status=no,toolbar=no,menubar=no,left=0px,top=0px,width=' + window.screen.width + ',height=' + window.screen.height + ',resizable=no');"
        ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)
    End Sub
    Private Function check_for_show() As Boolean
        Dim start_date As String = Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_start.Text))
        Dim end_date As String = Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_end.Text))
        If CInt(start_date) > CInt(end_date) Then
            Return True
        Else
            Return False
        End If


    End Function
    Public Function check_exist_data() As Boolean
        Dim strsql As [String] = "Select    " &
                                "ISNULL(a.TranDate,'') TranDate1,      " &
                                "case when  a.TranDate is null      " &
                                "then ''      " &
                                "else right(isnull(a.TranDate,''),2)+'/'+SUBSTRING(isnull(a.TranDate,''),5,2)+'/'+LEFT(isnull(a.TranDate,''),4) end as TranDate, " &
                                "ISNULL(b.CIF,'') CIF, " &
                                "ISNULL(b.AccountNo,'') AccountNo, " &
                                "ISNULL(b.AccountName,'') AccountName, " &
                                "ISNULL(a.RateToCBS,0) RateToCBS " &
                                "from THOR_Compound a  " &
                                "left join THOR_AccInfo b " &
                                "on a.AccountNo = b.AccountNo " &
                                "where a.TranDate >= @TranDate1 " &
                                "and a.TranDate <= @TranDate2 " &
                                "order by TranDate1,AccountName "


        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        param(0) = New SqlParameter("@TranDate1", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_start.Text)))
        param(1) = New SqlParameter("@TranDate2", Utility.clscheckDatetime.ConvertDateDBTh(CDate(txtdate_end.Text)))


        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            Return False
        Else
            Return True
        End If

    End Function
End Class
