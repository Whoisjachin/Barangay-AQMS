using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BrgyAQMS.Helpers;

public static class BadgeRenderer
{
    public static void DrawStatusBadge(Graphics g, Rectangle cellBounds, string status, Font? font = null)
    {
        if (g is null)
            return;

        var statusText = status ?? string.Empty;
        font ??= new Font("Segoe UI", 9f, FontStyle.Bold);

        Color backColor;
        Color textColor = Color.White;

        if (statusText.Equals("PAID", StringComparison.OrdinalIgnoreCase) ||
            statusText.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
            statusText.Equals("RELEASED", StringComparison.OrdinalIgnoreCase))
        {
            backColor = Color.FromArgb(76, 175, 80); // green
        }
        else if (statusText.Equals("REJECTED", StringComparison.OrdinalIgnoreCase) ||
                 statusText.Equals("CANCELLED", StringComparison.OrdinalIgnoreCase) ||
                 statusText.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
        {
            backColor = Color.FromArgb(244, 67, 54); // red
        }
        else
        {
            // Pending / default
            backColor = Color.FromArgb(255, 193, 7); // amber
            textColor = Color.FromArgb(30, 30, 30);
        }

        // measure text
        var textSize = TextRenderer.MeasureText(g, statusText, font, new Size(cellBounds.Width, cellBounds.Height), TextFormatFlags.WordBreak);
        int padding = 10;
        int badgeWidth = Math.Min(cellBounds.Width - 12, Math.Max(72, textSize.Width + padding));
        int badgeHeight = Math.Min(cellBounds.Height - 8, 26);

        var badgeRect = new Rectangle(
            cellBounds.X + (cellBounds.Width - badgeWidth) / 2,
            cellBounds.Y + (cellBounds.Height - badgeHeight) / 2,
            badgeWidth,
            badgeHeight);

        using var path = CreateRoundedRectPath(badgeRect, badgeHeight / 2);
        using var fill = new SolidBrush(backColor);
        using var border = new Pen(Color.FromArgb(20, 0, 0, 0), 1f);

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.FillPath(fill, path);
        g.DrawPath(border, path);

        TextRenderer.DrawText(g, statusText, font, badgeRect, textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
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
}
