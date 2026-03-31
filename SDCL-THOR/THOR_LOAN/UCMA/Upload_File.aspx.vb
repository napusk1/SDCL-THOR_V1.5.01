
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Windows.Forms
Imports OfficeOpenXml

Partial Class MasterPage_Default
    Inherits System.Web.UI.Page
    Dim oUser As New Employee
    Dim File_Excel As String = ConfigurationSettings.AppSettings("File_Excel")
    Dim dt_schema As New DataTable
    Dim dt_from_excel As New DataTable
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
            Session("filename") = ""
            lblError.Text = ""
            dmsg.Visible = False
        End If

    End Sub




    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click

        upload_excel()
        read_excel()
        lblError.Text = "ชื่อไฟล์ที่ Upload : " + Session("filename")
        dmsg.Visible = True

    End Sub
    Private Function ConvertToDataTable(oSheet As ExcelWorksheet) As DataTable
        Dim totalRows As Integer = oSheet.Dimension.[End].Row
        Dim totalCols As Integer = oSheet.Dimension.[End].Column
        Dim dt As New DataTable(oSheet.Name)
        Dim dr As DataRow = Nothing
        For i As Integer = 1 To totalRows
            If i > 1 Then
                dr = dt.Rows.Add()
            End If
            For j As Integer = 1 To totalCols
                If i = 1 Then
                    If ddl_sheet.SelectedValue.ToString = "0" Then
                        If oSheet.Cells(1, 1).Value.ToString() <> "CIF" Then
                            lblError.Text = "Column 1 ไม่ใช่ CIF"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 2).Value.ToString() <> "ประเภทลูกค้า" Then
                            lblError.Text = "Column 2 ไม่ใช่ ประเภทลูกค้า"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 3).Value.ToString() <> "ชื่อนิติบุคคล" Then
                            lblError.Text = "Column 3 ไม่ใช่ ชื่อนิติบุคคล"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 4).Value.ToString() <> "คำนำหน้าชื่อ" Then
                            lblError.Text = "Column 4 ไม่ใช่ คำนำหน้าชื่อ"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 5).Value.ToString() <> "ชื่อ" Then
                            lblError.Text = "Column 5 ไม่ใช่ ชื่อ"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 6).Value.ToString() <> "นามสกุล" Then
                            lblError.Text = "Column 6 ไม่ใช่ นามสกุล"
                            dmsg.Visible = True
                            Exit Function
                        End If
                    ElseIf ddl_sheet.SelectedValue.ToString = "1" Then
                        If oSheet.Cells(1, 1).Value.ToString() <> "CIF" Then
                            lblError.Text = "Column 1 ไม่ใช่ CIF"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 2).Value.ToString() <> "เลขที่บัญชี" Then
                            lblError.Text = "Column 2 ไม่ใช่ เลขที่บัญชี"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 3).Value.ToString() <> "ชื่อบัญชี" Then
                            lblError.Text = "Column 3 ไม่ใช่ ชื่อบัญชี"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 4).Value.ToString() <> "TypeCode" Then
                            lblError.Text = "Column 4 ไม่ใช่ TypeCode"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 5).Value.ToString() <> "SubTypeCode" Then
                            lblError.Text = "Column 5 ไม่ใช่ SubTypeCode"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 6).Value.ToString() <> "MarketCode" Then
                            lblError.Text = "Column 6 ไม่ใช่ MarketCode"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 7).Value.ToString() <> "วันที่เริ่มต้นสัญญา" Then
                            lblError.Text = "Column 7 ไม่ใช่ วันที่เริ่มต้นสัญญา"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 8).Value.ToString() <> "วันที่สิ้นสุดสัญญา" Then
                            lblError.Text = "Column 8 ไม่ใช่ วันที่เริ่มต้นสัญญา"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 9).Value.ToString() <> "วันที่เริ่มต้นคำนวณ" Then
                            lblError.Text = "Column 9 ไม่ใช่ วันที่เริ่มต้นคำนวณ"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 10).Value.ToString() <> "วงเงินที่ขอกู้ทั้งหมด" Then
                            lblError.Text = "Column 10 ไม่ใช่ วงเงินที่ขอกู้ทั้งหมด"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 11).Value.ToString() <> "วิธีที่ใช้ในการคำนวณ" Then
                            lblError.Text = "Column 11 ไม่ใช่ วิธีที่ใช้ในการคำนวณ"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 12).Value.ToString() <> "จำนวนในการ Shift" Then
                            lblError.Text = "Column 12 ไม่ใช่ จำนวนในการ Shift"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 13).Value.ToString() <> "วิธีการปรับวันหยุด" Then
                            lblError.Text = "Column 13 ไม่ใช่ วิธีการปรับวันหยุด"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 14).Value.ToString() <> "Spread" Then
                            lblError.Text = "Column 14 ไม่ใช่ Spread"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 15).Value.ToString() <> "ประเภทรอบการจ่ายดอกเบี้ย" Then
                            lblError.Text = "Column 15 ไม่ใช่ ประเภทรอบการจ่ายดอกเบี้ย"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 16).Value.ToString() <> "รอบการจ่ายดอกเบี้ย" Then
                            lblError.Text = "Column 16 ไม่ใช่ รอบการจ่ายดอกเบี้ย"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 17).Value.ToString() <> "ประเภทรอบการจ่ายเงินต้น" Then
                            lblError.Text = "Column 17 ไม่ใช่ ประเภทรอบการจ่ายเงินต้น"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 18).Value.ToString() <> "รอบการจ่ายเงินต้น" Then
                            lblError.Text = "Column 18 ไม่ใช่ รอบการจ่ายเงินต้น"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 19).Value.ToString() <> "ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่" Then
                            lblError.Text = "Column 19 ไม่ใช่ ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 20).Value.ToString() <> "จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่" Then
                            lblError.Text = "Column 20 ไม่ใช่ จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 21).Value.ToString() <> "วันที่ First Payment" Then
                            lblError.Text = "Column 21 ไม่ใช่ วันที่ First Payment"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 22).Value.ToString() <> "สถานะบัญชี" Then
                            lblError.Text = "Column 22 ไม่ใช่ สถานะบัญชี"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 23).Value.ToString() <> "วันที่ปิดบัญชี" Then
                            lblError.Text = "Column 23 ไม่ใช่ วันที่ปิดบัญชี"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 24).Value.ToString() <> "สถานะการส่งอัตราดอกเบี้ยให้ CBS" Then
                            lblError.Text = "Column 24 ไม่ใช่ สถานะการส่งอัตราดอกเบี้ยให้ CBS"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 25).Value.ToString() <> "CostCenter หน่วยงานที่ให้ข้อมูล" Then
                            lblError.Text = "Column 25 ไม่ใช่ CostCenter หน่วยงานที่ให้ข้อมูล"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 26).Value.ToString() <> "วิธีการคำนวณการเบิกเงินต้น" Then
                            lblError.Text = "Column 26 ไม่ใช่ วิธีการคำนวณการเบิกเงินต้น"
                            dmsg.Visible = True
                            Exit Function
                        End If


                    ElseIf ddl_sheet.SelectedValue.ToString = "2" Then
                        If oSheet.Cells(1, 1).Value.ToString() <> "เลขที่บัญชีสินเชื่อ" Then
                            lblError.Text = "Column 1 ไม่ใช่ เลขที่บัญชีสินเชื่อ"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 2).Value.ToString() <> "งวดที่" Then
                            lblError.Text = "Column 2 ไม่ใช่ งวดที่"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 3).Value.ToString() <> "วันที่ชำระเงินต้นตามสัญญา" Then
                            lblError.Text = "Column 3 ไม่ใช่ วันที่ชำระเงินต้นตามสัญญา"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 4).Value.ToString() <> "เปอร์เซ็นต์ที่ชำระเงินต้น" Then
                            lblError.Text = "Column 4 ไม่ใช่ เปอร์เซ็นต์ที่ชำระเงินต้น"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 5).Value.ToString() <> "วันที่ชำระเงินต้นตามจริง" Then
                            lblError.Text = "Column 5 ไม่ใช่ วันที่ชำระเงินต้นตามจริง"
                            dmsg.Visible = True
                            Exit Function
                        End If
                    ElseIf ddl_sheet.SelectedValue.ToString = "3" Then
                        If oSheet.Cells(1, 1).Value.ToString() <> "เลขที่บัญชีสินเชื่อ" Then
                            lblError.Text = "Column 1 ไม่ใช่ เลขที่บัญชีสินเชื่อ"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 2).Value.ToString() <> "ครั้งที่เบิกเงินต้น" Then
                            lblError.Text = "Column 2 ไม่ใช่ ครั้งที่เบิกเงินต้น"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 3).Value.ToString() <> "วันที่เบิกเงินต้น" Then
                            lblError.Text = "Column 3 ไม่ใช่ วันที่เบิกเงินต้น"
                            dmsg.Visible = True
                            Exit Function
                        ElseIf oSheet.Cells(1, 4).Value.ToString() <> "จำนวนเงินที่เบิก" Then
                            lblError.Text = "Column 4 ไม่ใช่ จำนวนเงินที่เบิก"
                            dmsg.Visible = True
                            Exit Function
                        End If

                    End If


                    dt.Columns.Add(oSheet.Cells(i, j).Value.ToString())
                Else
                    Try



                        dr(j - 1) = oSheet.Cells(i, j).Value.ToString()
                    Catch ex As Exception

                    End Try

                End If
            Next
        Next
        Return dt
    End Function
    Protected Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
        'check data with schema and dupicate data
        If Session("filename") = "" Then
            lblError.Text = "กรุณา Upload file"
            dmsg.Visible = True
            Exit Sub
        End If

        read_excel()
        Try
            For i As Integer = 0 To dt_from_excel.Rows.Count - 1
                If ddl_sheet.SelectedValue.ToString = "0" Then



                    If dt_from_excel.Rows(i)("CIF").ToString.Trim.Length > 12 Or
                        IsNumeric(dt_from_excel.Rows(i)("CIF").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("CIF").ToString.Trim) < 0 Then
                        lblError.Text = "DATA CIF แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If

                    If dt_from_excel.Rows(i)("ประเภทลูกค้า").ToString.Trim.Length > 2 Or
                        IsNumeric(dt_from_excel.Rows(i)("ประเภทลูกค้า").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("ประเภทลูกค้า").ToString.Trim) < 0 Then
                        lblError.Text = "DATA ประเภทลูกค้า แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    Else
                        If dt_from_excel.Rows(i)("ประเภทลูกค้า").ToString.Trim = "1" Then
                            If dt_from_excel.Rows(i)("คำนำหน้าชื่อ").ToString.Trim &
                                dt_from_excel.Rows(i)("ชื่อ").ToString.Trim &
                                dt_from_excel.Rows(i)("นามสกุล").ToString.Trim = "" Then
                                lblError.Text = "DATA ลูกค้า แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                                dmsg.Visible = True
                                Exit Sub
                            End If
                            If dt_from_excel.Rows(i)("คำนำหน้าชื่อ").ToString.Length > 20 Then
                                lblError.Text = "DATA คำนำหน้าชื่อ แถวที่ " + CStr(i + 1) + " ยาวเกิน"
                                dmsg.Visible = True
                                Exit Sub
                            End If
                            If dt_from_excel.Rows(i)("ชื่อ").ToString.Length > 128 Then
                                lblError.Text = "DATA ชื่อ แถวที่ " + CStr(i + 1) + " ยาวเกิน"
                                dmsg.Visible = True
                                Exit Sub
                            End If
                            If dt_from_excel.Rows(i)("นามสกุล").ToString.Length > 128 Then
                                lblError.Text = "DATA นามสกุล แถวที่ " + CStr(i + 1) + " ยาวเกิน"
                                dmsg.Visible = True
                                Exit Sub
                            End If

                        Else
                            If dt_from_excel.Rows(i)("ชื่อนิติบุคคล").ToString.Trim = "" Then
                                lblError.Text = "DATA ลูกค้า แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                                dmsg.Visible = True
                                Exit Sub
                            End If
                            If dt_from_excel.Rows(i)("ชื่อนิติบุคคล").ToString.Length > 256 Then
                                lblError.Text = "DATA ชื่อนิติบุคคล แถวที่ " + CStr(i + 1) + " ยาวเกิน"
                                dmsg.Visible = True
                                Exit Sub
                            End If
                        End If
                    End If

                    If check_THOR_CIFInfo_dup(dt_from_excel.Rows(i)("CIF").ToString.Trim()) Then
                        lblError.Text = "DATA CIF แถวที่ " + CStr(i + 1) + " มีแล้วในฐานข้อมูล"
                        dmsg.Visible = True
                        Exit Sub
                    End If

                ElseIf ddl_sheet.SelectedValue.ToString = "1" Then
                    If dt_from_excel.Rows(i)("CIF").ToString.Trim.Length > 12 Or
                        IsNumeric(dt_from_excel.Rows(i)("CIF").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("CIF").ToString.Trim) < 0 Then
                        lblError.Text = "DATA CIF แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("เลขที่บัญชี").ToString.Trim.Length > 12 Or
                        IsNumeric(dt_from_excel.Rows(i)("เลขที่บัญชี").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("เลขที่บัญชี").ToString.Trim) < 0 Then
                        lblError.Text = "DATA เลขที่บัญชี แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("ชื่อบัญชี").ToString.Trim.Length > 200 Or
                        dt_from_excel.Rows(i)("ชื่อบัญชี").ToString.Trim = "" Then
                        lblError.Text = "DATA ชื่อบัญชี แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("TypeCode").ToString.Trim.Length > 4 Or
                        IsNumeric(dt_from_excel.Rows(i)("TypeCode").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("TypeCode").ToString.Trim) < 0 Then
                        lblError.Text = "DATA TypeCode แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("SubTypeCode").ToString.Trim.Length > 5 Or
                        IsNumeric(dt_from_excel.Rows(i)("SubTypeCode").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("SubTypeCode").ToString.Trim) < 0 Then
                        lblError.Text = "DATA SubTypeCode แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("MarketCode").ToString.Trim.Length > 4 Or
                        IsNumeric(dt_from_excel.Rows(i)("MarketCode").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("MarketCode").ToString.Trim) < 0 Then
                        lblError.Text = "DATA MarketCode แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("วันที่เริ่มต้นสัญญา").ToString.Trim.Length > 8 Or
                        IsNumeric(dt_from_excel.Rows(i)("วันที่เริ่มต้นสัญญา").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("วันที่เริ่มต้นสัญญา").ToString.Trim) < 0 Then
                        lblError.Text = "DATA วันที่เริ่มต้นสัญญา แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("วันที่สิ้นสุดสัญญา").ToString.Trim.Length > 8 Or
                        IsNumeric(dt_from_excel.Rows(i)("วันที่สิ้นสุดสัญญา").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("วันที่สิ้นสุดสัญญา").ToString.Trim) < 0 Then
                        lblError.Text = "DATA วันที่สิ้นสุดสัญญา แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("วันที่เริ่มต้นคำนวณ").ToString.Trim.Length > 8 Or
                        IsNumeric(dt_from_excel.Rows(i)("วันที่เริ่มต้นคำนวณ").ToString.Trim) = False Or
                        dt_from_excel.Rows(i)("วันที่เริ่มต้นคำนวณ").ToString.Trim = "" Then
                        lblError.Text = "DATA วันที่เริ่มต้นคำนวณ แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If IsNumeric(dt_from_excel.Rows(i)("วงเงินที่ขอกู้ทั้งหมด").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("วงเงินที่ขอกู้ทั้งหมด").ToString.Trim) < 0 Then
                        lblError.Text = "DATA วงเงินที่ขอกู้ทั้งหมด แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If IsNumeric(dt_from_excel.Rows(i)("วิธีที่ใช้ในการคำนวณ").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("วิธีที่ใช้ในการคำนวณ").ToString.Trim) < 0 Then
                        lblError.Text = "DATA วิธีที่ใช้ในการคำนวณ แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If CDbl(dt_from_excel.Rows(i)("จำนวนในการ Shift").ToString.Trim) > 15 Or
                        IsNumeric(dt_from_excel.Rows(i)("จำนวนในการ Shift").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("จำนวนในการ Shift").ToString.Trim) < 0 Then
                        lblError.Text = "DATA จำนวนในการ Shift แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If IsNumeric(dt_from_excel.Rows(i)("วิธีการปรับวันหยุด").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("วิธีการปรับวันหยุด").ToString.Trim) < 0 Then
                        lblError.Text = "DATA วิธีการปรับวันหยุด แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If IsNumeric(dt_from_excel.Rows(i)("Spread").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("Spread").ToString.Trim) < 0 Then
                        lblError.Text = "DATA Spread แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("ประเภทรอบการจ่ายดอกเบี้ย").ToString.Trim.Length > 1 And
                       (dt_from_excel.Rows(i)("ประเภทรอบการจ่ายดอกเบี้ย").ToString.Trim <> "D" Or
                       dt_from_excel.Rows(i)("ประเภทรอบการจ่ายดอกเบี้ย").ToString.Trim <> "M") Then
                        lblError.Text = "DATA ประเภทรอบการจ่ายดอกเบี้ย แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If CDbl(dt_from_excel.Rows(i)("รอบการจ่ายดอกเบี้ย").ToString.Trim) > 30 Or
                        IsNumeric(dt_from_excel.Rows(i)("รอบการจ่ายดอกเบี้ย").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("วิธีการปรับวันหยุด").ToString.Trim) < 0 Then
                        lblError.Text = "DATA รอบการจ่ายดอกเบี้ย แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("ประเภทรอบการจ่ายเงินต้น").ToString.Trim.Length > 1 And
        (dt_from_excel.Rows(i)("ประเภทรอบการจ่ายเงินต้น").ToString.Trim <> "D" Or
        dt_from_excel.Rows(i)("ประเภทรอบการจ่ายเงินต้น").ToString.Trim <> "M") Then
                        lblError.Text = "DATA ประเภทรอบการจ่ายเงินต้น แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If CDbl(dt_from_excel.Rows(i)("รอบการจ่ายเงินต้น").ToString.Trim) > 30 Or
                        IsNumeric(dt_from_excel.Rows(i)("รอบการจ่ายเงินต้น").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("รอบการจ่ายเงินต้น").ToString.Trim) < 0 Then
                        lblError.Text = "DATA รอบการจ่ายเงินต้น แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim.Length > 2 And
        (dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim <> "EM" Or
        dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim <> "AD") Then
                        lblError.Text = "DATA ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("ประเภทรอบการจ่ายเงินต้น").ToString.Trim = "M" And
                        dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim = "" Then
                        lblError.Text = "DATA ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง เพราะ Column O มีค่าเท่ากับ M"
                        dmsg.Visible = True
                        Exit Sub

                    End If
                    If dt_from_excel.Rows(i)("ประเภทรอบการจ่ายเงินต้น").ToString.Trim = "D" And
                        dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim <> "" Then
                        lblError.Text = "DATA ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง เพราะ Column O มีค่าเท่ากับ D"
                        dmsg.Visible = True
                        Exit Sub

                    End If
                    If (dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim = "EM" Or
                       dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim = "") And
                       dt_from_excel.Rows(i)("จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim <> "" Then
                        lblError.Text = "DATA จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง เพราะ Column S มีค่าเท่ากับ EM หรือ ค่าว่าง"
                        dmsg.Visible = True
                        Exit Sub

                    End If
                    If dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim = "AD" And
                       dt_from_excel.Rows(i)("จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim = "" Then
                        lblError.Text = "DATA จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่ แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง เพราะ Column S มีค่าเท่ากับ AD"
                        dmsg.Visible = True
                        Exit Sub

                    End If
                    If dt_from_excel.Rows(i)("วันที่ First Payment").ToString.Trim = "" And
                       dt_from_excel.Rows(i)("ประเภทรอบการจ่ายดอกเบี้ย").ToString.Trim = "D" Then
                        lblError.Text = "DATA วันที่ First Payment แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง เพราะ Column O มีค่าเท่ากับ D"
                        dmsg.Visible = True
                        Exit Sub

                    End If
                    If dt_from_excel.Rows(i)("วันที่ First Payment").ToString.Trim <> "" And
                       dt_from_excel.Rows(i)("ประเภทรอบการจ่ายดอกเบี้ย").ToString.Trim = "M" Then
                        lblError.Text = "DATA วันที่ First Payment แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง เพราะ Column O มีค่าเท่ากับ M"
                        dmsg.Visible = True
                        Exit Sub

                    End If
                    If dt_from_excel.Rows(i)("วันที่ First Payment").ToString.Trim.Length > 8 Then
                        lblError.Text = "DATA วันที่ First Payment แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("สถานะบัญชี").ToString.Trim.Length > 1 And
                        (dt_from_excel.Rows(i)("สถานะบัญชี").ToString.Trim <> "A" Or
                    dt_from_excel.Rows(i)("สถานะบัญชี").ToString.Trim <> "C") Then
                        lblError.Text = "DATA สถานะบัญชี แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("วันที่ปิดบัญชี").ToString.Trim.Length > 8 Then
                        'Or
                        'IsNumeric(dt_from_excel.Rows(i)("วันที่ปิดบัญชี").ToString.Trim) = False Then
                        'Or
                        'CDbl(dt_from_excel.Rows(i)("วันที่ปิดบัญชี").ToString.Trim) < 0 Then
                        lblError.Text = "DATA วันที่ปิดบัญชี แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("สถานะบัญชี").ToString.Trim = "A" And
                        dt_from_excel.Rows(i)("วันที่ปิดบัญชี").ToString.Trim <> "" Then
                        lblError.Text = "DATA วันที่ปิดบัญชี แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง เนื่องจาก Columns V เท่ากับ A"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("สถานะบัญชี").ToString.Trim = "C" And
                        dt_from_excel.Rows(i)("วันที่ปิดบัญชี").ToString.Trim = "" Then
                        lblError.Text = "DATA วันที่ปิดบัญชี แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง เนื่องจาก Columns V เท่ากับ C"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("สถานะการส่งอัตราดอกเบี้ยให้ CBS").ToString.Trim.Length > 1 Or
                        IsNumeric(dt_from_excel.Rows(i)("สถานะการส่งอัตราดอกเบี้ยให้ CBS").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("สถานะการส่งอัตราดอกเบี้ยให้ CBS").ToString.Trim) < 0 Or
                         CDbl(dt_from_excel.Rows(i)("สถานะการส่งอัตราดอกเบี้ยให้ CBS").ToString.Trim) > 1 Then
                        lblError.Text = "DATA สถานะการส่งอัตราดอกเบี้ยให้ CBS แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("CostCenter หน่วยงานที่ให้ข้อมูล").ToString.Trim.Length > 4 Or
                        IsNumeric(dt_from_excel.Rows(i)("CostCenter หน่วยงานที่ให้ข้อมูล").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("CostCenter หน่วยงานที่ให้ข้อมูล").ToString.Trim) < 0 Then
                        lblError.Text = "DATA CostCenter หน่วยงานที่ให้ข้อมูล แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If IsNumeric(dt_from_excel.Rows(i)("วิธีการคำนวณการเบิกเงินต้น").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("วิธีการคำนวณการเบิกเงินต้น").ToString.Trim) < 0 Then
                        lblError.Text = "วิธีการคำนวณการเบิกเงินต้น แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If check_THOR_AccInfo_dup(dt_from_excel.Rows(i)("CIF").ToString.Trim(), dt_from_excel.Rows(i)("เลขที่บัญชี").ToString.Trim()) Then
                        lblError.Text = "DATA เลขที่บัญชี " + dt_from_excel.Rows(i)("เลขที่บัญชี").ToString.Trim() + " ของ CIF " + dt_from_excel.Rows(i)("CIF").ToString.Trim() + " แถวที่ " + CStr(i + 1) + " มีแล้วในฐานข้อมูล"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                ElseIf ddl_sheet.SelectedValue.ToString = "2" Then
                    If dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim.Length > 12 Or
                        IsNumeric(dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim) < 0 Then
                        lblError.Text = "DATA เลขที่บัญชีสินเชื่อ แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If IsNumeric(dt_from_excel.Rows(i)("งวดที่").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("งวดที่").ToString.Trim) < 0 Then
                        lblError.Text = "DATA งวดที่ แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("วันที่ชำระเงินต้นตามสัญญา").ToString.Trim.Length > 8 Or
                        IsNumeric(dt_from_excel.Rows(i)("วันที่ชำระเงินต้นตามสัญญา").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("วันที่ชำระเงินต้นตามสัญญา").ToString.Trim) < 0 Then
                        lblError.Text = "DATA วันที่ชำระเงินต้นตามสัญญา แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If IsNumeric(dt_from_excel.Rows(i)("เปอร์เซ็นต์ที่ชำระเงินต้น").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("เปอร์เซ็นต์ที่ชำระเงินต้น").ToString.Trim) < 0 Then
                        lblError.Text = "DATA เปอร์เซ็นต์ที่ชำระเงินต้น แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("วันที่ชำระเงินต้นตามจริง").ToString.Trim.Length > 8 Or
                        IsNumeric(dt_from_excel.Rows(i)("วันที่ชำระเงินต้นตามจริง").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("วันที่ชำระเงินต้นตามจริง").ToString.Trim) < 0 Then
                        lblError.Text = "DATA วันที่ชำระเงินต้นตามจริง แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If check_THOR_PayPrincipleInfo_dup(dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim(), dt_from_excel.Rows(i)("วันที่ชำระเงินต้นตามสัญญา").ToString.Trim()) Then
                        lblError.Text = "DATA เลขที่บัญชี " + dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim() + " แถวที่ " + CStr(i + 1) + " มีวันที่ชำระเงินต้นตามสัญญา วันที่ " + dt_from_excel.Rows(i)("วันที่ชำระเงินต้นตามสัญญา").ToString.Trim() + " แล้วในฐานข้อมูล"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                ElseIf ddl_sheet.SelectedValue.ToString = "3" Then
                    If dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim.Length > 12 Or
                       IsNumeric(dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim) = False Or
                       CDbl(dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim) < 0 Then
                        lblError.Text = "DATA เลขที่บัญชีสินเชื่อ แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If IsNumeric(dt_from_excel.Rows(i)("ครั้งที่เบิกเงินต้น").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("ครั้งที่เบิกเงินต้น").ToString.Trim) < 0 Then
                        lblError.Text = "DATA ครั้งที่เบิกเงินต้น แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If dt_from_excel.Rows(i)("วันที่เบิกเงินต้น").ToString.Trim.Length > 8 Or
                        IsNumeric(dt_from_excel.Rows(i)("วันที่เบิกเงินต้น").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("วันที่เบิกเงินต้น").ToString.Trim) < 0 Then
                        lblError.Text = "DATA วันที่เบิกเงินต้น แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If IsNumeric(dt_from_excel.Rows(i)("จำนวนเงินที่เบิก").ToString.Trim) = False Or
                        CDbl(dt_from_excel.Rows(i)("จำนวนเงินที่เบิก").ToString.Trim) < 0 Then
                        lblError.Text = "DATA จำนวนเงินที่เบิก แถวที่ " + CStr(i + 1) + " ไม่ถูกต้อง"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                    If check_THOR_WithdrawPrincipalInfo_dup(dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim(), dt_from_excel.Rows(i)("วันที่เบิกเงินต้น").ToString.Trim()) Then
                        lblError.Text = "DATA เลขที่บัญชี " + dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim() + " แถวที่ " + CStr(i + 1) + " มีวันที่เบิกเงินต้น วันที่ " + dt_from_excel.Rows(i)("วันที่เบิกเงินต้น").ToString.Trim() + " แล้วในฐานข้อมูล"
                        dmsg.Visible = True
                        Exit Sub
                    End If
                End If
            Next
        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            Exit Sub
        End Try


        'insert data
        Dim paraminsert As SqlParameter() = New SqlParameter(29) {}
        Try
            For i As Integer = 0 To dt_from_excel.Rows.Count - 1
                If ddl_sheet.SelectedValue.ToString = "0" Then
                    paraminsert(0) = New SqlParameter("@CIF", dt_from_excel.Rows(i)("CIF").ToString.Trim)
                    If dt_from_excel.Rows(i)("ประเภทลูกค้า").ToString.Trim = "1" Then
                        paraminsert(1) = New SqlParameter("@CusTitle", dt_from_excel.Rows(i)("คำนำหน้าชื่อ").ToString)
                        paraminsert(2) = New SqlParameter("@CusName", dt_from_excel.Rows(i)("ชื่อ").ToString)
                        paraminsert(3) = New SqlParameter("@CusSurName", dt_from_excel.Rows(i)("นามสกุล").ToString)
                        paraminsert(4) = New SqlParameter("@CoperateName", DBNull.Value)
                    ElseIf dt_from_excel.Rows(i)("ประเภทลูกค้า").ToString.Trim = "2" Then
                        paraminsert(1) = New SqlParameter("@CusTitle", DBNull.Value)
                        paraminsert(2) = New SqlParameter("@CusName", DBNull.Value)
                        paraminsert(3) = New SqlParameter("@CusSurName", DBNull.Value)
                        paraminsert(4) = New SqlParameter("@CoperateName", dt_from_excel.Rows(i)("ชื่อนิติบุคคล").ToString)
                    End If
                    paraminsert(5) = New SqlParameter("@CusType", dt_from_excel.Rows(i)("ประเภทลูกค้า").ToString.Trim)
                    paraminsert(6) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))

                    Utility.DatabaseConn.insertData("THOR_CIFInfo", paraminsert)
                ElseIf ddl_sheet.SelectedValue.ToString = "1" Then
                    paraminsert(0) = New SqlParameter("@CIF", dt_from_excel.Rows(i)("CIF").ToString.Trim)
                    paraminsert(1) = New SqlParameter("@AccountNo", dt_from_excel.Rows(i)("เลขที่บัญชี").ToString.Trim)
                    paraminsert(2) = New SqlParameter("@AccountName", dt_from_excel.Rows(i)("ชื่อบัญชี").ToString.Trim)
                    paraminsert(3) = New SqlParameter("@TypeCode", dt_from_excel.Rows(i)("TypeCode").ToString.Trim)
                    paraminsert(4) = New SqlParameter("@SubTypeCode", dt_from_excel.Rows(i)("SubTypeCode").ToString.Trim)
                    paraminsert(5) = New SqlParameter("@MarketCode", dt_from_excel.Rows(i)("MarketCode").ToString.Trim)
                    paraminsert(6) = New SqlParameter("@StartContractDate", dt_from_excel.Rows(i)("วันที่เริ่มต้นสัญญา").ToString.Trim)
                    paraminsert(7) = New SqlParameter("@EndContractDate", dt_from_excel.Rows(i)("วันที่สิ้นสุดสัญญา").ToString.Trim)
                    paraminsert(8) = New SqlParameter("@LoanAMT", dt_from_excel.Rows(i)("วงเงินที่ขอกู้ทั้งหมด").ToString.Trim)
                    paraminsert(9) = New SqlParameter("@MethodCode", dt_from_excel.Rows(i)("วิธีที่ใช้ในการคำนวณ").ToString.Trim)
                    paraminsert(10) = New SqlParameter("@ShiftDate", CDbl(dt_from_excel.Rows(i)("จำนวนในการ Shift").ToString.Trim))
                    paraminsert(11) = New SqlParameter("@ConventionCode", dt_from_excel.Rows(i)("วิธีการปรับวันหยุด").ToString.Trim)
                    paraminsert(12) = New SqlParameter("@Spread", dt_from_excel.Rows(i)("Spread").ToString.Trim)
                    paraminsert(13) = New SqlParameter("@IntPaymentCycle", CDbl(dt_from_excel.Rows(i)("รอบการจ่ายดอกเบี้ย").ToString.Trim))
                    paraminsert(14) = New SqlParameter("@IntPayCycleType", dt_from_excel.Rows(i)("ประเภทรอบการจ่ายดอกเบี้ย").ToString.Trim)

                    If dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim = "EM" Or dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim = "" Then
                        If dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim = "EM" Then
                            paraminsert(15) = New SqlParameter("@PayDayCycleType", dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim)
                        ElseIf dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim = "" Then
                            paraminsert(15) = New SqlParameter("@PayDayCycleType", DBNull.Value)

                        End If
                        paraminsert(16) = New SqlParameter("@PaymentDayCycle", DBNull.Value)

                    ElseIf dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim = "AD" Then
                        paraminsert(15) = New SqlParameter("@PayDayCycleType", dt_from_excel.Rows(i)("ประเภทการจ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim)
                        paraminsert(16) = New SqlParameter("@PaymentDayCycle", CDbl(dt_from_excel.Rows(i)("จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่").ToString.Trim))

                    End If
                    If dt_from_excel.Rows(i)("วันที่ First Payment").ToString.Trim = "" Then
                        paraminsert(17) = New SqlParameter("@FirstIntPayDate", DBNull.Value)

                    Else
                        paraminsert(17) = New SqlParameter("@FirstIntPayDate", dt_from_excel.Rows(i)("วันที่ First Payment").ToString.Trim)

                    End If
                    paraminsert(18) = New SqlParameter("@PrinPaymentCycle", CDbl(dt_from_excel.Rows(i)("รอบการจ่ายเงินต้น").ToString.Trim))
                    paraminsert(19) = New SqlParameter("@PrinPayCycleType", dt_from_excel.Rows(i)("ประเภทรอบการจ่ายเงินต้น").ToString.Trim)
                    'paraminsert(19) = New SqlParameter("@FirstPrinPayDate", ddl_first_pay_money.SelectedValue.ToString)
                    paraminsert(20) = New SqlParameter("@SendCBSFlag", dt_from_excel.Rows(i)("สถานะการส่งอัตราดอกเบี้ยให้ CBS").ToString.Trim)
                    paraminsert(21) = New SqlParameter("@AccStatus", dt_from_excel.Rows(i)("สถานะบัญชี").ToString.Trim)
                    paraminsert(22) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
                    paraminsert(23) = New SqlParameter("@CloseAccDate", dt_from_excel.Rows(i)("วันที่ปิดบัญชี").ToString.Trim)
                    paraminsert(24) = New SqlParameter("@CostCenter", dt_from_excel.Rows(i)("CostCenter หน่วยงานที่ให้ข้อมูล").ToString.Trim)
                    paraminsert(25) = New SqlParameter("@FlagStartCal", "0")
                    paraminsert(26) = New SqlParameter("@StartDate", dt_from_excel.Rows(i)("วันที่เริ่มต้นคำนวณ").ToString.Trim)
                    paraminsert(27) = New SqlParameter("@MethodWithdrawCode", dt_from_excel.Rows(i)("วิธีการคำนวณการเบิกเงินต้น").ToString.Trim)
                    paraminsert(28) = New SqlParameter("@CostCenter_1", dt_from_excel.Rows(i)("CostCenter บัญชีสินเชื่อ").ToString.Trim)

                    Utility.DatabaseConn.insertData("THOR_AccInfo", paraminsert)
                ElseIf ddl_sheet.SelectedValue.ToString = "2" Then
                    paraminsert(0) = New SqlParameter("@AccountNo", dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim)
                    paraminsert(1) = New SqlParameter("@PayNo", CDbl(dt_from_excel.Rows(i)("งวดที่").ToString.Trim))
                    paraminsert(2) = New SqlParameter("@PayContractDate", dt_from_excel.Rows(i)("วันที่ชำระเงินต้นตามสัญญา").ToString.Trim)
                    paraminsert(3) = New SqlParameter("@PercentPayment", CDbl(dt_from_excel.Rows(i)("เปอร์เซ็นต์ที่ชำระเงินต้น").ToString.Trim))
                    paraminsert(4) = New SqlParameter("@PaymentDate", dt_from_excel.Rows(i)("วันที่ชำระเงินต้นตามจริง").ToString.Trim)
                    paraminsert(5) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))

                    Utility.DatabaseConn.insertData("THOR_PayPrincipleInfo", paraminsert)
                ElseIf ddl_sheet.SelectedValue.ToString = "3" Then
                    paraminsert(0) = New SqlParameter("@AccountNo", dt_from_excel.Rows(i)("เลขที่บัญชีสินเชื่อ").ToString.Trim)
                    paraminsert(1) = New SqlParameter("@WithdrawNo", CDbl(dt_from_excel.Rows(i)("ครั้งที่เบิกเงินต้น").ToString.Trim))
                    paraminsert(2) = New SqlParameter("@WithdrawDate", dt_from_excel.Rows(i)("วันที่เบิกเงินต้น").ToString.Trim)
                    paraminsert(3) = New SqlParameter("@WithdrawAMT", CDbl(dt_from_excel.Rows(i)("จำนวนเงินที่เบิก").ToString.Trim))
                    paraminsert(4) = New SqlParameter("@InsertDateTime", Utility.clscheckDatetime.ConvertDateDBThLong(DateTime.Now))
                    Utility.DatabaseConn.insertData("THOR_WithdrawPrincipalInfo", paraminsert)
                End If
            Next
            lblError.Text = "นำเข้าข้อมูลเรียบร้อย"
            dmsg.Visible = True
        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
            Exit Sub
        End Try


    End Sub
    Public Function check_THOR_CIFInfo_dup(cif As String) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(1) {}

        Dim strsql As [String] = "select CIF from THOR_CIFInfo where LTRIM(RTRIM(CIF)) = @CIF  "
        param(0) = New SqlParameter("@CIF", cif.Trim)

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
    End Function
    Public Function check_THOR_AccInfo_dup(cif As String, accno As String) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        Dim strsql As [String] = "select CIF,AccountNo from THOR_AccInfo where LTRIM(RTRIM(CIF)) = @CIF and LTRIM(RTRIM(AccountNo)) = @AccountNo  "
        param(0) = New SqlParameter("@CIF", cif.Trim)
        param(1) = New SqlParameter("@AccountNo", accno.Trim)

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
    End Function
    Public Function check_THOR_PayPrincipleInfo_dup(accno As String, PayContractDate As String) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        Dim strsql As [String] = "select AccountNo,PayContractDate from THOR_PayPrincipleInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and PayContractDate = @PayContractDate  "
        param(0) = New SqlParameter("@AccountNo", accno.Trim)
        param(1) = New SqlParameter("@PayContractDate", PayContractDate.Trim)

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
    End Function
    Public Function check_THOR_WithdrawPrincipalInfo_dup(accno As String, WithdrawDate As String) As Boolean
        Dim dt As New Data.DataTable
        Dim param As SqlParameter() = New SqlParameter(2) {}

        Dim strsql As [String] = "select AccountNo,WithdrawDate from THOR_WithdrawPrincipalInfo where LTRIM(RTRIM(AccountNo)) = @AccountNo and WithdrawDate = @WithdrawDate  "
        param(0) = New SqlParameter("@AccountNo", accno.Trim)
        param(1) = New SqlParameter("@WithdrawDate", WithdrawDate.Trim)

        dt = Utility.DatabaseConn.getData(strsql, param)
        If dt.Rows.Count > 0 Then
            Return True

        Else
            Return False

        End If
    End Function
    Public Sub upload_excel()
        Try
            Dim folderPath As String = Server.MapPath(File_Excel)

            'Check whether Directory (Folder) exists.
            If Not Directory.Exists(folderPath) Then
                'If Directory (Folder) does not exists. Create it.
                Directory.CreateDirectory(folderPath)
            End If

            'Save the File to the Directory (Folder).
            If FileUpload1.HasFile Then
                FileUpload1.SaveAs(folderPath & Path.GetFileName(FileUpload1.FileName))
                Session("filename") = FileUpload1.FileName
            End If

        Catch ex As Exception
            lblError.Text = ex.Message
            dmsg.Visible = True
        End Try


    End Sub
    Public Sub read_excel()
        Try
            Dim excel As New FileInfo(Server.MapPath(File_Excel + "/" + Session("filename")))
            'Dim excel As New FileInfo(Server.MapPath(File_Excel + "/ข้อมูลบัญชีสินเชื่อนำเข้าระบบย้อนหลัง.xlsx"))
            Using package = New ExcelPackage(excel)
                Dim workbook = package.Workbook
                Dim worksheet
                If ddl_sheet.SelectedValue.ToString = "0" Then
                    worksheet = workbook.Worksheets(0)
                    ' dt_schema = read_schema_table("THOR_CIFInfo")
                ElseIf ddl_sheet.SelectedValue.ToString = "1" Then
                    worksheet = workbook.Worksheets(1)
                    ' dt_schema = read_schema_table("THOR_AccInfo")
                ElseIf ddl_sheet.SelectedValue.ToString = "2" Then
                    worksheet = workbook.Worksheets(2)
                    ' dt_schema = read_schema_table("THOR_PayPrincipleInfo")
                ElseIf ddl_sheet.SelectedValue.ToString = "3" Then
                    worksheet = workbook.Worksheets(3)
                    ' dt_schema = read_schema_table("THOR_WithdrawPrincipalInfo")
                End If

                'lblError.Text = ""
                'dmsg.Visible = False

                '*** DataTable & DataSource
                dt_from_excel = ConvertToDataTable(worksheet)

                dgv_show.DataSource = dt_from_excel
                dgv_show.DataBind()
            End Using
        Catch ex As Exception
            lblError.Text = "กรุณา Upload File Excel"
            dmsg.Visible = True
        End Try

    End Sub
    'Public Function read_schema_table(table_name As String) As DataTable
    '    Dim dt As New Data.DataTable
    '    Dim param As SqlParameter() = New SqlParameter(1) {}

    '    Dim strsql As [String] = "select  " &
    '                            "TABLE_NAME, " &
    '                            "COLUMN_NAME, " &
    '                            "DATA_TYPE, " &
    '                            "isnull(CHARACTER_MAXIMUM_LENGTH,'') CHARACTER_MAXIMUM_LENGTH, " &
    '                            "IS_NULLABLE " &
    '                            "from information_schema.columns " &
    '                            "where TABLE_NAME = @TABLE_NAME "

    '    param(0) = New SqlParameter("@TABLE_NAME", table_name)

    '    dt = Utility.DatabaseConn.getData(strsql, param)
    '    If dt.Rows.Count > 0 Then
    '        Return dt
    '    End If
    'End Function

    Protected Sub dgvshow_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles dgv_show.PageIndexChanging

        Me.dgv_show.PageIndex = e.NewPageIndex
        read_excel()
    End Sub
    Protected Sub ddl_sheet_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_sheet.SelectedIndexChanged
        read_excel()
    End Sub
End Class
