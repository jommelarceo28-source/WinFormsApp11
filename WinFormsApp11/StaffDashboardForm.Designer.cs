namespace WinFormsApp11
{
    partial class StaffDashboardForm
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
            this.btnTimeIn = new Button();
            this.btnTimeOut = new Button();
            this.btnViewMembers = new Button();
            this.btnLogout = new Button();
            this.lblStatus = new Label();
            this.lstExpiringMembers = new ListBox();
            this.lblExpiringMembers = new Label();
            this.SuspendLayout();

            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.lblWelcome.Location = new Point(20, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new Size(200, 22);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome Staff";

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new Font("Arial", 11F);
            this.lblStatus.ForeColor = Color.Red;
            this.lblStatus.Location = new Point(20, 55);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(80, 17);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Status: Off";

            // btnTimeIn
            this.btnTimeIn.Location = new Point(20, 100);
            this.btnTimeIn.Name = "btnTimeIn";
            this.btnTimeIn.Size = new Size(150, 40);
            this.btnTimeIn.TabIndex = 0;
            this.btnTimeIn.Text = "Time In";
            this.btnTimeIn.UseVisualStyleBackColor = true;
            this.btnTimeIn.Click += new EventHandler(this.BtnTimeIn_Click);

            // btnTimeOut
            this.btnTimeOut.Location = new Point(180, 100);
            this.btnTimeOut.Name = "btnTimeOut";
            this.btnTimeOut.Size = new Size(150, 40);
            this.btnTimeOut.TabIndex = 1;
            this.btnTimeOut.Text = "Time Out";
            this.btnTimeOut.UseVisualStyleBackColor = true;
            this.btnTimeOut.Click += new EventHandler(this.BtnTimeOut_Click);

            // btnViewMembers
            this.btnViewMembers.Location = new Point(340, 100);
            this.btnViewMembers.Name = "btnViewMembers";
            this.btnViewMembers.Size = new Size(150, 40);
            this.btnViewMembers.TabIndex = 2;
            this.btnViewMembers.Text = "View Members";
            this.btnViewMembers.UseVisualStyleBackColor = true;
            this.btnViewMembers.Click += new EventHandler(this.BtnViewMembers_Click);

            // lblExpiringMembers
            this.lblExpiringMembers.AutoSize = true;
            this.lblExpiringMembers.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.lblExpiringMembers.Location = new Point(20, 160);
            this.lblExpiringMembers.Name = "lblExpiringMembers";
            this.lblExpiringMembers.Size = new Size(200, 19);
            this.lblExpiringMembers.TabIndex = 3;
            this.lblExpiringMembers.Text = "Members Needing Renewal";

            // lstExpiringMembers
            this.lstExpiringMembers.FormattingEnabled = true;
            this.lstExpiringMembers.ItemHeight = 15;
            this.lstExpiringMembers.Location = new Point(20, 190);
            this.lstExpiringMembers.Name = "lstExpiringMembers";
            this.lstExpiringMembers.Size = new Size(470, 150);
            this.lstExpiringMembers.TabIndex = 3;

            // btnLogout
            this.btnLogout.Location = new Point(415, 350);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(75, 30);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new EventHandler(this.BtnLogout_Click);

            // StaffDashboardForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(510, 390);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lstExpiringMembers);
            this.Controls.Add(this.lblExpiringMembers);
            this.Controls.Add(this.btnViewMembers);
            this.Controls.Add(this.btnTimeOut);
            this.Controls.Add(this.btnTimeIn);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblWelcome);
            this.MaximizeBox = false;
            this.Name = "StaffDashboardForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Staff Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblWelcome;
        private Button btnTimeIn;
        private Button btnTimeOut;
        private Button btnViewMembers;
        private Button btnLogout;
        private Label lblStatus;
        private ListBox lstExpiringMembers;
        private Label lblExpiringMembers;
    }
}
