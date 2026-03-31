<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="Customer_Loan.aspx.vb" Inherits="MasterPage_Default" %>

<%@ Register Assembly="Brilliant.Presentation.WebControls" Namespace="Brilliant.Presentation.WebControls" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <!-- -----------------------------------------------------------
    Createtor              : NapusK1 
    Date                   : 14/09/2564
    ------------------------------------------------------------
    LOG---------------------------------------------------------
    New                    : Create New Web From 
    Edit1 (DD/MM/YYYY)     :
    Edit2 (DD/MM/YYYY)     :
    Edit3 (DD/MM/YYYY)     :
    ------------------------------------------------------------ -->

    <link type="text/css" href="<%=ResolveUrl("../Calendar/jquery-ui-1.8.10.custom.css")%>" rel="stylesheet" />
    <script src='<%=ResolveUrl("../Calendar/jquery-1.4.4.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("../Calendar/jquery-ui-1.8.10.offset.datepicker.min.js")%>' type="text/javascript"></script>

    <script type="text/javascript">
        $(function () {
            var d = new Date();
            var toDay = d.getDate() + '/' + (d.getMonth() + 1) + '/' + (d.getFullYear() + 543);


            // กรณีต้องการใส่ปฏิทินลงไปมากกว่า 1 อันต่อหน้า ก็ให้มาเพิ่ม Code ที่บรรทัดด้านล่างด้วยครับ (1 ชุด = 1 ปฏิทิน)

            $("#txt_date_cal_int").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });

            $("#txt_end_promise").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });

            $("#txt_pay_date").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });



            $("#datepicker-en").datepicker({ dateFormat: 'dd/mm/yy' });

            $("#inline").datepicker({ dateFormat: 'dd/mm/yy', inline: true });


        });










    </script>
    <script type="text/javascript" src="../sweet_alert/sweetalert.min.js"></script>
    <%--   <script type="text/javascript">
        function passvaluetoinput(txt, idofinput) {
            $(document).ready(function () {
                var nn = document.getElementById(idofinput);
                nn.value = txt;
            });
        }



        $("input[data-type='currency']").on({
            keyup: function () {
                formatCurrency($(this));
            },
            blur: function () {
                formatCurrency($(this), "blur");
            }
        });


        function formatNumber(n) {
            // format number 1000000 to 1,234,567
            return n.replace(/\D/g, "").replace(/\B(?=(\d{3})+(?!\d))/g, ",")
        }


    </script>--%>
    <link rel="stylesheet" href="../Controls/Datepicker/themes/forest.css" />
    <style type="text/css">
        .auto-style1 {
            width: 18%;
        }

        .auto-style4 {
            width: 50%;
        }

        .auto-style5 {
            width: 4%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="dmsg" runat="server" class="alert alert-success" visible="false">
        <asp:Label ID="lblError" runat="server" Text="Success!" Font-Bold="True"></asp:Label>
    </div>
    <table class="bg-light" border="0" width="100%">
        <tr style="height: 30px">
            <td colspan="6" class="bgTableHead">
                <h5>จัดการข้อมูลลูกค้า</h5>
            </td>
        </tr>
        <tr>
            <td width="15%">&nbsp;
            </td>
            <td width="5%">&nbsp;
            </td>
            <td class="auto-style1">&nbsp;&nbsp;       
            </td>
            <td class="auto-style4">&nbsp;
            </td>
            <td class="auto-style5">&nbsp;
            </td>
            <td width="20%">&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="3" align="left">
                <asp:Button ID="btnadd" runat="server"
                    Text="บันทึก" Width="100px" Height="40" class="btn btn-outline-success border-dark" Visible="False" />&nbsp;
                <asp:Button ID="btnDel" runat="server"
                    Text="ลบ" Width="100px" Height="40"
                    OnClientClick="return confirm('คุณต้องการลบข้อมูลนี้ใช่หรือไม่');" class="btn btn-outline-danger border-dark" Visible="False" />&nbsp;
                <asp:Button ID="btnCancel" runat="server"
                    Text="ยกเลิก" Width="100px" Height="40" class="btn btn-outline-secondary border-dark" Visible="False" />
            </td>
            <td class="auto-style4">&nbsp;
                <asp:HiddenField ID="hdstatus_btnsave" runat="server" />
                <asp:HiddenField ID="hdrow_id" runat="server" />

                <asp:HiddenField ID="beforeupdate" runat="server" />

                <asp:HiddenField ID="hd_cif" runat="server" />

                <asp:HiddenField ID="hdrow_id_acc" runat="server" />

            </td>
            <td class="auto-style5">&nbsp;
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger1">
                        ค้นหาข้อมูล</button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">ค้นหาโดย : 
            </td>
            <td colspan="2">&nbsp;<asp:DropDownList Width="30%" ID="ddl_type_search" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                <asp:ListItem Value="0">เลขที่ CIF</asp:ListItem>
                <asp:ListItem Value="1">เลขที่บัญชีสินเชื่อ</asp:ListItem>

            </asp:DropDownList>
            </td>
            <td align="left">&nbsp;
            </td>
        </tr>


        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">
                <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
            </td>
            <td colspan="2">&nbsp;<asp:TextBox ID="txt_search" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" autocomplete="off" ondrop="return false;" onpaste="return false;" MaxLength="12"></asp:TextBox>
                <asp:ImageButton ID="img_search" runat="server" ImageUrl="~/Images/search.png" Style="width: 32px" />
            </td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right"></td>
            <td colspan="2"></td>
            <td align="left">&nbsp;
            </td>
        </tr>


        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger1">
                        รายละเอียดข้อมูล CIF
                      
                    </button>

                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">

                <asp:Button ID="btnadd_cif" runat="server"
                    Text="เพิ่มรายการ CIF" Width="153px" Height="40px" class="btn btn-outline-success border-dark" Visible="true" />

            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="right">


                <asp:Label ID="lblrow" runat="server" Text=""></asp:Label>
            </td>
            <td>&nbsp;
            </td>
        </tr>


        <tr style="height: 30px">
            <td></td>
            <td colspan="4">


                <asp:GridView ID="dgv_cif" OnRowDataBound="RowDataBound" EmptyDataText="ไม่พบข้อมูล" AllowPaging="True" runat="server" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                    <AlternatingRowStyle CssClass="alt" />

                    <Columns>


                        <asp:TemplateField HeaderText="ลำดับที่">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>.
                                <asp:HiddenField runat="server" ID="CIF" Value='<%# Bind("CIF")%>' />

                                <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Wrap="false" />
                        </asp:TemplateField>

                        <asp:BoundField DataField="CIF" HeaderText="เลขที่ CIF">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="type_cust_desc" HeaderText="ประเภทลูกค้า">
                            <ItemStyle HorizontalAlign="Center" Wrap="False" />
                        </asp:BoundField>
                        <asp:BoundField DataField="fullname" HeaderText="ชื่อ - นามสกุล / ชื่อนิติบุคคล" />
                        <asp:TemplateField HeaderText="แสดงบัญชีสินเชื่อ">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_show" OnClick="show_acc" runat="server" CommandArgument='<%# Eval("CIF") %>' Visible='<%#  Convert.ToInt32(Eval("count_acc")) > 0 %>' ImageUrl="~/Images/preview-icon-21.jpg" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="เพิ่มบัญชีสินเชื่อ">
                            <ItemTemplate>

                                <asp:ImageButton ID="img_add" runat="server" OnClick="add_acc" CommandArgument='<%# Eval("CIF") %>' Visible='<%#  Session("add_acc") = 0 %>' ImageUrl="~/Images/sign-add-icon.png" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="แก้ไขรายละเอียด CIF">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_edit" runat="server" OnClick="edit_cif" CommandArgument='<%# Eval("CIF") %>' ImageUrl="~/Images/edit_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="ลบ CIF">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_del_cif" runat="server" ImageUrl="~/Images/delete_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />

                </asp:GridView>

                <td>&nbsp;
                </td>
        </tr>


        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left"></td>
            <td>&nbsp;
            </td>
        </tr>


        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger1">
                        รายละเอียดบัญชีสินเชื่อ</button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="right">


                <asp:Label ID="lblrow_acc" runat="server" Text=""></asp:Label>


            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td colspan="4">

                <asp:GridView ID="dgv_loan_acc" EmptyDataText="ไม่พบข้อมูล" AllowPaging="True" runat="server" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                    <AlternatingRowStyle CssClass="alt" />

                    <Columns>


                        <asp:TemplateField HeaderText="ลำดับที่">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>.
                            <%-- <asp:HiddenField runat="server" ID="Holiday_id"  Value='<%# Bind("Holiday_id")%>'  />--%>
                                <asp:HiddenField runat="server" ID="AccountNo" Value='<%# Bind("AccountNo")%>' />
                                <asp:HiddenField runat="server" ID="CIF1" Value='<%# Bind("CIF")%>' />
                                <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Wrap="false" />
                        </asp:TemplateField>

                        <asp:BoundField DataField="CIF" HeaderText="เลขที่ CIF">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>

                        <asp:BoundField DataField="AccountNo" HeaderText="เลขที่บัญชีสินเชื่อ">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="AccountName" HeaderText="ชื่อบัญชีลูกค้า">
                            <ItemStyle HorizontalAlign="Left" Wrap="False" />
                        </asp:BoundField>
                        <asp:BoundField DataField="MarketCodeName" HeaderText="ประเภทสินเชื่อ" />
                        <asp:BoundField DataField="LoanAMT" DataFormatString="{0:n2}" HeaderText="วงเงินที่ขอกู้ทั้งหมด">
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                        <asp:BoundField DataField="AccStatus" HeaderText="สถานะบัญชี">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="พิมพ์รายละเอียด">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_print" runat="server" OnClick="print_acc_detail" CommandArgument='<%# Eval("AccountNo") %>' ImageUrl="~/Images/94-945959_printer-7-icons-print-icon-vector-png.png" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ส่งงานให้ผู้บันทึกข้อมูลหลัก">

                            <ItemTemplate>
                                <asp:ImageButton ID="img_sent" runat="server" Visible='<%# (Eval("CostCenter") = Session("costcenter")) And Eval("CostCenter_1") <> "9913" And Session("USRGroup") = "M" %>' ImageUrl="~/Images/84013_sent_512x512.png" />
                                <asp:ImageButton ID="img_back" runat="server" Visible='<%# (Eval("CostCenter_1") = Session("costcenter")) And Eval("CostCenter_1") = "9913" And Eval("StartDate1") > Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date) And Session("USRGroup") <> "M"  %>' ImageUrl="~/Images/84013_sent_512x512.png" />

                                <asp:Label ID="lbl_sent1" Text='<%# Bind("CostCenter1")  %>' runat="server" Visible='<%# (Session("USRGroup") = "C" Or Session("USRGroup") = "A|C" Or Session("USRGroup") = "A") And Eval("CostCenter_1") = "9913" And Eval("StartDate1") > Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date) %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="แก้ไขบัญชี">

                            <ItemTemplate>
                                <asp:ImageButton ID="img_edit" runat="server" Visible='<%# (Eval("CostCenter") = Session("costcenter") Or Eval("CostCenter_1") = Session("costcenter")) And (((Session("USRGroup") = "C" Or Session("USRGroup") = "A|C" Or Session("USRGroup") = "A") And Eval("CostCenter_1") = "9913") Or (Session("USRGroup") = "M" And Eval("CostCenter_1") <> "9913")) And Eval("AccStatus1") <> "C" %>' OnClick="edit_acc" CommandArgument='<%# Eval("AccountNo") %>' ImageUrl="~/Images/edit_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="จัดการข้อมูลเบิกเงินต้น" Visible="False">

                            <ItemTemplate>
                                <asp:ImageButton ID="img_edit_withdraw" runat="server" Visible='<%#  (Eval("CostCenter_1") = "9913" And Session("add_acc") = 1) Or (Eval("CostCenter_1") <> "9913" And Session("add_acc") = 0) And Eval("AccStatus") <> "C" %>' OnClick="edit_withdraw" CommandArgument='<%# Eval("AccountNo") %>' ImageUrl="~/Images/edit_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="จัดการข้อมูลชำระเงินต้น" Visible="False">

                            <ItemTemplate>
                                <asp:ImageButton ID="img_edit_pay_prin" runat="server" Visible='<%#  (Eval("CostCenter_1") = "9913" And Session("add_acc") = 1) Or (Eval("CostCenter_1") <> "9913" And Session("add_acc") = 0) And Eval("AccStatus") <> "C" %>' OnClick="edit_pay_prin" CommandArgument='<%# Eval("AccountNo") %>' ImageUrl="~/Images/edit_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="ลบบัญชี">
                            <ItemTemplate>

                                <asp:ImageButton ID="img_del_acc" runat="server" Visible='<%# (Eval("CostCenter") = Session("costcenter") Or Eval("CostCenter_1") = Session("costcenter")) And (((Session("USRGroup") = "C" Or Session("USRGroup") = "A|C" Or Session("USRGroup") = "A") And Eval("CostCenter_1") = "9913") Or (Session("USRGroup") = "M" And Eval("CostCenter_1") <> "9913")) And Eval("AccStatus1") <> "C" %>' ImageUrl="~/Images/delete_button.gif" />

                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />

                </asp:GridView>

                <td>&nbsp;
                </td>
        </tr>

    </table>
    <script type="text/javascript">

        $(function () {
            $("[id*=img_del_cif]").bind("click", function () {
                var id = $(this).closest('tr').find('[id*=CIF]').val();
                //var row_id_tbl_cus = $(this).closest('tr').find('[id*=row_id_tbl_cus]').val();
                // var user = $('[id*=hd_user]').val();
                swal({
                    title: 'คุณต้องการลบข้อมูลใช่หรือไม่',
                    text: '',
                    buttons: {
                        confirm: "ใช่",
                        cancel: "ไม่ใช่"
                    },
                    icon: 'warning',
                    closeOnEsc: false,
                    closeOnClickOutside: false,
                }).then(function (confirm) {

                    if (confirm) {

                        $.ajax({
                            type: 'POST',
                            url: 'Customer_Loan.aspx/deletecif',
                            data: "{id:'" + id + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            success: function (result) {

                                if (result.d == "") {
                                    window.location = document.URL;

                                } else {
                                    // swal("Error", result.d);
                                    if (result.d == "faild") {
                                        swal({
                                            title: 'ไม่สามารถลบ CIF นี้ได้',
                                            text: '',
                                            icon: 'error',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        })
                                    }
                                    else {
                                        swal({
                                            title: 'ลบข้อมูลเรียบร้อยแล้ว',
                                            text: '',
                                            icon: 'success',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        }).then(function () { window.location = document.URL; })
                                    }


                                }
                            }
                        });

                    }


                });
                return false;
            });
            $("[id*=img_sent]").bind("click", function () {
                var id = $(this).closest('tr').find('[id*=AccountNo]').val();
                //var row_id_tbl_cus = $(this).closest('tr').find('[id*=row_id_tbl_cus]').val();
                // var user = $('[id*=hd_user]').val();
                swal({
                    title: 'คุณต้องการส่งข้อมูลให้ผู้บันทึกข้อมูลหลักใช่หรือไม่',
                    text: '',
                    buttons: {
                        confirm: "ใช่",
                        cancel: "ไม่ใช่"
                    },
                    icon: 'warning',
                    closeOnEsc: false,
                    closeOnClickOutside: false,
                }).then(function (confirm) {

                    if (confirm) {

                        $.ajax({
                            type: 'POST',
                            url: 'Customer_Loan.aspx/sent_acc',
                            data: "{id:'" + id + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            success: function (result) {

                                if (result.d == "") {
                                    window.location = document.URL;

                                } else {
                                    // swal("Error", result.d);
                                    if (result.d == "success") {
                                        swal({
                                            title: 'ส่งข้อมูลให้ผู้บันทึกข้อมูลหลักเรียบร้อยแล้ว',
                                            text: '',
                                            icon: 'success',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        }).then(function () { window.location = document.URL; })
                                    }
                                    else if (result.d == "firstwithdraw_fail") {
                                        swal({
                                            title: 'วันที่ชำระดอกเบี้ยงวดถัดไปตามสัญญา ต้องมีค่ามากกว่าวันที่เบิกเงินต้นงวดแรก',
                                            text: '',
                                            icon: 'error',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        })
                                    }else if (result.d == "no_first_withdraw") {
                                        swal({
                                            title: 'ยังไม่ได้บันทึกเบิกเงินต้นงวดแรก',
                                            text: '',
                                            icon: 'error',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        })
                                    }
                                    else {
                                        swal({
                                            title: 'ส่งข้อมูลให้ผู้บันทึกข้อมูลหลักไม่สำเร็จ',
                                            text: '',
                                            icon: 'error',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        })
                                    }

                                }
                            }
                        });

                    }


                });
                return false;
            });

            $("[id*=img_back]").bind("click", function () {
                var id = $(this).closest('tr').find('[id*=AccountNo]').val();
                //var row_id_tbl_cus = $(this).closest('tr').find('[id*=row_id_tbl_cus]').val();
                // var user = $('[id*=hd_user]').val();
                swal({
                    title: 'คุณต้องการส่งข้อมูลกลับให้ผู้เริ่มต้นบันทึกข้อมูลลูกค้าใช่หรือไม่',
                    text: '',
                    buttons: {
                        confirm: "ใช่",
                        cancel: "ไม่ใช่"
                    },
                    icon: 'warning',
                    closeOnEsc: false,
                    closeOnClickOutside: false,
                }).then(function (confirm) {

                    if (confirm) {

                        $.ajax({
                            type: 'POST',
                            url: 'Customer_Loan.aspx/sent_acc_back',
                            data: "{id:'" + id + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            success: function (result) {

                                if (result.d == "") {
                                    window.location = document.URL;

                                } else {
                                    // swal("Error", result.d);
                                    if (result.d == "success") {
                                        swal({
                                            title: 'ส่งข้อมูลกลับให้ผู้เริ่มต้นบันทึกข้อมูลลูกค้าเรียบร้อยแล้ว',
                                            text: '',
                                            icon: 'success',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        }).then(function () { window.location = document.URL; })
                                    }
                                    
                                    else {
                                        swal({
                                            title: 'ส่งข้อมูลให้ผู้เริ่มต้นบันทึกข้อมูลลูกค้าไม่สำเร็จ',
                                            text: '',
                                            icon: 'error',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        })
                                    }

                                }
                            }
                        });

                    }


                });
                return false;
            });


            $("[id*=img_del_acc]").bind("click", function () {
                var id = $(this).closest('tr').find('[id*=AccountNo]').val();
                // var user = $('[id*=hd_user]').val();
                swal({
                    title: 'คุณต้องการลบข้อมูลใช่หรือไม่',
                    text: '',
                    buttons: {
                        confirm: "ใช่",
                        cancel: "ไม่ใช่"
                    },
                    icon: 'warning',
                    closeOnEsc: false,
                    closeOnClickOutside: false,
                }).then(function (confirm) {

                    if (confirm) {

                        $.ajax({
                            type: 'POST',
                            url: 'Customer_Loan.aspx/deleteacc',
                            data: "{id:'" + id + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            success: function (result) {

                                if (result.d == "") {
                                    window.location = document.URL;

                                } else {
                                    // swal("Error", result.d);
                                    if (result.d == "faild") {
                                        swal({
                                            title: 'ไม่สามารถลบรายการได้ เนื่องจากบัญชีนี้ได้มีการบันทึกข้อมูลชำระเงินต้น , การเบิกเงินต้น , ส่งข้อมูลไป CBS แล้ว',
                                            text: '',
                                            icon: 'error',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        })
                                    }
                                    else if (result.d == "faild_startdate") {
                                        swal({
                                            title: 'ไม่สามารถลบรายการได้ เนื่องจากวันที่เริ่มคำนวณมากกว่าหรือเท่ากับวันที่ปัจจุบันแล้ว',
                                            text: '',
                                            icon: 'error',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        })
                                    }
                                    else {
                                        swal({
                                            title: 'ลบข้อมูลเรียบร้อยแล้ว',
                                            text: '',
                                            icon: 'success',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        }).then(function () { window.location = document.URL; })
                                    }


                                }
                            }
                        });

                    }


                });
                return false;
            });
        });

    </script>


</asp:Content>


