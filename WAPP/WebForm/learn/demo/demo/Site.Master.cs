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
                if (Page.User.Identity.IsAuthenticated)
                {
                    string username = Page.User.Identity.Name;
                    string role = ((FormsIdentity)Page.User.Identity).Ticket.UserData;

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