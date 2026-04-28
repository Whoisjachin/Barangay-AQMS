using BrgyAQMS.Helpers;

namespace BrgyAQMS.Forms;

public class SplashScreen : Form
{
    public SplashScreen()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(800, 500);
        BackColor = Color.FromArgb(0, 32, 96);

        var pic = new PictureBox();
        pic.Dock = DockStyle.Fill;
        pic.SizeMode = PictureBoxSizeMode.Zoom;
        pic.BackColor = Color.Transparent;

        try
        {
            pic.Image = ResourceLoader.Load("12. App Splash Screen.png");
        }
        catch { }

        // Loading bar at the bottom
        var pnlBar = new Panel();
        pnlBar.Dock = DockStyle.Bottom;
        pnlBar.Height = 4;
        pnlBar.BackColor = Color.FromArgb(0, 32, 96);

        var pnlProgress = new Panel();
        pnlProgress.BackColor = Color.FromArgb(100, 160, 255);
        pnlProgress.Height = 4;
        pnlProgress.Width = 0;
        pnlBar.Controls.Add(pnlProgress);

        Controls.Add(pic);
        Controls.Add(pnlBar);

        // Animate progress bar
        var timer = new System.Windows.Forms.Timer();
        timer.Interval = 25;
        int progress = 0;
        timer.Tick += (s, e) =>
        {
            progress += 4;
            pnlProgress.Width = (int)(pnlBar.Width * (progress / 100f));
            if (progress >= 100)
            {
                timer.Stop();
            }
        };
        timer.Start();
    }
}
