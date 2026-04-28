using System.Drawing;
using System.Windows.Forms;

namespace BrgyAQMS.Helpers;

public static class ButtonStyler
{
    public static void Primary(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = Color.FromArgb(0, 53, 128);
        btn.ForeColor = Color.White;
        btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;
        btn.UseVisualStyleBackColor = false;

        btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(0, 70, 160);
        btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(0, 53, 128);
    }

    public static void Secondary(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = Color.FromArgb(0, 53, 128);
        btn.FlatAppearance.BorderSize = 1;
        btn.BackColor = Color.White;
        btn.ForeColor = Color.FromArgb(0, 53, 128);
        btn.Font = new Font("Segoe UI", 10f);
        btn.Cursor = Cursors.Hand;
        btn.UseVisualStyleBackColor = false;

        btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(230, 240, 255);
        btn.MouseLeave += (s, e) => btn.BackColor = Color.White;
    }

    public static void Danger(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = Color.FromArgb(163, 45, 45);
        btn.FlatAppearance.BorderSize = 1;
        btn.BackColor = Color.White;
        btn.ForeColor = Color.FromArgb(163, 45, 45);
        btn.Font = new Font("Segoe UI", 10f);
        btn.Cursor = Cursors.Hand;
        btn.UseVisualStyleBackColor = false;

        btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(255, 235, 235);
        btn.MouseLeave += (s, e) => btn.BackColor = Color.White;
    }
}
