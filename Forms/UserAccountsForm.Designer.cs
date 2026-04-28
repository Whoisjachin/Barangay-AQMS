namespace BrgyAQMS.Forms;

using Guna.UI2.WinForms;

partial class UserAccountsForm
{
    private System.ComponentModel.IContainer components = null;

    // Left panel — Add Account (Guna2 themed)
    private Panel pnlLeft = null!;
    private Guna2Panel pnlAddUserCard = null!;
    private Guna2TextBox txtNewUsername = null!;
    private Panel pnlPassword = null!;
    private Guna2TextBox txtNewPassword = null!;
    private PictureBox picTogglePwd = null!;
    private Guna2ComboBox cmbNewBarangay = null!;
    private Guna2Button btnAddUser = null!;
    private Label lblUserStatus = null!;

    // Right panel — Staff Accounts (Modern white card)
    private Guna2Panel pnlRight = null!;
    private Panel pnlActions = null!;
    private Guna2DataGridView dgvUsers = null!;
    private PictureBox picEmptyUsers = null!;
    private Guna2Button btnDeactivate = null!;
    private Guna2Button btnReactivate = null!;
    private Guna2Button btnDeleteUser = null!;
    private Label lblUserCount = null!;

    // Labels
    private Label lblUsr = null!;
    private Label lblPwd = null!;
    private Label lblAssign = null!;
    private Panel pnlRightHead = null!;
    private Label lblUsersTitle = null!;

    // Grid columns
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1 = null!;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2 = null!;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3 = null!;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4 = null!;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5 = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();

        pnlLeft = new Panel();
        pnlAddUserCard = new Guna2Panel();
        lblUsr = new Label();
        txtNewUsername = new Guna2TextBox();
        lblPwd = new Label();
        pnlPassword = new Panel();
        txtNewPassword = new Guna2TextBox();
        picTogglePwd = new PictureBox();
        lblAssign = new Label();
        cmbNewBarangay = new Guna2ComboBox();
        btnAddUser = new Guna2Button();
        lblUserStatus = new Label();
        pnlRight = new Guna2Panel();
        pnlActions = new Panel();
        btnDeactivate = new Guna2Button();
        btnReactivate = new Guna2Button();
        btnDeleteUser = new Guna2Button();
        dgvUsers = new Guna2DataGridView();
        picEmptyUsers = new PictureBox();
        pnlRightHead = new Panel();
        lblUsersTitle = new Label();
        lblUserCount = new Label();
        dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();

        pnlLeft.SuspendLayout();
        pnlAddUserCard.SuspendLayout();
        pnlPassword.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picTogglePwd).BeginInit();
        pnlRight.SuspendLayout();
        pnlActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picEmptyUsers).BeginInit();
        pnlRightHead.SuspendLayout();
        SuspendLayout();

        // ═══════════════════════════════════════════════════════════════════
        // LEFT PANEL — Add User (Dark theme with Guna2 controls)
        // ═══════════════════════════════════════════════════════════════════

        pnlLeft.BackColor = Color.FromArgb(15, 23, 42);  // Dark background
        pnlLeft.Controls.Add(pnlAddUserCard);
        pnlLeft.Dock = DockStyle.Left;
        pnlLeft.Location = new Point(0, 0);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new Padding(20, 20, 20, 20);  // Increased padding for shadows
        pnlLeft.Size = new Size(380, 550);  // Wider to accommodate card
        pnlLeft.TabIndex = 1;

        // Add User Card Panel (Guna2Panel) - Modern white card styling with rounded edges
        pnlAddUserCard.BackColor = Color.White;
        pnlAddUserCard.FillColor = Color.White;
        pnlAddUserCard.BorderRadius = 16;  // Rounded corners
        pnlAddUserCard.BorderThickness = 0;
        pnlAddUserCard.Controls.Add(lblUsr);
        pnlAddUserCard.Controls.Add(txtNewUsername);
        pnlAddUserCard.Controls.Add(lblPwd);
        pnlAddUserCard.Controls.Add(pnlPassword);
        pnlAddUserCard.Controls.Add(lblAssign);
        pnlAddUserCard.Controls.Add(cmbNewBarangay);
        pnlAddUserCard.Controls.Add(btnAddUser);
        pnlAddUserCard.Controls.Add(lblUserStatus);
        pnlAddUserCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlAddUserCard.AutoScroll = false;
        pnlAddUserCard.Location = new Point(20, 20);
        pnlAddUserCard.Name = "pnlAddUserCard";
        pnlAddUserCard.Padding = new Padding(28, 28, 28, 28);  // Proper padding for content
        // Modern shadow effect
        pnlAddUserCard.ShadowDecoration.Enabled = true;
        pnlAddUserCard.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
        pnlAddUserCard.ShadowDecoration.Color = Color.FromArgb(40, 0, 0, 0);
        pnlAddUserCard.ShadowDecoration.Depth = 8;
        pnlAddUserCard.Size = new Size(340, 510);  // Larger card to fit all content
        pnlAddUserCard.TabIndex = 0;

        // Username Label
        lblUsr.AutoSize = true;
        lblUsr.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        lblUsr.ForeColor = Color.FromArgb(25, 40, 65);
        lblUsr.Location = new Point(28, 20);
        lblUsr.Name = "lblUsr";
        lblUsr.Size = new Size(63, 19);
        lblUsr.TabIndex = 0;
        lblUsr.Text = "USERNAME";

        // Username TextBox (Guna2TextBox)
        txtNewUsername.BorderColor = Color.FromArgb(200, 210, 220);
        txtNewUsername.BorderRadius = 12;
        txtNewUsername.BorderThickness = 1;
        txtNewUsername.Cursor = Cursors.IBeam;
        txtNewUsername.DefaultText = "";
        txtNewUsername.DisabledState.BorderColor = Color.FromArgb(226, 232, 240);
        txtNewUsername.DisabledState.FillColor = Color.FromArgb(245, 248, 250);
        txtNewUsername.DisabledState.ForeColor = Color.FromArgb(140, 150, 160);
        txtNewUsername.DisabledState.PlaceholderForeColor = Color.FromArgb(140, 150, 160);
        txtNewUsername.FillColor = Color.FromArgb(250, 252, 254);
        txtNewUsername.FocusedState.BorderColor = Color.FromArgb(52, 152, 219);
        txtNewUsername.Font = new Font("Segoe UI", 10f);
        txtNewUsername.ForeColor = Color.FromArgb(25, 40, 65);
        txtNewUsername.Location = new Point(28, 45);
        txtNewUsername.Name = "txtNewUsername";
        txtNewUsername.PasswordChar = '\0';
        txtNewUsername.PlaceholderForeColor = Color.FromArgb(140, 150, 160);
        txtNewUsername.PlaceholderText = "e.g. staff_cadulawan";
        txtNewUsername.SelectedText = "";
        txtNewUsername.Size = new Size(284, 40);
        txtNewUsername.TabIndex = 1;

        // Password Label
        lblPwd.AutoSize = true;
        lblPwd.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        lblPwd.ForeColor = Color.FromArgb(25, 40, 65);
        lblPwd.Location = new Point(28, 98);
        lblPwd.Name = "lblPwd";
        lblPwd.Size = new Size(57, 19);
        lblPwd.TabIndex = 2;
        lblPwd.Text = "PASSWORD";

        // Password Panel - Container for password textbox and toggle icon
        pnlPassword.BackColor = Color.FromArgb(250, 252, 254);
        pnlPassword.BorderStyle = BorderStyle.None;
        pnlPassword.Controls.Add(txtNewPassword);
        pnlPassword.Controls.Add(picTogglePwd);
        pnlPassword.Location = new Point(28, 123);
        pnlPassword.Name = "pnlPassword";
        pnlPassword.Size = new Size(284, 40);
        pnlPassword.TabIndex = 3;
        pnlPassword.Padding = new Padding(0);

        // Password TextBox (Guna2TextBox) - Full width with proper sizing
        txtNewPassword.BorderColor = Color.FromArgb(200, 210, 220);
        txtNewPassword.BorderRadius = 12;
        txtNewPassword.BorderThickness = 1;
        txtNewPassword.Cursor = Cursors.IBeam;
        txtNewPassword.DefaultText = "";
        txtNewPassword.DisabledState.BorderColor = Color.FromArgb(226, 232, 240);
        txtNewPassword.DisabledState.FillColor = Color.FromArgb(245, 248, 250);
        txtNewPassword.DisabledState.ForeColor = Color.FromArgb(140, 150, 160);
        txtNewPassword.DisabledState.PlaceholderForeColor = Color.FromArgb(140, 150, 160);
        txtNewPassword.FillColor = Color.FromArgb(250, 252, 254);
        txtNewPassword.FocusedState.BorderColor = Color.FromArgb(52, 152, 219);
        txtNewPassword.Font = new Font("Segoe UI", 10f);
        txtNewPassword.ForeColor = Color.FromArgb(25, 40, 65);
        txtNewPassword.Location = new Point(0, 0);
        txtNewPassword.Name = "txtNewPassword";
        txtNewPassword.PasswordChar = '•';
        txtNewPassword.PlaceholderForeColor = Color.FromArgb(140, 150, 160);
        txtNewPassword.PlaceholderText = "Min. 8 characters";
        txtNewPassword.SelectedText = "";
        txtNewPassword.Size = new Size(284, 40);
        txtNewPassword.TabIndex = 0;
        txtNewPassword.UseSystemPasswordChar = true;  // Start with HIDDEN mode (bullets)

        // Password Toggle Icon - Modern eye icon
        picTogglePwd.BackColor = Color.FromArgb(250, 252, 254);
        picTogglePwd.Cursor = Cursors.Hand;
        picTogglePwd.Location = new Point(255, 8);
        picTogglePwd.Name = "picTogglePwd";
        picTogglePwd.Size = new Size(24, 24);
        picTogglePwd.SizeMode = PictureBoxSizeMode.CenterImage;
        picTogglePwd.TabIndex = 1;
        picTogglePwd.TabStop = false;
        picTogglePwd.Click += picTogglePwd_Click;

        // Barangay Label
        lblAssign.AutoSize = true;
        lblAssign.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        lblAssign.ForeColor = Color.FromArgb(25, 40, 65);
        lblAssign.Location = new Point(28, 178);
        lblAssign.Name = "lblAssign";
        lblAssign.Size = new Size(110, 19);
        lblAssign.TabIndex = 4;
        lblAssign.Text = "ASSIGN BARANGAY";

        // Barangay ComboBox (Guna2ComboBox)
        cmbNewBarangay.BackColor = Color.FromArgb(250, 252, 254);
        cmbNewBarangay.BorderColor = Color.FromArgb(200, 210, 220);
        cmbNewBarangay.BorderRadius = 12;
        cmbNewBarangay.BorderThickness = 1;
        cmbNewBarangay.DrawMode = DrawMode.OwnerDrawFixed;
        cmbNewBarangay.DropDownHeight = 200;
        cmbNewBarangay.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbNewBarangay.FillColor = Color.FromArgb(250, 252, 254);
        cmbNewBarangay.FocusedState.BorderColor = Color.FromArgb(52, 152, 219);
        cmbNewBarangay.Font = new Font("Segoe UI", 10f);
        cmbNewBarangay.ForeColor = Color.FromArgb(25, 40, 65);
        cmbNewBarangay.ItemHeight = 30;
        cmbNewBarangay.Location = new Point(28, 203);
        cmbNewBarangay.Name = "cmbNewBarangay";
        cmbNewBarangay.Size = new Size(284, 40);
        cmbNewBarangay.TabIndex = 5;

        // Add User Button (Guna2Button)
        btnAddUser.Animated = true;
        btnAddUser.AutoRoundedCorners = true;
        btnAddUser.BorderRadius = 14;
        btnAddUser.Cursor = Cursors.Hand;
        btnAddUser.DisabledState.BorderColor = Color.FromArgb(166, 166, 166);
        btnAddUser.DisabledState.CustomBorderColor = Color.FromArgb(166, 166, 166);
        btnAddUser.DisabledState.FillColor = Color.FromArgb(200, 200, 200);
        btnAddUser.DisabledState.ForeColor = Color.FromArgb(140, 140, 140);
        btnAddUser.FillColor = Color.FromArgb(25, 40, 65);
        btnAddUser.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        btnAddUser.ForeColor = Color.White;
        btnAddUser.Location = new Point(28, 263);
        btnAddUser.Name = "btnAddUser";
        btnAddUser.Size = new Size(284, 45);
        btnAddUser.TabIndex = 6;
        btnAddUser.Text = "⊕ ADD ACCOUNT";
        btnAddUser.Click += btnAddUser_Click;
        btnAddUser.ShadowDecoration.Enabled = true;
        btnAddUser.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
        btnAddUser.ShadowDecoration.Color = Color.FromArgb(40, 25, 40, 65);
        btnAddUser.ShadowDecoration.Depth = 6;

        // User Status Message
        lblUserStatus.AutoSize = true;
        lblUserStatus.Font = new Font("Segoe UI", 9f);
        lblUserStatus.Location = new Point(28, 320);
        lblUserStatus.Name = "lblUserStatus";
        lblUserStatus.Size = new Size(0, 15);
        lblUserStatus.TabIndex = 7;
        lblUserStatus.Visible = false;

        // ═══════════════════════════════════════════════════════════════════
        // RIGHT PANEL — Staff Accounts Grid (Modern white card)
        // ═══════════════════════════════════════════════════════════════════

        pnlRight.BackColor = Color.FromArgb(15, 23, 42);
        pnlRight.FillColor = Color.White;
        pnlRight.BorderRadius = 16;
        pnlRight.BorderThickness = 0;
        pnlRight.Controls.Add(pnlActions);
        pnlRight.Controls.Add(dgvUsers);
        pnlRight.Controls.Add(picEmptyUsers);
        pnlRight.Controls.Add(pnlRightHead);
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Location = new Point(380, 0);  // Updated to match new left panel width
        pnlRight.Name = "pnlRight";
        pnlRight.Padding = new Padding(20, 16, 20, 16);
        pnlRight.ShadowDecoration.Enabled = true;
        pnlRight.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
        pnlRight.ShadowDecoration.Color = Color.FromArgb(40, 0, 0, 0);
        pnlRight.ShadowDecoration.Depth = 8;
        pnlRight.Size = new Size(514, 550);
        pnlRight.TabIndex = 0;

        // Action Buttons Panel - Modern outline style buttons
        pnlActions.BackColor = Color.Transparent;
        pnlActions.Controls.Add(btnDeactivate);
        pnlActions.Controls.Add(btnReactivate);
        pnlActions.Controls.Add(btnDeleteUser);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.Location = new Point(20, 498);
        pnlActions.Name = "pnlActions";
        pnlActions.Padding = new Padding(0, 8, 0, 0);
        pnlActions.Size = new Size(514, 52);
        pnlActions.TabIndex = 0;

        // Deactivate Button - Modern outline style (Orange)
        btnDeactivate.Animated = true;
        btnDeactivate.AutoRoundedCorners = true;
        btnDeactivate.BackColor = Color.Transparent;
        btnDeactivate.BorderColor = Color.FromArgb(245, 158, 11);  // Orange
        btnDeactivate.BorderRadius = 6;
        btnDeactivate.BorderThickness = 2;
        btnDeactivate.Cursor = Cursors.Hand;
        btnDeactivate.CustomizableEdges = null;
        btnDeactivate.DisabledState.BorderColor = Color.FromArgb(200, 200, 200);
        btnDeactivate.DisabledState.CustomBorderColor = Color.FromArgb(200, 200, 200);
        btnDeactivate.DisabledState.FillColor = Color.White;
        btnDeactivate.DisabledState.ForeColor = Color.FromArgb(140, 140, 140);
        btnDeactivate.FillColor = Color.White;  // Transparent fill
        btnDeactivate.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnDeactivate.ForeColor = Color.FromArgb(245, 158, 11);  // Orange text
        btnDeactivate.HoverState.BorderColor = Color.FromArgb(245, 158, 11);
        btnDeactivate.HoverState.FillColor = Color.FromArgb(255, 250, 240);  // Light orange hover
        btnDeactivate.Location = new Point(0, 8);
        btnDeactivate.Name = "btnDeactivate";
        btnDeactivate.Size = new Size(155, 36);
        btnDeactivate.TabIndex = 0;
        btnDeactivate.Text = "DEACTIVATE";
        btnDeactivate.Click += btnDeactivate_Click;

        // Reactivate Button - Modern outline style (Blue)
        btnReactivate.Animated = true;
        btnReactivate.AutoRoundedCorners = true;
        btnReactivate.BackColor = Color.Transparent;
        btnReactivate.BorderColor = Color.FromArgb(21, 101, 192);  // Blue
        btnReactivate.BorderRadius = 6;
        btnReactivate.BorderThickness = 2;
        btnReactivate.Cursor = Cursors.Hand;
        btnReactivate.CustomizableEdges = null;
        btnReactivate.DisabledState.BorderColor = Color.FromArgb(200, 200, 200);
        btnReactivate.DisabledState.CustomBorderColor = Color.FromArgb(200, 200, 200);
        btnReactivate.DisabledState.FillColor = Color.White;
        btnReactivate.DisabledState.ForeColor = Color.FromArgb(140, 140, 140);
        btnReactivate.FillColor = Color.White;  // Transparent fill
        btnReactivate.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnReactivate.ForeColor = Color.FromArgb(21, 101, 192);  // Blue text
        btnReactivate.HoverState.BorderColor = Color.FromArgb(21, 101, 192);
        btnReactivate.HoverState.FillColor = Color.FromArgb(240, 248, 255);  // Light blue hover
        btnReactivate.Location = new Point(161, 8);
        btnReactivate.Name = "btnReactivate";
        btnReactivate.Size = new Size(155, 36);
        btnReactivate.TabIndex = 1;
        btnReactivate.Text = "REACTIVATE";
        btnReactivate.Click += btnReactivate_Click;

        // Delete Button - Modern outline style (Red) with trash icon
        btnDeleteUser.Animated = true;
        btnDeleteUser.AutoRoundedCorners = true;
        btnDeleteUser.BackColor = Color.Transparent;
        btnDeleteUser.BorderColor = Color.FromArgb(220, 38, 38);  // Red
        btnDeleteUser.BorderRadius = 6;
        btnDeleteUser.BorderThickness = 2;
        btnDeleteUser.Cursor = Cursors.Hand;
        btnDeleteUser.CustomizableEdges = null;
        btnDeleteUser.DisabledState.BorderColor = Color.FromArgb(200, 200, 200);
        btnDeleteUser.DisabledState.CustomBorderColor = Color.FromArgb(200, 200, 200);
        btnDeleteUser.DisabledState.FillColor = Color.White;
        btnDeleteUser.DisabledState.ForeColor = Color.FromArgb(140, 140, 140);
        btnDeleteUser.FillColor = Color.White;  // Transparent fill
        btnDeleteUser.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnDeleteUser.ForeColor = Color.FromArgb(220, 38, 38);  // Red text
        btnDeleteUser.HoverState.BorderColor = Color.FromArgb(220, 38, 38);
        btnDeleteUser.HoverState.FillColor = Color.FromArgb(255, 240, 240);  // Light red hover
        btnDeleteUser.Location = new Point(322, 8);
        btnDeleteUser.Name = "btnDeleteUser";
        btnDeleteUser.Size = new Size(192, 36);
        btnDeleteUser.TabIndex = 2;
        btnDeleteUser.Text = "🗑 DELETE ACCOUNT";
        btnDeleteUser.Click += btnDeleteUser_Click;

        // Data Grid View (Guna2DataGridView) - Modern styling with light theme
        dgvUsers.AllowUserToAddRows = false;
        dgvUsers.AllowUserToDeleteRows = false;
        dgvUsers.AllowUserToResizeRows = false;
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUsers.BackgroundColor = Color.White;  // White background for card
        dgvUsers.BorderStyle = BorderStyle.None;
        dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvUsers.ColumnHeadersHeight = 40;  // Taller headers for modern look
        dgvUsers.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
        dgvUsers.Dock = DockStyle.Fill;
        dgvUsers.EnableHeadersVisualStyles = false;
        dgvUsers.GridColor = Color.FromArgb(230, 235, 245);  // Light gray grid lines
        dgvUsers.Location = new Point(20, 60);
        dgvUsers.MultiSelect = false;
        dgvUsers.Name = "dgvUsers";
        dgvUsers.ReadOnly = true;
        dgvUsers.RowHeadersVisible = false;
        dgvUsers.RowTemplate.Height = 38;  // Modern row height
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUsers.Size = new Size(514, 438);
        dgvUsers.TabIndex = 1;
        dgvUsers.CellFormatting += dgvUsers_CellFormatting;

        // Empty Users Picture (shown when no accounts)
        picEmptyUsers.Anchor = AnchorStyles.None;
        picEmptyUsers.BackColor = Color.Transparent;
        picEmptyUsers.Location = new Point(177, 220);
        picEmptyUsers.Name = "picEmptyUsers";
        picEmptyUsers.Size = new Size(160, 160);
        picEmptyUsers.SizeMode = PictureBoxSizeMode.Zoom;
        picEmptyUsers.TabIndex = 2;
        picEmptyUsers.TabStop = false;
        picEmptyUsers.Visible = false;

        // Right Panel Header - Modern styling
        pnlRightHead.BackColor = Color.Transparent;
        pnlRightHead.Controls.Add(lblUsersTitle);
        pnlRightHead.Controls.Add(lblUserCount);
        pnlRightHead.Dock = DockStyle.Top;
        pnlRightHead.Location = new Point(20, 16);
        pnlRightHead.Name = "pnlRightHead";
        pnlRightHead.Size = new Size(514, 44);
        pnlRightHead.TabIndex = 3;

        // Users Title - Modern dark blue uppercase
        lblUsersTitle.AutoSize = true;
        lblUsersTitle.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
        lblUsersTitle.ForeColor = Color.FromArgb(25, 40, 65);  // Dark blue
        lblUsersTitle.Location = new Point(0, 8);
        lblUsersTitle.Name = "lblUsersTitle";
        lblUsersTitle.Size = new Size(137, 25);
        lblUsersTitle.TabIndex = 0;
        lblUsersTitle.Text = "STAFF ACCOUNTS";

        // User Count Label - Light gray
        lblUserCount.AutoSize = true;
        lblUserCount.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
        lblUserCount.ForeColor = Color.FromArgb(140, 150, 160);
        lblUserCount.Location = new Point(180, 14);
        lblUserCount.Name = "lblUserCount";
        lblUserCount.Size = new Size(0, 15);
        lblUserCount.TabIndex = 1;

        // ═══════════════════════════════════════════════════════════════════
        // GRID COLUMNS
        // ═══════════════════════════════════════════════════════════════════

        dataGridViewTextBoxColumn1.HeaderText = "ID";
        dataGridViewTextBoxColumn1.Name = "colId";
        dataGridViewTextBoxColumn1.ReadOnly = true;

        dataGridViewTextBoxColumn2.HeaderText = "Username";
        dataGridViewTextBoxColumn2.Name = "colUsername";
        dataGridViewTextBoxColumn2.ReadOnly = true;

        dataGridViewTextBoxColumn3.HeaderText = "Role";
        dataGridViewTextBoxColumn3.Name = "colRole";
        dataGridViewTextBoxColumn3.ReadOnly = true;

        dataGridViewTextBoxColumn4.HeaderText = "Barangay";
        dataGridViewTextBoxColumn4.Name = "colBarangay";
        dataGridViewTextBoxColumn4.ReadOnly = true;

        dataGridViewTextBoxColumn5.HeaderText = "Status";
        dataGridViewTextBoxColumn5.Name = "colStatus";
        dataGridViewTextBoxColumn5.ReadOnly = true;

        // ═══════════════════════════════════════════════════════════════════
        // FORM
        // ═══════════════════════════════════════════════════════════════════

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(15, 23, 42);  // #0F172A
        ClientSize = new Size(894, 550);
        Controls.Add(pnlRight);
        Controls.Add(pnlLeft);
        Name = "UserAccountsForm";
        Text = "Staff Account Management";
        pnlLeft.ResumeLayout(false);
        pnlLeft.PerformLayout();
        pnlAddUserCard.ResumeLayout(false);
        pnlAddUserCard.PerformLayout();
        pnlPassword.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picTogglePwd).EndInit();
        pnlRight.ResumeLayout(false);
        pnlActions.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
        ((System.ComponentModel.ISupportInitialize)picEmptyUsers).EndInit();
        pnlRightHead.ResumeLayout(false);
        pnlRightHead.PerformLayout();
        ResumeLayout(false);
    }
}
