## Quick Start - Run This First!

### CRITICAL: Execute Database Migration

Before running the application, execute the migration script on your MySQL database:

#### Option 1: Using MySQL Command Line
```bash
mysql -u root -p < "MYSQL/2migration_add_amount.sql"
```

#### Option 2: Using MySQL Workbench
1. Open MySQL Workbench
2. Connect to your database server
3. File → Open SQL Script
4. Select: `MYSQL/2migration_add_amount.sql`
5. Click the lightning bolt icon to execute
6. Click OK when complete

#### Option 3: Using phpMyAdmin
1. Open phpMyAdmin
2. Click on database: `brgy_aqms`
3. Click "Import" tab
4. Choose file: `MYSQL/2migration_add_amount.sql`
5. Click "Import"

#### Option 4: Using Manual SQL
1. Open your MySQL client
2. Run these commands:

```sql
USE brgy_aqms;

-- Add fee column to services
ALTER TABLE services
ADD COLUMN IF NOT EXISTS fee DECIMAL(10, 2) DEFAULT 0.00;

-- Update service fees
UPDATE services SET fee = 50.00 WHERE service_id = 1;    -- Barangay Clearance
UPDATE services SET fee = 0.00 WHERE service_id = 2;     -- Certificate of Residency
UPDATE services SET fee = 0.00 WHERE service_id = 3;     -- Certificate of Indigency
UPDATE services SET fee = 500.00 WHERE service_id = 4;   -- Business Permit
UPDATE services SET fee = 50.00 WHERE service_id = 5;    -- Barangay ID
UPDATE services SET fee = 100.00 WHERE service_id = 6;   -- Blotter Report
UPDATE services SET fee = 75.00 WHERE service_id = 7;    -- Community Tax Certificate

-- Change transaction date to DATETIME
ALTER TABLE transactions
MODIFY COLUMN date DATETIME NOT NULL;

-- Add amount column
ALTER TABLE transactions
ADD COLUMN IF NOT EXISTS amount DECIMAL(10, 2) DEFAULT 0.00 AFTER status;

-- Update status enum
ALTER TABLE transactions
MODIFY COLUMN status ENUM('Pending', 'Paid', 'Rejected') DEFAULT 'Pending';

-- Update any existing 'Released' statuses to 'Paid'
UPDATE transactions SET status = 'Paid' WHERE status = 'Released';
```

### After Migration

1. Build the project in Visual Studio
2. Run the application
3. Navigate to Transactions
4. Create new transactions and test all functions

### Verify Migration Success

Run this query to verify all changes:

```sql
DESCRIBE services;  -- Should show 'fee' column
DESCRIBE transactions;  -- Should show 'amount' column and DATETIME for date
```

Expected output for transactions table:
- `date` column should be type: DATETIME
- `status` column should be type: ENUM('Pending','Paid','Rejected')
- `amount` column should be type: DECIMAL(10,2)

### All Functions Working

After migration, these functions are fully functional:

✅ **Process Payment** - Create new transaction with amount
✅ **Mark Paid** - Update transaction to PAID status
✅ **Mark Rejected** - Update transaction to REJECTED status
✅ **View Details** - Click 📋 to see transaction information
✅ **Auto-populate Amount** - Amount fills when service selected
✅ **GridView Display** - Shows all transaction data with formatting
✅ **Status Colors** - Green (Paid), Yellow (Pending), Red (Rejected)

### Troubleshooting

**"Column 'amount' doesn't exist"**
- Run migration script again
- Verify ALTER TABLE executed successfully

**GridView still empty**
- Check database connection in App.config
- Verify brgy_aqms database exists
- Run: `SELECT COUNT(*) FROM transactions;` to check data

**Amount not auto-populating**
- Verify service fees are set in database
- Run: `SELECT * FROM services;` to check fees

**Status update fails**
- Select a transaction before clicking Mark Paid/Rejected
- Check user permissions in database

### Need Help?

1. Check TRANSACTION_SYSTEM_README.md for detailed documentation
2. Review error messages in application
3. Check MySQL error logs
4. Verify all files were modified (see Modified Files section in README)
