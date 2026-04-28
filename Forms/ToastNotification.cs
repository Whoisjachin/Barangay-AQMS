namespace BrgyAQMS.Forms;

public enum ToastType
{
    Success,
    Error,
    Warning
}

public class ToastNotification : Form
{
    private readonly System.Windows.Forms.Timer _slideTimer;
    private readonly System.Windows.Forms.Timer _closeTimer;
    private readonly int _targetLeft;

    public ToastNotification(string message, ToastType type)
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = Color.White;
        Size = new Size(360, 80);

        var area = Screen.PrimaryScreen?.WorkingArea ?? Screen.FromPoint(Cursor.Position).WorkingArea;
        var top = area.Bottom - Height - 16;
        var left = area.Right - Width - 16;
        _targetLeft = left;
        Location = new Point(area.Right + Width, top);

        var accentColor = type switch
        {
            ToastType.Success => Color.FromArgb(39, 174, 96),
            ToastType.Error => Color.FromArgb(220, 53, 69),
            _ => Color.FromArgb(243, 156, 18)
        };

        var iconText = type switch
        {
            ToastType.Success => "✓",
            ToastType.Error => "✗",
            _ => "⚠"
        };

        var borderPanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 4,
            BackColor = accentColor
        };

        var iconLabel = new Label
        {
            AutoSize = false,
            Text = iconText,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = accentColor,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(14, 22),
            Size = new Size(28, 28)
        };

        var messageLabel = new Label
        {
            AutoSize = false,
            Text = message,
            Font = new Font("Segoe UI", 10f),
            ForeColor = Color.FromArgb(45, 45, 45),
            Location = new Point(50, 18),
            Size = new Size(294, 44)
        };

        Controls.Add(borderPanel);
        Controls.Add(iconLabel);
        Controls.Add(messageLabel);

        _slideTimer = new System.Windows.Forms.Timer { Interval = 15 };
        _slideTimer.Tick += SlideTimer_Tick;

        _closeTimer = new System.Windows.Forms.Timer { Interval = 3000 };
        _closeTimer.Tick += CloseTimer_Tick;

        Shown += (_, _) =>
        {
            _slideTimer.Start();
            _closeTimer.Start();
        };

        FormClosed += (_, _) =>
        {
            _slideTimer.Stop();
            _closeTimer.Stop();
            _slideTimer.Dispose();
            _closeTimer.Dispose();
        };
    }

    public new static void Show(string message, ToastType type)
    {
        var toast = new ToastNotification(message, type);
        toast.Show();
    }

    private void SlideTimer_Tick(object? sender, EventArgs e)
    {
        Left -= 20;
        if (Left <= _targetLeft)
        {
            Left = _targetLeft;
            _slideTimer.Stop();
        }
    }

    private void CloseTimer_Tick(object? sender, EventArgs e)
    {
        _closeTimer.Stop();
        Close();
    }
}
