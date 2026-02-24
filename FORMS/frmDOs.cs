using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
    public partial class frmDOs : Form
    {
        public frmDOs()
        {
            InitializeComponent();
            txtLPONo.Text = "";
            txtJobNo.Text = "";
            dtDODate.Value = DateTime.Now;
        }
        public static bool IsOpen = false;
        bool IsNew = false, IsEdit = false, IsSearch = false;
        private void frmDOs_Load(object sender, EventArgs e)
        {
            IsOpen = true;
            txtDONo_TextChanged(null, null);
			string SQL = "SELECT Max(Supplier) Supplier,DONo FROM DOs GROUP BY DONo";
			DataSet ds = DBA.ExecuteQuery(SQL);
			DGDOs.DataSource = ds.Tables[0];
			DGDOs.Columns[DOsFields.DONo.ToString()].Width = 50;
        }
        private void frmDOs_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            #region Load Data
            txtID.Text = DG[DOsFields.ID.ToString(), e.RowIndex].Value.ToString();
            txtLPONo.Text = DG[DOsFields.LPONo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtJobNo.Text = DG[DOsFields.JobNo.ToString(), e.RowIndex].Value.ToString().Trim();
            //dtDODate.Value = DateTime.Parse(DG[DOsFields.DODate.ToString(), e.RowIndex].Value.ToString());
            txtSupplier.Text = DG[DOsFields.Supplier.ToString(), e.RowIndex].Value.ToString().Trim();
            txtDONo.Text = DG[DOsFields.DONo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtDescription.Text = DG[DOsFields.Description.ToString(), e.RowIndex].Value.ToString().Trim();
            txtUnit.Text = DG[DOsFields.Unit.ToString(), e.RowIndex].Value.ToString().Trim();
            txtQuantity.Text = DG[DOsFields.Quantity.ToString(), e.RowIndex].Value.ToString();
            txtPrice.Text = DG[DOsFields.Price.ToString(), e.RowIndex].Value.ToString();
            #endregion
            #region Disable Edit
            txtID.Enabled = false;
            txtLPONo.Enabled = false;
            txtJobNo.Enabled = false;
            dtDODate.Enabled = false;
            txtSupplier.Enabled = false;
            txtDONo.Enabled = false;
            txtDescription.Enabled = false;
            txtUnit.Enabled = false;
            txtQuantity.Enabled = false;
            txtPrice.Enabled = false;
            IsEdit = false;
            IsNew = false;
            IsSearch = false;
            #endregion
            btnEdit_Click(null, null);
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            #region New Record
            txtLPONo.Enabled = true;
            txtJobNo.Enabled = true;
            dtDODate.Enabled = true;
            txtSupplier.Enabled = true;
            txtDONo.Enabled = true;
            txtDescription.Enabled = true;
            txtUnit.Enabled = true;
            txtQuantity.Enabled = true;
            txtPrice.Enabled = true;
            IsNew = true;
            frmDOs_Load(null, null);
            #endregion
            txtLPONo.Focus();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            txtLPONo.Enabled = true;
            txtJobNo.Enabled = true;
            dtDODate.Enabled = true;
            txtSupplier.Enabled = true;
            txtDONo.Enabled = true;
            txtDescription.Enabled = true;
            txtUnit.Enabled = true;
            txtQuantity.Enabled = true;
            txtPrice.Enabled = true;
            IsEdit = true;
            #endregion
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtDescription.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Description Can't Be Empty.");
                txtDescription.Focus();
                return;
            }
            if (!DBA.IsDecimal(txtQuantity.Text))
            {
                MessageBox.Show("Quantity Must Be Decimal OR Numeric!");
                txtQuantity.Text = "0";
                txtQuantity.Focus();
                return;
            }
            #region Save New Record For Table DOs
            DOs obj = new DOs();
            if (!DBA.IsNumber(txtID.Text.Trim()))
            {
                MessageBox.Show("ID Field Must Be Numeric!");
                txtID.Text = "0";
                txtID.Focus();
                return;
            }
            obj.ID = int.Parse(txtID.Text.Trim());
            obj.LPONo = txtLPONo.Text.Trim();
            obj.JobNo = txtJobNo.Text.Trim();
            obj.DODate = dtDODate.Value;
            obj.Supplier = txtSupplier.Text.Trim();
            obj.DONo = txtDONo.Text.Trim();
            obj.Description = txtDescription.Text.Trim();
            obj.Unit = txtUnit.Text.Trim();
            obj.Quantity = int.Parse(txtQuantity.Text.Trim());
            obj.Price = float.Parse(txtPrice.Text.Trim());
            if (IsNew)
            {
                obj.NewDOs();
                //MessageBox.Show("New Record Successfully Inserted.");
                IsNew = false;
            }
            else if (IsEdit)
            {
                obj.SetAll();
                //MessageBox.Show("Record Successfully Updated.");
                IsEdit = false;
            }
            frmDOs_Load(null, null);
            #endregion
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            #region Delete
            if (DG.RowCount <= 0) return;
            DOs obj = new DOs(int.Parse(txtID.Text.Trim()));
            obj.DeleteWhere(DOsFields.ID, CND.EQUAL);
            frmDOs_Load(null, null);
            #endregion
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region Search
                if (!IsSearch)
                {
                    txtLPONo.Enabled = true;
                    txtLPONo.Text = "";
                    txtJobNo.Enabled = true;
                    txtJobNo.Text = "";
                    txtSupplier.Enabled = true;
                    txtSupplier.Text = "";
                    txtDONo.Enabled = true;
                    txtDONo.Text = "";
                    txtDescription.Enabled = true;
                    txtDescription.Text = "";
                    txtUnit.Enabled = true;
                    txtUnit.Text = "";
                    IsSearch = true;
                    return;
                }
                IsSearch = false;
                DOs obj = new DOs();
                txtLPONo.Enabled = false;
                obj.LPONo = txtLPONo.Text.Trim();
                txtJobNo.Enabled = false;
                obj.JobNo = txtJobNo.Text.Trim();
                txtSupplier.Enabled = false;
                obj.Supplier = txtSupplier.Text.Trim();
                txtDONo.Enabled = false;
                obj.DONo = txtDONo.Text.Trim();
                txtDescription.Enabled = false;
                obj.Description = txtDescription.Text.Trim();
                txtUnit.Enabled = false;
                obj.Unit = txtUnit.Text.Trim();
                DG.DataSource = obj.GetWhereLike(DOsFields.LPONo, DOsFields.JobNo, DOsFields.Supplier, DOsFields.DONo, DOsFields.Description, DOsFields.Unit);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During DOs Searching!\nSystem Exception : " + ex.Message);
            }
        }

        private void txtLPONo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtJobNo.Focus();
        }

        private void txtJobNo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                dtDODate.Focus();
        }

        private void dtDODate_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtDONo.Focus();
        }

        private void txtDONo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtSupplier.Focus();
        }

        private void txtSupplier_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtSupplier.Text.Trim().Length > 0)
                txtDescription.Focus();
            if (e.KeyCode == Keys.Down)
                if (DGSupplier.RowCount > 0)
                    DGSupplier.Focus();
                
        }

        private void txtDescription_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtDescription.Text.Trim().Length > 0)
                txtUnit.Focus();
            if (e.KeyCode == Keys.Down)
                if (DGDescription.RowCount > 0)
                    DGDescription.Focus();
        }

        private void txtUnit_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtUnit.Text.Trim().Length > 0)
                txtQuantity.Focus();
            if (e.KeyCode == Keys.Down)
                if (DGUnit.RowCount > 0)
                    DGUnit.Focus();
        }

        private void txtQuantity_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtPrice.Focus();
        }

        private void txtPrice_KeyUp(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                btnSave_Click(null, null);
                btnNew_Click(null, null);
                txtDescription.Focus();
            }
        }

        private void txtDONo_TextChanged(object sender, EventArgs e)
        {
            string SQL = "SELECT Supplier FROM DOs GROUP BY Supplier HAVING (Supplier LIKE ' %" + txtSupplier.Text.Trim() + "%')";
            DataSet ds = new DataSet();
            ds = DBA.ExecuteQuery(SQL);
            DGSupplier.DataSource = ds.Tables[0];
            if (DGSupplier.ColumnCount > 0)
                DGSupplier.Columns[DOsFields.Supplier.ToString()].Width = 270;
            #region Load Data From Table DOs
            DOs obj = new DOs();
            txtID.Text = (obj.GetMax(DOsFields.ID) + 1).ToString();
            obj.Supplier = txtSupplier.Text;
            obj.DONo = txtDONo.Text;
            txtDescription.Text = obj.Description.Trim();
            txtUnit.Text = obj.Unit.Trim();
            txtQuantity.Text = obj.Quantity.ToString();
            txtPrice.Text = obj.Price.ToString();
            DG.DataSource = obj.GetWhereMulti(DOsFields.DONo,DOsFields.AND__, DOsFields.Supplier);
            if (DG.ColumnCount > 0)
            {
                DG.Columns[DOsFields.ID.ToString()].Visible = false;
                DG.Columns[DOsFields.LPONo.ToString()].Visible = false;
                DG.Columns[DOsFields.DODate.ToString()].Visible = false;
                DG.Columns[DOsFields.Supplier.ToString()].Visible = false;
                DG.Columns[DOsFields.DONo.ToString()].Visible = false;
                DG.Columns[DOsFields.JobNo.ToString()].Visible = false;
                DG.Columns[DOsFields.Description.ToString()].Width = 230;
                DG.Columns[DOsFields.Unit.ToString()].Width = 70;
				DG.Columns[DOsFields.Quantity.ToString()].Width = 90;
				DG.Columns[DOsFields.Price.ToString()].Width = 90;
            }
            if (DG.RowCount > 0 && !IsNew)
                DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            #endregion
        }

        private void txtDescription_Enter(object sender, EventArgs e)
        {
            DGDescription.Visible = true;
        }

        private void txtDescription_Leave(object sender, EventArgs e)
        {
            if (!DGDescription.Focused)
                DGDescription.Visible = false;
        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {
            string SQL = "SELECT Description FROM DOs GROUP BY Description HAVING (Description LIKE ' %" + txtDescription.Text.Trim() + "%')";
            DataSet ds = new DataSet();
            ds = DBA.ExecuteQuery(SQL);
            DGDescription.DataSource = ds.Tables[0];
            if (DGDescription.ColumnCount > 0)
                DGDescription.Columns[DOsFields.Description.ToString()].Width = 430;
        }

        private void DGDescription_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (DGDescription.RowCount > 1 && DGDescription.SelectedRows[0].Index != DGDescription.RowCount - 1)
                    txtDescription.Text = DGDescription[0, DGDescription.SelectedRows[0].Index - 1].Value.ToString().Trim();
                else
                    txtDescription.Text = DGDescription[0, DGDescription.SelectedRows[0].Index].Value.ToString().Trim();
                DGDescription.Visible = false;
                txtUnit.Focus();
            }
            if (e.KeyCode == Keys.Left)
                txtDescription.Focus();
        }

        private void DGDescription_DoubleClick(object sender, EventArgs e)
        {
            if (DGDescription.RowCount > 1)
                txtDescription.Text = DGDescription[0, DGDescription.SelectedRows[0].Index].Value.ToString().Trim();
            txtUnit.Focus();
            DGDescription.Visible = false;
        }

        private void txtUnit_Enter(object sender, EventArgs e)
        {
            DGUnit.Visible = true;
        }

        private void txtUnit_Leave(object sender, EventArgs e)
        {
            if (!DGUnit.Focused)
                DGUnit.Visible = false;
        }

        private void txtUnit_TextChanged(object sender, EventArgs e)
        {
            string SQL = "SELECT Unit FROM DOs GROUP BY Unit HAVING (Unit LIKE ' %" + txtUnit.Text.Trim() + "%')";
            DataSet ds = new DataSet();
            ds = DBA.ExecuteQuery(SQL);
            DGUnit.DataSource = ds.Tables[0];
            if (DGUnit.ColumnCount > 0)
                DGUnit.Columns[DOsFields.Unit.ToString()].Width = 70;
        }

        private void DGUnit_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (DGUnit.RowCount > 1 && DGUnit.SelectedRows[0].Index != DGUnit.RowCount - 1)
                    txtUnit.Text = DGUnit[0, DGUnit.SelectedRows[0].Index - 1].Value.ToString().Trim();
                else
                    txtUnit.Text = DGUnit[0, DGUnit.SelectedRows[0].Index].Value.ToString().Trim();
                DGUnit.Visible = false;
                txtQuantity.Focus();
            }
            if (e.KeyCode == Keys.Left)
                txtUnit.Focus();
        }

        private void txtSupplier_Enter(object sender, EventArgs e)
        {
            DGSupplier.Visible = true;
        }

        private void txtSupplier_Leave(object sender, EventArgs e)
        {
            if (!DGSupplier.Focused)
                DGSupplier.Visible = false;

        }

        private void DGSupplier_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (DGSupplier.RowCount > 1 && DGSupplier.SelectedRows[0].Index != DGSupplier.RowCount - 1)
                    txtSupplier.Text = DGSupplier[0, DGSupplier.SelectedRows[0].Index - 1].Value.ToString().Trim();
                else
                    txtSupplier.Text = DGSupplier[0, DGSupplier.SelectedRows[0].Index].Value.ToString().Trim();
                DGSupplier.Visible = false;
                txtDescription.Focus();
            }
            if (e.KeyCode == Keys.Left)
                txtSupplier.Focus();
        }

		private void DGDOs_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			txtDONo.Text = DGDOs[DOsFields.DONo.ToString(), e.RowIndex].Value.ToString();
			txtSupplier.Text = DGDOs[DOsFields.Supplier.ToString(), e.RowIndex].Value.ToString();
			txtDONo_TextChanged(null, null);
		}
    }
}