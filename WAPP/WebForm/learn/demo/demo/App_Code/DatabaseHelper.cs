using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

namespace demo.App_Code
{
    /// <summary>
    /// Centralized database helper class for all CRUD operations
    /// </summary>
    public static class DatabaseHelper
    {
        // Get connection string from Web.config
        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["DemoProjectDB"].ConnectionString;

        #region Connection Management
        
        /// <summary>
        /// Get a new database connection
        /// </summary>
        /// <returns>SqlConnection object</returns>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// Execute a non-query command (INSERT, UPDATE, DELETE)
        /// </summary>
        /// <param name="query">SQL query</param>
        /// <param name="parameters">SQL parameters</param>
        /// <returns>Number of affected rows</returns>
        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (var connection = GetConnection())
            {
                using (var command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);
                    
                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Execute a scalar command (returns single value)
        /// </summary>
        /// <param name="query">SQL query</param>
        /// <param name="parameters">SQL parameters</param>
        /// <returns>First column of first row</returns>
        public static object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (var connection = GetConnection())
            {
                using (var command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);
                    
                    connection.Open();
                    return command.ExecuteScalar();
                }
            }
        }

        /// <summary>
        /// Execute a query and return DataTable
        /// </summary>
        /// <param name="query">SQL query</param>
        /// <param name="parameters">SQL parameters</param>
        /// <returns>DataTable with results</returns>
        public static DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            using (var connection = GetConnection())
            {
                using (var command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);
                    
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        /// <summary>
        /// Execute a query and return SqlDataReader
        /// </summary>
        /// <param name="query">SQL query</param>
        /// <param name="parameters">SQL parameters</param>
        /// <returns>SqlDataReader - Remember to dispose properly</returns>
        public static SqlDataReader ExecuteReader(string query, params SqlParameter[] parameters)
        {
            var connection = GetConnection();
            var command = new SqlCommand(query, connection);
            
            if (parameters != null)
                command.Parameters.AddRange(parameters);
            
            connection.Open();
            return command.ExecuteReader(CommandBehavior.CloseConnection);
        }

        #endregion

        #region User Management CRUD Operations

        /// <summary>
        /// Create a new user
        /// </summary>
        public static int CreateUser(string username, string password, string email, string role)
        {
            string query = @"INSERT INTO UsersR (Username, Password, Email, Role, CreatedDate) 
                           VALUES (@Username, @Password, @Email, @Role, @CreatedDate);
                           SELECT SCOPE_IDENTITY();";
            
            var parameters = new[]
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password),
                new SqlParameter("@Email", email),
                new SqlParameter("@Role", role),
                new SqlParameter("@CreatedDate", DateTime.Now)
            };

            return Convert.ToInt32(ExecuteScalar(query, parameters));
        }

        /// <summary>
        /// Check if username or email exists
        /// </summary>
        public static bool UserExists(string username, string email)
        {
            string query = "SELECT COUNT(*) FROM UsersR WHERE Username = @Username OR Email = @Email";
            var parameters = new[]
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@Email", email)
            };

            return Convert.ToInt32(ExecuteScalar(query, parameters)) > 0;
        }

        /// <summary>
        /// Get user by username for authentication
        /// </summary>
        public static DataRow GetUserByUsername(string username)
        {
            string query = "SELECT UserID, Username, Password, Role FROM UsersR WHERE Username = @Username AND IsActive = 1";
            var parameters = new[] { new SqlParameter("@Username", username) };
            
            var table = ExecuteQuery(query, parameters);
            return table.Rows.Count > 0 ? table.Rows[0] : null;
        }

        /// <summary>
        /// Get all users for admin dashboard
        /// </summary>
        public static DataTable GetAllUsers()
        {
            string query = "SELECT UserID, Username, Email, Role, CreatedDate FROM UsersR WHERE IsActive = 1 ORDER BY CreatedDate DESC";
            return ExecuteQuery(query);
        }

        /// <summary>
        /// Update user information
        /// </summary>
        public static int UpdateUser(int userId, string username, string email, string role)
        {
            string query = @"UPDATE UsersR SET Username = @Username, Email = @Email, Role = @Role, UpdatedDate = @UpdatedDate 
                           WHERE UserID = @UserID";
            
            var parameters = new[]
            {
                new SqlParameter("@UserID", userId),
                new SqlParameter("@Username", username),
                new SqlParameter("@Email", email),
                new SqlParameter("@Role", role),
                new SqlParameter("@UpdatedDate", DateTime.Now)
            };

            return ExecuteNonQuery(query, parameters);
        }

        /// <summary>
        /// Delete user (soft delete by setting IsActive = 0)
        /// </summary>
        public static int DeleteUser(int userId)
        {
            string query = "UPDATE UsersR SET IsActive = 0, UpdatedDate = @UpdatedDate WHERE UserID = @UserID";
            var parameters = new[]
            {
                new SqlParameter("@UserID", userId),
                new SqlParameter("@UpdatedDate", DateTime.Now)
            };

            return ExecuteNonQuery(query, parameters);
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        public static DataRow GetUserById(int userId)
        {
            string query = "SELECT UserID, Username, Email, Role, CreatedDate, UpdatedDate FROM UsersR WHERE UserID = @UserID";
            var parameters = new[] { new SqlParameter("@UserID", userId) };
            
            var table = ExecuteQuery(query, parameters);
            return table.Rows.Count > 0 ? table.Rows[0] : null;
        }

        #endregion

        #region Calculation Results CRUD Operations

        /// <summary>
        /// Save calculation result
        /// </summary>
        public static int SaveCalculationResult(int? userId, decimal firstNumber, decimal secondNumber, decimal result, string operation = "Addition")
        {
            string query = @"INSERT INTO CalculationResults (UserID, FirstNumber, SecondNumber, Result, Operation, CalculatedDate) 
                           VALUES (@UserID, @FirstNumber, @SecondNumber, @Result, @Operation, @CalculatedDate);
                           SELECT SCOPE_IDENTITY();";
            
            var parameters = new[]
            {
                new SqlParameter("@UserID", (object)userId ?? DBNull.Value),
                new SqlParameter("@FirstNumber", firstNumber),
                new SqlParameter("@SecondNumber", secondNumber),
                new SqlParameter("@Result", result),
                new SqlParameter("@Operation", operation),
                new SqlParameter("@CalculatedDate", DateTime.Now)
            };

            return Convert.ToInt32(ExecuteScalar(query, parameters));
        }

        /// <summary>
        /// Get calculation results
        /// </summary>
        public static DataTable GetCalculationResults(int? userId = null)
        {
            string query = userId.HasValue 
                ? "SELECT * FROM CalculationResults WHERE UserID = @UserID ORDER BY CalculatedDate DESC"
                : "SELECT * FROM CalculationResults ORDER BY CalculatedDate DESC";
            
            var parameters = userId.HasValue 
                ? new[] { new SqlParameter("@UserID", userId.Value) }
                : null;

            return ExecuteQuery(query, parameters);
        }

        #endregion

        #region Form Submissions CRUD Operations

        /// <summary>
        /// Save form submission
        /// </summary>
        public static int SaveFormSubmission(int? userId, string firstNumber, string lastName)
        {
            string query = @"INSERT INTO FormSubmissions (UserID, FirstNumber, LastName, SubmittedDate) 
                           VALUES (@UserID, @FirstNumber, @LastName, @SubmittedDate);
                           SELECT SCOPE_IDENTITY();";
            
            var parameters = new[]
            {
                new SqlParameter("@UserID", (object)userId ?? DBNull.Value),
                new SqlParameter("@FirstNumber", firstNumber ?? (object)DBNull.Value),
                new SqlParameter("@LastName", lastName ?? (object)DBNull.Value),
                new SqlParameter("@SubmittedDate", DateTime.Now)
            };

            return Convert.ToInt32(ExecuteScalar(query, parameters));
        }

        #endregion

        #region Teacher Dashboard Operations

        /// <summary>
        /// Get classes for teacher dashboard
        /// </summary>
        public static DataTable GetTeacherClasses(int teacherId)
        {
            string query = @"SELECT c.ClassID, c.ClassName, c.Schedule, COUNT(sc.StudentID) as Students
                           FROM Classes c
                           LEFT JOIN StudentClasses sc ON c.ClassID = sc.ClassID AND sc.IsActive = 1
                           WHERE c.TeacherID = @TeacherID AND c.IsActive = 1
                           GROUP BY c.ClassID, c.ClassName, c.Schedule";
            
            var parameters = new[] { new SqlParameter("@TeacherID", teacherId) };
            return ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Get announcements for teacher dashboard
        /// </summary>
        public static DataTable GetTeacherAnnouncements(int teacherId, int topCount = 5)
        {
            string query = $@"SELECT TOP {topCount} Title, Content, PostedDate
                           FROM Announcements
                           WHERE TeacherID = @TeacherID AND IsActive = 1
                           ORDER BY PostedDate DESC";
            
            var parameters = new[] { new SqlParameter("@TeacherID", teacherId) };
            return ExecuteQuery(query, parameters);
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Test database connection
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get current user ID from session/context
        /// </summary>
        public static int? GetCurrentUserId()
        {
            if (HttpContext.Current?.User?.Identity?.IsAuthenticated == true)
            {
                // You can implement this based on your authentication mechanism
                // For now, return null to handle anonymous users
                return null;
            }
            return null;
        }

        #endregion
    }
} 