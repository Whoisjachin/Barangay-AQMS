-- ============================================================
-- BrgyAQMS Full Schema — Clean Version
-- Author  : RV Jachin P. Canoy
-- Updated : 2026 (Resident Portal + Queue Links)
-- USE     : Fresh install / new PC only.
--           If DB already exists with data → run MASTER_SETUP
--           Step 2 instead.
-- ============================================================

DROP DATABASE IF EXISTS brgy_aqms;
CREATE DATABASE IF NOT EXISTS brgy_aqms
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;
USE brgy_aqms;

-- ── 1. Barangays ───────────────────────────────────────────
CREATE TABLE IF NOT EXISTS barangays (
    barangay_id  INT PRIMARY KEY AUTO_INCREMENT,
    name         VARCHAR(100) NOT NULL,
    municipality VARCHAR(100) DEFAULT 'Minglanilla',
    province     VARCHAR(100) DEFAULT 'Cebu'
) ENGINE=InnoDB;

-- ── 2. Services ────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS services (
    service_id   INT PRIMARY KEY AUTO_INCREMENT,
    service_name VARCHAR(100) NOT NULL,
    fee          DECIMAL(10,2) DEFAULT 0.00
) ENGINE=InnoDB;

-- ── 3. Users ───────────────────────────────────────────────
-- Roles  : Admin | Staff | Resident
-- Note   : resident_id FK added after residents table exists
CREATE TABLE IF NOT EXISTS users (
    user_id       INT PRIMARY KEY AUTO_INCREMENT,
    username      VARCHAR(50) UNIQUE NOT NULL,
    password_hash VARCHAR(64) NOT NULL,
    role          ENUM('Admin','Staff','Resident') NOT NULL,
    barangay_id   INT NULL,
    resident_id   INT NULL,
    is_active     TINYINT(1) NOT NULL DEFAULT 1,
    created_at    DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_users_barangay FOREIGN KEY (barangay_id)
        REFERENCES barangays(barangay_id) ON DELETE SET NULL,
    INDEX idx_users_barangay_id (barangay_id)
) ENGINE=InnoDB;

-- ── 4. Residents ───────────────────────────────────────────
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

-- FK from users.resident_id → residents (added after residents)
ALTER TABLE users
    ADD CONSTRAINT fk_users_resident
        FOREIGN KEY (resident_id)
        REFERENCES residents(resident_id)
        ON DELETE SET NULL ON UPDATE CASCADE;

-- ── 5. Appointments ────────────────────────────────────────
-- booking_type : WalkIn (staff-created) | Online (resident portal)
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
    CONSTRAINT fk_appointments_service  FOREIGN KEY (service_id)
        REFERENCES services(service_id)  ON DELETE SET NULL,
    CONSTRAINT fk_appointments_barangay FOREIGN KEY (barangay_id)
        REFERENCES barangays(barangay_id) ON DELETE RESTRICT,
    INDEX idx_appointments_date     (date),
    INDEX idx_appointments_resident (resident_id)
) ENGINE=InnoDB;

-- ── 6. Queue ───────────────────────────────────────────────
-- One row per barangay per day. current_number resets each day.
CREATE TABLE IF NOT EXISTS queue (
    queue_id       INT PRIMARY KEY AUTO_INCREMENT,
    barangay_id    INT NOT NULL,
    date           DATE NOT NULL,
    current_number INT DEFAULT 0,
    appointment_id INT NULL,
    status         VARCHAR(20) NULL,
    UNIQUE KEY uq_barangay_date (barangay_id, date),
    CONSTRAINT fk_queue_barangay    FOREIGN KEY (barangay_id)
        REFERENCES barangays(barangay_id)       ON DELETE CASCADE,
    CONSTRAINT fk_queue_appointment FOREIGN KEY (appointment_id)
        REFERENCES appointments(appointment_id) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB;

-- ── 7. Queue Log ───────────────────────────────────────────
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

-- ── 8. Transactions ────────────────────────────────────────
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
    CONSTRAINT fk_trans_resident  FOREIGN KEY (resident_id)  REFERENCES residents(resident_id)    ON DELETE RESTRICT,
    CONSTRAINT fk_trans_service   FOREIGN KEY (service_id)   REFERENCES services(service_id)      ON DELETE RESTRICT,
    CONSTRAINT fk_trans_barangay  FOREIGN KEY (barangay_id)  REFERENCES barangays(barangay_id)    ON DELETE RESTRICT,
    CONSTRAINT fk_trans_processed FOREIGN KEY (processed_by) REFERENCES users(user_id)            ON DELETE SET NULL,
    CONSTRAINT fk_trans_queue     FOREIGN KEY (queue_id)     REFERENCES queue(queue_id)           ON DELETE SET NULL,
    CONSTRAINT fk_trans_queue_log FOREIGN KEY (queue_log_id) REFERENCES queue_log(log_id)         ON DELETE SET NULL,
    INDEX idx_transactions_date         (date),
    INDEX idx_transactions_status       (status),
    INDEX idx_transactions_processed_by (processed_by)
) ENGINE=InnoDB;

-- ── 9. System Logs ─────────────────────────────────────────
CREATE TABLE IF NOT EXISTS logs (
    log_id    INT PRIMARY KEY AUTO_INCREMENT,
    user_id   INT NULL,
    action    VARCHAR(200) NOT NULL,
    details   TEXT,
    timestamp DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_logs_user FOREIGN KEY (user_id)
        REFERENCES users(user_id) ON DELETE SET NULL
) ENGINE=InnoDB;

-- ── 10. Trigger — block admin deletion ─────────────────────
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

-- ── 11. View — staff accounts summary ──────────────────────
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

-- ── 12. Seed Data ──────────────────────────────────────────

INSERT INTO barangays (name) VALUES
('Cadulawan'),('Calajo-an'),('Camp 7'),('Camp 8'),('Cuanos'),
('Guindarahan'),('Linao-Lipata'),('Manduang'),('Pakigne'),
('Poblacion Ward I'),('Poblacion Ward II'),('Poblacion Ward III'),
('Poblacion Ward IV'),('Tubod'),('Tulay'),('Tunghaan'),
('Tungkil'),('Tungkop'),('Vito');

INSERT INTO services (service_name, fee) VALUES
('Barangay Clearance',       50.00),
('Certificate of Residency',  0.00),
('Certificate of Indigency',  0.00),
('Business Permit',          500.00),
('Barangay ID',               50.00),
('Blotter Report',           100.00),
('Community Tax Certificate', 75.00);

-- Default accounts (change passwords after first login)
-- admin : admin123
-- staff : staff123
INSERT INTO users (username, password_hash, role, barangay_id, is_active) VALUES
('admin', MD5('admin123'), 'Admin', NULL, 1),
('staff', MD5('staff123'), 'Staff', 1,    1);

-- ── 13. Verify ─────────────────────────────────────────────
SELECT
    (SELECT COUNT(*) FROM barangays)    AS barangays,
    (SELECT COUNT(*) FROM services)     AS services,
    (SELECT COUNT(*) FROM users)        AS users,
    (SELECT COUNT(*) FROM residents)    AS residents,
    (SELECT COUNT(*) FROM appointments) AS appointments,
    (SELECT COUNT(*) FROM transactions) AS transactions;