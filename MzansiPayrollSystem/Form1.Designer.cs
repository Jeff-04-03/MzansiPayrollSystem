namespace MzansiPayrollSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ── Controls ──────────────────────────────────────────────────────
            this.lblTitle           = new System.Windows.Forms.Label();
            this.lblContractorName  = new System.Windows.Forms.Label();
            this.lblHoursWorked     = new System.Windows.Forms.Label();
            this.lblDependents      = new System.Windows.Forms.Label();
            this.txtContractorName  = new System.Windows.Forms.TextBox();
            this.txtHoursWorked     = new System.Windows.Forms.TextBox();
            this.txtDependents      = new System.Windows.Forms.TextBox();

            this.lblGrossPay        = new System.Windows.Forms.Label();
            this.lblPAYE            = new System.Windows.Forms.Label();
            this.lblUIF             = new System.Windows.Forms.Label();
            this.lblMembershipFee   = new System.Windows.Forms.Label();
            this.lblTotalDeductions = new System.Windows.Forms.Label();
            this.lblNetPay          = new System.Windows.Forms.Label();

            this.txtGrossPay        = new System.Windows.Forms.TextBox();
            this.txtPAYE            = new System.Windows.Forms.TextBox();
            this.txtUIF             = new System.Windows.Forms.TextBox();
            this.txtMembershipFee   = new System.Windows.Forms.TextBox();
            this.txtTotalDeductions = new System.Windows.Forms.TextBox();
            this.txtNetPay          = new System.Windows.Forms.TextBox();

            this.btnCalculate       = new System.Windows.Forms.Button();
            this.btnReset           = new System.Windows.Forms.Button();
            this.btnExit            = new System.Windows.Forms.Button();

            this.panelInput         = new System.Windows.Forms.Panel();
            this.panelOutput        = new System.Windows.Forms.Panel();
            this.lblInputHeader     = new System.Windows.Forms.Label();
            this.lblOutputHeader    = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // ── Form ──────────────────────────────────────────────────────────
            this.Text            = "Mzansi Tech Contractors Payroll System";
            this.Size            = new System.Drawing.Size(900, 560);
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor       = System.Drawing.Color.FromArgb(240, 244, 248);
            this.Font            = new System.Drawing.Font("Segoe UI", 9.5f);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;

            // ── Title ─────────────────────────────────────────────────────────
            this.lblTitle.Text      = "Mzansi Tech Contractors";
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 16f, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(0, 70, 127);
            this.lblTitle.Size      = new System.Drawing.Size(884, 50);
            this.lblTitle.Location  = new System.Drawing.Point(0, 0);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Dock      = System.Windows.Forms.DockStyle.Top;

            // ── Input Panel ───────────────────────────────────────────────────
            this.panelInput.Location  = new System.Drawing.Point(20, 60);
            this.panelInput.Size      = new System.Drawing.Size(400, 420);
            this.panelInput.BackColor = System.Drawing.Color.White;
            this.panelInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblInputHeader.Text      = "Contractor Details";
            this.lblInputHeader.Font      = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            this.lblInputHeader.ForeColor = System.Drawing.Color.White;
            this.lblInputHeader.BackColor = System.Drawing.Color.FromArgb(0, 120, 180);
            this.lblInputHeader.Size      = new System.Drawing.Size(400, 35);
            this.lblInputHeader.Location  = new System.Drawing.Point(0, 0);
            this.lblInputHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Contractor Name
            this.lblContractorName.Text     = "Contractor Name";
            this.lblContractorName.Location = new System.Drawing.Point(20, 60);
            this.lblContractorName.Size     = new System.Drawing.Size(150, 22);
            this.txtContractorName.Location = new System.Drawing.Point(20, 85);
            this.txtContractorName.Size     = new System.Drawing.Size(355, 25);

            // Hours Worked
            this.lblHoursWorked.Text     = "Hours Worked";
            this.lblHoursWorked.Location = new System.Drawing.Point(20, 125);
            this.lblHoursWorked.Size     = new System.Drawing.Size(150, 22);
            this.txtHoursWorked.Location = new System.Drawing.Point(20, 150);
            this.txtHoursWorked.Size     = new System.Drawing.Size(355, 25);

            // Dependents
            this.lblDependents.Text     = "Number of Dependents";
            this.lblDependents.Location = new System.Drawing.Point(20, 190);
            this.lblDependents.Size     = new System.Drawing.Size(180, 22);
            this.txtDependents.Location = new System.Drawing.Point(20, 215);
            this.txtDependents.Size     = new System.Drawing.Size(355, 25);

            // Buttons
            this.btnCalculate.Text      = "Calculate Net Pay";
            this.btnCalculate.Location  = new System.Drawing.Point(20, 270);
            this.btnCalculate.Size      = new System.Drawing.Size(140, 38);
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(0, 120, 180);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnCalculate.Click    += new System.EventHandler(this.btnCalculate_Click);

            this.btnReset.Text      = "Reset";
            this.btnReset.Location  = new System.Drawing.Point(175, 270);
            this.btnReset.Size      = new System.Drawing.Size(90, 38);
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Click    += new System.EventHandler(this.btnReset_Click);

            this.btnExit.Text      = "Exit";
            this.btnExit.Location  = new System.Drawing.Point(280, 270);
            this.btnExit.Size      = new System.Drawing.Size(90, 38);
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(180, 40, 40);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Click    += new System.EventHandler(this.btnExit_Click);

            this.panelInput.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblInputHeader, this.lblContractorName, this.txtContractorName,
                this.lblHoursWorked, this.txtHoursWorked,
                this.lblDependents, this.txtDependents,
                this.btnCalculate, this.btnReset, this.btnExit
            });

            // ── Output Panel ──────────────────────────────────────────────────
            this.panelOutput.Location  = new System.Drawing.Point(440, 60);
            this.panelOutput.Size      = new System.Drawing.Size(430, 420);
            this.panelOutput.BackColor = System.Drawing.Color.White;
            this.panelOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblOutputHeader.Text      = "Payroll Results";
            this.lblOutputHeader.Font      = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            this.lblOutputHeader.ForeColor = System.Drawing.Color.White;
            this.lblOutputHeader.BackColor = System.Drawing.Color.FromArgb(0, 120, 180);
            this.lblOutputHeader.Size      = new System.Drawing.Size(430, 35);
            this.lblOutputHeader.Location  = new System.Drawing.Point(0, 0);
            this.lblOutputHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Gross Pay
            this.lblGrossPay.Text      = "Gross Pay:";
            this.lblGrossPay.Location  = new System.Drawing.Point(20, 55);
            this.lblGrossPay.Size      = new System.Drawing.Size(180, 22);
            this.txtGrossPay.Location  = new System.Drawing.Point(210, 53);
            this.txtGrossPay.Size      = new System.Drawing.Size(195, 25);
            this.txtGrossPay.ReadOnly  = true;
            this.txtGrossPay.BackColor = System.Drawing.Color.FromArgb(235, 245, 255);
            this.txtGrossPay.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);

            // PAYE
            this.lblPAYE.Text      = "PAYE Deduction:";
            this.lblPAYE.Location  = new System.Drawing.Point(20, 103);
            this.lblPAYE.Size      = new System.Drawing.Size(180, 22);
            this.txtPAYE.Location  = new System.Drawing.Point(210, 101);
            this.txtPAYE.Size      = new System.Drawing.Size(195, 25);
            this.txtPAYE.ReadOnly  = true;
            this.txtPAYE.BackColor = System.Drawing.Color.FromArgb(235, 245, 255);
            this.txtPAYE.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);

            // UIF
            this.lblUIF.Text      = "UIF Deduction:";
            this.lblUIF.Location  = new System.Drawing.Point(20, 151);
            this.lblUIF.Size      = new System.Drawing.Size(180, 22);
            this.txtUIF.Location  = new System.Drawing.Point(210, 149);
            this.txtUIF.Size      = new System.Drawing.Size(195, 25);
            this.txtUIF.ReadOnly  = true;
            this.txtUIF.BackColor = System.Drawing.Color.FromArgb(235, 245, 255);
            this.txtUIF.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);

            // Membership Fee
            this.lblMembershipFee.Text      = "Membership Fee:";
            this.lblMembershipFee.Location  = new System.Drawing.Point(20, 199);
            this.lblMembershipFee.Size      = new System.Drawing.Size(180, 22);
            this.txtMembershipFee.Location  = new System.Drawing.Point(210, 197);
            this.txtMembershipFee.Size      = new System.Drawing.Size(195, 25);
            this.txtMembershipFee.ReadOnly  = true;
            this.txtMembershipFee.BackColor = System.Drawing.Color.FromArgb(235, 245, 255);
            this.txtMembershipFee.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);

            // Total Deductions
            this.lblTotalDeductions.Text      = "Total Deductions:";
            this.lblTotalDeductions.Location  = new System.Drawing.Point(20, 247);
            this.lblTotalDeductions.Size      = new System.Drawing.Size(180, 22);
            this.txtTotalDeductions.Location  = new System.Drawing.Point(210, 245);
            this.txtTotalDeductions.Size      = new System.Drawing.Size(195, 25);
            this.txtTotalDeductions.ReadOnly  = true;
            this.txtTotalDeductions.BackColor = System.Drawing.Color.FromArgb(235, 245, 255);
            this.txtTotalDeductions.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);

            // Net Pay styled distinctly
            this.lblNetPay.Text      = "Net Pay:";
            this.lblNetPay.Location  = new System.Drawing.Point(20, 295);
            this.lblNetPay.Size      = new System.Drawing.Size(180, 22);
            this.lblNetPay.Font      = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.lblNetPay.ForeColor = System.Drawing.Color.FromArgb(0, 100, 0);
            this.txtNetPay.Location  = new System.Drawing.Point(210, 293);
            this.txtNetPay.Size      = new System.Drawing.Size(195, 28);
            this.txtNetPay.ReadOnly  = true;
            this.txtNetPay.BackColor = System.Drawing.Color.FromArgb(200, 240, 210);
            this.txtNetPay.Font      = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);

            this.panelOutput.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblOutputHeader,
                this.lblGrossPay, this.txtGrossPay,
                this.lblPAYE, this.txtPAYE,
                this.lblUIF, this.txtUIF,
                this.lblMembershipFee, this.txtMembershipFee,
                this.lblTotalDeductions, this.txtTotalDeductions,
                this.lblNetPay, this.txtNetPay
            });

            // ── Add to Form ───────────────────────────────────────────────────
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.panelInput, this.panelOutput
            });

            this.ResumeLayout(false);
        }

        // ── Field declarations ─────────────────────────────────────────────────
        private System.Windows.Forms.Label   lblTitle;
        private System.Windows.Forms.Label   lblInputHeader, lblOutputHeader;
        private System.Windows.Forms.Panel   panelInput, panelOutput;
        private System.Windows.Forms.Label   lblContractorName, lblHoursWorked, lblDependents;
        private System.Windows.Forms.TextBox txtContractorName, txtHoursWorked, txtDependents;
        private System.Windows.Forms.Label   lblGrossPay, lblPAYE, lblUIF, lblMembershipFee, lblTotalDeductions, lblNetPay;
        private System.Windows.Forms.TextBox txtGrossPay, txtPAYE, txtUIF, txtMembershipFee, txtTotalDeductions, txtNetPay;
        private System.Windows.Forms.Button  btnCalculate, btnReset, btnExit;
    }
}
