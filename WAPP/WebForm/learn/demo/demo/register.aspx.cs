using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace demo
{
    public partial class WebForm1 : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=ATUL\\SQLEXPRESS;Initial Catalog=demo_project;Integrated Security=True";
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = ddlRole.SelectedValue;

            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

       
                    if (role == "Admin")
                    {
                        lblMessage.Text = "Registration as Admin is not allowed.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                 
                    string checkUserQuery = "SELECT COUNT(*) FROM UsersR WHERE Username = @Username";
                    using (var checkCmd = new SqlCommand(checkUserQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@Username", username);
                        int userExists = (int)checkCmd.ExecuteScalar();
                        if (userExists > 0)
                        {
                            lblMessage.Text = "Username already exists. Please choose another.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                    }

                    string query = "INSERT INTO UsersR (Username, Password, Role) VALUES (@Username, @Password, @Role)";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password); 
                        command.Parameters.AddWithValue("@Role", role);
                        command.ExecuteNonQuery();
                    }
                    lblMessage.Text = "User registered successfully!";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
    }
}