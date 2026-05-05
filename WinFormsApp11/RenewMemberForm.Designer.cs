namespace WinFormsApp11
{
    partial class RenewMemberForm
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
            this.lblMemberName = new Label();
            this.lblMemberNameValue = new Label();
            this.lblCurrentExpiration = new Label();
            this.lblCurrentExpirationValue = new Label();
            this.lblNewMemberChoice = new Label();
            this.cmbMemberChoice = new ComboBox();
            this.lblNewExpiration = new Label();
            this.lblNewExpirationValue = new Label();
            this.btnRenew = new Button();
            this.btnCancel = new Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(150, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(130, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Renew Member";

            // lblMemberName
            this.lblMemberName.AutoSize = true;
            this.lblMemberName.Location = new Point(50, 60);
            this.lblMemberName.Name = "lblMemberName";
            this.lblMemberName.Size = new Size(89, 15);
            this.lblMemberName.TabIndex = 1;
            this.lblMemberName.Text = "Member Name:";

            // lblMemberNameValue
            this.lblMemberNameValue.AutoSize = true;
            this.lblMemberNameValue.Location = new Point(150, 60);
            this.lblMemberNameValue.Name = "lblMemberNameValue";
            this.lblMemberNameValue.Size = new Size(39, 15);
            this.lblMemberNameValue.TabIndex = 2;
            this.lblMemberNameValue.Text = "Name";

            // lblCurrentExpiration
            this.lblCurrentExpiration.AutoSize = true;
            this.lblCurrentExpiration.Location = new Point(50, 100);
            this.lblCurrentExpiration.Name = "lblCurrentExpiration";
            this.lblCurrentExpiration.Size = new Size(115, 15);
            this.lblCurrentExpiration.TabIndex = 3;
            this.lblCurrentExpiration.Text = "Current Expiration:";

            // lblCurrentExpirationValue
            this.lblCurrentExpirationValue.AutoSize = true;
            this.lblCurrentExpirationValue.Location = new Point(150, 100);
            this.lblCurrentExpirationValue.Name = "lblCurrentExpirationValue";
            this.lblCurrentExpirationValue.Size = new Size(32, 15);
            this.lblCurrentExpirationValue.TabIndex = 4;
            this.lblCurrentExpirationValue.Text = "Date";

            // lblNewMemberChoice
            this.lblNewMemberChoice.AutoSize = true;
            this.lblNewMemberChoice.Location = new Point(50, 140);
            this.lblNewMemberChoice.Name = "lblNewMemberChoice";
            this.lblNewMemberChoice.Size = new Size(88, 15);
            this.lblNewMemberChoice.TabIndex = 5;
            this.lblNewMemberChoice.Text = "New Duration:";

            // cmbMemberChoice
            this.cmbMemberChoice.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMemberChoice.FormattingEnabled = true;
            this.cmbMemberChoice.Items.AddRange(new object[] { "Daily", "Monthly", "Yearly" });
            this.cmbMemberChoice.Location = new Point(150, 140);
            this.cmbMemberChoice.Name = "cmbMemberChoice";
            this.cmbMemberChoice.Size = new Size(200, 23);
            this.cmbMemberChoice.TabIndex = 0;
            this.cmbMemberChoice.SelectedIndexChanged += new EventHandler(this.CmbMemberChoice_SelectedIndexChanged);

            // lblNewExpiration
            this.lblNewExpiration.AutoSize = true;
            this.lblNewExpiration.Location = new Point(50, 180);
            this.lblNewExpiration.Name = "lblNewExpiration";
            this.lblNewExpiration.Size = new Size(93, 15);
            this.lblNewExpiration.TabIndex = 6;
            this.lblNewExpiration.Text = "New Expiration:";

            // lblNewExpirationValue
            this.lblNewExpirationValue.AutoSize = true;
            this.lblNewExpirationValue.Location = new Point(150, 180);
            this.lblNewExpirationValue.Name = "lblNewExpirationValue";
            this.lblNewExpirationValue.Size = new Size(32, 15);
            this.lblNewExpirationValue.TabIndex = 7;
            this.lblNewExpirationValue.Text = "Date";

            // btnRenew
            this.btnRenew.Location = new Point(150, 230);
            this.btnRenew.Name = "btnRenew";
            this.btnRenew.Size = new Size(90, 30);
            this.btnRenew.TabIndex = 1;
            this.btnRenew.Text = "Renew";
            this.btnRenew.UseVisualStyleBackColor = true;
            this.btnRenew.Click += new EventHandler(this.BtnRenew_Click);

            // btnCancel
            this.btnCancel.Location = new Point(260, 230);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(90, 30);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new EventHandler(this.BtnCancel_Click);

            // RenewMemberForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(400, 280);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnRenew);
            this.Controls.Add(this.lblNewExpirationValue);
            this.Controls.Add(this.lblNewExpiration);
            this.Controls.Add(this.cmbMemberChoice);
            this.Controls.Add(this.lblNewMemberChoice);
            this.Controls.Add(this.lblCurrentExpirationValue);
            this.Controls.Add(this.lblCurrentExpiration);
            this.Controls.Add(this.lblMemberNameValue);
            this.Controls.Add(this.lblMemberName);
            this.Controls.Add(this.lblTitle);
            this.MaximizeBox = false;
            this.Name = "RenewMemberForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Renew Member";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitle;
        private Label lblMemberName;
        private Label lblMemberNameValue;
        private Label lblCurrentExpiration;
        private Label lblCurrentExpirationValue;
        private Label lblNewMemberChoice;
        private ComboBox cmbMemberChoice;
        private Label lblNewExpiration;
        private Label lblNewExpirationValue;
        private Button btnRenew;
        private Button btnCancel;
    }
}
