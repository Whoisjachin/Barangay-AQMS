using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Drawing.Printing;
using System.Windows.Forms;
using BrgyAQMS.Models;
using Guna.UI2.WinForms;

namespace BrgyAQMS.Forms
{
    public partial class DocumentRequestsForm : Form
    {
        private readonly List<DocumentRequest> _requests = new();
        private BindingSource _bs = new();

        public DocumentRequestsForm()
        {
            InitializeComponent();
            ApplyStyling();
            Load += DocumentRequestsForm_Load;
            cmbFilter.SelectedIndexChanged += CmbFilter_SelectedIndexChanged;
            btnGenerate.Click += BtnGenerate_Click;
        }

        private void ApplyStyling()
        {
            // Guna components rounded corners
            cmbFilter.BorderRadius = 10;
            btnGenerate.BorderRadius = 10;

            // Header palette deep navy
            pnlHeader.FillColor = ColorTranslator.FromHtml("#0D1B2A");
            btnGenerate.FillColor = ColorTranslator.FromHtml("#003580");

            // tooltip
            try
            {
                var tt = new ToolTip();
                tt.SetToolTip(cmbFilter, "Filter shown requests by the selected document type.");
                tt.SetToolTip(btnGenerate, "Generate and preview the selected document.");
            }
            catch { }
        }

        private void DocumentRequestsForm_Load(object? sender, EventArgs e)
        {
            // sample data - replace with DB calls when available
            _requests.AddRange(new[]
            {
                new DocumentRequest{ RequestId=1, ResidentName="Juan Dela Cruz", DocumentType=DocumentType.Clearance, Purpose="Employment", DateRequested=DateTime.Today.AddDays(-2), Status=DocumentStatus.Pending},
                new DocumentRequest{ RequestId=2, ResidentName="Maria Santos", DocumentType=DocumentType.Indigency, Purpose="Scholarship", DateRequested=DateTime.Today.AddDays(-1), Status=DocumentStatus.Approved},
                new DocumentRequest{ RequestId=3, ResidentName="Pedro Reyes", DocumentType=DocumentType.BusinessPermit, Purpose="Renewal", DateRequested=DateTime.Today, Status=DocumentStatus.Pending},
                new DocumentRequest{ RequestId=4, ResidentName="Ana Lopez", DocumentType=DocumentType.Residency, Purpose="School Requirement", DateRequested=DateTime.Today, Status=DocumentStatus.Issued},
            });

            // populate filter combobox
            var types = Enum.GetValues(typeof(DocumentType)).Cast<DocumentType>().ToList();
            var list = new List<object> { new { Id = -1, Name = "-- All Types --" } };
            list.AddRange(types.Select(t => new { Id = (int)t, Name = t.ToString() }));
            cmbFilter.DisplayMember = "Name";
            cmbFilter.ValueMember = "Id";
            cmbFilter.DataSource = list;
            cmbFilter.SelectedIndex = 0;

            // bind grid
            _bs = new BindingSource();
            _bs.DataSource = _requests;
            dgvRequests.DataSource = _bs;

            // format columns
            dgvRequests.Columns["RequestId"].Width = 60;
            dgvRequests.Columns["DateRequested"].DefaultCellStyle.Format = "MMM dd, yyyy";

            // apply dark theme header
            dgvRequests.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#003580");
            dgvRequests.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRequests.EnableHeadersVisualStyles = false;

            FilterRequests(null);
        }

        // Filters the grid based on selected DocumentType. If null, shows all.
        private void FilterRequests(DocumentType? type)
        {
            IEnumerable<DocumentRequest> filtered = _requests;
            if (type.HasValue)
            {
                filtered = filtered.Where(r => r.DocumentType == type.Value);
            }

            _bs.DataSource = filtered.ToList();
            dgvRequests.DataSource = _bs;
        }

        private void CmbFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbFilter.SelectedValue is int id && id >= 0)
            {
                if (id == -1)
                {
                    FilterRequests(null);
                }
                else
                {
                    FilterRequests((DocumentType)id);
                }
            }
        }

        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a request to generate.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = Convert.ToInt32(dgvRequests.SelectedRows[0].Cells["RequestId"].Value);
            var req = _requests.FirstOrDefault(r => r.RequestId == id);
            if (req == null)
            {
                MessageBox.Show("Request not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // For demo, generate a Barangay Clearance template only when type is Clearance
            var pd = new PrintDocument();
            pd.PrintPage += (s, ev) => RenderClearance(ev.Graphics, req);
            pd.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40);

            var preview = new PrintPreviewDialog { Document = pd, Width = 900, Height = 700 };
            try
            {
                preview.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Print preview failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Template logic to draw a Barangay Clearance
        private void RenderClearance(Graphics g, DocumentRequest req)
        {
            var bounds = g.VisibleClipBounds;
            var left = (int)bounds.Left + 20;
            var top = (int)bounds.Top + 20;

            // Header
            using var headerFont = new Font("Segoe UI", 18, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 11, FontStyle.Regular);
            using var bold = new Font("Segoe UI", 12, FontStyle.Bold);

            var navColor = ColorTranslator.FromHtml("#003580");
            using var headerBrush = new SolidBrush(navColor);
            g.DrawString("BARANGAY CADULAWAN", headerFont, headerBrush, left, top);

            top += 40;
            g.DrawString("OFFICE OF THE PUNONG BARANGAY", subFont, Brushes.Black, left, top);
            top += 30;

            // Resident photo placeholder
            var photoRect = new Rectangle((int)bounds.Right - 160, 120, 120, 140);
            g.DrawRectangle(Pens.Black, photoRect);
            g.DrawString("Photo", subFont, Brushes.Gray, photoRect.Left + 30, photoRect.Top + 60);

            // Title
            top += 10;
            using var titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
            g.DrawString("BARANGAY CLEARANCE", titleFont, headerBrush, left, top);
            top += 40;

            // Body with placeholders
            var body = $@"This is to certify that {req.ResidentName} is a resident of Barangay Cadulawan.

Purpose: {req.Purpose}

Date Issued: {DateTime.Now:MMMM dd, yyyy}

This document is issued upon request for whatever legal purposes it may serve."
                ;
            var bodyRect = new Rectangle(left, top, (int)bounds.Width - 220, 200);
            using var bodyFont = new Font("Segoe UI", 11);
            g.DrawString(body, bodyFont, Brushes.Black, bodyRect);

            top = bodyRect.Bottom + 40;
            g.DrawString("Punong Barangay:", bold, Brushes.Black, left, top);
            g.DrawString("(Signature over printed name)", subFont, Brushes.Gray, left + 200, top + 20);
        }
    }
}
