using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
    public partial class frmTransactions : Form
    {
        public frmTransactions()
        {
            InitializeComponent();
            GetVouchers();
            dtCurrentDate.Value = DateTime.Now;
            if (DGVouchers.Rows.Count > 0)
                DGVouchers_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            DGVouchers.ForeColor = Color.Red;
            DGVouchers.GridColor = Color.LightBlue;
            VoucherType obj = new VoucherType();
            cmbType.DataSource = obj.GetAll();
            cmbType.DisplayMember = VoucherTypeFields.Name.ToString();
            cmbType.ValueMember = VoucherTypeFields.ID.ToString();
            btnNewVoucher_Click(null, null);
        }

        public static bool IsOpen = false, IsAdmin = false;

        bool IsNew = false, IsEdit = false, IsSearch = false, IsNewV = false, IsEditV = false;

        int VoucherID = 0;
        
        private void frmTransactions_Load(object sender, EventArgs e)
        {
            txtUserName.Text = frmLogin.UserID;
            IsOpen = true;
            #region Load Data From Table Transactions
            Transactions obj = new Transactions();
            txtID.Text = (obj.GetMax(TransactionsFields.ID) + 1).ToString();
            txtDebit.Text = obj.Debit.ToString();
            txtCredit.Text = obj.Credit.ToString();
            obj.VoucherID = VoucherID;
            DG.DataSource = obj.GetWhere(TransactionsFields.VoucherID, CND.EQUAL);
            
            if (DG.ColumnCount > 0)
            {
                DG.Columns[TransactionsFields.ID.ToString()].Visible = false;
                DG.Columns[TransactionsFields.CurrentDate.ToString()].Visible = false;
                DG.Columns[TransactionsFields.VoucherNo.ToString()].Visible = false;
                DG.Columns[TransactionsFields.VoucherID.ToString()].Visible = false;
                DG.Columns[TransactionsFields.AccNo.ToString()].HeaderText = "";
                DG.Columns[TransactionsFields.AccNo.ToString()].Width = 30;
                DG.Columns[TransactionsFields.HAcc.ToString()].HeaderText = "";
                DG.Columns[TransactionsFields.HAcc.ToString()].Width = 30;
                DG.Columns[TransactionsFields.SAcc.ToString()].HeaderText = "";
                DG.Columns[TransactionsFields.SAcc.ToString()].Width = 30;
                DG.Columns[TransactionsFields.Description.ToString()].Width = 200;
            }
            if (DG.RowCount > 0 && !IsNew)
            {
                DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
                DataSet Ds;
                Ds = DBA.ExecuteQuery("Select Sum(" + TransactionsFields.Debit.ToString() + ") From " + TABLES.Transactions.ToString() + " Where " + TransactionsFields.VoucherID + " = " + VoucherID);
                if (Ds.Tables[0].Rows.Count > 0)
                    txtTDebit.Text = Ds.Tables[0].Rows[0][0].ToString();
                Ds = DBA.ExecuteQuery("Select Sum(" + TransactionsFields.Credit.ToString() + ") From " + TABLES.Transactions.ToString() + " Where " + TransactionsFields.VoucherID+ " = " + VoucherID);
                if (Ds.Tables[0].Rows.Count > 0)
                    txtTCredit.Text = Ds.Tables[0].Rows[0][0].ToString();
            }
            #endregion
        }
        
        private void GetVouchers()
        {
            Vouchers obj = new Vouchers();
            obj.CurrentDate = dtCurrentDate.Value;
            DGVouchers.DataSource = obj.GetWhere(VouchersFields.CurrentDate, CND.EQUAL);
            if (DGVouchers.ColumnCount > 0)
            {
                DGVouchers.Columns[VouchersFields.CurrentDate.ToString()].Visible = false;
                DGVouchers.Columns[VouchersFields.EnterBy.ToString()].Visible = false;
                DGVouchers.Columns[VouchersFields.ID.ToString()].Visible = false;
                DGVouchers.Columns[VouchersFields.IsPosted.ToString()].Visible = false;
                DGVouchers.Columns[VouchersFields.PostBy.ToString()].Visible = false;
                DGVouchers.Columns[VouchersFields.Description.ToString()].Visible = false;
                DGVouchers.Columns[VouchersFields.TypeID.ToString()].Visible = false;
                DGVouchers.Columns[VouchersFields.VoucherNo.ToString()].HeaderText = "Vouchers";
                DGVouchers.Columns[VouchersFields.VoucherNo.ToString()].Width = 150;
            }
        }
        
        private void frmTransactions_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        
        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            txtID.Text = DG[TransactionsFields.ID.ToString(), e.RowIndex].Value.ToString();
            HAcc obj = new HAcc();
            SAcc obj1 = new SAcc();
            TAcc obj2 = new TAcc();
            obj2.AccNo = DG[TransactionsFields.AccNo.ToString(), e.RowIndex].Value.ToString().Trim();
            obj1.AccNo = DG[TransactionsFields.SAcc.ToString(), e.RowIndex].Value.ToString().Trim();
            obj.AccNo = DG[TransactionsFields.HAcc.ToString(), e.RowIndex].Value.ToString().Trim();
            DataTable dt = new DataTable();
            dt = obj.GetWhere(HAccFields.AccNo, CND.EQUAL);
            if (dt.Rows.Count > 0)
                txtHName.Text = dt.Rows[0][HAccFields.AccName.ToString()].ToString();
            obj1.HAccNo = obj.AccNo;
            dt = obj1.GetWhereMulti(SAccFields.HAccNo, SAccFields.AND__, SAccFields.AccNo);
            if (dt.Rows.Count > 0)
                txtSName.Text = dt.Rows[0][HAccFields.AccName.ToString()].ToString();
            dt = obj2.GetWhere(TAccFields.AccNo, CND.EQUAL);
            txtSAcc.Text = DG[TransactionsFields.SAcc.ToString(), e.RowIndex].Value.ToString().Trim();
            txtAccNo.Text = DG[TransactionsFields.AccNo.ToString(), e.RowIndex].Value.ToString().Trim();
            txtHAcc.Text = DG[TransactionsFields.HAcc.ToString(), e.RowIndex].Value.ToString().Trim();
            //txtDescription.Text = DG[TransactionsFields.Description.ToString(), e.RowIndex].Value.ToString().Trim();
            txtDebit.Text = DG[TransactionsFields.Debit.ToString(), e.RowIndex].Value.ToString();
            txtCredit.Text = DG[TransactionsFields.Credit.ToString(), e.RowIndex].Value.ToString();
            //dtCurrentDate.Value = DateTime.Parse(DG[TransactionsFields.CurrentDate.ToString(), e.RowIndex].Value.ToString());
            txtAccNo_KeyUp(null, new KeyEventArgs(Keys.Enter));
            IsEdit = true;
            IsNew = false;
        }
        
        private void btnNew_Click(object sender, EventArgs e)
        {
            #region New Record
            txtHAcc.Enabled = true;
            txtSAcc.Enabled = true;
            txtAccNo.Enabled = true;
            txtDebit.Enabled = true;
            txtDescription.Enabled = true;
            dtCurrentDate.Enabled = true;
            IsNew = true;
            txtAccName.Focus();
            frmTransactions_Load(null, null);
            DataSet Ds;
            Ds = DBA.ExecuteQuery("Select Sum(" + TransactionsFields.Debit.ToString() + ") From " + TABLES.Transactions.ToString() + " Where " + TransactionsFields.VoucherID + " = " + VoucherID);
            if (Ds.Tables[0].Rows.Count > 0)
                txtTDebit.Text = Ds.Tables[0].Rows[0][0].ToString();
            Ds = DBA.ExecuteQuery("Select Sum(" + TransactionsFields.Credit.ToString() + ") From " + TABLES.Transactions.ToString() + " Where " + TransactionsFields.VoucherID + " = " + VoucherID);
            if (Ds.Tables[0].Rows.Count > 0)
                txtTCredit.Text = Ds.Tables[0].Rows[0][0].ToString();
            #endregion
            txtHAcc.Text = txtSAcc.Text = txtAccNo.Text = "";
        }
        
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            txtHAcc.Enabled = true;
            txtSAcc.Enabled = true;
            txtAccNo.Enabled = true;
            txtDebit.Enabled = true;
            txtDescription.Enabled = true;
            dtCurrentDate.Enabled = true;
            IsEdit = true;
            #endregion
        }
        
        private void btnSave_Click(object sender, EventArgs e)
        {
            #region Save New Record For Table Transactions
            Transactions obj = new Transactions();
            if (!DBA.IsNumber(txtID.Text.Trim()))
            {
                MessageBox.Show("ID Field Must Be Numeric!");
                txtID.Text = "0";
                txtID.Focus();
                return;
            }
            if (!DBA.IsDecimal(txtDebit.Text.Trim()))
            {
                MessageBox.Show("Debit Must Be Numeric!");
                txtDebit.Text = "0.0";
                txtDebit.Focus();
                return;
            }
            if (!DBA.IsDecimal(txtCredit.Text.Trim()))
            {
                MessageBox.Show("Credit Must Be Numeric!");
                txtCredit.Text = "0.0";
                txtCredit.Focus();
                return;
            }
            obj.ID = int.Parse(txtID.Text.Trim());
            obj.HAcc = txtHAcc.Text.Trim();
            obj.SAcc = txtSAcc.Text.Trim();
            obj.AccNo = txtAccNo.Text.Trim();
            obj.Debit = float.Parse(txtDebit.Text.Trim());
            obj.Credit = float.Parse(txtCredit.Text.Trim());
            obj.Description = txtAccName.Text.Trim();
            obj.VoucherNo = int.Parse(txtVoucherNo.Text.Trim());
            obj.CurrentDate = dtCurrentDate.Value;
            obj.VoucherID = VoucherID;
            if (IsNew)
            {
                obj.ID = obj.GetMax(TransactionsFields.ID) + 1;
                obj.NewTransactions();
                IsNew = false;
            }
            else if (IsEdit)
            {
                obj.SetAll();
                IsEdit = false;
            }
            frmTransactions_Load(null, null);
            btnNew_Click(null, null);
            #endregion
        }
        
        private void btnDelete_Click(object sender, EventArgs e)
        {
            #region Delete
            if (DG.RowCount <= 0) return;
            Transactions obj = new Transactions(int.Parse(txtID.Text.Trim()));
            obj.DeleteWhere(TransactionsFields.ID, CND.EQUAL);
            btnNew_Click(null,null);
            #endregion
        }
        
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region Search
                if (!IsSearch)
                {
                    txtHAcc.Enabled = true;
                    txtHAcc.Text = "";
                    txtSAcc.Enabled = true;
                    txtSAcc.Text = "";
                    txtAccNo.Enabled = true;
                    txtAccNo.Text = "";
                    txtDescription.Enabled = true;
                    txtDescription.Text = "";
                    IsSearch = true;
                    return;
                }
                IsSearch = false;
                Transactions obj = new Transactions();
                obj.HAcc = txtHAcc.Text.Trim();
                obj.SAcc = txtSAcc.Text.Trim();
                obj.AccNo = txtAccNo.Text.Trim();
                obj.Description = txtDescription.Text.Trim();
                DG.DataSource = obj.GetWhereLike(TransactionsFields.HAcc, TransactionsFields.SAcc, TransactionsFields.AccNo, TransactionsFields.Description);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Guest Searching!\nSystem Exception : " + ex.Message);
            }
        }

        private void txtHAcc_KeyUp(object sender, KeyEventArgs e)
        {
            DGAccount.Visible = false;
            if (txtHAcc.Text.Trim().Length == frmMain.AccountMask.Length)
            {
                DataTable dt = new DataTable();
                HAcc obj = new HAcc();
                obj.AccNo = txtHAcc.Text.Trim();
                dt = obj.GetWhere(HAccFields.AccNo, CND.EQUAL);
                if (dt.Rows.Count < 1)
                {
                    txtHAcc.Text = "";
                    txtHAcc.Focus();
                    MessageBox.Show("Header Account Not Exist!");
                    return;
                }
                txtSAcc.Text = "";
                txtSAcc.Focus();
            }
        }
        
        private void txtSAcc_KeyUp(object sender, KeyEventArgs e)
        {
            DGAccount.Visible = false;
            if (txtSAcc.Text.Trim().Length == frmMain.AccountMask.Length)
            {
                DataTable dt = new DataTable();
                SAcc obj = new SAcc();
                obj.AccNo = txtSAcc.Text.Trim();
                obj.HAccNo = txtHAcc.Text.Trim();
                dt = obj.GetWhereMulti(SAccFields.AccNo, SAccFields.AND__, SAccFields.HAccNo);
                if (dt.Rows.Count < 1)
                {
                    txtSAcc.Text = "";
                    txtSAcc.Focus();
                    MessageBox.Show("Sub Account Not Exist!");
                    return;
                }
                txtAccNo.Focus();
                txtAccNo.Text = "";
            }
        }
        
        private void txtAccNo_KeyUp(object sender, KeyEventArgs e)
        {
            DGAccount.Visible = false;
            if (txtAccNo.Text.Trim().Length == frmMain.AccountMask.Length)
            {
                if (txtHAcc.Text.Trim().Length < frmMain.AccountMask.Length)
                {
                    txtHAcc.Focus();
                    return;
                }
                else if (txtSAcc.Text.Trim().Length < frmMain.AccountMask.Length)
                {
                    txtSAcc.Focus();
                    return;
                }
                TAcc obj = new TAcc();
                obj.HAccNo = txtHAcc.Text.Trim();
                obj.SAccNo = txtSAcc.Text.Trim();
                obj.AccNo = txtAccNo.Text.Trim();
                DataTable dt = new DataTable();
                dt = obj.GetWhereMulti(TAccFields.AccNo, TAccFields.AND__, TAccFields.HAccNo, TAccFields.AND__, TAccFields.SAccNo);
                if (dt.Rows.Count > 0)
                    txtAccName.Text = dt.Rows[0][TAccFields.AccName.ToString()].ToString();
                else
                {
                    txtAccNo.Text = "";
                    txtAccNo.Focus();
                    MessageBox.Show("Transaction Not Exist!");
                    return;
                }
                txtDebit.Focus();
            }
        }
        
        private void txtDebit_KeyUp(object sender, KeyEventArgs e)
        {
            DGAccount.Visible = false;
            if (e.KeyCode == Keys.Enter)
            {
                if (float.Parse(txtDebit.Text) > 0)
                    txtCredit.Text = "0.0";
                txtCredit.Focus();
            }
        }
        
        private void txtCredit_KeyUp(object sender, KeyEventArgs e)
        {
            DGAccount.Visible = false;
            if (e.KeyCode == Keys.Enter)
            {
                if (txtAccNo.Text.Trim().Length < frmMain.AccountMask.Length || txtHAcc.Text.Trim().Length < frmMain.AccountMask.Length || txtSAcc.Text.Trim().Length < frmMain.AccountMask.Length)
                {
                    txtAccName.Focus();
                    txtAccName.Text = "";
                    return;
                }
                else if (float.Parse(txtDebit.Text) < 1 && float.Parse(txtCredit.Text.Trim()) < 1)
                {
                    txtDebit.Focus();
                    return;
                }
                else if (float.Parse(txtDebit.Text) > 0 && float.Parse(txtCredit.Text) > 0)
                    txtDebit.Text = "0.0";
                btnSave_Click(null, null);
            }
        }
        
        private void txtDescription_KeyUp(object sender, KeyEventArgs e)
        {
            DGAccount.Visible = false;
            if (e.KeyCode == Keys.Enter)
                txtAccName.Focus();
        }
        
        private void txtHAcc_MouseClick(object sender, MouseEventArgs e)
        {
            DGAccount.Visible = false;
            txtHAcc.Text = "";
        }
        
        private void txtSAcc_MouseClick(object sender, MouseEventArgs e)
        {
            DGAccount.Visible = false;
            txtSAcc.Text = "";
        }
        
        private void txtAccNo_MouseClick(object sender, MouseEventArgs e)
        {
            DGAccount.Visible = false;
            txtAccNo.Text = "";
        }
        
        private void btnNewVoucher_Click(object sender, EventArgs e)
        {
            //DBA.ExecuteNonQuery("delete from transactions");
            try
            {
                toolStripButton6.Enabled = true;
                Vouchers obj = new Vouchers();
                obj = new Vouchers(obj.GetMax(VouchersFields.ID));
                txtVoucherNo.Text = (obj.GetMaxVoucherID(int.Parse(cmbType.SelectedValue.ToString()), dtCurrentDate.Value) + 1).ToString();
                Transactions obj1 = new Transactions();
                obj1.VoucherID = obj.GetMax(VouchersFields.ID) + 1;
                obj1.DeleteWhere(TransactionsFields.VoucherID, CND.EQUAL);
                VoucherID = obj1.VoucherID;
                IsNewV = true;
                GetVouchers();
                btnNew_Click(null, null);
                txtDescription.Text = "";
                txtDescription.Focus();
                DGAccount.Visible = false;
            }
            catch (Exception ex)
            {
                if (ex.Message == "ID = 0 Not Found!")
                    txtVoucherNo.Text = "1";
            }
        }
        
        private void btnSaveVoucher_Click(object sender, EventArgs e)
        {
            FanincialYears obj11 = new FanincialYears();
            obj11.Active = true;
            DataTable dataTable = new DataTable();
            dataTable = obj11.GetWhere(FanincialYearsFields.Active, CND.EQUAL);
            if (dataTable.Rows.Count > 0)
                obj11 = new FanincialYears(int.Parse(dataTable.Rows[0][FanincialYearsFields.ID.ToString()].ToString()));
            if (dtCurrentDate.Value < obj11.StartYear)
            {
                MessageBox.Show("Out Of Fanincial Year!");
                return;
            }
            else if (dtCurrentDate.Value > obj11.EndYear)
            {
                MessageBox.Show("Out Of Fanincial Year!");
                return;
            }
            if (!toolStripButton6.Enabled)
                return;
            if (float.Parse(txtTCredit.Text) != float.Parse(txtTDebit.Text))
            {
                MessageBox.Show("Total Credit Not Equal To Total Debit!");
                return;
            }
            Vouchers obj = new Vouchers();
            obj.ID = VoucherID;
            obj.Description = txtDescription.Text.Trim();
            obj.CurrentDate = dtCurrentDate.Value;
            obj.VoucherNo = int.Parse(txtVoucherNo.Text.Trim());
            obj.EnterBy = txtUserName.Text.Trim();
            obj.TypeID = int.Parse(cmbType.SelectedValue.ToString());
            if (IsNewV)
            {
                obj.ID = obj.GetMax(VouchersFields.ID) + 1;
                obj.NewVouchers();
                VoucherTransactions obj1 = new VoucherTransactions();
                for (int i = 0; i < DG.Rows.Count; i++)
                {
                    obj1.ID = obj1.GetMax(VoucherTransactionsFields.ID) + 1;
                    obj1.VoucherID = obj.ID;
                    obj1.AccNo = DG[TransactionsFields.AccNo.ToString(), i].Value.ToString().Trim();
                    obj1.Credit = float.Parse(DG[TransactionsFields.Credit.ToString(), i].Value.ToString());
                    obj1.CurrentDate = dtCurrentDate.Value;
                    obj1.Debit = float.Parse(DG[TransactionsFields.Debit.ToString(), i].Value.ToString());
                    obj1.Description= DG[TransactionsFields.Description.ToString(), i].Value.ToString().Trim();
                    obj1.HAcc= DG[TransactionsFields.HAcc.ToString(), i].Value.ToString().Trim();
                    obj1.SAcc= DG[TransactionsFields.SAcc.ToString(), i].Value.ToString().Trim();
                    obj1.VoucherNo = int.Parse(DG[TransactionsFields.VoucherNo.ToString(), i].Value.ToString());
                    obj1.NewVoucherTransactions();
                }
                Transactions obj2 = new Transactions();
                obj2.VoucherID = VoucherID;
                obj2.DeleteWhere(TransactionsFields.VoucherID, CND.EQUAL);
                //MessageBox.Show("Voucher Save Successfully.");
            }
            else if (IsEditV)
            {
                VoucherTransactions obj1 = new VoucherTransactions();
                obj1.VoucherID = obj.ID;
                obj1.VoucherNo = int.Parse(txtVoucherNo.Text);
                obj1.DeleteWhere(VoucherTransactionsFields.VoucherID, CND.EQUAL);
                for (int i = 0; i < DG.Rows.Count; i++)
                {
                    obj1.ID = obj1.GetMax(VoucherTransactionsFields.ID) + 1;
                    obj1.AccNo = DG[TransactionsFields.AccNo.ToString(), i].Value.ToString().Trim();
                    obj1.Credit = int.Parse(DG[TransactionsFields.Credit.ToString(), i].Value.ToString());
                    obj1.CurrentDate = dtCurrentDate.Value;
                    obj1.Debit = int.Parse(DG[TransactionsFields.Debit.ToString(), i].Value.ToString());
                    obj1.Description = DG[TransactionsFields.Description.ToString(), i].Value.ToString().Trim();
                    obj1.HAcc = DG[TransactionsFields.HAcc.ToString(), i].Value.ToString().Trim();
                    obj1.SAcc = DG[TransactionsFields.SAcc.ToString(), i].Value.ToString().Trim();
                    obj1.VoucherNo = int.Parse(DG[TransactionsFields.VoucherNo.ToString(), i].Value.ToString());
                    obj1.NewVoucherTransactions();
                }
                obj.SetAll();
                //MessageBox.Show("Voucher Updated Successfully.");
            }
            btnNewVoucher_Click(null, null);
        }
        
        private void DGVouchers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DGAccount.Visible = false;
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            txtVoucherNo.Text = DGVouchers[VouchersFields.VoucherNo.ToString(), e.RowIndex].Value.ToString();
            cmbType.SelectedValue = int.Parse(DGVouchers[VouchersFields.TypeID.ToString(), e.RowIndex].Value.ToString());
            VoucherID = int.Parse(DGVouchers[VouchersFields.ID.ToString(), e.RowIndex].Value.ToString());
            txtPostBy.Text = DGVouchers[VouchersFields.EnterBy.ToString(), e.RowIndex].Value.ToString().Trim();
            txtDescription.Text = DGVouchers[VouchersFields.Description.ToString(), e.RowIndex].Value.ToString().Trim();
            VoucherTransactions obj = new VoucherTransactions();
            obj.VoucherID = VoucherID;
            DataTable dt = new DataTable();
            dt = obj.GetWhere(VoucherTransactionsFields.VoucherID, CND.EQUAL);
            Transactions obj1 = new Transactions();
            obj1.VoucherID = VoucherID;
            obj1.DeleteWhere(TransactionsFields.VoucherID, CND.EQUAL);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                obj1.ID = obj1.GetMax(TransactionsFields.ID) + 1;
                obj1.VoucherID = int.Parse(dt.Rows[i][VoucherTransactionsFields.VoucherID.ToString()].ToString());
                obj1.AccNo = dt.Rows[i][VoucherTransactionsFields.AccNo.ToString()].ToString().Trim();
                obj1.Credit = float.Parse(dt.Rows[i][VoucherTransactionsFields.Credit.ToString()].ToString());
                obj1.CurrentDate = DateTime.Parse(dt.Rows[i][VoucherTransactionsFields.CurrentDate.ToString()].ToString());
                obj1.Debit = float.Parse(dt.Rows[i][VoucherTransactionsFields.Debit.ToString()].ToString());
                obj1.Description = dt.Rows[i][VoucherTransactionsFields.Description.ToString()].ToString().Trim();
                obj1.HAcc = dt.Rows[i][VoucherTransactionsFields.HAcc.ToString()].ToString().Trim();
                obj1.SAcc = dt.Rows[i][VoucherTransactionsFields.SAcc.ToString()].ToString().Trim();
                obj1.VoucherNo = int.Parse(dt.Rows[i][VoucherTransactionsFields.VoucherNo.ToString()].ToString());
                obj1.NewTransactions();
            }
            DataSet Ds = new DataSet();
            Ds = DBA.ExecuteQuery("Select Sum(" + TransactionsFields.Debit.ToString() + ") From " + TABLES.Transactions.ToString() + " Where " + TransactionsFields.VoucherID + " = " + VoucherID);
            if (Ds.Tables[0].Rows.Count > 0)
                txtTDebit.Text = Ds.Tables[0].Rows[0][0].ToString();
            Ds = DBA.ExecuteQuery("Select Sum(" + TransactionsFields.Credit.ToString() + ") From " + TABLES.Transactions.ToString() + " Where " + TransactionsFields.VoucherID + " = " + VoucherID);
            if (Ds.Tables[0].Rows.Count > 0)
                txtTCredit.Text = Ds.Tables[0].Rows[0][0].ToString();
            frmTransactions_Load(null, null);
            IsEditV = true;
            IsNewV = false;
            toolStripButton6.Enabled = true;
        }
        
        private void btnDeleteVoucher_Click(object sender, EventArgs e)
        {
            if (DGVouchers.RowCount <= 0) return;
            if (DG.RowCount <= 0) return;
            if (MessageBox.Show("Are You Sure You Want To Delete Selected Voucher!","Voucher Deletion Conformation . . .", MessageBoxButtons.YesNo) == DialogResult.No) return;
            Vouchers obj = new Vouchers(VoucherID);
            obj.DeleteWhere(VouchersFields.ID, CND.EQUAL);
            VoucherTransactions obj1 = new VoucherTransactions();
            obj1.VoucherID = VoucherID;
            obj1.DeleteWhere(VoucherTransactionsFields.VoucherID, CND.EQUAL);
            GetVouchers();
            MessageBox.Show("Voucher Deleted Successfully!");
        }
        
        private void dtCurrentDate_ValueChanged(object sender, EventArgs e)
        {
            DGAccount.Visible = false;
            GetVouchers();
            cmbType_SelectedValueChanged(null, null);
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            DGAccount.Visible = false;
            toolStripButton2.Checked = !toolStripButton2.Checked;
            DGVouchers.Enabled = toolStripButton2.Checked;
            if (toolStripButton2.Checked)
            {
                toolStripButton2.ToolTipText = "Click To Disable \"Edit Vouchers\"";
                DGVouchers.ForeColor = Color.Black;
                DGVouchers.GridColor = Color.LightGray;
            }
            else
            {
                toolStripButton2.ToolTipText = "Click To Enable \"Edit Vouchers\"";
                DGVouchers.ForeColor = Color.Red;
                DGVouchers.GridColor = Color.LightBlue;
            }
        }

        private void txtAccName_Enter(object sender, EventArgs e)
        {
            txtAccName.Text = "";
            txtAccNo.Text = "";
            txtHAcc.Text = "";
            txtSAcc.Text = "";
            DGAccount.Visible = true;
            txtAccName_KeyUp(null, new KeyEventArgs(Keys.Space));
        }
        
        private void txtAccName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DGAccount.Visible = false;
                txtDebit.Focus();
                if (DGAccount.Rows.Count > 0) 
                txtAccName.Text = DGAccount.Rows[0].Cells[TAccFields.AccName.ToString()].Value.ToString().Trim();
                txtAccNo.Text = DGAccount.Rows[0].Cells[TAccFields.AccNo.ToString()].Value.ToString().Trim();
                txtSAcc.Text = DGAccount.Rows[0].Cells[TAccFields.SAccNo.ToString()].Value.ToString().Trim();
                txtHAcc.Text = DGAccount.Rows[0].Cells[TAccFields.HAccNo.ToString()].Value.ToString().Trim();
                
            }
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
            {
                DGAccount.Focus();
                DGAccount.Visible = true;
                return;
            }
            TAcc obj = new TAcc();
            obj.AccName = txtAccName.Text.Trim();
            DGAccount.DataSource = obj.GetWhereLike(TAccFields.AccName);
            if (DG.Columns.Count > 0)
            {
                DGAccount.Columns[TAccFields.ID.ToString()].Visible = false;
                DGAccount.Columns[TAccFields.Line.ToString()].Visible = false;
                DGAccount.Columns[TAccFields.OpeingDate.ToString()].Visible = false;
                DGAccount.Columns[TAccFields.OpeningBalance.ToString()].Visible = false;
                DGAccount.Columns[TAccFields.AccNo.ToString()].Visible = false;
                DGAccount.Columns[TAccFields.HAccNo.ToString()].Visible = false;
                DGAccount.Columns[TAccFields.SAccNo.ToString()].Visible = false;
                DGAccount.Columns[TAccFields.AccName.ToString()].HeaderText = "Account Name";
                DGAccount.Columns[TAccFields.AccName.ToString()].Width = 220;
            }
        }

        private void DGAccount_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
            {
                txtAccName.Focus();
                return;
            }
            if (e.KeyCode == Keys.Enter)
            {
                txtDebit.Focus();
                DGAccount.Visible = false;
            }
            else if (DGAccount.SelectedRows.Count > 0)
            {
                txtAccName.Text = DGAccount.SelectedRows[0].Cells[TAccFields.AccName.ToString()].Value.ToString().Trim();
                txtAccNo.Text = DGAccount.SelectedRows[0].Cells[TAccFields.AccNo.ToString()].Value.ToString().Trim();
                txtSAcc.Text = DGAccount.SelectedRows[0].Cells[TAccFields.SAccNo.ToString()].Value.ToString().Trim();
                txtHAcc.Text = DGAccount.SelectedRows[0].Cells[TAccFields.HAccNo.ToString()].Value.ToString().Trim();
                DataTable dt = new DataTable();
                HAcc obj1 = new HAcc();
                obj1.AccNo = txtHAcc.Text;
                dt = obj1.GetWhere(HAccFields.AccNo, CND.EQUAL);
                if (dt.Rows.Count > 0)
                    txtHName.Text = dt.Rows[0][HAccFields.AccName.ToString()].ToString();
                SAcc obj2 = new SAcc();
                obj2.AccNo = txtSAcc.Text;
                obj2.HAccNo = obj1.AccNo;
                dt = obj2.GetWhereMulti(SAccFields.HAccNo, SAccFields.AND__, SAccFields.AccNo);
                if (dt.Rows.Count > 0)
                    txtSName.Text = dt.Rows[0][SAccFields.AccName.ToString()].ToString();
            }
        }

        private void cmbType_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) 
                dtCurrentDate.Focus();
        }

        private void dtCurrentDate_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtDescription.Focus();
        }

        private void DGAccount_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DGAccount_KeyUp(null, new KeyEventArgs(Keys.Down));
        }

        private void DGAccount_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DGAccount_KeyUp(null, new KeyEventArgs(Keys.Enter));
        }

        private void autoInsertCashAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnNew_Click(null, null);
            txtHAcc.Text = "500";
            txtSAcc.Text = "001";
            txtAccNo.Text = "001";
            txtAccNo_KeyUp(null, new KeyEventArgs(Keys.Enter));
        }

        private void cmbType_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (IsEditV)
                toolStripButton6.Enabled = false;
        }

    }
}