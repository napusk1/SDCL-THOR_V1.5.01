<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="ManageHoliday.aspx.vb" Inherits="MasterPage_Default" %>

<%@ Register Assembly="Brilliant.Presentation.WebControls" Namespace="Brilliant.Presentation.WebControls" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <!-- -----------------------------------------------------------
    Createtor              : NapusK1 
    Date                   : 24/04/2564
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

            $("#txtdate_ho").datepicker({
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="dmsg" runat="server" class="alert alert-success" visible="false">
        <asp:Label ID="lblError" runat="server" Text="Success!" Font-Bold="True"></asp:Label>
    </div>
    <table class="bg-light" border="0" width="100%">
        <tr class="bg-primary" style="height: 30px">
            <td colspan="6" class="bgTableHead">
                <h5>จัดการข้อมูลวันหยุด</h5>
            </td>
        </tr>
        <tr>
            <td width="15%">&nbsp;
            </td>
            <td width="5%">&nbsp;
            </td>
            <td width="10%">&nbsp;&nbsp;       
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
                    Text="บันทึก" Width="100px" Height="40" class="btn btn-outline-success border-dark" />&nbsp;
                <asp:Button ID="btnDel" runat="server"
                    Text="ลบ" Width="100px" Height="40"
                    OnClientClick="return confirm('คุณต้องการลบข้อมูลนี้ใช่หรือไม่');" class="btn btn-outline-danger border-dark" Visible="False" />&nbsp;
                <asp:Button ID="btnCancel" runat="server"
                    Text="ยกเลิก" Width="100px" Height="40" class="btn btn-outline-secondary border-dark" />
            </td>
            <td>&nbsp;
                <asp:HiddenField ID="hdstatus_btnsave" runat="server" />
                <asp:HiddenField ID="hdho_id" runat="server" />
                <asp:HiddenField ID="hddate_ho_edit" runat="server" />
                <asp:HiddenField ID="beforeUpdate" runat="server" />
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;&nbsp;       
            </td>
            <td>&nbsp;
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
                    <button type="button" class="btn btn-danger">
                        บันทึก/แก้ไขวันหยุด <span class="badge badge-light">1</span>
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
                <span class="badge badge-secondary w-100 text-left">วันที่หยุด</span></td>
            <td colspan="2">

                <asp:TextBox ID="txtdate_ho" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px"></asp:TextBox>



            </td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
                <span class="badge badge-secondary w-100 text-left">รายละเอียดวันหยุด</span></td>
            <td colspan="2">
                <asp:TextBox ID="txtdes_ho" runat="server" Height="92px" TextMode="MultiLine" Width="311px"></asp:TextBox>
            </td>
            <td align="left">&nbsp;
            </td>
        </tr>

        <tr>
            <td colspan="7">
                <hr width="60%" style="border-color: crimson" />
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger">
                        วันหยุด <span class="badge badge-light">2<span>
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
                <span class="badge badge-secondary w-100 text-left">ระบุปีที่ต้องการดูรายละเอียดวันหยุด</span></td>
            <td colspan="2">

                <asp:DropDownList Width="40%" ID="ddl_ho_year" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                </asp:DropDownList>



            </td>
            <td align="right">&nbsp;
                <asp:Label ID="lblrow" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
    </table>
    <tr style="height: 30px">
        <td colspan="3">

            <asp:GridView ID="dgvho" runat="server" EmptyDataText="ไม่พบข้อมูล" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                <AlternatingRowStyle CssClass="alt" />

                <Columns>


                    <asp:TemplateField HeaderText="ลำดับที่">
                        <ItemTemplate>
                            <%# Container.DataItemIndex + 1 %>.
                             <asp:HiddenField runat="server" ID="Holiday_id" Value='<%# Bind("Holiday_id")%>' />

                            <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Wrap="false" />
                    </asp:TemplateField>

                    <asp:BoundField DataField="HO_date" HeaderText="วันที่">
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField DataField="HO_Des" HeaderText="รายละเอียด">
                        <ItemStyle HorizontalAlign="Left" Wrap="True" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="แก้ไข">
                        <ItemTemplate>
                            <asp:ImageButton ID="img_edit" runat="server" CommandArgument='<%# CType(Container, GridViewRow).RowIndex %>' CommandName="bEdit" ImageUrl="~/Images/edit_button.gif" />
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="ลบ">
                        <ItemTemplate>
                            <asp:ImageButton ID="img_del" runat="server" CommandArgument='<%# CType(Container, GridViewRow).RowIndex %>' CommandName="bDel" ImageUrl="~/Images/delete_button.gif"
                                OnClientClick="return confirm('คุณต้องการลบข้อมูลใช่หรือไม่');" />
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
                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                <SortedAscendingHeaderStyle BackColor="#007DBB" />
                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                <SortedDescendingHeaderStyle BackColor="#00547E" />
            </asp:GridView>
        </td>
    </tr>








</asp:Content>

