USE brgy_aqms;

-- Clear the stuck queue entries from today
UPDATE queue_log SET status = 'Served' WHERE date = CURDATE();

-- Reset stuck appointments back to Pending so you can re-check-in
UPDATE appointments SET status = 'Pending' WHERE date = CURDATE() AND status = 'CheckedIn';

-- RESET QUUEUE 
UPDATE queue SET current_number = 1 WHERE date = CURDATE();