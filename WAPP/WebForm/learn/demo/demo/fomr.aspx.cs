using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace demo
{
    public partial class FomrPage : System.Web.UI.Page
    {
        private string txtTextBox1;
        private string txtText1;
        private object lblMessage;

        public object Text1 { get; private set; }

        protected void BtnRegister_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=ATUL\\SQLEXPRESS;Initial Catalog=number_save;Integrated Security=True";
            string TextBox1 = txtTextBox1;
            string Text1 = txtText1;
        }

     

        protected void btnlogin_click(object sender, EventArgs e, string lastName)
        {
            string connectionString = "Data Source=ATUL\\SQLEXPRESS;Initial Catalog=number_save;Integrated Security=True";
            string firstNumber = TextBox1.Text;

      
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO YourTableName (FirstNumber, LastName) VALUES (@FirstNumber, @LastName)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FirstNumber", firstNumber);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}