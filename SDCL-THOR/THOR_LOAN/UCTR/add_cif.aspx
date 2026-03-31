<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="add_cif.aspx.vb" Inherits="MasterPage_Default" %>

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








    </script>
    <script type="text/javascript" src="../sweet_alert/sweetalert.min.js"></script>
    <script type="text/javascript">
        function passvaluetoinput(txt, idofinput) {
            $(document).ready(function () {
                var nn = document.getElementById(idofinput);
                nn.value = txt;
            });
        }

        function IsNumberWithfiveDecimal(txt, evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57) || (charCode == 46 || charCode == 8)) {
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
    <link rel="stylesheet" href="../Controls/Datepicker/themes/forest.css" />
    <style type="text/css">
        .auto-style1 {
            height: 27px;
        }

        .ErrorControl {
            border-color: Red;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <div id="dmsg" runat="server" class="alert alert-success" visible="false">
        <asp:Label ID="lblerror" runat="server" Text="Success!" Font-Bold="True"></asp:Label>
    </div>
    <table class="bg-light" border="0" width="100%">
        <tr style="height: 30px">
            <td colspan="6" class="bgTableHead">
                <h5>จัดการข้อมูลลูกค้า (CIF)</h5>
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
            <td colspan="3" align="left">&nbsp;
                &nbsp;
            </td>
            <td class="auto-style4">&nbsp;
                <asp:HiddenField ID="hdstatus_btnsave" runat="server" />
                <asp:HiddenField ID="hdcif" runat="server" />
                <asp:HiddenField ID="hdrow_cif_edit" runat="server" />
                <asp:HiddenField ID="beforeUpdate" runat="server" />
                <asp:HiddenField ID="old_cif" runat="server" />
                <asp:HiddenField ID="hd_ddl_change" runat="server" />
            </td>
            <td class="auto-style5">&nbsp;
            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">เลขที่ CIF<font color="red">*</font> :  
            </td>
            <td colspan="2">&nbsp;<asp:TextBox ID="txt_cif" runat="server" onkeypress="return IsNumberWithfiveDecimal(this,event);" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" MaxLength="12" AutoComplete="off"></asp:TextBox>
                <%--<asp:RequiredFieldValidator ID="validate_cif" ControlToValidate="txt_cif" runat="server" />--%>


            </td>
            <td align="left">&nbsp;
            </td>
        </tr>


        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">
                <%--EmptyDataText="ไม่พบข้อมูลรายละเอียดการชำระเงินต้น"--%>ประเภทลูกค้า<font color="red">*</font> : 
            </td>
            <td colspan="2">&nbsp;<asp:DropDownList Width="37%" ID="ddl_type_cust" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                <asp:ListItem Value="0">บุคคลธรรมดา</asp:ListItem>
                <asp:ListItem Value="1">นิติบุคคล</asp:ListItem>

            </asp:DropDownList>



            </td>
            <td align="left">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">
                <%--EmptyDataText="ไม่พบข้อมูลรายละเอียดการชำระเงินต้น"--%>คำนำหน้าชื่อ<font color="red">*</font> : 
            </td>
            <td colspan="2">&nbsp;<asp:TextBox ID="txt_title_name" runat="server" ClientIDMode="Static" AutoComplete="off" class="form-control" AutoPostBack="false" Width="238px" MaxLength="20"></asp:TextBox>


            </td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">
                <%--EmptyDataText="ไม่พบข้อมูลรายละเอียดการชำระเงินต้น"--%>
                ชื่อ<font color="red">*</font> : 
            </td>
            <td colspan="2">&nbsp;<asp:TextBox ID="txt_fname" runat="server" ClientIDMode="Static" class="form-control" AutoComplete="off" AutoPostBack="false" Width="238px" MaxLength="128"></asp:TextBox>


            </td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">
                <%--EmptyDataText="ไม่พบข้อมูลรายละเอียดการชำระเงินต้น"--%>
                นามสกุล<font color="red">*</font> : 
            </td>
            <td colspan="2">&nbsp;<asp:TextBox ID="txt_lname" runat="server" ClientIDMode="Static" class="form-control" AutoComplete="off" AutoPostBack="false" Width="238px" MaxLength="128"></asp:TextBox>



            </td>
            <td align="left">&nbsp;
            </td>
        </tr>


        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">ชื่อนิติบุคคล<font color="red">*</font> : 
            </td>
            <td colspan="2">&nbsp;<asp:TextBox ID="txt_coname" runat="server" ClientIDMode="Static" class="form-control" AutoComplete="off" AutoPostBack="false" Width="238px" MaxLength="256"></asp:TextBox>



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
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right"></td>
            <td colspan="2">

                <asp:Button ID="btnadd" runat="server"
                    Text="บันทึก" Width="100px" Height="40" class="btn btn-outline-success border-dark" Visible="true" />&nbsp;<asp:Button ID="btnCancel" runat="server"
                        Text="ยกเลิก" Width="100px" Height="40" class="btn btn-outline-secondary border-dark" Visible="true" CausesValidation="False" />

                <asp:Button ID="btn_back" runat="server"
                    Text="กลับ" Width="100px" Height="40" class="btn btn-outline-secondary border-dark" Visible="true" CausesValidation="False" />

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
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right"></td>
            <td colspan="2"></td>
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
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right"></td>
            <td colspan="2"></td>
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
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right"></td>
            <td colspan="2"></td>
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
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right"></td>
            <td colspan="2"></td>
            <td align="left">&nbsp;
            </td>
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

