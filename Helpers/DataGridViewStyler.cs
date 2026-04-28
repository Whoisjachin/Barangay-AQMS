using BrgyAQMS.Forms;

namespace BrgyAQMS.Helpers;

public static class DataGridViewStyler
{
    public static void Apply(DataGridView dgv)
    {
        // Base appearance - clean white background
        dgv.BorderStyle = BorderStyle.None;
        dgv.BackgroundColor = UiTheme.White;
        dgv.GridColor = Color.FromArgb(240, 240, 240);  // Light gray grid lines
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.RowHeadersVisible = false;
        dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgv.AllowUserToResizeRows = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.ReadOnly = true;

        // Header style - professional blue
        dgv.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.PrimaryBlue;
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        // remove left padding so header text can be centered
        dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0);
        dgv.ColumnHeadersHeight = 50;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        // center header text
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv.EnableHeadersVisualStyles = false;

        // Row style - clean white with dark text
        dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10f);
        dgv.DefaultCellStyle.ForeColor = Color.FromArgb(32, 39, 52);  // Dark gray text
        dgv.DefaultCellStyle.BackColor = UiTheme.White;
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 250);  // Light blue selection
        dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 39, 52);  // Dark text on selection
        // remove left padding and center cell text
        dgv.DefaultCellStyle.Padding = new Padding(0);
        dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgv.RowTemplate.Height = 40;

        // Alternating row color - light blue tint
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
        dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(32, 39, 52);
        // ensure alternating rows also center their content
        dgv.AlternatingRowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
    }
}
