using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Santos_Cairoz_IT201NS_Lesson4Activity
{
    public partial class form1 : Form
    {
        //declaration of global variables
       
        private Double basic_netincome = 0.00,
            basic_numhrs = 0.00,
            basic_rate = 0.00,
            hono_netincome = 0.00,
            hono_numhrs = 0.00,
            hono_rate = 0.00,
            other_netincome = 0.00,
            other_numhrs = 0.00,
            other_rate = 0.00;
        private Double netincome = 0.00,
            grossincome = 0.00,
            sss_contrib = 0.00,
            pagibig_contrib = 0.00,
            philhealth_contrib = 0.00,
            tax_contrib = 0.00;
        private Double sss_loan = 0.00,
            pagibig_loan = 0.00,
            salary_loan = 0.00,
            salary_savings = 0.00,
            faculty_sav_loan = 0.00,
            other_deduction = 0.00,
            total_deduction = 0.00,
            total_contrib = 0.00,
            total_loan = 0.00;
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void gross_incomeTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void net_incomeTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void hono_netincomeTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void hono_rateTxtbox_Leave(object sender, EventArgs e)
        {
           
        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void philhealth_contribTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void pagibig_contribTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void pagibig_loanTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void sss_loanTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void sal_loanTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void basic_netincomeTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void basic_numhrsTxtbox_TextChanged_2(object sender, EventArgs e)
        {

        }
        public bool calculate_income_fields()
            {

            if (string.IsNullOrWhiteSpace(basic_numhrsTxtbox.Text) || string.IsNullOrWhiteSpace(basic_rateTxtbox.Text))
            {
                basic_netincomeTxtbox.Text = "";
                MessageBox.Show("Please enter a valid number for Basic Pay, Rate per Hour and No. of Hours/Cut off.");
                return false;
            }
            try
            {
                basic_numhrs = Convert.ToDouble(basic_numhrsTxtbox.Text);
                basic_rate = Convert.ToDouble(basic_rateTxtbox.Text);
                basic_netincome = basic_numhrs * basic_rate;
                basic_netincomeTxtbox.Text = basic_netincome.ToString("n");
                

            }
            catch (Exception ex)
            {
                basic_netincomeTxtbox.Text = "";
                MessageBox.Show("Please enter a valid number for Basic Pay, Rate per Hour and No. of Hours/Cut off." + Environment.NewLine + "Error: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(hono_numhrsTxtbox.Text) || string.IsNullOrWhiteSpace(hono_rateTxtbox.Text))
            {
                hono_netincomeTxtbox.Text = "0.00";
                //MessageBox.Show("Please enter a valid number for Honorarium, Rate per Hour and No. of Hours/Cut off.");
                hono_numhrsTxtbox.Text = "0.00";
                hono_rateTxtbox.Text = "0.00";
                
            }   
            try
            {
                hono_numhrs = Convert.ToDouble(hono_numhrsTxtbox.Text);
                hono_rate = Convert.ToDouble(hono_rateTxtbox.Text);
                hono_netincome = hono_numhrs * hono_rate;
                hono_netincomeTxtbox.Text = hono_netincome.ToString("n");
                
            }
            catch (Exception ex)
            {
                hono_netincomeTxtbox.Text = "";
                MessageBox.Show("Please enter a valid number for Honorarium, Rate per Hour and No. of Hours/Cut off." + Environment.NewLine + "Error: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(other_numhrsTxtbox.Text) || string.IsNullOrWhiteSpace(other_rateTxtbox.Text))
            {
                other_netincomeTxtbox.Text = "0.00";
                //MessageBox.Show("Please enter a valid number for Other Income, Rate per Hour and No. of Hours/Cut off.");
                other_numhrsTxtbox.Text = "0.00";
                other_rateTxtbox.Text = "0.00";
                
            }
            try
            {
                other_numhrs = Convert.ToDouble(other_numhrsTxtbox.Text);
                other_rate = Convert.ToDouble(other_rateTxtbox.Text);
                other_netincome = other_numhrs * other_rate;
                other_netincomeTxtbox.Text = other_netincome.ToString("n");
                grossincome = basic_netincome + hono_netincome + other_netincome;
                gross_incomeTxtbox.Text = grossincome.ToString("n");

            }
            catch (Exception ex)
            {
                other_netincomeTxtbox.Text = "";
                MessageBox.Show("Please enter a valid number for Other Income, Rate per Hour and No. of Hours/Cut off." + Environment.NewLine + "Error: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        public double return_sss_contrib()
        {
            double minmsc = 5000; double maxmsc = 35000;
                double employee_rate = 0.05;

            double msc = Math.Round(grossincome/500.00) * 500;
            
            msc = Math.Max(minmsc, Math.Min(maxmsc, msc));
            return msc * employee_rate;
        }

        public double return_tax()
            {
            double taxable = grossincome - return_sss_contrib() - 200 - return_philhealth_contrib();
            double yearlyincome = taxable * 12;
            double tax = 0.00;
            if (yearlyincome <= 250000)
            {
                tax = 0.00;
            }
            else if (yearlyincome > 250000 && yearlyincome <=400000)
            {
                tax = 250000 * 0.15;
            }
            else if (yearlyincome > 400000 && yearlyincome <= 800000)
            {
                tax = 22500 + yearlyincome * 0.20;
            }
            else if (yearlyincome > 800000 && yearlyincome <= 2000000)
            {
                tax = 102500 + yearlyincome * 0.25;
            }
            else if (yearlyincome > 2000000 && yearlyincome <= 8000000)
            {
                tax = 402500 + yearlyincome * 0.30;
            }
            else
            {
                tax = 2202500 + yearlyincome * 0.35;
            }
            return tax / 12;
        }

        public double return_philhealth_contrib()
        {
            if (grossincome <= 10000)
            {
                return 500.00;
            }
            else if (grossincome > 10000 && grossincome <= 99999.99)
            {
                double premium = grossincome * 0.05;
                if (premium > 5000.00)
                {
                    return 5000.00;
                }
                else
                {
                    return premium;
                }
            }
            else
            {
                return 5000.00;
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (!calculate_income_fields())
            {
                return;
            }
            sss_contrib = return_sss_contrib();
            philhealth_contrib = return_philhealth_contrib();
            pagibig_contrib = 200.00;
            tax_contrib = return_tax();
            philhealth_contribTxtbox.Text = philhealth_contrib.ToString("n");
            pagibig_contribTxtbox.Text = pagibig_contrib.ToString("n");
            sss_contribTxtbox.Text = sss_contrib.ToString("n");

            tax_contribTxtbox.Text = tax_contrib.ToString("n");
        }

        private void other_rateTxtbox_Layout(object sender, LayoutEventArgs e)
        {

        }

        private void total_deducTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void sss_contribTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox && (ctrl == basic_netincomeTxtbox || ctrl == hono_netincomeTxtbox || ctrl == other_netincomeTxtbox || ctrl == net_incomeTxtbox || ctrl == gross_incomeTxtbox || ctrl == total_deducTxtbox))
                {
                   
                    continue; // Skip the read-only textboxes
                }
                if (ctrl is TextBox && string.IsNullOrWhiteSpace(ctrl.Text))
                {
                    MessageBox.Show("Please fill in all the required fields before calculating.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ctrl.BackColor = Color.LightPink; // Highlight the empty textbox
                    return;
                }
                else if (ctrl is TextBox)
                {
                    ctrl.BackColor = SystemColors.Window; // Reset the background color for non-empty textboxes
                }
            }
            try
            {
                //codes for converting input data from textboxes as string to numeric
                //codes for putting data from textboxes to variables
                sss_contrib = Convert.ToDouble(sss_contribTxtbox.Text);
                pagibig_contrib = Convert.ToDouble(pagibig_contribTxtbox.Text);
                philhealth_contrib = Convert.ToDouble(philhealth_contribTxtbox.Text);
                tax_contrib = Convert.ToDouble(tax_contribTxtbox.Text);
                sss_loan = Convert.ToDouble(sss_loanTxtbox.Text);
                pagibig_loan = Convert.ToDouble(pagibig_loanTxtbox.Text);
                salary_loan = Convert.ToDouble(sal_loanTxtbox.Text);
                faculty_sav_loan = Convert.ToDouble(FS_loanTxtbox.Text);
                salary_savings = Convert.ToDouble(FSD_depositTxtbox.Text);
                other_deduction = Convert.ToDouble(otherLoanTxtBox.Text);
                //formula to compute the desired data to be computed
                total_contrib = sss_contrib + pagibig_contrib + philhealth_contrib + tax_contrib;
                total_loan = sss_loan + pagibig_loan + salary_loan + faculty_sav_loan +
                salary_savings + other_deduction;
                total_deduction = total_contrib + total_loan;
                //codes for converting numeric data to string and displayed it inside the textboxes
                total_deducTxtbox.Text = total_deduction.ToString("n");
                netincome = grossincome - total_deduction;
                net_incomeTxtbox.Text = netincome.ToString("n");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please enter valid numbers and make sure they are not empty." + Environment.NewLine + "Error: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Activity5_PrintFrm print1 = new Activity5_PrintFrm();
            print1.companytxt.Text = "Lyceum of the Philippines University - Cavite";
            print1.empcodetxt.Text = emp_nuTxtbox.Text;
            print1.empnametxt.Text = firstnameTxtbox.Text + " " + MNameTxtbox.Text + " " + surTxtbox.Text;
            print1.depttxt.Text = DeptNameTxtbox.Text;
            print1.cutofftxt.Text = paydateDatePicker.Text;
            print1.paytxt.Text = paydateDatePicker.Text;
            print1.basic.Text = basic_netincomeTxtbox.Text;
            print1.other.Text = other_netincomeTxtbox.Text;
            print1.honor.Text = hono_netincomeTxtbox.Text;
            print1.Deductions.Text = total_deducTxtbox.Text;
            print1.Deduc.Text = total_deducTxtbox.Text;
            print1.earn.Text = gross_incomeTxtbox.Text;
            print1.tax.Text = tax_contribTxtbox.Text;
            print1.sss.Text = sss_contribTxtbox.Text;
            print1.pagibig.Text = pagibig_contribTxtbox.Text;
            print1.philhealth.Text = philhealth_contribTxtbox.Text;
            print1.Show();
        }

        private void Caclculatebtn_Click(object sender, EventArgs e)
        {
            

            
        }

        private void PreviewPayslipbtn_Click(object sender, EventArgs e)
        {
            /*payslip_viewListBox.Items.Add("");
            payslip_viewListBox.Items.Add("Employee Number: " + " " + emp_nuTxtbox.Text);
            payslip_viewListBox.Items.Add("Firstname: " + " " + firstnameTxtbox.Text);
            payslip_viewListBox.Items.Add("Middlename: " + " " + MNameTxtbox.Text);
            payslip_viewListBox.Items.Add("Surname: " + " "+ surTxtbox.Text);
            payslip_viewListBox.Items.Add("Designation: " + " " + desigTxtbox.Text);
            payslip_viewListBox.Items.Add("Employee Status: " + " "+ empStatusTxtbox.Text);
            payslip_viewListBox.Items.Add("Department: " + " " + DeptNameTxtbox.Text);
            payslip_viewListBox.Items.Add("Pay Date: " + " " + paydateDatePicker.Text);
            payslip_viewListBox.Items.Add("-----------------------------------------------------------------------------------");
            payslip_viewListBox.Items.Add("BP Num. of Hrs.: " + " P" + basic_numhrsTxtbox.Text);
            payslip_viewListBox.Items.Add("BP Rate / Hr.: " + " P" + basic_rateTxtbox.Text);
            payslip_viewListBox.Items.Add("Baisc Pay Income " + " P" + basic_netincomeTxtbox.Text);
            payslip_viewListBox.Items.Add("");
            payslip_viewListBox.Items.Add("HI Num. of Hrs.: " + " P" + hono_netincomeTxtbox.Text);
            payslip_viewListBox.Items.Add("HI Rate / Hr.: " + " P" + hono_netincomeTxtbox.Text);
            payslip_viewListBox.Items.Add("Honorarium Income "+ " P" + hono_netincomeTxtbox.Text);
            payslip_viewListBox.Items.Add(" ");
            payslip_viewListBox.Items.Add("OTI Num. of Hrs.: " + " P" + other_numhrsTxtbox.Text);
            payslip_viewListBox.Items.Add("OTI Rate / Hr.:00" + " P" + other_rateTxtbox.Text);
            payslip_viewListBox.Items.Add("Other Income " + " P" + other_netincomeTxtbox.Text);
            payslip_viewListBox.Items.Add("-----------------------------------------------------------------------------------");
            payslip_viewListBox.Items.Add("SSS Contribution:" + " P" + sss_contribTxtbox.Text); 
            payslip_viewListBox.Items.Add("PhilHealth Contribution" + " P" + philhealth_contribTxtbox.Text);
            payslip_viewListBox.Items.Add("Pagibig Contribution: " +  " P" + pagibig_contribTxtbox .Text);
            payslip_viewListBox.Items.Add("Tax Contribution: P" + tax_contribTxtbox.Text);
            payslip_viewListBox.Items.Add("SSS Loan:" + " P" + sss_loanTxtbox.Text);
            payslip_viewListBox.Items.Add("Pagibig Loan: " + " P" + pagibig_loanTxtbox.Text);
            payslip_viewListBox.Items.Add("Faculty Savings Deposit:"+ " P" + FSD_depositTxtbox.Text);
            payslip_viewListBox.Items.Add("Faculty Savings Loan:"+ " P" + FS_loanTxtbox.Text);
            payslip_viewListBox.Items.Add("Salary Loan:"+ " P" + sal_loanTxtbox.Text);
            payslip_viewListBox.Items.Add("Other Loan:" + " P" + otherLoanTxtBox.Text); 
            payslip_viewListBox.Items.Add("-----------------------------------------------------------------------------------");
            payslip_viewListBox.Items.Add("Total Deduction: " + " P" + total_deducTxtbox.Text);
            payslip_viewListBox.Items.Add("Gross Income: " + " P" + gross_incomeTxtbox.Text);
            payslip_viewListBox.Items.Add("Net Income: " + " P" + net_incomeTxtbox.Text);*/
        }

        private void basic_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void PrintPayslipbtn_Click(object sender, EventArgs e)
        {
            //codes for calling the other form connected to the current form
            Activity5_PrintFrm print1 = new Activity5_PrintFrm();
            //codes for displaying the contents of the listbox from other form to the current form.
            //print1.priDisplayListbox.Items.AddRange(this.payslip_viewListBox.Items);
            //code for the displaying the other form
            print1.Show();
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void New_Cancebtn_Click(object sender, EventArgs e)
        {
            //codes for clearing the textboxes
            emp_nuTxtbox.Clear();
            firstnameTxtbox.Clear();
            MNameTxtbox.Clear();
            surTxtbox.Clear();
            civil_statusTxtbox.Clear();
            desigTxtbox.Clear();
            numDependentTxtbox.Clear();
            empStatusTxtbox.Clear();
            DeptNameTxtbox.Clear();
            basic_netincomeTxtbox.Clear();
            basic_numhrsTxtbox.Clear();
            basic_rateTxtbox.Clear();
            hono_netincomeTxtbox.Clear();
            hono_numhrsTxtbox.Clear();
            hono_rateTxtbox.Clear();
            other_netincomeTxtbox.Clear();
            other_numhrsTxtbox.Clear();
            other_rateTxtbox.Clear();
            net_incomeTxtbox.Clear();
            gross_incomeTxtbox.Clear();
            sss_contribTxtbox.Clear();
            pagibig_contribTxtbox.Clear();
            philhealth_contribTxtbox.Clear();
            tax_contribTxtbox.Clear();
            sss_loanTxtbox.Clear();
            pagibig_loanTxtbox.Clear();
            FSD_depositTxtbox.Clear();
            FS_loanTxtbox.Clear();
            sal_loanTxtbox.Clear();
            otherLoanTxtBox.Clear();
            total_deducTxtbox.Clear();
        }

        private void browsebtn_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image File | * .gif; * .jpg; * .png; *.bmp";
                openFileDialog.Title = "Select Employee Picture";
                openFileDialog.ShowDialog();
                pictureBox2.Image = Image.FromFile(openFileDialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while selecting the picture. Please try again." + Environment.NewLine + "Error: " + ex.Message, "File Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void basic_numhrsTxtbox_TextChanged_1(object sender, EventArgs e)
        {
            
            }

        private void hono_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void other_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void other_rateTxtbox_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void other_rateTxtbox_Leave(object sender, EventArgs e)
        {
            
        }

        private void basic_rateTxtbox_Leave(object sender, EventArgs e)
        {
           
        }

        private void hono_rateTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
    
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        
        public form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //codes for disabling
                basic_netincomeTxtbox.Enabled = false;
                hono_netincomeTxtbox.Enabled = false;
                other_netincomeTxtbox.Enabled = false;
                net_incomeTxtbox.Enabled = false;
                gross_incomeTxtbox.Enabled = false;
                total_deducTxtbox.Enabled = false;
                sss_contribTxtbox.Text = "0.00";
                pagibig_contribTxtbox.Text = "0.00";
                philhealth_contribTxtbox.Text = "0.00";
                tax_contribTxtbox.Text = "0.00";
                sss_loanTxtbox.Text = "0.00";
                pagibig_loanTxtbox.Text = "0.00";
                FSD_depositTxtbox.Text = "0.00";
                FS_loanTxtbox.Text = "0.00";
                sal_loanTxtbox.Text = "0.00";
                otherLoanTxtBox.Text = "0.00";
                
               
        }
    }
}
