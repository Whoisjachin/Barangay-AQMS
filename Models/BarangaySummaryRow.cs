namespace BrgyAQMS.Models;

public class BarangaySummaryRow
{
    public int BarangayID { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int ResidentCount { get; set; }
    public int ApptsToday { get; set; }
    public int TxnsToday { get; set; }
}
