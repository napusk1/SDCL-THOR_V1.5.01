<%@ Page Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="ManageUser.aspx.vb" Inherits="UCMA_ManageUser" %>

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
    <style type="text/css">
        .auto-style1 {
            width: 12%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="dmsg" runat="server" class="alert alert-success" visible="false">
        <asp:Label ID="lblError" runat="server" Text="Success!" Font-Bold="True"></asp:Label>
    </div>
    <table class="bg-light" border="0" width="100%">
        <tr style="height: 30px">
            <td colspan="5">
                <h5>จัดการข้อมูลผู้ใช้งานระบบ</h5>
            </td>
        </tr>
        <tr style="height: 30px">
            <td width="25%">&nbsp;&nbsp;
            </td>
            <td class="auto-style1">&nbsp;
            </td>
            <td width="30%">&nbsp;
                <asp:HiddenField ID="check_action" runat="server" />
                <asp:HiddenField ID="before_update" runat="server" />
                <asp:HiddenField ID="hd_user" runat="server" />
            </td>
            <td width="15%">&nbsp;
            </td>
            <td width="20%">&nbsp;
            <asp:Label
                ID="lblStatus" runat="server" Visible="False"></asp:Label>
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td align="right" class="auto-style1">รหัสส่วนบุคคล<font color="red">*</font> : 
            </td>
            <td>

                <asp:TextBox ID="txtUsername" runat="server" class="form-control" autocomplete="off"></asp:TextBox>
                <asp:ImageButton ID="imgBSearch" runat="server"
                    ImageUrl="~/Images/search.png" />
            </td>
            <td align="left"></td>
            <td>&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td align="right" class="auto-style1">รหัสพนักงาน<font color="red">*</font> : 
            </td>
            <td>
                <asp:TextBox ID="txtUserID" runat="server" class="form-control"></asp:TextBox>
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td align="right" class="auto-style1">ชื่อ - นามสกุล<font color="red">*</font> : 
            </td>
            <td>
                <asp:TextBox ID="txtName" runat="server" class="form-control" Width="376px"></asp:TextBox>
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td align="right">ระดับการทำงาน<font color="red">*</font> : 
            </td>
            <td>
                <asp:DropDownList ID="ddlUserGroupID" runat="server" class="btn btn-primary container-fluid" Width="292px" Enabled="False">
                    <asp:ListItem>ผู้เริ่มต้นบันทึกข้อมูลลูกค้า</asp:ListItem>
                    <asp:ListItem>ผู้บันทึกข้อมูลหลัก</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
        </tr>

        <tr style="height: 30px">
            <td>&nbsp;&nbsp;
            </td>
            <td class="auto-style1">&nbsp;
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>

            <td colspan="2" align="center">
                <%-- <asp:ScriptManager runat="server" ID="sm">
 </asp:ScriptManager>--%>
                <%-- <asp:updatepanel runat="server">
                    <ContentTemplate>--%>
                <asp:Button ID="btnAdd" runat="server" class="btn btn-outline-success"
                    Text="บันทึก" Width="80px" />

                <asp:Button ID="btnDel" runat="server" class="btn btn-outline-danger"
                    Text="ลบ" Width="80px"
                    OnClientClick="return confirm('คุณต้องการลบข้อมูลนี้ใช่หรือไม่');" Visible="false" />

                <asp:Button ID="btnCancel" runat="server" class="btn btn-outline-secondary"
                    Text="ยกเลิก" Width="80px" />
                <%--   </ContentTemplate>
                    </asp:updatepanel>--%>
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;</td>

            <td colspan="3">&nbsp; &nbsp;</td>

            <td>&nbsp;</td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;</td>

            <td colspan="3">
                <asp:Label
                    ID="lblCondition" runat="server" Visible="false"></asp:Label>
            </td>
            <td width="20%">&nbsp;</td>
        </tr>
        <tr style="height: 30px">
            <td colspan="5">
                <div align="right" id="dRow" runat="server">
                    &nbsp; จำนวน
                    <asp:Label ID="lblRow" runat="server"></asp:Label>
                    &nbsp;รายการ
                </div>
            </td>
        </tr>
        <tr style="height: 30px">
            <%--  <td class="auto-style1">
                &nbsp;
            </td>--%>
            <td colspan="5" width="90%">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                    Width="100%" AllowPaging="True" PageSize="15"
                    HeaderStyle-HorizontalAlign="Center" CssClass="Grid"
                    PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row">
                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="ลำดับ" HeaderStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%# DataBinder.Eval(Container, "DataItemIndex") + 1%>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            </EditItemTemplate>

                            <HeaderStyle HorizontalAlign="Center"></HeaderStyle>

                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="ชื่อผู้ใช้" DataField="user_name" HeaderStyle-HorizontalAlign="Center">
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="รหัสพนักงาน" DataField="user_id">
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อ - สกุล" DataField="full_name">
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ระดับการทำงาน" DataField="UserGroupName">
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="แก้ไข">
                            <ItemTemplate>


                                <asp:ImageButton ID="img_edit" runat="server" CommandArgument='<%# Eval("user_name") %>' OnClick="edit_user"
                                    ImageUrl="~/Images/edit_button.gif" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ลบ">
                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="user_id11" Value='<%# Bind("user_id11")%>' />
                                <asp:ImageButton ID="img_del" runat="server"
                                    ImageUrl="~/Images/delete_button.gif" />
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
        <tr style="height: 30px">

            <td colspan="5">&nbsp;</td>
        </tr>
    </table>

    <script type="text/javascript">

        $(function () {

            $("[id*=img_del]").bind("click", function () {
                var id = $(this).closest('tr').find('[id*=user_id11]').val();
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
                            url: 'ManageUser.aspx/deleteuser1',
                            data: "{id:'" + id + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            success: function (result) {

                                if (result.d == "") {
                                    //window.location = document.URL;

                                } else {

                                    //swal("Error", result.d);
                                    if (result.d == "del_self") {
                                        swal({
                                            title: 'ผู้ใช้งานไม่สามารถลบรหัสตนเองได้',
                                            text: '',
                                            icon: 'error',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        })
                                    }
                                    else if (result.d == "success") {
                                        swal({
                                            title: 'ลบข้อมูลผู้ใช้เรียบร้อยแล้ว',
                                            text: '',
                                            icon: 'success',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        }).then(function () { window.location = '../ucma/manageuser.aspx'; })
                                    }
                                    else {
                                        swal({
                                            title: result.d,
                                            text: '',
                                            icon: 'error',
                                            closeOnEsc: false,
                                            closeOnClickOutside: false,
                                        })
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

