<%@ Page Language="VB" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="false" CodeFile="ImportDepartment.aspx.vb" Inherits="UCMA_ImportDepartment" %>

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
    <div id="dmsg" runat="server" class="alert alert-success" visible="false">
        <asp:Label ID="lblError" runat="server" Text="Success!" Font-Bold="True"></asp:Label>
    </div>
    <table class="bg-light" border="0" width="100%">
        <tr class="bg-primary" style="height: 30px">
            <td colspan="5" class="bgTableHead">
                <h5>นำเข้าข้อมูลหน่วยงาน</h5>
            </td>
        </tr>
        <tr style="height: 30px">
            <td width="20%">&nbsp;
            </td>
            <td width="10%">&nbsp;&nbsp;       
            </td>
            <td width="20%">&nbsp;
            </td>
            <td width="20%">&nbsp;
            </td>
            <td width="30%">&nbsp;
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
            <td align="right">
                <asp:Button runat="server" class="btn btn-primary btn-lg"
                    ID="UploadButton" Text="Upload" />
                &nbsp;
            </td>
            <td colspan="2">
                <asp:FileUpload ID="FileUpload1" runat="server" Width="100%" Height="29px" />
            </td>
            <td align="left">&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <hr size="4" noshade color="blue">
            </td>
        </tr>
        <tr bgcolor="#FFFFFF">
            <td width="20%">&nbsp;                 
            </td>
            <td colspan="3" align="center">
                <!-- <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/loading2.gif"  style="display:block;" Height="192px" Width="300px"  />   -->
                <!-- <div class="progress">
                   <div id="pgb" runat="server" class="progress-bar" role="progressbar" 
                       style="width: 0%;" aria-valuenow="0" 
                       aria-valuemin="0" aria-valuemax="100">
                       <asp:Label ID="lblpgb" runat="server" Text="0%"></asp:Label>
                   </div>
                </div> -->
            </td>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <hr size="4" noshade color="blue">
            </td>
        </tr>
    </table>
    <div class="loading" align="center">
        <br />
        <h4><b>Loading. Please wait.</b></h4>
        <br />
        <img src="../Images/loading1.gif" alt="" width="600" height="500" />
    </div>
</asp:Content>

