using System.Configuration;
using BrgyAQMS.Enums;
using BrgyAQMS.Models;
using System.Linq;
using MySql.Data.MySqlClient;
using BrgyAQMS.Helpers;
using System.Reflection;

namespace BrgyAQMS.Data;

public record DashboardSummary(
    int TotalResidents,
    int NewResidentsThisWeek,
    int PendingAppointments,
    int TransactionsReleasedToday,
    int TransactionsPendingToday,
    int TransactionsRejectedToday,
    int TotalServedToday,
    int ActiveQueuesCount,
    int ActiveStaffCount,
    int InactiveStaffCount,
    int TotalBarangays,
    string BarangayMostAppointmentsToday,
    int TotalTransactionsAllTime,
    string MostUsedServiceName);

public sealed class DatabaseManager
{
    private static readonly Lazy<DatabaseManager> _instance = new(() => new DatabaseManager());
    private readonly string _connectionString;
    public string LastError { get; private set; } = string.Empty;

    public static DatabaseManager Instance => _instance.Value;
    public event Action? DataChanged;

    private DatabaseManager()
    {
        _connectionString = ConfigurationManager.ConnectionStrings["BrgyAQMS"]?.ConnectionString ?? string.Empty;
        // Ensure default services exist in the database on startup (adds missing ones only)
        try
        {
            EnsureDefaultServices();
            // Ensure queue_log has appointment_id column for linking queues to appointments
            EnsureQueueLogAppointmentColumn();
        }
        catch
        {
            // Swallow errors here; other parts of the app will surface LastError when needed
        }

        // Schema guard: verify `appointment_id` exists on queue_log using DESCRIBE so we can
        // surface a clear message when running against an older DB that needs migration.
        try
        {
            using var conn = GetConnection();
            if (conn != null)
            {
                try
                {
                    using var cmd = new MySqlCommand("DESCRIBE `queue_log`", conn);
                    using var reader = cmd.ExecuteReader();
                    var found = false;
                    while (reader.Read())
                    {
                        var fld = Convert.ToString(reader[0]) ?? string.Empty; // Field column
                        if (string.Equals(fld, "appointment_id", StringComparison.OrdinalIgnoreCase))
                        {
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        LastError = "Schema Guard: missing column `queue_log.appointment_id`. Run MYSQL/2026-04-24-ensure-queue_log-appointment_id.sql to add it.";
                    }
                }
                catch (Exception ex)
                {
                    // Could not DESCRIBE; surface a diagnostic but don't throw in constructor
                    LastError = "Schema Guard: could not verify `queue_log` columns: " + ex.Message;
                }
            }
        }
        catch (Exception ex)
        {
            LastError = "Schema Guard check failed: " + ex.Message;
        }
    }

    /// <summary>
    /// Ensures the `appointment_id` column exists on `queue_log` and a foreign key constraint
    /// referencing `appointments(appointment_id)` is present. Adds column and FK when missing.
    /// </summary>
    public bool EnsureQueueLogAppointmentColumn()
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            const string checkSql = @"
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'queue_log' AND COLUMN_NAME = 'appointment_id';";

            using var checkCmd = new MySqlCommand(checkSql, conn);
            var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
            if (!exists)
            {
                const string alterSql = "ALTER TABLE queue_log ADD COLUMN appointment_id INT NULL;";
                using var alterCmd = new MySqlCommand(alterSql, conn);
                alterCmd.ExecuteNonQuery();
            }

            // Add foreign key constraint if missing
            const string fkCheck = @"
SELECT COUNT(*) FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'queue_log' AND COLUMN_NAME = 'appointment_id' AND REFERENCED_TABLE_NAME = 'appointments';";

            using var fkCheckCmd = new MySqlCommand(fkCheck, conn);
            var fkExists = Convert.ToInt32(fkCheckCmd.ExecuteScalar()) > 0;
            if (!fkExists)
            {
                const string addFk = @"ALTER TABLE `queue_log` ADD CONSTRAINT `fk_queue_log_appointment` FOREIGN KEY (`appointment_id`) REFERENCES `appointments`(`appointment_id`) ON DELETE SET NULL ON UPDATE CASCADE;";
                using var addFkCmd = new MySqlCommand(addFk, conn);
                try { addFkCmd.ExecuteNonQuery(); } catch { /* ignore if FK creation fails on some schemas */ }
            }

            LastError = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Inserts a service record into the services table.
    /// </summary>
    public bool InsertService(Service s)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            const string sql = "INSERT INTO services (service_name, fee) VALUES (@name, @fee);";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", s.ServiceName);
            cmd.Parameters.AddWithValue("@fee", s.Fee);
            var rows = cmd.ExecuteNonQuery();
            if (rows <= 0)
            {
                LastError = "No rows were inserted.";
                return false;
            }

            s.ServiceID = Convert.ToInt32(cmd.LastInsertedId);
            NotifyDataChanged();
            LastError = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Ensure a set of default services exist in the services table. Will insert any missing ones.
    /// </summary>
    public bool EnsureDefaultServices()
    {
        try
        {
            // Use the centralized ServiceCatalog to determine default service names
            var defaults = ServiceCatalog.ServicesByCategory.SelectMany(kv => kv.Value).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            var existing = FetchServices().Select(s => s.ServiceName).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var name in defaults)
            {
                if (!existing.Contains(name))
                {
                    var svc = new Service { ServiceName = name, Fee = 0m };
                    InsertService(svc);
                }
            }

            LastError = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Ensures the transactions table has expected columns (amount, service_id, processed_by).
    /// Adds missing columns when necessary.
    /// </summary>
    public bool EnsureTransactionsColumns()
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            // helper to check column existence
            bool ColumnExists(string columnName)
            {
                const string checkSql = @"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'transactions' AND COLUMN_NAME = @col;";
                using var checkCmd = new MySqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@col", columnName);
                return Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
            }

            // Add amount if missing
            if (!ColumnExists("amount"))
            {
                const string addAmount = "ALTER TABLE transactions ADD COLUMN amount DECIMAL(10,2) DEFAULT 0;";
                using var cmd = new MySqlCommand(addAmount, conn);
                cmd.ExecuteNonQuery();
            }

            // Add service_id if missing
            if (!ColumnExists("service_id"))
            {
                const string addService = "ALTER TABLE transactions ADD COLUMN service_id INT NULL;";
                using var cmd = new MySqlCommand(addService, conn);
                cmd.ExecuteNonQuery();
            }

            // Add processed_by if missing
            if (!ColumnExists("processed_by"))
            {
                const string addProcessed = "ALTER TABLE transactions ADD COLUMN processed_by INT NULL;";
                using var cmd = new MySqlCommand(addProcessed, conn);
                cmd.ExecuteNonQuery();
            }

            LastError = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    public bool TryConnect()
    {
        try
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();
            conn.Close();
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Ensures the appointments table has a service_id column. Adds the column if missing.
    /// Returns true when the column exists or was created successfully.
    /// </summary>
    public bool EnsureAppointmentsServiceIdColumn()
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            const string checkSql = @"
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'appointments' AND COLUMN_NAME = 'service_id';";

            using var checkCmd = new MySqlCommand(checkSql, conn);
            var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
            if (exists)
                return true;

            // Add column
            const string alterSql = "ALTER TABLE appointments ADD COLUMN service_id INT NULL;";
            using var alterCmd = new MySqlCommand(alterSql, conn);
            alterCmd.ExecuteNonQuery();

            // leave existing rows with NULL service_id; callers map NULL to 0 where needed
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Ensures the services table has a max_per_slot column. Adds the column if missing.
    /// Returns true when the column exists or was created successfully.
    /// </summary>
    public bool EnsureMaxPerSlotColumn()
    {
        try
        {
            using var conn = GetConnection();
            if (conn == null) return false;

            // Check if column already exists first
            const string checkSql = @"
                SELECT COUNT(*) FROM information_schema.COLUMNS
                WHERE TABLE_SCHEMA = DATABASE()
                  AND TABLE_NAME = 'services'
                  AND COLUMN_NAME = 'max_per_slot'";

            using var checkCmd = new MySqlCommand(checkSql, conn);
            var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;

            if (!exists)
            {
                const string alterSql = 
                    "ALTER TABLE services ADD COLUMN max_per_slot INT NOT NULL DEFAULT 5";
                using var alterCmd = new MySqlCommand(alterSql, conn);
                alterCmd.ExecuteNonQuery();
            }

            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    public MySqlConnection GetConnection()
    {
        try
        {
            var conn = new MySqlConnection(_connectionString);
            conn.Open();
            LastError = string.Empty;
            return conn;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return null!;
        }
    }

    private static TransactionStatus ParseTransactionStatus(object? dbValue)
    {
        var raw = Convert.ToString(dbValue) ?? string.Empty;
        if (string.IsNullOrWhiteSpace(raw))
        {
            return TransactionStatus.Pending;
        }

        if (raw.Equals("Released", StringComparison.OrdinalIgnoreCase) || raw.Equals("Paid", StringComparison.OrdinalIgnoreCase))
        {
            return TransactionStatus.Paid;
        }

        return Enum.TryParse<TransactionStatus>(raw, true, out var parsed)
            ? parsed
            : TransactionStatus.Pending;
    }

    private void NotifyDataChanged()
    {
        DataChanged?.Invoke();
    }

    private static bool ColumnExists(MySqlConnection conn, string tableName, string columnName)
    {
        const string sql = @"
SELECT COUNT(*)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME = @tableName
  AND COLUMN_NAME = @columnName;";

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@tableName", tableName);
        cmd.Parameters.AddWithValue("@columnName", columnName);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public User? AuthenticateUser(string username, string passwordHash)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return null;
            }

            var hasResidentIdColumn = ColumnExists(conn, "users", "resident_id");
            var residentIdSelect = hasResidentIdColumn ? "u.resident_id" : "NULL AS resident_id";
            var sql = $@"
SELECT u.user_id, u.username, u.password_hash, u.role, u.barangay_id, {residentIdSelect}, u.is_active, b.name AS barangay_name
FROM users u
LEFT JOIN barangays b ON u.barangay_id = b.barangay_id
WHERE u.username = @username AND u.password_hash = @passwordHash AND u.is_active = 1
LIMIT 1;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username);
            // Ensure password hash is lowercase hex (MD5 produces lowercase in SQL)
            var normalizedHash = (passwordHash ?? string.Empty).Trim().ToLowerInvariant();
            cmd.Parameters.AddWithValue("@passwordHash", normalizedHash);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                // Close the initial reader before running a follow-up query on the same connection
                try { reader.Close(); } catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[DatabaseManager] {ex.Message}"); }

                // Provide diagnostic info: does the username exist? If so, return the stored hash for comparison.
                try
                {
                    using var lookupCmd = new MySqlCommand("SELECT password_hash, is_active FROM users WHERE username = @username LIMIT 1;", conn);
                    lookupCmd.Parameters.AddWithValue("@username", username);
                    using var lookupReader = lookupCmd.ExecuteReader();
                    if (lookupReader.Read())
                    {
                        var dbHash = lookupReader["password_hash"] == DBNull.Value ? string.Empty : Convert.ToString(lookupReader["password_hash"]) ?? string.Empty;
                        var dbActive = lookupReader["is_active"] == DBNull.Value ? 0 : Convert.ToInt32(lookupReader["is_active"]);
                        LastError = $"User exists. DB hash={dbHash}. is_active={dbActive}. Provided hash={normalizedHash}";
                    }
                    else
                    {
                        LastError = "No matching user found or password incorrect.";
                    }
                }
                catch (Exception ex)
                {
                    LastError = "No matching user found. Lookup failed: " + ex.Message;
                }

                return null;
            }

            var userId = Convert.ToInt32(reader["user_id"]);
            var userName = Convert.ToString(reader["username"]) ?? string.Empty;
            var passHash = Convert.ToString(reader["password_hash"]) ?? string.Empty;
            var role = Convert.ToString(reader["role"]) ?? string.Empty;
            var isActive = Convert.ToBoolean(reader["is_active"]);

            // Admin accounts may have NULL barangay_id; ensure app-wide default to avoid crashes
            if (role.Equals(UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                // If admin, set CurrentSession.BarangayID to default 1 so downstream code has a valid id
                try { BrgyAQMS.Data.CurrentSession.BarangayID = 1; } catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[DatabaseManager] {ex.Message}"); }

                var admin = new Admin(userId, userName, passHash)
                {
                    IsActive = isActive
                };
                return admin;
            }

            // Use reader.IsDBNull for robustness
            int barangayId;
            try
            {
                var ord = reader.GetOrdinal("barangay_id");
                barangayId = reader.IsDBNull(ord) ? 0 : Convert.ToInt32(reader[ord]);
            }
            catch
            {
                barangayId = 0;
            }

            string barangayName;
            try
            {
                var ordName = reader.GetOrdinal("barangay_name");
                barangayName = reader.IsDBNull(ordName) ? string.Empty : Convert.ToString(reader[ordName]) ?? string.Empty;
            }
            catch
            {
                barangayName = string.Empty;
            }

            if (barangayId <= 0)
            {
                // Missing or invalid barangay id for staff — fail authentication
                LastError = "User has no assigned barangay.";
                return null;
            }

            // Store barangay in current session for global access
            try { BrgyAQMS.Data.CurrentSession.BarangayID = barangayId; } catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[DatabaseManager] {ex.Message}"); }

            var staff = new Staff(userId, userName, passHash, barangayId, barangayName)
            {
                IsActive = isActive
            };

            if (role.Equals(UserRole.Staff.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return staff;
            }

            if (role.Equals(UserRole.Resident.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                // resident_id and barangay_id are required for Resident accounts
                int residentId = 0, residentBarangayId = 0;
                string residentBarangayName = string.Empty;
                try
                {
                    var ordR = reader.GetOrdinal("resident_id");
                    residentId = reader.IsDBNull(ordR) ? 0 : Convert.ToInt32(reader[ordR]);
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[DatabaseManager] {ex.Message}"); }
                try
                {
                    var ordB = reader.GetOrdinal("barangay_id");
                    residentBarangayId = reader.IsDBNull(ordB) ? 0 : Convert.ToInt32(reader[ordB]);
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[DatabaseManager] {ex.Message}"); }
                try
                {
                    var ordBN = reader.GetOrdinal("barangay_name");
                    residentBarangayName = reader.IsDBNull(ordBN) ? string.Empty : Convert.ToString(reader[ordBN]) ?? string.Empty;
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[DatabaseManager] {ex.Message}"); }

                if (residentId <= 0)
                {
                    LastError = "Resident account is not linked to a resident record. Please contact the barangay.";
                    return null;
                }

                return new ResidentUser(userId, userName, passHash, residentId, residentBarangayId, residentBarangayName)
                {
                    IsActive = isActive
                };
            }

            return null;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return null;
        }
    }

    /// <summary>
    /// Authenticate using a plain-text password; hashes to lowercase MD5 then delegates to AuthenticateUser.
    /// </summary>
    public User? AuthenticateUserPlain(string username, string plainPassword)
    {
        var hash = Models.User.HashPassword(plainPassword);
        return AuthenticateUser(username, hash);
    }

    /// <summary>
    /// Authenticate a resident account from resident_users using plain-text password.
    /// </summary>
    public ResidentUser? AuthenticateResidentUser(string username, string password)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return null;
            }

            var hash = User.HashPassword(password);

            const string sql = @"
SELECT ru.user_id, ru.username, ru.password_hash, ru.resident_id, ru.barangay_id,
       b.name as barangay_name
FROM resident_users ru
LEFT JOIN barangays b ON b.barangay_id = ru.barangay_id
WHERE ru.username = @username AND ru.password_hash = @hash AND ru.is_active = 1
LIMIT 1";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@hash", hash);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                int userId = Convert.ToInt32(reader["user_id"]);
                int residentId = Convert.ToInt32(reader["resident_id"]);
                int barangayId = reader["barangay_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["barangay_id"]);
                string barangayName = reader["barangay_name"] == DBNull.Value
                    ? string.Empty
                    : Convert.ToString(reader["barangay_name"]) ?? string.Empty;

                LastError = string.Empty;
                return new ResidentUser(userId, username, hash, residentId, barangayId, barangayName);
            }

            LastError = "Invalid resident username or password.";
            return null;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return null;
        }
    }

    /// <summary>
    /// Update a user's password hash. Accepts a lowercase MD5 hash string.
    /// Updates the real database when available, otherwise updates in-memory MockData.
    /// </summary>
    public bool UpdateUserPassword(int userId, string hashedPassword)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                // Running without DB (mock mode) - update MockData entry
                var user = MockData.Users.FirstOrDefault(u => u.UserID == userId);
                if (user == null)
                {
                    LastError = "User not found (mock data).";
                    return false;
                }

                var prop = typeof(User).GetProperty("PasswordHash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (prop == null)
                {
                    LastError = "Unable to access password property via reflection.";
                    return false;
                }

                prop.SetValue(user, hashedPassword);
                NotifyDataChanged();
                LastError = string.Empty;
                return true;
            }

            const string sql = "UPDATE users SET password_hash = @hash WHERE user_id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@hash", (hashedPassword ?? string.Empty).Trim().ToLowerInvariant());
            cmd.Parameters.AddWithValue("@id", userId);
            var rows = cmd.ExecuteNonQuery();
            if (rows <= 0)
            {
                LastError = "No rows were updated.";
                return false;
            }

            NotifyDataChanged();
            LastError = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Registers a new Resident user account linked to an existing resident record.
    /// Inserts into users table with role='Resident' and the given resident_id.
    /// Returns the new user_id on success, -1 on failure.
    /// </summary>
    public int RegisterResidentAccount(string username, string plainPassword, int residentId, int barangayId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) { LastError = "Could not connect."; return -1; }

            if (!ColumnExists(conn, "users", "resident_id"))
            {
                LastError = "Database is missing users.resident_id. Run MYSQL/2026-resident-portal.sql first.";
                return -1;
            }

            // Check username not already taken
            const string checkSql = "SELECT COUNT(*) FROM users WHERE username = @u;";
            using var checkCmd = new MySqlCommand(checkSql, conn);
            checkCmd.Parameters.AddWithValue("@u", username);
            if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
            {
                LastError = "Username already taken. Please choose another.";
                return -1;
            }

            var hash = Models.User.HashPassword(plainPassword);
            const string sql = @"
INSERT INTO users (username, password_hash, role, barangay_id, resident_id, is_active)
VALUES (@username, @hash, 'Resident', @barangayId, @residentId, 1);";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@hash", hash);
            cmd.Parameters.AddWithValue("@barangayId", barangayId);
            cmd.Parameters.AddWithValue("@residentId", residentId);
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(cmd.LastInsertedId);
        }
        catch (Exception ex) { LastError = ex.Message; return -1; }
    }

    /// <summary>
    /// Returns all appointments for a specific resident, newest first.
    /// </summary>
    public List<Appointment> FetchAppointmentsByResident(int residentId)
    {
        var list = new List<Appointment>();
        try
        {
            using var conn = GetConnection();
            if (conn is null) return list;
            const string sql = @"
SELECT a.appointment_id, a.resident_id, a.service_id, a.barangay_id,
       a.date, a.time, a.status, a.notes,
       COALESCE(a.booking_type, 'WalkIn') AS booking_type,
       s.service_name
FROM appointments a
LEFT JOIN services s ON a.service_id = s.service_id
WHERE a.resident_id = @residentId
ORDER BY a.date DESC, a.time DESC;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@residentId", residentId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Appointment
                {
                    AppointmentID = Convert.ToInt32(reader["appointment_id"]),
                    ResidentID = Convert.ToInt32(reader["resident_id"]),
                    ServiceID = reader["service_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["service_id"]),
                    BarangayID = Convert.ToInt32(reader["barangay_id"]),
                    Date = Convert.ToDateTime(reader["date"]),
                    Time = (TimeSpan)reader["time"],
                    Status = Enum.TryParse<AppointmentStatus>(Convert.ToString(reader["status"]), out var st) ? st : AppointmentStatus.Pending,
                    Notes = reader["notes"] == DBNull.Value ? string.Empty : Convert.ToString(reader["notes"]) ?? string.Empty,
                    BookingType = Convert.ToString(reader["booking_type"]) ?? "WalkIn"
                });
            }
        }
        catch (Exception ex) { LastError = ex.Message; }
        return list;
    }

    /// <summary>
    /// Returns the queue number assigned to a resident today, or 0 if not in queue.
    /// </summary>
    public int GetResidentQueueNumberToday(int residentId, int barangayId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return 0;
            const string sql = @"
SELECT ql.queue_number
FROM queue_log ql
INNER JOIN appointments a ON ql.appointment_id = a.appointment_id
WHERE a.resident_id = @residentId
  AND ql.barangay_id = @barangayId
  AND ql.date = CURDATE()
  AND (ql.status IS NULL OR ql.status NOT IN ('Served','Completed'))
ORDER BY ql.log_id DESC
LIMIT 1;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@residentId", residentId);
            cmd.Parameters.AddWithValue("@barangayId", barangayId);
            var result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }
        catch { return 0; }
    }

    /// <summary>
    /// Returns a tuple with queue number, status (null treated as 'Waiting'),
    /// and whether a transaction exists for this resident today.
    /// </summary>
    public (int QueueNumber, string Status, bool HasTransaction) GetResidentQueueStatusToday(int residentId, int barangayId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return (0, "NotInQueue", false);

            const string sql = @"
SELECT 
    ql.queue_number,
    COALESCE(ql.status, 'Waiting') AS status
FROM queue_log ql
INNER JOIN appointments a ON ql.appointment_id = a.appointment_id
WHERE a.resident_id = @residentId
  AND ql.barangay_id = @barangayId
  AND ql.date = CURDATE()
ORDER BY ql.log_id DESC
LIMIT 1;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@residentId", residentId);
            cmd.Parameters.AddWithValue("@barangayId", barangayId);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                try { reader.Close(); } catch { }
                return (0, "NotInQueue", false);
            }

            var queueNumber = reader["queue_number"] == DBNull.Value ? 0 : Convert.ToInt32(reader["queue_number"]);
            var status = reader["status"] == DBNull.Value ? "Waiting" : Convert.ToString(reader["status"]) ?? "Waiting";
            try { reader.Close(); } catch { }

            const string txSql = "SELECT COUNT(*) FROM transactions WHERE resident_id = @residentId AND DATE(date) = CURDATE();";
            using var txCmd = new MySqlCommand(txSql, conn);
            txCmd.Parameters.AddWithValue("@residentId", residentId);
            var txCount = Convert.ToInt32(txCmd.ExecuteScalar());
            var hasTx = txCount > 0;

            LastError = string.Empty;
            return (queueNumber, status, hasTx);
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return (0, "NotInQueue", false);
        }
    }

    /// <summary>
    /// Returns null when user not found, true/false when found indicating active state.
    /// </summary>
    public bool? GetUserActiveStatus(string username)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return null;
            const string sql = "SELECT is_active FROM users WHERE username = @username LIMIT 1;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username);
            var val = cmd.ExecuteScalar();
            if (val == null || val == DBNull.Value) return null;
            return Convert.ToBoolean(val);
        }
        catch
        {
            return null;
        }
    }

    public List<Barangay> FetchBarangays()
    {
        try
        {
            var result = new List<Barangay>();
            using var conn = GetConnection();
            if (conn is null)
            {
                return result;
            }

            const string sql = "SELECT barangay_id, name FROM barangays;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                result.Add(new Barangay(
                    Convert.ToInt32(reader["barangay_id"]),
                    Convert.ToString(reader["name"]) ?? string.Empty));
            }

            return result;
        }
        catch
        {
            return new List<Barangay>();
        }
    }

    public List<Service> FetchServices()
    {
        try
        {
            var result = new List<Service>();
            using var conn = GetConnection();
            if (conn is null)
            {
                // If DB connection is not available (e.g., running in dev without DB),
                // fall back to in-memory mock data so UI dropdowns still populate.
                return MockData.Services.Select(s => new Service
                {
                    ServiceID = s.ServiceID,
                    ServiceName = s.ServiceName,
                    Fee = s.Fee
                }).ToList();
            }

            const string sql = "SELECT service_id, service_name, COALESCE(fee, 0) AS fee FROM services;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                result.Add(new Service
                {
                    ServiceID = Convert.ToInt32(reader["service_id"]),
                    ServiceName = Convert.ToString(reader["service_name"]) ?? string.Empty,
                    Fee = Convert.ToDecimal(reader["fee"])
                });
            }

            return result;
        }
        catch
        {
            // On any error, return mock data so the UI can still show services
            return MockData.Services.Select(s => new Service
            {
                ServiceID = s.ServiceID,
                ServiceName = s.ServiceName,
                Fee = s.Fee
            }).ToList();
        }
    }

    public List<User> FetchUsers()
    {
        try
        {
            var result = new List<User>();
            using var conn = GetConnection();
            if (conn is null)
            {
                return result;
            }

            const string sql = @"
SELECT u.user_id, u.username, u.role, u.barangay_id, u.is_active, b.name AS barangay_name
FROM users u
LEFT JOIN barangays b ON u.barangay_id = b.barangay_id;";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var userId = Convert.ToInt32(reader["user_id"]);
                var username = Convert.ToString(reader["username"]) ?? string.Empty;
                var role = Convert.ToString(reader["role"]) ?? string.Empty;
                var isActive = Convert.ToBoolean(reader["is_active"]);

                if (role.Equals(UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    var admin = new Admin(userId, username, string.Empty)
                    {
                        IsActive = isActive
                    };
                    result.Add(admin);
                    continue;
                }

                var barangayId = reader["barangay_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["barangay_id"]);
                if (barangayId <= 0)
                {
                    continue;
                }

                if (!role.Equals(UserRole.Staff.ToString(), StringComparison.OrdinalIgnoreCase))
                    continue;

                var barangayName = reader["barangay_name"] == DBNull.Value ? string.Empty : Convert.ToString(reader["barangay_name"]) ?? string.Empty;

                // Only include records that are explicitly Staff or Admin (case-insensitive).
                // This prevents unknown/future roles (including Resident) from being wrapped as Staff.
                if (!role.Equals(UserRole.Staff.ToString(), StringComparison.OrdinalIgnoreCase)
                    && !role.Equals(UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Do not include Resident role accounts in the staff/user accounts list (defensive)
                if (role.Equals(UserRole.Resident.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var staff = new Staff(userId, username, string.Empty, barangayId, barangayName)
                {
                    IsActive = isActive
                };
                result.Add(staff);
            }

            return result;
        }
        catch
        {
            return new List<User>();
        }
    }

    public List<Resident> FetchResidents(int? barangayId)
    {
        try
        {
            var result = new List<Resident>();
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return result;
            }

            // If barangayId is provided but not a positive value, ignore it and fetch all
            var useBarangayFilter = barangayId.HasValue && barangayId.Value > 0;
            var sql = "SELECT resident_id, barangay_id, name, address, contact FROM residents";
            if (useBarangayFilter)
            {
                sql += " WHERE barangay_id = @barangayId";
            }

            using var cmd = new MySqlCommand(sql, conn);
            if (useBarangayFilter)
            {
                cmd.Parameters.AddWithValue("@barangayId", barangayId!.Value);
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new Resident
                {
                    ResidentID = Convert.ToInt32(reader["resident_id"]),
                    BarangayID = Convert.ToInt32(reader["barangay_id"]),
                    Name = Convert.ToString(reader["name"]) ?? string.Empty,
                    Address = Convert.ToString(reader["address"]) ?? string.Empty,
                    Contact = Convert.ToString(reader["contact"]) ?? string.Empty
                });
            }

            LastError = string.Empty;
            return result;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return new List<Resident>();
        }
    }

    public bool InsertResident(Resident r)
    {
        try
        {
            // Ensure barangay id is valid
            if (r.BarangayID <= 0)
            {
                LastError = "Invalid barangay_id.";
                return false;
            }

            // Title-case the resident name
            r.Name = ValidationHelper.ToTitleCaseName(r.Name);

            // Validate contact if provided
            if (!string.IsNullOrWhiteSpace(r.Contact) && !ValidationHelper.IsValidPhilippineMobile(r.Contact))
            {
                LastError = "Invalid contact number. Must be 11 digits and start with 09.";
                return false;
            }

            using var conn = GetConnection();
            if (conn is null)
            {
                return false;
            }

            const string sql = @"
INSERT INTO residents (barangay_id, name, address, contact)
VALUES (@barangayId, @name, @address, @contact);";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@barangayId", r.BarangayID);
            cmd.Parameters.AddWithValue("@name", r.Name);
            cmd.Parameters.AddWithValue("@address", r.Address);
            cmd.Parameters.AddWithValue("@contact", r.Contact);

            var rows = cmd.ExecuteNonQuery();
            if (rows <= 0)
            {
                return false;
            }

            r.ResidentID = Convert.ToInt32(cmd.LastInsertedId);
            NotifyDataChanged();
            // Audit log
            try { LogActivity(null, "Resident Added", $"Name: {r.Name}"); } catch { }
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool UpdateResident(Resident r)
    {
        try
        {
            if (r.BarangayID <= 0)
            {
                LastError = "Invalid barangay_id.";
                return false;
            }

            r.Name = ValidationHelper.ToTitleCaseName(r.Name);

            if (!string.IsNullOrWhiteSpace(r.Contact) && !ValidationHelper.IsValidPhilippineMobile(r.Contact))
            {
                LastError = "Invalid contact number. Must be 11 digits and start with 09.";
                return false;
            }

            using var conn = GetConnection();
            if (conn is null)
            {
                return false;
            }

            const string sql = @"
UPDATE residents
SET name = @name, address = @address, contact = @contact, barangay_id = @barangayId
WHERE resident_id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", r.Name);
            cmd.Parameters.AddWithValue("@address", r.Address);
            cmd.Parameters.AddWithValue("@contact", r.Contact);
            cmd.Parameters.AddWithValue("@barangayId", r.BarangayID);
            cmd.Parameters.AddWithValue("@id", r.ResidentID);

            var ok = cmd.ExecuteNonQuery() > 0;
            if (ok)
            {
                NotifyDataChanged();
                // Audit log
                try { LogActivity(null, "Resident Updated", $"ID: {r.ResidentID}"); } catch { }
            }

            return ok;
        }
        catch
        {
            return false;
        }
    }

    public bool DeleteResident(int residentId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "An error occurred while deleting the resident.";
                return false;
            }

            const string appointmentCountSql = "SELECT COUNT(*) FROM appointments WHERE resident_id=@id;";
            using var appointmentCmd = new MySqlCommand(appointmentCountSql, conn);
            appointmentCmd.Parameters.AddWithValue("@id", residentId);
            var appointmentCount = Convert.ToInt32(appointmentCmd.ExecuteScalar());

            const string transactionCountSql = "SELECT COUNT(*) FROM transactions WHERE resident_id=@id;";
            using var transactionCmd = new MySqlCommand(transactionCountSql, conn);
            transactionCmd.Parameters.AddWithValue("@id", residentId);
            var transactionCount = Convert.ToInt32(transactionCmd.ExecuteScalar());

            if (appointmentCount > 0 || transactionCount > 0)
            {
                LastError = "Cannot delete this resident. They have existing appointments or transactions on record.";
                return false;
            }

            const string deleteSql = "DELETE FROM residents WHERE resident_id=@id;";
            using var deleteCmd = new MySqlCommand(deleteSql, conn);
            deleteCmd.Parameters.AddWithValue("@id", residentId);

            if (deleteCmd.ExecuteNonQuery() <= 0)
            {
                LastError = "An error occurred while deleting the resident.";
                return false;
            }

            LastError = string.Empty;
            NotifyDataChanged();
            // Audit log
            try { LogActivity(null, "Resident Deleted", $"ID: {residentId}"); } catch { }
            return true;
        }
        catch
        {
            LastError = "An error occurred while deleting the resident.";
            return false;
        }
    }

    public List<Appointment> FetchAppointments(int? barangayId)
    {
        try
        {
            var result = new List<Appointment>();
            using var conn = GetConnection();
            if (conn is null)
            {
                return result;
            }

            var sql = "SELECT a.appointment_id, a.resident_id, a.service_id, a.barangay_id, a.date, a.time, a.status, a.notes, COALESCE(a.booking_type, 'WalkIn') AS booking_type, s.service_name " +
                      "FROM appointments a INNER JOIN services s ON a.service_id = s.service_id";
            if (barangayId.HasValue)
            {
                sql += " WHERE a.barangay_id = @barangayId";
            }

            using var cmd = new MySqlCommand(sql, conn);
            if (barangayId.HasValue)
            {
                cmd.Parameters.AddWithValue("@barangayId", barangayId.Value);
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new Appointment
                {
                    AppointmentID = Convert.ToInt32(reader["appointment_id"]),
                    ResidentID = Convert.ToInt32(reader["resident_id"]),
                    ServiceID = reader["service_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["service_id"]),
                    BarangayID = Convert.ToInt32(reader["barangay_id"]),
                    Date = Convert.ToDateTime(reader["date"]),
                    Time = TimeSpan.Parse(Convert.ToString(reader["time"]) ?? "00:00:00"),
                    Status = Enum.Parse<AppointmentStatus>(Convert.ToString(reader["status"]) ?? AppointmentStatus.Pending.ToString(), true),
                    Notes = Convert.ToString(reader["notes"]) ?? string.Empty,
                    BookingType = Convert.ToString(reader["booking_type"]) ?? "WalkIn"
                });
                // Note: `service_name` is selected via the JOIN above. It's available here if callers
                // later want to use it directly from the reader. We keep returning the existing
                // `Appointment` model to avoid changing downstream logic.
            }

            return result;
        }
        catch
        {
            return new List<Appointment>();
        }
    }

    public bool InsertAppointment(Appointment a)
    {
        MySqlTransaction? tx = null;
        try
        {
            if (a.BarangayID <= 0)
            {
                LastError = "Invalid barangay_id.";
                return false;
            }

            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            tx = conn.BeginTransaction(System.Data.IsolationLevel.RepeatableRead);

            const string countSql = @"
SELECT COUNT(*) FROM appointments
WHERE barangay_id = @barangayId
  AND date = @date
  AND TIME(time) = @time
  AND status IN ('Pending', 'CheckedIn')";

            var bookedCount = 0;
            using (var countCmd = new MySqlCommand(countSql, conn, tx))
            {
                countCmd.Parameters.AddWithValue("@barangayId", a.BarangayID);
                countCmd.Parameters.AddWithValue("@date", a.Date.Date);
                var countTimeParam = countCmd.Parameters.Add("@time", MySql.Data.MySqlClient.MySqlDbType.Time);
                countTimeParam.Value = a.Time;
                bookedCount = Convert.ToInt32(countCmd.ExecuteScalar());
            }

            const int maxPerSlot = 5;

            if (bookedCount >= maxPerSlot)
            {
                tx.Rollback();
                LastError = "This time slot is full (5/5). Please choose a different time.";
                return false;
            }

            const string sql = @"
INSERT INTO appointments (resident_id, service_id, barangay_id, date, time, status, notes, booking_type)
VALUES (@residentId, @serviceId, @barangayId, @date, @time, @status, @notes, @bookingType);";

            using var cmd = new MySqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("@residentId", a.ResidentID);
            cmd.Parameters.AddWithValue("@serviceId", a.ServiceID);
            cmd.Parameters.AddWithValue("@barangayId", a.BarangayID);
            cmd.Parameters.AddWithValue("@date", a.Date);
            // Use explicit MySqlDbType.Time to ensure correct mapping for TIME column
            var timeParam = cmd.Parameters.Add("@time", MySql.Data.MySqlClient.MySqlDbType.Time);
            timeParam.Value = a.Time;
            cmd.Parameters.AddWithValue("@status", a.Status.ToString());
            cmd.Parameters.AddWithValue("@notes", a.Notes);
            cmd.Parameters.AddWithValue("@bookingType", string.IsNullOrWhiteSpace(a.BookingType) ? "WalkIn" : a.BookingType);

            var rows = cmd.ExecuteNonQuery();
            if (rows <= 0)
            {
                tx.Rollback();
                LastError = "No rows were inserted.";
                return false;
            }

            tx.Commit();
            tx = null;

            a.AppointmentID = Convert.ToInt32(cmd.LastInsertedId);
            NotifyDataChanged();
            // Audit log
            try { LogActivity(null, "Appointment Scheduled", $"ResidentID: {a.ResidentID}"); } catch { }
            return true;
        }
        catch (Exception ex)
        {
            try
            {
                tx?.Rollback();
            }
            catch
            {
                // Ignore rollback exceptions and surface the original failure below.
            }

            LastError = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Returns true when the specified resident already has a pending appointment
    /// for the given service. Uses a case-sensitive check for the status value.
    /// </summary>
    public bool HasPendingAppointment(int residentId, int serviceId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            const string sql = @"SELECT COUNT(*) FROM appointments
WHERE resident_id = @resId AND service_id = @svcId AND BINARY status = 'Pending';";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@resId", residentId);
            cmd.Parameters.AddWithValue("@svcId", serviceId);
            var count = Convert.ToInt32(cmd.ExecuteScalar());
            LastError = string.Empty;
            return count > 0;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    public Dictionary<TimeSpan, (int Booked, int Max)> GetSlotAvailability(
        int barangayId, int serviceId, DateTime date)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return new Dictionary<TimeSpan, (int Booked, int Max)>();
            }

            const int maxPerSlot = 5;

            var result = new Dictionary<TimeSpan, (int Booked, int Max)>();
            var standardSlots = new[]
            {
                new TimeSpan(8, 0, 0),  new TimeSpan(9, 0, 0),
                new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0),
                new TimeSpan(13, 0, 0), new TimeSpan(14, 0, 0),
                new TimeSpan(15, 0, 0), new TimeSpan(16, 0, 0)
            };

            foreach (var slot in standardSlots)
                result[slot] = (0, maxPerSlot);

            const string bookedSql = @"
SELECT TIME(time) as slot, COUNT(*) as booked
FROM appointments
WHERE barangay_id = @barangayId
  AND date = @date
  AND status IN ('Pending', 'CheckedIn')
GROUP BY TIME(time)";

            using var bookedCmd = new MySqlCommand(bookedSql, conn);
            bookedCmd.Parameters.AddWithValue("@barangayId", barangayId);
            bookedCmd.Parameters.AddWithValue("@date", date.Date);

            using var reader = bookedCmd.ExecuteReader();
            while (reader.Read())
            {
                var booked = Convert.ToInt32(reader["booked"]);
                var slotObj = reader["slot"];
                TimeSpan slot;
                if (slotObj is TimeSpan ts)
                    slot = ts;
                else
                    slot = TimeSpan.Parse(Convert.ToString(slotObj) ?? "00:00:00");

                if (result.ContainsKey(slot))
                    result[slot] = (booked, maxPerSlot);
            }

            LastError = string.Empty;
            return result;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return new Dictionary<TimeSpan, (int Booked, int Max)>();
        }
    }

    public bool UpdateAppointmentStatus(int appointmentId, AppointmentStatus status)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return false;
            }

            const string sql = "UPDATE appointments SET status = @status WHERE appointment_id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@status", status.ToString());
            cmd.Parameters.AddWithValue("@id", appointmentId);

            var ok = cmd.ExecuteNonQuery() > 0;
            if (ok)
            {
                NotifyDataChanged();
                // Audit log
                try { LogActivity(null, $"Appointment {status}", $"ID: {appointmentId}"); } catch { }
            }

            return ok;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Update appointment status using a raw status string.
    /// </summary>
    public bool UpdateAppointmentStatus(int appointmentId, string status)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return false;
            }

            const string sql = "UPDATE appointments SET status = @status WHERE appointment_id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", appointmentId);

            var ok = cmd.ExecuteNonQuery() > 0;
            if (ok) NotifyDataChanged();
            // Audit log when update succeeded
            if (ok)
            {
                try { LogActivity(null, $"Appointment {status}", $"ID: {appointmentId}"); } catch { }
            }
            return ok;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Returns true when the resident already has an appointment today for the given service
    /// with status Pending or CheckedIn.
    /// </summary>
    public bool IsResidentAlreadyInQueue(int residentId, int serviceId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            const string sql = @"
SELECT COUNT(*)
FROM queue_log ql
INNER JOIN appointments a ON ql.appointment_id = a.appointment_id
WHERE a.resident_id = @resId
  AND a.service_id = @svcId
  AND ql.date = CURDATE()
  AND (ql.status IS NULL OR ql.status <> 'Served');";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@resId", residentId);
            cmd.Parameters.AddWithValue("@svcId", serviceId);

            var cnt = Convert.ToInt32(cmd.ExecuteScalar());
            LastError = string.Empty;
            return cnt > 0;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    public bool IsResidentAlreadyInQueue(int residentId, int serviceId, int barangayId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            const string sql = @"
SELECT COUNT(*)
FROM queue_log ql
INNER JOIN appointments a ON ql.appointment_id = a.appointment_id
WHERE a.resident_id = @resId
  AND a.service_id = @svcId
  AND ql.barangay_id = @bId
  AND ql.date = CURDATE()
  AND (ql.status IS NULL OR ql.status <> 'Served');";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@resId", residentId);
            cmd.Parameters.AddWithValue("@svcId", serviceId);
            cmd.Parameters.AddWithValue("@bId", barangayId);

            var cnt = Convert.ToInt32(cmd.ExecuteScalar());
            LastError = string.Empty;
            return cnt > 0;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    public bool CancelAppointment(int appointmentId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            const string sql = "UPDATE appointments SET status = 'Cancelled' WHERE appointment_id = @id AND status = 'Pending';";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", appointmentId);

            var rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                NotifyDataChanged();
                LastError = string.Empty;
                return true;
            }

            LastError = "Only pending appointments can be cancelled.";
            return false;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    public bool UpdateTransactionStatus(int transactionId, TransactionStatus status)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            const string sql = "UPDATE transactions SET status = @status WHERE transaction_id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@status", status.ToString());
            cmd.Parameters.AddWithValue("@id", transactionId);

            var ok = cmd.ExecuteNonQuery() > 0;
            if (ok)
            {
                NotifyDataChanged();
                // Audit log for transaction status change
                try { LogActivity(null, $"Transaction {status}", $"ID: {transactionId}"); } catch { }
            }

            if (!ok)
            {
                // Build parameter dump for easier debugging
                try
                {
                    var paramList = cmd.Parameters.Cast<MySqlParameter>()
                        .Select(p => $"{p.ParameterName}={p.Value}")
                        .ToArray();
                    var paramDump = string.Join(", ", paramList);
                    LastError = $"No rows were updated. SQL: {cmd.CommandText} Params: {paramDump}";
                }
                catch
                {
                    LastError = $"No rows were updated. SQL: {cmd.CommandText}";
                }
            }
            else
            {
                LastError = string.Empty;
            }

            return ok;
        }
        catch (Exception ex)
        {
            try
            {
                // attempt to include SQL and parameter info if available
                if (ex is MySqlException mysqlEx)
                {
                    LastError = mysqlEx.Message;
                }
                else
                {
                    LastError = ex.Message;
                }
            }
            catch
            {
                LastError = ex.Message;
            }

            return false;
        }
    }

    public List<Transaction> FetchTransactions(int? barangayId)
    {
        try
        {
            var result = new List<Transaction>();
            using var conn = GetConnection();
            if (conn is null)
            {
                return result;
            }

            var sql = "SELECT transaction_id, resident_id, service_id, barangay_id, date, status, amount, processed_by FROM transactions";
            if (barangayId.HasValue)
            {
                sql += " WHERE barangay_id = @barangayId";
            }
            sql += " ORDER BY date DESC";

            using var cmd = new MySqlCommand(sql, conn);
            if (barangayId.HasValue)
            {
                cmd.Parameters.AddWithValue("@barangayId", barangayId.Value);
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new Transaction
                {
                    TransactionID = Convert.ToInt32(reader["transaction_id"]),
                    ResidentID = Convert.ToInt32(reader["resident_id"]),
                    ServiceID = Convert.ToInt32(reader["service_id"]),
                    BarangayID = Convert.ToInt32(reader["barangay_id"]),
                    Date = Convert.ToDateTime(reader["date"]),
                    Status = ParseTransactionStatus(reader["status"]),
                    Amount = reader["amount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["amount"]),
                    ProcessedBy = reader["processed_by"] == DBNull.Value ? null : Convert.ToInt32(reader["processed_by"])
                });
            }

            LastError = string.Empty;
            return result;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return new List<Transaction>();
        }
    }

    public List<TransactionReportRow> FetchTransactionReportRows(int? barangayId, DateTime from, DateTime to, int serviceId = 0)
    {
        try
        {
            var result = new List<TransactionReportRow>();
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return result;
            }

            const string sql = @"
SELECT
    t.transaction_id,
    t.resident_id,
    COALESCE(r.name, '') AS resident_name,
    t.service_id,
    COALESCE(s.service_name, CONCAT('Service #', t.service_id)) AS service_name,
    t.barangay_id,
    COALESCE(b.name, '') AS barangay_name,
    t.date,
    t.status,
    COALESCE(t.amount, 0) AS amount,
    t.processed_by,
    COALESCE(u.username, '') AS processed_by_name
FROM transactions t
LEFT JOIN residents r ON r.resident_id = t.resident_id
INNER JOIN services s ON s.service_id = t.service_id
LEFT JOIN barangays b ON b.barangay_id = t.barangay_id
LEFT JOIN users u ON u.user_id = t.processed_by
WHERE (@barangayId IS NULL OR t.barangay_id = @barangayId)
  AND DATE(t.date) >= @fromDate
  AND DATE(t.date) <= @toDate
  AND (@serviceId = 0 OR t.service_id = @serviceId)
ORDER BY t.date DESC;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@barangayId", barangayId.HasValue && barangayId.Value > 0 ? barangayId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@fromDate", from.Date);
            cmd.Parameters.AddWithValue("@toDate", to.Date);
            cmd.Parameters.AddWithValue("@serviceId", serviceId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new TransactionReportRow
                {
                    TransactionID = Convert.ToInt32(reader["transaction_id"]),
                    ResidentID = Convert.ToInt32(reader["resident_id"]),
                    ResidentName = Convert.ToString(reader["resident_name"]) ?? string.Empty,
                    ServiceID = reader["service_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["service_id"]),
                    ServiceName = Convert.ToString(reader["service_name"]) ?? string.Empty,
                    BarangayID = Convert.ToInt32(reader["barangay_id"]),
                    BarangayName = Convert.ToString(reader["barangay_name"]) ?? string.Empty,
                    Date = Convert.ToDateTime(reader["date"]),
                    Status = Convert.ToString(reader["status"]) ?? string.Empty,
                    Amount = Convert.ToDecimal(reader["amount"]),
                    ProcessedBy = reader["processed_by"] == DBNull.Value ? null : Convert.ToInt32(reader["processed_by"]),
                    ProcessedByName = Convert.ToString(reader["processed_by_name"]) ?? string.Empty
                });
            }

            LastError = string.Empty;
            return result;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return new List<TransactionReportRow>();
        }
    }

    /// <summary>
    /// Fetches the full transaction history for a resident.
    /// </summary>
    public List<TransactionReportRow> FetchResidentTransactions(int residentId)
    {
        try
        {
            var result = new List<TransactionReportRow>();
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return result;
            }

            const string sql = @"
SELECT
    t.transaction_id,
    t.resident_id,
    COALESCE(r.name, '') AS resident_name,
    t.service_id,
    COALESCE(s.service_name, CONCAT('Service #', t.service_id)) AS service_name,
    t.barangay_id,
    COALESCE(b.name, '') AS barangay_name,
    t.date,
    t.status,
    COALESCE(t.amount, 0) AS amount,
    t.processed_by,
    COALESCE(u.username, '') AS processed_by_name
FROM transactions t
LEFT JOIN residents r ON r.resident_id = t.resident_id
INNER JOIN services s ON s.service_id = t.service_id
LEFT JOIN barangays b ON b.barangay_id = t.barangay_id
LEFT JOIN users u ON u.user_id = t.processed_by
WHERE t.resident_id = @residentId
ORDER BY t.date DESC;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@residentId", residentId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new TransactionReportRow
                {
                    TransactionID = Convert.ToInt32(reader["transaction_id"]),
                    ResidentID = Convert.ToInt32(reader["resident_id"]),
                    ResidentName = Convert.ToString(reader["resident_name"]) ?? string.Empty,
                    ServiceID = reader["service_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["service_id"]),
                    ServiceName = Convert.ToString(reader["service_name"]) ?? string.Empty,
                    BarangayID = Convert.ToInt32(reader["barangay_id"]),
                    BarangayName = Convert.ToString(reader["barangay_name"]) ?? string.Empty,
                    Date = Convert.ToDateTime(reader["date"]),
                    Status = Convert.ToString(reader["status"]) ?? string.Empty,
                    Amount = Convert.ToDecimal(reader["amount"]),
                    ProcessedBy = reader["processed_by"] == DBNull.Value ? null : Convert.ToInt32(reader["processed_by"]),
                    ProcessedByName = Convert.ToString(reader["processed_by_name"]) ?? string.Empty
                });
            }

            LastError = string.Empty;
            return result;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return new List<TransactionReportRow>();
        }
    }

    public DashboardSummary GetDashboardSummary(int? barangayId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return new DashboardSummary(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, string.Empty, 0, string.Empty);
            }

            const string residentsSql = "SELECT COUNT(*) FROM residents WHERE (@barangayId IS NULL OR barangay_id=@barangayId);";
            using var residentsCmd = new MySqlCommand(residentsSql, conn);
            residentsCmd.Parameters.AddWithValue("@barangayId", barangayId.HasValue ? barangayId.Value : DBNull.Value);
            var residents = Convert.ToInt32(residentsCmd.ExecuteScalar());

            const string appointmentsSql = "SELECT COUNT(*) FROM appointments WHERE date=CURDATE() AND (@barangayId IS NULL OR barangay_id=@barangayId);";
            using var appointmentsCmd = new MySqlCommand(appointmentsSql, conn);
            appointmentsCmd.Parameters.AddWithValue("@barangayId", barangayId.HasValue ? barangayId.Value : DBNull.Value);
            var todayAppointments = Convert.ToInt32(appointmentsCmd.ExecuteScalar());

            const string transactionsSql = "SELECT COUNT(*) FROM transactions WHERE status='Pending' AND (@barangayId IS NULL OR barangay_id=@barangayId);";
            using var transactionsCmd = new MySqlCommand(transactionsSql, conn);
            transactionsCmd.Parameters.AddWithValue("@barangayId", barangayId.HasValue ? barangayId.Value : DBNull.Value);
            var pendingTransactions = Convert.ToInt32(transactionsCmd.ExecuteScalar());

            const string queueSql = "SELECT COUNT(*) FROM queue_log WHERE date=CURDATE() AND (@barangayId IS NULL OR barangay_id=@barangayId);";
            using var queueCmd = new MySqlCommand(queueSql, conn);
            queueCmd.Parameters.AddWithValue("@barangayId", barangayId.HasValue ? barangayId.Value : DBNull.Value);
            var queueToday = Convert.ToInt32(queueCmd.ExecuteScalar());

            // For this overload used by staff/individual barangay views, return simplified data
            return new DashboardSummary(
                TotalResidents: residents,
                NewResidentsThisWeek: 0,
                PendingAppointments: todayAppointments,
                TransactionsReleasedToday: 0,
                TransactionsPendingToday: pendingTransactions,
                TransactionsRejectedToday: 0,
                TotalServedToday: queueToday,
                ActiveQueuesCount: 0,
                ActiveStaffCount: 0,
                InactiveStaffCount: 0,
                TotalBarangays: 0,
                BarangayMostAppointmentsToday: string.Empty,
                TotalTransactionsAllTime: 0,
                MostUsedServiceName: string.Empty);
        }
        catch
        {
            return new DashboardSummary(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, string.Empty, 0, string.Empty);
        }
    }

    public bool InsertTransaction(Transaction t)
    {
        try
        {
            if (t.BarangayID <= 0)
            {
                LastError = "Invalid barangay_id.";
                return false;
            }

            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            const string sql = @"
INSERT INTO transactions (resident_id, service_id, barangay_id, date, status, amount, processed_by)
VALUES (@residentId, @serviceId, @barangayId, @date, @status, @amount, @processedBy);";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@residentId", t.ResidentID);
            cmd.Parameters.AddWithValue("@serviceId", t.ServiceID);
            cmd.Parameters.AddWithValue("@barangayId", t.BarangayID);
            cmd.Parameters.AddWithValue("@date", t.Date);
            cmd.Parameters.AddWithValue("@status", t.Status.ToString());
            cmd.Parameters.AddWithValue("@amount", t.Amount);
            cmd.Parameters.AddWithValue("@processedBy", t.ProcessedBy.HasValue ? t.ProcessedBy.Value : DBNull.Value);

            var rows = cmd.ExecuteNonQuery();
            if (rows <= 0)
            {
                LastError = "No rows were inserted.";
                return false;
            }

            t.TransactionID = Convert.ToInt32(cmd.LastInsertedId);
            LastError = string.Empty;
            NotifyDataChanged();
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Counts existing transactions for the same resident and service where the status
    /// indicates the request is still active (Pending, Released or Paid).
    /// </summary>
    public int CountActiveSimilarTransactions(int residentId, int serviceId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return 0;
            }

                        const string sql = @"
SELECT COUNT(*) FROM transactions
WHERE resident_id = @resId AND service_id = @svcId
    AND (status = 'Pending' OR status = 'Paid');";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@resId", residentId);
            cmd.Parameters.AddWithValue("@svcId", serviceId);

            var cnt = Convert.ToInt32(cmd.ExecuteScalar());
            LastError = string.Empty;
            return cnt;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return 0;
        }
    }

    /// <summary>
    /// Returns true when there exists a transaction for the resident/service with status 'Pending'.
    /// </summary>
    public bool HasPendingTransaction(int residentId, int serviceId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            const string sql = @"
SELECT COUNT(*) FROM transactions
WHERE resident_id = @resId AND service_id = @svcId
  AND status = 'Pending';";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@resId", residentId);
            cmd.Parameters.AddWithValue("@svcId", serviceId);

            var cnt = Convert.ToInt32(cmd.ExecuteScalar());
            LastError = string.Empty;
            return cnt > 0;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Ensure the services table exists and seed default services if empty.
    /// </summary>
    public bool EnsureServicesTableAndSeed()
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to the database.";
                return false;
            }

            // Create table if not exists
            const string createSql = @"
CREATE TABLE IF NOT EXISTS services (
  service_id INT AUTO_INCREMENT PRIMARY KEY,
  service_name VARCHAR(255) NOT NULL,
  fee DECIMAL(10,2) DEFAULT 0
) ENGINE=InnoDB;";
            using var createCmd = new MySqlCommand(createSql, conn);
            createCmd.ExecuteNonQuery();

            // Seed default services if empty
            const string countSql = "SELECT COUNT(*) FROM services;";
            using var countCmd = new MySqlCommand(countSql, conn);
            var cnt = Convert.ToInt32(countCmd.ExecuteScalar());
            if (cnt == 0)
            {
                var insertSql = @"
INSERT INTO services (service_name, fee) VALUES
('Clearance', 20.00),
('Residency', 15.00),
('Indigency', 10.00),
('BusinessPermit', 50.00),
('JobSeeker', 0.00);";
                using var insertCmd = new MySqlCommand(insertSql, conn);
                insertCmd.ExecuteNonQuery();
            }

            if (!EnsureMaxPerSlotColumn())
            {
                return false;
            }

            LastError = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    public bool InsertUser(Staff s, string passwordHash)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return false;
            }

            const string sql = @"
INSERT INTO users (username, password_hash, role, barangay_id, is_active)
VALUES (@username, @passwordHash, @role, @barangayId, @isActive);";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", s.Username);
            cmd.Parameters.AddWithValue("@passwordHash", passwordHash);
            cmd.Parameters.AddWithValue("@role", UserRole.Staff.ToString());
            cmd.Parameters.AddWithValue("@barangayId", s.BarangayID);
            cmd.Parameters.AddWithValue("@isActive", s.IsActive);

            return cmd.ExecuteNonQuery() > 0;
        }
        catch
        {
            return false;
        }
    }

    public bool DeactivateUser(int userId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return false;
            }

            const string sql = "UPDATE users SET is_active = 0 WHERE user_id = @userId;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", userId);

            return cmd.ExecuteNonQuery() > 0;
        }
        catch
        {
            return false;
        }
    }
    public bool ReactivateUser(int userId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return false;

            const string sql = "UPDATE users SET is_active = 1 WHERE user_id = @userId;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            return cmd.ExecuteNonQuery() > 0;
        }
        catch { return false; }
    }

    /// <summary>
    /// Permanently deletes a user account.
    /// Guard: blocked if the user has any processed transactions (processed_by).
    /// </summary>
    public bool DeleteUser(int userId, out string reason)
    {
        reason = string.Empty;
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                reason = "Could not connect to the database.";
                return false;
            }

            const string userSql = "SELECT role, is_active FROM users WHERE user_id = @userId LIMIT 1;";
            using var userCmd = new MySqlCommand(userSql, conn);
            userCmd.Parameters.AddWithValue("@userId", userId);
            using var userReader = userCmd.ExecuteReader();

            if (!userReader.Read())
            {
                reason = "Delete failed — user not found.";
                return false;
            }

            var role = Convert.ToString(userReader["role"]) ?? string.Empty;
            var isActive = Convert.ToBoolean(userReader["is_active"]);
            userReader.Close();

            if (role.Equals(UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                reason = "Cannot delete the admin account.";
                return false;
            }

            if (isActive)
            {
                reason = "Only inactive accounts can be deleted. Deactivate this account first.";
                return false;
            }

            // Guard — check for linked transactions
            const string guardSql =
                "SELECT COUNT(*) FROM transactions WHERE processed_by = @userId;";
            using var guardCmd = new MySqlCommand(guardSql, conn);
            guardCmd.Parameters.AddWithValue("@userId", userId);
            int txnCount = Convert.ToInt32(guardCmd.ExecuteScalar());

            if (txnCount > 0)
            {
                reason = $"Cannot delete this account — it has {txnCount} transaction record(s) on file. Deactivate instead.";
                return false;
            }

            // Safe to delete
            const string deleteSql = "DELETE FROM users WHERE user_id = @userId;";
            using var deleteCmd = new MySqlCommand(deleteSql, conn);
            deleteCmd.Parameters.AddWithValue("@userId", userId);

            if (deleteCmd.ExecuteNonQuery() <= 0)
            {
                reason = "Delete failed — user not found.";
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            reason = $"An error occurred: {ex.Message}";
            return false;
        }
    }

    public int GetOrCreateQueueNumber(int barangayId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return 0;

            // Upsert: insert today's row if not exists, then fetch current_number
            const string upsert = @"
INSERT INTO queue (barangay_id, date, current_number)
VALUES (@barangayId, CURDATE(), 0)
ON DUPLICATE KEY UPDATE queue_id = queue_id;";

            using var cmdUpsert = new MySqlCommand(upsert, conn);
            cmdUpsert.Parameters.AddWithValue("@barangayId", barangayId);
            cmdUpsert.ExecuteNonQuery();

            const string fetch = @"
SELECT current_number FROM queue
WHERE barangay_id = @barangayId AND date = CURDATE();";

            using var cmdFetch = new MySqlCommand(fetch, conn);
            cmdFetch.Parameters.AddWithValue("@barangayId", barangayId);
            return Convert.ToInt32(cmdFetch.ExecuteScalar());
        }
        catch { return 0; }
    }

    public int IncrementQueue(int barangayId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return 0;

            const string sql = @"
INSERT INTO queue (barangay_id, date, current_number)
VALUES (@barangayId, CURDATE(), 1)
ON DUPLICATE KEY UPDATE current_number = current_number + 1;

SELECT current_number FROM queue
WHERE barangay_id = @barangayId AND date = CURDATE();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@barangayId", barangayId);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch { return 0; }
    }

    public bool ResetQueue(int barangayId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return false;

            const string sql = @"
UPDATE queue SET current_number = 0
WHERE barangay_id = @barangayId AND date = CURDATE();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@barangayId", barangayId);
            return cmd.ExecuteNonQuery() > 0;
        }
        catch { return false; }
    }

    public int GetTodayQueueCount(int barangayId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return 0;
            }

            const string sql = "SELECT COUNT(*) FROM queue_log WHERE barangay_id=@barangayId AND date=CURDATE();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@barangayId", barangayId);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch
        {
            return 0;
        }
    }

    public bool InsertQueueEntry(int barangayId, int queueNumber, int appointmentId = 0)
    {
        try
        {
            if (barangayId <= 0)
            {
                LastError = "Invalid barangay_id provided for queue entry.";
                return false;
            }

            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to database.";
                return false;
            }

            const string sql = @"
INSERT INTO queue_log (queue_number, barangay_id, appointment_id, status, date)
VALUES (@qNum, @bId, @aId, 'Pending', CURDATE());";

            using var cmd = new MySqlCommand(sql, conn);
            // Use explicit parameter types to avoid implicit conversions to NULL
            cmd.Parameters.Add("@qNum", MySqlDbType.Int32).Value = queueNumber;
            cmd.Parameters.Add("@bId", MySqlDbType.Int32).Value = barangayId;
            cmd.Parameters.Add("@aId", MySqlDbType.Int32).Value = (appointmentId > 0 ? (object)appointmentId : DBNull.Value);

            var rows = cmd.ExecuteNonQuery();
            if (rows <= 0)
            {
                try
                {
                    var paramList = cmd.Parameters.Cast<MySqlParameter>().Select(p => $"{p.ParameterName}={p.Value}").ToArray();
                    LastError = "No rows were inserted. Params: " + string.Join(", ", paramList);
                }
                catch { LastError = "No rows were inserted."; }

                return false;
            }

            LastError = string.Empty;
            return true;
        }
        catch
        {
            LastError = "Exception during InsertQueueEntry.";
            return false;
        }
    }

    /// <summary>
    /// Inserts a queue_log row and returns the newly created queue_log id, or -1 on error.
    /// </summary>
    public int InsertQueueEntryGetId(int barangayId, int queueNumber, int appointmentId = 0)
    {
        try
        {
            if (barangayId <= 0)
            {
                LastError = "Invalid barangay_id provided for queue entry.";
                return -1;
            }

            using var conn = GetConnection();
            if (conn is null)
            {
                LastError = "Could not connect to database.";
                return -1;
            }

            const string sql = @"
INSERT INTO queue_log (queue_number, barangay_id, appointment_id, status, date)
VALUES (@qNum, @bId, @aId, 'Pending', CURDATE());";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.Add("@qNum", MySqlDbType.Int32).Value = queueNumber;
            cmd.Parameters.Add("@bId", MySqlDbType.Int32).Value = barangayId;
            cmd.Parameters.Add("@aId", MySqlDbType.Int32).Value = (appointmentId > 0 ? (object)appointmentId : DBNull.Value);

            var rows = cmd.ExecuteNonQuery();
            if (rows <= 0)
            {
                try
                {
                    var paramList = cmd.Parameters.Cast<MySqlParameter>().Select(p => $"{p.ParameterName}={p.Value}").ToArray();
                    LastError = "No rows were inserted. Params: " + string.Join(", ", paramList);
                }
                catch { LastError = "No rows were inserted."; }

                return -1;
            }

            LastError = string.Empty;
            return Convert.ToInt32(cmd.LastInsertedId);
        }
        catch
        {
            LastError = "Exception during InsertQueueEntryGetId.";
            return -1;
        }
    }

    /// <summary>
    /// Update status for a queue_log entry. Returns true on success.
    /// </summary>
    public bool UpdateQueueStatus(int queueLogId, string status)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return false;

            const string sql = @"UPDATE queue_log SET status = @status, served_at = CASE WHEN @status IN ('Processing','Completed') THEN NOW() ELSE served_at END WHERE log_id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", queueLogId);

            return cmd.ExecuteNonQuery() > 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Processes a transaction end-to-end: inserts the transaction, links it to the queue_log (if present in CurrentSession),
    /// and marks the corresponding queue_log entry Completed.
    /// </summary>
    public bool ProcessTransaction(Models.Transaction t)
    {
        try
        {
            // Insert transaction first
            if (!InsertTransaction(t))
            {
                // InsertTransaction sets LastError where possible
                if (string.IsNullOrWhiteSpace(LastError))
                    LastError = "Failed to insert transaction.";
                return false;
            }

            // If there is an active session queue id, link and complete it
            var qid = BrgyAQMS.Data.CurrentSession.QueueID;
            if (qid > 0)
            {
                if (!LinkTransactionToQueue(t.TransactionID, qid))
                {
                    LastError = $"Failed to link transaction {t.TransactionID} to queue_log {qid}.";
                    return false;
                }

                if (!UpdateQueueStatus(qid, "Completed"))
                {
                    LastError = $"Failed to update queue_log {qid} status to 'Completed'.";
                    return false;
                }
            }

            // If there is an appointment associated in session, mark it Completed
            var apptId = BrgyAQMS.Data.CurrentSession.AppointmentID;
            if (apptId > 0)
            {
                if (!UpdateAppointmentStatus(apptId, AppointmentStatus.Completed))
                {
                    LastError = $"Failed to update appointment {apptId} status to Completed.";
                    return false;
                }
            }

            // Clear session to avoid stale data being reused
            try { BrgyAQMS.Data.CurrentSession.Clear(); } catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[DatabaseManager] {ex.Message}"); }

            // Notify listeners to refresh UI
            NotifyDataChanged();

            // Audit log for processed transaction
            try { LogActivity(t.ProcessedBy, "Transaction Processed", $"Amount: {t.Amount}"); } catch { }

            LastError = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Link a transaction to a queue_log entry by setting a queue_log_id column on transactions (if present).
    /// Returns true on success or if the schema doesn't support linking but the transaction exists.
    /// </summary>
    public bool LinkTransactionToQueue(int transactionId, int queueLogId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return false;

            // Attempt to update transactions.queue_log_id if the column exists
            const string sql = @"UPDATE transactions SET queue_log_id = @queueId WHERE transaction_id = @txId;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@queueId", queueLogId);
            cmd.Parameters.AddWithValue("@txId", transactionId);

            // Execute; if column doesn't exist this will throw and we will return false
            return cmd.ExecuteNonQuery() > 0;
        }
        catch
        {
            return false;
        }
    }

    public bool ResetTodayQueue(int barangayId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return false;
            }

            const string sql = "DELETE FROM queue_log WHERE barangay_id=@barangayId AND date=CURDATE();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@barangayId", barangayId);

            return cmd.ExecuteNonQuery() > 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Marks today's queue_log entries as Served for the specified barangay when they are stuck
    /// in a non-Served state. Intended for admin/reset operations to clear stale entries.
    /// </summary>
    public void ClearStaleQueueEntriesToday(int barangayId)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return;
            const string sql = @"
UPDATE queue_log 
SET status = 'Served' 
WHERE barangay_id = @bid 
  AND date = CURDATE() 
  AND (status IS NULL OR status NOT IN ('Served'));";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@bid", barangayId);
            cmd.ExecuteNonQuery();
            NotifyDataChanged();
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[DatabaseManager] {ex.Message}"); }
    }

    public List<(int queueNumber, DateTime servedAt)> GetTodayQueueHistory(int barangayId)
    {
        try
        {
            var result = new List<(int queueNumber, DateTime servedAt)>();
            using var conn = GetConnection();
            if (conn is null)
            {
                return result;
            }

            const string sql = @"
SELECT queue_number, served_at FROM queue_log
WHERE barangay_id=@barangayId AND date=CURDATE()
ORDER BY queue_number ASC";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@barangayId", barangayId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add((
                    queueNumber: Convert.ToInt32(reader["queue_number"]),
                    servedAt: Convert.ToDateTime(reader["served_at"])));
            }

            return result;
        }
        catch
        {
            return new List<(int queueNumber, DateTime servedAt)>();
        }
    }

    public DashboardSummary GetDashboardSummary()
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return new DashboardSummary(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, string.Empty, 0, string.Empty);
            }

                                                // Build explicit subqueries for clarity and to allow debug output
                                                string releasedTodaySql = "SELECT COUNT(*) FROM transactions WHERE DATE(created_at) = CURDATE() AND status = 'Paid'";
                                                string activeQueuesSql = "SELECT COUNT(*) FROM queue_log ql WHERE (ql.status IS NULL OR ql.status IN ('Pending','Processing','Active','Waiting')) AND ql.date = CURDATE()";

                                                string sql = $@"
SELECT
        (SELECT COUNT(*) FROM residents) AS total_residents,
        (SELECT COUNT(*) FROM residents WHERE created_at >= DATE_SUB(CURDATE(), INTERVAL 7 DAY)) AS new_this_week,
        (SELECT COUNT(*) FROM appointments WHERE status = 'Pending') AS pending_appointments,
        ({releasedTodaySql}) AS released_today,
        (SELECT COUNT(*) FROM transactions WHERE DATE(created_at) = CURDATE() AND status = 'Pending') AS pending_today,
        (SELECT COUNT(*) FROM transactions WHERE DATE(created_at) = CURDATE() AND status = 'Rejected') AS rejected_today,
        (SELECT SUM(current_number) FROM queue WHERE date = CURDATE()) AS total_served_today,
        ({activeQueuesSql}) AS active_queues,
        (SELECT COUNT(*) FROM users WHERE role = 'Staff' AND is_active = 1) AS active_staff,
        (SELECT COUNT(*) FROM users WHERE role = 'Staff' AND is_active = 0) AS inactive_staff,
        (SELECT COUNT(*) FROM barangays) AS total_barangays,
        (SELECT b.name FROM appointments a
         JOIN barangays b ON a.barangay_id = b.barangay_id
         WHERE a.date = CURDATE()
         GROUP BY a.barangay_id
         ORDER BY COUNT(*) DESC LIMIT 1) AS barangay_most_appointments,
        (SELECT COUNT(*) FROM transactions) AS total_transactions_alltime,
        (SELECT service_name FROM services s
         WHERE service_id = (
             SELECT service_id FROM transactions
             GROUP BY service_id
             ORDER BY COUNT(*) DESC LIMIT 1
         ) LIMIT 1) AS most_used_service;";

                        // Debug output of the two critical queries for verification in Admin dashboard
                        try
                        {
                                System.Diagnostics.Debug.WriteLine("[GetDashboardSummary] ReleasedToday SQL: " + releasedTodaySql);
                                System.Diagnostics.Debug.WriteLine("[GetDashboardSummary] ActiveQueues SQL: " + activeQueuesSql);
                        }
                        catch { }

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                return new DashboardSummary(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, string.Empty, 0, string.Empty);
            }

            var totalResidents = reader["total_residents"] == DBNull.Value ? 0 : Convert.ToInt32(reader["total_residents"]);
            var newThisWeek = reader["new_this_week"] == DBNull.Value ? 0 : Convert.ToInt32(reader["new_this_week"]);
            var pendingAppointments = reader["pending_appointments"] == DBNull.Value ? 0 : Convert.ToInt32(reader["pending_appointments"]);
            var releasedToday = reader["released_today"] == DBNull.Value ? 0 : Convert.ToInt32(reader["released_today"]);
            var pendingToday = reader["pending_today"] == DBNull.Value ? 0 : Convert.ToInt32(reader["pending_today"]);
            var rejectedToday = reader["rejected_today"] == DBNull.Value ? 0 : Convert.ToInt32(reader["rejected_today"]);
            var totalServedToday = reader["total_served_today"] == DBNull.Value ? 0 : Convert.ToInt32(reader["total_served_today"]);
            var activeQueues = reader["active_queues"] == DBNull.Value ? 0 : Convert.ToInt32(reader["active_queues"]);
            var activeStaff = reader["active_staff"] == DBNull.Value ? 0 : Convert.ToInt32(reader["active_staff"]);
            var inactiveStaff = reader["inactive_staff"] == DBNull.Value ? 0 : Convert.ToInt32(reader["inactive_staff"]);
            var totalBarangays = reader["total_barangays"] == DBNull.Value ? 0 : Convert.ToInt32(reader["total_barangays"]);
            var barangayMost = reader["barangay_most_appointments"] == DBNull.Value ? string.Empty : Convert.ToString(reader["barangay_most_appointments"]) ?? string.Empty;
            var totalTransactions = reader["total_transactions_alltime"] == DBNull.Value ? 0 : Convert.ToInt32(reader["total_transactions_alltime"]);
            var mostUsedService = reader["most_used_service"] == DBNull.Value ? string.Empty : Convert.ToString(reader["most_used_service"]) ?? string.Empty;

            return new DashboardSummary(
                TotalResidents: totalResidents,
                NewResidentsThisWeek: newThisWeek,
                PendingAppointments: pendingAppointments,
                TransactionsReleasedToday: releasedToday,
                TransactionsPendingToday: pendingToday,
                TransactionsRejectedToday: rejectedToday,
                TotalServedToday: totalServedToday,
                ActiveQueuesCount: activeQueues,
                ActiveStaffCount: activeStaff,
                InactiveStaffCount: inactiveStaff,
                TotalBarangays: totalBarangays,
                BarangayMostAppointmentsToday: barangayMost,
                TotalTransactionsAllTime: totalTransactions,
                MostUsedServiceName: mostUsedService);
        }
        catch
        {
            return new DashboardSummary(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, string.Empty, 0, string.Empty);
        }
    }

    public Dictionary<string, string> GetAdminDashboardStats()
    {
        var stats = new Dictionary<string, string>
        {
            ["Total Residents"] = "0",
            ["Appointments Today"] = "0",
            ["Active Barangays"] = "0",
            ["Recent Logs"] = "0",
            ["Fees Collected"] = "₱0.00"
        };

        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return stats;
            }

            static long ExecuteCount(MySqlConnection connection, string sql)
            {
                using var cmd = new MySqlCommand(sql, connection);
                var value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value ? 0 : Convert.ToInt64(value);
            }

            var totalResidents = ExecuteCount(conn, "SELECT COUNT(*) FROM residents;");
            var appointmentsToday = ExecuteCount(conn, "SELECT COUNT(*) FROM appointments WHERE DATE(date) = CURDATE();");
            var activeBarangays = ExecuteCount(conn, "SELECT COUNT(*) FROM barangays;");
            var recentLogs = ExecuteCount(conn, "SELECT COUNT(*) FROM logs WHERE timestamp >= NOW() - INTERVAL 24 HOUR;");

            decimal feesCollected;
            try
            {
                const string feesSql = "SELECT COALESCE(SUM(amount), 0) FROM transactions WHERE status = 'Paid';";
                using var feesCmd = new MySqlCommand(feesSql, conn);
                var feesValue = feesCmd.ExecuteScalar();
                feesCollected = feesValue == null || feesValue == DBNull.Value ? 0M : Convert.ToDecimal(feesValue);
            }
            catch
            {
                feesCollected = 0M;
            }

            stats["Total Residents"] = totalResidents.ToString("N0");
            stats["Appointments Today"] = appointmentsToday.ToString("N0");
            stats["Active Barangays"] = activeBarangays.ToString("N0");
            stats["Recent Logs"] = recentLogs.ToString("N0");
            stats["Fees Collected"] = $"₱{feesCollected:N2}";

            return stats;
        }
        catch
        {
            return stats;
        }
    }

    public List<BarangaySummaryRow> FetchBarangaySummaries()
    {
        try
        {
            var result = new List<BarangaySummaryRow>();
            using var conn = GetConnection();
            if (conn is null)
            {
                return result;
            }

            const string sql = @"
SELECT
    b.barangay_id,
    CONCAT('BGY-', LPAD(b.barangay_id, 3, '0')) AS code,
    b.name,
    COALESCE(r.resident_count, 0) AS resident_count,
    COALESCE(a.appts_today, 0) AS appts_today,
    COALESCE(t.txns_today, 0) AS txns_today
FROM barangays b
LEFT JOIN (
    SELECT barangay_id, COUNT(*) AS resident_count
    FROM residents
    GROUP BY barangay_id
) r ON b.barangay_id = r.barangay_id
LEFT JOIN (
    SELECT barangay_id, COUNT(*) AS appts_today
    FROM appointments
    WHERE date = CURDATE()
    GROUP BY barangay_id
) a ON b.barangay_id = a.barangay_id
LEFT JOIN (
    SELECT barangay_id, COUNT(*) AS txns_today
    FROM transactions
    WHERE date = CURDATE()
    GROUP BY barangay_id
) t ON b.barangay_id = t.barangay_id
ORDER BY b.barangay_id;";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                result.Add(new BarangaySummaryRow
                {
                    BarangayID = Convert.ToInt32(reader["barangay_id"]),
                    Code = Convert.ToString(reader["code"]) ?? string.Empty,
                    Name = Convert.ToString(reader["name"]) ?? string.Empty,
                    ResidentCount = Convert.ToInt32(reader["resident_count"]),
                    ApptsToday = Convert.ToInt32(reader["appts_today"]),
                    TxnsToday = Convert.ToInt32(reader["txns_today"])
                });
            }

            return result;
        }
        catch
        {
            return new List<BarangaySummaryRow>();
        }
    }

    public bool ChangePassword(int userId, string currentPasswordHash, string newPasswordHash)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return false;
            }

            // Verify current password
            const string verifySql = "SELECT password_hash FROM users WHERE user_id = @userId LIMIT 1;";
            using var verifyCmd = new MySqlCommand(verifySql, conn);
            verifyCmd.Parameters.AddWithValue("@userId", userId);
            var result = verifyCmd.ExecuteScalar();

            if (result == null || result.ToString() != currentPasswordHash)
            {
                return false;
            }

            // Update password
            const string updateSql = "UPDATE users SET password_hash = @newHash WHERE user_id = @userId;";
            using var updateCmd = new MySqlCommand(updateSql, conn);
            updateCmd.Parameters.AddWithValue("@newHash", newPasswordHash);
            updateCmd.Parameters.AddWithValue("@userId", userId);

            return updateCmd.ExecuteNonQuery() > 0;
        }
        catch
        {
            return false;
        }
    }

    public List<(string timestamp, string action, string performedBy)> FetchAuditLogs(int limit = 20)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return new List<(string, string, string)>();
            }

            // Create table if it doesn't exist
            const string createTableSql = @"
CREATE TABLE IF NOT EXISTS audit_log (
    log_id INT AUTO_INCREMENT PRIMARY KEY,
    action VARCHAR(255) NOT NULL,
    performed_by VARCHAR(100),
    performed_at DATETIME DEFAULT CURRENT_TIMESTAMP
);";
            using var createCmd = new MySqlCommand(createTableSql, conn);
            createCmd.ExecuteNonQuery();

            // Fetch logs
            const string selectSql = @"
SELECT performed_at, action, performed_by FROM audit_log
ORDER BY performed_at DESC LIMIT @limit;";
            using var selectCmd = new MySqlCommand(selectSql, conn);
            selectCmd.Parameters.AddWithValue("@limit", limit);

            var result = new List<(string, string, string)>();
            using var reader = selectCmd.ExecuteReader();
            while (reader.Read())
            {
                var timestamp = reader["performed_at"] == DBNull.Value 
                    ? string.Empty 
                    : Convert.ToDateTime(reader["performed_at"]).ToString("MMM dd, yyyy HH:mm");
                var action = Convert.ToString(reader["action"]) ?? string.Empty;
                var performedBy = Convert.ToString(reader["performed_by"]) ?? string.Empty;

                result.Add((timestamp, action, performedBy));
            }

            return result;
        }
        catch
        {
            return new List<(string, string, string)>();
        }
    }

    public List<(string timestamp, string action, string performedBy)> FetchAllAuditLogs()
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null)
            {
                return new List<(string, string, string)>();
            }

            const string sql = @"
SELECT performed_at, action, performed_by FROM audit_log
ORDER BY performed_at DESC;";
            using var cmd = new MySqlCommand(sql, conn);

            var result = new List<(string, string, string)>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var timestamp = reader["performed_at"] == DBNull.Value 
                    ? string.Empty 
                    : Convert.ToDateTime(reader["performed_at"]).ToString("MMM dd, yyyy HH:mm");
                var action = Convert.ToString(reader["action"]) ?? string.Empty;
                var performedBy = Convert.ToString(reader["performed_by"]) ?? string.Empty;

                result.Add((timestamp, action, performedBy));
            }

            return result;
        }
        catch
        {
            return new List<(string, string, string)>();
        }
    }

    /// <summary>
    /// Gets count of records created on a specific date.
    /// Used for trend calculations (today vs yesterday).
    /// </summary>
    public int GetResidentsCountByDate(DateTime date, int? barangayId = null)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return 0;

            var sql = "SELECT COUNT(*) FROM residents WHERE DATE(created_at) = DATE(@date)";
            if (barangayId.HasValue)
                sql += " AND barangay_id = @barangayId";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@date", date);
            if (barangayId.HasValue)
                cmd.Parameters.AddWithValue("@barangayId", barangayId.Value);

            var result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Gets count of appointments created on a specific date.
    /// Used for trend calculations (today vs yesterday).
    /// </summary>
    public int GetAppointmentsCountByDate(DateTime date, int? barangayId = null)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return 0;

            var sql = "SELECT COUNT(*) FROM appointments WHERE DATE(created_at) = DATE(@date)";
            if (barangayId.HasValue)
                sql += " AND barangay_id = @barangayId";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@date", date);
            if (barangayId.HasValue)
                cmd.Parameters.AddWithValue("@barangayId", barangayId.Value);

            var result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Gets count of transactions created on a specific date.
    /// Used for trend calculations (today vs yesterday).
    /// </summary>
    public int GetTransactionsCountByDate(DateTime date, int? barangayId = null)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return 0;

            var sql = "SELECT COUNT(*) FROM transactions WHERE DATE(created_at) = DATE(@date)";
            if (barangayId.HasValue)
                sql += " AND barangay_id = @barangayId";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@date", date);
            if (barangayId.HasValue)
                cmd.Parameters.AddWithValue("@barangayId", barangayId.Value);

            var result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Gets recent activity logs joined with user information.
    /// Returns Action, Username, and Timestamp for display in dashboard.
    /// </summary>
    public List<(string Action, string Username, DateTime Timestamp)> GetRecentActivityLogs(int? barangayId = null, int limit = 4)
    {
        var result = new List<(string, string, DateTime)>();
        try
        {
            using var conn = GetConnection();
            if (conn is null) return result;
            const string sql = @"
SELECT activity, name, created_at FROM (

    -- Transactions for this barangay only
    SELECT 
        CONCAT('Transaction: ', COALESCE(s.service_name, 'Unknown'), ' (', t.status, ')') AS activity,
        COALESCE(r.name, 'Unknown Resident') AS name,
        t.date AS created_at
    FROM transactions t
    LEFT JOIN residents r ON r.resident_id = t.resident_id
    LEFT JOIN services s ON s.service_id = t.service_id
    WHERE t.barangay_id = @barangayId

    UNION ALL

    -- Appointments for this barangay only
    SELECT 
        CONCAT('Appointment: ', COALESCE(s.service_name, 'Unknown'), ' (', a.status, ')') AS activity,
        COALESCE(r.name, 'Unknown Resident') AS name,
        a.created_at AS created_at
    FROM appointments a
    LEFT JOIN residents r ON r.resident_id = a.resident_id
    LEFT JOIN services s ON s.service_id = a.service_id
    WHERE a.barangay_id = @barangayId

    UNION ALL

    -- New residents registered in this barangay only
    SELECT 
        'New Resident Registered' AS activity,
        r.name AS name,
        r.created_at AS created_at
    FROM residents r
    WHERE r.barangay_id = @barangayId

) AS combined
ORDER BY created_at DESC
LIMIT @limit;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@barangayId", barangayId.HasValue && barangayId.Value > 0 
                ? (object)barangayId.Value 
                : (object)0);
            cmd.Parameters.AddWithValue("@limit", limit);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var action    = Convert.ToString(reader["activity"])    ?? "Unknown";
                var username  = Convert.ToString(reader["name"])        ?? "-";
                var timestamp = Convert.ToDateTime(reader["created_at"]);

                result.Add((action, username, timestamp));
            }
        }
        catch
        {
            // Return empty list on error
        }

        return result;
    }

    /// <summary>
    /// Logs an activity to the logs table for audit trail and dashboard display.
    /// Call this whenever a resident, appointment, or transaction is created/modified.
    /// </summary>
    public bool LogActivity(int? userId, string action, string? details = null)
    {
        try
        {
            using var conn = GetConnection();
            if (conn is null) return false;

            const string sql = @"
INSERT INTO logs (user_id, action, details, timestamp)
VALUES (@userId, @action, @details, CURRENT_TIMESTAMP);";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", userId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@action", action);
            cmd.Parameters.AddWithValue("@details", details ?? (object)DBNull.Value);

            var rows = cmd.ExecuteNonQuery();
            return rows > 0;
        }
        catch
        {
            return false;
        }
    }
}