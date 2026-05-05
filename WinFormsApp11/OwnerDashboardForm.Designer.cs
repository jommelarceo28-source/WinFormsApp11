namespace WinFormsApp11
{
    partial class OwnerDashboardForm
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
            this.lblWelcome = new Label();
            this.btnViewMembers = new Button();
            this.btnViewStaff = new Button();
            this.btnViewReports = new Button();
            this.btnManageStaff = new Button();
            this.btnRegisterMember = new Button();
            this.btnLogout = new Button();
            this.lblExpiringMembers = new Label();
            this.lstExpiringMembers = new ListBox();
            this.SuspendLayout();

            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.lblWelcome.Location = new Point(12, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new Size(200, 22);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome Owner";

            // btnViewMembers
            this.btnViewMembers.Location = new Point(20, 60);
            this.btnViewMembers.Name = "btnViewMembers";
            this.btnViewMembers.Size = new Size(150, 40);
            this.btnViewMembers.TabIndex = 0;
            this.btnViewMembers.Text = "View All Members";
            this.btnViewMembers.UseVisualStyleBackColor = true;
            this.btnViewMembers.Click += new EventHandler(this.BtnViewMembers_Click);

            // btnRegisterMember
            this.btnRegisterMember.Location = new Point(180, 60);
            this.btnRegisterMember.Name = "btnRegisterMember";
            this.btnRegisterMember.Size = new Size(150, 40);
            this.btnRegisterMember.TabIndex = 1;
            this.btnRegisterMember.Text = "Register Member";
            this.btnRegisterMember.UseVisualStyleBackColor = true;
            this.btnRegisterMember.Click += new EventHandler(this.BtnRegisterMember_Click);

            // btnViewStaff
            this.btnViewStaff.Location = new Point(340, 60);
            this.btnViewStaff.Name = "btnViewStaff";
            this.btnViewStaff.Size = new Size(150, 40);
            this.btnViewStaff.TabIndex = 2;
            this.btnViewStaff.Text = "View All Staff";
            this.btnViewStaff.UseVisualStyleBackColor = true;
            this.btnViewStaff.Click += new EventHandler(this.BtnViewStaff_Click);

            // btnManageStaff
            this.btnManageStaff.Location = new Point(500, 60);
            this.btnManageStaff.Name = "btnManageStaff";
            this.btnManageStaff.Size = new Size(150, 40);
            this.btnManageStaff.TabIndex = 3;
            this.btnManageStaff.Text = "Manage Staff";
            this.btnManageStaff.UseVisualStyleBackColor = true;
            this.btnManageStaff.Click += new EventHandler(this.BtnManageStaff_Click);

            // btnViewReports
            this.btnViewReports.Location = new Point(660, 60);
            this.btnViewReports.Name = "btnViewReports";
            this.btnViewReports.Size = new Size(150, 40);
            this.btnViewReports.TabIndex = 4;
            this.btnViewReports.Text = "View Reports";
            this.btnViewReports.UseVisualStyleBackColor = true;
            this.btnViewReports.Click += new EventHandler(this.BtnViewReports_Click);

            // lblExpiringMembers
            this.lblExpiringMembers.AutoSize = true;
            this.lblExpiringMembers.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.lblExpiringMembers.Location = new Point(20, 120);
            this.lblExpiringMembers.Name = "lblExpiringMembers";
            this.lblExpiringMembers.Size = new Size(200, 19);
            this.lblExpiringMembers.TabIndex = 5;
            this.lblExpiringMembers.Text = "Members Needing Renewal";

            // lstExpiringMembers
            this.lstExpiringMembers.FormattingEnabled = true;
            this.lstExpiringMembers.ItemHeight = 15;
            this.lstExpiringMembers.Location = new Point(20, 150);
            this.lstExpiringMembers.Name = "lstExpiringMembers";
            this.lstExpiringMembers.Size = new Size(790, 200);
            this.lstExpiringMembers.TabIndex = 5;

            // btnLogout
            this.btnLogout.Location = new Point(735, 370);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(75, 30);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new EventHandler(this.BtnLogout_Click);

            // OwnerDashboardForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(820, 410);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lstExpiringMembers);
            this.Controls.Add(this.lblExpiringMembers);
            this.Controls.Add(this.btnViewReports);
            this.Controls.Add(this.btnManageStaff);
            this.Controls.Add(this.btnViewStaff);
            this.Controls.Add(this.btnRegisterMember);
            this.Controls.Add(this.btnViewMembers);
            this.Controls.Add(this.lblWelcome);
            this.MaximizeBox = true;
            this.Name = "OwnerDashboardForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Owner Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblWelcome;
        private Button btnViewMembers;
        private Button btnViewStaff;
        private Button btnViewReports;
        private Button btnManageStaff;
        private Button btnRegisterMember;
        private Button btnLogout;
        private Label lblExpiringMembers;
        private ListBox lstExpiringMembers;
    }
}
