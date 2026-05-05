namespace WinFormsApp11
{
    partial class ManageStaffForm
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
            this.lblName = new Label();
            this.txtName = new TextBox();
            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.btnAddStaff = new Button();
            this.btnRemoveStaff = new Button();
            this.dataGridViewStaff = new DataGridView();
            this.btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStaff)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(150, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Manage Staff";

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(20, 60);
            this.lblName.Name = "lblName";
            this.lblName.Size = new Size(39, 15);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Name:";

            // txtName
            this.txtName.Location = new Point(100, 60);
            this.txtName.Name = "txtName";
            this.txtName.Size = new Size(200, 23);
            this.txtName.TabIndex = 0;

            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new Point(20, 100);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new Size(63, 15);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Username:";

            // txtUsername
            this.txtUsername.Location = new Point(100, 100);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new Size(200, 23);
            this.txtUsername.TabIndex = 1;

            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new Point(20, 140);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new Size(60, 15);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Password:";

            // txtPassword
            this.txtPassword.Location = new Point(100, 140);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(200, 23);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;

            // btnAddStaff
            this.btnAddStaff.Location = new Point(100, 180);
            this.btnAddStaff.Name = "btnAddStaff";
            this.btnAddStaff.Size = new Size(90, 30);
            this.btnAddStaff.TabIndex = 3;
            this.btnAddStaff.Text = "Add Staff";
            this.btnAddStaff.UseVisualStyleBackColor = true;
            this.btnAddStaff.Click += new EventHandler(this.BtnAddStaff_Click);

            // btnRemoveStaff
            this.btnRemoveStaff.Location = new Point(210, 180);
            this.btnRemoveStaff.Name = "btnRemoveStaff";
            this.btnRemoveStaff.Size = new Size(90, 30);
            this.btnRemoveStaff.TabIndex = 4;
            this.btnRemoveStaff.Text = "Remove";
            this.btnRemoveStaff.UseVisualStyleBackColor = true;
            this.btnRemoveStaff.Click += new EventHandler(this.BtnRemoveStaff_Click);

            // dataGridViewStaff
            this.dataGridViewStaff.AllowUserToAddRows = false;
            this.dataGridViewStaff.AllowUserToDeleteRows = false;
            this.dataGridViewStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewStaff.Location = new Point(20, 230);
            this.dataGridViewStaff.Name = "dataGridViewStaff";
            this.dataGridViewStaff.ReadOnly = true;
            this.dataGridViewStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewStaff.Size = new Size(760, 200);
            this.dataGridViewStaff.TabIndex = 5;

            // btnClose
            this.btnClose.Location = new Point(705, 440);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(75, 30);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new EventHandler(this.BtnClose_Click);

            // ManageStaffForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 480);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dataGridViewStaff);
            this.Controls.Add(this.btnRemoveStaff);
            this.Controls.Add(this.btnAddStaff);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblTitle);
            this.MaximizeBox = false;
            this.Name = "ManageStaffForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Manage Staff";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStaff)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private DataGridView dataGridViewStaff;
        private Button btnAddStaff;
        private Button btnRemoveStaff;
        private Button btnClose;
        private Label lblTitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
    }
}
