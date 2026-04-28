using BrgyAQMS.Data;
using BrgyAQMS.Enums;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;
using Guna.UI2.WinForms;
using System.Drawing.Drawing2D;

namespace BrgyAQMS.Forms;

/// <summary>
/// UserAccountsForm - Dark theme staff account management
/// Refactored with Guna2 controls to match MainDashboard aesthetic
/// </summary>
public partial class UserAccountsForm : Form
{
    private readonly Admin _admin;

    // Dark theme colors (matching MainDashboard & ucDashboard)
    private readonly Color COLOR_BG_DARK = Color.FromArgb(15, 23, 42);      // #0F172A
    private readonly Color COLOR_CARD_BG = Color.FromArgb(28, 37, 59);       // #1C253B
    private readonly Color COLOR_TEXT_PRIMARY = Color.White;
    private readonly Color COLOR_TEXT_SECONDARY = Color.FromArgb(148, 163, 184);  // #94A3B8
    private readonly Color COLOR_INPUT_BG = Color.FromArgb(28, 37, 59);     // #1C253B
    private readonly Color COLOR_ACCENT_BLUE = Color.FromArgb(52, 152, 219); // #3498DB
    private readonly Color COLOR_ACCENT_GOLD = Color.FromArgb(234, 179, 8);  // #EAB308

    public UserAccountsForm(Admin admin)
    {
        InitializeComponent();

        var lblNote = new Label();
        lblNote.Text = "ℹ Resident accounts are created via the Login screen → Register link.";
        lblNote.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);
        lblNote.ForeColor = Color.FromArgb(100, 120, 140);
        lblNote.AutoSize = false;
        lblNote.Size = new Size(pnlAddUserCard.Width - 48, 36);
        lblNote.TextAlign = ContentAlignment.TopLeft;
        lblNote.Location = new Point(btnAddUser.Left, btnAddUser.Bottom + 12);
        pnlAddUserCard.Controls.Add(lblNote);

        _admin = admin;
        ApplyDarkTheme();
        StyleActionButtons();
        lblUserStatus.Visible = false;
        UiStyler.StyleDataGridView(dgvUsers);
        OverrideDarkThemeForGrid();
        dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;
        Load += UserAccountsForm_Load;
    }

    // ── Apply Dark Theme Styling ─────────────────────────────────────────
    private void ApplyDarkTheme()
    {
        // Form background
        BackColor = COLOR_BG_DARK;

        // Left panel (Add User section)
        pnlLeft.BackColor = COLOR_BG_DARK;  // Dark background for contrast with white card

        // Add User Card - Modern white card styling
        pnlAddUserCard.BackColor = Color.White;
        pnlAddUserCard.FillColor = Color.White;

        // Input styling
        ApplyGuna2TextBoxStyle(txtNewUsername);
        ApplyGuna2TextBoxStyle(txtNewPassword);
        ApplyGuna2ComboBoxStyle(cmbNewBarangay);

        // Password panel - matches input field styling
        pnlPassword.BackColor = Color.FromArgb(250, 252, 254);
        picTogglePwd.BackColor = Color.FromArgb(250, 252, 254);
        picTogglePwd.SizeMode = PictureBoxSizeMode.CenterImage;
        picTogglePwd.BringToFront();

        // Add User button - Modern dark navy with icon
        btnAddUser.FillColor = Color.FromArgb(25, 40, 65);  // Dark navy
        btnAddUser.BackColor = Color.FromArgb(25, 40, 65);
        btnAddUser.ForeColor = Color.White;
        btnAddUser.BorderRadius = 14;  // Improved rounded corners
        btnAddUser.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

        // Right panel (Staff Accounts) - white card
        pnlRight.BackColor = Color.White;
        pnlRightHead.BackColor = Color.Transparent;
        pnlActions.BackColor = Color.Transparent;

        // Labels - Modern dark blue
        lblUsr.ForeColor = Color.FromArgb(25, 40, 65);      // Dark blue
        lblPwd.ForeColor = Color.FromArgb(25, 40, 65);      // Dark blue
        lblAssign.ForeColor = Color.FromArgb(25, 40, 65);   // Dark blue
        lblUsersTitle.ForeColor = Color.FromArgb(25, 40, 65);   // Dark blue
        lblUserCount.ForeColor = Color.FromArgb(140, 150, 160); // Light gray
    }

    /// <summary>
    /// Applies modern light theme styling to a Guna2TextBox
    /// </summary>
    private void ApplyGuna2TextBoxStyle(Guna2TextBox textBox)
    {
        textBox.FillColor = Color.FromArgb(250, 252, 254);      // Very light blue
        textBox.BackColor = Color.FromArgb(250, 252, 254);
        textBox.ForeColor = Color.FromArgb(25, 40, 65);         // Dark blue text
        textBox.BorderColor = Color.FromArgb(200, 210, 220);    // Subtle gray border
        textBox.BorderRadius = 12;  // Improved rounded corners
        textBox.BorderThickness = 1;
        textBox.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        textBox.PlaceholderText = textBox.PlaceholderText ?? "";
        textBox.PlaceholderForeColor = Color.FromArgb(140, 150, 160);  // Light gray placeholder

        // Focus state styling
        textBox.FocusedState.BorderColor = Color.FromArgb(52, 152, 219);  // Blue focus
    }

    /// <summary>
    /// Applies modern light theme styling to a Guna2ComboBox
    /// </summary>
    private void ApplyGuna2ComboBoxStyle(Guna2ComboBox comboBox)
    {
        comboBox.FillColor = Color.FromArgb(250, 252, 254);     // Very light blue
        comboBox.BackColor = Color.FromArgb(250, 252, 254);
        comboBox.ForeColor = Color.FromArgb(25, 40, 65);        // Dark blue text
        comboBox.BorderColor = Color.FromArgb(200, 210, 220);   // Subtle gray border
        comboBox.BorderRadius = 12;  // Improved rounded corners
        comboBox.BorderThickness = 1;
        comboBox.Font = new Font("Segoe UI", 10f, FontStyle.Regular);

        // Focus state styling
        comboBox.FocusedState.BorderColor = Color.FromArgb(52, 152, 219);  // Blue focus
    }

    /// <summary>
    /// Override UiStyler grid colors for modern light theme
    /// </summary>
    private void OverrideDarkThemeForGrid()
    {
        dgvUsers.BackgroundColor = Color.White;
        dgvUsers.GridColor = Color.FromArgb(230, 235, 245);  // Light gray grid lines

        dgvUsers.DefaultCellStyle.BackColor = Color.White;
        dgvUsers.DefaultCellStyle.ForeColor = Color.FromArgb(25, 40, 65);  // Dark blue text
        dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 10f);
        dgvUsers.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
        dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);  // Blue selection
        dgvUsers.DefaultCellStyle.SelectionForeColor = Color.White;

        dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);  // Light gray
        dgvUsers.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(25, 40, 65);

        dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 40, 65);  // Dark blue headers
        dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        dgvUsers.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 8, 5, 8);
        dgvUsers.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
    }

    // ── Action buttons styling ──────────────────────────────
    private void StyleActionButtons()
    {
        // Buttons are now styled in Designer with modern outline style
        // No additional styling needed
    }

    // ── Load ─────────────────────────────────────────────────────────
    private void UserAccountsForm_Load(object? sender, EventArgs e)
    {
        cmbNewBarangay.DataSource = DatabaseManager.Instance.FetchBarangays();
        cmbNewBarangay.DisplayMember = "Name";
        cmbNewBarangay.ValueMember = "BarangayID";

        // Initialize password toggle icon - ensure it's visible and properly sized
        InitializePasswordToggle();

        LoadUsers();
    }

    /// <summary>
    /// Initialize password toggle icon with proper sizing and styling
    /// </summary>
    private void InitializePasswordToggle()
    {
        try
        {
            // Start with password HIDDEN (show as bullets, like login form)
            txtNewPassword.UseSystemPasswordChar = true;
            txtNewPassword.PasswordChar = '•';  // Show as bullet points initially

            // Load the eye_closed icon since password is hidden
            var eyeIcon = global::BrgyAQMS.Properties.Resources.eye_closed;

            if (eyeIcon != null)
            {
                // Scale the icon to 24x24 for better visibility
                picTogglePwd.Image = ScaleIcon(eyeIcon, 24, 24);
            }

            // Ensure picture box is visible and properly positioned
            picTogglePwd.Visible = true;
            picTogglePwd.BringToFront();
        }
        catch
        {
            // If resources fail to load, just hide the toggle
            picTogglePwd.Visible = false;
        }
    }

    /// <summary>
    /// Scale an image to specified dimensions
    /// </summary>
    private Image ScaleIcon(Image original, int width, int height)
    {
        if (original == null) return null;
        var bitmap = new Bitmap(width, height);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(original, 0, 0, width, height);
        }
        return bitmap;
    }

    // ── Load / refresh grid ──────────────────────────────────────────
    private void LoadUsers()
    {
        var users = DatabaseManager.Instance.FetchUsers();
        var barangays = DatabaseManager.Instance.FetchBarangays()
                            .ToDictionary(b => b.BarangayID, b => b.Name);

        dgvUsers.Rows.Clear();
        int displayId = 1;
        foreach (var u in users)
        {
            string brgy = u is Staff s && barangays.TryGetValue(s.BarangayID, out var name)
                ? name : "All Barangays";

            // Store actual database user ID, not display ID
            dgvUsers.Rows.Add(
                u.UserID,  // Store actual database ID, not display ID
                u.Username,
                u.Role.ToString(),
                brgy,
                u.IsActive ? "Active" : "Inactive");

            displayId++;
        }

        int total = users.Count;
        int active = users.Count(u => u.IsActive);
        lblUserCount.Text = $"{active} active / {total} total";

        picEmptyUsers.Image = Helpers.ResourceLoader.Scale(
            "2. Empty State Illustration _ No Records Found.png", 160, 160);
        picEmptyUsers.Visible = total == 0;
        if (picEmptyUsers.Visible)
            picEmptyUsers.Location = new Point(
                (dgvUsers.Width - picEmptyUsers.Width) / 2,
                (dgvUsers.Height - picEmptyUsers.Height) / 2 + 44);

        UpdateActionButtonsState();
    }

    private void dgvUsers_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateActionButtonsState();
    }

    private void UpdateActionButtonsState()
    {
        var (uid, _, isActive, isAdmin) = GetSelectedUser();

        if (uid < 0)
        {
            btnDeactivate.Enabled = false;
            btnReactivate.Enabled = false;
            btnDeleteUser.Enabled = false;
            return;
        }

        if (isAdmin)
        {
            btnDeactivate.Enabled = false;
            btnReactivate.Enabled = false;
            btnDeleteUser.Enabled = false;
            return;
        }

        btnDeactivate.Enabled = isActive;
        btnReactivate.Enabled = !isActive;
        btnDeleteUser.Enabled = !isActive;
    }

    // ── Cell formatting — colour-code status column ───────────────────
    private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex != 4 || e.Value == null) return;

        (e.CellStyle.BackColor, e.CellStyle.ForeColor) = e.Value.ToString() switch
        {
            "Active" => (Color.FromArgb(34, 139, 34), Color.White),  // Green badge
            "Inactive" => (Color.FromArgb(220, 53, 69), Color.White),  // Red badge
            _ => (Color.White, Color.FromArgb(25, 40, 65))
        };

        e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
    }

    // ── Helper — get selected user from grid ─────────────────────────
    private (int userId, string username, bool isActive, bool isAdmin) GetSelectedUser()
    {
        if (dgvUsers.SelectedRows.Count == 0)
            return (-1, string.Empty, false, false);

        var row = dgvUsers.SelectedRows[0];
        int uid = Convert.ToInt32(row.Cells[0].Value);      // ID column
        string uname = Convert.ToString(row.Cells[1].Value) ?? string.Empty;  // Username column
        string role = Convert.ToString(row.Cells[2].Value) ?? string.Empty;  // Role column
        bool active = Convert.ToString(row.Cells[4].Value) == "Active";      // Status column
        bool isAdmin = role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

        return (uid, uname, active, isAdmin);
    }

    // ── Add account ──────────────────────────────────────────────────
    private void btnAddUser_Click(object sender, EventArgs e)
    {
        string username = txtNewUsername.Text.Trim();
        string password = txtNewPassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            ShowStatus("Username and password are required.", error: true);
            return;
        }

        if (password.Length < 8)
        {
            ShowStatus("Password must be at least 8 characters.", error: true);
            return;
        }

        // This form creates Staff accounts only.

        if (DatabaseManager.Instance.FetchUsers().Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            ShowStatus("Username already exists.", error: true);
            return;
        }

        int brgyID = (int)cmbNewBarangay.SelectedValue!;
        string brgyName = (cmbNewBarangay.SelectedItem as Barangay)?.Name ?? string.Empty;
        string hash = User.HashPassword(password);
        var newStaff = new Staff(0, username, hash, brgyID, brgyName);

        if (DatabaseManager.Instance.InsertUser(newStaff, hash))
        {
            ToastNotification.Show($"Account '{username}' created.", ToastType.Success);
            txtNewUsername.Clear();
            txtNewPassword.Clear();
            ShowStatus(string.Empty);
            LoadUsers();
        }
        else
        {
            ShowStatus("Failed to create account.", error: true);
        }
    }

    // ── Deactivate ───────────────────────────────────────────────────
    private void btnDeactivate_Click(object sender, EventArgs e)
    {
        var (uid, uname, isActive, isAdmin) = GetSelectedUser();

        if (uid < 0)
        {
            ToastNotification.Show("Select a user first.", ToastType.Warning);
            return;
        }

        if (isAdmin)
        {
            ToastNotification.Show("Cannot deactivate the admin account.", ToastType.Error);
            return;
        }

        if (!isActive)
        {
            ToastNotification.Show($"'{uname}' is already inactive.", ToastType.Warning);
            return;
        }

        if (MessageBox.Show(
                $"Deactivate '{uname}'?\n\nThey will no longer be able to log in.",
                "Confirm Deactivate",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes) return;

        if (DatabaseManager.Instance.DeactivateUser(uid))
        {
            ToastNotification.Show($"'{uname}' has been deactivated.", ToastType.Warning);
            LoadUsers();
        }
        else
        {
            ToastNotification.Show("Failed to deactivate user.", ToastType.Error);
        }
    }

    // ── Reactivate ───────────────────────────────────────────────────
    private void btnReactivate_Click(object sender, EventArgs e)
    {
        var (uid, uname, isActive, isAdmin) = GetSelectedUser();

        if (uid < 0)
        {
            ToastNotification.Show("Select a user first.", ToastType.Warning);
            return;
        }

        if (isActive)
        {
            ToastNotification.Show($"'{uname}' is already active.", ToastType.Warning);
            return;
        }

        if (MessageBox.Show(
                $"Reactivate '{uname}'?\n\nThey will be able to log in again.",
                "Confirm Reactivate",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;

        if (DatabaseManager.Instance.ReactivateUser(uid))
        {
            ToastNotification.Show($"'{uname}' has been reactivated.", ToastType.Success);
            LoadUsers();
        }
        else
        {
            ToastNotification.Show("Failed to reactivate user.", ToastType.Error);
        }
    }

    // ── Delete ───────────────────────────────────────────────────────
    private void btnDeleteUser_Click(object sender, EventArgs e)
    {
        var (uid, uname, isActive, isAdmin) = GetSelectedUser();

        if (uid < 0)
        {
            ToastNotification.Show("Select a user first.", ToastType.Warning);
            return;
        }

        if (isAdmin)
        {
            ToastNotification.Show("Cannot delete the admin account.", ToastType.Error);
            return;
        }

        if (isActive)
        {
            ToastNotification.Show("Deactivate this account before deleting.", ToastType.Warning);
            return;
        }

        if (MessageBox.Show(
                $"Permanently delete '{uname}'?\n\nThis cannot be undone.\nAccounts with transaction history cannot be deleted.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes) return;

        bool deleted = DatabaseManager.Instance.DeleteUser(uid, out string reason);

        if (deleted)
        {
            ToastNotification.Show($"'{uname}' has been deleted.", ToastType.Success);
            LoadUsers();
        }
        else
        {
            ToastNotification.Show(reason, ToastType.Error);
        }
    }

    // ── Password toggle ──────────────────────────────────────────────
    private void picTogglePwd_Click(object sender, EventArgs e)
    {
        // Toggle between hidden (bullets) and visible (text) password
        txtNewPassword.UseSystemPasswordChar = !txtNewPassword.UseSystemPasswordChar;

        // Set the display mode
        if (txtNewPassword.UseSystemPasswordChar)
        {
            // Hide password - show as bullet points
            txtNewPassword.PasswordChar = '•';
        }
        else
        {
            // Show password - display as plain text
            txtNewPassword.PasswordChar = '\0';
        }

        // Update the icon based on new visibility state
        try
        {
            var eyeIcon = txtNewPassword.UseSystemPasswordChar
                ? global::BrgyAQMS.Properties.Resources.eye_closed  // Closed eye when hidden
                : global::BrgyAQMS.Properties.Resources.eye_open;   // Open eye when visible

            if (eyeIcon != null)
            {
                picTogglePwd.Image = ScaleIcon(eyeIcon, 24, 24);
            }
        }
        catch
        {
            // Silently handle any icon loading errors
        }

        picTogglePwd.BringToFront();
        txtNewPassword.Focus();

        // Maintain cursor position when toggling
        txtNewPassword.SelectionStart = txtNewPassword.Text.Length;
        txtNewPassword.SelectionLength = 0;
    }

    // ── Inline status label helper ────────────────────────────────────
    private void ShowStatus(string msg, bool error = false)
    {
        if (string.IsNullOrWhiteSpace(msg))
        {
            lblUserStatus.Visible = false;
            return;
        }

        lblUserStatus.Text = msg;
        lblUserStatus.ForeColor = error ? Color.FromArgb(239, 68, 68) : Color.FromArgb(34, 197, 94);
        lblUserStatus.Visible = true;
    }
}
