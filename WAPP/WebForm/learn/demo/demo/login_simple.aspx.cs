using System;
using System.Web.UI;

namespace demo
{
    public partial class LoginSimple : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblMessage.Text = "Simple login page loaded successfully!";
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            
            if (username == "test" && password == "test")
            {
                lblMessage.Text = "Login successful! (This is a test - no database used)";
                lblMessage.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblMessage.Text = "Invalid credentials. Try username: test, password: test";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
} 