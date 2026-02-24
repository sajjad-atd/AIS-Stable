using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
    public partial class frmAttedance : Form
    {
        public frmAttedance()
        {
            InitializeComponent();
        }
        public static bool IsOpen = false;
        bool IsNew = true, IsEdit = false, IsSearch = false;
        private void frmAttedance_Load(object sender, EventArgs e)
        {
            IsOpen = true;
            LoadEmployees();
            LoadJobs();
        }

        private void LoadJobs()
        {
            #region Load Data From Table Jobs
            Jobs obj1 = new Jobs();
            DGJobs.DataSource = obj1.GetAll();
            if (DGJobs.RowCount > 0)
                DGJobs_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            for (int i = 0; DGJobs.ColumnCount > i; i++)
                DGJobs.Columns[i].Visible = false;
            DGJobs.Columns[JobsFields.JobID.ToString()].Visible = true;
            DGJobs.Columns[JobsFields.JobID.ToString()].Width = 70;
            DGJobs.Columns[JobsFields.JobDescription.ToString()].Visible = true;
            DGJobs.Columns[JobsFields.JobDescription.ToString()].Width = 280;
            #endregion
        }
        private void LoadEmployees()
        {
            #region Load Data From Table Empoyees
            Employee obj = new Employee();
            txtID.Text = "";
            //txtEmployeeCode.Text = "";
            chkIsPresent.Checked = false;
            txtOverTime.Text = "";
            dtCurrentDate.Value = DateTime.Now;
			DGEmployee.DataSource = DBA.ExecuteQuery("Select * From Employee Where VisaStatus = \' Employment\' OR VisaStatus = \' Visit\'").Tables[0];
            //DGEmployee.DataSource = obj.GetAll();
            if (DGEmployee.RowCount > 0)
                DGEmployee_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            for (int i = 0; DGEmployee.ColumnCount > i; i++)
                DGEmployee.Columns[i].Visible = false;
            DGEmployee.Columns[EmployeeFields.EmpNo.ToString()].Visible = true;
            DGEmployee.Columns[EmployeeFields.EmpNo.ToString()].Width = 70;
            DGEmployee.Columns[EmployeeFields.Name.ToString()].Visible = true;
            DGEmployee.Columns[EmployeeFields.Name.ToString()].Width = 280;
            #endregion
        }
        private void frmAttedance_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
        private void DGEmployee_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1 || e.RowIndex == -1)
                return;
            #region Load Data
            txtEmployeeCode.Text = DGEmployee[EmployeeFields.EmpNo.ToString(), e.RowIndex].Value.ToString();
            txtEmployeeCode_KeyUp(null, new KeyEventArgs(Keys.Enter));
            #endregion
            #region Disable Edit
            txtID.Enabled = false;
            chkIsPresent.Enabled = false;
            txtOverTime.Enabled = false;
            IsEdit = false;
            IsNew = false;
            IsSearch = false;
            #endregion
            dtCurrentDate_ValueChanged(null, null);
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            #region New Record
            chkIsPresent.Enabled = true;
            txtOverTime.Enabled = true;
            IsNew = true;
            frmAttedance_Load(null, null);
            #endregion
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            #region Enable Edit
            chkIsPresent.Enabled = true;
            txtOverTime.Enabled = true;
            IsEdit = true;
            #endregion
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            int Days = DateTime.DaysInMonth(dtCurrentDate.Value.Year, dtCurrentDate.Value.Month);
            Attedance obj = new Attedance();
            if (!DBA.IsNumber(txtEmployeeCode.Text.Trim()))
            {
                MessageBox.Show("EmployeeCode Field Must Be Numeric!");
                txtEmployeeCode.Text = "0";
                txtEmployeeCode.Focus();
                return;
            }
            
            if (!DBA.IsNumber(txtEmployeeCode.Text.Trim()))
            {
                MessageBox.Show("JobID Field Must Be Numeric!");
                txtEmployeeCode.Text = "0";
                txtEmployeeCode.Focus();
                return;
            }
            for (int i = 1; i <= Days; ++i)
            {
                obj = new Attedance();
                obj.EmployeeCode = int.Parse(txtEmployeeCode.Text.Trim());
                obj.JobID = txtJobID.Text;
				obj.CurrentDate = DateTime.Parse(i.ToString() + "/" + dtCurrentDate.Value.Month.ToString() + "/" + dtCurrentDate.Value.Year.ToString());
                #region Attendance With Overtime
                if (i == 1)
                {
                    if (DBA.IsNumber(txtLeave1.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave1.Text.Trim());
                    obj.IsPresent = chk1.Checked;
                }
                else if (i == 2)
                {
                    if (DBA.IsNumber(txtLeave2.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave2.Text.Trim());
                    obj.IsPresent = chk2.Checked;
                }
                else if (i == 3)
                {
                    if (DBA.IsNumber(txtLeave3.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave3.Text.Trim());
                    obj.IsPresent = chk3.Checked;
                }
                else if (i == 4)
                {
                    if (DBA.IsNumber(txtLeave4.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave4.Text.Trim());
                    obj.IsPresent = chk4.Checked;
                }
                else if (i == 5)
                {
                    if (DBA.IsNumber(txtLeave5.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave5.Text.Trim());
                    obj.IsPresent = chk5.Checked;
                }
                else if (i == 6)
                {
                    if (DBA.IsNumber(txtLeave6.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave6.Text.Trim());
                    obj.IsPresent = chk6.Checked;
                }
                else if (i == 7)
                {
                    if (DBA.IsNumber(txtLeave7.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave7.Text.Trim());
                    obj.IsPresent = chk7.Checked;
                }
                else if (i == 8)
                {
                    if (DBA.IsNumber(txtLeave9.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave8.Text.Trim());
                    obj.IsPresent = chk8.Checked;
                }
                else if (i == 9)
                {
                    if (DBA.IsNumber(txtLeave9.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave9.Text.Trim());
                    obj.IsPresent = chk9.Checked;
                }
                else if (i == 10)
                {
                    if (DBA.IsNumber(txtLeave10.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave10.Text.Trim());
                    obj.IsPresent = chk10.Checked;
                }
                else if (i == 11)
                {
                    if (DBA.IsNumber(txtLeave11.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave11.Text.Trim());
                    obj.IsPresent = chk11.Checked;
                }
                else if (i == 12)
                {
                    if (DBA.IsNumber(txtLeave12.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave12.Text.Trim());
                    obj.IsPresent = chk12.Checked;
                }
                else if (i == 13)
                {
                    if (DBA.IsNumber(txtLeave13.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave13.Text.Trim());
                    obj.IsPresent = chk13.Checked;
                }
                else if (i == 14)
                {
                    if (DBA.IsNumber(txtLeave14.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave14.Text.Trim());
                    obj.IsPresent = chk14.Checked;
                }
                else if (i == 15)
                {
                    if (DBA.IsNumber(txtLeave15.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave15.Text.Trim());
                    obj.IsPresent = chk15.Checked;
                }
                else if (i == 16)
                {
                    if (DBA.IsNumber(txtLeave16.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave16.Text.Trim());
                    obj.IsPresent = chk16.Checked;
                }
                else if (i == 17)
                {
                    if (DBA.IsNumber(txtLeave17.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave17.Text.Trim());
                    obj.IsPresent = chk17.Checked;
                }
                else if (i == 18)
                {
                    if (DBA.IsNumber(txtLeave18.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave18.Text.Trim());
                    obj.IsPresent = chk18.Checked;
                }
                else if (i == 19)
                {
                    if (DBA.IsNumber(txtLeave19.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave19.Text.Trim());
                    obj.IsPresent = chk19.Checked;
                }
                else if (i == 20)
                {
                    if (DBA.IsNumber(txtLeave20.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave20.Text.Trim());
                    obj.IsPresent = chk20.Checked;
                }
                else if (i == 21)
                {
                    if (DBA.IsNumber(txtLeave21.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave21.Text.Trim());
                    obj.IsPresent = chk21.Checked;
                }
                else if (i == 22)
                {
                    if (DBA.IsNumber(txtLeave22.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave22.Text.Trim());
                    obj.IsPresent = chk22.Checked;
                }
                else if (i == 23)
                {
                    if (DBA.IsNumber(txtLeave23.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave23.Text.Trim());
                    obj.IsPresent = chk23.Checked;
                }
                else if (i == 24)
                {
                    if (DBA.IsNumber(txtLeave24.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave24.Text.Trim());
                    obj.IsPresent = chk24.Checked;
                }
                else if (i == 25)
                {
                    if (DBA.IsNumber(txtLeave25.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave25.Text.Trim());
                    obj.IsPresent = chk25.Checked;
                }
                else if (i == 26)
                {
                    if (DBA.IsNumber(txtLeave26.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave26.Text.Trim());
                    obj.IsPresent = chk26.Checked;
                }
                else if (i == 27)
                {
                    if (DBA.IsNumber(txtLeave27.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave27.Text.Trim());
                    obj.IsPresent = chk27.Checked;
                }
                else if (i == 28)
                {
                    if (DBA.IsNumber(txtLeave28.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave28.Text.Trim());
                    obj.IsPresent = chk28.Checked;
                }
                else if (i == 29)
                {
                    if (DBA.IsNumber(txtLeave29.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave29.Text.Trim());
                    obj.IsPresent = chk29.Checked;
                }
                else if (i == 30)
                {
                    if (DBA.IsNumber(txtLeave30.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave30.Text.Trim());
                    obj.IsPresent = chk30.Checked;
                }
                else if (i == 31)
                {
                    if (DBA.IsNumber(txtLeave31.Text.Trim()))
                        obj.OverTime = int.Parse(txtLeave31.Text.Trim());
                    obj.IsPresent = chk31.Checked;
                }
                #endregion
                obj.ID = obj.GetMax(AttedanceFields.ID) + 1;
                obj.DeleteWhereMulti(AttedanceFields.EmployeeCode, AttedanceFields.AND__, AttedanceFields.CurrentDate);
                obj.NewAttedance();
            }
            MessageBox.Show("Attendance Saved for the Current Month.");
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            #region Delete
            if (DGEmployee.RowCount <= 0) return;
            Attedance obj = new Attedance(int.Parse(txtID.Text.Trim()));
            obj.DeleteWhere(AttedanceFields.ID, CND.EQUAL);
            frmAttedance_Load(null, null);
            #endregion
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region Search
                if (!IsSearch)
                {
                    IsSearch = true;
                    return;
                }
                IsSearch = false;
                Attedance obj = new Attedance();
                DGEmployee.DataSource = obj.GetWhereLike();
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occure During Guest Searching!\nSystem Exception : " + ex.Message);
            }
        }

        private void txtEmployeeCode_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (DBA.IsNumber(txtEmployeeCode.Text))
                    {
                        Employee obj = new Employee(int.Parse(txtEmployeeCode.Text));
                        txtEmpName.Text = "Mr. " + obj.Name;
                        txtJobID.Focus();
                    }
                    else
                    {
                        txtEmployeeCode.Text = "";
                        MessageBox.Show("Employee Code Must Be Numeric!");
                        return;
                    }
                    #region Attendance
                    Attedance obj1 = new Attedance();
                    #region Assign Null
                    chk1.Checked = chk2.Checked = chk3.Checked = chk4.Checked = chk5.Checked = chk6.Checked = chk7.Checked = chk8.Checked = chk9.Checked = chk10.Checked = chk11.Checked = chk12.Checked = chk13.Checked = chk14.Checked = chk15.Checked = chk16.Checked = chk17.Checked = chk18.Checked = chk19.Checked = chk20.Checked = chk21.Checked = chk22.Checked = chk23.Checked = chk24.Checked = chk25.Checked = chk26.Checked = chk27.Checked = chk28.Checked = chk29.Checked = chk30.Checked = chk31.Checked = false;
                    txtLeave1.Text = txtLeave2.Text = txtLeave3.Text = txtLeave4.Text = txtLeave5.Text = txtLeave6.Text = txtLeave7.Text = txtLeave8.Text = txtLeave9.Text = txtLeave10.Text = txtLeave11.Text = txtLeave12.Text = txtLeave13.Text = txtLeave14.Text = txtLeave15.Text = txtLeave16.Text = txtLeave17.Text = txtLeave18.Text = txtLeave19.Text = txtLeave20.Text = txtLeave21.Text = txtLeave22.Text = txtLeave23.Text = txtLeave24.Text = txtLeave25.Text = txtLeave26.Text = txtLeave27.Text = txtLeave28.Text = txtLeave29.Text = txtLeave30.Text = txtLeave31.Text = "0";
                    #endregion
                    obj1.EmployeeCode = int.Parse(txtEmployeeCode.Text);
                    DataTable dt = new DataTable();
                    int Days = DateTime.DaysInMonth(dtCurrentDate.Value.Year, dtCurrentDate.Value.Month);
                    for (int i = 1; i <= Days; ++i)
                    {
						obj1.CurrentDate = DateTime.Parse(i.ToString() + "/" + dtCurrentDate.Value.Month.ToString() + "/" + dtCurrentDate.Value.Year.ToString());
                        dt = obj1.GetWhereMulti(AttedanceFields.EmployeeCode, AttedanceFields.AND__, AttedanceFields.CurrentDate);
                        if (dt.Rows.Count > 0)
                        {
                            #region Attendance With Overtime
                            obj1 = new Attedance(int.Parse(dt.Rows[0][AttedanceFields.ID.ToString()].ToString()));
                            if (i == 1)
                            {
                                txtLeave1.Text = obj1.OverTime.ToString();
                                chk1.Checked = obj1.IsPresent;
                            }
                            else if (i == 2)
                            {
                                txtLeave2.Text = obj1.OverTime.ToString();
                                chk2.Checked = obj1.IsPresent;
                            }
                            else if (i == 3)
                            {
                                txtLeave3.Text = obj1.OverTime.ToString();
                                chk3.Checked = obj1.IsPresent;
                            }
                            else if (i == 4)
                            {
                                txtLeave4.Text = obj1.OverTime.ToString();
                                chk4.Checked = obj1.IsPresent;
                            }
                            else if (i == 5)
                            {
                                txtLeave5.Text = obj1.OverTime.ToString();
                                chk5.Checked = obj1.IsPresent;
                            }
                            else if (i == 6)
                            {
                                txtLeave6.Text = obj1.OverTime.ToString();
                                chk6.Checked = obj1.IsPresent;
                            }
                            else if (i == 7)
                            {
                                txtLeave7.Text = obj1.OverTime.ToString();
                                chk7.Checked = obj1.IsPresent;
                            }
                            else if (i == 8)
                            {
                                txtLeave8.Text = obj1.OverTime.ToString();
                                chk8.Checked = obj1.IsPresent;
                            }
                            else if (i == 9)
                            {
                                txtLeave9.Text = obj1.OverTime.ToString();
                                chk9.Checked = obj1.IsPresent;
                            }
                            else if (i == 10)
                            {
                                txtLeave10.Text = obj1.OverTime.ToString();
                                chk10.Checked = obj1.IsPresent;
                            }
                            else if (i == 11)
                            {
                                txtLeave11.Text = obj1.OverTime.ToString();
                                chk11.Checked = obj1.IsPresent;
                            }
                            else if (i == 12)
                            {
                                txtLeave12.Text = obj1.OverTime.ToString();
                                chk12.Checked = obj1.IsPresent;
                            }
                            else if (i == 13)
                            {
                                txtLeave13.Text = obj1.OverTime.ToString();
                                chk13.Checked = obj1.IsPresent;
                            }
                            else if (i == 14)
                            {
                                txtLeave14.Text = obj1.OverTime.ToString();
                                chk14.Checked = obj1.IsPresent;
                            }
                            else if (i == 15)
                            {
                                txtLeave15.Text = obj1.OverTime.ToString();
                                chk15.Checked = obj1.IsPresent;
                            }
                            else if (i == 16)
                            {
                                txtLeave16.Text = obj1.OverTime.ToString();
                                chk16.Checked = obj1.IsPresent;
                            }
                            else if (i == 17)
                            {
                                txtLeave17.Text = obj1.OverTime.ToString();
                                chk17.Checked = obj1.IsPresent;
                            }
                            else if (i == 18)
                            {
                                txtLeave18.Text = obj1.OverTime.ToString();
                                chk18.Checked = obj1.IsPresent;
                            }
                            else if (i == 19)
                            {
                                txtLeave19.Text = obj1.OverTime.ToString();
                                chk19.Checked = obj1.IsPresent;
                            }
                            else if (i == 20)
                            {
                                txtLeave20.Text = obj1.OverTime.ToString();
                                chk20.Checked = obj1.IsPresent;
                            }
                            else if (i == 21)
                            {
                                txtLeave21.Text = obj1.OverTime.ToString();
                                chk21.Checked = obj1.IsPresent;
                            }
                            else if (i == 22)
                            {
                                txtLeave22.Text = obj1.OverTime.ToString();
                                chk22.Checked = obj1.IsPresent;
                            }
                            else if (i == 23)
                            {
                                txtLeave23.Text = obj1.OverTime.ToString();
                                chk23.Checked = obj1.IsPresent;
                            }
                            else if (i == 24)
                            {
                                txtLeave24.Text = obj1.OverTime.ToString();
                                chk24.Checked = obj1.IsPresent;
                            }
                            else if (i == 25)
                            {
                                txtLeave25.Text = obj1.OverTime.ToString();
                                chk25.Checked = obj1.IsPresent;
                            }
                            else if (i == 26)
                            {
                                txtLeave26.Text = obj1.OverTime.ToString();
                                chk26.Checked = obj1.IsPresent;
                            }
                            else if (i == 27)
                            {
                                txtLeave27.Text = obj1.OverTime.ToString();
                                chk27.Checked = obj1.IsPresent;
                            }
                            else if (i == 28)
                            {
                                txtLeave28.Text = obj1.OverTime.ToString();
                                chk28.Checked = obj1.IsPresent;
                            }
                            else if (i == 29)
                            {
                                txtLeave29.Text = obj1.OverTime.ToString();
                                chk29.Checked = obj1.IsPresent;
                            }
                            else if (i == 30)
                            {
                                txtLeave30.Text = obj1.OverTime.ToString();
                                chk30.Checked = obj1.IsPresent;
                            }
                            else if (i == 31)
                            {
                                txtLeave31.Text = obj1.OverTime.ToString();
                                chk31.Checked = obj1.IsPresent;
                            }
                            #endregion
                        }
                    }
                    txtJobID.Text = obj1.JobID.ToString();
                    txtJobID_KeyUp(null, new KeyEventArgs(Keys.Enter));
                    txtJobID.Focus();
                    #endregion
                }
            }
            catch (Exception e1)
            {
				MessageBox.Show("Employee Code Not Exist!\nSystem Exception : " + e1.Message);
            }
        }
        private void txtJobID_KeyUp(object sender, KeyEventArgs e)
            {
                try
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        Jobs obj = new Jobs();
                        obj.JobID = txtJobID.Text;
                        DataTable Dt = new DataTable();
                        Dt = obj.GetWhere(JobsFields.JobID, CND.EQUAL);
						if (Dt.Rows.Count < 1)
							return;
                            //throw new Exception();
                        txtJobDescription.Text = Dt.Rows[0][JobsFields.JobDescription.ToString()].ToString();
                        dtCurrentDate.Focus();
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Job Not Exist!");
                }
            }
        private void DGJobs_CellClick(object sender, DataGridViewCellEventArgs e)
            {
                if (e.ColumnIndex == -1 || e.RowIndex == -1)
                    return;
                #region Load Data
                txtJobID.Text = DGJobs[JobsFields.JobID.ToString(), e.RowIndex].Value.ToString();
                txtJobID_KeyUp(null, new KeyEventArgs(Keys.Enter));
                #endregion
            }
        private void dtCurrentDate_KeyUp(object sender, KeyEventArgs e)
            {
                txtLeave1.Focus();
            }
        private void txtLeave1_KeyUp(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (txtLeave1.Text.Trim().Length > 0)
                    {
                        chk1.Checked = true;
                        txtLeave2.Focus();
                    }
                    else
                    {
                         txtLeave2.Focus();
                    }
                }
            }
        
        private void dtCurrentDate_ValueChanged(object sender, EventArgs e)
        {
            if (DGEmployee.RowCount > 0)
                txtEmployeeCode_KeyUp(null, new KeyEventArgs(Keys.Enter));
            if (!DBA.IsNumber(txtEmployeeCode.Text)) return;
            Employee obj = new Employee(int.Parse(txtEmployeeCode.Text));
            txtPerday.Text = Math.Round((obj.BasicPay / DateTime.DaysInMonth(dtCurrentDate.Value.Year, dtCurrentDate.Value.Month)), 2).ToString();
			txtPerdayOtherAllowance.Text = Math.Round((obj.OtherAllowances / DateTime.DaysInMonth(dtCurrentDate.Value.Year, dtCurrentDate.Value.Month)), 2).ToString();
            txtTOverTime.Text = (int.Parse(txtLeave1.Text) + int.Parse(txtLeave2.Text) + int.Parse(txtLeave3.Text) + int.Parse(txtLeave4.Text) + int.Parse(txtLeave5.Text) + int.Parse(txtLeave6.Text) + int.Parse(txtLeave7.Text) + int.Parse(txtLeave8.Text) + int.Parse(txtLeave9.Text) + int.Parse(txtLeave10.Text) + int.Parse(txtLeave11.Text) + int.Parse(txtLeave12.Text) + int.Parse(txtLeave13.Text) + int.Parse(txtLeave14.Text) + int.Parse(txtLeave15.Text) + int.Parse(txtLeave16.Text) + int.Parse(txtLeave17.Text) + int.Parse(txtLeave18.Text) + int.Parse(txtLeave19.Text) + int.Parse(txtLeave20.Text) + int.Parse(txtLeave21.Text) + int.Parse(txtLeave22.Text) + int.Parse(txtLeave23.Text) + int.Parse(txtLeave24.Text) + int.Parse(txtLeave25.Text) + int.Parse(txtLeave26.Text) + int.Parse(txtLeave27.Text) + int.Parse(txtLeave28.Text) + int.Parse(txtLeave29.Text) + int.Parse(txtLeave30.Text) + int.Parse(txtLeave31.Text)).ToString();
            #region Presents Count
            int Presents = 0;
            if (chk1.Checked)
                Presents++;
            if (chk2.Checked)
                Presents++;
            if (chk3.Checked)
                Presents++;
            if (chk4.Checked)
                Presents++;
            if (chk5.Checked)
                Presents++;
            if (chk6.Checked)
                Presents++;
            if (chk7.Checked)
                Presents++;
            if (chk8.Checked)
                Presents++;
            if (chk9.Checked)
                Presents++;
            if (chk10.Checked)
                Presents++;
            if (chk11.Checked)
                Presents++;
            if (chk12.Checked)
                Presents++;
            if (chk13.Checked)
                Presents++;
            if (chk14.Checked)
                Presents++;
            if (chk15.Checked)
                Presents++;
            if (chk16.Checked)
                Presents++;
            if (chk17.Checked)
                Presents++;
            if (chk18.Checked)
                Presents++;
            if (chk19.Checked)
                Presents++;
            if (chk20.Checked)
                Presents++;
            if (chk21.Checked)
                Presents++;
            if (chk22.Checked)
                Presents++;
            if (chk23.Checked)
                Presents++;
            if (chk24.Checked)
                Presents++;
            if (chk25.Checked)
                Presents++;
            if (chk26.Checked)
                Presents++;
            if (chk27.Checked)
                Presents++;
            if (chk28.Checked)
                Presents++;
            if (chk29.Checked)
                Presents++;
            if (chk30.Checked)
                Presents++;
            if (chk31.Checked)
                Presents++;
            #endregion
            txtPresents.Text = Presents.ToString();
			txtTotalSalary.Text = (Math.Round(((Presents * float.Parse(txtPerday.Text)) + (Presents * float.Parse(txtPerdayOtherAllowance.Text)) + ((float.Parse(txtPerday.Text) / 8) * float.Parse(txtTOverTime.Text))), 2)).ToString();
            #region Fields Visible By Month
            int Days = DateTime.DaysInMonth(dtCurrentDate.Value.Year, dtCurrentDate.Value.Month);
            txtLeave29.Visible = chk29.Visible = txtLeave30.Visible = chk30.Visible = txtLeave31.Visible = chk31.Visible = true;
            if (Days == 30)
                txtLeave31.Visible = chk31.Visible = false;
            else if (Days == 29)
                txtLeave30.Visible = chk30.Visible = txtLeave31.Visible = chk31.Visible = false;
            else if (Days == 28)
                txtLeave29.Visible = chk29.Visible = txtLeave30.Visible = chk30.Visible = txtLeave31.Visible = chk31.Visible = false;
            #endregion
        }

        private void txtEmpName_DoubleClick(object sender, EventArgs e)
        {
            frmEmployee obj = new frmEmployee();
            //frmEmployee.EmpID = int.Parse(txtEmployeeCode.Text.Trim());
            obj.ShowDialog();
        }

        private void chk_CheckedChanged(object sender, EventArgs e)
        {
            if (!chk1.Checked)
                txtLeave1.Text = "0";
            if (!chk2.Checked)
                txtLeave2.Text = "0";
            if (!chk3.Checked)
                txtLeave3.Text = "0";
            if (!chk4.Checked)
                txtLeave4.Text = "0";
            if (!chk5.Checked)
                txtLeave5.Text = "0";
            if (!chk6.Checked)
                txtLeave6.Text = "0";
            if (!chk7.Checked)
                txtLeave7.Text = "0";
            if (!chk8.Checked)
                txtLeave8.Text = "0";
            if (!chk9.Checked)
                txtLeave9.Text = "0";
            if (!chk10.Checked)
                txtLeave10.Text = "0";
            if (!chk11.Checked)
                txtLeave11.Text = "0";
            if (!chk12.Checked)
                txtLeave12.Text = "0";
            if (!chk13.Checked)
                txtLeave13.Text = "0";
            if (!chk14.Checked)
                txtLeave14.Text = "0";
            if (!chk15.Checked)
                txtLeave15.Text = "0";
            if (!chk16.Checked)
                txtLeave16.Text = "0";
            if (!chk17.Checked)
                txtLeave17.Text = "0";
            if (!chk18.Checked)
                txtLeave18.Text = "0";
            if (!chk19.Checked)
                txtLeave19.Text = "0";
            if (!chk20.Checked)
                txtLeave20.Text = "0";
            if (!chk21.Checked)
                txtLeave21.Text = "0";
            if (!chk22.Checked)
                txtLeave22.Text = "0";
            if (!chk23.Checked)
                txtLeave23.Text = "0";
            if (!chk24.Checked)
                txtLeave24.Text = "0";
            if (!chk25.Checked)
                txtLeave25.Text = "0";
            if (!chk26.Checked)
                txtLeave26.Text = "0";
            if (!chk27.Checked)
                txtLeave27.Text = "0";
            if (!chk28.Checked)
                txtLeave28.Text = "0";
            if (!chk29.Checked)
                txtLeave29.Text = "0";
            if (!chk30.Checked)
                txtLeave30.Text = "0";
            if (!chk31.Checked)
                txtLeave31.Text = "0";
        }

    }
}