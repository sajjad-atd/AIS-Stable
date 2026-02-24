namespace AIS
{
    partial class frmTB3rd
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
            this.VoucherTransactionsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.FanincialYearsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.RV = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.VoucherTransactionsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FanincialYearsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // VoucherTransactionsBindingSource
            // 
            this.VoucherTransactionsBindingSource.DataSource = typeof(VoucherTransactions);
            // 
            // FanincialYearsBindingSource
            // 
            this.FanincialYearsBindingSource.DataSource = typeof(FanincialYears);
            // 
            // RV
            // 
            this.RV.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "VoucherTransactions";
            reportDataSource1.Value = this.VoucherTransactionsBindingSource;
            reportDataSource2.Name = "FanincialYears";
            reportDataSource2.Value = this.FanincialYearsBindingSource;
            this.RV.LocalReport.DataSources.Add(reportDataSource1);
            this.RV.LocalReport.DataSources.Add(reportDataSource2);
            this.RV.LocalReport.ReportEmbeddedResource = "AIS.REPORTS.TRIALBALANCE.Report11.rdlc";
            this.RV.Location = new System.Drawing.Point(0, 0);
            this.RV.Name = "RV";
            this.RV.Size = new System.Drawing.Size(292, 266);
            this.RV.TabIndex = 0;
            // 
            // frmTB3rd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 266);
            this.Controls.Add(this.RV);
            this.Name = "frmTB3rd";
            this.Text = "Third Level Trial Balance . . .";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmTB3rd_Load);
            ((System.ComponentModel.ISupportInitialize)(this.VoucherTransactionsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FanincialYearsBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RV;
        private System.Windows.Forms.BindingSource VoucherTransactionsBindingSource;
        private System.Windows.Forms.BindingSource FanincialYearsBindingSource;
    }
}