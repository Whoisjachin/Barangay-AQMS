using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace BrgyAQMS.Forms;

public class StaffAccountRowControl : UserControl
{
    private static readonly Color HoverColor = ColorTranslator.FromHtml("#334155");
    private static readonly Color ActiveColor = ColorTranslator.FromHtml("#10B981");
    private static readonly Color DeactivatedColor = ColorTranslator.FromHtml("#64748B");

    private readonly Label _lblUsername;
    private readonly Label _lblRole;
    private readonly Label _lblBarangay;
    private readonly Label _lblStatus;

    private bool _hovered;
    private string _statusText = "Deactivated";
    private string _username = "";
    private string _displayId = "";

    public StaffAccountRowControl()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);

        DoubleBuffered = true;
        BackColor = Color.Transparent;
        Height = 44;
        Margin = new Padding(0);
        Padding = new Padding(12, 10, 12, 10);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));

        _lblUsername = CreateCellLabel();
        _lblRole = CreateCellLabel();
        _lblBarangay = CreateCellLabel();

        var statusHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };

        _lblStatus = new Label
        {
            AutoSize = false,
            Height = 24,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            BackColor = DeactivatedColor,
            Text = _statusText
        };
        _lblStatus.Resize += (_, _) => ApplyRoundedRegion(_lblStatus, 12);

        statusHost.Controls.Add(_lblStatus);
        statusHost.Resize += (_, _) => PositionStatusLabel(statusHost);

        layout.Controls.Add(_lblUsername, 0, 0);
        layout.Controls.Add(_lblRole, 1, 0);
        layout.Controls.Add(_lblBarangay, 2, 0);
        layout.Controls.Add(statusHost, 3, 0);

        Controls.Add(layout);

        Username = "";
        DisplayId = "";
        Role = "";
        Barangay = "";
        Status = _statusText;

        WireHoverEvents(this);
    }

    [Category("Data")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue("")]
    public string Username
    {
        get => _username;
        set
        {
            _username = value;
            UpdateUsernameDisplay();
        }
    }

    [Category("Data")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue("")]
    public string DisplayId
    {
        get => _displayId;
        set
        {
            _displayId = value;
            UpdateUsernameDisplay();
        }
    }

    private void UpdateUsernameDisplay()
    {
        if (string.IsNullOrWhiteSpace(_displayId))
        {
            _lblUsername.Text = _username;
        }
        else
        {
            _lblUsername.Text = $"{_displayId}. {_username}";
        }
    }

    [Category("Data")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue("")]
    public string Role
    {
        get => _lblRole.Text;
        set => _lblRole.Text = value;
    }

    [Category("Data")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue("")]
    public string Barangay
    {
        get => _lblBarangay.Text;
        set => _lblBarangay.Text = value;
    }

    [Category("Data")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue("Deactivated")]
    public string Status
    {
        get => _statusText;
        set
        {
            _statusText = string.Equals(value, "Active", StringComparison.OrdinalIgnoreCase)
                ? "Active"
                : "Deactivated";

            _lblStatus.Text = _statusText;
            _lblStatus.BackColor = _statusText == "Active" ? ActiveColor : DeactivatedColor;
            ResizeStatusLabel();
        }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        SetHovered(true);
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        if (!ClientRectangle.Contains(PointToClient(Cursor.Position)))
        {
            SetHovered(false);
        }

        base.OnMouseLeave(e);
    }

    private static Label CreateCellLabel() => new()
    {
        Dock = DockStyle.Fill,
        AutoEllipsis = true,
        TextAlign = ContentAlignment.MiddleLeft,
        ForeColor = Color.White,
        BackColor = Color.Transparent,
        Font = new Font("Segoe UI", 9f, FontStyle.Regular),
        Margin = new Padding(0)
    };

    private void ResizeStatusLabel()
    {
        var textSize = TextRenderer.MeasureText(_lblStatus.Text, _lblStatus.Font);
        _lblStatus.Width = Math.Max(92, textSize.Width + 22);
        ApplyRoundedRegion(_lblStatus, 12);

        if (_lblStatus.Parent is Panel host)
        {
            PositionStatusLabel(host);
        }
    }

    private void PositionStatusLabel(Panel host)
    {
        _lblStatus.Top = Math.Max(0, (host.Height - _lblStatus.Height) / 2);
        _lblStatus.Left = Math.Max(0, host.Width - _lblStatus.Width);
    }

    private static void ApplyRoundedRegion(Control control, int radius)
    {
        if (control.Width <= 0 || control.Height <= 0)
        {
            return;
        }

        using var path = CreateRoundedRectPath(new Rectangle(0, 0, control.Width - 1, control.Height - 1), radius);
        control.Region?.Dispose();
        control.Region = new Region(path);
    }

    private static GraphicsPath CreateRoundedRectPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        if (rect.Width <= 0 || rect.Height <= 0)
        {
            return path;
        }

        radius = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2);
        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        var d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void SetHovered(bool hovered)
    {
        if (_hovered == hovered)
        {
            return;
        }

        _hovered = hovered;
        BackColor = hovered ? HoverColor : Color.Transparent;
    }

    private void WireHoverEvents(Control root)
    {
        root.MouseEnter += (_, _) => SetHovered(true);
        root.MouseLeave += (_, _) =>
        {
            if (!ClientRectangle.Contains(PointToClient(Cursor.Position)))
            {
                SetHovered(false);
            }
        };

        foreach (Control child in root.Controls)
        {
            WireHoverEvents(child);
        }
    }
}
