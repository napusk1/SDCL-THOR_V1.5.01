<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="Customer_Loan1.aspx.vb" Inherits="MasterPage_Default" %>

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

        .auto-style2 {
            height: 15px;
        }

        .auto-style3 {
            height: 27px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="dmsg" runat="server" class="alert alert-success" visible="false">
        <asp:Label ID="lblError" runat="server" Text="Success!" Font-Bold="True"></asp:Label>
    </div>
    <table class="bg-light" border="0" width="100%">
        <tr class="bg-primary" style="height: 30px">
            <td colspan="6" class="bgTableHead">
                <h5>จัดการข้อมูลบัญชีลูกค้า</h5>
            </td>
        </tr>
        <tr>
            <td width="15%">&nbsp;
            </td>
            <td width="5%">&nbsp;
            </td>
            <td class="auto-style1">&nbsp;&nbsp;       
            </td>
            <td width="40%">&nbsp;
            </td>
            <td width="10%">&nbsp;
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
            <td>&nbsp;
                <asp:HiddenField ID="hdstatus_btnsave" runat="server" />
                <asp:HiddenField ID="hdrow_cid" runat="server" />
                <asp:HiddenField ID="hdrow_cid_edit" runat="server" />
                <asp:HiddenField ID="beforeUpdate" runat="server" />
                <asp:HiddenField ID="old_cid" runat="server" />
                <asp:HiddenField ID="hdrow_no" runat="server" />
            </td>
            <td>&nbsp;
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
                        ค้นหาข้อมูล 
                       <%-- <span class="badge badge-light">1</span>--%>
                    </button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">
                <%--<span class="badge badge-secondary w-100 text-left">เลขที่บัญชีสินเชื่อเพื่อค้นหาข้อมูล</span>--%>
                ระบุเลขที่ CIF เพื่อค้นหาข้อมูล : 
            </td>
            <td colspan="2">&nbsp;<asp:TextBox ID="TextBox1" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" AutoCompleteType="Disabled"></asp:TextBox>
                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/search.png" Style="width: 32px" />
            </td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">
                <%--<span class="badge badge-secondary w-100 text-left">เลขที่บัญชีสินเชื่อเพื่อค้นหาข้อมูล</span>--%>
                ระบุเลขที่บัญชีสินเชื่อเพื่อค้นหาข้อมูล : 
            </td>
            <td colspan="2">&nbsp;<asp:TextBox ID="txt_search" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" AutoCompleteType="Disabled"></asp:TextBox>
                <asp:ImageButton ID="img_search" runat="server" ImageUrl="~/Images/search.png" Style="width: 32px" />
            </td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="6" class="auto-style2">
                <hr width="60%" style="border-color: crimson" />
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger">
                        บันทึก/แก้ไขข้อมูล <span class="badge badge-light">2</span>
                    </button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left">เลขที่บัญชีสินเชื่อ<font color="red">*</font></span></td>
            <td colspan="2">

                <asp:TextBox ID="txt_cid" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" MaxLength="15" AutoCompleteType="Disabled"></asp:TextBox>
                <asp:RegularExpressionValidator runat="server" ID="valNumbersOnly" ControlToValidate="txt_cid" Display="Dynamic" ForeColor="Red" ErrorMessage="กรุณาระบุเป็นตัวเลขเท่านั้น" ValidationExpression="(^([0-9]*|\d*\d{1}?\d*)$)">
                </asp:RegularExpressionValidator>
            </td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left">คำนำหน้าชื่อ<font color="red">*</font></span></td>
            <td colspan="2">
                <asp:TextBox ID="txt_title_name" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" MaxLength="30" AutoCompleteType="Disabled"></asp:TextBox>

            </td>
            <td>&nbsp;

            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left">ชื่อ<font color="red">*</font></span></td>
            <td colspan="2">
                <asp:TextBox ID="txt_Fname" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" MaxLength="50" AutoCompleteType="Disabled"></asp:TextBox>

            </td>
            <td>&nbsp;

            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left">นามสกุล<font color="red">*</font></span></td>
            <td colspan="2">
                <asp:TextBox ID="txt_Lname" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" MaxLength="50" AutoCompleteType="Disabled"></asp:TextBox>

            </td>
            <td>&nbsp;

            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left" style="width: 77%">วันที่เริ่มต้นคำนวณ
                <br />
                    หรือวันที่เริ่มต้นใช้อัตราดอกเบี้ย
                <br />
                    THOR ในการคำนวณ<font color="red">*</font></span></td>
            <td colspan="2">

                <asp:TextBox ID="txt_date_cal_int" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" AutoCompleteType="Disabled"></asp:TextBox>



            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left">Lookback with observation shift (วัน)<font color="red">*</font></span></td>
            <td colspan="2">
                <asp:TextBox ID="txt_backwordshift" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" MaxLength="1" AutoCompleteType="Disabled"></asp:TextBox>
                <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator2" ControlToValidate="txt_backwordshift" Display="Dynamic" ForeColor="Red" ErrorMessage="กรุณาระบุเป็นตัวเลขเท่านั้น" ValidationExpression="(^([0-9]*|\d*\d{1}?\d*)$)">
                </asp:RegularExpressionValidator>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left">Spread (%)<font color="red">*</font></span></td>
            <td colspan="2">
                <asp:TextBox ID="txt_spread" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" AutoCompleteType="Disabled"></asp:TextBox>
                <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator3" ControlToValidate="txt_spread" Display="Dynamic" ForeColor="Red" ErrorMessage="กรุณาระบุเป็นตัวเลขเท่านั้น" ValidationExpression="^\d{1,9}\.?\d{0,2}$"></asp:RegularExpressionValidator>
            </td>
            <td>&nbsp;</td>
            <td align="left">&nbsp;
            </td>

        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left">รอบจ่ายดอกเบี้ย<font color="red">*</font></span></td>
            <td colspan="2">
                <asp:TextBox ID="txt_pay_int_every" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" MaxLength="2" AutoCompleteType="Disabled"></asp:TextBox>

                <asp:DropDownList Width="13%" ID="ddl_month_day" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Height="33px">
                    <asp:ListItem Value="0">วัน</asp:ListItem>
                    <asp:ListItem Value="1" Selected="True">เดือน</asp:ListItem>

                </asp:DropDownList>



                <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator4" ControlToValidate="txt_pay_int_every" Display="Dynamic" ForeColor="Red" ErrorMessage="กรุณาระบุเป็นตัวเลขเท่านั้น" ValidationExpression="(^([0-9]*|\d*\d{1}?\d*)$)">
                </asp:RegularExpressionValidator>
            </td>
            <td>&nbsp;</td>
            <td align="left">&nbsp;
            </td>

        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" class="auto-style3">
                <span class="badge badge-secondary w-100 text-left">วันที่สิ้นสุดสัญญา/วันที่สุดท้ายของงวดที่ต้องการคำนวณ<font color="red">*</font></span></td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_end_promise" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" AutoCompleteType="Disabled"></asp:TextBox>



            </td>
            <td class="auto-style3"></td>
            <td align="left" class="auto-style3">&nbsp;
            </td>

        </tr>






        <tr>
            <td align="left">&nbsp;</td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left">เปิด/ปิดให้ RM แก้ไขข้อมูล</span></td>
            <td colspan="2">

                <asp:DropDownList Width="40%" ID="ddl_open_close" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                    <asp:ListItem Selected="True" Value="0">เปิด</asp:ListItem>
                    <asp:ListItem Value="1">ปิด</asp:ListItem>

                </asp:DropDownList>



            </td>
            <td>&nbsp;</td>
            <td align="left">&nbsp;</td>

        </tr>

        <tr>
            <td align="left">&nbsp;</td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left">ส่งอัตราดอกเบี้ย THOR ให้ CBS</span></td>
            <td colspan="2">

                <asp:DropDownList Width="40%" ID="ddl_sent_cbs" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                    <asp:ListItem Value="0" Selected="True">ไม่ส่ง</asp:ListItem>
                    <asp:ListItem Value="1">ส่ง</asp:ListItem>

                </asp:DropDownList>



            </td>
            <td>&nbsp;</td>
            <td align="left">&nbsp;</td>

        </tr>

        <tr>
            <td colspan="6" class="auto-style2">
                <hr width="60%" style="border-color: crimson" />
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger">
                        รายละเอียดการชำระเงินต้น และการเบิกเงินต้น <span class="badge badge-light">3<span>
                    </button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;</td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left">ประเภทรายละเอียดที่ต้องการบันทึก</span></td>
            <td colspan="2">

                <asp:DropDownList Width="40%" ID="ddl_type_detail" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                    <asp:ListItem Selected="True" Value="0">ชำระเงินต้น</asp:ListItem>
                    <asp:ListItem Value="1">การเบิกเงินต้น</asp:ListItem>

                </asp:DropDownList>



            </td>
            <td>&nbsp;</td>
            <td align="left">&nbsp;</td>

        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" class="auto-style3">
                <span class="badge badge-secondary w-100 text-left">
                    <asp:Label ID="lbl_date" runat="server"></asp:Label>
                    <font color="red">*</font></span></td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_pay_date" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" AutoCompleteType="Disabled"></asp:TextBox>



            </td>
            <td class="auto-style3"></td>
            <td align="left" class="auto-style3">&nbsp;
            </td>

        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" class="auto-style3">
                <span class="badge badge-secondary w-100 text-left">
                    <asp:Label ID="lbl_percent_money" runat="server"></asp:Label>
                    <font color="red">*</font></span></td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_pay_percent" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" autocomplete="off"></asp:TextBox>




                <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" ControlToValidate="txt_pay_percent" Display="Dynamic" ForeColor="Red" ErrorMessage="กรุณาระบุเป็นตัวเลขเท่านั้น" ValidationExpression="(^([0-9]*|\d*\d{1}?\d*)$)">
                </asp:RegularExpressionValidator>


            </td>
            <td class="auto-style3"></td>
            <td align="left" class="auto-style3">&nbsp;
            </td>

        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" class="auto-style3"></td>
            <td colspan="2" class="auto-style3">





                <asp:Button ID="btnadd_pay" runat="server"
                    Text="เพิ่ม" Width="100px" Height="40" class="btn btn-outline-success border-dark" />





            </td>
            <td class="auto-style3"></td>
            <td align="left" class="auto-style3">&nbsp;
            </td>

        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td align="right">&nbsp;
            </td>
        </tr>
    </table>
    <tr style="height: 30px">
        <td colspan="3">

            <asp:GridView ID="dgv_percent" runat="server" OnRowDeleting="OnRowDeleting" EmptyDataText="ไม่พบข้อมูลรายละเอียดการชำระเงินต้น" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                <AlternatingRowStyle CssClass="alt" />

                <Columns>


                    <asp:TemplateField HeaderText="ลำดับที่">
                        <ItemTemplate>
                            <%# Container.DataItemIndex + 1 %>.
                            <%-- <asp:HiddenField runat="server" ID="Holiday_id"  Value='<%# Bind("Holiday_id")%>'  />--%>

                            <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Wrap="false" />
                    </asp:TemplateField>

                    <asp:BoundField DataField="Pay_date1" HeaderText="วันที่ชำระเงินต้น">
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Percent_Pay" HeaderText="เปอร์เซ็นต์ที่ชำระเงินต้น (%)" DataFormatString="{0:0.00}">
                        <ItemStyle HorizontalAlign="Center" Wrap="False" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="แก้ไข" Visible="False">
                        <ItemTemplate>
                            <asp:ImageButton ID="img_edit" runat="server" CommandArgument='<%# CType(Container, GridViewRow).RowIndex %>' CommandName="bEdit" ImageUrl="~/Images/edit_button.gif" />
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="ลบ">
                        <ItemTemplate>
                            <asp:ImageButton ID="img_del" runat="server" CommandName="Delete" ImageUrl="~/Images/delete_button.gif" />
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

            <asp:GridView ID="dgv_money" runat="server" OnRowDeleting="OnRowDeleting_money" EmptyDataText="ไม่พบข้อมูลรายละเอียดการเบิกเงินต้น" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                <AlternatingRowStyle CssClass="alt" />

                <Columns>


                    <asp:TemplateField HeaderText="ลำดับที่">
                        <ItemTemplate>
                            <%# Container.DataItemIndex + 1 %>.
                            <%-- <asp:HiddenField runat="server" ID="Holiday_id"  Value='<%# Bind("Holiday_id")%>'  />--%>

                            <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Wrap="false" />
                    </asp:TemplateField>

                    <asp:BoundField DataField="withdraw_date1" HeaderText="วันที่เริ่มคำนวณเบิกจ่ายเงินต้น">
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField DataField="withdraw_money" HeaderText="จำนวนเงินที่เบิก" DataFormatString="{0:n2}">
                        <ItemStyle HorizontalAlign="Right" Wrap="False" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="แก้ไข" Visible="False">
                        <ItemTemplate>
                            <asp:ImageButton ID="img_edit0" runat="server" CommandArgument='<%# CType(Container, GridViewRow).RowIndex %>' CommandName="bEdit" ImageUrl="~/Images/edit_button.gif" />
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="ลบ">
                        <ItemTemplate>
                            <asp:ImageButton ID="img_del0" runat="server" CommandName="Delete" ImageUrl="~/Images/delete_button.gif" />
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
    </tr>

    <%-- <asp:HiddenField runat="server" ID="Holiday_id"  Value='<%# Bind("Holiday_id")%>'  />--%>
</asp:Content>


