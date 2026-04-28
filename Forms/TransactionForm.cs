using BrgyAQMS.Data;
using BrgyAQMS.Enums;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;
using BrgyAQMS.Services;
using Guna.UI2.WinForms;
using System.Diagnostics;

namespace BrgyAQMS.Forms;

public partial class TransactionForm : Form
{
    private readonly User _currentUser;
    private readonly int _barangayID;
    private Label? lblActiveSession;
    // map service name -> id for grouped picker behavior
    private Dictionary<string, int> _serviceNameToId = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    private PaymentMode _selectedPaymentMode = PaymentMode.Cash;

    public TransactionForm(User currentUser, int barangayID)
    {
        InitializeComponent();
        Helpers.FormStyler.ApplyContentForm(this);
        BackColor = Color.FromArgb(244, 246, 249);
        gbProcess.BackColor = Color.White;
        gbProcess.ForeColor = Color.FromArgb(0, 53, 128);
        gbProcess.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        ApplyInputStyles(this);
        ButtonStyler.Primary(btnProcess);
        ButtonStyler.Primary(btnRelease);
        ButtonStyler.Danger(btnReject);
        lblStatus.Visible = false;
        _currentUser = currentUser;
        _barangayID = barangayID;
        DataGridViewStyler.Apply(dgvTransactions);
        dgvTransactions.CellPainting += DgvTransactions_CellPainting;
        dgvTransactions.CellClick += DgvTransactions_CellClick;
        Load += TransactionForm_Load;
        Opacity = 0;
        Shown += (_, _) =>
        {
            StartFadeIn();
            try
            {
                // Ensure the grouped picker is visible and above the card at runtime
                if (gunaServicePicker != null)
                {
                    gunaServicePicker.BringToFront();
                    gunaServicePicker.Visible = true;
                }
            }
            catch { }
        };
        DatabaseManager.Instance.DataChanged += HandleDataChanged;
        FormClosed += (_, _) => DatabaseManager.Instance.DataChanged -= HandleDataChanged;
        ApplyButtonTransitions(this);
        InitializePaymentModePanel();
        UpdatePaymentPanelVisibility();
    }

    private void DgvTransactions_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex == dgvTransactions.Columns["Action"]?.Index && e.RowIndex >= 0)
        {
            var transactionId = Convert.ToInt32(dgvTransactions.Rows[e.RowIndex].Cells["ID"].Value);
            ShowTransactionDetails(transactionId);
        }
    }

    private void ShowTransactionDetails(int transactionId)
    {
        TryGenerateAndOpenReceipt(transactionId);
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
                // Explicitly set colors for consistent readability across themes
                cmb.FlatStyle = FlatStyle.Flat;
                cmb.Font = new Font("Segoe UI", 10f);
                try
                {
                    cmb.BackColor = Color.White;
                    cmb.ForeColor = Color.FromArgb(30, 30, 50);
                }
                catch
                {
                    // Some owner draw combo implementations may throw on BackColor — ignore
                }

                // Make the dropdown taller to help visibility when there are many items
                cmb.DropDownHeight = Math.Max(120, cmb.DropDownHeight);
            }

            if (c.HasChildren)
            {
                ApplyInputStyles(c);
            }
        }
    }

    private void PopulateCategorizedServices()
    {
        var categories = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var kv in Data.ServiceCatalog.ServicesByCategory)
        {
            var header = $"--- {kv.Key.ToUpper()} ---";
            categories[header] = kv.Value?.ToList() ?? new List<string>();
        }

        var flattened = new List<string>();
        foreach (var kv in categories)
        {
            flattened.Add(kv.Key);
            flattened.AddRange(kv.Value);
        }

        try
        {
                if (gunaServicePicker != null)
                {
                    // bind flattened list so headers are shown and selection can be guarded
                    gunaServicePicker.DataSource = null;
                    gunaServicePicker.DataSource = flattened;
                    gunaServicePicker.Visible = true;
                    // Keep designer placement; ensure the runtime width is approx 400
                    try
                    {
                        gunaServicePicker.Size = new Size(400, 36);
                    }
                    catch
                    {
                        // ignore sizing errors
                    }
                    gunaServicePicker.BringToFront();
                    gunaServicePicker.SelectedIndexChanged -= GunaServicePicker_SelectedIndexChanged_Internal;
                    gunaServicePicker.SelectedIndexChanged += GunaServicePicker_SelectedIndexChanged_Internal;
                    btnProcess.Enabled = true;
                }
            else
            {
                cmbService.Items.Clear();
                foreach (var item in flattened)
                    cmbService.Items.Add(item);
                cmbService.SelectedIndexChanged -= CmbService_SelectedIndexChanged_Internal;
                cmbService.SelectedIndexChanged += CmbService_SelectedIndexChanged_Internal;
                btnProcess.Enabled = true;
            }
        }
        catch { }

        // Active session label handled during TransactionForm_Load to ensure proper placement within gbProcess
    }

    private void TransactionForm_Load(object? sender, EventArgs e)
    {
        lblDate.Text = $"Date: {DateTime.Today:MMMM dd, yyyy}";

        // Ensure services table exists and is seeded
        try
        {
            if (!DatabaseManager.Instance.EnsureServicesTableAndSeed())
            {
                ToastNotification.Show($"Services migration failed: {DatabaseManager.Instance.LastError}", ToastType.Error);
            }

            // Ensure transactions table contains required columns (amount, service_id, processed_by)
            if (!DatabaseManager.Instance.EnsureTransactionsColumns())
            {
                ToastNotification.Show($"Transactions migration failed: {DatabaseManager.Instance.LastError}", ToastType.Error);
            }
        }
        catch { }

        // Populate residents
        var residents = _currentUser.Role == UserRole.Admin
            ? DatabaseManager.Instance.FetchResidents(null)
            : DatabaseManager.Instance.FetchResidents(_barangayID);

        if (residents == null || residents.Count == 0)
        {
            var err = DatabaseManager.Instance.LastError;
            if (!string.IsNullOrWhiteSpace(err))
            {
                lblStatus.Text = err;
                lblStatus.Visible = true;
            }

            cmbResident.DataSource = null;
            cmbResident.Items.Clear();
            cmbResident.Items.Add("No residents available");
            cmbResident.SelectedIndex = 0;
            cmbResident.Enabled = false;
        }
        else
        {
            cmbResident.Enabled = true;
            cmbResident.DataSource = residents;
            cmbResident.DisplayMember = "Name";
            cmbResident.ValueMember = "ResidentID";
        }

        // Populate services and prepare grouped (categorized) picker matching AppointmentForm style
        var services = DatabaseManager.Instance.FetchServices() ?? new List<BrgyAQMS.Models.Service>();

        // build quick lookup by name for fee/ID resolution
        var serviceNameToObject = services.Where(s => s.ServiceID > 0)
                                          .ToDictionary(s => s.ServiceName, s => s, StringComparer.OrdinalIgnoreCase);

        // Map service name -> id for lookup when selecting from grouped list
        _serviceNameToId = services.Where(s => s.ServiceID > 0)
                                  .ToDictionary(s => s.ServiceName, s => s.ServiceID, StringComparer.OrdinalIgnoreCase);

        // Populate grouped picker using centralized helper
        try
        {
            PopulateCategorizedServices();
        }
        catch { }

        cmbResident.SelectedIndexChanged -= cmbResident_SelectedIndexChanged;
        cmbResident.SelectedIndexChanged += cmbResident_SelectedIndexChanged;

        txtAmount.TextChanged -= txtAmount_TextChanged;
        txtAmount.TextChanged += txtAmount_TextChanged;

        LoadTransactions();

        // Auto-fill from CurrentSession if present (non-fatal)
        try
        {
            // Preselect resident by ResidentID
            if (BrgyAQMS.Data.CurrentSession.ResidentID > 0)
            {
                try
                {
                    cmbResident.SelectedValue = BrgyAQMS.Data.CurrentSession.ResidentID;
                }
                catch
                {
                    for (int i = 0; i < cmbResident.Items.Count; i++)
                    {
                        if (cmbResident.Items[i] is BrgyAQMS.Models.Resident r && r.ResidentID == BrgyAQMS.Data.CurrentSession.ResidentID)
                        {
                            cmbResident.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }

            // Prefer ServiceID from session for exact match, fallback to ServiceName
            if (gunaServicePicker != null && gunaServicePicker.Items.Count > 0)
            {
                var selectedService = false;

                if (BrgyAQMS.Data.CurrentSession.ServiceID > 0)
                {
                    foreach (var item in gunaServicePicker.Items)
                    {
                        if (item is string sName && _serviceNameToId.TryGetValue(sName, out var sid) && sid == BrgyAQMS.Data.CurrentSession.ServiceID)
                        {
                            gunaServicePicker.SelectedItem = item;
                            try { GunaServicePicker_SelectedIndexChanged_Internal(gunaServicePicker, EventArgs.Empty); } catch { }
                            selectedService = true;
                            break;
                        }
                    }
                }

                if (!selectedService && !string.IsNullOrWhiteSpace(BrgyAQMS.Data.CurrentSession.ServiceName))
                {
                    var sessionService = BrgyAQMS.Data.CurrentSession.ServiceName;
                    for (int i = 0; i < gunaServicePicker.Items.Count; i++)
                    {
                        if (gunaServicePicker.Items[i] is string s && string.Equals(s, sessionService, StringComparison.OrdinalIgnoreCase))
                        {
                            gunaServicePicker.SelectedItem = s;
                            try { GunaServicePicker_SelectedIndexChanged_Internal(gunaServicePicker, EventArgs.Empty); } catch { }
                            break;
                        }
                    }
                }
            }
        }
        catch { }

        // Create and position the active session label inside gbProcess so it doesn't overlap the Appointment label
        try
        {
            if (lblActiveSession == null)
            {
                lblActiveSession = new Label();
                lblActiveSession.Dock = DockStyle.None;
                lblActiveSession.AutoSize = true;
                lblActiveSession.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                lblActiveSession.ForeColor = Color.FromArgb(27, 94, 32);
                lblActiveSession.TextAlign = ContentAlignment.MiddleLeft;
                // Position above cmbResident within gbProcess's client area
                var x = cmbResident.Left;
                var y = cmbResident.Top - gbProcess.Top - 28;
                if (y < 4) y = 4;
                lblActiveSession.Location = new Point(x, y);
                // Prevent the label from exceeding the card width
                lblActiveSession.MaximumSize = new Size(Math.Max(0, gbProcess.Width - 20), 0);
                lblActiveSession.Visible = false;
                // Ensure it's added to gbProcess controls so it stays within the card
                if (!gbProcess.Controls.Contains(lblActiveSession)) gbProcess.Controls.Add(lblActiveSession);
                lblActiveSession.BringToFront();
            }

            if (BrgyAQMS.Data.CurrentSession.ResidentID > 0)
            {
                lblActiveSession.Text = $"🟢 Serving from Queue: {BrgyAQMS.Data.CurrentSession.ResidentName} — {BrgyAQMS.Data.CurrentSession.ServiceName}";
                lblActiveSession.Visible = true;
            }
            else
            {
                lblActiveSession.Visible = false;
            }
        }
        catch { }

        UpdatePaymentPanelVisibility();
        UpdateChangeDisplay();
        UpdateWalletInstructionLabel();
    }

    private void CmbService_SelectedIndexChanged_Internal(object? sender, EventArgs e)
    {
        if (sender is not ComboBox cmb) return;
        var sel = cmb.SelectedItem as string ?? string.Empty;
        if (string.IsNullOrWhiteSpace(sel)) return;
        if (sel.StartsWith("---") && sel.EndsWith("---"))
        {
            // reset selection on header click
            cmb.SelectedIndex = -1;
            return;
        }

        // if the selected item maps to a known service, prefill the amount
        if (_serviceNameToId.TryGetValue(sel, out var sid))
        {
            var svc = DatabaseManager.Instance.FetchServices().FirstOrDefault(s => s.ServiceID == sid);
            if (svc != null)
            {
                txtAmount.Text = svc.Fee.ToString("F2");
            }
        }

        UpdatePaymentPanelVisibility();
    }

    private void GunaServicePicker_SelectedIndexChanged_Internal(object? sender, EventArgs e)
    {
        if (sender is not Guna2ComboBox picker) return;
        var sel = picker.SelectedItem as string ?? string.Empty;
        if (string.IsNullOrWhiteSpace(sel)) return;
        // treat any header-like entry starting with '-' as non-selectable
        if (sel.StartsWith("-"))
        {
            picker.SelectedIndex = -1;
            return;
        }

        if (_serviceNameToId.TryGetValue(sel, out var sid))
        {
            var svc = DatabaseManager.Instance.FetchServices().FirstOrDefault(s => s.ServiceID == sid);
            if (svc != null)
            {
                txtAmount.Text = svc.Fee.ToString("F2");
            }

            // Attempt to keep legacy combo in sync (hidden)
            try
            {
                for (int i = 0; i < cmbService.Items.Count; i++)
                {
                    if (cmbService.Items[i] is BrgyAQMS.Models.Service s && string.Equals(s.ServiceName, sel, StringComparison.OrdinalIgnoreCase))
                    {
                        cmbService.SelectedIndex = i;
                        return;
                    }
                }
                cmbService.SelectedIndex = -1;
            }
            catch { }
        }

        UpdatePaymentPanelVisibility();
    }

    private void gunaServicePicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (sender is not Guna2ComboBox picker) return;
        var sel = picker.SelectedItem as string ?? string.Empty;
        if (string.IsNullOrWhiteSpace(sel)) return;
        if (sel.StartsWith("-"))
        {
            picker.SelectedIndex = -1;
            return;
        }

        UpdatePaymentPanelVisibility();
    }

    private void InitializePaymentModePanel()
    {
        if (tabPaymentMode == null)
        {
            return;
        }

        tabPaymentMode.SelectedIndex = 0;
        tabPaymentMode.SelectedIndexChanged -= tabPaymentMode_SelectedIndexChanged;
        tabPaymentMode.SelectedIndexChanged += tabPaymentMode_SelectedIndexChanged;

        nudAmountTendered.ValueChanged -= nudAmountTendered_ValueChanged;
        nudAmountTendered.ValueChanged += nudAmountTendered_ValueChanged;

        if (cmbBankName.Items.Count == 0)
        {
            cmbBankName.Items.AddRange(new object[]
            {
                "BDO",
                "BPI",
                "UnionBank",
                "Metrobank",
                "Landbank",
                "Other"
            });
        }

        cmbBankName.SelectedIndex = 0;
        pnlPaymentMethod.Visible = false;
        pbWalletQr.Click -= pbWalletQr_Click;
        pbWalletQr.Click += pbWalletQr_Click;

        ConfigureWalletQrImage();

        // Fallback styling for standard WinForms TabControl.
        tabPaymentMode.Appearance = TabAppearance.Normal;
        tabPaymentMode.SizeMode = TabSizeMode.Fixed;
        tabPaymentMode.ItemSize = new Size(170, 28);
    }

    private void ConfigureWalletQrImage()
    {
        if (pbWalletQr == null)
        {
            return;
        }

        pbWalletQr.SizeMode = PictureBoxSizeMode.Zoom;

        var qrImage = LoadRealWalletQrImage()
            ?? CreateWalletQrPlaceholder(pbWalletQr.Width, pbWalletQr.Height);

        pbWalletQr.Image = qrImage;
    }

    private Image? LoadRealWalletQrImage()
    {
        return ResourceLoader.Load("gcash_maya_qr.jfif")
            ?? ResourceLoader.Load("gcash_maya_qr.png")
            ?? ResourceLoader.Load("payment_qr.png")
            ?? ResourceLoader.Load("gcash_qr.png")
            ?? ResourceLoader.Load("maya_qr.png");
    }

    private static Image CreateWalletQrPlaceholder(int width, int height)
    {
        var w = Math.Max(64, width);
        var h = Math.Max(64, height);
        var bmp = new Bitmap(w, h);

        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.White);

        using (var borderPen = new Pen(Color.FromArgb(210, 220, 236), 1f))
        {
            g.DrawRectangle(borderPen, 0, 0, w - 1, h - 1);
        }

        var cell = Math.Max(3, Math.Min(w, h) / 18);
        using (var brush = new SolidBrush(Color.FromArgb(25, 42, 86)))
        {
            for (var y = 0; y < h; y += cell)
            {
                for (var x = 0; x < w; x += cell)
                {
                    var hash = ((x / cell) * 31) ^ ((y / cell) * 17);
                    if ((hash & 3) == 0)
                    {
                        g.FillRectangle(brush, x, y, cell - 1, cell - 1);
                    }
                }
            }
        }

        using var textBg = new SolidBrush(Color.FromArgb(230, 255, 255, 255));
        g.FillRectangle(textBg, 4, h - 20, w - 8, 16);
        using var textBrush = new SolidBrush(Color.FromArgb(0, 53, 128));
        using var textFont = new Font("Segoe UI", 7f, FontStyle.Bold);
        g.DrawString("QR Placeholder", textFont, textBrush, new PointF(8, h - 18));

        return bmp;
    }

    private bool HasValidResidentSelection()
    {
        if (!cmbResident.Enabled || cmbResident.SelectedValue == null)
        {
            return false;
        }

        if (cmbResident.SelectedValue is int residentId)
        {
            return residentId > 0;
        }

        return int.TryParse(cmbResident.SelectedValue.ToString(), out var parsedResidentId) && parsedResidentId > 0;
    }

    private bool HasValidServiceSelection()
    {
        if (gunaServicePicker != null && gunaServicePicker.Visible)
        {
            if (gunaServicePicker.SelectedItem is not string gsel || string.IsNullOrWhiteSpace(gsel))
            {
                return false;
            }

            return !gsel.StartsWith("---") && !gsel.StartsWith("-");
        }

        if (cmbService.SelectedItem is not string ssel || string.IsNullOrWhiteSpace(ssel))
        {
            return false;
        }

        return !ssel.StartsWith("---");
    }

    private void UpdatePaymentPanelVisibility()
    {
        if (pnlPaymentMethod == null)
        {
            return;
        }

        var isReadyForPayment = HasValidResidentSelection() && HasValidServiceSelection();
        pnlPaymentMethod.Visible = isReadyForPayment;
        btnProcess.Enabled = isReadyForPayment;
    }

    private void UpdateSelectedPaymentMode()
    {
        if (tabPaymentMode?.SelectedTab == tabCash)
        {
            _selectedPaymentMode = PaymentMode.Cash;
        }
        else if (tabPaymentMode?.SelectedTab == tabWallet)
        {
            _selectedPaymentMode = PaymentMode.GCash;
        }
        else if (tabPaymentMode?.SelectedTab == tabOnlineBanking)
        {
            _selectedPaymentMode = PaymentMode.OnlineBanking;
        }
    }

    private void UpdateChangeDisplay()
    {
        if (lblChangeValue == null)
        {
            return;
        }

        if (!decimal.TryParse(txtAmount.Text, out var dueAmount) || dueAmount < 0)
        {
            lblChangeValue.Text = "0.00";
            return;
        }

        var tendered = nudAmountTendered.Value;
        var delta = tendered - dueAmount;
        lblChangeValue.Text = delta >= 0
            ? $"{delta:F2}"
            : $"Insufficient ({Math.Abs(delta):F2})";
    }

    private void UpdateWalletInstructionLabel()
    {
        if (lblWalletInstruction == null)
        {
            return;
        }

        if (!decimal.TryParse(txtAmount.Text, out var dueAmount) || dueAmount <= 0)
        {
            lblWalletInstruction.Text = "Scan to pay via GCash or Maya";
            return;
        }

        lblWalletInstruction.Text = $"Scan to pay via GCash or Maya (Amount: Php {dueAmount:F2})";
    }

    private bool TryGetDueAmount(out decimal dueAmount)
    {
        dueAmount = 0m;
        return decimal.TryParse(txtAmount.Text, out dueAmount) && dueAmount > 0;
    }

    private void RefreshWalletQrIfNeeded()
    {
        if (tabPaymentMode?.SelectedTab != tabWallet || pbWalletQr == null)
        {
            return;
        }

        if (TryGetDueAmount(out var dueAmount))
        {
            GenerateGCashQR(dueAmount);
        }
        else
        {
            ConfigureWalletQrImage();
        }
    }

    private void GenerateGCashQR(decimal amount)
    {
        if (pbWalletQr == null)
        {
            return;
        }

        try
        {
            pbWalletQr.SizeMode = PictureBoxSizeMode.Zoom;
            var oldImage = pbWalletQr.Image;
            pbWalletQr.Image = LoadRealWalletQrImage()
                ?? CreateWalletQrPlaceholder(pbWalletQr.Width, pbWalletQr.Height);
            oldImage?.Dispose();
        }
        catch
        {
            var oldImage = pbWalletQr.Image;
            pbWalletQr.Image = CreateWalletQrPlaceholder(pbWalletQr.Width, pbWalletQr.Height);
            oldImage?.Dispose();
        }
    }

    private void pbWalletQr_Click(object? sender, EventArgs e)
    {
        if (pbWalletQr?.Image == null)
        {
            return;
        }

        using var preview = new Form();
        preview.Text = "GCash / Maya QR Preview";
        preview.StartPosition = FormStartPosition.CenterParent;
        preview.FormBorderStyle = FormBorderStyle.FixedDialog;
        preview.MaximizeBox = false;
        preview.MinimizeBox = false;
        preview.ClientSize = new Size(460, 520);
        preview.BackColor = Color.White;

        var info = new Label
        {
            Dock = DockStyle.Top,
            Height = 56,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 53, 128),
            Text = "Scan this enlarged QR code.\nIf scan fails, increase phone distance and brightness."
        };

        var pic = new PictureBox
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = new Bitmap(pbWalletQr.Image)
        };

        var closeBtn = new Button
        {
            Dock = DockStyle.Bottom,
            Height = 40,
            Text = "Close",
            BackColor = Color.FromArgb(0, 53, 128),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        closeBtn.FlatAppearance.BorderSize = 0;
        closeBtn.Click += (_, _) => preview.Close();

        preview.Controls.Add(pic);
        preview.Controls.Add(closeBtn);
        preview.Controls.Add(info);
        preview.ShowDialog(this);
    }

    private void cmbResident_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdatePaymentPanelVisibility();
    }

    private void txtAmount_TextChanged(object? sender, EventArgs e)
    {
        UpdateChangeDisplay();
        UpdateWalletInstructionLabel();
        RefreshWalletQrIfNeeded();
    }

    private void tabPaymentMode_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateSelectedPaymentMode();
        RefreshWalletQrIfNeeded();
    }

    private void nudAmountTendered_ValueChanged(object? sender, EventArgs e)
    {
        UpdateChangeDisplay();
    }

    private void LoadTransactions()
    {
        SetLoadingState(true);
        try
        {
            dgvTransactions.Rows.Clear();
            var txns = DatabaseManager.Instance.FetchTransactionReportRows(
                _currentUser.Role == UserRole.Admin ? null : _barangayID,
                DateTime.Today.AddYears(-5),
                DateTime.Today.AddYears(5));

            lblStatus.Visible = false;

            foreach (var t in txns)
            {
                try
                {
                    var rowIndex = dgvTransactions.Rows.Add();
                    var row = dgvTransactions.Rows[rowIndex];
                    SetCellValueIfExists(row, "ID", t.TransactionID);
                    SetCellValueIfExists(row, "Resident", t.ResidentName);
                    SetCellValueIfExists(row, "Service", t.ServiceName);
                    SetCellValueIfExists(row, "Amount", $"₱{t.Amount:F2}");
                    SetCellValueIfExists(row, "Date", t.Date.ToString("MMM dd, hh:mm tt"));
                    SetCellValueIfExists(row, "Status", t.Status.ToUpperInvariant());
                    SetCellValueIfExists(row, "Action", "📋");
                }
                catch (Exception exRow)
                {
                    // continue on row errors but surface reason
                    lblStatus.Text = "Row error: " + exRow.Message;
                    lblStatus.Visible = true;
                }
            }

            dgvTransactions.Refresh();
            dgvTransactions.Visible = true;

            // if still no rows, surface DB LastError
            if (dgvTransactions.Rows.Count == 0)
            {
                var err = DatabaseManager.Instance.LastError;
                if (!string.IsNullOrWhiteSpace(err))
                {
                    lblStatus.Text = err;
                    lblStatus.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Load error: " + ex.Message;
            lblStatus.Visible = true;
        }
        finally
        {
            SetLoadingState(false);
        }
    }

    private void HandleDataChanged()
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        BeginInvoke(LoadTransactions);
    }

    private async void StartFadeIn()
    {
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

    private static void SetCellValueIfExists(DataGridViewRow row, string columnName, object? value)
    {
        if (row.DataGridView?.Columns.Contains(columnName) == true)
        {
            row.Cells[columnName].Value = value;
        }
    }

    private void btnProcess_Click(object sender, EventArgs e)
    {
        // Validate resident selection
        if (cmbResident.SelectedValue == null)
        {
            ToastNotification.Show("Select a resident.", ToastType.Error);
            return;
        }

        // Validate service selection: prefer grouped Guna picker when visible
        string? selectedServiceName = null;
        if (gunaServicePicker != null && gunaServicePicker.Visible)
        {
            if (gunaServicePicker.SelectedItem is not string gsel || string.IsNullOrWhiteSpace(gsel) || gsel.StartsWith("---"))
            {
                ToastNotification.Show("Select a valid service.", ToastType.Error);
                return;
            }

            selectedServiceName = gsel;
        }
        else
        {
            if (cmbService.SelectedItem == null)
            {
                ToastNotification.Show("Select a valid service.", ToastType.Error);
                return;
            }

            selectedServiceName = cmbService.SelectedItem as string;
        }

        if (!decimal.TryParse(txtAmount.Text, out var amount) || amount <= 0)
        {
            ToastNotification.Show("Enter a valid amount.", ToastType.Error);
            return;
        }

        if (!pnlPaymentMethod.Visible)
        {
            ToastNotification.Show("Select resident and service before processing payment.", ToastType.Error);
            return;
        }

        UpdateSelectedPaymentMode();

        if (_selectedPaymentMode == PaymentMode.Cash && nudAmountTendered.Value < amount)
        {
            ToastNotification.Show("Amount tendered is less than the amount due.", ToastType.Error);
            return;
        }

        if (_selectedPaymentMode == PaymentMode.OnlineBanking)
        {
            if (string.IsNullOrWhiteSpace(txtOnlineReference.Text))
            {
                ToastNotification.Show("Enter the online banking reference number.", ToastType.Error);
                return;
            }

            if (cmbBankName.SelectedIndex < 0)
            {
                ToastNotification.Show("Select a bank name.", ToastType.Error);
                return;
            }
        }

        // Parse resident id robustly
        int residentId;
        try
        {
            if (cmbResident.SelectedValue is int rv)
                residentId = rv;
            else if (!int.TryParse(cmbResident.SelectedValue?.ToString(), out residentId))
            {
                ToastNotification.Show("Select a valid resident.", ToastType.Error);
                return;
            }
        }
        catch (Exception ex)
        {
            ToastNotification.Show($"Resident selection error: {DatabaseManager.Instance.LastError ?? ex.Message}", ToastType.Error);
            return;
        }

        // Map selected service name to id
        int serviceId;
        if (string.IsNullOrWhiteSpace(selectedServiceName) || !_serviceNameToId.TryGetValue(selectedServiceName, out serviceId))
        {
            ToastNotification.Show($"Select a valid service. {DatabaseManager.Instance.LastError}", ToastType.Error);
            return;
        }
        // Validation: prevent duplicate pending requests for same resident and service
        try
        {
            if (DatabaseManager.Instance.HasPendingTransaction(residentId, serviceId))
            {
                try
                {
                    if (this.guna2MessageDialog1 != null)
                    {
                        guna2MessageDialog1.Caption = "Warning";
                        guna2MessageDialog1.Text = "Duplicate Request: This resident already has a pending transaction for this service.";
                        guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
                        guna2MessageDialog1.Show();
                    }
                    else
                    {
                        var dlg = new Guna2MessageDialog();
                        dlg.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                        dlg.Caption = "Warning";
                        dlg.Text = "Duplicate Request: This resident already has a pending transaction for this service.";
                        dlg.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
                        dlg.Show();
                    }
                }
                catch
                {
                    MessageBox.Show("Duplicate Request: This resident already has a pending transaction for this service.", "Duplicate Request", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                return;
            }
        }
        catch
        {
            MessageBox.Show("Could not verify existing requests. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;

        }

        var resident = cmbResident.SelectedItem as Resident;

        var txn = new Transaction
        {
            ResidentID = residentId,
            ServiceID = serviceId,
            BarangayID = _currentUser.Role == UserRole.Admin ? resident?.BarangayID ?? 0 : _barangayID,
            Date = DateTime.Now,
            Status = TransactionStatus.Pending,
            PaymentMode = _selectedPaymentMode,
            ReferenceNumber = _selectedPaymentMode == PaymentMode.OnlineBanking ? txtOnlineReference.Text.Trim() : string.Empty,
            Amount = amount,
            QueueLogID = BrgyAQMS.Data.CurrentSession.QueueID,
            ProcessedBy = _currentUser.UserID
        };

        if (DatabaseManager.Instance.ProcessTransaction(txn))
        {
            ToastNotification.Show("Payment processed successfully.", ToastType.Success);
            TryGenerateAndOpenReceipt(txn.TransactionID);
            try { if (lblActiveSession != null) lblActiveSession.Visible = false; } catch { }
            txtAmount.Clear();
            nudAmountTendered.Value = 0;
            txtOnlineReference.Clear();
            tabPaymentMode.SelectedTab = tabCash;

            // If this payment completes a checked-in appointment, mark it Completed
            if (BrgyAQMS.Data.CurrentSession.AppointmentID > 0)
                DatabaseManager.Instance.UpdateAppointmentStatus(
                    BrgyAQMS.Data.CurrentSession.AppointmentID,
                    AppointmentStatus.Completed);

            // Clear the session so next resident can be served
            BrgyAQMS.Data.CurrentSession.Clear();

            LoadTransactions();
        }
        else
        {
            var err = DatabaseManager.Instance.LastError;
            ToastNotification.Show($"Failed to process payment: {err}", ToastType.Error);
        }
    }

    private void btnRelease_Click(object sender, EventArgs e)
    {
        if (!TryGetSelectedTransactionId(out var id))
        {
            var errMsg = DatabaseManager.Instance.LastError ?? "Could not determine selected transaction ID.";
            ToastNotification.Show(errMsg, ToastType.Error);
            return;
        }

        var liveTxn = DatabaseManager.Instance.FetchTransactions(_barangayID)
            .FirstOrDefault(t => t.TransactionID == id);
        if (liveTxn != null && liveTxn.Status == TransactionStatus.Paid)
        {
            ToastNotification.Show("This transaction has already been paid.", ToastType.Warning);
            return;
        }
        if (liveTxn != null && liveTxn.Status == TransactionStatus.Rejected)
        {
            ToastNotification.Show("Cannot release a rejected transaction.", ToastType.Warning);
            return;
        }

        if (DatabaseManager.Instance.UpdateTransactionStatus(id, TransactionStatus.Paid))
        {
            ToastNotification.Show("Transaction marked as Paid.", ToastType.Success);
            TryGenerateAndOpenReceipt(id);
            LoadTransactions();
        }
        else
        {
            var err = DatabaseManager.Instance.LastError;
            ToastNotification.Show($"Failed to update transaction: {err}", ToastType.Error);
        }
    }

    private void btnReject_Click(object sender, EventArgs e)
    {
        if (!TryGetSelectedTransactionId(out var id))
        {
            var errMsg = DatabaseManager.Instance.LastError ?? "Could not determine selected transaction ID.";
            ToastNotification.Show(errMsg, ToastType.Error);
            return;
        }

        var liveTxnR = DatabaseManager.Instance.FetchTransactions(_barangayID)
            .FirstOrDefault(t => t.TransactionID == id);
        if (liveTxnR != null && liveTxnR.Status == TransactionStatus.Rejected)
        {
            ToastNotification.Show("This transaction has already been rejected.", ToastType.Warning);
            return;
        }
        if (liveTxnR != null && liveTxnR.Status == TransactionStatus.Paid)
        {
            ToastNotification.Show("Cannot reject an already paid transaction.", ToastType.Warning);
            return;
        }

        if (DatabaseManager.Instance.UpdateTransactionStatus(id, TransactionStatus.Rejected))
        {
            ToastNotification.Show("Transaction marked as Rejected.", ToastType.Error);
            LoadTransactions();
        }
        else
        {
            var err = DatabaseManager.Instance.LastError;
            ToastNotification.Show($"Failed to update transaction: {err}", ToastType.Error);
        }
    }

    private bool TryGetSelectedTransactionId(out int id)
    {
        id = 0;
        try
        {
            // Prefer SelectedRows
            if (dgvTransactions.SelectedRows.Count > 0)
            {
                var val = dgvTransactions.SelectedRows[0].Cells["ID"].Value;
                if (val != null && int.TryParse(val.ToString(), out id))
                    return true;
                // fallback to first cell
                val = dgvTransactions.SelectedRows[0].Cells.Count > 0 ? dgvTransactions.SelectedRows[0].Cells[0].Value : null;
                if (val != null && int.TryParse(val.ToString(), out id))
                    return true;
            }

            // Try CurrentRow
            if (dgvTransactions.CurrentRow != null)
            {
                var val = dgvTransactions.CurrentRow.Cells["ID"].Value;
                if (val != null && int.TryParse(val.ToString(), out id))
                    return true;
                val = dgvTransactions.CurrentRow.Cells.Count > 0 ? dgvTransactions.CurrentRow.Cells[0].Value : null;
                if (val != null && int.TryParse(val.ToString(), out id))
                    return true;
            }

            // Try SelectedCells
            if (dgvTransactions.SelectedCells.Count > 0)
            {
                var row = dgvTransactions.SelectedCells[0].OwningRow;
                if (row != null)
                {
                    var val = row.Cells["ID"].Value;
                    if (val != null && int.TryParse(val.ToString(), out id))
                        return true;
                    val = row.Cells.Count > 0 ? row.Cells[0].Value : null;
                    if (val != null && int.TryParse(val.ToString(), out id))
                        return true;
                }
            }
        }
        catch { }

        return false;
    }

    private void dgvTransactions_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvTransactions.Columns[e.ColumnIndex].Name != "Status" || e.Value == null)
        {
            return;
        }
        // Keep cell alignment and font consistent; visual badge rendering is handled in CellPainting.
        e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

        var status = e.Value.ToString() ?? string.Empty;
        if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase) || string.Equals(status, "Paid", StringComparison.OrdinalIgnoreCase))
        {
            e.CellStyle.BackColor = Color.FromArgb(232, 245, 233);
            e.CellStyle.ForeColor = Color.FromArgb(27, 94, 32);
        }
        else if (string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase) || string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase))
        {
            e.CellStyle.BackColor = Color.FromArgb(245, 245, 245);
            e.CellStyle.ForeColor = Color.FromArgb(120, 120, 120);
        }
        else if (string.Equals(status, "CheckedIn", StringComparison.OrdinalIgnoreCase) || string.Equals(status, "Processing", StringComparison.OrdinalIgnoreCase))
        {
            e.CellStyle.BackColor = Color.FromArgb(232, 250, 238);
            e.CellStyle.ForeColor = Color.FromArgb(27, 94, 32);
        }
        else
        {
            e.CellStyle.BackColor = Color.FromArgb(255, 248, 225);
            e.CellStyle.ForeColor = Color.FromArgb(99, 56, 6);
        }
    }

    private void DgvTransactions_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        var col = dgvTransactions.Columns[e.ColumnIndex];
        if (!string.Equals(col.HeaderText, "STATUS", StringComparison.OrdinalIgnoreCase) && !string.Equals(col.Name, "Status", StringComparison.OrdinalIgnoreCase))
            return;

        e.Handled = true;
        e.PaintBackground(e.CellBounds, true);

        var status = e.Value?.ToString() ?? string.Empty;
        if (e.Graphics != null)
        {
            BadgeRenderer.DrawStatusBadge(e.Graphics, e.CellBounds, status, new Font("Segoe UI", 9f, FontStyle.Bold));
        }
    }

    private void SetLoadingState(bool isLoading)
    {
        if (isLoading)
        {
            lblLoading.Location = new Point(
                dgvTransactions.Left + (dgvTransactions.Width - lblLoading.Width) / 2,
                dgvTransactions.Top + (dgvTransactions.Height - lblLoading.Height) / 2);
        }

        lblLoading.Visible = isLoading;
        dgvTransactions.Visible = !isLoading;
    }

    private void btnPrintReceipt_Click(object sender, EventArgs e)
    {
        if (!TryGetSelectedTransactionId(out var id))
        {
            ToastNotification.Show("Select a transaction first.", ToastType.Error);
            return;
        }

        TryGenerateAndOpenReceipt(id);
    }

    private void TryGenerateAndOpenReceipt(int transactionId)
    {
        try
        {
            var txn = DatabaseManager.Instance
                .FetchTransactionReportRows(_currentUser.Role == UserRole.Admin ? null : _barangayID, DateTime.Today.AddYears(-5), DateTime.Today.AddYears(5))
                .FirstOrDefault(t => t.TransactionID == transactionId);

            if (txn == null)
            {
                ToastNotification.Show("Could not load transaction for receipt generation.", ToastType.Error);
                return;
            }

            var barangayName = ResolveBarangayName(txn);
            var staffName = ResolveStaffName();
            var receiptBytes = ReceiptService.GenerateReceipt(txn, barangayName, staffName);

            var filePath = Path.Combine(Path.GetTempPath(), $"Receipt_{txn.TransactionID}.pdf");
            File.WriteAllBytes(filePath, receiptBytes);

            Process.Start(new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true
            });

            ToastNotification.Show("Receipt opened.", ToastType.Success);
        }
        catch (Exception ex)
        {
            ToastNotification.Show($"Failed to generate receipt: {ex.Message}", ToastType.Error);
        }
    }

    private string ResolveBarangayName(TransactionReportRow txn)
    {
        if (!string.IsNullOrWhiteSpace(txn.BarangayName))
        {
            return txn.BarangayName;
        }

        if (_currentUser is Staff staff && !string.IsNullOrWhiteSpace(staff.AssignedBarangayName))
        {
            return staff.AssignedBarangayName;
        }

        var barangayId = txn.BarangayID > 0 ? txn.BarangayID : _barangayID;
        var barangay = DatabaseManager.Instance.FetchBarangays().FirstOrDefault(b => b.BarangayID == barangayId);
        return barangay?.Name ?? "Unknown Barangay";
    }

    private string ResolveStaffName()
    {
        if (!string.IsNullOrWhiteSpace(_currentUser.Username))
        {
            return _currentUser.Username;
        }

        return "System User";
    }

    private void gbProcess_Enter(object sender, EventArgs e)
    {

    }
}
