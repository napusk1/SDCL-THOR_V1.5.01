
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Drawing.Text
Imports System.IO
Imports System.Web.Services
Imports DocumentFormat.OpenXml.Wordprocessing
Imports PdfSharp
Imports PdfSharp.Drawing
Imports PdfSharp.Pdf
Imports TheArtOfDev.HtmlRenderer
Imports TheArtOfDev.HtmlRenderer.PdfSharp

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Dim htmlTable As New StringBuilder()
    Public Sub ErrorMessage(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,}).then(function() {window.location = '" + url + "';});", True)

    End Sub
    Public Sub ErrorMessage_error(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "", Optional ByVal type_alert As String = "", Optional ByVal url As String = "")

        ScriptManager.RegisterStartupScript(Control, Control.GetType, "Script", "swal('" + Title + "','" + Message + "','" + type_alert + "',{closeOnEsc: false,closeOnClickOutside: false,});", True)

    End Sub
    Public Sub RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            If Session("cif_for_show_acc") <> "" Then
                If e.Row.Cells(1).Text = Session("cif_for_show_acc") Then
                    e.Row.BackColor = System.Drawing.Color.Yellow
                Else
                    e.Row.BackColor = System.Drawing.Color.White
                End If
            Else
                e.Row.BackColor = System.Drawing.Color.White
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

            PreviousRow.BackColor = System.Drawing.Color.White
        End If


    End Sub
    Protected Sub show_acc(ByVal sender As Object, ByVal e As EventArgs)
        Session("cus_search_acc") = ""
        'Session("cus_search_cif") = ""

        hdrow_id.Value = CType(sender, ImageButton).CommandArgument
        pagination()
        Dim row As GridViewRow = CType((CType(sender, ImageButton)).NamingContainer, GridViewRow)
        row.BackColor = System.Drawing.Color.Yellow
        Session("PreviousRowIndex") = row.RowIndex





        Session("show_acc") = "1"
        Session("cif_for_show_acc") = hdrow_id.Value
        bind_data_cif()
        bind_data_acc()

    End Sub
    Public Function get_cif_for_RP(Acc As String) As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}


        Dim strsql As [String] = "select  ISNULL(CIF,'') CIF from THOR_AccInfo where AccountNo = @AccountNo"


        param(0) = New SqlParameter("@AccountNo", Acc)


        dt = Utility.DatabaseConn.getData(strsql, param)

        Return dt.Rows(0)("CIF").ToString

    End Function
    Public Function get_cif(row_id As String) As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}


        Dim strsql As [String] = "select  ISNULL(CIF,'') CIF from THOR_CIFInfo where CIF = @CIF"


        param(0) = New SqlParameter("@CIF", row_id)


        dt = Utility.DatabaseConn.getData(strsql, param)

        Return dt.Rows(0)("CIF").ToString

    End Function
    Protected Sub add_acc(ByVal sender As Object, ByVal e As EventArgs)


        hdrow_id.Value = CType(sender, ImageButton).CommandArgument
        Session("row_id_cif") = hdrow_id.Value
        Session("cif_no") = get_cif(hdrow_id.Value)
        Response.Redirect("~/uctr/add_loan_acc.aspx")


    End Sub
    Protected Sub Edit_cif(ByVal sender As Object, ByVal e As EventArgs)


        hdrow_id.Value = CType(sender, ImageButton).CommandArgument
        Session("row_id_cif") = hdrow_id.Value
        Response.Redirect("~/uctr/add_cif.aspx?m=e")



    End Sub
    Private Function data_report_cif_acc() As DataTable
        Dim strsql As [String] = "select  " &
                                "ISNULL(a.CIF,'-') CIF,   " &
                                "ISNULL(c.type_cust_desc,'-') type_cust_desc,   " &
                                "ISNULL(b.CusType,'') CusType,     " &
                                "ISNULL(b.CusTitle,'-') CusTitle,  " &
                                "ISNULL(b.CusName,'-') CusName,  " &
                                "ISNULL(b.CusSurName,'-') CusSurName,  " &
                                "ISNULL(b.CoperateName,'-') CoperateName,  " &
                                "ISNULL(a.AccountNo,'-') AccountNo,   " &
                                "ISNULL(a.AccountName,'-') AccountName,   " &
                                "case when  a.StartContractDate is null   " &
                                "then ''   " &
                                "else right(isnull(a.StartContractDate,''),2)+'/'+SUBSTRING(isnull(a.StartContractDate,''),5,2)+'/'+LEFT(isnull(a.StartContractDate,''),4) end as StartContractDate,   " &
                                "case when  a.EndContractDate is null   " &
                                "then ''   " &
                                "else right(isnull(a.EndContractDate,''),2)+'/'+SUBSTRING(isnull(a.EndContractDate,''),5,2)+'/'+LEFT(isnull(a.EndContractDate,''),4) end as EndContractDate,   " &
                                "case when  a.StartDate is null   " &
                                "then ''   " &
                                "else right(isnull(a.StartDate,''),2)+'/'+SUBSTRING(isnull(a.StartDate,''),5,2)+'/'+LEFT(isnull(a.StartDate,''),4) end as StartDate,   " &
                                "type_loan = (select isnull(TypeName,'') from THOR_ProductType where TypeCode = a.TypeCode)+' > '+ " &
                                "(select isnull(SubTypeName,'') from THOR_ProductSubType where TypeCode+SubTypeCode = a.TypeCode+a.SubTypeCode)+' > '+ " &
                                "(select isnull(MarketCodeName,'') from THOR_MarketCode where TypeCode+SubTypeCode+MarketCode = a.TypeCode+a.SubTypeCode+a.MarketCode), " &
                                "ISNULL(a.LoanAMT,0) LoanAMT,   " &
                                "ISNULL(d.MethodName,'') MethodName,   " &
                                "ISNULL(a.ShiftDate,0) ShiftDate,   " &
                                "ISNULL(e.ConventionName,'') ConventionName,   " &
                                "ISNULL(a.Spread,0) Spread,   " &
                                "ISNULL(CAST(a.IntPaymentCycle as varchar),'0')+' '+   " &
                                "case when a.IntPayCycleType is null " &
                                "then '' " &
                                "when a.IntPayCycleType = 'M' then 'เดือน' else 'วัน' end as IntPaymentCycle, " &
                                "ISNULL(cast(a.PrinPaymentCycle as varchar) ,'0')  +' '+   " &
                                "case when a.PrinPayCycleType is null " &
                                "then '' " &
                                "when a.PrinPayCycleType = 'M' then 'เดือน' else 'วัน' end as PrinPaymentCycle,  " &
                                "case when a.IntPayCycleType = 'M'  " &
                                "then  " &
                                "case when a.PayDayCycleType = 'AD' then 'ทุกวันที่ '+ ISNULL(cast(a.PaymentDayCycle as varchar) ,'0') " &
                                "when a.PayDayCycleType = 'EM' then 'ทุกวันสิ้นเดือน' " &
                                "end " &
                                "else '' end as PaymentDayCycle, " &
                                "case when a.SendCBSFlag = '0' " &
                                "then 'ไม่ส่ง' " &
                                "else 'ส่ง' end as SendCBSFlag, " &
                                "case when a.AccStatus = 'A' " &
                                "then 'ยังไม่ปิดบัญชี' " &
                                "else 'ปิดบัญชี' end as AccStatus, " &
                                "case when  a.FirstIntPayDate is null   " &
                                "then '-'   " &
                                "else right(isnull(a.FirstIntPayDate,''),2)+'/'+SUBSTRING(isnull(a.FirstIntPayDate,''),5,2)+'/'+LEFT(isnull(a.FirstIntPayDate,''),4) end as FirstIntPayDate,   " &
                                "case when  a.CloseAccDate is null   " &
                                "then '-'   " &
                                "else right(isnull(a.CloseAccDate,''),2)+'/'+SUBSTRING(isnull(a.CloseAccDate,''),5,2)+'/'+LEFT(isnull(a.CloseAccDate,''),4) end as CloseAccDate   " &
                                "from THOR_AccInfo a   " &
                                "left join THOR_CIFInfo b  " &
                                "on a.CIF = b.CIF " &
                                "left join mas_type_customer c " &
                                "on b.CusType = c.row_id " &
                                "left join THOR_ComputeMethod d " &
                                "on d.MethodCode = a.MethodCode " &
                                "left join THOR_Convention e " &
                                "on e.ConventionCode = a.ConventionCode " &
                                "where a.AccountNo = @AccountNo "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", hdrow_id_acc.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Return dt

    End Function
    Private Function data_report_withdraw() As DataTable
        Dim strsql As [String] = "select  " &
                                "case when  a.WithdrawDate is null      " &
                                "then ''      " &
                                "else right(isnull(a.WithdrawDate,''),2)+'/'+SUBSTRING(isnull(a.WithdrawDate,''),5,2)+'/'+LEFT(isnull(a.WithdrawDate,''),4) end as WithdrawDate,      " &
                                "ISNULL(a.WithdrawAMT,0) WithdrawAMT  " &
                                "from THOR_WithdrawPrincipalInfo a  " &
                                "where a.AccountNo = @AccountNo "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", hdrow_id_acc.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Return dt

    End Function
    Private Function data_report_prinpay() As DataTable
        Dim strsql As [String] = "select  " &
                                "ISNULL(a.PayNo,0) PayNo,     " &
                                "case when  a.PayContractDate is null         " &
                                "then ''      " &
                                "else right(isnull(a.PayContractDate,''),2)+'/'+SUBSTRING(isnull(a.PayContractDate,''),5,2)+'/'+LEFT(isnull(a.PayContractDate,''),4) end as PayContractDate,      " &
                                "ISNULL(a.PercentPayment,0) PercentPayment  " &
                                "from THOR_PayPrincipleInfo a  " &
                                "where a.AccountNo = @AccountNo "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", hdrow_id_acc.Value)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Return dt

    End Function
    Private Function report() As String

        data_report_cif_acc()
        data_report_withdraw()
        data_report_prinpay()
        Dim html As String = ""
        Dim line As Integer = 0
        Dim page As Integer = 1
        html += "<head>"
        html += "<meta http-equiv='Content-Type' content='text/html; charset=utf-8'/>"
        html += "<style type='text/css'>"
        '==== style ข้อมูลลูกค้า ====
        html += ".tg  {border: none;font-family:TH SarabunPSK;page-break-inside: avoid;}"
        html += ".tg td{border: none;font-size:14pt;"
        html += "  overflow:hidden;word-break:normal;}"
        html += ".tg th{border: none;font-size:14pt;"
        html += "  font-weight:normal;overflow:hidden;word-break:normal;}"
        html += ".tg .tg-9xqu{border: none;font-size:11pt;text-align:right;vertical-align:top}"
        html += ".tg .tg-pimq{border: none;font-size:20pt;font-weight:bold;text-align:center;text-decoration:underline;vertical-align:top}"
        html += ".tg .tg-5r9a{border: none;font-size:14pt;text-align:left;vertical-align:top}"
        html += ".tg .tg-ltad{font-size:14pt;text-align:left;vertical-align:top}"
        html += "</style>"

        '====================================
        '==== style ข้อมูลการเบิกเงินต้น & ชำระเงินต้น ====
        html += "<style type='text/css'>"
        html += ".tg1  {border-collapse:collapse;border-spacing:0;border: none;font-family:TH SarabunPSK;page-break-inside: avoid;}"
        html += ".tg1 td{border-color:black;border-style:solid;border-width:1px;font-size:14pt;"
        html += "  overflow:hidden;word-break:normal;}"
        html += ".tg1 th{font-size:14pt;font-weight:bold;text-align:left;vertical-align:top}"
        html += ".tg1 .tg1-baqh{border-color:black;border-style:solid;border-width:1px;text-align:center;vertical-align:top}"
        html += ".tg1 .tg1-6bac{font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;vertical-align:top}"
        html += ".tg1 .tg1-z6qf{font-size:14pt;text-align:left;vertical-align:top}"
        html += ".tg1 .tg1-62xo{border-color:black;border-style:solid;border-width:1px;font-size:14pt;font-weight:bold;text-align:center;vertical-align:top}"
        html += ".tg1 .tg1-lqy6{border-color:black;border-style:solid;border-width:1px;text-align:right;vertical-align:top}"
        html += ".topcorner{position:absolute;top:0;right:0;font-family:TH SarabunPSK;font-size:11pt;text-align:right;}"
        html += "</style>"

        html += "</head>"
        '====================================
        html += "<body>"

        html += "<div class='topcorner'>หน้าที่ " + CStr(page) + "</div>"
        line += 1
        '===== ข้อมูล cif และบัญชี =====
        html += "<table class='tg' width='100%'>"
        html += "<tbody>"
        html += "  <tr>"
        html += "    <td class='tg-pimq'>ข้อมูลบัญชีสินเชื่อ</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>เลขที่ CIF</span> : " + data_report_cif_acc.Rows(0)("CIF").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>ประเภทข้อมูลลูกค้า</span> : " + data_report_cif_acc.Rows(0)("type_cust_desc").ToString + "</td>"
        html += "  </tr>"
        If data_report_cif_acc.Rows(0)("CusType").ToString = "1" Then 'บุคคลธรรมดา
            html += "  <tr>"
            html += "    <td class='tg-ltad'><span style='font-weight:bold'>คำนำหน้าชื่อ</span> : " + data_report_cif_acc.Rows(0)("CusTitle").ToString + "</td>"
            html += "  </tr>"
            html += "  <tr>"
            html += "    <td class='tg-ltad'><span style='font-weight:bold'>ชื่อ</span> : " + data_report_cif_acc.Rows(0)("CusName").ToString + "</td>"
            html += "  </tr>"
            html += "  <tr>"
            html += "    <td class='tg-ltad'><span style='font-weight:bold'>นามสกุล </span>: " + data_report_cif_acc.Rows(0)("CusSurName").ToString + "</td>"
            html += "  </tr>"

        Else
            html += "  <tr>"
            html += "    <td class='tg-ltad'><span style='font-weight:bold'>ชื่อนิติบุคคล </span>: " + data_report_cif_acc.Rows(0)("CoperateName").ToString + "</td>"
            html += "  </tr>"
            If data_report_withdraw.Rows.Count < 0 Then

                line -= 2
            End If
        End If

        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>เลขที่บัญชีสินเชื่อ : </span>" + data_report_cif_acc.Rows(0)("AccountNo").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>ชื่อบัญชีลูกค้า : </span>" + data_report_cif_acc.Rows(0)("AccountName").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>วันที่เริ่มต้นสัญญา : </span>" + data_report_cif_acc.Rows(0)("StartContractDate").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>วันที่สิ้นสุดสัญญา : </span>" + data_report_cif_acc.Rows(0)("EndContractDate").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>วันที่เริ่มต้นคำนวณ : </span>" + data_report_cif_acc.Rows(0)("StartDate").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>ประเภทสินเชื่อ : </span>" + data_report_cif_acc.Rows(0)("type_loan").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>วงเงินที่ขอกู้ทั้งหมด : </span>" + String.Format("{0:#,##0.00}", CDbl(data_report_cif_acc.Rows(0)("LoanAMT").ToString)) + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>วิธีที่ใช้ในการคำนวณ : </span>" + data_report_cif_acc.Rows(0)("MethodName").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>จำนวนในการ Shift : </span>" + data_report_cif_acc.Rows(0)("ShiftDate").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>วิธีการปรับวันหยุด : </span>" + data_report_cif_acc.Rows(0)("ConventionName").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>ส่วนต่างอัตราดอกเบี้ยที่คิดกับลูกค้า (Spread) : </span>" + String.Format("{0:#,##0.00000}", CDbl(data_report_cif_acc.Rows(0)("Spread").ToString)) + "%</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>รอบการจ่ายดอกเบี้ย : </span>" + data_report_cif_acc.Rows(0)("IntPaymentCycle").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ : </span>" + data_report_cif_acc.Rows(0)("PaymentDayCycle").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>วันที่ First Payment : </span>" + data_report_cif_acc.Rows(0)("FirstIntPayDate").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>รอบการชำระเงินต้น : </span>" + data_report_cif_acc.Rows(0)("PrinPaymentCycle").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>ส่งอัตราดอกเบี้ย THOR ให้ CBS : </span>" + data_report_cif_acc.Rows(0)("SendCBSFlag").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>สถานะบัญชี : </span>" + data_report_cif_acc.Rows(0)("AccStatus").ToString + "</td>"
        html += "  </tr>"
        html += "  <tr>"
        html += "    <td class='tg-ltad'><span style='font-weight:bold'>วันที่ปิดบัญชี : </span>" + data_report_cif_acc.Rows(0)("CloseAccDate").ToString + "</td>"
        html += "  </tr>"
        html += "</tbody>"
        html += "</table>"
        '====================================

        '===== ข้อมูลการเบิกเงินต้น =====
        ' html += "<br>"
        If data_report_withdraw.Rows.Count > 0 Then
            'html += "<div style='font-family:TH SarabunPSK;font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการเบิกเงินต้น</div>"
            If data_report_cif_acc.Rows(0)("CusType").ToString = "2" Then 'นิติบุคคล
                html += "<div>&nbsp;</div>"
                'html += "<div>&nbsp;</div>"
                line -= 2
            Else
                If data_report_withdraw.Rows.Count > 11 Then
                    html += "<div>&nbsp;</div>"
                End If

                'line += 1
            End If


            html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'>"
            line += 1
            html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการเบิกเงินต้น</td></tr></table>"
            html += "<table class='tg1' width='100%'>"
            html += "<thead>"
            html += "  <tr>"
            html += "    <th class='tg1-62xo'>ลำดับที่</td>"
            html += "    <th class='tg1-62xo'>วันที่เบิกเงินต้น</td>"
            html += "    <th class='tg1-62xo'>จำนวนเงินต้นที่เบิก</td>"
            html += "  </tr>"
            line += 1
            html += "</thead>"
            html += "<tbody>"




            For i As Integer = 0 To data_report_withdraw.Rows.Count - 1

                html += "  <tr>"
                html += "    <td class='tg1-baqh'>" + CStr(i + 1) + "</td>"
                html += "    <td class='tg1-baqh'>" + data_report_withdraw.Rows(i)("WithdrawDate").ToString + "</td>"
                html += "    <td class='tg1-lqy6'>" + String.Format("{0:#,##0.00}", CDbl(data_report_withdraw.Rows(i)("WithdrawAMT").ToString)) + "</td>"
                html += "  </tr>"
                line += 1
                If page = 1 Then
                    If line > 11 Then
                        page += 1
                        line = 0
                        'html += "  <tr>"
                        'html += "    <td class='tg1-baqh'>" + CStr(i + 1) + "</td>"
                        'html += "    <td class='tg1-baqh'>" + data_report_withdraw.Rows(i)("WithdrawDate").ToString + "</td>"
                        'html += "    <td class='tg1-lqy6'>" + String.Format("{0:#,##0.00}", CDbl(data_report_withdraw.Rows(i)("WithdrawAMT").ToString)) + "</td>"
                        'html += "  </tr>"
                        'html += "  <tr>"
                        'html += "    <td class='tg1-baqh'>" + CStr(i + 1) + "</td>"
                        'html += "    <td class='tg1-baqh'>" + data_report_withdraw.Rows(i)("WithdrawDate").ToString + "</td>"
                        'html += "    <td class='tg1-lqy6'>" + String.Format("{0:#,##0.00}", CDbl(data_report_withdraw.Rows(i)("WithdrawAMT").ToString)) + "</td>"
                        'html += "  </tr>"
                        html += "</tbody>"
                        html += "</table>"
                        html += "<div>&nbsp;</div>"
                        line += 1
                        'html += "<div>&nbsp;</div>"
                        'html += "<div>&nbsp;</div>"
                        html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'><tr><th align = 'right'>หน้าที่ " + CStr(page) + "</th></tr></table>"
                        line += 1
                        'html += "<br style='content: '';display: block;font-size: 200%;'>"
                        'html += "<div style='white-space: nowrap;font-family:TH SarabunPSK;font-size:11pt;text-align:right;'>หน้าที่ " + CStr(page) + "</div>"
                        html += "<table class='tg1' width='100%'>"
                        html += "<thead>"
                        html += "  <tr>"
                        html += "    <th class='tg1-62xo'>ลำดับที่</td>"
                        html += "    <th class='tg1-62xo'>วันที่เบิกเงินต้น</td>"
                        html += "    <th class='tg1-62xo'>จำนวนเงินต้นที่เบิก</td>"
                        html += "  </tr>"
                        line += 1
                        html += "</thead>"
                        html += "<tbody>"

                    End If
                Else
                    If line > 38 Then
                        page += 1
                        line = 0
                        html += "</tbody>"
                        html += "</table>"
                        'html += "<p></p><div class='topcorner'>หน้าที่ " + CStr(page) + "</div>"
                        'html += "<div>&nbsp;</div>"
                        html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'><tr><th align = 'right'>หน้าที่ " + CStr(page) + "</th></tr></table>"
                        line += 1
                        'html += "<br style='content: '';display: block;font-size: 100%;'>"
                        'html += "<div style='white-space: nowrap;font-family:TH SarabunPSK;font-size:11pt;text-align:right;'>หน้าที่ " + CStr(page) + "</div>"
                        html += "<table class='tg1' width='100%'>"
                        html += "<thead>"
                        html += "  <tr>"
                        html += "    <th class='tg1-62xo'>ลำดับที่</td>"
                        html += "    <th class='tg1-62xo'>วันที่เบิกเงินต้น</td>"
                        html += "    <th class='tg1-62xo'>จำนวนเงินต้นที่เบิก</td>"
                        html += "  </tr>"
                        line += 1
                        html += "</thead>"
                        html += "<tbody>"

                    End If
                End If


            Next
            html += "</tbody>"
            html += "</table>"
        Else
            html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'>"
            html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการเบิกเงินต้น</td></tr>"
            html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;'>- ไม่มีข้อมูลรายละเอียดการเบิกเงินต้น</td></tr></table>"
            line += 2
            If data_report_cif_acc.Rows(0)("CusType").ToString = "2" Then 'นิติบุคคล
                'html += "<div>&nbsp;</div>"
                'html += "<div>&nbsp;</div>"
                'html += "<div>&nbsp;</div>"
                line -= 2
            End If

            'html += "<div style='font-family:TH SarabunPSK;font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการเบิกเงินต้น</div><br style='line-height:22px;'>"
            'html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;font-size:14pt;font-weight:bold;text-align:left;'><tr><th align = 'center'>ไม่มีข้อมูลรายละเอียดการเบิกเงินต้น</th></tr></table>"

        End If
        line -= 1
        '====================================
        '===== ข้อมูลการชำระเงินต้น =====
        'html += "<br style='content: '';display: block;font-size: 200%;'>"
        If data_report_prinpay.Rows.Count > 0 Then
            'html += "<div style='font-family:TH SarabunPSK;font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการชำระเงินต้น</div>"
            html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'>"
            html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการชำระเงินต้น</td></tr></table>"
            line += 1
            html += "<table class='tg1' width='100%'>"
            html += "<thead>"
            html += "  <tr>"
            html += "    <th class='tg1-62xo'>ลำดับที่</td>"
            html += "    <th class='tg1-62xo'>งวดที่</td>"
            html += "    <th class='tg1-62xo'>วันที่ชำระเงินต้น</td>"
            html += "    <th class='tg1-62xo'>เปอร์เซ็นต์ที่ชำระเงินต้น</td>"
            html += "  </tr>"
            line += 1
            html += "</thead>"
            html += "<tbody>"
            For i As Integer = 0 To data_report_prinpay.Rows.Count - 1
                html += "  <tr>"
                html += "    <td class='tg1-baqh'>" + CStr(i + 1) + "</td>"
                html += "    <td class='tg1-baqh'>" + data_report_prinpay.Rows(i)("PayNo").ToString + "</td>"
                html += "    <td class='tg1-baqh'>" + data_report_prinpay.Rows(i)("PayContractDate").ToString + "</td>"
                html += "    <td class='tg1-lqy6'>" + String.Format("{0:#,##0.00}", CDbl(data_report_prinpay.Rows(i)("PercentPayment").ToString)) + "%</td>"
                html += "  </tr>"
                line += 1
                If page = 1 Then
                    If line > 11 Then
                        page += 1
                        line = 0
                        html += "</tbody>"
                        html += "</table>"
                        'html += "<p></p><div class='topcorner'>หน้าที่ " + CStr(page) + "</div>"
                        'html += "<div>&nbsp;</div>"
                        'html += "<div>&nbsp;</div>"
                        'html += "<div>&nbsp;</div>"
                        html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'><tr><th align = 'right'>หน้าที่ " + CStr(page) + "</th></tr></table>"
                        line += 1
                        'html += "<br style='content: '';display: block;font-size: 200%;'>"
                        'html += "<div style='white-space: nowrap;font-family:TH SarabunPSK;font-size:11pt;text-align:right;'>หน้าที่ " + CStr(page) + "</div>"
                        html += "<table class='tg1' width='100%'>"
                        html += "<thead>"
                        html += "  <tr>"
                        html += "    <th class='tg1-62xo'>ลำดับที่</td>"
                        html += "    <th class='tg1-62xo'>งวดที่</td>"
                        html += "    <th class='tg1-62xo'>วันที่ชำระเงินต้น</td>"
                        html += "    <th class='tg1-62xo'>เปอร์เซ็นต์ที่ชำระเงินต้น</td>"
                        html += "  </tr>"
                        line += 1
                        html += "</thead>"
                        html += "<tbody>"

                    End If
                Else
                    If line > 38 Then
                        page += 1
                        line = 0
                        html += "</tbody>"
                        html += "</table>"
                        'html += "<p></p><div class='topcorner'>หน้าที่ " + CStr(page) + "</div>"
                        ' html += "<div>&nbsp;</div>"
                        html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'><tr><th align = 'right'>หน้าที่ " + CStr(page) + " </th></tr></table>"
                        line += 1
                        'html += "<br style='content: '';display: block;font-size: 100%;'>"
                        'html += "<div style='white-space: nowrap;font-family:TH SarabunPSK;font-size:11pt;text-align:right;'>หน้าที่ " + CStr(page) + "</div>"
                        html += "<table class='tg1' width='100%'>"
                        html += "<thead>"
                        html += "  <tr>"
                        html += "    <th class='tg1-62xo'>ลำดับที่</td>"
                        html += "    <th class='tg1-62xo'>งวดที่</td>"
                        html += "    <th class='tg1-62xo'>วันที่ชำระเงินต้น</td>"
                        html += "    <th class='tg1-62xo'>เปอร์เซ็นต์ที่ชำระเงินต้น</td>"
                        html += "  </tr>"
                        line += 1
                        html += "</thead>"
                        html += "<tbody>"

                    End If
                End If

                'line += 1
            Next
            html += "</tbody>"
            html += "</table>"
        Else
            'html += "<div style='font-family:TH SarabunPSK;font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการชำระเงินต้น : ไม่มีข้อมูลรายละเอียดการชำระเงินต้น</div>"
            html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'>"
            html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการชำระเงินต้น</td></tr>"
            html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;'>- ไม่มีข้อมูลรายละเอียดการชำระเงินต้น</td></tr></table>"

        End If

        '====================================

        html += "</body>"



        Return html
    End Function
    Protected Sub print_acc_detail(ByVal sender As Object, ByVal e As EventArgs)

        hdrow_id_acc.Value = CType(sender, ImageButton).CommandArgument


        Session("rp_Account_NO") = hdrow_id_acc.Value
        Session("rp_cus_cif") = get_cif_for_RP(hdrow_id_acc.Value)

        Dim url As String = "../UCRP/RP_Customer_Loan_Show.aspx"
        Dim s As String = "window.open('" & url + "', 'popup_window', 'scrollbars=yes,titlebar=yes,status=no,toolbar=no,menubar=no,left=0px,top=0px,width=' + window.screen.width + ',height=' + window.screen.height + ',resizable=no');"
        ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)

        'Dim fileContent As Byte() = PdfSharpConvert(report())


        'Dim fileName As String = hdrow_id_acc.Value.Trim & ".pdf"
        'Dim stringParts As String() = fileName.Split(New Char() {"."c})
        'Dim strType As String = stringParts(1)
        'Response.Clear()
        'Response.ClearContent()
        'Response.ClearHeaders()
        'Response.AddHeader("content-disposition", "attachment; filename=" & fileName)
        'Response.ContentType = "application/" + strType
        'Me.Response.BinaryWrite(fileContent)
        'Me.Response.[End]()

    End Sub
    Public Shared Function PdfSharpConvert(ByVal html As String) As Byte()
        Dim res As Byte() = Nothing

        Using ms As MemoryStream = New MemoryStream()
            PdfGenerator.AddFontFamilyMapping("Calibri", "TH SarabunPSK")
            Dim pdf = PdfGenerator.GeneratePdf(html, PdfSharp.PageSize.A4, 30)

            pdf.Save(ms)
            res = ms.ToArray()
        End Using

        Return res
    End Function

    Public Shared Function get_id_cif(id_acc As String) As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}


        Dim strsql As [String] = "select ISNULL(CIF,'') CIF from THOR_AccInfo where AccountNo = @AccountNo"


        param(0) = New SqlParameter("@AccountNo", id_acc)


        dt = Utility.DatabaseConn.getData(strsql, param)

        Return dt.Rows(0)("CIF").ToString
    End Function
    'Protected Sub sent_acc(ByVal sender As Object, ByVal e As EventArgs)


    '    hdrow_id_acc.Value = CType(sender, ImageButton).CommandArgument
    '    Session("cif_for_show_acc") = get_id_cif(hdrow_id_acc.Value)
    '    hdstatus_btnsave.Value = "edit"
    '    Dim loginfo As New clsLog
    '    loginfo = getLog()
    '    loginfo.Log_LogAction = "Update"
    '    beforeupdate.Value = getOld_log_acc_update_bsent(hdrow_id_acc.Value)

    '    Dim paramupdate As SqlParameter() = New SqlParameter(3) {}
    '    paramupdate(0) = New SqlParameter("@CostCenter", "9913")
    '    paramupdate(1) = New SqlParameter("@UserUpdate", oUser.LoginName)
    '    paramupdate(2) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))


    '    Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
    '    paramwhere1(0) = New SqlParameter("@AccountNo", hdrow_id_acc.Value)
    '    Utility.DatabaseConn.updateData("THOR_AccInfo", paramupdate, " where AccountNo = @AccountNo ", paramwhere1)
    '    loginfo.Log_LogCondition = beforeupdate.Value + " | " + getCurrent_acc()
    '    loginfo.insertData()
    '    'lblError.Text = "ส่งข้อมูลให้ผู้บันทึกข้อมูลหลักเรียบร้อย"
    '    'dmsg.Visible = True

    '    beforeupdate.Value = ""
    '    If Session("show_acc") = "1" Then
    '        bind_data_acc()
    '    Else
    '        bind_data_acc_search()
    '    End If

    '    ErrorMessage_error(Me, "", "ส่งข้อมูลให้ผู้บันทึกข้อมูลหลักเรียบร้อย", "", "success")

    'End Sub
    Protected Sub edit_acc(ByVal sender As Object, ByVal e As EventArgs)


        hdrow_id_acc.Value = CType(sender, ImageButton).CommandArgument
        Session("row_id_acc") = hdrow_id_acc.Value
        Response.Redirect("~/uctr/add_loan_acc.aspx?m=e")

    End Sub
    Protected Sub edit_withdraw(ByVal sender As Object, ByVal e As EventArgs)


        hdrow_id_acc.Value = CType(sender, ImageButton).CommandArgument
        Session("row_id_acc") = hdrow_id_acc.Value
        Response.Redirect("~/uctr/add_withdraw_money.aspx?p=acc&m=e")

    End Sub

    Protected Sub edit_pay_prin(ByVal sender As Object, ByVal e As EventArgs)


        hdrow_id_acc.Value = CType(sender, ImageButton).CommandArgument
        Session("row_id_acc") = hdrow_id_acc.Value
        Response.Redirect("~/uctr/add_pay_money.aspx?p=acc&m=e")

    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load



        If IsNothing(Session("USER")) Then
            Session("ERROR") = "หมดเวลากรุณา Login ใหม่"
            Response.Redirect("~/SignInPage.aspx")
            Return
        Else
            oUser = Session("USER")
            Session("loginname") = oUser.LoginName
            Session("fullnameth") = oUser.FullNameTH
            Session("DEPARTMENTDESC") = oUser.DEPARTMENTDESC
            Session("costcenter") = oUser.COSTCENTER
            'If oUser.USRGroup <> "C" Then
            '    Response.Redirect("~/SignInPage.aspx")
            '    Session.Clear()
            '    Return
            'End If

        End If


        If Not Me.IsPostBack Then
            If oUser.USRGroup = "C" Or oUser.USRGroup = "A|C" Then
                btnadd_cif.Visible = False
                'Session("add_acc") = 1
            Else
                btnadd_cif.Visible = True
                'Session("add_acc") = 0

            End If

            If Request.QueryString("p") = "b" Then
                bind_data_cif()
                If Session("show_acc") = "1" Then
                    If Session("cus_search_acc") <> "" Then
                        bind_data_acc_search()
                    Else
                        bind_data_acc()
                    End If


                End If
            ElseIf Request.QueryString("p") = "bb" Then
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
                'dmsg.Visible = True
                'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว"
            ElseIf Request.QueryString("p") = "ss" Then
                bind_data_cif()
                If Session("show_acc") = "1" Then
                    If Session("cus_search_acc") <> "" Then
                        bind_data_acc_search()
                    Else
                        bind_data_acc()
                    End If
                End If
                'dmsg.Visible = True
                'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว"
            ElseIf Request.QueryString("p") = "e" Then
                bind_data_cif()
                If Session("show_acc") = "1" Then
                    If Session("cus_search_acc") <> "" Then
                        bind_data_acc_search()
                    Else
                        bind_data_acc()
                    End If
                End If
                'dmsg.Visible = True
                'lblError.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว"
            ElseIf Request.QueryString("p") = "ee" Then
                bind_data_cif()
                If Session("show_acc") = "1" Then
                    If Session("cus_search_acc") <> "" Then
                        bind_data_acc_search()
                    Else
                        bind_data_acc()
                    End If
                End If
                'dmsg.Visible = True
                'lblError.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว"
            Else
                'cls()
                Session("btn_cus_search") = ""
                'Session("cus_search_acc") = ""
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
                                    "ISNULL(a.StartDate,0) StartDate1,  " &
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
                                    "ISNULL(a.AccStatus,'') AccStatus1,  " &
                                    "case when a.CostCenter_1 != '9913' then 'ยังไม่ส่ง' else 'ส่งกลับ' end as CostCenter1,  " &
                                    "case when a.AccStatus = 'A' then 'ยังไม่ปิดบัญชี' else 'ปิดบัญชี' end as AccStatus,  " &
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
                                    "ISNULL(a.StartDate,0) StartDate1,  " &
                                    "case when  a.StartDate is null  " &
                                    "then ''  " &
                                    "else right(isnull(a.StartDate,''),2)+'/'+SUBSTRING(isnull(a.StartDate,''),5,2)+'/'+LEFT(isnull(a.StartDate,''),4) end as StartDate,  " &
                                    "ISNULL(c.MarketCodeName,'') MarketCodeName,  " &
                                    "ISNULL(a.LoanAMT,0) LoanAMT, " &
                                    "ISNULL(d.MethodName,'') MethodName,  " &
                                    "ISNULL(a.ShiftDate,0) ShiftDate, " &
                                    "ISNULL(e.ConventionName,'') ConventionName,  " &
                                    "ISNULL(a.Spread,0) Spread, " &
                                    "ISNULL(a.AccStatus,'') AccStatus1,  " &
                                    "ISNULL(a.IntPaymentCycle,'') IntPaymentCycle,  " &
                                    "case when a.IntPayCycleType = 'M' then 'เดือน' else 'วัน' end as IntPayCycleType,  " &
                                    "ISNULL(a.PrinPaymentCycle,'') PrinPaymentCycle,  " &
                                    "case when a.PrinPayCycleType = 'M' then 'เดือน' else 'วัน' end as PrinPayCycleType,  " &
                                    "ISNULL(a.SendCBSFlag,'') SendCBSFlag,  " &
                                    "ISNULL(a.CostCenter,'') CostCenter,  " &
                                    "ISNULL(a.CostCenter_1,'') CostCenter_1,  " &
                                    "case when a.CostCenter != '9913' then 'ยังไม่ส่ง' else 'ส่งกลับ' end as CostCenter1,  " &
                                    "case when a.AccStatus = 'A' then 'ยังไม่ปิดบัญชี' else 'ปิดบัญชี' end as AccStatus,  " &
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



    Public Shared Function check_exits_acc(id As String) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}


        Dim strsql As [String] = "select ISNULL(CIF,'') CIF from THOR_AccInfo where CIF = @CIF  "
        param(0) = New SqlParameter("@CIF", id)

        dt = Utility.DatabaseConn.getData(strsql, param)

        '===============================





        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function
    Public Shared Function getDel_log_cif(id As String) As String
        Dim strsql As [String] = "select " &
                                "ISNULL(a.CIF,'') CIF, " &
                                "ISNULL(b.type_cust_desc,'') type_cust_desc, " &
                                "ISNULL(a.CusTitle,'')+' '+ISNULL(a.CusName,'')+' '+ISNULL(a.CusSurName,'') fullname, " &
                                "ISNULL(a.CoperateName,'') CoperateName " &
                                "from THOR_CIFInfo a " &
                                "left join mas_type_customer b " &
                                "on a.CusType = b.row_id " &
                                "where a.CIF = @CIF "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@CIF", id)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Try
            txt_log = "ลบ CIF : " + dt.Rows(0)("CIF").ToString
            txt_log += " ประเภทลูกค้า : " + dt.Rows(0)("type_cust_desc").ToString
            If dt.Rows(0)("fullname").ToString.Trim = "" Then
                txt_log += " ชื่อลูกค้า : " + dt.Rows(0)("CoperateName").ToString

            Else
                txt_log += " ชื่อลูกค้า : " + dt.Rows(0)("fullname").ToString
            End If





        Catch ex As Exception
            'lblError.Text = ex.Message
            'dmsg.Visible = True
        End Try




        Return txt_log
    End Function




    Public Shared Function getLog() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = HttpContext.Current.Session("loginname")
            .Log_UserRole = HttpContext.Current.Session("UserRole")
            .Log_CostCenter = HttpContext.Current.Session("costcenter")
            .Log_LogAction = "Update"
            .Log_LogTable = "THOR_AccInfo"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลลูกค้า"



        End With
        Return loginfo
    End Function



    Public Function check_holiday(date1 As Date) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select HO_date from tbl_holidays where HO_date = @HO_date  "
        param(0) = New SqlParameter("@HO_date", Utility.clscheckDatetime.ConvertDateDBTh(date1))

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================
        '===== เช็คว่าตรงกับวันหยุดหรือไม่ 6 = เสาร์ ,0 = อาทิตย์ ======
        Dim date_sat_sun As String = CStr(date1.DayOfWeek)
        '===============================



        If dt.Rows.Count > 0 Or (date_sat_sun = "6" Or date_sat_sun = "0") Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function
    Public Function check_holiday1(date1 As Date) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        '===== เช็คว่าตรงกันวันหยุดหรือไม่ ====
        Dim strsql As [String] = "select HO_date from tbl_holidays where HO_date = @HO_date  "
        param(0) = New SqlParameter("@HO_date", Utility.clscheckDatetime.ConvertDateDBTh(date1))

        dt = Utility.DatabaseConn.getData(strsql, param)
        '===============================




        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function


    Private Sub btnCancel_click(sender As Object, e As EventArgs)
        Throw New NotImplementedException()
    End Sub


    Protected Sub img_search_Click(sender As Object, e As ImageClickEventArgs) Handles img_search.Click
        Dim dt As New DataTable
        'Session("show_acc") = ""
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
            'Session("cus_search_cif") = ""
        End If

        ' dgv_cif.SelectedIndex = -1


    End Sub
    Protected Sub btnCancel_Click1(sender As Object, e As EventArgs) Handles btnCancel.Click
        'clearscreen()
        Dim url As String = "../UCTR/Customer_Loan.aspx"

        Response.Redirect(url)
    End Sub



    Protected Sub btnadd_cif_Click(sender As Object, e As EventArgs) Handles btnadd_cif.Click
        Response.Redirect("~/uctr/add_cif.aspx")
    End Sub

    Public Shared Function check_sent_cbs(id As String) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}


        Dim strsql As [String] = "select ISNULL(AccountNo,'') AccountNo from THOR_RateToCBS where AccountNo = @AccountNo  "
        param(0) = New SqlParameter("@AccountNo", id)

        dt = Utility.DatabaseConn.getData(strsql, param)

        '===============================

        Dim dt_pay As New Data.DataTable
        Dim param_pay As SqlParameter() = New SqlParameter(1) {}


        Dim strsql_pay As [String] = "select ISNULL(AccountNo,'') AccountNo from THOR_PayPrincipleInfo where AccountNo = @AccountNo  "
        param_pay(0) = New SqlParameter("@AccountNo", id)

        dt_pay = Utility.DatabaseConn.getData(strsql_pay, param_pay)

        '===============================

        Dim dt_withdraw As New Data.DataTable
        Dim param_withdraw As SqlParameter() = New SqlParameter(1) {}


        Dim strsql_withdraw As [String] = "select ISNULL(AccountNo,'') AccountNo from THOR_WithdrawPrincipalInfo where AccountNo = @AccountNo  "
        param_withdraw(0) = New SqlParameter("@AccountNo", id)

        dt_withdraw = Utility.DatabaseConn.getData(strsql_withdraw, param_withdraw)

        '===============================

        If dt.Rows.Count > 0 Or dt_pay.Rows.Count > 0 Or dt_withdraw.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        'Return True
    End Function
    Public Shared Function check_date_over_startdate(id As String) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}


        Dim strsql As [String] = "select ISNULL(StartDate,'') StartDate from THOR_AccInfo where AccountNo = @AccountNo  "
        param(0) = New SqlParameter("@AccountNo", id)

        dt = Utility.DatabaseConn.getData(strsql, param)

        '===============================





        If dt.Rows.Count > 0 Then
            If dt.Rows(0)("StartDate").ToString <> "" Then
                If CInt(dt.Rows(0)("StartDate").ToString) <=
                    Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date) Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If


        Else
            Return False

        End If
        'Return True
    End Function
    Public Shared Function getDel_log_acc(id As String) As String
        Dim strsql As [String] = "Select    " &
                                "ISNULL(a.AccountNo,'') AccountNo,    " &
                                "ISNULL(a.CIF,'') CIF,    " &
                                "ISNULL(a.AccountName,'') AccountName,    " &
                                "TypeName = (select isnull(TypeName,'') TypeName from THOR_ProductType where TypeCode = a.typecode),  " &
                                "SubTypeName = (select isnull(SubTypeName,'') SubTypeName from THOR_ProductSubType where TypeCode+SubTypeCode = a.TypeCode+a.SubTypeCode),  " &
                                "MarketCodeName = (select isnull(MarketCodeName,'') MarketCodeName from THOR_MarketCode where TypeCode+SubTypeCode+MarketCode = a.TypeCode+a.SubTypeCode+a.MarketCode),  " &
                                "case when  a.StartDate is null    " &
                                "then ''    " &
                                "else right(isnull(a.StartDate,''),2)+'/'+SUBSTRING(isnull(a.StartDate,''),5,2)+'/'+LEFT(isnull(a.StartDate,''),4) end as StartDate,    " &
                                "ISNULL(a.LoanAMT,0) LoanAMT,  " &
                                "ISNULL(b.MethodName,'') MethodName,    " &
                                "ISNULL(a.ShiftDate,0) ShiftDate,    " &
                                "ISNULL(c.ConventionName,'') ConventionName,    " &
                                "ISNULL(a.Spread,0) Spread,    " &
                                "ISNULL(cast(a.IntPaymentCycle as varchar),0) + ' '+  " &
                                "case when a.IntPayCycleType is null then ''   " &
                                "when a.IntPayCycleType = 'M' then 'เดือน'   " &
                                "when a.IntPayCycleType = 'D' then 'วัน'   " &
                                "end as IntPayCycleType,   " &
                                "ISNULL(cast(a.PrinPaymentCycle as varchar),'') + ' '+  " &
                                "case when a.PrinPayCycleType is null then ''   " &
                                "when a.PrinPayCycleType = 'M' then 'เดือน'   " &
                                "when a.PrinPayCycleType = 'D' then 'วัน'   " &
                                "end as PrinPayCycleType,   " &
                                "case when a.PayDayCycleType is null then ''   " &
                                "when a.PayDayCycleType = 'AD' then 'ทุกวันที่'   " &
                                "when a.PayDayCycleType = 'EM' then 'ทุกสิ้นเดือน'  " &
                                "when a.PayDayCycleType = 'NO' then 'ไม่ระบุ'  " &
                                "end as PayDayCycleType,   " &
                                "ISNULL(cast(a.PaymentDayCycle as varchar),'') PaymentDayCycle,  " &
                                "case when a.AccStatus is null then ''   " &
                                "when a.AccStatus = 'C' then 'ปิดบัญชี'   " &
                                "when a.AccStatus = 'A' then 'ยังไม่ปิดบัญชี'   " &
                                "end as AccStatus,   " &
                                "case when  a.CloseAccDate is null    " &
                                "then ''    " &
                                "else right(isnull(a.CloseAccDate,''),2)+'/'+SUBSTRING(isnull(a.CloseAccDate,''),5,2)+'/'+LEFT(isnull(a.CloseAccDate,''),4) end as CloseAccDate  ,  " &
                                "case when a.SendCBSFlag is null then ''   " &
                                "when a.SendCBSFlag = '1' then 'ส่ง'   " &
                                "when a.SendCBSFlag = '0' then 'ไม่ส่ง'   " &
                                "end as SendCBSFlag,   " &
                                "ISNULL(a.InterestRate,0) InterestRate,  " &
                                "ISNULL(a.DrawnLoanAMT,0) DrawnLoanAMT,  " &
                                "ISNULL(a.BalanceAMT,0) BalanceAMT,  " &
                                "ISNULL(a.AccuredInterest,0) AccuredInterest,  " &
                                "case when  a.LastPaymentDate is null    " &
                                "then ''    " &
                                "else right(isnull(a.LastPaymentDate,''),2)+'/'+SUBSTRING(isnull(a.LastPaymentDate,''),5,2)+'/'+LEFT(isnull(a.LastPaymentDate,''),4) end as LastPaymentDate  ,  " &
                                "case when  a.NextIntDueDate is null    " &
                                "then ''    " &
                                "else right(isnull(a.NextIntDueDate,''),2)+'/'+SUBSTRING(isnull(a.NextIntDueDate,''),5,2)+'/'+LEFT(isnull(a.NextIntDueDate,''),4) end as NextIntDueDate  ,  " &
                                "case when  a.NextPrinDueDate is null    " &
                                "then ''    " &
                                "else right(isnull(a.NextPrinDueDate,''),2)+'/'+SUBSTRING(isnull(a.NextPrinDueDate,''),5,2)+'/'+LEFT(isnull(a.NextPrinDueDate,''),4) end as NextPrinDueDate  ,  " &
                                "ISNULL(a.NextPaymentAMT,0) NextPaymentAMT,  " &
                                "ISNULL(a.UserInsert,'') UserInsert,  " &
                                "case when  a.InsertDateTime is null    " &
                                "then ''    " &
                                "else right(isnull(left(a.InsertDateTime,8),''),2)+'/'+SUBSTRING(isnull(left(a.InsertDateTime,8),''),5,2)+'/'+LEFT(isnull(left(a.InsertDateTime,8),''),4) end  " &
                                "+'-'+  " &
                                "case when  a.InsertDateTime is null    " &
                                "then ''    " &
                                "else left(isnull(right(a.InsertDateTime,6),''),2)+':'+SUBSTRING(isnull(right(a.InsertDateTime,6),''),3,2)+':'+right(isnull(right(a.InsertDateTime,6),''),2) end as InsertDateTime,  " &
                                "ISNULL(a.UserUpdate,'') UserUpdate,  " &
                                "case when  a.UpdateDateTime is null    " &
                                "then ''    " &
                                "else right(isnull(left(a.UpdateDateTime,8),''),2)+'/'+SUBSTRING(isnull(left(a.UpdateDateTime,8),''),5,2)+'/'+LEFT(isnull(left(a.UpdateDateTime,8),''),4) end  " &
                                "+'-'+  " &
                                "case when  a.UpdateDateTime is null    " &
                                "then '' " &
                                "else left(isnull(right(a.UpdateDateTime,6),''),2)+'/'+SUBSTRING(isnull(left(a.UpdateDateTime,8),''),12,2)+'/'+right(isnull(right(a.UpdateDateTime,6),''),2) end  " &
                                "as UpdateDateTime " &
                                "from THOR_AccInfo a " &
                                "left join THOR_ComputeMethod b " &
                                "on b.MethodCode = a.MethodCode " &
                                "left join THOR_Convention c " &
                                "on c.ConventionCode = a.ConventionCode " &
                                "where a.AccountNo = @AccountNo "




        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", id)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""

        Try



            txt_log = " ลบบัญชีสินเชื่อ CIF : " + dt.Rows(0)("CIF").ToString
            txt_log += " เลขที่บัญชีสินเชื่อ : " + dt.Rows(0)("AccountNo").ToString
            txt_log += " ชื่อบัญชีลูกค้า : " + dt.Rows(0)("AccountName").ToString
            txt_log += " ประเภทสินเชื่อหลัก : " + dt.Rows(0)("TypeName").ToString
            txt_log += " ประเภทสินเชื่อ : " + dt.Rows(0)("SubTypeName").ToString
            txt_log += " ผลิตภัณฑ์ : " + dt.Rows(0)("MarketCodeName").ToString
            txt_log += " วันที่เริ่มต้นคำนวณ/วันที่เริ่มต้นสัญญา : " + dt.Rows(0)("StartDate").ToString
            txt_log += " วงเงินกู้ทั้งหมด : " + dt.Rows(0)("LoanAMT").ToString
            txt_log += " วิธีการคำนวณ : " + dt.Rows(0)("MethodName").ToString
            txt_log += " จำนวนวันในการ Shift : " + dt.Rows(0)("ShiftDate").ToString
            txt_log += " วิธีการปรับวันหยุด : " + dt.Rows(0)("ConventionName").ToString
            txt_log += " ส่วนต่างอัตราดอกเบี้ย : " + dt.Rows(0)("Spread").ToString
            txt_log += " รอบการจ่ายดอกเบี้ย : " + dt.Rows(0)("IntPayCycleType").ToString
            txt_log += " รอบการชำระเงินต้น : " + dt.Rows(0)("PrinPayCycleType").ToString
            txt_log += " ประเภทการชำระดอกเบี้ย/เงินต้น : " + dt.Rows(0)("PayDayCycleType").ToString
            txt_log += " ชำระดอกเบี้ย/เงินต้นทุกวันที่ : " + dt.Rows(0)("PaymentDayCycle").ToString
            txt_log += " วันที่ชำระดอกเบี้ยครั้งแรก : " + dt.Rows(0)("FirstIntPayDate").ToString
            txt_log += " สถานะบัญชี : " + dt.Rows(0)("AccStatus").ToString
            txt_log += " วันที่ปิดบัญชี : " + dt.Rows(0)("CloseAccDate").ToString
            txt_log += " นำส่งข้อมูลให้ระบบ CBS : " + dt.Rows(0)("SendCBSFlag").ToString
            txt_log += " อัตราดอกเบี้ย Compounded THOR ปัจจุบัน : " + dt.Rows(0)("InterestRate").ToString
            txt_log += " วงเงินกู้ที่ได้เบิกใช้ไปล่าสุด : " + dt.Rows(0)("DrawnLoanAMT").ToString
            txt_log += " จำนวนเงินต้นคงเหลือล่าสุดตามสัญญา : " + dt.Rows(0)("BalanceAMT").ToString
            txt_log += " ดอกเบี้ยค้างรับสะสมล่าสุดตามสัญญา : " + dt.Rows(0)("AccuredInterest").ToString
            txt_log += " วันที่ชำระครั้งสุดท้าย : " + dt.Rows(0)("LastPaymentDate").ToString
            txt_log += " วันที่ครบกำหนดชำระดอกเบี้ยครั้งถัดไป : " + dt.Rows(0)("NextIntDueDate").ToString
            txt_log += " วันที่ครบกำหนดชำระเงินต้นครั้งถัดไป : " + dt.Rows(0)("NextPrinDueDate").ToString
            txt_log += " จำนวนเงินต้นที่ต้องชำระในงวดถัดไป : " + dt.Rows(0)("NextPaymentAMT").ToString
            txt_log += " รหัสส่วนบุคคล ที่บันทึกข้อมูล : " + dt.Rows(0)("UserInsert").ToString
            txt_log += " วันที่บันทึกข้อมูล : " + dt.Rows(0)("InsertDateTime").ToString
            txt_log += " รหัสส่วนบุคคล ที่ปรับปรุงข้อมูลครั้งล่าสุด : " + dt.Rows(0)("UserUpdate").ToString
            txt_log += " วันที่ปรับปรุงข้อมูลครั้งล่าสุด : " + dt.Rows(0)("UpdateDateTime").ToString






        Catch ex As Exception
            'lblError.Text = ex.Message
            'dmsg.Visible = True
        End Try




        Return txt_log
    End Function

    Public Shared Function getOld_log_acc_update_bsent(row_id As String) As String
        Dim strsql As [String] = "select " &
                                    "ISNULL(b.CIF,'') CIF, " &
                                    "ISNULL(a.AccountNo,'') AccountNo, " &
                                    "ISNULL(a.AccountName,'') AccountName " &
                                    "from THOR_AccInfo a  " &
                                    "left join THOR_CIFInfo b " &
                                    "on a.CIF = b.CIF " &
                                    "where a.AccountNo = @AccountNo "




        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", row_id)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Dim acc_detail As String
        Try


            acc_detail = "เลขที่ CIF : " + dt.Rows(0)("CIF").ToString
            acc_detail += "เลขที่บัญชี : " + dt.Rows(0)("AccountNo").ToString
            acc_detail += "ชื่อบัญชี : " + dt.Rows(0)("AccountName").ToString + " ยังไม่ส่งข้อมูลให้ผู้บันทึกข้อมูลหลัก"



            txt_log = acc_detail





        Catch ex As Exception
            'lblError.Text = ex.Message
            'dmsg.Visible = True
        End Try




        Return txt_log
    End Function

    Public Shared Function getOld_log_acc_update_bback(row_id As String) As String
        Dim strsql As [String] = "select " &
                                    "ISNULL(b.CIF,'') CIF, " &
                                    "ISNULL(a.AccountNo,'') AccountNo, " &
                                    "ISNULL(a.AccountName,'') AccountName " &
                                    "from THOR_AccInfo a  " &
                                    "left join THOR_CIFInfo b " &
                                    "on a.CIF = b.CIF " &
                                    "where a.AccountNo = @AccountNo "




        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", row_id)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Dim acc_detail As String
        Try


            acc_detail = "เลขที่ CIF : " + dt.Rows(0)("CIF").ToString
            acc_detail += "เลขที่บัญชี : " + dt.Rows(0)("AccountNo").ToString
            acc_detail += "ชื่อบัญชี : " + dt.Rows(0)("AccountName").ToString + " ส่งข้อมูลให้ผู้บันทึกข้อมูลหลักแล้ว"



            txt_log = acc_detail





        Catch ex As Exception
            'lblError.Text = ex.Message
            'dmsg.Visible = True
        End Try




        Return txt_log
    End Function
    Public Shared Function getCurrent_acc(id As String) As String
        Dim txt_log As [String] = ""


        Dim strsql As [String] = "select " &
                                    "ISNULL(b.CIF,'') CIF, " &
                                    "ISNULL(a.AccountNo,'') AccountNo, " &
                                    "ISNULL(a.AccountName,'') AccountName " &
                                    "from THOR_AccInfo a  " &
                                    "left join THOR_CIFInfo b " &
                                    "on a.CIF = b.CIF " &
                                    "where a.AccountNo = @AccountNo "




        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", id)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim acc_detail As String
        Try


            acc_detail = "เลขที่ CIF : " + dt.Rows(0)("CIF").ToString
            acc_detail += "เลขที่บัญชี : " + dt.Rows(0)("AccountNo").ToString
            acc_detail += "ชื่อบัญชี : " + dt.Rows(0)("AccountName").ToString + " ส่งข้อมูลให้ผู้บันทึกข้อมูลหลัก และส่งข้อมูลให้ระบบ CBS"



            txt_log = acc_detail





        Catch ex As Exception
            'lblError.Text = ex.Message
            'dmsg.Visible = True
        End Try









        Return txt_log
    End Function
    <WebMethod()>
    Public Shared Function deletecif(id As String) As String

        If check_exits_acc(id) = True Then
            Return "faild"
        Else
            Dim loginfo As New clsLog



            loginfo = getLog_del()

            Dim txt_log As [String] = ""





            loginfo.Log_LogCondition = getDel_log_cif(id)
            loginfo.Log_LogAction = "Delete"



            Try
                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@CIF", id)
                Utility.DatabaseConn.deleteData("THOR_CIFInfo", paramwhere1)


                loginfo.insertData()
                Return "success"

            Catch ex As Exception

                loginfo.insertData()


            End Try
        End If


    End Function
    <WebMethod()>
    Public Shared Function deleteacc(id As String) As String

        If check_sent_cbs(id) = True Then
            Return "faild"
        ElseIf check_date_over_startdate(id) = True Then
            Return "faild_startdate"
        Else
            Dim loginfo As New clsLog



            loginfo = getLog_del()

            Dim txt_log As [String] = ""





            loginfo.Log_LogCondition = getDel_log_acc(id)
            loginfo.Log_LogAction = "Delete"



            Try
                Dim paramwhere_THOR_AccInfo As SqlParameter() = New SqlParameter(1) {}
                paramwhere_THOR_AccInfo(0) = New SqlParameter("@AccountNo", id)
                Utility.DatabaseConn.deleteData("THOR_AccInfo", paramwhere_THOR_AccInfo)

                'Dim paramwhere_THOR_PayPrincipleInfo As SqlParameter() = New SqlParameter(1) {}
                'paramwhere_THOR_PayPrincipleInfo(0) = New SqlParameter("@AccountNo", id)
                'Utility.DatabaseConn.deleteData("THOR_PayPrincipleInfo", paramwhere_THOR_PayPrincipleInfo)

                'Dim paramwhere_THOR_WithdrawPrincipalInfo As SqlParameter() = New SqlParameter(1) {}
                'paramwhere_THOR_WithdrawPrincipalInfo(0) = New SqlParameter("@AccountNo", id)
                'Utility.DatabaseConn.deleteData("THOR_WithdrawPrincipalInfo", paramwhere_THOR_WithdrawPrincipalInfo)


                loginfo.insertData()
                Return "success"

            Catch ex As Exception

                loginfo.insertData()


            End Try
        End If


    End Function
    Public Shared Function getLog_del() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = HttpContext.Current.Session("loginname")
            .Log_UserRole = HttpContext.Current.Session("UserRole")
            .Log_CostCenter = HttpContext.Current.Session("costcenter")
            .Log_LogAction = "Delete"
            .Log_LogTable = "THOR_AccInfo"
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการข้อมูลลูกค้า"



        End With
        Return loginfo
    End Function
    Private Shared Function check_first_withdraw(accno As String) As String
        Dim strsql As [String] = "select WithdrawDate from THOR_WithdrawPrincipalInfo where AccountNo = @AccountNo and WithdrawNo = 1 "

        Dim first_date_withdraw As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", accno)

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            first_date_withdraw = dt.Rows(0)("WithdrawDate").ToString
        Else
            first_date_withdraw = ""
        End If
        Return first_date_withdraw
    End Function
    Private Shared Function get_first_payint(accno As String) As String
        Dim strsql As [String] = "select LastPaymentDate_not_business from THOR_AccInfo where AccountNo = @AccountNo "

        Dim LastPaymentDate_not_business As String
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", accno)

        dt = Utility.DatabaseConn.getData(strsql, param)

        If dt.Rows.Count > 0 Then
            LastPaymentDate_not_business = dt.Rows(0)("LastPaymentDate_not_business").ToString
        Else
            LastPaymentDate_not_business = ""
        End If
        Return LastPaymentDate_not_business
    End Function
    <WebMethod()>
    Public Shared Function sent_acc(id As String) As String
        Try

            If check_first_withdraw(id) = "" Then
                Return "no_first_withdraw"
                Exit Function
            End If



            If check_first_withdraw(id) >= get_first_payint(id) Then
                Return "firstwithdraw_fail"
                Exit Function
            End If

            Dim txt_log As String
            HttpContext.Current.Session("cif_for_show_acc") = get_id_cif(id)
            'hdstatus_btnsave.Value = "edit"
            Dim loginfo As New clsLog
            loginfo = getLog()
            loginfo.Log_LogAction = "Update"
            txt_log = getOld_log_acc_update_bsent(id)

            Dim paramupdate As SqlParameter() = New SqlParameter(4) {}
            paramupdate(0) = New SqlParameter("@CostCenter_1", "9913")
            paramupdate(1) = New SqlParameter("@UserUpdate", HttpContext.Current.Session("loginname"))
            paramupdate(2) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
            paramupdate(3) = New SqlParameter("@SendCBSFlag", "1")


            Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
            paramwhere1(0) = New SqlParameter("@AccountNo", id)
            Utility.DatabaseConn.updateData("THOR_AccInfo", paramupdate, " where AccountNo = @AccountNo ", paramwhere1)
            loginfo.Log_LogCondition = txt_log + " | " + getCurrent_acc(id)
            loginfo.insertData()

            Return "success"
        Catch ex As Exception
            Return "faild"
        End Try



        'lblError.Text = "ส่งข้อมูลให้ผู้บันทึกข้อมูลหลักเรียบร้อย"
        'dmsg.Visible = True

        'If HttpContext.Current.Session("show_acc") = "1" Then
        '    bind_data_acc()
        'Else
        '    bind_data_acc_search()
        'End If

        'ErrorMessage_error(Me, "", "ส่งข้อมูลให้ผู้บันทึกข้อมูลหลักเรียบร้อย", "", "success")



    End Function


    <WebMethod()>
    Public Shared Function sent_acc_back(id As String) As String
        Try


            Dim txt_log As String
            HttpContext.Current.Session("cif_for_show_acc") = get_id_cif(id)
            'hdstatus_btnsave.Value = "edit"
            Dim loginfo As New clsLog
            loginfo = getLog()
            loginfo.Log_LogAction = "Update"
            txt_log = getOld_log_acc_update_bback(id)

            Dim paramupdate As SqlParameter() = New SqlParameter(4) {}
            paramupdate(0) = New SqlParameter("@CostCenter_1", DBNull.Value)
            paramupdate(1) = New SqlParameter("@UserUpdate", HttpContext.Current.Session("loginname"))
            paramupdate(2) = New SqlParameter("@UpdateDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
            paramupdate(3) = New SqlParameter("@SendCBSFlag", "0")


            Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
            paramwhere1(0) = New SqlParameter("@AccountNo", id)
            Utility.DatabaseConn.updateData("THOR_AccInfo", paramupdate, " where AccountNo = @AccountNo ", paramwhere1)
            loginfo.Log_LogCondition = txt_log + " | " + getCurrent_acc(id)
            loginfo.insertData()

            Return "success"
        Catch ex As Exception
            Return "faild"
        End Try



        'lblError.Text = "ส่งข้อมูลให้ผู้บันทึกข้อมูลหลักเรียบร้อย"
        'dmsg.Visible = True

        'If HttpContext.Current.Session("show_acc") = "1" Then
        '    bind_data_acc()
        'Else
        '    bind_data_acc_search()
        'End If

        'ErrorMessage_error(Me, "", "ส่งข้อมูลให้ผู้บันทึกข้อมูลหลักเรียบร้อย", "", "success")



    End Function



End Class
