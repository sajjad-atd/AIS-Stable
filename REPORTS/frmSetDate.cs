using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AIS
{
    public partial class frmSetDate : Form
    {
        public frmSetDate()
        {
            InitializeComponent();
        }

        public static DateTime start = DateTime.Now, end = DateTime.Now;

        public static string Report = "";

        private void frmSetDate_Load(object sender, EventArgs e)
        {
            if (Report == "frmEditListReport")
            {
                VoucherType obj2 = new VoucherType();
                cmbVoucherType.DataSource = obj2.GetAll();
                cmbVoucherType.DisplayMember = VoucherTypeFields.Name.ToString();
                cmbVoucherType.ValueMember = VoucherTypeFields.ID.ToString();
                cmbVoucherType.Visible = true;
                label3.Visible = true;
                chkAll.Visible = true;
            }
            else
            {
                cmbVoucherType.Visible = false;
                label3.Visible = false;
                chkAll.Visible = false;
            }
            FanincialYears obj = new FanincialYears();
            DataTable dt = new DataTable();
            obj.Active = true;
            dt = obj.GetWhere(FanincialYearsFields.Active, CND.EQUAL);
            if (dt.Rows.Count > 0)
            {
                dtFrom.Value = DateTime.Parse(dt.Rows[0][FanincialYearsFields.StartYear.ToString()].ToString());
                dtTo.Value = DateTime.Parse(dt.Rows[0][FanincialYearsFields.EndYear.ToString()].ToString());
            }
            else
            {
                dtFrom.Value = DateTime.Now;
                dtTo.Value = DateTime.Now;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            end = dtTo.Value;
            start = dtFrom.Value;
            if (Report == "frmEditListReport")
            {
                if (chkAll.Checked)
                    frmEditListReport.VT = -1;
                else
                    frmEditListReport.VT = int.Parse(cmbVoucherType.SelectedValue.ToString());
                frmEditListReport obj = new frmEditListReport();
                obj.Show();
            }
            else if (Report == "frmTB1st")
            {
                frmTB1st obj = new frmTB1st();
                obj.Show();
            }
            else if (Report == "frmTB2nd")
            {
                frmTB2nd obj = new frmTB2nd();
                obj.Show();
            }
            else if (Report == "frmTB3rd")
            {
                frmTB3rd obj = new frmTB3rd();
                obj.Show();
            }
            else if (Report == "frmGeneralLedger")
            {
                frmAccount obj = new frmAccount();
                frmAccount.Report = "frmGeneralLedger";
                obj.Show();
            }
            this.Dispose();
            Report = "";
        }

        private void chkAll_Click(object sender, EventArgs e)
        {
            cmbVoucherType.Enabled = !chkAll.Checked;
        }
    }
}