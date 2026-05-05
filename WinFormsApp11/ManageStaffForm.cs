using WinFormsApp11.Data;
using WinFormsApp11.Models;

namespace WinFormsApp11
{
    public partial class ManageStaffForm : Form
    {
        private readonly DataManager _dataManager;

        public ManageStaffForm()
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

            if (dataGridViewStaff.Columns.Count > 0)
            {
                dataGridViewStaff.Columns["Id"].Width = 40;
                dataGridViewStaff.Columns["Name"].Width = 150;
                dataGridViewStaff.Columns["Username"].Width = 120;
                dataGridViewStaff.Columns["IsActive"].Width = 80;
                dataGridViewStaff.Columns["Password"].Visible = false;
                dataGridViewStaff.Columns["CreatedAt"].Visible = false;
            }
        }

        private void BtnAddStaff_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter staff name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existingStaff = _dataManager.GetAllStaff().FirstOrDefault(s => s.Username == txtUsername.Text);
            if (existingStaff != null)
            {
                MessageBox.Show("Username already exists.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newStaff = new Staff
            {
                Name = txtName.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text
            };

            _dataManager.AddStaff(newStaff);
            MessageBox.Show($"Staff '{newStaff.Name}' added successfully!", "Add Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();

            LoadStaff();
        }

        private void BtnRemoveStaff_Click(object? sender, EventArgs e)
        {
            if (dataGridViewStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a staff member to remove.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dataGridViewStaff.SelectedRows[0];
            if (int.TryParse(selectedRow.Cells["Id"].Value.ToString(), out int staffId))
            {
                var result = MessageBox.Show("Are you sure you want to remove this staff member?", "Confirm Removal", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _dataManager.DeleteStaff(staffId);
                    MessageBox.Show("Staff member removed successfully!", "Removal Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStaff();
                }
            }
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
