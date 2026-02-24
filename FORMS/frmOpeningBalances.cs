using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
    public partial class frmOpeningBalances : Form
    {
        public frmOpeningBalances()
        {
            IsLoaded = false;
            InitializeComponent();
            HAcc obj = new HAcc();
            cmbHeader.DataSource = obj.GetAll();
            cmbHeader.DisplayMember = HAccFields.AccName.ToString();
            cmbHeader.ValueMember = HAccFields.AccNo.ToString();
            FanincialYears obj1 = new FanincialYears();
            cmbFanincialYearID.DataSource = obj1.GetAll();
            cmbFanincialYearID.DisplayMember = FanincialYearsFields.StartYear.ToString();
            cmbFanincialYearID.ValueMember = FanincialYearsFields.ID.ToString();
            IsLoaded = true;
            cmbFanincialYearID_SelectedValueChanged(null, null);
            cmbHeader_SelectedValueChanged(null, null);
        }
        public static bool IsOpen = false;
        bool IsNew = false, IsEdit = false, IsSearch = false, IsLoaded = false;
        private void frmOpeningBalances_Load(object sender, EventArgs e)
        {
            IsOpen = true;
            IsLoaded = false;
            #region Load Data From Table OpeningBalances
            OpeningBalances obj = new OpeningBalances();
            txtID.Text = (obj.GetMax(OpeningBalancesFields.ID) + 1).ToString();
            txtBalance.Text = obj.Balance.ToString();
            obj.FanincialYearID = int.Parse(cmbFanincialYearID.SelectedValue.ToString());
            DG.DataSource = obj.GetWhere(OpeningBalancesFields.FanincialYearID, CND.EQUAL);
            if (DG.ColumnCount > 0)
            {
                DG.Columns[OpeningBalancesFields.ID.ToString()].Visible = false;
                DG.Columns[OpeningBalancesFields.FanincialYearID.ToString()].Visible = false;
                DG.Columns[OpeningBalancesFields.AccNo.ToString()].HeaderText = "";
                DG.Columns[OpeningBalancesFields.SAccNo.ToString()].HeaderText = "";
                DG.Columns[OpeningBalancesFields.HAccNo.ToString()].HeaderText = "";
                DG.Columns[OpeningBalancesFields.AccNo.ToString()].Width = 40;
                DG.Columns[OpeningBalancesFields.SAccNo.ToString()].Width = 40;
                DG.Columns[OpeningBalancesFields.HAccNo.ToString()].Width = 40;
                DG.Columns[OpeningBalancesFields.Balance.ToString()].Width = 250;
            }
            IsLoaded = true;
            if (DG.RowCount > 0 && !IsNew)
                DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            #endregion
        }
        private void frmOpeningBalances_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            #region Load Data
            if (!IsLoaded) return;
            txtID.Text = DG[OpeningBalancesFields.ID.ToString(), e.RowIndex].Value.ToString();
            cmbHeader.SelectedValue = DG[OpeningBalancesFields.HAccNo.ToString(), e.RowIndex].Value.ToString();
            IsLoaded = true;
            cmbHeader_SelectedValueChanged(null, null);
            IsLoaded = false;
            cmbSub.SelectedValue = DG[OpeningBalancesFields.SAccNo.ToString(), e.RowIndex].Value.ToString();
            IsLoaded = true;
            cmbSub_SelectedValueChanged(null, null);
            IsLoaded = false;
            cmbTAcc.SelectedValue = DG[OpeningBalancesFields.AccNo.ToString(), e.RowIndex].Value.ToString();
            IsLoaded = true;
            txtBalance.Text = DG[OpeningBalancesFields.Balance.ToString(), e.RowIndex].Value.ToString();
            #endregion
            #region Disable Edit
            txtID.Enabled = false;
            cmbTAcc.Enabled = false;
            cmbHeader.Enabled = false;
            cmbSub.Enabled = false;
            txtBalance.Enabled = false;
            IsEdit = false;
            IsNew = false;
            IsSearch = false;
            #endregion
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            #region New Record
            cmbFanincialYearID.Enabled = true;
            cmbTAcc.Enabled = true;
            cmbHeader.Enabled = true;
            cmbSub.Enabled = true;
            txtBalance.Enabled = true;
            IsNew = true;
            frmOpeningBalances_Load(null, null);
            #endregion
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            txtBalance.Enabled = true;
            IsEdit = true;
            #endregion
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            #region Save New Record For Table OpeningBalances
            OpeningBalances obj = new OpeningBalances();
            if (!DBA.IsNumber(txtID.Text.Trim()))
            {
                MessageBox.Show("ID Field Must Be Numeric!");
                txtID.Text = "0";
                txtID.Focus();
                return;
            }
            obj.ID = int.Parse(txtID.Text.Trim());
            if (!DBA.IsNumber(cmbFanincialYearID.SelectedValue.ToString().Trim()))
            {
                MessageBox.Show("FanincialYearID Field Must Be Numeric!");
                cmbFanincialYearID.Text = "0";
                cmbFanincialYearID.Focus();
                return;
            }
            obj.FanincialYearID = int.Parse(cmbFanincialYearID.SelectedValue.ToString().Trim());
            obj.AccNo = cmbTAcc.SelectedValue.ToString().Trim();
            obj.SAccNo = cmbSub.SelectedValue.ToString().Trim();
            obj.HAccNo = cmbHeader.SelectedValue.ToString().Trim();
            obj.Balance = float.Parse(txtBalance.Text.Trim());
            if (IsNew)
            {
                if (obj.GetWhereMulti(OpeningBalancesFields.FanincialYearID, OpeningBalancesFields.AND__, OpeningBalancesFields.HAccNo, OpeningBalancesFields.AND__, OpeningBalancesFields.SAccNo, OpeningBalancesFields.AND__, OpeningBalancesFields.AccNo).Rows.Count > 0)
                {
                    MessageBox.Show("Account No Can't Be Duplicate!");
                    return;
                }
                obj.NewOpeningBalances();
                MessageBox.Show("New Record Successfully Inserted.");
                IsNew = false;
            }
            else if (IsEdit)
            {
                obj.SetAll();
                MessageBox.Show("Record Successfully Updated.");
                IsEdit = false;
            }
            frmOpeningBalances_Load(null, null);
            #endregion
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            #region Delete
            if (DG.RowCount <= 0) return;
            OpeningBalances obj = new OpeningBalances(int.Parse(txtID.Text.Trim()));
            obj.DeleteWhere(OpeningBalancesFields.ID, CND.EQUAL);
            frmOpeningBalances_Load(null, null);
            #endregion
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region Search
                if (!IsSearch)
                {
                    cmbTAcc.Enabled = true;
                    cmbHeader.Enabled = true;
                    cmbSub.Enabled = true;
                    IsSearch = true;
                    return;
                }
                IsSearch = false;
                OpeningBalances obj = new OpeningBalances();
                cmbTAcc.Enabled = false;
                cmbHeader.Enabled = false;
                cmbSub.Enabled = false;
                obj.AccNo = cmbTAcc.Text.Trim();
                DG.DataSource = obj.GetWhereLike(OpeningBalancesFields.AccNo);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Guest Searching!\nSystem Exception : " + ex.Message);
            }
        }

        private void cmbFanincialYearID_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!IsLoaded) return;
            FanincialYears obj = new FanincialYears(int.Parse(cmbFanincialYearID.SelectedValue.ToString()));
            txtEndYear.Text = obj.EndYear.ToShortDateString();
            frmOpeningBalances_Load(null, null);
        }

        private void cmbHeader_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!IsLoaded) return;
            IsLoaded = false;
            SAcc obj = new SAcc();
            obj.HAccNo = cmbHeader.SelectedValue.ToString();
            cmbSub.DataSource = obj.GetWhere(SAccFields.HAccNo, CND.EQUAL);
            cmbSub.DisplayMember = SAccFields.AccName.ToString();
            cmbSub.ValueMember = SAccFields.AccNo.ToString();
            IsLoaded = true;
            cmbSub_SelectedValueChanged(null, null);
        }

        private void cmbSub_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!IsLoaded) return;
            IsLoaded = false;
            TAcc obj = new TAcc();
            obj.HAccNo = cmbHeader.SelectedValue.ToString();
            obj.SAccNo = cmbSub.SelectedValue.ToString();
            cmbTAcc.DataSource = obj.GetWhereMulti(TAccFields.HAccNo, TAccFields.AND__, TAccFields.SAccNo);
            cmbTAcc.DisplayMember = TAccFields.AccName.ToString();
            cmbTAcc.ValueMember = TAccFields.AccNo.ToString();
            IsLoaded = true;
            if (cmbTAcc.Items.Count > 0)
                cmbTAcc.SelectedIndex = 0;
        }
    }
}