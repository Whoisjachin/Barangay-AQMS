namespace BrgyAQMS.Models;

public class TransactionReportRow
{
    public int TransactionID { get; set; }
    public int ResidentID { get; set; }
    public string ResidentName { get; set; } = string.Empty;
    public int ServiceID { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public int BarangayID { get; set; }
    public string BarangayName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int? ProcessedBy { get; set; }
    public string ProcessedByName { get; set; } = string.Empty;
}
