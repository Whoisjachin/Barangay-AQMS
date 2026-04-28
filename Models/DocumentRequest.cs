using System;

namespace BrgyAQMS.Models
{
    public enum DocumentType
    {
        Clearance,
        Residency,
        Indigency,
        BusinessPermit,
        JobSeeker
    }

    public enum DocumentStatus
    {
        Pending,
        Approved,
        Issued
    }

    public class DocumentRequest
    {
        public int RequestId { get; set; }
        public string ResidentName { get; set; } = string.Empty;
        public DocumentType DocumentType { get; set; }
        public string Purpose { get; set; } = string.Empty;
        public DateTime DateRequested { get; set; } = DateTime.Now;
        public DocumentStatus Status { get; set; } = DocumentStatus.Pending;

        public override string ToString() => $"{RequestId} - {ResidentName} - {DocumentType}";
    }
}
