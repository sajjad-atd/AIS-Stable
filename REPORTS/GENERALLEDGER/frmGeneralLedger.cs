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
    public partial class frmGeneralLedger : Form
    {
        public frmGeneralLedger()
        {
            InitializeComponent();
        }

        public static string AccountStart = "", AccountEnd = "";
        
        public static DateTime Sdt = DateTime.Now, Edt = DateTime.Now;
        
        private void frmGeneralLedger_Load(object sender, EventArgs e)
        {
            RV.LocalReport.SubreportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(LocalReport_SubreportProcessing);
            DataSet ds = new DataSet();
            ds = DBA.ExecuteQuery("SELECT * FROM ACCOUNTS WHERE ACCOUNT >= ' " + AccountStart + "'AND ACCOUNT <= ' " + AccountEnd + "'");
            if (ds.Tables[0].Rows.Count < 1)
                ds = DBA.ExecuteQuery("SELECT * FROM ACCOUNTS WHERE ACCOUNT >= ' " + AccountEnd + "'AND ACCOUNT <= ' " + AccountStart + "'");
            TAccBindingSource.DataSource = TAcc.GetObjects(ds.Tables[0]);
            FanincialYears obj1 = new FanincialYears();
            obj1.StartYear = Sdt;
            obj1.EndYear = Edt;
            FanincialYearsBindingSource.DataSource = obj1;
            this.RV.RefreshReport();
        }
        
        void LocalReport_SubreportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
			string HAccNo, SAccNo, TAccNo;
			HAccNo = e.Parameters["HAccNo"].Values[0];
			SAccNo = e.Parameters["SAccNo"].Values[0];
			TAccNo = e.Parameters["AccNo"].Values[0];
			TAcc obj1 = new TAcc();
			obj1.AccNo = TAccNo;
			obj1.HAccNo = HAccNo;
			obj1.SAccNo = SAccNo;
			DataTable dt = new DataTable();
			VoucherTransactions obj = new VoucherTransactions();
			obj.Sdt = Sdt;
			obj.HAcc = HAccNo;
			obj.SAcc = SAccNo;
			obj.AccNo = TAccNo;
			VoucherTransactions.balance = obj.OpeningBalance;
			string SQL = "Select * From [VoucherTransactions] Where [AccNo] =' " + TAccNo + "' AND [SAcc] =' " + SAccNo + "' AND [HAcc] =' " + HAccNo + "' AND ( CurrentDate >= '" + Sdt.ToShortDateString() + "' AND CurrentDate <= '" + Edt.ToShortDateString() + "') ORDER BY CurrentDate";
			DataTable dt11 = new DataTable();
			dt11 = DBA.ExecuteQuery(SQL).Tables[0];
			//ReportDataSource rds = new ReportDataSource("VoucherTransactions", VoucherTransactions.GetObjects(DBA.ExecuteQuery(SQL).Tables[0], Sdt));
			ReportDataSource rds = new ReportDataSource("VoucherTransactions", VoucherTransactions.GetObjects(DBA.ExecuteQuery(SQL).Tables[0]));
			e.DataSources.Add(rds);
        }
    }
}
