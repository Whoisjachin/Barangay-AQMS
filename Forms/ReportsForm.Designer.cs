namespace BrgyAQMS.Forms;

partial class ReportsForm
{
    private System.ComponentModel.IContainer components = null;
    private PictureBox picAnalytics = null!;
    private PictureBox picEmptyState = null!;
    private DateTimePicker dtpFrom = null!;
    private DateTimePicker dtpTo = null!;
    private ComboBox cmbServiceFilter = null!;
    private AntdUI.Button btnGenerate = null!;
    private Label lblTotalTransactions = null!;
    private Label lblTotalResidents = null!;
    private Label lblTotalRevenue = null!;
    private Label lblCompletionRate = null!;
    private Label lblMostUsed = null!;
    private DataGridView dgvReport = null!;
    private AntdUI.Button btnExportCsv = null!;
    private AntdUI.Button btnExport = null!;
    private Label lblContext = null!;
    private Label lblLoading = null!;
    private Label lblRecordCount = null!;
    private Panel card1 = null!;
    private Panel card2 = null!;
    private Panel card3 = null!;
    private Panel card4 = null!;
    private Panel card5 = null!;
    private Panel pnlAnalyticsContainer = null!;
    private Panel pnlScrollHost = null!;
    private Panel pnlFooter = null!;
    private Panel pnlFilterBar = null!;
    private Panel pnlTableContainer = null!;
    private Panel pnlReportHost = null!;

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
           var pnlFilter = new Panel();
           var lblFrom = new Label();
           var lblTo = new Label();
           var lblService = new Label();
           var pnlSummary = new Panel();
           var summaryGrid = new TableLayoutPanel();
           pnlAnalyticsContainer = new Panel();
           pnlReportHost = new Panel();
           pnlScrollHost = new Panel();
           pnlFilterBar = new Panel();
           pnlFooter = new Panel();
           pnlTableContainer = new Panel();
           picAnalytics = new PictureBox();
           picEmptyState = new PictureBox();
           lblContext = new Label();
           dtpFrom = new DateTimePicker();
           dtpTo = new DateTimePicker();
           cmbServiceFilter = new ComboBox();
           btnGenerate = new AntdUI.Button();
           lblTotalTransactions = new Label();
           lblTotalResidents = new Label();
           lblMostUsed = new Label();
           lblLoading = new Label();
           lblRecordCount = new Label();
           dgvReport = new DataGridView();
           btnExportCsv = new AntdUI.Button();
           pnlFilter.SuspendLayout();
           pnlFilterBar.SuspendLayout();
           pnlSummary.SuspendLayout();
           pnlFooter.SuspendLayout();
           ((System.ComponentModel.ISupportInitialize)picAnalytics).BeginInit();
           ((System.ComponentModel.ISupportInitialize)picEmptyState).BeginInit();
           ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
           SuspendLayout();

           // Top Filter Section with Context (Title and Icon)
           pnlFilter.BackColor = Color.White;
           pnlFilter.Controls.Add(lblContext);
           pnlFilter.BackColor = Color.White;
           pnlFilter.Dock = DockStyle.None;
           pnlFilter.Location = new Point(0, 0);
           pnlFilter.Height = 60;
           pnlFilter.Padding = new Padding(20, 10, 20, 10);
           pnlFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
           pnlFilter.Paint += PnlFilter_Paint;
           lblContext.AutoSize = false;
           lblContext.BackColor = Color.Transparent;
           lblContext.ForeColor = UiTheme.PrimaryBlue;
           lblContext.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
           lblContext.Height = 45;
           lblContext.Location = new Point(20, 10);
           lblContext.TextAlign = ContentAlignment.MiddleLeft;
           lblContext.Padding = new Padding(0);
           lblContext.Dock = DockStyle.None;
           lblContext.AutoEllipsis = true;
           lblContext.TabStop = false;
           lblContext.Width = 400;
           picAnalytics.Name = "picAnalytics";
           picAnalytics.Size = new Size(80, 72);
           picAnalytics.Location = new Point(650, 5);
           picAnalytics.SizeMode = PictureBoxSizeMode.Zoom;
           picAnalytics.BackColor = Color.Transparent;
           // Will be placed inside the analytics container so it appears in the analytics area
           picAnalytics.Anchor = AnchorStyles.Top | AnchorStyles.Right;

           // Filter Bar - Organized and modern
           pnlFilterBar.BackColor = Color.White;
           pnlFilterBar.Dock = DockStyle.None;
           pnlFilterBar.Location = new Point(0, 60);
           pnlFilterBar.Height = 90;
           pnlFilterBar.Padding = new Padding(20, 15, 20, 15);
           pnlFilterBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

           // FROM DATE INPUT
           var pnlFromInput = new Panel
           {
               Dock = DockStyle.Left,
               Width = 150,
               BackColor = Color.Transparent,
               Padding = new Padding(0, 0, 15, 0),
               Margin = new Padding(0)
           };
           lblFrom = new Label
           {
               Text = "From:",
               Dock = DockStyle.Top,
               Height = 20,
               Font = new Font("Segoe UI", 8.5f),
               ForeColor = UiTheme.MutedText,
               TextAlign = ContentAlignment.MiddleLeft,
               Margin = new Padding(0, 0, 0, 5),
               BackColor = Color.Transparent
           };
           pnlFromInput.Controls.Add(lblFrom);
           dtpFrom = new DateTimePicker
           {
               Dock = DockStyle.Top,
               Height = 32,
               Format = DateTimePickerFormat.Short,
               BackColor = Color.White
           };
           pnlFromInput.Controls.Add(dtpFrom);
           pnlFilterBar.Controls.Add(pnlFromInput);

           // TO DATE INPUT
           var pnlToInput = new Panel
           {
               Dock = DockStyle.Left,
               Width = 150,
               BackColor = Color.Transparent,
               Padding = new Padding(0, 0, 15, 0),
               Margin = new Padding(0)
           };
           lblTo = new Label
           {
               Text = "To:",
               Dock = DockStyle.Top,
               Height = 20,
               Font = new Font("Segoe UI", 8.5f),
               ForeColor = UiTheme.MutedText,
               TextAlign = ContentAlignment.MiddleLeft,
               Margin = new Padding(0, 0, 0, 5),
               BackColor = Color.Transparent
           };
           pnlToInput.Controls.Add(lblTo);
           dtpTo = new DateTimePicker
           {
               Dock = DockStyle.Top,
               Height = 32,
               Format = DateTimePickerFormat.Short,
               BackColor = Color.White
           };
           pnlToInput.Controls.Add(dtpTo);
           pnlFilterBar.Controls.Add(pnlToInput);

           // SERVICE FILTER INPUT
           var pnlServiceInput = new Panel
           {
               Dock = DockStyle.Left,
               Width = 220,
               BackColor = Color.Transparent,
               Padding = new Padding(0, 0, 15, 0),
               Margin = new Padding(0)
           };
           lblService = new Label
           {
               Text = "Service:",
               Dock = DockStyle.Top,
               Height = 20,
               Font = new Font("Segoe UI", 8.5f),
               ForeColor = UiTheme.MutedText,
               TextAlign = ContentAlignment.MiddleLeft,
               Margin = new Padding(0, 0, 0, 5),
               BackColor = Color.Transparent
           };
           pnlServiceInput.Controls.Add(lblService);
           cmbServiceFilter = new ComboBox
           {
               Dock = DockStyle.Top,
               Height = 32,
               DropDownStyle = ComboBoxStyle.DropDownList,
               BackColor = Color.White,
               FlatStyle = FlatStyle.Flat,
               Font = new Font("Segoe UI", 10f)
           };
           pnlServiceInput.Controls.Add(cmbServiceFilter);
           pnlFilterBar.Controls.Add(pnlServiceInput);

           // GENERATE/SEARCH BUTTON
           btnGenerate = new AntdUI.Button
           {
               Dock = DockStyle.Left,
               Text = "Search",
               Width = 110,
               Height = 32,
               BackColor = ColorTranslator.FromHtml("#1B2559"),
               ForeColor = Color.White,
               Font = new Font("Segoe UI", 9f, FontStyle.Bold),
               Cursor = Cursors.Hand,
               Margin = new Padding(10, 0, 0, 0),
               Anchor = AnchorStyles.Top | AnchorStyles.Left
           };

           // Configure AntdUI Button properties
           var btnGenType = btnGenerate.GetType().GetProperty("Type");
           if (btnGenType?.PropertyType.IsEnum == true)
           {
               var primary = Enum.GetNames(btnGenType.PropertyType)
                   .FirstOrDefault(n => n.Equals("Primary", StringComparison.OrdinalIgnoreCase));
               if (primary is not null)
                   btnGenType.SetValue(btnGenerate, Enum.Parse(btnGenType.PropertyType, primary));
           }

           var btnGenGhost = btnGenerate.GetType().GetProperty("Ghost");
           if (btnGenGhost?.CanWrite == true && btnGenGhost.PropertyType == typeof(bool))
               btnGenGhost.SetValue(btnGenerate, false);

           btnGenerate.Click += btnGenerate_Click;
           pnlFilterBar.Controls.Add(btnGenerate);

           pnlSummary.BackColor = UiTheme.OffWhite;
           pnlSummary.Dock = DockStyle.None;
           pnlSummary.Location = new Point(0, 150);
           pnlSummary.Height = 145;
           pnlSummary.Margin = new Padding(0, 15, 0, 10);
           pnlSummary.Padding = new Padding(0, 12, 0, 0);

           summaryGrid.ColumnCount = 5;
           summaryGrid.RowCount = 1;
           summaryGrid.Dock = DockStyle.Fill;
           summaryGrid.BackColor = Color.Transparent;
           summaryGrid.Padding = new Padding(15, 0, 15, 0);
           summaryGrid.Margin = new Padding(0);
           summaryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
           summaryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
           summaryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
           summaryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
           summaryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));

        // Instantiate additional summary labels
        lblTotalRevenue = new Label();
        lblCompletionRate = new Label();

        card1 = MakeSummaryCard("Total Transactions", lblTotalTransactions, UiTheme.PrimaryBlue);
        card2 = MakeSummaryCard("Total Residents", lblTotalResidents, Color.FromArgb(34, 197, 94));
        card3 = MakeSummaryCard("Most Used Service", lblMostUsed, UiTheme.ActionOrange);
        card4 = MakeSummaryCard("Total Revenue", lblTotalRevenue, Color.FromArgb(34, 197, 94));
        card5 = MakeSummaryCard("Completion Rate", lblCompletionRate, Color.FromArgb(52, 152, 219));

        // Update lblMostUsed properties for better text handling
        lblMostUsed.AutoSize = false;
        lblMostUsed.Size = new Size(185, 55);
        lblMostUsed.MaximumSize = new Size(190, 60);
        lblMostUsed.TextAlign = ContentAlignment.TopLeft;

        summaryGrid.Controls.Add(card1, 0, 0);
        summaryGrid.Controls.Add(card2, 1, 0);
        summaryGrid.Controls.Add(card3, 2, 0);
        summaryGrid.Controls.Add(card4, 3, 0);
        summaryGrid.Controls.Add(card5, 4, 0);
        pnlSummary.Controls.Add(summaryGrid);

        // Modern Analytics Container
        pnlAnalyticsContainer.BackColor = UiTheme.White;
        pnlAnalyticsContainer.Dock = DockStyle.None;
        pnlAnalyticsContainer.Location = new Point(0, 295);
        pnlAnalyticsContainer.Height = 200; // increased to give charts room
        pnlAnalyticsContainer.Padding = new Padding(24);
        pnlAnalyticsContainer.Margin = new Padding(20, 8, 20, 10);
        pnlAnalyticsContainer.Name = "pnlAnalyticsContainer";
        pnlAnalyticsContainer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        pnlAnalyticsContainer.Paint += PnlAnalyticsContainer_Paint;
        pnlAnalyticsContainer.Resize += PnlAnalyticsContainer_Resize;

        // Place analytics image inside the analytics container (not in the top filter)
        pnlAnalyticsContainer.Controls.Add(picAnalytics);

        lblLoading.AutoSize = true;
        lblLoading.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
        lblLoading.ForeColor = Color.Gray;
        lblLoading.Location = new Point(412, 320);
        lblLoading.Name = "lblLoading";
        lblLoading.Size = new Size(67, 19);
        lblLoading.TabIndex = 21;
        lblLoading.Text = "Loading...";
        lblLoading.Visible = false;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvReport.BackgroundColor = UiTheme.White;
        dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvReport.Margin = new Padding(0);
        dgvReport.BorderStyle = BorderStyle.None;
        dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvReport.GridColor = Color.FromArgb(230, 235, 245);
        dgvReport.Columns.Add("Resident", "Resident");
        dgvReport.Columns.Add("Service", "Service");
        dgvReport.Columns.Add("Date", "Date");
        dgvReport.Columns.Add("Status", "Status");
        dgvReport.Columns.Add("Barangay", "Barangay");

        // Note: pnlScrollHost will provide scrolling for stacked content
        pnlScrollHost.BackColor = UiTheme.OffWhite;
        pnlScrollHost.Dock = DockStyle.Fill;
        pnlScrollHost.AutoScroll = true;
        pnlScrollHost.Padding = new Padding(0);
        pnlScrollHost.Margin = new Padding(0);
        pnlScrollHost.Name = "pnlScrollHost";
        pnlScrollHost.Resize += (s, e) =>
        {
            int w = pnlScrollHost.ClientSize.Width;
            foreach (Control c in pnlScrollHost.Controls)
                c.Width = w;

            // Keep pnlTableContainer anchored below analytics section
            if (pnlTableContainer != null && pnlAnalyticsContainer != null)
                pnlTableContainer.Top = pnlAnalyticsContainer.Bottom + 10;
        };

        // Create a white card container for the table (Master Card)
        pnlTableContainer = new Panel
        {
            BackColor = UiTheme.White,
            Dock = DockStyle.None,
            Padding = new Padding(24),
            Margin = new Padding(0),
            AutoScroll = false
        };
        pnlTableContainer.Location = new Point(0, 495);
        pnlTableContainer.Height = 300; // initial height; recalculated by report generator
        pnlTableContainer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        dgvReport.Dock = DockStyle.Fill;  // DataGridView fills entire panel
        dgvReport.Margin = new Padding(0);
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;  // Columns adapt to width
        dgvReport.ScrollBars = ScrollBars.Both;  // Enable both scrollbars
        pnlTableContainer.Controls.Add(dgvReport);

        // Add picEmptyState as child of pnlTableContainer for proper centering
        picEmptyState.Name = "picEmptyState";
        picEmptyState.Size = new Size(180, 180);
        picEmptyState.SizeMode = PictureBoxSizeMode.Zoom;
        picEmptyState.BackColor = Color.Transparent;
        picEmptyState.Visible = false;
        picEmptyState.Anchor = AnchorStyles.None;  // Center the image
        pnlTableContainer.Controls.Add(picEmptyState);
        picEmptyState.BringToFront();

        // Add child panels into the scroll host in stacked order
        pnlScrollHost.Controls.Add(pnlFilter);
        pnlScrollHost.Controls.Add(pnlFilterBar);
        pnlScrollHost.Controls.Add(pnlSummary);
        pnlScrollHost.Controls.Add(pnlAnalyticsContainer);
        pnlScrollHost.Controls.Add(pnlTableContainer);

        // Style the Master Card with rounded corners and subtle border
        pnlTableContainer.Resize -= PnlTableContainer_Resize;
        pnlTableContainer.Resize += PnlTableContainer_Resize;

        pnlTableContainer.Paint -= PnlTableContainer_Paint;
        pnlTableContainer.Paint += PnlTableContainer_Paint;

        // Footer Panel with Record Count and Export Buttons
        pnlFooter.BackColor = UiTheme.OffWhite;
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 48; // fixed footer height for layout
        pnlFooter.Padding = new Padding(20, 8, 20, 8);
        pnlFooter.AutoScroll = false;  // Footer shouldn't scroll

        // Record Count Label (left side)
        lblRecordCount.AutoSize = true;
        lblRecordCount.BackColor = Color.Transparent;
        lblRecordCount.ForeColor = UiTheme.MutedText;
        lblRecordCount.Font = new Font("Segoe UI", 9f);
        lblRecordCount.Text = "Showing 0 records";
        lblRecordCount.Dock = DockStyle.None;
        lblRecordCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblRecordCount.TextAlign = ContentAlignment.MiddleLeft;
        lblRecordCount.Padding = new Padding(5, 0, 20, 0);

        // Export CSV Button - AntdUI Style (left export)
        btnExportCsv = new AntdUI.Button();
        btnExportCsv.Dock = DockStyle.None;
        btnExportCsv.Text = "Export CSV";
        btnExportCsv.Height = 36;
        btnExportCsv.Width = 120;
        btnExportCsv.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnExportCsv.Cursor = Cursors.Hand;
        btnExportCsv.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnExportCsv.ForeColor = Color.White;
        btnExportCsv.BackColor = ColorTranslator.FromHtml("#003580");
        btnExportCsv.Visible = true;
        btnExportCsv.Click += btnExportCsv_Click;

        // Export Button - AntdUI Style (right export)
        btnExport = new AntdUI.Button();
        btnExport.Dock = DockStyle.None;
        btnExport.Text = "Export";
        btnExport.Height = 36;
        btnExport.Width = 120;
        btnExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnExport.Cursor = Cursors.Hand;
        btnExport.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnExport.ForeColor = Color.White;
        btnExport.BackColor = UiTheme.PrimaryBlue;
        btnExport.Visible = true;
        btnExport.Click += btnExport_Click;

        // Add controls to footer (record count left, buttons will be positioned on resize)
        pnlFooter.Controls.Add(lblRecordCount);
        pnlFooter.Controls.Add(btnExport);
        pnlFooter.Controls.Add(btnExportCsv);

        // Footer resize handler to lay out right-anchored buttons and left record label
        pnlFooter.Resize += (s, e) =>
        {
            try
            {
                // Position rightmost button (btnExport) 20px from right inside padding
                int rightPadding = pnlFooter.Padding.Right;
                int spacing = 8;
                int xExport = pnlFooter.Width - rightPadding - btnExport.Width;
                int y = pnlFooter.Padding.Top + (pnlFooter.Height - pnlFooter.Padding.Top - pnlFooter.Padding.Bottom - btnExport.Height) / 2;
                btnExport.Location = new Point(Math.Max(xExport, 0), Math.Max(y, 0));

                // Position Export CSV to the left of Export with spacing
                int xCsv = btnExport.Location.X - spacing - btnExportCsv.Width;
                btnExportCsv.Location = new Point(Math.Max(xCsv, 0), Math.Max(y, 0));

                // Position record count at left padding
                lblRecordCount.Location = new Point(pnlFooter.Padding.Left, Math.Max(y, 0));
            }
            catch { }
        };

        // Configure AntdUI Button properties for Export button
        var btnExportType = btnExportCsv.GetType().GetProperty("Type");
        if (btnExportType?.PropertyType.IsEnum == true)
        {
            var defaultType = Enum.GetNames(btnExportType.PropertyType)
                .FirstOrDefault(n => n.Equals("Default", StringComparison.OrdinalIgnoreCase));
            if (defaultType is not null)
                btnExportType.SetValue(btnExportCsv, Enum.Parse(btnExportType.PropertyType, defaultType));
        }

           var btnExportGhost = btnExportCsv.GetType().GetProperty("Ghost");
        if (btnExportGhost?.CanWrite == true && btnExportGhost.PropertyType == typeof(bool))
            btnExportGhost.SetValue(btnExportCsv, false);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = UiTheme.OffWhite;
             Controls.Add(pnlFooter);
             Controls.Add(pnlScrollHost);
             Controls.Add(lblLoading);
             lblLoading.BringToFront();
             Name = "ReportsForm";
                  Padding = new Padding(30, 0, 30, 20);
                  Size = new Size(890, 540);
                 pnlFilter.ResumeLayout(false);
                 pnlFilter.PerformLayout();
                 pnlFilterBar.ResumeLayout(false);
                 pnlSummary.ResumeLayout(false);
                 pnlFooter.ResumeLayout(false);
                 ((System.ComponentModel.ISupportInitialize)picAnalytics).EndInit();
                 ((System.ComponentModel.ISupportInitialize)picEmptyState).EndInit();
                 ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
                 ResumeLayout(false);
             }
        }
