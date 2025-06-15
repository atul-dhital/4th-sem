<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RoleBasedRegister.aspx.cs" Inherits="demo.RoleBasedRegister" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <title>Role Based Registration</title>
</head>
<body class="container">
    <form id="form1" runat="server">
        <div>
            <h2>Role Based Registration</h2>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" />
            <table>
                <tr>
                    <td><asp:Label ID="lblUsername" runat="server" Text="Username:" AssociatedControlID="txtUsername" /></td>
                    <td><asp:TextBox ID="txtUsername" runat="server" /></td>
                    <td><asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername" ErrorMessage="Username is required." ForeColor="Red" Display="Dynamic" /></td>
                </tr>
                <tr>
                    <td><asp:Label ID="lblPassword" runat="server" Text="Password:" AssociatedControlID="txtPassword" /></td>
                    <td><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /></td>
                    <td><asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Password is required." ForeColor="Red" Display="Dynamic" /></td>
                </tr>
                <tr>
                    <td><asp:Label ID="lblEmail" runat="server" Text="Email:" AssociatedControlID="txtEmail" /></td>
                    <td><asp:TextBox ID="txtEmail" runat="server" /></td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email is required." ForeColor="Red" Display="Dynamic" />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Invalid email format." ForeColor="Red" Display="Dynamic" ValidationExpression="^\w+@[a-zA-Z_]+?\.[a-zA-Z]{2,3}$" />
                    </td>
                </tr>
                <tr>
                    <td><asp:Label ID="lblRole" runat="server" Text="Role:" AssociatedControlID="ddlRole" /></td>
                    <td>
                        <asp:DropDownList ID="ddlRole" runat="server">
                            <asp:ListItem Text="Select Role" Value="" />
                            <asp:ListItem Text="User" Value="User" />
                            <asp:ListItem Text="Admin" Value="Admin" />
                            <asp:ListItem Text="Manager" Value="Manager" />
                        </asp:DropDownList>
                    </td>
                    <td><asp:RequiredFieldValidator ID="rfvRole" runat="server" ControlToValidate="ddlRole" InitialValue="" ErrorMessage="Role is required." ForeColor="Red" Display="Dynamic" /></td>
                </tr>
                <tr>
                    <td colspan="3" style="text-align:center;">
                        <asp:Button ID="btnRegister" runat="server" Text="Register" OnClick="btnRegister_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
