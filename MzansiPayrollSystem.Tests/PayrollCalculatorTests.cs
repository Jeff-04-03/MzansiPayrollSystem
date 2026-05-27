using Microsoft.VisualStudio.TestTools.UnitTesting;
using MzansiPayrollSystem;

namespace MzansiPayrollSystem.Tests
{
    /// <summary>
    /// MSTest Test Class for the MzansiPayrollSystem.
    /// Tests cover Unit Testing, Integration Testing, and Regression Testing
    /// as required by PM-04.
    ///
    /// How MSTest works:
    ///   [TestClass]  - marks a class as containing tests
    ///   [TestMethod] - marks a method as an individual test case
    ///   [TestCategory] - groups tests by category (Unit, Integration, etc.)
    ///   Assert.AreEqual(expected, actual, delta) - verifies the result is correct
    ///   TestContext.WriteLine() - logs output visible in Test Explorer
    /// </summary>
    [TestClass]
    public class PayrollCalculatorTests
    {
        // The calculator instance used in every test
        private PayrollCalculator _calculator;

        // TestContext allows us to write output to the Test Explorer console
        public TestContext TestContext { get; set; }

        /// <summary>
        /// TestInitialize runs before EVERY test method.
        /// Creates a fresh PayrollCalculator so tests do not share state.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            _calculator = new PayrollCalculator();
        }

        // ══════════════════════════════════════════════════════════════════════
        //  SECTION 1 – UNIT TESTS
        //  Each test verifies ONE calculation in isolation.
        //  Test data: Contractor works 160 hours, 2 dependents.
        //  Gross Pay = 160 × R950 = R152 000.00
        // ══════════════════════════════════════════════════════════════════════

        [TestMethod]
        [TestCategory("Unit Test")]
        public void GrossPay_ShouldReturnR152000_WhenHoursWorkedIs160()
        {
            // ── Arrange ──────────────────────────────────────────────────────
            double hoursWorked   = 160;
            double expectedGross = 152000.00;

            TestContext.WriteLine("Testing Gross Pay calculation.");
            TestContext.WriteLine($"Hours Worked: {hoursWorked}");
            TestContext.WriteLine($"Hourly Rate: R{PayrollCalculator.HourlyRate:F2}");
            TestContext.WriteLine($"Expected Gross Pay: R{expectedGross:F2}");

            // ── Act ───────────────────────────────────────────────────────────
            double actualGross = _calculator.CalculateGrossPay(hoursWorked);

            // ── Assert ────────────────────────────────────────────────────────
            TestContext.WriteLine($"Calculated Gross Pay: R{actualGross:F2}");
            Assert.AreEqual(expectedGross, actualGross, 0.01,
                "Gross Pay calculation is incorrect.");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void UIF_ShouldReturn1Percent_OfGrossPay()
        {
            // ── Arrange ──────────────────────────────────────────────────────
            double grossPay     = 152000.00;
            double expectedUIF  = 1520.00;   // 1% of 152 000

            TestContext.WriteLine("Testing UIF Deduction (1% of Gross Pay).");
            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"Expected UIF: R{expectedUIF:F2}");

            // ── Act ───────────────────────────────────────────────────────────
            double actualUIF = _calculator.CalculateUIF(grossPay);

            // ── Assert ────────────────────────────────────────────────────────
            TestContext.WriteLine($"Calculated UIF: R{actualUIF:F2}");
            Assert.AreEqual(expectedUIF, actualUIF, 0.01,
                "UIF calculation is incorrect.");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void MembershipFee_ShouldReturn13Percent_OfGrossPay()
        {
            // ── Arrange ──────────────────────────────────────────────────────
            double grossPay            = 152000.00;
            double expectedMembership  = 19760.00;   // 13% of 152 000

            TestContext.WriteLine("Testing Membership Fee (13% of Gross Pay).");
            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"Expected Membership Fee: R{expectedMembership:F2}");

            // ── Act ───────────────────────────────────────────────────────────
            double actualMembership = _calculator.CalculateMembershipFee(grossPay);

            // ── Assert ────────────────────────────────────────────────────────
            TestContext.WriteLine($"Calculated Membership Fee: R{actualMembership:F2}");
            Assert.AreEqual(expectedMembership, actualMembership, 0.01,
                "Membership Fee calculation is incorrect.");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void PAYE_ShouldCalculateCorrectly_WithDependents()
        {
            // ── Arrange ──────────────────────────────────────────────────────
            // Formula: PAYE = (GrossPay - (GrossPay × 0.0575 × Dependents)) × 25%
            // = (152000 - (152000 × 0.0575 × 2)) × 0.25
            // = (152000 - 17480) × 0.25
            // = 134520 × 0.25
            // = R33 630.00
            double grossPay       = 152000.00;
            int    dependents     = 2;
            double expectedPAYE   = 33630.00;

            TestContext.WriteLine("Testing PAYE Deduction.");
            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"Number of Dependents: {dependents}");
            TestContext.WriteLine($"Expected PAYE: R{expectedPAYE:F2}");

            // ── Act ───────────────────────────────────────────────────────────
            double actualPAYE = _calculator.CalculatePAYE(grossPay, dependents);

            // ── Assert ────────────────────────────────────────────────────────
            TestContext.WriteLine($"Calculated PAYE: R{actualPAYE:F2}");
            Assert.AreEqual(expectedPAYE, actualPAYE, 0.01,
                "PAYE calculation is incorrect.");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void NetPay_ShouldReturnR97090_WhenAllDeductionsAreApplied()
        {
            // ── Arrange ──────────────────────────────────────────────────────
            // Net Pay = 152000 - 1520 - 33630 - 19760 = R97 090.00
            double grossPay        = 152000.00;
            double uif             = 1520.00;
            double paye            = 33630.00;
            double membershipFee   = 19760.00;
            double expectedNetPay  = 97090.00;

            TestContext.WriteLine("Testing Net Pay calculation with all deductions.");
            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"UIF: R{uif:F2}");
            TestContext.WriteLine($"PAYE: R{paye:F2}");
            TestContext.WriteLine($"Membership Fee: R{membershipFee:F2}");
            TestContext.WriteLine($"Calculated Net Pay: R{expectedNetPay:F2}");

            // ── Act ───────────────────────────────────────────────────────────
            double actualNetPay = _calculator.CalculateNetPay(grossPay, uif, paye, membershipFee);

            // ── Assert ────────────────────────────────────────────────────────
            TestContext.WriteLine($"Actual Net Pay: R{actualNetPay:F2}");
            Assert.AreEqual(expectedNetPay, actualNetPay, 0.01,
                "Net Pay calculation is incorrect.");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void PAYE_ShouldBeHigher_WhenNoDependentsAreSpecified()
        {
            // Without dependents, no allowance reduces the taxable amount.
            // PAYE = 152000 × 0.25 = R38 000.00
            double grossPay      = 152000.00;
            double expectedPAYE  = 38000.00;

            double actualPAYE = _calculator.CalculatePAYE(grossPay, 0);

            TestContext.WriteLine($"PAYE with 0 dependents: R{actualPAYE:F2}");
            Assert.AreEqual(expectedPAYE, actualPAYE, 0.01,
                "PAYE with zero dependents is incorrect.");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void GrossPay_ShouldReturnZero_WhenHoursWorkedIsZero()
        {
            double actualGross = _calculator.CalculateGrossPay(0);
            TestContext.WriteLine($"Gross Pay for 0 hours: R{actualGross:F2}");
            Assert.AreEqual(0.00, actualGross, 0.01,
                "Gross Pay should be R0.00 when no hours are worked.");
        }

        // ══════════════════════════════════════════════════════════════════════
        //  SECTION 2 – INTEGRATION TEST
        //  Tests the full pipeline: hours → gross → deductions → net pay.
        //  This confirms all methods work together correctly.
        // ══════════════════════════════════════════════════════════════════════

        [TestMethod]
        [TestCategory("Integration")]
        public void NetPay_ShouldBeCorrect_WhenFullPipelineIsExecuted()
        {
            // ── Arrange ──────────────────────────────────────────────────────
            double hoursWorked  = 160;
            int    dependents   = 2;

            TestContext.WriteLine("=== INTEGRATION TEST: Full Payroll Pipeline ===");
            TestContext.WriteLine($"Input: {hoursWorked} hours, {dependents} dependents");

            // ── Act: chain all calculation methods ────────────────────────────
            double grossPay      = _calculator.CalculateGrossPay(hoursWorked);
            double uif           = _calculator.CalculateUIF(grossPay);
            double membershipFee = _calculator.CalculateMembershipFee(grossPay);
            double paye          = _calculator.CalculatePAYE(grossPay, dependents);
            double totalDeduct   = _calculator.CalculateTotalDeductions(uif, paye, membershipFee);
            double netPay        = _calculator.CalculateNetPay(grossPay, uif, paye, membershipFee);

            // ── Log pipeline output ───────────────────────────────────────────
            TestContext.WriteLine($"Gross Pay:         R{grossPay:F2}");
            TestContext.WriteLine($"UIF:               R{uif:F2}");
            TestContext.WriteLine($"PAYE:              R{paye:F2}");
            TestContext.WriteLine($"Membership Fee:    R{membershipFee:F2}");
            TestContext.WriteLine($"Total Deductions:  R{totalDeduct:F2}");
            TestContext.WriteLine($"Net Pay:           R{netPay:F2}");

            // ── Assert each stage ─────────────────────────────────────────────
            Assert.AreEqual(152000.00, grossPay,      0.01, "Gross Pay mismatch");
            Assert.AreEqual(1520.00,   uif,           0.01, "UIF mismatch");
            Assert.AreEqual(19760.00,  membershipFee, 0.01, "Membership Fee mismatch");
            Assert.AreEqual(33630.00,  paye,          0.01, "PAYE mismatch");
            Assert.AreEqual(54910.00,  totalDeduct,   0.01, "Total Deductions mismatch");
            Assert.AreEqual(97090.00,  netPay,        0.01, "Net Pay mismatch");

            TestContext.WriteLine("=== All integration assertions PASSED ===");
        }

        // ══════════════════════════════════════════════════════════════════════
        //  SECTION 3 – REGRESSION TEST
        //  After a bug is fixed, these tests confirm the fix did not
        //  accidentally break any other calculation.
        // ══════════════════════════════════════════════════════════════════════

        [TestMethod]
        [TestCategory("Regression")]
        public void AllCalculations_ShouldRemainCorrect_AfterAnyCodeChange()
        {
            // This test runs the complete set of expected values as a regression guard.
            double grossPay      = _calculator.CalculateGrossPay(160);
            double uif           = _calculator.CalculateUIF(grossPay);
            double membership    = _calculator.CalculateMembershipFee(grossPay);
            double paye          = _calculator.CalculatePAYE(grossPay, 2);
            double netPay        = _calculator.CalculateNetPay(grossPay, uif, paye, membership);

            Assert.AreEqual(152000.00, grossPay,   0.01, "REGRESSION FAIL: Gross Pay changed");
            Assert.AreEqual(1520.00,   uif,        0.01, "REGRESSION FAIL: UIF changed");
            Assert.AreEqual(19760.00,  membership, 0.01, "REGRESSION FAIL: Membership Fee changed");
            Assert.AreEqual(33630.00,  paye,       0.01, "REGRESSION FAIL: PAYE changed");
            Assert.AreEqual(97090.00,  netPay,     0.01, "REGRESSION FAIL: Net Pay changed");

            TestContext.WriteLine("Regression test passed – no existing calculations were broken.");
        }
    }
}
