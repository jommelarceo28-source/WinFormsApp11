using WinFormsApp11.Data;
using WinFormsApp11.Models;

namespace WinFormsApp11
{
    public partial class OwnerDashboardForm : Form
    {
        private readonly DataManager _dataManager;
        private readonly Owner _owner;

        public OwnerDashboardForm(Owner owner)
        {
            InitializeComponent();
            _dataManager = new DataManager();
            _owner = owner;
            lblWelcome.Text = $"Welcome {owner.FullName}";
            LoadExpiringMembers();
        }

        private void LoadExpiringMembers()
        {
            lstExpiringMembers.Items.Clear();
            var expiringMembers = _dataManager.GetMembersNeedingRenewal();

            foreach (var member in expiringMembers)
            {
                string daysLeft = ((member.ExpirationDate - DateTime.Now).TotalDays).ToString("F0");
                lstExpiringMembers.Items.Add($"{member.Name} - Expires in {daysLeft} days - Type: {member.MemberType} - {member.MemberChoice}");
            }
        }

        private void BtnViewMembers_Click(object? sender, EventArgs e)
        {
            var form = new MembersListForm();
            form.ShowDialog();
            LoadExpiringMembers();
        }

        private void BtnRegisterMember_Click(object? sender, EventArgs e)
        {
            var form = new RegisterMemberForm();
            form.ShowDialog();
            LoadExpiringMembers();
        }

        private void BtnViewStaff_Click(object? sender, EventArgs e)
        {
            var form = new StaffListForm();
            form.ShowDialog();
        }

        private void BtnManageStaff_Click(object? sender, EventArgs e)
        {
            var form = new ManageStaffForm();
            form.ShowDialog();
        }

        private void BtnViewReports_Click(object? sender, EventArgs e)
        {
            var form = new ReportsForm();
            form.ShowDialog();
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
