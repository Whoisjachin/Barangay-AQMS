namespace BrgyAQMS.Models;

public class Resident
{
    public int ResidentID { get; set; }
    public int BarangayID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;

    public Resident() { }

    public Resident(int barangayID, string name, string address, string contact)
    {
        BarangayID = barangayID;
        Name = name;
        Address = address;
        Contact = contact;
    }

    public bool IsValid() => !string.IsNullOrWhiteSpace(Name) && BarangayID > 0;

    public override string ToString() => $"{Name} ({Contact})";
}
