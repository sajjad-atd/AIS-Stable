namespace AIS
{
    partial class frmAccount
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
            this.label2 = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.DGTo = new System.Windows.Forms.DataGridView();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.DGFrom = new System.Windows.Forms.DataGridView();
            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtHead = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSub = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtAccountFrom = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtHead1 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtAccountTo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSub1 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DGTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGFrom)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Transaction";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(252, 345);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 5;
            this.btnOk.Text = "&OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(333, 345);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // DGTo
            // 
            this.DGTo.AllowUserToAddRows = false;
            this.DGTo.AllowUserToDeleteRows = false;
            this.DGTo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGTo.Location = new System.Drawing.Point(329, 19);
            this.DGTo.MultiSelect = false;
            this.DGTo.Name = "DGTo";
            this.DGTo.ReadOnly = true;
            this.DGTo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.DGTo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGTo.Size = new System.Drawing.Size(289, 115);
            this.DGTo.TabIndex = 2;
            this.DGTo.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGTo_CellClick);
            this.DGTo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.DGTo_KeyUp);
            // 
            // txtFrom
            // 
            this.txtFrom.Location = new System.Drawing.Point(84, 42);
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.Size = new System.Drawing.Size(243, 20);
            this.txtFrom.TabIndex = 0;
            this.txtFrom.Enter += new System.EventHandler(this.txtFrom_Enter);
            this.txtFrom.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtFrom_KeyUp);
            // 
            // txtTo
            // 
            this.txtTo.Location = new System.Drawing.Point(80, 41);
            this.txtTo.Name = "txtTo";
            this.txtTo.Size = new System.Drawing.Size(243, 20);
            this.txtTo.TabIndex = 1;
            this.txtTo.Enter += new System.EventHandler(this.txtTo_Enter);
            this.txtTo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtTo_KeyUp);
            // 
            // DGFrom
            // 
            this.DGFrom.AllowUserToAddRows = false;
            this.DGFrom.AllowUserToDeleteRows = false;
            this.DGFrom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGFrom.Location = new System.Drawing.Point(333, 17);
            this.DGFrom.MultiSelect = false;
            this.DGFrom.Name = "DGFrom";
            this.DGFrom.ReadOnly = true;
            this.DGFrom.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.DGFrom.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGFrom.Size = new System.Drawing.Size(289, 115);
            this.DGFrom.TabIndex = 1;
            this.DGFrom.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGFrom_CellClick);
            this.DGFrom.KeyUp += new System.Windows.Forms.KeyEventHandler(this.DGFrom_KeyUp);
            // 
            // dtFrom
            // 
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFrom.Location = new System.Drawing.Point(204, 319);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(98, 20);
            this.dtFrom.TabIndex = 3;
            this.dtFrom.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dtFrom_KeyUp);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(327, 323);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(20, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "To";
            // 
            // dtTo
            // 
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.Location = new System.Drawing.Point(362, 319);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(98, 20);
            this.dtTo.TabIndex = 4;
            this.dtTo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dtTo_KeyUp);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(168, 323);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(30, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "From";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 73);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Header";
            // 
            // txtHead
            // 
            this.txtHead.Location = new System.Drawing.Point(84, 70);
            this.txtHead.Name = "txtHead";
            this.txtHead.ReadOnly = true;
            this.txtHead.Size = new System.Drawing.Size(243, 20);
            this.txtHead.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 99);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 13);
            this.label6.TabIndex = 7;
            this.label6.Text = "Sub ";
            // 
            // txtSub
            // 
            this.txtSub.Location = new System.Drawing.Point(84, 96);
            this.txtSub.Name = "txtSub";
            this.txtSub.ReadOnly = true;
            this.txtSub.Size = new System.Drawing.Size(243, 20);
            this.txtSub.TabIndex = 8;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtHead);
            this.groupBox1.Controls.Add(this.DGFrom);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtFrom);
            this.groupBox1.Controls.Add(this.txtAccountFrom);
            this.groupBox1.Controls.Add(this.txtSub);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(636, 144);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "From";
            // 
            // txtAccountFrom
            // 
            this.txtAccountFrom.Location = new System.Drawing.Point(84, 17);
            this.txtAccountFrom.Name = "txtAccountFrom";
            this.txtAccountFrom.ReadOnly = true;
            this.txtAccountFrom.Size = new System.Drawing.Size(90, 20);
            this.txtAccountFrom.TabIndex = 8;
            this.txtAccountFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 13);
            this.label7.TabIndex = 7;
            this.label7.Text = "Account Code";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtHead1);
            this.groupBox2.Controls.Add(this.txtTo);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.DGTo);
            this.groupBox2.Controls.Add(this.txtAccountTo);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtSub1);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Location = new System.Drawing.Point(12, 162);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(633, 147);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "To";
            // 
            // txtHead1
            // 
            this.txtHead1.Location = new System.Drawing.Point(80, 67);
            this.txtHead1.Name = "txtHead1";
            this.txtHead1.ReadOnly = true;
            this.txtHead1.Size = new System.Drawing.Size(243, 20);
            this.txtHead1.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(7, 70);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(42, 13);
            this.label9.TabIndex = 7;
            this.label9.Text = "Header";
            // 
            // txtAccountTo
            // 
            this.txtAccountTo.Location = new System.Drawing.Point(84, 15);
            this.txtAccountTo.Name = "txtAccountTo";
            this.txtAccountTo.ReadOnly = true;
            this.txtAccountTo.Size = new System.Drawing.Size(90, 20);
            this.txtAccountTo.TabIndex = 8;
            this.txtAccountTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Account Code";
            // 
            // txtSub1
            // 
            this.txtSub1.Location = new System.Drawing.Point(80, 93);
            this.txtSub1.Name = "txtSub1";
            this.txtSub1.ReadOnly = true;
            this.txtSub1.Size = new System.Drawing.Size(243, 20);
            this.txtSub1.TabIndex = 8;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(7, 93);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(29, 13);
            this.label8.TabIndex = 7;
            this.label8.Text = "Sub ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 44);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(63, 13);
            this.label10.TabIndex = 1;
            this.label10.Text = "Transaction";
            // 
            // frmAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(657, 374);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.dtFrom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAccount";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "General Ledger Range Selection . . .";
            this.Load += new System.EventHandler(this.frmAccount_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGFrom)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.DataGridView DGTo;
        private System.Windows.Forms.TextBox txtFrom;
        private System.Windows.Forms.TextBox txtTo;
        private System.Windows.Forms.DataGridView DGFrom;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtHead;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSub;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtAccountFrom;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtHead1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtAccountTo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSub1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
    }
}