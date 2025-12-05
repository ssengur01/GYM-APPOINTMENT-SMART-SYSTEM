-- Mark scheduled appointments in November 2025 as completed for Trainer 2
UPDATE Appointments
SET Status = 1  -- Completed
WHERE TrainerId = 2
  AND DateTime >= '2025-11-01'
  AND DateTime < '2025-12-01'
  AND Status = 0  -- Scheduled
  AND DateTime < GETDATE();  -- Only past appointments

-- Show the updated appointments
SELECT 
    Id,
    TrainerId,
    CustomerId,
    DateTime,
    Status,
    CASE Status
        WHEN 0 THEN 'Scheduled'
        WHEN 1 THEN 'Completed'
        WHEN 2 THEN 'Cancelled'
        WHEN 3 THEN 'NoShow'
    END AS StatusName
FROM Appointments
WHERE TrainerId = 2
  AND DateTime >= '2025-11-01'
  AND DateTime < '2025-12-01'
ORDER BY DateTime DESC;
