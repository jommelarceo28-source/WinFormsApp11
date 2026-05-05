using WinFormsApp11.Data;
using WinFormsApp11.Models;

namespace WinFormsApp11
{
    public partial class Form1 : Form
    {
        private readonly DataManager _dataManager;

        public Form1()
        {
            InitializeComponent();
            _dataManager = new DataManager();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            var loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                if (loginForm.AuthenticatedOwner != null)
                {
                    var ownerDashboard = new OwnerDashboardForm(loginForm.AuthenticatedOwner);
                    ownerDashboard.ShowDialog();
                }
                else if (loginForm.AuthenticatedStaff != null)
                {
                    var staffDashboard = new StaffDashboardForm(loginForm.AuthenticatedStaff);
                    staffDashboard.ShowDialog();
                }
            }

            Application.Exit();
        }
    }
}
