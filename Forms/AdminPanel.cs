using BrgyAQMS.Models;
using BrgyAQMS.Helpers;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BrgyAQMS.Forms;

public partial class AdminPanel : Form
{
    private readonly Admin _admin;
    private Control? _activeNavBtn;
    private static readonly Color SidebarGold = ColorTranslator.FromHtml("#EAB308");
    private static readonly Color ActiveStateWhite = Color.FromArgb(200, 255, 255, 255);

    private readonly Color _accountsAccentColor = Color.FromArgb(76, 175, 80);
    private readonly Color _barangaysAccentColor = Color.FromArgb(255, 152, 0);
    private readonly Color _reportsAccentColor = Color.FromArgb(0, 188, 212);
    private readonly Color _settingsAccentColor = Color.FromArgb(156, 39, 176);
    private readonly Dictionary<AntdUI.Button, (Image? White, Image? Gold)> _sidebarIcons = new();

    private System.Windows.Forms.Timer? _indicatorAnimationTimer;
    private System.Windows.Forms.Timer? _iconFadeTimer;
    private System.Windows.Forms.Timer? _sidebarAnimationTimer;
    private float _indicatorTargetY;
    private float _indicatorCurrentY;
    private AntdUI.Button? _fadingButton;
    private float _iconFadeOpacity = 1f;

    private bool _isSidebarExpanded = true;
    private const int SidebarCollapsedWidth = 80;
    private const int SidebarExpandedWidth = 260;
    private int _sidebarTargetWidth = 260;
    private int _sidebarCurrentWidth = 260;

    public AdminPanel(Admin admin)
    {
        TrySetAntdDarkTheme();
        InitializeComponent();

        // ✅ FIX #2: Set proper DPI-aware AutoScaleMode for AdminPanel
        // Dpi mode scales controls based on screen DPI, preventing cutoff on high-DPI monitors
        this.AutoScaleMode = AutoScaleMode.Dpi;

        // ✅ FIX #3: Enable responsive layout for high-DPI monitors
        // Auto-scroll if content exceeds window size
        this.AutoScroll = true;

        _admin = admin;

        // ✅ START SIDEBAR IN EXPANDED STATE (260px)
        pnlSidebar.Width = 260;
        _isSidebarExpanded = true;
        _sidebarCurrentWidth = 260;
        _sidebarTargetWidth = 260;

        Load += AdminPanel_Load;
    }

    private static void TrySetAntdDarkTheme()
    {
        var configType = typeof(AntdUI.Config);

        var setDark = configType.GetMethod("SetDark", new[] { typeof(bool) });
        if (setDark is not null)
        {
            setDark.Invoke(null, new object[] { true });
            return;
        }

        var prop = configType.GetProperty("IsDark") ?? configType.GetProperty("Dark");
        if (prop?.CanWrite == true && prop.PropertyType == typeof(bool))
        {
            prop.SetValue(null, true);
        }
    }

    /// <summary>
    /// Override OnShown to ensure sidebar stays expanded after all layout is complete
    /// </summary>
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        // ✅ Ensure proper docking order for responsive layout
        // Sidebar (Left) must be after Content (Fill) in Z-order but before in addition
        if (pnlContent != null && !pnlContent.IsDisposed)
        {
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BringToFront();
        }

        if (pnlSidebar != null && !pnlSidebar.IsDisposed)
        {
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.SendToBack();

            // ✅ FINAL CHECK: Ensure sidebar is expanded
            _isSidebarExpanded = true;
            _sidebarCurrentWidth = 260;
            _sidebarTargetWidth = 260;
            pnlSidebar.Width = 260;
            UpdateSidebarButtonsForWidth(260);
        }

        // Recalculate layout
        PerformLayout();
    }

    private void AdminPanel_Load(object? sender, EventArgs e)
    {
        lblAdminName.Text = $"  {_admin.Username} (Admin)  ";
        picAdminAvatar.Image = ResourceLoader.Scale("10. Admin Avatar Icon.png", 36, 36);
        picAdminBanner.Image = ResourceLoader.Scale("Admin Panel.png", 1100, 4);

        // ✅ FIRST: Set sidebar state flags BEFORE configuring buttons
        _isSidebarExpanded = true;
        _sidebarCurrentWidth = 260;
        _sidebarTargetWidth = 260;

        // ✅ SECOND: Configure buttons (they will use the expanded state)
        ConfigureSidebarButtons();

        // ✅ THIRD: Force sidebar to expanded width AFTER button config
        pnlSidebar.Width = 260;
        UpdateSidebarButtonsForWidth(260);

        // ✅ Bring sidebar to front to ensure visibility
        pnlSidebar.BringToFront();

        SetActiveNav(btnNavDashboard);
        LoadDashboardContent();
    }

    private void ConfigureSidebarButtons()
    {
        InitializeSidebarIcons();

        foreach (var btn in new[] { btnNavDashboard, btnNavUsers, btnNavBarangays, btnNavAllReports, btnNavSettings })
        {
            btn.ForeColor = Color.White;
            btn.BackColor = Color.Transparent;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Height = 55;
            SetHoverBackIfSupported(btn, Color.FromArgb(15, 45, 80, 115));
            SetImageLayoutIfSupported(btn);
            SetButtonAlignmentIfSupported(btn);
            SetImageMarginIfSupported(btn);
            SetGhostPropertyIfSupported(btn);
            btn.Paint -= SidebarButton_Paint;
            btn.Paint += SidebarButton_Paint;

            // Keep compatible across AntdUI versions.
            var typeProp = btn.GetType().GetProperty("Type");
            if (typeProp?.PropertyType.IsEnum == true)
            {
                var ghost = Enum.GetNames(typeProp.PropertyType)
                    .FirstOrDefault(n => n.Equals("Ghost", StringComparison.OrdinalIgnoreCase));

                if (ghost is not null)
                {
                    typeProp.SetValue(btn, Enum.Parse(typeProp.PropertyType, ghost));
                }
            }

            var ghostStyleProp = btn.GetType().GetProperty("GhostStyle");
            if (ghostStyleProp?.PropertyType.IsEnum == true)
            {
                var none = Enum.GetNames(ghostStyleProp.PropertyType)
                    .FirstOrDefault(n => n.Equals("None", StringComparison.OrdinalIgnoreCase));

                if (none is not null)
                {
                    ghostStyleProp.SetValue(btn, Enum.Parse(ghostStyleProp.PropertyType, none));
                }
            }

            SetSidebarIconState(btn, active: false);
        }
    }

    private static void SetImageLayoutIfSupported(AntdUI.Button button)
    {
        var imageSizeProp = button.GetType().GetProperty("ImageSize");
        if (imageSizeProp?.CanWrite == true && imageSizeProp.PropertyType == typeof(Size))
        {
            imageSizeProp.SetValue(button, new Size(22, 22));
        }

        var textImageRelationProp = button.GetType().GetProperty("TextImageRelation");
        if (textImageRelationProp?.CanWrite == true && textImageRelationProp.PropertyType.IsEnum)
        {
            var imageBeforeText = Enum.GetNames(textImageRelationProp.PropertyType)
                .FirstOrDefault(n => n.Equals("ImageBeforeText", StringComparison.OrdinalIgnoreCase));

            if (imageBeforeText is not null)
            {
                textImageRelationProp.SetValue(button, Enum.Parse(textImageRelationProp.PropertyType, imageBeforeText));
            }
        }
    }

    private static void SetButtonAlignmentIfSupported(AntdUI.Button button)
    {
        var textAlignProp = button.GetType().GetProperty("TextAlign");
        if (textAlignProp?.CanWrite == true && textAlignProp.PropertyType == typeof(ContentAlignment))
        {
            textAlignProp.SetValue(button, ContentAlignment.MiddleLeft);
        }

        var imageAlignProp = button.GetType().GetProperty("ImageAlign");
        if (imageAlignProp?.CanWrite == true && imageAlignProp.PropertyType == typeof(ContentAlignment))
        {
            imageAlignProp.SetValue(button, ContentAlignment.MiddleLeft);
        }
    }

    private static void SetImageMarginIfSupported(AntdUI.Button button)
    {
        var imageMarginProp = button.GetType().GetProperty("ImageMargin");
        if (imageMarginProp?.CanWrite == true && imageMarginProp.PropertyType == typeof(int))
        {
            imageMarginProp.SetValue(button, 10);
        }
    }

    private static void SetGhostPropertyIfSupported(AntdUI.Button button)
    {
        var ghostProp = button.GetType().GetProperty("Ghost");
        if (ghostProp?.CanWrite == true && ghostProp.PropertyType == typeof(bool))
        {
            ghostProp.SetValue(button, true);
        }
    }

    private void InitializeSidebarIcons()
    {
        _sidebarIcons.Clear();

        var mappings = new Dictionary<AntdUI.Button, string[]>
        {
            { btnNavDashboard, ["dashboard_white"] },
            { btnNavUsers, ["users_white"] },
            { btnNavBarangays, ["barangay_white", "barangays_white"] },
            { btnNavAllReports, ["reports_white"] },
            { btnNavSettings, ["settings_white"] }
        };

        foreach (var (button, whiteResourceNames) in mappings)
        {
            var white = whiteResourceNames
                .Select(GetProjectResourceImage)
                .FirstOrDefault(i => i is not null);

            var gold = whiteResourceNames
                .Select(n => n.Replace("_white", "_gold", StringComparison.OrdinalIgnoreCase))
                .Select(GetProjectResourceImage)
                .FirstOrDefault(i => i is not null)
                ?? (white is null ? null : TintMonochromeIcon(white, SidebarGold));

            _sidebarIcons[button] = (white, gold);
            SetButtonIcon(button, white);
        }
    }

    private static void SetHoverBackIfSupported(AntdUI.Button button, Color hoverColor)
    {
        foreach (var propertyName in new[] { "HoverBack", "BackHover", "HoverBackColor", "MouseOverBackColor" })
        {
            var prop = button.GetType().GetProperty(propertyName);
            if (prop?.CanWrite == true && prop.PropertyType == typeof(Color))
            {
                prop.SetValue(button, hoverColor);
                return;
            }
        }
    }

    private static Image? GetProjectResourceImage(string resourceName)
    {
        var resourceProp = typeof(BrgyAQMS.Properties.Resources).GetProperty(resourceName);
        if (resourceProp?.CanRead == true && typeof(Image).IsAssignableFrom(resourceProp.PropertyType))
        {
            return resourceProp.GetValue(null) as Image;
        }

        return ResourceLoader.Load($"{resourceName}.png");
    }

    private static Bitmap TintMonochromeIcon(Image source, Color tint)
    {
        var bmp = new Bitmap(source.Width, source.Height);
        using var g = Graphics.FromImage(bmp);
        g.DrawImage(source, 0, 0, source.Width, source.Height);

        for (var x = 0; x < bmp.Width; x++)
        {
            for (var y = 0; y < bmp.Height; y++)
            {
                var pixel = bmp.GetPixel(x, y);
                if (pixel.A == 0)
                {
                    continue;
                }

                bmp.SetPixel(x, y, Color.FromArgb(pixel.A, tint.R, tint.G, tint.B));
            }
        }

        return bmp;
    }

    private static void SetButtonIcon(AntdUI.Button button, Image? image)
    {
        if (image is null)
        {
            return;
        }

        var iconProp = button.GetType().GetProperty("Icon");
        if (iconProp?.CanWrite == true && typeof(Image).IsAssignableFrom(iconProp.PropertyType))
        {
            iconProp.SetValue(button, image);
            return;
        }

        var imageProp = button.GetType().GetProperty("Image");
        if (imageProp?.CanWrite == true && typeof(Image).IsAssignableFrom(imageProp.PropertyType))
        {
            imageProp.SetValue(button, image);
        }
    }

    private void SetSidebarIconState(AntdUI.Button button, bool active)
    {
        UpdateButtonAppearance(button, active);
    }

    private void UpdateButtonAppearance(AntdUI.Button btn, bool isActive)
    {
        btn.ForeColor = isActive ? SidebarGold : Color.White;

        // Set hover color based on active state - semi-transparent white when active, darker when inactive
        if (isActive)
        {
            SetHoverBackIfSupported(btn, ActiveStateWhite);
        }
        else
        {
            SetHoverBackIfSupported(btn, Color.FromArgb(15, 45, 80, 115));
        }

        SetGhostTypeIfSupported(btn);

        // Start cross-fade effect for icon transition
        StartIconCrossFade(btn, isActive);
    }

    private void StartIconCrossFade(AntdUI.Button btn, bool isActive)
    {
        // Stop previous fade if running
        if (_iconFadeTimer != null)
        {
            _iconFadeTimer.Stop();
            _iconFadeTimer.Dispose();
        }

        _fadingButton = btn;
        _iconFadeOpacity = 1f;

        // Create fade-out, switch, fade-in animation
        _iconFadeTimer = new System.Windows.Forms.Timer();
        _iconFadeTimer.Interval = 16; // ~60fps
        int fadePhase = 0; // 0 = fade out, 1 = switch icon, 2 = fade in

        _iconFadeTimer.Tick += (s, e) =>
        {
            if (fadePhase == 0)
            {
                // Fade out phase
                _iconFadeOpacity -= 0.1f;
                if (_iconFadeOpacity <= 0)
                {
                    _iconFadeOpacity = 0;
                    fadePhase = 1;
                }
                btn.Invalidate();
            }
            else if (fadePhase == 1)
            {
                // Switch icon
                if (_sidebarIcons.TryGetValue(btn, out var icons))
                {
                    var newIcon = isActive ? icons.Gold ?? icons.White : icons.White;
                    SetButtonIcon(btn, newIcon);
                }
                else
                {
                    var icon = GetNavIcon(btn, isActive ? "gold" : "white");
                    SetButtonIcon(btn, icon);
                }
                _iconFadeOpacity = 0;
                fadePhase = 2;
                btn.Invalidate();
            }
            else if (fadePhase == 2)
            {
                // Fade in phase
                _iconFadeOpacity += 0.1f;
                if (_iconFadeOpacity >= 1f)
                {
                    _iconFadeOpacity = 1f;
                    _iconFadeTimer.Stop();
                }
                btn.Invalidate();
            }
        };

        _iconFadeTimer.Start();
    }

    private static void SetGhostTypeIfSupported(AntdUI.Button button)
    {
        var typeProp = button.GetType().GetProperty("Type");
        if (typeProp?.PropertyType.IsEnum == true)
        {
            var ghost = Enum.GetNames(typeProp.PropertyType)
                .FirstOrDefault(n => n.Equals("Ghost", StringComparison.OrdinalIgnoreCase));

            if (ghost is not null)
            {
                typeProp.SetValue(button, Enum.Parse(typeProp.PropertyType, ghost));
            }
        }
    }

    private void LoadDashboardContent()
    {
        var dashboard = new AdminDashboardPanel { Dock = DockStyle.Fill };
        dashboard.OnNavigate += Dashboard_OnNavigate;
        LoadView(dashboard);
    }

    private void Dashboard_OnNavigate(object? sender, string navTarget)
    {
        switch (navTarget)
        {
            case "Residents":
            case "UserAccounts":
                btnNavUsers.PerformClick();
                break;
            case "Barangays":
                btnNavBarangays.PerformClick();
                break;
            case "Reports":
                btnNavAllReports.PerformClick();
                break;
        }
    }

    // Single-form architecture: swap UserControls in main container
    private void LoadView(UserControl view)
    {
        foreach (Control old in pnlContent.Controls) old.Dispose();
        pnlContent.Controls.Clear();

        view.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(view);
        view.BringToFront();
        pnlContent.Tag = view;
    }

    // Adapter for existing Forms so you keep existing business logic untouched
    private static UserControl WrapFormAsUserControl(Form form)
    {
        var host = new UserControl { Dock = DockStyle.Fill };
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        host.Controls.Add(form);
        form.Show();
        return host;
    }

    private void SetActiveNav(AntdUI.Button activeBtn)
    {
        var previousActive = _activeNavBtn as AntdUI.Button;

        // Reset all buttons in the sidebar to 'White' mode
        foreach (Control c in pnlSidebar.Controls)
        {
            if (c is AntdUI.Button btn)
            {
                // Reset color
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
                SetSidebarIconState(btn, active: false);
            }
        }

        // Set the clicked button to 'Gold' mode with semi-transparent white background on hover
        activeBtn.ForeColor = SidebarGold;
        activeBtn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        SetSidebarIconState(activeBtn, active: true);

        _activeNavBtn = activeBtn;

        // Animate the indicator bar to the new button position
        AnimateIndicatorBar(activeBtn);

        previousActive?.Invalidate();
        activeBtn.Invalidate();
    }

    private void AnimateIndicatorBar(AntdUI.Button targetBtn)
    {
        // Stop previous animation if running
        if (_indicatorAnimationTimer != null)
        {
            _indicatorAnimationTimer.Stop();
            _indicatorAnimationTimer.Dispose();
        }

        // Calculate target Y position (vertical center of button)
        _indicatorTargetY = targetBtn.Top + (targetBtn.Height / 2f);

        // If first time, snap to position
        if (_indicatorCurrentY == 0)
        {
            _indicatorCurrentY = _indicatorTargetY;
            pnlSidebar.Invalidate();
            return;
        }

        // Create animation timer for smooth slide transition
        _indicatorAnimationTimer = new System.Windows.Forms.Timer();
        _indicatorAnimationTimer.Interval = 16; // ~60fps
        _indicatorAnimationTimer.Tick += (s, e) =>
        {
            var distance = _indicatorTargetY - _indicatorCurrentY;
            var step = distance * 0.15f; // Ease-out factor

            if (Math.Abs(distance) < 1)
            {
                _indicatorCurrentY = _indicatorTargetY;
                _indicatorAnimationTimer.Stop();
            }
            else
            {
                _indicatorCurrentY += step;
            }

            pnlSidebar.Invalidate();
        };

        _indicatorAnimationTimer.Start();
    }

    private void SidebarButton_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not AntdUI.Button btn || btn != _activeNavBtn)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var indicatorWidth = 4f;
        var indicatorHeight = btn.Height * 0.6f;
        var x = 0f;
        var y = _indicatorCurrentY - (indicatorHeight / 2f);

        // Draw indicator with opacity based on fade state
        var indicatorColor = UiTheme.ActionOrange;
        var indicatorAlpha = (int)(255 * _iconFadeOpacity);
        var opacityIndicatorColor = Color.FromArgb(indicatorAlpha, indicatorColor.R, indicatorColor.G, indicatorColor.B);

        using var path = CreateRoundedRectanglePath(new RectangleF(x, y, indicatorWidth, indicatorHeight), 2f);
        using var brush = new SolidBrush(opacityIndicatorColor);
        e.Graphics.FillPath(brush, path);
    }

    private static GraphicsPath CreateRoundedRectanglePath(RectangleF rectangle, float radius)
    {
        var path = new GraphicsPath();
        var diameter = radius * 2;

        path.AddArc(rectangle.X, rectangle.Y, diameter, diameter, 180, 90);
        path.AddArc(rectangle.Right - diameter, rectangle.Y, diameter, diameter, 270, 90);
        path.AddArc(rectangle.Right - diameter, rectangle.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rectangle.X, rectangle.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }

    /// <summary>
    /// Toggle the sidebar between expanded (260px) and collapsed (80px) states with smooth animation
    /// </summary>
    private void BtnToggleSidebar_Click(object sender, EventArgs e)
    {
        // Toggle the state
        _isSidebarExpanded = !_isSidebarExpanded;
        _sidebarTargetWidth = _isSidebarExpanded ? SidebarExpandedWidth : SidebarCollapsedWidth;

        // Start the smooth width animation
        AnimateSidebarWidth();
    }

    /// <summary>
    /// Animate the sidebar width smoothly over 300ms with ease-out effect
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

            _sidebarCurrentWidth = pnlSidebar.Width;
            long startTime = Environment.TickCount64;
            int animationDuration = 300; // milliseconds
            int frameInterval = 13; // ~77fps for smoother animation (closer to screen refresh rate)

            _sidebarAnimationTimer = new System.Windows.Forms.Timer();
            _sidebarAnimationTimer.Interval = frameInterval;

            _sidebarAnimationTimer.Tick += (s, e) =>
            {
                try
                {
                    if (pnlSidebar == null || pnlSidebar.IsDisposed)
                    {
                        _sidebarAnimationTimer?.Stop();
                        return;
                    }

                    long elapsedTime = Environment.TickCount64 - startTime;

                    // Clamp progress between 0 and 1
                    float progress = Math.Min(1f, elapsedTime / (float)animationDuration);

                    // Ease-out cubic formula: 1 - (1-t)^3 for bouncy spring effect
                    float easedProgress = 1f - ((1f - progress) * (1f - progress) * (1f - progress));

                    // Interpolate width
                    int widthDifference = _sidebarTargetWidth - _sidebarCurrentWidth;
                    int newWidth = _sidebarCurrentWidth + (int)(widthDifference * easedProgress);

                    // Apply the new width
                    pnlSidebar.Width = newWidth;

                    // Update button visibility and styling based on sidebar width
                    UpdateSidebarButtonsForWidth(newWidth);

                    // Recalculate layout
                    if (!IsDisposed)
                        PerformLayout();

                    if (progress >= 1f)
                    {
                        // Ensure final width is exact
                        if (!pnlSidebar.IsDisposed)
                        {
                            pnlSidebar.Width = _sidebarTargetWidth;
                            UpdateSidebarButtonsForWidth(_sidebarTargetWidth);
                        }
                        _sidebarAnimationTimer?.Stop();
                        if (!IsDisposed)
                            PerformLayout();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Animation tick error: {ex.Message}");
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
    /// Update button appearance based on sidebar width (show/hide text)
    /// </summary>
    private void UpdateSidebarButtonsForWidth(int width)
    {
        try
        {
            bool shouldShowText = width > 120; // Show text if width > 120px

            foreach (var btn in new[] { btnNavDashboard, btnNavUsers, btnNavBarangays, btnNavAllReports, btnNavSettings })
            {
                if (btn == null || btn.IsDisposed)
                    continue;

                // Update button width to match sidebar
                btn.Width = width;
                btn.Height = 55; // Keep consistent height

                // Toggle text visibility
                string originalText = btn.Name switch
                {
                    "btnNavDashboard" => "  Dashboard",
                    "btnNavUsers" => "  User Accounts",
                    "btnNavBarangays" => "  Barangays",
                    "btnNavAllReports" => "  All Reports",
                    "btnNavSettings" => "  Settings",
                    _ => btn.Text
                };

                btn.Text = shouldShowText ? originalText : "";

                // Adjust padding based on width
                if (shouldShowText)
                {
                    btn.Padding = new Padding(25, 0, 0, 0);
                    // Update image margin to have breathing room
                    SetImageMarginIfSupported(btn, 0);
                }
                else
                {
                    btn.Padding = new Padding(0, 0, 0, 0);
                    // Center the icon when collapsed
                    SetImageMarginIfSupported(btn, 0);
                }

                // Update text alignment for better centering when collapsed
                var textAlignProp = btn.GetType().GetProperty("TextAlign");
                if (textAlignProp?.CanWrite == true && textAlignProp.PropertyType == typeof(ContentAlignment))
                {
                    textAlignProp.SetValue(btn, shouldShowText ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter);
                }
            }

            // Update toggle button text alignment
            if (btnToggleSidebar != null && !btnToggleSidebar.IsDisposed)
            {
                btnToggleSidebar.Width = width;
                btnToggleSidebar.Height = 55;
                var toggleTextAlignProp = btnToggleSidebar.GetType().GetProperty("TextAlign");
                if (toggleTextAlignProp?.CanWrite == true && toggleTextAlignProp.PropertyType == typeof(ContentAlignment))
                {
                    toggleTextAlignProp.SetValue(btnToggleSidebar, shouldShowText ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter);
                }
                btnToggleSidebar.Padding = shouldShowText ? new Padding(25, 0, 0, 0) : new Padding(0, 0, 0, 0);
            }
        }
        catch (Exception ex)
        {
            // Silently handle any UI update errors during animation
            System.Diagnostics.Debug.WriteLine($"Error updating sidebar buttons: {ex.Message}");
        }
    }

    /// <summary>
    /// Helper to set image margin on buttons
    /// </summary>
    private static void SetImageMarginIfSupported(AntdUI.Button button, int margin)
    {
        var imageMarginProp = button.GetType().GetProperty("ImageMargin");
        if (imageMarginProp?.CanWrite == true && imageMarginProp.PropertyType == typeof(int))
        {
            imageMarginProp.SetValue(button, margin);
        }
    }

    // Existing click logic preserved and remapped by event wiring
    private void btnNavUsers_Click(object sender, EventArgs e)
    {
        SetActiveNav(btnNavUsers);
        LoadView(WrapFormAsUserControl(new UserAccountsForm(_admin)));
    }

    private void BtnNavDashboard_Click(object sender, EventArgs e)
    {
        SetActiveNav(btnNavDashboard);
        LoadDashboardContent();
    }

    private void btnNavBarangays_Click(object sender, EventArgs e)
    {
        SetActiveNav(btnNavBarangays);
        LoadView(WrapFormAsUserControl(new BarangayListForm()));
    }

    private void btnNavAllReports_Click(object sender, EventArgs e)
    {
        SetActiveNav(btnNavAllReports);
        LoadView(WrapFormAsUserControl(new ReportsForm(0, "All Barangays", true)));
    }

    private void btnNavSettings_Click(object sender, EventArgs e)
    {
        SetActiveNav(btnNavSettings);
        LoadView(WrapFormAsUserControl(new SettingsForm(_admin)));
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        Hide();
        new LoginForm().Show();
    }

    private void pnlContent_Paint(object sender, PaintEventArgs e) { }

    private void SidebarButton_MouseEnter(object? sender, EventArgs e)
    {
        if (sender is not AntdUI.Button btn || btn == _activeNavBtn)
        {
            return;
        }

        SetHoverEffect(btn, true);
    }

    private void SidebarButton_MouseLeave(object? sender, EventArgs e)
    {
        if (sender is not AntdUI.Button btn || btn == _activeNavBtn)
        {
            return;
        }

        SetHoverEffect(btn, false);
    }

    private void SetHoverEffect(AntdUI.Button btn, bool isHovering)
    {
        // If this is the active button, don't change it; keep it gold
        if (btn == _activeNavBtn)
        {
            return;
        }

        if (isHovering)
        {
            btn.ForeColor = Color.FromArgb(45, 212, 191); // Teal color
            var tealIcon = GetNavIcon(btn, "teal");
            SetButtonIcon(btn, tealIcon);
        }
        else
        {
            btn.ForeColor = Color.White;
            var whiteIcon = GetNavIcon(btn, "white");
            SetButtonIcon(btn, whiteIcon);
        }
    }

    private Image? GetNavIcon(AntdUI.Button btn, string state)
    {
        // Extract base name from button name: btnNavDashboard -> dashboard
        var baseName = btn.Name.Replace("btnNav", "", StringComparison.OrdinalIgnoreCase).ToLowerInvariant();

        // Handle special cases for button naming
        baseName = baseName switch
        {
            "allreports" => "reports",
            "barangays" => "barangay",
            _ => baseName
        };

        // Build resource name: dashboard_white, dashboard_teal, dashboard_gold
        var resourceName = $"{baseName}_{state}";

        // Try to get from Properties.Resources first
        var resourceProp = typeof(BrgyAQMS.Properties.Resources).GetProperty(resourceName);
        if (resourceProp?.CanRead == true && typeof(Image).IsAssignableFrom(resourceProp.PropertyType))
        {
            var img = resourceProp.GetValue(null) as Image;
            if (img is not null)
            {
                return img;
            }
        }

        // Fallback: try ResourceLoader
        return ResourceLoader.Load($"{resourceName}.png");
    }

    private void AdminPanel_Load_1(object sender, EventArgs e)
    {

    }
}
