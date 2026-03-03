using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caneda_IT202WMT_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double rateHour1 = double.Parse(rate_hour1.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid number for the Basic Pay Rate.", "Input Error");
            }
            rate_hour1.Focus();
            rate_hour1.Clear();

            if (string.IsNullOrWhiteSpace(txtEmployeeNo.Text))
            {
                MessageBox.Show("Please input the Employee Number.", "Input Error");
                return;
            }

            try
            {
                double rateHour3 = double.Parse(rate_hour3.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid number for the Overtime Pay Rate.", "Input Error");
            }
            rate_hour3.Focus();
            rate_hour3.Clear();
        }

        private void income_per2_TextChanged(object sender, EventArgs e)
        {

        }

        private void income_per1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox21_TextChanged(object sender, EventArgs e)
        {

        }

        private void no_of_hours3_TextChanged(object sender, EventArgs e)
        {

        }

        private void no_of_hours2_TextChanged(object sender, EventArgs e)
        {

        }

        private void no_of_hours1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox20_TextChanged(object sender, EventArgs e)
        {

        }

        private void rate_hour3_TextChanged(object sender, EventArgs e)
        {

        }

        private void rate_hour2_TextChanged(object sender, EventArgs e)
        {

        }

        private void rate_hour1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtDesignation_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCivilStatus_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSurname_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMiddleName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFirstName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmployeeNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDependents_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxEmployeeStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtDepartment_TextChanged(object sender, EventArgs e)
        {

        }

        private void browse_button_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files(*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";

            try
            {
                if (open.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(open.FileName);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Image: " + ex.Message);
            }
        }

        private void txtSSSContribution_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhilHealthContribution_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPagIbigContribution_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTax_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSSSLoan_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPagIbigLoan_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFacultySavingsDeposit_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFacultySavingsLoan_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSalaryLoan_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOthers_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDeductions_TextChanged(object sender, EventArgs e)
        {

        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void previewPayslipBtn_Click(object sender, EventArgs e)
        {

        }

        private void printPayslipBtn_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Sending payslip to printer...");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Printing Payslip: " + ex.Message);
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to cancel this entry?", "Confirm", MessageBoxButtons.YesNo);
            
            if (result == DialogResult.Yes)
            {
                newBtn_Click(sender, e);
            }
        }

        private void newBtn_Click(object sender, EventArgs e)
        {
            txtEmployeeNo.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtSurname.Clear();
            txtCivilStatus.Clear();
            txtDesignation.Clear();
            txtDepartment.Clear();
            txtDependents.Clear();

            rate_hour1.Text = "0.00";

            if (pictureBox1.Image != null) 
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }
            txtEmployeeNo.Focus();
        }

        private void income_per3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
