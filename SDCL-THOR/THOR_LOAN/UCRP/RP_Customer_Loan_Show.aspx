<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RP_Customer_Loan_Show.aspx.vb" Inherits="UCRP_RP_User_Show" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>
        <asp:Literal ID="MainTitle" runat="server" Text="<%$ AppSettings:title %>" />
    </title>
    <link rel="icon" href="../images/logo.png" type="image/x-icon">
    <style type="text/css">
        @media print {
            #printPageButton {
                display: none;
            }

            #close {
                display: none;
            }
        }

        @media print {
            #printexcel {
                display: none;
            }
        }
    </style>

</head>
<body>
    <%-- <button id="printPageButton">generate PDF</button>--%>

    <form id="form1" runat="server">
        <%--<div id="editor"></div>--%>
        <input type="button" id="printPageButton" onclick="window.print()" value="พิมพ์" />
        <%--<asp:Button ID="printexcel" runat="server" Text="Excel" OnClientClick="ExportExcelProcess();"/>--%>
        <asp:Button ID="close" runat="server" Text="ปิดหน้าจอ" />

        <div id="pnlContents">

            <table style="width: 100%;">
                <tr>
                    <td align="center">

                        <asp:PlaceHolder ID="DBDataPlaceHolder" runat="server"></asp:PlaceHolder>

                    </td>
                </tr>

            </table>

        </div>

    </form>

</body>
</html>

