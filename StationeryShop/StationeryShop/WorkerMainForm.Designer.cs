namespace StationeryShop
{
    partial class WorkerMainForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.viewStudentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.amountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.amountUpdateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewDepositToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewAmountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salesProductToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salesReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewStudentToolStripMenuItem,
            this.amountToolStripMenuItem,
            this.salesProductToolStripMenuItem,
            this.salesReportToolStripMenuItem,
            this.closeToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(10, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(1370, 31);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // viewStudentToolStripMenuItem
            // 
            this.viewStudentToolStripMenuItem.Font = new System.Drawing.Font("Papyrus", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewStudentToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.viewStudentToolStripMenuItem.Name = "viewStudentToolStripMenuItem";
            this.viewStudentToolStripMenuItem.Size = new System.Drawing.Size(115, 25);
            this.viewStudentToolStripMenuItem.Text = "View Student";
            this.viewStudentToolStripMenuItem.Click += new System.EventHandler(this.viewStudentToolStripMenuItem_Click);
            // 
            // amountToolStripMenuItem
            // 
            this.amountToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.amountUpdateToolStripMenuItem,
            this.viewDepositToolStripMenuItem,
            this.viewAmountToolStripMenuItem});
            this.amountToolStripMenuItem.Font = new System.Drawing.Font("Papyrus", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amountToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.amountToolStripMenuItem.Name = "amountToolStripMenuItem";
            this.amountToolStripMenuItem.Size = new System.Drawing.Size(76, 25);
            this.amountToolStripMenuItem.Text = "Amount";
            // 
            // amountUpdateToolStripMenuItem
            // 
            this.amountUpdateToolStripMenuItem.Name = "amountUpdateToolStripMenuItem";
            this.amountUpdateToolStripMenuItem.Size = new System.Drawing.Size(192, 26);
            this.amountUpdateToolStripMenuItem.Text = "Amount Update";
            this.amountUpdateToolStripMenuItem.Click += new System.EventHandler(this.amountUpdateToolStripMenuItem_Click);
            // 
            // viewDepositToolStripMenuItem
            // 
            this.viewDepositToolStripMenuItem.Name = "viewDepositToolStripMenuItem";
            this.viewDepositToolStripMenuItem.Size = new System.Drawing.Size(192, 26);
            this.viewDepositToolStripMenuItem.Text = "View Deposit";
            this.viewDepositToolStripMenuItem.Click += new System.EventHandler(this.viewDepositToolStripMenuItem_Click);
            // 
            // viewAmountToolStripMenuItem
            // 
            this.viewAmountToolStripMenuItem.Name = "viewAmountToolStripMenuItem";
            this.viewAmountToolStripMenuItem.Size = new System.Drawing.Size(192, 26);
            this.viewAmountToolStripMenuItem.Text = "View Amount";
            this.viewAmountToolStripMenuItem.Click += new System.EventHandler(this.viewAmountToolStripMenuItem_Click);
            // 
            // salesProductToolStripMenuItem
            // 
            this.salesProductToolStripMenuItem.Font = new System.Drawing.Font("Papyrus", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salesProductToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.salesProductToolStripMenuItem.Name = "salesProductToolStripMenuItem";
            this.salesProductToolStripMenuItem.Size = new System.Drawing.Size(121, 25);
            this.salesProductToolStripMenuItem.Text = "Sales Product";
            this.salesProductToolStripMenuItem.Click += new System.EventHandler(this.salesProductToolStripMenuItem_Click);
            // 
            // salesReportToolStripMenuItem
            // 
            this.salesReportToolStripMenuItem.Font = new System.Drawing.Font("Papyrus", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salesReportToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.salesReportToolStripMenuItem.Name = "salesReportToolStripMenuItem";
            this.salesReportToolStripMenuItem.Size = new System.Drawing.Size(116, 25);
            this.salesReportToolStripMenuItem.Text = "Sales Report";
            this.salesReportToolStripMenuItem.Click += new System.EventHandler(this.salesReportToolStripMenuItem_Click);
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Font = new System.Drawing.Font("Papyrus", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closeToolStripMenuItem.ForeColor = System.Drawing.Color.Red;
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.Size = new System.Drawing.Size(64, 25);
            this.closeToolStripMenuItem.Text = "Close";
            this.closeToolStripMenuItem.Click += new System.EventHandler(this.closeToolStripMenuItem_Click);
            // 
            // WorkerMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::StationeryShop.Properties.Resources.cta_background;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Papyrus", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "WorkerMainForm";
            this.Text = "WorkerMainForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.WorkerMainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem amountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem amountUpdateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewAmountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesProductToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewDepositToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewStudentToolStripMenuItem;
    }
}