    using System;
    using System.Data.SqlClient;
    using System.Web.UI;

    namespace demo
    {
        public partial class Form : Page
        {
            protected void BtnLogin_Click(object sender, EventArgs e)
            {
                if (double.TryParse(TextBox1.Text, out double firstNumber) &&
                    double.TryParse(TextBox2.Text, out double secondNumber)) 
                {
                    double result = firstNumber + secondNumber;
                    TextBox3.Text = result.ToString();

                    string connectionString = "Data Source=ATUL\\SQLEXPRESS;Initial Catalog=demoDatabase;Integrated Security=True";
                    using (var connection = new SqlConnection(connectionString))
                    {
                        string query = "INSERT INTO Results (FirstNumber, SecondNumber, Result) VALUES (@FirstNumber, @SecondNumber, @Result)";
                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@FirstNumber", firstNumber);
                            command.Parameters.AddWithValue("@SecondNumber", secondNumber);
                            command.Parameters.AddWithValue("@Result", result);

                            try
                            {
                                connection.Open();
                                command.ExecuteNonQuery();
                                lblMessage.Text = "Result saved and displayed successfully!";
                            }
                            catch (Exception ex)
                            {
                                lblMessage.Text = "Database error: " + ex.Message;
                            }
                        }
                    }
                }
                else
                {
                    lblMessage.Text = "Please enter valid numbers.";
                }
            }

            
            protected System.Web.UI.WebControls.TextBox TextBox1;
            protected System.Web.UI.WebControls.TextBox TextBox2;
            protected System.Web.UI.WebControls.TextBox TextBox3;
            protected System.Web.UI.WebControls.Label lblMessage;
        }
    }