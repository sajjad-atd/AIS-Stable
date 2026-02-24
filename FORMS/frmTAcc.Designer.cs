namespace AIS

{
partial class frmTAcc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTAcc));
            this.DG = new System.Windows.Forms.DataGridView();
            this.txtID = new System.Windows.Forms.TextBox();
            this.labHAccNo = new System.Windows.Forms.Label();
            this.labSAccNo = new System.Windows.Forms.Label();
            this.labAccNo = new System.Windows.Forms.Label();
            this.txtAccName = new System.Windows.Forms.TextBox();
            this.labAccName = new System.Windows.Forms.Label();
            this.txtOpeningBalance = new System.Windows.Forms.TextBox();
            this.labOpeningBalance = new System.Windows.Forms.Label();
            this.dtOpeingDate = new System.Windows.Forms.DateTimePicker();
            this.txtLine = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbHAccNo = new System.Windows.Forms.ComboBox();
            this.cmbSAccNo = new System.Windows.Forms.ComboBox();
            this.txtAccNo = new System.Windows.Forms.MaskedTextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // DG
            // 
            this.DG.AllowUserToAddRows = false;
            this.DG.AllowUserToDeleteRows = false;
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DG.Location = new System.Drawing.Point(3, 16);
            this.DG.MultiSelect = false;
            this.DG.Name = "DG";
            this.DG.ReadOnly = true;
            this.DG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DG.Size = new System.Drawing.Size(447, 471);
            this.DG.TabIndex = 0;
            this.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(153, 332);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(87, 20);
            this.txtID.TabIndex = 0;
            this.txtID.Text = "ID(10)";
            this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtID.Visible = false;
            // 
            // labHAccNo
            // 
            this.labHAccNo.AutoSize = true;
            this.labHAccNo.Location = new System.Drawing.Point(7, 52);
            this.labHAccNo.Name = "labHAccNo";
            this.labHAccNo.Size = new System.Drawing.Size(85, 13);
            this.labHAccNo.TabIndex = 90;
            this.labHAccNo.Text = "Header Account";
            // 
            // labSAccNo
            // 
            this.labSAccNo.AutoSize = true;
            this.labSAccNo.Location = new System.Drawing.Point(7, 78);
            this.labSAccNo.Name = "labSAccNo";
            this.labSAccNo.Size = new System.Drawing.Size(69, 13);
            this.labSAccNo.TabIndex = 100;
            this.labSAccNo.Text = "Sub Account";
            // 
            // labAccNo
            // 
            this.labAccNo.AutoSize = true;
            this.labAccNo.Location = new System.Drawing.Point(7, 106);
            this.labAccNo.Name = "labAccNo";
            this.labAccNo.Size = new System.Drawing.Size(64, 13);
            this.labAccNo.TabIndex = 110;
            this.labAccNo.Text = "Account No";
            // 
            // txtAccName
            // 
            this.txtAccName.Location = new System.Drawing.Point(98, 127);
            this.txtAccName.Name = "txtAccName";
            this.txtAccName.Size = new System.Drawing.Size(223, 20);
            this.txtAccName.TabIndex = 3;
            this.txtAccName.Text = "AccName(250)";
            this.txtAccName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccName_KeyUp);
            // 
            // labAccName
            // 
            this.labAccName.AutoSize = true;
            this.labAccName.Location = new System.Drawing.Point(7, 132);
            this.labAccName.Name = "labAccName";
            this.labAccName.Size = new System.Drawing.Size(78, 13);
            this.labAccName.TabIndex = 120;
            this.labAccName.Text = "Account Name";
            // 
            // txtOpeningBalance
            // 
            this.txtOpeningBalance.Location = new System.Drawing.Point(98, 153);
            this.txtOpeningBalance.Name = "txtOpeningBalance";
            this.txtOpeningBalance.Size = new System.Drawing.Size(100, 20);
            this.txtOpeningBalance.TabIndex = 4;
            this.txtOpeningBalance.Text = "OpeningBalance(53)";
            this.txtOpeningBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtOpeningBalance.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtOpeningBalance_KeyUp);
            // 
            // labOpeningBalance
            // 
            this.labOpeningBalance.AutoSize = true;
            this.labOpeningBalance.Location = new System.Drawing.Point(7, 158);
            this.labOpeningBalance.Name = "labOpeningBalance";
            this.labOpeningBalance.Size = new System.Drawing.Size(89, 13);
            this.labOpeningBalance.TabIndex = 130;
            this.labOpeningBalance.Text = "Opening Balance";
            // 
            // dtOpeingDate
            // 
            this.dtOpeingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtOpeingDate.Location = new System.Drawing.Point(98, 179);
            this.dtOpeingDate.Name = "dtOpeingDate";
            this.dtOpeingDate.Size = new System.Drawing.Size(100, 20);
            this.dtOpeingDate.TabIndex = 5;
            this.dtOpeingDate.Visible = false;
            this.dtOpeingDate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dtOpeingDate_KeyUp);
            // 
            // txtLine
            // 
            this.txtLine.Location = new System.Drawing.Point(153, 306);
            this.txtLine.Name = "txtLine";
            this.txtLine.Size = new System.Drawing.Size(87, 20);
            this.txtLine.TabIndex = 70;
            this.txtLine.Text = "Line(10)";
            this.txtLine.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtLine.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.DG);
            this.groupBox1.Location = new System.Drawing.Point(327, 32);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(453, 490);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            // 
            // cmbHAccNo
            // 
            this.cmbHAccNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHAccNo.FormattingEnabled = true;
            this.cmbHAccNo.Location = new System.Drawing.Point(98, 49);
            this.cmbHAccNo.Name = "cmbHAccNo";
            this.cmbHAccNo.Size = new System.Drawing.Size(223, 21);
            this.cmbHAccNo.TabIndex = 0;
            this.cmbHAccNo.SelectedValueChanged += new System.EventHandler(this.cmbHAccNo_SelectedValueChanged);
            this.cmbHAccNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.cmbHAccNo_KeyUp);
            // 
            // cmbSAccNo
            // 
            this.cmbSAccNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSAccNo.FormattingEnabled = true;
            this.cmbSAccNo.Location = new System.Drawing.Point(98, 76);
            this.cmbSAccNo.Name = "cmbSAccNo";
            this.cmbSAccNo.Size = new System.Drawing.Size(223, 21);
            this.cmbSAccNo.TabIndex = 1;
            this.cmbSAccNo.SelectedValueChanged += new System.EventHandler(this.cmbSAccNo_SelectedValueChanged);
            this.cmbSAccNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.cmbSAccNo_KeyUp);
            // 
            // txtAccNo
            // 
            this.txtAccNo.Location = new System.Drawing.Point(98, 103);
            this.txtAccNo.Mask = frmMain.AccountMask;
            this.txtAccNo.Name = "txtAccNo";
            this.txtAccNo.Size = new System.Drawing.Size(33, 20);
            this.txtAccNo.TabIndex = 2;
            this.txtAccNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAccNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccNo_KeyUp);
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
            this.toolStripButton5,
            this.toolStripSeparator4,
            this.toolStripButton4});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(792, 25);
            this.toolStrip1.TabIndex = 143;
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
            this.toolStripButton1.ToolTipText = "New Account";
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
            this.toolStripButton2.ToolTipText = "Save Account";
            this.toolStripButton2.Click += new System.EventHandler(this.btnSave_Click);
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
            this.toolStripButton3.ToolTipText = "Delete Account";
            this.toolStripButton3.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton5.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton5.Image")));
            this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton5.Text = "toolStripButton5";
            this.toolStripButton5.ToolTipText = "Edit Account";
            this.toolStripButton5.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton4.Image")));
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton4.Text = "toolStripButton4";
            this.toolStripButton4.ToolTipText = "Search Account";
            this.toolStripButton4.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // frmTAcc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(792, 566);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.txtAccNo);
            this.Controls.Add(this.cmbSAccNo);
            this.Controls.Add(this.cmbHAccNo);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.labHAccNo);
            this.Controls.Add(this.labSAccNo);
            this.Controls.Add(this.labAccNo);
            this.Controls.Add(this.txtAccName);
            this.Controls.Add(this.labAccName);
            this.Controls.Add(this.txtOpeningBalance);
            this.Controls.Add(this.labOpeningBalance);
            this.Controls.Add(this.dtOpeingDate);
            this.Controls.Add(this.txtLine);
            this.Name = "frmTAcc";
            this.Text = "TAcc . . .";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmTAcc_FormClosed);
            this.Load += new System.EventHandler(this.frmTAcc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

}
#endregion
private System.Windows.Forms.DataGridView DG;
    private System.Windows.Forms.TextBox txtID;
    private System.Windows.Forms.Label labHAccNo;
    private System.Windows.Forms.Label labSAccNo;
private System.Windows.Forms.Label labAccNo;
private System.Windows.Forms.TextBox txtAccName;
private System.Windows.Forms.Label labAccName;
private System.Windows.Forms.TextBox txtOpeningBalance;
private System.Windows.Forms.Label labOpeningBalance;
    private System.Windows.Forms.DateTimePicker dtOpeingDate;
    private System.Windows.Forms.TextBox txtLine;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.ComboBox cmbHAccNo;
    private System.Windows.Forms.ComboBox cmbSAccNo;
    private System.Windows.Forms.MaskedTextBox txtAccNo;
    private System.Windows.Forms.ToolStrip toolStrip1;
    private System.Windows.Forms.ToolStripButton toolStripButton1;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripButton toolStripButton2;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    private System.Windows.Forms.ToolStripButton toolStripButton3;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
    private System.Windows.Forms.ToolStripButton toolStripButton4;
    private System.Windows.Forms.ToolStripButton toolStripButton5;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
}
}