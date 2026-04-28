using BrgyAQMS.Data;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;

namespace BrgyAQMS.Forms;

public partial class BarangayListForm : Form
{
    public BarangayListForm()
    {
        InitializeComponent();
        Helpers.FormStyler.ApplyContentForm(this);
        Load += BarangayListForm_Load;
    }

    private void BarangayListForm_Load(object? sender, EventArgs e)
    {
        picSeal.Image = Helpers.ResourceLoader.Scale("3. Minglanilla Municipal Seal Placeholder.png", 60, 60);

        // Setup DataGridView
        DataGridViewStyler.Apply(dgvBarangays);

        // Apply additional styling for clean appearance
        dgvBarangays.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
        dgvBarangays.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
        dgvBarangays.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        ConfigureDataGridView();
        LoadBarangayData();

        // Add CellFormatting event for badge styling
        dgvBarangays.CellFormatting += DgvBarangays_CellFormatting;
        dgvBarangays.SelectionChanged += DgvBarangays_SelectionChanged;
    }

    private void ConfigureDataGridView()
    {
        dgvBarangays.Columns.Clear();

        // BarangayID column (hidden)
        var colID = new DataGridViewTextBoxColumn
        {
            Name = "BarangayID",
            Visible = false
        };
        dgvBarangays.Columns.Add(colID);

        // Code column
        var colCode = new DataGridViewTextBoxColumn
        {
            Name = "Code",
            HeaderText = "Code",
            Width = 80,
            ReadOnly = true
        };
        dgvBarangays.Columns.Add(colCode);

        // Name column (fill)
        var colName = new DataGridViewTextBoxColumn
        {
            Name = "Name",
            HeaderText = "Barangay",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            ReadOnly = true
        };
        dgvBarangays.Columns.Add(colName);

        // Residents column
        var colResidents = new DataGridViewTextBoxColumn
        {
            Name = "Residents",
            HeaderText = "Residents",
            Width = 100,
            ReadOnly = true
        };
        dgvBarangays.Columns.Add(colResidents);

        // Appointments Today column
        var colAppts = new DataGridViewTextBoxColumn
        {
            Name = "Appointments Today",
            HeaderText = "Appointments Today",
            Width = 110,
            ReadOnly = true
        };
        dgvBarangays.Columns.Add(colAppts);

        // Transactions Today column
        var colTxns = new DataGridViewTextBoxColumn
        {
            Name = "Transactions Today",
            HeaderText = "Transactions Today",
            Width = 110,
            ReadOnly = true
        };
        dgvBarangays.Columns.Add(colTxns);

        // Configure styling
        dgvBarangays.AllowUserToAddRows = false;
        dgvBarangays.ReadOnly = true;
        dgvBarangays.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBarangays.MultiSelect = false;
    }

    private void LoadBarangayData()
    {
        dgvBarangays.Rows.Clear();

        var summaries = DatabaseManager.Instance.FetchBarangaySummaries();

        foreach (var summary in summaries)
        {
            dgvBarangays.Rows.Add(
                summary.BarangayID,
                summary.Code,
                summary.Name,
                summary.ResidentCount,
                summary.ApptsToday,
                summary.TxnsToday);
        }

        // Update total count label
        lblTotalBarangays.Text = $"{summaries.Count} barangays";
    }

    private void DgvBarangays_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;

        // Style the Residents column (badge - blue)
        if (dgvBarangays.Columns[e.ColumnIndex].Name == "Residents")
        {
            e.CellStyle.BackColor = Color.FromArgb(232, 245, 255);  // Light blue
            e.CellStyle.ForeColor = Color.FromArgb(13, 71, 161);    // Dark blue
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        // Style the ApptsToday column (badge - green)
        if (dgvBarangays.Columns[e.ColumnIndex].Name == "Appointments Today")
        {
            e.CellStyle.BackColor = Color.FromArgb(220, 245, 225);  // Light green
            e.CellStyle.ForeColor = Color.FromArgb(25, 135, 50);    // Dark green
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        // Style the TxnsToday column (badge - orange)
        if (dgvBarangays.Columns[e.ColumnIndex].Name == "Transactions Today")
        {
            e.CellStyle.BackColor = Color.FromArgb(255, 240, 220);  // Light orange
            e.CellStyle.ForeColor = Color.FromArgb(200, 100, 20);   // Dark orange
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }
    }

    private void DgvBarangays_SelectionChanged(object? sender, EventArgs e)
    {
        // Highlight entire row in #EBF3FF
        foreach (DataGridViewRow row in dgvBarangays.Rows)
        {
            if (row.Selected)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(235, 243, 255);  // #EBF3FF
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.White;
            }
        }
    }

    private void dgvBarangays_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
}

