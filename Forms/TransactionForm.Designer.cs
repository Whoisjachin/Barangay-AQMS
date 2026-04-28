using Guna.UI2.WinForms;

namespace BrgyAQMS.Forms;

partial class TransactionForm
{
    private System.ComponentModel.IContainer components = null;
    private GroupBox gbProcess = null!;
    private Label lblCardHeader = null!;
    private Panel pnlCardHeaderSeparator = null!;
    private ComboBox cmbResident = null!;
    private ComboBox cmbService = null!;
    private TextBox txtAmount = null!;
    private Label lblAmount = null!;
    private Label lblResidentHeader = null!;
    private Label lblServiceHeader = null!;
    private Label lblAmountHeader = null!;
    private Label lblDate = null!;
    private Panel pnlPaymentMethod = null!;
    private Label lblPaymentMethodHeader = null!;
    private TabControl tabPaymentMode = null!;
    private TabPage tabCash = null!;
    private TabPage tabWallet = null!;
    private TabPage tabOnlineBanking = null!;
    private NumericUpDown nudAmountTendered = null!;
    private Label lblAmountTenderedHeader = null!;
    private Label lblChangeHeader = null!;
    private Label lblChangeValue = null!;
    private PictureBox pbWalletQr = null!;
    private Label lblWalletInstruction = null!;
    private Label lblOnlineReferenceHeader = null!;
    private TextBox txtOnlineReference = null!;
    private Label lblBankHeader = null!;
    private ComboBox cmbBankName = null!;
    private Button btnProcess = null!;
    private Button btnPrintReceipt = null!;
    private Button btnRelease = null!;
    private Button btnReject = null!;
    private Label lblStatus = null!;
    private Label lblLoading = null!;
    private DataGridView dgvTransactions = null!;
    private Guna2MessageDialog guna2MessageDialog1 = null!;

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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        gbProcess = new GroupBox();
        lblCardHeader = new Label();
        pnlCardHeaderSeparator = new Panel();
        lblStatus = new Label();
        lblResidentHeader = new Label();
        lblServiceHeader = new Label();
        lblAmountHeader = new Label();
        btnReject = new Button();
        btnRelease = new Button();
        btnProcess = new Button();
        btnPrintReceipt = new Button();
        lblDate = new Label();
        lblAmount = new Label();
        txtAmount = new TextBox();
        cmbService = new ComboBox();
        gunaServicePicker = new Guna.UI2.WinForms.Guna2ComboBox();
        cmbResident = new ComboBox();
        pnlPaymentMethod = new Panel();
        lblPaymentMethodHeader = new Label();
        tabPaymentMode = new TabControl();
        tabCash = new TabPage();
        tabWallet = new TabPage();
        tabOnlineBanking = new TabPage();
        nudAmountTendered = new NumericUpDown();
        lblAmountTenderedHeader = new Label();
        lblChangeHeader = new Label();
        lblChangeValue = new Label();
        pbWalletQr = new PictureBox();
        lblWalletInstruction = new Label();
        lblOnlineReferenceHeader = new Label();
        txtOnlineReference = new TextBox();
        lblBankHeader = new Label();
        cmbBankName = new ComboBox();
        pnlSearch = new Panel();
        lblSearchIcon = new Label();
        txtSearch = new TextBox();
        lblLoading = new Label();
        dgvTransactions = new DataGridView();
        guna2MessageDialog1 = new Guna2MessageDialog();
        dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)nudAmountTendered).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbWalletQr).BeginInit();
        tabCash.SuspendLayout();
        tabWallet.SuspendLayout();
        tabOnlineBanking.SuspendLayout();
        tabPaymentMode.SuspendLayout();
        pnlPaymentMethod.SuspendLayout();
        gbProcess.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
        SuspendLayout();
        // 
        // gbProcess (card)
        // 
        gbProcess.BackColor = Color.White;
        gbProcess.Controls.Add(lblStatus);
        gbProcess.Controls.Add(lblResidentHeader);
        gbProcess.Controls.Add(lblServiceHeader);
        gbProcess.Controls.Add(lblAmountHeader);
        gbProcess.Controls.Add(pnlPaymentMethod);
        gbProcess.Controls.Add(btnReject);
        gbProcess.Controls.Add(btnRelease);
        gbProcess.Controls.Add(btnPrintReceipt);
        gbProcess.Controls.Add(btnProcess);
        gbProcess.Controls.Add(lblDate);
        gbProcess.Controls.Add(lblAmount);
        gbProcess.Controls.Add(txtAmount);
        gbProcess.Controls.Add(gunaServicePicker);
        gbProcess.Controls.Add(cmbService);
        gbProcess.Controls.Add(cmbResident);
        gbProcess.Controls.Add(pnlCardHeaderSeparator);
        gbProcess.Controls.Add(lblCardHeader);
        gbProcess.Dock = DockStyle.Top;
        gbProcess.Location = new Point(20, 20);
        gbProcess.Name = "gbProcess";
        gbProcess.Padding = new Padding(14, 12, 14, 12);
        gbProcess.Size = new Size(834, 432);
        gbProcess.TabIndex = 0;
        gbProcess.TabStop = false;
        gbProcess.Text = string.Empty; // header rendered by lblCardHeader
        gbProcess.Enter += gbProcess_Enter;
        // 
        // lblCardHeader
        // 
        lblCardHeader.AutoSize = false;
        lblCardHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCardHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblCardHeader.Location = new Point(20, 10);
        lblCardHeader.Name = "lblCardHeader";
        lblCardHeader.Size = new Size(400, 22);
        lblCardHeader.TabIndex = 0;
        lblCardHeader.Text = "PROCESS SERVICE REQUEST";

        // pnlCardHeaderSeparator
        // 
        pnlCardHeaderSeparator.BackColor = ColorTranslator.FromHtml("#E6EBF5");
        pnlCardHeaderSeparator.Location = new Point(16, 36);
        pnlCardHeaderSeparator.Name = "pnlCardHeaderSeparator";
        pnlCardHeaderSeparator.Size = new Size(800, 1);
        pnlCardHeaderSeparator.TabIndex = 1;

        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Color.FromArgb(13,27,42);
        lblStatus.Location = new Point(20, 60);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(0, 15);
        lblStatus.TabIndex = 2;
        lblStatus.Visible = false;
        // 
        // btnReject
        // 
        btnReject.Location = new Point(680, 382);
        btnReject.Name = "btnReject";
        btnReject.Size = new Size(150, 35);
        btnReject.TabIndex = 7;
        btnReject.Text = "Mark Rejected";
        btnReject.FlatStyle = FlatStyle.Flat;
        btnReject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnReject.ForeColor = Color.FromArgb(163, 45, 45);
        btnReject.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnReject.UseVisualStyleBackColor = false;
        btnReject.Click += btnReject_Click;
        // 
        // btnRelease
        // 
        btnRelease.Location = new Point(520, 382);
        btnRelease.Name = "btnRelease";
        btnRelease.Size = new Size(150, 35);
        btnRelease.TabIndex = 6;
        btnRelease.Text = "Mark Paid";
        btnRelease.FlatStyle = FlatStyle.Flat;
        btnRelease.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRelease.ForeColor = Color.White;
        btnRelease.BackColor = ColorTranslator.FromHtml("#003580");
        btnRelease.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnRelease.UseVisualStyleBackColor = false;
        btnRelease.Click += btnRelease_Click;
        // 
        // btnProcess
        // 
        btnProcess.BackColor = ColorTranslator.FromHtml("#003580");
        btnProcess.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#003580");
        btnProcess.FlatStyle = FlatStyle.Flat;
        btnProcess.ForeColor = Color.White;
        btnProcess.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnProcess.Location = new Point(360, 382);
        btnProcess.Name = "btnProcess";
        btnProcess.Size = new Size(150, 35);
        btnProcess.TabIndex = 8;
        btnProcess.Text = "PROCESS PAYMENT";
        btnProcess.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnProcess.UseVisualStyleBackColor = false;
        btnProcess.Click += btnProcess_Click;

        // btnPrintReceipt
        // 
        btnPrintReceipt.BackColor = Color.White;
        btnPrintReceipt.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#003580");
        btnPrintReceipt.FlatStyle = FlatStyle.Flat;
        btnPrintReceipt.ForeColor = ColorTranslator.FromHtml("#003580");
        btnPrintReceipt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnPrintReceipt.Location = new Point(200, 382);
        btnPrintReceipt.Name = "btnPrintReceipt";
        btnPrintReceipt.Size = new Size(150, 35);
        btnPrintReceipt.TabIndex = 24;
        btnPrintReceipt.Text = "PRINT RECEIPT";
        btnPrintReceipt.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnPrintReceipt.UseVisualStyleBackColor = false;
        btnPrintReceipt.Click += btnPrintReceipt_Click;
        // 
                // lblDate
                // 
                lblDate.AutoSize = true;
                lblDate.Location = new Point(212, 68);
                lblDate.Name = "lblDate";
                lblDate.Size = new Size(0, 15);
                lblDate.TabIndex = 9;
        // 
          // lblAmount
          // 
          lblAmount.AutoSize = true;
                lblAmount.Location = new Point(624, 48);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(0, 15);
        lblAmount.TabIndex = 10;
        lblAmount.Text = string.Empty;
        // 
        txtAmount.Font = new Font("Segoe UI", 10F);
        txtAmount.Location = new Point(624, 64);
        txtAmount.Name = "txtAmount";
        txtAmount.PlaceholderText = "0.00";
        txtAmount.Size = new Size(120, 36);
        txtAmount.TabIndex = 9;
        // 
        // gunaServicePicker
        // 
        gunaServicePicker.BackColor = Color.Transparent;
        gunaServicePicker.DrawMode = DrawMode.OwnerDrawFixed;
        gunaServicePicker.DropDownStyle = ComboBoxStyle.DropDownList;
        gunaServicePicker.FocusedColor = Color.Empty;
        gunaServicePicker.Font = new Font("Segoe UI", 10F);
        gunaServicePicker.ForeColor = Color.FromArgb(68, 88, 112);
        gunaServicePicker.FormattingEnabled = true;
        gunaServicePicker.ItemHeight = 30;
        gunaServicePicker.Location = new Point(212, 64);
        gunaServicePicker.Name = "gunaServicePicker";
        gunaServicePicker.Size = new Size(400, 36);
        gunaServicePicker.TabIndex = 11;
        gunaServicePicker.Visible = true;
        gunaServicePicker.SelectedIndexChanged += gunaServicePicker_SelectedIndexChanged;

        // lblResidentHeader
        //
        lblResidentHeader.AutoSize = false;
        lblResidentHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblResidentHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblResidentHeader.Location = new Point(20, 44);
        lblResidentHeader.Name = "lblResidentHeader";
        lblResidentHeader.Size = new Size(180, 18);
        lblResidentHeader.TabIndex = 20;
        lblResidentHeader.Text = "Resident";

        // lblServiceHeader
        //
        lblServiceHeader.AutoSize = false;
        lblServiceHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblServiceHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblServiceHeader.Location = new Point(212, 44);
        lblServiceHeader.Name = "lblServiceHeader";
        lblServiceHeader.Size = new Size(400, 18);
        lblServiceHeader.TabIndex = 21;
        lblServiceHeader.Text = "Service / Document";

        // lblAmountHeader
        //
        lblAmountHeader.AutoSize = false;
        lblAmountHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAmountHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblAmountHeader.Location = new Point(624, 44);
        lblAmountHeader.Name = "lblAmountHeader";
        lblAmountHeader.Size = new Size(120, 18);
        lblAmountHeader.TabIndex = 22;
        lblAmountHeader.Text = "Amount (₱)";

        // cmbService (legacy, kept for compatibility but hidden)
        cmbService.DisplayMember = "ServiceName";
        cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbService.Location = new Point(-200, -200);
        cmbService.Name = "cmbService";
        cmbService.Size = new Size(0, 0);
        cmbService.TabIndex = 999;
        cmbService.Visible = false;
        // 
        // cmbResident
        // 
        cmbResident.DisplayMember = "Name";
        cmbResident.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbResident.Location = new Point(20, 64);
        cmbResident.Name = "cmbResident";
        cmbResident.Size = new Size(180, 36);
        cmbResident.TabIndex = 12;
        cmbResident.Font = new Font("Segoe UI", 10F);

        // pnlPaymentMethod
        // 
        pnlPaymentMethod.BackColor = Color.FromArgb(248, 250, 253);
        pnlPaymentMethod.BorderStyle = BorderStyle.FixedSingle;
        pnlPaymentMethod.Controls.Add(tabPaymentMode);
        pnlPaymentMethod.Controls.Add(lblPaymentMethodHeader);
        pnlPaymentMethod.Location = new Point(20, 110);
        pnlPaymentMethod.Name = "pnlPaymentMethod";
        pnlPaymentMethod.Size = new Size(810, 262);
        pnlPaymentMethod.TabIndex = 23;
        pnlPaymentMethod.Visible = false;

        // lblPaymentMethodHeader
        // 
        lblPaymentMethodHeader.AutoSize = true;
        lblPaymentMethodHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaymentMethodHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblPaymentMethodHeader.Location = new Point(12, 10);
        lblPaymentMethodHeader.Name = "lblPaymentMethodHeader";
        lblPaymentMethodHeader.Size = new Size(96, 15);
        lblPaymentMethodHeader.TabIndex = 0;
        lblPaymentMethodHeader.Text = "Payment Method";

        // tabPaymentMode
        // 
        tabPaymentMode.Controls.Add(tabCash);
        tabPaymentMode.Controls.Add(tabWallet);
        tabPaymentMode.Controls.Add(tabOnlineBanking);
        tabPaymentMode.Location = new Point(12, 32);
        tabPaymentMode.Name = "tabPaymentMode";
        tabPaymentMode.SelectedIndex = 0;
        tabPaymentMode.Size = new Size(784, 216);
        tabPaymentMode.TabIndex = 1;

        // tabCash
        // 
        tabCash.Controls.Add(lblChangeValue);
        tabCash.Controls.Add(lblChangeHeader);
        tabCash.Controls.Add(nudAmountTendered);
        tabCash.Controls.Add(lblAmountTenderedHeader);
        tabCash.Location = new Point(4, 24);
        tabCash.Name = "tabCash";
        tabCash.Padding = new Padding(8);
        tabCash.Size = new Size(776, 188);
        tabCash.TabIndex = 0;
        tabCash.Text = "Cash";
        tabCash.UseVisualStyleBackColor = true;

        // lblAmountTenderedHeader
        // 
        lblAmountTenderedHeader.AutoSize = true;
        lblAmountTenderedHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAmountTenderedHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblAmountTenderedHeader.Location = new Point(12, 13);
        lblAmountTenderedHeader.Name = "lblAmountTenderedHeader";
        lblAmountTenderedHeader.Size = new Size(107, 15);
        lblAmountTenderedHeader.TabIndex = 0;
        lblAmountTenderedHeader.Text = "Amount Tendered";

        // nudAmountTendered
        // 
        nudAmountTendered.DecimalPlaces = 2;
        nudAmountTendered.Font = new Font("Segoe UI", 10F);
        nudAmountTendered.Location = new Point(12, 32);
        nudAmountTendered.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudAmountTendered.Name = "nudAmountTendered";
        nudAmountTendered.Size = new Size(160, 25);
        nudAmountTendered.TabIndex = 1;

        // lblChangeHeader
        // 
        lblChangeHeader.AutoSize = true;
        lblChangeHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblChangeHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblChangeHeader.Location = new Point(196, 13);
        lblChangeHeader.Name = "lblChangeHeader";
        lblChangeHeader.Size = new Size(49, 15);
        lblChangeHeader.TabIndex = 2;
        lblChangeHeader.Text = "Change";

        // lblChangeValue
        // 
        lblChangeValue.AutoSize = true;
        lblChangeValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblChangeValue.ForeColor = Color.FromArgb(13, 27, 42);
        lblChangeValue.Location = new Point(196, 35);
        lblChangeValue.Name = "lblChangeValue";
        lblChangeValue.Size = new Size(35, 19);
        lblChangeValue.TabIndex = 3;
        lblChangeValue.Text = "0.00";

        // tabWallet
        // 
        tabWallet.Controls.Add(lblWalletInstruction);
        tabWallet.Controls.Add(pbWalletQr);
        tabWallet.Location = new Point(4, 24);
        tabWallet.Name = "tabWallet";
        tabWallet.Padding = new Padding(8);
        tabWallet.Size = new Size(776, 188);
        tabWallet.TabIndex = 1;
        tabWallet.Text = "GCash / Maya";
        tabWallet.UseVisualStyleBackColor = true;

        // pbWalletQr
        // 
        pbWalletQr.BackColor = Color.White;
        pbWalletQr.BorderStyle = BorderStyle.FixedSingle;
        pbWalletQr.Location = new Point(12, 8);
        pbWalletQr.Name = "pbWalletQr";
        pbWalletQr.Size = new Size(172, 172);
        pbWalletQr.SizeMode = PictureBoxSizeMode.Zoom;
        pbWalletQr.TabIndex = 0;
        pbWalletQr.TabStop = false;

        // lblWalletInstruction
        // 
        lblWalletInstruction.AutoSize = true;
        lblWalletInstruction.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblWalletInstruction.ForeColor = ColorTranslator.FromHtml("#003580");
        lblWalletInstruction.Location = new Point(196, 74);
        lblWalletInstruction.Name = "lblWalletInstruction";
        lblWalletInstruction.Size = new Size(553, 17);
        lblWalletInstruction.TabIndex = 1;
        lblWalletInstruction.Text = "Scan to pay via GCash or Maya (click QR to enlarge)";

        // tabOnlineBanking
        // 
        tabOnlineBanking.Controls.Add(cmbBankName);
        tabOnlineBanking.Controls.Add(lblBankHeader);
        tabOnlineBanking.Controls.Add(txtOnlineReference);
        tabOnlineBanking.Controls.Add(lblOnlineReferenceHeader);
        tabOnlineBanking.Location = new Point(4, 24);
        tabOnlineBanking.Name = "tabOnlineBanking";
        tabOnlineBanking.Padding = new Padding(8);
        tabOnlineBanking.Size = new Size(776, 188);
        tabOnlineBanking.TabIndex = 2;
        tabOnlineBanking.Text = "Online Banking";
        tabOnlineBanking.UseVisualStyleBackColor = true;

        // lblOnlineReferenceHeader
        // 
        lblOnlineReferenceHeader.AutoSize = true;
        lblOnlineReferenceHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblOnlineReferenceHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblOnlineReferenceHeader.Location = new Point(12, 13);
        lblOnlineReferenceHeader.Name = "lblOnlineReferenceHeader";
        lblOnlineReferenceHeader.Size = new Size(163, 15);
        lblOnlineReferenceHeader.TabIndex = 0;
        lblOnlineReferenceHeader.Text = "Reference / Transaction No.";

        // txtOnlineReference
        // 
        txtOnlineReference.Font = new Font("Segoe UI", 10F);
        txtOnlineReference.Location = new Point(12, 32);
        txtOnlineReference.Name = "txtOnlineReference";
        txtOnlineReference.PlaceholderText = "Enter bank transaction number";
        txtOnlineReference.Size = new Size(330, 25);
        txtOnlineReference.TabIndex = 1;

        // lblBankHeader
        // 
        lblBankHeader.AutoSize = true;
        lblBankHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBankHeader.ForeColor = ColorTranslator.FromHtml("#003580");
        lblBankHeader.Location = new Point(360, 13);
        lblBankHeader.Name = "lblBankHeader";
        lblBankHeader.Size = new Size(67, 15);
        lblBankHeader.TabIndex = 2;
        lblBankHeader.Text = "Bank Name";

        // cmbBankName
        // 
        cmbBankName.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBankName.Font = new Font("Segoe UI", 10F);
        cmbBankName.FormattingEnabled = true;
        cmbBankName.Items.AddRange(new object[] { "BDO", "BPI", "UnionBank", "Metrobank", "Landbank", "Other" });
        cmbBankName.Location = new Point(360, 31);
        cmbBankName.Name = "cmbBankName";
        cmbBankName.Size = new Size(190, 25);
        cmbBankName.TabIndex = 3;
        // 
        // pnlSearch (search box with icon) - placed above the grid
        pnlSearch.BackColor = Color.FromArgb(244, 246, 249);
        pnlSearch.BorderStyle = BorderStyle.None;
        pnlSearch.Name = "pnlSearch";
        pnlSearch.Dock = DockStyle.Top;
        pnlSearch.Height = 48;
        pnlSearch.TabIndex = 13;
        pnlSearch.Padding = new Padding(12, 8, 12, 8);

        // lblSearchIcon
        lblSearchIcon.AutoSize = false;
        lblSearchIcon.Font = new Font("Segoe UI", 12F);
        lblSearchIcon.ForeColor = Color.Gray;
        lblSearchIcon.Location = new Point(12, 12);
        lblSearchIcon.Name = "lblSearchIcon";
        lblSearchIcon.Size = new Size(24, 24);
        lblSearchIcon.TabIndex = 0;
        lblSearchIcon.Text = "🔍";
        lblSearchIcon.TextAlign = ContentAlignment.MiddleCenter;

        // txtSearch
        txtSearch.BorderStyle = BorderStyle.None;
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.ForeColor = Color.FromArgb(120, 130, 150);
        txtSearch.Location = new Point(44, 14);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search by Name or ID...";
        txtSearch.Size = new Size(360, 22);
        txtSearch.TabIndex = 14;

        pnlSearch.Controls.Add(lblSearchIcon);
        pnlSearch.Controls.Add(txtSearch);

        // lblLoading
        // 
        lblLoading.AutoSize = true;
        lblLoading.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
        lblLoading.ForeColor = Color.Gray;
        lblLoading.Location = new Point(404, 372);
        lblLoading.Name = "lblLoading";
        lblLoading.Size = new Size(68, 19);
        lblLoading.TabIndex = 8;
        lblLoading.Text = "Loading...";
        lblLoading.Visible = false;
        // 
        // dgvTransactions
        // 
        dgvTransactions.AllowUserToAddRows = false;
        dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTransactions.BackgroundColor = Color.White;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 53, 128);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = Color.White;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        dgvTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvTransactions.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7 });
        dgvTransactions.Dock = DockStyle.Fill;
        dgvTransactions.EnableHeadersVisualStyles = false;
        dgvTransactions.Location = new Point(20, 200);
        dgvTransactions.Name = "dgvTransactions";
        dgvTransactions.ReadOnly = true;
        dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTransactions.Size = new Size(834, 341);
        dgvTransactions.TabIndex = 0;
        dgvTransactions.CellFormatting += dgvTransactions_CellFormatting;
        // 
        // dataGridViewTextBoxColumn1
        // 
        dataGridViewTextBoxColumn1.HeaderText = "REF #";
        dataGridViewTextBoxColumn1.Name = "ID";
        dataGridViewTextBoxColumn1.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn2
        // 
        dataGridViewTextBoxColumn2.HeaderText = "RESIDENT NAME";
        dataGridViewTextBoxColumn2.Name = "Resident";
        dataGridViewTextBoxColumn2.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn3
        // 
        dataGridViewTextBoxColumn3.HeaderText = "SERVICE";
        dataGridViewTextBoxColumn3.Name = "Service";
        dataGridViewTextBoxColumn3.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn4
        // 
        dataGridViewTextBoxColumn4.HeaderText = "AMOUNT";
        dataGridViewTextBoxColumn4.Name = "Amount";
        dataGridViewTextBoxColumn4.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn5
        // 
        dataGridViewTextBoxColumn5.HeaderText = "DATE & TIME";
        dataGridViewTextBoxColumn5.Name = "Date";
        dataGridViewTextBoxColumn5.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn6
        // 
        dataGridViewTextBoxColumn6.HeaderText = "STATUS";
        dataGridViewTextBoxColumn6.Name = "Status";
        dataGridViewTextBoxColumn6.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn7
        // 
        dataGridViewTextBoxColumn7.HeaderText = "ACTION";
        dataGridViewTextBoxColumn7.Name = "Action";
        dataGridViewTextBoxColumn7.ReadOnly = true;
        // 
        // TransactionForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 249);
        ClientSize = new Size(874, 561);
        // Add controls in order: grid fill, search dock top, then process card dock top
        Controls.Add(dgvTransactions);
        Controls.Add(pnlSearch);
        Controls.Add(gbProcess);
        Controls.Add(lblLoading);
        Name = "TransactionForm";
        Padding = new Padding(20);
        // configure message dialog used for duplicate warnings (styled orange)
        try
        {
            guna2MessageDialog1.Buttons = MessageDialogButtons.OK;
            guna2MessageDialog1.Caption = "Duplicate Request";
            guna2MessageDialog1.Icon = MessageDialogIcon.Warning;
            // Style and color customization removed - not available on this Guna2 version
        }
        catch { }

        gbProcess.ResumeLayout(false);
        gbProcess.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudAmountTendered).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbWalletQr).EndInit();
        tabCash.ResumeLayout(false);
        tabCash.PerformLayout();
        tabWallet.ResumeLayout(false);
        tabWallet.PerformLayout();
        tabOnlineBanking.ResumeLayout(false);
        tabOnlineBanking.PerformLayout();
        tabPaymentMode.ResumeLayout(false);
        pnlPaymentMethod.ResumeLayout(false);
        pnlPaymentMethod.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
    private Guna.UI2.WinForms.Guna2ComboBox gunaServicePicker;
    private Panel pnlSearch = null!;
    private Label lblSearchIcon = null!;
    private TextBox txtSearch = null!;
}