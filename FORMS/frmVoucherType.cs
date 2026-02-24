using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
    public partial class frmVoucherType : Form
    {
        public frmVoucherType()
        {
            InitializeComponent();
        }
        public static bool IsOpen = false;
        bool IsNew = false, IsEdit = false, IsSearch = false;
        private void frmVoucherType_Load(object sender, EventArgs e)
        {
            IsOpen = true;
            #region Load Data From Table VoucherType
            VoucherType obj = new VoucherType();
            txtID.Text = (obj.GetMax(VoucherTypeFields.ID) + 1).ToString();
            txtName.Text = obj.Name.Trim();
            txtDescription.Text = obj.Description.Trim();
            DG.DataSource = obj.GetAll();
            if (DG.RowCount > 0 && !IsNew)
                DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            if (DG.ColumnCount > 0)
            {
                DG.Columns[VoucherTypeFields.ID.ToString()].Visible = false;
                DG.Columns[VoucherTypeFields.Description.ToString()].Width = 280;
            }
            #endregion
        }
        private void frmVoucherType_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            #region Load Data
            txtID.Text = DG[VoucherTypeFields.ID.ToString(), e.RowIndex].Value.ToString();
            txtName.Text = DG[VoucherTypeFields.Name.ToString(), e.RowIndex].Value.ToString().Trim();
            txtDescription.Text = DG[VoucherTypeFields.Description.ToString(), e.RowIndex].Value.ToString().Trim();
            #endregion
            #region Disable Edit
            txtID.Enabled = false;
            txtName.Enabled = false;
            txtDescription.Enabled = false;
            IsEdit = false;
            IsNew = false;
            IsSearch = false;
            #endregion
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            #region New Record
            txtName.Enabled = true;
            txtDescription.Enabled = true;
            IsNew = true;
            frmVoucherType_Load(null, null);
            #endregion
            txtName.Focus();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            txtName.Enabled = true;
            txtDescription.Enabled = true;
            IsEdit = true;
            #endregion
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            #region Save New Record For Table VoucherType
            VoucherType obj = new VoucherType();
            if (!DBA.IsNumber(txtID.Text.Trim()))
            {
                MessageBox.Show("ID Field Must Be Numeric!");
                txtID.Text = "0";
                txtID.Focus();
                return;
            }
            obj.ID = int.Parse(txtID.Text.Trim());
            obj.Name = txtName.Text.Trim();
            obj.Description = txtDescription.Text.Trim();
            if (IsNew)
            {
                if (obj.GetWhere(VoucherTypeFields.Name, CND.EQUAL).Rows.Count > 0)
                {
                    MessageBox.Show("Voucher Type Name Can't Be Duplicate!");
                    txtName.Text = "";
                    txtName.Focus();
                    return;
                }
                obj.NewVoucherType();
                MessageBox.Show("New Record Successfully Inserted.");
                IsNew = false;
            }
            else if (IsEdit)
            {
                obj.SetAll();
                MessageBox.Show("Record Successfully Updated.");
                IsEdit = false;
            }
            frmVoucherType_Load(null, null);
            #endregion
            btnNew_Click(null, null);
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            #region Delete
            if (DG.RowCount <= 0) return;
            VoucherType obj = new VoucherType(int.Parse(txtID.Text.Trim()));
            obj.DeleteWhere(VoucherTypeFields.ID, CND.EQUAL);
            frmVoucherType_Load(null, null);
            #endregion
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region Search
                if (!IsSearch)
                {
                    txtName.Enabled = true;
                    txtName.Text = "";
                    txtDescription.Enabled = true;
                    txtDescription.Text = "";
                    IsSearch = true;
                    return;
                }
                IsSearch = false;
                VoucherType obj = new VoucherType();
                txtName.Enabled = false;
                obj.Name = txtName.Text.Trim();
                txtDescription.Enabled = false;
                obj.Description = txtDescription.Text.Trim();
                DG.DataSource = obj.GetWhereLike(VoucherTypeFields.Name, VoucherTypeFields.Description);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Guest Searching!\nSystem Exception : " + ex.Message);
            }
        }
        private void txtName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                if (txtName.Text.Trim().Length > 0)
                    txtDescription.Focus();
        }
        private void txtDescription_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave_Click(null, null);
        }
    }
}