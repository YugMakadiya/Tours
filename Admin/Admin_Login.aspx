<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin_Login.aspx.cs" Inherits="Tours.Admin.Admin_Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8">
	<meta name="viewport" content="width=device-width, initial-scale=1.0">
	<meta http-equiv="X-UA-Compatible" content="ie=edge">

	<link rel="stylesheet" href="css/style.css" type="text/css" media="all" />
    <title>Admin Login</title>
</head>
<body>

<center>
<section class="w3l-login">
<div class="overlay">
<div class="wrapper">
    
    <div class="logo">
        <a class="brand-logo" href="index.html">Admin Login</a>
    </div>
    
    <div class="form-section">
        <img style="margin-bottom: 10px;" src="images/admin.png" height="68px" />
        <!-- <h3>Login</h3> -->
        <form class="signin-form" runat="server">
            <div class="form-input">
                <asp:TextBox ID="txtun" runat="server" placeholder="Username" required="" />
            </div>
            <div class="form-input">
                <asp:TextBox ID="txtpwd" runat="server" placeholder="Password" TextMode="Password" required="" />
            </div>
            <asp:Button ID="submit" runat="server" CssClass="btn btn-primary theme-button mt-4" Text="Log in" OnClick="check" />
        </form>
    </div>

</div>
</div>
</section>
</center>

</body>

</html>
