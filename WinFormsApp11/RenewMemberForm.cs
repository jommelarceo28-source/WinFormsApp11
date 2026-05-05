using WinFormsApp11.Data;
using WinFormsApp11.Models;

namespace WinFormsApp11
{
    public partial class RenewMemberForm : Form
    {
        private readonly DataManager _dataManager;
        private readonly Member _member;

        public RenewMemberForm(Member member)
        {
            InitializeComponent();
            _dataManager = new DataManager();
            _member = member;

            lblMemberNameValue.Text = member.Name;
            lblCurrentExpirationValue.Text = member.ExpirationDate.ToString("yyyy-MM-dd");
            cmbMemberChoice.SelectedIndex = (int)member.MemberChoice;
        }

        private void CmbMemberChoice_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbMemberChoice.SelectedIndex >= 0)
            {
                var choice = (MemberChoice)cmbMemberChoice.SelectedIndex;
                var newDate = DateTime.Now.AddDays(1); // Start from tomorrow

                newDate = choice switch
                {
                    MemberChoice.Daily => DateTime.Now.AddDays(1),
                    MemberChoice.Monthly => DateTime.Now.AddMonths(1),
                    MemberChoice.Yearly => DateTime.Now.AddYears(1),
                    _ => DateTime.Now.AddMonths(1)
                };

                lblNewExpirationValue.Text = newDate.ToString("yyyy-MM-dd");
            }
        }

        private void BtnRenew_Click(object? sender, EventArgs e)
        {
            if (cmbMemberChoice.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a membership duration.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _member.MemberChoice = (MemberChoice)cmbMemberChoice.SelectedIndex;
            _member.JoinDate = DateTime.Now;
            _member.CalculateExpirationDate();
            _member.IsActive = true;

            _dataManager.UpdateMember(_member);

            MessageBox.Show($"Member '{_member.Name}' renewed successfully!\nNew Expiration Date: {_member.ExpirationDate:yyyy-MM-dd}", 
                "Renewal Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
