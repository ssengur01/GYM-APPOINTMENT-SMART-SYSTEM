-- Fix appointments that are marked as both IsOfficialHolidayAppointment and IsHolidayWork
-- Official holiday appointments should only have IsOfficialHolidayAppointment = 1
-- Regular holiday appointments should only have IsHolidayWork = 1

-- Update appointments where both flags are true
-- Set IsHolidayWork to 0 for official holiday appointments
UPDATE Appointments
SET IsHolidayWork = 0
WHERE IsOfficialHolidayAppointment = 1 
  AND IsHolidayWork = 1;

-- Verify the fix
SELECT 
    Id,
    DateTime,
    TrainerId,
    IsHolidayWork,
    IsOfficialHolidayAppointment,
    Status
FROM Appointments
WHERE IsOfficialHolidayAppointment = 1
ORDER BY DateTime;
