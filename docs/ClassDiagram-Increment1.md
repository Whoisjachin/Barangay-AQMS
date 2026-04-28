# Updated Class Diagram (Increment 1)

```mermaid
classDiagram
    class User {
        <<abstract>>
        -int _userID
        -string _username
        -string _passwordHash
        +int UserID
        +string Username
        +string PasswordHash
        +UserRole Role
        +bool IsActive
        +OpenDashboard()*
        +VerifyPassword(string) bool
        +HashPassword(string) string
    }

    class Admin {
        +OpenDashboard()
        +GetAllBarangays() List~Barangay~
    }

    class Staff {
        -int _barangayID
        +int BarangayID
        +string AssignedBarangayName
        +OpenDashboard()
        +RegisterResident(Resident) bool
        +ScheduleAppointment(Appointment) bool
    }

    class Barangay {
        +int BarangayID
        +string Name
        +string Municipality
        +string Province
    }

    class Resident {
        +int ResidentID
        +int BarangayID
        +string Name
        +string Address
        +string Contact
        +IsValid() bool
    }

    class Appointment {
        +int AppointmentID
        +int ResidentID
        +int BarangayID
        +DateTime Date
        +TimeSpan Time
        +AppointmentStatus Status
        +string Notes
        +IsConflict(List~Appointment~) bool
        +Cancel()
        +Complete()
    }

    class Transaction {
        +int TransactionID
        +int ResidentID
        +int ServiceID
        +int BarangayID
        +DateTime Date
        +TransactionStatus Status
        +int? ProcessedBy
    }

    class Service {
        +int ServiceID
        +string ServiceName
    }

    class QueueManager {
        -int _currentNumber
        +int BarangayID
        +GetInstance(int) QueueManager
        +GenerateNext() int
        +ResetDaily()
        +CurrentNumber int
    }

    class DatabaseManager {
        -string _connectionString
        +Instance DatabaseManager
        +GetConnection() MySqlConnection
        +FetchBarangays() List~Barangay~
        +AuthenticateUser(string,string) User
        +InsertResident(Resident) bool
        +FetchResidents(int?) List~Resident~
        +InsertAppointment(Appointment) bool
    }

    User <|-- Admin
    User <|-- Staff
    Staff --> Barangay : assigned to
    Resident --> Barangay : belongs to
    Appointment --> Resident : for
    Appointment --> Barangay : scoped to
    Transaction --> Resident
    Transaction --> Service
    Transaction --> Barangay
    Admin ..> DatabaseManager
    Staff ..> DatabaseManager
    QueueManager ..> Barangay
```
