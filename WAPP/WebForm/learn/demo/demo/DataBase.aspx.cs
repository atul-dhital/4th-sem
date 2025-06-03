using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace demo
{
    public partial class DataBase : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string connectionString = "Data Source=ATUL\\SQLEXPRESS;Initial Catalog=demoDatabase;Integrated Security=True";
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    label1.Text = "Database connection successful!";
                }
                catch (Exception)
                {
                    label1.Text = "Database connection failed!";
                }
            }
        }
    }
}