using System;
using System.Configuration;
using System.Data.SqlClient;

namespace demo
{
    public partial class Form : System.Web.UI.Page
    {
        // Use centralized connection string from Web.config
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DemoProjectDB"].ConnectionString;

        protected void Btnlogin_click(object sender, EventArgs e)
        {
            string firstNumber = TextBox1.Text;
            string lastName = TextBox2.Text;

            // Get current user ID if authenticated
            int? currentUserId = GetCurrentUserId();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Save to FormSubmissions table in unified database
                    string query = @"INSERT INTO FormSubmissions (UserID, FirstNumber, LastName, SubmittedDate) 
                                   VALUES (@UserID, @FirstNumber, @LastName, @SubmittedDate);
                                   SELECT SCOPE_IDENTITY();";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", (object)currentUserId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@FirstNumber", firstNumber ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@LastName", lastName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@SubmittedDate", DateTime.Now);
                        
                        conn.Open();
                        int submissionId = Convert.ToInt32(cmd.ExecuteScalar());
                        lblMessage.Text = $"Data submitted successfully! Submission ID: {submissionId}";
                        lblMessage.CssClass = "text-success";

                        // Log the action
                        LogUserAction("INSERT", submissionId, $"Form submission: FirstNumber={firstNumber}, LastName={lastName}");
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.CssClass = "text-danger";
            }
        }

        private int? GetCurrentUserId()
        {
            if (Page.User?.Identity?.IsAuthenticated == true)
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
                        command.Parameters.AddWithValue("@TableName", "FormSubmissions");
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
    }
}
