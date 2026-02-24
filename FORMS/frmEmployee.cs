using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
	public partial class frmEmployee : Form
	{
		public frmEmployee()
		{
			InitializeComponent();
		}
		public static bool IsOpen = false;
		bool IsNew = false, IsEdit = false, IsSearch = false;
		private void frmEmployee_Load(object sender, EventArgs e)
		{
			IsOpen = true;
			#region Load Data From Table Employee
			Employee obj = new Employee();
			txtEmpNo.Text = (obj.GetMax(EmployeeFields.EmpNo) + 1).ToString();
			txtPassportNo.Text = obj.PassportNo.Trim();
			txtName.Text = obj.Name.Trim();
			txtNationality.Text = obj.Nationality.Trim();
			dtDOB.Value = obj.DOB;
			txtNICNo.Text = obj.NICNo.Trim();
			txtPOB.Text = obj.POB.Trim();
			txtFName.Text = obj.FName.Trim();
			dtPassportIssueDate.Value = obj.PassportIssueDate;
			dtPassportExpiryDate.Value = obj.PassportExpiryDate;
			txtProfession.Text = obj.Profession.Trim();
			dtVisaIssueDate.Value = obj.VisaIssueDate;
			dtVisaExpiryDate.Value = obj.VisaExpiryDate;
			txtVisaStatus.Text = obj.VisaStatus.Trim();
			txtBasicPay.Text = obj.BasicPay.ToString();
			txtAccommodation.Text = obj.Accommodation.ToString();
			txtTransportation.Text = obj.Transportation.ToString();
			txtOtherAllowances.Text = obj.OtherAllowances.ToString();
			DG.DataSource = obj.GetAll();
			if (DG.RowCount > 0 && !IsNew)
				DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
			#endregion
		}
		private void frmEmployee_FormClosed(object sender, FormClosedEventArgs e)
		{
			IsOpen = false;
		}
		private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex == -1 || e.RowIndex == -1)
				return;
			#region Load Data
			txtEmpNo.Text = DG[EmployeeFields.EmpNo.ToString(), e.RowIndex].Value.ToString();
			txtPassportNo.Text = DG[EmployeeFields.PassportNo.ToString(), e.RowIndex].Value.ToString().Trim();
			txtName.Text = DG[EmployeeFields.Name.ToString(), e.RowIndex].Value.ToString().Trim();
			txtNationality.Text = DG[EmployeeFields.Nationality.ToString(), e.RowIndex].Value.ToString().Trim();
			dtDOB.Value = DateTime.Parse(DG[EmployeeFields.DOB.ToString(), e.RowIndex].Value.ToString());
			txtNICNo.Text = DG[EmployeeFields.NICNo.ToString(), e.RowIndex].Value.ToString().Trim();
			txtPOB.Text = DG[EmployeeFields.POB.ToString(), e.RowIndex].Value.ToString().Trim();
			txtFName.Text = DG[EmployeeFields.FName.ToString(), e.RowIndex].Value.ToString().Trim();
			dtPassportIssueDate.Value = DateTime.Parse(DG[EmployeeFields.PassportIssueDate.ToString(), e.RowIndex].Value.ToString());
			dtPassportExpiryDate.Value = DateTime.Parse(DG[EmployeeFields.PassportExpiryDate.ToString(), e.RowIndex].Value.ToString());
			txtProfession.Text = DG[EmployeeFields.Profession.ToString(), e.RowIndex].Value.ToString().Trim();
			dtVisaIssueDate.Value = DateTime.Parse(DG[EmployeeFields.VisaIssueDate.ToString(), e.RowIndex].Value.ToString());
			dtVisaExpiryDate.Value = DateTime.Parse(DG[EmployeeFields.VisaExpiryDate.ToString(), e.RowIndex].Value.ToString());
			txtVisaStatus.Text = DG[EmployeeFields.VisaStatus.ToString(), e.RowIndex].Value.ToString().Trim();
			txtBasicPay.Text = DG[EmployeeFields.BasicPay.ToString(), e.RowIndex].Value.ToString();
			txtAccommodation.Text = DG[EmployeeFields.Accommodation.ToString(), e.RowIndex].Value.ToString();
			txtTransportation.Text = DG[EmployeeFields.Transportation.ToString(), e.RowIndex].Value.ToString();
			txtOtherAllowances.Text = DG[EmployeeFields.OtherAllowances.ToString(), e.RowIndex].Value.ToString();
			#endregion
			#region Disable Edit
			txtEmpNo.Enabled = false;
			txtPassportNo.Enabled = false;
			txtName.Enabled = false;
			txtNationality.Enabled = false;
			dtDOB.Enabled = false;
			txtNICNo.Enabled = false;
			txtPOB.Enabled = false;
			txtFName.Enabled = false;
			dtPassportIssueDate.Enabled = false;
			dtPassportExpiryDate.Enabled = false;
			txtProfession.Enabled = false;
			dtVisaIssueDate.Enabled = false;
			dtVisaExpiryDate.Enabled = false;
			txtVisaStatus.Enabled = false;
			txtBasicPay.Enabled = false;
			txtAccommodation.Enabled = false;
			txtTransportation.Enabled = false;
			txtOtherAllowances.Enabled = false;
			IsEdit = false;
			IsNew = false;
			IsSearch = false;
			#endregion
		}
		private void btnNew_Click(object sender, EventArgs e)
		{
			#region New Record
			txtPassportNo.Enabled = true;
			txtName.Enabled = true;
			txtNationality.Enabled = true;
			dtDOB.Enabled = true;
			txtNICNo.Enabled = true;
			txtPOB.Enabled = true;
			txtFName.Enabled = true;
			dtPassportIssueDate.Enabled = true;
			dtPassportExpiryDate.Enabled = true;
			txtProfession.Enabled = true;
			dtVisaIssueDate.Enabled = true;
			dtVisaExpiryDate.Enabled = true;
			txtVisaStatus.Enabled = true;
			txtBasicPay.Enabled = true;
			txtAccommodation.Enabled = true;
			txtTransportation.Enabled = true;
			txtOtherAllowances.Enabled = true;
			IsNew = true;
			frmEmployee_Load(null, null);
			#endregion
		}
		private void btnEdit_Click(object sender, EventArgs e)
		{
			#region Enable Edit
			txtPassportNo.Enabled = true;
			txtName.Enabled = true;
			txtNationality.Enabled = true;
			dtDOB.Enabled = true;
			txtNICNo.Enabled = true;
			txtPOB.Enabled = true;
			txtFName.Enabled = true;
			dtPassportIssueDate.Enabled = true;
			dtPassportExpiryDate.Enabled = true;
			txtProfession.Enabled = true;
			dtVisaIssueDate.Enabled = true;
			dtVisaExpiryDate.Enabled = true;
			txtVisaStatus.Enabled = true;
			txtBasicPay.Enabled = true;
			txtAccommodation.Enabled = true;
			txtTransportation.Enabled = true;
			txtOtherAllowances.Enabled = true;
			IsEdit = true;
			#endregion
		}
		private void btnSave_Click(object sender, EventArgs e)
		{
			#region Save New Record For Table Employee
			Employee obj = new Employee();
			if (!DBA.IsNumber(txtEmpNo.Text.Trim()))
			{
				MessageBox.Show("EmpNo Field Must Be Numeric!");
				txtEmpNo.Text = "0";
				txtEmpNo.Focus();
				return;
			}
			obj.EmpNo = int.Parse(txtEmpNo.Text.Trim());
			obj.PassportNo = txtPassportNo.Text.Trim();
			obj.Name = txtName.Text.Trim();
			obj.Nationality = txtNationality.Text.Trim();
			obj.DOB = dtDOB.Value;
			obj.NICNo = txtNICNo.Text.Trim();
			obj.POB = txtPOB.Text.Trim();
			obj.FName = txtFName.Text.Trim();
			obj.PassportIssueDate = dtPassportIssueDate.Value;
			obj.PassportExpiryDate = dtPassportExpiryDate.Value;
			obj.Profession = txtProfession.Text.Trim();
			obj.VisaIssueDate = dtVisaIssueDate.Value;
			obj.VisaExpiryDate = dtVisaExpiryDate.Value;
			obj.VisaStatus = txtVisaStatus.Text.Trim();
			obj.BasicPay = float.Parse(txtBasicPay.Text.Trim());
			obj.Accommodation = float.Parse(txtAccommodation.Text.Trim());
			obj.Transportation = float.Parse(txtTransportation.Text.Trim());
			obj.OtherAllowances = float.Parse(txtOtherAllowances.Text.Trim());
			if (IsNew)
			{
				obj.NewEmployee();
				MessageBox.Show("New Record Successfully Inserted.");
				IsNew = false;
			}
			else if (IsEdit)
			{
				obj.SetAll();
				MessageBox.Show("Record Successfully Updated.");
				IsEdit = false;
			}
			frmEmployee_Load(null, null);
			#endregion
		}
		private void btnDelete_Click(object sender, EventArgs e)
		{
			#region Delete
			if (DG.RowCount <= 0) return;
			Employee obj = new Employee(int.Parse(txtEmpNo.Text.Trim()));
			obj.DeleteWhere(EmployeeFields.EmpNo, CND.EQUAL);
			frmEmployee_Load(null, null);
			#endregion
		}
		private void btnSearch_Click(object sender, EventArgs e)
		{
			try
			{
				#region Search
				if (!IsSearch)
				{
					txtPassportNo.Enabled = true;
					txtPassportNo.Text = "";
					txtName.Enabled = true;
					txtName.Text = "";
					txtNationality.Enabled = true;
					txtNationality.Text = "";
					txtNICNo.Enabled = true;
					txtNICNo.Text = "";
					txtPOB.Enabled = true;
					txtPOB.Text = "";
					txtFName.Enabled = true;
					txtFName.Text = "";
					txtProfession.Enabled = true;
					txtProfession.Text = "";
					txtVisaStatus.Enabled = true;
					txtVisaStatus.Text = "";
					IsSearch = true;
					return;
				}
				IsSearch = false;
				Employee obj = new Employee();
				txtPassportNo.Enabled = false;
				obj.PassportNo = txtPassportNo.Text.Trim();
				txtName.Enabled = false;
				obj.Name = txtName.Text.Trim();
				txtNationality.Enabled = false;
				obj.Nationality = txtNationality.Text.Trim();
				txtNICNo.Enabled = false;
				obj.NICNo = txtNICNo.Text.Trim();
				txtPOB.Enabled = false;
				obj.POB = txtPOB.Text.Trim();
				txtFName.Enabled = false;
				obj.FName = txtFName.Text.Trim();
				txtProfession.Enabled = false;
				obj.Profession = txtProfession.Text.Trim();
				txtVisaStatus.Enabled = false;
				obj.VisaStatus = txtVisaStatus.Text.Trim();
				DG.DataSource = obj.GetWhereLike(EmployeeFields.PassportNo, EmployeeFields.Name, EmployeeFields.Nationality, EmployeeFields.NICNo, EmployeeFields.POB, EmployeeFields.FName, EmployeeFields.Profession, EmployeeFields.VisaStatus);
				#endregion
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error Occure During Employee Searching!\nSystem Exception : " + ex.Message);
			}
		}
	}
}