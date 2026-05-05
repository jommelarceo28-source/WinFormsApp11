using WinFormsApp11.Data;
using WinFormsApp11.Models;

namespace WinFormsApp11
{
    public partial class LoginForm : Form
    {
        private readonly DataManager _dataManager;
        public Owner? AuthenticatedOwner { get; private set; }
        public Staff? AuthenticatedStaff { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            _dataManager = new DataManager();

            // Initialize with default credentials if no data exists
            InitializeDefaultAccounts();
        }

        private void InitializeDefaultAccounts()
        {
            var owners = _dataManager.GetAllOwners();
            if (owners.Count == 0)
            {
                _dataManager.AddOwner(new Owner
                {
                    Username = "owner",
                    Password = "owner123",
                    FullName = "System Owner"
                });
            }

            var staff = _dataManager.GetAllStaff();
            if (staff.Count == 0)
            {
                _dataManager.AddStaff(new Staff
                {
                    Username = "staff",
                    Password = "staff123",
                    Name = "Default Staff"
                });
            }
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string userType = cmbUserType.SelectedItem?.ToString() ?? "Owner";

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (userType == "Owner")
            {
                AuthenticatedOwner = _dataManager.AuthenticateOwner(username, password);
                if (AuthenticatedOwner != null)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Invalid owner credentials.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                AuthenticatedStaff = _dataManager.AuthenticateStaff(username, password);
                if (AuthenticatedStaff != null)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Invalid staff credentials.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
