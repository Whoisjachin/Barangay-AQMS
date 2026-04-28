using BrgyAQMS.Data;
using BrgyAQMS.Models;
using System.Configuration;
using System.Linq;
using MySql.Data.MySqlClient;

namespace BrgyAQMS.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();

        this.BackgroundImage = Helpers.ResourceLoader.Load(
            "Login Screen Background_Hero Image.png");
        this.BackgroundImageLayout = ImageLayout.Stretch;

        var picLoginLogo = Controls.Find("picLoginLogo", true).OfType<PictureBox>().FirstOrDefault();
        if (picLoginLogo != null)
        {
            picLoginLogo.Image = Helpers.ResourceLoader.Scale(
                "1. System Logo_App Icon.png", 56, 56);
        }

        var picWelcome = new PictureBox();
        picWelcome.Name = "picLoginWelcome";
        picWelcome.Size = new Size(80, 80);
        picWelcome.Location = new Point(20, 420);
        picWelcome.SizeMode = PictureBoxSizeMode.Zoom;
        picWelcome.BackColor = Color.Transparent;
        picWelcome.Image = Helpers.ResourceLoader.Scale("5. Login Welcome Graphic.png", 80, 80);
        Controls.Add(picWelcome);

        btnTogglePass.Click += BtnTogglePass_Click;
        btnTogglePass.BackColor = Color.White;
        lblUserIcon.BringToFront();
        btnTogglePass.BringToFront();
        lblPassIcon.BringToFront();

        this.Load += (s, e) => { pnlCard.BringToFront(); };
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Please enter your username and password.");
                return;
            }

            // Check active status first to produce a clearer message when account is deactivated
            var active = DatabaseManager.Instance.GetUserActiveStatus(username);
            if (active.HasValue && !active.Value)
            {
                var dlg = new Guna.UI2.WinForms.Guna2MessageDialog();
                dlg.Caption = "Login Failed";
                dlg.Text = "This account has been deactivated.";
                dlg.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
                dlg.Show();
                return;
            }

            // Use DatabaseManager to hash and authenticate to match DB MD5 behavior
            var user = DatabaseManager.Instance.AuthenticateUserPlain(username, password);

            if (user == null)
            {
                var err = DatabaseManager.Instance.LastError;
                if (!string.IsNullOrWhiteSpace(err))
                {
                    var dlg = new Guna.UI2.WinForms.Guna2MessageDialog();
                    dlg.Caption = "Login Failed";
                    dlg.Text = "Login Failed: " + err;
                    dlg.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
                    dlg.Show();
                }
                else
                {
                    ShowError("Invalid username or password.");
                }
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            lblError.Visible = false;

            // Ensure current session reflects the logged-in user's barangay (if any)
            if (user is BrgyAQMS.Models.Staff staffUser)
            {
                CurrentSession.BarangayID = staffUser.BarangayID;
            }
            else if (user is BrgyAQMS.Models.ResidentUser residentUser)
            {
                CurrentSession.BarangayID = residentUser.BarangayID;
            }
            else
            {
                // Admin or other roles: assign a sensible default barangay so Admin can serve
                try
                {
                    CurrentSession.BarangayID = DatabaseManager.Instance.FetchBarangays().FirstOrDefault()?.BarangayID ?? 1;
                }
                catch
                {
                    CurrentSession.BarangayID = 1;
                }
            }

            Hide();
            user.OpenDashboard();
        }
        catch (Exception ex)
        {
            var dlg = new Guna.UI2.WinForms.Guna2MessageDialog();
            dlg.Caption = "Login Failed";
            dlg.Text = "Login Failed: " + ex.Message;
            dlg.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
            dlg.Show();
        }
    }

    private void ShowError(string msg)
    {
        lblError.Text = msg;
        lblError.Visible = true;
    }

    

    private void txtUsername_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            txtPassword.Focus();
        }
    }

    private void txtPassword_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            btnLogin_Click(sender, e);
        }
    }

    private void BtnTogglePass_Click(object sender, EventArgs e)
    {
        bool isHidden = txtPassword.PasswordChar == '●';
        txtPassword.PasswordChar = isHidden ? '\0' : '●';
        btnTogglePass.Text = isHidden ? "🙈" : "👁";
        btnTogglePass.BringToFront();
        txtPassword.Focus();
    }

    private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        using var reg = new ResidentRegisterForm();
        reg.ShowDialog(this);
    }
}
