# Database Index Performance Notes

## Compensation System Indexes (Migration: 20251127130000_AddCompensationIndexes)

### 1. IX_CompensationCredits_TenantId
**Purpose:** Optimize tenant-based compensation credit queries

**Benefits:**
- Faster retrieval of all compensation credits for a specific tenant
- Improves multi-tenant isolation performance
- Essential for tenant-scoped reporting and analytics

**Query Examples:**
```sql
-- Get all compensation credits for a tenant
SELECT * FROM CompensationCredits WHERE TenantId = @tenantId;

-- Get compensation statistics by tenant
SELECT TenantId, COUNT(*), SUM(CASE WHEN IsUsed = 1 THEN 1 ELSE 0 END) as UsedCount
FROM CompensationCredits
GROUP BY TenantId;
```

### 2. IX_Appointments_Status_DateTime
**Purpose:** Optimize cancellation reports and status-based appointment queries

**Benefits:**
- Significantly faster queries filtering by appointment status (e.g., Cancelled, Scheduled)
- Improves performance of date-range queries within a specific status
- Essential for cancellation reports and compensation credit tracking

**Query Examples:**
```sql
-- Get all cancelled appointments in a date range
SELECT * FROM Appointments 
WHERE Status = 'Cancelled' 
AND DateTime BETWEEN @startDate AND @endDate;

-- Get scheduled appointments for today
SELECT * FROM Appointments 
WHERE Status = 'Scheduled' 
AND DateTime >= @today AND DateTime < @tomorrow;
```

**Note:** This index complements the existing `IX_Appointments_DateTime_Status` index. 
The column order matters:
- `IX_Appointments_DateTime_Status` is optimal for: "appointments on a date with any status"
- `IX_Appointments_Status_DateTime` is optimal for: "appointments with a status in a date range"

### 3. IX_CompensationCredits_CustomerId_IsUsed_ExpiresAt (Already Exists)
**Purpose:** Optimize active compensation credit queries

**Benefits:**
- Fast retrieval of active (unused, non-expired) credits for a customer
- Supports efficient filtering and sorting by expiration date
- Critical for compensation appointment creation flow

**Query Examples:**
```sql
-- Get active compensation credits for a customer
SELECT * FROM CompensationCredits 
WHERE CustomerId = @customerId 
AND IsUsed = 0 
AND ExpiresAt > GETDATE();

-- Check if customer has available credits
SELECT COUNT(*) FROM CompensationCredits 
WHERE CustomerId = @customerId 
AND IsUsed = 0 
AND ExpiresAt > GETDATE();
```

## Performance Testing Recommendations

1. **Before Migration:**
   - Run EXPLAIN/EXECUTION PLAN on key queries
   - Measure query execution time for cancellation reports
   - Measure query execution time for active credit lookups

2. **After Migration:**
   - Re-run EXPLAIN/EXECUTION PLAN to verify index usage
   - Compare query execution times
   - Monitor index fragmentation over time

3. **Expected Improvements:**
   - Cancellation report queries: 50-80% faster
   - Active credit lookups: 60-90% faster
   - Tenant-based queries: 40-70% faster

## Maintenance Notes

- These indexes will be automatically maintained by SQL Server
- Consider rebuilding indexes if fragmentation exceeds 30%
- Monitor index usage with DMVs (sys.dm_db_index_usage_stats)
- Review and update statistics regularly for optimal query plans
