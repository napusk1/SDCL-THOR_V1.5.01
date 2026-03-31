
Imports System.Data
Imports System.Data.SqlClient

Partial Class UCRP_rp_holiday_show


    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Dim htmlTable As New StringBuilder()
    Private Sub rp_holiday_show_init(sender As Object, e As EventArgs) Handles Me.Init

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
        htmlTable.Append("<tr><td align='left' width='30%'><font size='2'></font></td><td align='center' width='50%'><font size='5'><b><u>รายงานวันหยุด</u></b></font></td><td align='left' width='30%'><font size='1'></font></td><td align='right' width='20%'><font size='3'></font></td></tr>")

        'ชื่อรายงาน / วัน เวลาที่พิมพ์
        htmlTable.Append("<tr><td align='left' width='30%'><font size='2'></font></td><td align='center' width='50%'><font size='5'><b>ประจำปี " + Session("year_holiday") + "</b></font></td><td align='left' width='30%'><font size='1'></font></td><td align='right' width='20%'><font size='3'>" + Date.Now + "</font></td></tr>")
        'htmlTable.Append("<tr><td align='left' width='30%'><font size='2'></font></td><td align='center' width='50%'><font size='5'><u><b>สิ้นสุด ณ วันที่ " + date_sql + "</b></u></font></td><td align='left' width='30%'><font size='1'></font></td><td align='right' width='20%'><font size='3'>" + Date.Now + "</font></td></tr>")

        htmlTable.Append("</table>")





        'css




        htmlTable.Append("<style type='text/css'>")
        htmlTable.Append(".tg  {border-collapse:collapse;border-spacing:0;font-size:14pt; font-family:TH SarabunPSK,Ms sans serif,Arial;}")
        htmlTable.Append(".tg td{border-color:black;border-style:solid;border-width:1px;")
        htmlTable.Append("  overflow:hidden;padding:10px 5px;word-break:normal;}")
        htmlTable.Append(".tg th{border-color:black;border-style:solid;border-width:1px;")
        htmlTable.Append("  font-weight:normal;overflow:hidden;padding:10px 5px;word-break:normal;}")
        htmlTable.Append(".tg .tg-mwxe{text-align:right;vertical-align:middle}")
        htmlTable.Append(".tg .tg-wa1i{font-weight:bold;text-align:center;vertical-align:middle;background-color:#F3F3F3;}")
        htmlTable.Append(".tg .tg-xxk9{font-weight:bold;text-align:right;text-decoration:underline;vertical-align:middle}")
        htmlTable.Append(".tg .tg-nrix{text-align:center;vertical-align:middle}")
        htmlTable.Append(".tg .tg-zt7h{font-weight:bold;text-align:right;vertical-align:middle}")
        htmlTable.Append("</style>")







        ' column
        htmlTable.Append("<table class='tg'>")
        htmlTable.Append("<thead>")
        htmlTable.Append("  <tr>")
        htmlTable.Append("    <th class='tg-wa1i' width='200px'>ลำดับที่</th>")
        htmlTable.Append("    <th class='tg-wa1i' width='200px'>วันที่</th>")
        htmlTable.Append("  </tr>")
        htmlTable.Append("</thead>")










        Dim dt = New DataTable()
        Dim strsql As [String] = "select " &
                            "case when  HO_date is null     " &
                            "then ''     " &
                            "else right(isnull(HO_date,''),2)+'/'+SUBSTRING(isnull(HO_date,''),5,2)+'/'+LEFT(isnull(HO_date,''),4) end as HO_date1    " &
                            "from tbl_holidays " &
                            "where LEFT(HO_date,4)= @HO_date " &
                            "order by HO_date "




        Dim param As SqlParameter() = New SqlParameter(1) {}
        param(0) = New SqlParameter("@HO_date", Session("year_holiday"))
        dt = Utility.DatabaseConn.getData(strsql, param)


        'detail
        htmlTable.Append("<tbody>")

        For i As Integer = 0 To dt.Rows.Count - 1
            htmlTable.Append("<tr>")
            htmlTable.Append("    <td class='tg-nrix'>" + CStr(i + 1) + ".</td>")
            htmlTable.Append("    <td class='tg-nrix'>" + dt.Rows(i)("HO_date1").ToString + "</td>")
            htmlTable.Append("  </tr>")





        Next





        htmlTable.Append("</tbody>")

        htmlTable.Append("</table>")

        DBDataPlaceHolder.Controls.Add(New Literal() With {
              .Text = htmlTable.ToString()
          })

    End Sub
    Protected Sub close_Click(sender As Object, e As EventArgs) Handles close.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "onclick", "window.close()", True)
    End Sub
End Class

