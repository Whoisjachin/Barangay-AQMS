namespace BrgyAQMS.Data;

public static class CurrentSession
{
    public static int AppointmentID { get; set; }
    public static int QueueID { get; set; }
    public static int ResidentID { get; set; }
    public static int ServiceID { get; set; }
    public static string ResidentName { get; set; } = string.Empty;
    public static string ServiceName { get; set; } = string.Empty;
    // Default barangay id used when an account (e.g., Admin) has NULL barangay_id
    public static int BarangayID { get; set; } = 1;

    public static void Clear()
    {
        AppointmentID = 0;
        QueueID = 0;
        ResidentID = 0;
        ServiceID = 0;
        ResidentName = string.Empty;
        ServiceName = string.Empty;
    }
}
