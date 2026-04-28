using BrgyAQMS.Enums;

namespace BrgyAQMS.Models;

public class Appointment
{
    public int AppointmentID { get; set; }
    public int ResidentID { get; set; }
    public int ServiceID { get; set; }
    public int BarangayID { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public string Notes { get; set; } = string.Empty;
    public string BookingType { get; set; } = "WalkIn"; // "WalkIn" or "Online"

    public bool IsConflict(List<Appointment> existing)
    {
        return existing.Any(a =>
            a.BarangayID == BarangayID &&
            a.AppointmentID != AppointmentID &&
            a.Date.Date == Date.Date &&
            a.Time == Time &&
            a.Status == AppointmentStatus.Pending);
    }

    public void Cancel() => Status = AppointmentStatus.Cancelled;
    public void Complete() => Status = AppointmentStatus.Completed;
}
