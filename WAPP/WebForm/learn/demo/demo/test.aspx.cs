using System;
using System.Web.UI;

namespace demo
{
    public partial class TestPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }

        protected void btnTest_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Test button clicked successfully! ASP.NET is working.";
        }
    }
} 