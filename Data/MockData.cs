using BrgyAQMS.Enums;
using BrgyAQMS.Models;

namespace BrgyAQMS.Data;

public static class MockData
{
    private static int _nextUserID = 3;
    private static int _nextResidentID = 4;
    private static int _nextAppointmentID = 3;
    private static int _nextTransactionID = 3;

    public static List<Barangay> Barangays { get; } = new()
    {
        new Barangay(1,  "Cadulawan"),
        new Barangay(2,  "Calajo-an"),
        new Barangay(3,  "Camp 7"),
        new Barangay(4,  "Camp 8"),
        new Barangay(5,  "Cuanos"),
        new Barangay(6,  "Guindarahan"),
        new Barangay(7,  "Linao-Lipata"),
        new Barangay(8,  "Manduang"),
        new Barangay(9,  "Pakigne"),
        new Barangay(10, "Poblacion Ward I"),
        new Barangay(11, "Poblacion Ward II"),
        new Barangay(12, "Poblacion Ward III"),
        new Barangay(13, "Poblacion Ward IV"),
        new Barangay(14, "Tubod"),
        new Barangay(15, "Tulay"),
        new Barangay(16, "Tunghaan"),
        new Barangay(17, "Tungkil"),
        new Barangay(18, "Tungkop"),
        new Barangay(19, "Vito")
    };

    public static List<Service> Services { get; } = new()
    {
        new Service { ServiceID = 1, ServiceName = "Barangay Clearance", Fee = 50.00m },
        new Service { ServiceID = 2, ServiceName = "Certificate of Residency", Fee = 0.00m },
        new Service { ServiceID = 3, ServiceName = "Certificate of Indigency", Fee = 0.00m },
        new Service { ServiceID = 4, ServiceName = "Business Permit", Fee = 500.00m },
        new Service { ServiceID = 5, ServiceName = "Barangay ID", Fee = 50.00m },
        new Service { ServiceID = 6, ServiceName = "Blotter Report", Fee = 100.00m },
        new Service { ServiceID = 7, ServiceName = "Community Tax Certificate", Fee = 75.00m }
    };

    public static List<User> Users { get; } = new()
    {
        new Admin(1, "admin", User.HashPassword("Admin@1234")),
        new Staff(2, "staff1", User.HashPassword("Staff@1234"), 1, "Cadulawan")
    };

    public static List<Resident> Residents { get; } = new()
    {
        new Resident(1, "Maria Santos", "Purok 1, Cadulawan", "09171234567") { ResidentID = 1 },
        new Resident(1, "Jose Reyes", "Purok 2, Cadulawan", "09281234567") { ResidentID = 2 },
        new Resident(2, "Ana Dela Cruz", "Purok 1, Calajo-an", "09391234567") { ResidentID = 3 }
    };

    public static List<Appointment> Appointments { get; } = new()
    {
        new Appointment
        {
            AppointmentID = 1,
            ResidentID = 1,
            BarangayID = 1,
            Date = DateTime.Today,
            Time = new TimeSpan(9, 0, 0),
            Status = AppointmentStatus.Pending,
            Notes = "Barangay Clearance request"
        },
        new Appointment
        {
            AppointmentID = 2,
            ResidentID = 2,
            BarangayID = 1,
            Date = DateTime.Today,
            Time = new TimeSpan(10, 0, 0),
            Status = AppointmentStatus.Pending,
            Notes = "Certificate of Residency"
        }
    };

    public static List<Transaction> Transactions { get; } = new()
    {
        new Transaction
        {
            TransactionID = 1,
            ResidentID = 1,
            ServiceID = 1,
            BarangayID = 1,
            Date = DateTime.Today,
            Status = TransactionStatus.Paid,
            Amount = 50.00m,
            ProcessedBy = 2
        },
        new Transaction
        {
            TransactionID = 2,
            ResidentID = 3,
            ServiceID = 2,
            BarangayID = 2,
            Date = DateTime.Today,
            Status = TransactionStatus.Pending,
            Amount = 0.00m,
            ProcessedBy = null
        }
    };

    public static int NextUserID() => _nextUserID++;
    public static int NextResidentID() => _nextResidentID++;
    public static int NextAppointmentID() => _nextAppointmentID++;
    public static int NextTransactionID() => _nextTransactionID++;

    public static string GetBarangayName(int id) =>
        Barangays.FirstOrDefault(b => b.BarangayID == id)?.Name ?? "-";

    public static string GetServiceName(int id) =>
        Services.FirstOrDefault(s => s.ServiceID == id)?.ServiceName ?? "-";

    public static string GetResidentName(int id) =>
        Residents.FirstOrDefault(r => r.ResidentID == id)?.Name ?? "-";

    public static User? AuthenticateUser(string username, string hash) =>
        Users.FirstOrDefault(u =>
            u.Username == username &&
            u.PasswordHash == hash &&
            u.IsActive);
}
