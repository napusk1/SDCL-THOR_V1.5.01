<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RP_Customer_Show.aspx.vb" Inherits="UCRP_RP_User_Show" %>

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

    <script type="text/javascript">
            function ExportExcelProcess() {
                // Create an iframe.
                var iframe = document.createElement("iframe");

                // Point the iframe to the location of
                //  the long running process.
                iframe.src = "SDEP-SAFE_ControlReportCustomerExcel.aspx";

                // Make the iframe invisible.
                iframe.style.display = "none";

                // Add the iframe to the DOM.  The process
                //  will begin execution at this point.
                document.body.appendChild(iframe);
            }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <input type="button" id="printPageButton" onclick=" window.print()" value="พิมพ์" />
        <%--<asp:Button ID="printexcel" runat="server" Text="Excel" OnClientClick="ExportExcelProcess();"/>--%>
        <asp:Button ID="close" runat="server" Text="ปิดหน้าจอ" />

        <div>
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

