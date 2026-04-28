using BrgyAQMS.Data;
using BrgyAQMS.Enums;
using BrgyAQMS.Forms;

namespace BrgyAQMS.Models;

public class Admin : User
{
    public Admin(int userID, string username, string passwordHash)
        : base(userID, username, passwordHash, UserRole.Admin)
    {
    }

    public override void OpenDashboard()
    {
        var panel = new AdminPanel(this);
        panel.Show();
    }

    public List<Barangay> GetAllBarangays() => MockData.Barangays;

    public void ManageUsers()
    {
    }
}
