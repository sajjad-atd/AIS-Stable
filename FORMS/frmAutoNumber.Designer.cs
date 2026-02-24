namespace uid=sa;password=sa;Database=AIS1
{
public partial class frmAutoNumber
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
this.labID = new System.Windows.Forms.Label();
this.dtS_Date = new System.Windows.Forms.DateTimePicker();
this.labS_Date = new System.Windows.Forms.Label();
this.dtE_Date = new System.Windows.Forms.DateTimePicker();
this.labE_Date = new System.Windows.Forms.Label();
this.txtMaxValue = new System.Windows.Forms.TextBox();
this.labMaxValue = new System.Windows.Forms.Label();
this.txtFieldName = new System.Windows.Forms.TextBox();
this.labFieldName = new System.Windows.Forms.Label();
this.txtTableName = new System.Windows.Forms.TextBox();
this.labTableName = new System.Windows.Forms.Label();
this.txtConditionalField = new System.Windows.Forms.TextBox();
this.labConditionalField = new System.Windows.Forms.Label();
this.groupBox1 = new System.Windows.Forms.GroupBox();
this.btnNew = new System.Windows.Forms.Button();
this.btnEdit = new System.Windows.Forms.Button();
this.btnSave = new System.Windows.Forms.Button();
this.btnDelete = new System.Windows.Forms.Button();
this.btnSearch = new System.Windows.Forms.Button();
((System.ComponentModel.ISupportInitialize)
(this.DG)).BeginInit();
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
 // txtID
//
 this.txtID.Location = new System.Drawing.Point(51, 26 + 32);
this.txtID.Name = "txtID";
this.txtID.Size = new System.Drawing.Size(87, 20);
this.txtID.TabIndex = 00;
this.txtID.Text = "ID(10)";
this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
//
 // labID
//
 this.labID.AutoSize = true;
this.labID.Location = new System.Drawing.Point(7, 26 + 29);
this.labID.Name = "ID";
this.labID.Size = new System.Drawing.Size(46, 13);
this.labID.TabIndex = 70;
this.labID.Text = "ID";
//
 // dtS_Date
//
this.dtS_Date.Format = System.Windows.Forms.DateTimePickerFormat.Short;
this.dtS_Date.Location = new System.Drawing.Point(51, 52 + 32);
this.dtS_Date.Name = "dtS_Date";
this.dtS_Date.Size = new System.Drawing.Size(100, 20);
this.dtS_Date.TabIndex = 10;
//
 // labS_Date
//
 this.labS_Date.AutoSize = true;
this.labS_Date.Location = new System.Drawing.Point(7, 52 + 29);
this.labS_Date.Name = "S_Date";
this.labS_Date.Size = new System.Drawing.Size(46, 13);
this.labS_Date.TabIndex = 80;
this.labS_Date.Text = "S_Date";
//
 // dtE_Date
//
this.dtE_Date.Format = System.Windows.Forms.DateTimePickerFormat.Short;
this.dtE_Date.Location = new System.Drawing.Point(51, 78 + 32);
this.dtE_Date.Name = "dtE_Date";
this.dtE_Date.Size = new System.Drawing.Size(100, 20);
this.dtE_Date.TabIndex = 20;
//
 // labE_Date
//
 this.labE_Date.AutoSize = true;
this.labE_Date.Location = new System.Drawing.Point(7, 78 + 29);
this.labE_Date.Name = "E_Date";
this.labE_Date.Size = new System.Drawing.Size(46, 13);
this.labE_Date.TabIndex = 90;
this.labE_Date.Text = "E_Date";
//
 // txtMaxValue
//
 this.txtMaxValue.Location = new System.Drawing.Point(51, 104 + 32);
this.txtMaxValue.Name = "txtMaxValue";
this.txtMaxValue.Size = new System.Drawing.Size(87, 20);
this.txtMaxValue.TabIndex = 30;
this.txtMaxValue.Text = "MaxValue(10)";
this.txtMaxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
//
 // labMaxValue
//
 this.labMaxValue.AutoSize = true;
this.labMaxValue.Location = new System.Drawing.Point(7, 104 + 29);
this.labMaxValue.Name = "MaxValue";
this.labMaxValue.Size = new System.Drawing.Size(46, 13);
this.labMaxValue.TabIndex = 100;
this.labMaxValue.Text = "MaxValue";
//
 // txtFieldName
//
 this.txtFieldName.Location = new System.Drawing.Point(51, 130 + 32);
this.txtFieldName.Name = "txtFieldName";
this.txtFieldName.Size = new System.Drawing.Size(111, 20);
this.txtFieldName.TabIndex = 40;
this.txtFieldName.Text = "FieldName(50)";
//
 // labFieldName
//
 this.labFieldName.AutoSize = true;
this.labFieldName.Location = new System.Drawing.Point(7, 130 + 29);
this.labFieldName.Name = "FieldName";
this.labFieldName.Size = new System.Drawing.Size(46, 13);
this.labFieldName.TabIndex = 110;
this.labFieldName.Text = "FieldName";
//
 // txtTableName
//
 this.txtTableName.Location = new System.Drawing.Point(51, 156 + 32);
this.txtTableName.Name = "txtTableName";
this.txtTableName.Size = new System.Drawing.Size(111, 20);
this.txtTableName.TabIndex = 50;
this.txtTableName.Text = "TableName(50)";
//
 // labTableName
//
 this.labTableName.AutoSize = true;
this.labTableName.Location = new System.Drawing.Point(7, 156 + 29);
this.labTableName.Name = "TableName";
this.labTableName.Size = new System.Drawing.Size(46, 13);
this.labTableName.TabIndex = 120;
this.labTableName.Text = "TableName";
//
 // txtConditionalField
//
 this.txtConditionalField.Location = new System.Drawing.Point(51, 182 + 32);
this.txtConditionalField.Name = "txtConditionalField";
this.txtConditionalField.Size = new System.Drawing.Size(111, 20);
this.txtConditionalField.TabIndex = 60;
this.txtConditionalField.Text = "ConditionalField(50)";
//
 // labConditionalField
//
 this.labConditionalField.AutoSize = true;
this.labConditionalField.Location = new System.Drawing.Point(7, 182 + 29);
this.labConditionalField.Name = "ConditionalField";
this.labConditionalField.Size = new System.Drawing.Size(46, 13);
this.labConditionalField.TabIndex = 130;
this.labConditionalField.Text = "ConditionalField";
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
this.btnSearch.Location = new System.Drawing.Point(246, 32);this.btnSearch.Name = "btnSearch";this.btnSearch.Size = new System.Drawing.Size(75, 23);this.btnSearch.TabIndex = 84;this.btnSearch.Text = "Sea&rch";this.btnSearch.UseVisualStyleBackColor = true;this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);//
 // frmAutoNumber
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
this.Controls.Add(this.txtID);
this.Controls.Add(this.labID);
this.Controls.Add(this.dtS_Date);
this.Controls.Add(this.labS_Date);
this.Controls.Add(this.dtE_Date);
this.Controls.Add(this.labE_Date);
this.Controls.Add(this.txtMaxValue);
this.Controls.Add(this.labMaxValue);
this.Controls.Add(this.txtFieldName);
this.Controls.Add(this.labFieldName);
this.Controls.Add(this.txtTableName);
this.Controls.Add(this.labTableName);
this.Controls.Add(this.txtConditionalField);
this.Controls.Add(this.labConditionalField);
this.Name = "frmAutoNumber";
this.Text = "AutoNumber . . .";
this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmAutoNumber_FormClosed);
this.Load += new System.EventHandler(this.frmAutoNumber_Load);
((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
this.groupBox1.ResumeLayout(false);
this.ResumeLayout(false);
this.PerformLayout();
this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

}
#endregion
private System.Windows.Forms.DataGridView DG;
private System.Windows.Forms.TextBox txtID;
private System.Windows.Forms.Label labID;
private System.Windows.Forms.DateTimePicker dtS_Date;
private System.Windows.Forms.Label labS_Date;
private System.Windows.Forms.DateTimePicker dtE_Date;
private System.Windows.Forms.Label labE_Date;
private System.Windows.Forms.TextBox txtMaxValue;
private System.Windows.Forms.Label labMaxValue;
private System.Windows.Forms.TextBox txtFieldName;
private System.Windows.Forms.Label labFieldName;
private System.Windows.Forms.TextBox txtTableName;
private System.Windows.Forms.Label labTableName;
private System.Windows.Forms.TextBox txtConditionalField;
private System.Windows.Forms.Label labConditionalField;
private System.Windows.Forms.GroupBox groupBox1;
private System.Windows.Forms.Button btnNew;
private System.Windows.Forms.Button btnEdit;
private System.Windows.Forms.Button btnSave;
private System.Windows.Forms.Button btnDelete;
private System.Windows.Forms.Button btnSearch;
}
}