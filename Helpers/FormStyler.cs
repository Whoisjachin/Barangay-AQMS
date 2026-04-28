using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BrgyAQMS.Helpers;

public static class FormStyler
{
    private static readonly Color InputGroupBorder = ColorTranslator.FromHtml("#E2E8F0");
    private static readonly Color FlatInputBorder = ColorTranslator.FromHtml("#CBD5E1");
    private static readonly Color StatusActiveColor = ColorTranslator.FromHtml("#10B981");
    private static readonly Color StatusDeactivatedColor = ColorTranslator.FromHtml("#64748B");

    private const int EmSetMargins = 0x00D3;
    private const int EcLeftMargin = 0x0001;
    private const int EcRightMargin = 0x0002;

    public static void Apply(Form form)
    {
        form.BackColor = Color.FromArgb(244, 246, 249);
        ApplyContentForm(form);
    }

    public static void ApplyContentForm(Control control)
    {
        control.BackColor = Color.FromArgb(244, 246, 249);
        StyleChildren(control.Controls);
    }

    public static void StyleModernInputGroup(Panel panel, Label headerLabel, TextBox inputTextBox)
    {
        panel.BackColor = Color.White;

        headerLabel.ForeColor = Color.FromArgb(51, 65, 85);
        headerLabel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

        inputTextBox.BorderStyle = BorderStyle.None;
        inputTextBox.BackColor = Color.White;
        inputTextBox.Font = new Font("Segoe UI", 10f, FontStyle.Regular);

        panel.Paint -= ModernInputGroup_Paint;
        panel.Paint += ModernInputGroup_Paint;
        panel.Resize -= ModernInputGroup_Resize;
        panel.Resize += ModernInputGroup_Resize;

        ApplyInputGroupRegion(panel);
        panel.Invalidate();
    }

    public static void StyleStatusBadge(Label label, string status)
    {
        var isActive = status.Equals("Active", StringComparison.OrdinalIgnoreCase);

        label.AutoSize = false;
        label.Height = 24;
        label.MinimumSize = new Size(0, 24);
        label.Text = isActive ? "Active" : "Deactivated";
        label.TextAlign = ContentAlignment.MiddleCenter;
        label.ForeColor = Color.White;
        label.BackColor = isActive ? StatusActiveColor : StatusDeactivatedColor;

        try
        {
            label.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Regular);
        }
        catch
        {
            label.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        }

        var textSize = TextRenderer.MeasureText(label.Text, label.Font);
        label.Width = Math.Max(label.Width, textSize.Width + 20);

        label.Resize -= StatusBadge_Resize;
        label.Resize += StatusBadge_Resize;
        ApplyRoundedRegion(label, 12);
    }

    public static void StyleInputsInPanel(Panel targetPanel)
    {
        var controls = GetDescendants(targetPanel).ToList();
        foreach (var control in controls)
        {
            switch (control)
            {
                case TextBox textBox:
                    StyleTextBoxInput(textBox);
                    break;
                case ComboBox comboBox:
                    StyleComboBoxInput(comboBox);
                    break;
            }
        }
    }

    private static void StyleChildren(Control.ControlCollection controls)
    {
        foreach (Control c in controls)
        {
            if (c is GroupBox gb)
            {
                gb.BackColor = Color.White;
                gb.ForeColor = Color.FromArgb(0, 53, 128);
                gb.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                StyleChildren(gb.Controls);
            }
            else if (c is TextBox txt)
            {
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.Font = new Font("Segoe UI", 10f);
                txt.BackColor = Color.White;
            }
            else if (c is ComboBox cmb)
            {
                cmb.FlatStyle = FlatStyle.Flat;
                cmb.Font = new Font("Segoe UI", 10f);
                cmb.BackColor = Color.White;
            }
            else if (c is DateTimePicker dtp)
            {
                dtp.Font = new Font("Segoe UI", 10f);
                dtp.CalendarForeColor = Color.FromArgb(0, 53, 128);
            }
            else if (c is Panel pnl)
            {
                StyleChildren(pnl.Controls);
            }
        }
    }

    private static IEnumerable<Control> GetDescendants(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (var grandChild in GetDescendants(child))
            {
                yield return grandChild;
            }
        }
    }

    private static void StyleTextBoxInput(TextBox textBox)
    {
        textBox.BorderStyle = BorderStyle.None;
        textBox.BackColor = Color.White;
        textBox.Font = new Font("Segoe UI", 10f, FontStyle.Regular);

        try
        {
            SendMessage(textBox.Handle, EmSetMargins, EcLeftMargin | EcRightMargin, (8 << 16) | 8);
        }
        catch
        {
        }

        WrapInRoundedInputHost(textBox);
    }

    private static void StyleComboBoxInput(ComboBox comboBox)
    {
        comboBox.FlatStyle = FlatStyle.Flat;
        comboBox.BackColor = Color.White;
        comboBox.ForeColor = Color.FromArgb(30, 41, 59);
        comboBox.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        comboBox.DrawMode = DrawMode.OwnerDrawFixed;
        comboBox.ItemHeight = Math.Max(22, comboBox.ItemHeight);

        comboBox.DrawItem -= FlatComboBox_DrawItem;
        comboBox.DrawItem += FlatComboBox_DrawItem;

        WrapInRoundedInputHost(comboBox);
    }

    private static void WrapInRoundedInputHost(Control inputControl)
    {
        if (inputControl.Parent is Panel existingHost && Equals(existingHost.Tag, "rounded-input-host"))
        {
            existingHost.Padding = new Padding(8);
            existingHost.Paint -= RoundedInputHost_Paint;
            existingHost.Paint += RoundedInputHost_Paint;
            existingHost.Resize -= RoundedInputHost_Resize;
            existingHost.Resize += RoundedInputHost_Resize;
            ApplyRoundedRegion(existingHost, 10);
            existingHost.Invalidate();
            return;
        }

        var parent = inputControl.Parent;
        if (parent is null)
        {
            return;
        }

        var bounds = inputControl.Bounds;
        var dock = inputControl.Dock;
        var anchor = inputControl.Anchor;
        var margin = inputControl.Margin;
        var index = parent.Controls.GetChildIndex(inputControl);

        var host = new Panel
        {
            Tag = "rounded-input-host",
            BackColor = Color.White,
            Margin = margin,
            Padding = new Padding(8)
        };

        if (dock == DockStyle.None)
        {
            host.Bounds = bounds;
            host.Anchor = anchor;
        }
        else
        {
            host.Dock = dock;
        }

        host.Paint += RoundedInputHost_Paint;
        host.Resize += RoundedInputHost_Resize;

        parent.Controls.Add(host);
        parent.Controls.SetChildIndex(host, index);

        inputControl.Dock = DockStyle.Fill;
        inputControl.Margin = new Padding(0);
        host.Controls.Add(inputControl);

        ApplyRoundedRegion(host, 10);
        host.Invalidate();
    }

    private static void RoundedInputHost_Resize(object? sender, EventArgs e)
    {
        if (sender is Panel panel)
        {
            ApplyRoundedRegion(panel, 10);
            panel.Invalidate();
        }
    }

    private static void RoundedInputHost_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel || panel.Width <= 2 || panel.Height <= 2)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
        using var path = CreateRoundedRectangle(rect, 10);
        using var brush = new SolidBrush(Color.White);
        using var pen = new Pen(FlatInputBorder, 1);

        e.Graphics.FillPath(brush, path);
        e.Graphics.DrawPath(pen, path);
    }

    private static void FlatComboBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox comboBox)
        {
            return;
        }

        var renderBounds = e.Index >= 0 ? e.Bounds : comboBox.ClientRectangle;

        using var backBrush = new SolidBrush(Color.White);
        e.Graphics.FillRectangle(backBrush, renderBounds);

        var itemText = e.Index >= 0
            ? comboBox.GetItemText(comboBox.Items[e.Index])
            : comboBox.Text;

        var textRect = new Rectangle(renderBounds.X + 8, renderBounds.Y, Math.Max(0, renderBounds.Width - 30), renderBounds.Height);
        TextRenderer.DrawText(
            e.Graphics,
            itemText,
            comboBox.Font,
            textRect,
            Color.FromArgb(30, 41, 59),
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

        if (e.Index < 0)
        {
            var arrowCenterX = renderBounds.Right - 14;
            var arrowCenterY = renderBounds.Top + (renderBounds.Height / 2) + 1;
            var arrowPoints = new[]
            {
                new Point(arrowCenterX - 4, arrowCenterY - 2),
                new Point(arrowCenterX + 4, arrowCenterY - 2),
                new Point(arrowCenterX, arrowCenterY + 2)
            };

            using var arrowBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillPolygon(arrowBrush, arrowPoints);
        }

        if ((e.State & DrawItemState.Focus) == DrawItemState.Focus && e.Index >= 0)
        {
            e.DrawFocusRectangle();
        }
    }

    private static void StatusBadge_Resize(object? sender, EventArgs e)
    {
        if (sender is Label label)
        {
            ApplyRoundedRegion(label, 12);
        }
    }

    private static void ModernInputGroup_Resize(object? sender, EventArgs e)
    {
        if (sender is Panel panel)
        {
            ApplyInputGroupRegion(panel);
            panel.Invalidate();
        }
    }

    private static void ModernInputGroup_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel || panel.Width <= 2 || panel.Height <= 2)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var shadowRect = new Rectangle(1, 2, panel.Width - 3, panel.Height - 4);
        using (var shadowPath = CreateRoundedRectangle(shadowRect, 10))
        using (var shadowBrush = new SolidBrush(Color.FromArgb(20, 15, 23, 42)))
        {
            e.Graphics.FillPath(shadowBrush, shadowPath);
        }

        var cardRect = new Rectangle(0, 0, panel.Width - 2, panel.Height - 2);
        using var cardPath = CreateRoundedRectangle(cardRect, 10);
        using var cardBrush = new SolidBrush(Color.White);
        using var borderPen = new Pen(InputGroupBorder, 1);

        e.Graphics.FillPath(cardBrush, cardPath);
        e.Graphics.DrawPath(borderPen, cardPath);
    }

    private static void ApplyInputGroupRegion(Panel panel)
    {
        if (panel.Width <= 0 || panel.Height <= 0)
        {
            return;
        }

        ApplyRoundedRegion(panel, 10);
    }

    private static void ApplyRoundedRegion(Control control, int radius)
    {
        if (control.Width <= 0 || control.Height <= 0)
        {
            return;
        }

        using var path = CreateRoundedRectangle(new Rectangle(0, 0, control.Width - 1, control.Height - 1), radius);
        control.Region?.Dispose();
        control.Region = new Region(path);
    }

    private static GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        if (rect.Width <= 0 || rect.Height <= 0)
        {
            return path;
        }

        radius = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2);
        var diameter = radius * 2;

        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }

    /// <summary>
    /// Styles a TextBox for maximum readability with white background, dark text, and light border.
    /// </summary>
    public static void StyleTextBoxForReadability(TextBox textBox)
    {
        textBox.BackColor = Color.White;
        textBox.ForeColor = Color.FromArgb(51, 65, 85); // #334155 - readable dark gray
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
    }

    /// <summary>
    /// Styles a ComboBox for maximum readability with owner-drawn rendering for clear text display.
    /// </summary>
    public static void StyleComboBoxForReadability(ComboBox comboBox)
    {
        comboBox.BackColor = Color.White;
        comboBox.ForeColor = Color.FromArgb(51, 65, 85); // #334155 - readable dark gray
        comboBox.FlatStyle = FlatStyle.Flat;
        comboBox.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        comboBox.DrawMode = DrawMode.OwnerDrawFixed;
        comboBox.ItemHeight = Math.Max(22, comboBox.ItemHeight);

        comboBox.DrawItem -= ReadableComboBox_DrawItem;
        comboBox.DrawItem += ReadableComboBox_DrawItem;
    }

    private static void ReadableComboBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox comboBox)
        {
            return;
        }

        var renderBounds = e.Index >= 0 ? e.Bounds : comboBox.ClientRectangle;
        var textColor = Color.FromArgb(51, 65, 85); // #334155 - readable dark gray
        var selectedColor = Color.FromArgb(0, 53, 128); // Primary blue for selection
        var selectBrush = (e.State & DrawItemState.Selected) == DrawItemState.Selected 
            ? new SolidBrush(selectedColor) 
            : new SolidBrush(Color.White);

        try
        {
            e.Graphics.FillRectangle(selectBrush, renderBounds);

            var itemText = e.Index >= 0
                ? comboBox.GetItemText(comboBox.Items[e.Index])
                : comboBox.Text;

            var textRenderColor = (e.State & DrawItemState.Selected) == DrawItemState.Selected 
                ? Color.White 
                : textColor;

            var textRect = new Rectangle(renderBounds.X + 8, renderBounds.Y, Math.Max(0, renderBounds.Width - 30), renderBounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                itemText,
                comboBox.Font,
                textRect,
                textRenderColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

            // Draw dropdown arrow on closed state
            if (e.Index < 0)
            {
                var arrowCenterX = renderBounds.Right - 14;
                var arrowCenterY = renderBounds.Top + (renderBounds.Height / 2) + 1;
                var arrowPoints = new[]
                {
                    new Point(arrowCenterX - 4, arrowCenterY - 2),
                    new Point(arrowCenterX + 4, arrowCenterY - 2),
                    new Point(arrowCenterX, arrowCenterY + 2)
                };

                using var arrowBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPolygon(arrowBrush, arrowPoints);
            }
        }
        finally
        {
            selectBrush?.Dispose();
        }
    }

    /// <summary>
    /// Styles a DataGridView for modern, clean appearance with soft blue selection and no vertical gridlines.
    /// </summary>
    public static void StyleDataGridView(DataGridView dgv)
    {
        if (dgv == null)
        {
            return;
        }

        // Header configuration
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgv.ColumnHeadersHeight = 45;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(244, 246, 249); // Off-white background
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85); // Dark gray text
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);

        // Grid and border configuration - remove vertical gridlines
        dgv.GridColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
        dgv.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
        dgv.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
        dgv.AdvancedCellBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
        dgv.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

        // Row styling
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254); // Soft blue selection
        dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 53, 128); // Primary blue text
        dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        dgv.DefaultCellStyle.Padding = new Padding(4);
        dgv.BackgroundColor = Color.White;

        // General properties
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
    }

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
}
