using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
    public partial class frmHAcc : Form
    {
        public frmHAcc()
        {
            InitializeComponent();
        }
        public static bool IsOpen = false;
        bool IsNew = false, IsEdit = false, IsSearch = false;
        private void frmHAcc_Load(object sender, EventArgs e)
        {
            IsOpen = true;
            #region Load Data From Table HAcc
            HAcc obj = new HAcc();
            txtID.Text = (obj.GetMax(HAccFields.ID) + 1).ToString();
            txtAccNo.Text = obj.AccNo.Trim();
            txtAccName.Text = obj.AccName.Trim();
            //txtLine.Text = obj.Line.ToString();
            DG.DataSource = obj.GetAll();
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
            #endregion
        }
        private void frmHAcc_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            #region Load Data
            txtID.Text = DG[HAccFields.ID.ToString(), e.RowIndex].Value.ToString();
            txtAccNo.Text = DG[HAccFields.AccNo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtAccName.Text = DG[HAccFields.AccName.ToString(), e.RowIndex].Value.ToString().Trim();
            txtLine.Text = DG[HAccFields.Line.ToString(), e.RowIndex].Value.ToString();
            #endregion
            //#region Disable Edit
            //txtID.Enabled = false;
            txtAccNo.Enabled = false;
            //txtAccName.Enabled = false;
            //txtLine.Enabled = false;
            IsEdit = true;
            //IsNew = false;
            //IsSearch = false;
            //#endregion
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            #region New Record
            txtAccNo.Enabled = true;
            txtAccName.Enabled = true;
            //txtLine.Enabled = true;
            IsNew = true;
            txtAccNo.Focus();
            frmHAcc_Load(null, null);
            #endregion
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            txtAccNo.Enabled = true;
            txtAccName.Enabled = true;
            txtLine.Enabled = true;
            IsEdit = true;
            #endregion
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            #region Save New Record For Table HAcc
            HAcc obj = new HAcc();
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
                if (obj.GetWhere(HAccFields.AccNo, CND.EQUAL).Rows.Count > 0)
                {
                    MessageBox.Show("Account Number Can't Be Duplicate!");
                    txtAccNo.Text = "";
                    txtAccNo.Focus();
                    return;
                }
                obj.NewHAcc();
                MessageBox.Show("New Record Successfully Inserted.");
                IsNew = false;
            }
            else if (IsEdit)
            {
                obj.SetAll();
                MessageBox.Show("Record Successfully Updated.");
                IsEdit = false;
            }
            frmHAcc_Load(null, null);
            DG.Focus();
            #endregion
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            #region Delete
            if (DG.RowCount <= 0) return;
            HAcc obj = new HAcc(int.Parse(txtID.Text.Trim()));
            obj.DeleteWhere(HAccFields.ID, CND.EQUAL);
            frmHAcc_Load(null, null);
            #endregion
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region Search
                if (!IsSearch)
                {
                    txtAccNo.Enabled = true;
                    txtAccNo.Text = "";
                    txtAccName.Enabled = true;
                    txtAccName.Text = "";
                    IsSearch = true;
                    return;
                }
                IsSearch = false;
                HAcc obj = new HAcc();
                txtAccNo.Enabled = false;
                obj.AccNo = txtAccNo.Text.Trim();
                txtAccName.Enabled = false;
                obj.AccName = txtAccName.Text.Trim();
                DG.DataSource = obj.GetWhereLike(HAccFields.AccNo, HAccFields.AccName);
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
        private void txtAccName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave_Click(null, null);
        }
    }
}