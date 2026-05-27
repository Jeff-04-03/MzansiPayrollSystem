using System;
using System.Windows.Forms;

namespace MzansiPayrollSystem
{
    /// <summary>
    /// Main Windows Form for the Mzansi Tech Contractors Payroll System.
    /// This form handles all user interaction: input capture, validation, and display of results.
    /// All actual calculations are delegated to the PayrollCalculator class.
    /// </summary>
    public partial class Form1 : Form
    {
        // Instance of the calculator class - separates logic from UI
        private readonly PayrollCalculator _calculator = new PayrollCalculator();

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Calculate Net Pay button click handler.
        /// Validates all inputs first, then calculates and displays results.
        /// </summary>
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // ─── INPUT VALIDATION ───────────────────────────────────────────────

            // 1. Contractor name must not be empty
            if (string.IsNullOrWhiteSpace(txtContractorName.Text))
            {
                MessageBox.Show("Please enter the contractor's name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContractorName.Focus();
                return;
            }

            // 2. Hours worked must be a valid positive number
            if (!double.TryParse(txtHoursWorked.Text, out double hoursWorked))
            {
                MessageBox.Show("Hours Worked must be a valid numeric value.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoursWorked.Focus();
                return;
            }

            if (hoursWorked < 0)
            {
                MessageBox.Show("Hours Worked cannot be negative.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoursWorked.Focus();
                return;
            }

            // 3. Number of dependents must be a valid integer
            if (!int.TryParse(txtDependents.Text, out int numberOfDependents))
            {
                MessageBox.Show("Number of Dependents must be a whole number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDependents.Focus();
                return;
            }

            if (numberOfDependents < 0)
            {
                MessageBox.Show("Number of Dependents cannot be negative.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDependents.Focus();
                return;
            }

            if (numberOfDependents > 10)
            {
                MessageBox.Show("Number of Dependents cannot exceed 10.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDependents.Focus();
                return;
            }

            // ─── CALCULATIONS (delegated to PayrollCalculator) ──────────────────

            double grossPay       = _calculator.CalculateGrossPay(hoursWorked);
            double uif            = _calculator.CalculateUIF(grossPay);
            double membershipFee  = _calculator.CalculateMembershipFee(grossPay);
            double paye           = _calculator.CalculatePAYE(grossPay, numberOfDependents);
            double totalDeductions= _calculator.CalculateTotalDeductions(uif, paye, membershipFee);
            double netPay         = _calculator.CalculateNetPay(grossPay, uif, paye, membershipFee);

            // ─── DISPLAY RESULTS ────────────────────────────────────────────────

            txtGrossPay.Text        = grossPay.ToString("C2");
            txtPAYE.Text            = paye.ToString("C2");
            txtUIF.Text             = uif.ToString("C2");
            txtMembershipFee.Text   = membershipFee.ToString("C2");
            txtTotalDeductions.Text = totalDeductions.ToString("C2");
            txtNetPay.Text          = netPay.ToString("C2");
        }

        /// <summary>
        /// Reset button - clears all input and output fields
        /// </summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtContractorName.Clear();
            txtHoursWorked.Clear();
            txtDependents.Clear();
            txtGrossPay.Clear();
            txtPAYE.Clear();
            txtUIF.Clear();
            txtMembershipFee.Clear();
            txtTotalDeductions.Clear();
            txtNetPay.Clear();
            txtContractorName.Focus();
        }

        /// <summary>
        /// Exit button - closes the application
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
