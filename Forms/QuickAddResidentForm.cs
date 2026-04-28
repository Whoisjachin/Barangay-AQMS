using BrgyAQMS.Data;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;

namespace BrgyAQMS.Forms;

public sealed class QuickAddResidentForm : Form
{
    private readonly User _currentUser;
    private readonly int _defaultBarangayId;
    private readonly ComboBox _cmbBarangay = new();
    private readonly TextBox _txtName = new();
    private readonly TextBox _txtAddress = new();
    private readonly TextBox _txtContact = new();
    private readonly Button _btnSave = new();
    private readonly Button _btnCancel = new();

    public QuickAddResidentForm(User currentUser, int defaultBarangayId)
    {
        _currentUser = currentUser;
        _defaultBarangayId = defaultBarangayId;

        Text = "Quick Add Resident";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Width = 520;
        Height = 360;
        BackColor = ColorTranslator.FromHtml("#0D1B2A");
        ForeColor = Color.White;
        Opacity = 0;
        Shown += (_, _) => StartFadeIn();

        BuildUi();
        LoadBarangays();
    }

    private void BuildUi()
    {
        var lblBarangay = BuildLabel("Barangay", 20, 20);
        _cmbBarangay.SetBounds(20, 45, 460, 30);
        _cmbBarangay.DropDownStyle = ComboBoxStyle.DropDownList;

        var lblName = BuildLabel("Resident Name", 20, 85);
        _txtName.SetBounds(20, 110, 460, 30);

        var lblAddress = BuildLabel("Address", 20, 150);
        _txtAddress.SetBounds(20, 175, 460, 30);

        var lblContact = BuildLabel("Contact", 20, 215);
        _txtContact.SetBounds(20, 240, 460, 30);

        _btnSave.Text = "Save";
        _btnSave.SetBounds(300, 280, 85, 30);
        _btnSave.BackColor = ColorTranslator.FromHtml("#003580");
        _btnSave.ForeColor = Color.White;
        _btnSave.FlatStyle = FlatStyle.Flat;
        _btnSave.Click += (_, _) => SaveResident();

        _btnCancel.Text = "Cancel";
        _btnCancel.SetBounds(395, 280, 85, 30);
        _btnCancel.BackColor = ColorTranslator.FromHtml("#0D1B2A");
        _btnCancel.ForeColor = Color.White;
        _btnCancel.FlatStyle = FlatStyle.Flat;
        _btnCancel.Click += (_, _) => Close();

        Controls.AddRange(new Control[]
        {
            lblBarangay, _cmbBarangay, lblName, _txtName, lblAddress, _txtAddress, lblContact, _txtContact, _btnSave, _btnCancel
        });
    }

    private Label BuildLabel(string text, int x, int y)
    {
        return new Label
        {
            Text = text,
            Left = x,
            Top = y,
            Width = 200,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
    }

    private void LoadBarangays()
    {
        var barangays = DatabaseManager.Instance.FetchBarangays();
        _cmbBarangay.DataSource = barangays;
        _cmbBarangay.DisplayMember = "Name";
        _cmbBarangay.ValueMember = "BarangayID";

        if (_currentUser is Staff)
        {
            _cmbBarangay.SelectedValue = _defaultBarangayId;
            _cmbBarangay.Enabled = false;
        }
    }

    private void SaveResident()
    {
        if (_cmbBarangay.SelectedValue is not int barangayId || string.IsNullOrWhiteSpace(_txtName.Text))
        {
            ToastHelper.Error("Barangay and resident name are required.");
            return;
        }

        var resident = new Resident(barangayId, _txtName.Text.Trim(), _txtAddress.Text.Trim(), _txtContact.Text.Trim());
        if (!DatabaseManager.Instance.InsertResident(resident))
        {
            ToastHelper.Error($"Failed to save resident: {DatabaseManager.Instance.LastError}");
            return;
        }

        ToastHelper.Success("Resident saved successfully.");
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
