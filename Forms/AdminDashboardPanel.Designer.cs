namespace BrgyAQMS.Forms;

partial class AdminDashboardPanel
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel tlpDashboard = null!;
    private TableLayoutPanel tlpStatCards = null!;
    private Panel pnlRecentActivity = null!;
    private DataGridView dgvRecentActivity = null!;
    private PictureBox picEmptyState = null!;

    private Panel pnlResidents = null!;
    private PictureBox picResidents = null!;
    private Label lblResidentsTitle = null!;
    private Label lblResidentsValue = null!;

    private Panel pnlAppointments = null!;
    private PictureBox picAppointments = null!;
    private Label lblAppointmentsTitle = null!;
    private Label lblAppointmentsValue = null!;

    private Panel pnlServers = null!;
    private PictureBox picServers = null!;
    private Label lblServersTitle = null!;
    private Label lblServersValue = null!;

    private Panel pnlHistory = null!;
    private PictureBox picHistory = null!;
    private Label lblHistoryTitle = null!;
    private Label lblHistoryValue = null!;

    private Panel pnlWallet = null!;
    private PictureBox picWallet = null!;
    private Label lblWalletTitle = null!;
    private Label lblWalletValue = null!;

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
        tlpDashboard = new TableLayoutPanel();
        tlpStatCards = new TableLayoutPanel();
        pnlRecentActivity = new Panel();
        dgvRecentActivity = new DataGridView();
        picEmptyState = new PictureBox();

        pnlResidents = new Panel();
        picResidents = new PictureBox();
        lblResidentsTitle = new Label();
        lblResidentsValue = new Label();

        pnlAppointments = new Panel();
        picAppointments = new PictureBox();
        lblAppointmentsTitle = new Label();
        lblAppointmentsValue = new Label();

        pnlServers = new Panel();
        picServers = new PictureBox();
        lblServersTitle = new Label();
        lblServersValue = new Label();

        pnlHistory = new Panel();
        picHistory = new PictureBox();
        lblHistoryTitle = new Label();
        lblHistoryValue = new Label();

        pnlWallet = new Panel();
        picWallet = new PictureBox();
        lblWalletTitle = new Label();
        lblWalletValue = new Label();

        SuspendLayout();

        tlpDashboard.BackColor = UiTheme.OffWhite;
        tlpDashboard.ColumnCount = 1;
        tlpDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpDashboard.Dock = DockStyle.Fill;
        tlpDashboard.RowCount = 2;
        tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 280F));
        tlpDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpDashboard.Name = "tlpDashboard";
        tlpDashboard.TabIndex = 0;

        tlpStatCards.BackColor = UiTheme.OffWhite;
        tlpStatCards.ColumnCount = 3;
        tlpStatCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        tlpStatCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        tlpStatCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334F));
        tlpStatCards.Dock = DockStyle.Fill;
        tlpStatCards.Location = new Point(0, 0);
        tlpStatCards.Margin = new Padding(0);
        tlpStatCards.Name = "tlpStatCards";
        tlpStatCards.Padding = new Padding(20);
        tlpStatCards.RowCount = 2;
        tlpStatCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpStatCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpStatCards.TabIndex = 0;

        ConfigureStatCard(pnlResidents, picResidents, lblResidentsTitle, lblResidentsValue, "Total Residents", BrgyAQMS.Properties.Resources.users_teal);
        ConfigureStatCard(pnlAppointments, picAppointments, lblAppointmentsTitle, lblAppointmentsValue, "Pending Appointments", BrgyAQMS.Properties.Resources.calendar_plus_gold);
        ConfigureStatCard(pnlServers, picServers, lblServersTitle, lblServersValue, "Active Queues", BrgyAQMS.Properties.Resources.server_bluegray);
        ConfigureStatCard(pnlHistory, picHistory, lblHistoryTitle, lblHistoryValue, "Total Transactions", BrgyAQMS.Properties.Resources.history_purple);
        ConfigureStatCard(pnlWallet, picWallet, lblWalletTitle, lblWalletValue, "Released Today", BrgyAQMS.Properties.Resources.wallet_green);

        tlpStatCards.Controls.Add(pnlResidents, 0, 0);
        tlpStatCards.Controls.Add(pnlAppointments, 1, 0);
        tlpStatCards.Controls.Add(pnlServers, 2, 0);
        tlpStatCards.Controls.Add(pnlHistory, 0, 1);
        tlpStatCards.Controls.Add(pnlWallet, 1, 1);

        pnlRecentActivity.BackColor = UiTheme.OffWhite;
        pnlRecentActivity.Dock = DockStyle.Fill;
        pnlRecentActivity.Padding = new Padding(16, 12, 16, 16);
        pnlRecentActivity.Name = "pnlRecentActivity";

        dgvRecentActivity.AllowUserToAddRows = false;
        dgvRecentActivity.AllowUserToDeleteRows = false;
        dgvRecentActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRecentActivity.Dock = DockStyle.Fill;
        dgvRecentActivity.Name = "dgvRecentActivity";
        dgvRecentActivity.TabIndex = 0;
        dgvRecentActivity.Columns.Add("Time", "Time");
        dgvRecentActivity.Columns.Add("Action", "Action");
        dgvRecentActivity.Columns.Add("PerformedBy", "Performed By");

        picEmptyState.Dock = DockStyle.Fill;
        picEmptyState.BackColor = Color.Transparent;
        picEmptyState.SizeMode = PictureBoxSizeMode.CenterImage;
        picEmptyState.Name = "picEmptyState";
        picEmptyState.TabStop = false;
        picEmptyState.Visible = false;

        pnlRecentActivity.Controls.Add(dgvRecentActivity);
        pnlRecentActivity.Controls.Add(picEmptyState);
        dgvRecentActivity.BringToFront();

        tlpDashboard.Controls.Add(tlpStatCards, 0, 0);
        tlpDashboard.Controls.Add(pnlRecentActivity, 0, 1);

        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = UiTheme.OffWhite;
        Controls.Add(tlpDashboard);
        Name = "AdminDashboardPanel";
        Size = new Size(1000, 700);
        Load += AdminDashboardPanel_Load;

        ResumeLayout(false);
    }

    private static void ConfigureStatCard(Panel card, PictureBox icon, Label title, Label value, string titleText, Image? image)
    {
        card.BackColor = Color.White;
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(10);
        card.Paint += StatCard_Paint;

        var iconHighlight = new Panel
        {
            BackColor = Color.FromArgb(242, 246, 253),
            Size = new Size(56, 56)
        };
        iconHighlight.Resize += (_, _) =>
        {
            using var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, iconHighlight.Width, iconHighlight.Height);
            iconHighlight.Region?.Dispose();
            iconHighlight.Region = new Region(path);
        };

        icon.Image = image;
        icon.Dock = DockStyle.Fill;
        icon.Padding = new Padding(12);
        icon.SizeMode = PictureBoxSizeMode.Zoom;
        iconHighlight.Controls.Add(icon);

        card.Resize += (_, _) =>
        {
            iconHighlight.Location = new Point(20, (card.Height - iconHighlight.Height) / 2);
        };
        iconHighlight.Location = new Point(20, 27);

        title.Text = titleText;
        title.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        title.ForeColor = UiTheme.PrimaryBlue;
        title.Location = new Point(92, 24);
        title.Size = new Size(210, 22);
        title.AutoSize = false;

        value.Text = "0";
        value.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        value.ForeColor = Color.FromArgb(52, 58, 64);
        value.Location = new Point(92, 52);
        value.Size = new Size(210, 36);
        value.AutoSize = false;

        card.Controls.Add(iconHighlight);
        card.Controls.Add(title);
        card.Controls.Add(value);
    }

    private static void StatCard_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel || panel.Width <= 1 || panel.Height <= 1)
        {
            return;
        }

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        var shadowRect = new Rectangle(1, 3, panel.Width - 3, panel.Height - 4);
        using (var shadowPath = CreateRoundedRectangle(shadowRect, 15))
        using (var shadowBrush = new SolidBrush(Color.FromArgb(22, 15, 23, 42)))
        {
            e.Graphics.FillPath(shadowBrush, shadowPath);
        }

        var cardRect = new Rectangle(0, 0, panel.Width - 2, panel.Height - 2);
        using var cardPath = CreateRoundedRectangle(cardRect, 15);
        using var cardBrush = new SolidBrush(Color.White);
        using var borderPen = new Pen(UiTheme.LightGray, 1);

        e.Graphics.FillPath(cardBrush, cardPath);
        e.Graphics.DrawPath(borderPen, cardPath);
    }

    private static System.Drawing.Drawing2D.GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        if (rect.Width <= 0 || rect.Height <= 0)
        {
            return path;
        }

        radius = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2);
        var diameter = radius * 2;

        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }
}
