using BrgyAQMS.Data;
using BrgyAQMS.Helpers;
using BrgyAQMS.Models;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;

namespace BrgyAQMS.Forms;

public class ResidentRegisterForm : Form
{
    private sealed class ResidentItem
    {
        public int ResidentID { get; init; }
        public string Display { get; init; } = string.Empty;
        public override string ToString() => Display;
    }

    private readonly Panel cardPanel = new();
    private readonly Label lblTitle = new();
    private readonly Label lblBarangay = new();
    private readonly Label lblResident = new();
    private readonly Label lblUsername = new();
    private readonly Label lblPassword = new();
    private readonly Label lblConfirm = new();

    private readonly ComboBox cmbBarangay = new();
    private readonly ComboBox cmbResident = new();
    private readonly ListBox lstResidentSuggestions = new();
    private readonly TextBox txtResidentSearch = new();
    private List<Resident> _allResidents = new();
    private Resident? _selectedResident = null;
    private readonly TextBox txtUsername = new();
    private readonly TextBox txtPassword = new();
    private readonly TextBox txtConfirm = new();

    private readonly Label lblError = new();
    private readonly Button btnCreate = new();

    public ResidentRegisterForm()
    {
        InitializeComponent();
        CenterCardPanel();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        Text = "Resident Registration";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(900, 560);
        BackgroundImage = ResourceLoader.Load("Login Screen Background_Hero Image.png");
        BackgroundImageLayout = ImageLayout.Stretch;

        cardPanel.Size = new Size(350, 480);
        cardPanel.BackColor = Color.White;
        cardPanel.Paint += CardPanel_Paint;

        lblTitle.AutoSize = true;
        lblTitle.Text = "Create Resident Account";
        lblTitle.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
        lblTitle.ForeColor = ColorTranslator.FromHtml("#003580");
        lblTitle.Location = new Point(24, 22);

        lblBarangay.AutoSize = true;
        lblBarangay.Text = "Barangay";
        lblBarangay.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblBarangay.Location = new Point(24, 84);

        cmbBarangay.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBarangay.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        cmbBarangay.Location = new Point(24, 105);
        cmbBarangay.Size = new Size(302, 31);
        cmbBarangay.SelectedIndexChanged += CmbBarangay_SelectedIndexChanged;

        lblResident.AutoSize = true;
        lblResident.Text = "Resident";
        lblResident.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblResident.Location = new Point(24, 146);

        // Combo remains non-editable - selection only
        cmbResident.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbResident.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        cmbResident.Location = new Point(24, 167);
        cmbResident.Size = new Size(302, 31);
        cmbResident.SelectedIndexChanged += CmbResident_SelectedIndexChanged;
        cmbResident.Leave += (_, _) =>
        {
            // restore the search textbox when combo loses focus
            try { txtResidentSearch.Visible = true; } catch { }
        };

        // Search textbox overlays the combobox to provide filtering (prevents typing into the ComboBox itself)
        txtResidentSearch.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        txtResidentSearch.Location = new Point(24, 167);
        txtResidentSearch.Size = new Size(302, 31);
        txtResidentSearch.PlaceholderText = "Search resident...";
        txtResidentSearch.KeyUp += TxtResidentSearch_KeyUp;
        txtResidentSearch.KeyDown += TxtResidentSearch_KeyDown;
        txtResidentSearch.Leave += (_, _) =>
        {
            Task.Delay(200).ContinueWith(_ => BeginInvoke(() => lstResidentSuggestions.Visible = false));
        };

        lstResidentSuggestions.BorderStyle = BorderStyle.FixedSingle;
        lstResidentSuggestions.Font = new Font("Segoe UI", 10f);
        lstResidentSuggestions.Location = new Point(24, 200);
        lstResidentSuggestions.Size = new Size(302, 90);
        lstResidentSuggestions.IntegralHeight = false;
        lstResidentSuggestions.ItemHeight = txtResidentSearch.Font.Height + 8;
        lstResidentSuggestions.Visible = false;
        lstResidentSuggestions.Click += LstResidentSuggestions_Click;
        lstResidentSuggestions.MouseMove += (s, e) =>
        {
            int idx = lstResidentSuggestions.IndexFromPoint(e.Location);
            if (idx >= 0 && idx < lstResidentSuggestions.Items.Count)
                lstResidentSuggestions.SelectedIndex = idx;
        };

        lblUsername.AutoSize = true;
        lblUsername.Text = "Username";
        lblUsername.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblUsername.Location = new Point(24, 208);

        txtUsername.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        txtUsername.Location = new Point(24, 229);
        txtUsername.Size = new Size(302, 29);

        lblPassword.AutoSize = true;
        lblPassword.Text = "Password";
        lblPassword.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblPassword.Location = new Point(24, 268);

        txtPassword.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        txtPassword.Location = new Point(24, 289);
        txtPassword.Size = new Size(302, 29);
        txtPassword.PasswordChar = '●';

        lblConfirm.AutoSize = true;
        lblConfirm.Text = "Confirm Password";
        lblConfirm.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblConfirm.Location = new Point(24, 328);

        txtConfirm.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        txtConfirm.Location = new Point(24, 349);
        txtConfirm.Size = new Size(302, 29);
        txtConfirm.PasswordChar = '●';

        lblError.AutoSize = true;
        lblError.Text = "Error message";
        lblError.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
        lblError.ForeColor = Color.Red;
        lblError.Location = new Point(24, 387);
        lblError.Visible = false;

        btnCreate.Text = "CREATE ACCOUNT";
        btnCreate.Size = new Size(302, 46);
        btnCreate.Location = new Point(24, 414);
        btnCreate.FlatStyle = FlatStyle.Flat;
        btnCreate.FlatAppearance.BorderSize = 0;
        btnCreate.BackColor = ColorTranslator.FromHtml("#003580");
        btnCreate.ForeColor = Color.White;
        btnCreate.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnCreate.UseVisualStyleBackColor = false;
        btnCreate.Click += BtnCreate_Click;
        btnCreate.Paint += BtnCreate_Paint;

        cardPanel.Controls.Add(lblTitle);
        cardPanel.Controls.Add(lblBarangay);
        cardPanel.Controls.Add(cmbBarangay);
        cardPanel.Controls.Add(lblResident);
        cardPanel.Controls.Add(cmbResident);
        cardPanel.Controls.Add(txtResidentSearch);
        cardPanel.Controls.Add(lstResidentSuggestions);
        cardPanel.Controls.Add(lblUsername);
        cardPanel.Controls.Add(txtUsername);
        cardPanel.Controls.Add(lblPassword);
        cardPanel.Controls.Add(txtPassword);
        cardPanel.Controls.Add(lblConfirm);
        cardPanel.Controls.Add(txtConfirm);
        cardPanel.Controls.Add(lblError);
        cardPanel.Controls.Add(btnCreate);

        Controls.Add(cardPanel);

        Load += ResidentRegisterForm_Load;
        Resize += (_, _) => CenterCardPanel();
        ResumeLayout(false);
    }

    private void ResidentRegisterForm_Load(object? sender, EventArgs e)
    {
        var barangays = DatabaseManager.Instance.FetchBarangays();
        cmbBarangay.DataSource = barangays;
        cmbBarangay.DisplayMember = "Name";
        cmbBarangay.ValueMember = "BarangayID";
    }

    private void CmbBarangay_SelectedIndexChanged(object? sender, EventArgs e)
    {
        lblError.Visible = false;
        cmbResident.DataSource = null;
        cmbResident.Items.Clear();
        if (cmbBarangay.SelectedValue is not int barangayId) return;

        var residents = DatabaseManager.Instance.FetchResidents(barangayId);
        _allResidents = residents ?? new List<Resident>();

        var items = _allResidents.Select(r => new ResidentItem
        {
            ResidentID = r.ResidentID,
            Display = $"{r.Name} — {r.Contact}"
        }).ToList();

        cmbResident.DataSource = items;
        cmbResident.DisplayMember = "Display";
        cmbResident.ValueMember = "ResidentID";
        // reset search state
        txtResidentSearch.Text = string.Empty;
        lstResidentSuggestions.Visible = false;
        _selectedResident = null;
    }

    private void LstResidentSuggestions_Click(object sender, EventArgs e)
    {
        if (lstResidentSuggestions.SelectedItem is Resident selected)
        {
            _selectedResident = selected;
            try { cmbResident.SelectedValue = selected.ResidentID; } catch { }
            try { txtResidentSearch.Text = selected.Name; } catch { }
            lstResidentSuggestions.Visible = false;
            txtResidentSearch.Focus();
        }
    }

    private void TxtResidentSearch_KeyUp(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Escape)
        {
            lstResidentSuggestions.Visible = false;
            return;
        }

        string term = txtResidentSearch.Text ?? string.Empty;
        var filtered = string.IsNullOrWhiteSpace(term)
            ? new List<Resident>(_allResidents)
            : _allResidents.Where(r => r.Name.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();

        try
        {
            lstResidentSuggestions.DataSource = filtered;
            lstResidentSuggestions.DisplayMember = "Name";
            lstResidentSuggestions.Visible = filtered.Count > 0;
            if (lstResidentSuggestions.Visible) lstResidentSuggestions.BringToFront();
            // size listbox to at most 8 items for easier typing/navigation
            int visibleCount = Math.Min(8, filtered.Count);
            lstResidentSuggestions.ItemHeight = txtResidentSearch.Font.Height + 8;
            if (visibleCount > 0)
                lstResidentSuggestions.Height = visibleCount * lstResidentSuggestions.ItemHeight + 4;
            lstResidentSuggestions.SelectedIndex = filtered.Count > 0 ? 0 : -1;
        }
        catch { }
    }

    private void TxtResidentSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (!lstResidentSuggestions.Visible && e.KeyCode != Keys.PageDown && e.KeyCode != Keys.PageUp) return;

        // compute page size from current listbox sizing
        int pageSize = 8;
        try
        {
            if (lstResidentSuggestions.ItemHeight > 0)
                pageSize = Math.Max(1, lstResidentSuggestions.Height / lstResidentSuggestions.ItemHeight);
        }
        catch { }

        if (e.Control && e.KeyCode == Keys.Down)
        {
            // move focus to the underlying ComboBox and open it. Hide the search textbox temporarily.
            try
            {
                txtResidentSearch.Visible = false;
                cmbResident.Focus();
                cmbResident.DroppedDown = true;
            }
            catch { }
            e.Handled = true;
            return;
        }

        if (e.KeyCode == Keys.Down)
        {
            if (lstResidentSuggestions.SelectedIndex < lstResidentSuggestions.Items.Count - 1)
                lstResidentSuggestions.SelectedIndex++;
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Up)
        {
            if (lstResidentSuggestions.SelectedIndex > 0)
                lstResidentSuggestions.SelectedIndex--;
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Enter)
        {
            if (lstResidentSuggestions.SelectedItem is Resident sel)
            {
                _selectedResident = sel;
                try { cmbResident.SelectedValue = sel.ResidentID; } catch { }
                try { txtResidentSearch.Text = sel.Name; } catch { }
                lstResidentSuggestions.Visible = false;
                txtResidentSearch.SelectionStart = txtResidentSearch.Text.Length;
            }
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Escape)
        {
            lstResidentSuggestions.Visible = false;
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.PageDown)
        {
            if (lstResidentSuggestions.Items.Count > 0)
            {
                lstResidentSuggestions.SelectedIndex = Math.Min(lstResidentSuggestions.Items.Count - 1, lstResidentSuggestions.SelectedIndex + pageSize);
            }
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.PageUp)
        {
            if (lstResidentSuggestions.Items.Count > 0)
            {
                lstResidentSuggestions.SelectedIndex = Math.Max(0, lstResidentSuggestions.SelectedIndex - pageSize);
            }
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Home)
        {
            if (lstResidentSuggestions.Items.Count > 0)
                lstResidentSuggestions.SelectedIndex = 0;
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.End)
        {
            if (lstResidentSuggestions.Items.Count > 0)
                lstResidentSuggestions.SelectedIndex = lstResidentSuggestions.Items.Count - 1;
            e.Handled = true;
        }
    }

    // Combo dropdown behavior unnecessary; suggestions are provided by txtResidentSearch + lstResidentSuggestions

    private void CmbResident_SelectedIndexChanged(object? sender, EventArgs e)
    {
        try
        {
            if (cmbResident.SelectedItem is ResidentItem ri)
            {
                _selectedResident = _allResidents.FirstOrDefault(x => x.ResidentID == ri.ResidentID);
                return;
            }

            if (cmbResident.SelectedValue is int id)
            {
                _selectedResident = _allResidents.FirstOrDefault(x => x.ResidentID == id);
            }
        }
        catch { }
    }

    private void BtnCreate_Click(object? sender, EventArgs e)
    {
        lblError.Visible = false;

        if (cmbBarangay.SelectedValue is not int selectedBarangayId
            || string.IsNullOrWhiteSpace(txtUsername.Text)
            || string.IsNullOrWhiteSpace(txtPassword.Text)
            || string.IsNullOrWhiteSpace(txtConfirm.Text))
        {
            ShowError("Please complete all required fields.");
            return;
        }
        int selectedResidentId;
        if (cmbResident.SelectedItem is ResidentItem selectedItem)
        {
            selectedResidentId = selectedItem.ResidentID;
        }
        else if (_selectedResident != null)
        {
            selectedResidentId = _selectedResident.ResidentID;
        }
        else if (cmbResident.SelectedValue is int val)
        {
            selectedResidentId = val;
        }
        else
        {
            ShowError("Please select a resident.");
            return;
        }

        if (txtPassword.Text != txtConfirm.Text)
        {
            ShowError("Passwords do not match.");
            return;
        }

        if (txtPassword.Text.Length < 6)
        {
            ShowError("Password must be at least 6 characters.");
            return;
        }

        var result = DatabaseManager.Instance.RegisterResidentAccount(
            txtUsername.Text.Trim(),
            txtPassword.Text,
            selectedResidentId,
            selectedBarangayId);

        if (result > 0)
        {
            MessageBox.Show("Account created! You can now log in.");
            Close();
            return;
        }

        ShowError(DatabaseManager.Instance.LastError);
    }

    private void ShowError(string? message)
    {
        lblError.Text = string.IsNullOrWhiteSpace(message) ? "Unable to create account." : message;
        lblError.Visible = true;
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        using var path = CreateRoundedRectanglePath(cardPanel.ClientRectangle, 20);
        cardPanel.Region = new Region(path);
    }

    private void BtnCreate_Paint(object? sender, PaintEventArgs e)
    {
        using var path = CreateRoundedRectanglePath(btnCreate.ClientRectangle, 12);
        btnCreate.Region = new Region(path);
    }

    private void CenterCardPanel()
    {
        cardPanel.Left = (ClientSize.Width - cardPanel.Width) / 2;
        cardPanel.Top = (ClientSize.Height - cardPanel.Height) / 2;
    }

    private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var diameter = radius * 2;

        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return path;
        }

        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
