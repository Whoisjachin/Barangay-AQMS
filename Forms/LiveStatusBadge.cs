using System.Drawing.Drawing2D;

namespace BrgyAQMS.Forms;

public class LiveStatusBadge : UserControl
{
    private readonly System.Windows.Forms.Timer _animationTimer;
    private float _pulsePhase;

    public LiveStatusBadge()
    {
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        Size = new Size(64, 22);
        MinimumSize = new Size(56, 20);

        _animationTimer = new System.Windows.Forms.Timer
        {
            Interval = 40,
            Enabled = true
        };
        _animationTimer.Tick += (_, _) =>
        {
            _pulsePhase += 0.22f;
            if (_pulsePhase >= MathF.Tau)
            {
                _pulsePhase = 0f;
            }

            Invalidate();
        };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var center = new PointF(10f, Height / 2f);
        var pulse = (MathF.Sin(_pulsePhase) + 1f) / 2f;
        var pulseRadius = 6.5f + (pulse * 2.5f);
        var pulseAlpha = 24 + (int)(pulse * 70f);

        using var pulseBrush = new SolidBrush(Color.FromArgb(pulseAlpha, 34, 197, 94));
        e.Graphics.FillEllipse(
            pulseBrush,
            center.X - pulseRadius,
            center.Y - pulseRadius,
            pulseRadius * 2,
            pulseRadius * 2);

        const float coreRadius = 4f;
        using var coreBrush = new SolidBrush(Color.FromArgb(34, 197, 94));
        e.Graphics.FillEllipse(
            coreBrush,
            center.X - coreRadius,
            center.Y - coreRadius,
            coreRadius * 2,
            coreRadius * 2);

        using var textBrush = new SolidBrush(Color.FromArgb(107, 114, 128));
        using var textFont = new Font("Segoe UI", 8f, FontStyle.Bold);
        e.Graphics.DrawString("LIVE", textFont, textBrush, new PointF(20f, (Height - 14f) / 2f));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _animationTimer.Stop();
            _animationTimer.Dispose();
        }

        base.Dispose(disposing);
    }
}
