using BrgyAQMS.Data;
using BrgyAQMS.Enums;
using BrgyAQMS.Forms;

namespace BrgyAQMS.Models;

public class Staff : User
{
    private int _barangayID;

    public int BarangayID
    {
        get => _barangayID;
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Invalid BarangayID.");
            }

            _barangayID = value;
        }
    }

    public string AssignedBarangayName { get; set; }

    public Staff(int userID, string username, string passwordHash, int barangayID, string barangayName)
        : base(userID, username, passwordHash, UserRole.Staff)
    {
        BarangayID = barangayID;
        AssignedBarangayName = barangayName;
    }

    public override void OpenDashboard()
    {
        BrgyAQMS.Data.CurrentSession.BarangayID = BarangayID;
        var dashboard = new MainDashboard(this);
        dashboard.Show();
    }

    public bool RegisterResident(Resident resident)
    {
        resident.ResidentID = MockData.NextResidentID();
        MockData.Residents.Add(resident);
        return true;
    }

    public bool ScheduleAppointment(Appointment appointment)
    {
        if (appointment.IsConflict(MockData.Appointments))
        {
            return false;
        }

        appointment.AppointmentID = MockData.NextAppointmentID();
        MockData.Appointments.Add(appointment);
        return true;
    }

    public void ProcessServiceRequest(Transaction transaction)
    {
        transaction.TransactionID = MockData.NextTransactionID();
        transaction.ProcessedBy = UserID;
        MockData.Transactions.Add(transaction);
    }
}
