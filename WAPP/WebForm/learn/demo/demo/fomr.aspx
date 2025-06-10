<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="fomr.aspx.cs" Inherits="demo.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Label">First number</asp:Label><asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <asp:Label ID="Label2" runat="server" Text="Label">Last Name</asp:Label><input id="Text1" type="text" />
            <asp:Button ID="login" runat="server" Text="Submit" onclikc="btnlogin_click" />
            <label id="lblMessage"></label>
        </div>
    </form>
</body>
</html>
