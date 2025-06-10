using System;
using System.Data.SqlClient;

namespace demo
{
    public partial class Form : System.Web.UI.Page
    {
        protected void Btnlogin_click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=ATUL\\SQLEXPRESS;Initial Catalog=number_save;Integrated Security=True";
            string firstNumber = TextBox1.Text;
            string lastName = TextBox2.Text;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Users (FirstNumber, LastName) VALUES (@FirstNumber, @LastName)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FirstNumber", firstNumber);
                        cmd.Parameters.AddWithValue("@LastName", lastName);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        lblMessage.Text = "Data submitted successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.CssClass = "text-danger";
            }
        }
    }
}
