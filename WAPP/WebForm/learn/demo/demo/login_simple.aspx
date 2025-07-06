<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login_simple.aspx.cs" Inherits="demo.LoginSimple" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Simple Login Test</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Simple Login Test</h2>
        <p>Username: <asp:TextBox ID="txtUsername" runat="server" /></p>
        <p>Password: <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /></p>
        <p><asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" /></p>
        <p><asp:Label ID="lblMessage" runat="server" ForeColor="Red" /></p>
    </form>
</body>
</html> 