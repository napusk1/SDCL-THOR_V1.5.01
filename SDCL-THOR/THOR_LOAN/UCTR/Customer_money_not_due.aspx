<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="Customer_money_not_due.aspx.vb" Inherits="MasterPage_Default" %>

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

    <script type="text/javascript">
        function passvaluetoinput(txt, idofinput) {
            $(document).ready(function () {
                var nn = document.getElementById(idofinput);
                nn.value = txt;
            });
        }
    </script>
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
                <h5><span lang="TH">จัดการข้อมูลการชำระเงินต้นที่ไม่ตรง </span><span>Due</span></h5>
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
                <asp:HiddenField ID="hdrow_id_acc" runat="server" />
                <asp:HiddenField ID="hdrow_id_cif" runat="server" />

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
                <asp:ListItem Selected="True" Value="0">เลขที่ CIF</asp:ListItem>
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
                <%-- <asp:HiddenField runat="server" ID="Holiday_id"  Value='<%# Bind("Holiday_id")%>'  />--%>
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
            <td colspan="4" align="right">


                <asp:Label ID="lblrow" runat="server" Text="Label"></asp:Label>
            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr style="height: 30px">
            <td></td>
            <td colspan="4">

                <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                <asp:GridView ID="dgv_cif" OnRowDataBound="RowDataBound" AllowPaging="True" runat="server" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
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
                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />
                    <RowStyle ForeColor="#000066" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />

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
                <%-- <asp:HiddenField runat="server" ID="Holiday_id"  Value='<%# Bind("Holiday_id")%>'  />--%>
                <asp:GridView ID="dgv_loan_acc" AllowPaging="True" runat="server" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                    <AlternatingRowStyle CssClass="alt" />

                    <Columns>


                        <asp:TemplateField HeaderText="ลำดับที่">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>.
                            <asp:HiddenField runat="server" ID="CIF" Value='<%# Bind("CIF")%>' />
                                <asp:HiddenField runat="server" ID="AccountNo" Value='<%# Bind("AccountNo")%>' />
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
                        <asp:TemplateField HeaderText="จัดการข้อมูลการชำระเงินต้นที่ไม่ตรง Due">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_edit" OnClick="edit_notdue" runat="server" Visible='<%#  (Eval("CostCenter") = Session("costcenter") Or Eval("CostCenter_1") = Session("costcenter")) And (((Session("USRGroup") = "C" Or Session("USRGroup") = "A|C" Or Session("USRGroup") = "A") And Eval("CostCenter_1") = "9913") Or (Session("USRGroup") = "M" And Eval("CostCenter_1") <> "9913")) And Eval("AccStatus1") <> "C" %>' CommandArgument='<%# Eval("AccountNo") %>' ImageUrl="~/Images/edit_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />
                    <RowStyle ForeColor="#000066" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />

                </asp:GridView>

                <td>&nbsp;
                </td>
        </tr>

    </table>



</asp:Content>


