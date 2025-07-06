using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace demo
{
    public partial class WebForm2 : Page
    {
        // Use centralized connection string from Web.config
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DemoProjectDB"].ConnectionString;

        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            if (double.TryParse(TextBox1.Text, out double firstNumber) &&
                double.TryParse(TextBox2.Text, out double secondNumber))
            {
                double result = firstNumber + secondNumber;
                TextBox3.Text = result.ToString();

                // Get current user ID if authenticated
                int? currentUserId = GetCurrentUserId();

                using (var connection = new SqlConnection(connectionString))
                {
                    // Save to CalculationResults table in unified database
                    string query = @"INSERT INTO CalculationResults (UserID, FirstNumber, SecondNumber, Result, Operation, CalculatedDate) 
                                   VALUES (@UserID, @FirstNumber, @SecondNumber, @Result, @Operation, @CalculatedDate);
                                   SELECT SCOPE_IDENTITY();";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", (object)currentUserId ?? DBNull.Value);
                        command.Parameters.AddWithValue("@FirstNumber", firstNumber);
                        command.Parameters.AddWithValue("@SecondNumber", secondNumber);
                        command.Parameters.AddWithValue("@Result", result);
                        command.Parameters.AddWithValue("@Operation", "Addition");
                        command.Parameters.AddWithValue("@CalculatedDate", DateTime.Now);

                        try
                        {
                            connection.Open();
                            int resultId = Convert.ToInt32(command.ExecuteScalar());
                            lblMessage.Text = $"Calculation completed and saved! Result ID: {resultId}";
                            lblMessage.CssClass = "text-success";

                            // Log the action
                            LogUserAction("INSERT", resultId, $"Calculation: {firstNumber} + {secondNumber} = {result}");
                        }
                        catch (Exception ex)
                        {
                            lblMessage.Text = "Database error: " + ex.Message;
                            lblMessage.CssClass = "text-danger";
                        }
                    }
                }
            }
            else
            {
                lblMessage.Text = "Please enter valid numbers.";
                lblMessage.CssClass = "text-warning";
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
                        command.Parameters.AddWithValue("@TableName", "CalculationResults");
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