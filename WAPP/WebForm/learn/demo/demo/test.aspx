<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="test.aspx.cs" Inherits="demo.TestPage" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Test Page</title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Test Page</h1>
        <p>Current Time: <asp:Label ID="lblTime" runat="server" /></p>
        <asp:Button ID="btnTest" runat="server" Text="Test Button" OnClick="btnTest_Click" />
        <br /><br />
        <asp:Label ID="lblMessage" runat="server" ForeColor="Green" />
    </form>
</body>
</html> 