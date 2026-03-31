<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="Manage_Type_Loan.aspx.vb" Inherits="MasterPage_Default" %>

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

        .auto-style6 {
            height: 74px;
        }

        .auto-style7 {
            height: 42px;
        }

        .auto-style8 {
            width: 115px;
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
                <h5>จัดการประเภทสินเชื่อ</h5>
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
                <asp:HiddenField ID="hdrow_id_type_loan" runat="server" />
                <asp:HiddenField ID="hdtype_code" runat="server" />
                <asp:HiddenField ID="beforeUpdate" runat="server" />
                <asp:HiddenField ID="old_cid" runat="server" />
                <asp:HiddenField ID="hdrow_no" runat="server" />
                <asp:HiddenField ID="hdrow_id_sub_type_loan" runat="server" />
                <asp:HiddenField ID="hdrow_id_market_code" runat="server" />
                <asp:HiddenField ID="hdsub_type_code" runat="server" />
                <asp:HiddenField ID="hd_type_market" runat="server" />
                <asp:HiddenField ID="hfCurrentRowIndex" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hfParentContainer" runat="server"></asp:HiddenField>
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
                    <button type="button" class="btn btn-danger1" style="width: 64px">
                        Type</button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style7">&nbsp;
            </td>
            <td colspan="4" align="left" class="auto-style7">

                <asp:Button ID="btn_add_type" runat="server"
                    Text="เพิ่ม Type" Width="153px" Height="40px" class="btn btn-outline-success border-dark" Visible="true" />

            </td>
            <td colspan="2" class="auto-style7"></td>
            <td align="left" class="auto-style7">&nbsp;
            </td>
        </tr>



        <tr>
            <td align="left" class="auto-style6">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style6">ค้นหา : 
            </td>
            <td colspan="2" class="auto-style6">

                <asp:TextBox ID="txt_search_type" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" AutoComplete="off"></asp:TextBox>
                <asp:ImageButton ID="img_search" runat="server" ImageUrl="~/Images/search.png" Style="width: 32px" />
            </td>
            <td align="left" class="auto-style6">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style7">&nbsp;
            </td>
            <td colspan="4" align="right" class="auto-style7">


                <asp:Label ID="lblrow" runat="server"></asp:Label>


            </td>
            <td colspan="2" class="auto-style7"></td>
            <td align="left" class="auto-style7">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style6">&nbsp;
            </td>
            <td colspan="4" align="right" class="auto-style6">
                <asp:GridView ID="dgv_type" OnRowDataBound="type_RowDataBound" EmptyDataText="ไม่พบข้อมูล" AllowPaging="True" runat="server" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                    <AlternatingRowStyle CssClass="alt" />

                    <Columns>


                        <asp:TemplateField HeaderText="ลำดับที่">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>.
                           
                                <asp:HiddenField runat="server" ID="TypeCode" Value='<%# Bind("TypeCode")%>' />


                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Wrap="false" />
                        </asp:TemplateField>

                        <asp:BoundField DataField="TypeCode" HeaderText="Type">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="TypeName" HeaderText="คำอธิบาย">
                            <ItemStyle HorizontalAlign="Left" Wrap="False" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="แสดง Sub Type">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_show_sub" runat="server" CommandArgument='<%# Eval("TypeCode") %>' OnClick="show_sub" ImageUrl="~/Images/preview-icon-21.jpg" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="แก้ไข">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_edit" runat="server" CommandArgument='<%# Eval("TypeCode") %>' OnClick="bEdit_type" ImageUrl="~/Images/edit_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ลบ">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_del_type" runat="server" ImageUrl="~/Images/delete_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />

                </asp:GridView>

            </td>
            <td>&nbsp;</td>
            <td align="left" class="auto-style6">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style7">&nbsp;
            </td>
            <td colspan="4" align="left" class="auto-style7"></td>
            <td colspan="2" class="auto-style7"></td>
            <td align="left" class="auto-style7">&nbsp;
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger1" style="width: 107px">
                        Sub
                        Type
                        <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                    </button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style7">&nbsp;
            </td>
            <td colspan="4" align="left" class="auto-style7">

                <asp:Button ID="btn_add_sub_type" runat="server"
                    Text="เพิ่ม Sub Type" Width="153px" Height="40px" class="btn btn-outline-success border-dark" Visible="true" />

            </td>
            <td colspan="2" class="auto-style7"></td>
            <td align="left" class="auto-style7">&nbsp;
            </td>
        </tr>



        <tr>
            <td align="left" class="auto-style6">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style6">ค้นหา : 
            </td>
            <td colspan="2" class="auto-style6">

                <asp:TextBox ID="txt_search_sub_type" autocomplete="off" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" AutoCompleteType="Disabled"></asp:TextBox>
                <asp:ImageButton ID="img_search_sub_type" runat="server" ImageUrl="~/Images/search.png" Style="width: 32px" />
            </td>
            <td align="left" class="auto-style6">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style7">&nbsp;
            </td>
            <td colspan="4" align="right" class="auto-style7">


                <asp:Label ID="lblrow_sub_type" runat="server"></asp:Label>


            </td>
            <td colspan="2" class="auto-style7"></td>
            <td align="left" class="auto-style7">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style6">&nbsp;
            </td>
            <td colspan="4" align="right" class="auto-style6">
                <asp:GridView ID="dgv_sub_type" OnRowDataBound="sub_type_RowDataBound" EmptyDataText="ไม่พบข้อมูล" AllowPaging="True" runat="server" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                    <AlternatingRowStyle CssClass="alt" />

                    <Columns>


                        <asp:TemplateField HeaderText="ลำดับที่">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>.
                
                                <asp:HiddenField runat="server" ID="SubTypeCode" Value='<%# Bind("SubTypeCode")%>' />
                                <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Wrap="false" />
                        </asp:TemplateField>

                        <asp:BoundField DataField="TypeCode" HeaderText="Type">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>

                        <asp:BoundField DataField="SubTypeCode" HeaderText="Sub Type">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="SubTypeName" HeaderText="คำอธิบาย">
                            <ItemStyle HorizontalAlign="Left" Wrap="False" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="แสดง Market Code">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_show_market" runat="server" CommandArgument='<%# Eval("SubTypeCode") %>' OnClick="show_market" CommandName="Select" ImageUrl="~/Images/preview-icon-21.jpg" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="แก้ไข">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_edit" runat="server" CommandArgument='<%# Eval("SubTypeCode") %>' OnClick="bEdit_sub_type" ImageUrl="~/Images/edit_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ลบ">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_del_sub_type" runat="server" ImageUrl="~/Images/delete_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />

                </asp:GridView>

            </td>
            <td>&nbsp;</td>
            <td align="left" class="auto-style6">&nbsp;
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
                        Market Code</button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">

                <asp:Button ID="btn_add_market_code" runat="server"
                    Text="เพิ่ม Market Code" Width="189px" Height="40px" class="btn btn-outline-success border-dark" Visible="true" />

            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">


                <table class="bg-light" border="0" width="100%">

                    <tr>

                        <td colspan="2" align="right" class="auto-style8">ค้นหา : 
                        </td>
                        <td colspan="2" class="auto-style6">

                            <asp:TextBox ID="txt_search_market" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" autocomplete="off"></asp:TextBox>
                            <asp:ImageButton ID="img_search_market" runat="server" ImageUrl="~/Images/search.png" Style="width: 32px" />
                        </td>

                    </tr>


                </table>



            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="right">


                <asp:Label ID="lblrow_market_code" runat="server"></asp:Label>


            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td colspan="4">

                <asp:GridView ID="dgv_market_code" EmptyDataText="ไม่พบข้อมูล" AllowPaging="True" runat="server" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                    <AlternatingRowStyle CssClass="alt" />

                    <Columns>


                        <asp:TemplateField HeaderText="ลำดับที่">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>.
                        
                                <asp:HiddenField runat="server" ID="MarketCode" Value='<%# Bind("MarketCode")%>' />
                                <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Wrap="false" />
                        </asp:TemplateField>

                        <asp:BoundField DataField="TypeCode" HeaderText="Type">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="SubTypeCode" HeaderText="Sub Type">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>

                        <asp:BoundField DataField="MarketCode" HeaderText="Market Code">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="MarketCodeName" HeaderText="คำอธิบาย">
                            <ItemStyle HorizontalAlign="Left" Wrap="False" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="แก้ไข">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_edit" runat="server" CommandArgument='<%# Eval("MarketCode") %>' OnClick="bEdit_mk_loan" ImageUrl="~/Images/edit_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ลบ">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_del_mk_loan" runat="server" ImageUrl="~/Images/delete_button.gif" />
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


    <script type="text/javascript">

        $(function () {
            $("[id*=img_del_type]").bind("click", function () {
                var id = $(this).closest('tr').find('[id*=TypeCode]').val();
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
                            url: 'Manage_Type_Loan.aspx/deletetype',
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
                                            title: 'ไม่สามารถลบรายการได้ เนื่องจากมีรายการอื่นอ้างถึงรายการที่จะลบอยู่',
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
                                        }).then(function () { window.location = '../ucma/Manage_Type_Loan.aspx?p=bbb'; })
                                    }


                                }
                            }
                        });

                    }


                });
                return false;
            });
            $("[id*=img_del_sub_type]").bind("click", function () {
                var id = $(this).closest('tr').find('[id*=SubTypeCode]').val();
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
                            url: 'Manage_Type_Loan.aspx/deletesubtype',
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
                                            title: 'ไม่สามารถลบรายการได้ เนื่องจากมีรายการอื่นอ้างถึงรายการที่จะลบอยู่',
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
                                        }).then(function () { window.location = '../ucma/Manage_Type_Loan.aspx?p=bbb'; })
                                    }


                                }
                            }
                        });

                    }


                });
                return false;
            });
            $("[id*=img_del_mk_loan]").bind("click", function () {
                var id = $(this).closest('tr').find('[id*=MarketCode]').val();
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
                            url: 'Manage_Type_Loan.aspx/deletemkloan',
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
                                            title: 'ไม่สามารถลบรายการได้ เนื่องจากมีรายการอื่นอ้างถึงรายการที่จะลบอยู่',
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
                                        }).then(function () { window.location = '../ucma/Manage_Type_Loan.aspx?p=bbb'; })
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

