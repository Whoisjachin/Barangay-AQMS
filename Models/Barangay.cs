namespace BrgyAQMS.Models;

public class Barangay
{
    public int BarangayID { get; private set; }
    public string Name { get; private set; }
    public string Municipality { get; private set; } = "Minglanilla";
    public string Province { get; private set; } = "Cebu";

    public Barangay(int id, string name)
    {
        BarangayID = id;
        Name = name;
    }

    public override string ToString() => $"{Name}, {Municipality}, {Province}";
}
