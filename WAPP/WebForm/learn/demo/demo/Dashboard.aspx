<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="demo.Admin.Dashboard" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Admin Dashboard</h2>
    
    <div class="dashboard-section">
        <h3>User Management</h3>
        <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" 
            CssClass="grid-view" OnRowCommand="gvUsers_RowCommand">
            <Columns>
                <asp:BoundField DataField="UserID" HeaderText="ID" />
                <asp:BoundField DataField="Username" HeaderText="Username" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Role" HeaderText="Role" />
                <asp:BoundField DataField="CreatedDate" HeaderText="Created Date" DataFormatString="{0:MM/dd/yyyy}" />
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditUser" 
                            CommandArgument='<%# Eval("UserID") %>' Text="Edit" CssClass="btn-edit" />
                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteUser" 
                            CommandArgument='<%# Eval("UserID") %>' Text="Delete" CssClass="btn-delete"
                            OnClientClick="return confirm('Are you sure you want to delete this user?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <style>
        .dashboard-section {
            margin-bottom: 2rem;
            padding: 1rem;
            background-color: white;
            border-radius: 4px;
            box-shadow: 0 1px 3px rgba(0,0,0,0.1);
        }
        .grid-view {
            width: 100%;
            border-collapse: collapse;
            margin-top: 1rem;
        }
        .grid-view th {
            background-color: #f8f9fa;
            padding: 0.75rem;
            text-align: left;
            border-bottom: 2px solid #dee2e6;
        }
        .grid-view td {
            padding: 0.75rem;
            border-bottom: 1px solid #dee2e6;
        }
        .btn-edit, .btn-delete {
            padding: 0.25rem 0.5rem;
            border-radius: 4px;
            text-decoration: none;
            margin-right: 0.5rem;
        }
        .btn-edit {
            background-color: #007bff;
            color: white;
        }
        .btn-delete {
            background-color: #dc3545;
            color: white;
        }
        .btn-edit:hover {
            background-color: #0056b3;
        }
        .btn-delete:hover {
            background-color: #c82333;
        }
    </style>
</asp:Content> 