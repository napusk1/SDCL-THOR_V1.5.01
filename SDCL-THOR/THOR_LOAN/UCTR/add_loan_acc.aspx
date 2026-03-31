<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="add_loan_acc.aspx.vb" Inherits="MasterPage_Default" %>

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

            $("#txt_start_prom_date").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });

            $("#txt_end_prom_date").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });

            $("#txt_close_date").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });
            $("#txt_first_payment").datepicker({
                yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
                dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
                monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
                monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
            });

            $("#txt_first_payint").datepicker({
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

        function IsNumberWithfiveDecimal2(txt, evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57) && !(charCode == 46 || charCode == 45 || charCode == 8 )) {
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

        .auto-style5 {
            color: #FF0000;
        }

        .auto-style6 {
            height: 80px;
            width: 19%;
        }

        .auto-style7 {
            height: 74px;
        }

        .auto-style8 {
            width: 19%;
            height: 74px;
        }

        .auto-style9 {
            height: 44px;
        }

        .auto-style10 {
            width: 19%;
            height: 44px;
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
                <h5>จัดการข้อมูลบัญชีลูกค้า</h5>
            </td>
        </tr>
        <tr style="height: 150px">
            <td width="15%" style="height: 80px; text-align: center" bgcolor="#D6DBDF">&nbsp;
                
            </td>
            <td width="5%" style="height: 80px; text-align: center" bgcolor="#D6DBDF">&nbsp;
            </td>
            <td class="auto-style1" style="height: 80px; text-align: center" bgcolor="#D6DBDF">&nbsp;&nbsp;       
            </td>
            <td style="height: 80px; text-align: center" bgcolor="#D6DBDF"></td>
            <td style="text-align: center" bgcolor="#D6DBDF" class="auto-style6">&nbsp;
            </td>
            <td style="height: 80px; text-align: center" bgcolor="#D6DBDF">&nbsp;
                <asp:Button ID="btnadd" runat="server"
                    Text="บันทึก" Height="40" class="btn btn-outline-success border-dark" />
                <asp:Button ID="btncancel" runat="server"
                    Text="ยกเลิก" Height="40" class="btn btn-outline-secondary border-dark" CausesValidation="False" />
                <asp:Button ID="btn_back" runat="server"
                    Text=" กลับ " Height="40" class="btn btn-outline-secondary border-dark" CausesValidation="False" />
                <br />
                <br />
                <asp:Button ID="btn_mng_prinpay" runat="server"
                    Text="เพิ่ม/แก้ไขข้อมูลการชำระเงินต้น" Height="40" class="btn btn-outline-success border-dark" />
            </td>
        </tr>
        <tr>
            <td colspan="3" align="left">&nbsp;
                &nbsp;
            </td>
            <td>&nbsp;
                <asp:HiddenField ID="hdbtn_status" runat="server" />
                <asp:HiddenField ID="hdrow_id" runat="server" />
                <asp:HiddenField ID="hd_cid_edit" runat="server" />
                <asp:HiddenField ID="beforeUpdate" runat="server" />
                <asp:HiddenField ID="hdstatus_btnsave" runat="server" />
                <asp:HiddenField ID="hdrow_id_cif" runat="server" />
                <asp:HiddenField ID="hd_EndContractDate" runat="server" />
                <asp:HiddenField ID="hd_chk_PayPrinLastPeriod" runat="server" />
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
            <td colspan="2" align="right">เลขที่ CIF&nbsp; :  
            </td>
            <td colspan="2">

                <asp:TextBox ID="txt_cif" runat="server" autocomplete="off" onkeypress="return IsNumberWithfiveDecimal(this,event);" ClientIDMode="Static" ReadOnly="true" class="form-control" AutoPostBack="false" Width="238px"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">เลขที่บัญชีสินเชื่อ<font color="red">*</font> :  
            </td>
            <td colspan="2">

                <asp:TextBox ID="txt_acc_no" runat="server" ondrop="return false;" onpaste="return false;" autocomplete="off" onkeypress="return IsNumberWithfiveDecimal(this,event);" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px" MaxLength="12"></asp:TextBox>
                <%--<asp:requiredfieldvalidator id="validate_shift" controltovalidate="txt_shift" runat="server" />--%>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">ชื่อบัญชีลูกค้า<font color="red">*</font> :  
            </td>
            <td colspan="2">

                <asp:TextBox ID="txt_acc_name" runat="server" ClientIDMode="Static" class="form-control" ondrop="return false;" onpaste="return false;" autocomplete="off" AutoPostBack="false" Width="238px" MaxLength="200"></asp:TextBox>
                <%--<asp:requiredfieldvalidator id="validate_spread" controltovalidate="txt_spread" runat="server" />--%>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>



        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">วันที่เริ่มต้นสัญญา<font color="red">*</font> :</td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_start_prom_date" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="True" Width="238px" MaxLength="100"></asp:TextBox>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>


        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">วันที่สิ้นสุดสัญญา<font color="red">*</font> :</td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_end_prom_date" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="True" Width="238px" MaxLength="100"></asp:TextBox>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">วันที่เริ่มต้นคำนวณ :</td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_start_date" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="True" Width="238px" MaxLength="100" ReadOnly="true"></asp:TextBox>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>







        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">ประเภทสินเชื่อ<font color="red">*&nbsp;&nbsp; </font></td>
            <td>&nbsp;</td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">Type<font color="red">*</font> :</td>
            <td colspan="2">

                <asp:DropDownList Width="72%" ID="ddl_type_loan" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">Sub Type<font color="red">*</font> :</td>
            <td colspan="2">

                <asp:DropDownList Width="72%" ID="ddl_subtype_loan" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">Market Code<font color="red">*</font> :</td>
            <td colspan="2">

                <asp:DropDownList Width="72%" ID="ddl_market_code" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">วงเงินที่ขอกู้ทั้งหมด<font color="red">*</font> :</td>
            <td colspan="2">

                <asp:TextBox ID="txt_money" runat="server" ClientIDMode="Static" onkeypress="return IsNumberWithfiveDecimal1(this,event);" autocomplete="off" ondrop="return false;" onpaste="return false;" class="form-control" AutoPostBack="True" Width="238px" MaxLength="18"></asp:TextBox>
                <%--<asp:requiredfieldvalidator id="validate_money" controltovalidate="txt_money" runat="server" />--%>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">วิธีคำนวณการเบิกเงินต้น<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:DropDownList Width="70%" ID="ddl_way_withdraw" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">วิธีที่ใช้ในการคำนวณ<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:DropDownList Width="70%" ID="ddl_way_cal" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">จำนวนในการ Shift<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:TextBox ID="txt_shift" runat="server" ClientIDMode="Static" class="form-control" onkeypress="return IsNumberWithfiveDecimal(this,event);" autocomplete="off" ondrop="return false;" onpaste="return false;" AutoPostBack="false" Width="238px" MaxLength="2"></asp:TextBox>
                <%--<asp:requiredfieldvalidator id="validate_shift" controltovalidate="txt_shift" runat="server" />--%>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">วิธีการปรับวันหยุด<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:DropDownList Width="41%" ID="ddl_way_holiday" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style7">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style7">ส่วนต่างอัตราดอกเบี้ยที่คิดกับลูกค้า (Spread)<font color="red">*</font> : </td>
            <td colspan="2" class="auto-style7">

                <asp:TextBox ID="txt_spread" runat="server" ClientIDMode="Static" ondrop="return false;" onpaste="return false;" autocomplete="off" onkeypress="return IsNumberWithfiveDecimal2(this,event);" class="form-control" AutoPostBack="True" Width="238px" MaxLength="18"></asp:TextBox>
                <%--<asp:requiredfieldvalidator id="validate_spread" controltovalidate="txt_spread" runat="server" />--%>


            </td>
            <td align="left" class="auto-style8">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">รอบการจ่ายดอกเบี้ย<font color="red">*</font> : </td>
            <td colspan="2" class="auto-style3">



                <asp:DropDownList Width="30%" ID="ddl_pay_rorb_int" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                </asp:DropDownList>



                <asp:DropDownList Width="18%" ID="ddl_rorb_interest" runat="server" AutoPostBack="true" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False">
                    <asp:ListItem Value="M" Selected="True">เดือน</asp:ListItem>
                    <asp:ListItem Value="D">วัน</asp:ListItem>

                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>


        <tr>
            <td align="left" class="auto-style7">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style7">จ่ายดอกเบี้ย/ชำระเงินต้นทุกวันที่<span class="auto-style5"> </span>&nbsp;: </td>
            <td colspan="2" class="auto-style7">



                <asp:DropDownList Width="46%" ID="ddl_pay_day" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                </asp:DropDownList>



                <asp:DropDownList Width="30%" ID="ddl_pay_date" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style8">&nbsp;
            </td>
        </tr>

         <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">วันที่ชำระดอกเบี้ยงวดถัดไปตามสัญญา<font color="red">*</font>&nbsp;:</td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_first_payint" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="true" Width="238px" MaxLength="100"></asp:TextBox>



                <font color="red">
                <br />
                *หมายเหตุ : หากตรงกับวันหยุดให้ระบุเป็นวันหยุด</font></td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style3">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style3">วันที่
                First Payment<span class="auto-style5"> </span>&nbsp;:</td>
            <td colspan="2" class="auto-style3">

                <asp:TextBox ID="txt_first_payment" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="true" Width="238px" MaxLength="100"></asp:TextBox>



                <font color="red">
                <br />
                ** ใช้กรณีรอบการจ่ายดอกเบี้ยเป็น &quot;วัน&quot;</font></td>
            <td align="left" class="auto-style4">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left" class="auto-style9">&nbsp;
            </td>
            <td colspan="2" align="right" class="auto-style9">รอบการชำระเงินต้น<font color="red">*</font> : </td>
            <td colspan="2" class="auto-style9">



                <asp:DropDownList Width="30%" ID="ddl_pay_rorb_money" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                </asp:DropDownList>



                <asp:DropDownList Width="18%" ID="ddl_rorb_money" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" Enabled="False" AutoPostBack="True">
                    <asp:ListItem Value="M">เดือน</asp:ListItem>
                    <asp:ListItem Value="D">วัน</asp:ListItem>

                </asp:DropDownList>



                <br />
                <asp:CheckBox ID="chk_PayPrinLastPeriod" runat="server" Text="" AutoPostBack="True"/> ชำระคืนต้นเงินกู้ทั้งจำนวนเมื่อครบกำหนดอายุเงินกู้
</td>
            <td align="left" class="auto-style10">&nbsp;
            </td>
        </tr>



        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">ส่งอัตราดอกเบี้ย THOR ให้ CBS<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:DropDownList Width="18%" ID="ddl_sent_cbs" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true">

                    <asp:ListItem Value="0">ไม่ส่ง</asp:ListItem>

                    <asp:ListItem Value="1">ส่ง</asp:ListItem>

                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>


        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">สถานะบัญชี<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:DropDownList Width="33%" ID="ddl_acc_status" runat="server" class="btn btn-primary container-fluid" AppendDataBoundItems="true" AutoPostBack="True">
                    <asp:ListItem Selected="True" Value="A">ยังไม่ปิดบัญชี</asp:ListItem>

                    <asp:ListItem Value="C">ปิดบัญชี</asp:ListItem>

                </asp:DropDownList>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">วันที่ปิดบัญชี<font color="red">*</font> : </td>
            <td colspan="2">

                <asp:TextBox ID="txt_close_date" runat="server" ClientIDMode="Static" class="form-control" AutoPostBack="false" Width="238px"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr>
            <td align="left">&nbsp;
            </td>
            <td colspan="2" align="right">หมายเหตุ : </td>
            <td colspan="2">

                <asp:TextBox ID="txt_remark" runat="server" TextMode="MultiLine"  class="form-control" AutoPostBack="false" Width="421px" Height="201px"></asp:TextBox>



            </td>
            <td align="left" class="auto-style2">&nbsp;
            </td>
        </tr>

        <tr style="height: 30px">
            <td>&nbsp;
            </td>

            <td class="auto-style2">&nbsp;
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

