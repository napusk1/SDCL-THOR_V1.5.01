<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="add_pay_money.aspx.vb" Inherits="MasterPage_Default" %>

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

            $("#txt_date_pay").datepicker({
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
            if (charCode > 31 && (charCode < 48 || charCode > 57) || (charCode == 46 || charCode == 8)) {
                return false;
            } else {
                var len = txt.value.length;
                var index = txt.value.indexOf('.');
                if (index > 0 && charCode == 46) {
                    return false;
                }
                if (index > 0) {
                    if ((len + 1) - index > 1) {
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

        function addCommas(x) {
            var rgx = /(\d+)(\d{3})/;
            while (rgx.test(x)) {
                x = x.replace(rgx, '$1' + ',' + '$2');
            }
            return x;
        }
        function chkNum(ele) {

            ele.value = ele.value.replaceAll(',', '');
            //if (ele.value > 500000) {
            //    ele.value = 500000;
            //}
            if (!ele.value) {
                ele.value = 0;
            }
            var num = parseFloat(ele.value);
            ele.value = addCommas(num.toFixed(2));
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
            width: 19%;
        }

        .auto-style3 {
            height: 38px;
        }

        .auto-style4 {
            width: 19%;
            height: 38px;
        }

        .auto-style7 {
            height: 80px;
            width: 19%;
        }

        .auto-style8 {
            height: 78px;
        }

        .auto-style9 {
            width: 19%;
            height: 78px;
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
                <h5>จัดการข้อมูลการชำระเงินต้น</h5>
            </td>
        </tr>
        <tr>
            <td width="15%" style="height: 80px; text-align: center" bgcolor="#D6DBDF">&nbsp;
                
            </td>
            <td width="5%" style="height: 80px; text-align: center" bgcolor="#D6DBDF">&nbsp;
            </td>
            <td class="auto-style1" style="height: 80px; text-align: center" bgcolor="#D6DBDF">&nbsp;&nbsp;       
            </td>
            <td style="height: 80px; text-align: center" bgcolor="#D6DBDF"></td>
            <td style="text-align: center" bgcolor="#D6DBDF" class="auto-style7">&nbsp;
            </td>
            <td style="height: 80px; text-align: center" bgcolor="#D6DBDF">&nbsp;
                <asp:Button ID="Button4" runat="server"
                    Text="บันทึก" Height="40" class="btn btn-outline-success border-dark" Visible="False" />
                <asp:Button ID="btn_back" runat="server"
                    Text=" กลับ " Width="100px" Height="40" class="btn btn-outline-secondary border-dark" />
            </td>
        </tr>
        <tr>
            <td colspan="3" align="left">&nbsp;
                &nbsp;
            </td>
            <td>&nbsp;
                <asp:HiddenField ID="hdstatus_btnsave" runat="server" />
                <asp:HiddenField ID="hdrow_id" runat="server" />
                <asp:HiddenField ID="hdrow_no" runat="server" />
                <asp:HiddenField ID="hd_date_pay" runat="server" />
                <asp:HiddenField ID="hd_percent_pay" runat="server" />
                <asp:HiddenField ID="beforeupdate" runat="server" />
                <asp:HiddenField ID="hdrow_index_dgv" runat="server" />
                <asp:HiddenField ID="hdrow_acc" runat="server" />
                <asp:HiddenField ID="hdrow_cif" runat="server" />
            </td>
            <td class="auto-style2">&nbsp;
            </td>
            <td>&nbsp;
                &nbsp;</td>
        </tr>

        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left">
                <div class="shadow p-3 mb-5 bg-white rounded">
                    <button type="button" class="btn btn-danger1">
                        ข้อมูลบัญชีสินเชื่อ</button>
                    &nbsp; 
                </div>
            </td>
            <td>&nbsp;
                &nbsp;</td>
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
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">Type :</td>
            <td colspan="2">

                <asp:DropDownList Width="72%" ID="ddl_type_loan" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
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

                <asp:DropDownList Width="72%" ID="ddl_subtype_loan" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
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

                <asp:DropDownList Width="72%" ID="ddl_market_code" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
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

                <asp:DropDownList Width="70%" ID="ddl_way_cal" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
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

                <asp:DropDownList Width="41%" ID="ddl_way_holiday" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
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
            <td colspan="2" align="right" class="auto-style3">&nbsp;วันที่ชำระดอกเบี้ยงวดถัดไปตามสัญญา :</td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_first_payint" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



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



            <asp:CheckBox ID="chk_PayPrinLastPeriod" runat="server" Text="" AutoPostBack="True" Enabled="false"/> ชำระคืนต้นเงินกู้ทั้งจำนวนเมื่อครบกำหนดอายุเงินกู้</td>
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

                <asp:TextBox ID="TextBox12" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" ReadOnly="True"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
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
            <td class="auto-style2">&nbsp;
            </td>
        </tr>




        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">งวดที่ชำระเงินต้น<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:TextBox ID="txt_pay_no" runat="server" AutoComplete="off" onkeypress="return IsNumberWithfiveDecimal(this,event);" ondrop="return false;" onpaste="return false;" ClientIDMode="Static" class="form-control" AutoPostBack="false" MaxLength="5" Width="238px"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>


        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">วันที่ชำระเงินต้น<font color="red">*</font> : </td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_date_pay" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="true" Width="238px"></asp:TextBox>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">เงินต้นที่ต้องชำระ<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:TextBox ID="txt_percent_pay" runat="server" onkeypress="return IsNumberWithfiveDecimal1(this,event);" MaxLength="16" ondrop="return false;" onpaste="return false;" autocomplete="off" ClientIDMode="Static" class="form-control" AutoPostBack="true" Width="238px"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">
            &nbsp;<td colspan="2">




                <asp:Button ID="btnadd" runat="server"
                    Text="บันทึก" Width="100px" Height="40" class="btn btn-outline-success border-dark" />&nbsp;<asp:Button ID="btncancel" runat="server"
                        Text="ยกเลิก" Height="40" Width="100px" class="btn btn-outline-secondary border-dark" />
            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td class="auto-style8">&nbsp;
            </td>
            <td colspan="4" align="left" class="auto-style8">
                <div class="shadow p-3 mb-5 bg-white rounded">




                    <asp:Button ID="btn_save_pay_mn_all" runat="server"
                        Text="บันทึกเงินต้นทั้งหมดในตาราง" Width="323px" Height="40px" class="btn btn-outline-success border-dark" />
                    <br />
                    <asp:Label ID="lbl_prin_money" runat="server" Font-Bold="True" ForeColor="#FF3300"></asp:Label>
                </div>
            </td>
            <td class="auto-style9">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">&nbsp;</td>
            <td colspan="2" align="right">



                <asp:Label ID="lblrow" runat="server"></asp:Label>
            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr style="height: 30px">
            <td></td>
            <td colspan="4">

                <%--                            <asp:Label ID="lbl_no"  text ='<%# Bind("row_num")%>' runat="server"></asp:Label>--%><%-- <asp:BoundField DataField="PayNo" HeaderText="งวดที่ชำระเงินต้น" >
                         <ItemStyle HorizontalAlign="Center" />
                         </asp:BoundField>--%>
                <asp:GridView ID="dgv_prinpay" runat="server" EmptyDataText="ไม่พบข้อมูลรายละเอียดการชำระเงินต้น" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" CssClass="Grid" HeaderStyle-HorizontalAlign="Center" PagerStyle-CssClass="pgr" RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" Width="80%" align="center">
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

                        <%-- <asp:BoundField DataField="PayNo" HeaderText="งวดที่ชำระเงินต้น" >
                         <ItemStyle HorizontalAlign="Center" />
                         </asp:BoundField>--%>

                        <asp:TemplateField HeaderText="งวดที่ชำระเงินต้น" ItemStyle-Width="150">
                            <ItemStyle HorizontalAlign="center" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_pay_no" runat="server" Text='<%# Eval("PayNo1") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="PayContractDate" HeaderText="วันที่ชำระเงินต้น">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <%--<asp:BoundField DataField="PercentPayment" HeaderText="เงินต้นที่ต้องชำระ" DataFormatString="{0:n2}">
                        <ItemStyle HorizontalAlign="Right" Wrap="False" />
                        </asp:BoundField>--%>
                        <asp:TemplateField HeaderText="เงินต้นที่ต้องชำระ" ItemStyle-Width="150">
                            <ItemTemplate>
                                <asp:TextBox ID="txtPercentPayment" onchange="return chkNum(this)" runat="server" Text='<%# Eval("PercentPayment1") %>' onkeypress="return IsNumberWithfiveDecimal1(this,event);" MaxLength="16" ondrop="return false;" onpaste="return false;" autocomplete="off" ClientIDMode="Static" class="form-control" AutoPostBack="true" Width="238px" />
                            </ItemTemplate>

                            <ItemStyle Width="150px"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="เงินต้นคงที่">
                            <ItemTemplate>
                                <asp:CheckBox ID="chk_fix_money" runat="server" Visible='<%# Eval("PayNo1") = "1" %>' />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="แก้ไข" Visible="true">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_edit1" runat="server" OnClick="edit_prin_pay" Visible='<%#  Eval("PayContractDate1") >= Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date) %>' CommandArgument='<%# Eval("PayNo") %>' ImageUrl="~/Images/edit_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="ลบ">
                            <ItemTemplate>
                                <asp:ImageButton ID="img_del1" runat="server" Visible='<%#  Eval("PayContractDate1") >= Utility.clscheckDatetime.ConvertDateDBTh(Date.Now.Date) %>' ImageUrl="~/Images/delete_button.gif" />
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

                <td class="auto-style2">&nbsp;
                </td>
        </tr>


        <tr>
            <td>&nbsp;
            </td>
            <td colspan="4" align="left"></td>
            <td class="auto-style2">&nbsp;
            </td>
        </tr>


    </table>




    <script type="text/javascript">

        $(function () {
            $("[id*=img_del1]").bind("click", function () {
                var id = $(this).closest('tr').find('[id*=PayNo]').val();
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
                            url: 'add_pay_money.aspx/deletepay',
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
                                            title: 'ไม่สามารถลบรายการนี้ได้',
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

