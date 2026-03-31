<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="generateScript.aspx.vb" Inherits="UCMA_generateScript" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="alertYes" runat="server" class="alert alert-success container-fluid" role="alert" visible="false">
        <asp:Label ID="lblAlertYes" runat="server" Text=""></asp:Label>
    </div>
    <div id="alertNo" runat="server" class="alert alert-danger container-fluid" role="alert" visible="false">
        <asp:Label ID="lblAlertNo" runat="server" Text=""></asp:Label>
    </div>
    <br />
    <div align="center">
        <asp:Button ID="Button1" runat="server" Text=".......Generate......" Width="400px" Height="100" class="btn btn-outline-primary border-white " />
        <br />
        <br />
        <asp:Button ID="Button2" runat="server" Text=".......Download......" Width="400px" Height="100" class="btn btn-outline-success border-danger"
            Visible="false" />
    </div>
    <br />

</asp:Content>

