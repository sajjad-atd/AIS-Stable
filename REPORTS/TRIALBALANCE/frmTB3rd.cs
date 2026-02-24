using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
namespace AIS
{
    public partial class frmTB3rd : Form
    {
        public frmTB3rd()
        {
            InitializeComponent();
        }

        private void frmTB3rd_Load(object sender, EventArgs e)
        {
            RV.LocalReport.SubreportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(LocalReport_SubreportProcessing);
            FanincialYears obj = new FanincialYears();
            obj.StartYear = frmSetDate.start;
            obj.EndYear = frmSetDate.end;
            FanincialYearsBindingSource.DataSource = obj;
            VoucherTransactions obj1 = new VoucherTransactions();
            VoucherTransactionsBindingSource.DataSource = obj1.GroupByHeader(obj.StartYear, obj.EndYear);
            this.RV.RefreshReport();
        }

        void LocalReport_SubreportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
            if (e.ReportPath == "Report12")
            {
                VoucherTransactions obj = new VoucherTransactions();
                VoucherTransactions.SOB = 0;
                obj.HAcc = e.Parameters[VoucherTransactionsFields.HAcc.ToString()].Values[0];
                ReportDataSource rds = new ReportDataSource("VoucherTransactions", obj.GroupBySub(frmSetDate.start, frmSetDate.end));
                e.DataSources.Add(rds);
            }
            else
            {
                VoucherTransactions obj = new VoucherTransactions();
                VoucherTransactions.SOB = 0;
                obj.HAcc = e.Parameters[VoucherTransactionsFields.HAcc.ToString()].Values[0];
                obj.SAcc = e.Parameters[VoucherTransactionsFields.SAcc.ToString()].Values[0];
                ReportDataSource rds = new ReportDataSource("VoucherTransactions", obj.GroupByTransaction(frmSetDate.start, frmSetDate.end));
                e.DataSources.Add(rds);
            }
        }
    }
}