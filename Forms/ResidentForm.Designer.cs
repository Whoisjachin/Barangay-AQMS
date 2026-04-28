namespace BrgyAQMS.Forms;

partial class ResidentForm
{
    private System.ComponentModel.IContainer components = null;

    // Banner
    private Panel pnlHeroBanner = null!;
    private PictureBox picHeroBanner = null!;

    // Form Section
    private GroupBox gbResidentForm = null!;
    private Label lblFullName = null!;
    private Label lblAddress = null!;
    private Label lblContact = null!;
    private Label lblBarangay = null!;
    private Guna.UI2.WinForms.Guna2TextBox txtName = null!;
    private Guna.UI2.WinForms.Guna2TextBox txtAddress = null!;
    private Guna.UI2.WinForms.Guna2TextBox txtContact = null!;
    private Guna.UI2.WinForms.Guna2ComboBox cmbBarangay = null!;

    // Search Section
    private Guna.UI2.WinForms.Guna2TextBox txtSearch = null!;

    // Buttons
    private Guna.UI2.WinForms.Guna2Button btnSave = null!;
    private Guna.UI2.WinForms.Guna2Button btnClear = null!;
    private Guna.UI2.WinForms.Guna2Button btnEdit = null!;
    private Guna.UI2.WinForms.Guna2Button btnDelete = null!;

    // Status & Loading
    private Label lblStatus = null!;
    private Label lblLoading = null!;

    // Grid Section
    private Guna.UI2.WinForms.Guna2DataGridView dgvResidents = null!;
    private Guna.UI2.WinForms.Guna2PictureBox picEmptyState = null!;
    private Label lblEmptyState = null!;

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
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges17 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges18 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges19 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges20 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        pnlHeroBanner = new Panel();
        picHeroBanner = new PictureBox();
        gbResidentForm = new GroupBox();
        lblStatus = new Label();
        btnDelete = new Guna2Button();
        btnEdit = new Guna2Button();
        btnClear = new Guna2Button();
        btnSave = new Guna2Button();
        txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
        cmbBarangay = new Guna.UI2.WinForms.Guna2ComboBox();
        lblBarangay = new Label();
        txtContact = new Guna.UI2.WinForms.Guna2TextBox();
        lblContact = new Label();
        txtAddress = new Guna.UI2.WinForms.Guna2TextBox();
        lblAddress = new Label();
        txtName = new Guna.UI2.WinForms.Guna2TextBox();
        lblFullName = new Label();
        lblLoading = new Label();
        dgvResidents = new Guna2DataGridView();
        dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
        picEmptyState = new Guna.UI2.WinForms.Guna2PictureBox();
        lblEmptyState = new Label();
        pnlHeroBanner.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picHeroBanner).BeginInit();
        gbResidentForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvResidents).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picEmptyState).BeginInit();
        SuspendLayout();
        // 
        // pnlHeroBanner
        // 
        pnlHeroBanner.BackColor = Color.FromArgb(240, 245, 255);
        pnlHeroBanner.Controls.Add(picHeroBanner);
        pnlHeroBanner.Dock = DockStyle.Top;
        pnlHeroBanner.Location = new Point(20, 20);
        pnlHeroBanner.Name = "pnlHeroBanner";
        pnlHeroBanner.Size = new Size(1003, 220);
        pnlHeroBanner.TabIndex = 0;
        // 
        // picHeroBanner
        // 
        picHeroBanner.BackColor = Color.Transparent;
        picHeroBanner.Dock = DockStyle.Fill;
        picHeroBanner.Location = new Point(0, 0);
        picHeroBanner.Name = "picHeroBanner";
        picHeroBanner.Size = new Size(1003, 220);
        picHeroBanner.SizeMode = PictureBoxSizeMode.StretchImage;
        picHeroBanner.TabIndex = 0;
        picHeroBanner.TabStop = false;
        picHeroBanner.Click += picHeroBanner_Click;
        // 
        // gbResidentForm
        // 
        gbResidentForm.BackColor = Color.White;
        gbResidentForm.Controls.Add(lblStatus);
        gbResidentForm.Controls.Add(btnDelete);
        gbResidentForm.Controls.Add(btnEdit);
        gbResidentForm.Controls.Add(btnClear);
        gbResidentForm.Controls.Add(btnSave);
        gbResidentForm.Controls.Add(txtSearch);
        gbResidentForm.Controls.Add(cmbBarangay);
        gbResidentForm.Controls.Add(lblBarangay);
        gbResidentForm.Controls.Add(txtContact);
        gbResidentForm.Controls.Add(lblContact);
        gbResidentForm.Controls.Add(txtAddress);
        gbResidentForm.Controls.Add(lblAddress);
        gbResidentForm.Controls.Add(txtName);
        gbResidentForm.Controls.Add(lblFullName);
        gbResidentForm.Dock = DockStyle.Top;
        gbResidentForm.Location = new Point(20, 240);
        gbResidentForm.Name = "gbResidentForm";
        gbResidentForm.Size = new Size(1003, 175);
        gbResidentForm.TabIndex = 1;
        gbResidentForm.TabStop = false;
        gbResidentForm.Text = "Resident Information";
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(20, 150);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(0, 15);
        lblStatus.TabIndex = 9;
        lblStatus.Visible = false;
        // 
        // btnDelete
        // 
        btnDelete.BorderRadius = 8;
        btnDelete.CustomizableEdges = customizableEdges1;
        btnDelete.DisabledState.BorderColor = Color.FromArgb(191, 191, 191);
        btnDelete.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
        btnDelete.DisabledState.ForeColor = Color.FromArgb(166, 166, 166);
        btnDelete.FillColor = Color.FromArgb(0, 53, 128);
        btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(721, 100);
        btnDelete.Name = "btnDelete";
        btnDelete.ShadowDecoration.CustomizableEdges = customizableEdges2;
        btnDelete.Size = new Size(100, 36);
        btnDelete.TabIndex = 8;
        btnDelete.Text = " DELETE";
        btnDelete.Click += BtnDelete_Click;
        // 
        // btnEdit
        // 
        btnEdit.BorderRadius = 8;
        btnEdit.CustomizableEdges = customizableEdges3;
        btnEdit.DisabledState.BorderColor = Color.FromArgb(191, 191, 191);
        btnEdit.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
        btnEdit.DisabledState.ForeColor = Color.FromArgb(166, 166, 166);
        btnEdit.FillColor = Color.FromArgb(0, 53, 128);
        btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnEdit.ForeColor = Color.White;
        btnEdit.Location = new Point(827, 100);
        btnEdit.Name = "btnEdit";
        btnEdit.ShadowDecoration.CustomizableEdges = customizableEdges4;
        btnEdit.Size = new Size(90, 36);
        btnEdit.TabIndex = 7;
        btnEdit.Text = " EDIT";
        btnEdit.Click += BtnEdit_Click;
        // 
        // btnClear
        // 
        btnClear.BorderRadius = 8;
        btnClear.CustomizableEdges = customizableEdges5;
        btnClear.DisabledState.BorderColor = Color.FromArgb(191, 191, 191);
        btnClear.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
        btnClear.DisabledState.ForeColor = Color.FromArgb(166, 166, 166);
        btnClear.FillColor = Color.FromArgb(0, 53, 128);
        btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnClear.ForeColor = Color.White;
        btnClear.Location = new Point(625, 100);
        btnClear.Name = "btnClear";
        btnClear.ShadowDecoration.CustomizableEdges = customizableEdges6;
        btnClear.Size = new Size(90, 36);
        btnClear.TabIndex = 6;
        btnClear.Text = " CLEAR";
        btnClear.Click += BtnClear_Click;
        // 
        // btnSave
        // 
        btnSave.BorderRadius = 8;
        btnSave.CustomizableEdges = customizableEdges7;
        btnSave.DisabledState.BorderColor = Color.FromArgb(191, 191, 191);
        btnSave.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
        btnSave.DisabledState.ForeColor = Color.FromArgb(166, 166, 166);
        btnSave.FillColor = Color.FromArgb(0, 53, 128);
        btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(529, 100);
        btnSave.Name = "btnSave";
        btnSave.ShadowDecoration.CustomizableEdges = customizableEdges8;
        btnSave.Size = new Size(90, 36);
        btnSave.TabIndex = 5;
        btnSave.Text = " SAVE";
        btnSave.Click += BtnSave_Click;
        // 
        // txtSearch
        // 
        txtSearch.BorderColor = Color.FromArgb(230, 235, 245);
        txtSearch.BorderRadius = 8;
        txtSearch.Cursor = Cursors.IBeam;
        txtSearch.CustomizableEdges = customizableEdges9;
        txtSearch.DefaultText = "";
        txtSearch.DisabledState.BorderColor = Color.FromArgb(226, 226, 226);
        txtSearch.DisabledState.FillColor = Color.FromArgb(240, 240, 240);
        txtSearch.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
        txtSearch.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
        txtSearch.FocusedState.BorderColor = Color.FromArgb(0, 53, 128);
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.ForeColor = Color.FromArgb(60, 60, 60);
        txtSearch.HoverState.BorderColor = Color.FromArgb(0, 53, 128);
        txtSearch.Location = new Point(20, 100);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderForeColor = Color.FromArgb(150, 150, 150);
        txtSearch.PlaceholderText = "🔎 Search by Name or ID...";
        txtSearch.SelectedText = "";
        txtSearch.ShadowDecoration.CustomizableEdges = customizableEdges10;
        txtSearch.Size = new Size(400, 36);
        txtSearch.TabIndex = 4;
        txtSearch.TextChanged += txtSearch_TextChanged;
        txtSearch.KeyDown += TxtSearch_KeyDown;
        // 
        // cmbBarangay
        // 
        cmbBarangay.BackColor = Color.Transparent;
        cmbBarangay.BorderColor = Color.FromArgb(230, 235, 245);
        cmbBarangay.BorderRadius = 8;
        cmbBarangay.CustomizableEdges = customizableEdges11;
        cmbBarangay.DrawMode = DrawMode.OwnerDrawFixed;
        cmbBarangay.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBarangay.FocusedColor = Color.FromArgb(0, 53, 128);
        cmbBarangay.FocusedState.BorderColor = Color.FromArgb(0, 53, 128);
        cmbBarangay.Font = new Font("Segoe UI", 10F);
        cmbBarangay.ForeColor = Color.FromArgb(60, 60, 60);
        cmbBarangay.ItemHeight = 30;
        cmbBarangay.Location = new Point(836, 45);
        cmbBarangay.Name = "cmbBarangay";
        cmbBarangay.ShadowDecoration.CustomizableEdges = customizableEdges12;
        cmbBarangay.Size = new Size(160, 36);
        cmbBarangay.TabIndex = 3;
        // 
        // lblBarangay
        // 
        lblBarangay.AutoSize = true;
        lblBarangay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBarangay.ForeColor = Color.FromArgb(0, 53, 128);
        lblBarangay.Location = new Point(836, 25);
        lblBarangay.Name = "lblBarangay";
        lblBarangay.Size = new Size(58, 15);
        lblBarangay.TabIndex = 10;
        lblBarangay.Text = "Barangay";
        // 
        // txtContact
        // 
        txtContact.BorderColor = Color.FromArgb(230, 235, 245);
        txtContact.BorderRadius = 8;
        txtContact.Cursor = Cursors.IBeam;
        txtContact.CustomizableEdges = customizableEdges13;
        txtContact.DefaultText = "";
        txtContact.DisabledState.BorderColor = Color.FromArgb(226, 226, 226);
        txtContact.DisabledState.FillColor = Color.FromArgb(240, 240, 240);
        txtContact.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
        txtContact.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
        txtContact.FocusedState.BorderColor = Color.FromArgb(0, 53, 128);
        txtContact.Font = new Font("Segoe UI", 10F);
        txtContact.ForeColor = Color.FromArgb(60, 60, 60);
        txtContact.HoverState.BorderColor = Color.FromArgb(0, 53, 128);
        txtContact.Location = new Point(580, 45);
        txtContact.Name = "txtContact";
        txtContact.PlaceholderForeColor = Color.FromArgb(150, 150, 150);
        txtContact.PlaceholderText = "09XXXXXXXXX";
        txtContact.SelectedText = "";
        txtContact.ShadowDecoration.CustomizableEdges = customizableEdges14;
        txtContact.Size = new Size(200, 36);
        txtContact.TabIndex = 2;
        // 
        // lblContact
        // 
        lblContact.AutoSize = true;
        lblContact.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblContact.ForeColor = Color.FromArgb(0, 53, 128);
        lblContact.Location = new Point(580, 25);
        lblContact.Name = "lblContact";
        lblContact.Size = new Size(99, 15);
        lblContact.TabIndex = 11;
        lblContact.Text = "Contact Number";
        // 
        // txtAddress
        // 
        txtAddress.BorderColor = Color.FromArgb(230, 235, 245);
        txtAddress.BorderRadius = 8;
        txtAddress.Cursor = Cursors.IBeam;
        txtAddress.CustomizableEdges = customizableEdges15;
        txtAddress.DefaultText = "";
        txtAddress.DisabledState.BorderColor = Color.FromArgb(226, 226, 226);
        txtAddress.DisabledState.FillColor = Color.FromArgb(240, 240, 240);
        txtAddress.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
        txtAddress.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
        txtAddress.FocusedState.BorderColor = Color.FromArgb(0, 53, 128);
        txtAddress.Font = new Font("Segoe UI", 10F);
        txtAddress.ForeColor = Color.FromArgb(60, 60, 60);
        txtAddress.HoverState.BorderColor = Color.FromArgb(0, 53, 128);
        txtAddress.Location = new Point(300, 45);
        txtAddress.Name = "txtAddress";
        txtAddress.PlaceholderForeColor = Color.FromArgb(150, 150, 150);
        txtAddress.PlaceholderText = "Enter address";
        txtAddress.SelectedText = "";
        txtAddress.ShadowDecoration.CustomizableEdges = customizableEdges16;
        txtAddress.Size = new Size(260, 36);
        txtAddress.TabIndex = 1;
        // 
        // lblAddress
        // 
        lblAddress.AutoSize = true;
        lblAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAddress.ForeColor = Color.FromArgb(0, 53, 128);
        lblAddress.Location = new Point(300, 25);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(51, 15);
        lblAddress.TabIndex = 12;
        lblAddress.Text = "Address";
        // 
        // txtName
        // 
        txtName.BorderColor = Color.FromArgb(230, 235, 245);
        txtName.BorderRadius = 8;
        txtName.Cursor = Cursors.IBeam;
        txtName.CustomizableEdges = customizableEdges17;
        txtName.DefaultText = "";
        txtName.DisabledState.BorderColor = Color.FromArgb(226, 226, 226);
        txtName.DisabledState.FillColor = Color.FromArgb(240, 240, 240);
        txtName.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
        txtName.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
        txtName.FocusedState.BorderColor = Color.FromArgb(0, 53, 128);
        txtName.Font = new Font("Segoe UI", 10F);
        txtName.ForeColor = Color.FromArgb(60, 60, 60);
        txtName.HoverState.BorderColor = Color.FromArgb(0, 53, 128);
        txtName.Location = new Point(20, 45);
        txtName.Name = "txtName";
        txtName.PlaceholderForeColor = Color.FromArgb(150, 150, 150);
        txtName.PlaceholderText = "Enter full name";
        txtName.SelectedText = "";
        txtName.ShadowDecoration.CustomizableEdges = customizableEdges18;
        txtName.Size = new Size(260, 36);
        txtName.TabIndex = 0;
        // 
        // lblFullName
        // 
        lblFullName.AutoSize = true;
        lblFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFullName.ForeColor = Color.FromArgb(0, 53, 128);
        lblFullName.Location = new Point(20, 25);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(62, 15);
        lblFullName.TabIndex = 13;
        lblFullName.Text = "Full Name";
        // 
        // lblLoading
        // 
        lblLoading.AutoSize = true;
        lblLoading.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
        lblLoading.ForeColor = Color.Gray;
        lblLoading.Location = new Point(473, 648);
        lblLoading.Name = "lblLoading";
        lblLoading.Size = new Size(68, 19);
        lblLoading.TabIndex = 12;
        lblLoading.Text = "Loading...";
        lblLoading.Visible = false;
        lblLoading.Click += lblLoading_Click;
        // 
        // dgvResidents
        // 
        dgvResidents.AllowUserToAddRows = false;
        dgvResidents.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
        dgvResidents.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(0, 53, 128);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvResidents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvResidents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvResidents.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 30, 50);
        dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(20, 184, 166);
        dataGridViewCellStyle3.SelectionForeColor = Color.White;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvResidents.DefaultCellStyle = dataGridViewCellStyle3;
        dgvResidents.Dock = DockStyle.Fill;
        dgvResidents.GridColor = Color.FromArgb(231, 229, 255);
        dgvResidents.Location = new Point(20, 415);
        dgvResidents.Margin = new Padding(0);
        dgvResidents.Name = "dgvResidents";
        dgvResidents.ReadOnly = true;
        dgvResidents.RowHeadersVisible = false;
        dgvResidents.RowTemplate.Height = 32;
        dgvResidents.Size = new Size(1003, 392);
        dgvResidents.TabIndex = 10;
        dgvResidents.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgvResidents.ThemeStyle.AlternatingRowsStyle.Font = null;
        dgvResidents.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
        dgvResidents.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
        dgvResidents.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
        dgvResidents.ThemeStyle.BackColor = Color.White;
        dgvResidents.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
        dgvResidents.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(0, 53, 128);
        dgvResidents.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvResidents.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvResidents.ThemeStyle.HeaderStyle.ForeColor = Color.White;
        dgvResidents.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvResidents.ThemeStyle.HeaderStyle.Height = 19;
        dgvResidents.ThemeStyle.ReadOnly = true;
        dgvResidents.ThemeStyle.RowsStyle.BackColor = Color.White;
        dgvResidents.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvResidents.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9.5F);
        dgvResidents.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(30, 30, 50);
        dgvResidents.ThemeStyle.RowsStyle.Height = 32;
        dgvResidents.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(20, 184, 166);
        dgvResidents.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
        dgvResidents.CellClick += DgvResidents_CellClick;
        // 
        // dataGridViewTextBoxColumn1
        // 
        dataGridViewTextBoxColumn1.HeaderText = "ID";
        dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
        dataGridViewTextBoxColumn1.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn2
        // 
        dataGridViewTextBoxColumn2.HeaderText = "Barangay";
        dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
        dataGridViewTextBoxColumn2.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn3
        // 
        dataGridViewTextBoxColumn3.HeaderText = "Name";
        dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
        dataGridViewTextBoxColumn3.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn4
        // 
        dataGridViewTextBoxColumn4.HeaderText = "Address";
        dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
        dataGridViewTextBoxColumn4.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn5
        // 
        dataGridViewTextBoxColumn5.HeaderText = "Contact";
        dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
        dataGridViewTextBoxColumn5.ReadOnly = true;
        // 
        // picEmptyState
        // 
        picEmptyState.Anchor = AnchorStyles.None;
        picEmptyState.BackColor = Color.Transparent;
        picEmptyState.CustomizableEdges = customizableEdges19;
        picEmptyState.ImageRotate = 0F;
        picEmptyState.Location = new Point(29, 53);
        picEmptyState.Name = "picEmptyState";
        picEmptyState.ShadowDecoration.CustomizableEdges = customizableEdges20;
        picEmptyState.Size = new Size(150, 150);
        picEmptyState.TabIndex = 11;
        picEmptyState.TabStop = false;
        picEmptyState.Visible = false;
        // 
        // lblEmptyState
        // 
        lblEmptyState.AutoSize = true;
        lblEmptyState.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblEmptyState.ForeColor = Color.FromArgb(138, 138, 138);
        lblEmptyState.Location = new Point(0, 0);
        lblEmptyState.Name = "lblEmptyState";
        lblEmptyState.Size = new Size(207, 20);
        lblEmptyState.TabIndex = 13;
        lblEmptyState.Text = "No Residents Registered Yet";
        lblEmptyState.TextAlign = ContentAlignment.MiddleCenter;
        lblEmptyState.Visible = false;
        // 
        // ResidentForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 249);
        ClientSize = new Size(1043, 827);
        Controls.Add(lblLoading);
        Controls.Add(picEmptyState);
        Controls.Add(lblEmptyState);
        Controls.Add(dgvResidents);
        Controls.Add(gbResidentForm);
        Controls.Add(pnlHeroBanner);
        Name = "ResidentForm";
        Padding = new Padding(20);
        Text = "Residents";
        pnlHeroBanner.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picHeroBanner).EndInit();
        gbResidentForm.ResumeLayout(false);
        gbResidentForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvResidents).EndInit();
        ((System.ComponentModel.ISupportInitialize)picEmptyState).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
}
