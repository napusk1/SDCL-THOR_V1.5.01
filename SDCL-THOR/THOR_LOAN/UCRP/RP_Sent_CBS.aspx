<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="RP_Sent_CBS.aspx.vb" Inherits="MasterPage_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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

                  $("#txtdate_end").datepicker({
		            yearRange: '1917:2157', changeMonth: true, changeYear: true, dateFormat: 'dd/mm/yy', isBuddhist: true, defaultDate: toDay, dayNames: ['อาทิตย์', 'จันทร์', 'อังคาร', 'พุธ', 'พฤหัสบดี', 'ศุกร์', 'เสาร์'],
		            dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
		            monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
		            monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.']
		        });
		        


		        $("#datepicker-en").datepicker({ dateFormat: 'dd/mm/yy' });

		        $("#inline").datepicker({ dateFormat: 'dd/mm/yy', inline: true });


		    });


		  
		



         function cancelBack() {
             if ((event.keyCode == 8 ||
        (event.keyCode == 37 && event.altKey) ||
        (event.keyCode == 39 && event.altKey) || (event.keyCode == 116))
         &&
        (event.srcElement.form == null || event.srcElement.isTextEdit == false)
          ) {
                 event.cancelBubble = true;
                 event.returnValue = false;
             }
         }
//         document.onkeydown = chkEvent
//         var formInUse = false;
         function chkEvent(e) {
             var keycode;
             if (window.event) keycode = window.event.keyCode; //*** for IE ***//
             else if (e) keycode = e.which; //*** for Firefox ***//
             if (keycode == 8) {
                 return false;
             }
         }
         //check number
         function Numbers(e) {
             var keynum;
             var keychar;
             var numcheck;
             if (window.event) {// IE
                 keynum = e.keyCode;
             }
             else if (e.which) {// Netscape/Firefox/Opera
                 keynum = e.which;
             }
             if (keynum == 13 || keynum == 8 || typeof (keynum) == "undefined") {
                 return true;
             }
             keychar = String.fromCharCode(keynum);
             numcheck = /^[0-9]$/;
             return numcheck.test(keychar);
         }






    </script>


    <style type="text/css">
        .auto-style1 {
            height: 30px;
        }

        .auto-style2 {
            margin-left: 70;
            width: 336px;
        }

        .auto-style3 {
            width: 214px;
        }

        .auto-style4 {
            width: 336px;
        }

        .auto-style5 {
            height: 29px;
        }

        .auto-style6 {
            height: 30px;
            width: 336px;
        }

        .auto-style7 {
            width: 249px;
            height: 64px;
        }

        .auto-style8 {
            width: 336px;
            height: 64px;
        }

        .auto-style9 {
            width: 249px;
            height: 26px;
        }

        .auto-style10 {
            width: 336px;
            height: 26px;
        }

        .auto-style11 {
            height: 30px;
            color: #FF0000;
        }

        .auto-style12 {
            width: 235px;
        }

        .auto-style13 {
            height: 30px;
            width: 235px;
        }

        .auto-style14 {
            width: 235px;
            height: 26px;
        }

        .auto-style15 {
            width: 235px;
            height: 64px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="dmsg" runat="server" class="alert alert-success" visible="false">
        <asp:Label ID="lblError" runat="server" Font-Bold="True"></asp:Label>
        <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
    </div>

    <table class="bg-light" border="0" width="100%">
        <tr>
            <td colspan="5" class="auto-style5">
                <h5>รายงานข้อมูลอัตราดอกเบี้ยที่นำส่งให้ระบบงาน CBS</h5>
            </td>
        </tr>
        <tr style="height: 30px">
            <td class="auto-style12">&nbsp;&nbsp;
            </td>
            <td class="auto-style3">&nbsp;
            </td>
            <td class="auto-style4">&nbsp;
            </td>
            <td class="auto-style2">&nbsp;
            </td>
        </tr>


        <tr>
            <td class="auto-style13"></td>

            <td colspan="2" align="center" class="auto-style11"></td>
            <td class="auto-style6"></td>
        </tr>


        <tr>
            <td class="auto-style13">&nbsp;
            </td>
            <td class="auto-style3" align="right">วันที่เริ่มต้น<font color="red">*</font> : 
            </td>
            <td class="auto-style1">
                <asp:TextBox ID="txtdate_start" runat="server" ClientIDMode="Static" class="form-control" Width="181px"></asp:TextBox>
            </td>
            <td class="auto-style1">&nbsp;&nbsp;&nbsp;&nbsp;  
            </td>
        </tr>

        <tr>
            <td class="auto-style13">&nbsp;
            </td>
            <td class="auto-style3" align="right">วันที่สิ้นสุด<font color="red">*</font> : </td>
            <td class="auto-style1">
                <asp:TextBox ID="txtdate_end" runat="server" ClientIDMode="Static" class="form-control" Width="180px"></asp:TextBox>
            </td>
            <td class="auto-style1">&nbsp;&nbsp;&nbsp;&nbsp;  
            </td>
        </tr>



        <tr>
            <td class="auto-style14"></td>

            <td colspan="2" align="center" class="auto-style9"></td>
            <td class="auto-style10"></td>
        </tr>
        <tr>
            <td class="auto-style15"></td>

            <td align="center" class="auto-style7">&nbsp;</td>
            <td class="auto-style8">

                <asp:Button ID="btn_show_RP" class="btn btn-outline-success" runat="server" Text="แสดงรายงาน" Width="48%" />
                &nbsp;
                <asp:Button ID="btncancel" runat="server" class="btn btn-outline-secondary"
                    Text="ยกเลิก" Width="48%" />

            </td>
            <td class="auto-style8"></td>
        </tr>


        <tr style="height: 30px">
            <td class="auto-style12">&nbsp;
            </td>
            <td colspan="2">&nbsp;</td>

            <td class="auto-style2">
                <div align="right" id="dRow" runat="server" class="lblNormal">
                    &nbsp;
                </div>
            </td>
        </tr>
        <tr style="height: 30px">
            <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
            <td colspan="4">&nbsp;</td>
        </tr>
        </tr>
           <tr style="height: 30px">
               <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
               <td colspan="4">&nbsp;</td>
           </tr>
        </tr>
           <tr style="height: 30px">
               <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
               <td colspan="4">&nbsp;</td>
           </tr>
        </tr>
           <tr style="height: 30px">
               <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
               <td colspan="4">&nbsp;</td>
           </tr>
        </tr>
           <tr style="height: 30px">
               <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
               <td colspan="4">&nbsp;</td>
           </tr>
        </tr>
           <tr style="height: 30px">
               <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
               <td colspan="4">&nbsp;</td>
           </tr>
        </tr>
           <tr style="height: 30px">
               <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
               <td colspan="4">&nbsp;</td>
           </tr>
        </tr>
           <tr style="height: 30px">
               <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
               <td colspan="4">&nbsp;</td>
           </tr>
        </tr>
           <tr style="height: 30px">
               <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
               <td colspan="4">&nbsp;</td>
           </tr>
        </tr>
           <tr style="height: 30px">
               <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
               <td colspan="4">&nbsp;</td>
           </tr>
        <tr style="height: 30px">
            <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
            <td colspan="4">&nbsp;</td>
        </tr>
        <tr style="height: 30px">
            <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
            <td colspan="4">&nbsp;</td>
        </tr>
        <tr style="height: 30px">
            <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
            <td colspan="4">&nbsp;</td>
        </tr>
</asp:Content>

