using WinFormsApp11.Data;
using WinFormsApp11.Models;

namespace WinFormsApp11
{
    public partial class StaffDashboardForm : Form
    {
        private readonly DataManager _dataManager;
        private readonly Staff _staff;
        private bool _isTimeIn;

        public StaffDashboardForm(Staff staff)
        {
            InitializeComponent();
            _dataManager = new DataManager();
            _staff = staff;
            lblWelcome.Text = $"Welcome {staff.Name}";
            UpdateStatus();
            LoadExpiringMembers();
        }

        private void UpdateStatus()
        {
            var activeTimeLog = _dataManager.GetActiveTimeLog(_staff.Id);
            if (activeTimeLog != null)
            {
                _isTimeIn = true;
                lblStatus.Text = $"Status: ON (Logged in at {activeTimeLog.TimeIn:HH:mm:ss})";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                _isTimeIn = false;
                lblStatus.Text = "Status: Off";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void LoadExpiringMembers()
        {
            lstExpiringMembers.Items.Clear();
            var expiringMembers = _dataManager.GetMembersNeedingRenewal();

            if (expiringMembers.Count == 0)
            {
                lstExpiringMembers.Items.Add("No members need renewal");
            }
            else
            {
                foreach (var member in expiringMembers)
                {
                    string daysLeft = ((member.ExpirationDate - DateTime.Now).TotalDays).ToString("F0");
                    lstExpiringMembers.Items.Add($"{member.Name} - Expires in {daysLeft} days");
                }
            }
        }

        private void BtnTimeIn_Click(object? sender, EventArgs e)
        {
            if (_isTimeIn)
            {
                MessageBox.Show("You are already timed in.", "Time In", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var timeLog = new TimeLog
            {
                StaffId = _staff.Id,
                Staff = _staff,
                TimeIn = DateTime.Now
            };

            _dataManager.AddTimeLog(timeLog);
            UpdateStatus();
            MessageBox.Show($"Time in recorded at {DateTime.Now:HH:mm:ss}", "Time In", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnTimeOut_Click(object? sender, EventArgs e)
        {
            if (!_isTimeIn)
            {
                MessageBox.Show("You are not timed in.", "Time Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var timeLog = _dataManager.GetActiveTimeLog(_staff.Id);
            if (timeLog != null)
            {
                timeLog.TimeOut = DateTime.Now;
                _dataManager.UpdateTimeLog(timeLog);
                UpdateStatus();
                MessageBox.Show($"Time out recorded at {DateTime.Now:HH:mm:ss}", "Time Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnViewMembers_Click(object? sender, EventArgs e)
        {
            var form = new MembersListForm();
            form.ShowDialog();
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            if (_isTimeIn)
            {
                var result = MessageBox.Show("You are still timed in. Time out before logging out?", "Confirm Time Out", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    BtnTimeOut_Click(null, null);
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
