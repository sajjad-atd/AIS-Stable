using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace AIS
{
	public partial class frmJobs : Form
	{
		public frmJobs()
		{
			InitializeComponent();
		}
		public static bool IsOpen = false;
		bool IsNew = false, IsEdit = false, IsSearch = false;
		private void frmJobs_Load(object sender, EventArgs e)
		{
			IsOpen = true;
			#region Load Data From Table Jobs
			Jobs obj = new Jobs();
			txtID.Text = (obj.GetMax(JobsFields.ID) + 1).ToString();
			txtJobID.Text = obj.JobID.Trim();
			txtJobDescription.Text = obj.JobDescription.Trim();
			DG.DataSource = obj.GetAll();
			if (DG.RowCount > 0 && !IsNew)
				DG_CellClick(null, new DataGridViewCellEventArgs(0, 0));
			#endregion
		}
		private void frmJobs_FormClosed(object sender, FormClosedEventArgs e)
		{
			IsOpen = false;
		}
		private void DG_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex == -1 || e.RowIndex == -1)
				return;
			#region Load Data
			txtID.Text = DG[JobsFields.ID.ToString(), e.RowIndex].Value.ToString();
			txtJobID.Text = DG[JobsFields.JobID.ToString(), e.RowIndex].Value.ToString().Trim();
			txtJobDescription.Text = DG[JobsFields.JobDescription.ToString(), e.RowIndex].Value.ToString().Trim();
			#endregion
			#region Disable Edit
			txtID.Enabled = false;
			txtJobID.Enabled = false;
			txtJobDescription.Enabled = false;
			IsEdit = false;
			IsNew = false;
			IsSearch = false;
			#endregion
		}
		private void btnNew_Click(object sender, EventArgs e)
		{
			#region New Record
			txtJobID.Enabled = true;
			txtJobDescription.Enabled = true;
			IsNew = true;
			frmJobs_Load(null, null);
			#endregion
		}
		private void btnEdit_Click(object sender, EventArgs e)
		{
			#region Enable Edit
			txtJobID.Enabled = true;
			txtJobDescription.Enabled = true;
			IsEdit = true;
			#endregion
		}
		private void btnSave_Click(object sender, EventArgs e)
		{
			#region Save New Record For Table Jobs
			Jobs obj = new Jobs();
			if (!DBA.IsNumber(txtID.Text.Trim()))
			{
				MessageBox.Show("ID Field Must Be Numeric!");
				txtID.Text = "0";
				txtID.Focus();
				return;
			}
			obj.ID = int.Parse(txtID.Text.Trim());
			obj.JobID = txtJobID.Text.Trim();
			obj.JobDescription = txtJobDescription.Text.Trim();
			if (IsNew)
			{
				obj.NewJobs();
				MessageBox.Show("New Record Successfully Inserted.");
				IsNew = false;
			}
			else if (IsEdit)
			{
				obj.SetAll();
				MessageBox.Show("Record Successfully Updated.");
				IsEdit = false;
			}
			frmJobs_Load(null, null);
			#endregion
		}
		private void btnDelete_Click(object sender, EventArgs e)
		{
			#region Delete
			if (DG.RowCount <= 0) return;
			Jobs obj = new Jobs(int.Parse(txtID.Text.Trim()));
			obj.DeleteWhere(JobsFields.ID, CND.EQUAL);
			frmJobs_Load(null, null);
			#endregion
		}
		private void btnSearch_Click(object sender, EventArgs e)
		{
			try
			{
				#region Search
				if (!IsSearch)
				{
					txtJobID.Enabled = true;
					txtJobID.Text = "";
					txtJobDescription.Enabled = true;
					txtJobDescription.Text = "";
					IsSearch = true;
					return;
				}
				IsSearch = false;
				Jobs obj = new Jobs();
				txtJobID.Enabled = false;
				obj.JobID = txtJobID.Text.Trim();
				txtJobDescription.Enabled = false;
				obj.JobDescription = txtJobDescription.Text.Trim();
				DG.DataSource = obj.GetWhereLike(JobsFields.JobID, JobsFields.JobDescription);
				#endregion
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error Occure During Guest Searching!\nSystem Exception : " + ex.Message);
			}
		}
	}
}