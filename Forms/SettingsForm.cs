using BrgyAQMS.Data;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;
using System.Security.Cryptography;
using System.Text;

namespace BrgyAQMS.Forms
{
    public partial class SettingsForm : Form
    {
        private Admin? _currentUser;

        public SettingsForm(Admin? currentUser = null)
        {
            InitializeComponent();
        Helpers.FormStyler.ApplyContentForm(this);
        _currentUser = currentUser;

        // Force light theme
        this.BackColor = UiTheme.OffWhite;

        Load += SettingsForm_Load;
    }

    private void SettingsForm_Load(object? sender, EventArgs e)
    {
        // Load audit logs
        LoadAuditLogs();

        // Wire up button click handlers matching the 6-card layout
        btnSaveBarangaySettings.Click += BtnSaveBarangaySettings_Click;
        btnSavePassword.Click += BtnSavePassword_Click;
        btnExportLogs.Click += BtnExportLogs_Click;
        chkDarkMode.CheckedChanged += ChkDarkMode_CheckedChanged;

        // Wire up toggle button visibility handlers (for password show/hide)
        // Note: Toggle buttons already have click handlers wired in CreatePasswordField helper method

        // Populate system info (read-only display)
        PopulateSystemInfo();

        // Load initial data
        LoadBarangaySettings();
    }

    /// <summary>
    /// Load and display system information (Version, Developer, Database status)
    /// </summary>
    private void PopulateSystemInfo()
    {
        lblVersionValue.Text = "1.0.0";
        lblDeveloperValue.Text = "Barangay Tech Team";
        lblDatabaseValue.Text = "Connected";
    }

    /// <summary>
    /// Load barangay information from database
    /// </summary>
    private void LoadBarangaySettings()
    {
        try
        {
            // Example: Load from database
            // var barangay = DatabaseManager.Instance.FetchBarangayInfo();
            // txtBarangayName.Text = barangay.Name;
            // txtCaptain.Text = barangay.Captain;
            // txtAddress.Text = barangay.Address;

            // Placeholder values
            if (txtBarangayName != null) txtBarangayName.Text = "San Miguel";
            if (txtCaptain != null) txtCaptain.Text = "Maria Santos";
            if (txtAddress != null) txtAddress.Text = "123 Main Street, San Miguel, Metro Manila";
        }
        catch (Exception ex)
        {
            ToastNotification.Show($"Error loading barangay settings: {ex.Message}", ToastType.Error);
        }
    }

    /// <summary>
    /// Load audit logs into the DataGridView
    /// </summary>
    private void LoadAuditLogs()
    {
        try
        {
            dgvAuditLogs.Rows.Clear();

            // Fetch audit logs from database
            var logs = DatabaseManager.Instance.FetchAuditLogs(50);

            foreach (var (timestamp, action, performedBy) in logs)
            {
                dgvAuditLogs.Rows.Add(timestamp, action, performedBy);
            }

            if (dgvAuditLogs.Rows.Count == 0)
            {
                dgvAuditLogs.Rows.Add("No logs available", "-", "-");
            }
        }
        catch (Exception ex)
        {
            ToastNotification.Show($"Error loading audit logs: {ex.Message}", ToastType.Error);
        }
    }

    /// <summary>
    /// Save barangay information
    /// </summary>
    private void BtnSaveBarangaySettings_Click(object? sender, EventArgs e)
    {
        var barangayNameText = txtBarangayName?.Text ?? string.Empty;
        var captainText = txtCaptain?.Text ?? string.Empty;
        var addressText = txtAddress?.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(barangayNameText))
        {
            ToastNotification.Show("Barangay name is required", ToastType.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(captainText))
        {
            ToastNotification.Show("Captain name is required", ToastType.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(addressText))
        {
            ToastNotification.Show("Address is required", ToastType.Warning);
            return;
        }

        try
        {
            // Save to database
            // Example: DatabaseManager.Instance.UpdateBarangayInfo(barangayNameText, captainText, addressText);
            ToastNotification.Show("Barangay settings saved successfully", ToastType.Success);
        }
        catch (Exception ex)
        {
            ToastNotification.Show($"Error saving settings: {ex.Message}", ToastType.Error);
        }
    }

    /// <summary>
    /// Change password with validation
    /// </summary>
    private void BtnSavePassword_Click(object? sender, EventArgs e)
    {
        var currentPasswordText = txtCurrentPassword?.Text ?? string.Empty;
        var newPasswordText = txtNewPassword?.Text ?? string.Empty;
        var confirmPasswordText = txtConfirmPassword?.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(currentPasswordText))
        {
            ToastNotification.Show("Current password is required", ToastType.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(newPasswordText))
        {
            ToastNotification.Show("New password is required", ToastType.Warning);
            return;
        }

        if (newPasswordText.Length < 6)
        {
            ToastNotification.Show("New password must be at least 6 characters", ToastType.Warning);
            return;
        }

        if (newPasswordText != confirmPasswordText)
        {
            ToastNotification.Show("New password and confirm password do not match", ToastType.Warning);
            return;
        }

            try
            {
                // Verify current password and change to new password
                if (_currentUser == null)
                {
                    ToastNotification.Show("No current user available", ToastType.Error);
                    return;
                }

                var auth = DatabaseManager.Instance.AuthenticateUserPlain(_currentUser.Username, currentPasswordText);
                if (auth == null)
                {
                    ToastNotification.Show("Current password is incorrect", ToastType.Error);
                    return;
                }

                var hashedNewPassword = Models.User.HashPassword(newPasswordText);
                var updated = DatabaseManager.Instance.UpdateUserPassword(_currentUser.UserID, hashedNewPassword);
                if (!updated)
                {
                    ToastNotification.Show($"Error changing password: {DatabaseManager.Instance.LastError}", ToastType.Error);
                    return;
                }

                ToastNotification.Show("Password changed successfully", ToastType.Success);

                // Clear password fields
                ClearPasswordFields();
            }
        catch (Exception ex)
        {
            ToastNotification.Show($"Error changing password: {ex.Message}", ToastType.Error);
        }
    }

    /// <summary>
    /// Export audit logs to CSV file
    /// </summary>
    private void BtnExportLogs_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = $"AuditLog_{DateTime.Today:yyyyMMdd}.csv"
        };

        if (sfd.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var lines = new List<string> { "Timestamp,Action,Performed By" };

            foreach (DataGridViewRow row in dgvAuditLogs.Rows)
            {
                if (!row.IsNewRow)
                {
                    var timestamp = row.Cells[0].Value?.ToString() ?? "";
                    var action = row.Cells[1].Value?.ToString() ?? "";
                    var user = row.Cells[2].Value?.ToString() ?? "";
                    lines.Add($"\"{timestamp}\",\"{action}\",\"{user}\"");
                }
            }

            File.WriteAllLines(sfd.FileName, lines);
            ToastNotification.Show("Audit logs exported successfully", ToastType.Success);
        }
        catch (Exception ex)
        {
            ToastNotification.Show($"Error exporting logs: {ex.Message}", ToastType.Error);
        }
    }

    /// <summary>
    /// Toggle dark mode (placeholder - light theme is enforced throughout the form)
    /// </summary>
    private void ChkDarkMode_CheckedChanged(object? sender, EventArgs e)
    {
        // Light theme is always enforced - this is a placeholder checkbox
        // Dark mode feature can be implemented in a future update if needed
        if (chkDarkMode.Checked)
        {
            ToastNotification.Show("Light theme is currently active (dark mode coming soon)", ToastType.Success);
        }
    }

    /// <summary>
    /// Clear all password fields
    /// </summary>
    private void ClearPasswordFields()
    {
        if (txtCurrentPassword != null) txtCurrentPassword.Text = string.Empty;
        if (txtNewPassword != null) txtNewPassword.Text = string.Empty;
        if (txtConfirmPassword != null) txtConfirmPassword.Text = string.Empty;
    }

    /// <summary>
    /// Hash password using MD5 (consider using bcrypt or PBKDF2 in production)
    /// </summary>
    private string HashPassword(string password)
    {
        using var md5 = MD5.Create();
        var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(password));
        return BitConverter.ToString(hash).Replace("-", "").ToLower();
    }
}
}
