namespace AIS

{
public partial class frmVoucherType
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
    System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVoucherType));
    this.DG = new System.Windows.Forms.DataGridView();
    this.txtID = new System.Windows.Forms.TextBox();
    this.txtName = new System.Windows.Forms.TextBox();
    this.labName = new System.Windows.Forms.Label();
    this.txtDescription = new System.Windows.Forms.TextBox();
    this.labDescription = new System.Windows.Forms.Label();
    this.groupBox1 = new System.Windows.Forms.GroupBox();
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
    this.DG.TabIndex = 1;
    this.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);
    // 
    // txtID
    // 
    this.txtID.Location = new System.Drawing.Point(139, 186);
    this.txtID.Name = "txtID";
    this.txtID.Size = new System.Drawing.Size(87, 20);
    this.txtID.TabIndex = 0;
    this.txtID.Text = "ID(10)";
    this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
    this.txtID.Visible = false;
    // 
    // txtName
    // 
    this.txtName.Location = new System.Drawing.Point(72, 44);
    this.txtName.Name = "txtName";
    this.txtName.Size = new System.Drawing.Size(111, 20);
    this.txtName.TabIndex = 10;
    this.txtName.Text = "Name(50)";
    this.txtName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtName_KeyUp);
    // 
    // labName
    // 
    this.labName.AutoSize = true;
    this.labName.Location = new System.Drawing.Point(12, 47);
    this.labName.Name = "labName";
    this.labName.Size = new System.Drawing.Size(35, 13);
    this.labName.TabIndex = 40;
    this.labName.Text = "Name";
    // 
    // txtDescription
    // 
    this.txtDescription.Location = new System.Drawing.Point(72, 70);
    this.txtDescription.Name = "txtDescription";
    this.txtDescription.Size = new System.Drawing.Size(249, 20);
    this.txtDescription.TabIndex = 20;
    this.txtDescription.Text = "Description(250)";
    this.txtDescription.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDescription_KeyUp);
    // 
    // labDescription
    // 
    this.labDescription.AutoSize = true;
    this.labDescription.Location = new System.Drawing.Point(12, 73);
    this.labDescription.Name = "labDescription";
    this.labDescription.Size = new System.Drawing.Size(60, 13);
    this.labDescription.TabIndex = 50;
    this.labDescription.Text = "Description";
    // 
    // groupBox1
    // 
    this.groupBox1.Controls.Add(this.DG);
    this.groupBox1.Location = new System.Drawing.Point(327, 32);
    this.groupBox1.Name = "groupBox1";
    this.groupBox1.Size = new System.Drawing.Size(453, 490);
    this.groupBox1.TabIndex = 74;
    this.groupBox1.TabStop = false;
    // 
    // toolStrip1
    // 
    this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripSeparator1,
            this.toolStripButton5,
            this.toolStripSeparator2,
            this.toolStripButton2,
            this.toolStripSeparator3,
            this.toolStripButton3,
            this.toolStripSeparator4,
            this.toolStripButton4});
    this.toolStrip1.Location = new System.Drawing.Point(0, 0);
    this.toolStrip1.Name = "toolStrip1";
    this.toolStrip1.Size = new System.Drawing.Size(792, 25);
    this.toolStrip1.TabIndex = 88;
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
    this.toolStripButton1.ToolTipText = "New . . .";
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
    this.toolStripButton2.ToolTipText = "Save. . .";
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
    this.toolStripButton3.ToolTipText = "Delete. . .";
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
    this.toolStripButton5.ToolTipText = "Edit . . .";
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
    this.toolStripButton4.ToolTipText = "Search. . .";
    this.toolStripButton4.Click += new System.EventHandler(this.btnSearch_Click);
    // 
    // frmVoucherType
    // 
    this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
    this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
    this.ClientSize = new System.Drawing.Size(792, 566);
    this.Controls.Add(this.toolStrip1);
    this.Controls.Add(this.groupBox1);
    this.Controls.Add(this.txtID);
    this.Controls.Add(this.txtName);
    this.Controls.Add(this.labName);
    this.Controls.Add(this.txtDescription);
    this.Controls.Add(this.labDescription);
    this.Name = "frmVoucherType";
    this.Text = "VoucherType . . .";
    this.WindowState = System.Windows.Forms.FormWindowState.Normal;
    this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmVoucherType_FormClosed);
    this.Load += new System.EventHandler(this.frmVoucherType_Load);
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
private System.Windows.Forms.TextBox txtName;
private System.Windows.Forms.Label labName;
private System.Windows.Forms.TextBox txtDescription;
private System.Windows.Forms.Label labDescription;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.ToolStrip toolStrip1;
    private System.Windows.Forms.ToolStripButton toolStripButton1;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripButton toolStripButton2;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    private System.Windows.Forms.ToolStripButton toolStripButton3;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
    private System.Windows.Forms.ToolStripButton toolStripButton5;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    private System.Windows.Forms.ToolStripButton toolStripButton4;
}
}