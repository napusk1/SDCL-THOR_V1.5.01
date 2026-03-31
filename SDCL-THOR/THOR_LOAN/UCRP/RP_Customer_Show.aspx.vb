
Imports System.Data
Imports System.Data.SqlClient

Partial Class UCRP_RP_User_Show


    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Dim htmlTable As New StringBuilder()
    Private Sub RP_User_Show_init(sender As Object, e As EventArgs) Handles Me.Init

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


        If Not Page.IsPostBack Then
            binddata()


        End If
    End Sub
    Sub binddata()


        'หัวรายงาน
        'Font
        htmlTable.Append("<table style='font-size:14pt; font-family:TH SarabunPSK,Ms sans serif,Arial;' width='100%'>")
        'Logo
        'htmlTable.Append("<tr><td align='left' width='30%'><font size='2'></font></td><td align='center' width='50%'><font size='6'><img src='../Images/GSB_logo.gif'></font></td><td align='left' width='30%'><font size='1'></font></td><td align='right' width='20%'><font size='3'></font></td></tr>")
        'ชื่อโครงการ
        htmlTable.Append("<tr><td align='left' width='30%'><font size='2'></font></td><td align='center' width='50%'><font size='5'><b><u>รายงานข้อมูลลูกค้า</u></b></font></td><td align='left' width='30%'><font size='1'></font></td><td align='right' width='20%'><font size='3'></font></td></tr>")

        'ชื่อรายงาน / วัน เวลาที่พิมพ์
        htmlTable.Append("<tr><td align='left' width='30%'><font size='2'></font></td><td align='center' width='50%'><font size='5'></font></td><td align='left' width='30%'><font size='1'></font></td><td align='right' width='20%'><font size='3'>" + Date.Now + "</font></td></tr>")
        'htmlTable.Append("<tr><td align='left' width='30%'><font size='2'></font></td><td align='center' width='50%'><font size='5'><u><b>สิ้นสุด ณ วันที่ " + date_sql + "</b></u></font></td><td align='left' width='30%'><font size='1'></font></td><td align='right' width='20%'><font size='3'>" + Date.Now + "</font></td></tr>")

        htmlTable.Append("</table>")


        'detail
        htmlTable.Append(report)









        DBDataPlaceHolder.Controls.Add(New Literal() With {
              .Text = htmlTable.ToString()
          })

    End Sub
    Protected Sub close_Click(sender As Object, e As EventArgs) Handles close.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "onclick", "window.close()", True)
    End Sub
    Private Function get_data_cif() As DataTable
        Dim dt_cif = New DataTable()
        Dim strsql_cif As [String] = "select " &
                            "ISNULL(a.CIF,'') CIF, " &
                            "ISNULL(b.type_cust_desc,'') type_cust_desc, " &
                            "ISNULL(a.CusType,'') CusType, " &
                            "ISNULL(a.CusTitle,'') CusTitle, " &
                            "ISNULL(a.CusName,'') CusName, " &
                            "ISNULL(a.CusSurName,'') CusSurName, " &
                            "ISNULL(a.CoperateName,'') CoperateName " &
                            "from THOR_CIFInfo a " &
                            "left join mas_type_customer b " &
                            "on a.CusType = b.row_id where 1=1 "


        If Session("rp_cus_search_by") <> "0" Then
            strsql_cif += " and a.cif = @cif "
        End If

        strsql_cif += " order by CIF "

        Dim param_cif As SqlParameter() = New SqlParameter(1) {}
        If Session("rp_cus_cif") <> "" Then
            param_cif(0) = New SqlParameter("@cif", Session("rp_cus_cif"))

        Else
            param_cif(0) = New SqlParameter("@cif", "")
        End If

        dt_cif = Utility.DatabaseConn.getData(strsql_cif, param_cif)


        Return dt_cif

    End Function
    Private Function get_data_acc(cif As String) As DataTable
        Dim dt_acc = New DataTable()
        Dim strsql_acc As [String] = "select  " &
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
                                "where a.cif = @cif "

        Dim param_acc As SqlParameter() = New SqlParameter(1) {}


        param_acc(0) = New SqlParameter("@cif", cif)



        dt_acc = Utility.DatabaseConn.getData(strsql_acc, param_acc)


        Return dt_acc

    End Function

    Private Function data_report_withdraw(acc_No As String) As DataTable
        Dim strsql As [String] = "select  " &
                                "case when  a.WithdrawDate is null      " &
                                "then ''      " &
                                "else right(isnull(a.WithdrawDate,''),2)+'/'+SUBSTRING(isnull(a.WithdrawDate,''),5,2)+'/'+LEFT(isnull(a.WithdrawDate,''),4) end as WithdrawDate,      " &
                                "ISNULL(a.WithdrawAMT,0) WithdrawAMT  " &
                                "from THOR_WithdrawPrincipalInfo a  " &
                                "where a.AccountNo = @AccountNo "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@AccountNo", acc_No)



        dt = Utility.DatabaseConn.getData(strsql, param)


        Return dt

    End Function
    Private Function data_report_prinpay(acc_no As String) As DataTable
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


        param(0) = New SqlParameter("@AccountNo", acc_no)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Return dt

    End Function
    Private Function report() As String
        get_data_cif()

        Dim html As String = ""


        html += "<style type='text/css'>"
        '==== style ข้อมูลลูกค้า ====
        html += ".tg  {border: none;font-family:TH SarabunPSK;page-break-inside: avoid;}"
        html += ".tg td{border: none;font-size:14pt;"
        html += "  overflow:hidden;word-break:normal;}"
        html += ".tg th{border: none;font-size:14pt;"
        html += "  font-weight:normal;overflow:hidden;word-break:normal;}"
        html += ".tg .tg-9xqu{border: none;font-size:11pt;text-align:right;vertical-align:top}"
        html += ".tg .tg-pimq{border: none;font-weight:bold;text-align:left;text-decoration:underline;vertical-align:top}"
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


        '====================================
        html += "<body>"


        '===== ข้อมูล cif และบัญชี =====
        For i As Integer = 0 To get_data_cif.Rows.Count - 1
            html += "<table class='tg' width='100%'>"
            html += "<tbody>"
            html += "  <tr>"
            html += "    <td class='tg-pimq'><font size='5'>ข้อมูล CIF</font></td>"
            html += "  </tr>"
            html += "  <tr>"
            html += "    <td class='tg-ltad'><span style='font-weight:bold'>เลขที่ CIF</span> : " + get_data_cif.Rows(i)("CIF").ToString + "</td>"
            html += "  </tr>"
            html += "  <tr>"
            html += "    <td class='tg-ltad'><span style='font-weight:bold'>ประเภทข้อมูลลูกค้า</span> : " + get_data_cif.Rows(i)("type_cust_desc").ToString + "</td>"
            html += "  </tr>"
            If get_data_cif.Rows(i)("CusType").ToString = "1" Then 'บุคคลธรรมดา
                html += "  <tr>"
                html += "    <td class='tg-ltad'><span style='font-weight:bold'>คำนำหน้าชื่อ</span> : " + get_data_cif.Rows(i)("CusTitle").ToString + "</td>"
                html += "  </tr>"
                html += "  <tr>"
                html += "    <td class='tg-ltad'><span style='font-weight:bold'>ชื่อ</span> : " + get_data_cif.Rows(i)("CusName").ToString + "</td>"
                html += "  </tr>"
                html += "  <tr>"
                html += "    <td class='tg-ltad'><span style='font-weight:bold'>นามสกุล </span>: " + get_data_cif.Rows(i)("CusSurName").ToString + "</td>"
                html += "  </tr>"

            Else
                html += "  <tr>"
                html += "    <td class='tg-ltad'><span style='font-weight:bold'>ชื่อนิติบุคคล </span>: " + get_data_cif.Rows(i)("CoperateName").ToString + "</td>"
                html += "  </tr>"


            End If
            html += "</tbody>"
            html += "</table>"

            Dim acc_no As String
            If get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows.Count > 0 Then
                For ii As Integer = 0 To get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows.Count - 1
                    acc_no = get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("AccountNo").ToString
                    html += "<table class='tg' width='100%'>"
                    html += "<tbody>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold;text-decoration: underline;'><font size='5'>เลขที่บัญชีสินเชื่อ " + CStr(ii + 1) + "</font></span></td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>เลขที่บัญชีสินเชื่อ : </span>" + acc_no + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>ชื่อบัญชีลูกค้า : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("AccountName").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>วันที่เริ่มต้นสัญญา : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("StartContractDate").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>วันที่สิ้นสุดสัญญา : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("EndContractDate").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>วันที่เริ่มต้นคำนวณ : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("StartDate").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>ประเภทสินเชื่อ : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("type_loan").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>วงเงินที่ขอกู้ทั้งหมด : </span>" + String.Format("{0:#,##0.00}", CDbl(get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("LoanAMT").ToString)) + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>วิธีที่ใช้ในการคำนวณ : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("MethodName").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>จำนวนในการ Shift : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("ShiftDate").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>วิธีการปรับวันหยุด : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("ConventionName").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>ส่วนต่างอัตราดอกเบี้ยที่คิดกับลูกค้า (Spread) : </span>" + String.Format("{0:#,##0.00000}", CDbl(get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("Spread").ToString)) + "%</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>รอบการจ่ายดอกเบี้ย : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("IntPaymentCycle").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("PaymentDayCycle").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>วันที่ First Payment : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("FirstIntPayDate").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>รอบการชำระเงินต้น : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("PrinPaymentCycle").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>ส่งอัตราดอกเบี้ย THOR ให้ CBS : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("SendCBSFlag").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>สถานะบัญชี : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("AccStatus").ToString + "</td>"
                    html += "  </tr>"
                    html += "  <tr>"
                    html += "    <td class='tg-ltad'><span style='font-weight:bold'>วันที่ปิดบัญชี : </span>" + get_data_acc(get_data_cif.Rows(i)("CIF").ToString).Rows(ii)("CloseAccDate").ToString + "</td>"
                    html += "  </tr>"
                    html += "</tbody>"
                    html += "</table>"
                    '====================================

                    '===== ข้อมูลการเบิกเงินต้น =====


                    If data_report_withdraw(acc_no).Rows.Count > 0 Then

                        html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'>"
                        html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการเบิกเงินต้น</td></tr></table>"
                        html += "<table class='tg1' style='margin-right: auto;'>"
                        html += "<thead>"
                        html += "  <tr>"
                        html += "    <th class='tg1-62xo' width = '100px'>ลำดับที่</td>"
                        html += "    <th class='tg1-62xo' width = '100px'>วันที่เบิกเงินต้น</td>"
                        html += "    <th class='tg1-62xo' width = '150px'>จำนวนเงินต้นที่เบิก</td>"
                        html += "  </tr>"
                        html += "</thead>"
                        html += "<tbody>"




                        For iii As Integer = 0 To data_report_withdraw(acc_no).Rows.Count - 1

                            html += "  <tr>"
                            html += "    <td class='tg1-baqh'>" + CStr(iii + 1) + "</td>"
                            html += "    <td class='tg1-baqh'>" + data_report_withdraw(acc_no).Rows(iii)("WithdrawDate").ToString + "</td>"
                            html += "    <td class='tg1-lqy6'>" + String.Format("{0:#,##0.00}", CDbl(data_report_withdraw(acc_no).Rows(iii)("WithdrawAMT").ToString)) + "</td>"
                            html += "  </tr>"



                        Next
                        html += "</tbody>"
                        html += "</table>"
                    Else
                        html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'>"
                        html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการเบิกเงินต้น</td></tr>"
                        html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;'>- ไม่มีข้อมูลรายละเอียดการเบิกเงินต้น</td></tr></table>"
                        'html += "</tbody>"
                        'html += "</table>"
                    End If
                    '====================================
                    '===== ข้อมูลการชำระเงินต้น =====

                    If data_report_prinpay(acc_no).Rows.Count > 0 Then
                        html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'>"
                        html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการชำระเงินต้น</td></tr></table>"
                        html += "<table class='tg1' style='margin-right: auto;'>"
                        html += "<thead>"
                        html += "  <tr>"
                        html += "    <th class='tg1-62xo' width='100px'>ลำดับที่</td>"
                        html += "    <th class='tg1-62xo' width='100px'>งวดที่</td>"
                        html += "    <th class='tg1-62xo' width='100px'>วันที่ชำระเงินต้น</td>"
                        html += "    <th class='tg1-62xo' width='150px'>เงินต้นที่ต้องชำระ</td>"
                        html += "  </tr>"
                        html += "</thead>"
                        html += "<tbody>"
                        For iiii As Integer = 0 To data_report_prinpay(acc_no).Rows.Count - 1
                            html += "  <tr>"
                            html += "    <td class='tg1-baqh'>" + CStr(iiii + 1) + "</td>"
                            html += "    <td class='tg1-baqh'>" + data_report_prinpay(acc_no).Rows(iiii)("PayNo").ToString + "</td>"
                            html += "    <td class='tg1-baqh'>" + data_report_prinpay(acc_no).Rows(iiii)("PayContractDate").ToString + "</td>"
                            html += "    <td class='tg1-lqy6'>" + String.Format("{0:#,##0.00}", CDbl(data_report_prinpay(acc_no).Rows(iiii)("PercentPayment").ToString)) + "</td>"
                            html += "  </tr>"

                        Next
                        html += "</tbody>"
                        html += "</table>"
                    Else
                        html += "<table width='100%' style='border: none;font-family:TH SarabunPSK;page-break-inside: avoid;'>"
                        html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;text-decoration:underline;'>ข้อมูลรายละเอียดการชำระเงินต้น</td></tr>"
                        html += "<tr><td style='font-size:14pt;font-weight:bold;text-align:left;'>- ไม่มีข้อมูลรายละเอียดการชำระเงินต้น</td></tr></table>"
                        'html += "</tbody>"
                        'html += "</table>"
                    End If

                    '====================================
                Next
            Else
                html += "<table class='tg' width='100%'>"
                html += "<tbody>"
                html += "  <tr>"
                html += "    <td class='tg-ltad'><span style='font-weight:bold;'>ไม่มีข้อมูลบัญชีสินเชื่อ</span></td>"
                html += "  </tr>"
                html += "</tbody>"
                html += "</table>"
            End If

            html += "<hr style = 'border-top: 1px solid;'>"


        Next
        'html += "</tbody>"
        'html += "</table>"
        html += "</body>"



        Return html
    End Function
End Class

