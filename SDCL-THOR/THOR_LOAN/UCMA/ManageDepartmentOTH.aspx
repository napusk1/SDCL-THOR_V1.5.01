<%@ Page Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="ManageDepartmentOTH.aspx.vb" Inherits="UCMA_ManageDepartmentOTH" %>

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

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="dmsg" runat="server" class="alert alert-success" visible="false">
        <asp:Label ID="lblError" runat="server" Text="Success!" Font-Bold="True"></asp:Label>
    </div>
    <table class="bg-light" border="0" width="100%">
        <tr class="bg-primary" style="height: 30px">
            <td colspan="4" class="bgTableHead">
                <h5>จัดการข้อมูลผู้ใช้งานที่ไม่ใช่ส่วนกลาง</h5>
            </td>
        </tr>
        <tr style="height: 30px">
            <td width="10%">&nbsp;&nbsp;
            </td>
            <td width="10%">&nbsp;
            </td>
            <td width="50%">&nbsp;
            </td>
            <td width="30%">&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td>
                <h5><span class="badge badge-secondary container-fluid">*หน่วยงาน</span></h5>
            </td>
            <td class="container-fluid ">
                <!-- <asp:DropDownList ID="ddldepartment" runat="server" class="btn btn-primary container-fluid"
                    DataSourceID="SqlDataSourceRegion" DataTextField="reg_name" DataValueField="reg_code" 
                    AutoPostBack="true">
                  </asp:DropDownList>
                  <asp:SqlDataSource runat="server"   ConnectionString="<%$ ConnectionStrings:AppConnectionString %>"  ID="SqlDataSourceRegion"
                     SelectCommand="SELECT  '' reg_code ,'เลือก' reg_name union SELECT   reg_code ,reg_name   FROM  mas_region 
                                    order by reg_code " ></asp:SqlDataSource>-->


                <asp:DropDownList class="btn btn-primary w-50" ID="ddldescription1" runat="server"></asp:DropDownList>

                &nbsp;        
                    <asp:Button ID="BtnSearch" CssClass="btnsearch" runat="server" Text="ค้นหา" />


            </td>
            <td>
                <!-- &nbsp;&nbsp;<asp:ImageButton ID="imgBSearch" runat="server"  
                    ImageUrl="~/Images/search.png" /> -->
            </td>
        </tr>
        <tr>
            <td colspan="4" align="center">
                <asp:Button ID="btnAdd" runat="server" class="btn btn-outline-success"
                    Text="บันทึก" Width="80px" Height="38px" />
                <asp:Button ID="btnCancel" runat="server" class="btn btn-outline-secondary"
                    Text="ยกเลิก" Width="80px" Height="38px" />
                &nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="4">&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <h4><span class="badge badge-primary" style="width: 200px">ฝ่าย</span></h4>
            </td>
        </tr>
        <tr>
            <td colspan="4">

                <asp:GridView ID="GridViewF" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                    Width="100%"
                    HeaderStyle-HorizontalAlign="Center" CssClass="Grid"
                    PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" ShowHeaderWhenEmpty="True">
                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="" HeaderStyle-HorizontalAlign="Center">
                            <%--<HeaderTemplate>
                                <asp:CheckBox ID="ckAllF" runat="server" onclick="checkAll(this);"/>
                            </HeaderTemplate>--%>
                            <ItemTemplate>
                                <asp:CheckBox ID="CkF" runat="server" Checked='<%#Bind("ckStatus") %>' onclick="Check_Click(this)" />
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            </EditItemTemplate>

                            <HeaderStyle HorizontalAlign="Center" Width="5%"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="Role_ID" HeaderText="บันทึกสิทธิ์เป็น">
                            <HeaderStyle Font-Size="Smaller" Width="10%" />
                            <ItemStyle Font-Size="Smaller" Width="10%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="รหัส 64 หลัก" HeaderStyle-HorizontalAlign="Center" DataField="fullcode64">
                            <HeaderStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Cost Center" DataField="costcenter">
                            <HeaderStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อหน่วยงาน" DataField="description1">
                            <HeaderStyle HorizontalAlign="Center" Width="15%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อหน่วยงานทั้งหมด" DataField="description3">
                            <HeaderStyle HorizontalAlign="Center" Width="20%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Left" Width="20%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Affiliation_degree" DataField="Affiliation_degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="degree" DataField="degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField DataField="sub_degree" HeaderText="sub_degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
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
        <tr>
            <td colspan="4">&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <h4><span class="badge badge-primary" style="width: 200px">ส่วน / สำนัก</span></h4>
            </td>
        </tr>
        <tr>
            <td colspan="4">

                <asp:GridView ID="GridViewS" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                    Width="100%"
                    HeaderStyle-HorizontalAlign="Center" CssClass="Grid"
                    PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" ShowHeaderWhenEmpty="True">
                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="" HeaderStyle-HorizontalAlign="Center">
                            <%--<HeaderTemplate>
                                <asp:CheckBox ID="ckAllS" runat="server"  onclick="checkAll(this);"/>
                            </HeaderTemplate>--%>
                            <ItemTemplate>
                                <asp:CheckBox ID="CkS" runat="server" Checked='<%#Bind("ckStatus") %>' onclick="Check_Click(this)" />
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            </EditItemTemplate>

                            <HeaderStyle HorizontalAlign="Center" Width="5%"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="Role_ID" HeaderText="บันทึกสิทธิ์เป็น">
                            <HeaderStyle Font-Size="Smaller" Width="10%" />
                            <ItemStyle Font-Size="Smaller" Width="10%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="รหัส 64 หลัก" HeaderStyle-HorizontalAlign="Center" DataField="fullcode64">
                            <HeaderStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Cost Center" DataField="costcenter">
                            <HeaderStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อหน่วยงาน" DataField="description1">
                            <HeaderStyle HorizontalAlign="Center" Width="15%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อหน่วยงานทั้งหมด" DataField="description3">
                            <HeaderStyle HorizontalAlign="Center" Width="20%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Left" Width="20%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Affiliation_degree" DataField="Affiliation_degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="degree" DataField="degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField DataField="sub_degree" HeaderText="sub_degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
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
        <tr>
            <td colspan="4">&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <h4><span class="badge badge-primary" style="width: 200px">ศูนย์ </span></h4>
            </td>
        </tr>
        <tr>
            <td colspan="4">

                <asp:GridView ID="GridViewW" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                    Width="100%"
                    HeaderStyle-HorizontalAlign="Center" CssClass="Grid"
                    PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" ShowHeaderWhenEmpty="True">
                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="" HeaderStyle-HorizontalAlign="Center">
                            <%--<HeaderTemplate>
                                <asp:CheckBox ID="ckAllW" runat="server"  onclick="checkAll(this);"/>
                            </HeaderTemplate>--%>
                            <ItemTemplate>
                                <asp:CheckBox ID="CkW" runat="server" Checked='<%#Bind("ckStatus") %>' onclick="Check_Click(this)" />
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            </EditItemTemplate>

                            <HeaderStyle HorizontalAlign="Center" Width="5%"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="Role_ID" HeaderText="บันทึกสิทธิ์เป็น">
                            <HeaderStyle Font-Size="Smaller" Width="10%" />
                            <ItemStyle Font-Size="Smaller" Width="10%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="รหัส 64 หลัก" HeaderStyle-HorizontalAlign="Center" DataField="fullcode64">
                            <HeaderStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Cost Center" DataField="costcenter">
                            <HeaderStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อหน่วยงาน" DataField="description1">
                            <HeaderStyle HorizontalAlign="Center" Width="15%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อหน่วยงานทั้งหมด" DataField="description3">
                            <HeaderStyle HorizontalAlign="Center" Width="20%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Left" Width="20%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Affiliation_degree" DataField="Affiliation_degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="degree" DataField="degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField DataField="sub_degree" HeaderText="sub_degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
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
        <tr>
            <td colspan="4">&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <h4><span class="badge badge-primary" style="width: 200px">หน่วย</span></h4>
            </td>
        </tr>
        <tr>
            <td colspan="4">

                <asp:GridView ID="GridViewN" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                    Width="100%"
                    HeaderStyle-HorizontalAlign="Center" CssClass="Grid"
                    PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" ShowHeaderWhenEmpty="True">
                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="" HeaderStyle-HorizontalAlign="Center">
                            <%-- <HeaderTemplate>
                                <asp:CheckBox ID="ckAllN" runat="server"  onclick="checkAll(this);"/>
                            </HeaderTemplate>--%>
                            <ItemTemplate>
                                <asp:CheckBox ID="CkN" runat="server" Checked='<%#Bind("ckStatus") %>' onclick="Check_Click(this)" />
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            </EditItemTemplate>

                            <HeaderStyle HorizontalAlign="Center" Width="5%"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="Role_ID" HeaderText="บันทึกสิทธิ์เป็น">
                            <HeaderStyle Font-Size="Smaller" Width="10%" />
                            <ItemStyle Font-Size="Smaller" Width="10%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="รหัส 64 หลัก" HeaderStyle-HorizontalAlign="Center" DataField="fullcode64">
                            <HeaderStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Cost Center" DataField="costcenter">
                            <HeaderStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อหน่วยงาน" DataField="description1">
                            <HeaderStyle HorizontalAlign="Center" Width="15%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อหน่วยงานทั้งหมด" DataField="description3">
                            <HeaderStyle HorizontalAlign="Center" Width="20%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Left" Width="20%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Affiliation_degree" DataField="Affiliation_degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="degree" DataField="degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField DataField="sub_degree" HeaderText="sub_degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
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
        <tr>
            <td colspan="4">&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <h4><span class="badge badge-primary" style="width: 200px">หน่วยย่อย</span></h4>
            </td>
        </tr>
        <tr>
            <td colspan="4">

                <asp:GridView ID="GridViewY" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                    Width="100%"
                    HeaderStyle-HorizontalAlign="Center" CssClass="Grid"
                    PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" ShowHeaderWhenEmpty="True">
                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="" HeaderStyle-HorizontalAlign="Center">
                            <%-- <HeaderTemplate>
                                <asp:CheckBox ID="ckAllY" runat="server"  onclick="checkAll(this);"/>
                            </HeaderTemplate>--%>
                            <ItemTemplate>
                                <asp:CheckBox ID="CkY" runat="server" Checked='<%#Bind("ckStatus") %>' onclick="Check_Click(this)" />
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            </EditItemTemplate>

                            <HeaderStyle HorizontalAlign="Center" Width="5%"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="Role_ID" HeaderText="บันทึกสิทธิ์เป็น">
                            <HeaderStyle Font-Size="Smaller" Width="10%" />
                            <ItemStyle Font-Size="Smaller" Width="10%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="รหัส 64 หลัก" HeaderStyle-HorizontalAlign="Center" DataField="fullcode64">
                            <HeaderStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Cost Center" DataField="costcenter">
                            <HeaderStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อหน่วยงาน" DataField="description1">
                            <HeaderStyle HorizontalAlign="Center" Width="15%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="ชื่อหน่วยงานทั้งหมด" DataField="description3">
                            <HeaderStyle HorizontalAlign="Center" Width="20%" Font-Size="Smaller" />
                            <ItemStyle HorizontalAlign="Left" Width="20%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Affiliation_degree" DataField="Affiliation_degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="degree" DataField="degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
                        </asp:BoundField>
                        <asp:BoundField DataField="sub_degree" HeaderText="sub_degree">
                            <HeaderStyle Width="10%" Font-Size="Smaller" />
                            <ItemStyle Width="10%" Font-Size="Smaller" />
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
    </table>

    <!-- ------------------------------- All Code For AutoComplete DropDownList-------------------- -->
    <script>
        function MouseEvents(objRef, evt) {
            var checkbox = objRef.getElementsByTagName("input")[0];
            if (evt.type == "mouseover") {
                objRef.style.backgroundColor = "orange";
            }
            else {
                if (checkbox.checked) {
                    objRef.style.backgroundColor = "aqua";
                }
                else if (evt.type == "mouseout") {
                    //if(objRef.rowIndex % 2 == 0){
                    //Alternating Row Color
                    //objRef.style.backgroundColor = "#C2D69B";
                    //}
                    //else{
                    objRef.style.backgroundColor = "white";
                    //}
                }
            }
        }

        function Check_Click(objRef) {
            //Get the Row based on checkbox
            var row = objRef.parentNode.parentNode;
            if (objRef.checked) {
                //If checked change color to Aqua
                row.style.backgroundColor = "aqua";
            }
            else {
                //If not checked change back to original color
                if (row.rowIndex % 2 == 0) {
                    //Alternating Row Color
                    row.style.backgroundColor = "#C2D69B";
                }
                else {
                    row.style.backgroundColor = "white";
                }
            }
            //Get the reference of GridView
            var GridView = row.parentNode;
            //Get all input elements in Gridview
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                //The First element is the Header Checkbox
                var headerCheckBox = inputList[0];
                //Based on all or none checkboxes
                //are checked check/uncheck Header Checkbox
                var checked = true;
                if (inputList[i].type == "checkbox" && inputList[i] != headerCheckBox) {
                    if (!inputList[i].checked) {
                        checked = false;
                        break;
                    }
                }
            }
            headerCheckBox.checked = checked;
        }


        function checkAll(objRef) {
            var GridView = objRef.parentNode.parentNode.parentNode;
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                    if (objRef.checked) {
                        //If the header checkbox is checked
                        //check all checkboxes
                        //and highlight all rows
                        row.style.backgroundColor = "aqua";
                        inputList[i].checked = true;
                    }
                    else {
                        //If the header checkbox is checked
                        //uncheck all checkboxes
                        //and change rowcolor back to original 
                        //if(row.rowIndex % 2 == 0){
                        //Alternating Row Color
                        //row.style.backgroundColor = "#C2D69B";
                        //}
                        //else{
                        row.style.backgroundColor = "white";
                        //}
                        inputList[i].checked = false;
                    }
                }
            }
        }


    </script>
    <!-- ------------------------------------------------------------------------------------ -->

</asp:Content>

