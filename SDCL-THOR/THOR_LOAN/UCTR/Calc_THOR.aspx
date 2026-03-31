<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="Calc_THOR.aspx.vb" Inherits="MasterPage_Default" %>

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

            $("#txt_settlement_date").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });
            $("#txt_last_date").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });

            $("#txt_startCalc_date").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });

            $("#txt_endCalc_date").datepicker({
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


        function IsNumberWithfiveDecimal1(txt, evt) {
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
                    if ((len + 1) - index > 3) {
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
        .auto-style2 {
            width: 24%
        }

        .auto-style6 {
            height: 38px;
        }

        .auto-style7 {
            width: 26%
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
                <h5>สอบถามดอกเบี้ยที่ลูกค้าต้องชำระ ณ งวดปัจจุบัน</h5>
            </td>
        </tr>
        <tr>
            <td width="15%">&nbsp;
            </td>
            <td width="5%">&nbsp;
            </td>
            <td class="auto-style7">&nbsp;&nbsp;       
            </td>
            <td width="40%">&nbsp;
                <asp:HiddenField ID="calc_startdate" runat="server" />
                <asp:HiddenField ID="calc_backword_date_start" runat="server" />
                <asp:HiddenField ID="calc_end_date" runat="server" />
                <asp:HiddenField ID="calc_end_date_business" runat="server" />
                <asp:HiddenField ID="calc_backword_date_end" runat="server" />
                <asp:HiddenField ID="calc_end_date_shift" runat="server" />
                <asp:HiddenField ID="calc_backword_date_end_shift" runat="server" />
                <asp:HiddenField ID="calc_backward_firstdate" runat="server" />
                <asp:HiddenField ID="calc_business_firstdate" runat="server" />
            </td>
            <td>&nbsp;
            </td>
            <td width="20%">&nbsp;
            </td>
        </tr>

        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger1">
                        ค้นหาข้อมูลบัญชีสินเชื่อเพื่อเลือกใช้ในการคำนวณ</button>
                    &nbsp; 
                </div>
            </td>
            <td class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">ระบุเลขที่บัญชีสินเชื่อ<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:TextBox ID="txt_search" runat="server" ondrop="return false;" onpaste="return false;" autocomplete="off" onkeypress="return IsNumberWithfiveDecimal(this,event);" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" MaxLength="12"></asp:TextBox>
                <asp:ImageButton ID="img_search" runat="server" ImageUrl="~/Images/search.png" Style="width: 32px" />

            </td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style6">&nbsp;
            </td>
            <td colspan="2" class="auto-style6"></td>
            <td colspan="2" class="auto-style6">&nbsp;</td>
            <td class="auto-style6">&nbsp;

            </td>
        </tr>




        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger1">
                        ข้อมูลที่ใช้ในการคำนวณ</button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">เลขที่ CIF :  
            </td>
            <td colspan="2">

                <asp:TextBox ID="txt_cif" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">เลขที่บัญชีสินเชื่อ :  
            </td>
            <td colspan="2">

                <asp:TextBox ID="txt_acc_no" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">ชื่อบัญชีลูกค้า :  
            </td>
            <td colspan="2">

                <asp:TextBox ID="txt_acc_name" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">วันที่เริ่มต้นสัญญา :</td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_start_prom_date" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="True" Width="238px" MaxLength="100" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">วันที่สิ้นสุดสัญญา :</td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_end_prom_date" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="True" Width="238px" MaxLength="100" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">วันที่เริ่มต้นคำนวณ :</td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_start_date" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">ประเภทสินเชื่อ<font color="red">&nbsp;&nbsp; </font></td>
            <td>&nbsp;</td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">Type :</td>
            <td colspan="2">

                <asp:DropDownList Width="50%" ID="ddl_type_loan" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">Sub Type :</td>
            <td colspan="2">

                <asp:DropDownList Width="50%" ID="ddl_subtype_loan" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">Market Code :</td>
            <td colspan="2">

                <asp:DropDownList Width="50%" ID="ddl_market_code" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">วงเงินที่ขอกู้ทั้งหมด :</td>
            <td colspan="2">

                <asp:TextBox ID="txt_money" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">วิธีที่ใช้ในการคำนวณ : </td>
            <td colspan="2">

                <asp:DropDownList Width="50%" ID="ddl_way_cal" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">จำนวนในการ Shift : </td>
            <td colspan="2">

                <asp:TextBox ID="txt_shift" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">วิธีการปรับวันหยุด : </td>
            <td colspan="2">

                <asp:DropDownList Width="50%" ID="ddl_way_holiday" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">ส่วนต่างอัตราดอกเบี้ยที่คิดกับลูกค้า (Spread) : </td>
            <td colspan="2">

                <asp:TextBox ID="txt_spread" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">รอบการจ่ายดอกเบี้ย : </td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_rorb_interest" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



                <asp:DropDownList Width="17%" ID="ddl_rorb_interest" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
                    <asp:ListItem Value="M">เดือน</asp:ListItem>
                    <asp:ListItem Value="D">วัน</asp:ListItem>

                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style4">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style4">จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่&nbsp;: </td>
            <td colspan="2" class="auto-style4">



                <asp:DropDownList Width="29%" ID="ddl_pay_day" Enabled="false" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                </asp:DropDownList>



                <asp:TextBox ID="txt_pay_date" runat="server" ClientIDMode="Static" AutoComplete="off" class="form-control" ReadOnly="true" AutoPostBack="false" Width="93px" MaxLength="3"></asp:TextBox>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">&nbsp;วันที่
                First Payment :</td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_first_payment" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">รอบการชำระเงินต้น : </td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_rorb_pay" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



                <asp:DropDownList Width="17%" ID="ddl_rorb_pay" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
                    <asp:ListItem Value="M">เดือน</asp:ListItem>
                    <asp:ListItem Value="D">วัน</asp:ListItem>

                </asp:DropDownList>



                <br />
                <asp:CheckBox ID="chk_PayPrinLastPeriod" runat="server" AutoPostBack="True" Enabled="false" Text="" />
                ชำระคืนต้นเงินกู้ทั้งจำนวนเมื่อครบกำหนดอายุเงินกู้</td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">ส่งอัตราดอกเบี้ย THOR ให้ CBS : </td>
            <td colspan="2" class="auto-style3">

                <asp:DropDownList Width="17%" ID="ddl_sent_cbs" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
                    <asp:ListItem Value="0">ไม่ส่ง</asp:ListItem>
                    <asp:ListItem Value="1">ส่ง</asp:ListItem>
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">สถานะบัญชี : </td>
            <td colspan="2" class="auto-style3">

                <asp:DropDownList Width="33%" ID="ddl_acc_status" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
                    <asp:ListItem Value="A">ยังไม่ปิดบัญชี</asp:ListItem>

                    <asp:ListItem Value="C">ปิดบัญชี</asp:ListItem>

                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">วันที่ปิดบัญชี : </td>
            <td colspan="2">

                <asp:TextBox ID="txt_close_date" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>


        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td align="left"></td>
        </tr>

        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger1">
                        ข้อมูลรายละเอียดการเบิกเงินต้น</button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>


        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">&nbsp;</td>
            <td colspan="2" align="right">

                <asp:Label ID="lblrow_withdraw" runat="server"></asp:Label>
            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td></td>
            <td colspan="4">


                <asp:GridView ID="dgv_berk" PageSize="5" AllowPaging="True" runat="server" EmptyDataText="ไม่พบข้อมูลรายละเอียดการเบิกเงินต้น" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                    <AlternatingRowStyle CssClass="alt" />

                    <Columns>


                        <asp:TemplateField HeaderText="ลำดับที่">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>.
                           
                                <asp:HiddenField runat="server" ID="WithdrawNo" Value='<%# Bind("WithdrawNo") %>' />
                                <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Wrap="false" />
                        </asp:TemplateField>

                        <asp:BoundField DataField="WithdrawDate" HeaderText="วันที่เบิกเงินต้น">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="WithdrawAMT" HeaderText="จำนวนเงินที่เบิก" DataFormatString="{0:n2}">
                            <ItemStyle HorizontalAlign="Right" Wrap="False" />
                        </asp:BoundField>
                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />
                    <RowStyle ForeColor="#000066" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />

                </asp:GridView>

                <td class="auto-style2">&nbsp;
                </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td align="left"></td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger1">
                        ข้อมูลรายละเอียดการชำระเงินต้น</button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">&nbsp;</td>
            <td colspan="2" align="right">

                <asp:Label ID="lblrow_prinpay" runat="server"></asp:Label>
            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>
        <tr>
            <td></td>
            <td colspan="4">

                <asp:GridView ID="dgv_prinpay" PageSize="5" AllowPaging="True" runat="server" EmptyDataText="ไม่พบข้อมูลรายละเอียดการชำระเงินต้น" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
                    <AlternatingRowStyle CssClass="alt" />

                    <Columns>


                        <asp:TemplateField HeaderText="ลำดับที่">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>.
                                <asp:HiddenField runat="server" ID="PayNo" Value='<%# Bind("PayNo") %>' />

                                <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Wrap="false" />
                        </asp:TemplateField>

                        <asp:BoundField DataField="PayNo" HeaderText="งวดที่ชำระเงินต้น">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="PayContractDate" HeaderText="วันที่ชำระเงินต้น">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="PercentPayment" HeaderText="เปอร์เซ็นต์ที่ชำระเงินต้น" DataFormatString="{0:n2}">
                            <ItemStyle HorizontalAlign="Right" Wrap="False" />
                        </asp:BoundField>
                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Center" />
                    <RowStyle ForeColor="#000066" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />

                </asp:GridView>

                <td class="auto-style2">&nbsp;
                </td>
        </tr>
        <tr>
            <td align="left" class="auto-style6">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style6"></td>
            <td colspan="2" class="auto-style6"></td>
            <td align="left" class="auto-style6"></td>
        </tr>

        <tr >
            <td align="left" class="auto-style6">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style6">วันที่เริ่มคำนวณ<font color="red">*</font> : </td>
            <td colspan="2" class="auto-style6">

                <%--<asp:TextBox ID="txt_startCalc_date" runat="server" ClientIDMode="Static" onkeypress="return IsNumberWithfiveDecimal1(this,event);" autocomplete="off" ondrop="return false;" onpaste="return false;" class="form-control" AutoPostBack="True" Width="238px" MaxLength="18"></asp:TextBox>--%>
                <asp:TextBox ID="txt_startCalc_date" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="True" Width="238px" MaxLength="100"></asp:TextBox>






            </td>
            <td align="left" class="auto-style6"></td>
        </tr>
        <tr >
            <td align="left" class="auto-style6">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style6">วันที่สิ้นสุดการคำนวณ<font color="red">*</font> : </td>
            <td colspan="2" class="auto-style6">

                <%--<asp:TextBox ID="txt_startCalc_date" runat="server" ClientIDMode="Static" onkeypress="return IsNumberWithfiveDecimal1(this,event);" autocomplete="off" ondrop="return false;" onpaste="return false;" class="form-control" AutoPostBack="True" Width="238px" MaxLength="18"></asp:TextBox>--%>
                <asp:TextBox ID="txt_endCalc_date" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="True" Width="238px" MaxLength="100"></asp:TextBox>






            </td>
            <td align="left" class="auto-style6"></td>
        </tr>

        <tr>
            <td align="left" class="auto-style6">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style6">ยอดเงินต้นคงเหลือ ณ วันสิ้นงวดล่าสุด<font color="red">*</font> : </td>
            <td colspan="2" class="auto-style6">

                <asp:TextBox ID="txt_last_bal" runat="server" ClientIDMode="Static" onkeypress="return IsNumberWithfiveDecimal1(this,event);" autocomplete="off" ondrop="return false;" onpaste="return false;" class="form-control" AutoPostBack="True" Width="238px" MaxLength="18"></asp:TextBox>






            </td>
            <td align="left" class="auto-style6"></td>
        </tr>
        <tr style="display: none">
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">ดอกเบี้ยค้างรับสะสม ณ วันสิ้นงวดล่าสุด<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:TextBox ID="txt_last_int" value="0" runat="server" ClientIDMode="Static" onkeypress="return IsNumberWithfiveDecimal1(this,event);" autocomplete="off" ondrop="return false;" onpaste="return false;" class="form-control" AutoPostBack="True" Width="238px" MaxLength="18"></asp:TextBox>





            </td>
            <td align="left"></td>
        </tr>


        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">
            <td colspan="2">&nbsp;</td>
            <td align="left">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2">
            <td colspan="2">&nbsp;&nbsp;<asp:Button ID="btncalc" runat="server"
                Text="คำนวณ" Width="122px" Height="40px" class="btn btn-outline-success border-dark" />


                &nbsp;
                <asp:Button ID="btnCancel" runat="server"
                    Text="ยกเลิก" Width="100px" Height="40" class="btn btn-outline-secondary border-dark" />



            </td>
            <td align="right">&nbsp;
            </td>
        </tr>

        <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
        <tr>
            <td colspan="6" class="auto-style2">&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="4" align="left">&nbsp;</td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%>
    </table>





</asp:Content>

