## Transaction System - Visual Guide & Architecture

### Application Flow Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                    TRANSACTION FORM UI                       │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  Process Service Request (Input Section)                    │
│  ┌──────────────────────────────────────────────────────┐  │
│  │ Resident: [Dropdown ▼]                               │  │
│  │ Service:  [Dropdown ▼]  (auto-fills amount)         │  │
│  │ Amount:   ₱[0.00      ]  (editable)                 │  │
│  │ Date:     April 22, 2026                             │  │
│  │                                                        │  │
│  │ [PROCESS PAYMENT] [Mark Paid] [Mark Rejected]       │  │
│  └──────────────────────────────────────────────────────┘  │
│                                                               │
│  Recent Transactions (DataGridView)                         │
│  ┌──────────────────────────────────────────────────────┐  │
│  │ REF # │ RESIDENT NAME │ SERVICE │ AMOUNT │ DATE │... │  │
│  ├───────┼───────────────┼─────────┼────────┼──────┼────┤  │
│  │ 1     │ Maria Santos  │ Clearance│ ₱50.00 │ 09:30│ 🟢 │  │
│  │ 2     │ Jose Reyes    │ Residency│ ₱0.00  │ 10:15│ 🟡 │  │
│  │ 3     │ Ana Dela Cruz │ Business │₱500.00│ 11:45│ 🔴 │  │
│  └──────────────────────────────────────────────────────┘  │
│        ▲ Click row to select  Click 📋 for details         │
│                                                               │
└─────────────────────────────────────────────────────────────┘
         │
         ▼ (on button click)
┌─────────────────────────────────────────────────────────────┐
│              DATABASE MANAGER (Validation)                   │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  Process Payment Clicked:                                   │
│  ✓ Resident selected?                                      │
│  ✓ Service selected?                                       │
│  ✓ Amount > 0?                                             │
│        ├─ NO → Show error toast                            │
│        └─ YES → Continue                                   │
│                                                               │
│  Create Transaction Object:                                │
│  {                                                          │
│    ResidentID = 1,                                         │
│    ServiceID = 1,                                          │
│    Amount = 50.00,                                         │
│    Status = Pending,                                       │
│    Date = Now,                                             │
│    ProcessedBy = CurrentUser                               │
│  }                                                          │
│                                                               │
│  InsertTransaction() called                                │
│        │                                                    │
│        ▼ (if successful)                                   │
│  LoadTransactions() → Refresh GridView                    │
│  Show success message                                      │
│                                                               │
└─────────────────────────────────────────────────────────────┘
         │
         ▼
┌─────────────────────────────────────────────────────────────┐
│                  MYSQL DATABASE                              │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  INSERT INTO transactions (                                │
│    resident_id,      ← 1                                  │
│    service_id,       ← 1                                  │
│    barangay_id,      ← 1                                  │
│    date,             ← 2024-04-22 14:30:45                │
│    status,           ← 'Pending'                          │
│    amount,           ← 50.00                              │
│    processed_by      ← 2                                  │
│  )                                                         │
│                                                               │
│  ✓ Transaction stored successfully                         │
│                                                               │
└─────────────────────────────────────────────────────────────┘
         │
         ▼
┌─────────────────────────────────────────────────────────────┐
│              GRIDVIEW REFRESH (Display)                      │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  SELECT from database:                                      │
│  - TransactionID                                           │
│  - Resident Name (join residents)                          │
│  - Service Name (join services)                            │
│  - Amount (₱ formatted)                                    │
│  - Date (MMM dd, HH:mm tt formatted)                       │
│  - Status (formatted as text + colors)                     │
│  - Action icon (📋)                                        │
│                                                               │
│  Color Coding:                                             │
│  PAID       → 🟢 Green (#E8F5E9, #1B5E20)                 │
│  PENDING    → 🟡 Yellow (#FFF8E1, #633800)                │
│  REJECTED   → 🔴 Red (#FFEBEE, #771F1F)                  │
│                                                               │
└─────────────────────────────────────────────────────────────┘
```

### Status Transition Diagram

```
┌─────────────┐
│  PENDING    │  (New transaction - Yellow)
│   🟡 ●───┬──┘
│  (NEW)    │
└───────────┘
         │
         ├─────────────────────┬──────────────────────┐
         │                     │                      │
         ▼                     ▼                      ▼
    [Mark Paid]        [Mark Rejected]         [Do Nothing]
         │                     │                      │
         ▼                     ▼                      ▼
    ┌─────────┐        ┌──────────────┐        (stays pending)
    │  PAID   │        │  REJECTED    │
    │ 🟢 ●─────        │   🔴 ●───────
    │ (Green) │        │    (Red)     │
    └─────────┘        └──────────────┘
    (Complete)         (Cancelled/Error)
```

### Database Schema Relationship

```
┌─────────────────────┐
│   RESIDENTS         │
├─────────────────────┤
│ resident_id (PK)    │
│ barangay_id (FK)    │
│ name                │
│ address             │
│ contact             │
└──────────┬──────────┘
           │
           │ 1:Many
           │
           ▼
┌─────────────────────────────────┐         ┌──────────────┐
│     TRANSACTIONS        ◄───────┼────────►│   SERVICES   │
├─────────────────────────────────┤         ├──────────────┤
│ transaction_id (PK)             │         │ service_id   │
│ resident_id (FK) ─────────────┐ │         │ service_name │
│ service_id (FK) ──────────────┼─┼────────►│ fee          │
│ barangay_id (FK)              │ │         └──────────────┘
│ date (DATETIME)               │ │
│ status (ENUM)                 │ │
│ amount (DECIMAL)              │ │
│ processed_by (FK)             │ │
│ created_at                    │ │
└───────────────────────────────┼─┘
                                │
                                ▼
                        ┌──────────────┐
                        │    USERS     │
                        ├──────────────┤
                        │ user_id (PK) │
                        │ username     │
                        │ role         │
                        │ barangay_id  │
                        └──────────────┘
```

### Data Types

```
┌──────────────────┬─────────────────────┬──────────────────┐
│ Field Name       │ Type                │ Example Value    │
├──────────────────┼─────────────────────┼──────────────────┤
│ transaction_id   │ INT (Auto)          │ 5                │
│ resident_id      │ INT (Foreign Key)   │ 2                │
│ service_id       │ INT (Foreign Key)   │ 1                │
│ barangay_id      │ INT (Foreign Key)   │ 1                │
│ date             │ DATETIME            │ 2024-04-22      │
│                  │                     │ 14:30:45         │
│ status           │ ENUM                │ 'Pending'        │
│                  │ Pending             │ 'Paid'           │
│                  │ Paid                │ 'Rejected'       │
│                  │ Rejected            │                  │
│ amount           │ DECIMAL(10, 2)      │ 50.00            │
│                  │ (2 decimal places)  │ 500.50           │
│ processed_by     │ INT (Nullable)      │ NULL or 2        │
│ created_at       │ DATETIME (Auto)     │ 2024-04-22      │
│                  │                     │ 09:15:22         │
└──────────────────┴─────────────────────┴──────────────────┘
```

### GridView Columns Mapping

```
GridView Display              Database Field        Format
─────────────────────────────────────────────────────────────
REF #                    ◄── transaction_id            (no format)
RESIDENT NAME            ◄── residents.name            (lookup join)
SERVICE                  ◄── services.service_name     (lookup join)
AMOUNT                   ◄── amount                    (₱XX.XX)
DATE & TIME              ◄── date                      (MMM dd, HH:mm tt)
STATUS                   ◄── status                    (UPPERCASE + color)
ACTION                   ◄── N/A                       (📋 icon)
```

### Process Payment - Detailed Flow

```
┌─ USER SELECTS RESIDENT ─┐
│                         │
├─ USER SELECTS SERVICE ──┤ ← Auto-fills Amount from service.fee
│                         │
├─ USER ENTERS AMOUNT ────┤
│                         │
└─ USER CLICKS BUTTON ────┘
         │
         ▼
    [Validation]
         │
    ┌────┴────┐
    ▼         ▼
  PASS     FAIL
    │        │
    │   Show Error
    │   Message
    │   (Return)
    │
    ▼
[Create Transaction Object]
    │
    ├─ ResidentID = cmbResident.SelectedValue
    ├─ ServiceID = cmbService.SelectedValue
    ├─ Amount = decimal.Parse(txtAmount.Text)
    ├─ Status = TransactionStatus.Pending
    ├─ Date = DateTime.Now
    ├─ ProcessedBy = _currentUser.UserID
    └─ BarangayID = _barangayID or resident.BarangayID
         │
         ▼
[DatabaseManager.InsertTransaction(txn)]
         │
         ├─ Open connection
         ├─ Create INSERT query
         ├─ Add parameters
         ├─ Execute query
         └─ Get LastInsertedId
              │
         ┌────┴────┐
         ▼         ▼
       SUCCESS   FAILURE
         │         │
         │    Show Error
         │    Message
         │
         ▼
   [LoadTransactions()]
         │
         ├─ Fetch from DB
         ├─ Format display
         └─ Update GridView
              │
              ▼
   [Show Success Message]
         │
         ▼
   [Clear Amount Field]
         │
         ▼
   [GridView Shows New Transaction]
```

### Mark Paid - Detailed Flow

```
┌─ USER SELECTS TRANSACTION ROW ─┐
│                                │
└─ USER CLICKS "Mark Paid" ──────┘
         │
         ▼
    [Validation]
    (Row selected?)
         │
    ┌────┴────┐
    ▼         ▼
  PASS     FAIL
    │        │
    │   Show Error
    │   Message
    │
    ▼
[Get Transaction ID]
    │
    ├─ id = dgvTransactions.SelectedRows[0].Cells[0].Value
    │
    ▼
[UpdateTransactionStatus(id, TransactionStatus.Paid)]
    │
    ├─ UPDATE transactions SET status='Paid' WHERE id=X
    │
    ▼
[Success?]
    │
    ├─ YES: Show "Marked as Paid" message
    │       Refresh GridView
    │       Row color changes to GREEN
    │
    └─ NO: Show "Failed to update" error
```

### Services Fee Auto-Population

```
User Selects Service
         │
         ▼
cmbService_SelectedIndexChanged event fires
         │
         ▼
Get SelectedItem as Service object
         │
         ▼
Check if service.Fee > 0
         │
    ┌────┴────┐
    ▼         ▼
   YES        NO
    │         │
    │    (Don't fill - free service)
    │
    ▼
txtAmount.Text = service.Fee.ToString("F2")
         │
         ▼
Amount Field Now Shows: ₱50.00
(User can still edit if needed)
```

---

These diagrams show:
- ✅ How data flows through the application
- ✅ Database relationships
- ✅ Status transitions
- ✅ User interaction flow
- ✅ Data formatting
- ✅ Validation points
- ✅ Error handling
