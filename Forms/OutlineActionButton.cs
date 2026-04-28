using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace BrgyAQMS.Forms;

public enum OutlineActionStyle
{
    Deactivate,
    Reactivate,
    DeleteAccount
}

public class OutlineActionButton : Button
{
    private bool _isHovered;
    private OutlineActionStyle _styleProfile = OutlineActionStyle.Deactivate;

    [DefaultValue(OutlineActionStyle.Deactivate)]
    public OutlineActionStyle StyleProfile
    {
        get => _styleProfile;
        set
        {
            if (_styleProfile == value)
            {
                return;
            }

            _styleProfile = value;
            ApplyProfileColors();
            Invalidate();
        }
    }

    public OutlineActionButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        UseVisualStyleBackColor = false;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        ApplyProfileColors();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _isHovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _isHovered = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var borderColor = GetProfileColor();
        var fillColor = _isHovered ? Color.FromArgb(26, borderColor) : Color.White;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = CreateRoundedRectPath(rect, 12);
        using var fillBrush = new SolidBrush(fillColor);
        using var borderPen = new Pen(borderColor, 1);

        pevent.Graphics.FillPath(fillBrush, path);
        pevent.Graphics.DrawPath(borderPen, path);

        TextRenderer.DrawText(
            pevent.Graphics,
            Text,
            Font,
            rect,
            borderColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    private void ApplyProfileColors()
    {
        ForeColor = GetProfileColor();
        BackColor = Color.White;
    }

    private Color GetProfileColor() => _styleProfile switch
    {
        OutlineActionStyle.Deactivate => UiTheme.ActionOrange,
        OutlineActionStyle.Reactivate => UiTheme.AccentBlue,
        OutlineActionStyle.DeleteAccount => UiTheme.ActionRed,
        _ => UiTheme.AccentBlue
    };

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

        var diameter = radius * 2;
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
