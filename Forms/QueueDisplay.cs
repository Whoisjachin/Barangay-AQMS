using BrgyAQMS.Models;
using BrgyAQMS.Helpers;
using BrgyAQMS.Data;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using Guna.UI2.WinForms;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace BrgyAQMS.Forms;

public partial class QueueDisplay : Form
{
    private readonly QueueManager _queue;
    private readonly string _barangayName;
    private readonly int _barangayID;

    public QueueDisplay(int barangayID, string barangayName)
    {
        InitializeComponent();
        // Defensive assignment: allow fallback for admin/no-id cases
        int effectiveBarangayId = barangayID;
        string effectiveBarangayName = barangayName;

        if (effectiveBarangayId <= 0)
        {
            // Try to pick the first barangay from the database (admin fallback)
            try
            {
                var b = DatabaseManager.Instance.FetchBarangays().FirstOrDefault();
                if (b != null)
                {
                    effectiveBarangayId = b.BarangayID;
                    effectiveBarangayName = b.Name;
                }
            }
            catch { /* ignore and fall through to error handling below */ }
        }

        _barangayID = effectiveBarangayId;
        _barangayName = effectiveBarangayName;
        _queue = QueueManager.GetInstance(_barangayID);

        // If still invalid, show an error and close to prevent null barangay usage
        if (_barangayID <= 0)
        {
            MessageBox.Show("Error: Invalid Barangay ID detected. Please re-login.", "Invalid State", MessageBoxButtons.OK, MessageBoxIcon.Error);
            this.Close();
            return;
        }
        ConfigureVisuals();
        Load += QueueDisplay_Load;
    }

    private void ConfigureVisuals()
    {
        // Modern Dark Theme Configuration
        this.BackColor = Color.FromArgb(13, 27, 42);
        try
        {
            // Add Serve button programmatically
            var btnServe = new Guna2Button
            {
                Name = "btnServe",
                Text = "SERVE",
                FillColor = ColorTranslator.FromHtml("#0D1B2A"),
                ForeColor = Color.White,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Dock = DockStyle.Fill
            };
            btnServe.Click += async (s, e) =>
            {
                try
                {
                    if (BrgyAQMS.Data.CurrentSession.QueueID <= 0)
                    {
                        ToastNotification.Show("No queued session selected. Please Check-In an appointment first.", ToastType.Error);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(BrgyAQMS.Data.CurrentSession.ResidentName))
                    {
                        ToastNotification.Show("No resident checked in. Please use Check-In first.", ToastType.Error);
                        return;
                    }

                    if (BrgyAQMS.Data.CurrentSession.BarangayID != _barangayID)
                    {
                        ToastNotification.Show("Session mismatch. Please Check-In a resident for this barangay first.", ToastType.Error);
                        return;
                    }

                    var ok = DatabaseManager.Instance.UpdateQueueStatus(BrgyAQMS.Data.CurrentSession.QueueID, "Processing");
                    if (!ok)
                    {
                        ToastNotification.Show("Failed to update queue status.", ToastType.Error);
                        return;
                    }

                    // Refresh display to reflect active session (green queue number)
                    try { RefreshDisplay(); } catch { }

                    // Show serving info as a tooltip on the queue number for staff context
                    try
                    {
                        var servingText = $"Now serving: {BrgyAQMS.Data.CurrentSession.ResidentName} — {BrgyAQMS.Data.CurrentSession.ServiceName}";
                        try
                        {
                            var tt = new System.Windows.Forms.ToolTip();
                            tt.SetToolTip(lblQueueNumber, servingText);
                        }
                        catch { /* ignore tooltip failures */ }
                    }
                    catch { }

                    // Navigate to TransactionForm via MainDashboard's nav button
                  var main = Application.OpenForms.OfType<MainDashboard>()
                  .FirstOrDefault(m => m.Visible); if (main != null)
{
    var btn = main.Controls.Find("btnNavTransactions", true).FirstOrDefault() as Guna2Button;
    if (btn != null) btn.PerformClick();
}
                }
                catch (Exception ex)
                {
                    ToastNotification.Show("Serve failed: " + ex.Message, ToastType.Error);
                }
            };

            try { tlpCenter.Controls.Add(btnServe, 0, 6); } catch { /* ignore layout collisions */ }
        }
        catch { }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        // Use solid dark background instead of gradient
        using var brush = new SolidBrush(Color.FromArgb(13, 27, 42));
        e.Graphics.FillRectangle(brush, 0, 0, Width, Height);
    }

    private void QueueDisplay_Load(object? sender, EventArgs e)
    {
        int savedCount = DatabaseManager.Instance.GetOrCreateQueueNumber(_barangayID);
        _queue.SetCurrent(savedCount);

        lblBarangayName.Text = _barangayName;
        lblDate.Text = DateTime.Today.ToString("dddd, MMMM dd, yyyy");

        RefreshDisplay();
        this.Invalidate();
    }

    private void RefreshDisplay()
    {
        var formattedQueue = GetFormattedQueueNumber();
        lblQueueNumber.Text = formattedQueue;
        lblTicketQueue.Text = formattedQueue;
        lblTotal.Text = $"Total served: {_queue.CurrentNumber}";
        try
        {
            int liveNumber = DatabaseManager.Instance.GetOrCreateQueueNumber(_barangayID);
            if (liveNumber != _queue.CurrentNumber)
            {
                _queue.SetCurrent(liveNumber);
                formattedQueue = GetFormattedQueueNumber();
                lblQueueNumber.Text = formattedQueue;
                lblTicketQueue.Text = formattedQueue;
                lblTotal.Text = $"Total served: {liveNumber}";
            }
        }
        catch { }
        try
        {
            // If a session is active and linked to an appointment, emphasize the number in green
            if (BrgyAQMS.Data.CurrentSession.QueueID > 0 && BrgyAQMS.Data.CurrentSession.AppointmentID > 0)
            {
                lblQueueNumber.ForeColor = Color.FromArgb(76, 175, 80);
            }
            else
            {
                lblQueueNumber.ForeColor = Color.White;
            }
        }
        catch { }
    }

    private async void btnNext_Click(object sender, EventArgs e)
    {
        // Guard: don't create a new queue entry when a session is already active
        if (BrgyAQMS.Data.CurrentSession.QueueID > 0 && BrgyAQMS.Data.CurrentSession.ResidentID > 0)
        {
            ToastNotification.Show(
                "A resident is already checked in. Press SERVE to proceed, " +
                "or Reset Queue to start over.",
                ToastType.Warning);
            return;
        }

        _queue.GenerateNext();

        // Defensive check: ensure this view was constructed with a valid barangay id
        if (_barangayID <= 0)
        {
            MessageBox.Show("Error: Invalid Barangay ID detected. Cannot create queue entry.", "Invalid State", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Attach current session appointment if present
        var apptId = BrgyAQMS.Data.CurrentSession.AppointmentID;

        // Attempt to insert and capture the new log id for session linkage
        var logId = DatabaseManager.Instance.InsertQueueEntryGetId(_barangayID, _queue.CurrentNumber, apptId);
        if (logId > 0)
        {
            BrgyAQMS.Data.CurrentSession.QueueID = logId;
            // Ensure walk-in queue entries have the correct barangay in session
            BrgyAQMS.Data.CurrentSession.BarangayID = _barangayID;
        }
        else
        {
            // Fallback: try boolean insert (older schemas) and surface error details
            var ok = DatabaseManager.Instance.InsertQueueEntry(_barangayID, _queue.CurrentNumber, apptId);
            if (!ok)
            {
                var err = DatabaseManager.Instance.LastError;
                ToastNotification.Show(string.IsNullOrWhiteSpace(err) ? "Failed to create queue entry." : "Failed to create queue entry: " + err, ToastType.Error);
                return;
            }

            // If we couldn't obtain the new id, leave QueueID as-is but inform user to run migration
            ToastNotification.Show("Queue entry created but could not determine its ID. Run the migration script to enable session linking.", ToastType.Warning);
            // Do not continue — we don't have a valid QueueID to link the session to
            return;
        }

        if (apptId > 0)
        {
            // mark appointment as CheckedIn
            try { DatabaseManager.Instance.UpdateAppointmentStatus(apptId, "CheckedIn"); } catch { }
        }

        RefreshDisplay();
        try
        {
            btnPrintTicket_Click(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            ToastNotification.Show("Ticket print failed: " + ex.Message, ToastType.Warning);
        }
        await AnimateNumberFlash();
    }

    private async Task AnimateNumberFlash()
    {
        for (int i = 0; i < 3; i++)
        {
            lblQueueNumber.ForeColor = Color.FromArgb(255, 214, 0);
            await Task.Delay(100);
            lblQueueNumber.ForeColor = Color.White;
            await Task.Delay(80);
        }
    }

    private void btnReset_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Reset today's queue to 0?", "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _queue.ResetDaily();
            DatabaseManager.Instance.ResetTodayQueue(_barangayID);
            DatabaseManager.Instance.ClearStaleQueueEntriesToday(_barangayID);
            BrgyAQMS.Data.CurrentSession.Clear();
            RefreshDisplay();
        }
    }

    private void btnPrintTicket_Click(object sender, EventArgs e)
    {
        try
        {
            var ticketBytes = GenerateQueueTicketPdf();
            var queueCode = GetFormattedQueueNumber();
            var safeQueueCode = queueCode.Replace("-", string.Empty);
            var filePath = Path.Combine(Path.GetTempPath(), $"QueueTicket_{safeQueueCode}.pdf");

            File.WriteAllBytes(filePath, ticketBytes);
            Process.Start(new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true
            });

            ToastNotification.Show("Queue ticket generated and opened.", ToastType.Success);
        }
        catch (Exception ex)
        {
            ToastNotification.Show($"Failed to print queue ticket: {ex.Message}", ToastType.Error);
        }
    }

    private byte[] GenerateQueueTicketPdf()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

        var queueCode = GetFormattedQueueNumber();
        var issuedAt = DateTime.Now;
        var serviceName = string.IsNullOrWhiteSpace(CurrentSession.ServiceName)
            ? "General Service"
            : CurrentSession.ServiceName;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                // Approximate 80mm thermal width in points (80mm = 226.77pt)
                page.Size(226.77f, 420f);
                page.Margin(10);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Content().Column(column =>
                {
                    column.Spacing(6);

                    column.Item().AlignCenter().Text($"BARANGAY {_barangayName.ToUpperInvariant()}").Bold();
                    column.Item().AlignCenter().Text("QUEUE TICKET").FontSize(12).SemiBold();
                    column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                    column.Item().PaddingTop(4).AlignCenter().Text(queueCode).FontSize(34).Bold();

                    column.Item().Text($"Service: {serviceName}");
                    column.Item().Text($"Date Issued: {issuedAt:MMMM dd, yyyy}");
                    column.Item().Text($"Time Issued: {issuedAt:hh:mm tt}");

                    column.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    column.Item().PaddingTop(4).AlignCenter().Text("Please wait for your number to be called").FontSize(9);
                });
            });
        }).GeneratePdf();
    }

    private string GetFormattedQueueNumber()
    {
        return $"A-{_queue.CurrentNumber:D3}";
    }

    private void lblBarangayName_Click(object sender, EventArgs e)
    {

    }
}
