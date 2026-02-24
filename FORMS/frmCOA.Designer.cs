namespace AIS
{
    partial class frmCOA
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.DGHAcc = new System.Windows.Forms.DataGridView();
            this.txtHAccName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtHAccNo = new System.Windows.Forms.MaskedTextBox();
            this.btnHSearch = new System.Windows.Forms.Button();
            this.btnHDelete = new System.Windows.Forms.Button();
            this.btnHSave = new System.Windows.Forms.Button();
            this.btnHNew = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dtTOpeningDate = new System.Windows.Forms.DateTimePicker();
            this.DGTAcc = new System.Windows.Forms.DataGridView();
            this.txtTBalance = new System.Windows.Forms.TextBox();
            this.txtTAccName = new System.Windows.Forms.TextBox();
            this.txtTAccNo = new System.Windows.Forms.MaskedTextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnTSearch = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.btnTDelete = new System.Windows.Forms.Button();
            this.btnTSave = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.btnTNew = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.DGSAcc = new System.Windows.Forms.DataGridView();
            this.txtSAccName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSAccNo = new System.Windows.Forms.MaskedTextBox();
            this.btnSSearch = new System.Windows.Forms.Button();
            this.btnSDelete = new System.Windows.Forms.Button();
            this.btnSSave = new System.Windows.Forms.Button();
            this.btnSNew = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGHAcc)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGTAcc)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGSAcc)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.txtHAccName);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtHAccNo);
            this.groupBox1.Controls.Add(this.btnHSearch);
            this.groupBox1.Controls.Add(this.btnHDelete);
            this.groupBox1.Controls.Add(this.btnHSave);
            this.groupBox1.Controls.Add(this.btnHNew);
            this.groupBox1.Location = new System.Drawing.Point(12, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(754, 197);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Header Account";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.DGHAcc);
            this.groupBox2.Location = new System.Drawing.Point(6, 35);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(741, 156);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            // 
            // DGHAcc
            // 
            this.DGHAcc.AllowUserToAddRows = false;
            this.DGHAcc.AllowUserToDeleteRows = false;
            this.DGHAcc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGHAcc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGHAcc.Location = new System.Drawing.Point(3, 16);
            this.DGHAcc.MultiSelect = false;
            this.DGHAcc.Name = "DGHAcc";
            this.DGHAcc.ReadOnly = true;
            this.DGHAcc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGHAcc.Size = new System.Drawing.Size(735, 137);
            this.DGHAcc.TabIndex = 6;
            this.DGHAcc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGHAcc_CellClick);
            // 
            // txtHAccName
            // 
            this.txtHAccName.Location = new System.Drawing.Point(196, 13);
            this.txtHAccName.Name = "txtHAccName";
            this.txtHAccName.Size = new System.Drawing.Size(227, 20);
            this.txtHAccName.TabIndex = 1;
            this.txtHAccName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtHAccName_KeyUp);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(112, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Account Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Account No";
            // 
            // txtHAccNo
            // 
            this.txtHAccNo.Location = new System.Drawing.Point(76, 13);
            this.txtHAccNo.Mask = frmMain.AccountMask;
            this.txtHAccNo.Name = "txtHAccNo";
            this.txtHAccNo.Size = new System.Drawing.Size(30, 20);
            this.txtHAccNo.TabIndex = 0;
            this.txtHAccNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHAccNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtHAccNo_KeyUp);
            // 
            // btnHSearch
            // 
            this.btnHSearch.Location = new System.Drawing.Point(672, 11);
            this.btnHSearch.Name = "btnHSearch";
            this.btnHSearch.Size = new System.Drawing.Size(75, 23);
            this.btnHSearch.TabIndex = 5;
            this.btnHSearch.Text = "Search";
            this.btnHSearch.UseVisualStyleBackColor = true;
            this.btnHSearch.Click += new System.EventHandler(this.btnHSearch_Click);
            // 
            // btnHDelete
            // 
            this.btnHDelete.Location = new System.Drawing.Point(591, 11);
            this.btnHDelete.Name = "btnHDelete";
            this.btnHDelete.Size = new System.Drawing.Size(75, 23);
            this.btnHDelete.TabIndex = 4;
            this.btnHDelete.Text = "Delete";
            this.btnHDelete.UseVisualStyleBackColor = true;
            this.btnHDelete.Click += new System.EventHandler(this.btnHDelete_Click);
            // 
            // btnHSave
            // 
            this.btnHSave.Location = new System.Drawing.Point(510, 11);
            this.btnHSave.Name = "btnHSave";
            this.btnHSave.Size = new System.Drawing.Size(75, 23);
            this.btnHSave.TabIndex = 3;
            this.btnHSave.Text = "Save";
            this.btnHSave.UseVisualStyleBackColor = true;
            this.btnHSave.Click += new System.EventHandler(this.btnHSave_Click);
            // 
            // btnHNew
            // 
            this.btnHNew.Location = new System.Drawing.Point(429, 11);
            this.btnHNew.Name = "btnHNew";
            this.btnHNew.Size = new System.Drawing.Size(75, 23);
            this.btnHNew.TabIndex = 2;
            this.btnHNew.Text = "New";
            this.btnHNew.UseVisualStyleBackColor = true;
            this.btnHNew.Click += new System.EventHandler(this.btnHNew_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dtTOpeningDate);
            this.groupBox3.Controls.Add(this.DGTAcc);
            this.groupBox3.Controls.Add(this.txtTBalance);
            this.groupBox3.Controls.Add(this.txtTAccName);
            this.groupBox3.Controls.Add(this.txtTAccNo);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.btnTSearch);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.btnTDelete);
            this.groupBox3.Controls.Add(this.btnTSave);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.btnTNew);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Location = new System.Drawing.Point(12, 402);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(754, 130);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Transaction Account";
            // 
            // dtTOpeningDate
            // 
            this.dtTOpeningDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTOpeningDate.Location = new System.Drawing.Point(76, 71);
            this.dtTOpeningDate.Name = "dtTOpeningDate";
            this.dtTOpeningDate.Size = new System.Drawing.Size(88, 20);
            this.dtTOpeningDate.TabIndex = 3;
            this.dtTOpeningDate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dtTOpeningDate_KeyUp);
            // 
            // DGTAcc
            // 
            this.DGTAcc.AllowUserToAddRows = false;
            this.DGTAcc.AllowUserToDeleteRows = false;
            this.DGTAcc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGTAcc.Location = new System.Drawing.Point(321, 15);
            this.DGTAcc.MultiSelect = false;
            this.DGTAcc.Name = "DGTAcc";
            this.DGTAcc.ReadOnly = true;
            this.DGTAcc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGTAcc.Size = new System.Drawing.Size(423, 109);
            this.DGTAcc.TabIndex = 8;
            this.DGTAcc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGTAcc_CellClick);
            // 
            // txtTBalance
            // 
            this.txtTBalance.Location = new System.Drawing.Point(207, 19);
            this.txtTBalance.Name = "txtTBalance";
            this.txtTBalance.Size = new System.Drawing.Size(108, 20);
            this.txtTBalance.TabIndex = 1;
            this.txtTBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTBalance.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtTBalance_KeyUp);
            // 
            // txtTAccName
            // 
            this.txtTAccName.Location = new System.Drawing.Point(90, 45);
            this.txtTAccName.Name = "txtTAccName";
            this.txtTAccName.Size = new System.Drawing.Size(225, 20);
            this.txtTAccName.TabIndex = 2;
            this.txtTAccName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtTAccName_KeyUp);
            // 
            // txtTAccNo
            // 
            this.txtTAccNo.Location = new System.Drawing.Point(76, 19);
            this.txtTAccNo.Mask = frmMain.AccountMask;
            this.txtTAccNo.Name = "txtTAccNo";
            this.txtTAccNo.Size = new System.Drawing.Size(30, 20);
            this.txtTAccNo.TabIndex = 0;
            this.txtTAccNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTAccNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtTAccNo_KeyUp);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(6, 75);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(73, 13);
            this.label11.TabIndex = 3;
            this.label11.Text = "Opening Date";
            // 
            // btnTSearch
            // 
            this.btnTSearch.Location = new System.Drawing.Point(252, 97);
            this.btnTSearch.Name = "btnTSearch";
            this.btnTSearch.Size = new System.Drawing.Size(63, 23);
            this.btnTSearch.TabIndex = 7;
            this.btnTSearch.Text = "Search";
            this.btnTSearch.UseVisualStyleBackColor = true;
            this.btnTSearch.Click += new System.EventHandler(this.btnTSearch_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(112, 22);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(89, 13);
            this.label10.TabIndex = 3;
            this.label10.Text = "Opening Balance";
            // 
            // btnTDelete
            // 
            this.btnTDelete.Location = new System.Drawing.Point(171, 97);
            this.btnTDelete.Name = "btnTDelete";
            this.btnTDelete.Size = new System.Drawing.Size(75, 23);
            this.btnTDelete.TabIndex = 6;
            this.btnTDelete.Text = "Delete";
            this.btnTDelete.UseVisualStyleBackColor = true;
            this.btnTDelete.Click += new System.EventHandler(this.btnTDelete_Click);
            // 
            // btnTSave
            // 
            this.btnTSave.Location = new System.Drawing.Point(90, 97);
            this.btnTSave.Name = "btnTSave";
            this.btnTSave.Size = new System.Drawing.Size(75, 23);
            this.btnTSave.TabIndex = 5;
            this.btnTSave.Text = "Save";
            this.btnTSave.UseVisualStyleBackColor = true;
            this.btnTSave.Click += new System.EventHandler(this.btnTSave_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 48);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(78, 13);
            this.label8.TabIndex = 3;
            this.label8.Text = "Account Name";
            // 
            // btnTNew
            // 
            this.btnTNew.Location = new System.Drawing.Point(9, 97);
            this.btnTNew.Name = "btnTNew";
            this.btnTNew.Size = new System.Drawing.Size(75, 23);
            this.btnTNew.TabIndex = 4;
            this.btnTNew.Text = "New";
            this.btnTNew.UseVisualStyleBackColor = true;
            this.btnTNew.Click += new System.EventHandler(this.btnTNew_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 13);
            this.label7.TabIndex = 3;
            this.label7.Text = "Account No";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.groupBox5);
            this.groupBox4.Controls.Add(this.txtSAccName);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.txtSAccNo);
            this.groupBox4.Controls.Add(this.btnSSearch);
            this.groupBox4.Controls.Add(this.btnSDelete);
            this.groupBox4.Controls.Add(this.btnSSave);
            this.groupBox4.Controls.Add(this.btnSNew);
            this.groupBox4.Location = new System.Drawing.Point(12, 205);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(754, 197);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Sub Account";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.DGSAcc);
            this.groupBox5.Location = new System.Drawing.Point(6, 35);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(741, 156);
            this.groupBox5.TabIndex = 6;
            this.groupBox5.TabStop = false;
            // 
            // DGSAcc
            // 
            this.DGSAcc.AllowUserToAddRows = false;
            this.DGSAcc.AllowUserToDeleteRows = false;
            this.DGSAcc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGSAcc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGSAcc.Location = new System.Drawing.Point(3, 16);
            this.DGSAcc.MultiSelect = false;
            this.DGSAcc.Name = "DGSAcc";
            this.DGSAcc.ReadOnly = true;
            this.DGSAcc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGSAcc.Size = new System.Drawing.Size(735, 137);
            this.DGSAcc.TabIndex = 6;
            this.DGSAcc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGSAcc_CellClick);
            // 
            // txtSAccName
            // 
            this.txtSAccName.Location = new System.Drawing.Point(196, 13);
            this.txtSAccName.Name = "txtSAccName";
            this.txtSAccName.Size = new System.Drawing.Size(227, 20);
            this.txtSAccName.TabIndex = 1;
            this.txtSAccName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSAccName_KeyUp);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(112, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "Account Name";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 13);
            this.label6.TabIndex = 3;
            this.label6.Text = "Account No";
            // 
            // txtSAccNo
            // 
            this.txtSAccNo.Location = new System.Drawing.Point(76, 13);
            this.txtSAccNo.Mask = frmMain.AccountMask;
            this.txtSAccNo.Name = "txtSAccNo";
            this.txtSAccNo.Size = new System.Drawing.Size(30, 20);
            this.txtSAccNo.TabIndex = 0;
            this.txtSAccNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSAccNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSAccNo_KeyUp);
            // 
            // btnSSearch
            // 
            this.btnSSearch.Location = new System.Drawing.Point(672, 11);
            this.btnSSearch.Name = "btnSSearch";
            this.btnSSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSSearch.TabIndex = 5;
            this.btnSSearch.Text = "Search";
            this.btnSSearch.UseVisualStyleBackColor = true;
            this.btnSSearch.Click += new System.EventHandler(this.btnSSearch_Click);
            // 
            // btnSDelete
            // 
            this.btnSDelete.Location = new System.Drawing.Point(591, 11);
            this.btnSDelete.Name = "btnSDelete";
            this.btnSDelete.Size = new System.Drawing.Size(75, 23);
            this.btnSDelete.TabIndex = 4;
            this.btnSDelete.Text = "Delete";
            this.btnSDelete.UseVisualStyleBackColor = true;
            this.btnSDelete.Click += new System.EventHandler(this.btnSDelete_Click);
            // 
            // btnSSave
            // 
            this.btnSSave.Location = new System.Drawing.Point(510, 11);
            this.btnSSave.Name = "btnSSave";
            this.btnSSave.Size = new System.Drawing.Size(75, 23);
            this.btnSSave.TabIndex = 3;
            this.btnSSave.Text = "Save";
            this.btnSSave.UseVisualStyleBackColor = true;
            this.btnSSave.Click += new System.EventHandler(this.btnSSave_Click);
            // 
            // btnSNew
            // 
            this.btnSNew.Location = new System.Drawing.Point(429, 11);
            this.btnSNew.Name = "btnSNew";
            this.btnSNew.Size = new System.Drawing.Size(75, 23);
            this.btnSNew.TabIndex = 2;
            this.btnSNew.Text = "New";
            this.btnSNew.UseVisualStyleBackColor = true;
            this.btnSNew.Click += new System.EventHandler(this.btnSNew_Click);
            // 
            // frmCOA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(792, 566);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmCOA";
            this.Text = "frmCOA";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmCOA_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGHAcc)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGTAcc)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGSAcc)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnHDelete;
        private System.Windows.Forms.Button btnHSave;
        private System.Windows.Forms.Button btnHNew;
        private System.Windows.Forms.Button btnHSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MaskedTextBox txtHAccNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtHAccName;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView DGHAcc;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.DataGridView DGSAcc;
        private System.Windows.Forms.TextBox txtSAccName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.MaskedTextBox txtSAccNo;
        private System.Windows.Forms.Button btnSSearch;
        private System.Windows.Forms.Button btnSDelete;
        private System.Windows.Forms.Button btnSSave;
        private System.Windows.Forms.Button btnSNew;
        private System.Windows.Forms.DataGridView DGTAcc;
        private System.Windows.Forms.TextBox txtTBalance;
        private System.Windows.Forms.TextBox txtTAccName;
        private System.Windows.Forms.MaskedTextBox txtTAccNo;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtTOpeningDate;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnTSearch;
        private System.Windows.Forms.Button btnTDelete;
        private System.Windows.Forms.Button btnTSave;
        private System.Windows.Forms.Button btnTNew;
    }
}