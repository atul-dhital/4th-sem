using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace demo.Admin
{
    public partial class Dashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            string connectionString = "Data Source=ATUL\\SQLEXPRESS;Initial Catalog=demo_project;Integrated Security=True";
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT UserID, Username, Email, Role, CreatedDate FROM UsersR ORDER BY CreatedDate DESC";
                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            gvUsers.DataSource = dataTable;
                            gvUsers.DataBind();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle error
                    Response.Write($"Error loading users: {ex.Message}");
                }
            }
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteUser")
            {
                int userId = Convert.ToInt32(e.CommandArgument);
                DeleteUser(userId);
            }
            else if (e.CommandName == "EditUser")
            {
                int userId = Convert.ToInt32(e.CommandArgument);
                Response.Redirect($"EditUser.aspx?id={userId}");
            }
        }

        private void DeleteUser(int userId)
        {
            string connectionString = "Data Source=ATUL\\SQLEXPRESS;Initial Catalog=demo_project;Integrated Security=True";
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "DELETE FROM UsersR WHERE UserID = @UserID";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        command.ExecuteNonQuery();
                    }
                    LoadUsers(); // Refresh the grid
                }
                catch (Exception ex)
                {
                    // Handle error
                    Response.Write($"Error deleting user: {ex.Message}");
                }
            }
        }
    }
} 