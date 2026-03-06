using System;
using System.Windows.Forms;
using System.Drawing;

namespace GALANG_IT202NIS_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void textBox24_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();

            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(open.FileName);
            }
        }

        private void CALCULATE_Click(object sender, EventArgs e)
        {

            double rateBP, hoursBP;
            double.TryParse(BP_Rate_hour.Text, out rateBP);
            double.TryParse(BP_no_hours_.Text, out hoursBP);

            double basicIncome = rateBP * hoursBP;
            BP_inc_per_cut.Text = basicIncome.ToString("N2");

            double rateHR, hoursHR;
            double.TryParse(HRR_HOUR.Text, out rateHR);
            double.TryParse(HRR_no_of_hours.Text, out hoursHR);

            double honorarium = rateHR * hoursHR;
            HRR_total_hrr_pay.Text = honorarium.ToString("N2");

            double rateOI, hoursOI;
            double.TryParse(OI_rate_hour.Text, out rateOI);
            double.TryParse(OI_no_of_hours.Text, out hoursOI);

            double otherIncome = rateOI * hoursOI;
            OI_ttl_other_inc_pay.Text = otherIncome.ToString("N2");

            double grossIncome = basicIncome + honorarium + otherIncome;
            INCS_GRSS_INC.Text = grossIncome.ToString("N2");

            double sss = grossIncome * 0.05;
            double philhealth = grossIncome * 0.03;
            double pagibig = 200;
            double tax = grossIncome * 0.10;

            RD_sss_contrib.Text = sss.ToString("N2");
            RD_PH_CONTRIB.Text = philhealth.ToString("N2");
            RD_pgibig_contrib.Text = pagibig.ToString("N2");
            RD_tax.Text = tax.ToString("N2");


            double sssLoan, pagibigLoan, savingsDeposit, savingsLoan, salaryLoan, others;

            double.TryParse(OD_SSS_LOAN.Text, out sssLoan);
            double.TryParse(OD_PH_LOAN.Text, out pagibigLoan);
            double.TryParse(OD_FCLTY_SAVING_DPST.Text, out savingsDeposit);
            double.TryParse(OD_FCLTY_SV_LOAN.Text, out savingsLoan);
            double.TryParse(OD_SLRY_LOAN.Text, out salaryLoan);
            double.TryParse(OD_OTHERS.Text, out others);


            double totalDeductions = sss + philhealth + pagibig + tax +
                                     sssLoan + pagibigLoan +
                                     savingsDeposit + savingsLoan +
                                     salaryLoan + others;

            DS_SUM_TOTAL_DEDUCTIONS.Text = totalDeductions.ToString("N2");

            double netIncome = grossIncome - totalDeductions;
            INCS_NTINCOME.Text = netIncome.ToString("N2");
        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void employee_num_TextChanged(object sender, EventArgs e)
        {

        }

        private void Fname_TextChanged(object sender, EventArgs e)
        {

        }

        private void Mname_TextChanged(object sender, EventArgs e)
        {

        }

        private void Sname_TextChanged(object sender, EventArgs e)
        {

        }

        private void Civil_stat_TextChanged(object sender, EventArgs e)
        {

        }

        private void Designation_TextChanged(object sender, EventArgs e)
        {

        }

        private void BP_Rate_hour_TextChanged(object sender, EventArgs e)
        {

        }

        private void BP_no_hours__TextChanged(object sender, EventArgs e)
        {

        }

        private void BP_inc_per_cut_TextChanged(object sender, EventArgs e)
        {

        }

        private void HRR_HOUR_TextChanged(object sender, EventArgs e)
        {

        }

        private void HRR_total_hrr_pay_TextChanged(object sender, EventArgs e)
        {

        }

        private void OI_rate_hour_TextChanged(object sender, EventArgs e)
        {

        }

        private void OI_no_of_hours_TextChanged(object sender, EventArgs e)
        {

        }

        private void OI_ttl_other_inc_pay_TextChanged(object sender, EventArgs e)
        {

        }

        private void INCS_GRSS_INC_TextChanged(object sender, EventArgs e)
        {

        }

        private void INCS_NTINCOME_TextChanged(object sender, EventArgs e)
        {

        }

        private void OD_OTHERS_TextChanged(object sender, EventArgs e)
        {

        }

        private void OD_SLRY_LOAN_TextChanged(object sender, EventArgs e)
        {

        }

        private void OD_FCLTY_SV_LOAN_TextChanged(object sender, EventArgs e)
        {

        }

        private void OD_FCLTY_SAVING_DPST_TextChanged(object sender, EventArgs e)
        {

        }

        private void OD_PH_LOAN_TextChanged(object sender, EventArgs e)
        {

        }

        private void RD_PH_CONTRIB_TextChanged(object sender, EventArgs e)
        {

        }

        private void RD_sss_contrib_TextChanged(object sender, EventArgs e)
        {

        }

        private void NEW_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    c.Text = "";
                }
            }

            employee_num.Focus();
        }

        private void CANCEL_Click(object sender, EventArgs e)
        {
            BP_inc_per_cut.Text = "";
            HRR_total_hrr_pay.Text = "";
            OI_ttl_other_inc_pay.Text = "";

            INCS_GRSS_INC.Text = "";
            INCS_NTINCOME.Text = "";

            RD_sss_contrib.Text = "";
            RD_PH_CONTRIB.Text = "";

            DS_SUM_TOTAL_DEDUCTIONS.Text = "";
        }

        private void EXIT_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void PRINT_PAYSLIP_Click(object sender, EventArgs e)
        {
            string payslip =
            "EMPLOYEE PAYSLIP\n\n" +
            "Employee Number: " + employee_num.Text + "\n" +
            "Name: " + Fname.Text + " " + Mname.Text + " " + Sname.Text + "\n" +
            "Designation: " + Designation.Text + "\n\n" +

            "Gross Income: " + INCS_GRSS_INC.Text + "\n" +
            "Total Deductions: " + DS_SUM_TOTAL_DEDUCTIONS.Text + "\n" +
            "Net Income: " + INCS_NTINCOME.Text;

             MessageBox.Show(payslip, "PAYSLIP");
        }

        private void PREVIEW_PYSLP_DTLS_Click(object sender, EventArgs e)
        {
        
        }
    }
}
