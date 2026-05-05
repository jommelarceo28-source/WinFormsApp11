using WinFormsApp11.Data;

namespace WinFormsApp11
{
    public partial class MembersListForm : Form
    {
        private readonly DataManager _dataManager;

        public MembersListForm()
        {
            InitializeComponent();
            _dataManager = new DataManager();
            LoadMembers();
        }

        private void LoadMembers()
        {
            dataGridViewMembers.DataSource = null;

            var members = _dataManager.GetAllMembers();
            var bindingSource = new BindingSource(members, null);
            dataGridViewMembers.DataSource = bindingSource;

            // Configure columns
            if (dataGridViewMembers.Columns.Count > 0)
            {
                dataGridViewMembers.Columns["Id"].Width = 40;
                dataGridViewMembers.Columns["Name"].Width = 120;
                dataGridViewMembers.Columns["Address"].Width = 150;
                dataGridViewMembers.Columns["MemberType"].Width = 80;
                dataGridViewMembers.Columns["MemberChoice"].Width = 80;
                dataGridViewMembers.Columns["ExpirationDate"].Width = 100;
                dataGridViewMembers.Columns["IsActive"].Width = 60;

                // Hide unnecessary columns
                dataGridViewMembers.Columns["JoinDate"].Visible = false;
                dataGridViewMembers.Columns["CreatedAt"].Visible = false;
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadMembers();
            MessageBox.Show("Members list refreshed.", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
