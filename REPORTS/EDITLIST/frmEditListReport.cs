using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using Microsoft.Reporting.WinForms;
using System.Windows.Forms;

namespace AIS
{
    public partial class frmEditListReport : Form
    {
        public frmEditListReport()
        {
            InitializeComponent();
        }
        public static int VT = 0;
        private void frmEditListReport_Load(object sender, EventArgs e)
        {
            RV.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(LocalReport_SubreportProcessing);
            Vouchers obj = new Vouchers();
            if (VT == -1)
                VouchersBindingSource.DataSource = Vouchers.GetObjects(obj.GetByDateAllVouchers(frmSetDate.start, frmSetDate.end, VT));
            else
                VouchersBindingSource.DataSource = Vouchers.GetObjects(obj.GetByDate(frmSetDate.start, frmSetDate.end, VT));
            FanincialYears obj1 = new FanincialYears();
            obj1.EndYear = frmSetDate.end;
            obj1.StartYear = frmSetDate.start;
            FanincialYearsBindingSource.DataSource = obj1;
            this.RV.RefreshReport();
        }
        private void LocalReport_SubreportProcessing(object sender,SubreportProcessingEventArgs e)
        {
			int VoucherID = int.Parse(e.Parameters["VoucherID"].Values[0]);
			VoucherTransactions obj = new VoucherTransactions();
			obj.VoucherID = VoucherID;
			//ReportDataSource rds = new ReportDataSource("VoucherTransactions", VoucherTransactions.GetObjects(obj.GetWhere(VoucherTransactionsFields.VoucherID, CND.EQUAL), new DateTime()));
			ReportDataSource rds = new ReportDataSource("VoucherTransactions", VoucherTransactions.GetObjects(obj.GetWhere(VoucherTransactionsFields.VoucherID, CND.EQUAL)));
			e.DataSources.Add(rds);
        }
    }
}
public partial class Vouchers
{
    public string Date
    {
        get { return _CurrentDate.ToShortDateString(); }
    }
}
public partial class FanincialYears
{
    public string From
    {
        get { return _StartYear.ToShortDateString(); }
    }
    public string To
    {
        get { return _EndYear.ToShortDateString(); }
    }
}