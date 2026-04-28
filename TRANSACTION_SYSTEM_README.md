## Transaction Management System - Setup Guide

### Overview
The Transaction Management System has been updated to include:
- **Amount field** for tracking transaction fees
- **Service Fees** tied to each service
- **Updated Status Enum** (Paid/Pending/Rejected instead of Released)
- **DateTime support** for transaction timestamps with time information
- **Action button** for viewing transaction details

### Database Changes Required

#### Important: Run Migration Script
Before using the application, you **MUST** run the migration script to update your existing database:

1. Open your MySQL client or tool (MySQL Workbench, phpMyAdmin, etc.)
2. Execute the script: `MYSQL/2migration_add_amount.sql`
3. This will safely add the required columns without losing data

#### Changes Made:
- Added `amount` column to `transactions` table (DECIMAL(10,2))
- Added `fee` column to `services` table (DECIMAL(10,2))
- Updated `date` column in `transactions` to DATETIME (supports time)
- Updated `status` enum to include 'Paid' instead of 'Released'

### Features Implemented

#### 1. Transaction Processing
- **Process Payment Button**: Creates new transaction with validation
  - Validates resident selection
  - Validates service selection
  - Validates amount (must be > 0)
  - Auto-populates amount from service fee
  - Creates transaction with PENDING status

#### 2. Transaction Management
- **Mark Paid Button**: Updates transaction status to PAID
- **Mark Rejected Button**: Updates transaction status to REJECTED
- **Status Colors**:
  - 🟢 PAID: Green background (#E8F5E9, #1B5E20)
  - 🟡 PENDING: Yellow background (#FFF8E1, #633800)
  - 🔴 REJECTED: Red background (#FFEBEE, #771F1F)

#### 3. Transaction View
GridView Columns:
- **REF #**: Transaction ID
- **RESIDENT NAME**: Full name of resident
- **SERVICE**: Service requested
- **AMOUNT**: Transaction amount (₱XX.XX format)
- **DATE & TIME**: Full timestamp (MMM dd, HH:mm tt)
- **STATUS**: Current transaction status with color coding
- **ACTION**: 📋 icon to view transaction details

#### 4. Transaction Details
Click the ACTION button (📋) to view:
- Transaction ID
- Resident name
- Service requested
- Transaction amount
- Date and time
- Current status

### Database Schema

#### Services Table
```sql
CREATE TABLE services (
    service_id    INT PRIMARY KEY AUTO_INCREMENT,
    service_name  VARCHAR(100) NOT NULL,
    fee           DECIMAL(10, 2) DEFAULT 0.00
);
```

#### Transactions Table
```sql
CREATE TABLE transactions (
    transaction_id INT PRIMARY KEY AUTO_INCREMENT,
    resident_id    INT NOT NULL,
    service_id     INT NOT NULL,
    barangay_id    INT NOT NULL,
    date           DATETIME NOT NULL,
    status         ENUM('Pending','Paid','Rejected') DEFAULT 'Pending',
    amount         DECIMAL(10, 2) DEFAULT 0.00,
    processed_by   INT NULL,
    created_at     DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (resident_id) REFERENCES residents(resident_id),
    FOREIGN KEY (service_id) REFERENCES services(service_id),
    FOREIGN KEY (barangay_id) REFERENCES barangays(barangay_id),
    FOREIGN KEY (processed_by) REFERENCES users(user_id)
);
```

### Code Implementation Details

#### Models Updated
- **Transaction.cs**: Added `Amount` property (decimal)
- **Service.cs**: Added `Fee` property (decimal)
- **TransactionStatus.cs**: Updated enum (Paid, Pending, Rejected)

#### DatabaseManager Methods
1. **FetchTransactions(int? barangayId)**
   - Fetches all transactions (filtered by barangay if specified)
   - Returns sorted list (newest first)
   - Includes amount data

2. **FetchServices()**
   - Fetches all services with fees
   - Populates fee information

3. **InsertTransaction(Transaction t)**
   - Creates new transaction with amount
   - Validates all required fields
   - Returns success/failure

4. **UpdateTransactionStatus(int id, TransactionStatus status)**
   - Updates transaction status to Paid or Rejected
   - Used by Mark Paid and Mark Rejected buttons

#### TransactionForm Functions
1. **TransactionForm_Load()**
   - Loads residents and services
   - Sets up event handlers
   - Auto-populates amount when service selected

2. **btnProcess_Click()**
   - Validates inputs
   - Creates and inserts transaction
   - Refreshes transaction list

3. **btnRelease_Click() - Renamed to "Mark Paid"**
   - Updates selected transaction to PAID status
   - Refreshes grid

4. **btnReject_Click() - "Mark Rejected"**
   - Updates selected transaction to REJECTED status
   - Refreshes grid

5. **DgvTransactions_CellFormatting()**
   - Colors status cells based on transaction status
   - Bold headers

6. **DgvTransactions_CellClick()**
   - Handles ACTION column clicks
   - Shows transaction details dialog

### User Workflow

1. **Staff/Admin selects resident** from dropdown
2. **Selects service** from dropdown (amount auto-fills)
3. **Can modify amount** if needed
4. **Clicks "Process Payment"** to create transaction
5. **Transaction appears in grid** with PENDING status
6. **Can click "Mark Paid"** to mark transaction complete
7. **Can click "Mark Rejected"** to reject transaction
8. **Can click "📋" ACTION button** to view full details

### Testing Steps

1. Ensure migration script is executed on your database
2. Build the solution
3. Run the application
4. Navigate to Transactions tab
5. Select a resident and service
6. Verify amount auto-populates
7. Enter/modify amount as needed
8. Click "Process Payment"
9. Verify transaction appears in grid
10. Test "Mark Paid", "Mark Rejected", and ACTION buttons

### Troubleshooting

**GridView is empty:**
- Verify migration script was executed
- Check database connection string in App.config
- Ensure database has transactions data

**Amount not showing:**
- Verify `amount` column exists in transactions table
- Check service fees are populated in services table

**Status change not working:**
- Verify transaction is selected before clicking action buttons
- Check user has proper permissions
- Verify database connection

**Error connecting to database:**
- Check App.config connection string
- Verify MySQL service is running
- Test database credentials

### Files Modified

1. `Models/Transaction.cs` - Added Amount property
2. `Models/Service.cs` - Added Fee property
3. `Enums/TransactionStatus.cs` - Updated status values
4. `Forms/TransactionForm.cs` - Updated all transaction functions
5. `Forms/TransactionForm.Designer.cs` - Added Amount field and columns
6. `Data/DatabaseManager.cs` - Updated transaction and service methods
7. `Data/MockData.cs` - Added amounts to seed data
8. `MYSQL/1master schema.sql` - Updated schema with new columns
9. `MYSQL/2migration_add_amount.sql` - New migration script

### Notes

- All amounts are stored as DECIMAL(10,2) for currency precision
- Transaction dates now include time information
- Status colors match standard UX patterns
- Service fees can be modified in database and will auto-populate
- All database operations include error handling
- Form validates inputs before database operations
