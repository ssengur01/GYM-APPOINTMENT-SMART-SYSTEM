# Database Migration Instructions - Compensation Indexes

## Overview
Task 15 has been completed. New database indexes have been added to optimize performance for the compensation credit system.

## Changes Made

### 1. Migration File Created
**File:** `src/SporSalonuRandevuSistemi.Infrastructure/Migrations/20251127130000_AddCompensationIndexes.cs`

This migration adds two new indexes:
- `IX_CompensationCredits_TenantId` - For tenant-based queries
- `IX_Appointments_Status_DateTime` - For cancellation reports

### 2. DbContext Updated
**File:** `src/SporSalonuRandevuSistemi.Infrastructure/Data/ApplicationDbContext.cs`

The ApplicationDbContext has been updated to explicitly define these indexes in the model configuration, ensuring they are properly documented and maintained.

### 3. Documentation Created
**File:** `src/SporSalonuRandevuSistemi.Infrastructure/Migrations/INDEX_PERFORMANCE_NOTES.md`

Comprehensive documentation explaining:
- Purpose of each index
- Performance benefits
- Query examples
- Testing recommendations

## How to Apply the Migration

### Option 1: Using EF Core CLI (Recommended when API is stopped)

1. Stop the running API server
2. Run the migration:
```bash
dotnet ef database update --project src/SporSalonuRandevuSistemi.Infrastructure --startup-project src/SporSalonuRandevuSistemi.API
```

### Option 2: Automatic Application on Startup

The migration will be automatically applied when the API starts if you have automatic migrations enabled in your Program.cs.

### Option 3: Manual SQL Execution (If needed)

If you prefer to apply the indexes manually, execute this SQL:

```sql
-- Add index on CompensationCredits(TenantId)
CREATE INDEX IX_CompensationCredits_TenantId 
ON CompensationCredits(TenantId);

-- Add index on Appointments(Status, DateTime)
CREATE INDEX IX_Appointments_Status_DateTime 
ON Appointments(Status, DateTime);
```

## Verification

After applying the migration, verify the indexes were created:

```sql
-- Check CompensationCredits indexes
SELECT name, type_desc 
FROM sys.indexes 
WHERE object_id = OBJECT_ID('CompensationCredits');

-- Check Appointments indexes
SELECT name, type_desc 
FROM sys.indexes 
WHERE object_id = OBJECT_ID('Appointments');
```

## Performance Testing

To verify the performance improvements:

1. **Before testing:** Ensure you have sufficient test data
   - At least 1000+ appointments with various statuses
   - At least 500+ compensation credits

2. **Test Query 1 - Cancellation Reports:**
```sql
SET STATISTICS TIME ON;
SELECT * FROM Appointments 
WHERE Status = 2 -- Cancelled
AND DateTime BETWEEN '2024-01-01' AND '2024-12-31';
SET STATISTICS TIME OFF;
```

3. **Test Query 2 - Tenant Credits:**
```sql
SET STATISTICS TIME ON;
SELECT * FROM CompensationCredits 
WHERE TenantId = 1;
SET STATISTICS TIME OFF;
```

4. **Check Index Usage:**
```sql
SELECT 
    i.name AS IndexName,
    s.user_seeks,
    s.user_scans,
    s.user_lookups,
    s.user_updates
FROM sys.indexes i
INNER JOIN sys.dm_db_index_usage_stats s 
    ON i.object_id = s.object_id AND i.index_id = s.index_id
WHERE i.object_id = OBJECT_ID('CompensationCredits')
   OR i.object_id = OBJECT_ID('Appointments');
```

## Expected Performance Improvements

Based on the design document and typical index performance gains:

- **Cancellation report queries:** 50-80% faster
- **Active credit lookups:** 60-90% faster  
- **Tenant-based queries:** 40-70% faster

## Rollback (If Needed)

If you need to rollback this migration:

```bash
dotnet ef database update 20251127120000_AddCompensationSettingsToTenant --project src/SporSalonuRandevuSistemi.Infrastructure --startup-project src/SporSalonuRandevuSistemi.API
```

Or manually drop the indexes:

```sql
DROP INDEX IX_CompensationCredits_TenantId ON CompensationCredits;
DROP INDEX IX_Appointments_Status_DateTime ON Appointments;
```

## Notes

- The API is currently running (process 33256), so you'll need to stop it before running EF migrations
- These indexes are non-breaking changes and can be applied to production with minimal downtime
- The indexes will be automatically maintained by SQL Server
- Monitor index fragmentation over time and rebuild if necessary

## Next Steps

After applying this migration, you can proceed with:
- Task 16: Frontend loading states and error handling
- Task 17: Frontend responsive design
- Task 18: Final checkpoint
