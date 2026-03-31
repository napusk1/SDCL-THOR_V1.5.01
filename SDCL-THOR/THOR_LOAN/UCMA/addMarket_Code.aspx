<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="addMarket_Code.aspx.vb" Inherits="MasterPage_Default" %>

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

    <script type="text/javascript">
        function passvaluetoinput(txt, idofinput) {
            $(document).ready(function () {
                var nn = document.getElementById(idofinput);
                nn.value = txt;
            });
        }
    </script>
    <script type="text/javascript" src="../sweet_alert/sweetalert.min.js"></script>
    <link rel="stylesheet" href="../Controls/Datepicker/themes/forest.css" />
    <style type="text/css">
        .auto-style1 {
            height: 27px;
        }

        .auto-style2 {
            width: 20%;
        }

        .ErrorControl {
            border-color: Red;
        }

        .auto-style3 {
            height: 30px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="dmsg" runat="server" class="alert alert-success" visible="false">
        <asp:Label ID="lblError" runat="server" Text="Success!" Font-Bold="True"></asp:Label>
    </div>
    <table class="bg-light" border="0" width="100%">
        <tr>
            <td colspan="6" class="auto-style3">
                <h5>
                    <asp:Label ID="Label1" runat="server" Text="จัดการข้อมูลประเภทสินเชื่อ (Market Code)"></asp:Label>
                </h5>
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
                <asp:Button ID="btnDel" runat="server"
                    Text="ลบ" Width="100px" Height="40"
                    OnClientClick="return confirm('คุณต้องการลบข้อมูลนี้ใช่หรือไม่');" class="btn btn-outline-danger border-dark" Visible="False" />&nbsp;
            </td>
            <td>&nbsp;
                <asp:HiddenField ID="hdstatus_btnsave" runat="server" />
                <asp:HiddenField ID="hdrow_id" runat="server" />
                <asp:HiddenField ID="hdmarket_edit" runat="server" />
                <asp:HiddenField ID="hdddl_type" runat="server" />
                <asp:HiddenField ID="hdddl_subtype" runat="server" />
                <asp:HiddenField ID="beforeUpdate" runat="server" />
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style1">&nbsp;
            </td>
            <td colspan="2" class="auto-style1" align="right">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Type<font color="red">*</font> : </td>
            <td colspan="2" class="auto-style1">

                <asp:DropDownList Width="52%" ID="ddl_type" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style1">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style1">&nbsp;
            </td>
            <td colspan="2" class="auto-style1" align="right">Sub Type<font color="red">*</font> : </td>
            <td colspan="2" class="auto-style1">

                <asp:DropDownList Width="52%" ID="ddl_sub_type" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style1">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">Market Code<font color="red">*</font> : </td>
            <td colspan="2">
                <asp:TextBox ID="txt_market" onkeypress="return IsNumberWithfiveDecimal(this,event);" class="form-control" ondrop="return false;" onpaste="return false;" runat="server" Width="237px" AutoComplete="off" MaxLength="4"></asp:TextBox>
                <%--                <asp:RequiredFieldValidator ID="validate_mk" ControlToValidate="txt_market" runat="server" />--%>

            </td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">คำอธิบาย<font color="red">*</font> : </td>
            <td colspan="2">
                <asp:TextBox ID="txt_desc" class="form-control" ondrop="return false;" onpaste="return false;" runat="server" Width="237px" AutoComplete="off" MaxLength="200"></asp:TextBox>
                <%--                <asp:RequiredFieldValidator ID="validate_desc" ControlToValidate="txt_desc" runat="server" />--%>

            </td>
            <td align="left">&nbsp;
            </td>
        </tr>


        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">&nbsp;</td>
            <td colspan="2">
                <asp:Button ID="btnadd" runat="server"
                    Text="บันทึก" Width="100px" Height="40" class="btn btn-outline-success border-dark" />&nbsp;<asp:Button ID="btnCancel" runat="server"
                        Text="ยกเลิก" Width="100px" Height="40" class="btn btn-outline-secondary border-dark" CausesValidation="False" />
                <asp:Button ID="btn_back" runat="server"
                    Text="กลับ" Width="100px" Height="40" class="btn btn-outline-secondary border-dark" CausesValidation="False" />
            </td>
            <td align="left">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td align="left">&nbsp;
            </td>
        </tr>

        <tr>
            <td colspan="6">&nbsp;</td>
        </tr>

        <tr style="height: 30px">
            <td colspan="3"></td>
        </tr>
        <tr style="height: 30px">
            <td colspan="3"></td>
        </tr>
        <tr style="height: 30px">
            <td colspan="3"></td>
        </tr>
        <tr style="height: 30px">
            <td colspan="3"></td>
        </tr>
        <tr style="height: 30px">
            <td colspan="3"></td>
        </tr>
        <tr style="height: 30px">
            <td colspan="3"></td>
        </tr>
        <tr style="height: 30px">
            <td colspan="3"></td>
        </tr>
        <tr style="height: 30px">
            <td colspan="3"></td>
        </tr>
        <tr style="height: 30px">
            <td colspan="3"></td>
        </tr>
        <tr style="height: 30px">
            <td colspan="3"></td>
        </tr>
        </tr>
    </table>


    <script type="text/javascript">
        function WebForm_OnSubmit() {
            if (typeof (ValidatorOnSubmit) == "function" && ValidatorOnSubmit() == false) {
                for (var i in Page_Validators) {
                    try {
                        var control = document.getElementById(Page_Validators[i].controltovalidate);
                        if (!Page_Validators[i].isvalid) {
                            control.className = "ErrorControl";
                        } else {
                            control.className = "";
                        }
                    } catch (e) { }
                }
                return false;
            }
            return true;
        }
    </script>




</asp:Content>

