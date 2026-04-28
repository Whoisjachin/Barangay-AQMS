namespace BrgyAQMS.Forms;

partial class QueueDisplay
{
    private System.ComponentModel.IContainer components = null;
    private Label lblBarangayName = null!;
    private Guna.UI2.WinForms.Guna2Button lblNowServing = null!;
    private Label lblQueueNumber = null!;
    private Label lblDate = null!;
    private Guna.UI2.WinForms.Guna2Button btnNext = null!;
    private Guna.UI2.WinForms.Guna2Button btnPrintTicket = null!;
    private Guna.UI2.WinForms.Guna2Button btnReset = null!;
    private Label lblTotal = null!;
    private Guna.UI2.WinForms.Guna2Panel pnlNumberBox = null!;
    private Guna.UI2.WinForms.Guna2Panel pnlMainContainer = null!;
    private TableLayoutPanel tlpCenter = null!;
    private Label lblTicketQueue = null!;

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
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        pnlMainContainer = new Guna.UI2.WinForms.Guna2Panel();
        tlpCenter = new TableLayoutPanel();
        lblBarangayName = new Label();
        lblNowServing = new Guna2Button();
        pnlNumberBox = new Guna.UI2.WinForms.Guna2Panel();
        lblQueueNumber = new Label();
        lblTicketQueue = new Label();
        lblDate = new Label();
        btnNext = new Guna2Button();
        btnPrintTicket = new Guna2Button();
        btnReset = new Guna2Button();
        lblTotal = new Label();
        pnlMainContainer.SuspendLayout();
        tlpCenter.SuspendLayout();
        pnlNumberBox.SuspendLayout();
        SuspendLayout();
        // 
        // pnlMainContainer
        // 
        pnlMainContainer.BackColor = Color.FromArgb(13, 27, 42);
        pnlMainContainer.Controls.Add(tlpCenter);
        pnlMainContainer.CustomizableEdges = customizableEdges9;
        pnlMainContainer.Dock = DockStyle.Fill;
        pnlMainContainer.FillColor = Color.FromArgb(13, 27, 42);
        pnlMainContainer.Location = new Point(0, 0);
        pnlMainContainer.Margin = new Padding(3, 4, 3, 4);
        pnlMainContainer.Name = "pnlMainContainer";
        pnlMainContainer.ShadowDecoration.CustomizableEdges = customizableEdges10;
        pnlMainContainer.Size = new Size(1143, 933);
        pnlMainContainer.TabIndex = 0;
        // 
        // tlpCenter
        // 
        tlpCenter.BackColor = Color.Transparent;
        tlpCenter.ColumnCount = 1;
        tlpCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        tlpCenter.Controls.Add(lblBarangayName, 0, 1);
        tlpCenter.Controls.Add(lblNowServing, 0, 3);
        tlpCenter.Controls.Add(pnlNumberBox, 0, 4);
        tlpCenter.Controls.Add(lblDate, 0, 5);
        tlpCenter.Controls.Add(btnNext, 0, 6);
        tlpCenter.Controls.Add(btnPrintTicket, 0, 7);
        tlpCenter.Controls.Add(btnReset, 0, 8);
        tlpCenter.Controls.Add(lblTotal, 0, 9);
        tlpCenter.Dock = DockStyle.Fill;
        tlpCenter.Location = new Point(0, 0);
        tlpCenter.Margin = new Padding(3, 4, 3, 4);
        tlpCenter.Name = "tlpCenter";
        tlpCenter.RowCount = 10;
        tlpCenter.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
        tlpCenter.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
        tlpCenter.RowStyles.Add(new RowStyle(SizeType.Absolute, 7F));
        tlpCenter.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
        tlpCenter.RowStyles.Add(new RowStyle(SizeType.Absolute, 267F));
        tlpCenter.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
        tlpCenter.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
        tlpCenter.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
        tlpCenter.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
        tlpCenter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpCenter.Size = new Size(1143, 933);
        tlpCenter.TabIndex = 0;
        // 
        // lblBarangayName
        // 
        lblBarangayName.BackColor = Color.Transparent;
        lblBarangayName.Dock = DockStyle.Fill;
        lblBarangayName.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblBarangayName.ForeColor = Color.White;
        lblBarangayName.Location = new Point(3, 34);
        lblBarangayName.Name = "lblBarangayName";
        lblBarangayName.Size = new Size(1137, 47);
        lblBarangayName.TabIndex = 0;
        lblBarangayName.TextAlign = ContentAlignment.MiddleCenter;
        lblBarangayName.Click += lblBarangayName_Click;
        // 
        // lblNowServing
        // 
        lblNowServing.BackColor = Color.Transparent;
        lblNowServing.BorderRadius = 20;
        lblNowServing.CustomizableEdges = customizableEdges1;
        lblNowServing.DisabledState.BorderColor = Color.DarkGray;
        lblNowServing.DisabledState.CustomBorderColor = Color.DarkGray;
        lblNowServing.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
        lblNowServing.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
        lblNowServing.Dock = DockStyle.Fill;
        lblNowServing.FillColor = Color.FromArgb(76, 201, 240);
        lblNowServing.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
        lblNowServing.ForeColor = Color.White;
        lblNowServing.Location = new Point(91, 88);
        lblNowServing.Margin = new Padding(91, 0, 91, 0);
        lblNowServing.Name = "lblNowServing";
        lblNowServing.ShadowDecoration.Color = Color.FromArgb(76, 201, 240, 180);
        lblNowServing.ShadowDecoration.CustomizableEdges = customizableEdges2;
        lblNowServing.ShadowDecoration.Depth = 15;
        lblNowServing.ShadowDecoration.Enabled = true;
        lblNowServing.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
        lblNowServing.Size = new Size(961, 80);
        lblNowServing.TabIndex = 1;
        lblNowServing.Text = "NOW SERVING";
        // 
        // pnlNumberBox
        // 
        pnlNumberBox.BackColor = Color.Transparent;
        pnlNumberBox.BorderColor = Color.FromArgb(76, 201, 240);
        pnlNumberBox.BorderRadius = 40;
        pnlNumberBox.BorderThickness = 4;
        pnlNumberBox.Controls.Add(lblTicketQueue);
        pnlNumberBox.Controls.Add(lblQueueNumber);
        pnlNumberBox.CustomizableEdges = customizableEdges3;
        pnlNumberBox.Dock = DockStyle.Fill;
        pnlNumberBox.FillColor = Color.FromArgb(30, 60, 90);
        pnlNumberBox.Location = new Point(114, 168);
        pnlNumberBox.Margin = new Padding(114, 0, 114, 0);
        pnlNumberBox.Name = "pnlNumberBox";
        pnlNumberBox.ShadowDecoration.Color = Color.FromArgb(76, 201, 240, 220);
        pnlNumberBox.ShadowDecoration.CustomizableEdges = customizableEdges4;
        pnlNumberBox.ShadowDecoration.Depth = 25;
        pnlNumberBox.ShadowDecoration.Enabled = true;
        pnlNumberBox.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
        pnlNumberBox.Size = new Size(915, 267);
        pnlNumberBox.TabIndex = 2;
        // 
        // lblQueueNumber
        // 
        lblQueueNumber.BackColor = Color.Transparent;
        lblQueueNumber.Dock = DockStyle.Fill;
        lblQueueNumber.Font = new Font("Segoe UI", 96F, FontStyle.Bold);
        lblQueueNumber.ForeColor = Color.White;
        lblQueueNumber.Location = new Point(0, 0);
        lblQueueNumber.Name = "lblQueueNumber";
        lblQueueNumber.Size = new Size(915, 267);
        lblQueueNumber.TabIndex = 0;
        lblQueueNumber.Text = "A-000";
        lblQueueNumber.TextAlign = ContentAlignment.MiddleCenter;

        // lblTicketQueue
        // 
        lblTicketQueue.BackColor = Color.Transparent;
        lblTicketQueue.Dock = DockStyle.Bottom;
        lblTicketQueue.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        lblTicketQueue.ForeColor = Color.FromArgb(255, 214, 0);
        lblTicketQueue.Location = new Point(0, 203);
        lblTicketQueue.Name = "lblTicketQueue";
        lblTicketQueue.Size = new Size(915, 64);
        lblTicketQueue.TabIndex = 1;
        lblTicketQueue.Text = "A-000";
        lblTicketQueue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblDate
        // 
        lblDate.BackColor = Color.Transparent;
        lblDate.Dock = DockStyle.Fill;
        lblDate.Font = new Font("Segoe UI", 14F);
        lblDate.ForeColor = Color.FromArgb(150, 160, 170);
        lblDate.Location = new Point(3, 435);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(1137, 33);
        lblDate.TabIndex = 3;
        lblDate.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnNext
        // 
        btnNext.BackColor = Color.Transparent;
        btnNext.BorderRadius = 12;
        btnNext.CustomizableEdges = customizableEdges5;
        btnNext.DisabledState.BorderColor = Color.DarkGray;
        btnNext.DisabledState.CustomBorderColor = Color.DarkGray;
        btnNext.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
        btnNext.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
        btnNext.Dock = DockStyle.Fill;
        btnNext.FillColor = Color.White;
        btnNext.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        btnNext.ForeColor = Color.FromArgb(13, 27, 42);
        btnNext.HoverState.FillColor = Color.FromArgb(76, 201, 240);
        btnNext.HoverState.ForeColor = Color.FromArgb(13, 27, 42);
        btnNext.Location = new Point(171, 475);
        btnNext.Margin = new Padding(171, 7, 171, 7);
        btnNext.Name = "btnNext";
        btnNext.ShadowDecoration.Color = Color.FromArgb(76, 201, 240, 100);
        btnNext.ShadowDecoration.CustomizableEdges = customizableEdges6;
        btnNext.ShadowDecoration.Depth = 8;
        btnNext.ShadowDecoration.Enabled = true;
        btnNext.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
        btnNext.Size = new Size(801, 53);
        btnNext.TabIndex = 4;
        btnNext.Text = "NEXT NUMBER";
        btnNext.Click += btnNext_Click;

        // btnPrintTicket
        // 
        btnPrintTicket.BackColor = Color.Transparent;
        btnPrintTicket.BorderColor = Color.White;
        btnPrintTicket.BorderRadius = 10;
        btnPrintTicket.BorderThickness = 2;
        btnPrintTicket.CustomizableEdges = customizableEdges11;
        btnPrintTicket.DisabledState.BorderColor = Color.DarkGray;
        btnPrintTicket.DisabledState.CustomBorderColor = Color.DarkGray;
        btnPrintTicket.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
        btnPrintTicket.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
        btnPrintTicket.Dock = DockStyle.Fill;
        btnPrintTicket.FillColor = Color.Transparent;
        btnPrintTicket.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnPrintTicket.ForeColor = Color.White;
        btnPrintTicket.HoverState.BorderColor = Color.White;
        btnPrintTicket.HoverState.FillColor = Color.FromArgb(255, 255, 255, 50);
        btnPrintTicket.HoverState.ForeColor = Color.White;
        btnPrintTicket.Location = new Point(229, 534);
        btnPrintTicket.Margin = new Padding(229, 3, 229, 3);
        btnPrintTicket.Name = "btnPrintTicket";
        btnPrintTicket.ShadowDecoration.CustomizableEdges = customizableEdges12;
        btnPrintTicket.Size = new Size(685, 47);
        btnPrintTicket.TabIndex = 5;
        btnPrintTicket.Text = "Print Ticket";
        btnPrintTicket.Click += btnPrintTicket_Click;
        // 
        // btnReset
        // 
        btnReset.BackColor = Color.Transparent;
        btnReset.BorderColor = Color.FromArgb(76, 201, 240);
        btnReset.BorderRadius = 10;
        btnReset.BorderThickness = 2;
        btnReset.CustomizableEdges = customizableEdges7;
        btnReset.DisabledState.BorderColor = Color.DarkGray;
        btnReset.DisabledState.CustomBorderColor = Color.DarkGray;
        btnReset.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
        btnReset.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
        btnReset.Dock = DockStyle.Fill;
        btnReset.FillColor = Color.Transparent;
        btnReset.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnReset.ForeColor = Color.FromArgb(76, 201, 240);
        btnReset.HoverState.BorderColor = Color.FromArgb(76, 201, 240);
        btnReset.HoverState.FillColor = Color.FromArgb(76, 201, 240, 80);
        btnReset.HoverState.ForeColor = Color.White;
        btnReset.Location = new Point(229, 587);
        btnReset.Margin = new Padding(229, 3, 229, 3);
        btnReset.Name = "btnReset";
        btnReset.ShadowDecoration.CustomizableEdges = customizableEdges8;
        btnReset.Size = new Size(685, 47);
        btnReset.TabIndex = 5;
        btnReset.Text = "Reset Queue";
        btnReset.Click += btnReset_Click;
        // 
        // lblTotal
        // 
        lblTotal.BackColor = Color.Transparent;
        lblTotal.Dock = DockStyle.Fill;
        lblTotal.Font = new Font("Segoe UI", 12F);
        lblTotal.ForeColor = Color.FromArgb(150, 160, 170);
        lblTotal.Location = new Point(3, 641);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(1137, 292);
        lblTotal.TabIndex = 6;
        lblTotal.TextAlign = ContentAlignment.BottomCenter;
        // 
        // QueueDisplay
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(13, 27, 42);
        ClientSize = new Size(1143, 933);
        Controls.Add(pnlMainContainer);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1026, 784);
        Name = "QueueDisplay";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Queue Display - Caculawan";
        pnlMainContainer.ResumeLayout(false);
        tlpCenter.ResumeLayout(false);
        pnlNumberBox.ResumeLayout(false);
        ResumeLayout(false);
    }
}
