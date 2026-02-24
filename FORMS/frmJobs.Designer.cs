namespace AIS
{
	partial class frmJobs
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
			this.txtJobID = new System.Windows.Forms.TextBox();
			this.labJobID = new System.Windows.Forms.Label();
			this.txtJobDescription = new System.Windows.Forms.TextBox();
			this.labJobDescription = new System.Windows.Forms.Label();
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
			this.labID.TabIndex = 30;
			this.labID.Text = "ID";
			//
			// txtJobID
			//
			this.txtJobID.Location = new System.Drawing.Point(51, 52 + 32);
			this.txtJobID.Name = "txtJobID";
			this.txtJobID.Size = new System.Drawing.Size(111, 20);
			this.txtJobID.TabIndex = 10;
			this.txtJobID.Text = "JobID(250)";
			//
			// labJobID
			//
			this.labJobID.AutoSize = true;
			this.labJobID.Location = new System.Drawing.Point(7, 52 + 29);
			this.labJobID.Name = "JobID";
			this.labJobID.Size = new System.Drawing.Size(46, 13);
			this.labJobID.TabIndex = 40;
			this.labJobID.Text = "JobID";
			//
			// txtJobDescription
			//
			this.txtJobDescription.Location = new System.Drawing.Point(51, 78 + 32);
			this.txtJobDescription.Name = "txtJobDescription";
			this.txtJobDescription.Size = new System.Drawing.Size(111, 20);
			this.txtJobDescription.TabIndex = 20;
			this.txtJobDescription.Text = "JobDescription(250)";
			//
			// labJobDescription
			//
			this.labJobDescription.AutoSize = true;
			this.labJobDescription.Location = new System.Drawing.Point(7, 78 + 29);
			this.labJobDescription.Name = "JobDescription";
			this.labJobDescription.Size = new System.Drawing.Size(46, 13);
			this.labJobDescription.TabIndex = 50;
			this.labJobDescription.Text = "JobDescription";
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
			this.btnSearch.Location = new System.Drawing.Point(246, 32); this.btnSearch.Name = "btnSearch"; this.btnSearch.Size = new System.Drawing.Size(75, 23); this.btnSearch.TabIndex = 84; this.btnSearch.Text = "Sea&rch"; this.btnSearch.UseVisualStyleBackColor = true; this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);//
			// frmJobs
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
			this.Controls.Add(this.txtJobID);
			this.Controls.Add(this.labJobID);
			this.Controls.Add(this.txtJobDescription);
			this.Controls.Add(this.labJobDescription);
			this.Name = "frmJobs";
			this.Text = "Jobs . . .";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmJobs_FormClosed);
			this.Load += new System.EventHandler(this.frmJobs_Load);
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
		private System.Windows.Forms.TextBox txtJobID;
		private System.Windows.Forms.Label labJobID;
		private System.Windows.Forms.TextBox txtJobDescription;
		private System.Windows.Forms.Label labJobDescription;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Button btnNew;
		private System.Windows.Forms.Button btnEdit;
		private System.Windows.Forms.Button btnSave;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Button btnSearch;
	}
}