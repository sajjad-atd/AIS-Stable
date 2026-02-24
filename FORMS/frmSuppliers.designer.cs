namespace AIS
{
public partial class frmSuppliers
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
    this.txtSupplierName = new System.Windows.Forms.TextBox();
    this.labSupplierName = new System.Windows.Forms.Label();
    this.txtCompanyName = new System.Windows.Forms.TextBox();
    this.labCompanyName = new System.Windows.Forms.Label();
    this.txtPhoneNo = new System.Windows.Forms.TextBox();
    this.labPhoneNo = new System.Windows.Forms.Label();
    this.txtMobileNo = new System.Windows.Forms.TextBox();
    this.labMobileNo = new System.Windows.Forms.Label();
    this.txtFAXNo = new System.Windows.Forms.TextBox();
    this.labFAXNo = new System.Windows.Forms.Label();
    this.txtPOBox = new System.Windows.Forms.TextBox();
    this.labPOBox = new System.Windows.Forms.Label();
    this.txtAddress = new System.Windows.Forms.TextBox();
    this.labAddress = new System.Windows.Forms.Label();
    this.groupBox1 = new System.Windows.Forms.GroupBox();
    this.menuStrip1 = new System.Windows.Forms.MenuStrip();
    this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
    this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
    this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
    this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
    this.searchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
    ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
    this.groupBox1.SuspendLayout();
    this.menuStrip1.SuspendLayout();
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
    this.DG.Size = new System.Drawing.Size(762, 393);
    this.DG.TabIndex = 0;
    this.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);
    // 
    // txtID
    // 
    this.txtID.Location = new System.Drawing.Point(95, 61);
    this.txtID.Name = "txtID";
    this.txtID.Size = new System.Drawing.Size(87, 20);
    this.txtID.TabIndex = 0;
    this.txtID.Text = "ID(10)";
    this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
    this.txtID.Visible = false;
    // 
    // txtSupplierName
    // 
    this.txtSupplierName.Location = new System.Drawing.Point(528, 32);
    this.txtSupplierName.Name = "txtSupplierName";
    this.txtSupplierName.Size = new System.Drawing.Size(249, 20);
    this.txtSupplierName.TabIndex = 3;
    this.txtSupplierName.Text = "SupplierName(50)";
    this.txtSupplierName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSupplierName_KeyUp);
    // 
    // labSupplierName
    // 
    this.labSupplierName.AutoSize = true;
    this.labSupplierName.Location = new System.Drawing.Point(442, 35);
    this.labSupplierName.Name = "labSupplierName";
    this.labSupplierName.Size = new System.Drawing.Size(80, 13);
    this.labSupplierName.TabIndex = 2;
    this.labSupplierName.Text = "Contact Person";
    // 
    // txtCompanyName
    // 
    this.txtCompanyName.Location = new System.Drawing.Point(95, 32);
    this.txtCompanyName.Name = "txtCompanyName";
    this.txtCompanyName.Size = new System.Drawing.Size(341, 20);
    this.txtCompanyName.TabIndex = 1;
    this.txtCompanyName.Text = "CompanyName(50)";
    this.txtCompanyName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtCompanyName_KeyUp);
    // 
    // labCompanyName
    // 
    this.labCompanyName.AutoSize = true;
    this.labCompanyName.Location = new System.Drawing.Point(7, 35);
    this.labCompanyName.Name = "labCompanyName";
    this.labCompanyName.Size = new System.Drawing.Size(82, 13);
    this.labCompanyName.TabIndex = 100;
    this.labCompanyName.Text = "Company Name";
    // 
    // txtPhoneNo
    // 
    this.txtPhoneNo.Location = new System.Drawing.Point(64, 58);
    this.txtPhoneNo.Name = "txtPhoneNo";
    this.txtPhoneNo.Size = new System.Drawing.Size(126, 20);
    this.txtPhoneNo.TabIndex = 4;
    this.txtPhoneNo.Text = "PhoneNo(20)";
    this.txtPhoneNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtPhoneNo_KeyUp);
    // 
    // labPhoneNo
    // 
    this.labPhoneNo.AutoSize = true;
    this.labPhoneNo.Location = new System.Drawing.Point(9, 61);
    this.labPhoneNo.Name = "labPhoneNo";
    this.labPhoneNo.Size = new System.Drawing.Size(55, 13);
    this.labPhoneNo.TabIndex = 110;
    this.labPhoneNo.Text = "Phone No";
    // 
    // txtMobileNo
    // 
    this.txtMobileNo.Location = new System.Drawing.Point(257, 58);
    this.txtMobileNo.Name = "txtMobileNo";
    this.txtMobileNo.Size = new System.Drawing.Size(149, 20);
    this.txtMobileNo.TabIndex = 5;
    this.txtMobileNo.Text = "MobileNo(20)";
    this.txtMobileNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtMobileNo_KeyUp);
    // 
    // labMobileNo
    // 
    this.labMobileNo.AutoSize = true;
    this.labMobileNo.Location = new System.Drawing.Point(196, 61);
    this.labMobileNo.Name = "labMobileNo";
    this.labMobileNo.Size = new System.Drawing.Size(55, 13);
    this.labMobileNo.TabIndex = 120;
    this.labMobileNo.Text = "Mobile No";
    // 
    // txtFAXNo
    // 
    this.txtFAXNo.Location = new System.Drawing.Point(462, 58);
    this.txtFAXNo.Name = "txtFAXNo";
    this.txtFAXNo.Size = new System.Drawing.Size(132, 20);
    this.txtFAXNo.TabIndex = 6;
    this.txtFAXNo.Text = "FAXNo(20)";
    this.txtFAXNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtFAXNo_KeyUp);
    // 
    // labFAXNo
    // 
    this.labFAXNo.AutoSize = true;
    this.labFAXNo.Location = new System.Drawing.Point(412, 61);
    this.labFAXNo.Name = "labFAXNo";
    this.labFAXNo.Size = new System.Drawing.Size(44, 13);
    this.labFAXNo.TabIndex = 130;
    this.labFAXNo.Text = "FAX No";
    // 
    // txtPOBox
    // 
    this.txtPOBox.Location = new System.Drawing.Point(666, 58);
    this.txtPOBox.Name = "txtPOBox";
    this.txtPOBox.Size = new System.Drawing.Size(111, 20);
    this.txtPOBox.TabIndex = 7;
    this.txtPOBox.Text = "POBox(20)";
    this.txtPOBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtPOBox_KeyUp);
    // 
    // labPOBox
    // 
    this.labPOBox.AutoSize = true;
    this.labPOBox.Location = new System.Drawing.Point(600, 61);
    this.labPOBox.Name = "labPOBox";
    this.labPOBox.Size = new System.Drawing.Size(60, 13);
    this.labPOBox.TabIndex = 140;
    this.labPOBox.Text = "PO Box No";
    // 
    // txtAddress
    // 
    this.txtAddress.Location = new System.Drawing.Point(64, 84);
    this.txtAddress.Name = "txtAddress";
    this.txtAddress.Size = new System.Drawing.Size(713, 20);
    this.txtAddress.TabIndex = 70;
    this.txtAddress.Text = "Address(200)";
    this.txtAddress.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAddress_KeyUp);
    // 
    // labAddress
    // 
    this.labAddress.AutoSize = true;
    this.labAddress.Location = new System.Drawing.Point(13, 87);
    this.labAddress.Name = "labAddress";
    this.labAddress.Size = new System.Drawing.Size(45, 13);
    this.labAddress.TabIndex = 150;
    this.labAddress.Text = "Address";
    // 
    // groupBox1
    // 
    this.groupBox1.Controls.Add(this.txtID);
    this.groupBox1.Controls.Add(this.DG);
    this.groupBox1.Location = new System.Drawing.Point(12, 110);
    this.groupBox1.Name = "groupBox1";
    this.groupBox1.Size = new System.Drawing.Size(768, 412);
    this.groupBox1.TabIndex = 74;
    this.groupBox1.TabStop = false;
    // 
    // menuStrip1
    // 
    this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.editToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.searchToolStripMenuItem});
    this.menuStrip1.Location = new System.Drawing.Point(0, 0);
    this.menuStrip1.Name = "menuStrip1";
    this.menuStrip1.Size = new System.Drawing.Size(792, 24);
    this.menuStrip1.TabIndex = 8;
    this.menuStrip1.Text = "menuStrip1";
    // 
    // newToolStripMenuItem
    // 
    this.newToolStripMenuItem.Name = "newToolStripMenuItem";
    this.newToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
    this.newToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
    this.newToolStripMenuItem.Text = "New";
    this.newToolStripMenuItem.Click += new System.EventHandler(this.btnNew_Click);
    // 
    // editToolStripMenuItem
    // 
    this.editToolStripMenuItem.Name = "editToolStripMenuItem";
    this.editToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
    this.editToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
    this.editToolStripMenuItem.Text = "Edit";
    this.editToolStripMenuItem.Click += new System.EventHandler(this.btnEdit_Click);
    // 
    // saveToolStripMenuItem
    // 
    this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
    this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
    this.saveToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
    this.saveToolStripMenuItem.Text = "Save";
    this.saveToolStripMenuItem.Click += new System.EventHandler(this.btnSave_Click);
    // 
    // deleteToolStripMenuItem
    // 
    this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
    this.deleteToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete)));
    this.deleteToolStripMenuItem.Size = new System.Drawing.Size(50, 20);
    this.deleteToolStripMenuItem.Text = "Delete";
    this.deleteToolStripMenuItem.Click += new System.EventHandler(this.btnDelete_Click);
    // 
    // searchToolStripMenuItem
    // 
    this.searchToolStripMenuItem.Name = "searchToolStripMenuItem";
    this.searchToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
    this.searchToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
    this.searchToolStripMenuItem.Text = "Find";
    this.searchToolStripMenuItem.Click += new System.EventHandler(this.btnSearch_Click);
    // 
    // frmSuppliers
    // 
    this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
    this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
    this.ClientSize = new System.Drawing.Size(792, 566);
    this.Controls.Add(this.groupBox1);
    this.Controls.Add(this.txtSupplierName);
    this.Controls.Add(this.labSupplierName);
    this.Controls.Add(this.txtCompanyName);
    this.Controls.Add(this.labCompanyName);
    this.Controls.Add(this.txtPhoneNo);
    this.Controls.Add(this.labPhoneNo);
    this.Controls.Add(this.txtMobileNo);
    this.Controls.Add(this.labMobileNo);
    this.Controls.Add(this.txtFAXNo);
    this.Controls.Add(this.labFAXNo);
    this.Controls.Add(this.txtPOBox);
    this.Controls.Add(this.labPOBox);
    this.Controls.Add(this.txtAddress);
    this.Controls.Add(this.labAddress);
    this.Controls.Add(this.menuStrip1);
    this.MainMenuStrip = this.menuStrip1;
    this.Name = "frmSuppliers";
    this.Text = "Suppliers . . .";
    this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
    this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmSuppliers_FormClosed);
    this.Load += new System.EventHandler(this.frmSuppliers_Load);
    ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
    this.groupBox1.ResumeLayout(false);
    this.groupBox1.PerformLayout();
    this.menuStrip1.ResumeLayout(false);
    this.menuStrip1.PerformLayout();
    this.ResumeLayout(false);
    this.PerformLayout();

}
#endregion
private System.Windows.Forms.DataGridView DG;
    private System.Windows.Forms.TextBox txtID;
private System.Windows.Forms.TextBox txtSupplierName;
private System.Windows.Forms.Label labSupplierName;
private System.Windows.Forms.TextBox txtCompanyName;
private System.Windows.Forms.Label labCompanyName;
private System.Windows.Forms.TextBox txtPhoneNo;
private System.Windows.Forms.Label labPhoneNo;
private System.Windows.Forms.TextBox txtMobileNo;
private System.Windows.Forms.Label labMobileNo;
private System.Windows.Forms.TextBox txtFAXNo;
private System.Windows.Forms.Label labFAXNo;
private System.Windows.Forms.TextBox txtPOBox;
private System.Windows.Forms.Label labPOBox;
private System.Windows.Forms.TextBox txtAddress;
private System.Windows.Forms.Label labAddress;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem searchToolStripMenuItem;
}
}