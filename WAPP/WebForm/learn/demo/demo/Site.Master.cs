using System;
using System.Web.UI;
using System.Web.Security;

namespace demo
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (User.Identity.IsAuthenticated)
                {
                    string username = User.Identity.Name;
                    string role = ((FormsIdentity)User.Identity).Ticket.UserData;

                    lblUserName.Text = username;
                    lblUserRole.Text = role;
                    lblWelcomeName.Text = username;
                    lblWelcomeRole.Text = role;
                }
                else
                {
                    Response.Redirect("~/login.aspx");
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("~/login.aspx");
        }
    }
}