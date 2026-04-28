using System;
using MySql.Data.MySqlClient;
using BrgyAQMS.Enums;

namespace BrgyAQMS.Data
{
    public static class DatabaseManagerExtensions
    {
        /// <summary>
        /// Returns count of appointments with the specified status created on the given date.
        /// Provides a thin helper so callers can request counts by status for trend calculations.
        /// </summary>
        public static int GetAppointmentsCountByStatus(this DatabaseManager manager, AppointmentStatus status, DateTime date, int? barangayId = null)
        {
            try
            {
                using var conn = manager.GetConnection();
                if (conn is null) return 0;

                var sql = "SELECT COUNT(*) FROM appointments WHERE DATE(created_at) = DATE(@date) AND status = @status";
                if (barangayId.HasValue)
                    sql += " AND barangay_id = @barangayId";

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@status", status.ToString());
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
    }
}
