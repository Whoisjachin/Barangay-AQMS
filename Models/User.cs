using System.Security.Cryptography;
using System.Text;
using BrgyAQMS.Data;
using BrgyAQMS.Enums;
using BrgyAQMS.Forms;

namespace BrgyAQMS.Models;

public abstract class User
{
    private int _userID;
    private string _username = string.Empty;
    private string _passwordHash = string.Empty;

    public int UserID
    {
        get => _userID;
        protected set => _userID = value;
    }

    public string Username
    {
        get => _username;
        protected set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Username cannot be empty.");
            }

            _username = value;
        }
    }

    public string PasswordHash
    {
        get => _passwordHash;
        protected set => _passwordHash = value;
    }

    public UserRole Role { get; protected set; }
    public bool IsActive { get; set; } = true;

    protected User(int userID, string username, string passwordHash, UserRole role)
    {
        UserID = userID;
        Username = username;
        PasswordHash = passwordHash;
        Role = role;
    }

    public abstract void OpenDashboard();

    public bool VerifyPassword(string inputPassword) => PasswordHash == HashPassword(inputPassword);

    public static string HashPassword(string plainText)
    {
        using var md5 = MD5.Create();
        var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(plainText));
        return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
    }

    public override string ToString() => $"[{Role}] {Username}";
}

public partial class ResidentUser : User
{
    public int ResidentID { get; private set; }
    public int BarangayID { get; private set; }
    public string BarangayName { get; private set; }

    public ResidentUser(int userID, string username, string passwordHash, int residentID, int barangayID, string barangayName)
        : base(userID, username, passwordHash, UserRole.Resident)
    {
        ResidentID = residentID;
        BarangayID = barangayID;
        BarangayName = barangayName;
    }

    public override void OpenDashboard()
    {
        CurrentSession.BarangayID = BarangayID;
        CurrentSession.ResidentID = ResidentID;
        var portal = new ResidentPortalForm(this);
        portal.Show();
    }
}
