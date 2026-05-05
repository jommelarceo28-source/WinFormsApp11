namespace WinFormsApp11
{
    partial class RegisterMemberForm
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
            this.lblAddress = new Label();
            this.txtAddress = new TextBox();
            this.lblMemberType = new Label();
            this.cmbMemberType = new ComboBox();
            this.lblMemberChoice = new Label();
            this.cmbMemberChoice = new ComboBox();
            this.btnRegister = new Button();
            this.btnCancel = new Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(150, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(150, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Register Member";

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(50, 60);
            this.lblName.Name = "lblName";
            this.lblName.Size = new Size(39, 15);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Name:";

            // txtName
            this.txtName.Location = new Point(150, 60);
            this.txtName.Name = "txtName";
            this.txtName.Size = new Size(250, 23);
            this.txtName.TabIndex = 0;

            // lblAddress
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new Point(50, 100);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new Size(52, 15);
            this.lblAddress.TabIndex = 2;
            this.lblAddress.Text = "Address:";

            // txtAddress
            this.txtAddress.Location = new Point(150, 100);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new Size(250, 60);
            this.txtAddress.TabIndex = 1;

            // lblMemberType
            this.lblMemberType.AutoSize = true;
            this.lblMemberType.Location = new Point(50, 170);
            this.lblMemberType.Name = "lblMemberType";
            this.lblMemberType.Size = new Size(80, 15);
            this.lblMemberType.TabIndex = 3;
            this.lblMemberType.Text = "Member Type:";

            // cmbMemberType
            this.cmbMemberType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMemberType.FormattingEnabled = true;
            this.cmbMemberType.Items.AddRange(new object[] { "Student", "Regular" });
            this.cmbMemberType.Location = new Point(150, 170);
            this.cmbMemberType.Name = "cmbMemberType";
            this.cmbMemberType.Size = new Size(250, 23);
            this.cmbMemberType.TabIndex = 2;

            // lblMemberChoice
            this.lblMemberChoice.AutoSize = true;
            this.lblMemberChoice.Location = new Point(50, 210);
            this.lblMemberChoice.Name = "lblMemberChoice";
            this.lblMemberChoice.Size = new Size(88, 15);
            this.lblMemberChoice.TabIndex = 4;
            this.lblMemberChoice.Text = "Membership (";

            // cmbMemberChoice
            this.cmbMemberChoice.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMemberChoice.FormattingEnabled = true;
            this.cmbMemberChoice.Items.AddRange(new object[] { "Daily", "Monthly", "Yearly" });
            this.cmbMemberChoice.Location = new Point(150, 210);
            this.cmbMemberChoice.Name = "cmbMemberChoice";
            this.cmbMemberChoice.Size = new Size(250, 23);
            this.cmbMemberChoice.TabIndex = 3;

            // btnRegister
            this.btnRegister.Location = new Point(200, 260);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new Size(90, 30);
            this.btnRegister.TabIndex = 4;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new EventHandler(this.BtnRegister_Click);

            // btnCancel
            this.btnCancel.Location = new Point(310, 260);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(90, 30);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new EventHandler(this.BtnCancel_Click);

            // RegisterMemberForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(450, 310);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.cmbMemberChoice);
            this.Controls.Add(this.lblMemberChoice);
            this.Controls.Add(this.cmbMemberType);
            this.Controls.Add(this.lblMemberType);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblTitle);
            this.MaximizeBox = false;
            this.Name = "RegisterMemberForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Register New Member";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblMemberType;
        private ComboBox cmbMemberType;
        private Label lblMemberChoice;
        private ComboBox cmbMemberChoice;
        private Button btnRegister;
        private Button btnCancel;
    }
}
