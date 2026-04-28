using System;
using MySql.Data.MySqlClient;

Console.WriteLine("DbTestRunner - Update transaction status to 'Paid'\n");

string? conn = Environment.GetEnvironmentVariable("BRGYAQMS_CONN");
if (string.IsNullOrWhiteSpace(conn))
{
    Console.Write("Enter connection string (or set BRGYAQMS_CONN env var): ");
    conn = Console.ReadLine();
}

if (string.IsNullOrWhiteSpace(conn))
{
    Console.WriteLine("No connection string provided. Exiting.");
    return;
}

Console.Write("Enter transaction id to mark as Paid: ");
var idInput = Console.ReadLine();
if (!int.TryParse(idInput, out var id))
{
    Console.WriteLine("Invalid transaction id. Exiting.");
    return;
}

const string sql = "UPDATE transactions SET status = @status WHERE transaction_id = @id;";

using var connObj = new MySqlConnection(conn);
try
{
    connObj.Open();
    using var cmd = new MySqlCommand(sql, connObj);
    cmd.Parameters.AddWithValue("@status", "Paid");
    cmd.Parameters.AddWithValue("@id", id);

    Console.WriteLine($"Executing SQL: {sql}");
    Console.WriteLine($"Parameters: @status=Paid, @id={id}");

    var rows = cmd.ExecuteNonQuery();
    if (rows > 0)
    {
        Console.WriteLine($"Success: {rows} row(s) updated. Transaction {id} set to Paid.");
    }
    else
    {
        Console.WriteLine("No rows were updated. Check that the transaction id exists and current status allows update.");
    }
}
catch (Exception ex)
{
    Console.WriteLine("Error executing update: " + ex.Message);
}
finally
{
    try { connObj.Close(); } catch { }
}
