using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Text.RegularExpressions;

namespace demo
{
    public partial class Register : Page
    {
        // Use centralized connection string from Web.config
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DemoProjectDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Clear any previous messages
                lblMessage.Text = string.Empty;
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string email = txtEmail.Text.Trim();
            string role = ddlRole.SelectedValue;

            // Validate password strength
            if (!IsPasswordStrong(password))
            {
                lblMessage.Text = "Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one number, and one special character.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Check if username exists (using improved query)
                    string checkUserQuery = "SELECT COUNT(*) FROM UsersR WHERE (Username = @Username OR Email = @Email) AND IsActive = 1";
                    using (var checkCmd = new SqlCommand(checkUserQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@Username", username);
                        checkCmd.Parameters.AddWithValue("@Email", email);
                        int userExists = (int)checkCmd.ExecuteScalar();
                        if (userExists > 0)
                        {
                            lblMessage.Text = "Username or email already exists. Please choose another.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                    }

                    // Hash the password (in a real application, use a proper password hashing algorithm)
                    string hashedPassword = HashPassword(password);

                    // Insert new user with improved query
                    string query = @"INSERT INTO UsersR (Username, Password, Email, Role, CreatedDate, IsActive) 
                                   VALUES (@Username, @Password, @Email, @Role, @CreatedDate, @IsActive);
                                   SELECT SCOPE_IDENTITY();";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", hashedPassword);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Role", role);
                        command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                        command.Parameters.AddWithValue("@IsActive", true);
                        
                        int newUserId = Convert.ToInt32(command.ExecuteScalar());
                        
                        // Log the registration (optional)
                        LogUserAction("INSERT", newUserId, $"New user registered: {username} with role: {role}");
                    }

                    // Show success message and redirect to login page
                    lblMessage.Text = "Registration successful! Redirecting to login page...";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    
                    // Add JavaScript to redirect after a short delay
                    string script = "setTimeout(function() { window.location = 'login.aspx'; }, 2000);";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", script, true);
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        private bool IsPasswordStrong(string password)
        {
            // Password must be at least 8 characters long and contain at least one uppercase letter,
            // one lowercase letter, one number, and one special character
            var regex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");
            return regex.IsMatch(password);
        }

        private string HashPassword(string password)
        {
            // In a real application, use a proper password hashing algorithm like BCrypt or PBKDF2
            // This is just a simple example
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }

        private void LogUserAction(string operation, int userId, string details)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string logQuery = @"INSERT INTO AuditLog (TableName, Operation, RecordID, UserID, NewValues, Timestamp) 
                                      VALUES (@TableName, @Operation, @RecordID, @UserID, @NewValues, @Timestamp)";
                    
                    using (var command = new SqlCommand(logQuery, connection))
                    {
                        command.Parameters.AddWithValue("@TableName", "UsersR");
                        command.Parameters.AddWithValue("@Operation", operation);
                        command.Parameters.AddWithValue("@RecordID", userId);
                        command.Parameters.AddWithValue("@UserID", DBNull.Value); // No user context during registration
                        command.Parameters.AddWithValue("@NewValues", details);
                        command.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Log silently fails - don't break registration process
            }
        }

        private void ClearForm()
        {
            txtUsername.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
            txtEmail.Text = string.Empty;
            ddlRole.SelectedIndex = 0;
        }
    }
}