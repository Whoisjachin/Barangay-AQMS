## SQL Commands for Transaction System Setup

### Quick Copy-Paste Commands

If you prefer to run SQL commands manually, use these:

### Step 1: Select Database
```sql
USE brgy_aqms;
```

### Step 2: Add Fee Column to Services
```sql
ALTER TABLE services
ADD COLUMN IF NOT EXISTS fee DECIMAL(10, 2) DEFAULT 0.00;
```

### Step 3: Update Service Fees
```sql
UPDATE services SET fee = 50.00 WHERE service_id = 1;
UPDATE services SET fee = 0.00 WHERE service_id = 2;
UPDATE services SET fee = 0.00 WHERE service_id = 3;
UPDATE services SET fee = 500.00 WHERE service_id = 4;
UPDATE services SET fee = 50.00 WHERE service_id = 5;
UPDATE services SET fee = 100.00 WHERE service_id = 6;
UPDATE services SET fee = 75.00 WHERE service_id = 7;
```

### Step 4: Update Transaction Date Column to DATETIME
```sql
ALTER TABLE transactions
MODIFY COLUMN date DATETIME NOT NULL;
```

### Step 5: Add Amount Column to Transactions
```sql
ALTER TABLE transactions
ADD COLUMN IF NOT EXISTS amount DECIMAL(10, 2) DEFAULT 0.00 AFTER status;
```

### Step 6: Update Status Enum Values
```sql
ALTER TABLE transactions
MODIFY COLUMN status ENUM('Pending', 'Paid', 'Rejected') DEFAULT 'Pending';
```

### Step 7: Convert Released Status to Paid
```sql
UPDATE transactions SET status = 'Paid' WHERE status = 'Released';
```

### Verification Commands

Run these to verify everything is correct:

```sql
-- Check services table
DESCRIBE services;
SELECT service_id, service_name, fee FROM services;

-- Check transactions table  
DESCRIBE transactions;
SELECT 
    transaction_id, 
    resident_id, 
    service_id, 
    date, 
    status, 
    amount 
FROM transactions;

-- Check if any 'Released' statuses remain
SELECT COUNT(*) FROM transactions WHERE status = 'Released';

-- Check total records
SELECT COUNT(*) as total_transactions FROM transactions;
SELECT COUNT(*) as total_services FROM services;
```

### Expected Results

After running all commands, verify:

**Services Table:**
```
service_id | service_name               | fee
-----------|---------------------------|--------
1          | Barangay Clearance         | 50.00
2          | Certificate of Residency   | 0.00
3          | Certificate of Indigency   | 0.00
4          | Business Permit            | 500.00
5          | Barangay ID                | 50.00
6          | Blotter Report             | 100.00
7          | Community Tax Certificate  | 75.00
```

**Transactions Table columns:**
- `transaction_id` (INT)
- `resident_id` (INT)
- `service_id` (INT)
- `barangay_id` (INT)
- `date` (DATETIME) ← Changed from DATE
- `status` (ENUM: Pending, Paid, Rejected) ← Updated enum
- `amount` (DECIMAL(10,2)) ← NEW COLUMN
- `processed_by` (INT, NULL)
- `created_at` (DATETIME)

### One-Liner Migration (All in One)

Copy and paste this entire block if you want to run everything at once:

```sql
USE brgy_aqms;

ALTER TABLE services ADD COLUMN IF NOT EXISTS fee DECIMAL(10, 2) DEFAULT 0.00;
UPDATE services SET fee = 50.00 WHERE service_id = 1;
UPDATE services SET fee = 0.00 WHERE service_id = 2;
UPDATE services SET fee = 0.00 WHERE service_id = 3;
UPDATE services SET fee = 500.00 WHERE service_id = 4;
UPDATE services SET fee = 50.00 WHERE service_id = 5;
UPDATE services SET fee = 100.00 WHERE service_id = 6;
UPDATE services SET fee = 75.00 WHERE service_id = 7;

ALTER TABLE transactions MODIFY COLUMN date DATETIME NOT NULL;
ALTER TABLE transactions ADD COLUMN IF NOT EXISTS amount DECIMAL(10, 2) DEFAULT 0.00 AFTER status;
ALTER TABLE transactions MODIFY COLUMN status ENUM('Pending', 'Paid', 'Rejected') DEFAULT 'Pending';
UPDATE transactions SET status = 'Paid' WHERE status = 'Released';

-- Verification
SELECT COUNT(*) as services FROM services;
SELECT COUNT(*) as transactions FROM transactions;
```

### Rollback (If Needed)

If something goes wrong, you can rollback (careful with data):

```sql
-- This would only work if you have backups
-- Do NOT run unless absolutely necessary!

-- Drop the new columns (loses data in those columns!)
-- ALTER TABLE services DROP COLUMN fee;
-- ALTER TABLE transactions DROP COLUMN amount;

-- To properly rollback, restore from backup
```

### Check for Errors

If you get an error, note which step failed:

**Error: "Duplicate column name 'fee'"**
- Column already exists, this is OK
- Move to next step

**Error: "Duplicate column name 'amount'"**
- Column already exists, this is OK
- Move to next step

**Error: "Invalid ENUM value"**
- Old status values still exist
- First run: UPDATE transactions SET status = 'Paid' WHERE status = 'Released';

**Error: "Unknown column 'status'"**
- Database doesn't exist or wrong database selected
- Verify: SELECT DATABASE();

### GUI Tools (If Not Using Command Line)

**MySQL Workbench:**
1. Open workbench
2. Right-click database → Select All
3. Paste SQL into query tab
4. Execute (Ctrl+Enter)

**phpMyAdmin:**
1. Select database
2. Click "SQL" tab
3. Paste SQL commands
4. Click "Go"

**HeidiSQL:**
1. Open query window
2. Paste commands
3. Execute (F9)

### Visual Studio Integration

If using Visual Studio:
1. Tools → Connect to Database
2. Create new connection to your MySQL database
3. Open SQL Editor
4. Paste commands
5. Execute

### Final Checklist

After running migration:

- [ ] Fee column added to services table
- [ ] All service fees updated (7 services)
- [ ] Amount column added to transactions table
- [ ] Transaction date field is DATETIME
- [ ] Status enum includes: Pending, Paid, Rejected
- [ ] All "Released" status values converted to "Paid"
- [ ] No errors in migration
- [ ] Can see sample data with SELECT commands
- [ ] Application builds successfully
- [ ] All transaction functions working

---

**Note**: These commands are safe to run multiple times (using IF NOT EXISTS clauses)
**Backup**: Always backup your database before running migrations
