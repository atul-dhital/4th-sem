using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.Security;

namespace demo
{
    public partial class Login : Page
    {
        // Use centralized connection string from Web.config
        //private readonly string connectionString = ConfigurationManager.ConnectionStrings["DemoProjectDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Clear any previous messages
                lblMessage.Text = string.Empty;

                // If user is already logged in, redirect to appropriate dashboard
                if (Page.User.Identity.IsAuthenticated)
                {
                    RedirectToDashboard();
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Temporary simple login for testing
            if (username == "admin" && password == "admin")
            {
                lblMessage.Text = "Login successful! (Temporary test mode)";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                return;
            }
            else
            {
                lblMessage.Text = "Invalid username or password. Try admin/admin for test.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            /*using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Get user details including role (improved query with IsActive check)
                    string query = "SELECT UserID, Username, Password, Role FROM UsersR WHERE Username = @Username AND IsActive = 1";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedPassword = reader["Password"].ToString();
                                string role = reader["Role"].ToString();
                                int userId = Convert.ToInt32(reader["UserID"]);

                                // Verify password (in a real application, use proper password verification)
                                if (VerifyPassword(password, storedPassword))
                                {
                                    // Create authentication ticket
                                    FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                                        1,                              // Version
                                        username,                       // User name
                                        DateTime.Now,                   // Issue time
                                        DateTime.Now.AddHours(24),      // Expiration
                                        false,                          // Persistent
                                        role,                           // User data (role)
                                        FormsAuthentication.FormsCookiePath);

                                    // Encrypt the ticket
                                    string encryptedTicket = FormsAuthentication.Encrypt(ticket);

                                    // Create the cookie
                                    HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                                    Response.Cookies.Add(authCookie);

                                    // Log successful login
                                    LogUserAction("LOGIN", userId, $"User {username} logged in successfully");

                                    // Redirect to appropriate dashboard
                                    RedirectToDashboard(role);
                                    return;
                                }
                                else
                                {
                                    // Log failed login attempt
                                    LogUserAction("LOGIN_FAILED", userId, $"Failed login attempt for user {username}");
                                }
                            }
                        }
                    }

                    // If we get here, login failed
                    lblMessage.Text = "Invalid username or password.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        private bool VerifyPassword(string inputPassword, string storedPassword)
        {
            // In a real application, use proper password verification
            // This is just a simple example matching the registration hashing
            string hashedInput = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(inputPassword));
            return hashedInput == storedPassword;
        }

        private void RedirectToDashboard(string role = null)
        {
            if (role == null && Page.User.Identity.IsAuthenticated)
            {
                role = ((FormsIdentity)Page.User.Identity).Ticket.UserData;
            }

            switch (role?.ToLower())
            {
                case "admin":
                    Response.Redirect("~/Admin/Dashboard.aspx");
                    break;
                case "teacher":
                    Response.Redirect("~/Teacher/Dashboard.aspx");
                    break;
                case "hr":
                    Response.Redirect("~/HR/Dashboard.aspx");
                    break;
                case "member":
                    Response.Redirect("~/Member/Dashboard.aspx");
                    break;
                case "user":
                default:
                    Response.Redirect("~/UserDashboard.aspx");
                    break;
            }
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
                        command.Parameters.AddWithValue("@UserID", userId);
                        command.Parameters.AddWithValue("@NewValues", details);
                        command.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Log silently fails - don't break login process
            }
        }
    }
}