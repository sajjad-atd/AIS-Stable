using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
    public partial class frmChequeBook : Form
    {
        public frmChequeBook()
        {
            InitializeComponent();
        }
        public static bool IsOpen = false;
        bool IsNew = false, IsEdit = false, IsSearch = false;
        private void frmChequeBook_Load(object sender, EventArgs e)
        {
            IsOpen = true;
            #region Load Data From Table ChequeBook
            ChequeBook obj = new ChequeBook();
            txtID.Text = (obj.GetMax(ChequeBookFields.ID) + 1).ToString();
            txtBank.Text = obj.Bank.Trim();
            txtBranch.Text = obj.Branch.Trim();
            txtACNo.Text = obj.ACNo.Trim();
            dtDate.Value = obj.Date;
            txtChequeNo.Text = obj.ChequeNo.Trim();
            txtAmount.Text = obj.Amount.ToString();
            txtIssuedBy.Text = obj.IssuedBy.Trim();
            txtPaidTo.Text = obj.PaidTo.Trim();
            txtDescription.Text = obj.Description.Trim();
            if (radAll.Checked)
				DG.DataSource = obj.GetAll();
			else if (radCleared.Checked)
			{
				obj.IsClear = true;			
				DG.DataSource = obj.GetWhere(ChequeBookFields.IsClear, CND.EQUAL);
			}
			else if (radPending.Checked)
			{
				obj.IsClear = false;
				DG.DataSource = obj.GetWhere(ChequeBookFields.IsClear, CND.NOT_EQUAL);
			}
            if (DG.RowCount > 0 && !IsNew)
                DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            for (int i = 0; i < DG.ColumnCount; i++)
                DG.Columns[i].Visible = false;
            if (DG.ColumnCount > 0)
            {
                DG.Columns[ChequeBookFields.ACNo.ToString()].Visible = true;
                DG.Columns[ChequeBookFields.Amount.ToString()].Visible = true;
                DG.Columns[ChequeBookFields.Bank.ToString()].Visible = true;
                DG.Columns[ChequeBookFields.Bank.ToString()].Width = 280;
                DG.Columns[ChequeBookFields.ChequeNo.ToString()].Visible = true;
                DG.Columns[ChequeBookFields.Date.ToString()].Visible = true;
            }
            #endregion
        }
        private void frmChequeBook_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            #region Load Data
            txtID.Text = DG[ChequeBookFields.ID.ToString(), e.RowIndex].Value.ToString();
            txtBank.Text = DG[ChequeBookFields.Bank.ToString(), e.RowIndex].Value.ToString().Trim();
            txtBranch.Text = DG[ChequeBookFields.Branch.ToString(), e.RowIndex].Value.ToString().Trim();
            txtACNo.Text = DG[ChequeBookFields.ACNo.ToString(), e.RowIndex].Value.ToString().Trim();
            dtDate.Value = DateTime.Parse(DG[ChequeBookFields.Date.ToString(), e.RowIndex].Value.ToString());
            txtChequeNo.Text = DG[ChequeBookFields.ChequeNo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtAmount.Text = DG[ChequeBookFields.Amount.ToString(), e.RowIndex].Value.ToString();
            txtIssuedBy.Text = DG[ChequeBookFields.IssuedBy.ToString(), e.RowIndex].Value.ToString().Trim();
            txtPaidTo.Text = DG[ChequeBookFields.PaidTo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtDescription.Text = DG[ChequeBookFields.Description.ToString(), e.RowIndex].Value.ToString().Trim();
            chkClear.Checked = bool.Parse(DG[ChequeBookFields.IsClear.ToString(), e.RowIndex].Value.ToString());
            #endregion
            #region Disable Edit
            chkClear.Enabled = false;
            txtDescription.Enabled = false;
            txtPaidTo.Enabled = false;
            txtID.Enabled = false;
            txtBank.Enabled = false;
            txtBranch.Enabled = false;
            txtACNo.Enabled = false;
            dtDate.Enabled = false;
            txtChequeNo.Enabled = false;
            txtAmount.Enabled = false;
            txtIssuedBy.Enabled = false;
            IsEdit = false;
            IsNew = false;
            IsSearch = false;
            #endregion
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            #region New Record
            txtBank.Enabled = true;
            txtBranch.Enabled = true;
            txtACNo.Enabled = true;
            dtDate.Enabled = true;
            txtChequeNo.Enabled = true;
            txtAmount.Enabled = true;
            txtIssuedBy.Enabled = true;
            txtPaidTo.Enabled = true;
            IsNew = true;
            txtDescription.Enabled = true;
            chkClear.Enabled = true;
            frmChequeBook_Load(null, null);
            #endregion
            txtBank.Focus();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            txtBank.Enabled = true;
            txtBranch.Enabled = true;
            txtACNo.Enabled = true;
            dtDate.Enabled = true;
            txtChequeNo.Enabled = true;
            txtAmount.Enabled = true;
            txtIssuedBy.Enabled = true;
            txtPaidTo.Enabled = true;
            IsEdit = true;
			txtDescription.Enabled = true;
			chkClear.Enabled = true;
            #endregion
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            #region Save New Record For Table ChequeBook
            ChequeBook obj = new ChequeBook();
            if (!DBA.IsNumber(txtID.Text.Trim()))
            {
                MessageBox.Show("ID Field Must Be Numeric!");
                txtID.Text = "0";
                txtID.Focus();
                return;
            }
            obj.ID = int.Parse(txtID.Text.Trim());
            obj.Bank = txtBank.Text.Trim();
            obj.Branch = txtBranch.Text.Trim();
            obj.ACNo = txtACNo.Text.Trim();
            obj.Date = dtDate.Value;
            obj.ChequeNo = txtChequeNo.Text.Trim();
            obj.Amount = float.Parse(txtAmount.Text.Trim());
            obj.IssuedBy = txtIssuedBy.Text.Trim();
            obj.PaidTo = txtPaidTo.Text.Trim();
			obj.Description = txtDescription.Text.Trim();
			obj.IsClear = chkClear.Checked;
            if (IsNew)
            {
                obj.NewChequeBook();
                MessageBox.Show("New Record Successfully Inserted.");
                IsNew = false;
            }
            else if (IsEdit)
            {
                obj.SetAll();
                MessageBox.Show("Record Successfully Updated.");
                IsEdit = false;
            }
            frmChequeBook_Load(null, null);
            #endregion
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            #region Delete
            if (DG.RowCount <= 0) return;
            ChequeBook obj = new ChequeBook(int.Parse(txtID.Text.Trim()));
            obj.DeleteWhere(ChequeBookFields.ID, CND.EQUAL);
            frmChequeBook_Load(null, null);
            #endregion
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region Search
                if (!IsSearch)
                {
                    txtBank.Enabled = true;
                    txtBank.Text = "";
                    txtBranch.Enabled = true;
                    txtBranch.Text = "";
                    txtACNo.Enabled = true;
                    txtACNo.Text = "";
                    txtChequeNo.Enabled = true;
                    txtChequeNo.Text = "";
                    txtIssuedBy.Enabled = true;
                    txtIssuedBy.Text = "";
                    txtPaidTo.Enabled = true;
                    txtPaidTo.Text = "";
                    IsSearch = true;
					txtDescription.Enabled = true;
					txtDescription.Text = "";
                    txtBank.Focus();
                    return;
                }
                IsSearch = false;
                ChequeBook obj = new ChequeBook();
                txtBank.Enabled = false;
                obj.Bank = txtBank.Text.Trim();
                txtBranch.Enabled = false;
                obj.Branch = txtBranch.Text.Trim();
                txtACNo.Enabled = false;
                obj.ACNo = txtACNo.Text.Trim();
                txtChequeNo.Enabled = false;
                obj.ChequeNo = txtChequeNo.Text.Trim();
                txtIssuedBy.Enabled = false;
                obj.IssuedBy = txtIssuedBy.Text.Trim();
                txtPaidTo.Enabled = false;
                obj.PaidTo = txtPaidTo.Text.Trim();
				obj.Description = txtDescription.Text.Trim();
				DG.DataSource = obj.GetWhereLike(ChequeBookFields.Bank, ChequeBookFields.Branch, ChequeBookFields.ACNo, ChequeBookFields.ChequeNo, ChequeBookFields.IssuedBy, ChequeBookFields.Description);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Guest Searching!\nSystem Exception : " + ex.Message);
            }
        }

        private void txtBank_KeyUp(object sender, KeyEventArgs e)
        {
            if (e != null)
            {
                if (e.KeyCode == Keys.Down)
                {
                    DGBank.Focus();
                    return;
                }
                if (e.KeyCode == Keys.Enter)
                {
                    if (DGBank.RowCount > 0)
                        txtBank.Text = DGBank[ChequeBookFields.Bank.ToString(), 0].Value.ToString();
                    txtBranch.Focus();
                }
            }
            FillDGBank();
        }
        private void txtBranch_KeyUp(object sender, KeyEventArgs e)
        {
            if (e != null)
            {
                if (e.KeyCode == Keys.Down)
                {
                    DGBranch.Focus();
                    return;
                }
                if (e.KeyCode == Keys.Enter)
                {
                    if (DGBranch.RowCount > 0)
                        txtBranch.Text = DGBranch[ChequeBookFields.Branch.ToString(), 0].Value.ToString();
                    txtPaidTo.Focus();
                }
            }
            FillDGBranch();
        }
        private void txtIssuedBy_KeyUp(object sender, KeyEventArgs e)
        {
            if (e != null)
            {
                if (e.KeyCode == Keys.Down)
                {
                    DGIssuedBy.Focus();
                    return;
                }
                if (e.KeyCode == Keys.Enter)
                {
                    if (DGIssuedBy.RowCount > 0)
                        txtIssuedBy.Text = DGIssuedBy[ChequeBookFields.IssuedBy.ToString(), 0].Value.ToString();
                    dtDate.Focus();
                }
            }
            FillDGIssuedBy();
        }
        private void txtPaidTo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e != null)
            {
                if (e.KeyCode == Keys.Down)
                {
                    DGPaidTo.Focus();
                    return;
                }
                if (e.KeyCode == Keys.Enter)
                {
                    if (DGPaidTo.RowCount > 0)
                        txtPaidTo.Text = DGPaidTo[ChequeBookFields.PaidTo.ToString(), 0].Value.ToString();
                    txtACNo.Focus();
                }
            }
            FillDGPaidTo();
        }
		private void txtACNo_KeyUp(object sender, KeyEventArgs e)
		{
			if (e != null)
			{
				if (e.KeyCode == Keys.Down)
				{
					DGAccount.Focus();
					return;
				}
				if (e.KeyCode == Keys.Enter)
				{
					if (DGAccount.RowCount > 0)
						txtACNo.Text = DGAccount[ChequeBookFields.ACNo.ToString(), 0].Value.ToString().Trim();
					txtChequeNo.Focus();
				}
			}
			FillDGAccount();
		}
		private void txtChequeNo_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter && txtChequeNo.Text.Length > 0)
			{
				txtIssuedBy.Focus();
			}
		}
        
        private void DGShowHide()
        {
            if (!txtBank.Focused)
                DGBank.Visible = false;
            if (!txtBranch.Focused)
                DGBranch.Visible = false;
            if (!txtIssuedBy.Focused)
                DGIssuedBy.Visible = false;
            if (!txtPaidTo.Focused)
                DGPaidTo.Visible = false;
			if (!txtACNo.Focused)
				DGAccount.Visible = false;
        }

        private void FillDGBank()
        {
            ChequeBook obj_check_book = new ChequeBook();
            obj_check_book.Bank = txtBank.Text.Trim();
            DataSet Ds = new DataSet();
            Ds = DBA.ExecuteQuery("Select Count(" + ChequeBookFields.Bank.ToString() + "), " + ChequeBookFields.Bank.ToString() + " From " + TABLES.ChequeBook.ToString() + " Group By " + ChequeBookFields.Bank.ToString() + " HAVING " + ChequeBookFields.Bank.ToString() + " LIKE ' %" + txtBank.Text + "%'");
            DGBank.DataSource = Ds.Tables[0];
            for (int i = 0; i < DGBank.ColumnCount; i++)
                DGBank.Columns[i].Visible = false;
            DGBank.Columns[ChequeBookFields.Bank.ToString()].Visible = true;
            DGBank.Columns[ChequeBookFields.Bank.ToString()].Width = 240;
        }
        private void FillDGBranch()
        {
            ChequeBook obj_check_book = new ChequeBook();
            obj_check_book.Branch = txtBranch.Text.Trim();
            DataSet Ds = new DataSet();
            Ds = DBA.ExecuteQuery("Select Count(" + ChequeBookFields.Branch.ToString() + "), " + ChequeBookFields.Branch.ToString() + " From " + TABLES.ChequeBook.ToString() + " Group By " + ChequeBookFields.Branch.ToString() + " HAVING " + ChequeBookFields.Branch.ToString() + " LIKE ' %" + txtBranch.Text + "%'");
            DGBranch.DataSource = Ds.Tables[0];
            for (int i = 0; i < DGBranch.ColumnCount; i++)
                DGBranch.Columns[i].Visible = false;
            DGBranch.Columns[ChequeBookFields.Branch.ToString()].Visible = true;
            DGBranch.Columns[ChequeBookFields.Branch.ToString()].Width = 260;
        }
        private void FillDGIssuedBy()
        {
            ChequeBook obj_check_book = new ChequeBook();
            obj_check_book.IssuedBy = txtIssuedBy.Text.Trim();
            DataSet Ds = new DataSet();
            Ds = DBA.ExecuteQuery("Select Count(" + ChequeBookFields.IssuedBy.ToString() + "), " + ChequeBookFields.IssuedBy.ToString() + " From " + TABLES.ChequeBook.ToString() + " Group By " + ChequeBookFields.IssuedBy.ToString() + " HAVING " + ChequeBookFields.IssuedBy.ToString() + " LIKE ' %" + txtIssuedBy.Text + "%'");
            DGIssuedBy.DataSource = Ds.Tables[0];
            for (int i = 0; i < DGIssuedBy.ColumnCount; i++)
                DGIssuedBy.Columns[i].Visible = false;
            DGIssuedBy.Columns[ChequeBookFields.IssuedBy.ToString()].Visible = true;
            DGIssuedBy.Columns[ChequeBookFields.IssuedBy.ToString()].Width = 240;
        }
        private void FillDGPaidTo()
        {
            ChequeBook obj_check_book = new ChequeBook();
            obj_check_book.PaidTo = txtPaidTo.Text.Trim();
            DataSet Ds = new DataSet();
            Ds = DBA.ExecuteQuery("Select Count(" + ChequeBookFields.PaidTo.ToString() + "), " + ChequeBookFields.PaidTo.ToString() + " From " + TABLES.ChequeBook.ToString() + " Group By " + ChequeBookFields.PaidTo.ToString() + " HAVING " + ChequeBookFields.PaidTo.ToString() + " LIKE ' %" + txtPaidTo.Text + "%'");
            DGPaidTo.DataSource = Ds.Tables[0];
            for (int i = 0; i < DGPaidTo.ColumnCount; i++)
                DGPaidTo.Columns[i].Visible = false;
            DGPaidTo.Columns[ChequeBookFields.PaidTo.ToString()].Visible = true;
            DGPaidTo.Columns[ChequeBookFields.PaidTo.ToString()].Width = 240;
        }
		private void FillDGAccount()
		{
			ChequeBook obj_check_book = new ChequeBook();
			obj_check_book.ACNo = txtACNo.Text.Trim();
			DataSet Ds = new DataSet();
			Ds = DBA.ExecuteQuery("Select Count(" + ChequeBookFields.ACNo.ToString() + "), " + ChequeBookFields.ACNo.ToString() + " From " + TABLES.ChequeBook.ToString() + " Group By " + ChequeBookFields.ACNo.ToString() + " HAVING " + ChequeBookFields.ACNo.ToString() + " LIKE ' %" + txtACNo.Text + "%'");
			DGAccount.DataSource = Ds.Tables[0];
			for (int i = 0; i < DGAccount.ColumnCount; i++)
				DGAccount.Columns[i].Visible = false;
			DGAccount.Columns[ChequeBookFields.ACNo.ToString()].Visible = true;
			DGAccount.Columns[ChequeBookFields.ACNo.ToString()].Width = 80;
		}

        private void txtBank_Enter(object sender, EventArgs e)
        {
            DGBank.Visible = true;
            FillDGBank();
            DGShowHide();
        }
        private void txtBranch_Enter(object sender, EventArgs e)
        {
            DGBranch.Visible = true;
            FillDGBranch();
            DGShowHide();
        }
        private void txtIssuedBy_Enter(object sender, EventArgs e)
        {
            DGIssuedBy.Visible = true;
            FillDGIssuedBy();
            DGShowHide();
        }
        private void txtPaidTo_Enter(object sender, EventArgs e)
        {
            DGPaidTo.Visible = true;
            FillDGPaidTo();
            DGShowHide();
        }
        private void txtACNo_Enter(object sender, EventArgs e)
        {
			DGAccount.Visible = true;
			FillDGAccount();
			DGShowHide();
        }
        private void txtChequeNo_Enter(object sender, EventArgs e)
        {
            DGShowHide();
        }
        private void dtDate_Enter(object sender, EventArgs e)
        {
            DGShowHide();
        }
        private void DG_Enter(object sender, EventArgs e)
        {
            DGShowHide();
        }

        private void DGBank_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (DGBank.RowCount > 0)
                {
                    txtBranch.Focus();
                    int index = DGBank.CurrentRow.Index;
                    txtBank.Text = DGBank[ChequeBookFields.Bank.ToString(), index].Value.ToString();
                }
            }
        }
        private void DGBranch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (DGBranch.RowCount > 0)
                {
                    txtPaidTo.Focus();
                    int index = DGBranch.CurrentRow.Index;
                    txtBranch.Text = DGBranch[ChequeBookFields.Branch.ToString(), index].Value.ToString();
                }
            }
        }
        private void DGPaidTo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (DGPaidTo.RowCount > 0)
                {
                    txtACNo.Focus();
                    int index = DGPaidTo.CurrentRow.Index;
                    txtPaidTo.Text = DGPaidTo[ChequeBookFields.PaidTo.ToString(), index].Value.ToString();
                }
            }
        }
        private void DGIssuedBy_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (DGIssuedBy.RowCount > 0)
                {
                    dtDate.Focus();
                    int index = DGIssuedBy.CurrentRow.Index;
                    txtIssuedBy.Text = DGIssuedBy[ChequeBookFields.IssuedBy.ToString(), index].Value.ToString();
                }
            }
        }
		private void DGAccount_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				if (DGAccount.RowCount > 0)
				{
					txtChequeNo.Focus();
					int index = DGAccount.CurrentRow.Index;
					txtACNo.Text = DGAccount[ChequeBookFields.ACNo.ToString(), index].Value.ToString();
				}
			}
		}
		
		private void dtDate_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAmount.Focus();
            }
        }
        private void txtAmount_KeyUp(object sender, KeyEventArgs e)
        {
			if (e.KeyCode == Keys.Enter)
			{
				txtDescription.Focus();
			}
        }
		private void txtDescription_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				chkClear.Focus();
			}
		}
		private void chkClear_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter && txtAmount.Text.Length > 0)
			{
				if (DBA.IsNumber(txtAmount.Text))
					if (int.Parse(txtAmount.Text) > 0)
						btnSave_Click(null, null);
				DGShowHide();
			}
		}

        private void dtDate_ValueChanged(object sender, EventArgs e)
        {
            labPDC.Text = (DateTime.Today.Subtract(dtDate.Value.Date)).ToString().Replace("00:00:00", "");
            labPDC.Text = labPDC.Text.Replace(".", "");
            if (labPDC.Text.Length == 0)
                labPDC.Text = "0";
            if (int.Parse(labPDC.Text) > 0)
                labPDC.Text += " DAYS HAVE BEEN PASSED";
            else
            {
                labPDC.Text = labPDC.Text.Replace("-", "");
                labPDC.Text += " DAYS LEFT";
            }

        }

        private void txtAmount_Enter(object sender, EventArgs e)
        {
            DGShowHide();
        }

		private void radAll_CheckedChanged(object sender, EventArgs e)
		{
			frmChequeBook_Load(null, null);
		}

	}
}