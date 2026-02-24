using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AIS
{
    public partial class frmTB1st : Form
    {
        public static string HAccount = "";

        public frmTB1st()
        {
            InitializeComponent();
        }

        private void frmTB1st_Load(object sender, EventArgs e)
        {
            FanincialYears obj = new FanincialYears();
            obj.StartYear = frmSetDate.start;
            obj.EndYear = frmSetDate.end;
            FanincialYearsBindingSource.DataSource = obj;
            VoucherTransactions obj1 = new VoucherTransactions();
            VoucherTransactionsBindingSource.DataSource = obj1.GroupByHeader(obj.StartYear, obj.EndYear);
            this.RV.RefreshReport();
        }
    }
}