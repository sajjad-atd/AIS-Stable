namespace AIS
{
partial class frmMain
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.administratorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.headerAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.subAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.transactionAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.wholeChartOfAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.defineFanincialYearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.voucherTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openingBalancesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.transactionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.voucherPostingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chartOfAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.generalLedgerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.trialBalanceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stLevelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ndLevelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rdLevelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.administratorToolStripMenuItem,
            this.transactionsToolStripMenuItem,
            this.reportsToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(792, 24);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // administratorToolStripMenuItem
            // 
            this.administratorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.headerAccountToolStripMenuItem,
            this.subAccountToolStripMenuItem,
            this.transactionAccountToolStripMenuItem,
            this.wholeChartOfAccountToolStripMenuItem,
            this.defineFanincialYearToolStripMenuItem,
            this.voucherTypeToolStripMenuItem,
            this.openingBalancesToolStripMenuItem});
            this.administratorToolStripMenuItem.Name = "administratorToolStripMenuItem";
            this.administratorToolStripMenuItem.Size = new System.Drawing.Size(92, 20);
            this.administratorToolStripMenuItem.Text = "&Administrator";
            // 
            // headerAccountToolStripMenuItem
            // 
            this.headerAccountToolStripMenuItem.Name = "headerAccountToolStripMenuItem";
            this.headerAccountToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.headerAccountToolStripMenuItem.Text = "Header Account";
            this.headerAccountToolStripMenuItem.Click += new System.EventHandler(this.btnHAcc_Click);
            // 
            // subAccountToolStripMenuItem
            // 
            this.subAccountToolStripMenuItem.Name = "subAccountToolStripMenuItem";
            this.subAccountToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.subAccountToolStripMenuItem.Text = "Sub Account";
            this.subAccountToolStripMenuItem.Click += new System.EventHandler(this.btnSAcc_Click);
            // 
            // transactionAccountToolStripMenuItem
            // 
            this.transactionAccountToolStripMenuItem.Name = "transactionAccountToolStripMenuItem";
            this.transactionAccountToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.transactionAccountToolStripMenuItem.Text = "Transaction Account";
            this.transactionAccountToolStripMenuItem.Click += new System.EventHandler(this.btnTAcc_Click);
            // 
            // wholeChartOfAccountToolStripMenuItem
            // 
            this.wholeChartOfAccountToolStripMenuItem.Name = "wholeChartOfAccountToolStripMenuItem";
            this.wholeChartOfAccountToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.wholeChartOfAccountToolStripMenuItem.Text = "Whole Chart Of Account";
            this.wholeChartOfAccountToolStripMenuItem.Click += new System.EventHandler(this.btnCOA_Click);
            // 
            // defineFanincialYearToolStripMenuItem
            // 
            this.defineFanincialYearToolStripMenuItem.Name = "defineFanincialYearToolStripMenuItem";
            this.defineFanincialYearToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.defineFanincialYearToolStripMenuItem.Text = "Define Fanincial Year";
            this.defineFanincialYearToolStripMenuItem.Click += new System.EventHandler(this.defineFanincialYearToolStripMenuItem_Click);
            // 
            // voucherTypeToolStripMenuItem
            // 
            this.voucherTypeToolStripMenuItem.Name = "voucherTypeToolStripMenuItem";
            this.voucherTypeToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.voucherTypeToolStripMenuItem.Text = "Voucher Type";
            this.voucherTypeToolStripMenuItem.Click += new System.EventHandler(this.voucherTypeToolStripMenuItem_Click);
            // 
            // openingBalancesToolStripMenuItem
            // 
            this.openingBalancesToolStripMenuItem.Name = "openingBalancesToolStripMenuItem";
            this.openingBalancesToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.openingBalancesToolStripMenuItem.Text = "Opening Balances";
            this.openingBalancesToolStripMenuItem.Click += new System.EventHandler(this.openingBalancesToolStripMenuItem_Click);
            // 
            // transactionsToolStripMenuItem
            // 
            this.transactionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.voucherPostingToolStripMenuItem});
            this.transactionsToolStripMenuItem.Name = "transactionsToolStripMenuItem";
            this.transactionsToolStripMenuItem.Size = new System.Drawing.Size(85, 20);
            this.transactionsToolStripMenuItem.Text = "&Transactions";
            // 
            // voucherPostingToolStripMenuItem
            // 
            this.voucherPostingToolStripMenuItem.Name = "voucherPostingToolStripMenuItem";
            this.voucherPostingToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.voucherPostingToolStripMenuItem.Size = new System.Drawing.Size(201, 22);
            this.voucherPostingToolStripMenuItem.Text = "Voucher Posting";
            this.voucherPostingToolStripMenuItem.Click += new System.EventHandler(this.btnTransactions_Click);
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chartOfAccountToolStripMenuItem,
            this.editListToolStripMenuItem,
            this.generalLedgerToolStripMenuItem,
            this.trialBalanceToolStripMenuItem});
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.reportsToolStripMenuItem.Text = "&Reports";
            // 
            // chartOfAccountToolStripMenuItem
            // 
            this.chartOfAccountToolStripMenuItem.Name = "chartOfAccountToolStripMenuItem";
            this.chartOfAccountToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
            this.chartOfAccountToolStripMenuItem.Text = "&Chart Of Accounts";
            this.chartOfAccountToolStripMenuItem.Click += new System.EventHandler(this.chartOfAccountToolStripMenuItem_Click);
            // 
            // editListToolStripMenuItem
            // 
            this.editListToolStripMenuItem.Name = "editListToolStripMenuItem";
            this.editListToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
            this.editListToolStripMenuItem.Text = "&Edit List";
            this.editListToolStripMenuItem.Click += new System.EventHandler(this.editListToolStripMenuItem_Click);
            // 
            // generalLedgerToolStripMenuItem
            // 
            this.generalLedgerToolStripMenuItem.Name = "generalLedgerToolStripMenuItem";
            this.generalLedgerToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
            this.generalLedgerToolStripMenuItem.Text = "&General Ledger";
            this.generalLedgerToolStripMenuItem.Click += new System.EventHandler(this.generalLedgerToolStripMenuItem_Click);
            // 
            // trialBalanceToolStripMenuItem
            // 
            this.trialBalanceToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stLevelToolStripMenuItem,
            this.ndLevelToolStripMenuItem,
            this.rdLevelToolStripMenuItem});
            this.trialBalanceToolStripMenuItem.Name = "trialBalanceToolStripMenuItem";
            this.trialBalanceToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
            this.trialBalanceToolStripMenuItem.Text = "&Trial Balance";
            // 
            // stLevelToolStripMenuItem
            // 
            this.stLevelToolStripMenuItem.Name = "stLevelToolStripMenuItem";
            this.stLevelToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.stLevelToolStripMenuItem.Text = "1st Level";
            this.stLevelToolStripMenuItem.Click += new System.EventHandler(this.stLevelToolStripMenuItem_Click);
            // 
            // ndLevelToolStripMenuItem
            // 
            this.ndLevelToolStripMenuItem.Name = "ndLevelToolStripMenuItem";
            this.ndLevelToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.ndLevelToolStripMenuItem.Text = "2nd Level";
            this.ndLevelToolStripMenuItem.Click += new System.EventHandler(this.ndLevelToolStripMenuItem_Click);
            // 
            // rdLevelToolStripMenuItem
            // 
            this.rdLevelToolStripMenuItem.Name = "rdLevelToolStripMenuItem";
            this.rdLevelToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.rdLevelToolStripMenuItem.Text = "3rd Level";
            this.rdLevelToolStripMenuItem.Click += new System.EventHandler(this.rdLevelToolStripMenuItem_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(792, 566);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.Text = "AIS . . .";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

}

#endregion

private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem administratorToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem headerAccountToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem subAccountToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem transactionAccountToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem wholeChartOfAccountToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem transactionsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem voucherPostingToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem chartOfAccountToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem editListToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem defineFanincialYearToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem generalLedgerToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem trialBalanceToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem stLevelToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem ndLevelToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem rdLevelToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem voucherTypeToolStripMenuItem;
    private System.Windows.Forms.Timer timer1;
    private System.Windows.Forms.ToolStripMenuItem openingBalancesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
    }
}

