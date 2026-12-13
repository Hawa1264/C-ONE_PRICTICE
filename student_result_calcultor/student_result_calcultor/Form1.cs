using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace student_result_calcultor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            //create varible
            String names;
            double programming, database, networking;

            //reading names

            names = txtStudentName.Text.Trim();

            //checking validition names is empty

            if (names == "")
            {
                MessageBox.Show("Please insert your fullname");
                return;
            }

            //  Check first letter is uppercase
            if (!char.IsUpper(names[0]))
            {
                MessageBox.Show("First letter must be uppercase");
                return;
            }

            // Check name does not contain digits
            if (names.Any(char.IsDigit))
            {
                MessageBox.Show("Name cannot contain numbers");
                return;
            }

            try
            {
                //reading other input =date conversion
                programming = double.Parse(txtProgramming.Text);
                database = double.Parse(txtDatebase.Text);
                networking = double.Parse(txtNetwoking.Text);
                //checking validition 
                if (!validatemarks(programming, database, networking))
                {
                    MessageBox.Show("please  marks  ha u dhaxeyaan 1_100");
                    return;

                }   //sum
                double total = sum(programming, database, networking);
                lblTotal.Text = total.ToString();

                //average
                double avg = average(total);
                lblAvarage.Text = avg.ToString("f2");

                //grade
                string grd = grade(avg);
               llbGrade.Text = grd;

                //displaying the status of the student
                lblStatus.Text = status(avg);


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("waxaa la ogolyahy double kaliya");

            }
        }

        //creating methods

        //validition methods =checking (marks>0 or <100)

        public bool validatemarks(double p, double d, double n)
        {
            //making decsion
            if (p < 0 || p >= 100 && d < 0 || d >= 100 && n < 0 || n <= 100) {
                return true;
            }
            return false;
        }
        //calculate the avarage
        //creating a function to calculate sum
        public double sum(double p, double d, double n)
        {
            return p + d + n;
        }
        //creating a function to calculate average
        public double average(double total)
        {
            return total / 3;
        }
        //Function to calculate grade
        public string grade(double avg)
        {
            if (avg >= 90)
                return "A";
            else if (avg >= 80)
                return "B";
            else if (avg >= 70)
                return "C";
            else if (avg >= 60)
                return "D";
            else
                return "F";
        }

        //Function to calculate status
        public string status(double avg)
        {
            if (avg >= 50)
            {
                return "passed";
            }
            else
            {
                return "Failed";
            }
        }

    }
}
