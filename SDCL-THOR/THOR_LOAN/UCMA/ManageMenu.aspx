<%@ Page Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="ManageMenu.aspx.vb" Inherits="UCMA_ManageMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <!-- -----------------------------------------------------------
    Createtor              : NapusK1 
    Date                   : 29/04/2563
    ------------------------------------------------------------
    LOG---------------------------------------------------------
    New                    : Create New Web From 
    Edit1 (DD/MM/YYYY)     :
    Edit2 (DD/MM/YYYY)     :
    Edit3 (DD/MM/YYYY)     :
    ------------------------------------------------------------ -->
    <script language="javascript" type="text/javascript">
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
    <script type="text/javascript" src="../sweet_alert/jquery.min.js"></script>
    <script type="text/javascript" src="../sweet_alert/sweetalert.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="dmsg" runat="server" class="alert alert-success" visible="false">
        <asp:Label ID="lblError" runat="server" Text="Success!" Font-Bold="True"></asp:Label>
        <asp:HiddenField runat="server" ID="hdRegisterYear" Value="" />
        <asp:HiddenField runat="server" ID="hdRegisterRound" Value="" />
        <asp:HiddenField runat="server" ID="beforeUpdate" Value="" />
        <asp:HiddenField runat="server" ID="hd_btn" Value="" />
    </div>
    <table class="bg-light" border="0" width="100%">
        <tr style="height: 30px">
            <td colspan="4" class="bgTableHead">
                <h5>จัดการข้อมูลเมนู</h5>
            </td>
        </tr>
        <tr style="height: 30px">
            <td width="30%">&nbsp;&nbsp;
            </td>
            <td width="20%">&nbsp;
            </td>
            <td width="20%">&nbsp;
            </td>
            <td width="30%">&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td align="right">กลุ่มผู้ใช้งาน <font color="red">*</font>: 
            </td>
            <td>
                <asp:DropDownList ID="ddlUserG" runat="server" class="btn btn-primary container-fluid" AutoPostBack="True">
                    <asp:ListItem Value="0">เลือก</asp:ListItem>
                    <asp:ListItem Value="A">ผู้ดูแลระบบ (Admin)</asp:ListItem>
                    <asp:ListItem Value="M">ผู้เริ่มต้นบันทึกข้อมูลลูกค้า</asp:ListItem>
                    <asp:ListItem Value="C">ผู้บันทึกข้อมูลหลัก</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>&nbsp;&nbsp;<asp:ImageButton ID="imgBSearch" runat="server"
                ImageUrl="~/Images/search.png" /></td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td colspan="2" align="right">



                <asp:Button ID="btnAdd" runat="server"
                    Text="บันทึก" Width="80px" class="btn btn-outline-success" />
                &nbsp;
                <asp:Button ID="btnCancel" runat="server"
                    Text="ยกเลิก" Width="80px" class="btn btn-outline-secondary" />

            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td colspan="2">&nbsp;
            </td>

            <td>
                <div align="right" id="dRow" runat="server" class="lblNormal">
                    &nbsp; จำนวน
                    <asp:Label ID="lblRow" runat="server"></asp:Label>
                    &nbsp;รายการ
                </div>
            </td>
        </tr>
        <tr style="height: 30px">
            <%--<td class="auto-style1">
                &nbsp;
            </td>--%>
            <td colspan="4" width="90%">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                    Width="100%"
                    HeaderStyle-HorizontalAlign="Center" CssClass="Grid"
                    PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row">
                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="เลือก">
                            <%-- <HeaderTemplate>
                                <asp:CheckBox ID="chkAll" runat="server"  />
                            </HeaderTemplate>--%>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelect" runat="server" Checked='<%#Bind("menu_status") %>' />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ลำดับ" HeaderStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%# DataBinder.Eval(Container, "DataItemIndex") + 1%>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            </EditItemTemplate>

                            <HeaderStyle HorizontalAlign="Center"></HeaderStyle>

                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="กลุ่มเมนู">
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("menu_code") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="hd_menu_name" Value='<%# Bind("menu_name")%>' />
                                <asp:Label ID="lblmenu_code" runat="server" Text='<%# Bind("menu_code") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="ชื่อเมนู" DataField="menu_name">
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Left" />
                        </asp:BoundField>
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
        <tr style="height: 30px">
            <td>&nbsp;</td>
            <td colspan="4">&nbsp;</td>
        </tr>
    </table>
</asp:Content>

