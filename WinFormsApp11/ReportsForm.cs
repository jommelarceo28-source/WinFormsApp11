using WinFormsApp11.Data;
using System.Text;

namespace WinFormsApp11
{
    public partial class ReportsForm : Form
    {
        private readonly DataManager _dataManager;

        public ReportsForm()
        {
            InitializeComponent();
            _dataManager = new DataManager();
            dtpFilterDate.Value = DateTime.Now;
            LoadReports();
        }

        private void LoadReports()
        {
            LoadTimeLogReport();
            LoadExpirationReport();
        }

        private void LoadTimeLogReport()
        {
            dataGridViewTimeLog.DataSource = null;

            var timeLogs = _dataManager.GetTimeLogsByDate(dtpFilterDate.Value);

            var reportData = timeLogs.Select(t => new
            {
                t.Id,
                StaffName = t.Staff?.Name ?? "Unknown",
                TimeIn = t.TimeIn.ToString("yyyy-MM-dd HH:mm:ss"),
                TimeOut = t.TimeOut?.ToString("yyyy-MM-dd HH:mm:ss") ?? "N/A",
                Duration = t.GetDuration()?.ToString(@"hh\:mm\:ss") ?? "Still Logged In"
            }).ToList();

            dataGridViewTimeLog.DataSource = reportData;

            if (dataGridViewTimeLog.Columns.Count > 0)
            {
                dataGridViewTimeLog.Columns["Id"].Width = 40;
                dataGridViewTimeLog.Columns["StaffName"].Width = 120;
                dataGridViewTimeLog.Columns["TimeIn"].Width = 150;
                dataGridViewTimeLog.Columns["TimeOut"].Width = 150;
                dataGridViewTimeLog.Columns["Duration"].Width = 120;
            }
        }

        private void LoadExpirationReport()
        {
            dataGridViewExpiration.DataSource = null;

            var members = _dataManager.GetAllMembers();

            var reportData = members.Select(m => new
            {
                m.Id,
                m.Name,
                m.MemberType,
                m.MemberChoice,
                ExpirationDate = m.ExpirationDate.ToString("yyyy-MM-dd"),
                DaysUntilExpiration = ((m.ExpirationDate - DateTime.Now).TotalDays).ToString("F0"),
                Status = m.IsExpired ? "Expired" : (m.NeedsRenewal ? "Needs Renewal" : "Active")
            }).ToList();

            dataGridViewExpiration.DataSource = reportData;

            if (dataGridViewExpiration.Columns.Count > 0)
            {
                dataGridViewExpiration.Columns["Id"].Width = 40;
                dataGridViewExpiration.Columns["Name"].Width = 120;
                dataGridViewExpiration.Columns["MemberType"].Width = 80;
                dataGridViewExpiration.Columns["MemberChoice"].Width = 80;
                dataGridViewExpiration.Columns["ExpirationDate"].Width = 100;
                dataGridViewExpiration.Columns["DaysUntilExpiration"].Width = 100;
                dataGridViewExpiration.Columns["Status"].Width = 100;
            }
        }

        private void BtnFilterByDate_Click(object? sender, EventArgs e)
        {
            LoadTimeLogReport();
            MessageBox.Show($"Time logs filtered for {dtpFilterDate.Value:yyyy-MM-dd}", "Filter Applied", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnExportTimeLog_Click(object? sender, EventArgs e)
        {
            ExportToCSV(dataGridViewTimeLog, "TimeLog");
        }

        private void BtnExportExpiration_Click(object? sender, EventArgs e)
        {
            ExportToCSV(dataGridViewExpiration, "MemberExpiration");
        }

        private void ExportToCSV(DataGridView dgv, string reportName)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    FileName = $"{reportName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                    Filter = "CSV Files (*.csv)|*.csv",
                    DefaultExt = "csv"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    var sb = new StringBuilder();

                    // Header
                    foreach (DataGridViewColumn column in dgv.Columns)
                    {
                        sb.Append("\"" + column.HeaderText + "\",");
                    }
                    sb.AppendLine();

                    // Data
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            sb.Append("\"" + (cell.Value?.ToString() ?? "") + "\",");
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(saveDialog.FileName, sb.ToString());
                    MessageBox.Show("Report exported successfully!", "Export Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting report: {ex.Message}", "Export Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
