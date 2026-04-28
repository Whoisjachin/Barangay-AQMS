using BrgyAQMS.Data;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;

namespace BrgyAQMS.Forms;

public sealed class ResidentSearchOverlayForm : Form
{
    private readonly int _barangayId;
    private readonly TextBox _txtSearch = new();
    private readonly DataGridView _grid = new();
    private List<Resident> _residents = new();
    public int SelectedResidentId { get; private set; }

    public ResidentSearchOverlayForm(int barangayId)
    {
        _barangayId = barangayId;
        Text = "Select Resident";
        StartPosition = FormStartPosition.CenterParent;
        Width = 700;
        Height = 500;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        BackColor = ColorTranslator.FromHtml("#0D1B2A");
        ForeColor = Color.White;
        Opacity = 0;
        Shown += (_, _) => StartFadeIn();

        BuildUi();
        LoadResidents();
    }

    private void BuildUi()
    {
        _txtSearch.SetBounds(20, 20, 640, 30);
        _txtSearch.TextChanged += (_, _) => ApplyFilter();

        _grid.SetBounds(20, 60, 640, 350);
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Columns.Add("ResidentID", "ID");
        _grid.Columns.Add("Name", "Name");
        _grid.Columns.Add("Address", "Address");
        _grid.DoubleClick += (_, _) => SelectResident();

        var btnSelect = new Button
        {
            Text = "Use Selected",
            Left = 540,
            Top = 420,
            Width = 120,
            Height = 30,
            BackColor = ColorTranslator.FromHtml("#003580"),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnSelect.Click += (_, _) => SelectResident();

        Controls.AddRange(new Control[] { _txtSearch, _grid, btnSelect });
    }

    private void LoadResidents()
    {
        _residents = DatabaseManager.Instance.FetchResidents(_barangayId).ToList();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var term = _txtSearch.Text.Trim().ToLowerInvariant();
        var filtered = string.IsNullOrWhiteSpace(term)
            ? _residents
            : _residents.Where(r => r.Name.ToLowerInvariant().Contains(term) || r.ResidentID.ToString() == term).ToList();

        _grid.Rows.Clear();
        foreach (var r in filtered)
        {
            _grid.Rows.Add(r.ResidentID, r.Name, r.Address);
        }
    }

    private void SelectResident()
    {
        if (_grid.SelectedRows.Count == 0)
        {
            ToastHelper.Warning("Select a resident first.");
            return;
        }

        SelectedResidentId = Convert.ToInt32(_grid.SelectedRows[0].Cells["ResidentID"].Value);
        DialogResult = DialogResult.OK;
        Close();
    }

    private async void StartFadeIn()
    {
        for (var i = 0; i <= 10; i++)
        {
            Opacity = i / 10.0;
            await Task.Delay(20);
        }
    }
}
