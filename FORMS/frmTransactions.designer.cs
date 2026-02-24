namespace AIS

{
partial class frmTransactions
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTransactions));
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtDebit = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.labDescription = new System.Windows.Forms.Label();
            this.dtCurrentDate = new System.Windows.Forms.DateTimePicker();
            this.labCurrentDate = new System.Windows.Forms.Label();
            this.labID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtHAcc = new System.Windows.Forms.MaskedTextBox();
            this.txtSAcc = new System.Windows.Forms.MaskedTextBox();
            this.txtAccNo = new System.Windows.Forms.MaskedTextBox();
            this.txtAccName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCredit = new System.Windows.Forms.TextBox();
            this.DG = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTCredit = new System.Windows.Forms.TextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton6 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton8 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.txtTDebit = new System.Windows.Forms.TextBox();
            this.txtVoucherNo = new System.Windows.Forms.TextBox();
            this.DGVouchers = new System.Windows.Forms.DataGridView();
            this.txtHName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.lblPostBy = new System.Windows.Forms.Label();
            this.txtPostBy = new System.Windows.Forms.TextBox();
            this.DGAccount = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.shortcutsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.autoInsertCashAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVouchers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGAccount)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(426, 304);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(87, 20);
            this.txtID.TabIndex = 0;
            this.txtID.Text = "ID(10)";
            this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtID.Visible = false;
            // 
            // txtDebit
            // 
            this.txtDebit.Location = new System.Drawing.Point(331, 95);
            this.txtDebit.Name = "txtDebit";
            this.txtDebit.Size = new System.Drawing.Size(91, 20);
            this.txtDebit.TabIndex = 7;
            this.txtDebit.Text = "0.0";
            this.txtDebit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDebit.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDebit_KeyUp);
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(70, 70);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(489, 20);
            this.txtDescription.TabIndex = 2;
            this.txtDescription.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDescription_KeyUp);
            // 
            // labDescription
            // 
            this.labDescription.AutoSize = true;
            this.labDescription.Location = new System.Drawing.Point(7, 70);
            this.labDescription.Name = "labDescription";
            this.labDescription.Size = new System.Drawing.Size(60, 13);
            this.labDescription.TabIndex = 130;
            this.labDescription.Text = "Description";
            // 
            // dtCurrentDate
            // 
            this.dtCurrentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtCurrentDate.Location = new System.Drawing.Point(459, 43);
            this.dtCurrentDate.Name = "dtCurrentDate";
            this.dtCurrentDate.Size = new System.Drawing.Size(100, 20);
            this.dtCurrentDate.TabIndex = 1;
            this.dtCurrentDate.ValueChanged += new System.EventHandler(this.dtCurrentDate_ValueChanged);
            this.dtCurrentDate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dtCurrentDate_KeyUp);
            // 
            // labCurrentDate
            // 
            this.labCurrentDate.AutoSize = true;
            this.labCurrentDate.Location = new System.Drawing.Point(423, 47);
            this.labCurrentDate.Name = "labCurrentDate";
            this.labCurrentDate.Size = new System.Drawing.Size(30, 13);
            this.labCurrentDate.TabIndex = 150;
            this.labCurrentDate.Text = "Date";
            // 
            // labID
            // 
            this.labID.AutoSize = true;
            this.labID.Location = new System.Drawing.Point(195, 46);
            this.labID.Name = "labID";
            this.labID.Size = new System.Drawing.Size(57, 13);
            this.labID.TabIndex = 80;
            this.labID.Text = "Voucher #";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 120;
            this.label1.Text = "Account";
            // 
            // txtHAcc
            // 
            this.txtHAcc.Location = new System.Drawing.Point(70, 95);
            this.txtHAcc.Mask = frmMain.AccountMask;
            this.txtHAcc.Name = "txtHAcc";
            this.txtHAcc.Size = new System.Drawing.Size(27, 20);
            this.txtHAcc.TabIndex = 3;
            this.txtHAcc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHAcc.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtHAcc_MouseClick);
            this.txtHAcc.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtHAcc_KeyUp);
            // 
            // txtSAcc
            // 
            this.txtSAcc.Location = new System.Drawing.Point(103, 95);
            this.txtSAcc.Mask = frmMain.AccountMask;
            this.txtSAcc.Name = "txtSAcc";
            this.txtSAcc.Size = new System.Drawing.Size(27, 20);
            this.txtSAcc.TabIndex = 4;
            this.txtSAcc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSAcc.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtSAcc_MouseClick);
            this.txtSAcc.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSAcc_KeyUp);
            // 
            // txtAccNo
            // 
            this.txtAccNo.Location = new System.Drawing.Point(134, 95);
            this.txtAccNo.Mask = frmMain.AccountMask;
            this.txtAccNo.Name = "txtAccNo";
            this.txtAccNo.Size = new System.Drawing.Size(27, 20);
            this.txtAccNo.TabIndex = 5;
            this.txtAccNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAccNo.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtAccNo_MouseClick);
            this.txtAccNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccNo_KeyUp);
            // 
            // txtAccName
            // 
            this.txtAccName.Location = new System.Drawing.Point(167, 95);
            this.txtAccName.Name = "txtAccName";
            this.txtAccName.Size = new System.Drawing.Size(118, 20);
            this.txtAccName.TabIndex = 6;
            this.txtAccName.Enter += new System.EventHandler(this.txtAccName_Enter);
            this.txtAccName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccName_KeyUp);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(291, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 13);
            this.label2.TabIndex = 130;
            this.label2.Text = "Debit";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(428, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 130;
            this.label3.Text = "Credit";
            // 
            // txtCredit
            // 
            this.txtCredit.Location = new System.Drawing.Point(468, 95);
            this.txtCredit.Name = "txtCredit";
            this.txtCredit.Size = new System.Drawing.Size(91, 20);
            this.txtCredit.TabIndex = 8;
            this.txtCredit.Text = "0.0";
            this.txtCredit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCredit.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtCredit_KeyUp);
            // 
            // DG
            // 
            this.DG.AllowUserToAddRows = false;
            this.DG.AllowUserToDeleteRows = false;
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Location = new System.Drawing.Point(12, 121);
            this.DG.MultiSelect = false;
            this.DG.Name = "DG";
            this.DG.ReadOnly = true;
            this.DG.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.DG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DG.Size = new System.Drawing.Size(547, 282);
            this.DG.TabIndex = 10;
            this.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(291, 406);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 130;
            this.label4.Text = "TOTAL";
            // 
            // txtTCredit
            // 
            this.txtTCredit.Location = new System.Drawing.Point(444, 403);
            this.txtTCredit.Name = "txtTCredit";
            this.txtTCredit.ReadOnly = true;
            this.txtTCredit.Size = new System.Drawing.Size(99, 20);
            this.txtTCredit.TabIndex = 40;
            this.txtTCredit.Text = "0";
            this.txtTCredit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator5,
            this.toolStripButton5,
            this.toolStripSeparator7,
            this.toolStripButton6,
            this.toolStripSeparator9,
            this.toolStripButton8,
            this.toolStripSeparator6,
            this.toolStripButton1,
            this.toolStripSeparator1,
            this.toolStripSeparator2,
            this.toolStripButton2});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(792, 25);
            this.toolStrip1.TabIndex = 153;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton5.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton5.Image")));
            this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton5.Text = "toolStripButton5";
            this.toolStripButton5.ToolTipText = "New Voucher";
            this.toolStripButton5.Click += new System.EventHandler(this.btnNewVoucher_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton6
            // 
            this.toolStripButton6.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton6.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton6.Image")));
            this.toolStripButton6.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton6.Name = "toolStripButton6";
            this.toolStripButton6.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton6.Text = "toolStripButton6";
            this.toolStripButton6.ToolTipText = "Save Voucher";
            this.toolStripButton6.Click += new System.EventHandler(this.btnSaveVoucher_Click);
            // 
            // toolStripSeparator9
            // 
            this.toolStripSeparator9.Name = "toolStripSeparator9";
            this.toolStripSeparator9.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton8
            // 
            this.toolStripButton8.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton8.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton8.Image")));
            this.toolStripButton8.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton8.Name = "toolStripButton8";
            this.toolStripButton8.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton8.Text = "toolStripButton8";
            this.toolStripButton8.ToolTipText = "Delete Voucher";
            this.toolStripButton8.Click += new System.EventHandler(this.btnDeleteVoucher_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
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
            this.toolStripButton1.ToolTipText = "Delete Transaction";
            this.toolStripButton1.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton2.Text = "toolStripButton2";
            this.toolStripButton2.ToolTipText = "Click To Enable \"Edit Vouchers\"";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // txtTDebit
            // 
            this.txtTDebit.Location = new System.Drawing.Point(342, 403);
            this.txtTDebit.Name = "txtTDebit";
            this.txtTDebit.ReadOnly = true;
            this.txtTDebit.Size = new System.Drawing.Size(102, 20);
            this.txtTDebit.TabIndex = 40;
            this.txtTDebit.Text = "0";
            this.txtTDebit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtVoucherNo
            // 
            this.txtVoucherNo.Location = new System.Drawing.Point(258, 43);
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.ReadOnly = true;
            this.txtVoucherNo.Size = new System.Drawing.Size(91, 20);
            this.txtVoucherNo.TabIndex = 0;
            this.txtVoucherNo.Text = "0";
            this.txtVoucherNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // DGVouchers
            // 
            this.DGVouchers.AllowUserToAddRows = false;
            this.DGVouchers.AllowUserToDeleteRows = false;
            this.DGVouchers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVouchers.Enabled = false;
            this.DGVouchers.GridColor = System.Drawing.Color.LightBlue;
            this.DGVouchers.Location = new System.Drawing.Point(565, 43);
            this.DGVouchers.MultiSelect = false;
            this.DGVouchers.Name = "DGVouchers";
            this.DGVouchers.ReadOnly = true;
            this.DGVouchers.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.DGVouchers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVouchers.Size = new System.Drawing.Size(215, 380);
            this.DGVouchers.TabIndex = 11;
            this.DGVouchers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVouchers_CellClick);
            // 
            // txtHName
            // 
            this.txtHName.Location = new System.Drawing.Point(81, 410);
            this.txtHName.Name = "txtHName";
            this.txtHName.ReadOnly = true;
            this.txtHName.Size = new System.Drawing.Size(204, 20);
            this.txtHName.TabIndex = 154;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 413);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(33, 13);
            this.label5.TabIndex = 130;
            this.label5.Text = "Head";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 439);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 13);
            this.label6.TabIndex = 130;
            this.label6.Text = "Sub Head";
            // 
            // txtSName
            // 
            this.txtSName.Location = new System.Drawing.Point(81, 436);
            this.txtSName.Name = "txtSName";
            this.txtSName.ReadOnly = true;
            this.txtSName.Size = new System.Drawing.Size(204, 20);
            this.txtSName.TabIndex = 154;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label8.Location = new System.Drawing.Point(12, 465);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 13);
            this.label8.TabIndex = 130;
            this.label8.Text = "User Name";
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(81, 462);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.ReadOnly = true;
            this.txtUserName.Size = new System.Drawing.Size(204, 20);
            this.txtUserName.TabIndex = 154;
            // 
            // lblPostBy
            // 
            this.lblPostBy.AutoSize = true;
            this.lblPostBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblPostBy.Location = new System.Drawing.Point(562, 432);
            this.lblPostBy.Name = "lblPostBy";
            this.lblPostBy.Size = new System.Drawing.Size(47, 13);
            this.lblPostBy.TabIndex = 130;
            this.lblPostBy.Text = "Enter By";
            // 
            // txtPostBy
            // 
            this.txtPostBy.Location = new System.Drawing.Point(611, 429);
            this.txtPostBy.Name = "txtPostBy";
            this.txtPostBy.ReadOnly = true;
            this.txtPostBy.Size = new System.Drawing.Size(166, 20);
            this.txtPostBy.TabIndex = 154;
            // 
            // DGAccount
            // 
            this.DGAccount.AllowUserToAddRows = false;
            this.DGAccount.AllowUserToDeleteRows = false;
            this.DGAccount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGAccount.Location = new System.Drawing.Point(167, 121);
            this.DGAccount.Name = "DGAccount";
            this.DGAccount.ReadOnly = true;
            this.DGAccount.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.DGAccount.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGAccount.Size = new System.Drawing.Size(301, 150);
            this.DGAccount.TabIndex = 12;
            this.DGAccount.Visible = false;
            this.DGAccount.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGAccount_CellClick);
            this.DGAccount.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGAccount_CellDoubleClick);
            this.DGAccount.KeyUp += new System.Windows.Forms.KeyEventHandler(this.DGAccount_KeyUp);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 45);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(31, 13);
            this.label7.TabIndex = 130;
            this.label7.Text = "Type";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(70, 42);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(121, 21);
            this.cmbType.TabIndex = 0;
            this.cmbType.SelectedValueChanged += new System.EventHandler(this.cmbType_SelectedValueChanged);
            this.cmbType.KeyUp += new System.Windows.Forms.KeyEventHandler(this.cmbType_KeyUp);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveToolStripMenuItem,
            this.newToolStripMenuItem,
            this.shortcutsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(792, 24);
            this.menuStrip1.TabIndex = 157;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.Visible = false;
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.btnSaveVoucher_Click);
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.newToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.newToolStripMenuItem.Text = "New";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.btnNewVoucher_Click);
            // 
            // shortcutsToolStripMenuItem
            // 
            this.shortcutsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.autoInsertCashAccountToolStripMenuItem});
            this.shortcutsToolStripMenuItem.Name = "shortcutsToolStripMenuItem";
            this.shortcutsToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.shortcutsToolStripMenuItem.Text = "Shortcuts";
            // 
            // autoInsertCashAccountToolStripMenuItem
            // 
            this.autoInsertCashAccountToolStripMenuItem.Name = "autoInsertCashAccountToolStripMenuItem";
            this.autoInsertCashAccountToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.W)));
            this.autoInsertCashAccountToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.autoInsertCashAccountToolStripMenuItem.Text = "Auto Insert 1";
            this.autoInsertCashAccountToolStripMenuItem.Click += new System.EventHandler(this.autoInsertCashAccountToolStripMenuItem_Click);
            // 
            // frmTransactions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(792, 566);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.DGAccount);
            this.Controls.Add(this.txtPostBy);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.txtSName);
            this.Controls.Add(this.txtHName);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.DGVouchers);
            this.Controls.Add(this.txtAccNo);
            this.Controls.Add(this.txtSAcc);
            this.Controls.Add(this.txtHAcc);
            this.Controls.Add(this.txtVoucherNo);
            this.Controls.Add(this.labID);
            this.Controls.Add(this.txtCredit);
            this.Controls.Add(this.txtTDebit);
            this.Controls.Add(this.txtTCredit);
            this.Controls.Add(this.lblPostBy);
            this.Controls.Add(this.txtDebit);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtAccName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.labDescription);
            this.Controls.Add(this.dtCurrentDate);
            this.Controls.Add(this.labCurrentDate);
            this.Controls.Add(this.DG);
            this.Controls.Add(this.txtID);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmTransactions";
            this.Text = "Voucher Transactions . . .";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmTransactions_FormClosed);
            this.Load += new System.EventHandler(this.frmTransactions_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVouchers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGAccount)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

}
#endregion

private System.Windows.Forms.TextBox txtID;
    private System.Windows.Forms.TextBox txtDebit;
private System.Windows.Forms.TextBox txtDescription;
    private System.Windows.Forms.Label labDescription;
private System.Windows.Forms.DateTimePicker dtCurrentDate;
    private System.Windows.Forms.Label labCurrentDate;
    private System.Windows.Forms.Label labID;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.MaskedTextBox txtHAcc;
    private System.Windows.Forms.MaskedTextBox txtSAcc;
    private System.Windows.Forms.MaskedTextBox txtAccNo;
    public  System.Windows.Forms.TextBox txtAccName;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.TextBox txtCredit;
    private System.Windows.Forms.DataGridView DG;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.TextBox txtTCredit;
    private System.Windows.Forms.ToolStrip toolStrip1;
    private System.Windows.Forms.ToolStripButton toolStripButton5;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
    private System.Windows.Forms.ToolStripButton toolStripButton6;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
    private System.Windows.Forms.ToolStripButton toolStripButton8;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
    private System.Windows.Forms.TextBox txtTDebit;
    private System.Windows.Forms.TextBox txtVoucherNo;
    private System.Windows.Forms.DataGridView DGVouchers;
    private System.Windows.Forms.ToolStripButton toolStripButton1;
    private System.Windows.Forms.TextBox txtHName;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.TextBox txtSName;
    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.TextBox txtUserName;
    private System.Windows.Forms.Label lblPostBy;
    private System.Windows.Forms.TextBox txtPostBy;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    private System.Windows.Forms.ToolStripButton toolStripButton2;
    private System.Windows.Forms.DataGridView DGAccount;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.ComboBox cmbType;
    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem shortcutsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem autoInsertCashAccountToolStripMenuItem;
}
}