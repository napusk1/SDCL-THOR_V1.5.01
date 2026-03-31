<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="BackupToExcel.aspx.vb" Inherits="MasterPage_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style type="text/css">
        .modal {
            position: fixed;
            top: 0;
            left: 0;
            background-color: black;
            z-index: 99;
            -opacity: 0.8;
            -filter: alpha(opacity=80);
            -moz-opacity: 0.8;
            min-height: 100%;
            width: 100%;
        }

        .loading {
            font-family: Arial;
            font-size: 10pt;
            border: 5px solid #3399FF;
            width: 900px;
            height: 600px;
            display: none;
            position: fixed;
            background-color: white;
            z-index: 999;
        }
    </style>
    <script type="text/javascript" src="../Scripts/jquery-1.8.3.min.js"></script>
    <script type="text/javascript">
        function ShowProgress() {
            setTimeout(function () {
                var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
            }, 200);
        } //outerHeight offsetHeight clientHeight scrollHeight 
        $('form').live("submit", function () {
            ShowProgress();
        });
    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <html>


    <style type="text/css">
        .auto-style1 {
            height: 49px;
        }
    </style>
    <script src="http://code.jquery.com/jquery-1.10.1.min.js"></script>
    <script type="text/javascript">

        function SelectAllCheckboxes1(chk) {
            $('#<%=dgv.ClientID%>').find("input:checkbox").each(function () {
                if (this != chk) { this.checked = chk.checked; }
            });
        }


    </script>



    <table cellpadding="10" cellspacing="10" style="border: solid 10px red; background-color: Skyblue;"
        width="90%" align="center">
        <tr>
            <td style="height: 35px; background-color: Yellow; font-weight: bold; font-size: 16pt; font-family: Times New Roman; color: Red"
                align="center">Backup Database Name :  
                    <asp:Label ID="lblDB" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center" class="auto-style1">
                <asp:Label ID="Label1" runat="server" Text="Table ที่ต้องการ Backup : " Visible="False"></asp:Label>
                <asp:DropDownList ID="ddlTable" runat="server" DataSourceID="SqlDataSource2"
                    DataTextField="Tablename" DataValueField="Tablename" AppendDataBoundItems="true" Height="26px" Width="272px" AutoPostBack="True" Visible="False">
                    <asp:ListItem Value="0">-- กรุณาเลือก Table --</asp:ListItem>
                </asp:DropDownList>&nbsp; &nbsp;
                            <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:AppConnectionString %>"
                                SelectCommand="SELECT TABLE_NAME as Tablename FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' order by Tablename"></asp:SqlDataSource>
                <asp:GridView ID="dgv" runat="server" AutoGenerateColumns="False"
                    CellPadding="4" Font-Names="Tahoma" Font-Size="12px" ForeColor="#333333" Width="400px" PageSize="1000" BorderColor="Black" AllowPaging="True">
                    <RowStyle BackColor="#EFF3FB" />
                    <Columns>

                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="cbSelectAll" runat="server" onclick="javascript:SelectAllCheckboxes1(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="ItemCheckBox" runat="server" />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Width="20px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="ลำดับที่">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="Tablename" HeaderText="Table">
                            <ItemStyle HorizontalAlign="Left" />
                        </asp:BoundField>


                    </Columns>
                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                    <EditRowStyle BackColor="#2461BF" />
                    <AlternatingRowStyle BackColor="White" />
                </asp:GridView>
            </td>

        </tr>
        <tr>
            <td align="center">
                <asp:Button ID="btnBackup" runat="server" Text="Backup" />
            </td>

        </tr>
    </table>
</asp:Content>

