using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace demo
{
    public partial class DataBase : Page
    {
        // Use centralized connection string from Web.config
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DemoProjectDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    Label1.Text = "✅ Database connection successful!<br/>";
                    Label1.Text += $"Connected to: demo_project database<br/>";
                    Label1.Text += $"Server: {connection.DataSource}<br/>";
                    Label1.Text += $"Connection Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                    Label1.CssClass = "text-success";
                }
                catch (Exception ex)
                {
                    Label1.Text = $"❌ Database connection failed!<br/>Error: {ex.Message}";
                    Label1.CssClass = "text-danger";
                }
            }
        }
    }
}