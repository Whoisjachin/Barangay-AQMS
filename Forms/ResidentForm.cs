using BrgyAQMS.Data;
using BrgyAQMS.Enums;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;
using Guna.UI2.WinForms;

namespace BrgyAQMS.Forms;

public partial class ResidentForm : Form
{
    private readonly User _currentUser;
    private readonly int _barangayID;
    private int _editingResidentID = 0;
    private List<Resident> _allResidents = new();

    public ResidentForm(User currentUser, int barangayID)
    {
        InitializeComponent();
        Helpers.FormStyler.ApplyContentForm(this);
        BackColor = Color.FromArgb(244, 246, 249);
        _currentUser = currentUser;
        _barangayID = barangayID;

        Load += ResidentForm_Load;
        Opacity = 0;
        Shown += (_, _) => StartFadeIn();
        DatabaseManager.Instance.DataChanged += HandleDataChanged;
        FormClosed += (_, _) => DatabaseManager.Instance.DataChanged -= HandleDataChanged;
        ApplyButtonTransitions(this);
    }

    private void ResidentForm_Load(object? sender, EventArgs e)
    {
        DataGridViewStyler.Apply(dgvResidents);

        var barangays = DatabaseManager.Instance.FetchBarangays();

        if (_currentUser.Role == UserRole.Admin)
        {
            cmbBarangay.DataSource = barangays.ToList();
            cmbBarangay.DisplayMember = "Name";
            cmbBarangay.ValueMember = "BarangayID";
            cmbBarangay.Enabled = true;
        }
        else
        {
            var mine = barangays.Where(b => b.BarangayID == _barangayID).ToList();
            cmbBarangay.DataSource = mine;
            cmbBarangay.DisplayMember = "Name";
            cmbBarangay.ValueMember = "BarangayID";
            cmbBarangay.Enabled = false;
        }

        LoadResidents();

        // Reposition empty state when the grid or form is resized
        dgvResidents.SizeChanged += (_, _) => ShowEmptyState(dgvResidents.Rows.Count == 0);
        Resize += (_, _) => ShowEmptyState(dgvResidents.Rows.Count == 0);

        // Load banner image (same as dashboard)
        try
        {
            Image bannerImage = BrgyAQMS.Helpers.ResourceLoader.Load("dashboard_banner.png");
            if (bannerImage != null)
            {
                picHeroBanner.Image = bannerImage;
                System.Diagnostics.Debug.WriteLine("✅ Resident form banner loaded successfully!");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("❌ Banner image not found in Resources folder");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"❌ Error loading banner: {ex.Message}");
        }

        // Load empty state image
        try
        {
            picEmptyState.Image = Helpers.ResourceLoader.Scale(
                "Empty state when DataGridView has no records.png", 150, 150);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"⚠ Empty state image error: {ex.Message}");
        }

        // Load button icons
        try
        {
            btnSave.Image = Helpers.ResourceLoader.Scale("resident_save_icon.png", 18, 18);
            btnSave.ImageAlign = HorizontalAlignment.Left;
            btnSave.Text = " SAVE";

            btnClear.Image = Helpers.ResourceLoader.Scale("resident_clear_icon.png", 18, 18);
            btnClear.ImageAlign = HorizontalAlignment.Left;
            btnClear.Text = " CLEAR";

            btnEdit.Image = Helpers.ResourceLoader.Scale("resident_edit_icon.png", 18, 18);
            btnEdit.ImageAlign = HorizontalAlignment.Left;
            btnEdit.Text = " EDIT";

            btnDelete.Image = Helpers.ResourceLoader.Scale("resident_delete_icon.png", 18, 18);
            btnDelete.ImageAlign = HorizontalAlignment.Left;
            btnDelete.Text = " DELETE";

            System.Diagnostics.Debug.WriteLine("✅ Resident form button icons loaded successfully!");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"⚠ Icon loading error: {ex.Message}");
        }

        // Apply global input limitations and attach handlers
        try
        {
            txtName.MaxLength = 100;
            txtAddress.MaxLength = 150;
            txtContact.MaxLength = 11;
            txtContact.KeyPress -= TxtContact_KeyPress;
            txtContact.KeyPress += TxtContact_KeyPress;
        }
        catch { }
    }

    private void LoadResidents()
    {
        SetLoadingState(true);
        try
        {
            _allResidents = _currentUser.Role == UserRole.Admin
                ? DatabaseManager.Instance.FetchResidents(null).ToList()
                : DatabaseManager.Instance.FetchResidents(_barangayID).ToList();

            PopulateGrid(_allResidents);
            ShowEmptyState(_allResidents.Count == 0);
        }
        finally
        {
            SetLoadingState(false);
        }
    }

    private void PopulateGrid(List<Resident> residents)
    {
        var barangayNames = DatabaseManager.Instance.FetchBarangays()
            .ToDictionary(b => b.BarangayID, b => b.Name);

        dgvResidents.Rows.Clear();
        foreach (var r in residents)
        {
            var barangayName = barangayNames.TryGetValue(r.BarangayID, out var name) ? name : string.Empty;
            dgvResidents.Rows.Add(r.ResidentID, barangayName, r.Name, r.Address, r.Contact);
        }
    }

    private void ShowEmptyState(bool isEmpty)
    {
        dgvResidents.Visible = !isEmpty;
        picEmptyState.Visible = isEmpty;
        lblEmptyState.Visible = isEmpty;

        if (isEmpty)
        {
            // Center the empty state picture and label in the CENTER of the GridView area
            int gridX = dgvResidents.Left;
            int gridY = dgvResidents.Top;
            int gridW = dgvResidents.Width;
            int gridH = dgvResidents.Height;

            int picX = gridX + Math.Max(0, (gridW - picEmptyState.Width) / 2);
            int picY = gridY + Math.Max(0, (gridH - picEmptyState.Height - lblEmptyState.Height - 20) / 2);

            picEmptyState.Location = new Point(picX, picY);

            // Center the empty state label below the picture (within GridView)
            int lblX = gridX + Math.Max(0, (gridW - lblEmptyState.Width) / 2);
            int lblY = picY + picEmptyState.Height + 12;
            lblEmptyState.Location = new Point(lblX, lblY);

            picEmptyState.BringToFront();
            lblEmptyState.BringToFront();
        }
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        int brgy = _currentUser.Role == UserRole.Admin && cmbBarangay.SelectedValue is int selectedBrgy
            ? selectedBrgy
            : _barangayID;

        // Title-case the name and normalize input
        var name = BrgyAQMS.Helpers.ValidationHelper.ToTitleCaseName(txtName.Text.Trim());
        var address = txtAddress.Text.Trim();
        var contact = txtContact.Text.Trim();

        var resident = new Resident(brgy, name, address, contact);

        if (!resident.IsValid()) 
        {
            ToastNotification.Show("Name and Barangay are required.", ToastType.Error);
            return;
        }

        // Validate phone format when provided
        if (!string.IsNullOrWhiteSpace(contact) && !BrgyAQMS.Helpers.ValidationHelper.IsValidPhilippineMobile(contact))
        {
            BrgyAQMS.Helpers.FormValidationHelper.ShowFieldError(txtContact, "Must be 11 digits and start with 09");
            _ = BrgyAQMS.Helpers.FormValidationHelper.ShakeAsync(txtContact);
            ToastNotification.Show("Phone number must be 11 digits and start with '09'.", ToastType.Error);
            return;
        }

        if (_editingResidentID > 0)
        {
            resident.ResidentID = _editingResidentID;
            if (DatabaseManager.Instance.UpdateResident(resident))
            {
                ToastNotification.Show("Resident updated.", ToastType.Success);
                _editingResidentID = 0;
                btnSave.Text = " SAVE";
                ClearFields();
                LoadResidents();
            }
            else
            {
                ToastNotification.Show("Failed to save resident.", ToastType.Error);
            }
            return;
        }

        if (DatabaseManager.Instance.InsertResident(resident))
        {
            ToastNotification.Show("Resident saved successfully.", ToastType.Success);
            _editingResidentID = 0;
            btnSave.Text = " SAVE";
            ClearFields();
            LoadResidents();
        }
        else
        {
            ToastNotification.Show("Failed to save resident.", ToastType.Error);
        }
    }

    private void BtnEdit_Click(object sender, EventArgs e)
    {
        PopulateFromSelectedRow();
    }

    private void BtnDelete_Click(object sender, EventArgs e)
    {
        if (dgvResidents.SelectedRows.Count == 0)
        {
            ToastNotification.Show("Select a resident to delete.", ToastType.Warning);
            return;
        }

        var selectedRow = dgvResidents.SelectedRows[0];
        var residentId = Convert.ToInt32(selectedRow.Cells[0].Value);
        var residentName = Convert.ToString(selectedRow.Cells[2].Value) ?? string.Empty;

        var confirm = MessageBox.Show(
            $"Are you sure you want to delete '{residentName}'?\n\nThis action cannot be undone.",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
        if (confirm == DialogResult.No)
        {
            return;
        }

        var result = DatabaseManager.Instance.DeleteResident(residentId);

        if (result)
        {
            ToastNotification.Show("Resident deleted successfully.", ToastType.Success);
            ClearFields();
            LoadResidents();
        }
        else
        {
            ToastNotification.Show(DatabaseManager.Instance.LastError, ToastType.Error);
        }
    }

    private void DgvResidents_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        PopulateFromSelectedRow();
    }

    private void BtnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
        _editingResidentID = 0;
        btnSave.Text = " SAVE";
    }

    private void ClearFields()
    {
        txtName.Clear();
        txtAddress.Clear();
        txtContact.Clear();
        BrgyAQMS.Helpers.FormValidationHelper.ClearFieldError(txtContact);
        txtSearch.Clear();
    }

    private void PopulateFromSelectedRow()
    {
        if (dgvResidents.SelectedRows.Count == 0)
        {
            return;
        }

        var selectedRow = dgvResidents.SelectedRows[0];
        _editingResidentID = Convert.ToInt32(selectedRow.Cells[0].Value);
        txtName.Text = Convert.ToString(selectedRow.Cells[2].Value) ?? string.Empty;
        txtAddress.Text = Convert.ToString(selectedRow.Cells[3].Value) ?? string.Empty;
        txtContact.Text = Convert.ToString(selectedRow.Cells[4].Value) ?? string.Empty;
        btnSave.Text = "UPDATE";
    }

    private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            PerformSearch();
        }
    }

    private void TxtContact_KeyPress(object? sender, KeyPressEventArgs e)
    {
        // Allow only digits and control keys (backspace)
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    private void PerformSearch()
    {
        var searchTerm = txtSearch.Text.Trim().ToLower();

        if (string.IsNullOrEmpty(searchTerm))
        {
            PopulateGrid(_allResidents);
            ShowEmptyState(_allResidents.Count == 0);
            return;
        }

        // Filter by Name (contains) or ID (exact match)
        var filtered = _allResidents.Where(r =>
            r.Name.ToLower().Contains(searchTerm) ||
            r.ResidentID.ToString() == searchTerm).ToList();

        PopulateGrid(filtered);
        ShowEmptyState(filtered.Count == 0);
    }

    private void SetLoadingState(bool isLoading)
    {
        if (isLoading)
        {
            lblLoading.Location = new Point(
                dgvResidents.Left + (dgvResidents.Width - lblLoading.Width) / 2,
                dgvResidents.Top + (dgvResidents.Height - lblLoading.Height) / 2);
        }

        lblLoading.Visible = isLoading;
        dgvResidents.Visible = !isLoading;
    }

    private void picHeroBanner_Click(object sender, EventArgs e)
    {

    }

    private void txtSearch_TextChanged(object sender, EventArgs e)
    {

    }

    private void lblLoading_Click(object sender, EventArgs e)
    {

    }

    private void HandleDataChanged()
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        BeginInvoke(LoadResidents);
    }

    private async void StartFadeIn()
    {
        for (var i = 0; i <= 10; i++)
        {
            Opacity = i / 10.0;
            await Task.Delay(20);
        }
    }

    private static void ApplyButtonTransitions(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is Guna2Button button)
            {
                button.HoverState.FillColor = ColorTranslator.FromHtml("#0D1B2A");
                button.HoverState.ForeColor = Color.White;
                button.Animated = true;
            }

            if (control.HasChildren)
            {
                ApplyButtonTransitions(control);
            }
        }
    }
}
