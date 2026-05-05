namespace WinFormsApp11
{
    partial class StaffListForm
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
            this.dataGridViewStaff = new DataGridView();
            this.btnRefresh = new Button();
            this.btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStaff)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(12, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(100, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "All Staff";

            // dataGridViewStaff
            this.dataGridViewStaff.AllowUserToAddRows = false;
            this.dataGridViewStaff.AllowUserToDeleteRows = false;
            this.dataGridViewStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewStaff.Location = new Point(12, 50);
            this.dataGridViewStaff.Name = "dataGridViewStaff";
            this.dataGridViewStaff.ReadOnly = true;
            this.dataGridViewStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewStaff.Size = new Size(776, 280);
            this.dataGridViewStaff.TabIndex = 0;

            // btnRefresh
            this.btnRefresh.Location = new Point(650, 340);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new Size(75, 30);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new EventHandler(this.BtnRefresh_Click);

            // btnClose
            this.btnClose.Location = new Point(713, 340);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(75, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new EventHandler(this.BtnClose_Click);

            // StaffListForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 380);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dataGridViewStaff);
            this.Controls.Add(this.lblTitle);
            this.MaximizeBox = false;
            this.Name = "StaffListForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Staff List";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStaff)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private DataGridView dataGridViewStaff;
        private Button btnRefresh;
        private Button btnClose;
        private Label lblTitle;
    }
}
