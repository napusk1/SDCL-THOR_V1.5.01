<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="ManageTHOR.aspx.vb" Inherits="MasterPage_Default" %>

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

            $("#txtdate_thor").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });
            $("#txtdate_start").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });

            $("#txtdate_end").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });





            $("#datepicker-en").datepicker({ dateFormat: 'dd/mm/yy' });

            $("#inline").datepicker({ dateFormat: 'dd/mm/yy', inline: true });


        });






        function IsNumberWithfiveDecimal(txt, evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57) && !(charCode == 46 || charCode == 8)) {
                return false;
            } else {
                var len = txt.value.length;
                var index = txt.value.indexOf('.');
                if (index > 0 && charCode == 46) {
                    return false;
                }
                if (index > 0) {
                    if ((len + 1) - index > 6) {
                        return false;
                    }
                }

            }
            return true;
        }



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
            height: 27px;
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
                <h5>จัดการข้อมูลอัตราดอกเบี้ย THOR</h5>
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
                <asp:Button ID="btnadd" runat="server" Visible="false"
                    Text="บันทึก" Width="100px" Height="40" class="btn btn-outline-success border-dark" />&nbsp;
                <asp:Button ID="btnDel" runat="server"
                    Text="ลบ" Width="100px" Height="40"
                    OnClientClick="return confirm('คุณต้องการลบข้อมูลนี้ใช่หรือไม่');" class="btn btn-outline-danger border-dark" Visible="False" />&nbsp;
                <asp:Button ID="btnCancel" runat="server"
                    Text="ยกเลิก" Width="100px" Height="40" class="btn btn-outline-secondary border-dark" Visible="False" />
            </td>
            <td>&nbsp;
                <asp:HiddenField ID="hdstatus_btnsave" runat="server" />
                <asp:HiddenField ID="hdthor_id" runat="server" />
                <asp:HiddenField ID="hddate_thor_edit" runat="server" />
                <asp:HiddenField ID="beforeUpdate" runat="server" />
                <asp:HiddenField ID="hdthor_date" runat="server" />
                <asp:HiddenField ID="hdthor" runat="server" />
                <asp:HiddenField ID="hd_user" runat="server" />
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr>
            <td colspan="6">&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger1">
                        ค้นหาอัตราดอกเบี้ย THOR</button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style1">&nbsp;
            </td>
            <td colspan="2" class="auto-style1" align="right">
                <asp:Button ID="btnadd_thor" runat="server" Visible="true"
                    Text="เพิ่ม/แก้ไขข้อมูลอัตราดอกเบี้ย THOR" Width="387px" Height="40px" class="btn btn-outline-success border-dark" />

            </td>

            <td colspan="2" class="auto-style1"></td>
            <td align="right" class="auto-style1">&nbsp;
            </td>
        </tr>


        <tr>
            <td align="left" class="auto-style1">&nbsp;
            </td>
            <td colspan="2" class="auto-style1" align="right">
            <td colspan="2" class="auto-style1"></td>
            <td align="right" class="auto-style1">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style1">&nbsp;
            </td>
            <td colspan="2" class="auto-style1" align="right">ระบุเดือน<font color="red">*</font> : </td>
            <td colspan="2" class="auto-style1">

                <asp:DropDownList Width="22%" ID="ddl_month" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                    <asp:ListItem Value="01">มกราคม</asp:ListItem>

                    <asp:ListItem Value="02">กุมภาพันธ์</asp:ListItem>
                    <asp:ListItem Value="03">มีนาคม</asp:ListItem>
                    <asp:ListItem Value="04">เมษายน</asp:ListItem>
                    <asp:ListItem Value="05">พฤษภาคม</asp:ListItem>
                    <asp:ListItem Value="06">มิถุนายน</asp:ListItem>
                    <asp:ListItem Value="07">กรกฎาคม</asp:ListItem>
                    <asp:ListItem Value="08">สิงหาคม</asp:ListItem>
                    <asp:ListItem Value="09">กันยายน</asp:ListItem>
                    <asp:ListItem Value="10">ตุลาคม</asp:ListItem>
                    <asp:ListItem Value="11">พฤศจิกายน</asp:ListItem>
                    <asp:ListItem Value="12">ธันวาคม</asp:ListItem>

                </asp:DropDownList>



            </td>
            <td align="right" class="auto-style1">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">ระบุปี<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:DropDownList Width="22%" ID="ddl_year" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                </asp:DropDownList>



            </td>
            <td align="right">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
            <td colspan="2"></td>
            <td align="right">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
            <td colspan="2">

                <asp:Button ID="btnsearch" runat="server"
                    Text="ค้นหา" Width="100px" Height="40" class="btn btn-outline-success border-dark" />

                &nbsp;
                
                <asp:Button ID="btnsearch_all" runat="server"
                    Text="แสดงทั้งหมด" Width="122px" Height="40px" class="btn btn-outline-success border-dark" Visible="False" />



            </td>
            <td align="right">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
            <td colspan="2" align="right">
                <asp:Label ID="lblrow" runat="server" Text=""></asp:Label>



            </td>
            <td></td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="4">
                <asp:GridView ID="dgvthor" AllowPaging="True" PageSize="100" runat="server" EmptyDataText="ไม่พบข้อมูล" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                    <AlternatingRowStyle CssClass="alt" />

                    <Columns>


                        <asp:TemplateField HeaderText="ลำดับที่">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>.
                             
                                    <asp:HiddenField runat="server" ID="thor_date" Value='<%# Bind("thor_date1")%>' />
                                <asp:HiddenField runat="server" ID="thor" Value='<%# Bind("thor_rate")%>' />

                                <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Wrap="false" Width="20px" />
                        </asp:TemplateField>

                        <asp:BoundField DataField="thor_date1" HeaderText="วันที่">
                            <ItemStyle HorizontalAlign="Center" Width="20px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="thor_rate" HeaderText="อัตราดอกเบี้ย THOR">
                            <ItemStyle HorizontalAlign="Center" Wrap="False" Width="40px" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="แก้ไข" Visible="False">
                            <ItemTemplate>

                                <asp:ImageButton ID="img_edit" Visible='<%#  (Convert.ToInt32(Eval("thor_date")) = Convert.ToInt32(Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date))) Or (Convert.ToInt32(Eval("thor_date")) = Convert.ToInt32(Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date.AddDays(-1))) And CInt(DateTime.Now.ToString("HHmm")) <= 1700)    %>' runat="server" CommandArgument='<%# Eval("thor_ID") %>' OnClick="edit_thor" ImageUrl="~/Images/edit_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="ลบ" Visible="False">
                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="thor_ID" Value='<%# Bind("thor_ID")%>' />

                                <asp:ImageButton ID="img_del" Visible='<%#  Convert.ToInt32(Eval("thor_date")) = Convert.ToInt32(Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date)) %>' runat="server" ImageUrl="~/Images/delete_button.gif" />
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
                <td colspan="2"></td>
            <td align="right"></td>
        </tr>

        <tr style="height: 30px">
            <td colspan="3"></td>
        </tr>

    </table>


    <script type="text/javascript">



        $(function () {
            $("[id*=img_del]").bind("click", function () {
                var id = $(this).closest('tr').find('[id*=thor_ID]').val();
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
                            url: 'ManageTHOR.aspx/deletethor',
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
                                            title: 'ต้องเป็นข้อมูลวันที่ปัจจุบันเท่านั้นจึงจะสามารถลบข้อมูลได้',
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

