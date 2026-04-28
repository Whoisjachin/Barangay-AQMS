-- Migration: add service_id to appointments
-- Run this on your MySQL server for the BrgyAQMS database.
-- Adds service_id column (nullable) and optional FK to services.

ALTER TABLE appointments
  ADD COLUMN IF NOT EXISTS service_id INT NULL;

-- Optionally add a foreign key if you have a services table and use InnoDB
-- Uncomment and run if appropriate:
-- ALTER TABLE appointments
--   ADD CONSTRAINT fk_appointments_service
--   FOREIGN KEY (service_id) REFERENCES services(service_id)
--   ON DELETE SET NULL ON UPDATE CASCADE;

-- If you want existing appointments to default to a specific service, you can update them here.
-- Example: set to NULL (no-op) or to a default service id 1
-- UPDATE appointments SET service_id = NULL WHERE service_id IS NULL;

SELECT 'Migration complete: added service_id to appointments' AS msg;
