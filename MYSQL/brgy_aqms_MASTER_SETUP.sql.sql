-- ============================================================
-- BrgyAQMS — MASTER SETUP FILE
-- Author : RV Jachin P. Canoy
-- HOW TO USE:
--   1. Open MySQL Workbench
--   2. Open this file
--   3. Run the file ONCE (Ctrl+Shift+Enter or click the lightning bolt)
--   4. Done. Start your project.
--
-- WARNING: Step 1 (FRESH SETUP) drops and recreates the database.
--          Skip to Step 2 if your DB already exists and has data.
-- ============================================================


-- ============================================================
-- STEP 1 — FRESH DATABASE SETUP
-- (Skip this block if DB already exists and you have data)
-- ============================================================

DROP DATABASE IF EXISTS brgy_aqms;
CREATE DATABASE IF NOT EXISTS brgy_aqms CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE brgy_aqms;

-- ── Lookup Tables ──────────────────────────────────────────

CREATE TABLE IF NOT EXISTS barangays (
    barangay_id  INT PRIMARY KEY AUTO_INCREMENT,
    name         VARCHAR(100) NOT NULL,
    municipality VARCHAR(100) DEFAULT 'Minglanilla',
    province     VARCHAR(100) DEFAULT 'Cebu'
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS services (
    service_id   INT PRIMARY KEY AUTO_INCREMENT,
    service_name VARCHAR(100) NOT NULL,
    fee          DECIMAL(10,2) DEFAULT 0.00
) ENGINE=InnoDB;

-- ── Users ──────────────────────────────────────────────────
-- Includes: Resident role + resident_id FK (portal feature)

CREATE TABLE IF NOT EXISTS users (
    user_id       INT PRIMARY KEY AUTO_INCREMENT,
    username      VARCHAR(50) UNIQUE NOT NULL,
    password_hash VARCHAR(64) NOT NULL,
    role          ENUM('Admin','Staff','Resident') NOT NULL,
    barangay_id   INT NULL,
    resident_id   INT NULL,
    is_active     TINYINT DEFAULT 1,
    created_at    DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_users_barangay FOREIGN KEY (barangay_id)
        REFERENCES barangays(barangay_id) ON DELETE SET NULL,
    INDEX idx_users_barangay_id (barangay_id)
) ENGINE=InnoDB;

-- ── Residents ──────────────────────────────────────────────

CREATE TABLE IF NOT EXISTS residents (
    resident_id INT PRIMARY KEY AUTO_INCREMENT,
    barangay_id INT NOT NULL,
    name        VARCHAR(100) NOT NULL,
    address     VARCHAR(200),
    contact     VARCHAR(50),
    created_at  DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_residents_barangay FOREIGN KEY (barangay_id)
        REFERENCES barangays(barangay_id) ON DELETE RESTRICT,
    INDEX idx_residents_barangay_id (barangay_id)
) ENGINE=InnoDB;

-- ── Add FK from users.resident_id → residents after residents exists ──

ALTER TABLE users
    ADD CONSTRAINT fk_users_resident
        FOREIGN KEY (resident_id) REFERENCES residents(resident_id)
        ON DELETE SET NULL ON UPDATE CASCADE;

-- ── Appointments ───────────────────────────────────────────
-- Includes: booking_type (WalkIn/Online) for resident portal

CREATE TABLE IF NOT EXISTS appointments (
    appointment_id INT PRIMARY KEY AUTO_INCREMENT,
    resident_id    INT NOT NULL,
    service_id     INT DEFAULT NULL,
    barangay_id    INT NOT NULL,
    date           DATE NOT NULL,
    time           TIME NOT NULL,
    status         ENUM('Pending','CheckedIn','Completed','Cancelled') DEFAULT 'Pending',
    notes          TEXT,
    booking_type   ENUM('WalkIn','Online') NOT NULL DEFAULT 'WalkIn',
    created_at     DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_appointments_resident FOREIGN KEY (resident_id)
        REFERENCES residents(resident_id) ON DELETE RESTRICT,
    CONSTRAINT fk_appointments_service FOREIGN KEY (service_id)
        REFERENCES services(service_id) ON DELETE SET NULL,
    CONSTRAINT fk_appointments_barangay FOREIGN KEY (barangay_id)
        REFERENCES barangays(barangay_id) ON DELETE RESTRICT,
    INDEX idx_appointments_date (date),
    INDEX idx_appointments_resident (resident_id)
) ENGINE=InnoDB;

-- ── Queue ──────────────────────────────────────────────────

CREATE TABLE IF NOT EXISTS queue (
    queue_id       INT PRIMARY KEY AUTO_INCREMENT,
    barangay_id    INT NOT NULL,
    date           DATE NOT NULL,
    current_number INT DEFAULT 0,
    appointment_id INT NULL,
    status         VARCHAR(20) NULL,
    UNIQUE KEY uq_barangay_date (barangay_id, date),
    CONSTRAINT fk_queue_barangay FOREIGN KEY (barangay_id)
        REFERENCES barangays(barangay_id) ON DELETE CASCADE,
    CONSTRAINT fk_queue_appointment FOREIGN KEY (appointment_id)
        REFERENCES appointments(appointment_id) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS queue_log (
    log_id         INT PRIMARY KEY AUTO_INCREMENT,
    appointment_id INT NULL,
    status         VARCHAR(20) NULL,
    barangay_id    INT NOT NULL,
    queue_number   INT NOT NULL,
    date           DATE NOT NULL,
    served_at      DATETIME DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_queue_log_date (date),
    CONSTRAINT fk_queue_log_appointment FOREIGN KEY (appointment_id)
        REFERENCES appointments(appointment_id) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB;

-- ── Transactions ───────────────────────────────────────────

CREATE TABLE IF NOT EXISTS transactions (
    transaction_id INT PRIMARY KEY AUTO_INCREMENT,
    resident_id    INT NOT NULL,
    service_id     INT NOT NULL,
    barangay_id    INT NOT NULL,
    date           DATETIME NOT NULL,
    status         ENUM('Pending','Released','Paid','Rejected') DEFAULT 'Pending',
    queue_id       INT NULL,
    queue_log_id   INT NULL,
    amount         DECIMAL(10,2) DEFAULT 0.00,
    processed_by   INT NULL,
    created_at     DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_transactions_resident    FOREIGN KEY (resident_id)  REFERENCES residents(resident_id)    ON DELETE RESTRICT,
    CONSTRAINT fk_transactions_service     FOREIGN KEY (service_id)   REFERENCES services(service_id)     ON DELETE RESTRICT,
    CONSTRAINT fk_transactions_barangay    FOREIGN KEY (barangay_id)  REFERENCES barangays(barangay_id)   ON DELETE RESTRICT,
    CONSTRAINT fk_transactions_processed   FOREIGN KEY (processed_by) REFERENCES users(user_id)           ON DELETE SET NULL,
    CONSTRAINT fk_transactions_queue       FOREIGN KEY (queue_id)     REFERENCES queue(queue_id)          ON DELETE SET NULL,
    CONSTRAINT fk_transactions_queue_log   FOREIGN KEY (queue_log_id) REFERENCES queue_log(log_id)        ON DELETE SET NULL,
    INDEX idx_transactions_date   (date),
    INDEX idx_transactions_status (status),
    INDEX idx_transactions_processed_by (processed_by)
) ENGINE=InnoDB;

-- ── System Logs ────────────────────────────────────────────

CREATE TABLE IF NOT EXISTS logs (
    log_id    INT PRIMARY KEY AUTO_INCREMENT,
    user_id   INT NULL,
    action    VARCHAR(200) NOT NULL,
    details   TEXT,
    timestamp DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_logs_user FOREIGN KEY (user_id)
        REFERENCES users(user_id) ON DELETE SET NULL
) ENGINE=InnoDB;

-- ── Seed Data ──────────────────────────────────────────────

INSERT INTO barangays (name) VALUES
('Cadulawan'),('Calajo-an'),('Camp 7'),('Camp 8'),('Cuanos'),
('Guindarahan'),('Linao-Lipata'),('Manduang'),('Pakigne'),
('Poblacion Ward I'),('Poblacion Ward II'),('Poblacion Ward III'),
('Poblacion Ward IV'),('Tubod'),('Tulay'),('Tunghaan'),
('Tungkil'),('Tungkop'),('Vito');

INSERT INTO services (service_name, fee) VALUES
('Barangay Clearance',50.00),
('Certificate of Residency',0.00),
('Certificate of Indigency',0.00),
('Business Permit',500.00),
('Barangay ID',50.00),
('Blotter Report',100.00),
('Community Tax Certificate',75.00);

-- admin password : admin123
-- staff password : staff123
INSERT INTO users (username, password_hash, role, barangay_id, is_active) VALUES
('admin', MD5('admin123'), 'Admin', NULL, 1),
('staff', MD5('staff123'), 'Staff', 1,    1);

-- ── Triggers ───────────────────────────────────────────────

DROP TRIGGER IF EXISTS trg_block_admin_delete;
DELIMITER $$
CREATE TRIGGER trg_block_admin_delete
BEFORE DELETE ON users
FOR EACH ROW
BEGIN
    IF OLD.role = 'Admin' THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Cannot delete the Admin account.';
    END IF;
END$$
DELIMITER ;

-- ── Useful View ────────────────────────────────────────────

CREATE OR REPLACE VIEW vw_staff_accounts AS
SELECT
    u.user_id,
    u.username,
    u.role,
    b.name AS barangay_name,
    u.is_active,
    COUNT(t.transaction_id) AS transaction_count
FROM users u
LEFT JOIN barangays    b ON u.barangay_id = b.barangay_id
LEFT JOIN transactions t ON t.processed_by = u.user_id
GROUP BY u.user_id, u.username, u.role, b.name, u.is_active;


-- ============================================================
-- STEP 2 — PATCH ONLY (run this if DB already exists)
-- Safe to run on existing database — uses IF NOT EXISTS / 
-- MODIFY COLUMN — will not destroy your data.
-- ============================================================

-- USE brgy_aqms;  -- uncomment if running patch standalone

-- Add Resident role if not already there
ALTER TABLE users
    MODIFY COLUMN role ENUM('Admin','Staff','Resident') NOT NULL;

-- Add resident_id column to users if missing
ALTER TABLE users
    ADD COLUMN IF NOT EXISTS resident_id INT NULL AFTER barangay_id;

-- Add FK for resident_id if missing
SET @fk := (SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE
    WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'users'
    AND COLUMN_NAME = 'resident_id' AND REFERENCED_TABLE_NAME = 'residents');
SET @sql := IF(@fk = 0,
    'ALTER TABLE users ADD CONSTRAINT fk_users_resident FOREIGN KEY (resident_id) REFERENCES residents(resident_id) ON DELETE SET NULL ON UPDATE CASCADE',
    'SELECT 1');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- Add booking_type to appointments if missing
ALTER TABLE appointments
    ADD COLUMN IF NOT EXISTS booking_type ENUM('WalkIn','Online') NOT NULL DEFAULT 'WalkIn';

-- Add CheckedIn to appointments.status if missing
ALTER TABLE appointments
    MODIFY COLUMN status ENUM('Pending','CheckedIn','Completed','Cancelled') DEFAULT 'Pending';

-- Add index for resident portal queries
CREATE INDEX IF NOT EXISTS idx_appointments_resident ON appointments(resident_id);

-- Add appointment_id to queue if missing
ALTER TABLE queue ADD COLUMN IF NOT EXISTS appointment_id INT NULL;
ALTER TABLE queue ADD COLUMN IF NOT EXISTS status VARCHAR(20) NULL;

-- Add appointment_id + status to queue_log if missing
ALTER TABLE queue_log ADD COLUMN IF NOT EXISTS appointment_id INT NULL;
ALTER TABLE queue_log ADD COLUMN IF NOT EXISTS status VARCHAR(20) NULL;

-- Add queue_id + queue_log_id to transactions if missing
ALTER TABLE transactions ADD COLUMN IF NOT EXISTS queue_id INT NULL;
ALTER TABLE transactions ADD COLUMN IF NOT EXISTS queue_log_id INT NULL;

-- Add processed_by index if missing
ALTER TABLE transactions
    ADD INDEX IF NOT EXISTS idx_transactions_processed_by (processed_by);


-- ============================================================
-- STEP 3 — VERIFY (always run this last to confirm everything)
-- ============================================================

SELECT '=== TABLE COUNTS ===' AS info;
SELECT
    (SELECT COUNT(*) FROM barangays)    AS barangays,
    (SELECT COUNT(*) FROM services)     AS services,
    (SELECT COUNT(*) FROM users)        AS users,
    (SELECT COUNT(*) FROM residents)    AS residents,
    (SELECT COUNT(*) FROM appointments) AS appointments,
    (SELECT COUNT(*) FROM transactions) AS transactions;

SELECT '=== USERS ===' AS info;
SELECT username, role, barangay_id, resident_id, is_active FROM users;

SELECT '=== COLUMN CHECK: users.resident_id ===' AS info;
SELECT COLUMN_NAME, COLUMN_TYPE, IS_NULLABLE
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = 'brgy_aqms'
  AND TABLE_NAME = 'users'
  AND COLUMN_NAME IN ('role','resident_id');

SELECT '=== COLUMN CHECK: appointments.booking_type ===' AS info;
SELECT COLUMN_NAME, COLUMN_TYPE
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = 'brgy_aqms'
  AND TABLE_NAME = 'appointments'
  AND COLUMN_NAME = 'booking_type';