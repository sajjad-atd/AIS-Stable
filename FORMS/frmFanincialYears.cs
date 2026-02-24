using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
    public partial class frmFanincialYears : Form
    {
        public frmFanincialYears()
        {
            InitializeComponent();
        }
        public static bool IsOpen = false;
        bool IsNew = false, IsEdit = false, IsSearch = false;
        private void frmFanincialYears_Load(object sender, EventArgs e)
        {
            IsOpen = true;
            #region Load Data From Table FanincialYears
            FanincialYears obj = new FanincialYears();
            txtID.Text = (obj.GetMax(FanincialYearsFields.ID) + 1).ToString();
            dtStartYear.Value = obj.StartYear;
            dtEndYear.Value = obj.EndYear;
            chkActive.Checked = obj.Active;
            txtDescription.Text = obj.Description.Trim();
            DG.DataSource = obj.GetAll();
            if (DG.RowCount > 0 && !IsNew)
                DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            if (DG.ColumnCount > 0)
                DG.Columns[FanincialYearsFields.ID.ToString()].Visible = false;
            #endregion
        }
        private void frmFanincialYears_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            #region Load Data
            txtID.Text = DG[FanincialYearsFields.ID.ToString(), e.RowIndex].Value.ToString();
            dtStartYear.Value = DateTime.Parse(DG[FanincialYearsFields.StartYear.ToString(), e.RowIndex].Value.ToString());
            dtEndYear.Value = DateTime.Parse(DG[FanincialYearsFields.EndYear.ToString(), e.RowIndex].Value.ToString());
            chkActive.Checked = bool.Parse(DG[FanincialYearsFields.Active.ToString(), e.RowIndex].Value.ToString());
            txtDescription.Text = DG[FanincialYearsFields.Description.ToString(), e.RowIndex].Value.ToString().Trim();
            #endregion
            #region Disable Edit
            txtID.Enabled = false;
            dtStartYear.Enabled = false;
            dtEndYear.Enabled = false;
            chkActive.Enabled = false;
            txtDescription.Enabled = false;
            IsEdit = false;
            IsNew = false;
            IsSearch = false;
            #endregion
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            #region New Record
            dtStartYear.Enabled = true;
            dtEndYear.Enabled = true;
            chkActive.Enabled = true;
            txtDescription.Enabled = true;
            IsNew = true;
            frmFanincialYears_Load(null, null);
            #endregion
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            dtStartYear.Enabled = true;
            dtEndYear.Enabled = true;
            chkActive.Enabled = true;
            txtDescription.Enabled = true;
            IsEdit = true;
            #endregion
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            #region Save New Record For Table FanincialYears
            FanincialYears obj = new FanincialYears();
            if (!DBA.IsNumber(txtID.Text.Trim()))
            {
                MessageBox.Show("ID Field Must Be Numeric!");
                txtID.Text = "0";
                txtID.Focus();
                return;
            }
            obj.ID = int.Parse(txtID.Text.Trim());
            obj.StartYear = dtStartYear.Value;
            obj.EndYear = dtEndYear.Value;
            obj.Active = chkActive.Checked;
            obj.Description = txtDescription.Text.Trim();
            if (obj.Active)
                DBA.ExecuteNonQuery("UPDATE [" + TABLES.FanincialYears.ToString() + "] SET [" + FanincialYearsFields.Active.ToString() + "] = 0");
            if (IsNew)
            {
                if (obj.GetWhereMulti(FanincialYearsFields.StartYear, FanincialYearsFields.AND__, FanincialYearsFields.EndYear).Rows.Count > 0)
                {
                    MessageBox.Show("Period Already Defined!");
                    dtStartYear.Focus();
                    return;
                }
                obj.NewFanincialYears();
                MessageBox.Show("New Record Successfully Inserted.");
                IsNew = false;
            }
            else if (IsEdit)
            {
                obj.SetAll();
                MessageBox.Show("Record Successfully Updated.");
                IsEdit = false;
            }
            frmFanincialYears_Load(null, null);
            #endregion
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            #region Delete
            if (DG.RowCount <= 0) return;
            FanincialYears obj = new FanincialYears(int.Parse(txtID.Text.Trim()));
            obj.DeleteWhere(FanincialYearsFields.ID, CND.EQUAL);
            frmFanincialYears_Load(null, null);
            #endregion
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region Search
                if (!IsSearch)
                {
                    txtDescription.Enabled = true;
                    txtDescription.Text = "";
                    IsSearch = true;
                    return;
                }
                IsSearch = false;
                FanincialYears obj = new FanincialYears();
                txtDescription.Enabled = false;
                obj.Description = txtDescription.Text.Trim();
                DG.DataSource = obj.GetWhereLike(FanincialYearsFields.Description);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Guest Searching!\nSystem Exception : " + ex.Message);
            }
        }
    }
}