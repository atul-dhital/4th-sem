using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace demo.Teacher
{
    public partial class Dashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadClasses();
                LoadAnnouncements();
            }
        }

        private void LoadClasses()
        {
            string connectionString = "Data Source=ATUL\\SQLEXPRESS;Initial Catalog=demo_project;Integrated Security=True";
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = @"
                        SELECT c.ClassID, c.ClassName, c.Schedule, COUNT(sc.StudentID) as Students
                        FROM Classes c
                        LEFT JOIN StudentClasses sc ON c.ClassID = sc.ClassID
                        WHERE c.TeacherID = @TeacherID
                        GROUP BY c.ClassID, c.ClassName, c.Schedule";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TeacherID", GetTeacherID());
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            gvClasses.DataSource = dataTable;
                            gvClasses.DataBind();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle error
                    Response.Write($"Error loading classes: {ex.Message}");
                }
            }
        }

        private void LoadAnnouncements()
        {
            string connectionString = "Data Source=ATUL\\SQLEXPRESS;Initial Catalog=demo_project;Integrated Security=True";
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = @"
                        SELECT TOP 5 Title, Content, PostedDate
                        FROM Announcements
                        WHERE TeacherID = @TeacherID
                        ORDER BY PostedDate DESC";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TeacherID", GetTeacherID());
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            rptAnnouncements.DataSource = dataTable;
                            rptAnnouncements.DataBind();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle error
                    Response.Write($"Error loading announcements: {ex.Message}");
                }
            }
        }

        private int GetTeacherID()
        {
            // In a real application, you would get this from the user's profile
            // For now, we'll return a hardcoded value
            return 1;
        }
    }
} 