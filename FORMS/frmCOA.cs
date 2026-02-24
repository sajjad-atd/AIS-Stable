using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AIS
{
    public partial class frmCOA : Form
    {
        public frmCOA()
        {
            InitializeComponent();
        }

        int HAcc, SAcc, TAcc = 0;
        public static bool IsOpen = false;
        bool IsHNew = false, IsHEdit = false, IsHSearch = false;
        bool IsSNew = false, IsSEdit = false, IsSSearch = false;
        bool IsTNew = false, IsTEdit = false, IsTSearch = false;

        private void frmCOA_Load(object sender, EventArgs e)
        {
            IsOpen = true;
            HAcc obj = new HAcc();
            DGHAcc.DataSource = obj.GetAll();
            if (DGHAcc.RowCount > 0 && !IsHNew)
                DGHAcc_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            for (int i = 0; i < DGHAcc.ColumnCount; i++) 
                DGHAcc.Columns[i].Visible = false;
            if (DGHAcc.ColumnCount > 0)
            {
                DGHAcc.Columns[HAccFields.AccNo.ToString()].Visible = true;
                DGHAcc.Columns[HAccFields.AccName.ToString()].Visible = true;
                DGHAcc.Columns[HAccFields.AccName.ToString()].Width = 560;
                DGHAcc.Columns[HAccFields.AccName.ToString()].HeaderText = "Account Name";
                DGHAcc.Columns[HAccFields.AccNo.ToString()].HeaderText = "Account No";
            }
        }


        private void DGHAcc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            HAcc = int.Parse(DGHAcc[HAccFields.ID.ToString(), e.RowIndex].Value.ToString());
            txtHAccNo.Text = DGHAcc[HAccFields.AccNo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtHAccName.Text = DGHAcc[HAccFields.AccName.ToString(), e.RowIndex].Value.ToString().Trim();
            //txtHLine.Text = DGHAcc[HAccFields.Line.ToString(), e.RowIndex].Value.ToString();
            IsHEdit = true;
            SAcc obj = new SAcc();
            obj.HAccNo = txtHAccNo.Text;
            DGSAcc.DataSource = obj.GetWhere(SAccFields.HAccNo, CND.EQUAL);
            if (DGSAcc.RowCount > 0 && !IsSNew)
                DGSAcc_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            for (int i = 0; i < DGSAcc.ColumnCount; i++)
                DGSAcc.Columns[i].Visible = false;
            if (DGSAcc.ColumnCount > 0)
            {
                DGSAcc.Columns[SAccFields.AccNo.ToString()].Visible = true;
                DGSAcc.Columns[SAccFields.AccName.ToString()].Visible = true;
                DGSAcc.Columns[SAccFields.AccName.ToString()].Width = 560;
                DGSAcc.Columns[SAccFields.AccName.ToString()].HeaderText = "Account Name";
                DGSAcc.Columns[SAccFields.AccNo.ToString()].HeaderText = "Account No";
            }
        }

        private void DGSAcc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            SAcc = int.Parse(DGSAcc[SAccFields.ID.ToString(), e.RowIndex].Value.ToString());
            txtSAccNo.Text = DGSAcc[SAccFields.AccNo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtSAccName.Text = DGSAcc[SAccFields.AccName.ToString(), e.RowIndex].Value.ToString().Trim();
            //txtSLine.Text = DGSAcc[SAccFields.Line.ToString(), e.RowIndex].Value.ToString();
            IsSEdit = true;
            TAcc obj = new TAcc();
            obj.SAccNo = txtSAccNo.Text;
            obj.HAccNo = txtHAccNo.Text;
            DGTAcc.DataSource = obj.GetWhereMulti(TAccFields.HAccNo, TAccFields.AND__, TAccFields.SAccNo);
            if (DGTAcc.RowCount > 0 && !IsTNew)
                DGTAcc_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            for (int i = 0; i < DGTAcc.ColumnCount; i++)
                DGTAcc.Columns[i].Visible = false;
            if (DGTAcc.ColumnCount > 0)
            {
                DGTAcc.Columns[TAccFields.AccNo.ToString()].Visible = true;
                DGTAcc.Columns[TAccFields.AccName.ToString()].Visible = true;
                DGTAcc.Columns[TAccFields.AccName.ToString()].Width = 250;
                DGTAcc.Columns[TAccFields.AccName.ToString()].HeaderText = "Account Name";
                DGTAcc.Columns[TAccFields.AccNo.ToString()].HeaderText = "Account No";
            }

        }

        private void DGTAcc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            TAcc = int.Parse(DGTAcc[TAccFields.ID.ToString(), e.RowIndex].Value.ToString());
            txtTAccNo.Text = DGTAcc[TAccFields.AccNo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtTAccName.Text = DGTAcc[TAccFields.AccName.ToString(), e.RowIndex].Value.ToString().Trim();
            //txtTLine.Text = DGTAcc[TAccFields.Line.ToString(), e.RowIndex].Value.ToString();
            txtTBalance.Text = DGTAcc[TAccFields.OpeningBalance.ToString(), e.RowIndex].Value.ToString();
            dtTOpeningDate.Value = DateTime.Parse(DGTAcc[TAccFields.OpeingDate.ToString(), e.RowIndex].Value.ToString());
            IsTEdit = true;
        }

        private void btnHNew_Click(object sender, EventArgs e)
        {
            txtHAccName.Text = "";
            txtHAccNo.Text = "";
            //txtHLine.Text = "";
            IsHNew = true;
            txtHAccNo.Focus();
            frmCOA_Load(null, null);
        }
        private void btnHSave_Click(object sender, EventArgs e)
        {
            HAcc obj = new HAcc();
            obj.ID = -1;
            obj.AccNo = txtHAccNo.Text.Trim();
            obj.AccName = txtHAccName.Text.Trim();
            //if (!DBA.IsNumber(txtHLine.Text.Trim()))
            //{
            //    MessageBox.Show("Line Of Hearder Account Field Must Be Numeric!");
            //    txtHLine.Text = "0";
            //    txtHLine.Focus();
            //    return;
            //}
            obj.Line = obj.GetMax(HAccFields.Line) + 1;// int.Parse(txtHLine.Text.Trim());
            if (IsHNew)
            {
                obj.NewHAcc();
                MessageBox.Show("New Hearder Account Successfully Inserted.");
                IsHNew = false;
            }
            else if (IsHEdit)
            {
                obj.ID = HAcc;
                obj.SetAll();
                MessageBox.Show("Hearder Account Successfully Updated.");
                IsHEdit = false;
            }
            frmCOA_Load(null, null);
        }
        private void btnHDelete_Click(object sender, EventArgs e)
        {
            if (DGHAcc.RowCount <= 0) return;
            HAcc obj = new HAcc(HAcc);
            obj.DeleteWhere(HAccFields.ID, CND.EQUAL);
            MessageBox.Show("Header Account Successfully Deleted.");
            frmCOA_Load(null, null);
        }
        private void btnHSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsHSearch)
                {
                    txtHAccNo.Text = "";
                    txtHAccName.Text = "";
                    IsHSearch = true;
                    return;
                }
                IsHSearch = false;
                HAcc obj = new HAcc();
                obj.AccNo = txtHAccNo.Text.Trim();
                obj.AccName = txtHAccName.Text.Trim();
                DGHAcc.DataSource = obj.GetWhereLike(HAccFields.AccNo, HAccFields.AccName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Header Account Searching!\nSystem Exception : " + ex.Message);
            }
        }

        private void btnSNew_Click(object sender, EventArgs e)
        {
            txtSAccName.Text = "";
            txtSAccNo.Text = "";
            //txtSLine.Text = "";
            txtSAccNo.Focus();
            IsSNew = true;
        }
        private void btnSSave_Click(object sender, EventArgs e)
        {
            SAcc obj = new SAcc();
            obj.ID = -1;
            obj.HAccNo = txtHAccNo.Text.Trim();
            obj.AccNo = txtSAccNo.Text.Trim();
            obj.AccName = txtSAccName.Text.Trim();
            //if (!DBA.IsNumber(txtSLine.Text.Trim()))
            //{
            //    MessageBox.Show("Line Of Sub Account Field Must Be Numeric!");
            //    txtHLine.Text = "0";
            //    txtHLine.Focus();
            //    return;
            //}
            obj.Line = obj.GetMax(SAccFields.Line) + 1;// int.Parse(txtSLine.Text.Trim());
            if (IsSNew)
            {
                obj.NewSAcc();
                MessageBox.Show("New Sub Account Successfully Inserted.");
                IsSNew = false;
            }
            else if (IsSEdit)
            {
                obj.ID = SAcc;
                obj.SetAll();
                MessageBox.Show("Sub Account Successfully Updated.");
                IsSEdit = false;
            }
            obj.HAccNo = txtHAccNo.Text;
            DGSAcc.DataSource = obj.GetWhere(SAccFields.HAccNo, CND.EQUAL);
            if (DGSAcc.RowCount > 0 && !IsSNew)
                DGSAcc_CellClick(null, new DataGridViewCellEventArgs(0, 0));
        }
        private void btnSDelete_Click(object sender, EventArgs e)
        {
            if (DGSAcc.RowCount <= 0) return;
            SAcc obj = new SAcc(SAcc);
            obj.DeleteWhere(SAccFields.ID, CND.EQUAL);
            MessageBox.Show("Sub Account Successfully Deleted.");
            obj.HAccNo = txtHAccNo.Text;
            DGSAcc.DataSource = obj.GetWhere(SAccFields.HAccNo, CND.EQUAL);
            if (DGSAcc.RowCount > 0 && !IsSNew)
                DGSAcc_CellClick(null, new DataGridViewCellEventArgs(0, 0));
        }
        private void btnSSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsSSearch)
                {
                    txtSAccNo.Text = "";
                    txtSAccName.Text = "";
                    IsSSearch = true;
                    return;
                }
                IsSSearch = false;
                SAcc obj = new SAcc();
                obj.AccNo = txtSAccNo.Text.Trim();
                obj.AccName = txtSAccName.Text.Trim();
                DGSAcc.DataSource = obj.GetWhereLike(SAccFields.AccNo, SAccFields.AccName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Sub Account Searching!\nSystem Exception : " + ex.Message);
            }
        }

        private void btnTNew_Click(object sender, EventArgs e)
        {
            txtTAccName.Text = "";
            txtTAccNo.Text = "";
            //txtTLine.Text = "";
            txtTBalance.Text = "";
            dtTOpeningDate.Value = DateTime.Now;
            txtTAccNo.Focus();
            IsTNew = true;
        }
        private void btnTSave_Click(object sender, EventArgs e)
        {
            TAcc obj = new TAcc();
            obj.ID = -1;
            obj.HAccNo = txtHAccNo.Text.Trim();
            obj.SAccNo = txtSAccNo.Text.Trim();
            obj.AccNo = txtTAccNo.Text.Trim();
            obj.AccName = txtTAccName.Text.Trim();
            obj.OpeingDate = dtTOpeningDate.Value;
            if (!DBA.IsDecimal(txtTBalance.Text.Trim()))
            {
                MessageBox.Show("Line Of Transaction Account Field Must Be Numeric!");
                txtTBalance.Text = "0.0";
                txtTBalance.Focus();
                return;
            }
            obj.OpeningBalance = float.Parse(txtTBalance.Text);
            //if (!DBA.IsNumber(txtTLine.Text.Trim()))
            //{
            //    MessageBox.Show("Line Of Transaction Account Field Must Be Numeric!");
            //    txtTLine.Text = "0";
            //    txtTLine.Focus();
            //    return;
            //}
            obj.Line = obj.GetMax(TAccFields.Line) + 1;//int.Parse(txtTLine.Text.Trim());
            if (IsTNew)
            {
                obj.NewTAcc();
                MessageBox.Show("New Transaction Account Successfully Inserted.");
                IsTNew = false;
            }
            else if (IsTEdit)
            {
                obj.ID = TAcc;
                obj.SetAll();
                MessageBox.Show("Transaction Account Successfully Updated.");
                IsTEdit = false;
            }
            obj.SAccNo = txtSAccNo.Text;
            DGTAcc.DataSource = obj.GetWhereMulti(TAccFields.HAccNo, TAccFields.AND__, TAccFields.SAccNo);
            if (DGTAcc.RowCount > 0 && !IsSNew)
                DGTAcc_CellClick(null, new DataGridViewCellEventArgs(0, 0));
        }
        private void btnTDelete_Click(object sender, EventArgs e)
        {
            if (DGTAcc.RowCount <= 0) return;
            TAcc obj = new TAcc(TAcc);
            obj.DeleteWhere(TAccFields.ID, CND.EQUAL);
            MessageBox.Show("Transaction Account Successfully Deleted.");
            obj.SAccNo = txtSAccNo.Text;
            obj.HAccNo = txtHAccNo.Text;
            DGTAcc.DataSource = obj.GetWhereMulti(TAccFields.HAccNo, TAccFields.AND__, TAccFields.SAccNo);
            if (DGTAcc.RowCount > 0 && !IsTNew)
                DGTAcc_CellClick(null, new DataGridViewCellEventArgs(0, 0));
        }
        private void btnTSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsTSearch)
                {
                    txtTAccNo.Text = "";
                    txtTAccName.Text = "";
                    IsTSearch = true;
                    return;
                }
                IsTSearch = false;
                TAcc obj = new TAcc();
                obj.AccNo = txtTAccNo.Text.Trim();
                obj.AccName = txtTAccName.Text.Trim();
                DGTAcc.DataSource = obj.GetWhereLike(TAccFields.AccNo, TAccFields.AccName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Transaction Account Searching!\nSystem Exception : " + ex.Message);
            }
        }

        private void txtHAccNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtHAccNo.Text.Trim().Length == frmMain.AccountMask.Length || e.KeyCode == Keys.Enter) 
                txtHAccName.Focus();
        }
        private void txtHAccName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnHSave.Focus();
        }

        private void txtSAccNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtSAccNo.Text.Trim().Length == frmMain.AccountMask.Length || e.KeyCode == Keys.Enter)
                txtSAccName.Focus();
        }
        private void txtSAccName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSSave.Focus();
        }
        
        private void txtTAccNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtTAccNo.Text.Trim().Length == frmMain.AccountMask.Length || e.KeyCode == Keys.Enter)
                txtTBalance.Focus();
        }
        private void txtTBalance_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtTAccName.Focus();
        }
        private void txtTAccName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                dtTOpeningDate.Focus(); 
        }
        private void dtTOpeningDate_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnTSave.Focus();
        }
    }
}