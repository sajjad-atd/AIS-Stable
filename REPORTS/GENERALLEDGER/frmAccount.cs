using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AIS
{
    public partial class frmAccount : Form
    {
        public frmAccount()
        {
            InitializeComponent();
        }

        public static string Report = "";
        
        private void frmAccount_Load(object sender, EventArgs e)
        {
            txtFrom_KeyUp(null, new KeyEventArgs(Keys.Back));
            txtTo_KeyUp(null, new KeyEventArgs(Keys.Back));
            FanincialYears obj = new FanincialYears();
            obj.Active = true;
            DataTable dt = new DataTable();
            dt = obj.GetWhere(FanincialYearsFields.Active, CND.EQUAL);
            if (dt.Rows.Count > 0)
            {
                dtFrom.Value = DateTime.Parse(dt.Rows[0][FanincialYearsFields.StartYear.ToString()].ToString());
                dtTo.Value = DateTime.Parse(dt.Rows[0][FanincialYearsFields.EndYear.ToString()].ToString());
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            frmGeneralLedger obj = new frmGeneralLedger();
            frmGeneralLedger.Sdt = dtFrom.Value;
            frmGeneralLedger.Edt = dtTo.Value;
            frmGeneralLedger.AccountStart = txtAccountFrom.Text.Trim();
            frmGeneralLedger.AccountEnd = txtAccountTo.Text.Trim();
            obj.Show();
            this.Dispose();
        }

        private void txtFrom_Enter(object sender, EventArgs e)
        {
            txtFrom_KeyUp(null, new KeyEventArgs(Keys.Back));
        }

        private void txtTo_Enter(object sender, EventArgs e)
        {
            txtTo_KeyUp(null, new KeyEventArgs(Keys.Back));
        }

        private void txtFrom_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DGFrom_KeyUp(null, e);
                txtTo.Focus();
                return;
            }
            else if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                if (DGFrom.Rows.Count > 0)
                {
                    DGFrom.Focus();
                    DGFrom_KeyUp(null, e);
                    return;
                }
            }
            TAcc obj = new TAcc();
            obj.AccName = txtFrom.Text;
            DGFrom.DataSource = obj.GetWhereLike(TAccFields.AccName);
            if (DGFrom.ColumnCount > 0)
            {
                DGFrom.Columns[TAccFields.ID.ToString()].Visible = false;
                DGFrom.Columns[TAccFields.SAccNo.ToString()].Visible = false;
                DGFrom.Columns[TAccFields.HAccNo.ToString()].Visible = false;
                DGFrom.Columns[TAccFields.Line.ToString()].Visible = false;
                DGFrom.Columns[TAccFields.OpeingDate.ToString()].Visible = false;
                DGFrom.Columns[TAccFields.OpeningBalance.ToString()].Visible = false;
                DGFrom.Columns[TAccFields.AccNo.ToString()].HeaderText = "";
                DGFrom.Columns[TAccFields.AccNo.ToString()].Width = 30;
                DGFrom.Columns[TAccFields.AccName.ToString()].Width = 195;
                DGFrom.Columns[TAccFields.AccName.ToString()].HeaderText = "Name";
            }
        }

        private void DGFrom_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtTo.Focus();
                return;
            }
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
                txtFrom.Focus();
            txtFrom.Text = DGFrom[TAccFields.AccName.ToString(), DGFrom.SelectedRows[0].Index].Value.ToString();
            txtHead.Text = DGFrom[TAccFields.HAccNo.ToString(), DGFrom.SelectedRows[0].Index].Value.ToString();
            txtSub.Text = DGFrom[TAccFields.SAccNo.ToString(), DGFrom.SelectedRows[0].Index].Value.ToString();
            txtAccountFrom.Text = DGFrom[TAccFields.HAccNo.ToString(), DGFrom.SelectedRows[0].Index].Value.ToString().Trim();
            txtAccountFrom.Text += " " + DGFrom[TAccFields.SAccNo.ToString(), DGFrom.SelectedRows[0].Index].Value.ToString().Trim();
            txtAccountFrom.Text += " " + DGFrom[TAccFields.AccNo.ToString(), DGFrom.SelectedRows[0].Index].Value.ToString().Trim();
            DataTable dt = new DataTable();
            HAcc obj = new HAcc();
            obj.AccNo = txtHead.Text;
            dt = obj.GetWhere(HAccFields.AccNo, CND.EQUAL);
            if (dt.Rows.Count > 0)
                txtHead.Text = dt.Rows[0][HAccFields.AccName.ToString()].ToString().Trim();
            SAcc obj1 = new SAcc();
            obj1.AccNo = txtSub.Text;
            dt = obj1.GetWhere(SAccFields.AccNo, CND.EQUAL);
            if (dt.Rows.Count > 0)
                txtSub.Text = dt.Rows[0][SAccFields.AccName.ToString()].ToString().Trim();
        }

        private void txtTo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DGTo_KeyUp(null, e);
                dtFrom.Focus();
                return;
            }
            else if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                if (DGTo.Rows.Count > 0)
                {
                    DGTo.Focus();
                    DGTo_KeyUp(null,e);
                    return;
                }
            }
            TAcc obj = new TAcc();
            obj.AccName = txtTo.Text;
            DGTo.DataSource = obj.GetWhereLike(TAccFields.AccName);
            if (DGTo.ColumnCount > 0)
            {
                DGTo.Columns[TAccFields.ID.ToString()].Visible = false;
                DGTo.Columns[TAccFields.SAccNo.ToString()].Visible = false;
                DGTo.Columns[TAccFields.HAccNo.ToString()].Visible = false;
                DGTo.Columns[TAccFields.Line.ToString()].Visible = false;
                DGTo.Columns[TAccFields.OpeingDate.ToString()].Visible = false;
                DGTo.Columns[TAccFields.OpeningBalance.ToString()].Visible = false;
                DGTo.Columns[TAccFields.AccNo.ToString()].HeaderText = "";
                DGTo.Columns[TAccFields.AccNo.ToString()].Width = 30;
                DGTo.Columns[TAccFields.AccName.ToString()].Width = 195;
                DGTo.Columns[TAccFields.AccName.ToString()].HeaderText = "Name";
            }
        }

        private void DGTo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dtFrom.Focus();
                return;
            }
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
                txtTo.Focus();
            txtTo.Text = DGTo[TAccFields.AccName.ToString(), DGTo.SelectedRows[0].Index].Value.ToString();
            txtHead1.Text = DGTo[TAccFields.HAccNo.ToString(), DGTo.SelectedRows[0].Index].Value.ToString();
            txtSub1.Text = DGTo[TAccFields.SAccNo.ToString(), DGTo.SelectedRows[0].Index].Value.ToString();
            txtAccountTo.Text = DGTo[TAccFields.HAccNo.ToString(), DGTo.SelectedRows[0].Index].Value.ToString().Trim();
            txtAccountTo.Text += " " + DGTo[TAccFields.SAccNo.ToString(), DGTo.SelectedRows[0].Index].Value.ToString().Trim();
            txtAccountTo.Text += " " + DGTo[TAccFields.AccNo.ToString(), DGTo.SelectedRows[0].Index].Value.ToString().Trim();
            DataTable dt = new DataTable();
            HAcc obj = new HAcc();
            obj.AccNo = txtHead1.Text;
            dt = obj.GetWhere(HAccFields.AccNo, CND.EQUAL);
            if (dt.Rows.Count > 0)
                txtHead1.Text = dt.Rows[0][HAccFields.AccName.ToString()].ToString();
            SAcc obj1 = new SAcc();
            obj1.AccNo = txtSub1.Text;
            dt = obj1.GetWhere(SAccFields.AccNo, CND.EQUAL);
            if (dt.Rows.Count > 0)
                txtSub1.Text = dt.Rows[0][SAccFields.AccName.ToString()].ToString();
        }

        private void DGFrom_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DGFrom_KeyUp(null, new KeyEventArgs(Keys.Down));
        }

        private void DGTo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DGTo_KeyUp(null, new KeyEventArgs(Keys.Down));
        }

        private void dtFrom_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                dtTo.Focus();
        }

        private void dtTo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnOk_Click(null, null);
        }
    }
}