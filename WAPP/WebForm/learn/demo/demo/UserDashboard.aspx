<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserDashboard.aspx.cs" Inherits="demo.UserDashboard" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="dashboard-header">
        <h2>Welcome, <asp:Label ID="lblUsername" runat="server" />!</h2>
        <p>Role: <asp:Label ID="lblRole" runat="server" CssClass="role-badge" /></p>
    </div>
    
    <div class="dashboard-content">
        <div class="dashboard-section">
            <h3>Quick Actions</h3>
            <div class="action-buttons">
                <asp:Button ID="btnProfile" runat="server" Text="View Profile" CssClass="btn btn-primary" OnClick="btnProfile_Click" />
                <asp:Button ID="btnSettings" runat="server" Text="Settings" CssClass="btn btn-secondary" OnClick="btnSettings_Click" />
                <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn btn-danger" OnClick="btnLogout_Click" />
            </div>
        </div>

        <div class="dashboard-section">
            <h3>Recent Activity</h3>
            <div class="activity-feed">
                <p>Welcome to your dashboard! This is your personal workspace.</p>
                <p>Login Time: <asp:Label ID="lblLoginTime" runat="server" /></p>
            </div>
        </div>

        <div class="dashboard-section" id="roleSpecificSection" runat="server">
            <h3><asp:Label ID="lblRoleSection" runat="server" /></h3>
            <div class="role-content">
                <asp:Panel ID="pnlHR" runat="server" Visible="false">
                    <p>HR Dashboard - Manage employee records, recruitment, and HR policies.</p>
                    <ul>
                        <li>Employee Management</li>
                        <li>Recruitment</li>
                        <li>Performance Reviews</li>
                    </ul>
                </asp:Panel>
                
                <asp:Panel ID="pnlMember" runat="server" Visible="false">
                    <p>Member Dashboard - Access member resources and community features.</p>
                    <ul>
                        <li>Member Directory</li>
                        <li>Events</li>
                        <li>Resources</li>
                    </ul>
                </asp:Panel>
                
                <asp:Panel ID="pnlUser" runat="server" Visible="false">
                    <p>User Dashboard - Manage your account and access available services.</p>
                    <ul>
                        <li>Account Settings</li>
                        <li>Service Requests</li>
                        <li>Support</li>
                    </ul>
                </asp:Panel>
            </div>
        </div>
    </div>

    <style>
        .dashboard-header {
            background-color: #f8f9fa;
            padding: 2rem;
            border-radius: 8px;
            margin-bottom: 2rem;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }
        
        .dashboard-header h2 {
            margin: 0 0 0.5rem 0;
            color: #333;
        }
        
        .role-badge {
            background-color: #007bff;
            color: white;
            padding: 0.25rem 0.75rem;
            border-radius: 1rem;
            font-size: 0.875rem;
            font-weight: bold;
        }
        
        .dashboard-content {
            display: grid;
            gap: 2rem;
        }
        
        .dashboard-section {
            background-color: white;
            padding: 1.5rem;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
            border-left: 4px solid #007bff;
        }
        
        .dashboard-section h3 {
            margin-top: 0;
            color: #333;
            border-bottom: 2px solid #e9ecef;
            padding-bottom: 0.5rem;
        }
        
        .action-buttons {
            display: flex;
            gap: 1rem;
            flex-wrap: wrap;
        }
        
        .btn {
            padding: 0.75rem 1.5rem;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            text-decoration: none;
            font-weight: 500;
            transition: background-color 0.3s;
        }
        
        .btn-primary {
            background-color: #007bff;
            color: white;
        }
        
        .btn-primary:hover {
            background-color: #0056b3;
        }
        
        .btn-secondary {
            background-color: #6c757d;
            color: white;
        }
        
        .btn-secondary:hover {
            background-color: #545b62;
        }
        
        .btn-danger {
            background-color: #dc3545;
            color: white;
        }
        
        .btn-danger:hover {
            background-color: #c82333;
        }
        
        .activity-feed {
            color: #666;
            line-height: 1.6;
        }
        
        .role-content ul {
            padding-left: 1.5rem;
        }
        
        .role-content li {
            margin-bottom: 0.5rem;
            color: #666;
        }
        
        @media (max-width: 768px) {
            .action-buttons {
                flex-direction: column;
            }
            
            .btn {
                text-align: center;
            }
        }
    </style>
</asp:Content> 