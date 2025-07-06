using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;

namespace demo.Admin
{
    public partial class Dashboard : Page
    {
        // Use centralized connection string from Web.config
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DemoProjectDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Ensure user is authenticated and has Admin role
            if (!Page.User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            string userRole = ((FormsIdentity)Page.User.Identity).Ticket.UserData;
            if (userRole?.ToLower() != "admin")
            {
                Response.Redirect("~/UserDashboard.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    // Improved query to show only active users with better sorting
                    string query = @"SELECT UserID, Username, Email, Role, CreatedDate, 
                                   CASE WHEN UpdatedDate IS NOT NULL THEN UpdatedDate ELSE CreatedDate END as LastModified
                                   FROM UsersR 
                                   WHERE IsActive = 1 
                                   ORDER BY CreatedDate DESC";
                    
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
                    // Better error handling
                    ShowMessage($"Error loading users: {ex.Message}", "danger");
                }
            }
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);
            
            if (e.CommandName == "DeleteUser")
            {
                DeleteUser(userId);
            }
            else if (e.CommandName == "EditUser")
            {
                // Store user ID in session and redirect to edit page
                Session["EditUserID"] = userId;
                Response.Redirect("EditUser.aspx");
            }
            else if (e.CommandName == "ViewUser")
            {
                // New command to view user details
                ViewUserDetails(userId);
            }
        }

        private void DeleteUser(int userId)
        {
            // Get current admin user info for logging
            string currentUsername = Page.User.Identity.Name;
            int? currentUserId = GetCurrentUserId();

            // Prevent admin from deleting themselves
            if (currentUserId == userId)
            {
                ShowMessage("You cannot delete your own account.", "warning");
                return;
            }

            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    
                    // Get user details before deletion for logging
                    string getUserQuery = "SELECT Username, Email, Role FROM UsersR WHERE UserID = @UserID";
                    string userDetails = "";
                    
                    using (var getUserCmd = new SqlCommand(getUserQuery, connection))
                    {
                        getUserCmd.Parameters.AddWithValue("@UserID", userId);
                        using (var reader = getUserCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userDetails = $"Username: {reader["Username"]}, Email: {reader["Email"]}, Role: {reader["Role"]}";
                            }
                        }
                    }

                    // Soft delete user by setting IsActive = 0
                    string deleteQuery = "UPDATE UsersR SET IsActive = 0, UpdatedDate = @UpdatedDate WHERE UserID = @UserID";
                    using (var command = new SqlCommand(deleteQuery, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        command.Parameters.AddWithValue("@UpdatedDate", DateTime.Now);
                        int rowsAffected = command.ExecuteNonQuery();
                        
                        if (rowsAffected > 0)
                        {
                            // Log the deletion
                            LogUserAction("DELETE", userId, $"User deleted by {currentUsername}. Details: {userDetails}");
                            
                            ShowMessage("User deleted successfully.", "success");
                            LoadUsers(); // Refresh the grid
                        }
                        else
                        {
                            ShowMessage("Failed to delete user. User may not exist.", "danger");
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage($"Error deleting user: {ex.Message}", "danger");
                }
            }
        }

        private void ViewUserDetails(int userId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = @"SELECT Username, Email, Role, CreatedDate, UpdatedDate, 
                                   (SELECT COUNT(*) FROM CalculationResults WHERE UserID = @UserID) as CalculationCount,
                                   (SELECT COUNT(*) FROM FormSubmissions WHERE UserID = @UserID) as SubmissionCount
                                   FROM UsersR WHERE UserID = @UserID";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string details = $@"
                                    Username: {reader["Username"]}<br/>
                                    Email: {reader["Email"]}<br/>
                                    Role: {reader["Role"]}<br/>
                                    Created: {reader["CreatedDate"]}<br/>
                                    Last Updated: {(reader["UpdatedDate"] == DBNull.Value ? "Never" : reader["UpdatedDate"].ToString())}<br/>
                                    Calculations: {reader["CalculationCount"]}<br/>
                                    Form Submissions: {reader["SubmissionCount"]}
                                ";
                                
                                // Show details in a client-side alert (in real app, use a modal)
                                string script = $"alert('User Details:\\n{details.Replace("<br/>", "\\n").Replace("'", "\\'")}');";
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "userDetails", script, true);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage($"Error loading user details: {ex.Message}", "danger");
                }
            }
        }

        private void LogUserAction(string operation, int recordId, string details)
        {
            try
            {
                int? currentUserId = GetCurrentUserId();
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string logQuery = @"INSERT INTO AuditLog (TableName, Operation, RecordID, UserID, NewValues, Timestamp) 
                                      VALUES (@TableName, @Operation, @RecordID, @UserID, @NewValues, @Timestamp)";
                    
                    using (var command = new SqlCommand(logQuery, connection))
                    {
                        command.Parameters.AddWithValue("@TableName", "UsersR");
                        command.Parameters.AddWithValue("@Operation", operation);
                        command.Parameters.AddWithValue("@RecordID", recordId);
                        command.Parameters.AddWithValue("@UserID", (object)currentUserId ?? DBNull.Value);
                        command.Parameters.AddWithValue("@NewValues", details);
                        command.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Log silently fails - don't break the main operation
            }
        }

        private int? GetCurrentUserId()
        {
            if (Page.User.Identity.IsAuthenticated)
            {
                string username = Page.User.Identity.Name;
                using (var connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        string query = "SELECT UserID FROM UsersR WHERE Username = @Username AND IsActive = 1";
                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            object result = command.ExecuteScalar();
                            return result != null ? (int?)Convert.ToInt32(result) : null;
                        }
                    }
                    catch
                    {
                        return null;
                    }
                }
            }
            return null;
        }

        private void ShowMessage(string message, string type)
        {
            // You can implement this to show Bootstrap alerts or other notification systems
            // For now, we'll use a simple approach
            string cssClass = type == "success" ? "text-success" : 
                            type == "warning" ? "text-warning" : 
                            type == "danger" ? "text-danger" : "text-info";
            
            string script = $"alert('{message.Replace("'", "\\'")}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "message", script, true);
        }

        protected void btnAddUser_Click(object sender, EventArgs e)
        {
            // Redirect to add new user page
            Response.Redirect("AddUser.aspx");
        }

        protected void gvUsers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Get current user info to prevent self-deletion
                string currentUsername = Page.User.Identity.Name;
                DataRowView drv = (DataRowView)e.Row.DataItem;
                string rowUsername = drv["Username"].ToString();
                
                // Find the delete button and disable it if it's the current user
                LinkButton deleteButton = (LinkButton)e.Row.FindControl("lnkDelete");
                if (deleteButton != null && rowUsername == currentUsername)
                {
                    deleteButton.Enabled = false;
                    deleteButton.Text = "Cannot Delete Self";
                    deleteButton.CssClass += " disabled";
                }
            }
        }
    }
} 