using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.Security;

namespace demo.Admin
{
    public partial class EditUser : Page
    {
        // Use centralized connection string from Web.config
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DemoProjectDB"].ConnectionString;
        private int UserId => Session["EditUserID"] != null ? Convert.ToInt32(Session["EditUserID"]) : 0;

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

            // Check if we have a valid user ID
            if (UserId == 0)
            {
                ShowMessage("Invalid user ID. Redirecting to dashboard...", "danger");
                Response.Redirect("Dashboard.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserData();
            }
        }

        private void LoadUserData()
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    
                    // Get user details with activity counts
                    string query = @"
                        SELECT u.UserID, u.Username, u.Email, u.Role, u.CreatedDate, u.UpdatedDate,
                               (SELECT COUNT(*) FROM CalculationResults WHERE UserID = u.UserID) as CalculationCount,
                               (SELECT COUNT(*) FROM FormSubmissions WHERE UserID = u.UserID) as SubmissionCount
                        FROM UsersR u 
                        WHERE u.UserID = @UserID AND u.IsActive = 1";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", UserId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Populate form fields
                                txtUsername.Text = reader["Username"].ToString();
                                txtEmail.Text = reader["Email"].ToString();
                                ddlRole.SelectedValue = reader["Role"].ToString();
                                
                                // Display read-only information
                                lblCreatedValue.Text = Convert.ToDateTime(reader["CreatedDate"]).ToString("yyyy-MM-dd HH:mm:ss");
                                lblLastUpdatedValue.Text = reader["UpdatedDate"] == DBNull.Value 
                                    ? "Never" 
                                    : Convert.ToDateTime(reader["UpdatedDate"]).ToString("yyyy-MM-dd HH:mm:ss");
                                
                                // Display activity counts
                                lblCalculationCount.Text = reader["CalculationCount"].ToString();
                                lblSubmissionCount.Text = reader["SubmissionCount"].ToString();
                            }
                            else
                            {
                                ShowMessage("User not found or has been deactivated.", "danger");
                                Response.Redirect("Dashboard.aspx");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage($"Error loading user data: {ex.Message}", "danger");
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string newUsername = txtUsername.Text.Trim();
            string newEmail = txtEmail.Text.Trim();
            string newRole = ddlRole.SelectedValue;
            string currentUsername = Page.User.Identity.Name;

            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Check if username or email already exists for another user
                    string checkQuery = "SELECT COUNT(*) FROM UsersR WHERE (Username = @Username OR Email = @Email) AND UserID != @UserID AND IsActive = 1";
                    using (var checkCmd = new SqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@Username", newUsername);
                        checkCmd.Parameters.AddWithValue("@Email", newEmail);
                        checkCmd.Parameters.AddWithValue("@UserID", UserId);
                        
                        int duplicateCount = (int)checkCmd.ExecuteScalar();
                        if (duplicateCount > 0)
                        {
                            ShowMessage("Username or email already exists for another user.", "danger");
                            return;
                        }
                    }

                    // Get old values for logging
                    string oldValues = GetUserDetails(connection, UserId);

                    // Update user
                    string updateQuery = @"UPDATE UsersR 
                                         SET Username = @Username, Email = @Email, Role = @Role, UpdatedDate = @UpdatedDate 
                                         WHERE UserID = @UserID";
                    
                    using (var command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Username", newUsername);
                        command.Parameters.AddWithValue("@Email", newEmail);
                        command.Parameters.AddWithValue("@Role", newRole);
                        command.Parameters.AddWithValue("@UpdatedDate", DateTime.Now);
                        command.Parameters.AddWithValue("@UserID", UserId);
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        
                        if (rowsAffected > 0)
                        {
                            // Log the update
                            LogUserAction("UPDATE", UserId, $"User updated by {currentUsername}. Old: {oldValues}. New: Username={newUsername}, Email={newEmail}, Role={newRole}");
                            
                            ShowMessage("User updated successfully!", "success");
                            LoadUserData(); // Refresh the display
                        }
                        else
                        {
                            ShowMessage("Failed to update user.", "danger");
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage($"Error updating user: {ex.Message}", "danger");
                }
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string currentUsername = Page.User.Identity.Name;
            int? currentUserId = GetCurrentUserId();

            // Prevent admin from deleting themselves
            if (currentUserId == UserId)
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
                    string userDetails = GetUserDetails(connection, UserId);

                    // Soft delete user by setting IsActive = 0
                    string deleteQuery = "UPDATE UsersR SET IsActive = 0, UpdatedDate = @UpdatedDate WHERE UserID = @UserID";
                    using (var command = new SqlCommand(deleteQuery, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", UserId);
                        command.Parameters.AddWithValue("@UpdatedDate", DateTime.Now);
                        int rowsAffected = command.ExecuteNonQuery();
                        
                        if (rowsAffected > 0)
                        {
                            // Log the deletion
                            LogUserAction("DELETE", UserId, $"User deleted by {currentUsername}. Details: {userDetails}");
                            
                            ShowMessage("User deleted successfully. Redirecting to dashboard...", "success");
                            
                            // Clear session and redirect after a short delay
                            Session.Remove("EditUserID");
                            string script = "setTimeout(function() { window.location = 'Dashboard.aspx'; }, 2000);";
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", script, true);
                        }
                        else
                        {
                            ShowMessage("Failed to delete user.", "danger");
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage($"Error deleting user: {ex.Message}", "danger");
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Session.Remove("EditUserID");
            Response.Redirect("Dashboard.aspx");
        }

        private string GetUserDetails(SqlConnection connection, int userId)
        {
            string query = "SELECT Username, Email, Role FROM UsersR WHERE UserID = @UserID";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserID", userId);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return $"Username: {reader["Username"]}, Email: {reader["Email"]}, Role: {reader["Role"]}";
                    }
                }
            }
            return "Unknown";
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
            lblMessage.Text = message;
            lblMessage.CssClass = type == "success" ? "message text-success" :
                                type == "warning" ? "message text-warning" :
                                type == "danger" ? "message text-danger" : "message";
        }
    }
} 