using BrgyAQMS.Data;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;
using BrgyAQMS.Enums;
using Guna.UI2.WinForms;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BrgyAQMS.Forms;

/// <summary>
/// ucDashboard v2.1 - Modern Dashboard UserControl for BrgyAQMS
/// 
/// Features (v2.1):
/// - Hero banner with Guna2PictureBox and background image
/// - 4 responsive stat cards with 5px accent bars (dark theme compliant)
/// - Recent Activity section with Guna2DataGridView styled with UiStyler
/// - Real-time data fetching from DatabaseManager.FetchDashboardSummary()
/// - Auto-refresh timer (60 seconds)
/// - Threshold-based color changes with advanced state management
/// - Dark theme (#0F172A) styling throughout
/// 
/// Usage:
/// var dashboard = new ucDashboard();
/// this.pnlContainer.Controls.Add(dashboard);
/// dashboard.InitializeDashboard(barangayID, barangayName, currentUser);
/// </summary>
public partial class ucDashboard : UserControl
{
    #region Fields & Properties

    private int _barangayID;
    private string _barangayName = string.Empty;
    private User? _currentUser;

    // Theme colors (v2.1 - White theme with light backgrounds)
    private readonly Color COLOR_BG_DARK = Color.FromArgb(248, 250, 253);         // Light Gray/White (#F8FAFD)
    private readonly Color COLOR_CARD_BG = Color.White;                           // White Card Background
    private readonly Color COLOR_ACCENT_BLUE = Color.FromArgb(52, 152, 219);    // Total Residents
    private readonly Color COLOR_ACCENT_TEAL = Color.FromArgb(45, 212, 191);    // Pending Appointments (#2DD4BF)
    private readonly Color COLOR_ACCENT_GOLD = Color.FromArgb(234, 179, 8);     // Active/Transactions (#EAB308)
    private readonly Color COLOR_TEXT_PRIMARY = Color.FromArgb(30, 41, 59);     // Dark text (#1B293B)
    private readonly Color COLOR_TEXT_SECONDARY = Color.FromArgb(100, 116, 139); // Medium Gray (#64748B)

    // Auto-refresh timer
    private System.Windows.Forms.Timer? _refreshTimer;
    private const int REFRESH_INTERVAL_MS = 30000; // 30 seconds for accurate relative time display

    // Card references for dynamic updates
    private Dictionary<string, (Guna2Panel Panel, Label ValueLabel)> _cardMap = new();

    // Component references for state management
    private Guna2Panel? _pnlRecentActivity;
    private Guna2DataGridView? _dgvRecentActivity;

    // Quick action button references for event wiring
    private Dictionary<string, Guna2Button> _quickActionButtons = new();

    #endregion

    #region Constructor & Initialization

    public ucDashboard()
    {
        InitializeComponent();
        InitializeUI();
        DatabaseManager.Instance.DataChanged += HandleDataChanged;
    }

    private void InitializeUI()
    {
        // Set form properties - White theme
        BackColor = COLOR_BG_DARK;
        Font = new Font("Segoe UI", 9f);
        ForeColor = COLOR_TEXT_PRIMARY;

        // Enable double buffering for smooth rendering
        DoubleBuffered = true;

        // Setup refresh timer
        _refreshTimer = new System.Windows.Forms.Timer
        {
            Interval = REFRESH_INTERVAL_MS
        };
        _refreshTimer.Tick += RefreshTimer_Tick;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Initialize the dashboard with barangay data.
    /// Call this method from the parent form after the control is created.
    /// Handles null values and missing database gracefully.
    /// </summary>
    public void InitializeDashboard(int barangayID, string barangayName, User? user = null)
    {
        try
        {
            _barangayID = barangayID >= 0 ? barangayID : 0;
            _barangayName = string.IsNullOrWhiteSpace(barangayName) ? "Dashboard" : barangayName;
            _currentUser = user;

            System.Diagnostics.Debug.WriteLine($"ucDashboard.InitializeDashboard: BarangayID={_barangayID}, Name={_barangayName}, User={user?.Username ?? "null"}");

            // Build the UI with error handling
            try
            {
                BuildHeroBanner();
                System.Diagnostics.Debug.WriteLine("Hero banner built successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error building hero banner: {ex.Message}");
            }

            try
            {
                BuildMainLayout();
                System.Diagnostics.Debug.WriteLine("Main layout built successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error building main layout: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            // Load initial data with error handling
            try
            {
                RefreshDashboardData();
                System.Diagnostics.Debug.WriteLine("Dashboard data refreshed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error refreshing dashboard data: {ex.Message}");
            }

            // Start auto-refresh
            try
            {
                _refreshTimer?.Start();
                System.Diagnostics.Debug.WriteLine("Auto-refresh timer started");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error starting refresh timer: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CRITICAL ERROR in InitializeDashboard: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
        }
    }

    #endregion

    #region UI Construction

    /// <summary>
    /// Skips the hero banner to maximize content space.
    /// Dashboard now starts directly with stat cards.
    /// </summary>
    private void BuildHeroBanner()
    {
        Controls.Clear();
        System.Diagnostics.Debug.WriteLine("Hero banner skipped to maximize content space");
    }

    /// <summary>
    /// Builds the main layout with prominent stat cards and recent activity section.
    /// Uses a clean, organized layout matching Ant Design aesthetic.
    /// </summary>
    private void BuildMainLayout()
    {
        // Main container with AutoScroll enabled
        var mainContainer = new Panel
        {
            Name = "pnlMainContent",
            Dock = DockStyle.Fill,
            BackColor = COLOR_BG_DARK,
            AutoScroll = true,
            Padding = new Padding(0)
        };

        int yOffset = 0;

        // === DASHBOARD BANNER ===
        var pnlBanner = new Panel
        {
            Name = "pnlBanner",
            Location = new Point(0, yOffset),
            Width = mainContainer.Width > 0 ? mainContainer.Width : this.Width,  // ✅ Use mainContainer width
            Height = 220,
            BackColor = Color.FromArgb(240, 245, 255),
            AutoSize = false,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right  // ✅ Stretch to edges
        };

        try
        {
            // Load the banner image from Resources folder
            Image bannerImage = BrgyAQMS.Helpers.ResourceLoader.Load("dashboard_banner.png");

            if (bannerImage != null)
            {
                var picBanner = new PictureBox
                {
                    Name = "picDashboardBanner",
                    Image = bannerImage,
                    SizeMode = PictureBoxSizeMode.StretchImage,  // ✅ Changed from Zoom to StretchImage for full coverage
                    Dock = DockStyle.Fill,
                    BackColor = Color.FromArgb(240, 245, 255)
                };
                pnlBanner.Controls.Add(picBanner);
                System.Diagnostics.Debug.WriteLine("✅ Dashboard banner loaded successfully!");
            }
            else
            {
                // Fallback if image not found
                ShowBannerPlaceholder(pnlBanner, "Banner image not found");
                System.Diagnostics.Debug.WriteLine("❌ Dashboard banner image not found in Resources folder");
            }
        }
        catch (Exception ex)
        {
            // If error loading, show placeholder
            ShowBannerPlaceholder(pnlBanner, $"Error loading banner: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"❌ Error loading dashboard banner: {ex.Message}");
        }

        mainContainer.Controls.Add(pnlBanner);
        yOffset += 230;

        // === STAT CARDS SECTION ===
        var statsSection = new Panel
        {
            Name = "pnlStatsSection",
            Location = new Point(20, yOffset),
            Width = this.Width - 40,
            Height = 170,
            BackColor = Color.Transparent,
            AutoSize = false
        };

        CreateStatCardGrid(statsSection);
        mainContainer.Controls.Add(statsSection);

        yOffset += 200;

        // === RECENT ACTIVITY SECTION ===
        var activitySection = new Panel
        {
            Name = "pnlActivitySection",
            Location = new Point(20, yOffset),
            Width = this.Width - 40,
            Height = 500,
            BackColor = Color.Transparent,
            AutoSize = false
        };

        CreateRecentActivitySection(activitySection);
        mainContainer.Controls.Add(activitySection);

        Controls.Add(mainContainer);
    }

    /// <summary>
    /// Helper method to show banner placeholder text.
    /// </summary>
    private void ShowBannerPlaceholder(Panel bannerPanel, string message)
    {
        var lblBannerPlaceholder = new Label
        {
            Name = "lblBannerPlaceholder",
            Text = message,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 11f, FontStyle.Regular),
            ForeColor = COLOR_TEXT_SECONDARY,
            BackColor = Color.FromArgb(240, 245, 255)
        };
        bannerPanel.Controls.Add(lblBannerPlaceholder);
    }

    /// <summary>
    /// Creates a 1-row horizontal grid of stat cards with proper sizing and spacing.
    /// Matches the Ant Design aesthetic from the reference image.
    /// </summary>
    private void CreateStatCardGrid(Panel container)
    {
        var cardConfigs = new[]
        {
            ("Total Residents", "card_residents_icon.png", COLOR_ACCENT_BLUE, nameof(DashboardSummary.TotalResidents)),
            ("Today's Appointments", "appointment_calendar.png", COLOR_ACCENT_TEAL, nameof(DashboardSummary.PendingAppointments)),
            ("Pending Transactions", "dashboard_pending.png", COLOR_ACCENT_GOLD, nameof(DashboardSummary.TransactionsReleasedToday)),
            ("Completed Today", "dashboard_complete.png", Color.FromArgb(34, 197, 94), nameof(DashboardSummary.TotalServedToday))
        };

        // Calculate card width to fit all 3 cards in one row
        int totalWidth = container.Width;
        int cardSpacing = 15;
        int cardWidth = (totalWidth - (cardSpacing * 3)) / 4;
        int cardHeight = 140;

        for (int i = 0; i < cardConfigs.Length; i++)
        {
            var (title, iconName, accentColor, propertyName) = cardConfigs[i];

            int x = i * (cardWidth + cardSpacing);
            int y = 0;

            var card = CreateStatCard(title, "0", "0%", accentColor, iconName);
            card.Location = new Point(x, y);
            card.Size = new Size(cardWidth, cardHeight);

            container.Controls.Add(card);

            // Store reference for updates
            var valueLabel = card.Controls.OfType<Label>()
                .FirstOrDefault(l => l.Name == "lblValue");
            if (valueLabel != null)
            {
                _cardMap[title] = (card, valueLabel);
            }
        }

        container.Height = cardHeight + 10;
    }

    /// <summary>
    /// Creates a single stat card with Ant Design styling: colored left accent bar, icon, value, and change indicator.
    /// </summary>
    private Guna2Panel CreateStatCard(string title, string value, string changePercent, Color accentColor, string iconName)
    {
        var card = new Guna2Panel
        {
            Name = $"card_{title.Replace(" ", "")}",
            BackColor = Color.White,
            FillColor = Color.White,
            BorderRadius = 15,
            ShadowDecoration = { Enabled = true, Color = Color.Silver, Depth = 3 },
            Padding = new Padding(16, 12, 16, 12)
        };

        // LEFT ACCENT BAR (5px wide, full height)
        var accentBar = new Guna2Panel
        {
            Name = "pnlAccent",
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accentColor,
            FillColor = accentColor,
            BorderRadius = 0,
            Margin = new Padding(0)
        };

        // ICON PANEL (left side, small circle background)
        var iconPanel = new Guna2Panel
        {
            Name = "pnlIcon",
            Width = 60,  // ✅ Increased from 50 to 60
            Height = 60,  // ✅ Increased from 50 to 60
            Top = 12,
            Left = 16,
            BackColor = Color.FromArgb(240, 245, 255),
            FillColor = Color.FromArgb(240, 245, 255),
            BorderRadius = 8,
            Margin = new Padding(0)
        };

        try
        {
            var icon = BrgyAQMS.Helpers.ResourceLoader.Scale(iconName, 40, 40);  // ✅ Increased from 32 to 40
            if (icon != null)
            {
                var picIcon = new PictureBox
                {
                    Name = "picIcon",
                    Image = icon,
                    SizeMode = PictureBoxSizeMode.CenterImage,
                    Width = 60,  // ✅ Increased from 50 to 60
                    Height = 60,  // ✅ Increased from 50 to 60
                    BackColor = Color.Transparent,
                    Anchor = AnchorStyles.None
                };
                iconPanel.Controls.Add(picIcon);
            }
        }
        catch { }

        // TITLE LABEL (top right)
        var lblTitle = new Label
        {
            Name = "lblTitle",
            Text = title,
            AutoSize = false,
            Width = 160,
            Height = 36,
            Top = 12,
            Left = 85,  // ✅ Increased from 75 to 85 (to accommodate larger icon)
            BackColor = Color.Transparent,
            ForeColor = COLOR_TEXT_SECONDARY,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
            MaximumSize = new Size( Int32.MaxValue, 36 ),
            TextAlign = ContentAlignment.TopLeft
        };

        // VALUE LABEL (large number, center right)
        var lblValue = new Label
        {
            Name = "lblValue",
            Text = value,
            AutoSize = false,
            Width = 140,
            Height = 50,
            Top = 46,
            Left = 85,  // ✅ Increased from 75 to 85 (to accommodate larger icon)
            BackColor = Color.Transparent,
            ForeColor = COLOR_TEXT_PRIMARY,
            Font = new Font("Segoe UI", 28f, FontStyle.Bold),
            TextAlign = ContentAlignment.TopLeft
        };

        // CHANGE INDICATOR LABEL (percentage, small)
        var lblChange = new Label
        {
            Name = "lblChange",
            Text = changePercent,
            AutoSize = false,
            Width = 80,
            Height = 16,
            Top = 90,
            Left = 85,  // ✅ Increased from 75 to 85 (to accommodate larger icon)
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(52, 211, 153), // Green for positive
            Font = new Font("Segoe UI", 8f, FontStyle.Regular),
            TextAlign = ContentAlignment.TopLeft
        };

        card.Controls.Add(iconPanel);
        card.Controls.Add(lblTitle);
        card.Controls.Add(lblValue);
        card.Controls.Add(lblChange);
        // Add accent bar last so it doesn't affect layout of other controls (Dock = Left)
        card.Controls.Add(accentBar);

        return card;
    }

    /// <summary>
    /// Creates the Recent Activity section with a properly styled panel and professional DataGridView.
    /// Matches Ant Design aesthetic from reference image.
    /// </summary>
    private void CreateRecentActivitySection(Panel container)
    {
        try
        {
            // Main container layout: FlowLayout for side-by-side (Activity + Quick Actions)
            var mainContent = new TableLayoutPanel
            {
                Name = "tlpActivityContent",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                AutoSize = false,
                Margin = new Padding(0)
            };
            // Adjusted to 70% Recent Activity / 30% Quick Actions
            mainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            mainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));

            // ===== LEFT SECTION: RECENT ACTIVITY TABLE =====
            var activitySection = new Panel
            {
                Name = "pnlActivitySection",
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 20, 0)  // ✅ Increased right margin for spacing with Quick Actions
            };

            // Header
            var lblActivityHeader = new Label
            {
                Name = "lblActivityHeader",
                Text = "Recent Activity",
                AutoSize = false,
                Width = 300,
                Height = 36,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(15, 40, 80),
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft
            };
            activitySection.Controls.Add(lblActivityHeader);

            // Activity panel with white background
            _pnlRecentActivity = new Guna2Panel
            {
                Name = "pnlActivityContent",
                Location = new Point(0, 40),
                Width = 800,
                Height = 420,  // ✅ Significantly increased height
                BackColor = Color.White,
                FillColor = Color.White,
                BorderRadius = 12,
                ShadowDecoration = { Enabled = true, Color = Color.FromArgb(180, 200, 230), Depth = 5 },
                Padding = new Padding(0),
                Dock = DockStyle.Fill
            };

            // DataGridView with proper styling
            _dgvRecentActivity = new Guna2DataGridView
            {
                Name = "dgvRecentActivity",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ForeColor = COLOR_TEXT_PRIMARY,
                GridColor = Color.FromArgb(230, 235, 245),
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = true,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 40 }
            };

            // Configure columns for professional appearance
            var colAction = new DataGridViewTextBoxColumn
            {
                Name           = "Action",
                HeaderText     = "Activity",
                Width          = 220,
                AutoSizeMode   = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle { Padding = new Padding(12, 0, 0, 0) }
            };
            var colName = new DataGridViewTextBoxColumn
            {
                Name           = "Name",
                HeaderText     = "Resident",
                Width          = 180,
                AutoSizeMode   = DataGridViewAutoSizeColumnMode.None
            };
            var colTime = new DataGridViewTextBoxColumn
            {
                Name           = "Time",
                HeaderText     = "Time",
                AutoSizeMode   = DataGridViewAutoSizeColumnMode.Fill
            };

            var colStatus = new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "Status",
                Width = 110,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };

            _dgvRecentActivity.Columns.AddRange(new DataGridViewColumn[] { colAction, colName, colStatus, colTime });

            // Professional styling
            _dgvRecentActivity.DefaultCellStyle.BackColor = Color.White;
            _dgvRecentActivity.DefaultCellStyle.ForeColor = COLOR_TEXT_PRIMARY;
            _dgvRecentActivity.DefaultCellStyle.Font = new Font("Segoe UI", 10f);
            _dgvRecentActivity.DefaultCellStyle.Padding = new Padding(12, 8, 12, 8);
            _dgvRecentActivity.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            _dgvRecentActivity.DefaultCellStyle.SelectionForeColor = COLOR_TEXT_PRIMARY;

            _dgvRecentActivity.ColumnHeadersDefaultCellStyle.BackColor  = Color.FromArgb(15, 40, 80);
            _dgvRecentActivity.ColumnHeadersDefaultCellStyle.ForeColor  = Color.White;
            _dgvRecentActivity.ColumnHeadersDefaultCellStyle.Font       = new Font("Segoe UI", 10f, FontStyle.Bold);
            _dgvRecentActivity.ColumnHeadersDefaultCellStyle.Padding    = new Padding(12, 8, 12, 8);
            _dgvRecentActivity.ColumnHeadersHeight = 42;

            _dgvRecentActivity.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
            _dgvRecentActivity.AlternatingRowsDefaultCellStyle.ForeColor = COLOR_TEXT_PRIMARY;
            ApplyModernGunaGridStyle(_dgvRecentActivity);

            // Custom paint the Status column as a badge
            _dgvRecentActivity.CellPainting += DgvRecentActivity_CellPainting;

            _pnlRecentActivity.Controls.Add(_dgvRecentActivity);
            activitySection.Controls.Add(_pnlRecentActivity);
            mainContent.Controls.Add(activitySection, 0, 0);

            // ===== RIGHT SECTION: QUICK ACTIONS =====
            var quickActionsSection = new Panel
            {
                Name = "pnlQuickActions",
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = new Padding(20, 0, 0, 0)  // ✅ Increased left margin for spacing
            };

            var lblQuickHeader = new Label
            {
                Name = "lblQuickHeader",
                Text = "Quick Actions",
                AutoSize = false,
                Width = 280,
                Height = 32,
                BackColor = Color.Transparent,
                ForeColor = COLOR_TEXT_PRIMARY,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft
            };
            quickActionsSection.Controls.Add(lblQuickHeader);

            // Add Quick Action buttons
            var quickActions = new[]
            {
                ("Add Resident", "card_residents_icon.png"), 
                ("New Appointment", "card_queue_icon.png"),
                ("Queue Status", "card_queue_icon.png")
            };

            int yPos = 50;
            foreach (var (actionName, iconName) in quickActions)
            {
                var btnAction = new Guna2Button
                {
                    Name = $"btn{actionName.Replace(" ", "")}",
                    Text = $"  {actionName}",
                    Location = new Point(0, yPos),
                    Size = new Size(260, 80),  // ✅ Much larger buttons (260×80)
                    BackColor = Color.FromArgb(0, 53, 128), // Dark Navy
                    ForeColor = Color.White,
                    BorderRadius = 12,  // ✅ Smooth rounded edges
                    Font = new Font("Segoe UI", 12f, FontStyle.Bold),  // ✅ Larger, bold font
                    Cursor = Cursors.Hand,
                    ImageAlign = HorizontalAlignment.Left,
                    Padding = new Padding(12, 0, 0, 0)  // ✅ Better icon spacing
                };

                try
                {
                    var icon = BrgyAQMS.Helpers.ResourceLoader.Scale(iconName, 32, 32);  // ✅ Much larger icons
                    if (icon != null) btnAction.Image = icon;
                }
                catch { }

                // Wire click event for navigation
                btnAction.Click += QuickActionButton_Click;

                // Store reference for later access
                _quickActionButtons[actionName] = btnAction;

                quickActionsSection.Controls.Add(btnAction);
                yPos += 110;  // ✅ Increased spacing between larger buttons
            }

            mainContent.Controls.Add(quickActionsSection, 1, 0);
            container.Controls.Add(mainContent);

            System.Diagnostics.Debug.WriteLine("Recent activity section created successfully");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in CreateRecentActivitySection: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
        }
    }

    /// <summary>
    /// Legacy method - kept for compatibility but functionality moved to CreateRecentActivitySection.
    /// </summary>
    private void BuildRecentActivity(Panel container, ref int yPosition)
    {
        // This method is no longer used - see CreateRecentActivitySection instead
    }

    #endregion

    #region Data Loading & Refresh

    /// <summary>
    /// Fetches fresh data from DatabaseManager.GetDashboardSummary() and updates all cards.
    /// This is called on initialization and periodically via the refresh timer.
    /// </summary>
    private async void RefreshDashboardData()
    {
        try
        {
            ShowLoadingState(true);

            // Fetch data asynchronously to prevent UI blocking
            var summary = await Task.Run(() => DatabaseManager.Instance.GetDashboardSummary(_barangayID));

            // Update UI with fetched data
            UpdateDashboardUI(summary);

            System.Diagnostics.Debug.WriteLine("Dashboard data updated successfully");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error refreshing dashboard: {ex.Message}");
            ShowError($"Failed to load dashboard: {ex.Message}");
        }
        finally
        {
            ShowLoadingState(false);
        }
    }

    /// <summary>
    /// Updates all dashboard cards with fresh data from DashboardSummary.
    /// Calculates trends (today vs yesterday) with color-coded indicators.
    /// </summary>
    private void UpdateDashboardUI(DashboardSummary summary)
    {
        if (InvokeRequired)
        {
            Invoke(() => UpdateDashboardUI(summary));
            return;
        }

        try
        {
            // Calculate trends (today vs yesterday)
            var today = DateTime.Now.Date;
            var yesterday = today.AddDays(-1);

            // Residents trend
            int residentsToday = DatabaseManager.Instance.GetResidentsCountByDate(today, _barangayID);
            int residentsYesterday = DatabaseManager.Instance.GetResidentsCountByDate(yesterday, _barangayID);
            string residentsTrend = CalculateTrendPercent(residentsToday, residentsYesterday);
            Color residentsColor = residentsToday > residentsYesterday ? 
                Color.FromArgb(34, 197, 94) : Color.FromArgb(239, 68, 68); // Green or Red

            // Appointments trend
            int appointmentsToday = DatabaseManager.Instance.GetAppointmentsCountByDate(today, _barangayID);
            int appointmentsYesterday = DatabaseManager.Instance.GetAppointmentsCountByDate(yesterday, _barangayID);
            string appointmentsTrend = CalculateTrendPercent(appointmentsToday, appointmentsYesterday);
            Color appointmentsColor = appointmentsToday > appointmentsYesterday ?
                Color.FromArgb(34, 197, 94) : Color.FromArgb(239, 68, 68);

            // Transactions trend
            int transactionsToday = DatabaseManager.Instance.GetTransactionsCountByDate(today, _barangayID);
            int transactionsYesterday = DatabaseManager.Instance.GetTransactionsCountByDate(yesterday, _barangayID);
            string transactionsTrend = CalculateTrendPercent(transactionsToday, transactionsYesterday);
            Color transactionsColor = transactionsToday > transactionsYesterday ?
                Color.FromArgb(34, 197, 94) : Color.FromArgb(239, 68, 68);

            // Update cards with actual values and trend indicators
            int filteredResidents = DatabaseManager.Instance.FetchResidents(_barangayID).Count;
            UpdateCard("Total Residents", filteredResidents.ToString(), residentsTrend, COLOR_ACCENT_BLUE);
            UpdateCard("Today's Appointments", appointmentsToday.ToString(), appointmentsTrend, COLOR_ACCENT_TEAL);
            int pendingCount = DatabaseManager.Instance.FetchTransactions(_barangayID)
                .Count(t => t.Status == TransactionStatus.Pending);
            UpdateCard("Pending Transactions", pendingCount.ToString(), transactionsTrend, COLOR_ACCENT_GOLD);

            int completedToday = DatabaseManager.Instance.GetAppointmentsCountByStatus(
                AppointmentStatus.Completed, today, _barangayID);
            int completedYesterday = DatabaseManager.Instance.GetAppointmentsCountByStatus(
                AppointmentStatus.Completed, yesterday, _barangayID);
            string completedTrend = CalculateTrendPercent(completedToday, completedYesterday);
            UpdateCard("Completed Today", completedToday.ToString(), completedTrend, Color.FromArgb(34, 197, 94));

            // Update Recent Activity grid with humanized times
            UpdateRecentActivityGrid(summary);

            System.Diagnostics.Debug.WriteLine("Dashboard UI updated successfully");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error updating dashboard UI: {ex.Message}");
        }
    }

    /// <summary>
    /// Updates a single card's value, change percentage, and color.
    /// </summary>
    private void UpdateCard(string title, string value, string changePercent, Color color)
    {
        try
        {
            if (_cardMap.TryGetValue(title, out var cardData))
            {
                cardData.ValueLabel.Text = value;
                cardData.ValueLabel.ForeColor = COLOR_TEXT_PRIMARY;

                // Find and update the change percentage label
                var changeLabel = cardData.Panel.Controls.OfType<Label>()
                    .FirstOrDefault(l => l.Name == "lblChange");
                if (changeLabel != null)
                {
                    changeLabel.Text = changePercent;
                    changeLabel.ForeColor = changePercent.StartsWith("+") || changePercent == "0%" 
                        ? Color.FromArgb(52, 211, 153)  // Green for positive
                        : Color.FromArgb(239, 68, 68);   // Red for negative
                }

                cardData.ValueLabel.Refresh();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error updating card '{title}': {ex.Message}");
        }
    }

    /// <summary>
    /// Calculates a trend percentage change between two values.
    /// Returns formatted string like "+15%" or "-8%".
    /// </summary>
    private string CalculateTrendPercent(int current, int previous)
    {
        if (previous == 0)
            return current > 0 ? "+100%" : "0%";

        decimal change = ((decimal)(current - previous) / previous) * 100;
        return change >= 0 
            ? $"+{(int)Math.Round(change)}%" 
            : $"{(int)Math.Round(change)}%";
    }

    /// <summary>
    /// Converts a DateTime to a human-readable relative time string.
    /// Examples: "Just now", "5 mins ago", "2 hours ago", "Feb 14, 2025 10:30 AM"
    /// </summary>
    private string GetRelativeTime(DateTime date)
    {
        var timeSpan = DateTime.Now - date;

        if (timeSpan.TotalSeconds < 60)
            return "Just now";

        if (timeSpan.TotalMinutes < 60)
            return $"{(int)timeSpan.TotalMinutes} mins ago";

        if (timeSpan.TotalHours < 24)
            return $"{(int)timeSpan.TotalHours} hours ago";

        return date.ToString("MMM dd, yyyy hh:mm tt");
    }

    /// <summary>
    /// Extracts the trailing status inside parentheses from an action string.
    /// Returns "New" for the literal "New Resident Registered".
    /// Returns empty string when not found.
    /// </summary>
    private string ExtractStatus(string action)
    {
        if (string.IsNullOrWhiteSpace(action))
            return string.Empty;

        if (action.Trim().Equals("New Resident Registered", StringComparison.OrdinalIgnoreCase))
            return "New";

        int open = action.LastIndexOf('(');
        int close = action.LastIndexOf(')');
        if (open >= 0 && close == action.Length - 1 && close > open)
        {
            var inner = action.Substring(open + 1, close - open - 1).Trim();
            return inner;
        }

        return string.Empty;
    }

    /// <summary>
    /// Removes a trailing " (Status)" from an action string.
    /// </summary>
    private string CleanActionText(string action)
    {
        if (string.IsNullOrWhiteSpace(action))
            return action ?? string.Empty;

        int open = action.LastIndexOf('(');
        int close = action.LastIndexOf(')');
        if (open >= 0 && close == action.Length - 1 && close > open)
        {
            return action.Substring(0, open).TrimEnd();
        }

        return action;
    }

    /// <summary>
    /// Updates the Recent Activity DataGridView with activity from DatabaseManager logs.
    /// Uses humanized time display for better UX.
    /// </summary>
    private void UpdateRecentActivityGrid(DashboardSummary summary)
    {
        if (_dgvRecentActivity == null)
            return;

        try
        {
            _dgvRecentActivity.Rows.Clear();

            // Fetch recent activity logs from database
            var activities = DatabaseManager.Instance.GetRecentActivityLogs(_barangayID, limit: 4);

            foreach (var (action, username, timestamp) in activities)
            {
                string relativeTime = GetRelativeTime(timestamp);
                string status = ExtractStatus(action);
                string cleanAction = CleanActionText(action);
                _dgvRecentActivity.Rows.Add(cleanAction, username, status, relativeTime);
            }

            // If no activities found, show placeholder rows
            if (activities.Count == 0)
            {
                _dgvRecentActivity.Rows.Add("No recent activity", "-", "", "-");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error updating Recent Activity grid: {ex.Message}");
        }
    }

    #endregion

    #region Loading & Error Handling

    /// <summary>
    /// Shows or hides the loading state.
    /// </summary>
    private void ShowLoadingState(bool isLoading)
    {
        if (InvokeRequired)
        {
            Invoke(() => ShowLoadingState(isLoading));
            return;
        }

        Enabled = !isLoading;
    }

    /// <summary>
    /// Displays error message to the user.
    /// </summary>
    private void ShowError(string message)
    {
        if (InvokeRequired)
        {
            Invoke(() => ShowError(message));
            return;
        }

        ToastHelper.Error(message);
    }

    #endregion

    #region Event Handlers

    /// <summary>
    /// Handles Quick Action button clicks to navigate to different modules.
    /// Uses MainDashboard.Instance to call ShowUserControl() for navigation.
    /// </summary>
    private void QuickActionButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Guna2Button button || MainDashboard.Instance == null)
            return;

        try
        {
            var actionText = button.Text.Trim();

            // Navigate based on button clicked
            if (actionText.Contains("Resident"))
            {
                if (_currentUser == null)
                {
                    ToastHelper.Error("Unable to open resident modal without current user.");
                    return;
                }

                using var modal = new QuickAddResidentForm(_currentUser, _barangayID);
                modal.ShowDialog(this.FindForm());
            }
            else if (actionText.Contains("Appointment"))
            {
                // Navigate directly to Appointments tab
                MainDashboard.Instance.SimulateButtonClick("Appointments");
                ToastHelper.Success("Opening Appointments...");
            }
            else if (actionText.Contains("Queue"))
            {
                // Navigate directly to Queue tab
                MainDashboard.Instance.SimulateButtonClick("Queue");
                ToastHelper.Success("Opening Queue...");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error handling quick action: {ex.Message}");
            ToastHelper.Error($"Navigation error: {ex.Message}");
        }
    }

    /// <summary>
    /// Handles the auto-refresh timer tick (30 seconds).
    /// Refreshes data and ensures relative time display stays current.
    /// </summary>
    private void RefreshTimer_Tick(object? sender, EventArgs e)
    {
        RefreshDashboardData();
    }

    /// <summary>
    /// Custom paints the Status column as a colored rounded badge.
    /// Only handles the Status column; all other cells fall through to default painting.
    /// </summary>
    private void DgvRecentActivity_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (_dgvRecentActivity == null)
            return;

        if (e.RowIndex < 0)
            return;

        if (!_dgvRecentActivity.Columns.Contains("Status"))
            return;

        int statusColIndex = _dgvRecentActivity.Columns["Status"].Index;
        if (e.ColumnIndex != statusColIndex)
            return; // only custom paint the Status column

        // Paint default background, border and selection
        e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.Focus | DataGridViewPaintParts.SelectionBackground);

        string status = e.FormattedValue?.ToString() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(status))
        {
            e.Handled = true; // suppress default text rendering for this column
            return;
        }

        // Determine colors
        Color fillColor;
        Color textColor;
        switch (status)
        {
            case "Completed":
            case "Paid":
                fillColor = Color.FromArgb(234, 243, 222); textColor = Color.FromArgb(39, 80, 10); break;
            case "Pending":
                fillColor = Color.FromArgb(250, 238, 218); textColor = Color.FromArgb(99, 56, 6); break;
            case "CheckedIn":
                fillColor = Color.FromArgb(230, 241, 251); textColor = Color.FromArgb(12, 68, 124); break;
            case "Cancelled":
            case "Rejected":
                fillColor = Color.FromArgb(252, 235, 235); textColor = Color.FromArgb(163, 45, 45); break;
            case "New":
                fillColor = Color.FromArgb(225, 245, 238); textColor = Color.FromArgb(8, 80, 65); break;
            default:
                fillColor = Color.FromArgb(241, 239, 232); textColor = Color.FromArgb(68, 68, 65); break;
        }

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var font = new Font("Segoe UI", 8.5f, FontStyle.Bold))
        {
            var textSize = g.MeasureString(status, font);
            int paddingX = 12;
            int paddingY = 6;
            int badgeWidth = (int)textSize.Width + paddingX;
            int badgeHeight = (int)textSize.Height + paddingY;
            if (badgeHeight < 20) badgeHeight = 20;
            if (badgeWidth < 40) badgeWidth = 40;

            var cellRect = e.CellBounds;
            var badgeRect = new Rectangle(
                cellRect.Left + (cellRect.Width - badgeWidth) / 2,
                cellRect.Top + (cellRect.Height - badgeHeight) / 2,
                badgeWidth,
                badgeHeight);

            using (var path = new GraphicsPath())
            {
                int radius = 10;
                path.AddArc(badgeRect.Left, badgeRect.Top, radius, radius, 180, 90);
                path.AddArc(badgeRect.Right - radius, badgeRect.Top, radius, radius, 270, 90);
                path.AddArc(badgeRect.Right - radius, badgeRect.Bottom - radius, radius, radius, 0, 90);
                path.AddArc(badgeRect.Left, badgeRect.Bottom - radius, radius, radius, 90, 90);
                path.CloseFigure();

                using (var brush = new SolidBrush(fillColor))
                    g.FillPath(brush, path);
            }

            using (var textBrush = new SolidBrush(textColor))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(status, font, textBrush, badgeRect, sf);
            }
        }

        e.Handled = true;
    }

    #endregion

    #region Cleanup

    /// <summary>
    /// Disposes of the dashboard resources.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _refreshTimer?.Stop();
            _refreshTimer?.Dispose();
            DatabaseManager.Instance.DataChanged -= HandleDataChanged;
        }
        base.Dispose(disposing);
    }

    private void HandleDataChanged()
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        BeginInvoke(RefreshDashboardData);
    }

    private static void ApplyModernGunaGridStyle(Guna2DataGridView grid)
    {
        // Row height
        grid.RowTemplate.Height = 44;

        // Remove borders between cells for clean look
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(235, 240, 248);

        // Default row — white background, dark text
        grid.DefaultCellStyle.BackColor        = Color.White;
        grid.DefaultCellStyle.ForeColor        = Color.FromArgb(30, 41, 59);
        grid.DefaultCellStyle.Font             = new Font("Segoe UI", 10f);
        grid.DefaultCellStyle.Padding          = new Padding(12, 6, 12, 6);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);

        // Alternating row — very light blue-grey, NOT black
        grid.AlternatingRowsDefaultCellStyle.BackColor        = Color.FromArgb(248, 250, 253);
        grid.AlternatingRowsDefaultCellStyle.ForeColor        = Color.FromArgb(30, 41, 59);
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
    }

    #endregion

    private void ucDashboard_Load(object sender, EventArgs e)
    {

    }
}
