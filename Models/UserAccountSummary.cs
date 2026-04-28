namespace BrgyAQMS.Models;

public class UserAccountSummary
{
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Barangay { get; set; } = "-";
    public string Status { get; set; } = "Inactive";
}
