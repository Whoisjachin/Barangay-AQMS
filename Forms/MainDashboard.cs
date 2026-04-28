using BrgyAQMS.Data;
using BrgyAQMS.Models;
using BrgyAQMS.Forms.Navigation;
using Guna.UI2.WinForms;
using System.Drawing;
using System.Windows.Forms;

namespace BrgyAQMS.Forms;

public partial class MainDashboard : Form
{
    private readonly User _currentUser;
    private int _barangayID;
    private string _barangayName = string.Empty;
    private NavigationHandler? _navHandler;
    private Panel? _cardsHost;

    // ✅ Static Instance for UserControl Navigation
    public static MainDashboard? Instance { get; private set; }

    /// <summary>
    /// Public method to simulate button clicks from external controls (like Quick Actions).
    /// This allows child controls to navigate to different tabs directly.
    /// </summary>
    public void SimulateButtonClick(string tabName)
    {
        try
        {
            switch (tabName.ToLower())
            {
                case "appointments":
                    btnNavAppointments_Click(this, EventArgs.Empty);
                    break;
                case "queue":
                    btnNavQueue_Click(this, EventArgs.Empty);
                    break;
                case "residents":
                    btnNavResidents_Click(this, EventArgs.Empty);
                    break;
                case "transactions":
                    btnNavTransactions_Click(this, EventArgs.Empty);
                    break;
                case "reports":
                    btnNavReports_Click(this, EventArgs.Empty);
                    break;
                case "dashboard":
                case "home":
                    btnNavHome_Click(this, EventArgs.Empty);
                    break;
                default:
                    System.Diagnostics.Debug.WriteLine($"Unknown tab name: {tabName}");
                    break;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error simulating button click for tab '{tabName}': {ex.Message}");
        }
    }

    // Sidebar animation properties (cleaner AdminPanel pattern)
    private bool _sidebarExpanded = true;
    private System.Windows.Forms.Timer? _sidebarAnimationTimer;
    private const int SIDEBAR_EXPANDED_WIDTH = 260;
    private const int SIDEBAR_COLLAPSED_WIDTH = 70;
    private int _sidebarCurrentWidth = 260;  // Track current width during animation
    private int _sidebarTargetWidth = 260;   // Track target width for animation
    private const int ANIMATION_DURATION_MS = 300;  // 300ms smooth animation
    private const int ANIMATION_FRAME_INTERVAL = 13;  // ~77fps for smoother animation

    private readonly Dictionary<string, Guna2Panel> _statCards = new();

    public MainDashboard(User user)
    {
        try
        {
            // ✅ Set static instance for UserControl navigation
            Instance = this;

            TrySetAntdDarkTheme();
            InitializeComponent();

            // ✅ FIX #2: Set proper DPI-aware AutoScaleMode
            // Dpi mode scales controls based on screen DPI, not font size
            // This prevents cutoff on high-DPI monitors (125%, 150%, etc.)
            this.AutoScaleMode = AutoScaleMode.Dpi;

            // Enable double buffering on the form to prevent flickering during animation
            this.DoubleBuffered = true;

            BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.BackColor = ColorTranslator.FromHtml("#1B263B");

            // ✅ FIX #3: Ensure responsive layout for high-DPI monitors
            // Set main content to auto-scroll if content exceeds window size
            if (pnlMainContainer != null)
            {
                pnlMainContainer.AutoScroll = true;
                pnlMainContainer.Dock = DockStyle.Fill;
            }

            if (pnlContent != null)
            {
                pnlContent.AutoScroll = true;
                pnlContent.Dock = DockStyle.Fill;
            }

            // ✅ DOCKING IS ALREADY SET IN DESIGNER:
            // pnlSidebar.Dock = DockStyle.Left (width 260)
            // pnlMainContainer.Dock = DockStyle.Fill (fills remaining space)
            // pnlSidebar.BringToFront() (ensures sidebar is in front)
            // No need to set these again - Designer handles it correctly

            _currentUser = user;
            Load += MainDashboard_Load;
            Shown += (_, _) => StartFadeIn();
            ApplyButtonTransitions(this);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"MainDashboard Constructor Error: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
        }
    }

    private static void TrySetAntdDarkTheme()
    {
        var configType = typeof(AntdUI.Config);

        // Try Config.SetDark(bool)
        var setDark = configType.GetMethod("SetDark", new[] { typeof(bool) });
        if (setDark != null)
        {
            setDark.Invoke(null, new object[] { true });
            return;
        }

        // Try Config.IsDark = true / Config.Dark = true
        var prop = configType.GetProperty("IsDark") ?? configType.GetProperty("Dark");
        if (prop?.CanWrite == true && prop.PropertyType == typeof(bool))
        {
            prop.SetValue(null, true);
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // Header bottom border
        pnlHeader.Paint += (s, pe) =>
        {
            using var pen = new Pen(Color.FromArgb(0, 25, 70), 2);
            pe.Graphics.DrawLine(pen, 0, pnlHeader.Height - 2, pnlHeader.Width, pnlHeader.Height - 2);
        };

        // Vertical separator between title and barangay name
        var sep = new Panel();
        sep.BackColor = Color.FromArgb(80, 255, 255, 255);
        sep.Size = new Size(1, 20);
        sep.Location = new Point(210, 20);
        pnlHeader.Controls.Add(sep);
        sep.BringToFront();

        // Hover effect on Logout button
        btnLogout.MouseEnter += (s, e2) => btnLogout.BackColor = Color.FromArgb(50, 255, 255, 255);
        btnLogout.MouseLeave += (s, e2) => btnLogout.BackColor = Color.Transparent;
    }

    private void MainDashboard_Load(object? sender, EventArgs e)
    {
        try
        {
            // Handle null user for development/testing
            if (_currentUser is Staff s)
            {
                _barangayID = s.BarangayID;
                _barangayName = s.AssignedBarangayName;
                BrgyAQMS.Data.CurrentSession.BarangayID = s.BarangayID;
            }
            else if (_currentUser is Admin)
            {
                // Use CurrentSession.BarangayID as a safe default for admin accounts
                _barangayID = BrgyAQMS.Data.CurrentSession.BarangayID;
                _barangayName = "All Barangays";
            }
            else
            {
                // Development mode: null user (for ucDashboard testing)
                _barangayID = 0;
                _barangayName = "Development Barangay";
            }

            // Update UI labels safely
            try
            {
                if (lblBarangayName != null)
                    lblBarangayName.Text = _barangayName;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Error updating lblBarangayName: {ex.Message}"); }

            try
            {
                if (lblLoggedInUser != null)
                    lblLoggedInUser.Text = _currentUser != null ? $"  {_currentUser.Username}  " : "  Development Mode  ";
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Error updating lblLoggedInUser: {ex.Message}"); }

            try
            {
                this.Text = $"Barangay AQMS — {_barangayName}";
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Error updating window title: {ex.Message}"); }

            // Initialize navigation handler with tri-color icon logic
            try
            {
                InitializeNavigationHandler();
                _navHandler?.SetActiveButton(btnNavHome);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Error initializing navigation: {ex.Message}"); }

            // Load dashboard home
            try
            {
                LoadDashboardHome();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading dashboard home: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                ShowErrorPanel($"Dashboard Loading Error: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"MainDashboard_Load Critical Error: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
        }
    }

    /// <summary>
    /// Shows an error panel in pnlContent if dashboard fails to load.
    /// </summary>
    private void ShowErrorPanel(string errorMessage)
    {
        try
        {
            if (pnlContent == null) return;

            pnlContent.Controls.Clear();

            var errorPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(244, 247, 249)
            };

            var errorLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = errorMessage,
                Font = new Font("Segoe UI", 12f),
                ForeColor = Color.FromArgb(239, 68, 68),
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(20)
            };

            errorPanel.Controls.Add(errorLabel);
            pnlContent.Controls.Add(errorPanel);
        }
        catch { }
    }

    private void InitializeNavigationHandler()
    {
        _navHandler = new NavigationHandler(lblDashTitle);

        // Load icon variants from resources (using suffix pattern)
        var iconMap = new Dictionary<Guna2Button, (string name, string displayName)>
        {
            { btnNavHome, ("nav_dashboard", "Dashboard") },
            { btnNavResidents, ("nav_users", "Residents") },
            { btnNavAppointments, ("nav_appointment", "Appointments") },
            { btnNavQueue, ("nav_queue", "Queue") },
            { btnNavTransactions, ("nav_credit", "Transactions") },
            { btnNavReports, ("nav_reports", "Reports") }
        };

        foreach (var (button, (iconName, displayName)) in iconMap)
        {
            // Load icon variants: _white, _teal, _gold
            var defaultIcon = BrgyAQMS.Helpers.ResourceLoader.Scale($"{iconName}_white.png", 24, 24);
            var hoverIcon = BrgyAQMS.Helpers.ResourceLoader.Scale($"{iconName}_teal.png", 24, 24);
            var activeIcon = BrgyAQMS.Helpers.ResourceLoader.Scale($"{iconName}_gold.png", 24, 24);

            _navHandler.RegisterButton(button, displayName, defaultIcon, hoverIcon, activeIcon);
        }

        // Initialize menu toggle button with special icon
        var menuIcon = BrgyAQMS.Helpers.ResourceLoader.Scale("nav_menu_white.png", 24, 24);
        if (menuIcon != null)
        {
            btnMenuToggle.Image = menuIcon;
            btnMenuToggle.ImageAlign = HorizontalAlignment.Left;
        }

        picSidebarLogo.Image = BrgyAQMS.Helpers.ResourceLoader.Scale("1. System Logo_App Icon.png", 40, 40);
    }

    /// <summary>
    /// Gets the display text for a button by its name.
    /// Used to restore button text during expand animation.
    /// </summary>
    private string GetButtonText(Guna2Button button)
    {
        return button.Name switch
        {
            nameof(btnNavHome) => "  Dashboard",
            nameof(btnNavResidents) => "  Residents",
            nameof(btnNavAppointments) => "  Appointments",
            nameof(btnNavQueue) => "  Queue",
            nameof(btnNavTransactions) => "  Transactions",
            nameof(btnNavReports) => "  Reports",
            nameof(btnMenuToggle) => "  Menu",
            _ => string.Empty
        };
    }

    /// <summary>
    /// Gets all navigation buttons in a single array for batch operations.
    /// </summary>
    private Guna2Button[] GetAllNavButtons()
    {
        return new[]
        {
            btnNavHome,
            btnNavResidents,
            btnNavAppointments,
            btnNavQueue,
            btnNavTransactions,
            btnNavReports,
            btnMenuToggle
        };
    }

    private void SetActiveNav(Guna2Button btn)
    {
        _navHandler?.SetActiveButton(btn);
    }

    /// <summary>
    /// Toggles the sidebar between expanded (260px) and collapsed (70px) states.
    /// Animates smoothly with fade effects on logo/title.
    /// </summary>
    private void btnMenuToggle_Click(object sender, EventArgs e)
    {
        SetSidebarState(!_sidebarExpanded);
    }

    /// <summary>
    /// Toggles the sidebar between expanded (260px) and collapsed (70px) states.
    /// Uses smooth animation with ease-out cubic easing.
    /// </summary>
    private void SetSidebarState(bool expand)
    {
        if (expand == _sidebarExpanded)
            return; // Already in desired state

        _sidebarExpanded = expand;
        _sidebarTargetWidth = _sidebarExpanded ? SIDEBAR_EXPANDED_WIDTH : SIDEBAR_COLLAPSED_WIDTH;

        // Start the smooth width animation
        AnimateSidebarWidth();
    }

    /// <summary>
    /// Animate the sidebar width smoothly with linear step-based animation.
    /// Uses a fixed step value for consistent, predictable movement.
    /// The pnlMainContainer (Dock.Fill) automatically resizes as the sidebar width changes.
    /// </summary>
    private void AnimateSidebarWidth()
    {
        try
        {
            // Stop previous animation if running
            if (_sidebarAnimationTimer != null)
            {
                _sidebarAnimationTimer.Stop();
                _sidebarAnimationTimer.Dispose();
                _sidebarAnimationTimer = null;
            }

            if (pnlSidebar == null || pnlSidebar.IsDisposed)
                return;

            const int step = 25;  // 25px per tick = ~650ms for 260→70 transition (smooth and responsive)

            _sidebarAnimationTimer = new System.Windows.Forms.Timer
            {
                Interval = 13  // ~77fps for smooth animation
            };

            _sidebarAnimationTimer.Tick += (s, e) =>
            {
                try
                {
                    if (pnlSidebar == null || pnlSidebar.IsDisposed)
                    {
                        _sidebarAnimationTimer?.Stop();
                        return;
                    }

                    bool animationComplete = false;

                    if (_sidebarExpanded)
                    {
                        // Expanding to 260px
                        if (pnlSidebar.Width < _sidebarTargetWidth)
                        {
                            pnlSidebar.Width += step;
                            if (pnlSidebar.Width >= _sidebarTargetWidth)
                            {
                                pnlSidebar.Width = _sidebarTargetWidth;
                                animationComplete = true;
                            }
                        }
                    }
                    else
                    {
                        // Collapsing to 70px
                        if (pnlSidebar.Width > _sidebarTargetWidth)
                        {
                            pnlSidebar.Width -= step;
                            if (pnlSidebar.Width <= _sidebarTargetWidth)
                            {
                                pnlSidebar.Width = _sidebarTargetWidth;
                                animationComplete = true;
                            }
                        }
                    }

                    // Update button text visibility based on current width
                    UpdateSidebarButtonsForWidth(pnlSidebar.Width);

                    // ✅ CRITICAL: Call PerformLayout() EVERY TICK to force docking engine to recalculate
                    // This is THE KEY FIX - Invalidate() only marks for redraw, but PerformLayout()
                    // forces the docking engine to recalculate the Fill container's size immediately.
                    // This makes pnlMainContainer "push" and "pull" smoothly as sidebar changes width.
                    if (!IsDisposed)
                    {
                        this.PerformLayout();  // Force docking engine to recalculate all controls
                    }

                    // Animation complete - stop timer
                    if (animationComplete)
                    {
                        _sidebarAnimationTimer?.Stop();
                        UpdateSidebarButtonsForWidth(_sidebarTargetWidth);

                        // Final layout pass to ensure everything is positioned correctly
                        if (!IsDisposed)
                        {
                            this.PerformLayout();
                            this.Invalidate();
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Sidebar animation tick error: {ex.Message}");
                    _sidebarAnimationTimer?.Stop();
                }
            };

            _sidebarAnimationTimer.Start();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error starting sidebar animation: {ex.Message}");
        }
    }

    /// <summary>
    /// Update button text visibility and styling based on current sidebar width.
    /// Text is hidden when width is too small to prevent text wrapping.
    /// </summary>
    private void UpdateSidebarButtonsForWidth(int width)
    {
        try
        {
            bool shouldShowText = width > 120;  // Show text if width > 120px

            foreach (var btn in GetAllNavButtons())
            {
                if (btn == null || btn.IsDisposed)
                    continue;

                // Get original button text
                string originalText = GetButtonText(btn);

                // Toggle text visibility based on width
                btn.Text = shouldShowText ? originalText : string.Empty;

                // Update icon alignment
                if (shouldShowText)
                {
                    btn.ImageAlign = HorizontalAlignment.Left;
                    btn.TextOffset = new Point(15, 0);
                }
                else
                {
                    btn.ImageAlign = HorizontalAlignment.Center;
                    btn.TextOffset = new Point(0, 0);
                }
            }

            // Also update menu toggle button text
            if (btnMenuToggle != null && !btnMenuToggle.IsDisposed)
            {
                btnMenuToggle.Text = shouldShowText ? "  Menu" : string.Empty;
                btnMenuToggle.ImageAlign = shouldShowText ? HorizontalAlignment.Left : HorizontalAlignment.Center;
                btnMenuToggle.TextOffset = shouldShowText ? new Point(15, 0) : new Point(0, 0);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error updating sidebar buttons: {ex.Message}");
        }
    }

    // Old sidebarTimer_Tick removed - use AnimateSidebarWidth() instead

    // Old UpdateSidebarState and related methods removed

    // Old button text methods removed - see UpdateSidebarButtonsForWidth()

    private async void LoadChildForm(Form form)
    {
        if (pnlContent.Controls.Count > 0 && pnlContent.Controls[0] is Form currentForm)
        {
            await FadeFormAsync(currentForm, 1.0, 0.0, 150);
        }

        pnlContent.Controls.Clear();
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        form.Opacity = 0;
        pnlContent.Controls.Add(form);
        form.Show();
        await FadeFormAsync(form, 0.0, 1.0, 150);
    }

    private static async Task FadeFormAsync(Form form, double from, double to, int durationMs)
    {
        const int intervalMs = 15;
        var steps = Math.Max(1, durationMs / intervalMs);
        var delta = (to - from) / steps;
        form.Opacity = from;

        for (var i = 0; i < steps; i++)
        {
            form.Opacity = Math.Clamp(form.Opacity + delta, 0, 1);
            await Task.Delay(intervalMs);
        }

        form.Opacity = to;
    }

    private async void StartFadeIn()
    {
        Opacity = 0;
        for (var i = 0; i <= 10; i++)
        {
            Opacity = i / 10.0;
            await Task.Delay(20);
        }
    }

    private static void ApplyButtonTransitions(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is Guna2Button button)
            {
                button.HoverState.FillColor = ColorTranslator.FromHtml("#0D1B2A");
                button.HoverState.ForeColor = Color.White;
                button.Animated = true;
            }

            if (control.HasChildren)
            {
                ApplyButtonTransitions(control);
            }
        }
    }

    private void LoadDashboardHome()
    {
        // Helper method to add any UserControl to pnlContent
        addUserControl(new ucDashboard());
    }

    /// <summary>
    /// Adds a UserControl to pnlContent with proper styling and error handling.
    /// Clears existing controls, sets Dock to Fill, and initializes the control.
    /// </summary>
    private void addUserControl(UserControl userControl)
    {
        try
        {
            if (pnlContent == null)
            {
                System.Diagnostics.Debug.WriteLine("ERROR: pnlContent is null");
                return;
            }

            // Clear existing controls
            try
            {
                pnlContent.Controls.Clear();
                _statCards.Clear();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error clearing controls: {ex.Message}");
            }

            // Configure the UserControl
            try
            {
                userControl.Dock = DockStyle.Fill;
                System.Diagnostics.Debug.WriteLine($"Set Dock property on {userControl.GetType().Name}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error setting Dock property: {ex.Message}");
            }

            // Add to pnlContent
            try
            {
                pnlContent.Controls.Add(userControl);
                System.Diagnostics.Debug.WriteLine($"Added {userControl.GetType().Name} to pnlContent");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR adding control to pnlContent: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw;
            }

            // Bring to front
            try
            {
                userControl.BringToFront();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error bringing control to front: {ex.Message}");
            }

            // Initialize ucDashboard if it's the dashboard control
            if (userControl is ucDashboard dashboard)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"Initializing ucDashboard with BarangayID={_barangayID}, Name={_barangayName}");
                    dashboard.InitializeDashboard(_barangayID, _barangayName, _currentUser);
                    System.Diagnostics.Debug.WriteLine("ucDashboard initialization complete");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR initializing ucDashboard: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                    throw;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CRITICAL ERROR in addUserControl: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            ShowErrorPanel($"Control Loading Error: {ex.Message}");
        }
    }

    private static Panel CreateSummaryCard(string description, int value, Point location)
    {
        var card = new Panel
        {
            Size = new Size(200, 100),
            Location = location,
            BackColor = Color.FromArgb(44, 62, 80)
        };

        card.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var path = GetRoundedRectangle(0, 0, card.Width - 1, card.Height - 1, 8);
            e.Graphics.FillPath(new System.Drawing.SolidBrush(Color.FromArgb(44, 62, 80)), path);
            using var pen = new Pen(Color.FromArgb(70, 90, 120), 1);
            e.Graphics.DrawPath(pen, path);
        };

        var valueLabel = new Label
        {
            AutoSize = true,
            Location = new Point(12, 8),
            Text = value.ToString(),
            Font = new Font("Segoe UI", 28f, FontStyle.Bold),
            ForeColor = Color.FromArgb(52, 211, 153)
        };

        var descriptionLabel = new Label
        {
            AutoSize = true,
            Location = new Point(12, 72),
            Text = description,
            Font = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(224, 225, 221)
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(descriptionLabel);
        return card;
    }

    private static System.Drawing.Drawing2D.GraphicsPath GetRoundedRectangle(float x, float y, float width, float height, float radius)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddLine(x + radius, y, x + width - radius, y);
        path.AddArc(x + width - 2 * radius, y, 2 * radius, 2 * radius, 270, 90);
        path.AddLine(x + width, y + radius, x + width, y + height - radius);
        path.AddArc(x + width - 2 * radius, y + height - 2 * radius, 2 * radius, 2 * radius, 0, 90);
        path.AddLine(x + width - radius, y + height, x + radius, y + height);
        path.AddArc(x, y + height - 2 * radius, 2 * radius, 2 * radius, 90, 90);
        path.AddLine(x, y + height - radius, x, y + radius);
        path.AddArc(x, y, 2 * radius, 2 * radius, 180, 90);
        path.CloseFigure();
        return path;
    }

    private void btnNavHome_Click(object sender, EventArgs e)
    {
        SetActiveNav(btnNavHome);
        LoadDashboardHome();
    }

    private void btnNavResidents_Click(object sender, EventArgs e)
    {
        SetActiveNav(btnNavResidents);
        LoadChildForm(new ResidentForm(_currentUser, _barangayID));
    }

    private void btnNavAppointments_Click(object sender, EventArgs e)
    {
        SetActiveNav(btnNavAppointments);
        LoadChildForm(new AppointmentForm(_currentUser, _barangayID));
    }

    private void btnNavQueue_Click(object sender, EventArgs e)
    {
        SetActiveNav(btnNavQueue);
        LoadChildForm(new QueueDisplay(_barangayID, _barangayName));
    }

    private void btnNavTransactions_Click(object sender, EventArgs e)
    {
        SetActiveNav(btnNavTransactions);
        LoadChildForm(new TransactionForm(_currentUser, _barangayID));
    }

    private void btnNavReports_Click(object sender, EventArgs e)
    {
        SetActiveNav(btnNavReports);
        LoadChildForm(new ReportsForm(_barangayID, _barangayName, false));
    }

    private void btnLogout_Click(object sender, EventArgs e)
{
    new LoginForm().Show();
    Close(); // Close instead of Hide — removes this instance from OpenForms
}

    private void pnlContent_Paint(object sender, PaintEventArgs e)
    {

    }

    private Guna2Panel CreateStatCard(string title, string value, Color statusColor)
    {
        var card = new Guna2Panel
        {
            Size = new Size(240, 120),
            BackColor = ColorTranslator.FromHtml("#FFFFFF"),
            FillColor = ColorTranslator.FromHtml("#FFFFFF"),
            BorderRadius = 15,
            ShadowDecoration =
            {
                Enabled = true,
                Color = Color.FromArgb(60, 0, 0, 0),
                Depth = 12
            },
            Tag = title
        };

        SetTransparentBackgroundIfSupported(card);

        var lblTitle = new System.Windows.Forms.Label
        {
            Name = "lblTitle",
            Text = title,
            AutoSize = false,
            Location = new Point(16, 14),
            Size = new Size(200, 22),
            Font = new Font("Segoe UI", 10f, FontStyle.Regular),
            ForeColor = Color.FromArgb(100, 110, 130)
        };

        var lblValue = new System.Windows.Forms.Label
        {
            Name = "lblValue",
            Text = value,
            AutoSize = false,
            Location = new Point(16, 42),
            Size = new Size(200, 48),
            Font = new Font("Segoe UI", 22f, FontStyle.Bold),
            ForeColor = statusColor
        };

        card.Controls.Add(lblTitle);
        card.Controls.Add(lblValue);
        return card;
    }

    private static void SetTransparentBackgroundIfSupported(object control)
    {
        var type = control.GetType();

        var useTransparentBackground = type.GetProperty("UseTransparentBackground");
        if (useTransparentBackground?.CanWrite == true && useTransparentBackground.PropertyType == typeof(bool))
        {
            useTransparentBackground.SetValue(control, true);
        }

        var useTranspartBackground = type.GetProperty("UseTranspartBackground");
        if (useTranspartBackground?.CanWrite == true && useTranspartBackground.PropertyType == typeof(bool))
        {
            useTranspartBackground.SetValue(control, true);
        }
    }

    /// <summary>
    /// Updates existing card by title, or creates one if missing.
    /// Pass DB results here without touching SQL/data-access methods.
    /// </summary>
    private void UpdateCard(string title, string value, Color statusColor)
    {
        if (_cardsHost is null)
            return;

        if (!_statCards.TryGetValue(title, out var card))
        {
            card = CreateStatCard(title, value, statusColor);
            _statCards[title] = card;

            _cardsHost.Controls.Add(card);

            // Optional simple horizontal auto-layout
            int index = _statCards.Count - 1;
            card.Location = new Point(16 + (index * (card.Width + 16)), 16);
        }

        var lblTitle = card.Controls["lblTitle"] as System.Windows.Forms.Label;
        var lblValue = card.Controls["lblValue"] as System.Windows.Forms.Label;

        if (lblTitle is not null) lblTitle.Text = title;
        if (lblValue is not null)
        {
            lblValue.Text = value;
            lblValue.ForeColor = statusColor;
        }
    }

    private void RefreshDashboard()
    {
        // Caution: Actual DB loading logic omitted for brevity.
        // Assume newSummary is fetched from the database

        var newSummary = new
        {
            TotalResidents = 1500,
            PendingAppointments = 20,
            TotalServedToday = 35,
            TransactionsReleasedToday = 30,
            PM25Index = 42,
            AQI = 85,
            Alerts = 3
        };

        // Update resident summary
        UpdateCard("Total Residents", newSummary.TotalResidents.ToString(), Color.FromArgb(52, 211, 153));

        // Update appointment summary
        UpdateCard("Pending Appointments", newSummary.PendingAppointments.ToString(), Color.FromArgb(234, 179, 8));

        // Update queue summary
        UpdateCard("Queue Today", newSummary.TotalServedToday.ToString(), Color.FromArgb(52, 211, 153));

        // Update transaction summary
        UpdateCard("Completed Transactions", newSummary.TransactionsReleasedToday.ToString(), Color.FromArgb(52, 211, 153));

        // Update PM2.5
        UpdateCard("PM2.5", "42", Color.FromArgb(234, 179, 8));   // warning

        // Update AQI
        UpdateCard("AQI", "85", Color.FromArgb(34, 197, 94));     // good

        // Update Alerts
        UpdateCard("Alerts", "3", Color.FromArgb(239, 68, 68));   // danger
    }
}
