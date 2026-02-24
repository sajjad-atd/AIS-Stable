namespace AIS
{
    partial class frmEditListReport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource3 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.FanincialYearsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.VouchersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.RV = new Microsoft.Reporting.WinForms.ReportViewer();
            this.VoucherTransactionsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.FanincialYearsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VouchersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VoucherTransactionsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // FanincialYearsBindingSource
            // 
            this.FanincialYearsBindingSource.DataSource = typeof(FanincialYears);
            // 
            // VouchersBindingSource
            // 
            this.VouchersBindingSource.DataSource = typeof(Vouchers);
            // 
            // RV
            // 
            this.RV.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "Vouchers";
            reportDataSource1.Value = this.VouchersBindingSource;
            reportDataSource2.Name = "FanincialYears";
            reportDataSource2.Value = this.FanincialYearsBindingSource;
            reportDataSource3.Name = "VoucherTransactions";
            reportDataSource3.Value = this.VoucherTransactionsBindingSource;
            this.RV.LocalReport.DataSources.Add(reportDataSource1);
            this.RV.LocalReport.DataSources.Add(reportDataSource2);
            this.RV.LocalReport.DataSources.Add(reportDataSource3);
            this.RV.LocalReport.ReportEmbeddedResource = "AIS.REPORTS.EDITLIST.Report4.rdlc";
            this.RV.Location = new System.Drawing.Point(0, 0);
            this.RV.Name = "RV";
            this.RV.Size = new System.Drawing.Size(292, 266);
            this.RV.TabIndex = 0;
            // 
            // VoucherTransactionsBindingSource
            // 
            this.VoucherTransactionsBindingSource.DataSource = typeof(VoucherTransactions);
            // 
            // frmEditListReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 266);
            this.Controls.Add(this.RV);
            this.Name = "frmEditListReport";
            this.Text = "Edit List . . .";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmEditListReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.FanincialYearsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VouchersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VoucherTransactionsBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RV;
        private System.Windows.Forms.BindingSource FanincialYearsBindingSource;
        private System.Windows.Forms.BindingSource VouchersBindingSource;
        private System.Windows.Forms.BindingSource VoucherTransactionsBindingSource;
    }
}