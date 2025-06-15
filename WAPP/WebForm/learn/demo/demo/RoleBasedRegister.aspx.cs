using System;
using System.Web.UI;

namespace demo
{
    public partial class RoleBasedRegister : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Any initialization logic if needed
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;
                string email = txtEmail.Text.Trim();
                string role = ddlRole.SelectedValue;

                // Here you would typically save the user to a database.
                // For demonstration, we'll just show a success message.

                // Example: SaveUser(username, password, email, role);

                // Show a simple success message (could be a label or redirect)
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Registration successful for user: " + username + " with role: " + role + "');", true);

                // Optionally, clear the form fields
                txtUsername.Text = string.Empty;
                txtPassword.Text = string.Empty;
                txtEmail.Text = string.Empty;
                ddlRole.SelectedIndex = 0;
            }
        }

        // Example method for saving user (not implemented)
        // private void SaveUser(string username, string password, string email, string role)
        // {
        //     // Implement user saving logic here
        // }
    }
}
