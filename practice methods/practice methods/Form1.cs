using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practice_methods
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            //creating variable
            string names;
            double programming, database, networking;
            //reading names
            names = txtname.Text.Trim();
            if (names.Any(char.IsDigit))
                {
                MessageBox.Show("waxaa loo ogalyahy only letter");
            }
            if (!char.IsUpper(names[0]))
            {
                MessageBox.Show(" first letter is apper");
            }
            //checking validation
            if (names == "")
            {
                MessageBox.Show("please enter a name");
                return;
            }
            try
            {
                //reading other inputs=Data conversion parse
                programming = double.Parse(txtprogramingmarks.Text);
                database = double.Parse(txtdatabasemarks.Text);
                networking = double.Parse(txtnetworkingmarks.Text);
                //checking validation marks=0-100
                if (ValidateMarks(programming, database, networking))
                {
                    MessageBox.Show("Pleasw input 0 to 100");
                    return;
                }

                //sum
                double total = sum(programming, database, networking);
                lbltotal.Text = total.ToString();

                //average
                double avg = average(total);
                lblavarage.Text = avg.ToString("f2");

                //grade
                string grd = grade(avg);
                lblgrade.Text = grd;

                //displaying the status of the student
                lblresult.Text = status(avg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("waxaa la ogolyahay double kaliya");
            }
        }
        //creating methods
        //validation method=checking (marks>0 <100
        public bool ValidateMarks(double p, double d, double n)
        {
            //making Decision
            if (p < 0 || p > 100 || d < 0 || d > 100 || n < 0 || n > 100)
            {
                return true;
            }
            return false;

        }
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
    

