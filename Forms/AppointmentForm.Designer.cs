using Guna.UI2.WinForms;

namespace BrgyAQMS.Forms;

partial class AppointmentForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlHeroBanner = null!;
    private PictureBox picHeroBanner = null!;
    private PictureBox picEmptyState = null!;
    private GroupBox gbSchedule = null!;
    private ComboBox cmbService = null!;
    private Guna2ComboBox gunaServicePicker = null!;
    private Label lblService = null!;
    private ComboBox cmbResident = null!;
    private ListBox lstResidentSuggestions = null!;
    private DateTimePicker dtpDate = null!;
    private DateTimePicker dtpTime = null!;
    private TextBox txtNotes = null!;
    private TextBox txtSearch = null!;
    private Button btnSchedule = null!;
    private Button btnCancelAppt = null!;
    private Button btnSearch = null!;
    private Label lblStatus = null!;
    private Label lblLoading = null!;
    private DataGridView dgvAppointments = null!;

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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        pnlHeroBanner = new Panel();
        picHeroBanner = new PictureBox();
        picEmptyState = new PictureBox();
        gbSchedule = new GroupBox();
        label1 = new Label();
        lblResident = new Label();
        cmbResident = new ComboBox();
        lstResidentSuggestions = new ListBox();
        lblDatePicker = new Label();
        dtpDate = new DateTimePicker();
        lblService = new Label();
        cmbService = new ComboBox();
        dtpTime = new DateTimePicker();
        gunaServicePicker = new Guna2ComboBox();
        lblNotes = new Label();
        txtNotes = new TextBox();
        btnSearch = new Button();
        txtSearch = new TextBox();
        btnSchedule = new Button();
        btnCancelAppt = new Button();
        lblStatus = new Label();
        label3 = new Label();
        lblLoading = new Label();
        dgvAppointments = new DataGridView();
        dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
        pnlHeroBanner.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picHeroBanner).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picEmptyState).BeginInit();
        gbSchedule.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
        SuspendLayout();
        // 
        // pnlHeroBanner
        // 
        pnlHeroBanner.BackColor = Color.FromArgb(0, 53, 128);
        pnlHeroBanner.Controls.Add(picHeroBanner);
        pnlHeroBanner.Dock = DockStyle.Top;
        pnlHeroBanner.Location = new Point(23, 27);
        pnlHeroBanner.Margin = new Padding(3, 4, 3, 4);
        pnlHeroBanner.Name = "pnlHeroBanner";
        pnlHeroBanner.Size = new Size(1341, 120);
        pnlHeroBanner.TabIndex = 2;
        // 
        // picHeroBanner
        // 
        picHeroBanner.BackColor = Color.Transparent;
        picHeroBanner.Dock = DockStyle.Fill;
        picHeroBanner.Location = new Point(0, 0);
        picHeroBanner.Margin = new Padding(3, 4, 3, 4);
        picHeroBanner.Name = "picHeroBanner";
        picHeroBanner.Size = new Size(1341, 120);
        picHeroBanner.SizeMode = PictureBoxSizeMode.Zoom;
        picHeroBanner.TabIndex = 0;
        picHeroBanner.TabStop = false;
        picHeroBanner.Click += picHeroBanner_Click;
        // 
        // picEmptyState
        // 
        picEmptyState.Anchor = AnchorStyles.None;
        picEmptyState.BackColor = Color.Transparent;
        picEmptyState.Location = new Point(556, 516);
        picEmptyState.Margin = new Padding(3, 4, 3, 4);
        picEmptyState.Name = "picEmptyState";
        picEmptyState.Size = new Size(229, 267);
        picEmptyState.SizeMode = PictureBoxSizeMode.Zoom;
        picEmptyState.TabIndex = 3;
        picEmptyState.TabStop = false;
        picEmptyState.Visible = false;
        // 
        // gbSchedule
        // 
        gbSchedule.BackColor = Color.White;
        gbSchedule.Controls.Add(label1);
        gbSchedule.Controls.Add(lblResident);
        gbSchedule.Controls.Add(cmbResident);
        gbSchedule.Controls.Add(lstResidentSuggestions);
        gbSchedule.Controls.Add(lblDatePicker);
        gbSchedule.Controls.Add(dtpDate);
        gbSchedule.Controls.Add(lblService);
        gbSchedule.Controls.Add(cmbService);
        gbSchedule.Controls.Add(dtpTime);
        gbSchedule.Controls.Add(gunaServicePicker);
        gbSchedule.Controls.Add(lblNotes);
        gbSchedule.Controls.Add(txtNotes);
        gbSchedule.Controls.Add(btnSearch);
        gbSchedule.Controls.Add(txtSearch);
        gbSchedule.Controls.Add(btnSchedule);
        gbSchedule.Controls.Add(btnCancelAppt);
        gbSchedule.Controls.Add(lblStatus);
        gbSchedule.Location = new Point(23, 155);
        gbSchedule.Margin = new Padding(3, 4, 3, 4);
        gbSchedule.Name = "gbSchedule";
        gbSchedule.Padding = new Padding(3, 4, 3, 4);
        gbSchedule.Size = new Size(1407, 220);
        gbSchedule.TabIndex = 0;
        gbSchedule.TabStop = false;
        gbSchedule.Text = "Schedule Appointment";
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        label1.ForeColor = Color.FromArgb(0, 53, 128);
        label1.Location = new Point(533, 20);
        label1.Name = "label1";
        label1.Size = new Size(90, 20);
        label1.TabIndex = 1003;
        label1.Text = "Time Picker";
        // 
        // lblResident
        // 
        lblResident.AutoSize = true;
        lblResident.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblResident.ForeColor = Color.FromArgb(0, 53, 128);
        lblResident.Location = new Point(20, 22);
        lblResident.Name = "lblResident";
        lblResident.Size = new Size(70, 20);
        lblResident.TabIndex = 1000;
        lblResident.Text = "Resident";
        // 
        // cmbResident
        // 
        cmbResident.Font = new Font("Segoe UI", 10F);
        cmbResident.FormattingEnabled = true;
        cmbResident.Location = new Point(20, 44);
        cmbResident.Margin = new Padding(3, 4, 3, 4);
        cmbResident.Name = "cmbResident";
        cmbResident.Size = new Size(210, 31);
        cmbResident.TabIndex = 0;
        // 
        // lstResidentSuggestions
        // 
        lstResidentSuggestions.BorderStyle = BorderStyle.FixedSingle;
        lstResidentSuggestions.Font = new Font("Segoe UI", 10F);
        lstResidentSuggestions.Location = new Point(20, 74);
        lstResidentSuggestions.Margin = new Padding(3, 4, 3, 4);
        lstResidentSuggestions.Name = "lstResidentSuggestions";
        lstResidentSuggestions.Size = new Size(200, 94);
        lstResidentSuggestions.TabIndex = 0;
        lstResidentSuggestions.Visible = false;
        // 
        // lblDatePicker
        // 
        lblDatePicker.AutoSize = true;
        lblDatePicker.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDatePicker.ForeColor = Color.FromArgb(0, 53, 128);
        lblDatePicker.Location = new Point(236, 22);
        lblDatePicker.Name = "lblDatePicker";
        lblDatePicker.Size = new Size(88, 20);
        lblDatePicker.TabIndex = 1001;
        lblDatePicker.Text = "Date Picker";
        // 
        // dtpDate
        // 
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(236, 44);
        dtpDate.Margin = new Padding(3, 4, 3, 4);
        dtpDate.Name = "dtpDate";
        dtpDate.Size = new Size(160, 27);
        dtpDate.TabIndex = 1;
        // 
        // lblService
        // 
        lblService.AutoSize = true;
        lblService.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblService.ForeColor = Color.FromArgb(0, 53, 128);
        lblService.Location = new Point(20, 82);
        lblService.Name = "lblService";
        lblService.Size = new Size(147, 20);
        lblService.TabIndex = 999;
        lblService.Text = "Service / Document";
        // 
        // cmbService
        // 
        cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbService.FormattingEnabled = true;
        cmbService.Location = new Point(20, 104);
        cmbService.Margin = new Padding(3, 4, 3, 4);
        cmbService.Name = "cmbService";
        cmbService.Size = new Size(376, 28);
        cmbService.TabIndex = 2;
        // 
        // dtpTime
        // 
        dtpTime.Format = DateTimePickerFormat.Time;
        dtpTime.Location = new Point(420, 44);
        dtpTime.Margin = new Padding(3, 4, 3, 4);
        dtpTime.Name = "dtpTime";
        dtpTime.ShowUpDown = true;
        dtpTime.Size = new Size(164, 27);
        dtpTime.TabIndex = 2;
        // 
        // gunaServicePicker
        // 
        gunaServicePicker.BackColor = Color.Transparent;
        gunaServicePicker.CustomizableEdges = customizableEdges1;
        gunaServicePicker.DrawMode = DrawMode.OwnerDrawFixed;
        gunaServicePicker.DropDownStyle = ComboBoxStyle.DropDownList;
        gunaServicePicker.FocusedColor = Color.Empty;
        gunaServicePicker.Font = new Font("Segoe UI", 10F);
        gunaServicePicker.ForeColor = Color.FromArgb(68, 88, 112);
        gunaServicePicker.FormattingEnabled = true;
        gunaServicePicker.ItemHeight = 30;
        gunaServicePicker.Location = new Point(20, 104);
        gunaServicePicker.Margin = new Padding(3, 4, 3, 4);
        gunaServicePicker.Name = "gunaServicePicker";
        gunaServicePicker.ShadowDecoration.CustomizableEdges = customizableEdges2;
        gunaServicePicker.Size = new Size(376, 36);
        gunaServicePicker.TabIndex = 2;
        gunaServicePicker.Visible = false;
        gunaServicePicker.SelectedIndexChanged += gunaServicePicker_SelectedIndexChanged;
        // 
        // lblNotes
        // 
        lblNotes.Location = new Point(0, 0);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new Size(100, 23);
        lblNotes.TabIndex = 1002;
        // 
        // txtNotes
        // 
        txtNotes.Location = new Point(20, 168);
        txtNotes.Margin = new Padding(3, 4, 3, 4);
        txtNotes.Multiline = true;
        txtNotes.Name = "txtNotes";
        txtNotes.PlaceholderText = "Notes (optional)";
        txtNotes.Size = new Size(376, 30);
        txtNotes.TabIndex = 3;
        // 
        // btnSearch
        // 
        btnSearch.Location = new Point(930, 22);
        btnSearch.Margin = new Padding(3, 4, 3, 4);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(135, 50);
        btnSearch.TabIndex = 8;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += btnSearch_Click;
        // 
        // txtSearch
        // 
        txtSearch.Location = new Point(1071, 25);
        txtSearch.Margin = new Padding(3, 4, 3, 4);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search by resident name...";
        txtSearch.Size = new Size(201, 27);
        txtSearch.TabIndex = 7;
        txtSearch.KeyDown += txtSearch_KeyDown;
        // 
        // btnSchedule
        // 
        btnSchedule.BackColor = Color.FromArgb(0, 53, 128);
        btnSchedule.FlatAppearance.BorderColor = Color.FromArgb(0, 53, 128);
        btnSchedule.FlatStyle = FlatStyle.Flat;
        btnSchedule.ForeColor = Color.White;
        btnSchedule.Location = new Point(957, 162);
        btnSchedule.Margin = new Padding(3, 4, 3, 4);
        btnSchedule.Name = "btnSchedule";
        btnSchedule.Size = new Size(160, 50);
        btnSchedule.TabIndex = 4;
        btnSchedule.Text = "SCHEDULE";
        btnSchedule.UseVisualStyleBackColor = false;
        btnSchedule.Click += btnSchedule_Click;
        // 
        // btnCancelAppt
        // 
        btnCancelAppt.BackColor = Color.White;
        btnCancelAppt.FlatStyle = FlatStyle.Flat;
        btnCancelAppt.ForeColor = Color.FromArgb(163, 45, 45);
        btnCancelAppt.Location = new Point(1123, 163);
        btnCancelAppt.Margin = new Padding(3, 4, 3, 4);
        btnCancelAppt.Name = "btnCancelAppt";
        btnCancelAppt.Size = new Size(160, 49);
        btnCancelAppt.TabIndex = 5;
        btnCancelAppt.Text = "Cancel Selected";
        btnCancelAppt.UseVisualStyleBackColor = false;
        btnCancelAppt.Click += btnCancelAppt_Click;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(20, 185);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(0, 20);
        lblStatus.TabIndex = 6;
        lblStatus.Visible = false;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        label3.ForeColor = Color.FromArgb(0, 53, 128);
        label3.Location = new Point(420, 22);
        label3.Name = "label3";
        label3.Size = new Size(90, 20);
        label3.TabIndex = 1002;
        label3.Text = "Time Picker";
        // 
        // lblLoading
        // 
        lblLoading.AutoSize = true;
        lblLoading.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
        lblLoading.ForeColor = Color.Gray;
        lblLoading.Location = new Point(530, 510);
        lblLoading.Name = "lblLoading";
        lblLoading.Size = new Size(80, 23);
        lblLoading.TabIndex = 9;
        lblLoading.Text = "Loading...";
        lblLoading.Visible = false;
        // 
        // dgvAppointments
        // 
        dgvAppointments.AllowUserToAddRows = false;
        dgvAppointments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAppointments.BackgroundColor = Color.White;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 53, 128);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle1.ForeColor = Color.White;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        dgvAppointments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvAppointments.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn7 });
        dgvAppointments.EnableHeadersVisualStyles = false;
        dgvAppointments.Location = new Point(23, 387);
        dgvAppointments.Margin = new Padding(3, 4, 3, 4);
        dgvAppointments.Name = "dgvAppointments";
        dgvAppointments.ReadOnly = true;
        dgvAppointments.RowHeadersWidth = 51;
        dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAppointments.Size = new Size(1341, 405);
        dgvAppointments.TabIndex = 1;
        dgvAppointments.CellFormatting += dgvAppointments_CellFormatting;
        // 
        // dataGridViewTextBoxColumn1
        // 
        dataGridViewTextBoxColumn1.HeaderText = "ID";
        dataGridViewTextBoxColumn1.MinimumWidth = 6;
        dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
        dataGridViewTextBoxColumn1.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn2
        // 
        dataGridViewTextBoxColumn2.HeaderText = "Resident";
        dataGridViewTextBoxColumn2.MinimumWidth = 6;
        dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
        dataGridViewTextBoxColumn2.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn3
        // 
        dataGridViewTextBoxColumn3.HeaderText = "Service";
        dataGridViewTextBoxColumn3.MinimumWidth = 6;
        dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
        dataGridViewTextBoxColumn3.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn4
        // 
        dataGridViewTextBoxColumn4.HeaderText = "Date";
        dataGridViewTextBoxColumn4.MinimumWidth = 6;
        dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
        dataGridViewTextBoxColumn4.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn5
        // 
        dataGridViewTextBoxColumn5.HeaderText = "Time";
        dataGridViewTextBoxColumn5.MinimumWidth = 6;
        dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
        dataGridViewTextBoxColumn5.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn6
        // 
        dataGridViewTextBoxColumn6.HeaderText = "Status";
        dataGridViewTextBoxColumn6.MinimumWidth = 6;
        dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
        dataGridViewTextBoxColumn6.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn8
        // 
        dataGridViewTextBoxColumn8.HeaderText = "Type";
        dataGridViewTextBoxColumn8.MinimumWidth = 6;
        dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
        dataGridViewTextBoxColumn8.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn7
        // 
        dataGridViewTextBoxColumn7.HeaderText = "Notes";
        dataGridViewTextBoxColumn7.MinimumWidth = 6;
        dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
        dataGridViewTextBoxColumn7.ReadOnly = true;
        // 
        // AppointmentForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 249);
        ClientSize = new Size(1387, 840);
        Controls.Add(dgvAppointments);
        Controls.Add(gbSchedule);
        Controls.Add(pnlHeroBanner);
        Controls.Add(lblLoading);
        Controls.Add(picEmptyState);
        Margin = new Padding(3, 4, 3, 4);
        Name = "AppointmentForm";
        Padding = new Padding(23, 27, 23, 27);
        Load += AppointmentForm_Load_1;
        pnlHeroBanner.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picHeroBanner).EndInit();
        ((System.ComponentModel.ISupportInitialize)picEmptyState).EndInit();
        gbSchedule.ResumeLayout(false);
        gbSchedule.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    private Label lblResident;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
    private Label label3;
    private Label lblDatePicker;
    private Label lblNotes;
    private Label label1;
}
