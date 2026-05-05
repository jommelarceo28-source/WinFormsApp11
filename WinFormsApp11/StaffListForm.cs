using WinFormsApp11.Data;

namespace WinFormsApp11
{
    public partial class StaffListForm : Form
    {
        private readonly DataManager _dataManager;

        public StaffListForm()
        {
            InitializeComponent();
            _dataManager = new DataManager();
            LoadStaff();
        }

        private void LoadStaff()
        {
            dataGridViewStaff.DataSource = null;

            var staff = _dataManager.GetAllStaff();
            var bindingSource = new BindingSource(staff, null);
            dataGridViewStaff.DataSource = bindingSource;

            // Configure columns
            if (dataGridViewStaff.Columns.Count > 0)
            {
                dataGridViewStaff.Columns["Id"].Width = 40;
                dataGridViewStaff.Columns["Name"].Width = 150;
                dataGridViewStaff.Columns["Username"].Width = 120;
                dataGridViewStaff.Columns["IsActive"].Width = 80;

                // Hide password column
                dataGridViewStaff.Columns["Password"].Visible = false;
                dataGridViewStaff.Columns["CreatedAt"].Visible = false;
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadStaff();
            MessageBox.Show("Staff list refreshed.", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
