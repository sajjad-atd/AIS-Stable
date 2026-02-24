using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
    public partial class frmTAcc : Form
    {
        public frmTAcc()
        {
            InitializeComponent();
            HAcc obj1 = new HAcc();
            cmbHAccNo.DataSource = obj1.GetAll();
            cmbHAccNo.DisplayMember = HAccFields.AccName.ToString();
            cmbHAccNo.ValueMember = HAccFields.AccNo.ToString();
        }
        public static bool IsOpen = false;
        bool IsNew = false, IsEdit = false, IsSearch = false;
        private void frmTAcc_Load(object sender, EventArgs e)
        {
            IsOpen = true;
           
            TAcc obj = new TAcc();
            txtID.Text = (obj.GetMax(TAccFields.ID) + 1).ToString();
            //cmbHAccNo.Text = obj.HAccNo.Trim();
            //cmbSAccNo.Text = obj.SAccNo.Trim();
            txtAccNo.Text = obj.AccNo.Trim();
            txtAccName.Text = obj.AccName.Trim();
            txtOpeningBalance.Text = obj.OpeningBalance.ToString();
            dtOpeingDate.Value = obj.OpeingDate;
            txtLine.Text = obj.Line.ToString();
            
        }
        private void frmTAcc_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            #region Load Data
            txtID.Text = DG[TAccFields.ID.ToString(), e.RowIndex].Value.ToString();
            //cmbHAccNo.SelectedValue = DG[TAccFields.HAccNo.ToString(), e.RowIndex].Value.ToString();
            //cmbSAccNo.SelectedValue = DG[TAccFields.SAccNo.ToString(), e.RowIndex].Value.ToString();
            txtAccNo.Text = DG[TAccFields.AccNo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtAccName.Text = DG[TAccFields.AccName.ToString(), e.RowIndex].Value.ToString().Trim();
            txtOpeningBalance.Text = DG[TAccFields.OpeningBalance.ToString(), e.RowIndex].Value.ToString();
            dtOpeingDate.Value = DateTime.Parse(DG[TAccFields.OpeingDate.ToString(), e.RowIndex].Value.ToString());
            txtLine.Text = DG[TAccFields.Line.ToString(), e.RowIndex].Value.ToString();
            #endregion
            #region Disable Edit
            txtID.Enabled = false;
            cmbHAccNo.Enabled = false;
            cmbSAccNo.Enabled = false;
            txtAccNo.Enabled = false;
            txtAccName.Enabled = false;
            txtOpeningBalance.Enabled = false;
            dtOpeingDate.Enabled = false;
            txtLine.Enabled = false;
            IsEdit = false;
            IsNew = false;
            IsSearch = false;
            #endregion
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            #region New Record
            cmbHAccNo.Enabled = true;
            cmbSAccNo.Enabled = true;
            txtAccNo.Enabled = true;
            txtAccName.Enabled = true;
            txtOpeningBalance.Enabled = true;
            dtOpeingDate.Enabled = true;
            txtLine.Enabled = true;
            IsNew = true;
            frmTAcc_Load(null, null);
            #endregion
            txtAccNo.Focus();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            //cmbHAccNo.Enabled = true;
            //cmbSAccNo.Enabled = true;
            //txtAccNo.Enabled = true;
            txtAccName.Enabled = true;
            txtOpeningBalance.Enabled = true;
            dtOpeingDate.Enabled = true;
            txtLine.Enabled = true;
            IsEdit = true;
            #endregion
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            #region Save New Record For Table TAcc
            TAcc obj = new TAcc();
            if (txtAccNo.Text.Trim().Length < 3)
            {
                MessageBox.Show("Account Lenght Must Be Greater Then 3!");
                txtAccNo.Text = "";
                txtAccNo.Focus();
                return;
            }
            
            if (!DBA.IsNumber(txtID.Text.Trim()))
            {
                MessageBox.Show("ID Field Must Be Numeric!");
                txtID.Text = "0";
                txtID.Focus();
                return;
            }
            obj.ID = int.Parse(txtID.Text.Trim());
            obj.HAccNo = cmbHAccNo.SelectedValue.ToString().Trim();
            obj.SAccNo = cmbSAccNo.SelectedValue.ToString().Trim();
            obj.AccNo = txtAccNo.Text.Trim();
            obj.AccName = txtAccName.Text.Trim();
            obj.OpeningBalance = float.Parse(txtOpeningBalance.Text.Trim());
            obj.OpeingDate = dtOpeingDate.Value;
            if (!DBA.IsNumber(txtLine.Text.Trim()))
            {
                MessageBox.Show("Line Field Must Be Numeric!");
                txtLine.Text = "0";
                txtLine.Focus();
                return;
            }
            obj.Line = int.Parse(txtLine.Text.Trim());
            if (IsNew)
            {
                if (obj.GetWhereMulti(TAccFields.AccNo, TAccFields.AND__, TAccFields.HAccNo, TAccFields.AND__, TAccFields.SAccNo).Rows.Count > 0) 
                {
                    MessageBox.Show("Account Number Can't Be Duplicate!");
                    txtAccNo.Text = "";
                    txtAccNo.Focus();
                    return;
                }
                obj.NewTAcc();
                IsNew = false;
            }
            else if (IsEdit)
            {
                obj.SetAll();
                IsEdit = false;
            }
            frmTAcc_Load(null, null);
            cmbSAccNo_SelectedValueChanged(null, null);
            btnNew_Click(null, null);
            txtAccNo.Focus();
            #endregion
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            #region Delete
            if (DG.RowCount <= 0) return;
            TAcc obj = new TAcc(int.Parse(txtID.Text.Trim()));
            obj.DeleteWhere(TAccFields.ID, CND.EQUAL);
            frmTAcc_Load(null, null);
            #endregion
            cmbSAccNo_SelectedValueChanged(null, null);
            btnNew_Click(null,null);
            txtAccNo.Focus();
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region Search
                if (!IsSearch)
                {
                    cmbHAccNo.Enabled = true;
                    cmbHAccNo.Text = "";
                    cmbSAccNo.Enabled = true;
                    cmbSAccNo.Text = "";
                    txtAccNo.Enabled = true;
                    txtAccNo.Text = "";
                    txtAccName.Enabled = true;
                    txtAccName.Text = "";
                    IsSearch = true;
                    return;
                }
                IsSearch = false;
                TAcc obj = new TAcc();
                cmbHAccNo.Enabled = false;
                obj.HAccNo = cmbHAccNo.Text.Trim();
                cmbSAccNo.Enabled = false;
                obj.SAccNo = cmbSAccNo.Text.Trim();
                txtAccNo.Enabled = false;
                obj.AccNo = txtAccNo.Text.Trim();
                txtAccName.Enabled = false;
                obj.AccName = txtAccName.Text.Trim();
                DG.DataSource = obj.GetWhereLike(TAccFields.HAccNo, TAccFields.SAccNo, TAccFields.AccNo, TAccFields.AccName);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Guest Searching!\nSystem Exception : " + ex.Message);
            }
        }
        private void cmbHAccNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtAccNo.Text.Trim().Length == frmMain.AccountMask.Length || e.KeyCode == Keys.Enter)
                cmbSAccNo.Focus();
        }
        private void cmbSAccNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtAccNo.Focus();
        }
        private void txtAccNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtAccNo.Text.Trim().Length == frmMain.AccountMask.Length)
                txtAccName.Focus();
        }
        private void txtAccName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtOpeningBalance.Focus();
        }
        private void txtOpeningBalance_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave_Click(null, null);
        }
        private void dtOpeingDate_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave_Click(null, null);
        }
        bool IsDataLoaded = false;
        private void cmbHAccNo_SelectedValueChanged(object sender, EventArgs e)
        {
            IsDataLoaded = false;
            SAcc obj2 = new SAcc();
            obj2.HAccNo = cmbHAccNo.SelectedValue.ToString();
            cmbSAccNo.DataSource = obj2.GetWhere(SAccFields.HAccNo, CND.EQUAL);
            cmbSAccNo.DisplayMember = SAccFields.AccName.ToString();
            cmbSAccNo.ValueMember = SAccFields.AccNo.ToString();
            IsDataLoaded = true;
            if (cmbSAccNo.Items.Count > 0)
            {
                cmbSAccNo.SelectedIndex = 0;
                cmbSAccNo_SelectedValueChanged(null, null);
            }
        }
        private void cmbSAccNo_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!IsDataLoaded) return;
            TAcc obj = new TAcc();
            obj.HAccNo = cmbHAccNo.SelectedValue.ToString();
            obj.SAccNo = cmbSAccNo.SelectedValue.ToString();
            DG.DataSource = obj.GetWhereMulti(TAccFields.HAccNo, TAccFields.AND__, TAccFields.SAccNo);
            if (DG.RowCount > 0 && !IsNew)
                DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            for (int i = 0; i < DG.ColumnCount; i++)
                DG.Columns[i].Visible = false;
            if (DG.ColumnCount > 0)
            {
                DG.Columns[HAccFields.AccNo.ToString()].Visible = true;
                DG.Columns[HAccFields.AccName.ToString()].Visible = true;
                DG.Columns[HAccFields.AccName.ToString()].Width = 280;
                DG.Columns[HAccFields.AccName.ToString()].HeaderText = "Account Name";
                DG.Columns[HAccFields.AccNo.ToString()].HeaderText = "Account No";
            }
        }
    }
}