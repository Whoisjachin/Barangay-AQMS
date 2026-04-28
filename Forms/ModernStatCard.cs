using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace BrgyAQMS.Forms;

/// <summary>
/// ModernStatCard is a custom Panel-based control with rounded corners, 
/// optional shadow, and modern styling.
/// </summary>
public class ModernStatCard : Panel
{
    private int _borderRadius = 16;
    private Color _cardBackColor = Color.White;
    private bool _showShadow = true;
    private Color _borderColor = Color.FromArgb(220, 225, 235);

    public ModernStatCard()
    {
        _borderRadius = 16;
        _cardBackColor = Color.White;
        _showShadow = true;
        _borderColor = Color.FromArgb(220, 225, 235);

        BackColor = Color.Transparent;
        ForeColor = Color.FromArgb(30, 30, 50);
        DoubleBuffered = true;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        try
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
        }
        catch
        {
            // Silently fail if SetStyle doesn't work in this context
        }
    }

    /// <summary>
    /// Gets or sets the border radius (in pixels) for rounded corners.
    /// Default: 16
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(16)]
    public int BorderRadius
    {
        get => _borderRadius;
        set
        {
            if (_borderRadius != value)
            {
                _borderRadius = Math.Max(0, value);
                Invalidate();
            }
        }
    }

    /// <summary>
    /// Gets or sets the card background color.
    /// Default: Color.White
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color CardBackColor
    {
        get => _cardBackColor;
        set
        {
            if (_cardBackColor != value)
            {
                _cardBackColor = value;
                UpdateBorderColor();
                Invalidate();
            }
        }
    }

    /// <summary>
    /// Gets or sets whether to draw a subtle shadow effect.
    /// Default: true
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(true)]
    public bool ShowShadow
    {
        get => _showShadow;
        set
        {
            if (_showShadow != value)
            {
                _showShadow = value;
                Invalidate();
            }
        }
    }

    /// <summary>
    /// Gets or sets the border color.
    /// If set to Color.Empty, a darker shade of CardBackColor is auto-calculated.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            if (_borderColor != value)
            {
                _borderColor = value;
                Invalidate();
            }
        }
    }

    /// <summary>
    /// Auto-calculates a darker border color based on CardBackColor.
    /// </summary>
    private void UpdateBorderColor()
    {
        _borderColor = Color.FromArgb(
            Math.Max(0, _cardBackColor.R - 35),
            Math.Max(0, _cardBackColor.G - 35),
            Math.Max(0, _cardBackColor.B - 35));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width <= 1 || Height <= 1)
        {
            base.OnPaint(e);
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        if (_showShadow)
        {
            DrawShadow(e.Graphics);
        }

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = CreateRoundedRectPath(rect, _borderRadius);
        using var brush = new SolidBrush(_cardBackColor);
        using var pen = new Pen(_borderColor, 1);

        e.Graphics.FillPath(brush, path);
        e.Graphics.DrawPath(pen, path);

        base.OnPaint(e);
    }

    /// <summary>
    /// Draws a subtle shadow around the card.
    /// </summary>
    private void DrawShadow(Graphics g)
    {
        if (Width <= 10 || Height <= 10)
        {
            return;
        }

        // 4-step soft shadow (outer to inner): 20, 10, 5, 2 alpha
        var alphaSteps = new[] { 20, 10, 5, 2 };

        for (var i = 0; i < alphaSteps.Length; i++)
        {
            var inset = i + 1;
            var shadowRect = new Rectangle(
                inset,
                inset,
                Width - (inset * 2) - 1,
                Height - (inset * 2) - 1);

            if (shadowRect.Width <= 0 || shadowRect.Height <= 0)
            {
                continue;
            }

            using var shadowPath = CreateRoundedRectPath(shadowRect, 15);
            using var shadowPen = new Pen(Color.FromArgb(alphaSteps[i], 0, 0, 0), 1f);
            g.DrawPath(shadowPen, shadowPath);
        }
    }

    /// <summary>
    /// Creates a GraphicsPath with rounded corners.
    /// </summary>
    private static GraphicsPath CreateRoundedRectPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        if (rect.Width <= 0 || rect.Height <= 0)
        {
            return path;
        }

        radius = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2);
        var diameter = radius * 2;

        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }
}
