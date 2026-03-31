<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="ListLogFile.aspx.vb" Inherits="MasterPage_Default" %>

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

            $("#txtdate_start").datepicker({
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

        .auto-style2 {
            width: 16%;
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
                <h5>ListFile</h5>
            </td>
        </tr>
        <tr>
            <td width="15%">&nbsp;
            </td>
            <td width="5%">&nbsp;
            </td>
            <td class="auto-style2">&nbsp;&nbsp;       
            </td>
            <td width="40%">&nbsp;
            </td>
            <td width="10%">&nbsp;
            </td>
            <td width="20%">&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="3" align="left">&nbsp;
                &nbsp;
            </td>
            <td>&nbsp;
                <asp:HiddenField ID="hdstatus_btnsave" runat="server" />
                <asp:HiddenField ID="hdthor_id" runat="server" />
                <asp:HiddenField ID="hddate_thor_edit" runat="server" />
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
            <td class="auto-style2">&nbsp;&nbsp;       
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
                        เลือก Path ที่ต้องการ Download ไฟล์ <span class="badge badge-light">1</span>
                    </button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style1">&nbsp;
            </td>
            <td colspan="2" class="auto-style1">
                <span class="badge badge-secondary w-100 text-left">Path</span></td>
            <td colspan="2" class="auto-style1">

                <asp:DropDownList Width="40%" ID="ddl_path" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                    <asp:ListItem Value="0">Error</asp:ListItem>
                    <asp:ListItem Value="1">Trace</asp:ListItem>



                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style1">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">&nbsp;</td>
            <td colspan="2">

                <asp:DropDownList Width="40%" ID="ddl_sub_path" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                    <asp:ListItem Value="0">Calc_Rate_CBS</asp:ListItem>
                    <asp:ListItem Value="1">Holiday</asp:ListItem>

                    <asp:ListItem Value="2">mng_THOR_CompRateInfo</asp:ListItem>
                    <asp:ListItem Value="3">PaymentDate</asp:ListItem>

                </asp:DropDownList>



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
                        วันที่ที่ต้องการ Download File <span class="badge badge-light">2</span>
                    </button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style1">&nbsp;
            </td>
            <td colspan="2" class="auto-style1">
                <span class="badge badge-secondary w-100 text-left">ระบุวันที่ที่ต้องการ Download File<font color="red">*</font></span></td>
            <td colspan="2" class="auto-style1">

                <asp:TextBox ID="txtdate_start" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px"></asp:TextBox>



            </td>
            <td align="right" class="auto-style1">&nbsp;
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
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
            <td colspan="2">

                <asp:Button ID="btnsearch" runat="server"
                    Text="ค้นหา" Width="100px" Height="40" class="btn btn-outline-success border-dark" />

                &nbsp;
                
                             
                
            </td>
            <td align="right">&nbsp;
                <asp:Label ID="lblrow" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <tr style="height: 30px">
        <td colspan="3">

            <asp:GridView ID="GridView1" runat="server" EmptyDataText="ไม่พบไฟล์" AutoGenerateColumns="False" BackColor="White"
                BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                Width="100%" AllowPaging="True" PageSize="15"
                HeaderStyle-HorizontalAlign="Center" CssClass="Grid"
                PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row">
                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                <Columns>
                    <asp:TemplateField HeaderText="ลำดับที่.">
                        <ItemTemplate>
                            <%# Container.DataItemIndex + 1 %>.
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="LastWriteTime" HeaderText="วันที่สร้างไฟล์">
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField DataField="FullName" HeaderText="FullPath">
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Name" HeaderText="ชื่อไฟล์">

                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <%--Visible='<%#GetVisible_show_detail(Eval("LastWriteTime").ToString())%>'--%>




                    <asp:TemplateField HeaderText="Download">
                        <ItemTemplate>
                            <asp:ImageButton ID="lnkDownload" runat="server"
                                ImageUrl="~/Images/download.png" CommandArgument='<%# Eval("Name") %>' OnClick="DownloadFile" />
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:TemplateField>



                </Columns>
                <FooterStyle BackColor="White" ForeColor="#000066" />
                <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White"
                    HorizontalAlign="Center" />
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

