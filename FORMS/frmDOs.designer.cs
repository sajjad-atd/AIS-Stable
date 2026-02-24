namespace AIS
{
    public partial class frmDOs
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
			this.txtLPONo = new System.Windows.Forms.TextBox();
			this.labLPONo = new System.Windows.Forms.Label();
			this.txtJobNo = new System.Windows.Forms.TextBox();
			this.labJobNo = new System.Windows.Forms.Label();
			this.dtDODate = new System.Windows.Forms.DateTimePicker();
			this.labDODate = new System.Windows.Forms.Label();
			this.txtSupplier = new System.Windows.Forms.TextBox();
			this.labSupplier = new System.Windows.Forms.Label();
			this.txtDONo = new System.Windows.Forms.TextBox();
			this.labDONo = new System.Windows.Forms.Label();
			this.txtDescription = new System.Windows.Forms.TextBox();
			this.labDescription = new System.Windows.Forms.Label();
			this.txtUnit = new System.Windows.Forms.TextBox();
			this.labUnit = new System.Windows.Forms.Label();
			this.txtQuantity = new System.Windows.Forms.TextBox();
			this.labQuantity = new System.Windows.Forms.Label();
			this.txtPrice = new System.Windows.Forms.TextBox();
			this.labPrice = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.findToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.DGDescription = new System.Windows.Forms.DataGridView();
			this.DGUnit = new System.Windows.Forms.DataGridView();
			this.DGSupplier = new System.Windows.Forms.DataGridView();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.DGDOs = new System.Windows.Forms.DataGridView();
			((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.menuStrip1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.DGDescription)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.DGUnit)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.DGSupplier)).BeginInit();
			this.groupBox4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.DGDOs)).BeginInit();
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
			this.DG.Size = new System.Drawing.Size(535, 370);
			this.DG.TabIndex = 0;
			this.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);
			// 
			// txtID
			// 
			this.txtID.Location = new System.Drawing.Point(230, 82);
			this.txtID.Name = "txtID";
			this.txtID.Size = new System.Drawing.Size(87, 20);
			this.txtID.TabIndex = 0;
			this.txtID.Text = "ID(10)";
			this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.txtID.Visible = false;
			// 
			// txtLPONo
			// 
			this.txtLPONo.Location = new System.Drawing.Point(49, 11);
			this.txtLPONo.Name = "txtLPONo";
			this.txtLPONo.Size = new System.Drawing.Size(63, 20);
			this.txtLPONo.TabIndex = 0;
			this.txtLPONo.Text = "0000";
			this.txtLPONo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtLPONo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtLPONo_KeyUp);
			// 
			// labLPONo
			// 
			this.labLPONo.AutoSize = true;
			this.labLPONo.Location = new System.Drawing.Point(5, 14);
			this.labLPONo.Name = "labLPONo";
			this.labLPONo.Size = new System.Drawing.Size(45, 13);
			this.labLPONo.TabIndex = 110;
			this.labLPONo.Text = "LPO No";
			// 
			// txtJobNo
			// 
			this.txtJobNo.Location = new System.Drawing.Point(162, 11);
			this.txtJobNo.Name = "txtJobNo";
			this.txtJobNo.Size = new System.Drawing.Size(63, 20);
			this.txtJobNo.TabIndex = 1;
			this.txtJobNo.Text = "0000";
			this.txtJobNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtJobNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtJobNo_KeyUp);
			// 
			// labJobNo
			// 
			this.labJobNo.AutoSize = true;
			this.labJobNo.Location = new System.Drawing.Point(118, 14);
			this.labJobNo.Name = "labJobNo";
			this.labJobNo.Size = new System.Drawing.Size(41, 13);
			this.labJobNo.TabIndex = 120;
			this.labJobNo.Text = "Job No";
			// 
			// dtDODate
			// 
			this.dtDODate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtDODate.Location = new System.Drawing.Point(283, 13);
			this.dtDODate.Name = "dtDODate";
			this.dtDODate.Size = new System.Drawing.Size(100, 20);
			this.dtDODate.TabIndex = 2;
			this.dtDODate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dtDODate_KeyUp);
			// 
			// labDODate
			// 
			this.labDODate.AutoSize = true;
			this.labDODate.Location = new System.Drawing.Point(231, 16);
			this.labDODate.Name = "labDODate";
			this.labDODate.Size = new System.Drawing.Size(49, 13);
			this.labDODate.TabIndex = 2;
			this.labDODate.Text = "DO Date";
			// 
			// txtSupplier
			// 
			this.txtSupplier.Location = new System.Drawing.Point(543, 13);
			this.txtSupplier.Name = "txtSupplier";
			this.txtSupplier.Size = new System.Drawing.Size(221, 20);
			this.txtSupplier.TabIndex = 4;
			this.txtSupplier.Enter += new System.EventHandler(this.txtSupplier_Enter);
			this.txtSupplier.Leave += new System.EventHandler(this.txtSupplier_Leave);
			this.txtSupplier.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSupplier_KeyUp);
			this.txtSupplier.TextChanged += new System.EventHandler(this.txtDONo_TextChanged);
			// 
			// labSupplier
			// 
			this.labSupplier.AutoSize = true;
			this.labSupplier.Location = new System.Drawing.Point(496, 16);
			this.labSupplier.Name = "labSupplier";
			this.labSupplier.Size = new System.Drawing.Size(45, 13);
			this.labSupplier.TabIndex = 140;
			this.labSupplier.Text = "Supplier";
			// 
			// txtDONo
			// 
			this.txtDONo.Location = new System.Drawing.Point(430, 13);
			this.txtDONo.Name = "txtDONo";
			this.txtDONo.Size = new System.Drawing.Size(63, 20);
			this.txtDONo.TabIndex = 3;
			this.txtDONo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtDONo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDONo_KeyUp);
			this.txtDONo.TextChanged += new System.EventHandler(this.txtDONo_TextChanged);
			// 
			// labDONo
			// 
			this.labDONo.AutoSize = true;
			this.labDONo.Location = new System.Drawing.Point(386, 16);
			this.labDONo.Name = "labDONo";
			this.labDONo.Size = new System.Drawing.Size(40, 13);
			this.labDONo.TabIndex = 150;
			this.labDONo.Text = "DO No";
			// 
			// txtDescription
			// 
			this.txtDescription.Location = new System.Drawing.Point(14, 30);
			this.txtDescription.Name = "txtDescription";
			this.txtDescription.Size = new System.Drawing.Size(496, 20);
			this.txtDescription.TabIndex = 0;
			this.txtDescription.Text = "Description(200)";
			this.txtDescription.Enter += new System.EventHandler(this.txtDescription_Enter);
			this.txtDescription.Leave += new System.EventHandler(this.txtDescription_Leave);
			this.txtDescription.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDescription_KeyUp);
			this.txtDescription.TextChanged += new System.EventHandler(this.txtDescription_TextChanged);
			// 
			// labDescription
			// 
			this.labDescription.AutoSize = true;
			this.labDescription.Location = new System.Drawing.Point(11, 14);
			this.labDescription.Name = "labDescription";
			this.labDescription.Size = new System.Drawing.Size(60, 13);
			this.labDescription.TabIndex = 160;
			this.labDescription.Text = "Description";
			// 
			// txtUnit
			// 
			this.txtUnit.Location = new System.Drawing.Point(516, 30);
			this.txtUnit.Name = "txtUnit";
			this.txtUnit.Size = new System.Drawing.Size(63, 20);
			this.txtUnit.TabIndex = 1;
			this.txtUnit.Text = "Unit(20)";
			this.txtUnit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.txtUnit.Enter += new System.EventHandler(this.txtUnit_Enter);
			this.txtUnit.Leave += new System.EventHandler(this.txtUnit_Leave);
			this.txtUnit.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtUnit_KeyUp);
			this.txtUnit.TextChanged += new System.EventHandler(this.txtUnit_TextChanged);
			// 
			// labUnit
			// 
			this.labUnit.AutoSize = true;
			this.labUnit.Location = new System.Drawing.Point(513, 14);
			this.labUnit.Name = "labUnit";
			this.labUnit.Size = new System.Drawing.Size(26, 13);
			this.labUnit.TabIndex = 170;
			this.labUnit.Text = "Unit";
			// 
			// txtQuantity
			// 
			this.txtQuantity.Location = new System.Drawing.Point(584, 30);
			this.txtQuantity.Name = "txtQuantity";
			this.txtQuantity.Size = new System.Drawing.Size(87, 20);
			this.txtQuantity.TabIndex = 2;
			this.txtQuantity.Text = "Quantity(53)";
			this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.txtQuantity.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtQuantity_KeyUp);
			// 
			// labQuantity
			// 
			this.labQuantity.AutoSize = true;
			this.labQuantity.Location = new System.Drawing.Point(581, 14);
			this.labQuantity.Name = "labQuantity";
			this.labQuantity.Size = new System.Drawing.Size(46, 13);
			this.labQuantity.TabIndex = 180;
			this.labQuantity.Text = "Quantity";
			// 
			// txtPrice
			// 
			this.txtPrice.Location = new System.Drawing.Point(677, 30);
			this.txtPrice.Name = "txtPrice";
			this.txtPrice.Size = new System.Drawing.Size(87, 20);
			this.txtPrice.TabIndex = 3;
			this.txtPrice.Text = "Price(53)";
			this.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.txtPrice.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtPrice_KeyUp);
			// 
			// labPrice
			// 
			this.labPrice.AutoSize = true;
			this.labPrice.Location = new System.Drawing.Point(674, 14);
			this.labPrice.Name = "labPrice";
			this.labPrice.Size = new System.Drawing.Size(31, 13);
			this.labPrice.TabIndex = 190;
			this.labPrice.Text = "Price";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.txtID);
			this.groupBox1.Controls.Add(this.DG);
			this.groupBox1.Location = new System.Drawing.Point(10, 133);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(541, 389);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.labQuantity);
			this.groupBox2.Controls.Add(this.txtUnit);
			this.groupBox2.Controls.Add(this.labUnit);
			this.groupBox2.Controls.Add(this.txtDescription);
			this.groupBox2.Controls.Add(this.labDescription);
			this.groupBox2.Controls.Add(this.txtPrice);
			this.groupBox2.Controls.Add(this.labPrice);
			this.groupBox2.Controls.Add(this.txtQuantity);
			this.groupBox2.Location = new System.Drawing.Point(10, 67);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(770, 60);
			this.groupBox2.TabIndex = 1;
			this.groupBox2.TabStop = false;
			// 
			// groupBox3
			// 
			this.groupBox3.Controls.Add(this.txtLPONo);
			this.groupBox3.Controls.Add(this.labLPONo);
			this.groupBox3.Controls.Add(this.txtJobNo);
			this.groupBox3.Controls.Add(this.txtSupplier);
			this.groupBox3.Controls.Add(this.labSupplier);
			this.groupBox3.Controls.Add(this.dtDODate);
			this.groupBox3.Controls.Add(this.labDODate);
			this.groupBox3.Controls.Add(this.txtDONo);
			this.groupBox3.Controls.Add(this.labDONo);
			this.groupBox3.Controls.Add(this.labJobNo);
			this.groupBox3.Location = new System.Drawing.Point(10, 25);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(770, 41);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			// 
			// menuStrip1
			// 
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.findToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(792, 24);
			this.menuStrip1.TabIndex = 1;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// newToolStripMenuItem
			// 
			this.newToolStripMenuItem.Name = "newToolStripMenuItem";
			this.newToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
			this.newToolStripMenuItem.Size = new System.Drawing.Size(40, 20);
			this.newToolStripMenuItem.Text = "&New";
			this.newToolStripMenuItem.Click += new System.EventHandler(this.btnNew_Click);
			// 
			// saveToolStripMenuItem
			// 
			this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
			this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
			this.saveToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
			this.saveToolStripMenuItem.Text = "&Save";
			this.saveToolStripMenuItem.Click += new System.EventHandler(this.btnSave_Click);
			// 
			// deleteToolStripMenuItem
			// 
			this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
			this.deleteToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete)));
			this.deleteToolStripMenuItem.Size = new System.Drawing.Size(50, 20);
			this.deleteToolStripMenuItem.Text = "&Delete";
			this.deleteToolStripMenuItem.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// findToolStripMenuItem
			// 
			this.findToolStripMenuItem.Name = "findToolStripMenuItem";
			this.findToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
			this.findToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
			this.findToolStripMenuItem.Text = "&Find";
			this.findToolStripMenuItem.Click += new System.EventHandler(this.btnSearch_Click);
			// 
			// DGDescription
			// 
			this.DGDescription.AllowUserToAddRows = false;
			this.DGDescription.AllowUserToDeleteRows = false;
			this.DGDescription.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DGDescription.Location = new System.Drawing.Point(24, 118);
			this.DGDescription.Name = "DGDescription";
			this.DGDescription.ReadOnly = true;
			this.DGDescription.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.DGDescription.Size = new System.Drawing.Size(496, 200);
			this.DGDescription.TabIndex = 4;
			this.DGDescription.Visible = false;
			this.DGDescription.KeyUp += new System.Windows.Forms.KeyEventHandler(this.DGDescription_KeyUp);
			this.DGDescription.DoubleClick += new System.EventHandler(this.DGDescription_DoubleClick);
			// 
			// DGUnit
			// 
			this.DGUnit.AllowUserToAddRows = false;
			this.DGUnit.AllowUserToDeleteRows = false;
			this.DGUnit.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DGUnit.Location = new System.Drawing.Point(526, 118);
			this.DGUnit.Name = "DGUnit";
			this.DGUnit.ReadOnly = true;
			this.DGUnit.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.DGUnit.Size = new System.Drawing.Size(130, 225);
			this.DGUnit.TabIndex = 5;
			this.DGUnit.Visible = false;
			this.DGUnit.KeyUp += new System.Windows.Forms.KeyEventHandler(this.DGUnit_KeyUp);
			// 
			// DGSupplier
			// 
			this.DGSupplier.AllowUserToAddRows = false;
			this.DGSupplier.AllowUserToDeleteRows = false;
			this.DGSupplier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DGSupplier.Location = new System.Drawing.Point(440, 60);
			this.DGSupplier.Name = "DGSupplier";
			this.DGSupplier.ReadOnly = true;
			this.DGSupplier.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.DGSupplier.Size = new System.Drawing.Size(334, 200);
			this.DGSupplier.TabIndex = 2;
			this.DGSupplier.Visible = false;
			this.DGSupplier.KeyUp += new System.Windows.Forms.KeyEventHandler(this.DGSupplier_KeyUp);
			// 
			// groupBox4
			// 
			this.groupBox4.Controls.Add(this.textBox1);
			this.groupBox4.Controls.Add(this.DGDOs);
			this.groupBox4.Location = new System.Drawing.Point(557, 133);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Size = new System.Drawing.Size(223, 389);
			this.groupBox4.TabIndex = 2;
			this.groupBox4.TabStop = false;
			// 
			// textBox1
			// 
			this.textBox1.Location = new System.Drawing.Point(230, 82);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(87, 20);
			this.textBox1.TabIndex = 0;
			this.textBox1.Text = "ID(10)";
			this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox1.Visible = false;
			// 
			// DGDOs
			// 
			this.DGDOs.AllowUserToAddRows = false;
			this.DGDOs.AllowUserToDeleteRows = false;
			this.DGDOs.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.DGDOs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DGDOs.Dock = System.Windows.Forms.DockStyle.Fill;
			this.DGDOs.Location = new System.Drawing.Point(3, 16);
			this.DGDOs.MultiSelect = false;
			this.DGDOs.Name = "DGDOs";
			this.DGDOs.ReadOnly = true;
			this.DGDOs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.DGDOs.Size = new System.Drawing.Size(217, 370);
			this.DGDOs.TabIndex = 0;
			this.DGDOs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGDOs_CellClick);
			// 
			// frmDOs
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(792, 566);
			this.Controls.Add(this.DGSupplier);
			this.Controls.Add(this.DGUnit);
			this.Controls.Add(this.groupBox4);
			this.Controls.Add(this.DGDescription);
			this.Controls.Add(this.groupBox3);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.menuStrip1);
			this.Name = "frmDOs";
			this.Text = "DOs . . .";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmDOs_FormClosed);
			this.Load += new System.EventHandler(this.frmDOs_Load);
			((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.DGDescription)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.DGUnit)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.DGSupplier)).EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox4.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.DGDOs)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.DataGridView DG;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtLPONo;
        private System.Windows.Forms.Label labLPONo;
        private System.Windows.Forms.TextBox txtJobNo;
        private System.Windows.Forms.Label labJobNo;
        private System.Windows.Forms.DateTimePicker dtDODate;
        private System.Windows.Forms.Label labDODate;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.Label labSupplier;
        private System.Windows.Forms.TextBox txtDONo;
        private System.Windows.Forms.Label labDONo;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label labDescription;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.Label labUnit;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label labQuantity;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label labPrice;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findToolStripMenuItem;
        private System.Windows.Forms.DataGridView DGDescription;
        private System.Windows.Forms.DataGridView DGUnit;
        private System.Windows.Forms.DataGridView DGSupplier;
		private System.Windows.Forms.GroupBox groupBox4;
		private System.Windows.Forms.TextBox textBox1;
		private System.Windows.Forms.DataGridView DGDOs;
    }
}