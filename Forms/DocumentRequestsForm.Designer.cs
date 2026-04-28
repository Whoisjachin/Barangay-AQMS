using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace BrgyAQMS.Forms
{
    partial class DocumentRequestsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Guna2Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Guna2ComboBox cmbFilter = null!;
        private Label lblFilter = null!;
        private Guna2Button btnGenerate = null!;
        private Guna2DataGridView dgvRequests = null!;
        private ToolTip toolTip1 = null!;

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
            components = new System.ComponentModel.Container();
            pnlHeader = new Guna2Panel();
            lblTitle = new Label();
            cmbFilter = new Guna2ComboBox();
            lblFilter = new Label();
            btnGenerate = new Guna2Button();
            dgvRequests = new Guna2DataGridView();
            toolTip1 = new ToolTip(components);

            SuspendLayout();

            // pnlHeader
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 72;
            pnlHeader.FillColor = ColorTranslator.FromHtml("#0D1B2A");
            pnlHeader.BorderRadius = 0;
            pnlHeader.Padding = new Padding(16);

            // lblTitle
            lblTitle.Text = "DOCUMENT REQUESTS";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.AutoSize = false;
            lblTitle.Dock = DockStyle.Left;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.Width = 380;

            // lblFilter
            lblFilter.Text = "Filter by Type:";
            lblFilter.ForeColor = Color.White;
            lblFilter.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(400, 26);

            // cmbFilter
            cmbFilter.Location = new Point(492, 22);
            cmbFilter.Size = new Size(220, 32);
            cmbFilter.BorderRadius = 10;
            cmbFilter.FillColor = Color.White;
            cmbFilter.ForeColor = Color.FromArgb(13, 27, 42);
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;

            // btnGenerate
            btnGenerate.Text = "Generate Document";
            btnGenerate.BorderRadius = 10;
            btnGenerate.FillColor = ColorTranslator.FromHtml("#003580");
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Size = new Size(160, 36);
            btnGenerate.Location = new Point(732, 20);

            // dgvRequests
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.Location = new Point(16, 88);
            dgvRequests.Margin = new Padding(16);
            dgvRequests.ReadOnly = true;
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.ColumnHeadersHeight = 40;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml("#003580");
            dgvRequests.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvRequests.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvRequests.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(30, 30, 50);
            dgvRequests.BorderStyle = BorderStyle.None;
            dgvRequests.RowTemplate.Height = 34;
            dgvRequests.GridColor = ColorTranslator.FromHtml("#0D1B2A");
            dgvRequests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRequests.ThemeStyle.AlternatingRowsStyle.BackColor = ColorTranslator.FromHtml("#0F172A");

            dgvRequests.Columns.Add("RequestId", "ID");
            dgvRequests.Columns.Add("ResidentName", "Resident");
            dgvRequests.Columns.Add("DocumentType", "Document");
            dgvRequests.Columns.Add("Purpose", "Purpose");
            dgvRequests.Columns.Add("DateRequested", "Date Requested");
            dgvRequests.Columns.Add("Status", "Status");

            // Form
            BackColor = Color.FromArgb(13, 27, 42);
            Controls.Add(dgvRequests);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblFilter);
            pnlHeader.Controls.Add(cmbFilter);
            pnlHeader.Controls.Add(btnGenerate);
            Controls.Add(pnlHeader);
            Padding = new Padding(16);
            Size = new Size(920, 600);
            Name = "DocumentRequestsForm";
            ResumeLayout(false);
        }
    }
}
