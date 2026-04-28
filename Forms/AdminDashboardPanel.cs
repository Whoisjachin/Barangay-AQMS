using BrgyAQMS.Data;
using BrgyAQMS.Helpers;

namespace BrgyAQMS.Forms;

public partial class AdminDashboardPanel : UserControl
{
    public event EventHandler<string>? OnNavigate;

    public AdminDashboardPanel()
    {
        InitializeComponent();
    }

    private void AdminDashboardPanel_Load(object sender, EventArgs e)
    {
        try
        {
            DataGridViewStyler.Apply(dgvRecentActivity);
            ApplyModernGridStyle(dgvRecentActivity);
            picEmptyState.Image = ResourceLoader.Scale("2. Empty State Illustration _ No Records Found.png", 220, 220);
            LoadDashboardData();
            LoadRecentActivity();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AdminDashboardPanel_Load error: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    private void LoadDashboardData()
    {
        var summary = DatabaseManager.Instance.GetDashboardSummary();
        if (summary == null)
        {
            ToastHelper.Error("Failed to load dashboard data.");
            return;
        }

        AnimateCountLabel(lblResidentsValue, summary.TotalResidents);
        AnimateCountLabel(lblAppointmentsValue, summary.PendingAppointments);
        lblServersValue.Text = summary.ActiveQueuesCount.ToString("N0");
        lblHistoryValue.Text = summary.TotalTransactionsAllTime.ToString("N0");
        lblWalletValue.Text = summary.TransactionsReleasedToday.ToString("N0");
    }

    private void LoadRecentActivity()
    {
        var activities = DatabaseManager.Instance
            .FetchAllAuditLogs()
            .Take(10)
            .ToList();

        dgvRecentActivity.Rows.Clear();

        foreach (var (timestamp, action, performedBy) in activities)
        {
            dgvRecentActivity.Rows.Add(timestamp, action, performedBy);
        }

        var isEmpty = activities.Count == 0;
        picEmptyState.Visible = isEmpty;
        dgvRecentActivity.Visible = !isEmpty;

        // If empty, ensure picEmptyState is in front; if not empty, ensure grid is in front
        if (isEmpty)
        {
            picEmptyState.BringToFront();
        }
        else
        {
            dgvRecentActivity.BringToFront();
        }
    }

    private static void ApplyModernGridStyle(DataGridView grid)
    {
        grid.RowTemplate.Height = 40;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.None;
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 245, 255);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 53, 128);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
        grid.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        grid.BackgroundColor = Color.White;
        grid.GridColor = Color.FromArgb(230, 235, 245);
    }

    private static void AnimateCountLabel(Label label, int target)
    {
        var timer = new System.Windows.Forms.Timer { Interval = 20 };
        var current = 0;
        var step = Math.Max(1, target / 20);
        timer.Tick += (_, _) =>
        {
            current = Math.Min(target, current + step);
            label.Text = current.ToString("N0");
            if (current >= target)
            {
                timer.Stop();
                timer.Dispose();
            }
        };
        timer.Start();
    }
}
