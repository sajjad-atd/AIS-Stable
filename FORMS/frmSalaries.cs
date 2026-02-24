using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
	public partial class frmSalaries : Form
	{
		public frmSalaries()
		{
			InitializeComponent();
			txtTotalDues.Text = txtOtherDues.Text = txtAdvanceDeduction.Text = txtTotalPaid.Text = "0";
			DGEmployee.DataSource = DBA.ExecuteQuery("Select * From Employee Where VisaStatus = \' Employment\' OR VisaStatus = \' Visit\'").Tables[0];
			if (DGEmployee.RowCount > 0)
				DGEmployee_CellClick(null, new DataGridViewCellEventArgs(0, 0));
			for (int i = 0; DGEmployee.ColumnCount > i; i++)
				DGEmployee.Columns[i].Visible = false;
			DGEmployee.Columns[EmployeeFields.EmpNo.ToString()].Visible = true;
			DGEmployee.Columns[EmployeeFields.EmpNo.ToString()].Width = 70;
			DGEmployee.Columns[EmployeeFields.Name.ToString()].Visible = true;
			DGEmployee.Columns[EmployeeFields.Name.ToString()].Width = 240;
		}
		public static bool IsOpen = false;
		bool IsNew = false, IsEdit = false, IsSearch = false;
		private void frmSalaries_Load(object sender, EventArgs e)
		{
			IsOpen = true;
			#region Load Data From Table Salaries
			Salaries obj = new Salaries();
			txtID.Text = (obj.GetMax(SalariesFields.ID) + 1).ToString();
			dtCurrentDate.Value = obj.CurrentDate;
			dtForMonth.Value = obj.ForMonth;
			txtRemarks.Text = obj.Remarks.Trim();
			DG.DataSource = obj.GetAll();
			if (DG.RowCount > 0 && !IsNew)
				DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
			#endregion
		}
		private void frmSalaries_FormClosed(object sender, FormClosedEventArgs e)
		{
			IsOpen = false;
		}
		private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex == -1 || e.RowIndex == -1)
				return;
			#region Load Data
			txtID.Text = DG[SalariesFields.ID.ToString(), e.RowIndex].Value.ToString();
			txtEmployeeCode.Text = DG[SalariesFields.EmployeeCode.ToString(), e.RowIndex].Value.ToString();
			dtCurrentDate.Value = DateTime.Parse(DG[SalariesFields.CurrentDate.ToString(), e.RowIndex].Value.ToString());
			dtForMonth.Value = DateTime.Parse(DG[SalariesFields.ForMonth.ToString(), e.RowIndex].Value.ToString());
			txtTotalDues.Text = DG[SalariesFields.TotalDues.ToString(), e.RowIndex].Value.ToString();
			txtOtherDues.Text = DG[SalariesFields.OtherDues.ToString(), e.RowIndex].Value.ToString();
			txtAdvanceDeduction.Text = DG[SalariesFields.AdvanceDeduction.ToString(), e.RowIndex].Value.ToString();
			txtTotalPaid.Text = DG[SalariesFields.TotalPaid.ToString(), e.RowIndex].Value.ToString();
			txtRemarks.Text = DG[SalariesFields.Remarks.ToString(), e.RowIndex].Value.ToString().Trim();
			#endregion
			#region Disable Edit
			txtID.Enabled = false;
			txtEmployeeCode.Enabled = false;
			dtCurrentDate.Enabled = false;
			dtForMonth.Enabled = false;
			txtTotalDues.Enabled = false;
			txtOtherDues.Enabled = false;
			txtAdvanceDeduction.Enabled = false;
			txtTotalPaid.Enabled = false;
			txtRemarks.Enabled = false;
			IsEdit = false;
			IsNew = false;
			IsSearch = false;
			#endregion
		}
		private void btnNew_Click(object sender, EventArgs e)
		{
			#region New Record
			txtEmployeeCode.Enabled = true;
			dtCurrentDate.Enabled = true;
			dtForMonth.Enabled = true;
			txtTotalDues.Enabled = true;
			txtOtherDues.Enabled = true;
			txtAdvanceDeduction.Enabled = true;
			txtTotalPaid.Enabled = true;
			txtRemarks.Enabled = true;
			IsNew = true;
			frmSalaries_Load(null, null);
			#endregion
		}
		private void btnEdit_Click(object sender, EventArgs e)
		{
			#region Enable Edit
			txtEmployeeCode.Enabled = true;
			dtCurrentDate.Enabled = true;
			dtForMonth.Enabled = true;
			txtTotalDues.Enabled = true;
			txtOtherDues.Enabled = true;
			txtAdvanceDeduction.Enabled = true;
			txtTotalPaid.Enabled = true;
			txtRemarks.Enabled = true;
			IsEdit = true;
			#endregion
		}
		private void btnSave_Click(object sender, EventArgs e)
		{
			#region Save New Record For Table Salaries
			Salaries obj = new Salaries();
			if (!DBA.IsNumber(txtID.Text.Trim()))
			{
				MessageBox.Show("ID Field Must Be Numeric!");
				txtID.Text = "0";
				txtID.Focus();
				return;
			}
			obj.ID = int.Parse(txtID.Text.Trim());
			if (!DBA.IsNumber(txtEmployeeCode.Text.Trim()))
			{
				MessageBox.Show("EmployeeCode Field Must Be Numeric!");
				txtEmployeeCode.Text = "0";
				txtEmployeeCode.Focus();
				return;
			}
			obj.EmployeeCode = int.Parse(txtEmployeeCode.Text.Trim());
			obj.CurrentDate = dtCurrentDate.Value;
			obj.ForMonth = dtForMonth.Value;
			obj.TotalDues = float.Parse(txtTotalDues.Text.Trim());
			obj.OtherDues = float.Parse(txtOtherDues.Text.Trim());
			obj.AdvanceDeduction = float.Parse(txtAdvanceDeduction.Text.Trim());
			obj.TotalPaid = float.Parse(txtTotalPaid.Text.Trim());
			obj.Remarks = txtRemarks.Text.Trim();
			if (IsNew)
			{
				obj.NewSalaries();
				MessageBox.Show("New Record Successfully Inserted.");
				IsNew = false;
			}
			else if (IsEdit)
			{
				obj.SetAll();
				MessageBox.Show("Record Successfully Updated.");
				IsEdit = false;
			}
			frmSalaries_Load(null, null);
			#endregion
		}
		private void btnDelete_Click(object sender, EventArgs e)
		{
			#region Delete
			if (DG.RowCount <= 0) return;
			Salaries obj = new Salaries(int.Parse(txtID.Text.Trim()));
			obj.DeleteWhere(SalariesFields.ID, CND.EQUAL);
			frmSalaries_Load(null, null);
			#endregion
		}
		private void btnSearch_Click(object sender, EventArgs e)
		{
			try
			{
				#region Search
				if (!IsSearch)
				{
					txtRemarks.Enabled = true;
					txtRemarks.Text = "";
					IsSearch = true;
					return;
				}
				IsSearch = false;
				Salaries obj = new Salaries();
				txtRemarks.Enabled = false;
				obj.Remarks = txtRemarks.Text.Trim();
				DG.DataSource = obj.GetWhereLike(SalariesFields.Remarks);
				#endregion
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error Occure During Salaries Searching!\nSystem Exception : " + ex.Message);
			}
		}

		private void DGEmployee_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			#region Load Data
			txtEmployeeCode.Text = DGEmployee[EmployeeFields.EmpNo.ToString(), e.RowIndex].Value.ToString();
			txtEmployeeCode_KeyUp(null, new KeyEventArgs(Keys.Enter));
			#endregion
		}

		private void txtEmployeeCode_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				if (!DBA.IsNumber(txtEmployeeCode.Text)) return;
				Employee obj = new Employee(int.Parse(txtEmployeeCode.Text.Trim()));
				txtEmployeeName.Text = obj.Name;
				DataSet Ds = new DataSet();
				Ds = DBA.ExecuteQuery("Select Count(" + AttedanceFields.IsPresent + ") From " + TABLES.Attedance + " Where " + AttedanceFields.EmployeeCode + " = " + txtEmployeeCode.Text + " AND " + AttedanceFields.CurrentDate + " >= '" + dtForMonth.Value.Month + "/01/" + dtForMonth.Value.Year + "' AND " + AttedanceFields.CurrentDate + " <= '" + dtForMonth.Value.Month + "/" + DateTime.DaysInMonth(dtForMonth.Value.Year, dtForMonth.Value.Month) + "/" + dtForMonth.Value.Year + "' AND " + AttedanceFields.IsPresent + " = 1");
				int att = int.Parse(Ds.Tables[0].Rows[0][0].ToString());
				Ds = DBA.ExecuteQuery("Select Sum(" + AttedanceFields.OverTime + ") From " + TABLES.Attedance + " Where " + AttedanceFields.EmployeeCode + " = " + txtEmployeeCode.Text + " AND " + AttedanceFields.CurrentDate + " >= '" + dtForMonth.Value.Month + "/01/" + dtForMonth.Value.Year + "' AND " + AttedanceFields.CurrentDate + " <= '" + dtForMonth.Value.Month + "/" + DateTime.DaysInMonth(dtForMonth.Value.Year, dtForMonth.Value.Month) + "/" + dtForMonth.Value.Year + "' AND " + AttedanceFields.IsPresent + " = 1");
				int ot = int.Parse(Ds.Tables[0].Rows[0][0].ToString());
				float tot = ot * ((obj.BasicPay / DateTime.DaysInMonth(dtForMonth.Value.Year, dtForMonth.Value.Month))) / 8;
				float tsal = ((((obj.BasicPay + obj.OtherAllowances) / DateTime.DaysInMonth(dtForMonth.Value.Year, dtForMonth.Value.Month))) * att) + tot;
				txtTotalDues.Text = tsal.ToString();
				txtTotalPaid.Text = (tsal - float.Parse(txtAdvanceDeduction.Text) + float.Parse(txtOtherDues.Text)).ToString();
			}
		}
	}
}