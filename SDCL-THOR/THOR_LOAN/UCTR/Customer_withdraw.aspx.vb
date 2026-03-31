
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing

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
            'If oUser.USRGroup <> "C" And oUser.USRGroup <> "A" Then
            '    Response.Redirect("~/SignInPage.aspx")
            '    Session.Clear()
            '    Return
            'End If

        End If
        lblError.Text = ""
        dmsg.Visible = False
        If Not Me.IsPostBack Then
            'If oUser.USRGroup = "C" Then

            '    Session("add_acc") = 1
            'Else

            '    Session("add_acc") = 0

            'End If

            If Request.QueryString("p") = "b" Then
                bind_data_cif()
                If Session("show_acc") = "1" Then
                    If Session("cus_search_acc") <> "" Then
                        bind_data_acc_search()
                    Else
                        bind_data_acc()
                    End If
                End If
            ElseIf Request.QueryString("p") = "s" Then
                bind_data_cif()
                If Session("show_acc") = "1" Then
                    If Session("cus_search_acc") <> "" Then
                        bind_data_acc_search()
                    Else
                        bind_data_acc()
                    End If
                End If
                'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว "
                'dmsg.Visible = True


            Else
                'cls()
                Session("btn_cus_search") = ""
                Session("cus_search_acc") = ""
                'Session("cus_search_cif") = ""
                Session("cif_for_show_acc") = ""
                Session("show_acc") = ""
                bind_data_cif()
                bind_data_acc()

            End If




        End If


    End Sub
    Public Function bind_data_cif() As String

        Try



            Dim dt_cif As New Data.DataTable
            Dim param As SqlParameter() = New SqlParameter(2) {}


            Dim strsql As [String] = "select  " &
                                "ISNULL(a.CIF,'') CIF, " &
                                "count_acc = isnull((select count(CIF) from THOR_AccInfo where CIF = a.CIF),0), " &
                                "ISNULL(tc.type_cust_desc,'') type_cust_desc, " &
                                "case  when (select CusType from THOR_CIFInfo where CIF = a.CIF) = '1' then  " &
                                "ISNULL(a.CusTitle,'') +' '+ISNULL(a.CusName,'') +' '+ISNULL(a.CusSurName,'')  " &
                                "else " &
                                "ISNULL(a.CoperateName,'')  end as fullname " &
                                "from THOR_CIFInfo a " &
                                "left join mas_type_customer tc " &
                                "on a.CusType = tc.row_id where 1=1"

            If Session("btn_cus_search") = "1" Then
                strsql += " and a.CIF = @CIF "
            End If


            strsql += " order by fullname "

            If Session("cus_search_cif") = "" Then
                param(0) = New SqlParameter("@CIF", "")
            Else
                param(0) = New SqlParameter("@CIF", Session("cus_search_cif"))
            End If

            dt_cif = Utility.DatabaseConn.getData(strsql, param)





            If dt_cif.Rows.Count > 0 Then
                dmsg.Visible = False
                lblrow.Text = "จำนวน " + String.Format("{0:#,##0}", dt_cif.Rows.Count) + " รายการ"

            Else

                lblrow.Text = "จำนวน 0 รายการ"

            End If

            dgv_cif.DataSource = dt_cif
            dgv_cif.DataBind()

            If ddl_type_search.SelectedValue = "0" And Session("keep_cif_del") <> "1" Then
                Dim dt_clear As New DataTable
                dgv_loan_acc.DataSource = dt_clear
                dgv_loan_acc.DataBind()
                lblrow_acc.Text = "จำนวน 0 รายการ"
            End If

            Session("keep_cif_del") = ""








        Catch ex As Exception
            lblError.Text = ex.Message.ToString
            dmsg.Visible = True
        End Try
    End Function
    Public Function bind_data_acc() As String

        Try



            Dim dt As New Data.DataTable
            Dim param As SqlParameter() = New SqlParameter(2) {}


            Dim strsql As [String] = "select  " &
                                    "ISNULL(a.CIF,'') CIF,  " &
                                    "ISNULL(a.AccountNo,'') AccountNo,  " &
                                    "ISNULL(a.AccountName,'') AccountName,  " &
                                    "case when  a.StartDate is null  " &
                                    "then ''  " &
                                    "else right(isnull(a.StartDate,''),2)+'/'+SUBSTRING(isnull(a.StartDate,''),5,2)+'/'+LEFT(isnull(a.StartDate,''),4) end as StartDate,  " &
                                    "ISNULL(c.MarketCodeName,'') MarketCodeName,  " &
                                    "ISNULL(a.LoanAMT,0) LoanAMT, " &
                                    "ISNULL(d.MethodName,'') MethodName,  " &
                                    "ISNULL(a.ShiftDate,0) ShiftDate, " &
                                    "ISNULL(e.ConventionName,'') ConventionName,  " &
                                    "ISNULL(a.Spread,0) Spread, " &
                                    "ISNULL(a.IntPaymentCycle,'') IntPaymentCycle,  " &
                                    "case when a.IntPayCycleType = 'M' then 'เดือน' else 'วัน' end as IntPayCycleType,  " &
                                    "ISNULL(a.PrinPaymentCycle,'') PrinPaymentCycle,  " &
                                    "case when a.PrinPayCycleType = 'M' then 'เดือน' else 'วัน' end as PrinPayCycleType,  " &
                                    "ISNULL(a.SendCBSFlag,'') SendCBSFlag,  " &
                                    "ISNULL(a.CostCenter,'') CostCenter,  " &
                                    "ISNULL(a.CostCenter_1,'') CostCenter_1,  " &
                                    "case when a.CostCenter != '9913' then 'ยังไม่ส่ง' else 'ส่งกลับ' end as CostCenter1,  " &
                                    "case when a.AccStatus = 'A' then 'ยังไม่ปิดบัญชี' else 'ปิดบัญชี' end as AccStatus,  " &
                                    "isnull(a.AccStatus,'') AccStatus1,  " &
                                    "case when  a.CloseAccDate is null  " &
                                    "then ''  " &
                                    "else right(isnull(a.CloseAccDate,''),2)+'/'+SUBSTRING(isnull(a.CloseAccDate,''),5,2)+'/'+LEFT(isnull(a.CloseAccDate,''),4) end as CloseAccDate  " &
                                    "from THOR_AccInfo a   " &
                                    "left join THOR_MarketCode c  " &
                                    "on a.TypeCode+a.SubTypeCode+a.MarketCode = c.TypeCode+c.SubTypeCode+c.MarketCode " &
                                    "left join THOR_ComputeMethod d " &
                                    "on d.MethodCode = a.MethodCode " &
                                    "left join THOR_Convention e " &
                                    "on e.ConventionCode = a.ConventionCode " &
                                    " where 1=1 "



            If Session("show_acc") = "1" Then
                strsql += " and a.CIF = @CIF "
            End If

            strsql += " order by AccountName "

            If Session("show_acc") = "1" Then

                param(0) = New SqlParameter("@CIF", Session("cif_for_show_acc"))
            Else
                param(0) = New SqlParameter("@CIF", "")
            End If

            dt = Utility.DatabaseConn.getData(strsql, param)




            If Session("show_acc") = "1" Then
                If dt.Rows.Count > 0 Then
                    dmsg.Visible = False
                    lblrow_acc.Text = "จำนวน " + String.Format("{0:#,##0}", dt.Rows.Count) + " รายการ"


                Else
                    lblrow_acc.Text = "จำนวน 0 รายการ"

                End If

                dgv_loan_acc.DataSource = dt
                dgv_loan_acc.DataBind()
            End If












        Catch ex As Exception
            lblError.Text = ex.Message.ToString
            dmsg.Visible = True
        End Try
    End Function
    Public Function bind_data_acc_search() As String

        Try



            Dim dt As New Data.DataTable
            Dim param As SqlParameter() = New SqlParameter(2) {}


            Dim strsql As [String] = "select  " &
                                    "ISNULL(a.CIF,'') CIF,  " &
                                    "ISNULL(a.AccountNo,'') AccountNo,  " &
                                    "ISNULL(a.AccountName,'') AccountName,  " &
                                    "case when  a.StartDate is null  " &
                                    "then ''  " &
                                    "else right(isnull(a.StartDate,''),2)+'/'+SUBSTRING(isnull(a.StartDate,''),5,2)+'/'+LEFT(isnull(a.StartDate,''),4) end as StartDate,  " &
                                    "ISNULL(c.MarketCodeName,'') MarketCodeName,  " &
                                    "ISNULL(a.LoanAMT,0) LoanAMT, " &
                                    "ISNULL(d.MethodName,'') MethodName,  " &
                                    "ISNULL(a.ShiftDate,0) ShiftDate, " &
                                    "ISNULL(e.ConventionName,'') ConventionName,  " &
                                    "ISNULL(a.Spread,0) Spread, " &
                                    "ISNULL(a.IntPaymentCycle,'') IntPaymentCycle,  " &
                                    "case when a.IntPayCycleType = 'M' then 'เดือน' else 'วัน' end as IntPayCycleType,  " &
                                    "ISNULL(a.PrinPaymentCycle,'') PrinPaymentCycle,  " &
                                    "case when a.PrinPayCycleType = 'M' then 'เดือน' else 'วัน' end as PrinPayCycleType,  " &
                                    "ISNULL(a.SendCBSFlag,'') SendCBSFlag,  " &
                                    "ISNULL(a.CostCenter,'') CostCenter,  " &
                                    "ISNULL(a.CostCenter_1,'') CostCenter_1,  " &
                                    "case when a.CostCenter != '9913' then 'ยังไม่ส่ง' else 'ส่งกลับ' end as CostCenter1,  " &
                                    "case when a.AccStatus = 'A' then 'ยังไม่ปิดบัญชี' else 'ปิดบัญชี' end as AccStatus,  " &
                                    "isnull(a.AccStatus,'') AccStatus1,  " &
                                    "case when  a.CloseAccDate is null  " &
                                    "then ''  " &
                                    "else right(isnull(a.CloseAccDate,''),2)+'/'+SUBSTRING(isnull(a.CloseAccDate,''),5,2)+'/'+LEFT(isnull(a.CloseAccDate,''),4) end as CloseAccDate  " &
                                    "from THOR_AccInfo a   " &
                                    "left join THOR_MarketCode c  " &
                                    "on a.TypeCode+a.SubTypeCode+a.MarketCode = c.TypeCode+c.SubTypeCode+c.MarketCode " &
                                    "left join THOR_ComputeMethod d " &
                                    "on d.MethodCode = a.MethodCode " &
                                    "left join THOR_Convention e " &
                                    "on e.ConventionCode = a.ConventionCode " &
                                    " where 1=1 "

            strsql += " and a.AccountNo = @AccountNo "


            strsql += " order by AccountNo "

            If Session("cus_search_acc") <> "" Then

                param(0) = New SqlParameter("@AccountNo", Session("cus_search_acc"))
            Else
                param(0) = New SqlParameter("@AccountNo", "")
            End If

            dt = Utility.DatabaseConn.getData(strsql, param)




            ' If Session("show_acc") = "1" Then
            If dt.Rows.Count > 0 Then
                dmsg.Visible = False
                lblrow_acc.Text = "จำนวน " + String.Format("{0:#,##0}", dt.Rows.Count) + " รายการ"
                Session("show_acc") = "1"
                bind_data_cif_from_acc(dt.Rows(0)("CIF").ToString())

            Else

                lblrow_acc.Text = "จำนวน 0 รายการ"
                lblrow.Text = "จำนวน 0 รายการ"
                Dim dt_clear As New DataTable
                dgv_cif.DataSource = dt_clear
                dgv_cif.DataBind()
            End If

            dgv_loan_acc.DataSource = dt
            dgv_loan_acc.DataBind()
            '   End If












        Catch ex As Exception
            lblError.Text = ex.Message.ToString
            dmsg.Visible = True
        End Try
    End Function
    Public Function bind_data_cif_from_acc(row_cif As String) As String

        Try



            Dim dt As New Data.DataTable
            Dim param As SqlParameter() = New SqlParameter(2) {}


            Dim strsql As [String] = "select  " &
                                "ISNULL(a.CIF,'') CIF, " &
                                "count_acc = isnull((select count(CIF) from THOR_AccInfo where CIF = a.CIF),0), " &
                                "ISNULL(tc.type_cust_desc,'') type_cust_desc, " &
                                "case  when (select CusType from THOR_CIFInfo where CIF = a.CIF) = '1' then  " &
                                "ISNULL(a.CusTitle,'') +' '+ISNULL(a.CusName,'') +' '+ISNULL(a.CusSurName,'')  " &
                                "else " &
                                "ISNULL(a.CoperateName,'')  end as fullname " &
                                "from THOR_CIFInfo a " &
                                "left join mas_type_customer tc " &
                                "on a.CusType = tc.row_id where 1=1"


            strsql += " and a.CIF = @CIF "



            strsql += " order by fullname "

            param(0) = New SqlParameter("@CIF", row_cif)


            dt = Utility.DatabaseConn.getData(strsql, param)





            If dt.Rows.Count > 0 Then
                dmsg.Visible = False
                lblrow.Text = "จำนวน " + String.Format("{0:#,##0}", dt.Rows.Count) + " รายการ"
                Session("cif_for_show_acc") = dt.Rows(0)("CIF").ToString
                Session("cus_search_cif") = dt.Rows(0)("CIF").ToString
            Else
                lblrow.Text = "จำนวน 0 รายการ"

            End If

            dgv_cif.DataSource = dt
            dgv_cif.DataBind()

            'If ddl_type_search.SelectedValue = "0" Then
            '    Dim dt_clear As New DataTable
            '    dgv_loan_acc.DataSource = dt_clear
            '    dgv_loan_acc.DataBind()
            '    lblrow_acc.Text = "จำนวน 0 รายการ"
            'End If









        Catch ex As Exception
            lblError.Text = ex.Message.ToString
            dmsg.Visible = True
        End Try
    End Function
    Protected Sub dgv_loan_acc_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgv_loan_acc.PageIndexChanging

        Me.dgv_loan_acc.PageIndex = e.NewPageIndex

        If Session("show_acc") = "1" Then
            bind_data_acc()
        End If
    End Sub
    Protected Sub dgv_cif_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgv_cif.PageIndexChanging

        Me.dgv_cif.PageIndex = e.NewPageIndex
        bind_data_cif()
        If Session("show_acc") = "1" Then
            bind_data_acc()
        End If



    End Sub
    Public Sub RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            If Session("cif_for_show_acc") <> "" Then
                If e.Row.Cells(1).Text = Session("cif_for_show_acc") Then
                    e.Row.BackColor = Color.Yellow
                Else
                    e.Row.BackColor = Color.White
                End If
            Else
                e.Row.BackColor = Color.White
            End If

        End If
        'Session("cif_for_show_acc") = ""
    End Sub
    Private Sub pagination()

        Dim PreviousRow As GridViewRow
        If Session("PreviousRowIndex") IsNot Nothing Then
            Dim previousRowIndex = CInt(Session("PreviousRowIndex"))
            Try
                PreviousRow = dgv_cif.Rows(previousRowIndex)
            Catch ex As Exception
                PreviousRow = dgv_cif.Rows(0)
            End Try

            PreviousRow.BackColor = Color.White
        End If


    End Sub
    Protected Sub show_acc(ByVal sender As Object, ByVal e As EventArgs)

        Dim cif As String = CType(sender, ImageButton).CommandArgument


        Session("cus_search_acc") = ""
        'Session("cus_search_cif") = ""


        pagination()
        Dim row As GridViewRow = CType((CType(sender, ImageButton)).NamingContainer, GridViewRow)
        row.BackColor = Color.Yellow
        Session("PreviousRowIndex") = row.RowIndex

        Session("show_acc") = "1"
        Session("cif_for_show_acc") = cif
        bind_data_cif()
        bind_data_acc()

    End Sub
    Protected Sub edit_withdraw(ByVal sender As Object, ByVal e As EventArgs)

        Dim accno As String = CType(sender, ImageButton).CommandArgument
        Session("row_id_acc") = accno
        Response.Redirect("~/uctr/add_withdraw_money.aspx?p=withdraw&m=e")

    End Sub




    Protected Sub img_search_Click(sender As Object, e As ImageClickEventArgs) Handles img_search.Click
        Dim dt As New DataTable
        Session("cif_for_show_acc") = ""
        If ddl_type_search.SelectedValue = "0" Then
            If Trim(txt_search.Text) = "" Then
                Session("cus_search_cif") = ""
                Session("btn_cus_search") = ""
            Else
                Session("cus_search_cif") = txt_search.Text
                Session("btn_cus_search") = "1"
            End If
            Session("cus_search_acc") = ""
            bind_data_cif()
            If dgv_cif.Rows.Count <= 0 Then
                ErrorMessage_error(Me, "", "ไม่พบเลขที่ CIF นี้", "", "error")
            End If
        ElseIf ddl_type_search.SelectedValue = "1" Then
            If Trim(txt_search.Text) = "" Then
                Session("cus_search_acc") = ""
                Session("btn_cus_search") = ""
                dgv_cif.DataSource = dt
                dgv_cif.DataBind()
                dgv_loan_acc.DataSource = dt
                dgv_loan_acc.DataBind()
                Session("show_acc") = ""
                lblrow.Text = "จำนวน 0 รายการ"
                lblrow_acc.Text = "จำนวน 0 รายการ"
            Else

                Session("cus_search_acc") = txt_search.Text
                Session("btn_cus_search") = "1"
                bind_data_acc_search()
                If dgv_loan_acc.Rows.Count <= 0 Then
                    ErrorMessage_error(Me, "", "ไม่พบเลขที่บัญชีนี้", "", "error")

                End If
            End If

        End If



    End Sub
    'Protected Sub btnCancel_Click1(sender As Object, e As EventArgs) Handles btnCancel.Click
    '    'clearscreen()
    '    Dim url As String = "../UCTR/Customer_berk.aspx"

    '    Response.Redirect(url)
    'End Sub

End Class
