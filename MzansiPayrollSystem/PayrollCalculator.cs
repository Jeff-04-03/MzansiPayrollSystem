namespace MzansiPayrollSystem
{
    /// <summary>
    /// PayrollCalculator handles all payroll business logic.
    /// It is kept separate from the UI (Form) to follow good software design principles
    /// and to allow unit testing without needing to run the Windows Form.
    /// </summary>
    public class PayrollCalculator
    {
        // The fixed hourly rate as specified in the business rules
        public const double HourlyRate = 950.00;

        /// <summary>
        /// Calculates Gross Pay = Hours Worked x Hourly Rate
        /// </summary>
        public double CalculateGrossPay(double hoursWorked)
        {
            return hoursWorked * HourlyRate;
        }

        /// <summary>
        /// Calculates UIF Deduction = 1% of Gross Pay
        /// Based on South African UIF rules (employee contributes 1%)
        /// </summary>
        public double CalculateUIF(double grossPay)
        {
            return grossPay * 0.01;
        }

        /// <summary>
        /// Calculates Membership Fee = 13% of Gross Pay
        /// </summary>
        public double CalculateMembershipFee(double grossPay)
        {
            return grossPay * 0.13;
        }

        /// <summary>
        /// Calculates PAYE using simplified SARS-based rule:
        /// PAYE = (Gross Pay - (Gross Pay x 0.0575 x Number of Dependents)) x 25%
        /// The dependent allowance reduces the taxable income before applying the 25% rate.
        /// </summary>
        public double CalculatePAYE(double grossPay, int numberOfDependents)
        {
            double taxableIncome = grossPay - (grossPay * 0.0575 * numberOfDependents);
            return taxableIncome * 0.25;
        }

        /// <summary>
        /// Calculates Net Pay = Gross Pay - UIF - PAYE - Membership Fee
        /// </summary>
        public double CalculateNetPay(double grossPay, double uif, double paye, double membershipFee)
        {
            return grossPay - uif - paye - membershipFee;
        }

        /// <summary>
        /// Calculates Total Deductions = UIF + PAYE + Membership Fee
        /// </summary>
        public double CalculateTotalDeductions(double uif, double paye, double membershipFee)
        {
            return uif + paye + membershipFee;
        }
    }
}
