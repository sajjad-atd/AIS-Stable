namespace AIS
{
public partial class frmEmployee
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
	this.txtEmpNo = new System.Windows.Forms.TextBox();
	this.labEmpNo = new System.Windows.Forms.Label();
	this.txtPassportNo = new System.Windows.Forms.TextBox();
	this.labPassportNo = new System.Windows.Forms.Label();
	this.txtName = new System.Windows.Forms.TextBox();
	this.labName = new System.Windows.Forms.Label();
	this.txtNationality = new System.Windows.Forms.TextBox();
	this.labNationality = new System.Windows.Forms.Label();
	this.dtDOB = new System.Windows.Forms.DateTimePicker();
	this.labDOB = new System.Windows.Forms.Label();
	this.txtNICNo = new System.Windows.Forms.TextBox();
	this.labNICNo = new System.Windows.Forms.Label();
	this.txtPOB = new System.Windows.Forms.TextBox();
	this.labPOB = new System.Windows.Forms.Label();
	this.txtFName = new System.Windows.Forms.TextBox();
	this.labFName = new System.Windows.Forms.Label();
	this.dtPassportIssueDate = new System.Windows.Forms.DateTimePicker();
	this.labPassportIssueDate = new System.Windows.Forms.Label();
	this.dtPassportExpiryDate = new System.Windows.Forms.DateTimePicker();
	this.labPassportExpiryDate = new System.Windows.Forms.Label();
	this.txtProfession = new System.Windows.Forms.TextBox();
	this.labProfession = new System.Windows.Forms.Label();
	this.dtVisaIssueDate = new System.Windows.Forms.DateTimePicker();
	this.labVisaIssueDate = new System.Windows.Forms.Label();
	this.dtVisaExpiryDate = new System.Windows.Forms.DateTimePicker();
	this.labVisaExpiryDate = new System.Windows.Forms.Label();
	this.txtVisaStatus = new System.Windows.Forms.TextBox();
	this.labVisaStatus = new System.Windows.Forms.Label();
	this.txtBasicPay = new System.Windows.Forms.TextBox();
	this.labBasicPay = new System.Windows.Forms.Label();
	this.txtAccommodation = new System.Windows.Forms.TextBox();
	this.labAccommodation = new System.Windows.Forms.Label();
	this.txtTransportation = new System.Windows.Forms.TextBox();
	this.labTransportation = new System.Windows.Forms.Label();
	this.txtOtherAllowances = new System.Windows.Forms.TextBox();
	this.labOtherAllowances = new System.Windows.Forms.Label();
	this.groupBox1 = new System.Windows.Forms.GroupBox();
	this.btnNew = new System.Windows.Forms.Button();
	this.btnEdit = new System.Windows.Forms.Button();
	this.btnSave = new System.Windows.Forms.Button();
	this.btnDelete = new System.Windows.Forms.Button();
	this.btnSearch = new System.Windows.Forms.Button();
	((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
	this.groupBox1.SuspendLayout();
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
	this.DG.Size = new System.Drawing.Size(447, 500);
	this.DG.TabIndex = 1;
	this.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);
	// 
	// txtEmpNo
	// 
	this.txtEmpNo.Location = new System.Drawing.Point(108, 26);
	this.txtEmpNo.Name = "txtEmpNo";
	this.txtEmpNo.Size = new System.Drawing.Size(87, 20);
	this.txtEmpNo.TabIndex = 0;
	this.txtEmpNo.Text = "EmpNo(10)";
	this.txtEmpNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	// 
	// labEmpNo
	// 
	this.labEmpNo.AutoSize = true;
	this.labEmpNo.Location = new System.Drawing.Point(7, 26);
	this.labEmpNo.Name = "labEmpNo";
	this.labEmpNo.Size = new System.Drawing.Size(42, 13);
	this.labEmpNo.TabIndex = 180;
	this.labEmpNo.Text = "EmpNo";
	// 
	// txtPassportNo
	// 
	this.txtPassportNo.Location = new System.Drawing.Point(108, 52);
	this.txtPassportNo.Name = "txtPassportNo";
	this.txtPassportNo.Size = new System.Drawing.Size(111, 20);
	this.txtPassportNo.TabIndex = 10;
	this.txtPassportNo.Text = "PassportNo(255)";
	// 
	// labPassportNo
	// 
	this.labPassportNo.AutoSize = true;
	this.labPassportNo.Location = new System.Drawing.Point(7, 52);
	this.labPassportNo.Name = "labPassportNo";
	this.labPassportNo.Size = new System.Drawing.Size(62, 13);
	this.labPassportNo.TabIndex = 190;
	this.labPassportNo.Text = "PassportNo";
	// 
	// txtName
	// 
	this.txtName.Location = new System.Drawing.Point(108, 78);
	this.txtName.Name = "txtName";
	this.txtName.Size = new System.Drawing.Size(111, 20);
	this.txtName.TabIndex = 20;
	this.txtName.Text = "Name(255)";
	// 
	// labName
	// 
	this.labName.AutoSize = true;
	this.labName.Location = new System.Drawing.Point(7, 78);
	this.labName.Name = "labName";
	this.labName.Size = new System.Drawing.Size(35, 13);
	this.labName.TabIndex = 200;
	this.labName.Text = "Name";
	// 
	// txtNationality
	// 
	this.txtNationality.Location = new System.Drawing.Point(108, 104);
	this.txtNationality.Name = "txtNationality";
	this.txtNationality.Size = new System.Drawing.Size(111, 20);
	this.txtNationality.TabIndex = 30;
	this.txtNationality.Text = "Nationality(255)";
	// 
	// labNationality
	// 
	this.labNationality.AutoSize = true;
	this.labNationality.Location = new System.Drawing.Point(7, 104);
	this.labNationality.Name = "labNationality";
	this.labNationality.Size = new System.Drawing.Size(56, 13);
	this.labNationality.TabIndex = 210;
	this.labNationality.Text = "Nationality";
	// 
	// dtDOB
	// 
	this.dtDOB.Format = System.Windows.Forms.DateTimePickerFormat.Short;
	this.dtDOB.Location = new System.Drawing.Point(108, 130);
	this.dtDOB.Name = "dtDOB";
	this.dtDOB.Size = new System.Drawing.Size(100, 20);
	this.dtDOB.TabIndex = 40;
	// 
	// labDOB
	// 
	this.labDOB.AutoSize = true;
	this.labDOB.Location = new System.Drawing.Point(7, 130);
	this.labDOB.Name = "labDOB";
	this.labDOB.Size = new System.Drawing.Size(30, 13);
	this.labDOB.TabIndex = 220;
	this.labDOB.Text = "DOB";
	// 
	// txtNICNo
	// 
	this.txtNICNo.Location = new System.Drawing.Point(108, 156);
	this.txtNICNo.Name = "txtNICNo";
	this.txtNICNo.Size = new System.Drawing.Size(111, 20);
	this.txtNICNo.TabIndex = 50;
	this.txtNICNo.Text = "NICNo(255)";
	// 
	// labNICNo
	// 
	this.labNICNo.AutoSize = true;
	this.labNICNo.Location = new System.Drawing.Point(7, 156);
	this.labNICNo.Name = "labNICNo";
	this.labNICNo.Size = new System.Drawing.Size(39, 13);
	this.labNICNo.TabIndex = 230;
	this.labNICNo.Text = "NICNo";
	// 
	// txtPOB
	// 
	this.txtPOB.Location = new System.Drawing.Point(108, 182);
	this.txtPOB.Name = "txtPOB";
	this.txtPOB.Size = new System.Drawing.Size(111, 20);
	this.txtPOB.TabIndex = 60;
	this.txtPOB.Text = "POB(255)";
	// 
	// labPOB
	// 
	this.labPOB.AutoSize = true;
	this.labPOB.Location = new System.Drawing.Point(7, 182);
	this.labPOB.Name = "labPOB";
	this.labPOB.Size = new System.Drawing.Size(29, 13);
	this.labPOB.TabIndex = 240;
	this.labPOB.Text = "POB";
	// 
	// txtFName
	// 
	this.txtFName.Location = new System.Drawing.Point(108, 208);
	this.txtFName.Name = "txtFName";
	this.txtFName.Size = new System.Drawing.Size(111, 20);
	this.txtFName.TabIndex = 70;
	this.txtFName.Text = "FName(255)";
	// 
	// labFName
	// 
	this.labFName.AutoSize = true;
	this.labFName.Location = new System.Drawing.Point(7, 208);
	this.labFName.Name = "labFName";
	this.labFName.Size = new System.Drawing.Size(41, 13);
	this.labFName.TabIndex = 250;
	this.labFName.Text = "FName";
	// 
	// dtPassportIssueDate
	// 
	this.dtPassportIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
	this.dtPassportIssueDate.Location = new System.Drawing.Point(108, 234);
	this.dtPassportIssueDate.Name = "dtPassportIssueDate";
	this.dtPassportIssueDate.Size = new System.Drawing.Size(100, 20);
	this.dtPassportIssueDate.TabIndex = 80;
	// 
	// labPassportIssueDate
	// 
	this.labPassportIssueDate.AutoSize = true;
	this.labPassportIssueDate.Location = new System.Drawing.Point(7, 234);
	this.labPassportIssueDate.Name = "labPassportIssueDate";
	this.labPassportIssueDate.Size = new System.Drawing.Size(96, 13);
	this.labPassportIssueDate.TabIndex = 260;
	this.labPassportIssueDate.Text = "PassportIssueDate";
	// 
	// dtPassportExpiryDate
	// 
	this.dtPassportExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
	this.dtPassportExpiryDate.Location = new System.Drawing.Point(108, 260);
	this.dtPassportExpiryDate.Name = "dtPassportExpiryDate";
	this.dtPassportExpiryDate.Size = new System.Drawing.Size(100, 20);
	this.dtPassportExpiryDate.TabIndex = 90;
	// 
	// labPassportExpiryDate
	// 
	this.labPassportExpiryDate.AutoSize = true;
	this.labPassportExpiryDate.Location = new System.Drawing.Point(7, 260);
	this.labPassportExpiryDate.Name = "labPassportExpiryDate";
	this.labPassportExpiryDate.Size = new System.Drawing.Size(99, 13);
	this.labPassportExpiryDate.TabIndex = 270;
	this.labPassportExpiryDate.Text = "PassportExpiryDate";
	// 
	// txtProfession
	// 
	this.txtProfession.Location = new System.Drawing.Point(108, 286);
	this.txtProfession.Name = "txtProfession";
	this.txtProfession.Size = new System.Drawing.Size(111, 20);
	this.txtProfession.TabIndex = 100;
	this.txtProfession.Text = "Profession(255)";
	// 
	// labProfession
	// 
	this.labProfession.AutoSize = true;
	this.labProfession.Location = new System.Drawing.Point(7, 286);
	this.labProfession.Name = "labProfession";
	this.labProfession.Size = new System.Drawing.Size(56, 13);
	this.labProfession.TabIndex = 280;
	this.labProfession.Text = "Profession";
	// 
	// dtVisaIssueDate
	// 
	this.dtVisaIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
	this.dtVisaIssueDate.Location = new System.Drawing.Point(108, 312);
	this.dtVisaIssueDate.Name = "dtVisaIssueDate";
	this.dtVisaIssueDate.Size = new System.Drawing.Size(100, 20);
	this.dtVisaIssueDate.TabIndex = 110;
	// 
	// labVisaIssueDate
	// 
	this.labVisaIssueDate.AutoSize = true;
	this.labVisaIssueDate.Location = new System.Drawing.Point(7, 312);
	this.labVisaIssueDate.Name = "labVisaIssueDate";
	this.labVisaIssueDate.Size = new System.Drawing.Size(75, 13);
	this.labVisaIssueDate.TabIndex = 290;
	this.labVisaIssueDate.Text = "VisaIssueDate";
	// 
	// dtVisaExpiryDate
	// 
	this.dtVisaExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
	this.dtVisaExpiryDate.Location = new System.Drawing.Point(108, 338);
	this.dtVisaExpiryDate.Name = "dtVisaExpiryDate";
	this.dtVisaExpiryDate.Size = new System.Drawing.Size(100, 20);
	this.dtVisaExpiryDate.TabIndex = 120;
	// 
	// labVisaExpiryDate
	// 
	this.labVisaExpiryDate.AutoSize = true;
	this.labVisaExpiryDate.Location = new System.Drawing.Point(7, 338);
	this.labVisaExpiryDate.Name = "labVisaExpiryDate";
	this.labVisaExpiryDate.Size = new System.Drawing.Size(78, 13);
	this.labVisaExpiryDate.TabIndex = 300;
	this.labVisaExpiryDate.Text = "VisaExpiryDate";
	// 
	// txtVisaStatus
	// 
	this.txtVisaStatus.Location = new System.Drawing.Point(108, 364);
	this.txtVisaStatus.Name = "txtVisaStatus";
	this.txtVisaStatus.Size = new System.Drawing.Size(111, 20);
	this.txtVisaStatus.TabIndex = 130;
	this.txtVisaStatus.Text = "VisaStatus(255)";
	// 
	// labVisaStatus
	// 
	this.labVisaStatus.AutoSize = true;
	this.labVisaStatus.Location = new System.Drawing.Point(7, 364);
	this.labVisaStatus.Name = "labVisaStatus";
	this.labVisaStatus.Size = new System.Drawing.Size(57, 13);
	this.labVisaStatus.TabIndex = 310;
	this.labVisaStatus.Text = "VisaStatus";
	// 
	// txtBasicPay
	// 
	this.txtBasicPay.Location = new System.Drawing.Point(108, 390);
	this.txtBasicPay.Name = "txtBasicPay";
	this.txtBasicPay.Size = new System.Drawing.Size(87, 20);
	this.txtBasicPay.TabIndex = 140;
	this.txtBasicPay.Text = "BasicPay(53)";
	this.txtBasicPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	// 
	// labBasicPay
	// 
	this.labBasicPay.AutoSize = true;
	this.labBasicPay.Location = new System.Drawing.Point(7, 390);
	this.labBasicPay.Name = "labBasicPay";
	this.labBasicPay.Size = new System.Drawing.Size(51, 13);
	this.labBasicPay.TabIndex = 320;
	this.labBasicPay.Text = "BasicPay";
	// 
	// txtAccommodation
	// 
	this.txtAccommodation.Location = new System.Drawing.Point(108, 416);
	this.txtAccommodation.Name = "txtAccommodation";
	this.txtAccommodation.Size = new System.Drawing.Size(87, 20);
	this.txtAccommodation.TabIndex = 150;
	this.txtAccommodation.Text = "Accommodation(53)";
	this.txtAccommodation.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	// 
	// labAccommodation
	// 
	this.labAccommodation.AutoSize = true;
	this.labAccommodation.Location = new System.Drawing.Point(7, 416);
	this.labAccommodation.Name = "labAccommodation";
	this.labAccommodation.Size = new System.Drawing.Size(83, 13);
	this.labAccommodation.TabIndex = 330;
	this.labAccommodation.Text = "Accommodation";
	// 
	// txtTransportation
	// 
	this.txtTransportation.Location = new System.Drawing.Point(108, 442);
	this.txtTransportation.Name = "txtTransportation";
	this.txtTransportation.Size = new System.Drawing.Size(87, 20);
	this.txtTransportation.TabIndex = 160;
	this.txtTransportation.Text = "Transportation(53)";
	this.txtTransportation.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	// 
	// labTransportation
	// 
	this.labTransportation.AutoSize = true;
	this.labTransportation.Location = new System.Drawing.Point(7, 442);
	this.labTransportation.Name = "labTransportation";
	this.labTransportation.Size = new System.Drawing.Size(75, 13);
	this.labTransportation.TabIndex = 340;
	this.labTransportation.Text = "Transportation";
	// 
	// txtOtherAllowances
	// 
	this.txtOtherAllowances.Location = new System.Drawing.Point(108, 468);
	this.txtOtherAllowances.Name = "txtOtherAllowances";
	this.txtOtherAllowances.Size = new System.Drawing.Size(87, 20);
	this.txtOtherAllowances.TabIndex = 170;
	this.txtOtherAllowances.Text = "OtherAllowances(53)";
	this.txtOtherAllowances.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	// 
	// labOtherAllowances
	// 
	this.labOtherAllowances.AutoSize = true;
	this.labOtherAllowances.Location = new System.Drawing.Point(7, 468);
	this.labOtherAllowances.Name = "labOtherAllowances";
	this.labOtherAllowances.Size = new System.Drawing.Size(87, 13);
	this.labOtherAllowances.TabIndex = 350;
	this.labOtherAllowances.Text = "OtherAllowances";
	// 
	// groupBox1
	// 
	this.groupBox1.Controls.Add(this.DG);
	this.groupBox1.Location = new System.Drawing.Point(327, 3);
	this.groupBox1.Name = "groupBox1";
	this.groupBox1.Size = new System.Drawing.Size(453, 519);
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
	this.btnSearch.Location = new System.Drawing.Point(246, 32);
	this.btnSearch.Name = "btnSearch";
	this.btnSearch.Size = new System.Drawing.Size(75, 23);
	this.btnSearch.TabIndex = 84;
	this.btnSearch.Text = "Sea&rch";
	this.btnSearch.UseVisualStyleBackColor = true;
	this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
	// 
	// frmEmployee
	// 
	this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
	this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
	this.ClientSize = new System.Drawing.Size(792, 566);
	this.Controls.Add(this.groupBox1);
	this.Controls.Add(this.btnSearch);
	this.Controls.Add(this.btnDelete);
	this.Controls.Add(this.btnSave);
	this.Controls.Add(this.btnEdit);
	this.Controls.Add(this.btnNew);
	this.Controls.Add(this.txtEmpNo);
	this.Controls.Add(this.labEmpNo);
	this.Controls.Add(this.txtPassportNo);
	this.Controls.Add(this.labPassportNo);
	this.Controls.Add(this.txtName);
	this.Controls.Add(this.labName);
	this.Controls.Add(this.txtNationality);
	this.Controls.Add(this.labNationality);
	this.Controls.Add(this.dtDOB);
	this.Controls.Add(this.labDOB);
	this.Controls.Add(this.txtNICNo);
	this.Controls.Add(this.labNICNo);
	this.Controls.Add(this.txtPOB);
	this.Controls.Add(this.labPOB);
	this.Controls.Add(this.txtFName);
	this.Controls.Add(this.labFName);
	this.Controls.Add(this.dtPassportIssueDate);
	this.Controls.Add(this.labPassportIssueDate);
	this.Controls.Add(this.dtPassportExpiryDate);
	this.Controls.Add(this.labPassportExpiryDate);
	this.Controls.Add(this.txtProfession);
	this.Controls.Add(this.labProfession);
	this.Controls.Add(this.dtVisaIssueDate);
	this.Controls.Add(this.labVisaIssueDate);
	this.Controls.Add(this.dtVisaExpiryDate);
	this.Controls.Add(this.labVisaExpiryDate);
	this.Controls.Add(this.txtVisaStatus);
	this.Controls.Add(this.labVisaStatus);
	this.Controls.Add(this.txtBasicPay);
	this.Controls.Add(this.labBasicPay);
	this.Controls.Add(this.txtAccommodation);
	this.Controls.Add(this.labAccommodation);
	this.Controls.Add(this.txtTransportation);
	this.Controls.Add(this.labTransportation);
	this.Controls.Add(this.txtOtherAllowances);
	this.Controls.Add(this.labOtherAllowances);
	this.Name = "frmEmployee";
	this.Text = "Employee . . .";
	this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
	this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmEmployee_FormClosed);
	this.Load += new System.EventHandler(this.frmEmployee_Load);
	((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
	this.groupBox1.ResumeLayout(false);
	this.ResumeLayout(false);
	this.PerformLayout();

}
#endregion
private System.Windows.Forms.DataGridView DG;
private System.Windows.Forms.TextBox txtEmpNo;
private System.Windows.Forms.Label labEmpNo;
private System.Windows.Forms.TextBox txtPassportNo;
private System.Windows.Forms.Label labPassportNo;
private System.Windows.Forms.TextBox txtName;
private System.Windows.Forms.Label labName;
private System.Windows.Forms.TextBox txtNationality;
private System.Windows.Forms.Label labNationality;
private System.Windows.Forms.DateTimePicker dtDOB;
private System.Windows.Forms.Label labDOB;
private System.Windows.Forms.TextBox txtNICNo;
private System.Windows.Forms.Label labNICNo;
private System.Windows.Forms.TextBox txtPOB;
private System.Windows.Forms.Label labPOB;
private System.Windows.Forms.TextBox txtFName;
private System.Windows.Forms.Label labFName;
private System.Windows.Forms.DateTimePicker dtPassportIssueDate;
private System.Windows.Forms.Label labPassportIssueDate;
private System.Windows.Forms.DateTimePicker dtPassportExpiryDate;
private System.Windows.Forms.Label labPassportExpiryDate;
private System.Windows.Forms.TextBox txtProfession;
private System.Windows.Forms.Label labProfession;
private System.Windows.Forms.DateTimePicker dtVisaIssueDate;
private System.Windows.Forms.Label labVisaIssueDate;
private System.Windows.Forms.DateTimePicker dtVisaExpiryDate;
private System.Windows.Forms.Label labVisaExpiryDate;
private System.Windows.Forms.TextBox txtVisaStatus;
private System.Windows.Forms.Label labVisaStatus;
private System.Windows.Forms.TextBox txtBasicPay;
private System.Windows.Forms.Label labBasicPay;
private System.Windows.Forms.TextBox txtAccommodation;
private System.Windows.Forms.Label labAccommodation;
private System.Windows.Forms.TextBox txtTransportation;
private System.Windows.Forms.Label labTransportation;
private System.Windows.Forms.TextBox txtOtherAllowances;
private System.Windows.Forms.Label labOtherAllowances;
private System.Windows.Forms.GroupBox groupBox1;
private System.Windows.Forms.Button btnNew;
private System.Windows.Forms.Button btnEdit;
private System.Windows.Forms.Button btnSave;
private System.Windows.Forms.Button btnDelete;
private System.Windows.Forms.Button btnSearch;
}
}