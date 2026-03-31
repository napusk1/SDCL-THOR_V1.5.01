<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SignInPage.aspx.vb" Inherits="SignInPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>
        <asp:Literal ID="MainTitle" runat="server" Text="<%$ AppSettings:title %>" />
    </title>
    <link rel="icon" href="../images/logo.png" type="image/x-icon">

    <script type="text/javascript" src="../sweet_alert/jquery.min.js"></script>
    <script type="text/javascript" src="../sweet_alert/sweetalert.min.js"></script>





    <meta name="viewport" content="width=device-width, initial-scale=1">
    <style>
        body {
            font-family: Arial, Helvetica, sans-serif;
        }

        form {
            border: 3px solid #D3D3D3;
        }

        input[type=text], input[type=password] {
            width: 100%;
            padding: 12px 20px;
            margin: 8px 0;
            display: inline-block;
            border: 1px solid #ccc;
            box-sizing: border-box;
        }

        .ErrorControl {
            border-color: Red !important;
        }

        button:hover {
            opacity: 0.8;
        }

        .cnbtn {
            color: black;
            padding: 14px 20px;
            margin: 8px 0;
            border: 1;
            cursor: pointer;
            width: 49%;
        }

        .lgnbtn {
            color: black;
            padding: 14px 20px;
            margin: 8px 0;
            border: 1;
            cursor: pointer;
            width: 50%;
        }

        .lgnbtn_usm {
            background-color: #00CCFF;
            color: white;
            padding: 14px 20px;
            margin: 8px 120px;
            border: none;
            cursor: pointer;
            width: 50%;
        }

        .imgcontainer {
            text-align: center;
            margin: 24px 0 12px 0;
        }

        .version {
            text-align: center;
            margin: 0 200px 0 0;
        }

        img.avatar {
            width: 40%;
            border-radius: 50%;
        }

        .container {
            padding: 16px;
        }

        span.psw {
            float: right;
            padding-top: 16px;
        }

        /* Change styles for span and cancel button on extra small screens */
        @media screen and (max-width: 300px) {
            span.psw {
                display: block;
                float: none;
            }

            .cnbtn {
                width: 100%;
            }
        }

        html, body {
            max-width: 100%;
            overflow-x: hidden;
        }

        .frmalg {
            margin: auto;
            width: 40%;
        }

        .center {
            display: block;
            margin-left: auto;
            margin-right: auto;
        }

        .text-warning {
            color: #FF3333 !important
        }

        * {
            text-shadow: none !important;
            box-shadow: none !important
        }

        * {
            box-sizing: border-box
        }
    </style>

</head>
<body style="background-color: #F5F5F5;">

    <img src="images/logo-gsb.gif" class="center" width="451" height="142"></img>
    <br>
    <form id="form1" runat="server" class="frmalg">

        <div class="container">
            <center>
                <h2><span lang="TH">ระบบงานคำนวณอัตราดอกเบี้ย </span><span>THOR <span lang="TH"><br>นำเข้า </span>CBS</span> </h2>
            </center>
            ชื่อผู้เข้าใช้งาน
            <asp:TextBox runat="server" ID="txtU" placeholder="ไม่ต้องระบุ @gsb.or.th" autocomplete="off"></asp:TextBox>
            <asp:RequiredFieldValidator ID="valuser" ControlToValidate="txtU" runat="server" />
            <label for="psw">รหัสผ่าน</label>
            <asp:TextBox runat="server" ID="txtp" TextMode="Password" autocomplete="off"></asp:TextBox>
            <asp:RequiredFieldValidator ID="valpass" ControlToValidate="txtp" runat="server" />
            <asp:Button runat="server" ID="btn_Login" CssClass="lgnbtn" Text="เข้าสู่ระบบ" Font-Size="Medium" />
            <asp:Button runat="server" ID="btn_cancel" Text="ยกเลิก" class="cnbtn" Font-Size="Medium" />
            <span class="text-warning">
                <asp:Label ID="LblShowError" runat="server"></asp:Label>
                <br />
            </span>
            <br />
            <center>
            <b> <a href="/USM/THOR_GSB-USM_1.0.pdf" target="_blank">คู่มือใช้งานระบบ</a></b></center>
            <div style="margin-left: auto; margin-right: -580px; text-align: center;">
                <br />
                <asp:Label ID="lblVersion" runat="server" CssClass="version" Text="Label"></asp:Label>
            </div>
        </div>
    </form>
    <script type="text/javascript">
        function WebForm_OnSubmit() {
            if (typeof (ValidatorOnSubmit) == "function" && ValidatorOnSubmit() == false) {
                for (var i in Page_Validators) {
                    try {
                        var control = document.getElementById(Page_Validators[i].controltovalidate);
                        if (!Page_Validators[i].isvalid) {
                            control.className = "ErrorControl";
                        } else {
                            control.className = "";
                        }
                    } catch (e) { }
                }
                return false;
            }
            return true;
        }
    </script>
</body>
</html>

