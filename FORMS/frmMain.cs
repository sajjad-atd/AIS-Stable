using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AIS
{
    public partial class frmMain : Form
    {
        public static string AccountMask = "000";
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnHAcc_Click(object sender, EventArgs e)
        {
            frmHAcc frm = new frmHAcc();
            frm.Show();
        }

        private void btnSAcc_Click(object sender, EventArgs e)
        {
            frmSAcc frm = new frmSAcc();
            frm.Show();
        }

        private void btnTAcc_Click(object sender, EventArgs e)
        {
            frmTAcc frm = new frmTAcc();
            frm.Show();
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            frmTransactions frm = new frmTransactions();
            frm.Show();
        }

        private void btnCOA_Click(object sender, EventArgs e)
        {
            frmCOA frm = new frmCOA();
            frm.Show();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            try
            {
				//if (DateTime.Now >= DateTime.Parse("12/12/2007"))
				//{
				//    MessageBox.Show("Invalid Database Format!");
				//    this.Dispose();
				//}
				timer1.Start();
				DBA.ConnStr = DBA.ReadFromFile("AIS.ini", "ConnStr");
				int x = DBA.ConnStr.IndexOf(';');
				this.Text += "    [" + DBA.ConnStr.Substring(0, x) + "]";
				x = DBA.ConnStr.IndexOf("Database");
				int l = DBA.ConnStr.Length - 1;
				this.Text += "    [" + DBA.ConnStr.Substring(x, l - x) + "]";
				//DBA.DynamicPath = false;
				//DBA.AccessFileName = DBA.ReadFromFile("AIS.ini", "FileNameWithPath");
                frmLogin obj = new frmLogin();
                obj.ShowDialog();
                if (frmLogin.UserID == "-1") this.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                this.Dispose();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void voucherEditioinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTransactions frm = new frmTransactions();
            frmTransactions.IsAdmin = true;
            frm.Show();
        }

        private void chartOfAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCOAReport obj = new frmCOAReport();
            obj.Show();
        }

        private void editListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSetDate obj = new frmSetDate();
            frmSetDate.Report = "frmEditListReport";
            obj.Show();
        }

        private void defineFanincialYearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFanincialYears obj = new frmFanincialYears();
            obj.Show();
        }

        private void generalLedgerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAccount obj = new frmAccount();
            obj.Show();
        }

        private void stLevelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSetDate obj = new frmSetDate();
            frmSetDate.Report = "frmTB1st";
            obj.Show();
        }

        private void ndLevelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSetDate obj = new frmSetDate();
            frmSetDate.Report = "frmTB2nd";
            obj.Show();
        }

        private void rdLevelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSetDate obj = new frmSetDate();
            frmSetDate.Report = "frmTB3rd";
            obj.Show();
        }

        private void voucherTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVoucherType obj = new frmVoucherType();
            obj.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                Config obj = new Config();
                obj.FieldName = "Version";
                DataTable dataTable = new DataTable();
                dataTable = obj.GetWhere(ConfigFields.FieldName, CND.EQUAL);
                if (dataTable.Rows.Count > 0)
                    obj = new Config(int.Parse(dataTable.Rows[0][ConfigFields.ID.ToString()].ToString()));
                if (obj.FieldValue != "1.0.0.3")
                {
                    timer1.Stop();
                    MessageBox.Show("You Need To Update Your Program Version!\n\nVersion : " + obj.FieldValue);
                    this.Dispose();
                }
            }
            catch (Exception ex)
            {
                timer1.Stop();
                MessageBox.Show("Version Detection Error!\nSystem Exception : " + ex.Message);
                this.Dispose();
            }
        }

        private void openingBalancesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOpeningBalances obj = new frmOpeningBalances();
            obj.ShowDialog();
        }

    }
}