
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Web.Services

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Dim dt_percent_pay As DataTable = New DataTable()
    Dim dt_withdraw_money As DataTable = New DataTable()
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



            If Request.QueryString("p") = "b" Then
                show_type_loan()
                show_sub_type_loan()
                show_market_code()
                'pagination_type_yellow()
            ElseIf Request.QueryString("p") = "s" Then

                Session("Description_type_loan") = ""
                show_type_loan()
                show_sub_type_loan()
                show_market_code()
                'pagination_type_yellow()
                'dmsg.Visible = True
                'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว"
                Session("PreviousPageIndex") = Nothing
            ElseIf Request.QueryString("p") = "e" Then
                'clearscreen_save_edit()
                show_type_loan()
                show_sub_type_loan()
                show_market_code()
                ' pagination_type_yellow()
                'dmsg.Visible = True
                'lblError.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว"
            ElseIf Request.QueryString("p") = "bb" Then
                show_type_loan()
                show_sub_type_loan()
                show_market_code()
                'pagination_type_yellow()
            ElseIf Request.QueryString("p") = "ss" Then
                Session("Description_type_loan") = ""
                Session("Description_Sub_type_loan") = ""
                'clearscreen_save_edit()
                show_type_loan()
                show_sub_type_loan()
                show_market_code()
                'pagination_type_yellow()
                'dmsg.Visible = True
                'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว"
            ElseIf Request.QueryString("p") = "ee" Then
                'clearscreen_save_edit()
                show_type_loan()
                show_sub_type_loan()
                show_market_code()
                'dmsg.Visible = True
                'pagination_type_yellow()
                'lblError.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว"
            ElseIf Request.QueryString("p") = "bbb" Then
                show_type_loan()
                show_sub_type_loan()
                show_market_code()
                'pagination_type_yellow()
            ElseIf Request.QueryString("p") = "sss" Then
                'clearscreen_save_edit()
                Session("Description_type_loan") = ""
                Session("Description_Sub_type_loan") = ""
                Session("Description_market") = ""
                show_type_loan()
                show_sub_type_loan()
                show_market_code()
                'pagination_type_yellow()
                'dmsg.Visible = True
                'lblError.Text = "บันทึกข้อมูลเรียบร้อยแล้ว"
            ElseIf Request.QueryString("p") = "eee" Then
                'clearscreen_save_edit()
                show_type_loan()
                show_sub_type_loan()
                show_market_code()
                'pagination_type_yellow()
                'dmsg.Visible = True
                'lblError.Text = "แก้ไขข้อมูลเรียบร้อยแล้ว"
            Else
                clearscreen_save_edit()
                'show_sub_type_loan()
                'show_market_code()
            End If

        End If






    End Sub
    Private Sub clearscreen_save_edit()
        Session("show_sub_type") = ""
        Session("show_market") = ""
        Session("row_id_type_loan_show_sub") = ""
        Session("Description_type_loan") = ""
        Session("Description_Sub_type_loan") = ""
        Session("Description_market") = ""
        Session("PreviousRowIndex_type") = Nothing
        Session("PreviousRowIndex_sub_type") = Nothing

        show_type_loan()
        show_sub_type_loan()
        show_market_code()
    End Sub

    Private Sub show_type_loan()

        Try
            '=========================Type Loan===============================




            Dim dt As New Data.DataTable
            Dim param As SqlParameter() = New SqlParameter(2) {}


            Dim strsql As [String] = "select  " &
                                "isnull(TypeCode,'') TypeCode, " &
                                "ISNULL(TypeName,'') TypeName  " &
                                "from THOR_ProductType where 1=1  "


            strsql += " and TypeName like '%' + @TypeName + '%' "

            strsql += " order by TypeName "

            If Session("Description_type_loan") <> "" Then
                param(0) = New SqlParameter("@TypeName", Session("Description_type_loan"))

            Else
                param(0) = New SqlParameter("@TypeName", "")

            End If




            dt = Utility.DatabaseConn.getData(strsql, param)





            If dt.Rows.Count > 0 Then
                dmsg.Visible = False
                lblrow.Text = "จำนวน " + String.Format("{0:#,##0}", dt.Rows.Count) + " รายการ"

            Else
                lblrow.Text = "จำนวน 0 รายการ"

            End If
            ' dgv_type.PageIndex = 0
            dgv_type.DataSource = dt
            dgv_type.DataBind()
            'pagination_type()

            '========================================================





        Catch ex As Exception
            lblError.Text = ex.Message.ToString
            dmsg.Visible = True
        End Try
    End Sub
    Private Sub show_sub_type_loan()
        '=========================Sub Type Loan===============================

        Dim dt_sub_type As New Data.DataTable
        'dgv_sub_type.DataSource = dt_sub_type
        'dgv_sub_type.DataBind()

        If Session("show_sub_type") = "1" Then


            Dim param_sub_type As SqlParameter() = New SqlParameter(2) {}


            Dim strsql_sub_type As [String] = "select   " &
                                "isnull(t.TypeCode,'') TypeCode,  " &
                                "isnull(s.SubTypeCode,'') SubTypeCode,  " &
                                "ISNULL(s.SubTypeName,'') SubTypeName  " &
                                "from THOR_ProductSubType s   " &
                                "left join THOR_ProductType t  " &
                                "on s.TypeCode = t.TypeCode where 1=1  "

            strsql_sub_type += " and s.SubTypeName like '%' + @SubTypeName + '%' "
            strsql_sub_type += " and s.TypeCode = @TypeCode "
            strsql_sub_type += " order by SubTypeName "



            If Session("show_sub_type") = "1" Then
                param_sub_type(0) = New SqlParameter("@TypeCode", Session("row_id_type_loan_show_sub"))

                If Session("Description_Sub_type_loan") <> "" Then
                    param_sub_type(1) = New SqlParameter("@SubTypeName", Session("Description_Sub_type_loan"))

                Else
                    param_sub_type(1) = New SqlParameter("@SubTypeName", "")

                End If



            Else
                param_sub_type(0) = New SqlParameter("@TypeCode", "")

            End If



            dt_sub_type = Utility.DatabaseConn.getData(strsql_sub_type, param_sub_type)





            If dt_sub_type.Rows.Count > 0 Then
                dmsg.Visible = False
                lblrow_sub_type.Text = "จำนวน " + String.Format("{0:#,##0}", dt_sub_type.Rows.Count) + " รายการ"

            Else
                lblrow_sub_type.Text = "จำนวน 0 รายการ"

            End If

            'dgv_sub_type.PageIndex = 0
            dgv_sub_type.DataSource = dt_sub_type
            dgv_sub_type.DataBind()

        End If
    End Sub
    Private Sub show_market_code()
        '=========================market Code===============================

        Dim dt_market As New Data.DataTable
        'dgv_market_code.PageIndex = 0
        'dgv_market_code.DataSource = dt_market
        'dgv_market_code.DataBind()

        If Session("show_market") = "1" Then


            Dim param_market As SqlParameter() = New SqlParameter(2) {}


            Dim strsql_market As [String] = "select    " &
                                "isnull(s.TypeCode,'') TypeCode, " &
                                "isnull(s.SubTypeCode,'') SubTypeCode, " &
                                "ISNULL(m.MarketCode,'') MarketCode, " &
                                "ISNULL(m.MarketCodeName,'') MarketCodeName  " &
                                "from THOR_MarketCode m  " &
                                "left join THOR_ProductSubType s  " &
                                "on s.TypeCode+s.SubTypeCode = m.TypeCode+m.SubTypeCode where 1=1     "

            strsql_market += " and m.MarketCodeName like '%' + @MarketCodeName + '%' "
            strsql_market += " and m.TypeCode+m.SubTypeCode = @SubTypeCode "
            strsql_market += " order by MarketCodeName "



            If Session("show_market") = "1" Then
                param_market(0) = New SqlParameter("@SubTypeCode", Session("row_id_type_loan_show_sub") & Session("row_id_sub_type_loan_show_market"))

                If Session("Description_market") <> "" Then
                    param_market(1) = New SqlParameter("@MarketCodeName", Session("Description_market"))

                Else
                    param_market(1) = New SqlParameter("@MarketCodeName", "")

                End If



            Else
                param_market(0) = New SqlParameter("@SubTypeCode", "")

            End If



            dt_market = Utility.DatabaseConn.getData(strsql_market, param_market)





            If dt_market.Rows.Count > 0 Then
                dmsg.Visible = False
                lblrow_market_code.Text = "จำนวน " + String.Format("{0:#,##0}", dt_market.Rows.Count) + " รายการ"

            Else
                lblrow_market_code.Text = "จำนวน 0 รายการ"

            End If

            'dgv_market_code.PageIndex = 0
            dgv_market_code.DataSource = dt_market
            dgv_market_code.DataBind()

        End If
    End Sub
    Public Sub type_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            If Session("row_id_type_loan_show_sub") <> "" Then
                If e.Row.Cells(1).Text = Session("row_id_type_loan_show_sub") Then
                    e.Row.BackColor = Color.Yellow
                Else
                    e.Row.BackColor = Color.White
                End If
            Else
                e.Row.BackColor = Color.White
            End If

        End If
    End Sub
    Public Sub sub_type_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            If Session("row_id_sub_type_loan_show_market") <> "" Then
                If e.Row.Cells(2).Text = Session("row_id_sub_type_loan_show_market") Then
                    e.Row.BackColor = Color.Yellow
                Else
                    e.Row.BackColor = Color.White
                End If
            Else
                e.Row.BackColor = Color.White
            End If

        End If
    End Sub
    Protected Sub dgv_type_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgv_type.PageIndexChanging

        Me.dgv_type.PageIndex = e.NewPageIndex
        ' Session("page_type_loan") = e.NewPageIndex
        show_type_loan()

        ' pagination_type_new_page()
        'If Session("PreviousPageIndex") = e.NewPageIndex Then
        '    pagination_type_yellow()

        'End If
    End Sub
    Protected Sub dgv_sub_type_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgv_sub_type.PageIndexChanging

        Me.dgv_sub_type.PageIndex = e.NewPageIndex
        'show_type_loan()
        show_sub_type_loan()

    End Sub
    Protected Sub dgv_market_code_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgv_market_code.PageIndexChanging

        Me.dgv_market_code.PageIndex = e.NewPageIndex
        'show_type_loan()
        show_market_code()
    End Sub


    Private Sub btnCancel_click(sender As Object, e As EventArgs)
        Throw New NotImplementedException()
    End Sub




    Protected Sub img_search_Click(sender As Object, e As ImageClickEventArgs) Handles img_search.Click
        If Trim(txt_search_type.Text) = "" Then
            'lblError.Text = "กรุณาระบุคำอธิบายประเภทสินเชื่อ (Type) ที่ต้องการค้นหา"
            'dmsg.Visible = True
            Session("Description_type_loan") = ""
            Session("show_sub_type") = ""
            Session("show_market") = ""
            Session("row_id_type_loan_show_sub") = ""

            show_type_loan()
            show_sub_type_loan()
            show_market_code()
            lblrow_sub_type.Text = "จำนวน 0 รายการ"
        Else
            lblError.Text = ""
            dmsg.Visible = False
            Session("Description_type_loan") = txt_search_type.Text
            Session("show_sub_type") = ""
            Session("show_market") = ""
            Session("row_id_type_loan_show_sub") = ""
            show_type_loan()
            show_sub_type_loan()
            show_market_code()
            lblrow_market_code.Text = "จำนวน 0 รายการ"




        End If
        Dim dt As New DataTable
        dgv_sub_type.DataSource = dt
        dgv_sub_type.DataBind()
        dgv_market_code.DataSource = dt
        dgv_market_code.DataBind()
        Session("PreviousRowIndex_type") = Nothing
        Session("PreviousRowIndex_sub_type") = Nothing
        Session("row_id_type_loan_show_sub") = ""
        'Session("PreviousRowIndex_type") = Nothing
        ' dgv_type.SelectedIndex = -1
    End Sub
    Protected Sub btnCancel_Click1(sender As Object, e As EventArgs) Handles btnCancel.Click
        'clearscreen()
        Dim url As String = "../UCTR/Customer_Loan.aspx"

        Response.Redirect(url)
    End Sub

    Private Sub pagination_type()

        Dim PreviousRow As GridViewRow
        If Session("PreviousRowIndex_type") IsNot Nothing Then
            Dim previousRowIndex = CInt(Session("PreviousRowIndex_type"))
            Try
                PreviousRow = dgv_type.Rows(previousRowIndex)
            Catch ex As Exception
                PreviousRow = dgv_type.Rows(0)
            End Try

            PreviousRow.BackColor = Color.White
        End If


    End Sub
    Private Sub pagination_sub_type()

        Dim PreviousRow As GridViewRow
        If Session("PreviousRowIndex_sub_type") IsNot Nothing Then
            Dim previousRowIndex = CInt(Session("PreviousRowIndex_sub_type"))
            Try
                PreviousRow = dgv_sub_type.Rows(previousRowIndex)
            Catch ex As Exception
                PreviousRow = dgv_sub_type.Rows(0)
            End Try

            PreviousRow.BackColor = Color.White
        End If


    End Sub



    Protected Sub show_sub(ByVal sender As Object, ByVal e As EventArgs)
        hdrow_id_type_loan.Value = CType(sender, ImageButton).CommandArgument

        pagination_type()
        Dim row As GridViewRow = CType((CType(sender, ImageButton)).NamingContainer, GridViewRow)
        row.BackColor = Color.Yellow
        Session("PreviousRowIndex_type") = row.RowIndex
        ' Session("row_id_type_loan_show_sub") = ""

        Dim dt As DataTable
        txt_search_sub_type.Text = ""
        Session("show_sub_type") = "1"
        Session("Description_Sub_type_loan") = ""
        Session("row_id_type_loan_show_sub") = hdrow_id_type_loan.Value
        Session("row_id_sub_type_loan_show_market") = ""
        show_type_loan()
        show_sub_type_loan()
        show_market_code()
        dgv_market_code.DataSource = dt
        dgv_market_code.DataBind()
        lblrow_market_code.Text = "จำนวน 0 รายการ"


    End Sub
    Protected Sub bEdit_type(ByVal sender As Object, ByVal e As EventArgs)


        hdrow_id_type_loan.Value = CType(sender, ImageButton).CommandArgument
        Session("row_id_type_loan") = hdrow_id_type_loan.Value
        Response.Redirect("~/ucma/addType_loan.aspx?m=e")



    End Sub

    Protected Sub show_market(ByVal sender As Object, ByVal e As EventArgs)

        hdrow_id_sub_type_loan.Value = CType(sender, ImageButton).CommandArgument


        pagination_sub_type()
        Dim row As GridViewRow = CType((CType(sender, ImageButton)).NamingContainer, GridViewRow)
        row.BackColor = Color.Yellow
        Session("PreviousRowIndex_sub_type") = row.RowIndex





        txt_search_sub_type.Text = ""
        txt_search_market.Text = ""
        Session("show_sub_type") = "1"
        Session("show_market") = "1"
        'Session("Description_Sub_type_loan") = ""
        Session("Description_market") = ""
        Session("row_id_sub_type_loan_show_market") = hdrow_id_sub_type_loan.Value

        'show_type_loan()
        show_sub_type_loan()
        show_market_code()

    End Sub
    Protected Sub bEdit_sub_type(ByVal sender As Object, ByVal e As EventArgs)


        hdrow_id_sub_type_loan.Value = CType(sender, ImageButton).CommandArgument
        Session("row_id_sub_type_loan") = hdrow_id_sub_type_loan.Value
        Response.Redirect("~/ucma/addsub_Type_loan.aspx?m=e")



    End Sub
    Private Function get_type(id As String) As String
        Dim type_id As String
        Dim dt1 As New Data.DataTable

        Dim param1 As SqlParameter() = New SqlParameter(1) {}


        Dim strsql1 As [String] = "select TypeCode from THOR_MarketCode where MarketCode = @MarketCode  "
        param1(0) = New SqlParameter("@MarketCode", id)

        dt1 = Utility.DatabaseConn.getData(strsql1, param1)
        '===============================

        If dt1.Rows.Count > 0 Then
            type_id = dt1.Rows(0)("TypeCode").ToString

        Else
            type_id = ""

        End If


        Return type_id
    End Function
    Protected Sub bEdit_mk_loan(ByVal sender As Object, ByVal e As EventArgs)


        Dim str As String = CType(sender, ImageButton).CommandArgument
        Session("row_id_market_code") = str
        Session("type_market") = get_type(str)
        Response.Redirect("~/ucma/addMarket_Code.aspx?m=e")

        'hdrow_id_market_code.Value

    End Sub


    Protected Sub btn_add_type_Click(sender As Object, e As EventArgs) Handles btn_add_type.Click
        Response.Redirect("~/ucma/addType_loan.aspx")
    End Sub
    Protected Sub btn_add_sub_type_Click(sender As Object, e As EventArgs) Handles btn_add_sub_type.Click
        Response.Redirect("~/ucma/addSub_Type_loan.aspx")
    End Sub
    Protected Sub btn_add_market_code_Click(sender As Object, e As EventArgs) Handles btn_add_market_code.Click
        Response.Redirect("~/ucma/addMarket_Code.aspx")
    End Sub

    Protected Sub img_search_sub_type_Click(sender As Object, e As ImageClickEventArgs) Handles img_search_sub_type.Click
        If Session("show_sub_type") <> "1" Then
            'lblError.Text = "กรุณาเลือกรายการ Type เพื่อแสดงรายการ Sub Type"
            'dmsg.Visible = True
            ErrorMessage_error(Me, "", "กรุณาเลือกรายการ Type เพื่อแสดงรายการ Sub Type", "", "error")
            Exit Sub
        End If

        Session("Description_Sub_type_loan") = txt_search_sub_type.Text
        Session("show_market") = ""
        Session("row_id_sub_type_loan_show_market") = ""
        Session("PreviousRowIndex_sub_type") = Nothing
        ' show_type_loan()
        show_sub_type_loan()
        'show_market_code()
        Dim dt As New DataTable
        dgv_market_code.DataSource = dt
        dgv_market_code.DataBind()

        'Session("row_id_sub_type_loan_show_market") = ""
        ' dgv_sub_type.SelectedIndex = -1
    End Sub
    Protected Sub img_search_market_Click(sender As Object, e As ImageClickEventArgs) Handles img_search_market.Click
        If Session("show_market") <> "1" Then
            'lblError.Text = "กรุณาเลือกรายการ Sub Type เพื่อแสดงรายการ Market Code"
            'dmsg.Visible = True
            ErrorMessage_error(Me, "", "กรุณาเลือกรายการ Sub Type เพื่อแสดงรายการ Market Code", "", "error")
            Exit Sub
        End If

        Session("Description_market") = txt_search_market.Text
        show_type_loan()
        show_sub_type_loan()
        show_market_code()
    End Sub
    Public Shared Function getLog_del_service() As clsLog
        'Login ผ่าน เก็บลง LogInfo
        Dim loginfo As New clsLog

        With loginfo
            .Log_LogID = loginfo.get_maxid_log
            .Log_UserName = HttpContext.Current.Session("loginname")
            .Log_UserRole = HttpContext.Current.Session("UserRole")
            .Log_CostCenter = HttpContext.Current.Session("costcenter")
            .Log_LogAction = "Delete"
            .Log_LogTable = ""
            .Log_LogCondition = ""
            .Log_UpdDateTime = Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now)
            .Log_Menu = "จัดการประเภทสินเชื่อ"



        End With
        Return loginfo
    End Function
    <WebMethod()>
    Public Shared Function deletetype(id As String) As String
        If check_use_type(id) = True Then
            Return "faild"
        Else
            Dim loginfo As New clsLog



            loginfo = getLog_del_service()

            Dim txt_log As [String] = ""

            loginfo.Log_LogTable = "THOR_ProductType"



            loginfo.Log_LogCondition = getDel_log_type(id)
            loginfo.Log_LogAction = "Delete"



            Try
                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@TypeCode", id)
                Utility.DatabaseConn.deleteData("THOR_ProductType", paramwhere1)


                loginfo.insertData()
                Return "success"

            Catch ex As Exception

                loginfo.insertData()


            End Try
        End If


    End Function
    Public Shared Function check_use_type(id As String) As Boolean
        Dim dt, dt1 As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}
        Dim param1 As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select TypeCode from THOR_ProductSubType where TypeCode = @TypeCode  "
        param(0) = New SqlParameter("@TypeCode", id)

        dt = Utility.DatabaseConn.getData(strsql, param)

        Dim strsql1 As [String] = "select TypeCode from THOR_MarketCode where TypeCode = @TypeCode  "
        param1(0) = New SqlParameter("@TypeCode", id)

        dt1 = Utility.DatabaseConn.getData(strsql1, param1)
        '===============================

        If dt.Rows.Count > 0 Or dt1.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function

    Public Shared Function getDel_log_type(id As String) As String
        Dim strsql As [String] = "select TypeCode,TypeName from THOR_ProductType where TypeCode = @TypeCode "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@TypeCode", id)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Try
            txt_log = "ลบ Type Loan " + dt.Rows(0)("TypeCode").ToString
            txt_log += dt.Rows(0)("TypeName").ToString





        Catch ex As Exception
            txt_log = ex.Message
        End Try




        Return txt_log
    End Function
    <WebMethod()>
    Public Shared Function deletesubtype(id As String) As String
        If check_use_sub_type(id) = True Then
            Return "faild"

        Else
            Dim loginfo As New clsLog
            loginfo = getLog_del_service()
            loginfo.Log_LogCondition = getDel_log_sub_type(id)
            loginfo.Log_LogAction = "Delete"
            loginfo.Log_LogTable = "THOR_ProductSubType"


            Try


                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@SubTypeCode", id)
                Utility.DatabaseConn.deleteData("THOR_ProductSubType", paramwhere1)






                loginfo.insertData()
                Return "success"



            Catch ex As Exception


                loginfo.insertData()


            End Try
        End If





    End Function
    Public Shared Function check_use_sub_type(id As String) As Boolean
        Dim dt1 As New Data.DataTable

        Dim param1 As SqlParameter() = New SqlParameter(1) {}


        Dim strsql1 As [String] = "select TypeCode from THOR_MarketCode where SubTypeCode = @SubTypeCode  "
        param1(0) = New SqlParameter("@SubTypeCode", id)

        dt1 = Utility.DatabaseConn.getData(strsql1, param1)
        '===============================

        If dt1.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function

    Public Shared Function getDel_log_sub_type(id As String) As String
        Dim strsql As [String] = "select TypeCode,SubTypeCode,SubTypeName from THOR_ProductSubType where SubTypeCode = @SubTypeCode "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@SubTypeCode", id)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Try
            txt_log = "ลบ Type Loan " + dt.Rows(0)("TypeCode").ToString
            txt_log += "Sub Type Loan " + dt.Rows(0)("SubTypeCode").ToString
            txt_log += dt.Rows(0)("SubTypeName").ToString





        Catch ex As Exception
            txt_log = ex.Message

        End Try




        Return txt_log
    End Function
    <WebMethod()>
    Public Shared Function deletemkloan(id As String) As String
        If check_use_mk_loan(id) = True Then

            Return "faild"

        Else
            Dim loginfo As New clsLog
            loginfo = getLog_del_service()
            loginfo.Log_LogCondition = getDel_log_mk_loan(id)
            loginfo.Log_LogAction = "Delete"
            loginfo.Log_LogTable = "THOR_MarketCode"


            Try



                Dim paramwhere1 As SqlParameter() = New SqlParameter(1) {}
                paramwhere1(0) = New SqlParameter("@MarketCode", id)
                Utility.DatabaseConn.deleteData("THOR_MarketCode", paramwhere1)







                loginfo.insertData()
                Return "success"

            Catch ex As Exception

                loginfo.insertData()


            End Try
        End If







    End Function
    Public Shared Function check_use_mk_loan(id As String) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}


        Dim strsql As [String] = "select MarketCode from THOR_AccInfo where MarketCode = @MarketCode  "
        param(0) = New SqlParameter("@MarketCode", id)

        dt = Utility.DatabaseConn.getData(strsql, param)


        '===============================





        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
        Return True
    End Function

    Public Shared Function getDel_log_mk_loan(id As String) As String
        Dim strsql As [String] = "select TypeCode,SubTypeCode,MarketCode,MarketCodeName from THOR_MarketCode where MarketCode = @MarketCode "





        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        param(0) = New SqlParameter("@MarketCode", id)


        dt = Utility.DatabaseConn.getData(strsql, param)


        Dim txt_log As [String] = ""
        Try
            txt_log = "ลบ Type Loan " + dt.Rows(0)("TypeCode").ToString
            txt_log += "Sub Type Loan " + dt.Rows(0)("SubTypeCode").ToString
            txt_log += "Market Code " + dt.Rows(0)("MarketCode").ToString
            txt_log += dt.Rows(0)("MarketCodeName").ToString





        Catch ex As Exception
            txt_log = ex.Message

        End Try




        Return txt_log
    End Function
End Class

