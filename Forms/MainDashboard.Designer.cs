namespace BrgyAQMS.Forms;

partial class MainDashboard
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlHeader = null!;
    private Panel pnlMainContainer = null!;
    private Label lblDashTitle = null!;
    private Label lblBarangayName = null!;
    private Label lblLoggedInUser = null!;
    private WinButton btnLogout = null!;
    private Panel pnlSidebar = null!;
    private Panel pnlSidebarLogo = null!;
    private PictureBox picSidebarLogo = null!;
    private Label lblSidebarTitle = null!;
    private Panel pnlSidebarDivider = null!;
    private Guna.UI2.WinForms.Guna2Button btnMenuToggle = null!;
    private Guna.UI2.WinForms.Guna2Button btnNavReports = null!;
    private Guna.UI2.WinForms.Guna2Button btnNavTransactions = null!;
    private Guna.UI2.WinForms.Guna2Button btnNavQueue = null!;
    private Guna.UI2.WinForms.Guna2Button btnNavAppointments = null!;
    private Guna.UI2.WinForms.Guna2Button btnNavHome = null!;
    private Guna.UI2.WinForms.Guna2Button btnNavResidents = null!;
    private Panel pnlContent = null!;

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
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        pnlMainContainer = new Panel();
        pnlContent = new Panel();
        pnlHeader = new Panel();
        btnLogout = new Button();
        lblLoggedInUser = new Label();
        lblBarangayName = new Label();
        lblDashTitle = new Label();
        pnlSidebar = new Panel();
        pnlSidebarDivider = new Panel();
        btnNavReports = new Guna2Button();
        btnNavTransactions = new Guna2Button();
        btnNavQueue = new Guna2Button();
        btnNavAppointments = new Guna2Button();
        btnNavResidents = new Guna2Button();
        btnNavHome = new Guna2Button();
        btnMenuToggle = new Guna2Button();
        pnlSidebarLogo = new Panel();
        picSidebarLogo = new PictureBox();
        lblSidebarTitle = new Label();
        pnlMainContainer.SuspendLayout();
        pnlHeader.SuspendLayout();
        pnlSidebar.SuspendLayout();
        pnlSidebarLogo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picSidebarLogo).BeginInit();
        SuspendLayout();
        // 
        // pnlMainContainer
        // 
        pnlMainContainer.BackColor = Color.FromArgb(15, 23, 42);
        pnlMainContainer.Controls.Add(pnlContent);
        pnlMainContainer.Controls.Add(pnlHeader);
        pnlMainContainer.Dock = DockStyle.Fill;
        pnlMainContainer.Location = new Point(211, 0);
        pnlMainContainer.Name = "pnlMainContainer";
        pnlMainContainer.Size = new Size(889, 680);
        pnlMainContainer.TabIndex = 2;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(15, 23, 42);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 60);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(889, 620);
        pnlContent.TabIndex = 2;
        pnlContent.Paint += pnlContent_Paint;
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(27, 38, 59);
        pnlHeader.Controls.Add(btnLogout);
        pnlHeader.Controls.Add(lblLoggedInUser);
        pnlHeader.Controls.Add(lblBarangayName);
        pnlHeader.Controls.Add(lblDashTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(889, 60);
        pnlHeader.TabIndex = 0;
        // 
        // btnLogout
        // 
        btnLogout.BackColor = Color.Transparent;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.ForeColor = Color.White;
        btnLogout.Location = new Point(1008, 12);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(80, 36);
        btnLogout.TabIndex = 3;
        btnLogout.Text = "Logout";
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Click += btnLogout_Click;
        // 
        // lblLoggedInUser
        // 
        lblLoggedInUser.ForeColor = Color.FromArgb(112, 148, 190);
        lblLoggedInUser.Location = new Point(812, 20);
        lblLoggedInUser.Name = "lblLoggedInUser";
        lblLoggedInUser.Size = new Size(190, 20);
        lblLoggedInUser.TabIndex = 2;
        lblLoggedInUser.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblBarangayName
        // 
        lblBarangayName.AutoSize = true;
        lblBarangayName.Font = new Font("Segoe UI", 10F);
        lblBarangayName.ForeColor = Color.FromArgb(176, 196, 222);
        lblBarangayName.Location = new Point(224, 21);
        lblBarangayName.Name = "lblBarangayName";
        lblBarangayName.Size = new Size(35, 19);
        lblBarangayName.TabIndex = 1;
        lblBarangayName.Text = "- - -";
        // 
        // lblDashTitle
        // 
        lblDashTitle.AutoSize = true;
        lblDashTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblDashTitle.ForeColor = Color.White;
        lblDashTitle.Location = new Point(16, 18);
        lblDashTitle.Name = "lblDashTitle";
        lblDashTitle.Size = new Size(171, 25);
        lblDashTitle.TabIndex = 0;
        lblDashTitle.Text = "BARANGAY AQMS";
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = Color.FromArgb(27, 38, 59);
        pnlSidebar.Controls.Add(pnlSidebarDivider);
        pnlSidebar.Controls.Add(btnNavReports);
        pnlSidebar.Controls.Add(btnNavTransactions);
        pnlSidebar.Controls.Add(btnNavQueue);
        pnlSidebar.Controls.Add(btnNavAppointments);
        pnlSidebar.Controls.Add(btnNavResidents);
        pnlSidebar.Controls.Add(btnNavHome);
        pnlSidebar.Controls.Add(btnMenuToggle);
        pnlSidebar.Controls.Add(pnlSidebarLogo);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Location = new Point(0, 0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(211, 680);
        pnlSidebar.TabIndex = 1;
        // 
        // pnlSidebarDivider
        // 
        pnlSidebarDivider.BackColor = Color.FromArgb(208, 215, 227);
        pnlSidebarDivider.Dock = DockStyle.Top;
        pnlSidebarDivider.Location = new Point(0, 372);
        pnlSidebarDivider.Name = "pnlSidebarDivider";
        pnlSidebarDivider.Size = new Size(211, 1);
        pnlSidebarDivider.TabIndex = 5;
        // 
        // btnNavReports
        // 
        btnNavReports.BackColor = Color.Transparent;
        btnNavReports.BorderRadius = 8;
        btnNavReports.CustomizableEdges = customizableEdges1;
        btnNavReports.Dock = DockStyle.Top;
        btnNavReports.FillColor = Color.Transparent;
        btnNavReports.Font = new Font("Segoe UI", 10F);
        btnNavReports.ForeColor = Color.Gray;
        btnNavReports.Location = new Point(0, 322);
        btnNavReports.Name = "btnNavReports";
        btnNavReports.ShadowDecoration.CustomizableEdges = customizableEdges2;
        btnNavReports.Size = new Size(211, 50);
        btnNavReports.TabIndex = 4;
        btnNavReports.Text = "  Reports";
        btnNavReports.TextAlign = HorizontalAlignment.Left;
        btnNavReports.TextOffset = new Point(15, 0);
        btnNavReports.Click += btnNavReports_Click;
        // 
        // btnNavTransactions
        // 
        btnNavTransactions.BackColor = Color.Transparent;
        btnNavTransactions.BorderRadius = 8;
        btnNavTransactions.CustomizableEdges = customizableEdges3;
        btnNavTransactions.Dock = DockStyle.Top;
        btnNavTransactions.FillColor = Color.Transparent;
        btnNavTransactions.Font = new Font("Segoe UI", 10F);
        btnNavTransactions.ForeColor = Color.Gray;
        btnNavTransactions.Location = new Point(0, 272);
        btnNavTransactions.Name = "btnNavTransactions";
        btnNavTransactions.ShadowDecoration.CustomizableEdges = customizableEdges4;
        btnNavTransactions.Size = new Size(211, 50);
        btnNavTransactions.TabIndex = 3;
        btnNavTransactions.Text = "  Transactions";
        btnNavTransactions.TextAlign = HorizontalAlignment.Left;
        btnNavTransactions.TextOffset = new Point(15, 0);
        btnNavTransactions.Click += btnNavTransactions_Click;
        // 
        // btnNavQueue
        // 
        btnNavQueue.BackColor = Color.Transparent;
        btnNavQueue.BorderRadius = 8;
        btnNavQueue.CustomizableEdges = customizableEdges5;
        btnNavQueue.Dock = DockStyle.Top;
        btnNavQueue.FillColor = Color.Transparent;
        btnNavQueue.Font = new Font("Segoe UI", 10F);
        btnNavQueue.ForeColor = Color.Gray;
        btnNavQueue.Location = new Point(0, 222);
        btnNavQueue.Name = "btnNavQueue";
        btnNavQueue.ShadowDecoration.CustomizableEdges = customizableEdges6;
        btnNavQueue.Size = new Size(211, 50);
        btnNavQueue.TabIndex = 2;
        btnNavQueue.Text = "  Queue";
        btnNavQueue.TextAlign = HorizontalAlignment.Left;
        btnNavQueue.TextOffset = new Point(15, 0);
        btnNavQueue.Click += btnNavQueue_Click;
        // 
        // btnNavAppointments
        // 
        btnNavAppointments.BackColor = Color.Transparent;
        btnNavAppointments.BorderRadius = 8;
        btnNavAppointments.CustomizableEdges = customizableEdges7;
        btnNavAppointments.Dock = DockStyle.Top;
        btnNavAppointments.FillColor = Color.Transparent;
        btnNavAppointments.Font = new Font("Segoe UI", 10F);
        btnNavAppointments.ForeColor = Color.Gray;
        btnNavAppointments.Location = new Point(0, 172);
        btnNavAppointments.Name = "btnNavAppointments";
        btnNavAppointments.ShadowDecoration.CustomizableEdges = customizableEdges8;
        btnNavAppointments.Size = new Size(211, 50);
        btnNavAppointments.TabIndex = 1;
        btnNavAppointments.Text = "  Appointments";
        btnNavAppointments.TextAlign = HorizontalAlignment.Left;
        btnNavAppointments.TextOffset = new Point(15, 0);
        btnNavAppointments.Click += btnNavAppointments_Click;
        // 
        // btnNavResidents
        // 
        btnNavResidents.BackColor = Color.Transparent;
        btnNavResidents.BorderRadius = 8;
        btnNavResidents.CustomizableEdges = customizableEdges9;
        btnNavResidents.Dock = DockStyle.Top;
        btnNavResidents.FillColor = Color.Transparent;
        btnNavResidents.Font = new Font("Segoe UI", 10F);
        btnNavResidents.ForeColor = Color.Gray;
        btnNavResidents.Location = new Point(0, 122);
        btnNavResidents.Name = "btnNavResidents";
        btnNavResidents.ShadowDecoration.CustomizableEdges = customizableEdges10;
        btnNavResidents.Size = new Size(211, 50);
        btnNavResidents.TabIndex = 2;
        btnNavResidents.Text = "  Residents";
        btnNavResidents.TextAlign = HorizontalAlignment.Left;
        btnNavResidents.TextOffset = new Point(15, 0);
        btnNavResidents.Click += btnNavResidents_Click;
        // 
        // btnNavHome
        // 
        btnNavHome.BackColor = Color.Transparent;
        btnNavHome.BorderRadius = 8;
        btnNavHome.CustomizableEdges = customizableEdges11;
        btnNavHome.Dock = DockStyle.Top;
        btnNavHome.FillColor = Color.Transparent;
        btnNavHome.Font = new Font("Segoe UI", 10F);
        btnNavHome.ForeColor = Color.Gray;
        btnNavHome.Location = new Point(0, 72);
        btnNavHome.Name = "btnNavHome";
        btnNavHome.ShadowDecoration.CustomizableEdges = customizableEdges12;
        btnNavHome.Size = new Size(211, 50);
        btnNavHome.TabIndex = 1;
        btnNavHome.Text = "  Dashboard";
        btnNavHome.TextAlign = HorizontalAlignment.Left;
        btnNavHome.TextOffset = new Point(15, 0);
        btnNavHome.Click += btnNavHome_Click;
        // 
        // btnMenuToggle
        // 
        btnMenuToggle.BackColor = Color.Transparent;
        btnMenuToggle.BorderRadius = 8;
        btnMenuToggle.CustomizableEdges = customizableEdges13;
        btnMenuToggle.Dock = DockStyle.Bottom;
        btnMenuToggle.FillColor = Color.Transparent;
        btnMenuToggle.Font = new Font("Segoe UI", 10F);
        btnMenuToggle.ForeColor = Color.Gray;
        btnMenuToggle.Location = new Point(0, 630);
        btnMenuToggle.Name = "btnMenuToggle";
        btnMenuToggle.ShadowDecoration.CustomizableEdges = customizableEdges14;
        btnMenuToggle.Size = new Size(211, 50);
        btnMenuToggle.TabIndex = 7;
        btnMenuToggle.Text = "  Menu";
        btnMenuToggle.TextAlign = HorizontalAlignment.Left;
        btnMenuToggle.TextOffset = new Point(15, 0);
        btnMenuToggle.Click += btnMenuToggle_Click;
        // 
        // pnlSidebarLogo
        // 
        pnlSidebarLogo.BackColor = Color.FromArgb(27, 38, 59);
        pnlSidebarLogo.Controls.Add(picSidebarLogo);
        pnlSidebarLogo.Controls.Add(lblSidebarTitle);
        pnlSidebarLogo.Dock = DockStyle.Top;
        pnlSidebarLogo.Location = new Point(0, 0);
        pnlSidebarLogo.Name = "pnlSidebarLogo";
        pnlSidebarLogo.Size = new Size(211, 72);
        pnlSidebarLogo.TabIndex = 6;
        // 
        // picSidebarLogo
        // 
        picSidebarLogo.BackColor = Color.Transparent;
        picSidebarLogo.Location = new Point(14, 16);
        picSidebarLogo.Name = "picSidebarLogo";
        picSidebarLogo.Size = new Size(40, 40);
        picSidebarLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picSidebarLogo.TabIndex = 0;
        picSidebarLogo.TabStop = false;
        // 
        // lblSidebarTitle
        // 
        lblSidebarTitle.BackColor = Color.Transparent;
        lblSidebarTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblSidebarTitle.ForeColor = Color.White;
        lblSidebarTitle.Location = new Point(60, 22);
        lblSidebarTitle.Name = "lblSidebarTitle";
        lblSidebarTitle.Size = new Size(130, 28);
        lblSidebarTitle.TabIndex = 1;
        lblSidebarTitle.Text = "AQMS";
        // 
        // MainDashboard
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(15, 23, 42);
        ClientSize = new Size(1100, 680);
        Controls.Add(pnlMainContainer);
        Controls.Add(pnlSidebar);
        Name = "MainDashboard";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Barangay AQMS";
        pnlMainContainer.ResumeLayout(false);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlSidebar.ResumeLayout(false);
        pnlSidebarLogo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picSidebarLogo).EndInit();
        ResumeLayout(false);
    }
}
