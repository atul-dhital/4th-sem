<%@ Page Title="Teacher Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="demo.Teacher.Dashboard" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Teacher Dashboard</h2>
    
    <div class="dashboard-section">
        <h3>My Classes</h3>
        <asp:GridView ID="gvClasses" runat="server" AutoGenerateColumns="False" 
            CssClass="grid-view">
            <Columns>
                <asp:BoundField DataField="ClassID" HeaderText="Class ID" />
                <asp:BoundField DataField="ClassName" HeaderText="Class Name" />
                <asp:BoundField DataField="Schedule" HeaderText="Schedule" />
                <asp:BoundField DataField="Students" HeaderText="Number of Students" />
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkViewClass" runat="server" CommandName="ViewClass" 
                            CommandArgument='<%# Eval("ClassID") %>' Text="View Details" CssClass="btn-view" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div class="dashboard-section">
        <h3>Recent Announcements</h3>
        <asp:Repeater ID="rptAnnouncements" runat="server">
            <ItemTemplate>
                <div class="announcement">
                    <h4><%# Eval("Title") %></h4>
                    <p><%# Eval("Content") %></p>
                    <small>Posted on: <%# Eval("PostedDate", "{0:MM/dd/yyyy}") %></small>
                </div>
            </ItemTemplate>
        </asp:Repeater>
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
        .btn-view {
            padding: 0.25rem 0.5rem;
            border-radius: 4px;
            text-decoration: none;
            background-color: #28a745;
            color: white;
        }
        .btn-view:hover {
            background-color: #218838;
        }
        .announcement {
            padding: 1rem;
            margin-bottom: 1rem;
            background-color: #f8f9fa;
            border-radius: 4px;
        }
        .announcement h4 {
            margin: 0 0 0.5rem 0;
            color: #007bff;
        }
        .announcement p {
            margin: 0 0 0.5rem 0;
        }
        .announcement small {
            color: #6c757d;
        }
    </style>
</asp:Content> 