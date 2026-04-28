namespace BrgyAQMS.Forms;

partial class BarangayListForm
{
    private System.ComponentModel.IContainer components = null;
    private PictureBox picSeal = null!;
    private Label lblTitle = null!;
    private Panel pnlHeader = null!;
    private DataGridView dgvBarangays = null!;
    private Label lblTotalBarangays = null!;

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
        lblTitle = new Label();
        picSeal = new PictureBox();
        dgvBarangays = new DataGridView();
        lblTotalBarangays = new Label();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picSeal).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvBarangays).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(picSeal);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(3, 2, 3, 2);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(14, 12, 14, 12);
        pnlHeader.Size = new Size(861, 60);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(0, 53, 128);
        lblTitle.Location = new Point(75, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(335, 30);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Barangays — Minglanilla, Cebu";
        // 
        // picSeal
        // 
        picSeal.BackColor = Color.Transparent;
        picSeal.Location = new Point(14, 8);
        picSeal.Margin = new Padding(3, 2, 3, 2);
        picSeal.Name = "picSeal";
        picSeal.Size = new Size(52, 45);
        picSeal.SizeMode = PictureBoxSizeMode.Zoom;
        picSeal.TabIndex = 0;
        picSeal.TabStop = false;
        // 
        // dgvBarangays
        // 
        dgvBarangays.AllowUserToAddRows = false;
        dgvBarangays.AllowUserToDeleteRows = false;
        dgvBarangays.AllowUserToResizeRows = false;
        dgvBarangays.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvBarangays.BackgroundColor = Color.White;
        dgvBarangays.BorderStyle = BorderStyle.None;
        dgvBarangays.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvBarangays.Location = new Point(14, 72);
        dgvBarangays.Margin = new Padding(3, 2, 3, 2);
        dgvBarangays.Name = "dgvBarangays";
        dgvBarangays.ReadOnly = true;
        dgvBarangays.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBarangays.Size = new Size(847, 338);
        dgvBarangays.TabIndex = 1;
        dgvBarangays.CellContentClick += dgvBarangays_CellContentClick;
        // 
        // lblTotalBarangays
        // 
        lblTotalBarangays.AutoSize = true;
        lblTotalBarangays.Font = new Font("Segoe UI", 9F);
        lblTotalBarangays.ForeColor = Color.FromArgb(100, 100, 100);
        lblTotalBarangays.Location = new Point(14, 420);
        lblTotalBarangays.Name = "lblTotalBarangays";
        lblTotalBarangays.Size = new Size(76, 15);
        lblTotalBarangays.TabIndex = 2;
        lblTotalBarangays.Text = "19 barangays";
        // 
        // BarangayListForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 249);
        ClientSize = new Size(861, 421);
        Controls.Add(lblTotalBarangays);
        Controls.Add(dgvBarangays);
        Controls.Add(pnlHeader);
        Margin = new Padding(3, 2, 3, 2);
        Name = "BarangayListForm";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picSeal).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvBarangays).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
