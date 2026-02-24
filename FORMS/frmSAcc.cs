using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
    public partial class frmSAcc : Form
    {
        public frmSAcc()
        {
            InitializeComponent();
            HAcc obj1 = new HAcc();
            cmbHAccNo.DataSource = obj1.GetAll();
            cmbHAccNo.DisplayMember = HAccFields.AccName.ToString();
            cmbHAccNo.ValueMember = HAccFields.AccNo.ToString();
            IsLoaded = true;
            if (cmbHAccNo.Items.Count > 0)
                cmbHAccNo_SelectedValueChanged(null, null);
        }
        public static bool IsOpen = false;
        bool IsNew = false, IsEdit = false, IsSearch = false, IsLoaded = false;
        private void frmSAcc_Load(object sender, EventArgs e)
        {
            IsOpen = true;
            SAcc obj = new SAcc();
            txtID.Text = (obj.GetMax(SAccFields.ID) + 1).ToString();
            //cmbHAccNo.Text = obj.HAccNo.Trim();
            txtAccNo.Text = obj.AccNo.Trim();
            txtAccName.Text = obj.AccName.Trim();
            txtLine.Text = obj.Line.ToString();
            IsLoaded = false;
            
        }
        private void frmSAcc_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            #region Load Data
            txtID.Text = DG[SAccFields.ID.ToString(), e.RowIndex].Value.ToString();
            //cmbHAccNo.SelectedValue = DG[SAccFields.HAccNo.ToString(), e.RowIndex].Value.ToString();
            txtAccNo.Text = DG[SAccFields.AccNo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtAccName.Text = DG[SAccFields.AccName.ToString(), e.RowIndex].Value.ToString().Trim();
            txtLine.Text = DG[SAccFields.Line.ToString(), e.RowIndex].Value.ToString();
            #endregion
            #region Disable Edit
            txtID.Enabled = false;
            cmbHAccNo.Enabled = false;
            txtAccNo.Enabled = false;
            txtAccName.Enabled = false;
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
            txtAccNo.Enabled = true;
            txtAccName.Enabled = true;
            txtLine.Enabled = true;
            IsNew = true;
            frmSAcc_Load(null, null);
            txtAccNo.Focus();
            #endregion
            IsLoaded = true;
            cmbHAccNo_SelectedValueChanged(null, null);
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            //cmbHAccNo.Enabled = true;
            //txtAccNo.Enabled = true;
            txtAccName.Enabled = true;
            txtLine.Enabled = true;
            IsEdit = true;
            #endregion
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            #region Save New Record For Table SAcc
            SAcc obj = new SAcc();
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
            obj.AccNo = txtAccNo.Text.Trim();
            obj.AccName = txtAccName.Text.Trim();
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
                if (obj.GetWhereMulti(SAccFields.AccNo, SAccFields.AND__, SAccFields.HAccNo).Rows.Count > 0) 
                {
                    MessageBox.Show("Account Number Can't Be Duplicate!");
                    txtAccNo.Text = "";
                    txtAccNo.Focus();
                    return;
                }
                obj.NewSAcc();
                IsNew = false;
            }
            else if (IsEdit)
            {
                obj.SetAll();
                IsEdit = false;
            }
            frmSAcc_Load(null, null);
            #endregion
            btnNew_Click(null, null);
            txtAccNo.Focus();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            #region Delete
            if (DG.RowCount <= 0) return;
            SAcc obj = new SAcc(int.Parse(txtID.Text.Trim()));
            obj.DeleteWhere(SAccFields.ID, CND.EQUAL);
            frmSAcc_Load(null, null);
            #endregion
            btnNew_Click(null, null);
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
                    txtAccNo.Enabled = true;
                    txtAccNo.Text = "";
                    txtAccName.Enabled = true;
                    txtAccName.Text = "";
                    IsSearch = true;
                    return;
                }
                IsSearch = false;
                SAcc obj = new SAcc();
                cmbHAccNo.Enabled = false;
                obj.HAccNo = cmbHAccNo.Text.Trim();
                txtAccNo.Enabled = false;
                obj.AccNo = txtAccNo.Text.Trim();
                txtAccName.Enabled = false;
                obj.AccName = txtAccName.Text.Trim();
                DG.DataSource = obj.GetWhereLike(SAccFields.HAccNo, SAccFields.AccNo, SAccFields.AccName);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Guest Searching!\nSystem Exception : " + ex.Message);
            }
        }
        private void txtAccNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtAccNo.Text.Trim().Length == frmMain.AccountMask.Length)
                txtAccName.Focus();
        }
        private void cmbHAccNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtAccNo.Text.Trim().Length == frmMain.AccountMask.Length || e.KeyCode == Keys.Enter)
                txtAccNo.Focus();
        }
        private void txtAccName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave_Click(null, null);
        }
        private void cmbHAccNo_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!IsLoaded) return;
            SAcc obj = new SAcc();
            obj.HAccNo = cmbHAccNo.SelectedValue.ToString();
            DG.DataSource = obj.GetWhere(SAccFields.HAccNo, CND.EQUAL);
            if (DG.RowCount > 0 && !IsNew)
                DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            for (int i = 0; i < DG.ColumnCount; i++)
                DG.Columns[i].Visible = false;
            if (DG.ColumnCount > 0)
            {
                DG.Columns[SAccFields.AccNo.ToString()].Visible = true;
                DG.Columns[SAccFields.AccName.ToString()].Visible = true;
                DG.Columns[SAccFields.AccName.ToString()].Width = 270;
                DG.Columns[SAccFields.AccName.ToString()].HeaderText = "Account Name";
                DG.Columns[SAccFields.AccNo.ToString()].HeaderText = "Account No";
            }
        }
    }
}