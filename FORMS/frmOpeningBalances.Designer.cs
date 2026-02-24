namespace AIS
{
    public partial class frmOpeningBalances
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOpeningBalances));
            this.DG = new System.Windows.Forms.DataGridView();
            this.txtID = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbSub = new System.Windows.Forms.ComboBox();
            this.cmbHeader = new System.Windows.Forms.ComboBox();
            this.cmbTAcc = new System.Windows.Forms.ComboBox();
            this.cmbFanincialYearID = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEndYear = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.labFanincialYearID = new System.Windows.Forms.Label();
            this.labAccNo = new System.Windows.Forms.Label();
            this.txtBalance = new System.Windows.Forms.TextBox();
            this.labBalance = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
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
            this.DG.Size = new System.Drawing.Size(447, 477);
            this.DG.TabIndex = 1;
            this.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(111, 275);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(87, 20);
            this.txtID.TabIndex = 0;
            this.txtID.Text = "ID(10)";
            this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtID.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.DG);
            this.groupBox1.Location = new System.Drawing.Point(327, 26);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(453, 496);
            this.groupBox1.TabIndex = 74;
            this.groupBox1.TabStop = false;
            // 
            // cmbSub
            // 
            this.cmbSub.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSub.FormattingEnabled = true;
            this.cmbSub.Location = new System.Drawing.Point(123, 84);
            this.cmbSub.Name = "cmbSub";
            this.cmbSub.Size = new System.Drawing.Size(197, 21);
            this.cmbSub.TabIndex = 95;
            this.cmbSub.SelectedValueChanged += new System.EventHandler(this.cmbSub_SelectedValueChanged);
            // 
            // cmbHeader
            // 
            this.cmbHeader.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHeader.FormattingEnabled = true;
            this.cmbHeader.Location = new System.Drawing.Point(123, 57);
            this.cmbHeader.Name = "cmbHeader";
            this.cmbHeader.Size = new System.Drawing.Size(197, 21);
            this.cmbHeader.TabIndex = 94;
            this.cmbHeader.SelectedValueChanged += new System.EventHandler(this.cmbHeader_SelectedValueChanged);
            // 
            // cmbTAcc
            // 
            this.cmbTAcc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTAcc.FormattingEnabled = true;
            this.cmbTAcc.Location = new System.Drawing.Point(123, 111);
            this.cmbTAcc.Name = "cmbTAcc";
            this.cmbTAcc.Size = new System.Drawing.Size(197, 21);
            this.cmbTAcc.TabIndex = 97;
            // 
            // cmbFanincialYearID
            // 
            this.cmbFanincialYearID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFanincialYearID.FormattingEnabled = true;
            this.cmbFanincialYearID.Location = new System.Drawing.Point(123, 31);
            this.cmbFanincialYearID.Name = "cmbFanincialYearID";
            this.cmbFanincialYearID.Size = new System.Drawing.Size(107, 21);
            this.cmbFanincialYearID.TabIndex = 96;
            this.cmbFanincialYearID.SelectedValueChanged += new System.EventHandler(this.cmbFanincialYearID_SelectedValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 91;
            this.label2.Text = "Sub Account";
            // 
            // txtEndYear
            // 
            this.txtEndYear.Enabled = false;
            this.txtEndYear.Location = new System.Drawing.Point(234, 31);
            this.txtEndYear.Name = "txtEndYear";
            this.txtEndYear.Size = new System.Drawing.Size(86, 20);
            this.txtEndYear.TabIndex = 87;
            this.txtEndYear.Text = "FanincialYearID(10)";
            this.txtEndYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 13);
            this.label1.TabIndex = 90;
            this.label1.Text = "Header Account";
            // 
            // labFanincialYearID
            // 
            this.labFanincialYearID.AutoSize = true;
            this.labFanincialYearID.Location = new System.Drawing.Point(11, 31);
            this.labFanincialYearID.Name = "labFanincialYearID";
            this.labFanincialYearID.Size = new System.Drawing.Size(74, 13);
            this.labFanincialYearID.TabIndex = 89;
            this.labFanincialYearID.Text = "Fanincial Year";
            // 
            // labAccNo
            // 
            this.labAccNo.AutoSize = true;
            this.labAccNo.Location = new System.Drawing.Point(11, 114);
            this.labAccNo.Name = "labAccNo";
            this.labAccNo.Size = new System.Drawing.Size(106, 13);
            this.labAccNo.TabIndex = 92;
            this.labAccNo.Text = "Transaction Account";
            // 
            // txtBalance
            // 
            this.txtBalance.Location = new System.Drawing.Point(123, 138);
            this.txtBalance.Name = "txtBalance";
            this.txtBalance.Size = new System.Drawing.Size(110, 20);
            this.txtBalance.TabIndex = 88;
            this.txtBalance.Text = "Balance(53)";
            this.txtBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // labBalance
            // 
            this.labBalance.AutoSize = true;
            this.labBalance.Location = new System.Drawing.Point(11, 138);
            this.labBalance.Name = "labBalance";
            this.labBalance.Size = new System.Drawing.Size(89, 13);
            this.labBalance.TabIndex = 93;
            this.labBalance.Text = "Opening Balance";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripSeparator1,
            this.toolStripButton4,
            this.toolStripSeparator3,
            this.toolStripButton2,
            this.toolStripSeparator2,
            this.toolStripButton3,
            this.toolStripSeparator4});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(792, 25);
            this.toolStrip1.TabIndex = 98;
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
            this.toolStripButton1.ToolTipText = "New Opening Balance";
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
            this.toolStripButton2.ToolTipText = "Save Opening Balance";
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
            this.toolStripButton3.ToolTipText = "Delete Opening Balance";
            this.toolStripButton3.Click += new System.EventHandler(this.btnDelete_Click);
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
            this.toolStripButton4.ToolTipText = "Edit Opening Balance";
            this.toolStripButton4.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // frmOpeningBalances
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(792, 566);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.cmbSub);
            this.Controls.Add(this.cmbHeader);
            this.Controls.Add(this.cmbTAcc);
            this.Controls.Add(this.cmbFanincialYearID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtEndYear);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labFanincialYearID);
            this.Controls.Add(this.labAccNo);
            this.Controls.Add(this.txtBalance);
            this.Controls.Add(this.labBalance);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtID);
            this.Name = "frmOpeningBalances";
            this.Text = "Opening Balances . . .";
            this.WindowState = System.Windows.Forms.FormWindowState.Normal;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmOpeningBalances_FormClosed);
            this.Load += new System.EventHandler(this.frmOpeningBalances_Load);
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
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbSub;
        private System.Windows.Forms.ComboBox cmbHeader;
        private System.Windows.Forms.ComboBox cmbTAcc;
        private System.Windows.Forms.ComboBox cmbFanincialYearID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEndYear;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labFanincialYearID;
        private System.Windows.Forms.Label labAccNo;
        private System.Windows.Forms.TextBox txtBalance;
        private System.Windows.Forms.Label labBalance;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    }
}