using BrgyAQMS.Helpers;

namespace BrgyAQMS.Forms;

public static class UiStyler
{
    public static void StyleDataGridView(DataGridView dgv)
    {
        dgv.EnableHeadersVisualStyles = false;
        dgv.BorderStyle = BorderStyle.None;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.GridColor = Color.FromArgb(240, 240, 240);
        dgv.RowHeadersVisible = false;
        dgv.RowTemplate.Height = 40;
        dgv.BackgroundColor = UiTheme.White;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dgv.ColumnHeadersHeight = 55;
        dgv.ColumnHeadersVisible = true;

        // Center header text and remove left padding for a balanced look
        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = UiTheme.PrimaryBlue,
            ForeColor = UiTheme.White,
            SelectionBackColor = UiTheme.PrimaryBlue,
            SelectionForeColor = UiTheme.White,
            Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Padding = new Padding(0)
        };

        // Center cell text and remove left padding
        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = UiTheme.White,
            ForeColor = Color.FromArgb(32, 39, 52),
            SelectionBackColor = Color.FromArgb(230, 240, 250),
            SelectionForeColor = Color.FromArgb(32, 39, 52),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Padding = new Padding(0)
        };

        // Center alternating row text as well
        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 253),
            ForeColor = Color.FromArgb(32, 39, 52),
            SelectionBackColor = Color.FromArgb(230, 240, 250),
            SelectionForeColor = Color.FromArgb(32, 39, 52),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Padding = new Padding(0)
        };

        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

    }

    public static void StyleSidebarButton(Button button, string iconFile)
    {
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 255, 255, 255);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(95, 255, 255, 255);
        button.Image = ResourceLoader.Scale(iconFile, 18, 18);
        button.ImageAlign = ContentAlignment.MiddleLeft;
        button.TextImageRelation = TextImageRelation.ImageBeforeText;
        button.Padding = new Padding(16, 0, 0, 0);
    }

}
