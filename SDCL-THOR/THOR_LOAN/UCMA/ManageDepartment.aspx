<%@ Page Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="ManageDepartment.aspx.vb" Inherits="UCMA_ManageDepartment" %>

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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="dmsg" runat="server" class="alert alert-success" visible="false">
        <asp:Label ID="lblError" runat="server" Text="Success!" Font-Bold="True"></asp:Label>
        <asp:HiddenField runat="server" ID="hdBranchCode" Value="" />
        <asp:HiddenField runat="server" ID="beforeUpdate" Value="" />
    </div>
    <table class="bg-light" border="0" width="100%">
        <tr class="bg-primary" style="height: 30px">
            <td colspan="4" class="bgTableHead">
                <h5>ข้อมูลสาขา</h5>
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
            <td>
                <h5><span class="badge badge-secondary container-fluid">*ธนาคารออมสินภาค</span></h5>
            </td>
            <td>
                <asp:DropDownList ID="ddlRegion" runat="server" class="btn btn-primary container-fluid"
                    DataSourceID="SqlDataSourceRegion" DataTextField="reg_name" DataValueField="reg_code"
                    AutoPostBack="true">
                </asp:DropDownList>
                <asp:SqlDataSource runat="server" ConnectionString="<%$ ConnectionStrings:AppConnectionString %>" ID="SqlDataSourceRegion"
                    SelectCommand="SELECT  '' reg_code ,'เลือก' reg_name union SELECT   reg_code ,reg_name   FROM  mas_region 
order by reg_code "></asp:SqlDataSource>

            </td>
            <td>&nbsp;&nbsp;<asp:ImageButton ID="imgBSearch" runat="server"
                ImageUrl="~/Images/search.png" /></td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td>
                <h5><span class="badge badge-secondary container-fluid">*ธนาคารออมสินเขต</span></h5>
            </td>
            <td class="auto-style5">
                <asp:DropDownList ID="ddlZone" runat="server" class="btn btn-primary container-fluid"
                    DataSourceID="SqlDataSourceZone" DataTextField="zone_name" DataValueField="zone_code">
                </asp:DropDownList>
                <asp:SqlDataSource runat="server" ConnectionString="<%$ ConnectionStrings:AppConnectionString %>" ID="SqlDataSourceZone"
                    SelectCommand="  SELECT '' zone_code ,'เลือก' zone_name 
	                      union 
                    SELECT zone_code
                          ,zone_name 
                      FROM  mas_zone 
                    where reg_code = @region
order by  zone_code
                     ">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="ddlRegion" Type="Single" Name="region"
                            DefaultValue="99999999" PropertyName="SelectedValue" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td>
                <h5><span class="badge badge-secondary container-fluid">*จังหวัด</span></h5>
            </td>
            <td>
                <asp:DropDownList ID="ddlProv" runat="server" class="btn btn-primary container-fluid"
                    DataSourceID="SqlDataSourceProv" DataTextField="prv_name" DataValueField="prv_code" AutoPostBack="true">
                </asp:DropDownList>
                <asp:SqlDataSource runat="server" ConnectionString="<%$ ConnectionStrings:AppConnectionString %>" ID="SqlDataSourceProv"
                    SelectCommand=" SELECT '' prv_code
      ,' เลือก ' prv_name  union
SELECT prv_code
      ,prv_name 
  FROM  mas_province  
order by prv_name "></asp:SqlDataSource>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td>
                <h5><span class="badge badge-secondary container-fluid">*อำเภอ</span></h5>
            </td>
            <td>
                <asp:DropDownList ID="ddlAmp" runat="server" class="btn btn-primary container-fluid"
                    DataSourceID="SqlDataSourceAmp" DataTextField="amp_name" DataValueField="amp_code">
                </asp:DropDownList>
                <asp:SqlDataSource runat="server" ConnectionString="<%$ ConnectionStrings:AppConnectionString %>" ID="SqlDataSourceAmp"
                    SelectCommand="SELECT '' amp_code
                          ,' เลือก ' amp_name 
	                      union
                    SELECT amp_code
                          ,amp_name 
                      FROM  mas_amphur 
                    where prv_code =  @Prov 
order by amp_name ">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="ddlProv" Type="Single" Name="Prov"
                            DefaultValue="10" PropertyName="SelectedValue" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td>
                <h5><span class="badge badge-secondary container-fluid">*รหัสสาขา</span></h5>
            </td>
            <td>
                <asp:TextBox ID="txtBranchCode" runat="server"
                    onkeypress="return Numbers(event)" MaxLength="4"
                    class="form-control"></asp:TextBox>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;</td>
            <td>
                <h5><span class="badge badge-secondary container-fluid">*ชื่อสาขา</span></h5>
            </td>
            <td>
                <asp:TextBox ID="txtBranchName" runat="server"
                    MaxLength="100" Width="300px" class="form-control"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td colspan="2">
                <asp:Button ID="btnAdd" runat="server"
                    Text="บันทึก" Width="80px" class="btn btn-outline-success" />
                &nbsp;<asp:Button ID="btnDel" runat="server"
                    Text="ลบ" Width="80px"
                    OnClientClick="return confirm('คุณต้องการลบข้อมูลนี้ใช่หรือไม่');" class="btn btn-outline-danger" />
                &nbsp;<asp:Button ID="btnCancel" runat="server"
                    Text="ยกเลิก" Width="80px" class="btn btn-outline-secondary" />
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;</td>

            <td colspan="2">&nbsp; &nbsp;</td>
            <td width="20%">&nbsp;</td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;</td>

            <td colspan="2">
                <asp:Label
                    ID="lblCondition" runat="server">เงื่อนไขการค้นหา</asp:Label>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td colspan="2">&nbsp;<asp:Label
                ID="lblTextSearch" runat="server" CssClass="lblNormal"></asp:Label>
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
                    Width="100%" AllowPaging="True" PageSize="15"
                    HeaderStyle-HorizontalAlign="Center" CssClass="Grid"
                    PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row">
                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="ลำดับ" HeaderStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%# DataBinder.Eval(Container, "DataItemIndex") + 1 %>'></asp:Label>
                                <asp:HiddenField runat="server" ID="reg_code" Value='<%# Bind("reg_code")%>' />
                                <asp:HiddenField runat="server" ID="zone_code" Value='<%# Bind("zone_code")%>' />
                                <asp:HiddenField runat="server" ID="prov_code" Value='<%# Bind("prv_code")%>' />
                                <asp:HiddenField runat="server" ID="amp_code" Value='<%# Bind("amp_code")%>' />
                                <asp:HiddenField runat="server" ID="branch_code" Value='<%# Bind("branch_code")%>' />
                                <asp:HiddenField runat="server" ID="branch_name" Value='<%# Bind("branch_name")%>' />
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            </EditItemTemplate>

                            <HeaderStyle HorizontalAlign="Center"></HeaderStyle>

                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="ภาค" HeaderStyle-HorizontalAlign="Center" DataField="reg_name">
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="เขต" DataField="zone_name">
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="จังหวัด" DataField="prv_name">
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="อำเภอ" DataField="amp_name">
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="รหัสสาขา" DataField="branch_code">
                            <ItemStyle Width="5%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อสาขา" DataField="branch_name">
                            <ItemStyle Width="30%" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="เลือก">
                            <ItemTemplate>
                                <asp:ImageButton ID="ImageButton2" runat="server"
                                    ImageUrl="~/Images/edit_button.gif" CommandArgument="<%# CType(Container, GridViewRow).RowIndex %>"
                                    CommandName="bEdit" />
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
            <td>&nbsp;</td>
            <td colspan="4">&nbsp;</td>
        </tr>
    </table>

</asp:Content>

