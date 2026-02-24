namespace AIS
{
    partial class frmTB1st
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
            this.RV = new Microsoft.Reporting.WinForms.ReportViewer();
            this.FanincialYearsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.VoucherTransactionsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.FanincialYearsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VoucherTransactionsBindingSource)).BeginInit();
            this.SuspendLayout();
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
            this.RV.LocalReport.ReportEmbeddedResource = "AIS.REPORTS.TRIALBALANCE.Report8.rdlc";
            this.RV.Location = new System.Drawing.Point(0, 0);
            this.RV.Name = "RV";
            this.RV.Size = new System.Drawing.Size(292, 266);
            this.RV.TabIndex = 0;
            // 
            // FanincialYearsBindingSource
            // 
            this.FanincialYearsBindingSource.DataSource = typeof(FanincialYears);
            // 
            // VoucherTransactionsBindingSource
            // 
            this.VoucherTransactionsBindingSource.DataSource = typeof(VoucherTransactions);
            // 
            // frmTB1st
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 266);
            this.Controls.Add(this.RV);
            this.Name = "frmTB1st";
            this.Text = "First Level Trial Balance . . .";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmTB1st_Load);
            ((System.ComponentModel.ISupportInitialize)(this.FanincialYearsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VoucherTransactionsBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RV;
        private System.Windows.Forms.BindingSource FanincialYearsBindingSource;
        private System.Windows.Forms.BindingSource VoucherTransactionsBindingSource;

    }
}