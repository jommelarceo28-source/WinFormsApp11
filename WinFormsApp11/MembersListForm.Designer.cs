namespace WinFormsApp11
{
    partial class MembersListForm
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
            this.dataGridViewMembers = new DataGridView();
            this.btnRefresh = new Button();
            this.btnClose = new Button();
            this.lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMembers)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(12, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(150, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "All Members";

            // dataGridViewMembers
            this.dataGridViewMembers.AllowUserToAddRows = false;
            this.dataGridViewMembers.AllowUserToDeleteRows = false;
            this.dataGridViewMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMembers.Location = new Point(12, 50);
            this.dataGridViewMembers.Name = "dataGridViewMembers";
            this.dataGridViewMembers.ReadOnly = true;
            this.dataGridViewMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMembers.Size = new Size(776, 300);
            this.dataGridViewMembers.TabIndex = 0;

            // btnRefresh
            this.btnRefresh.Location = new Point(650, 360);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new Size(75, 30);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new EventHandler(this.BtnRefresh_Click);

            // btnClose
            this.btnClose.Location = new Point(713, 360);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(75, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new EventHandler(this.BtnClose_Click);

            // MembersListForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 400);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dataGridViewMembers);
            this.Controls.Add(this.lblTitle);
            this.MaximizeBox = false;
            this.Name = "MembersListForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Members List";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMembers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private DataGridView dataGridViewMembers;
        private Button btnRefresh;
        private Button btnClose;
        private Label lblTitle;
    }
}
