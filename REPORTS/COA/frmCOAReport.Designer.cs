using Microsoft.Reporting.WinForms;
namespace AIS
{
    partial class frmCOAReport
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
            this.RV = new Microsoft.Reporting.WinForms.ReportViewer();
            this.HAccBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.HAccBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // RV
            // 
            this.RV.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "HAcc";
            reportDataSource1.Value = this.HAccBindingSource;
            this.RV.LocalReport.DataSources.Add(reportDataSource1);
            this.RV.LocalReport.ReportEmbeddedResource = "AIS.REPORTS.COA.Report1.rdlc";
            this.RV.Location = new System.Drawing.Point(0, 0);
            this.RV.Name = "RV";
            this.RV.Size = new System.Drawing.Size(292, 266);
            this.RV.TabIndex = 0;
            // 
            // HAccBindingSource
            // 
            this.HAccBindingSource.DataSource = typeof(HAcc);
            // 
            // frmCOAReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 266);
            this.Controls.Add(this.RV);
            this.Name = "frmCOAReport";
            this.Text = "Chart Of Accounts . . .";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmCOAReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.HAccBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RV;
        private System.Windows.Forms.BindingSource HAccBindingSource;
    }
}