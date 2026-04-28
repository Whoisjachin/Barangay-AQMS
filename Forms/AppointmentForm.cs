using BrgyAQMS.Data;
using BrgyAQMS.Enums;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;
using Guna.UI2.WinForms;
using Guna.UI2.AnimatorNS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Drawing.Drawing2D;

namespace BrgyAQMS.Forms;

public partial class AppointmentForm : Form
{
    // Flatten and optionally filter the centralized ServiceCatalog for populating grouped lists or combo boxes.
    private static List<string> FlattenServicesForUi(string? search = null, bool includeCategoryHeaders = true)
    {
        var items = new List<string>();
        foreach (var kv in ServiceCatalog.ServicesByCategory)
        {
            var category = kv.Key;
            var services = string.IsNullOrWhiteSpace(search)
                ? kv.Value
                : kv.Value.Where(s => s.Contains(search ?? string.Empty, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!services.Any())
                continue;

            if (includeCategoryHeaders)
                items.Add($"[{category.ToUpper()}]");

            items.AddRange(services);
        }
        return items;
    }
    private readonly User _currentUser;
    private readonly int _barangayID;
    private readonly int? _prefillResidentId;
    // map service name -> id for quick lookup when using the grouped picker
    private Dictionary<string, int> _serviceNameToId = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    private TimeSpan _selectedSlot = TimeSpan.FromHours(8);
    private Button[] _slotButtons = Array.Empty<Button>();
    private List<Resident> _allResidents = new();
    private Resident? _selectedResident = null;

    public AppointmentForm(User currentUser, int barangayID, int? prefillResidentId = null)
    {
        InitializeComponent();
        lstResidentSuggestions.BringToFront();
        cmbResident.KeyUp += CmbResident_KeyUp;
        cmbResident.DropDown += CmbResident_DropDown;
        cmbResident.SelectedIndexChanged += CmbResident_SelectedIndexChanged;
        lstResidentSuggestions.Click += LstResidentSuggestions_Click;
        cmbResident.Leave += (_, _) =>
        {
            Task.Delay(200).ContinueWith(_ => BeginInvoke(() => lstResidentSuggestions.Visible = false));
        };
        Helpers.FormStyler.ApplyContentForm(this);
        BackColor = Color.FromArgb(244, 246, 249);
        gbSchedule.BackColor = Color.White;
        gbSchedule.ForeColor = Color.FromArgb(0, 53, 128);
        gbSchedule.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        ApplyInputStyles(this);
        ButtonStyler.Primary(btnSchedule);
        ButtonStyler.Danger(btnCancelAppt);
        ButtonStyler.Secondary(btnSearch);
        lblStatus.Visible = false;
        _currentUser = currentUser;
        _barangayID = barangayID;
        _prefillResidentId = prefillResidentId;
        DataGridViewStyler.Apply(dgvAppointments);
        // enable custom painting for status badges
        dgvAppointments.CellPainting += DgvAppointments_CellPainting;
        // add a Check-In button column if missing
        try
        {
            if (!dgvAppointments.Columns.Contains("colCheckIn"))
            {
                var btnCol = new System.Windows.Forms.DataGridViewButtonColumn()
                {
                    Name = "colCheckIn",
                    HeaderText = "Check-In",
                    Text = "Check-In",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat
                };
                dgvAppointments.Columns.Add(btnCol);
            }
        }
        catch { }
        dgvAppointments.CellContentClick += DgvAppointments_CellContentClick;
        Load += AppointmentForm_Load;
        pnlHeroBanner.Paint += PnlHeroBanner_Paint;
        gbSchedule.Paint += GBSchedule_Paint;
        // button hover transitions and destructive styling
        btnSchedule.MouseEnter += Btn_MouseEnter_Darken;
        btnSchedule.MouseLeave += Btn_MouseLeave_Reset;
        btnCancelAppt.MouseEnter += Btn_MouseEnter_Darken;
        btnCancelAppt.MouseLeave += Btn_MouseLeave_Reset;
        try
        {
            btnCancelAppt.FlatAppearance.BorderSize = 1;
            btnCancelAppt.FlatAppearance.BorderColor = Color.FromArgb(163, 45, 45);
        }
        catch { }
        try
        {
            // prefer Inter if available
            Font = new Font("Inter", 9f);
        }
        catch { /* fallback to default font if not found */ }
        Opacity = 0;
        Shown += (_, _) => StartFadeIn();
        DatabaseManager.Instance.DataChanged += HandleDataChanged;
        FormClosed += (_, _) => DatabaseManager.Instance.DataChanged -= HandleDataChanged;
        ApplyButtonTransitions(this);
        try { btnCancelAppt.Enabled = false; } catch { }
        try
        {
            dgvAppointments.SelectionChanged += (_, _) =>
            {
                try { btnCancelAppt.Enabled = dgvAppointments.SelectedRows.Count > 0; } catch { }
            };
        }
        catch { }
    }

    private void ApplyInputStyles(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            if (c is TextBox txt)
            {
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.Font = new Font("Segoe UI", 10f);
                try
                {
                    // Apply MaxLength based on naming conventions
                    var n = txt.Name ?? string.Empty;
                    if (n.IndexOf("Name", StringComparison.OrdinalIgnoreCase) >= 0)
                        txt.MaxLength = 100;
                    else if (n.IndexOf("Contact", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Phone", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        txt.MaxLength = 11;
                        txt.KeyPress -= TxtContact_KeyPress;
                        txt.KeyPress += TxtContact_KeyPress;
                    }
                    else if (n.IndexOf("Address", StringComparison.OrdinalIgnoreCase) >= 0)
                        txt.MaxLength = 150;
                    else if (n.IndexOf("Amount", StringComparison.OrdinalIgnoreCase) >= 0)
                        txt.MaxLength = 8;
                }
                catch { }
            }

            if (c is ComboBox cmb)
            {
                cmb.FlatStyle = FlatStyle.Flat;
                cmb.Font = new Font("Segoe UI", 10f);
                // consistent height for combo boxes
                cmb.Height = 32;
            }

            if (c.HasChildren)
            {
                ApplyInputStyles(c);
            }
        }
    }

    private void LstResidentSuggestions_Click(object sender, EventArgs e)
    {
        if (lstResidentSuggestions.SelectedItem is Resident selected)
        {
            _selectedResident = selected;
            try { cmbResident.KeyUp -= CmbResident_KeyUp; } catch { }
            try { cmbResident.SelectedValue = selected.ResidentID; } catch { try { cmbResident.Text = selected.Name; } catch { } }
            try { cmbResident.KeyUp += CmbResident_KeyUp; } catch { }
            lstResidentSuggestions.Visible = false;
        }
    }

    private void CmbResident_KeyUp(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Escape)
        {
            cmbResident.DroppedDown = false;
            return;
        }
        string term;
        try
        {
            term = cmbResident.Text ?? string.Empty;
        }
        catch
        {
            term = string.Empty;
        }

        var filtered = string.IsNullOrWhiteSpace(term)
            ? new List<Resident>(_allResidents)
            : _allResidents.Where(r => r.Name.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();

        int cursorPos = 0;
        try
        {
            cursorPos = Math.Min(cmbResident.SelectionStart, term.Length);
        }
        catch
        {
            cursorPos = term.Length;
        }

        cmbResident.DataSource = filtered;
        cmbResident.DisplayMember = "Name";
        cmbResident.ValueMember = "ResidentID";

        try
        {
            cmbResident.Text = term;
            cmbResident.SelectionStart = Math.Min(cursorPos, cmbResident.Text?.Length ?? 0);
            cmbResident.SelectionLength = 0;
        }
        catch { }

        try
        {
            cmbResident.DroppedDown = filtered.Count > 0;
        }
        catch { }

        Cursor = Cursors.Default;
    }

    private void CmbResident_DropDown(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(cmbResident.Text))
            {
                cmbResident.DataSource = new List<Resident>(_allResidents);
                cmbResident.DisplayMember = "Name";
                cmbResident.ValueMember = "ResidentID";
            }
        }
        catch { }
    }

    private void CmbResident_SelectedIndexChanged(object? sender, EventArgs e)
    {
        try
        {
            if (cmbResident.SelectedItem is Resident r)
            {
                _selectedResident = r;
                return;
            }

            if (cmbResident.SelectedValue is int id)
            {
                _selectedResident = _allResidents.FirstOrDefault(x => x.ResidentID == id);
            }
        }
        catch { }
    }

    private void TxtContact_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    private void Btn_MouseEnter_Darken(object? sender, EventArgs e)
    {
        if (sender is Button b)
        {
            try { b.BackColor = ControlPaint.Dark(b.BackColor); } catch { }
        }
    }

    private void Btn_MouseLeave_Reset(object? sender, EventArgs e)
    {
        // reset to designer colors by re-applying style
        if (sender == btnSchedule)
        {
            btnSchedule.BackColor = Color.FromArgb(0, 53, 128);
        }
        else if (sender == btnCancelAppt)
        {
            btnCancelAppt.BackColor = Color.White;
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

    private void GBSchedule_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Control c || e == null || e.Graphics == null)
            return;

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, c.Width - 1, c.Height - 1);
        using var fillBrush = new SolidBrush(Color.White);
        using var borderPen = new Pen(Color.FromArgb(230, 235, 240), 1f);
        using var path = CreateRoundedRectPath(rect, 10);
        e.Graphics.FillPath(fillBrush, path);
        e.Graphics.DrawPath(borderPen, path);
    }

    private void PnlHeroBanner_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel p)
            return;

        var rect = new Rectangle(0, 0, p.Width, p.Height);
        using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
            rect,
            Color.FromArgb(6, 32, 71),
            Color.FromArgb(0, 53, 128),
            90f);
        e.Graphics.FillRectangle(brush, rect);
    }

    private void DgvAppointments_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e == null || e.RowIndex < 0 || e.Graphics == null)
            return;

        var col = dgvAppointments.Columns[e.ColumnIndex];
        // identify Status column by header text
        if (!string.Equals(col.HeaderText, "Status", StringComparison.OrdinalIgnoreCase))
            return;

        e.Handled = true;
        e.PaintBackground(e.CellBounds, true);

        var status = e.Value?.ToString() ?? string.Empty;

        Color backColor = status switch
        {
            "Completed" => Color.FromArgb(76, 175, 80), // green
            "Cancelled" => Color.FromArgb(244, 67, 54), // red
            _ => Color.FromArgb(255, 193, 7) // amber for Pending/default
        };

        var textColor = Color.White;

        var badgePadding = 8;
        using var font = new Font("Segoe UI", 9f, FontStyle.Bold);
        var textSize = TextRenderer.MeasureText(status, font);
        var badgeWidth = Math.Min(e.CellBounds.Width - 12, textSize.Width + badgePadding * 2);
        var badgeHeight = Math.Min(e.CellBounds.Height - 8, 26);

        var badgeRect = new Rectangle(
            e.CellBounds.X + (e.CellBounds.Width - badgeWidth) / 2,
            e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2,
            badgeWidth,
            badgeHeight);

        using var path = CreateRoundedRectPath(badgeRect, badgeHeight / 2);
        using var fill = new SolidBrush(backColor);
        using var border = new Pen(Color.FromArgb(30, 30, 30, 30));
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(border, path);

        TextRenderer.DrawText(e.Graphics, status, font, badgeRect, textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        var searchTerm = txtSearch.Text.Trim().ToLower();
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            LoadAppointments();
            return;
        }

        LoadAppointments();

        foreach (DataGridViewRow row in dgvAppointments.Rows)
        {
            var residentName = Convert.ToString(row.Cells[1].Value) ?? string.Empty;
            row.Visible = residentName.ToLower().Contains(searchTerm);
        }

        var hasVisibleRows = dgvAppointments.Rows.Cast<DataGridViewRow>().Any(r => r.Visible);
        picEmptyState.Visible = !hasVisibleRows;
        if (!hasVisibleRows)
        {
            picEmptyState.Location = new Point(
                (dgvAppointments.Width - picEmptyState.Width) / 2 + dgvAppointments.Left,
                dgvAppointments.Top + 40);
        }
    }

    private void txtSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        btnSearch_Click(sender, EventArgs.Empty);
    }

    private void AppointmentForm_Load(object? sender, EventArgs e)
    {
        // Ensure DB schema supports service_id for appointments
        try
        {
            if (!DatabaseManager.Instance.EnsureAppointmentsServiceIdColumn())
            {
                var err = DatabaseManager.Instance.LastError;
                ToastNotification.Show($"Database migration failed: {err}", ToastType.Error);
                // continue ? UI will still work but inserts may fail
            }
        }
        catch { }

        _allResidents = _currentUser.Role == UserRole.Admin
            ? DatabaseManager.Instance.FetchResidents(null)
            : DatabaseManager.Instance.FetchResidents(_barangayID);

        cmbResident.DataSource = new List<Resident>(_allResidents);
        cmbResident.DisplayMember = "Name";
        cmbResident.ValueMember = "ResidentID";

        if (_prefillResidentId.HasValue && _allResidents.Any(r => r.ResidentID == _prefillResidentId.Value))
        {
            cmbResident.SelectedValue = _prefillResidentId.Value;
            _selectedResident = _allResidents.FirstOrDefault(r => r.ResidentID == _prefillResidentId.Value);
        }
        dtpDate.MinDate = DateTime.Today;
        RefreshSlotButtons();
        dtpDate.ValueChanged -= DtpDate_ValueChanged_RefreshSlots;
        dtpDate.ValueChanged += DtpDate_ValueChanged_RefreshSlots;
        gunaServicePicker.SelectedIndexChanged -= GunaServicePicker_SelectedIndexChanged_RefreshSlots;
        gunaServicePicker.SelectedIndexChanged += GunaServicePicker_SelectedIndexChanged_RefreshSlots;
        // Populate services from database (fallbacks to MockData when DB unavailable)
        var services = new List<Service> { new Service { ServiceID = 0, ServiceName = "-- Select service / document type --" } };
        try
        {
            services.AddRange(DatabaseManager.Instance.FetchServices());
        }
        catch
        {
            // ignore - FetchServices already falls back to mock data on error
        }

        // Instead of binding cmbService.DataSource (which would overwrite custom items),
        // populate the grouped picker (gunaServicePicker) and show it.
        try
        {
            _serviceNameToId = services.Where(s => s.ServiceID > 0)
                                      .ToDictionary(s => s.ServiceName, s => s.ServiceID, StringComparer.OrdinalIgnoreCase);

            gunaServicePicker.Items.Clear();
            foreach (var kv in ServiceCatalog.ServicesByCategory)
            {
                var header = $"--- {kv.Key.ToUpper()} ---";
                gunaServicePicker.Items.Add(header);
                foreach (var svcName in kv.Value)
                {
                    gunaServicePicker.Items.Add(svcName);
                }
            }

            // show grouped picker and align with the original combo location
            gunaServicePicker.Visible = true;
            gunaServicePicker.Location = cmbService.Location;
            gunaServicePicker.Size = cmbService.Size;
            gunaServicePicker.BringToFront();

            // Prevent header selection and map service names to IDs
            gunaServicePicker.SelectedIndexChanged -= GunaServicePicker_SelectedIndexChanged_Internal;
            gunaServicePicker.SelectedIndexChanged += GunaServicePicker_SelectedIndexChanged_Internal;
        }
        catch { }

        // tooltip explaining document types
        try
        {
            var tt = new ToolTip();
            tt.IsBalloon = false;
            tt.ToolTipTitle = "Service / Document Type";
            tt.SetToolTip(cmbService, "Select the type of barangay document or service required for this appointment (e.g. Clearance, Permit, Certification).");
        }
        catch { }

        // Icon assignments for buttons and labels. Each assignment is wrapped in its own try/catch
        // so a missing resource won't break form load.
        try
        {
            try { btnSchedule.Image = Helpers.ResourceLoader.Scale("appointment_calendar.png", 24, 24); } catch { }
            try { btnSchedule.ImageAlign = ContentAlignment.MiddleLeft; } catch { }
            try { btnSchedule.TextImageRelation = TextImageRelation.ImageBeforeText; } catch { }
            try { btnSchedule.Padding = new Padding(8, 0, 8, 0); } catch { }
        }
        catch { }

        // Removed btnComplete image assignments (button removed)

        try
        {
            try { btnCancelAppt.Image = Helpers.ResourceLoader.Scale("appointment_cancel.png", 24, 24); } catch { }
            try { btnCancelAppt.ImageAlign = ContentAlignment.MiddleLeft; } catch { }
            try { btnCancelAppt.TextImageRelation = TextImageRelation.ImageBeforeText; } catch { }
            try { btnCancelAppt.Padding = new Padding(8, 0, 8, 0); } catch { }
        }
        catch { }

        try
        {
            try { btnSearch.Image = Helpers.ResourceLoader.Scale("appointment_search.png", 24, 24); } catch { }
            try { btnSearch.ImageAlign = ContentAlignment.MiddleLeft; } catch { }
            try { btnSearch.TextImageRelation = TextImageRelation.ImageBeforeText; } catch { }
            try { btnSearch.Padding = new Padding(8, 0, 8, 0); } catch { }
        }
        catch { }

        try
        {
            // Designer control for the Resident label is `lblResident`.
            try { lblResident.Image = Helpers.ResourceLoader.Scale("appointment_resident_dropdown.png", 16, 16); } catch { }
            try { lblResident.ImageAlign = ContentAlignment.MiddleLeft; } catch { }
            try { lblResident.TextAlign = ContentAlignment.MiddleRight; } catch { }
        }
        catch { }

        try
        {
            // lblService exists in the designer; Labels do not support TextImageRelation, so only set image and alignment.
            try { lblService.Image = Helpers.ResourceLoader.Scale("appointment_service dropdown.png", 16, 16); } catch { }
            try { lblService.ImageAlign = ContentAlignment.MiddleLeft; } catch { }
            try { lblService.TextAlign = ContentAlignment.MiddleRight; } catch { }
        }
        catch { }

        // Hero banner (separate try/catch so banner load failure is non-fatal)
        try
        {
            try
            {
                picHeroBanner.Image = Helpers.ResourceLoader.Load("appointment_banner.png");
                picHeroBanner.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            catch { }
        }
        catch { }

        LoadAppointments();
        var img = Helpers.ResourceLoader.Scale(
            "Hero banner inside the Appointments form.png", 850, 90);
        if (img != null)
        {
            picHeroBanner.Image = img;
        }
        picEmptyState.Image = Helpers.ResourceLoader.Scale(
            "2. Empty State Illustration _ No Records Found.png", 200, 200);

        InitSlotButtons();
        RefreshSlotButtons();
    }

    private void LoadAppointments()
    {
        SetLoadingState(true);
        try
        {
            var appts = (_currentUser.Role == UserRole.Admin
                    ? DatabaseManager.Instance.FetchAppointments(null)
                    : DatabaseManager.Instance.FetchAppointments(_barangayID))
                .OrderByDescending(a => a.Date)
                .ToList();

            var residentNames = (_currentUser.Role == UserRole.Admin
                    ? DatabaseManager.Instance.FetchResidents(null)
                    : DatabaseManager.Instance.FetchResidents(_barangayID))
                .ToDictionary(r => r.ResidentID, r => r.Name);

            // Map numeric ServiceID to DocumentType name (enum)

            dgvAppointments.Rows.Clear();
            // build service lookup for human-readable names
            var serviceLookup = DatabaseManager.Instance.FetchServices().ToDictionary(s => s.ServiceID, s => s.ServiceName);
            foreach (var a in appts)
            {
                var residentName = residentNames.TryGetValue(a.ResidentID, out var name) ? name : string.Empty;
                var serviceName = serviceLookup.TryGetValue(a.ServiceID, out var sname) ? sname : string.Empty;
                dgvAppointments.Rows.Add(
                    a.AppointmentID,
                    residentName,
                    serviceName,
                    a.Date.ToString("MMM dd, yyyy"),
                    DateTime.Today.Add(a.Time).ToString("hh:mm tt"),
                    a.Status.ToString(),
                    a.BookingType,
                    a.Notes);
            }

            bool isEmpty = dgvAppointments.Rows.Count == 0;
            picEmptyState.Visible = isEmpty;
            if (isEmpty)
            {
                picEmptyState.Location = new Point(
                    (dgvAppointments.Width - picEmptyState.Width) / 2 + dgvAppointments.Left,
                    dgvAppointments.Top + 40);
            }
        }
        finally
        {
            SetLoadingState(false);
        }
    }

    private void btnSchedule_Click(object sender, EventArgs e)
    {
        if (_selectedResident == null)
        {
            ToastNotification.Show("Please select a resident.", ToastType.Error);
            return;
        }

        var selectedServiceId = GetEffectiveSelectedServiceId();
        if (!cmbService.Enabled || selectedServiceId <= 0)
        {
            ToastNotification.Show("Please select a service/document type.", ToastType.Error);
            return;
        }

        var residentId = _selectedResident.ResidentID;
        var resident = _selectedResident;

        var appt = new Appointment
        {
            ResidentID = residentId,
            ServiceID = selectedServiceId,
            BarangayID = _currentUser.Role == UserRole.Admin ? resident?.BarangayID ?? 0 : _barangayID,
            Date = dtpDate.Value.Date,
            Time = _selectedSlot,
            Notes = txtNotes.Text.Trim()
        };

        // Guard: when admin scheduling on behalf of a resident, ensure we resolved their barangay
        try
        {
            if (_currentUser.Role == UserRole.Admin && appt.BarangayID <= 0)
            {
                ToastNotification.Show("The barangay could not be determined for the selected resident.", ToastType.Error);
                return;
            }
        }
        catch { }

        // Prevent duplicate pending requests for the same resident + service (case-sensitive status)
        try
        {
            if (DatabaseManager.Instance.HasPendingAppointment(appt.ResidentID, appt.ServiceID))
            {
                try
                {
                    var dlg = new Guna2MessageDialog();
                    dlg.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                    dlg.Caption = "Duplicate Request";
                    dlg.Text = "Duplicate Request: This resident already has a pending appointment for this service.";
                    dlg.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
                    dlg.Show();
                }
                catch
                {
                    MessageBox.Show("Duplicate Request: This resident already has a pending appointment for this service.", "Duplicate Request", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                return;
            }
        }
        catch { }

        if (DatabaseManager.Instance.InsertAppointment(appt))
        {
            ToastNotification.Show("Appointment scheduled.", ToastType.Success);
            txtNotes.Clear();
            LoadAppointments();
        }
        else
        {
            var err = DatabaseManager.Instance.LastError;
            if (!string.IsNullOrWhiteSpace(err))
            {
                ToastNotification.Show($"Failed to schedule appointment: {err}", ToastType.Error);
            }
            else
            {
                ToastNotification.Show("Failed to schedule appointment.", ToastType.Error);
            }
        }
    }

    private void btnCancelAppt_Click(object sender, EventArgs e)
    {
        if (dgvAppointments.SelectedRows.Count == 0)
        {
            ToastNotification.Show("Select an appointment to cancel.", ToastType.Error);
            return;
        }

        int id = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells[0].Value);
        var appt = DatabaseManager.Instance.FetchAppointments(_barangayID).FirstOrDefault(a => a.AppointmentID == id);
        if (appt == null)
        {
            return;
        }

        // Guards: prevent cancelling when already Cancelled, Completed, or CheckedIn
        try
        {
            if (appt.Status == AppointmentStatus.Cancelled)
            {
                ToastNotification.Show("Appointment is already cancelled.", ToastType.Warning);
                return;
            }

            if (appt.Status == AppointmentStatus.Completed)
            {
                ToastNotification.Show("Appointment is already completed and cannot be cancelled.", ToastType.Error);
                return;
            }

            if (appt.Status == AppointmentStatus.CheckedIn)
            {
                ToastNotification.Show("Appointment is checked in — remove from queue first.", ToastType.Warning);
                return;
            }
        }
        catch { }

        appt.Cancel();
        DatabaseManager.Instance.UpdateAppointmentStatus(id, AppointmentStatus.Cancelled);
        ToastNotification.Show("Appointment cancelled.", ToastType.Warning);
        LoadAppointments();
    }

    private void DgvAppointments_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var col = dgvAppointments.Columns[e.ColumnIndex];
        if (col == null) return;

        if (string.Equals(col.Name, "colCheckIn", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                var row = dgvAppointments.Rows[e.RowIndex];
                var appointmentId = Convert.ToInt32(row.Cells[0].Value);
                var residentName = Convert.ToString(row.Cells[1].Value) ?? string.Empty;
                var serviceName = Convert.ToString(row.Cells[2].Value) ?? string.Empty;
                // Resolve appointment and prevent duplicate check-ins
                var appointment = DatabaseManager.Instance.FetchAppointments(_barangayID).FirstOrDefault(a => a.AppointmentID == appointmentId);
                if (appointment == null)
                {
                    ToastNotification.Show("Appointment not found.", ToastType.Error);
                    return;
                }

                // Guard: prevent re-check-in for already checked-in, completed, or cancelled appointments
                if (appointment.Status == AppointmentStatus.CheckedIn || appointment.Status == AppointmentStatus.Completed || appointment.Status == AppointmentStatus.Cancelled)
                {
                    ToastNotification.Show("Cannot check in a cancelled, completed, or already checked-in appointment.", ToastType.Warning);
                    return;
                }

                if (DatabaseManager.Instance.IsResidentAlreadyInQueue(appointment.ResidentID, appointment.ServiceID, _barangayID))
                {
                    // Use explicit Guna2Transition for a horizontal shake; fallback to async helper.
                    var transitioned = false;
                    try
                    {
                        var trans = new Guna2Transition();
                        try
                        {
                            trans.AnimationType = AnimationType.HorizSlide;
                        }
                        catch { }
                        try
                        {
                            // Show should animate the control; wrap in try because API can vary
                            trans.Show(gbSchedule);
                            transitioned = true;
                        }
                        catch { transitioned = false; }
                    }
                    catch { transitioned = false; }

                    if (!transitioned)
                    {
                        _ = BrgyAQMS.Helpers.FormValidationHelper.ShakeAsync(gbSchedule, amplitude: 10, cycles: 8, delayMs: 18);
                    }

                    try
                    {
                        var dlg = new Guna2MessageDialog();
                        dlg.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                        dlg.Caption = "Already In Queue";
                        dlg.Text = "Resident is already in queue.";
                        dlg.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
                        dlg.Show();
                    }
                    catch
                    {
                        MessageBox.Show("Resident is already in queue.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    return;
                }

                // Increment queue and insert queue entry (attach appointment id when available)
                var nextNumber = DatabaseManager.Instance.IncrementQueue(_barangayID);
                var queueId = DatabaseManager.Instance.InsertQueueEntryGetId(_barangayID, nextNumber, appointmentId);

                // Clear stale session before setting new one
                BrgyAQMS.Data.CurrentSession.Clear();
                // Preserve barangay context for this session (fix: Session Mismatch)
                BrgyAQMS.Data.CurrentSession.BarangayID = _barangayID;
                // Then set new session values
                BrgyAQMS.Data.CurrentSession.AppointmentID = appointmentId;
                BrgyAQMS.Data.CurrentSession.QueueID = queueId > 0 ? queueId : 0;
                BrgyAQMS.Data.CurrentSession.ResidentName = residentName;
                BrgyAQMS.Data.CurrentSession.ServiceName = serviceName;
                BrgyAQMS.Data.CurrentSession.ResidentID = appointment.ResidentID;
                BrgyAQMS.Data.CurrentSession.ServiceID = appointment.ServiceID;

                // Update appointment status to CheckedIn
                DatabaseManager.Instance.UpdateAppointmentStatus(appointmentId, AppointmentStatus.CheckedIn);

                ToastNotification.Show($"Checked in {residentName} as #{nextNumber}.", ToastType.Success);
                LoadAppointments();

                // Navigate to Queue tab automatically after check-in
                try
                {
                   var main = Application.OpenForms.OfType<MainDashboard>()
                   .FirstOrDefault(m => m.Visible);main?.SimulateButtonClick("queue");
                }
                catch { }

                // Disable Check-In button for this appointment row to prevent repeat clicks
                try
                {
                    foreach (DataGridViewRow r in dgvAppointments.Rows)
                    {
                        try
                        {
                            if (Convert.ToInt32(r.Cells[0].Value) == appointmentId)
                            {
                                if (dgvAppointments.Columns.Contains("colCheckIn"))
                                {
                                    r.Cells["colCheckIn"].Value = "✓ Done";
                                }
                                r.ReadOnly = false;
                                break;
                            }
                        }
                        catch { }
                    }
                }
                catch { }
            }
            catch (Exception ex)
            {
                ToastNotification.Show("Check-in failed: " + ex.Message, ToastType.Error);
            }
        }
    }

    // Return selected service id from a ComboBox that may be bound to Service objects
    // or to primitive values. Returns 0 when no valid selection.
    private static int GetSelectedServiceId(ComboBox cmb)
    {
        try
        {
            if (cmb.SelectedValue is int ival)
                return ival;

            if (cmb.SelectedItem is Service svc)
                return svc.ServiceID;

            // attempt to parse SelectedValue if it's boxed
            if (cmb.SelectedValue != null && int.TryParse(cmb.SelectedValue.ToString(), out var parsed))
                return parsed;
        }
        catch { }

        return 0;
    }

    private int GetEffectiveSelectedServiceId()
    {
        try
        {
            // Prefer grouped picker when visible
            if (gunaServicePicker != null && gunaServicePicker.Visible && gunaServicePicker.SelectedItem is string sel && !string.IsNullOrWhiteSpace(sel))
            {
                if (sel.StartsWith("---"))
                    return 0;

                if (_serviceNameToId.TryGetValue(sel, out var id))
                    return id;
            }

            // Fallback to legacy combo behavior
            return GetSelectedServiceId(cmbService);
        }
        catch { }

        return 0;
    }

    private void GunaServicePicker_SelectedIndexChanged_Internal(object? sender, EventArgs e)
    {
        if (sender is not Guna2ComboBox picker) return;
        var sel = picker.SelectedItem as string ?? string.Empty;
        if (string.IsNullOrWhiteSpace(sel)) return;
        if (sel.StartsWith("---") && sel.EndsWith("---"))
        {
            // reset selection on header click
            picker.SelectedIndex = -1;
            return;
        }

        // map name to id and set a fallback on the legacy combo for compatibility
        if (_serviceNameToId.TryGetValue(sel, out var sid))
        {
            try
            {
                // attempt to find the Service object in cmbService items and select it
                for (int i = 0; i < cmbService.Items.Count; i++)
                {
                    if (cmbService.Items[i] is Service s && string.Equals(s.ServiceName, sel, StringComparison.OrdinalIgnoreCase))
                    {
                        cmbService.SelectedIndex = i;
                        return;
                    }
                }

                // as fallback, clear the legacy combo selection and rely on GetEffectiveSelectedServiceId
                cmbService.SelectedIndex = -1;
            }
            catch { }
        }
    }

    private void DtpDate_ValueChanged_RefreshSlots(object? sender, EventArgs e)
    {
        RefreshSlotButtons();
    }

    private void GunaServicePicker_SelectedIndexChanged_RefreshSlots(object? sender, EventArgs e)
    {
        RefreshSlotButtons();
    }

    private void InitSlotButtons()
    {
        var existing = gbSchedule.Controls.Find("flpSlots", false).FirstOrDefault();
        if (existing is FlowLayoutPanel)
        {
            dtpTime.Visible = false;
            return;
        }

        var slots = new[] { "08:00 AM", "09:00 AM", "10:00 AM", "11:00 AM",
                            "01:00 PM", "02:00 PM", "03:00 PM", "04:00 PM" };

        var flp = new FlowLayoutPanel
        {
            Name = "flpSlots",
            AutoSize = false,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent,
            Location = dtpTime.Location
        };

        // Clamp width so the slot panel doesn't extend over other controls
        try
        {
            var avail = gbSchedule.ClientSize.Width - dtpTime.Location.X - 60; // right margin
            if (avail < 200) avail = 200;
            var desired = Math.Max(420, dtpTime.Width * 3);
            var finalWidth = Math.Max(98, Math.Min(avail, desired));
            flp.Size = new Size(finalWidth, 110);
        }
        catch
        {
            flp.Size = new Size(Math.Max(420, dtpTime.Width * 3), 110);
        }

        _slotButtons = new Button[slots.Length];
        for (int i = 0; i < slots.Length; i++)
        {
            var slotText = slots[i];
            var btn = new Button
            {
                Text = slotText,
                Size = new Size(98, 44),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Tag = slotText,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.Click += SlotButton_Click;
            _slotButtons[i] = btn;
            flp.Controls.Add(btn);
        }

        dtpTime.Visible = false;
        flp.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        gbSchedule.Controls.Add(flp);
        flp.BringToFront();
    }

    private void SlotButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        var slotStr = btn.Tag as string ?? string.Empty;
        if (DateTime.TryParseExact(slotStr, "hh:mm tt",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var parsed))
        {
            _selectedSlot = parsed.TimeOfDay;
            RefreshSlotButtons();
        }
    }

    private void RefreshSlotButtons()
    {
        if (_slotButtons.Length == 0) return;

        var serviceId = GetEffectiveSelectedServiceId();
        var date = dtpDate.Value.Date;

        Dictionary<TimeSpan, (int Booked, int Max)> availability = new();
        if (serviceId > 0)
            availability = DatabaseManager.Instance.GetSlotAvailability(_barangayID, serviceId, date);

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

    

    private void dgvAppointments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvAppointments.Columns[e.ColumnIndex].Name != "Status" || e.Value == null)
        {
            return;
        }

        var status = e.Value.ToString();
        if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase))
        {
            e.CellStyle.BackColor = Color.FromArgb(232, 245, 233);
            e.CellStyle.ForeColor = Color.FromArgb(27, 94, 32);
        }
        else if (string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase))
        {
            // Cancelled: muted gray
            e.CellStyle.BackColor = Color.FromArgb(245, 245, 245);
            e.CellStyle.ForeColor = Color.FromArgb(120, 120, 120);
        }
        else if (string.Equals(status, "CheckedIn", StringComparison.OrdinalIgnoreCase) || string.Equals(status, "Checked In", StringComparison.OrdinalIgnoreCase))
        {
            // Soft green for checked-in
            e.CellStyle.BackColor = Color.FromArgb(232, 250, 238);
            e.CellStyle.ForeColor = Color.FromArgb(27, 94, 32);
        }
        else
        {
            e.CellStyle.BackColor = Color.FromArgb(255, 248, 225);
            e.CellStyle.ForeColor = Color.FromArgb(99, 56, 6);
        }
    }

    private void SetLoadingState(bool isLoading)
    {
        if (isLoading)
        {
            lblLoading.Location = new Point(
                dgvAppointments.Left + (dgvAppointments.Width - lblLoading.Width) / 2,
                dgvAppointments.Top + (dgvAppointments.Height - lblLoading.Height) / 2);
        }

        lblLoading.Visible = isLoading;
        dgvAppointments.Visible = !isLoading;
    }

    private void HandleDataChanged()
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        BeginInvoke(LoadAppointments);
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

    private void gunaServicePicker_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    private void AppointmentForm_Load_1(object sender, EventArgs e)
    {

    }

    private void picHeroBanner_Click(object sender, EventArgs e)
    {

    }
}
