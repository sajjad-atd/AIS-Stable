using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
    public partial class frmSuppliers : Form
    {
        public frmSuppliers()
        {
            InitializeComponent();
        }
        public static bool IsOpen = false;
        bool IsNew = false, IsEdit = false, IsSearch = false;
        private void frmSuppliers_Load(object sender, EventArgs e)
        {
            IsOpen = true;
            #region Load Data From Table Suppliers
            Suppliers obj = new Suppliers();
            txtID.Text = (obj.GetMax(SuppliersFields.ID) + 1).ToString();
            txtSupplierName.Text = obj.SupplierName.Trim();
            txtCompanyName.Text = obj.CompanyName.Trim();
            txtPhoneNo.Text = obj.PhoneNo.Trim();
            txtMobileNo.Text = obj.MobileNo.Trim();
            txtFAXNo.Text = obj.FAXNo.Trim();
            txtPOBox.Text = obj.POBox.Trim();
            txtAddress.Text = obj.Address.Trim();
            DG.DataSource = obj.GetAll();
            if (DG.RowCount > 0 && !IsNew)
                DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            #endregion
        }
        private void frmSuppliers_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            #region Load Data
            txtID.Text = DG[SuppliersFields.ID.ToString(), e.RowIndex].Value.ToString();
            txtSupplierName.Text = DG[SuppliersFields.SupplierName.ToString(), e.RowIndex].Value.ToString().Trim();
            txtCompanyName.Text = DG[SuppliersFields.CompanyName.ToString(), e.RowIndex].Value.ToString().Trim();
            txtPhoneNo.Text = DG[SuppliersFields.PhoneNo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtMobileNo.Text = DG[SuppliersFields.MobileNo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtFAXNo.Text = DG[SuppliersFields.FAXNo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtPOBox.Text = DG[SuppliersFields.POBox.ToString(), e.RowIndex].Value.ToString().Trim();
            txtAddress.Text = DG[SuppliersFields.Address.ToString(), e.RowIndex].Value.ToString().Trim();
            #endregion
            #region Disable Edit
            txtID.Enabled = false;
            txtSupplierName.Enabled = false;
            txtCompanyName.Enabled = false;
            txtPhoneNo.Enabled = false;
            txtMobileNo.Enabled = false;
            txtFAXNo.Enabled = false;
            txtPOBox.Enabled = false;
            txtAddress.Enabled = false;
            IsEdit = false;
            IsNew = false;
            IsSearch = false;
            #endregion
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            #region New Record
            txtSupplierName.Enabled = true;
            txtCompanyName.Enabled = true;
            txtPhoneNo.Enabled = true;
            txtMobileNo.Enabled = true;
            txtFAXNo.Enabled = true;
            txtPOBox.Enabled = true;
            txtAddress.Enabled = true;
            IsNew = true;
            frmSuppliers_Load(null, null);
            #endregion
            txtCompanyName.Focus();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            txtSupplierName.Enabled = true;
            txtCompanyName.Enabled = true;
            txtPhoneNo.Enabled = true;
            txtMobileNo.Enabled = true;
            txtFAXNo.Enabled = true;
            txtPOBox.Enabled = true;
            txtAddress.Enabled = true;
            IsEdit = true;
            #endregion
            txtCompanyName.Focus();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtCompanyName.Text.Trim() == "")
            {
                txtCompanyName.Focus();
                MessageBox.Show("Company Name Can't Be Empty!");
                return;
            }
            if (txtSupplierName.Text.Trim() == "")
            {
                txtSupplierName.Focus();
                MessageBox.Show("Contact Person Name Can't Be Empty!");
                return;
            }
            #region Save New Record For Table Suppliers
            Suppliers obj = new Suppliers();
            if (!DBA.IsNumber(txtID.Text.Trim()))
            {
                MessageBox.Show("ID Field Must Be Numeric!");
                txtID.Text = "0";
                txtID.Focus();
                return;
            }
            obj.ID = int.Parse(txtID.Text.Trim());
            obj.SupplierName = txtSupplierName.Text.Trim();
            obj.CompanyName = txtCompanyName.Text.Trim();
            obj.PhoneNo = txtPhoneNo.Text.Trim();
            obj.MobileNo = txtMobileNo.Text.Trim();
            obj.FAXNo = txtFAXNo.Text.Trim();
            obj.POBox = txtPOBox.Text.Trim();
            obj.Address = txtAddress.Text.Trim();
            if (IsNew)
            {
                obj.NewSuppliers();
                MessageBox.Show("New Record Successfully Inserted.");
                IsNew = false;
            }
            else if (IsEdit)
            {
                obj.SetAll();
                MessageBox.Show("Record Successfully Updated.");
                IsEdit = false;
            }
            frmSuppliers_Load(null, null);
            #endregion
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            #region Delete
            if (DG.RowCount <= 0) return;
            Suppliers obj = new Suppliers(int.Parse(txtID.Text.Trim()));
            obj.DeleteWhere(SuppliersFields.ID, CND.EQUAL);
            frmSuppliers_Load(null, null);
            #endregion
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region Search
                if (!IsSearch)
                {
                    txtSupplierName.Enabled = true;
                    txtSupplierName.Text = "";
                    txtCompanyName.Enabled = true;
                    txtCompanyName.Text = "";
                    txtPhoneNo.Enabled = true;
                    txtPhoneNo.Text = "";
                    txtMobileNo.Enabled = true;
                    txtMobileNo.Text = "";
                    txtFAXNo.Enabled = true;
                    txtFAXNo.Text = "";
                    txtPOBox.Enabled = true;
                    txtPOBox.Text = "";
                    txtAddress.Enabled = true;
                    txtAddress.Text = "";
                    IsSearch = true;
                    txtCompanyName.Focus();
                    return;
                }
                IsSearch = false;
                Suppliers obj = new Suppliers();
                txtSupplierName.Enabled = false;
                obj.SupplierName = txtSupplierName.Text.Trim();
                txtCompanyName.Enabled = false;
                obj.CompanyName = txtCompanyName.Text.Trim();
                txtPhoneNo.Enabled = false;
                obj.PhoneNo = txtPhoneNo.Text.Trim();
                txtMobileNo.Enabled = false;
                obj.MobileNo = txtMobileNo.Text.Trim();
                txtFAXNo.Enabled = false;
                obj.FAXNo = txtFAXNo.Text.Trim();
                txtPOBox.Enabled = false;
                obj.POBox = txtPOBox.Text.Trim();
                txtAddress.Enabled = false;
                obj.Address = txtAddress.Text.Trim();
                DG.DataSource = obj.GetWhereLike(SuppliersFields.SupplierName, SuppliersFields.CompanyName, SuppliersFields.PhoneNo, SuppliersFields.MobileNo, SuppliersFields.FAXNo, SuppliersFields.POBox, SuppliersFields.Address);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Suppliers Searching!\nSystem Exception : " + ex.Message);
            }
        }

        private void txtCompanyName_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtCompanyName.Text.Trim() == "")
                return;
            if (e.KeyCode == Keys.Enter)
                txtSupplierName.Focus();
        }

        private void txtSupplierName_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtSupplierName.Text.Trim() == "")
                return;
            if (e.KeyCode == Keys.Enter)
                txtPhoneNo.Focus();
        }

        private void txtPhoneNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtMobileNo.Focus();
        }

        private void txtMobileNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtFAXNo.Focus();
        }

        private void txtFAXNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtPOBox.Focus();
        }

        private void txtPOBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtAddress.Focus();
        }

        private void txtAddress_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave_Click(null, null);
                btnNew_Click(null, null);
            }
        }
    }
}