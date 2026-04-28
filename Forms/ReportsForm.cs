using BrgyAQMS.Data;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;
using BrgyAQMS.Enums;
using Guna.UI2.WinForms;
using System.Drawing.Drawing2D;

namespace BrgyAQMS.Forms;

public partial class ReportsForm : Form
{
    // Readonly configuration fields
    private readonly int _barangayID;
    private readonly string _barangayName;
    private readonly bool _isAdmin;

    // Dynamic UI controls (admin mode)
    private ComboBox? _cmbBarangay;

    // Tooltip and hit-testing areas for analytics bar chart
    private ToolTip _chartTooltip = new ToolTip();
    private List<(Rectangle Bounds, string Label, int Value)> _barHitAreas = new();

    // Initialization guard to prevent event handlers during setup
    private bool _isInitializing = true;
    private Dictionary<string, int> _barangayChartData = new();
    private Dictionary<string, int> _serviceChartData = new();
    private int _paidCount = 0;
    private int _pendingCount = 0;
    private int _rejectedCount = 0;
    private List<(string Label, int Count)> _monthlyTrend = new();

    public ReportsForm(int barangayId, string barangayName, bool isMaster)
    {
        InitializeComponent();
        Helpers.FormStyler.ApplyContentForm(this);
        BackColor = UiTheme.OffWhite;
        ApplyInputStyles(this);

        _barangayID = barangayId;
        _barangayName = barangayName;
        _isAdmin = isMaster;

        // Apply modern aesthetic styling
        ApplyModernAesthetics();

        // Ensure footer panel is on top to show export button
        if (Controls.OfType<Panel>().FirstOrDefault(p => p.Dock == DockStyle.Bottom) is Panel footer)
        {
            footer.BringToFront();
        }

        // Note: pnlReportHost is no longer used here; main scroll container is pnlScrollHost

        // Hook event handlers
        dgvReport.CellFormatting += DgvReport_CellFormatting;
        dgvReport.CellPainting += DgvReport_CellPainting;
        dgvReport.CellContentClick += DgvReport_CellContentClick;  // Add image click handler
        Load += ReportsForm_Load;
        Resize += ReportsForm_Resize;
        Opacity = 0;
        Shown += (_, _) => StartFadeIn();
        DatabaseManager.Instance.DataChanged += HandleDataChanged;
        FormClosed += (_, _) => DatabaseManager.Instance.DataChanged -= HandleDataChanged;
        ApplyButtonTransitions(this);
    }

    private void ApplyInputStyles(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            if (c is TextBox txt)
            {
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.Font = new Font("Segoe UI", 10f);
            }

            if (c is ComboBox cmb)
            {
                cmb.FlatStyle = FlatStyle.Flat;
                cmb.Font = new Font("Segoe UI", 10f);
            }

            if (c.HasChildren)
            {
                ApplyInputStyles(c);
            }
        }
    }

    /// <summary>
    /// Applies modern aesthetic styling to DataGridView and other UI components.
    /// Encapsulates all pro-look styling logic including header styling, selection colors,
    /// cell formatting, and responsive behavior.
    /// </summary>
    private void ApplyModernAesthetics()
    {
        BackColor = UiTheme.OffWhite;

        // Apply base DataGridView styling from UiStyler (this handles the clean white look)
        UiStyler.StyleDataGridView(dgvReport);

        // Only override specific properties if needed
        dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // Remove left/right borders for clean grid lines
        dgvReport.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
        dgvReport.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;

        // Apply bold styling to Most Used Service label
        if (lblMostUsed != null)
        {
            lblMostUsed.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
        }
    }

        private Panel MakeSummaryCard(string title, Label valueLabel, Color accentColor)
    {
        var card = new Panel
        {
            BackColor = UiTheme.White,
            Margin = new Padding(10, 0, 10, 0),
            Dock = DockStyle.Fill,
            Tag = accentColor
        };

        var accentStrip = new Panel
        {
            Dock = DockStyle.Left,
            Width = 4,
            BackColor = accentColor,
            Margin = new Padding(0)
        };
        card.Controls.Add(accentStrip);

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(20),
            Margin = new Padding(0)
        };
        card.Controls.Add(content);

        var lblTitle = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 24,
            Font = new Font("Segoe UI", 9f, FontStyle.Regular),
            ForeColor = UiTheme.MutedText,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Margin = new Padding(0)
        };
        content.Controls.Add(lblTitle);

        valueLabel.Dock = DockStyle.Fill;
        valueLabel.Font = new Font("Segoe UI", 28f, FontStyle.Bold);
        valueLabel.ForeColor = UiTheme.PrimaryBlue;
        valueLabel.TextAlign = ContentAlignment.TopLeft;
        valueLabel.AutoSize = false;
        valueLabel.Margin = new Padding(0);
        content.Controls.Add(valueLabel);
        valueLabel.BringToFront();

        card.Resize -= Card_Resize;
        card.Resize += Card_Resize;

        card.Paint -= Card_Paint;
        card.Paint += Card_Paint;

        return card;
    }

    private void ReportsForm_Load(object? sender, EventArgs e)
    {
        // Wire up filter bar paint handler
        pnlAnalyticsContainer.Paint -= PnlAnalyticsContainer_Paint;
        pnlAnalyticsContainer.Paint += PnlAnalyticsContainer_Paint;

        // ✅ NEW: Add resize handler to force redraw during sidebar animation
        pnlAnalyticsContainer.Resize -= PnlAnalyticsContainer_Resize;
        pnlAnalyticsContainer.Resize += PnlAnalyticsContainer_Resize;

        // Wire mouse move handler for analytics tooltip
        pnlAnalyticsContainer.MouseMove -= PnlAnalytics_MouseMove;
        pnlAnalyticsContainer.MouseMove += PnlAnalytics_MouseMove;

        // Footer buttons are created in designer; no runtime button injection needed

        if (_isAdmin)
        {
            BuildAdminLayout();
        }
        else
        {
            BuildStaffLayout();
        }
    }

    /// <summary>
    /// Handle form resize to ensure proper layout with sticky anchoring
    /// </summary>
    private void ReportsForm_Resize(object? sender, EventArgs e)
    {
        // Ensure the form is large enough for minimal layout
        if (Width < 600 || Height < 400)
            return;

        // Force layout calculation to ensure all docked controls update properly
        PerformLayout();
    }

    private void BuildStaffLayout()
    {
        _isInitializing = true;  // Prevent event handlers during initialization

        try
        {
            // Existing staff layout
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;

            var services = new List<Service> { new() { ServiceID = 0, ServiceName = "All Services" } };
            services.AddRange(DatabaseManager.Instance.FetchServices());
            cmbServiceFilter.DataSource = services;
            cmbServiceFilter.DisplayMember = "ServiceName";
            cmbServiceFilter.ValueMember = "ServiceID";

            // Subscribe to filter change events (only once)
            cmbServiceFilter.SelectedValueChanged -= CmbServiceFilter_SelectedValueChanged_Staff;
            cmbServiceFilter.SelectedValueChanged += CmbServiceFilter_SelectedValueChanged_Staff;

            dtpFrom.ValueChanged -= DtpFrom_ValueChanged_Staff;
            dtpFrom.ValueChanged += DtpFrom_ValueChanged_Staff;

            dtpTo.ValueChanged -= DtpTo_ValueChanged_Staff;
            dtpTo.ValueChanged += DtpTo_ValueChanged_Staff;

            lblContext.Text = _barangayName;
            picAnalytics.Image = Helpers.ResourceLoader.Scale(
                "9. Reports & Analytics Illustration.png", 80, 72);
        }
        finally
        {
            _isInitializing = false;  // Allow event handlers now
            GenerateReport();  // Generate report once after initialization
        }
    }

    private void BuildAdminLayout()
    {
        _isInitializing = true;  // Prevent event handlers during initialization

        try
        {
            // Configure designer controls for admin layout
            lblContext.Visible = false;

            // Set up date pickers (default to last 6 months for monthly trend)
            dtpFrom.Value = DateTime.Today.AddMonths(-6);
            dtpTo.Value = DateTime.Today;

            // Set up service filter combobox
            var services = new List<Service> { new() { ServiceID = 0, ServiceName = "All Services" } };
            services.AddRange(DatabaseManager.Instance.FetchServices());
            cmbServiceFilter.DataSource = services;
            cmbServiceFilter.DisplayMember = "ServiceName";
            cmbServiceFilter.ValueMember = "ServiceID";
            cmbServiceFilter.Size = new Size(150, 23);  // Reduce width for admin layout

            // Unsubscribe old event handlers first
            cmbServiceFilter.SelectedValueChanged -= CmbServiceFilter_SelectedValueChanged_Admin;
            dtpFrom.ValueChanged -= DtpFrom_ValueChanged_Admin;
            dtpTo.ValueChanged -= DtpTo_ValueChanged_Admin;

            // Find filter panel
            var pnlFilter = Controls.OfType<Panel>().FirstOrDefault(p => p.Dock == DockStyle.Top && p.Height == 80);

            // Safely dispose of old barangay combobox
            if (_cmbBarangay != null)
            {
                _cmbBarangay.SelectedValueChanged -= CmbBarangay_SelectedValueChanged_Admin;
                if (pnlFilter != null && pnlFilter.Controls.Contains(_cmbBarangay))
                {
                    pnlFilter.Controls.Remove(_cmbBarangay);
                }
                _cmbBarangay.Dispose();
                _cmbBarangay = null;
            }

            // Set up barangay combobox
            _cmbBarangay = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(520, 14),
                Size = new Size(160, 23),
                Font = new Font("Segoe UI", 9f)
            };
            var barangays = new List<Barangay> { new(0, "All Barangays") };
            barangays.AddRange(DatabaseManager.Instance.FetchBarangays());
            _cmbBarangay.DataSource = barangays;
            _cmbBarangay.DisplayMember = "Name";
            _cmbBarangay.ValueMember = "BarangayID";

            // Add barangay combobox to filter panel
            if (pnlFilter != null)
            {
                pnlFilter.Controls.Add(_cmbBarangay);
            }

            // Subscribe to change events (now that controls are ready)
            cmbServiceFilter.SelectedValueChanged += CmbServiceFilter_SelectedValueChanged_Admin;
            _cmbBarangay.SelectedValueChanged += CmbBarangay_SelectedValueChanged_Admin;
            dtpFrom.ValueChanged += DtpFrom_ValueChanged_Admin;
            dtpTo.ValueChanged += DtpTo_ValueChanged_Admin;
        }
        finally
        {
            _isInitializing = false;  // Allow event handlers now
            if (_cmbBarangay != null)
            {
                GenerateAdminReport(cmbServiceFilter);  // Generate report once after initialization
            }
        }
    }

    // Event handlers for Staff layout
    private void CmbServiceFilter_SelectedValueChanged_Staff(object? sender, EventArgs e)
    {
        if (!_isInitializing) GenerateReport();
    }

    private void DtpFrom_ValueChanged_Staff(object? sender, EventArgs e)
    {
        if (!_isInitializing) GenerateReport();
    }

    private void DtpTo_ValueChanged_Staff(object? sender, EventArgs e)
    {
        if (!_isInitializing) GenerateReport();
    }

    // Event handlers for Admin layout
    private void CmbServiceFilter_SelectedValueChanged_Admin(object? sender, EventArgs e)
    {
        if (!_isInitializing) GenerateAdminReport(cmbServiceFilter);
    }

    private void DtpFrom_ValueChanged_Admin(object? sender, EventArgs e)
    {
        if (!_isInitializing) GenerateAdminReport(cmbServiceFilter);
    }

    private void DtpTo_ValueChanged_Admin(object? sender, EventArgs e)
    {
        if (!_isInitializing) GenerateAdminReport(cmbServiceFilter);
    }

    private void CmbBarangay_SelectedValueChanged_Admin(object? sender, EventArgs e)
    {
        if (!_isInitializing) GenerateAdminReport(cmbServiceFilter);
    }


    private void GenerateAdminReport(ComboBox cmbService)
    {
        SetLoadingState(true);
        try
        {
            int svcFilter = GetSelectedInt(cmbService, 0);
            int barangayFilter = GetSelectedInt(_cmbBarangay, 0);

            var txns = DatabaseManager.Instance.FetchTransactionReportRows(
                barangayFilter == 0 ? null : barangayFilter,
                dtpFrom.Value.Date,
                dtpTo.Value.Date,
                svcFilter);

            // Cache chart data
            _barangayChartData = txns
                .GroupBy(t => t.BarangayName)
                .ToDictionary(g => g.Key, g => g.Count());

            _serviceChartData = txns
                .GroupBy(t => t.ServiceName)
                .ToDictionary(g => g.Key, g => g.Count());

            _paidCount     = txns.Count(t => t.Status.Equals("Paid", StringComparison.OrdinalIgnoreCase) || t.Status.Equals("Released", StringComparison.OrdinalIgnoreCase));
            _pendingCount  = txns.Count(t => t.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase));
            _rejectedCount = txns.Count(t => t.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase));

            // Monthly trend: always use last 6 months independent of the table filters
            var trendFrom = DateTime.Today.AddMonths(-5);
            var trendStart = new DateTime(trendFrom.Year, trendFrom.Month, 1);
            var trendTxns = DatabaseManager.Instance.FetchTransactionReportRows(
                barangayFilter == 0 ? null : barangayFilter,
                trendStart,
                DateTime.Today,
                0); // 0 = all services for trend

            _monthlyTrend = trendTxns
                .GroupBy(t => new { t.Date.Year, t.Date.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => (Label: $"{g.Key.Month}/{g.Key.Year}", Count: g.Count()))
                .ToList();

            // Ensure all 6 months appear even if some have 0 transactions
            var allMonths = Enumerable.Range(0, 6)
                .Select(i => trendStart.AddMonths(i))
                .Select(d => (Label: $"{d.Month}/{d.Year}", Month: d.Month, Year: d.Year))
                .ToList();

            _monthlyTrend = allMonths
                .Select(m => (
                    Label: m.Label,
                    Count: _monthlyTrend.FirstOrDefault(t => t.Label == m.Label).Count
                ))
                .ToList();

            var serviceNames = txns
                .GroupBy(t => t.ServiceID)
                .ToDictionary(g => g.Key, g => g.First().ServiceName);
            var txnsForSummary = txns.Select(t => new Transaction
            {
                TransactionID = t.TransactionID,
                ResidentID = t.ResidentID,
                ServiceID = t.ServiceID,
                BarangayID = t.BarangayID,
                Date = t.Date,
                Amount = t.Amount,
                    Status = (t.Status.Equals("Paid", StringComparison.OrdinalIgnoreCase) || t.Status.Equals("Released", StringComparison.OrdinalIgnoreCase))
                        ? TransactionStatus.Paid
                        : t.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase)
                            ? TransactionStatus.Rejected
                            : TransactionStatus.Pending
            }).ToList();
            UpdateSummaryCardsFromTransactions(txnsForSummary, serviceNames, includeUsagePercent: true);

            // Populate data grid with additional "Processed By" column
            dgvReport.Rows.Clear();
            dgvReport.Columns.Clear();
            dgvReport.Columns.Add("Resident", "Resident");
            dgvReport.Columns.Add("Service", "Service");
            dgvReport.Columns.Add("Date", "Date");
            dgvReport.Columns.Add("Status", "Status");
            dgvReport.Columns.Add("Barangay", "Barangay");
            dgvReport.Columns.Add("ProcessedBy", "Processed By");

            // Use proportional fill for columns across full width
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            try
            {
                dgvReport.Columns["Resident"].FillWeight = 18;
                dgvReport.Columns["Service"].FillWeight = 28;
                dgvReport.Columns["Date"].FillWeight = 15;
                dgvReport.Columns["Status"].FillWeight = 15;
                dgvReport.Columns["Barangay"].FillWeight = 14;
                if (dgvReport.Columns.Contains("ProcessedBy"))
                    dgvReport.Columns["ProcessedBy"].FillWeight = 10;
            }
            catch { }

            // Set minimum widths for Date and Status columns to prevent cramping
            if (dgvReport.Columns.Contains("Date")) dgvReport.Columns["Date"].MinimumWidth = 100;
            if (dgvReport.Columns.Contains("Status")) dgvReport.Columns["Status"].MinimumWidth = 100;

            foreach (var t in txns)
            {
                dgvReport.Rows.Add(
                    t.ResidentName,
                    t.ServiceName,
                    t.Date.ToString("MMM dd, yyyy"),
                    t.Status,
                    t.BarangayName,
                    t.ProcessedByName);
            }

            // Resize pnlTableContainer to fit DGV content height
            try
            {
                int headerHeight  = dgvReport.ColumnHeadersHeight;
                int rowHeight     = dgvReport.RowTemplate.Height > 0 ? dgvReport.RowTemplate.Height : 30;
                int rowsHeight    = dgvReport.Rows.Count * rowHeight;
                int minHeight     = 250;
                int targetHeight  = Math.Max(minHeight, headerHeight + rowsHeight + 8);
                if (pnlTableContainer != null)
                {
                    pnlTableContainer.Height = targetHeight;
                    // Force pnlScrollHost to recalculate scroll range
                    pnlScrollHost?.PerformLayout();
                    pnlScrollHost?.ScrollControlIntoView(pnlTableContainer);
                }
            }
            catch { }

            picEmptyState.Image = Helpers.ResourceLoader.Scale(
                "Empty state when DataGridView has no records.png", 180, 180);
            bool isEmpty = dgvReport.Rows.Count == 0;
            picEmptyState.Visible = isEmpty;

            // Center the empty state image within pnlTableContainer
            if (isEmpty && pnlTableContainer != null)
            {
                picEmptyState.Location = new Point(
                    (pnlTableContainer.Width - picEmptyState.Width) / 2,
                    (pnlTableContainer.Height - picEmptyState.Height) / 2);
            }

            // Refresh analytics charts and update record count
            pnlAnalyticsContainer.Invalidate();
            UpdateRecordCountLabel();
        }
        finally
        {
            SetLoadingState(false);
        }
    }

    private void GenerateReport()
    {
        // Guard: ensure From date is not later than To date
        try
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                ToastNotification.Show("The From date cannot be later than the To date.", ToastType.Error);
                return;
            }
        }
        catch { }

        if (_isAdmin)
        {
            GenerateAdminReport(cmbServiceFilter);
        }
        else
        {
            SetLoadingState(true);
            try
            {
                int svcFilter = GetSelectedInt(cmbServiceFilter, 0);
                var txns = DatabaseManager.Instance.FetchTransactionReportRows(
                    _barangayID == 0 ? null : _barangayID,
                    dtpFrom.Value.Date,
                    dtpTo.Value.Date,
                    svcFilter);

                // Cache chart data
                _barangayChartData = txns
                    .GroupBy(t => t.BarangayName)
                    .ToDictionary(g => g.Key, g => g.Count());

                _serviceChartData = txns
                    .GroupBy(t => t.ServiceName)
                    .ToDictionary(g => g.Key, g => g.Count());

                _paidCount     = txns.Count(t => t.Status.Equals("Paid", StringComparison.OrdinalIgnoreCase) || t.Status.Equals("Released", StringComparison.OrdinalIgnoreCase));
                _pendingCount  = txns.Count(t => t.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase));
                _rejectedCount = txns.Count(t => t.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase));

                // Monthly trend: always use last 6 months independent of the table filters
                var trendFrom = DateTime.Today.AddMonths(-5);
                var trendStart = new DateTime(trendFrom.Year, trendFrom.Month, 1);
                var trendTxns = DatabaseManager.Instance.FetchTransactionReportRows(
                    _barangayID == 0 ? null : _barangayID,
                    trendStart,
                    DateTime.Today,
                    0); // 0 = all services for trend

                _monthlyTrend = trendTxns
                    .GroupBy(t => new { t.Date.Year, t.Date.Month })
                    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                    .Select(g => (Label: $"{g.Key.Month}/{g.Key.Year}", Count: g.Count()))
                    .ToList();

                // Ensure all 6 months appear even if some have 0 transactions
                var allMonths = Enumerable.Range(0, 6)
                    .Select(i => trendStart.AddMonths(i))
                    .Select(d => (Label: $"{d.Month}/{d.Year}", Month: d.Month, Year: d.Year))
                    .ToList();

                _monthlyTrend = allMonths
                    .Select(m => (
                        Label: m.Label,
                        Count: _monthlyTrend.FirstOrDefault(t => t.Label == m.Label).Count
                    ))
                    .ToList();

                var serviceNames = txns
                    .GroupBy(t => t.ServiceID)
                    .ToDictionary(g => g.Key, g => g.First().ServiceName);
                var txnsForSummary = txns.Select(t => new Transaction
                {
                    TransactionID = t.TransactionID,
                    ResidentID = t.ResidentID,
                    ServiceID = t.ServiceID,
                    BarangayID = t.BarangayID,
                    Date = t.Date,
                    Amount = t.Amount,
                    Status = (t.Status.Equals("Paid", StringComparison.OrdinalIgnoreCase) || t.Status.Equals("Released", StringComparison.OrdinalIgnoreCase))
                        ? TransactionStatus.Paid
                        : t.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase)
                            ? TransactionStatus.Rejected
                            : TransactionStatus.Pending
                }).ToList();
                UpdateSummaryCardsFromTransactions(txnsForSummary, serviceNames, includeUsagePercent: false);

                dgvReport.Rows.Clear();
                dgvReport.Columns.Clear();
                dgvReport.Columns.Add("Resident", "Resident");
                dgvReport.Columns.Add("Service", "Service");
                dgvReport.Columns.Add("Date", "Date");
                dgvReport.Columns.Add("Status", "Status");
                dgvReport.Columns.Add("Barangay", "Barangay");

                // Use proportional fill for columns across full width
                dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                try
                {
                    dgvReport.Columns["Resident"].FillWeight = 18;
                    dgvReport.Columns["Service"].FillWeight = 28;
                    dgvReport.Columns["Date"].FillWeight = 15;
                    dgvReport.Columns["Status"].FillWeight = 15;
                    dgvReport.Columns["Barangay"].FillWeight = 14;
                    if (dgvReport.Columns.Contains("ProcessedBy"))
                        dgvReport.Columns["ProcessedBy"].FillWeight = 10;
                }
                catch { }

                // Set minimum widths for Date and Status columns to prevent cramping
                if (dgvReport.Columns.Contains("Date")) dgvReport.Columns["Date"].MinimumWidth = 100;
                if (dgvReport.Columns.Contains("Status")) dgvReport.Columns["Status"].MinimumWidth = 100;

                foreach (var t in txns)
                {
                    dgvReport.Rows.Add(
                        t.ResidentName,
                        t.ServiceName,
                        t.Date.ToString("MMM dd, yyyy"),
                        t.Status,
                        t.BarangayName);
                }

                // Resize pnlTableContainer to fit DGV content height
                try
                {
                    int headerHeight  = dgvReport.ColumnHeadersHeight;
                    int rowHeight     = dgvReport.RowTemplate.Height > 0 ? dgvReport.RowTemplate.Height : 30;
                    int rowsHeight    = dgvReport.Rows.Count * rowHeight;
                    int minHeight     = 250;
                    int targetHeight  = Math.Max(minHeight, headerHeight + rowsHeight + 8);
                    if (pnlTableContainer != null)
                    {
                        pnlTableContainer.Height = targetHeight;
                        // Force pnlScrollHost to recalculate scroll range
                        pnlScrollHost?.PerformLayout();
                        pnlScrollHost?.ScrollControlIntoView(pnlTableContainer);
                    }
                }
                catch { }

                            picEmptyState.Image = Helpers.ResourceLoader.Scale(
                                "Empty state when DataGridView has no records.png", 180, 180);
                            bool isEmpty = dgvReport.Rows.Count == 0;
                            picEmptyState.Visible = isEmpty;

                            // Center the empty state image within pnlTableContainer
                            if (isEmpty && pnlTableContainer != null)
                            {
                                picEmptyState.Location = new Point(
                                    (pnlTableContainer.Width - picEmptyState.Width) / 2,
                                    (pnlTableContainer.Height - picEmptyState.Height) / 2);
                            }

                            // Refresh analytics charts and update record count
                            pnlAnalyticsContainer.Invalidate();
                            UpdateRecordCountLabel();
                        }
                        finally
                        {
                            SetLoadingState(false);
                        }
                    }
                }

    private void UpdateSummaryCardsFromTransactions(
        List<Transaction> txns,
        Dictionary<int, string> serviceNames,
        bool includeUsagePercent)
    {
        var totalTxnsText = txns.Count.ToString();
        var totalResidentsText = txns.Select(t => t.ResidentID).Distinct().Count().ToString();

        lblTotalTransactions.Text = totalTxnsText;
        lblTotalResidents.Text = totalResidentsText;
        // Total Revenue card
        var totalRevenue = txns.Sum(t => t.Amount);
        if (lblTotalRevenue != null)
            lblTotalRevenue.Text = $"₱{totalRevenue:N2}";

        // Completion Rate card
        int completed = txns.Count(t => t.Status == TransactionStatus.Paid);
        double rate   = txns.Count > 0 ? (completed * 100.0 / txns.Count) : 0;
        if (lblCompletionRate != null)
            lblCompletionRate.Text = $"{rate:F0}%";

        var mostUsedService = txns
            .GroupBy(t => t.ServiceID)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        if (mostUsedService is null || !serviceNames.TryGetValue(mostUsedService.Key, out var serviceName))
        {
            lblMostUsed.Text = "-";
            return;
        }

                    if (!includeUsagePercent)
                    {
                        lblMostUsed.Text = serviceName;
                        // Dynamic font scaling: keep text as large as possible without overflow
                        if (serviceName.Length > 30)
                            lblMostUsed.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                        else if (serviceName.Length > 20)
                            lblMostUsed.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                        else
                            lblMostUsed.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
                        return;
                    }

                    int usagePercent = txns.Count > 0 ? (mostUsedService.Count() * 100) / txns.Count : 0;
                    lblMostUsed.Text = $"{serviceName} ({usagePercent}%)";
                    // Dynamic font scaling for long service names with percentage
                    if (serviceName.Length > 30)
                        lblMostUsed.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                    else if (serviceName.Length > 20)
                        lblMostUsed.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                    else
                        lblMostUsed.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
                }

    private void SetLoadingState(bool isLoading)
    {
        if (isLoading)
        {
            lblLoading.Location = new Point(
                dgvReport.Left + (dgvReport.Width - lblLoading.Width) / 2,
                dgvReport.Top + (dgvReport.Height - lblLoading.Height) / 2);
        }

        lblLoading.Visible = isLoading;
        dgvReport.Visible = !isLoading;
    }

    /// <summary>
    /// Update the record count label in the footer
    /// </summary>
    private void UpdateRecordCountLabel()
    {
        int recordCount = dgvReport.Rows.Count;
        lblRecordCount.Text = $"Showing {recordCount} {(recordCount == 1 ? "record" : "records")}";
    }

    /// <summary>
    /// Check if a string is a valid image file path
    /// </summary>
    private static bool IsImagePath(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        string lowerValue = value.ToLower();
        string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".tiff" };

        return imageExtensions.Any(ext => lowerValue.EndsWith(ext)) && 
               (File.Exists(value) || value.StartsWith("http://") || value.StartsWith("https://"));
    }

    /// <summary>
    /// Open image in a modal dialog
    /// </summary>
    private void ShowImageModal(string imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath) || !IsImagePath(imagePath))
            return;

        try
        {
            // Create modal form
            var modalForm = new Form
            {
                Text = "Image Preview",
                Width = 600,
                Height = 500,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowIcon = false,
                BackColor = UiTheme.OffWhite
            };

            // Create PictureBox to display image
            var picImage = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };

            // Load image
            try
            {
                if (imagePath.StartsWith("http://") || imagePath.StartsWith("https://"))
                {
                    using var webClient = new System.Net.WebClient();
                    using var stream = webClient.OpenRead(imagePath);
                    picImage.Image = Image.FromStream(stream);
                }
                else
                {
                    picImage.Image = Image.FromFile(imagePath);
                }
            }
            catch (Exception ex)
            {
                ToastNotification.Show($"Error loading image: {ex.Message}", ToastType.Error);
                return;
            }

            // Create close button
            var btnClose = new AntdUI.Button
            {
                Text = "Close",
                Dock = DockStyle.Bottom,
                Height = 40,
                Margin = new Padding(10),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            btnClose.GetType().GetProperty("Type")?.SetValue(btnClose, 
                Enum.Parse(btnClose.GetType().GetProperty("Type")?.PropertyType ?? typeof(object), "Primary"));
            btnClose.Click += (s, e) => modalForm.Close();

            // Add controls to form
            var pnlContainer = new Panel { Dock = DockStyle.Fill };
            pnlContainer.Controls.Add(picImage);
            pnlContainer.Controls.Add(btnClose);

            modalForm.Controls.Add(pnlContainer);
            modalForm.ShowDialog(this);
        }
        catch (Exception ex)
        {
            ToastNotification.Show($"Error opening image: {ex.Message}", ToastType.Error);
        }
    }

    private void DgvReport_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        var statusColIndex = dgvReport.Columns["Status"]?.Index ?? -1;
        if (statusColIndex < 0 || e.ColumnIndex != statusColIndex)
            return;

        var status = e.Value?.ToString() ?? string.Empty;

        if (status == "Rejected")
        {
            e.CellStyle.BackColor = Color.FromArgb(255, 235, 238);  // #FFEBEE
            e.CellStyle.ForeColor = Color.FromArgb(198, 40, 40);    // #C62828
        }

        e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
    }

    /// <summary>
    /// Handle cell content click for image viewing and other interactions
    /// </summary>
    private void DgvReport_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
            return;

        // Get the clicked cell value
        var cellValue = dgvReport.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();

        // Check if the cell contains an image path
        if (!string.IsNullOrWhiteSpace(cellValue) && IsImagePath(cellValue))
        {
            ShowImageModal(cellValue);
        }
    }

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

    private void DgvReport_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex == -1)
        {
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.ContentForeground);

            using var headerBottomPen = new Pen(Color.FromArgb(230, 235, 245), 1f);
            e.Graphics.DrawLine(
                headerBottomPen,
                e.CellBounds.Left,
                e.CellBounds.Bottom - 1,
                e.CellBounds.Right,
                e.CellBounds.Bottom - 1);

            e.Handled = true;
            return;
        }

        if (e.RowIndex < 0)
            return;

        // Check if cell contains an image path - show icon instead of path
        var cellValue = e.Value?.ToString();
        if (!string.IsNullOrWhiteSpace(cellValue) && IsImagePath(cellValue))
        {
            e.Handled = true;
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);

            // Draw image clip icon
            Color iconBackColor = Color.FromArgb(232, 245, 255);  // Light blue
            Color iconTextColor = Color.FromArgb(13, 71, 161);     // Dark blue

            using var badgeFont = new Font("Segoe UI", 10f, FontStyle.Regular);
            const string iconText = "📎";  // Clip icon

            var textSize = e.Graphics.MeasureString(iconText, badgeFont);
            int badgeWidth = Math.Min(e.CellBounds.Width - 12, (int)textSize.Width + 20);
            int badgeHeight = Math.Min(e.CellBounds.Height - 8, 28);
            var badgeRect = new Rectangle(
                e.CellBounds.X + (e.CellBounds.Width - badgeWidth) / 2,
                e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2,
                badgeWidth,
                badgeHeight);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw pill-shaped background
            using (var path = CreateRoundedRectPath(badgeRect, badgeHeight / 2))
            using (var fillBrush = new SolidBrush(iconBackColor))
            using (var borderPen = new Pen(iconTextColor, 1f))
            {
                e.Graphics.FillPath(fillBrush, path);
                e.Graphics.DrawPath(borderPen, path);
            }

            // Draw icon with tooltip hint
            TextRenderer.DrawText(
                e.Graphics,
                iconText,
                badgeFont,
                badgeRect,
                iconTextColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            return;
        }

        // Handle Status column badges (Completed/Pending)
        var statusColIndex = dgvReport.Columns["Status"]?.Index ?? -1;
        if (statusColIndex >= 0 && e.ColumnIndex == statusColIndex)
        {
            var statusRaw = e.Value?.ToString() ?? string.Empty;
            var statusText = (statusRaw.Equals("Released", StringComparison.OrdinalIgnoreCase) || statusRaw.Equals("Paid", StringComparison.OrdinalIgnoreCase))
                ? "Completed"
                : statusRaw;

            // Determine badge colors based on status (support Completed, Pending, Rejected, Cancelled)
            bool isCompleted = statusText.Equals("Completed", StringComparison.OrdinalIgnoreCase);
            bool isPending = statusText.Equals("Pending", StringComparison.OrdinalIgnoreCase);
            bool isRejected = statusText.Equals("Rejected", StringComparison.OrdinalIgnoreCase);
            bool isCancelled = statusText.Equals("Cancelled", StringComparison.OrdinalIgnoreCase);

            if (isCompleted || isPending || isRejected || isCancelled)
            {
                e.Handled = true;
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);

                // Light pill-shaped backgrounds with dark text
                Color badgeBackColor, badgeTextColor;
                if (isCompleted)
                {
                    badgeBackColor = Color.FromArgb(220, 245, 225);  // Light green background
                    badgeTextColor = Color.FromArgb(25, 135, 50);     // Dark green text
                }
                else if (isRejected || isCancelled)
                {
                    badgeBackColor = Color.FromArgb(255, 235, 238);  // Light red background
                    badgeTextColor = Color.FromArgb(198, 40, 40);    // Dark red text
                }
                else // isPending
                {
                    badgeBackColor = Color.FromArgb(255, 240, 220);  // Light orange background
                    badgeTextColor = Color.FromArgb(200, 100, 20);    // Dark orange text
                }

                using var badgeFont = new Font("Segoe UI", 9f, FontStyle.Bold);

                // Use Graphics.MeasureString for precise text width calculation
                var textSize = e.Graphics.MeasureString(statusText, badgeFont);

                // Dynamically adjust pill width with 10px padding on both sides (20px total)
                int badgeWidth = Math.Min(e.CellBounds.Width - 12, Math.Max(80, (int)textSize.Width + 20));
                int badgeHeight = Math.Min(e.CellBounds.Height - 8, 28);
                var badgeRect = new Rectangle(
                    e.CellBounds.X + (e.CellBounds.Width - badgeWidth) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2,
                    badgeWidth,
                    badgeHeight);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Draw pill-shaped background with border
                using (var path = CreateRoundedRectPath(badgeRect, badgeHeight / 2))
                using (var fillBrush = new SolidBrush(badgeBackColor))
                using (var borderPen = new Pen(badgeTextColor, 1.2f))
                {
                    e.Graphics.FillPath(fillBrush, path);
                    e.Graphics.DrawPath(borderPen, path);
                }

                // Draw text centered in the pill using TextRenderer for perfect alignment
                TextRenderer.DrawText(
                    e.Graphics,
                    statusText,
                    badgeFont,
                    badgeRect,
                    badgeTextColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                return;
            }
        }

        // Handle Service column badges for long service names like "Certificate of Residency"
        var serviceColIndex = dgvReport.Columns["Service"]?.Index ?? -1;
        if (serviceColIndex >= 0 && e.ColumnIndex == serviceColIndex)
        {
            var serviceText = e.Value?.ToString() ?? string.Empty;

            // Check if service name is long enough to need badge styling (more than 8 characters)
            if (!string.IsNullOrWhiteSpace(serviceText) && serviceText.Length > 8)
            {
                e.Handled = true;
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);

                // Professional service badge styling
                Color badgeBackColor = Color.FromArgb(232, 245, 255);  // Light blue background
                Color badgeTextColor = Color.FromArgb(13, 71, 161);     // Dark blue text

                using var badgeFont = new Font("Segoe UI", 9f, FontStyle.Regular);

                // Use Graphics.MeasureString for precise text width calculation
                var textSize = e.Graphics.MeasureString(serviceText, badgeFont);

                // Dynamically adjust pill width with 10px padding on both sides (20px total)
                // Allow more width for service names than status badges
                int badgeWidth = Math.Min(e.CellBounds.Width - 12, (int)textSize.Width + 20);
                int badgeHeight = Math.Min(e.CellBounds.Height - 8, 28);
                var badgeRect = new Rectangle(
                    e.CellBounds.X + (e.CellBounds.Width - badgeWidth) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2,
                    badgeWidth,
                    badgeHeight);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Draw pill-shaped background with border
                using (var path = CreateRoundedRectPath(badgeRect, badgeHeight / 2))
                using (var fillBrush = new SolidBrush(badgeBackColor))
                using (var borderPen = new Pen(badgeTextColor, 1f))
                {
                    e.Graphics.FillPath(fillBrush, path);
                    e.Graphics.DrawPath(borderPen, path);
                }

                // Draw text centered in the pill using TextRenderer for perfect alignment
                TextRenderer.DrawText(
                    e.Graphics,
                    serviceText,
                    badgeFont,
                    badgeRect,
                    badgeTextColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                return;
            }
        }
    }

    private void btnGenerate_Click(object sender, EventArgs e)
    {
        GenerateReport();
    }

    private void btnExportCsv_Click(object sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = $"BrgyAQMS_Report_{DateTime.Today:yyyyMMdd}.csv"
        };

        if (sfd.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var lines = new List<string>();
        
        // Header row - adjust for admin layout
        if (_isAdmin)
        {
            lines.Add("Resident,Service,Date,Status,Barangay,Processed By");
        }
        else
        {
            lines.Add("Resident,Service,Date,Status,Barangay");
        }

        foreach (DataGridViewRow row in dgvReport.Rows)
        {
            if (row.IsNewRow)
            {
                continue;
            }

            if (_isAdmin && dgvReport.Columns.Count >= 6)
            {
                lines.Add(string.Join(",", 
                    row.Cells[0].Value ?? "",
                    row.Cells[1].Value ?? "",
                    row.Cells[2].Value ?? "",
                    row.Cells[3].Value ?? "",
                    row.Cells[4].Value ?? "",
                    row.Cells[5].Value ?? ""));
            }
            else
            {
                lines.Add(string.Join(",",
                    row.Cells[0].Value ?? "",
                    row.Cells[1].Value ?? "",
                    row.Cells[2].Value ?? "",
                    row.Cells[3].Value ?? "",
                    row.Cells[4].Value ?? ""));
            }
        }

        File.WriteAllLines(sfd.FileName, lines);
        ToastHelper.Success("Report exported.");
    }

    private void btnExport_Click(object sender, EventArgs e)
    {
        // Reuse existing CSV export behaviour for the main Export button
        ExportToCsv();
    }

    private void ExportToCsv()
    {
        try
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"BrgyAQMS_Report_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                Title = "Export Report to CSV"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            var sb = new System.Text.StringBuilder();

            var headers = dgvReport.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .Select(c => $"\"{c.HeaderText}\"");
            sb.AppendLine(string.Join(",", headers));

            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (row.IsNewRow) continue;
                var cells = dgvReport.Columns
                    .Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .Select(c => $"\"{Convert.ToString(row.Cells[c.Index].Value)?.Replace("\"", "\"\"") ?? ""}\"");
                sb.AppendLine(string.Join(",", cells));
            }

            File.WriteAllText(dialog.FileName, sb.ToString(), System.Text.Encoding.UTF8);
            ToastNotification.Show("Report exported to CSV successfully.", ToastType.Success);
        }
        catch (Exception ex)
        {
            ToastNotification.Show($"Export failed: {ex.Message}", ToastType.Error);
        }
    }

    private void HandleDataChanged()
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        BeginInvoke(GenerateReport);
    }

    private async void StartFadeIn()
    {
        for (var i = 0; i <= 4; i++)
        {
            if (IsDisposed || !IsHandleCreated) return;
            Opacity = i / 4.0;
            await Task.Delay(10);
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

    private static int GetSelectedInt(ComboBox? comboBox, int fallback = 0)
    {
        if (comboBox?.SelectedValue is int intValue)
        {
            return intValue;
        }

        if (int.TryParse(Convert.ToString(comboBox?.SelectedValue), out var parsed))
        {
            return parsed;
        }

        return fallback;
    }

    /// <summary>
    /// Paint event handler for filter panel bottom border
    /// </summary>
    private void PnlFilter_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(Color.FromArgb(220, 225, 235), 1);
        if (sender is Panel pnl)
        {
            e.Graphics.DrawLine(pen, 0, pnl.Height - 1, pnl.Width, pnl.Height - 1);
        }
    }

    /// <summary>
    /// Paint event handler for filter bar bottom border
    /// </summary>
    private void PnlFilterBar_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(Color.FromArgb(230, 235, 245), 1);
        if (sender is Panel pnl)
        {
            e.Graphics.DrawLine(pen, 0, pnl.Height - 1, pnl.Width, pnl.Height - 1);
        }
    }

    /// <summary>
    /// Resize event handler for summary cards (rounded corners setup)
    /// </summary>
    private void Card_Resize(object? sender, EventArgs e)
    {
        if (sender is Panel card)
        {
            using var regionPath = CreateRoundedRectPath(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 12);
            card.Region?.Dispose();
            card.Region = new Region(regionPath);
            card.Invalidate();
        }
    }

    /// <summary>
    /// Paint event handler for summary cards (rounded border rendering)
    /// </summary>
    private void Card_Paint(object? sender, PaintEventArgs pe)
    {
        if (sender is Panel card)
        {
            pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var drawRect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            using var drawPath = CreateRoundedRectPath(drawRect, 12);
            using var fillBrush = new SolidBrush(UiTheme.White);
            using var borderPen = new Pen(Color.FromArgb(230, 235, 245), 1f);
            pe.Graphics.FillPath(fillBrush, drawPath);
            pe.Graphics.DrawPath(borderPen, drawPath);

            if (card.Tag is Color accentColor)
            {
                using var accentBrush = new SolidBrush(accentColor);
                pe.Graphics.SetClip(drawPath);
                pe.Graphics.FillRectangle(accentBrush, 0, 0, 4, card.Height);
                pe.Graphics.ResetClip();
            }
        }
    }

    /// <summary>
    /// Resize event handler for master card container (rounded corners setup)
    /// </summary>
    private void PnlTableContainer_Resize(object? sender, EventArgs e)
    {
        if (sender is Panel pnl)
        {
            using var path = CreateRoundedRectPath(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 12);
            pnl.Region?.Dispose();
            pnl.Region = new Region(path);
            pnl.Invalidate();
        }
    }

         /// <summary>
         /// Paint event handler for master card container (rounded border rendering)
         /// </summary>
         private void PnlTableContainer_Paint(object? sender, PaintEventArgs pe)
         {
             if (sender is Panel pnl)
             {
                 pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                 var drawRect = new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1);
                 using var drawPath = CreateRoundedRectPath(drawRect, 12);
                 using var fillBrush = new SolidBrush(UiTheme.White);
                 using var borderPen = new Pen(Color.FromArgb(230, 235, 245), 1f);
                 pe.Graphics.FillPath(fillBrush, drawPath);
                 pe.Graphics.DrawPath(borderPen, drawPath);
             }
         }

         /// <summary>
         /// Resize event handler for analytics container (forces redraw during sidebar animation)
         /// </summary>
         private void PnlAnalyticsContainer_Resize(object? sender, EventArgs e)
         {
             if (sender is Panel pnl)
             {
                 // Update region for rounded corners
                 using var path = CreateRoundedRectPath(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 12);
                 pnl.Region?.Dispose();
                 pnl.Region = new Region(path);

                 // ✅ Force immediate redraw when container resizes (during sidebar animation)
                 pnl.Invalidate();  // Queue a redraw with updated dimensions
                 pnl.Update();      // Force immediate paint for smooth animation
             }
         }

         /// <summary>
         /// Paint event handler for analytics container (draws bar chart and pie chart)
         /// ✅ Uses ClientRectangle-based calculations for responsive resizing during sidebar animation
         /// </summary>
         private void PnlAnalyticsContainer_Paint(object? sender, PaintEventArgs e)
         {
             if (sender is not Panel pnl)
                 return;

             e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            bool hasNoData = _barangayChartData.Count == 0 && _serviceChartData.Count == 0 && _monthlyTrend.Count == 0;
            if (hasNoData)
            {
                using var emptyFont = new Font("Segoe UI", 12f, FontStyle.Bold);
                using var emptyBrush = new SolidBrush(Color.FromArgb(180, 190, 210));
                var emptyMsg = "No report data yet. Select filters and load a report.";
                var msgSize = System.Windows.Forms.TextRenderer.MeasureText(emptyMsg, emptyFont);
                e.Graphics.DrawString(emptyMsg, emptyFont, emptyBrush,
                    (pnl.Width - msgSize.Width) / 2,
                    (pnl.Height - msgSize.Height) / 2);
                return;
            }

            // Draw rounded border
             var drawRect = new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1);
             using var drawPath = CreateRoundedRectPath(drawRect, 12);
             using var fillBrush = new SolidBrush(UiTheme.White);
             using var borderPen = new Pen(Color.FromArgb(230, 235, 245), 1f);
             e.Graphics.FillPath(fillBrush, drawPath);
             e.Graphics.DrawPath(borderPen, drawPath);

                // Draw section title
                using var sectionFont = new Font("Segoe UI", 11f, FontStyle.Bold);
                using var sectionBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
                e.Graphics.DrawString("Analytics Overview", sectionFont, sectionBrush, 18, 14);

                int titleOffset = 44;
                int totalW = pnl.Width - 30;
                int chartH = pnl.Height - titleOffset - 20;

                var barChartRect     = new Rectangle(15, titleOffset, (int)(totalW * 0.35), chartH);
                var pieChartRect     = new Rectangle(15 + (int)(totalW * 0.35) + 10, titleOffset, (int)(totalW * 0.22), chartH);
                var lineChartRect    = new Rectangle(15 + (int)(totalW * 0.57) + 10, titleOffset, (int)(totalW * 0.20), chartH);
                var serviceChartRect = new Rectangle(15 + (int)(totalW * 0.77) + 10, titleOffset, (int)(totalW * 0.23), chartH);
            using var dividerPen = new Pen(Color.FromArgb(230, 235, 245), 1f);
            int div1X = 15 + (int)(totalW * 0.35) + 5;
            int div2X = 15 + (int)(totalW * 0.57) + 5;
            int div3X = 15 + (int)(totalW * 0.77) + 5;
            int divTop = titleOffset + 10;
            int divBottom = titleOffset + chartH - 10;
            e.Graphics.DrawLine(dividerPen, div1X, divTop, div1X, divBottom);
            e.Graphics.DrawLine(dividerPen, div2X, divTop, div2X, divBottom);
            e.Graphics.DrawLine(dividerPen, div3X, divTop, div3X, divBottom);

            DrawBarChart(e.Graphics, barChartRect);
            DrawPieChart(e.Graphics, pieChartRect);
            DrawLineChart(e.Graphics, lineChartRect);
            DrawTopServicesChart(e.Graphics, serviceChartRect);
         }

         /// <summary>
         /// Draw bar chart showing transactions by barangay
         /// </summary>
         private void DrawBarChart(Graphics g, Rectangle chartRect)
         {
                using var titleFont  = new Font("Segoe UI", 9f, FontStyle.Bold);
                using var titleBrush = new SolidBrush(UiTheme.PrimaryBlue);
                g.DrawString("Transactions by Barangay", titleFont, titleBrush, 
                    chartRect.X + 10, chartRect.Y + 4);

                        // Clear previous hit areas for fresh drawing
                        _barHitAreas.Clear();

                if (dgvReport.Rows.Count == 0)
             {
                 // Show empty state message
                 using var font = new Font("Segoe UI", 10f, FontStyle.Italic);
                 using var brush = new SolidBrush(UiTheme.MutedText);
                 g.DrawString("No data available", font, brush, 
                     chartRect.X + 20, chartRect.Y + chartRect.Height / 2 - 20);
                 return;
             }

             // Group transactions by barangay
            if (_barangayChartData.Count == 0) return;
            var barangayData = _barangayChartData;

             // ✅ DYNAMIC: Calculate chart dimensions based on chartRect (responsive to sidebar animation)
             int padding = Math.Max(10, (int)(chartRect.Width * 0.05));  // 5% of width
             int bottomMargin = Math.Max(30, (int)(chartRect.Height * 0.15));  // 15% of height
             int topMargin = Math.Max(30, (int)(chartRect.Height * 0.1));  // 10% of height (increased to allow title)
             int availableWidth = chartRect.Width - (padding * 2);
             int availableHeight = chartRect.Height - topMargin - bottomMargin;

             // Limit to 5 barangays for readability
             var topData = barangayData.OrderByDescending(x => x.Value).Take(5).ToList();
             int barCount = topData.Count;
             int barWidth = Math.Max(15, (availableWidth - (barCount + 1) * 10) / barCount);
             barWidth = Math.Min(60, barWidth);  // Cap max width at 60px

             int maxValue = topData.Max(x => x.Value);
             if (maxValue == 0) maxValue = 1;

             // Draw bars with rounded tops
             using var primaryBrush = new SolidBrush(UiTheme.PrimaryBlue);
             using var secondaryBrush = new SolidBrush(Color.FromArgb(100, 200, 255));
             using var labelFont = new Font("Segoe UI", 8f);
             using var labelBrush = new SolidBrush(UiTheme.MutedText);

             for (int i = 0; i < topData.Count; i++)
             {
                 var item = topData[i];
                 int barHeight = (int)((item.Value / (float)maxValue) * availableHeight);
                 // ✅ Calculate positions relative to chartRect (not absolute)
                 int x = chartRect.X + padding + (i * (barWidth + 10)) + 10;
                 int y = chartRect.Y + topMargin + (availableHeight - barHeight);

                 // Draw rounded-top bar
                 var barRect = new Rectangle(x, y, barWidth, barHeight);
                 using var barPath = CreateRoundedRectPath(barRect, Math.Min(barWidth / 2, 4));
                 g.FillPath(primaryBrush, barPath);

                // Record hit area for tooltip
                _barHitAreas.Add((barRect, item.Key, item.Value));

                 // Draw value label on top of bar
                 var valueText = item.Value.ToString();
                 var textSize = TextRenderer.MeasureText(valueText, labelFont);
                 g.DrawString(valueText, labelFont, labelBrush,
                     x + (barWidth - textSize.Width) / 2,
                     y - 20);

                 // Draw barangay name label at bottom
                 var truncatedName = item.Key.Length > 10 ? item.Key.Substring(0, 10) + "..." : item.Key;
                 var nameSize = TextRenderer.MeasureText(truncatedName, labelFont);
                 g.DrawString(truncatedName, labelFont, labelBrush,
                     x + (barWidth - nameSize.Width) / 2,
                     chartRect.Y + chartRect.Height - bottomMargin + 15);
             }

             // Draw axis lines
             using var axisPen = new Pen(Color.FromArgb(220, 225, 235), 1);
             g.DrawLine(axisPen, 
                 chartRect.X + padding, 
                 chartRect.Y + topMargin + availableHeight,
                 chartRect.X + padding + availableWidth,
                 chartRect.Y + topMargin + availableHeight);
         }

         /// <summary>
         /// Draw pie chart showing service distribution with legend
         /// </summary>
         private void DrawPieChart(Graphics g, Rectangle chartRect)
         {
                   using var titleFont  = new Font("Segoe UI", 9f, FontStyle.Bold);
                    using var titleBrush = new SolidBrush(UiTheme.PrimaryBlue);
                    g.DrawString("Transaction Status", titleFont, titleBrush, 
                        chartRect.X + 10, chartRect.Y + 4);

                if (dgvReport.Rows.Count == 0)
             {
                 // Show empty state message
                 using var font = new Font("Segoe UI", 10f, FontStyle.Italic);
                 using var brush = new SolidBrush(UiTheme.MutedText);
                 g.DrawString("No data available", font, brush,
                     chartRect.X + 20, chartRect.Y + chartRect.Height / 2 - 20);
                 return;
             }

             // Use real Paid/Pending/Rejected counts from cached fields
             var serviceData = new Dictionary<string, int>();
             if (_paidCount    > 0) serviceData["Completed"] = _paidCount;
             if (_pendingCount > 0) serviceData["Pending"]   = _pendingCount;
             if (_rejectedCount > 0) serviceData["Rejected"] = _rejectedCount;
             if (serviceData.Count == 0) return;

             // ✅ DYNAMIC: Calculate pie chart area based on chartRect (responsive to sidebar animation)
             int padding = Math.Max(10, (int)(chartRect.Width * 0.05));
             int pieSize = Math.Min(chartRect.Width / 2 - padding - 20, chartRect.Height - 40);
             int pieX = chartRect.X + padding;
             int pieY = chartRect.Y + (chartRect.Height - pieSize) / 2;

             var colorMap = new Dictionary<string, Color>
             {
                 ["Completed"] = Color.FromArgb(34, 197, 94),
                 ["Pending"]   = Color.FromArgb(234, 179, 8),
                 ["Rejected"]  = Color.FromArgb(239, 68, 68)
             };

             int totalValue = serviceData.Sum(x => x.Value);
             float startAngle = 0;

             // Draw donut chart
             using var donutBrush = new SolidBrush(UiTheme.OffWhite);
             int donutHole = pieSize / 2;
             var donutRect = new Rectangle(pieX + (pieSize - donutHole) / 2, 
                 pieY + (pieSize - donutHole) / 2, donutHole, donutHole);
             g.FillEllipse(donutBrush, donutRect);

             var pieRect = new Rectangle(pieX, pieY, pieSize, pieSize);

                 int colorIndex = 0;
                 foreach (var item in serviceData.OrderByDescending(x => x.Value))
             {
                 float sweepAngle = (item.Value / (float)totalValue) * 360;

                     var sliceColor = colorMap.TryGetValue(item.Key, out var c) ? c : UiTheme.PrimaryBlue;
                     using var sliceBrush = new SolidBrush(sliceColor);
                     g.FillPie(sliceBrush, pieRect, startAngle, sweepAngle);

                 startAngle += sweepAngle;
                 colorIndex++;
             }

             // Draw legend on the right side
             int legendX = pieX + pieSize + 5;
             int legendY = pieY + 10;
             int colorBoxSize = 12;
             int colorIndex2 = 0;

             using var legendFont = new Font("Segoe UI", 9f, FontStyle.Bold);
             using var legendBrush = new SolidBrush(UiTheme.MutedText);

             foreach (var item in serviceData.OrderByDescending(x => x.Value).Take(6))
             {
                 // Draw color square
                 var colorBox = new Rectangle(legendX, legendY, colorBoxSize, colorBoxSize);
                 var legendColor = colorMap.TryGetValue(item.Key, out var lc) ? lc : UiTheme.PrimaryBlue;
                 using var colorBrush = new SolidBrush(legendColor);
                 g.FillRectangle(colorBrush, colorBox);

                 // Draw service name and percentage (no truncation)
                 var percentage = (item.Value / (float)totalValue) * 100;
                 var legendText = $"{item.Key} ({percentage:F0}%)";
                 g.DrawString(legendText, legendFont, legendBrush, 
                     legendX + colorBoxSize + 8, legendY);

                 legendY += 25;
                 colorIndex2++;
             }
        }

         private void DrawLineChart(Graphics g, Rectangle chartRect)
         {
            using var titleFont  = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var titleBrush = new SolidBrush(UiTheme.PrimaryBlue);
            g.DrawString("Monthly Trend", titleFont, titleBrush, chartRect.X + 10, chartRect.Y + 4);

            if (_monthlyTrend.Count == 0)
            {
                using var emptyFont  = new Font("Segoe UI", 9f, FontStyle.Italic);
                using var emptyBrush = new SolidBrush(UiTheme.MutedText);
                g.DrawString("No data available", emptyFont, emptyBrush,
                    chartRect.X + 20, chartRect.Y + chartRect.Height / 2 - 10);
                return;
            }

            int padding      = 20;
            int topMargin    = 30;
            int bottomMargin = 35;
            int leftMargin   = 30;
            int availW = chartRect.Width  - padding - leftMargin;
            int availH = chartRect.Height - topMargin - bottomMargin;

            int maxCount = _monthlyTrend.Max(m => m.Count);
            if (maxCount == 0) maxCount = 1;

            float stepX = _monthlyTrend.Count > 1
                ? (float)availW / (_monthlyTrend.Count - 1)
                : availW;

            // Draw grid lines
            using var gridPen = new Pen(Color.FromArgb(220, 225, 235), 1f) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
            for (int i = 0; i <= 4; i++)
            {
                int y = chartRect.Y + topMargin + (int)(availH * i / 4.0);
                g.DrawLine(gridPen, chartRect.X + leftMargin, y, chartRect.X + leftMargin + availW, y);
            }

            // Draw axis
            using var axisPen = new Pen(Color.FromArgb(200, 210, 220), 1f);
            g.DrawLine(axisPen,
                chartRect.X + leftMargin, chartRect.Y + topMargin,
                chartRect.X + leftMargin, chartRect.Y + topMargin + availH);
            g.DrawLine(axisPen,
                chartRect.X + leftMargin, chartRect.Y + topMargin + availH,
                chartRect.X + leftMargin + availW, chartRect.Y + topMargin + availH);

            // Compute all points
            var points = new List<PointF>();
            for (int i = 0; i < _monthlyTrend.Count; i++)
            {
                float x = chartRect.X + leftMargin + (i * stepX);
                float y = chartRect.Y + topMargin + availH - (_monthlyTrend[i].Count / (float)maxCount * availH);
                points.Add(new PointF(x, y));
            }

            // Draw filled area under line (or single point fallback)
            if (points.Count > 1)
            {
                var areaPoints = new List<PointF>(points)
                {
                    new PointF(points[^1].X, chartRect.Y + topMargin + availH),
                    new PointF(points[0].X,  chartRect.Y + topMargin + availH)
                };
                using var areaBrush = new SolidBrush(Color.FromArgb(30, UiTheme.PrimaryBlue));
                g.FillPolygon(areaBrush, areaPoints.ToArray());

                // Draw the line
                using var linePen = new Pen(UiTheme.PrimaryBlue, 2f) { LineJoin = System.Drawing.Drawing2D.LineJoin.Round };
                g.DrawLines(linePen, points.ToArray());
            }
            else if (points.Count == 1)
            {
                // Draw a visible single point with a label
                using var singleBrush = new SolidBrush(UiTheme.PrimaryBlue);
                g.FillEllipse(singleBrush, points[0].X - 6, points[0].Y - 6, 12, 12);
            }

            // Draw dots and labels
            using var dotBrush   = new SolidBrush(UiTheme.PrimaryBlue);
            using var labelFont  = new Font("Segoe UI", 7f);
            using var labelBrush = new SolidBrush(UiTheme.MutedText);

            for (int i = 0; i < points.Count; i++)
            {
                var pt = points[i];
                g.FillEllipse(dotBrush, pt.X - 4, pt.Y - 4, 8, 8);

                // Value label above dot
                var valText = _monthlyTrend[i].Count.ToString();
                g.DrawString(valText, labelFont, labelBrush, pt.X - 6, pt.Y - 18);

                // Month label below axis
                var monthLabel = _monthlyTrend[i].Label;
                g.DrawString(monthLabel, labelFont, labelBrush,
                    pt.X - 10, chartRect.Y + topMargin + availH + 5);
            }
        }

        private void DrawTopServicesChart(Graphics g, Rectangle chartRect)
        {
            using var titleFont = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var titleBrush = new SolidBrush(UiTheme.PrimaryBlue);
            g.DrawString("Top Services", titleFont, titleBrush, chartRect.X + 10, chartRect.Y + 4);

            if (_serviceChartData.Count == 0)
            {
                using var emptyFont = new Font("Segoe UI", 9f, FontStyle.Italic);
                using var emptyBrush = new SolidBrush(UiTheme.MutedText);
                g.DrawString("No data available", emptyFont, emptyBrush,
                    chartRect.X + 20, chartRect.Y + chartRect.Height / 2 - 10);
                return;
            }

            var topServices = _serviceChartData.OrderByDescending(x => x.Value).Take(5).ToList();
            int maxVal = topServices.Max(x => x.Value);
            if (maxVal == 0) maxVal = 1;

            int barHeight = 22;
            int spacing = 10;
            int labelWidth = 120;
            int startY = chartRect.Y + 28;
            int availWidth = chartRect.Width - labelWidth - 50;

            var colors = new[]
            {
                Color.FromArgb(52, 152, 219),
                Color.FromArgb(45, 212, 191),
                Color.FromArgb(234, 179, 8),
                Color.FromArgb(239, 68, 68),
                Color.FromArgb(168, 85, 247)
            };

            using var labelFont = new Font("Segoe UI", 8.5f);
            using var labelBrush = new SolidBrush(UiTheme.MutedText);
            using var valueBrush = new SolidBrush(UiTheme.PrimaryBlue);

            for (int i = 0; i < topServices.Count; i++)
            {
                var item = topServices[i];
                int y = startY + i * (barHeight + spacing);
                int barWidth = (int)((item.Value / (float)maxVal) * availWidth);
                barWidth = Math.Max(barWidth, 4);

                var truncated = item.Key.Length > 18 ? item.Key.Substring(0, 18) + "…" : item.Key;
                g.DrawString(truncated, labelFont, labelBrush, chartRect.X + 8, y + 4);

                var barRect = new Rectangle(chartRect.X + labelWidth, y, barWidth, barHeight);
                using var barBrush = new SolidBrush(colors[i % colors.Length]);
                using var barPath = CreateRoundedRectPath(barRect, 4);
                g.FillPath(barBrush, barPath);

                g.DrawString(item.Value.ToString(), labelFont, valueBrush,
                    chartRect.X + labelWidth + barWidth + 5, y + 4);
            }
        }

        private void PnlAnalytics_MouseMove(object? sender, MouseEventArgs e)
        {
            foreach (var (bounds, label, value) in _barHitAreas)
            {
                if (bounds.Contains(e.Location))
                {
                    _chartTooltip.SetToolTip(pnlAnalyticsContainer, $"{label}: {value} transactions");
                    return;
                }
            }

            _chartTooltip.SetToolTip(pnlAnalyticsContainer, string.Empty);
        }
    }
