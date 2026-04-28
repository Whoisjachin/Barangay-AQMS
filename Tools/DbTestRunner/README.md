DbTestRunner

A minimal console tool to test updating a transaction status to 'Paid'.

Usage:
- Provide a MySQL connection string via the `BRGYAQMS_CONN` environment variable, or enter it when prompted.
- Run the project with `dotnet run` in this folder.

Example connection string format:
Server=localhost;Database=brgyaqms;Uid=root;Pwd=password;

Commands:
```powershell
cd Tools/DbTestRunner
dotnet run
```

The tool will ask for a transaction id and attempt to run:
UPDATE transactions SET status = 'Paid' WHERE transaction_id = @id;

It prints SQL, parameters, and any error messages returned by MySQL.