namespace AIS
{
public partial class frmSalaries
{
/// <summary>/// Required designer variable.
/// </summary>
private System.ComponentModel.IContainer components = null;
/// <summary>/// Clean up any resources being used.
/// </summary>
/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
protected override void Dispose(bool disposing)
{
if (disposing && (components != null))
{
components.Dispose();
}
base.Dispose(disposing);
}
#region Windows Form Designer generated code
/// <summary>
/// Required method for Designer support - do not modify/// the contents of this method with the code editor.
/// </summary>
private void InitializeComponent()
{
	this.DG = new System.Windows.Forms.DataGridView();
	this.txtID = new System.Windows.Forms.TextBox();
	this.txtEmployeeCode = new System.Windows.Forms.TextBox();
	this.labEmployeeCode = new System.Windows.Forms.Label();
	this.dtCurrentDate = new System.Windows.Forms.DateTimePicker();
	this.labCurrentDate = new System.Windows.Forms.Label();
	this.dtForMonth = new System.Windows.Forms.DateTimePicker();
	this.labForMonth = new System.Windows.Forms.Label();
	this.txtTotalDues = new System.Windows.Forms.TextBox();
	this.labTotalDues = new System.Windows.Forms.Label();
	this.txtOtherDues = new System.Windows.Forms.TextBox();
	this.labOtherDues = new System.Windows.Forms.Label();
	this.txtAdvanceDeduction = new System.Windows.Forms.TextBox();
	this.labAdvanceDeduction = new System.Windows.Forms.Label();
	this.txtTotalPaid = new System.Windows.Forms.TextBox();
	this.labTotalPaid = new System.Windows.Forms.Label();
	this.txtRemarks = new System.Windows.Forms.TextBox();
	this.labRemarks = new System.Windows.Forms.Label();
	this.groupBox1 = new System.Windows.Forms.GroupBox();
	this.btnNew = new System.Windows.Forms.Button();
	this.btnEdit = new System.Windows.Forms.Button();
	this.btnSave = new System.Windows.Forms.Button();
	this.btnDelete = new System.Windows.Forms.Button();
	this.btnSearch = new System.Windows.Forms.Button();
	this.txtEmployeeName = new System.Windows.Forms.TextBox();
	this.groupBox2 = new System.Windows.Forms.GroupBox();
	this.DGEmployee = new System.Windows.Forms.DataGridView();
	((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
	this.groupBox1.SuspendLayout();
	this.groupBox2.SuspendLayout();
	((System.ComponentModel.ISupportInitialize)(this.DGEmployee)).BeginInit();
	this.SuspendLayout();
	// 
	// DG
	// 
	this.DG.AllowUserToAddRows = false;
	this.DG.AllowUserToDeleteRows = false;
	this.DG.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
	this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
	this.DG.Dock = System.Windows.Forms.DockStyle.Fill;
	this.DG.Location = new System.Drawing.Point(3, 16);
	this.DG.MultiSelect = false;
	this.DG.Name = "DG";
	this.DG.ReadOnly = true;
	this.DG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
	this.DG.Size = new System.Drawing.Size(363, 500);
	this.DG.TabIndex = 1;
	this.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);
	// 
	// txtID
	// 
	this.txtID.Location = new System.Drawing.Point(417, 208);
	this.txtID.Name = "txtID";
	this.txtID.Size = new System.Drawing.Size(87, 20);
	this.txtID.TabIndex = 0;
	this.txtID.Text = "ID(10)";
	this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	this.txtID.Visible = false;
	// 
	// txtEmployeeCode
	// 
	this.txtEmployeeCode.Location = new System.Drawing.Point(66, 33);
	this.txtEmployeeCode.Name = "txtEmployeeCode";
	this.txtEmployeeCode.Size = new System.Drawing.Size(93, 20);
	this.txtEmployeeCode.TabIndex = 10;
	this.txtEmployeeCode.Text = "EmployeeCode(10)";
	this.txtEmployeeCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
	this.txtEmployeeCode.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtEmployeeCode_KeyUp);
	// 
	// labEmployeeCode
	// 
	this.labEmployeeCode.AutoSize = true;
	this.labEmployeeCode.Location = new System.Drawing.Point(7, 36);
	this.labEmployeeCode.Name = "labEmployeeCode";
	this.labEmployeeCode.Size = new System.Drawing.Size(53, 13);
	this.labEmployeeCode.TabIndex = 100;
	this.labEmployeeCode.Text = "Employee";
	// 
	// dtCurrentDate
	// 
	this.dtCurrentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
	this.dtCurrentDate.Location = new System.Drawing.Point(298, 59);
	this.dtCurrentDate.Name = "dtCurrentDate";
	this.dtCurrentDate.Size = new System.Drawing.Size(100, 20);
	this.dtCurrentDate.TabIndex = 20;
	// 
	// labCurrentDate
	// 
	this.labCurrentDate.AutoSize = true;
	this.labCurrentDate.Location = new System.Drawing.Point(228, 63);
	this.labCurrentDate.Name = "labCurrentDate";
	this.labCurrentDate.Size = new System.Drawing.Size(67, 13);
	this.labCurrentDate.TabIndex = 110;
	this.labCurrentDate.Text = "Current Date";
	// 
	// dtForMonth
	// 
	this.dtForMonth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
	this.dtForMonth.Location = new System.Drawing.Point(111, 59);
	this.dtForMonth.Name = "dtForMonth";
	this.dtForMonth.Size = new System.Drawing.Size(111, 20);
	this.dtForMonth.TabIndex = 30;
	// 
	// labForMonth
	// 
	this.labForMonth.AutoSize = true;
	this.labForMonth.Location = new System.Drawing.Point(7, 63);
	this.labForMonth.Name = "labForMonth";
	this.labForMonth.Size = new System.Drawing.Size(87, 13);
	this.labForMonth.TabIndex = 120;
	this.labForMonth.Text = "Salary For Month";
	// 
	// txtTotalDues
	// 
	this.txtTotalDues.Enabled = false;
	this.txtTotalDues.Location = new System.Drawing.Point(111, 85);
	this.txtTotalDues.Name = "txtTotalDues";
	this.txtTotalDues.Size = new System.Drawing.Size(111, 20);
	this.txtTotalDues.TabIndex = 40;
	this.txtTotalDues.Text = "TotalDues(53)";
	this.txtTotalDues.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	// 
	// labTotalDues
	// 
	this.labTotalDues.AutoSize = true;
	this.labTotalDues.Location = new System.Drawing.Point(8, 88);
	this.labTotalDues.Name = "labTotalDues";
	this.labTotalDues.Size = new System.Drawing.Size(59, 13);
	this.labTotalDues.TabIndex = 130;
	this.labTotalDues.Text = "Total Dues";
	// 
	// txtOtherDues
	// 
	this.txtOtherDues.Location = new System.Drawing.Point(298, 85);
	this.txtOtherDues.Name = "txtOtherDues";
	this.txtOtherDues.Size = new System.Drawing.Size(100, 20);
	this.txtOtherDues.TabIndex = 50;
	this.txtOtherDues.Text = "OtherDues(53)";
	this.txtOtherDues.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	this.txtOtherDues.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtEmployeeCode_KeyUp);
	// 
	// labOtherDues
	// 
	this.labOtherDues.AutoSize = true;
	this.labOtherDues.Location = new System.Drawing.Point(228, 88);
	this.labOtherDues.Name = "labOtherDues";
	this.labOtherDues.Size = new System.Drawing.Size(61, 13);
	this.labOtherDues.TabIndex = 140;
	this.labOtherDues.Text = "Other Dues";
	// 
	// txtAdvanceDeduction
	// 
	this.txtAdvanceDeduction.Location = new System.Drawing.Point(111, 111);
	this.txtAdvanceDeduction.Name = "txtAdvanceDeduction";
	this.txtAdvanceDeduction.Size = new System.Drawing.Size(111, 20);
	this.txtAdvanceDeduction.TabIndex = 60;
	this.txtAdvanceDeduction.Text = "AdvanceDeduction(53)";
	this.txtAdvanceDeduction.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	this.txtAdvanceDeduction.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtEmployeeCode_KeyUp);
	// 
	// labAdvanceDeduction
	// 
	this.labAdvanceDeduction.AutoSize = true;
	this.labAdvanceDeduction.Location = new System.Drawing.Point(7, 114);
	this.labAdvanceDeduction.Name = "labAdvanceDeduction";
	this.labAdvanceDeduction.Size = new System.Drawing.Size(102, 13);
	this.labAdvanceDeduction.TabIndex = 150;
	this.labAdvanceDeduction.Text = "Advance Deduction";
	// 
	// txtTotalPaid
	// 
	this.txtTotalPaid.Enabled = false;
	this.txtTotalPaid.Location = new System.Drawing.Point(298, 111);
	this.txtTotalPaid.Name = "txtTotalPaid";
	this.txtTotalPaid.Size = new System.Drawing.Size(100, 20);
	this.txtTotalPaid.TabIndex = 70;
	this.txtTotalPaid.Text = "TotalPaid(53)";
	this.txtTotalPaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	// 
	// labTotalPaid
	// 
	this.labTotalPaid.AutoSize = true;
	this.labTotalPaid.Location = new System.Drawing.Point(228, 114);
	this.labTotalPaid.Name = "labTotalPaid";
	this.labTotalPaid.Size = new System.Drawing.Size(55, 13);
	this.labTotalPaid.TabIndex = 160;
	this.labTotalPaid.Text = "Total Paid";
	// 
	// txtRemarks
	// 
	this.txtRemarks.Location = new System.Drawing.Point(62, 137);
	this.txtRemarks.Name = "txtRemarks";
	this.txtRemarks.Size = new System.Drawing.Size(336, 20);
	this.txtRemarks.TabIndex = 80;
	this.txtRemarks.Text = "Remarks(255)";
	// 
	// labRemarks
	// 
	this.labRemarks.AutoSize = true;
	this.labRemarks.Location = new System.Drawing.Point(7, 140);
	this.labRemarks.Name = "labRemarks";
	this.labRemarks.Size = new System.Drawing.Size(49, 13);
	this.labRemarks.TabIndex = 170;
	this.labRemarks.Text = "Remarks";
	// 
	// groupBox1
	// 
	this.groupBox1.Controls.Add(this.DG);
	this.groupBox1.Location = new System.Drawing.Point(411, 3);
	this.groupBox1.Name = "groupBox1";
	this.groupBox1.Size = new System.Drawing.Size(369, 519);
	this.groupBox1.TabIndex = 74;
	this.groupBox1.TabStop = false;
	// 
	// btnNew
	// 
	this.btnNew.Location = new System.Drawing.Point(3, 3);
	this.btnNew.Name = "btnNew";
	this.btnNew.Size = new System.Drawing.Size(75, 23);
	this.btnNew.TabIndex = 83;
	this.btnNew.Text = "&New";
	this.btnNew.UseVisualStyleBackColor = true;
	this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
	// 
	// btnEdit
	// 
	this.btnEdit.Location = new System.Drawing.Point(84, 3);
	this.btnEdit.Name = "btnEdit";
	this.btnEdit.Size = new System.Drawing.Size(75, 23);
	this.btnEdit.TabIndex = 83;
	this.btnEdit.Text = "&Edit";
	this.btnEdit.UseVisualStyleBackColor = true;
	this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
	// 
	// btnSave
	// 
	this.btnSave.Location = new System.Drawing.Point(165, 3);
	this.btnSave.Name = "btnSave";
	this.btnSave.Size = new System.Drawing.Size(75, 23);
	this.btnSave.TabIndex = 83;
	this.btnSave.Text = "&Save";
	this.btnSave.UseVisualStyleBackColor = true;
	this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
	// 
	// btnDelete
	// 
	this.btnDelete.Location = new System.Drawing.Point(246, 3);
	this.btnDelete.Name = "btnDelete";
	this.btnDelete.Size = new System.Drawing.Size(75, 23);
	this.btnDelete.TabIndex = 83;
	this.btnDelete.Text = "&Delete";
	this.btnDelete.UseVisualStyleBackColor = true;
	this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
	// 
	// btnSearch
	// 
	this.btnSearch.Location = new System.Drawing.Point(327, 3);
	this.btnSearch.Name = "btnSearch";
	this.btnSearch.Size = new System.Drawing.Size(75, 23);
	this.btnSearch.TabIndex = 84;
	this.btnSearch.Text = "Sea&rch";
	this.btnSearch.UseVisualStyleBackColor = true;
	this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
	// 
	// txtEmployeeName
	// 
	this.txtEmployeeName.Enabled = false;
	this.txtEmployeeName.Location = new System.Drawing.Point(165, 33);
	this.txtEmployeeName.Name = "txtEmployeeName";
	this.txtEmployeeName.Size = new System.Drawing.Size(233, 20);
	this.txtEmployeeName.TabIndex = 80;
	this.txtEmployeeName.Text = "DynamicField";
	// 
	// groupBox2
	// 
	this.groupBox2.Controls.Add(this.DGEmployee);
	this.groupBox2.Location = new System.Drawing.Point(12, 163);
	this.groupBox2.Name = "groupBox2";
	this.groupBox2.Size = new System.Drawing.Size(386, 359);
	this.groupBox2.TabIndex = 74;
	this.groupBox2.TabStop = false;
	// 
	// DGEmployee
	// 
	this.DGEmployee.AllowUserToAddRows = false;
	this.DGEmployee.AllowUserToDeleteRows = false;
	this.DGEmployee.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
	this.DGEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
	this.DGEmployee.Dock = System.Windows.Forms.DockStyle.Fill;
	this.DGEmployee.Location = new System.Drawing.Point(3, 16);
	this.DGEmployee.MultiSelect = false;
	this.DGEmployee.Name = "DGEmployee";
	this.DGEmployee.ReadOnly = true;
	this.DGEmployee.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
	this.DGEmployee.Size = new System.Drawing.Size(380, 340);
	this.DGEmployee.TabIndex = 1;
	this.DGEmployee.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGEmployee_CellClick);
	// 
	// frmSalaries
	// 
	this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
	this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
	this.ClientSize = new System.Drawing.Size(792, 566);
	this.Controls.Add(this.groupBox2);
	this.Controls.Add(this.groupBox1);
	this.Controls.Add(this.btnSearch);
	this.Controls.Add(this.btnDelete);
	this.Controls.Add(this.btnSave);
	this.Controls.Add(this.btnEdit);
	this.Controls.Add(this.btnNew);
	this.Controls.Add(this.txtID);
	this.Controls.Add(this.txtEmployeeCode);
	this.Controls.Add(this.labEmployeeCode);
	this.Controls.Add(this.dtCurrentDate);
	this.Controls.Add(this.labCurrentDate);
	this.Controls.Add(this.dtForMonth);
	this.Controls.Add(this.labForMonth);
	this.Controls.Add(this.txtTotalDues);
	this.Controls.Add(this.labTotalDues);
	this.Controls.Add(this.txtOtherDues);
	this.Controls.Add(this.labOtherDues);
	this.Controls.Add(this.txtAdvanceDeduction);
	this.Controls.Add(this.labAdvanceDeduction);
	this.Controls.Add(this.txtTotalPaid);
	this.Controls.Add(this.labTotalPaid);
	this.Controls.Add(this.txtEmployeeName);
	this.Controls.Add(this.txtRemarks);
	this.Controls.Add(this.labRemarks);
	this.Name = "frmSalaries";
	this.Text = "Salaries . . .";
	this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
	this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmSalaries_FormClosed);
	this.Load += new System.EventHandler(this.frmSalaries_Load);
	((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
	this.groupBox1.ResumeLayout(false);
	this.groupBox2.ResumeLayout(false);
	((System.ComponentModel.ISupportInitialize)(this.DGEmployee)).EndInit();
	this.ResumeLayout(false);
	this.PerformLayout();

}
#endregion
private System.Windows.Forms.DataGridView DG;
	private System.Windows.Forms.TextBox txtID;
private System.Windows.Forms.TextBox txtEmployeeCode;
private System.Windows.Forms.Label labEmployeeCode;
private System.Windows.Forms.DateTimePicker dtCurrentDate;
private System.Windows.Forms.Label labCurrentDate;
private System.Windows.Forms.DateTimePicker dtForMonth;
private System.Windows.Forms.Label labForMonth;
private System.Windows.Forms.TextBox txtTotalDues;
private System.Windows.Forms.Label labTotalDues;
private System.Windows.Forms.TextBox txtOtherDues;
private System.Windows.Forms.Label labOtherDues;
private System.Windows.Forms.TextBox txtAdvanceDeduction;
private System.Windows.Forms.Label labAdvanceDeduction;
private System.Windows.Forms.TextBox txtTotalPaid;
private System.Windows.Forms.Label labTotalPaid;
private System.Windows.Forms.TextBox txtRemarks;
private System.Windows.Forms.Label labRemarks;
private System.Windows.Forms.GroupBox groupBox1;
private System.Windows.Forms.Button btnNew;
private System.Windows.Forms.Button btnEdit;
private System.Windows.Forms.Button btnSave;
private System.Windows.Forms.Button btnDelete;
private System.Windows.Forms.Button btnSearch;
	private System.Windows.Forms.TextBox txtEmployeeName;
	private System.Windows.Forms.GroupBox groupBox2;
	private System.Windows.Forms.DataGridView DGEmployee;
}
}