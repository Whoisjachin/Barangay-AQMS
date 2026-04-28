using BrgyAQMS.Enums;

namespace BrgyAQMS.Models;

public class Transaction
{
    public int TransactionID { get; set; }
    public int ResidentID { get; set; }
    public int ServiceID { get; set; }
    public int BarangayID { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
    public PaymentMode PaymentMode { get; set; } = PaymentMode.Cash;
    public string ReferenceNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; } = 0m;
    public int? ProcessedBy { get; set; }
    // Optional link to queue_log entry when transaction is created for a queued session
    public int? QueueLogID { get; set; }

    public string GenerateReferenceNumber(int barangayID)
    {
        return $"BRGY-{barangayID:D3}-{Date:yyyyMMdd}-{TransactionID:D4}";
    }
}
