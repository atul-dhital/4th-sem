using System;
using System.Web.Security;
using System.Web.UI;

namespace demo
{
    public partial class UserDashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Ensure user is authenticated
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserInfo();
                SetupRoleSpecificContent();
            }
        }

        private void LoadUserInfo()
        {
            // Get user information from authentication ticket
            FormsIdentity identity = (FormsIdentity)User.Identity;
            FormsAuthenticationTicket ticket = identity.Ticket;

            lblUsername.Text = identity.Name;
            lblRole.Text = ticket.UserData; // Role is stored in UserData
            lblLoginTime.Text = DateTime.Now.ToString("MMM dd, yyyy hh:mm tt");
        }

        private void SetupRoleSpecificContent()
        {
            FormsIdentity identity = (FormsIdentity)User.Identity;
            FormsAuthenticationTicket ticket = identity.Ticket;
            string role = ticket.UserData.ToLower();

            switch (role)
            {
                case "hr":
                    lblRoleSection.Text = "HR Tools";
                    pnlHR.Visible = true;
                    break;
                case "member":
                    lblRoleSection.Text = "Member Resources";
                    pnlMember.Visible = true;
                    break;
                case "user":
                    lblRoleSection.Text = "User Services";
                    pnlUser.Visible = true;
                    break;
                default:
                    lblRoleSection.Text = "General Resources";
                    pnlUser.Visible = true; // Default to user panel
                    break;
            }
        }

        protected void btnProfile_Click(object sender, EventArgs e)
        {
            // Redirect to profile page (you can create this later)
            Response.Write("<script>alert('Profile page - to be implemented');</script>");
        }

        protected void btnSettings_Click(object sender, EventArgs e)
        {
            // Redirect to settings page (you can create this later)
            Response.Write("<script>alert('Settings page - to be implemented');</script>");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // Clear authentication
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            
            // Redirect to login page
            Response.Redirect("~/login.aspx");
        }
    }
} 