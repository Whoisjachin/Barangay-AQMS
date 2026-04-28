namespace BrgyAQMS.Forms;

partial class AdminPanel
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlHeader = null!;
    private PictureBox picAdminAvatar = null!;
    private Panel pnlAdminBanner = null!;
    private PictureBox picAdminBanner = null!;
    private Label lblDashTitle = null!;
    private Label lblAdminName = null!;
    private Button btnLogout = null!;
    private Panel pnlSidebar = null!;
    private Panel pnlSidebarDivider = null!;
    private AntdUI.Button btnToggleSidebar = null!;
    private AntdUI.Button btnNavDashboard = null!;
    private AntdUI.Button btnNavSettings = null!;
    private AntdUI.Button btnNavAllReports = null!;
    private AntdUI.Button btnNavBarangays = null!;
    private AntdUI.Button btnNavUsers = null!;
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
        pnlHeader = new Panel();
        picAdminAvatar = new PictureBox();
        btnLogout = new Button();
        lblAdminName = new Label();
        lblDashTitle = new Label();
        pnlAdminBanner = new Panel();
        picAdminBanner = new PictureBox();
        pnlSidebar = new Panel();
        pnlSidebarDivider = new Panel();
        btnNavSettings = new AntdUI.Button();
        btnNavAllReports = new AntdUI.Button();
        btnNavBarangays = new AntdUI.Button();
        btnNavUsers = new AntdUI.Button();
        btnNavDashboard = new AntdUI.Button();
        btnToggleSidebar = new AntdUI.Button();
        pnlContent = new Panel();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picAdminAvatar).BeginInit();
        pnlAdminBanner.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picAdminBanner).BeginInit();
        pnlSidebar.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(27, 38, 59);
        pnlHeader.Controls.Add(picAdminAvatar);
        pnlHeader.Controls.Add(btnLogout);
        pnlHeader.Controls.Add(lblAdminName);
        pnlHeader.Controls.Add(lblDashTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1100, 60);
        pnlHeader.TabIndex = 0;
        // 
        // picAdminAvatar
        // 
        picAdminAvatar.BackColor = Color.Transparent;
        picAdminAvatar.Location = new Point(960, 12);
        picAdminAvatar.Name = "picAdminAvatar";
        picAdminAvatar.Size = new Size(36, 36);
        picAdminAvatar.SizeMode = PictureBoxSizeMode.Zoom;
        picAdminAvatar.TabIndex = 3;
        picAdminAvatar.TabStop = false;
        // 
        // btnLogout
        // 
        btnLogout.BackColor = Color.Transparent;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.ForeColor = Color.White;
        btnLogout.Location = new Point(1002, 12);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(80, 36);
        btnLogout.TabIndex = 2;
        btnLogout.Text = "Logout";
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Click += btnLogout_Click;
        // 
        // lblAdminName
        // 
        lblAdminName.ForeColor = Color.FromArgb(112, 148, 190);
        lblAdminName.Location = new Point(750, 20);
        lblAdminName.Name = "lblAdminName";
        lblAdminName.Size = new Size(190, 20);
        lblAdminName.TabIndex = 1;
        lblAdminName.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblDashTitle
        // 
        lblDashTitle.AutoSize = true;
        lblDashTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblDashTitle.ForeColor = Color.White;
        lblDashTitle.Location = new Point(16, 18);
        lblDashTitle.Name = "lblDashTitle";
        lblDashTitle.Size = new Size(262, 25);
        lblDashTitle.TabIndex = 0;
        lblDashTitle.Text = "BARANGAY AQMS — ADMIN";
        // 
        // pnlAdminBanner
        // 
        pnlAdminBanner.BackColor = Color.FromArgb(13, 27, 42);
        pnlAdminBanner.Controls.Add(picAdminBanner);
        pnlAdminBanner.Dock = DockStyle.Top;
        pnlAdminBanner.Location = new Point(0, 60);
        pnlAdminBanner.Name = "pnlAdminBanner";
        pnlAdminBanner.Size = new Size(1100, 4);
        pnlAdminBanner.TabIndex = 1;
        // 
        // picAdminBanner
        // 
        picAdminBanner.BackColor = Color.Transparent;
        picAdminBanner.Dock = DockStyle.Fill;
        picAdminBanner.Location = new Point(0, 0);
        picAdminBanner.Name = "picAdminBanner";
        picAdminBanner.Size = new Size(1100, 4);
        picAdminBanner.SizeMode = PictureBoxSizeMode.StretchImage;
        picAdminBanner.TabIndex = 0;
        picAdminBanner.TabStop = false;
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = Color.FromArgb(13, 27, 42);
        pnlSidebar.Controls.Add(pnlSidebarDivider);
        pnlSidebar.Controls.Add(btnNavSettings);
        pnlSidebar.Controls.Add(btnNavAllReports);
        pnlSidebar.Controls.Add(btnNavBarangays);
        pnlSidebar.Controls.Add(btnNavUsers);
        pnlSidebar.Controls.Add(btnNavDashboard);
        pnlSidebar.Controls.Add(btnToggleSidebar);
        pnlSidebar.Dock = DockStyle.Fill;
        pnlSidebar.Location = new Point(0, 64);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(1100, 616);
        pnlSidebar.TabIndex = 1;
        // 
        // pnlSidebarDivider
        // 
        pnlSidebarDivider.BackColor = Color.FromArgb(208, 215, 227);
        pnlSidebarDivider.Dock = DockStyle.Top;
        pnlSidebarDivider.Location = new Point(0, 246);
        pnlSidebarDivider.Name = "pnlSidebarDivider";
        pnlSidebarDivider.Size = new Size(1100, 1);
        pnlSidebarDivider.TabIndex = 4;
        // 
        // btnNavSettings
        // 
        btnNavSettings.BackColor = Color.Transparent;
        btnNavSettings.Dock = DockStyle.Top;
        btnNavSettings.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnNavSettings.ForeColor = Color.FromArgb(160, 165, 180);
        btnNavSettings.Location = new Point(0, 205);
        btnNavSettings.Name = "btnNavSettings";
        btnNavSettings.Padding = new Padding(22, 0, 0, 0);
        btnNavSettings.Size = new Size(1100, 41);
        btnNavSettings.TabIndex = 4;
        btnNavSettings.Text = "  Settings";
        btnNavSettings.Click += btnNavSettings_Click;
        btnNavSettings.MouseEnter += SidebarButton_MouseEnter;
        btnNavSettings.MouseLeave += SidebarButton_MouseLeave;
        // 
        // btnNavAllReports
        // 
        btnNavAllReports.BackColor = Color.Transparent;
        btnNavAllReports.Dock = DockStyle.Top;
        btnNavAllReports.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnNavAllReports.ForeColor = Color.FromArgb(160, 165, 180);
        btnNavAllReports.Location = new Point(0, 164);
        btnNavAllReports.Name = "btnNavAllReports";
        btnNavAllReports.Padding = new Padding(22, 0, 0, 0);
        btnNavAllReports.Size = new Size(1100, 41);
        btnNavAllReports.TabIndex = 3;
        btnNavAllReports.Text = "  All Reports";
        btnNavAllReports.Click += btnNavAllReports_Click;
        btnNavAllReports.MouseEnter += SidebarButton_MouseEnter;
        btnNavAllReports.MouseLeave += SidebarButton_MouseLeave;
        // 
        // btnNavBarangays
        // 
        btnNavBarangays.BackColor = Color.Transparent;
        btnNavBarangays.Dock = DockStyle.Top;
        btnNavBarangays.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnNavBarangays.ForeColor = Color.FromArgb(160, 165, 180);
        btnNavBarangays.Location = new Point(0, 123);
        btnNavBarangays.Name = "btnNavBarangays";
        btnNavBarangays.Padding = new Padding(22, 0, 0, 0);
        btnNavBarangays.Size = new Size(1100, 41);
        btnNavBarangays.TabIndex = 2;
        btnNavBarangays.Text = "  Barangays";
        btnNavBarangays.Click += btnNavBarangays_Click;
        btnNavBarangays.MouseEnter += SidebarButton_MouseEnter;
        btnNavBarangays.MouseLeave += SidebarButton_MouseLeave;
        // 
        // btnNavUsers
        // 
        btnNavUsers.BackColor = Color.Transparent;
        btnNavUsers.Dock = DockStyle.Top;
        btnNavUsers.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnNavUsers.ForeColor = Color.FromArgb(160, 165, 180);
        btnNavUsers.Location = new Point(0, 82);
        btnNavUsers.Name = "btnNavUsers";
        btnNavUsers.Padding = new Padding(22, 0, 0, 0);
        btnNavUsers.Size = new Size(1100, 41);
        btnNavUsers.TabIndex = 1;
        btnNavUsers.Text = "  User Accounts";
        btnNavUsers.Click += btnNavUsers_Click;
        btnNavUsers.MouseEnter += SidebarButton_MouseEnter;
        btnNavUsers.MouseLeave += SidebarButton_MouseLeave;
        // 
        // btnNavDashboard
        // 
        btnNavDashboard.BackColor = Color.Transparent;
        btnNavDashboard.Dock = DockStyle.Top;
        btnNavDashboard.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnNavDashboard.ForeColor = Color.FromArgb(160, 165, 180);
        btnNavDashboard.Location = new Point(0, 41);
        btnNavDashboard.Name = "btnNavDashboard";
        btnNavDashboard.Padding = new Padding(22, 0, 0, 0);
        btnNavDashboard.Size = new Size(1100, 41);
        btnNavDashboard.TabIndex = 0;
        btnNavDashboard.Text = "  Dashboard";
        btnNavDashboard.Click += BtnNavDashboard_Click;
        btnNavDashboard.MouseEnter += SidebarButton_MouseEnter;
        btnNavDashboard.MouseLeave += SidebarButton_MouseLeave;
        // 
        // btnToggleSidebar
        // 
        btnToggleSidebar.BackColor = Color.Transparent;
        btnToggleSidebar.Dock = DockStyle.Top;
        btnToggleSidebar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnToggleSidebar.ForeColor = Color.White;
        btnToggleSidebar.Location = new Point(0, 0);
        btnToggleSidebar.Name = "btnToggleSidebar";
        btnToggleSidebar.Padding = new Padding(22, 0, 0, 0);
        btnToggleSidebar.Size = new Size(1100, 41);
        btnToggleSidebar.TabIndex = 0;
        btnToggleSidebar.Text = "≡";
        btnToggleSidebar.Click += BtnToggleSidebar_Click;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(15, 23, 42);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 64);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1100, 616);
        pnlContent.TabIndex = 2;
        pnlContent.Paint += pnlContent_Paint;
        // 
        // AdminPanel
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(27, 38, 59);
        ClientSize = new Size(1100, 680);
        Controls.Add(pnlContent);
        Controls.Add(pnlSidebar);
        Controls.Add(pnlAdminBanner);
        Controls.Add(pnlHeader);
        Name = "AdminPanel";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Barangay AQMS — Admin";
        Load += AdminPanel_Load_1;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picAdminAvatar).EndInit();
        pnlAdminBanner.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picAdminBanner).EndInit();
        pnlSidebar.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void ConfigureSidebarButtonAppearance(AntdUI.Button button)
    {
        // Set Image property if available
        var imageProp = button.GetType().GetProperty("Image");
        if (imageProp?.CanWrite == true && typeof(System.Drawing.Image).IsAssignableFrom(imageProp.PropertyType))
        {
            imageProp.SetValue(button, button.Icon);
        }

        // Set ImageSize property if available
        var imageSizeProp = button.GetType().GetProperty("ImageSize");
        if (imageSizeProp?.CanWrite == true && imageSizeProp.PropertyType == typeof(Size))
        {
            imageSizeProp.SetValue(button, new Size(24, 24));
        }

        // Set IconTextSpacing property if available (gap between icon and text)
        var iconTextSpacingProp = button.GetType().GetProperty("IconTextSpacing");
        if (iconTextSpacingProp?.CanWrite == true && iconTextSpacingProp.PropertyType == typeof(int))
        {
            iconTextSpacingProp.SetValue(button, 15);
        }

        // Set TextImageRelation property if available
        var textImageRelProp = button.GetType().GetProperty("TextImageRelation");
        if (textImageRelProp?.CanWrite == true && textImageRelProp.PropertyType.IsEnum)
        {
            var imageBeforeText = Enum.GetNames(textImageRelProp.PropertyType)
                .FirstOrDefault(n => n.Equals("ImageBeforeText", StringComparison.OrdinalIgnoreCase));
            if (imageBeforeText != null)
            {
                textImageRelProp.SetValue(button, Enum.Parse(textImageRelProp.PropertyType, imageBeforeText));
            }
        }

        // Set TextAlign property if available to MiddleLeft for consistent left alignment
        var textAlignProp = button.GetType().GetProperty("TextAlign");
        if (textAlignProp?.CanWrite == true && textAlignProp.PropertyType == typeof(ContentAlignment))
        {
            textAlignProp.SetValue(button, ContentAlignment.MiddleLeft);
        }

        // Set VerticalAlignment if available for better centering
        var vertAlignProp = button.GetType().GetProperty("VerticalAlignment");
        if (vertAlignProp?.CanWrite == true && vertAlignProp.PropertyType.IsEnum)
        {
            var middle = Enum.GetNames(vertAlignProp.PropertyType)
                .FirstOrDefault(n => n.Equals("Middle", StringComparison.OrdinalIgnoreCase));
            if (middle != null)
            {
                vertAlignProp.SetValue(button, Enum.Parse(vertAlignProp.PropertyType, middle));
            }
        }

        // Set Ghost property if available
        var ghostProp = button.GetType().GetProperty("Ghost");
        if (ghostProp?.CanWrite == true && ghostProp.PropertyType == typeof(bool))
        {
            ghostProp.SetValue(button, true);
        }

        // Set PaintImage property if available
        var paintImageProp = button.GetType().GetProperty("PaintImage");
        if (paintImageProp?.CanWrite == true && paintImageProp.PropertyType == typeof(bool))
        {
            paintImageProp.SetValue(button, true);
        }
    }
}
