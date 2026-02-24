namespace AIS
{
partial class frmChequeBook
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
	System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChequeBook));
	this.DG = new System.Windows.Forms.DataGridView();
	this.txtID = new System.Windows.Forms.TextBox();
	this.txtBank = new System.Windows.Forms.TextBox();
	this.labBank = new System.Windows.Forms.Label();
	this.txtBranch = new System.Windows.Forms.TextBox();
	this.labBranch = new System.Windows.Forms.Label();
	this.txtACNo = new System.Windows.Forms.TextBox();
	this.labACNo = new System.Windows.Forms.Label();
	this.dtDate = new System.Windows.Forms.DateTimePicker();
	this.labDate = new System.Windows.Forms.Label();
	this.txtChequeNo = new System.Windows.Forms.TextBox();
	this.labChequeNo = new System.Windows.Forms.Label();
	this.txtAmount = new System.Windows.Forms.TextBox();
	this.labAmount = new System.Windows.Forms.Label();
	this.txtIssuedBy = new System.Windows.Forms.TextBox();
	this.labIssuedBy = new System.Windows.Forms.Label();
	this.groupBox1 = new System.Windows.Forms.GroupBox();
	this.DGBank = new System.Windows.Forms.DataGridView();
	this.DGBranch = new System.Windows.Forms.DataGridView();
	this.DGIssuedBy = new System.Windows.Forms.DataGridView();
	this.label1 = new System.Windows.Forms.Label();
	this.txtPaidTo = new System.Windows.Forms.TextBox();
	this.labPDC = new System.Windows.Forms.Label();
	this.DGPaidTo = new System.Windows.Forms.DataGridView();
	this.toolStrip1 = new System.Windows.Forms.ToolStrip();
	this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
	this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
	this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
	this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
	this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
	this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
	this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
	this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
	this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
	this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
	this.menuStrip1 = new System.Windows.Forms.MenuStrip();
	this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
	this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
	this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
	this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
	this.findToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
	this.label2 = new System.Windows.Forms.Label();
	this.txtDescription = new System.Windows.Forms.TextBox();
	this.chkClear = new System.Windows.Forms.CheckBox();
	this.groupBox2 = new System.Windows.Forms.GroupBox();
	this.radCleared = new System.Windows.Forms.RadioButton();
	this.radPending = new System.Windows.Forms.RadioButton();
	this.radAll = new System.Windows.Forms.RadioButton();
	this.DGAccount = new System.Windows.Forms.DataGridView();
	((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
	this.groupBox1.SuspendLayout();
	((System.ComponentModel.ISupportInitialize)(this.DGBank)).BeginInit();
	((System.ComponentModel.ISupportInitialize)(this.DGBranch)).BeginInit();
	((System.ComponentModel.ISupportInitialize)(this.DGIssuedBy)).BeginInit();
	((System.ComponentModel.ISupportInitialize)(this.DGPaidTo)).BeginInit();
	this.toolStrip1.SuspendLayout();
	this.menuStrip1.SuspendLayout();
	this.groupBox2.SuspendLayout();
	((System.ComponentModel.ISupportInitialize)(this.DGAccount)).BeginInit();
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
	this.DG.Size = new System.Drawing.Size(764, 320);
	this.DG.TabIndex = 0;
	this.DG.Enter += new System.EventHandler(this.DG_Enter);
	this.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);
	// 
	// txtID
	// 
	this.txtID.Location = new System.Drawing.Point(611, 60);
	this.txtID.Name = "txtID";
	this.txtID.Size = new System.Drawing.Size(87, 20);
	this.txtID.TabIndex = 0;
	this.txtID.Text = "ID(10)";
	this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	this.txtID.Visible = false;
	// 
	// txtBank
	// 
	this.txtBank.Location = new System.Drawing.Point(66, 52);
	this.txtBank.MaxLength = 49;
	this.txtBank.Name = "txtBank";
	this.txtBank.Size = new System.Drawing.Size(309, 20);
	this.txtBank.TabIndex = 0;
	this.txtBank.Text = "Bank(255)";
	this.txtBank.Enter += new System.EventHandler(this.txtBank_Enter);
	this.txtBank.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtBank_KeyUp);
	// 
	// labBank
	// 
	this.labBank.AutoSize = true;
	this.labBank.Location = new System.Drawing.Point(7, 56);
	this.labBank.Name = "labBank";
	this.labBank.Size = new System.Drawing.Size(32, 13);
	this.labBank.TabIndex = 90;
	this.labBank.Text = "Bank";
	// 
	// txtBranch
	// 
	this.txtBranch.Location = new System.Drawing.Point(451, 52);
	this.txtBranch.MaxLength = 50;
	this.txtBranch.Name = "txtBranch";
	this.txtBranch.Size = new System.Drawing.Size(324, 20);
	this.txtBranch.TabIndex = 1;
	this.txtBranch.Text = "Branch(255)";
	this.txtBranch.Enter += new System.EventHandler(this.txtBranch_Enter);
	this.txtBranch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtBranch_KeyUp);
	// 
	// labBranch
	// 
	this.labBranch.AutoSize = true;
	this.labBranch.Location = new System.Drawing.Point(397, 55);
	this.labBranch.Name = "labBranch";
	this.labBranch.Size = new System.Drawing.Size(41, 13);
	this.labBranch.TabIndex = 100;
	this.labBranch.Text = "Branch";
	// 
	// txtACNo
	// 
	this.txtACNo.Location = new System.Drawing.Point(451, 79);
	this.txtACNo.Name = "txtACNo";
	this.txtACNo.Size = new System.Drawing.Size(140, 20);
	this.txtACNo.TabIndex = 3;
	this.txtACNo.Text = "ACNo(255)";
	this.txtACNo.Enter += new System.EventHandler(this.txtACNo_Enter);
	this.txtACNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtACNo_KeyUp);
	// 
	// labACNo
	// 
	this.labACNo.AutoSize = true;
	this.labACNo.Location = new System.Drawing.Point(397, 81);
	this.labACNo.Name = "labACNo";
	this.labACNo.Size = new System.Drawing.Size(47, 13);
	this.labACNo.TabIndex = 110;
	this.labACNo.Text = "Account";
	// 
	// dtDate
	// 
	this.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
	this.dtDate.Location = new System.Drawing.Point(451, 104);
	this.dtDate.Name = "dtDate";
	this.dtDate.Size = new System.Drawing.Size(100, 20);
	this.dtDate.TabIndex = 6;
	this.dtDate.Enter += new System.EventHandler(this.dtDate_Enter);
	this.dtDate.ValueChanged += new System.EventHandler(this.dtDate_ValueChanged);
	this.dtDate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dtDate_KeyUp);
	// 
	// labDate
	// 
	this.labDate.AutoSize = true;
	this.labDate.Location = new System.Drawing.Point(397, 108);
	this.labDate.Name = "labDate";
	this.labDate.Size = new System.Drawing.Size(30, 13);
	this.labDate.TabIndex = 120;
	this.labDate.Text = "Date";
	// 
	// txtChequeNo
	// 
	this.txtChequeNo.Location = new System.Drawing.Point(664, 78);
	this.txtChequeNo.Name = "txtChequeNo";
	this.txtChequeNo.Size = new System.Drawing.Size(111, 20);
	this.txtChequeNo.TabIndex = 4;
	this.txtChequeNo.Text = "ChequeNo(255)";
	this.txtChequeNo.Enter += new System.EventHandler(this.txtChequeNo_Enter);
	this.txtChequeNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtChequeNo_KeyUp);
	// 
	// labChequeNo
	// 
	this.labChequeNo.AutoSize = true;
	this.labChequeNo.Location = new System.Drawing.Point(597, 82);
	this.labChequeNo.Name = "labChequeNo";
	this.labChequeNo.Size = new System.Drawing.Size(61, 13);
	this.labChequeNo.TabIndex = 130;
	this.labChequeNo.Text = "Cheque No";
	// 
	// txtAmount
	// 
	this.txtAmount.Location = new System.Drawing.Point(66, 131);
	this.txtAmount.Name = "txtAmount";
	this.txtAmount.Size = new System.Drawing.Size(105, 20);
	this.txtAmount.TabIndex = 7;
	this.txtAmount.Text = "Amount(53)";
	this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
	this.txtAmount.Enter += new System.EventHandler(this.txtAmount_Enter);
	this.txtAmount.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount_KeyUp);
	// 
	// labAmount
	// 
	this.labAmount.AutoSize = true;
	this.labAmount.Location = new System.Drawing.Point(7, 134);
	this.labAmount.Name = "labAmount";
	this.labAmount.Size = new System.Drawing.Size(43, 13);
	this.labAmount.TabIndex = 140;
	this.labAmount.Text = "Amount";
	// 
	// txtIssuedBy
	// 
	this.txtIssuedBy.Location = new System.Drawing.Point(65, 105);
	this.txtIssuedBy.Name = "txtIssuedBy";
	this.txtIssuedBy.Size = new System.Drawing.Size(310, 20);
	this.txtIssuedBy.TabIndex = 5;
	this.txtIssuedBy.Text = "IssuedBy(255)";
	this.txtIssuedBy.Enter += new System.EventHandler(this.txtIssuedBy_Enter);
	this.txtIssuedBy.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtIssuedBy_KeyUp);
	// 
	// labIssuedBy
	// 
	this.labIssuedBy.AutoSize = true;
	this.labIssuedBy.Location = new System.Drawing.Point(7, 108);
	this.labIssuedBy.Name = "labIssuedBy";
	this.labIssuedBy.Size = new System.Drawing.Size(53, 13);
	this.labIssuedBy.TabIndex = 150;
	this.labIssuedBy.Text = "Issued By";
	// 
	// groupBox1
	// 
	this.groupBox1.Controls.Add(this.DG);
	this.groupBox1.Controls.Add(this.txtID);
	this.groupBox1.Location = new System.Drawing.Point(10, 198);
	this.groupBox1.Name = "groupBox1";
	this.groupBox1.Size = new System.Drawing.Size(770, 339);
	this.groupBox1.TabIndex = 8;
	this.groupBox1.TabStop = false;
	// 
	// DGBank
	// 
	this.DGBank.AllowUserToAddRows = false;
	this.DGBank.AllowUserToDeleteRows = false;
	this.DGBank.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
	this.DGBank.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
	this.DGBank.Location = new System.Drawing.Point(66, 72);
	this.DGBank.Name = "DGBank";
	this.DGBank.ReadOnly = true;
	this.DGBank.Size = new System.Drawing.Size(309, 95);
	this.DGBank.TabIndex = 152;
	this.DGBank.Visible = false;
	this.DGBank.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DGBank_KeyDown);
	// 
	// DGBranch
	// 
	this.DGBranch.AllowUserToAddRows = false;
	this.DGBranch.AllowUserToDeleteRows = false;
	this.DGBranch.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
	this.DGBranch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
	this.DGBranch.Location = new System.Drawing.Point(451, 72);
	this.DGBranch.Name = "DGBranch";
	this.DGBranch.ReadOnly = true;
	this.DGBranch.Size = new System.Drawing.Size(324, 95);
	this.DGBranch.TabIndex = 152;
	this.DGBranch.Visible = false;
	this.DGBranch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DGBranch_KeyDown);
	// 
	// DGIssuedBy
	// 
	this.DGIssuedBy.AllowUserToAddRows = false;
	this.DGIssuedBy.AllowUserToDeleteRows = false;
	this.DGIssuedBy.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
	this.DGIssuedBy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
	this.DGIssuedBy.Location = new System.Drawing.Point(66, 125);
	this.DGIssuedBy.Name = "DGIssuedBy";
	this.DGIssuedBy.ReadOnly = true;
	this.DGIssuedBy.Size = new System.Drawing.Size(309, 129);
	this.DGIssuedBy.TabIndex = 152;
	this.DGIssuedBy.Visible = false;
	this.DGIssuedBy.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DGIssuedBy_KeyDown);
	// 
	// label1
	// 
	this.label1.AutoSize = true;
	this.label1.Location = new System.Drawing.Point(7, 82);
	this.label1.Name = "label1";
	this.label1.Size = new System.Drawing.Size(44, 13);
	this.label1.TabIndex = 90;
	this.label1.Text = "Paid To";
	// 
	// txtPaidTo
	// 
	this.txtPaidTo.Location = new System.Drawing.Point(66, 78);
	this.txtPaidTo.MaxLength = 49;
	this.txtPaidTo.Name = "txtPaidTo";
	this.txtPaidTo.Size = new System.Drawing.Size(309, 20);
	this.txtPaidTo.TabIndex = 2;
	this.txtPaidTo.Text = "PaidTo(255)";
	this.txtPaidTo.Enter += new System.EventHandler(this.txtPaidTo_Enter);
	this.txtPaidTo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtPaidTo_KeyUp);
	// 
	// labPDC
	// 
	this.labPDC.AutoSize = true;
	this.labPDC.Location = new System.Drawing.Point(557, 108);
	this.labPDC.Name = "labPDC";
	this.labPDC.Size = new System.Drawing.Size(0, 13);
	this.labPDC.TabIndex = 140;
	// 
	// DGPaidTo
	// 
	this.DGPaidTo.AllowUserToAddRows = false;
	this.DGPaidTo.AllowUserToDeleteRows = false;
	this.DGPaidTo.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
	this.DGPaidTo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
	this.DGPaidTo.Location = new System.Drawing.Point(66, 97);
	this.DGPaidTo.Name = "DGPaidTo";
	this.DGPaidTo.ReadOnly = true;
	this.DGPaidTo.Size = new System.Drawing.Size(309, 95);
	this.DGPaidTo.TabIndex = 152;
	this.DGPaidTo.Visible = false;
	this.DGPaidTo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DGPaidTo_KeyDown);
	// 
	// toolStrip1
	// 
	this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripSeparator1,
            this.toolStripButton2,
            this.toolStripSeparator2,
            this.toolStripButton3,
            this.toolStripSeparator3,
            this.toolStripButton4,
            this.toolStripSeparator4,
            this.toolStripButton5,
            this.toolStripSeparator5});
	this.toolStrip1.Location = new System.Drawing.Point(0, 0);
	this.toolStrip1.Name = "toolStrip1";
	this.toolStrip1.Size = new System.Drawing.Size(792, 25);
	this.toolStrip1.TabIndex = 832;
	this.toolStrip1.Text = "toolStrip1";
	// 
	// toolStripButton1
	// 
	this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
	this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
	this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
	this.toolStripButton1.Name = "toolStripButton1";
	this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
	this.toolStripButton1.Text = "toolStripButton1";
	this.toolStripButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
	this.toolStripButton1.ToolTipText = "New";
	this.toolStripButton1.Click += new System.EventHandler(this.btnNew_Click);
	// 
	// toolStripSeparator1
	// 
	this.toolStripSeparator1.Name = "toolStripSeparator1";
	this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
	// 
	// toolStripButton2
	// 
	this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
	this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
	this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
	this.toolStripButton2.Name = "toolStripButton2";
	this.toolStripButton2.Size = new System.Drawing.Size(23, 22);
	this.toolStripButton2.Text = "toolStripButton2";
	this.toolStripButton2.ToolTipText = "Edit";
	this.toolStripButton2.Click += new System.EventHandler(this.btnEdit_Click);
	// 
	// toolStripSeparator2
	// 
	this.toolStripSeparator2.Name = "toolStripSeparator2";
	this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
	// 
	// toolStripButton3
	// 
	this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
	this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
	this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
	this.toolStripButton3.Name = "toolStripButton3";
	this.toolStripButton3.Size = new System.Drawing.Size(23, 22);
	this.toolStripButton3.Text = "toolStripButton3";
	this.toolStripButton3.ToolTipText = "Save";
	this.toolStripButton3.Click += new System.EventHandler(this.btnSave_Click);
	// 
	// toolStripSeparator3
	// 
	this.toolStripSeparator3.Name = "toolStripSeparator3";
	this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
	// 
	// toolStripButton4
	// 
	this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
	this.toolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton4.Image")));
	this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
	this.toolStripButton4.Name = "toolStripButton4";
	this.toolStripButton4.Size = new System.Drawing.Size(23, 22);
	this.toolStripButton4.Text = "toolStripButton4";
	this.toolStripButton4.ToolTipText = "Delete";
	this.toolStripButton4.Click += new System.EventHandler(this.btnDelete_Click);
	// 
	// toolStripSeparator4
	// 
	this.toolStripSeparator4.Name = "toolStripSeparator4";
	this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
	// 
	// toolStripButton5
	// 
	this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
	this.toolStripButton5.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton5.Image")));
	this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
	this.toolStripButton5.Name = "toolStripButton5";
	this.toolStripButton5.Size = new System.Drawing.Size(23, 22);
	this.toolStripButton5.Text = "toolStripButton5";
	this.toolStripButton5.ToolTipText = "Find";
	this.toolStripButton5.Click += new System.EventHandler(this.btnSearch_Click);
	// 
	// toolStripSeparator5
	// 
	this.toolStripSeparator5.Name = "toolStripSeparator5";
	this.toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
	// 
	// menuStrip1
	// 
	this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.editToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.findToolStripMenuItem});
	this.menuStrip1.Location = new System.Drawing.Point(0, 25);
	this.menuStrip1.Name = "menuStrip1";
	this.menuStrip1.Size = new System.Drawing.Size(792, 24);
	this.menuStrip1.TabIndex = 833;
	this.menuStrip1.Text = "menuStrip1";
	this.menuStrip1.Visible = false;
	// 
	// newToolStripMenuItem
	// 
	this.newToolStripMenuItem.Name = "newToolStripMenuItem";
	this.newToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
	this.newToolStripMenuItem.Size = new System.Drawing.Size(40, 20);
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
	this.saveToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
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
	// findToolStripMenuItem
	// 
	this.findToolStripMenuItem.Name = "findToolStripMenuItem";
	this.findToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
	this.findToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
	this.findToolStripMenuItem.Text = "Find";
	this.findToolStripMenuItem.Click += new System.EventHandler(this.btnSearch_Click);
	// 
	// label2
	// 
	this.label2.AutoSize = true;
	this.label2.Location = new System.Drawing.Point(177, 134);
	this.label2.Name = "label2";
	this.label2.Size = new System.Drawing.Size(60, 13);
	this.label2.TabIndex = 90;
	this.label2.Text = "Description";
	// 
	// txtDescription
	// 
	this.txtDescription.Location = new System.Drawing.Point(243, 130);
	this.txtDescription.MaxLength = 49;
	this.txtDescription.Name = "txtDescription";
	this.txtDescription.Size = new System.Drawing.Size(532, 20);
	this.txtDescription.TabIndex = 0;
	this.txtDescription.Text = "Description(255)";
	this.txtDescription.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDescription_KeyUp);
	// 
	// chkClear
	// 
	this.chkClear.AutoSize = true;
	this.chkClear.Location = new System.Drawing.Point(539, 170);
	this.chkClear.Name = "chkClear";
	this.chkClear.Size = new System.Drawing.Size(50, 17);
	this.chkClear.TabIndex = 834;
	this.chkClear.Text = "C&lear";
	this.chkClear.UseVisualStyleBackColor = true;
	this.chkClear.KeyUp += new System.Windows.Forms.KeyEventHandler(this.chkClear_KeyUp);
	// 
	// groupBox2
	// 
	this.groupBox2.Controls.Add(this.radCleared);
	this.groupBox2.Controls.Add(this.radPending);
	this.groupBox2.Controls.Add(this.radAll);
	this.groupBox2.Location = new System.Drawing.Point(595, 158);
	this.groupBox2.Name = "groupBox2";
	this.groupBox2.Size = new System.Drawing.Size(185, 34);
	this.groupBox2.TabIndex = 835;
	this.groupBox2.TabStop = false;
	// 
	// radCleared
	// 
	this.radCleared.AutoSize = true;
	this.radCleared.Location = new System.Drawing.Point(118, 11);
	this.radCleared.Name = "radCleared";
	this.radCleared.Size = new System.Drawing.Size(61, 17);
	this.radCleared.TabIndex = 0;
	this.radCleared.Text = "&Cleared";
	this.radCleared.UseVisualStyleBackColor = true;
	this.radCleared.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
	// 
	// radPending
	// 
	this.radPending.AutoSize = true;
	this.radPending.Checked = true;
	this.radPending.Location = new System.Drawing.Point(48, 11);
	this.radPending.Name = "radPending";
	this.radPending.Size = new System.Drawing.Size(64, 17);
	this.radPending.TabIndex = 0;
	this.radPending.TabStop = true;
	this.radPending.Text = "&Pending";
	this.radPending.UseVisualStyleBackColor = true;
	this.radPending.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
	// 
	// radAll
	// 
	this.radAll.AutoSize = true;
	this.radAll.Location = new System.Drawing.Point(6, 11);
	this.radAll.Name = "radAll";
	this.radAll.Size = new System.Drawing.Size(36, 17);
	this.radAll.TabIndex = 0;
	this.radAll.Text = "&All";
	this.radAll.UseVisualStyleBackColor = true;
	this.radAll.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
	// 
	// DGAccount
	// 
	this.DGAccount.AllowUserToAddRows = false;
	this.DGAccount.AllowUserToDeleteRows = false;
	this.DGAccount.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
	this.DGAccount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
	this.DGAccount.Location = new System.Drawing.Point(450, 97);
	this.DGAccount.Name = "DGAccount";
	this.DGAccount.ReadOnly = true;
	this.DGAccount.Size = new System.Drawing.Size(139, 111);
	this.DGAccount.TabIndex = 152;
	this.DGAccount.Visible = false;
	this.DGAccount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DGAccount_KeyDown);
	// 
	// frmChequeBook
	// 
	this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
	this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
	this.ClientSize = new System.Drawing.Size(792, 566);
	this.Controls.Add(this.DGAccount);
	this.Controls.Add(this.DGIssuedBy);
	this.Controls.Add(this.DGPaidTo);
	this.Controls.Add(this.DGBank);
	this.Controls.Add(this.DGBranch);
	this.Controls.Add(this.chkClear);
	this.Controls.Add(this.menuStrip1);
	this.Controls.Add(this.toolStrip1);
	this.Controls.Add(this.groupBox1);
	this.Controls.Add(this.txtPaidTo);
	this.Controls.Add(this.label1);
	this.Controls.Add(this.txtDescription);
	this.Controls.Add(this.label2);
	this.Controls.Add(this.txtBank);
	this.Controls.Add(this.labBank);
	this.Controls.Add(this.txtBranch);
	this.Controls.Add(this.labBranch);
	this.Controls.Add(this.txtACNo);
	this.Controls.Add(this.labACNo);
	this.Controls.Add(this.labDate);
	this.Controls.Add(this.txtChequeNo);
	this.Controls.Add(this.labChequeNo);
	this.Controls.Add(this.txtAmount);
	this.Controls.Add(this.labPDC);
	this.Controls.Add(this.labAmount);
	this.Controls.Add(this.txtIssuedBy);
	this.Controls.Add(this.labIssuedBy);
	this.Controls.Add(this.dtDate);
	this.Controls.Add(this.groupBox2);
	this.Name = "frmChequeBook";
	this.Text = "Cheque Book . . .";
	this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
	this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmChequeBook_FormClosed);
	this.Load += new System.EventHandler(this.frmChequeBook_Load);
	((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
	this.groupBox1.ResumeLayout(false);
	this.groupBox1.PerformLayout();
	((System.ComponentModel.ISupportInitialize)(this.DGBank)).EndInit();
	((System.ComponentModel.ISupportInitialize)(this.DGBranch)).EndInit();
	((System.ComponentModel.ISupportInitialize)(this.DGIssuedBy)).EndInit();
	((System.ComponentModel.ISupportInitialize)(this.DGPaidTo)).EndInit();
	this.toolStrip1.ResumeLayout(false);
	this.toolStrip1.PerformLayout();
	this.menuStrip1.ResumeLayout(false);
	this.menuStrip1.PerformLayout();
	this.groupBox2.ResumeLayout(false);
	this.groupBox2.PerformLayout();
	((System.ComponentModel.ISupportInitialize)(this.DGAccount)).EndInit();
	this.ResumeLayout(false);
	this.PerformLayout();

}
#endregion
private System.Windows.Forms.DataGridView DG;
    private System.Windows.Forms.TextBox txtID;
private System.Windows.Forms.TextBox txtBank;
private System.Windows.Forms.Label labBank;
private System.Windows.Forms.TextBox txtBranch;
private System.Windows.Forms.Label labBranch;
private System.Windows.Forms.TextBox txtACNo;
private System.Windows.Forms.Label labACNo;
private System.Windows.Forms.DateTimePicker dtDate;
private System.Windows.Forms.Label labDate;
private System.Windows.Forms.TextBox txtChequeNo;
private System.Windows.Forms.Label labChequeNo;
private System.Windows.Forms.TextBox txtAmount;
private System.Windows.Forms.Label labAmount;
private System.Windows.Forms.TextBox txtIssuedBy;
private System.Windows.Forms.Label labIssuedBy;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.DataGridView DGBank;
    private System.Windows.Forms.DataGridView DGBranch;
    private System.Windows.Forms.DataGridView DGIssuedBy;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox txtPaidTo;
    private System.Windows.Forms.Label labPDC;
    private System.Windows.Forms.DataGridView DGPaidTo;
    private System.Windows.Forms.ToolStrip toolStrip1;
    private System.Windows.Forms.ToolStripButton toolStripButton1;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripButton toolStripButton2;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    private System.Windows.Forms.ToolStripButton toolStripButton3;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
    private System.Windows.Forms.ToolStripButton toolStripButton4;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    private System.Windows.Forms.ToolStripButton toolStripButton5;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem findToolStripMenuItem;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox txtDescription;
    private System.Windows.Forms.CheckBox chkClear;
    private System.Windows.Forms.GroupBox groupBox2;
    private System.Windows.Forms.RadioButton radCleared;
    private System.Windows.Forms.RadioButton radPending;
	private System.Windows.Forms.RadioButton radAll;
	private System.Windows.Forms.DataGridView DGAccount;
}
}