using BrgyAQMS.Data;
using BrgyAQMS.Enums;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;
using BrgyAQMS.Services;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace BrgyAQMS.Forms;

public class ResidentPortalForm : Form
{
    private readonly ResidentUser _residentUser;

    private readonly Panel sidebar = new();
    private readonly Panel pnlContent = new();
    private readonly Panel pnlBook = new();
    private readonly Panel pnlMyAppts = new();
    private readonly Panel pnlQueue = new();

    private readonly Button btnNavBook = new();
    private readonly Button btnNavMyAppts = new();
    private readonly Button btnNavQueue = new();
    private readonly Button btnLogout = new();

    private readonly Label lblBookHeader = new();
    private readonly ComboBox cmbService = new();
    private readonly DateTimePicker dtpDate = new();
    private readonly TextBox txtNotes = new();
    private readonly Label lblBookError = new();
    private readonly Button btnBook = new();
    private TimeSpan _selectedSlot = TimeSpan.FromHours(8);
    private Panel _slotPanel = new();
    private Button[] _slotButtons = Array.Empty<Button>();

    private readonly Label lblMyApptsHeader = new();
    private readonly Button btnRefreshMyAppts = new();
    private readonly Button btnCancelAppt = new();
    private readonly DataGridView dgvMyAppts = new();

    private readonly Panel pnlMyTransactions = new();
    private readonly Button btnNavMyTransactions = new();
    private readonly DataGridView dgvMyTransactions = new();
    private readonly Button btnViewReceipt = new();
    private Panel _pnlStatusCard = new();
    private Label _lblStatusIcon = new();
    private Label _lblStatusTitle = new();
    private Label _lblStatusMessage = new();

    private readonly Label lblQueueHeader = new();
    private readonly Label lblQueueNumber = new();
    private readonly Label lblQueueStatus = new();
    private readonly Label lblQueueBarangay = new();
    private readonly Button btnRefreshQueue = new();

    private readonly System.Windows.Forms.Timer _queueTimer = new();

    public ResidentPortalForm(ResidentUser residentUser)
    {
        _residentUser = residentUser;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        Text = "Resident Portal";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1100, 660);
        FormBorderStyle = FormBorderStyle.None;
        BackColor = ColorTranslator.FromHtml("#F4F6F9");

        sidebar.Dock = DockStyle.Left;
        sidebar.Width = 220;
        sidebar.BackColor = ColorTranslator.FromHtml("#003580");

        var lblWelcome = new Label
        {
            AutoSize = false,
            Size = new Size(196, 48),
            Location = new Point(12, 18),
            Text = $"Welcome, {_residentUser.Username}",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var lblBarangay = new Label
        {
            AutoSize = false,
            Size = new Size(196, 32),
            Location = new Point(12, 62),
            Text = _residentUser.BarangayName,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleLeft
        };

        ConfigureNavButton(btnNavBook, "📅 Book Appointment", 104);
        ConfigureNavButton(btnNavMyAppts, "📋 My Appointments", 152);
        ConfigureNavButton(btnNavQueue, "🔢 Queue Status", 200);

        btnNavBook.Click += (_, _) => ShowPanel(pnlBook);
        btnNavMyAppts.Click += (_, _) => ShowPanel(pnlMyAppts);
        btnNavQueue.Click += (_, _) => ShowPanel(pnlQueue);

        ConfigureNavButton(btnNavMyTransactions, "🧾 My Transactions", 248);
        btnNavMyTransactions.Click += (_, _) => { LoadMyTransactions(); ShowPanel(pnlMyTransactions); };

        btnLogout.Text = "Logout";
        btnLogout.Height = 48;
        btnLogout.Dock = DockStyle.Bottom;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.BackColor = Color.Transparent;
        btnLogout.ForeColor = Color.White;
        btnLogout.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.Click += BtnLogout_Click;

        sidebar.Controls.Add(lblWelcome);
        sidebar.Controls.Add(lblBarangay);
        sidebar.Controls.Add(btnNavBook);
        sidebar.Controls.Add(btnNavMyAppts);
        sidebar.Controls.Add(btnNavQueue);
        sidebar.Controls.Add(btnNavMyTransactions);
        sidebar.Controls.Add(btnLogout);

        pnlContent.Dock = DockStyle.Fill;
        pnlContent.BackColor = ColorTranslator.FromHtml("#F4F6F9");
        pnlContent.Padding = new Padding(18);

        pnlBook.Dock = DockStyle.Fill;
        pnlBook.BackColor = Color.White;
        pnlBook.Visible = false;
        BuildBookPanel();

        pnlMyAppts.Dock = DockStyle.Fill;
        pnlMyAppts.BackColor = Color.White;
        pnlMyAppts.Visible = false;
        BuildMyAppointmentsPanel();

        pnlQueue.Dock = DockStyle.Fill;
        pnlQueue.BackColor = Color.White;
        pnlQueue.Visible = false;
        BuildQueuePanel();

        pnlContent.Controls.Add(pnlBook);
        pnlContent.Controls.Add(pnlMyAppts);
        pnlContent.Controls.Add(pnlQueue);
        pnlContent.Controls.Add(pnlMyTransactions);

        Controls.Add(pnlContent);
        Controls.Add(sidebar);

        Load += ResidentPortalForm_Load;
        FormClosed += ResidentPortalForm_FormClosed;

        _queueTimer.Interval = 10000;
        _queueTimer.Tick += (_, _) => RefreshQueueStatus();

        ResumeLayout(false);
    }

    public void ShowPanel(Panel target)
    {
        pnlBook.Visible = false;
        pnlMyAppts.Visible = false;
        pnlQueue.Visible = false;
        pnlMyTransactions.Visible = false;

        target.Visible = true;
        target.BringToFront();

        if (target == pnlQueue)
        {
            RefreshQueueStatus();
            _queueTimer.Start();
            return;
        }

        _queueTimer.Stop();
    }

    private void ResidentPortalForm_Load(object? sender, EventArgs e)
    {
        LoadServices();
        LoadMyAppointments();
        BuildMyTransactionsPanel();
        LoadMyTransactions();
        ShowPanel(pnlBook);
    }

    private void BuildBookPanel()
    {
        lblBookHeader.AutoSize = true;
        lblBookHeader.Text = "Book Appointment";
        lblBookHeader.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        lblBookHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblBookHeader.Location = new Point(36, 28);

        var lblService = new Label
        {
            AutoSize = true,
            Text = "Service",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Location = new Point(36, 84)
        };

        cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbService.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        cmbService.Size = new Size(340, 31);
        cmbService.Location = new Point(36, 106);

        var lblDate = new Label
        {
            AutoSize = true,
            Text = "Date",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Location = new Point(36, 149)
        };

        dtpDate.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        dtpDate.Size = new Size(340, 31);
        dtpDate.Location = new Point(36, 171);
        dtpDate.MinDate = DateTime.Today;
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.ValueChanged += DtpDate_ValueChanged;

        _slotPanel = new Panel
        {
            Name = "pnlSlotButtons",
            Location = new Point(36, 214),
            BackColor = Color.Transparent
        };

        // Choose a width that fits in the booking panel to avoid overlapping other controls.
        try
        {
            var avail = pnlBook.ClientSize.Width - 36 - _slotPanel.Location.X - 20;
            if (avail < 240) avail = 240;
            _slotPanel.Size = new Size(Math.Min(Math.Max(340, avail), 560), 110);
        }
        catch
        {
            _slotPanel.Size = new Size(340, 110);
        }

        cmbService.SelectedIndexChanged += (_, _) => RefreshResidentSlots();

        var lblNotes = new Label
        {
            AutoSize = true,
            Text = "Notes",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Location = new Point(36, 279)
        };

        txtNotes.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        txtNotes.Size = new Size(340, 60);
        txtNotes.Location = new Point(36, 301);
        txtNotes.Multiline = true;

        lblBookError.AutoSize = true;
        lblBookError.Text = "Error";
        lblBookError.ForeColor = Color.Red;
        lblBookError.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
        lblBookError.Location = new Point(36, 372);
        lblBookError.Visible = false;

        btnBook.Text = "BOOK APPOINTMENT";
        btnBook.Size = new Size(340, 44);
        btnBook.Location = new Point(36, 401);
        btnBook.FlatStyle = FlatStyle.Flat;
        btnBook.FlatAppearance.BorderSize = 0;
        btnBook.BackColor = ColorTranslator.FromHtml("#003580");
        btnBook.ForeColor = Color.White;
        btnBook.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnBook.UseVisualStyleBackColor = false;
        btnBook.Click += BtnBook_Click;

        pnlBook.Controls.Add(lblBookHeader);
        pnlBook.Controls.Add(lblService);
        pnlBook.Controls.Add(cmbService);
        pnlBook.Controls.Add(lblDate);
        pnlBook.Controls.Add(dtpDate);
        pnlBook.Controls.Add(_slotPanel);
        pnlBook.Controls.Add(lblNotes);
        pnlBook.Controls.Add(txtNotes);
        pnlBook.Controls.Add(lblBookError);
        pnlBook.Controls.Add(btnBook);

        BuildSlotButtons();
    }

    private void BuildMyAppointmentsPanel()
    {
        lblMyApptsHeader.AutoSize = true;
        lblMyApptsHeader.Text = "My Appointments";
        lblMyApptsHeader.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        lblMyApptsHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblMyApptsHeader.Location = new Point(36, 28);

        btnRefreshMyAppts.Text = "Refresh";
        btnRefreshMyAppts.Size = new Size(120, 36);
        btnRefreshMyAppts.Location = new Point(940, 34);
        btnRefreshMyAppts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefreshMyAppts.FlatStyle = FlatStyle.Flat;
        btnRefreshMyAppts.FlatAppearance.BorderSize = 0;
        btnRefreshMyAppts.BackColor = ColorTranslator.FromHtml("#003580");
        btnRefreshMyAppts.ForeColor = Color.White;
        btnRefreshMyAppts.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnRefreshMyAppts.UseVisualStyleBackColor = false;
        btnRefreshMyAppts.Click += (_, _) => LoadMyAppointments();

        dgvMyAppts.Location = new Point(36, 90);
        dgvMyAppts.Size = new Size(1028, 480);
        dgvMyAppts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvMyAppts.AutoGenerateColumns = false;
        dgvMyAppts.AllowUserToAddRows = false;
        dgvMyAppts.ReadOnly = true;
        dgvMyAppts.RowHeadersVisible = false;
        dgvMyAppts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMyAppts.Columns.Clear();
        dgvMyAppts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ApptID", Visible = false });
        dgvMyAppts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "Date", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 14 });
        dgvMyAppts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Time", HeaderText = "Time", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 12 });
        dgvMyAppts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Service", HeaderText = "Service", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 22 });
        dgvMyAppts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Status", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 12 });
        dgvMyAppts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Type", HeaderText = "Type", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 12 });
        dgvMyAppts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Notes", HeaderText = "Notes", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 28 });
        dgvMyAppts.CellFormatting += DgvMyAppts_CellFormatting;
        DataGridViewStyler.Apply(dgvMyAppts);

        btnCancelAppt.Text = "CANCEL SELECTED";
        btnCancelAppt.Size = new Size(180, 38);
        btnCancelAppt.Location = new Point(36, dgvMyAppts.Bottom + 12);
        btnCancelAppt.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        btnCancelAppt.FlatStyle = FlatStyle.Flat;
        btnCancelAppt.FlatAppearance.BorderSize = 0;
        btnCancelAppt.BackColor = Color.FromArgb(220, 53, 69);
        btnCancelAppt.ForeColor = Color.White;
        btnCancelAppt.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnCancelAppt.UseVisualStyleBackColor = false;
        btnCancelAppt.Click += BtnCancelAppt_Click;

        pnlMyAppts.Controls.Add(lblMyApptsHeader);
        pnlMyAppts.Controls.Add(btnRefreshMyAppts);
        pnlMyAppts.Controls.Add(dgvMyAppts);
        pnlMyAppts.Controls.Add(btnCancelAppt);
    }

    private void BuildMyTransactionsPanel()
    {
        pnlMyTransactions.Dock = DockStyle.Fill;
        pnlMyTransactions.BackColor = Color.White;
        pnlMyTransactions.Visible = false;

        var lblHeader = new Label
        {
            AutoSize = true,
            Text = "My Transactions",
            Font = new Font("Segoe UI", 18f, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 53, 128),
            Location = new Point(36, 28)
        };

        var btnRefresh = new Button();
        btnRefresh.Text = "Refresh";
        btnRefresh.Size = new Size(120, 36);
        btnRefresh.Location = new Point(940, 34);
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.BackColor = Color.FromArgb(0, 53, 128);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += (_, _) => LoadMyTransactions();

                dgvMyTransactions.Dock = DockStyle.None;
                dgvMyTransactions.Location = new Point(20, 90);
                dgvMyTransactions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom
                                                            | AnchorStyles.Left | AnchorStyles.Right;
                dgvMyTransactions.AutoGenerateColumns = false;
                dgvMyTransactions.AllowUserToAddRows = false;
                dgvMyTransactions.ReadOnly = true;
                dgvMyTransactions.RowHeadersVisible = false;
                dgvMyTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvMyTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvMyTransactions.ScrollBars = ScrollBars.Both;
                dgvMyTransactions.Columns.Clear();
                dgvMyTransactions.Columns.Add(new DataGridViewTextBoxColumn
                        { Name = "TxnID", Visible = false });
                dgvMyTransactions.Columns.Add(new DataGridViewTextBoxColumn
                        { Name = "Date", HeaderText = "Date",
                            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 22 });
                dgvMyTransactions.Columns.Add(new DataGridViewTextBoxColumn
                        { Name = "Service", HeaderText = "Service",
                            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 32 });
                dgvMyTransactions.Columns.Add(new DataGridViewTextBoxColumn
                        { Name = "Amount", HeaderText = "Amount",
                            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 14 });
                dgvMyTransactions.Columns.Add(new DataGridViewTextBoxColumn
                        { Name = "Status", HeaderText = "Status",
                            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 14 });
                dgvMyTransactions.Columns.Add(new DataGridViewTextBoxColumn
                        { Name = "ProcessedBy", HeaderText = "Processed By",
                            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 18 });
                dgvMyTransactions.CellFormatting += DgvMyTransactions_CellFormatting;
                DataGridViewStyler.Apply(dgvMyTransactions);

        btnViewReceipt.Text = "📄 View Receipt";
        btnViewReceipt.Size = new Size(180, 40);
        btnViewReceipt.Location = new Point(20, 520);
        btnViewReceipt.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        ButtonStyler.Primary(btnViewReceipt);
        btnViewReceipt.Click += BtnViewReceipt_Click;

        pnlMyTransactions.Controls.Add(lblHeader);
        pnlMyTransactions.Controls.Add(btnRefresh);
        pnlMyTransactions.Controls.Add(dgvMyTransactions);
        pnlMyTransactions.Controls.Add(btnViewReceipt);

        // Initial sizing to ensure the grid is visible before any user resize
        try
        {
            int btnH = btnViewReceipt.Height + 16;
            int topOffset = dgvMyTransactions.Top;
            int initialWidth = pnlMyTransactions.ClientSize.Width > 200
                ? pnlMyTransactions.ClientSize.Width - 40
                : Math.Max(700, this.ClientSize.Width - sidebar.Width - 80);
            int initialAvailable = pnlMyTransactions.ClientSize.Height > 200
                ? pnlMyTransactions.ClientSize.Height - topOffset - btnH - 12
                : 420;
            dgvMyTransactions.Size = new Size(initialWidth, Math.Max(120, initialAvailable));
            btnViewReceipt.Location = new Point(20, dgvMyTransactions.Bottom + 10);
        }
        catch
        {
            dgvMyTransactions.Size = new Size(800, 420);
            btnViewReceipt.Location = new Point(20, dgvMyTransactions.Bottom + 10);
        }

        pnlMyTransactions.Resize += (s, e) =>
        {
            int btnH = btnViewReceipt.Height + 16;
            int topOffset = dgvMyTransactions.Top;
            int available = pnlMyTransactions.ClientSize.Height - topOffset - btnH - 12;
            if (available > 80)
                dgvMyTransactions.Height = available;
            dgvMyTransactions.Width = pnlMyTransactions.ClientSize.Width - 40;
            btnViewReceipt.Location = new Point(20,
                dgvMyTransactions.Bottom + 10);
        };
    }

    private void LoadMyTransactions()
    {
        try
        {
            var rows = DatabaseManager.Instance.FetchResidentTransactions(_residentUser.ResidentID);
            dgvMyTransactions.Rows.Clear();
            foreach (var t in rows)
            {
                var processedBy = string.IsNullOrWhiteSpace(t.ProcessedByName) ? "—" : t.ProcessedByName;
                dgvMyTransactions.Rows.Add(t.TransactionID, t.Date.ToString("MMM dd, yyyy hh:mm tt"), t.ServiceName, $"₱{t.Amount:N2}", t.Status, processedBy);
            }
        }
        catch (Exception ex)
        {
            ToastHelper.Warning(DatabaseManager.Instance.LastError ?? ex.Message);
        }
    }

    private void DgvMyTransactions_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (dgvMyTransactions.Columns[e.ColumnIndex].Name != "Status" || e.Value == null) return;
        var status = Convert.ToString(e.Value) ?? string.Empty;
        var color = status switch
        {
            "Paid" or "Released" => Color.FromArgb(46, 204, 113),
            "Pending" => Color.FromArgb(255, 191, 0),
            "Rejected" or "Cancelled" => Color.FromArgb(231, 76, 60),
            _ => Color.Black
        };

        dgvMyTransactions.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.ForeColor = color;
        dgvMyTransactions.Rows[e.RowIndex].DefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
    }

    private void BtnViewReceipt_Click(object? sender, EventArgs e)
    {
        try
        {
            if (dgvMyTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a transaction.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dgvMyTransactions.SelectedRows[0];
            var status = Convert.ToString(row.Cells["Status"].Value) ?? string.Empty;
            if (!status.Equals("Paid", StringComparison.OrdinalIgnoreCase) && !status.Equals("Released", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Receipt is only available for paid transactions.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var txnId = Convert.ToInt32(row.Cells["TxnID"].Value);
            var txns = DatabaseManager.Instance.FetchTransactionReportRows(null, DateTime.Today.AddYears(-5), DateTime.Today.AddYears(1));
            var txn = txns.FirstOrDefault(t => t.TransactionID == txnId);
            if (txn == null)
            {
                MessageBox.Show("Transaction not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var staffName = string.IsNullOrWhiteSpace(txn.ProcessedByName) ? "Barangay Staff" : txn.ProcessedByName;
            var pdf = ReceiptService.GenerateReceipt(txn, _residentUser.BarangayName, staffName);
            var filePath = Path.Combine(Path.GetTempPath(), $"Receipt_{txnId}.pdf");
            File.WriteAllBytes(filePath, pdf);

            var ask = MessageBox.Show($"Receipt saved to {filePath}. Open now?", "Receipt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ask == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error generating receipt: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BuildQueuePanel()
    {
        lblQueueHeader.AutoSize = true;
        lblQueueHeader.Text = "Your Queue Status Today";
        lblQueueHeader.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        lblQueueHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblQueueHeader.Location = new Point(36, 28);

        btnRefreshQueue.Text = "Refresh";
        btnRefreshQueue.Size = new Size(120, 36);
        btnRefreshQueue.Location = new Point(940, 34);
        btnRefreshQueue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefreshQueue.FlatStyle = FlatStyle.Flat;
        btnRefreshQueue.FlatAppearance.BorderSize = 0;
        btnRefreshQueue.BackColor = ColorTranslator.FromHtml("#003580");
        btnRefreshQueue.ForeColor = Color.White;
        btnRefreshQueue.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnRefreshQueue.UseVisualStyleBackColor = false;
        btnRefreshQueue.Click += (_, _) => RefreshQueueStatus();

        _pnlStatusCard = new Panel
        {
            Size = new Size(500, 280),
            Location = new Point(250, 120),
            BackColor = Color.White
        };

        _pnlStatusCard.Paint += (_, pe) =>
        {
            try
            {
                pe.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, _pnlStatusCard.Width - 1, _pnlStatusCard.Height - 1);
                using var path = new System.Drawing.Drawing2D.GraphicsPath();
                const int radius = 12;
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
                path.CloseAllFigures();
                using var pen = new Pen(Color.FromArgb(220, 220, 220), 1);
                pe.Graphics.DrawPath(pen, path);
            }
            catch { }
        };

        _lblStatusIcon = new Label
        {
            Size = new Size(500, 80),
            Location = new Point(0, 30),
            Font = new Font("Segoe UI", 48f, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleCenter
        };

        _lblStatusTitle = new Label
        {
            Size = new Size(500, 44),
            Location = new Point(0, 110),
            Font = new Font("Segoe UI", 20f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        _lblStatusMessage = new Label
        {
            Size = new Size(460, 60),
            Location = new Point(20, 158),
            Font = new Font("Segoe UI", 11f, FontStyle.Regular),
            ForeColor = Color.Gray,
            TextAlign = ContentAlignment.MiddleCenter
        };

        _pnlStatusCard.Controls.Add(_lblStatusIcon);
        _pnlStatusCard.Controls.Add(_lblStatusTitle);
        _pnlStatusCard.Controls.Add(_lblStatusMessage);

        pnlQueue.Controls.Add(lblQueueHeader);
        pnlQueue.Controls.Add(btnRefreshQueue);
        pnlQueue.Controls.Add(_pnlStatusCard);
    }

    private void LoadServices()
    {
        var services = DatabaseManager.Instance.FetchServices();
        cmbService.DataSource = services;
        cmbService.DisplayMember = "ServiceName";
        cmbService.ValueMember = "ServiceID";
        cmbService.SelectedIndex = services.Count > 0 ? 0 : -1;
        RefreshResidentSlots();
    }

    private void DtpDate_ValueChanged(object? sender, EventArgs e)
    {
        if (dtpDate.Value.DayOfWeek == DayOfWeek.Saturday)
        {
            dtpDate.Value = dtpDate.Value.AddDays(2);
            return;
        }

        if (dtpDate.Value.DayOfWeek == DayOfWeek.Sunday)
        {
            dtpDate.Value = dtpDate.Value.AddDays(1);
        }

        RefreshResidentSlots();
    }

    private void BtnBook_Click(object? sender, EventArgs e)
    {
        lblBookError.Visible = false;

        if (cmbService.SelectedValue is not int serviceId)
        {
            ShowBookError("Please select a service.");
            return;
        }

        var selectedServiceName = (cmbService.SelectedItem as BrgyAQMS.Models.Service)?.ServiceName ?? "Unknown";
        var time = _selectedSlot;
        var timeStr = DateTime.Today.Add(_selectedSlot).ToString("hh:mm tt");

        if (DatabaseManager.Instance.HasPendingAppointment(_residentUser.ResidentID, serviceId))
        {
            ShowBookError("You already have a pending appointment for this service.");
            return;
        }

        var appt = new Appointment
        {
            ResidentID = _residentUser.ResidentID,
            ServiceID = serviceId,
            BarangayID = _residentUser.BarangayID,
            Date = dtpDate.Value.Date,
            Time = time,
            Status = AppointmentStatus.Pending,
            Notes = txtNotes.Text.Trim(),
            BookingType = "Online"
        };

        var inserted = DatabaseManager.Instance.InsertAppointment(appt);
        if (inserted)
        {
            MessageBox.Show(
                $"Appointment booked!\n\n" +
                $"Service: {selectedServiceName}\n" +
                $"Date: {dtpDate.Value:MMMM dd, yyyy}\n" +
                $"Time: {timeStr}\n\n" +
                $"Please arrive 10 minutes before your scheduled time.\n" +
                $"Booking Type: Online",
                "Booking Confirmed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            LoadMyAppointments();
            ShowPanel(pnlMyAppts);
            return;
        }

        ShowBookError(DatabaseManager.Instance.LastError);
    }

    private void BuildSlotButtons()
    {
        _slotPanel.Controls.Clear();

        var slots = new[]
        {
            "08:00 AM", "09:00 AM", "10:00 AM", "11:00 AM",
            "01:00 PM", "02:00 PM", "03:00 PM", "04:00 PM"
        };

        _slotButtons = new Button[slots.Length];
        for (int i = 0; i < slots.Length; i++)
        {
            var slotText = slots[i];
            var col = i % 4;
            var row = i / 4;

            var btn = new Button
            {
                Text = slotText,
                Size = new Size(78, 44),
                Location = new Point(col * 85, row * 52),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Tag = slotText,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.Click += ResidentSlotButton_Click;
            _slotButtons[i] = btn;
            _slotPanel.Controls.Add(btn);
        }
    }

    private void ResidentSlotButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        var slotStr = btn.Tag as string ?? string.Empty;
        if (DateTime.TryParseExact(slotStr, "hh:mm tt",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var parsed))
        {
            _selectedSlot = parsed.TimeOfDay;
            RefreshResidentSlots();
        }
    }

    private void RefreshResidentSlots()
    {
        if (_slotButtons.Length == 0) return;

        var serviceId = cmbService.SelectedValue is int id ? id : 0;
        var date = dtpDate.Value.Date;

        Dictionary<TimeSpan, (int Booked, int Max)> availability = new();
        if (serviceId > 0)
            availability = DatabaseManager.Instance.GetSlotAvailability(_residentUser.BarangayID, serviceId, date);

        var slotTimes = new[]
        {
            TimeSpan.FromHours(8),  TimeSpan.FromHours(9),
            TimeSpan.FromHours(10), TimeSpan.FromHours(11),
            TimeSpan.FromHours(13), TimeSpan.FromHours(14),
            TimeSpan.FromHours(15), TimeSpan.FromHours(16)
        };

        for (int i = 0; i < _slotButtons.Length; i++)
        {
            var slot = slotTimes[i];
            var btn = _slotButtons[i];
            availability.TryGetValue(slot, out var info);

            bool isPast = dtpDate.Value.Date == DateTime.Today && slot <= DateTime.Now.TimeOfDay;
            bool isFull = info.Max > 0 && info.Booked >= info.Max;
            bool isSelected = slot == _selectedSlot;

            if (isPast)
            {
                btn.Text = $"{btn.Tag}\nPast";
                btn.BackColor = Color.FromArgb(200, 200, 200);
                btn.ForeColor = Color.FromArgb(150, 150, 150);
                btn.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
                btn.Enabled = false;
            }
            else if (isFull)
            {
                btn.Text = $"{_slotButtons[i].Tag}\nFULL";
                btn.BackColor = Color.FromArgb(220, 53, 69);
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = Color.FromArgb(180, 30, 30);
                btn.Enabled = false;
            }
            else if (isSelected)
            {
                btn.Text = $"{btn.Tag}\n{info.Booked}/{info.Max}";
                btn.BackColor = Color.FromArgb(0, 53, 128);
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = Color.FromArgb(0, 40, 100);
                btn.Enabled = true;
            }
            else
            {
                var remaining = info.Max - info.Booked;
                btn.Text = info.Max == 0
                    ? btn.Tag as string
                    : $"{btn.Tag}\n{remaining} left";
                // Yellow warning when almost full (1 slot left)
                btn.BackColor = remaining == 1
                    ? Color.FromArgb(255, 193, 7)
                    : Color.FromArgb(240, 244, 248);
                btn.ForeColor = remaining == 1 ? Color.White : Color.FromArgb(0, 53, 128);
                btn.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 220);
                btn.Enabled = true;
            }
        }
    }

    private void LoadMyAppointments()
    {
        var appointments = DatabaseManager.Instance.FetchAppointmentsByResident(_residentUser.ResidentID);
        var serviceLookup = DatabaseManager.Instance.FetchServices().ToDictionary(s => s.ServiceID, s => s.ServiceName);

        dgvMyAppts.Rows.Clear();
        foreach (var appt in appointments)
        {
            var serviceName = serviceLookup.TryGetValue(appt.ServiceID, out var name) ? name : string.Empty;
            var rowIndex = dgvMyAppts.Rows.Add(
                null,
                appt.Date.ToString("MMM dd, yyyy"),
                DateTime.Today.Add(appt.Time).ToString("hh:mm tt"),
                serviceName,
                appt.Status.ToString(),
                appt.BookingType,
                appt.Notes);

            var row = dgvMyAppts.Rows[rowIndex];
            row.Cells["ApptID"].Value = appt.AppointmentID;
        }
    }

    private void BtnCancelAppt_Click(object? sender, EventArgs e)
    {
        if (dgvMyAppts.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select an appointment to cancel.");
            return;
        }

        var row = dgvMyAppts.SelectedRows[0];
        var appointmentDate = Convert.ToString(row.Cells["Date"].Value) ?? string.Empty;
        var status = Convert.ToString(row.Cells["Status"].Value) ?? string.Empty;

        if (!status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Only pending appointments can be cancelled.");
            return;
        }

        if (!int.TryParse(Convert.ToString(row.Cells["ApptID"].Value), out var appointmentId) || appointmentId <= 0)
        {
            ToastHelper.Warning("Unable to identify the selected appointment.");
            return;
        }

        var confirm = MessageBox.Show(
            $"Cancel the selected appointment on {appointmentDate}?",
            "Confirm Cancellation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        if (DatabaseManager.Instance.CancelAppointment(appointmentId))
        {
            ToastHelper.Success("Appointment cancelled.");
            LoadMyAppointments();
        }
        else
        {
            ToastHelper.Warning(DatabaseManager.Instance.LastError);
        }
    }

    private void DgvMyAppts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
        {
            return;
        }

        if (dgvMyAppts.Columns[e.ColumnIndex].Name != "Status" || e.Value == null)
        {
            return;
        }

        var status = Convert.ToString(e.Value) ?? string.Empty;
        var color = status switch
        {
            "Pending" => Color.FromArgb(255, 191, 0),
            "CheckedIn" => Color.FromArgb(52, 152, 219),
            "Completed" => Color.FromArgb(46, 204, 113),
            "Cancelled" => Color.FromArgb(231, 76, 60),
            _ => Color.Black
        };

        dgvMyAppts.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.ForeColor = color;
    }

    private void ShowBookError(string? message)
    {
        lblBookError.Text = string.IsNullOrWhiteSpace(message) ? "Unable to book appointment." : message;
        lblBookError.Visible = true;
    }

    private void RefreshQueueStatus()
    {
        try
        {
            var (queueNumber, status, hasTransaction) = DatabaseManager.Instance.GetResidentQueueStatusToday(_residentUser.ResidentID, _residentUser.BarangayID);

            // Defaults
            _lblStatusIcon.Text = "📋";
            _lblStatusTitle.Text = "Not Checked In";
            _lblStatusMessage.Text = "No active queue today.";
            _lblStatusTitle.ForeColor = Color.Gray;
            _lblStatusIcon.ForeColor = Color.Gray;
            _pnlStatusCard.BackColor = Color.White;

            switch ((status ?? string.Empty).Trim())
            {
                case "NotInQueue":
                    _lblStatusIcon.Text = "📋";
                    _lblStatusTitle.Text = "Not Checked In";
                    _lblStatusMessage.Text = "No active queue today.";
                    _lblStatusTitle.ForeColor = Color.Gray;
                    _lblStatusIcon.ForeColor = Color.Gray;
                    _pnlStatusCard.BackColor = Color.White;
                    break;
                case "Waiting":
                    _lblStatusIcon.Text = "🕐";
                    _lblStatusTitle.Text = $"Queue #{queueNumber}";
                    _lblStatusMessage.Text = "You are in the queue. Please wait.";
                    _lblStatusTitle.ForeColor = Color.FromArgb(0, 53, 128);
                    _lblStatusIcon.ForeColor = Color.FromArgb(0, 53, 128);
                    _pnlStatusCard.BackColor = Color.FromArgb(240, 246, 255);
                    break;
                case "Processing":
                    _lblStatusIcon.Text = "⚡";
                    _lblStatusTitle.Text = $"Queue #{queueNumber} — Now Serving!";
                    _lblStatusMessage.Text = "Please proceed to the counter.";
                    _lblStatusTitle.ForeColor = Color.FromArgb(255, 165, 0);
                    _lblStatusIcon.ForeColor = Color.FromArgb(255, 165, 0);
                    _pnlStatusCard.BackColor = Color.FromArgb(255, 248, 230);
                    break;
                case "Completed":
                    _lblStatusIcon.Text = "✅";
                    _lblStatusTitle.Text = "Transaction Complete";
                    _lblStatusMessage.Text = hasTransaction ? "Your request has been processed. Check My Transactions for your receipt." : "Your queue session is complete.";
                    _lblStatusTitle.ForeColor = Color.FromArgb(46, 204, 113);
                    _lblStatusIcon.ForeColor = Color.FromArgb(46, 204, 113);
                    _pnlStatusCard.BackColor = Color.FromArgb(236, 253, 242);
                    break;
                default:
                    // Unknown statuses - fallback to waiting-like appearance
                    _lblStatusIcon.Text = "🕐";
                    _lblStatusTitle.Text = string.IsNullOrWhiteSpace(status) ? "Queue" : status;
                    _lblStatusMessage.Text = "Please wait for updates.";
                    _lblStatusTitle.ForeColor = Color.FromArgb(0, 53, 128);
                    _lblStatusIcon.ForeColor = Color.FromArgb(0, 53, 128);
                    _pnlStatusCard.BackColor = Color.FromArgb(240, 246, 255);
                    break;
            }

            _pnlStatusCard.Invalidate();
        }
        catch (Exception ex)
        {
            ToastHelper.Warning("Unable to refresh queue status: " + ex.Message);
        }
    }

    private void ResidentPortalForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _queueTimer.Stop();
    }

    private static void ConfigureNavButton(Button button, string text, int top)
    {
        button.Text = text;
        button.Width = 220;
        button.Height = 48;
        button.Location = new Point(0, top);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = Color.Transparent;
        button.ForeColor = Color.White;
        button.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(16, 0, 0, 0);
        button.Cursor = Cursors.Hand;
    }

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        Close();
        var loginForm = new LoginForm();
        loginForm.Show();
    }
}
