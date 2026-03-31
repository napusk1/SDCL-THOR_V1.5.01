<%@ Page  Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="Menu.aspx.vb" Inherits="Menu_Menu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Label ID="lbl_warn" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label><br/>
    <hr style="border-top: 5px dashed red;"/>
    <asp:Label ID="lbl_fn_detail" runat="server" Font-Bold="False" ForeColor="Black"></asp:Label>
</asp:Content>

