using WinFormsApp11.Data;
using WinFormsApp11.Models;

namespace WinFormsApp11
{
    public partial class RegisterMemberForm : Form
    {
        private readonly DataManager _dataManager;

        public RegisterMemberForm()
        {
            InitializeComponent();
            _dataManager = new DataManager();
            cmbMemberType.SelectedIndex = 1;
            cmbMemberChoice.SelectedIndex = 1;
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter member name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please enter address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbMemberType.SelectedIndex < 0)
            {
                MessageBox.Show("Please select member type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbMemberChoice.SelectedIndex < 0)
            {
                MessageBox.Show("Please select membership duration.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var member = new Member
            {
                Name = txtName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                MemberType = (MemberType)cmbMemberType.SelectedIndex,
                MemberChoice = (MemberChoice)cmbMemberChoice.SelectedIndex
            };

            _dataManager.AddMember(member);
            MessageBox.Show($"Member '{member.Name}' registered successfully!\nExpiration Date: {member.ExpirationDate:yyyy-MM-dd}", 
                "Registration Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Close();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
