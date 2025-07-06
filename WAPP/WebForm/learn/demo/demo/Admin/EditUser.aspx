<%@ Page Title="Edit User" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EditUser.aspx.cs" Inherits="demo.Admin.EditUser" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="edit-user-container">
        <h2>Edit User</h2>
        
        <div class="form-section">
            <div class="form-group">
                <asp:Label ID="lblUsername" runat="server" Text="Username:" AssociatedControlID="txtUsername" CssClass="form-label" />
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvUsername" runat="server" 
                    ControlToValidate="txtUsername"
                    ErrorMessage="Username is required"
                    CssClass="text-danger"
                    Display="Dynamic" />
            </div>

            <div class="form-group">
                <asp:Label ID="lblEmail" runat="server" Text="Email:" AssociatedControlID="txtEmail" CssClass="form-label" />
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" 
                    ControlToValidate="txtEmail"
                    ErrorMessage="Email is required"
                    CssClass="text-danger"
                    Display="Dynamic" />
                <asp:RegularExpressionValidator ID="revEmail" runat="server"
                    ControlToValidate="txtEmail"
                    ValidationExpression="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
                    ErrorMessage="Please enter a valid email address"
                    CssClass="text-danger"
                    Display="Dynamic" />
            </div>

            <div class="form-group">
                <asp:Label ID="lblRole" runat="server" Text="Role:" AssociatedControlID="ddlRole" CssClass="form-label" />
                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control">
                    <asp:ListItem Text="Select Role" Value="" />
                    <asp:ListItem Text="User" Value="User" />
                    <asp:ListItem Text="Member" Value="Member" />
                    <asp:ListItem Text="Teacher" Value="Teacher" />
                    <asp:ListItem Text="HR" Value="HR" />
                    <asp:ListItem Text="Admin" Value="Admin" />
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvRole" runat="server" 
                    ControlToValidate="ddlRole"
                    ErrorMessage="Please select a role"
                    CssClass="text-danger"
                    Display="Dynamic" />
            </div>

            <div class="form-group">
                <asp:Label ID="lblCreatedDate" runat="server" Text="Created Date:" CssClass="form-label" />
                <asp:Label ID="lblCreatedValue" runat="server" CssClass="form-control-plaintext" />
            </div>

            <div class="form-group">
                <asp:Label ID="lblLastUpdated" runat="server" Text="Last Updated:" CssClass="form-label" />
                <asp:Label ID="lblLastUpdatedValue" runat="server" CssClass="form-control-plaintext" />
            </div>

            <div class="form-actions">
                <asp:Button ID="btnUpdate" runat="server" Text="Update User" OnClick="btnUpdate_Click" CssClass="btn btn-primary" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" CssClass="btn btn-secondary" CausesValidation="false" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete User" OnClick="btnDelete_Click" CssClass="btn btn-danger" CausesValidation="false"
                    OnClientClick="return confirm('Are you sure you want to delete this user? This action cannot be undone.');" />
            </div>

            <asp:Label ID="lblMessage" runat="server" CssClass="message" />
        </div>

        <div class="user-stats">
            <h3>User Activity</h3>
            <div class="stats-grid">
                <div class="stat-item">
                    <strong>Calculations:</strong> <asp:Label ID="lblCalculationCount" runat="server" />
                </div>
                <div class="stat-item">
                    <strong>Form Submissions:</strong> <asp:Label ID="lblSubmissionCount" runat="server" />
                </div>
            </div>
        </div>
    </div>

    <style>
        .edit-user-container {
            max-width: 600px;
            margin: 0 auto;
            padding: 20px;
        }
        .form-section {
            background: #f8f9fa;
            padding: 20px;
            border-radius: 5px;
            margin-bottom: 20px;
        }
        .form-group {
            margin-bottom: 15px;
        }
        .form-label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
        }
        .form-control {
            width: 100%;
            padding: 8px;
            border: 1px solid #ddd;
            border-radius: 4px;
            box-sizing: border-box;
        }
        .form-control-plaintext {
            padding: 8px 0;
            color: #6c757d;
        }
        .form-actions {
            margin-top: 20px;
        }
        .btn {
            padding: 10px 20px;
            margin-right: 10px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            text-decoration: none;
        }
        .btn-primary { background-color: #007bff; color: white; }
        .btn-secondary { background-color: #6c757d; color: white; }
        .btn-danger { background-color: #dc3545; color: white; }
        .btn:hover { opacity: 0.8; }
        .message {
            display: block;
            margin-top: 15px;
            padding: 10px;
            border-radius: 4px;
        }
        .text-success { color: #28a745; background-color: #d4edda; border: 1px solid #c3e6cb; }
        .text-danger { color: #dc3545; background-color: #f8d7da; border: 1px solid #f5c6cb; }
        .text-warning { color: #856404; background-color: #fff3cd; border: 1px solid #ffeaa7; }
        .user-stats {
            background: #e9ecef;
            padding: 15px;
            border-radius: 5px;
        }
        .stats-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 15px;
        }
        .stat-item {
            padding: 10px;
            background: white;
            border-radius: 3px;
        }
    </style>
</asp:Content> 