using BrgyAQMS.Properties;
using System.Drawing.Drawing2D;

namespace BrgyAQMS.Forms
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        // ===== CARD 1: BARANGAY INFORMATION =====
        private Label lblBarangayName = null!;
        private AntdUI.Input txtBarangayName = null!;
        private Label lblCaptain = null!;
        private AntdUI.Input txtCaptain = null!;
        private Label lblAddress = null!;
        private AntdUI.Input txtAddress = null!;
        private AntdUI.Button btnSaveBarangaySettings = null!;

        // ===== CARD 2: SECURITY (PASSWORDS) =====
        private Label lblCurrentPassword = null!;
        private AntdUI.Input txtCurrentPassword = null!;
        private Label lblNewPassword = null!;
        private AntdUI.Input txtNewPassword = null!;
        private Label lblConfirmPassword = null!;
        private AntdUI.Input txtConfirmPassword = null!;
        private AntdUI.Button btnSavePassword = null!;

        // ===== CARD 3: SYSTEM INFO =====
        private Label lblVersionLabel = null!;
        private Label lblVersionValue = null!;
        private Label lblDeveloperLabel = null!;
        private Label lblDeveloperValue = null!;
        private Label lblDatabaseLabel = null!;
        private Label lblDatabaseValue = null!;

        // ===== CARD 4: AUDIT LOGS =====
        private DataGridView dgvAuditLogs = null!;
        private AntdUI.Button btnExportLogs = null!;

        // ===== CARD 5: REGIONAL SETTINGS =====
        private Label lblLanguage = null!;
        private ComboBox cmbLanguage = null!;
        private Label lblTimezone = null!;
        private ComboBox cmbTimezone = null!;

        // ===== CARD 6: DISPLAY & THEME =====
        private CheckBox chkDarkMode = null!;

        // ===== CARD CONTAINERS =====
        private Panel pnlBarangayInfo = null!;
        private Panel pnlSecurity = null!;
        private Panel pnlSystemInfo = null!;
        private Panel pnlAuditLogs = null!;
        private Panel pnlRegionalSettings = null!;
        private Panel pnlDisplayTheme = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            Text = "Settings";
            Size = new Size(1400, 1000);
            BackColor = UiTheme.OffWhite;
            Padding = new Padding(0);
            AutoScroll = true;

            var pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.OffWhite,
                Padding = new Padding(12),
                AutoScroll = true
            };

            // ========== CARD 1: BARANGAY INFORMATION ==========
            pnlBarangayInfo = CreateCardPanel("BARANGAY INFORMATION", Resources.icon_building, 25, 25, 650, 520);

            lblBarangayName = new Label
            {
                Text = "Barangay Name:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(25, 70),
                Size = new Size(140, 30),
                AutoSize = false
            };

            txtBarangayName = new AntdUI.Input
            {
                Text = "San Miguel",
                Location = new Point(170, 70),
                Size = new Size(300, 45),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 11f)
            };
            txtBarangayName.GetType().GetProperty("Round")?.SetValue(txtBarangayName, true);
            txtBarangayName.GetType().GetProperty("AllowClear")?.SetValue(txtBarangayName, true);
            txtBarangayName.GetType().GetProperty("Padding")?.SetValue(txtBarangayName, new Padding(8));

            lblCaptain = new Label
            {
                Text = "Captain Name:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(25, 135),
                Size = new Size(140, 30),
                AutoSize = false
            };

            txtCaptain = new AntdUI.Input
            {
                Text = "Maria Santos",
                Location = new Point(170, 135),
                Size = new Size(300, 45),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 11f)
            };
            txtCaptain.GetType().GetProperty("Round")?.SetValue(txtCaptain, true);
            txtCaptain.GetType().GetProperty("AllowClear")?.SetValue(txtCaptain, true);
            txtCaptain.GetType().GetProperty("Padding")?.SetValue(txtCaptain, new Padding(8));

            lblAddress = new Label
            {
                Text = "Address:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(25, 200),
                Size = new Size(140, 30),
                AutoSize = false
            };

            txtAddress = new AntdUI.Input
            {
                Text = "123 Main Street",
                Location = new Point(170, 200),
                Size = new Size(300, 100),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 11f),
                Multiline = true
            };
            txtAddress.GetType().GetProperty("Round")?.SetValue(txtAddress, true);
            txtAddress.GetType().GetProperty("AllowClear")?.SetValue(txtAddress, true);
            txtAddress.GetType().GetProperty("Padding")?.SetValue(txtAddress, new Padding(8));

            btnSaveBarangaySettings = new AntdUI.Button
            {
                Text = "SAVE",
                Location = new Point(470, 430),
                Size = new Size(120, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            var btnSaveBarangayType = btnSaveBarangaySettings.GetType().GetProperty("Type");
            if (btnSaveBarangayType?.PropertyType.IsEnum == true)
            {
                var primaryType = Enum.GetNames(btnSaveBarangayType.PropertyType)
                    .FirstOrDefault(n => n.Equals("Primary", StringComparison.OrdinalIgnoreCase));
                if (primaryType is not null)
                    btnSaveBarangayType.SetValue(btnSaveBarangaySettings, Enum.Parse(btnSaveBarangayType.PropertyType, primaryType));
            }
            var btnSaveBarangayBackActive = btnSaveBarangaySettings.GetType().GetProperty("BackActive");
            if (btnSaveBarangayBackActive?.CanWrite == true && btnSaveBarangayBackActive.PropertyType == typeof(Color))
                btnSaveBarangayBackActive.SetValue(btnSaveBarangaySettings, UiTheme.PrimaryBlue);

            pnlBarangayInfo.Controls.Add(lblBarangayName);
            pnlBarangayInfo.Controls.Add(txtBarangayName);
            pnlBarangayInfo.Controls.Add(lblCaptain);
            pnlBarangayInfo.Controls.Add(txtCaptain);
            pnlBarangayInfo.Controls.Add(lblAddress);
            pnlBarangayInfo.Controls.Add(txtAddress);
            pnlBarangayInfo.Controls.Add(btnSaveBarangaySettings);

            // ========== CARD 2: SECURITY ==========
            pnlSecurity = CreateCardPanel("SECURITY", Resources.icon_shield, 700, 25, 650, 520);

            lblCurrentPassword = new Label
            {
                Text = "Current Password:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(25, 70),
                Size = new Size(140, 30),
                AutoSize = false
            };

            txtCurrentPassword = new AntdUI.Input
            {
                Location = new Point(170, 70),
                Size = new Size(300, 45),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 11f)
            };
            txtCurrentPassword.GetType().GetProperty("Round")?.SetValue(txtCurrentPassword, true);
            txtCurrentPassword.GetType().GetProperty("AllowClear")?.SetValue(txtCurrentPassword, true);
            txtCurrentPassword.GetType().GetProperty("PasswordChar")?.SetValue(txtCurrentPassword, '●');
            txtCurrentPassword.GetType().GetProperty("Padding")?.SetValue(txtCurrentPassword, new Padding(8));

            lblNewPassword = new Label
            {
                Text = "New Password:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(25, 135),
                Size = new Size(140, 30),
                AutoSize = false
            };

            txtNewPassword = new AntdUI.Input
            {
                Location = new Point(170, 135),
                Size = new Size(300, 45),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 11f)
            };
            txtNewPassword.GetType().GetProperty("Round")?.SetValue(txtNewPassword, true);
            txtNewPassword.GetType().GetProperty("AllowClear")?.SetValue(txtNewPassword, true);
            txtNewPassword.GetType().GetProperty("PasswordChar")?.SetValue(txtNewPassword, '●');
            txtNewPassword.GetType().GetProperty("Padding")?.SetValue(txtNewPassword, new Padding(8));

            lblConfirmPassword = new Label
            {
                Text = "Confirm Password:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(25, 200),
                Size = new Size(140, 30),
                AutoSize = false
            };

            txtConfirmPassword = new AntdUI.Input
            {
                Location = new Point(170, 200),
                Size = new Size(300, 45),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 11f)
            };
            txtConfirmPassword.GetType().GetProperty("Round")?.SetValue(txtConfirmPassword, true);
            txtConfirmPassword.GetType().GetProperty("AllowClear")?.SetValue(txtConfirmPassword, true);
            txtConfirmPassword.GetType().GetProperty("PasswordChar")?.SetValue(txtConfirmPassword, '●');
            txtConfirmPassword.GetType().GetProperty("Padding")?.SetValue(txtConfirmPassword, new Padding(8));

            btnSavePassword = new AntdUI.Button
            {
                Text = "CHANGE",
                Location = new Point(470, 430),
                Size = new Size(120, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            var btnSavePasswordType = btnSavePassword.GetType().GetProperty("Type");
            if (btnSavePasswordType?.PropertyType.IsEnum == true)
            {
                var primaryType = Enum.GetNames(btnSavePasswordType.PropertyType)
                    .FirstOrDefault(n => n.Equals("Primary", StringComparison.OrdinalIgnoreCase));
                if (primaryType is not null)
                    btnSavePasswordType.SetValue(btnSavePassword, Enum.Parse(btnSavePasswordType.PropertyType, primaryType));
            }
            var btnSavePasswordBackActive = btnSavePassword.GetType().GetProperty("BackActive");
            if (btnSavePasswordBackActive?.CanWrite == true && btnSavePasswordBackActive.PropertyType == typeof(Color))
                btnSavePasswordBackActive.SetValue(btnSavePassword, UiTheme.PrimaryBlue);

            pnlSecurity.Controls.Add(lblCurrentPassword);
            pnlSecurity.Controls.Add(txtCurrentPassword);
            pnlSecurity.Controls.Add(lblNewPassword);
            pnlSecurity.Controls.Add(txtNewPassword);
            pnlSecurity.Controls.Add(lblConfirmPassword);
            pnlSecurity.Controls.Add(txtConfirmPassword);
            pnlSecurity.Controls.Add(btnSavePassword);

            // ========== CARD 3: SYSTEM INFO ==========
            pnlSystemInfo = CreateCardPanel("SYSTEM INFO", Resources.icon_info, 25, 575, 650, 350);

            lblVersionLabel = new Label
            {
                Text = "Version:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(25, 70),
                Size = new Size(140, 30),
                AutoSize = false
            };

            lblVersionValue = new Label
            {
                Text = "1.0.0",
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(170, 70),
                Size = new Size(300, 30),
                AutoSize = false
            };

            lblDeveloperLabel = new Label
            {
                Text = "Developer:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(25, 125),
                Size = new Size(140, 30),
                AutoSize = false
            };

            lblDeveloperValue = new Label
            {
                Text = "Barangay Tech Team",
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(170, 125),
                Size = new Size(300, 30),
                AutoSize = false
            };

            lblDatabaseLabel = new Label
            {
                Text = "Database:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(25, 180),
                Size = new Size(140, 30),
                AutoSize = false
            };

            lblDatabaseValue = new Label
            {
                Text = "Connected",
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(170, 180),
                Size = new Size(300, 30),
                AutoSize = false
            };

            pnlSystemInfo.Controls.Add(lblVersionLabel);
            pnlSystemInfo.Controls.Add(lblVersionValue);
            pnlSystemInfo.Controls.Add(lblDeveloperLabel);
            pnlSystemInfo.Controls.Add(lblDeveloperValue);
            pnlSystemInfo.Controls.Add(lblDatabaseLabel);
            pnlSystemInfo.Controls.Add(lblDatabaseValue);

            // ========== CARD 4: AUDIT LOGS ==========
            pnlAuditLogs = CreateCardPanel("AUDIT LOGS", Resources.icon_list, 700, 575, 650, 350);

            dgvAuditLogs = new DataGridView
            {
                Location = new Point(25, 70),
                Size = new Size(600, 230),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BorderStyle = BorderStyle.None,
                BackgroundColor = UiTheme.White
            };
            dgvAuditLogs.Columns.Add("Timestamp", "Timestamp");
            dgvAuditLogs.Columns.Add("Action", "Action");
            dgvAuditLogs.Columns.Add("User", "Performed By");
            UiStyler.StyleDataGridView(dgvAuditLogs);

            btnExportLogs = new AntdUI.Button
            {
                Text = "↓ EXPORT",
                Location = new Point(505, 290),
                Size = new Size(120, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            var btnExportLogsType = btnExportLogs.GetType().GetProperty("Type");
            if (btnExportLogsType?.PropertyType.IsEnum == true)
            {
                var primaryType = Enum.GetNames(btnExportLogsType.PropertyType)
                    .FirstOrDefault(n => n.Equals("Primary", StringComparison.OrdinalIgnoreCase));
                if (primaryType is not null)
                    btnExportLogsType.SetValue(btnExportLogs, Enum.Parse(btnExportLogsType.PropertyType, primaryType));
            }
            var btnExportLogsBackActive = btnExportLogs.GetType().GetProperty("BackActive");
            if (btnExportLogsBackActive?.CanWrite == true && btnExportLogsBackActive.PropertyType == typeof(Color))
                btnExportLogsBackActive.SetValue(btnExportLogs, UiTheme.PrimaryBlue);

            pnlAuditLogs.Controls.Add(dgvAuditLogs);
            pnlAuditLogs.Controls.Add(btnExportLogs);

            // ========== CARD 5: REGIONAL SETTINGS ==========
            pnlRegionalSettings = CreateCardPanel("REGIONAL SETTINGS", Resources.icon_globe, 25, 945, 650, 350);

            lblLanguage = new Label
            {
                Text = "Language:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(25, 70),
                Size = new Size(140, 30),
                AutoSize = false
            };

            cmbLanguage = new ComboBox
            {
                Location = new Point(170, 70),
                Size = new Size(300, 45),
                Font = new Font("Segoe UI", 11f),
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            cmbLanguage.Items.AddRange(new[] { "English", "Filipino", "Spanish" });
            cmbLanguage.SelectedIndex = 0;

            lblTimezone = new Label
            {
                Text = "Timezone:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(25, 135),
                Size = new Size(140, 30),
                AutoSize = false
            };

            cmbTimezone = new ComboBox
            {
                Location = new Point(170, 135),
                Size = new Size(300, 45),
                Font = new Font("Segoe UI", 11f),
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            cmbTimezone.Items.AddRange(new[] { "UTC", "PHT (UTC+8)", "PST (UTC-8)" });
            cmbTimezone.SelectedIndex = 0;

            pnlRegionalSettings.Controls.Add(lblLanguage);
            pnlRegionalSettings.Controls.Add(cmbLanguage);
            pnlRegionalSettings.Controls.Add(lblTimezone);
            pnlRegionalSettings.Controls.Add(cmbTimezone);

            // ========== CARD 6: DISPLAY & THEME ==========
            pnlDisplayTheme = CreateCardPanel("DISPLAY & THEME", Resources.icon_palette, 700, 945, 650, 350);

            chkDarkMode = new CheckBox
            {
                Text = "Enable Dark Mode",
                Font = new Font("Segoe UI", 10f),
                Location = new Point(25, 70),
                Size = new Size(200, 30),
                BackColor = UiTheme.White
            };

            pnlDisplayTheme.Controls.Add(chkDarkMode);

            // Add all panels to content
            pnlContent.Controls.Add(pnlBarangayInfo);
            pnlContent.Controls.Add(pnlSecurity);
            pnlContent.Controls.Add(pnlSystemInfo);
            pnlContent.Controls.Add(pnlAuditLogs);
            pnlContent.Controls.Add(pnlRegionalSettings);
            pnlContent.Controls.Add(pnlDisplayTheme);

            Controls.Add(pnlContent);
            pnlContent.BringToFront();
        }

        /// <summary>
        /// Creates a card panel with header, title, and icon
        /// </summary>
        private Panel CreateCardPanel(string title, Image? icon, int x, int y, int width, int height)
        {
            var pnl = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = UiTheme.White,
                AutoScroll = false
            };

            // Paint rounded corners
            pnl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1);
                using var path = CreateRoundedRectPath(rect, 12);
                using var fillBrush = new SolidBrush(UiTheme.White);
                using var borderPen = new Pen(Color.FromArgb(230, 235, 245), 1f);
                e.Graphics.FillPath(fillBrush, path);
                e.Graphics.DrawPath(borderPen, path);
            };

            // Update region on resize
            pnl.Resize += (s, e) =>
            {
                if (pnl.Width > 0 && pnl.Height > 0)
                {
                    using var path = CreateRoundedRectPath(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 12);
                    pnl.Region?.Dispose();
                    pnl.Region = new Region(path);
                    pnl.Invalidate();
                }
            };

            // Header
            var header = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(width, 50),
                BackColor = UiTheme.White,
                BorderStyle = BorderStyle.None
            };

            var titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                Location = new Point(55, 12),
                Size = new Size(width - 70, 30),
                AutoSize = false
            };

            var iconBox = new PictureBox
            {
                Image = icon,
                Size = new Size(32, 32),
                Location = new Point(15, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            var divider = new Panel
            {
                Location = new Point(0, 49),
                Size = new Size(width, 1),
                BackColor = Color.FromArgb(230, 235, 245)
            };

            header.Controls.Add(titleLabel);
            header.Controls.Add(iconBox);
            header.Controls.Add(divider);
            pnl.Controls.Add(header);

            return pnl;
        }

        /// <summary>
        /// Creates rounded rectangle path for card borders
        /// </summary>
        private static GraphicsPath CreateRoundedRectPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            if (rect.Width <= 0 || rect.Height <= 0)
                return path;

            radius = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2);
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            int diameter = radius * 2;
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
