using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SQL_commandBUILDER
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string contstring =@"Data Source=localhost\SQLEXPRESS01;Initial Catalog=school_app;Integrated Security=True";
        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection(contstring);

            string query = @"INSERT INTO students
                        (id, fullname, age, mobile)
                        VALUES (@id, @fullname, @age, @mobile)";

            SqlCommand cmd = new SqlCommand(query, cnn);

            cmd.Parameters.AddWithValue("@id", txtID.Text);
            cmd.Parameters.AddWithValue("@fullname", txtFullName.Text);
            cmd.Parameters.AddWithValue("@age", txtAge.Text);
            cmd.Parameters.AddWithValue("@mobile", txtMobile.Text);

            cnn.Open();
            cmd.ExecuteNonQuery();
            cnn.Close();

            MessageBox.Show("Data Added Successfully!");

        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection(contstring);

            string query = "SELECT * FROM students";

            SqlDataAdapter da = new SqlDataAdapter(query, cnn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection(contstring);

            string query = @"UPDATE students SET fullname=@fullname, age=@age,mobile=@mobile WHERE id=@id";

            SqlCommand cmd = new SqlCommand(query, cnn);

            cmd.Parameters.AddWithValue("@id", txtID.Text);
            cmd.Parameters.AddWithValue("@fullname", txtFullName.Text);
            cmd.Parameters.AddWithValue("@age", txtAge.Text);
            cmd.Parameters.AddWithValue("@mobile", txtMobile.Text);

            cnn.Open();
            cmd.ExecuteNonQuery();
            cnn.Close();

            MessageBox.Show("Data Updated Successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection(contstring);

            string query = "DELETE FROM students WHERE id=@id";

            SqlCommand cmd = new SqlCommand(query, cnn);

            cmd.Parameters.AddWithValue("@id", txtID.Text);

            cnn.Open();
            cmd.ExecuteNonQuery();
            cnn.Close();

            MessageBox.Show("Data Deleted Successfully!");
        }
    }
}
