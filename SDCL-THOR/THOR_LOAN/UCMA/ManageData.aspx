<%@ Page Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="ManageData.aspx.vb" Inherits="UCMA_ManageData" %>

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
                <h5>Management Studio </h5>
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;&nbsp;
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
            <td>
                <h3><span class="badge badge-secondary container-fluid">Query></span></h3>
            </td>
            <td colspan="2">
                <asp:TextBox ID="txtQuery" runat="server" Rows="20" TextMode="MultiLine" Width="700px"></asp:TextBox>
                &nbsp;</td>
            <%-- <td width="20%">
                &nbsp;&nbsp;</td>--%>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;&nbsp;
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
            <td width="20%">&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
            <td>&nbsp;&nbsp;<asp:Button ID="btnCheck" runat="server"
                Text="Check" Width="80px" class="btn btn-outline-secondary" />
                <asp:Button ID="btnRun" runat="server"
                    Text="Run" Width="80px" class="btn btn-outline-success" />
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;</td>

            <td colspan="3">&nbsp; &nbsp; </td>
            <%-- <td width="20%">
                &nbsp;</td>--%>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;</td>

            <td colspan="3">&nbsp; &nbsp;<asp:GridView ID="GridView1" runat="server" BackColor="White"
                BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                Width="100%" AllowPaging="True" PageSize="100"
                HeaderStyle-HorizontalAlign="Center" CssClass="Grid"
                PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                RowStyle-CssClass="grid-row" SelectedRowStyle-CssClass="selected-row" EmptyDataText="Not Found">
                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                <EmptyDataRowStyle HorizontalAlign="Center" />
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
            <%-- <td width="20%">
                &nbsp;</td>--%>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;</td>

            <td colspan="2">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;
            </td>
            <td>&nbsp;
            </td>
            <td>
                <div align="right" id="dRow" runat="server">
                </div>
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr style="height: 30px">
            <%--  <td class="auto-style1">
                &nbsp;
            </td>--%>
            <td colspan="4">&nbsp;</td>
        </tr>
        <tr style="height: 30px">
            <td>&nbsp;</td>
            <td colspan="3">&nbsp;</td>
        </tr>
    </table>
</asp:Content>

