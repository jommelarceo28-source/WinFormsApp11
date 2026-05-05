namespace WinFormsApp11
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.tabControl = new TabControl();
            this.tabStaffTimeLog = new TabPage();
            this.dataGridViewTimeLog = new DataGridView();
            this.btnExportTimeLog = new Button();
            this.tabMemberExpiration = new TabPage();
            this.dataGridViewExpiration = new DataGridView();
            this.btnExportExpiration = new Button();
            this.btnClose = new Button();
            this.lblFilterDate = new Label();
            this.dtpFilterDate = new DateTimePicker();
            this.btnFilterByDate = new Button();
            this.tabControl.SuspendLayout();
            this.tabStaffTimeLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTimeLog)).BeginInit();
            this.tabMemberExpiration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewExpiration)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(12, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(80, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Reports";

            // lblFilterDate
            this.lblFilterDate.AutoSize = true;
            this.lblFilterDate.Location = new Point(12, 55);
            this.lblFilterDate.Name = "lblFilterDate";
            this.lblFilterDate.Size = new Size(35, 15);
            this.lblFilterDate.TabIndex = 1;
            this.lblFilterDate.Text = "Date:";

            // dtpFilterDate
            this.dtpFilterDate.Location = new Point(60, 55);
            this.dtpFilterDate.Name = "dtpFilterDate";
            this.dtpFilterDate.Size = new Size(150, 23);
            this.dtpFilterDate.TabIndex = 0;

            // btnFilterByDate
            this.btnFilterByDate.Location = new Point(220, 55);
            this.btnFilterByDate.Name = "btnFilterByDate";
            this.btnFilterByDate.Size = new Size(75, 23);
            this.btnFilterByDate.TabIndex = 1;
            this.btnFilterByDate.Text = "Filter";
            this.btnFilterByDate.UseVisualStyleBackColor = true;
            this.btnFilterByDate.Click += new EventHandler(this.BtnFilterByDate_Click);

            // tabControl
            this.tabControl.Controls.Add(this.tabStaffTimeLog);
            this.tabControl.Controls.Add(this.tabMemberExpiration);
            this.tabControl.Location = new Point(12, 90);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new Size(776, 350);
            this.tabControl.TabIndex = 2;

            // tabStaffTimeLog
            this.tabStaffTimeLog.Controls.Add(this.btnExportTimeLog);
            this.tabStaffTimeLog.Controls.Add(this.dataGridViewTimeLog);
            this.tabStaffTimeLog.Location = new Point(4, 24);
            this.tabStaffTimeLog.Name = "tabStaffTimeLog";
            this.tabStaffTimeLog.Padding = new Padding(3);
            this.tabStaffTimeLog.Size = new Size(768, 322);
            this.tabStaffTimeLog.TabIndex = 0;
            this.tabStaffTimeLog.Text = "Staff Time Logs";
            this.tabStaffTimeLog.UseVisualStyleBackColor = true;

            // dataGridViewTimeLog
            this.dataGridViewTimeLog.AllowUserToAddRows = false;
            this.dataGridViewTimeLog.AllowUserToDeleteRows = false;
            this.dataGridViewTimeLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTimeLog.Location = new Point(6, 6);
            this.dataGridViewTimeLog.Name = "dataGridViewTimeLog";
            this.dataGridViewTimeLog.ReadOnly = true;
            this.dataGridViewTimeLog.Size = new Size(756, 270);
            this.dataGridViewTimeLog.TabIndex = 0;

            // btnExportTimeLog
            this.btnExportTimeLog.Location = new Point(687, 282);
            this.btnExportTimeLog.Name = "btnExportTimeLog";
            this.btnExportTimeLog.Size = new Size(75, 30);
            this.btnExportTimeLog.TabIndex = 1;
            this.btnExportTimeLog.Text = "Export";
            this.btnExportTimeLog.UseVisualStyleBackColor = true;
            this.btnExportTimeLog.Click += new EventHandler(this.BtnExportTimeLog_Click);

            // tabMemberExpiration
            this.tabMemberExpiration.Controls.Add(this.btnExportExpiration);
            this.tabMemberExpiration.Controls.Add(this.dataGridViewExpiration);
            this.tabMemberExpiration.Location = new Point(4, 24);
            this.tabMemberExpiration.Name = "tabMemberExpiration";
            this.tabMemberExpiration.Padding = new Padding(3);
            this.tabMemberExpiration.Size = new Size(768, 322);
            this.tabMemberExpiration.TabIndex = 1;
            this.tabMemberExpiration.Text = "Member Expiration";
            this.tabMemberExpiration.UseVisualStyleBackColor = true;

            // dataGridViewExpiration
            this.dataGridViewExpiration.AllowUserToAddRows = false;
            this.dataGridViewExpiration.AllowUserToDeleteRows = false;
            this.dataGridViewExpiration.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewExpiration.Location = new Point(6, 6);
            this.dataGridViewExpiration.Name = "dataGridViewExpiration";
            this.dataGridViewExpiration.ReadOnly = true;
            this.dataGridViewExpiration.Size = new Size(756, 270);
            this.dataGridViewExpiration.TabIndex = 0;

            // btnExportExpiration
            this.btnExportExpiration.Location = new Point(687, 282);
            this.btnExportExpiration.Name = "btnExportExpiration";
            this.btnExportExpiration.Size = new Size(75, 30);
            this.btnExportExpiration.TabIndex = 1;
            this.btnExportExpiration.Text = "Export";
            this.btnExportExpiration.UseVisualStyleBackColor = true;
            this.btnExportExpiration.Click += new EventHandler(this.BtnExportExpiration_Click);

            // btnClose
            this.btnClose.Location = new Point(713, 450);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(75, 30);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new EventHandler(this.BtnClose_Click);

            // ReportsForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 490);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btnFilterByDate);
            this.Controls.Add(this.dtpFilterDate);
            this.Controls.Add(this.lblFilterDate);
            this.Controls.Add(this.lblTitle);
            this.MaximizeBox = false;
            this.Name = "ReportsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Reports";
            this.tabControl.ResumeLayout(false);
            this.tabStaffTimeLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTimeLog)).EndInit();
            this.tabMemberExpiration.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewExpiration)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private DataGridView dataGridViewTimeLog;
        private DataGridView dataGridViewExpiration;
        private Button btnExportTimeLog;
        private Button btnExportExpiration;
        private Button btnClose;
        private TabControl tabControl;
        private TabPage tabStaffTimeLog;
        private TabPage tabMemberExpiration;
        private Label lblTitle;
        private Label lblFilterDate;
        private DateTimePicker dtpFilterDate;
        private Button btnFilterByDate;
    }
}
