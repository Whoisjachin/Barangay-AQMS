namespace BrgyAQMS.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlShadow = null!;
    private Panel pnlCard = null!;
    private Label lblSystemTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblDesc = null!;
    private Label lblLoginHeader = null!;
    private Label lblUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtUsername = null!;
    private TextBox txtPassword = null!;
    private Label lblUserIcon = null!;
    private Label lblPassIcon = null!;
    private Button btnTogglePass = null!;
    private Button btnLogin = null!;
    private Label lblError = null!;
    private LinkLabel lnkRegister = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlShadow = new Panel();
        lblDesc = new Label();
        lblSubtitle = new Label();
        lblSystemTitle = new Label();
        pnlCard = new Panel();
        lnkRegister = new LinkLabel();
        lblError = new Label();
        btnLogin = new Button();
        txtPassword = new TextBox();
        lblPassword = new Label();
        txtUsername = new TextBox();
        lblUsername = new Label();
        lblLoginHeader = new Label();
        pnlCard.SuspendLayout();
        SuspendLayout();
        // 
        // pnlShadow
        // 
        pnlShadow.BackColor = Color.FromArgb(40, 0, 0, 0);
        pnlShadow.Location = new Point(304, 84);
        pnlShadow.Name = "pnlShadow";
        pnlShadow.Size = new Size(300, 400);
        pnlShadow.TabIndex = 0;
        // 
        // lblDesc
        // 
        lblDesc.AutoSize = true;
        lblDesc.Location = new Point(12, 538);
        lblDesc.Name = "lblDesc";
        lblDesc.Size = new Size(0, 15);
        lblDesc.TabIndex = 2;
        lblDesc.Visible = false;
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Location = new Point(12, 520);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(0, 15);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Visible = false;
        // 
        // lblSystemTitle
        // 
        lblSystemTitle.AutoSize = true;
        lblSystemTitle.Location = new Point(12, 502);
        lblSystemTitle.Name = "lblSystemTitle";
        lblSystemTitle.Size = new Size(0, 15);
        lblSystemTitle.TabIndex = 0;
        lblSystemTitle.Visible = false;
        // 
        // pnlCard
        // 
        pnlCard.BackColor = Color.FromArgb(200, 255, 255, 255);
        pnlCard.Controls.Add(lblError);
        pnlCard.Controls.Add(lnkRegister);
        pnlCard.Controls.Add(btnLogin);
        pnlCard.Controls.Add(txtPassword);
        pnlCard.Controls.Add(lblPassword);
        pnlCard.Controls.Add(txtUsername);
        pnlCard.Controls.Add(lblUsername);
        pnlCard.Controls.Add(lblLoginHeader);
        pnlCard.Location = new Point(300, 80);
        pnlCard.Name = "pnlCard";
        pnlCard.Size = new Size(300, 400);
        pnlCard.TabIndex = 1;
        pnlCard.Paint += pnlCard_Paint;
        // 
        // lnkRegister
        // 
        lnkRegister.AutoSize = true;
        lnkRegister.LinkColor = Color.FromArgb(0, 53, 128);
        lnkRegister.Location = new Point(24, 357);
        lnkRegister.Name = "lnkRegister";
        lnkRegister.Size = new Size(180, 15);
        lnkRegister.TabIndex = 7;
        lnkRegister.TabStop = true;
        lnkRegister.Text = "New resident? Register here";
        lnkRegister.LinkClicked += lnkRegister_LinkClicked;
        // 
        // lblError
        // 
        lblError.ForeColor = Color.Red;
        lblError.Location = new Point(24, 335);
        lblError.Name = "lblError";
        lblError.Size = new Size(252, 40);
        lblError.TabIndex = 6;
        lblError.Visible = false;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(0, 53, 128);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(24, 260);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(252, 46);
        btnLogin.TabIndex = 5;
        btnLogin.Text = "LOG IN";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        btnLogin.Paint += btnLogin_Paint;
        // 
        // txtPassword
        // 
        txtPassword.Font = new Font("Segoe UI", 11F);
        txtPassword.Location = new Point(24, 188);
        txtPassword.Name = "txtPassword";
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.PasswordChar = '●';
        txtPassword.Size = new Size(252, 32);
        txtPassword.TabIndex = 4;
        txtPassword.KeyDown += txtPassword_KeyDown;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(24, 168);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(57, 15);
        lblPassword.TabIndex = 3;
        lblPassword.Text = "Password";
        // 
        // txtUsername
        // 
        txtUsername.Font = new Font("Segoe UI", 11F);
        txtUsername.Location = new Point(24, 120);
        txtUsername.Name = "txtUsername";
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Size = new Size(252, 32);
        txtUsername.TabIndex = 2;
        txtUsername.KeyDown += txtUsername_KeyDown;
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(24, 100);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(60, 15);
        lblUsername.TabIndex = 1;
        lblUsername.Text = "Username";
        // 
        // lblLoginHeader
        // 
        lblLoginHeader.AutoSize = true;
        lblLoginHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblLoginHeader.ForeColor = Color.FromArgb(0, 53, 128);
        lblLoginHeader.Location = new Point(24, 40);
        lblLoginHeader.Name = "lblLoginHeader";
        lblLoginHeader.Size = new Size(78, 30);
        lblLoginHeader.TabIndex = 0;
        lblLoginHeader.Text = "Sign In";
        lblUserIcon = new Label();
        lblUserIcon.Name = "lblUserIcon";
        lblUserIcon.Text = "👤";
        lblUserIcon.Font = new Font("Segoe UI", 12f);
        lblUserIcon.BackColor = Color.Transparent;
        lblUserIcon.ForeColor = Color.FromArgb(150, 150, 170);
        lblUserIcon.Size = new Size(28, 28);
        lblUserIcon.Location = new Point(
            txtUsername.Right - 30,
            txtUsername.Top - 2);
        lblUserIcon.TextAlign = ContentAlignment.MiddleCenter;
        lblUserIcon.Cursor = Cursors.Default;
        lblUserIcon.TabStop = false;
        pnlCard.Controls.Add(lblUserIcon);
        lblUserIcon.BringToFront();
        btnTogglePass = new Button();
        btnTogglePass.Name = "btnTogglePass";
        btnTogglePass.Text = "👁";
        btnTogglePass.Font = new Font("Segoe UI", 11f);
        btnTogglePass.BackColor = Color.Transparent;
        btnTogglePass.ForeColor = Color.FromArgb(150, 150, 170);
        btnTogglePass.Size = new Size(28, 28);
        btnTogglePass.Location = new Point(
            txtPassword.Right - 30,
            txtPassword.Top - 1);
        btnTogglePass.FlatStyle = FlatStyle.Flat;
        btnTogglePass.FlatAppearance.BorderSize = 0;
        btnTogglePass.FlatAppearance.MouseOverBackColor = Color.Transparent;
        btnTogglePass.FlatAppearance.MouseDownBackColor = Color.Transparent;
        btnTogglePass.Cursor = Cursors.Hand;
        btnTogglePass.TabStop = false;
        btnTogglePass.UseVisualStyleBackColor = false;
        pnlCard.Controls.Add(btnTogglePass);
        btnTogglePass.BringToFront();
        lblPassIcon = new Label();
        lblPassIcon.Name = "lblPassIcon";
        lblPassIcon.Text = "🔒";
        lblPassIcon.Font = new Font("Segoe UI", 11f);
        lblPassIcon.BackColor = Color.Transparent;
        lblPassIcon.ForeColor = Color.FromArgb(150, 150, 170);
        lblPassIcon.Size = new Size(24, 24);
        lblPassIcon.Location = new Point(
            lblPassword.Left,
            lblPassword.Top - 1);
        lblPassIcon.TextAlign = ContentAlignment.MiddleLeft;
        lblPassIcon.TabStop = false;
        pnlCard.Controls.Add(lblPassIcon);
        lblPassIcon.BringToFront();
        lblPassword.Location = new Point(lblPassword.Left + 22, lblPassword.Top);
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackgroundImage = BrgyAQMS.Helpers.ResourceLoader.Load("Login Screen Background_Hero Image.png");
        BackgroundImageLayout = ImageLayout.Stretch;
        BackColor = Color.FromArgb(0, 53, 128);
        ClientSize = new Size(900, 560);
        Controls.Add(lblDesc);
        Controls.Add(lblSubtitle);
        Controls.Add(lblSystemTitle);
        Controls.Add(pnlCard);
        Controls.Add(pnlShadow);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Barangay AQMS — Minglanilla, Cebu";
        pnlCard.ResumeLayout(false);
        pnlCard.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private void pnlCard_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var rect = new Rectangle(1, 1, pnlCard.Width - 3, pnlCard.Height - 3);
        using var path = CreateRoundedRectanglePath(rect, 16);
        using var pen = new Pen(Color.FromArgb(180, 255, 255, 255), 2);
        e.Graphics.DrawPath(pen, path);
    }

    private void btnLogin_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, btnLogin.Width - 1, btnLogin.Height - 1);
        using var path = CreateRoundedRectanglePath(rect, 8);
        btnLogin.Region = new Region(path);
    }

    private static System.Drawing.Drawing2D.GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        int d = radius * 2;
        var path = new System.Drawing.Drawing2D.GraphicsPath();

        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();

        return path;
    }
}
