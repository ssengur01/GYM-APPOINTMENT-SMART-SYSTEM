# Performance Optimization Design Document

## Overview

This document outlines the design for optimizing database query performance in the Sports Salon Appointment System. The optimization focuses on eliminating N+1 query problems, reducing unnecessary data loading, adding appropriate database indexes, and implementing in-memory caching for static data.

## Architecture

### Current Performance Issues

1. **N+1 Query Problems**
   - `AppointmentService.GetTrainerAvailabilityAsync`: Loops through trainers and queries database for each
   - `AppointmentService.GetRemainingWeeklyLessonsAsync`: Loads full Customer entity with Packages collection
   - `CustomerService.GetAllCustomersAsync`: Loads Packages collection for each customer

2. **Unnecessary Data Loading**
   - `AuthenticationService.AuthenticateAsync`: Loads full Tenant entity but only uses Name
   - `CustomerService`: Loads full Package entities just to check if any are active

3. **Missing Database Indexes**
   - No index on `Appointments.DateTime` for date range queries
   - No composite index on `ShiftAssignments(TrainerId, Date)`
   - No index on `Appointments.CustomerId` and `Appointments.TrainerId`

4. **Inefficient Query Patterns**
   - Loading collections when only COUNT or EXISTS is needed
   - Not using query projection for simple field access
   - Multiple round-trips when batch queries could be used

### Optimization Strategy

1. **Batch Queries**: Replace loops with single queries using `Where` with collections
2. **Query Projection**: Use `Select` to fetch only required fields
3. **Eager Loading**: Use `Include`/`ThenInclude` to load related data in one query
4. **Database Indexes**: Add indexes on frequently queried columns
5. **In-Memory Caching**: Cache static/semi-static data with expiration
6. **Aggregation Queries**: Use `Count`, `Any`, `Sum` instead of loading collections

## Components and Interfaces

### 1. Optimized AppointmentService

**Methods to Optimize:**

- `GetTrainerAvailabilityAsync(DateTime dateTime)`
  - Current: Loops through trainers, queries shift assignments and appointments for each
  - Optimized: Single query to get all shift assignments and appointments, then group in memory

- `GetRemainingWeeklyLessonsAsync(int customerId)`
  - Current: Loads Customer with Packages collection, then filters in memory
  - Optimized: Use query projection to get only package info and appointment count

- `MapToDtoAsync(Appointment entity)`
  - Current: Checks if related entities are loaded, then queries again if not
  - Optimized: Always use repository method that includes related entities

### 2. Optimized CustomerService

**Methods to Optimize:**

- `GetAllCustomersAsync()`
  - Current: Loads all customers with Packages collection
  - Optimized: Use query projection with subquery to check for active packages

- `GetCustomerByUserIdAsync(int userId)`
  - Current: Includes Packages collection
  - Optimized: Use EXISTS subquery for HasActivePackage check

### 3. Optimized AuthenticationService

**Methods to Optimize:**

- `AuthenticateAsync(string email, string password)`
  - Current: Includes full Tenant entity
  - Optimized: Use query projection to select only TenantName

### 4. Optimized AppointmentValidationService

**Methods to Optimize:**

- `ValidateWeeklyLimitAsync(int customerId, DateTime appointmentDate, bool isCompensation)`
  - Current: Loads active package with full EducationPackage entity
  - Optimized: Use query projection to get only WeeklyLessonCount

### 5. Database Index Configuration

**New Indexes to Add:**

```csharp
// In ApplicationDbContext.OnModelCreating

// Appointments indexes
modelBuilder.Entity<Appointment>()
    .HasIndex(a => a.DateTime)
    .HasDatabaseName("IX_Appointments_DateTime");

modelBuilder.Entity<Appointment>()
    .HasIndex(a => a.CustomerId)
    .HasDatabaseName("IX_Appointments_CustomerId");

modelBuilder.Entity<Appointment>()
    .HasIndex(a => a.TrainerId)
    .HasDatabaseName("IX_Appointments_TrainerId");

modelBuilder.Entity<Appointment>()
    .HasIndex(a => a.RoomId)
    .HasDatabaseName("IX_Appointments_RoomId");

modelBuilder.Entity<Appointment>()
    .HasIndex(a => new { a.DateTime, a.Status })
    .HasDatabaseName("IX_Appointments_DateTime_Status");

// ShiftAssignments composite index
modelBuilder.Entity<ShiftAssignment>()
    .HasIndex(sa => new { sa.TrainerId, sa.Date })
    .HasDatabaseName("IX_ShiftAssignments_TrainerId_Date");

// Users email index (should already exist, but ensure it's unique)
modelBuilder.Entity<User>()
    .HasIndex(u => u.Email)
    .IsUnique()
    .HasDatabaseName("IX_Users_Email");

// CustomerPackages indexes
modelBuilder.Entity<CustomerPackage>()
    .HasIndex(cp => new { cp.CustomerId, cp.IsActive, cp.EndDate })
    .HasDatabaseName("IX_CustomerPackages_CustomerId_IsActive_EndDate");
```

### 6. In-Memory Cache Service

**Interface:**

```csharp
public interface ICacheService
{
    Task<T?> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan expiration) where T : class;
    void Remove(string key);
    void RemoveByPrefix(string prefix);
}
```

**Implementation:**

```csharp
public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    
    public MemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }
    
    public async Task<T?> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan expiration) where T : class
    {
        if (_cache.TryGetValue(key, out T? cached))
        {
            return cached;
        }
        
        var value = await factory();
        if (value != null)
        {
            _cache.Set(key, value, expiration);
        }
        
        return value;
    }
    
    public void Remove(string key)
    {
        _cache.Remove(key);
    }
    
    public void RemoveByPrefix(string prefix)
    {
        // Implementation for removing cache entries by prefix
        // This requires tracking keys, which can be done with a concurrent dictionary
    }
}
```

**Cache Keys:**

- `education-packages-active`: Active education packages (5 minutes)
- `rooms-all`: All rooms (10 minutes)
- `shift-definitions-all`: All shift definitions (30 minutes)

## Data Models

No new data models are required. Existing entities remain unchanged.

## Correc
tness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system-essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

After analyzing all acceptance criteria, we found that most requirements in this performance optimization spec are implementation details rather than functional requirements. The optimizations should not change the behavior of the system - only improve performance.

However, there is one testable correctness property related to caching:

**Property 1: Cache invalidation consistency**
*For any* cached entity type (education package, room, or shift definition), when the entity is modified through the system, then immediately retrieving that entity should return the updated version, not the stale cached version.
**Validates: Requirements 7.4**

**Note on Testing Strategy:**

Since this is a performance optimization feature, the primary validation will be through:

1. **Performance Testing**: Measure query execution times before and after optimization
2. **Query Count Testing**: Verify that N+1 problems are eliminated by counting database queries
3. **Integration Testing**: Ensure all existing functionality works identically after optimization
4. **Load Testing**: Verify system handles concurrent requests efficiently

The single property-based test above ensures cache invalidation works correctly across all entity types.

## Error Handling

### Query Optimization Errors

- If eager loading fails, fall back to lazy loading (existing behavior)
- Log performance metrics for monitoring query execution times
- Handle cache failures gracefully by fetching from database

### Cache Errors

- If cache service is unavailable, bypass cache and query database directly
- Log cache misses and hits for monitoring
- Implement circuit breaker pattern if cache becomes unreliable

### Index Creation Errors

- Database migrations should validate index creation
- If index already exists, skip creation without error
- Log index creation success/failure for monitoring

## Testing Strategy

### Unit Tests

1. **Service Method Tests**
   - Test that optimized methods return same results as before
   - Verify DTOs are correctly mapped
   - Test error handling paths

2. **Repository Tests**
   - Test query projection returns correct fields
   - Test eager loading includes all required entities
   - Test batch queries return correct results

3. **Cache Service Tests**
   - Test cache hit/miss scenarios
   - Test cache expiration
   - Test cache invalidation
   - Test concurrent cache access

### Integration Tests

1. **End-to-End Query Tests**
   - Test complete workflows (e.g., create appointment with all validations)
   - Verify no regressions in functionality
   - Test with realistic data volumes

2. **Database Query Count Tests**
   - Use EF Core query logging to count queries
   - Verify batch operations use single query
   - Verify no N+1 problems remain

### Performance Tests

1. **Benchmark Tests**
   - Measure query execution time before/after optimization
   - Test with varying data volumes (10, 100, 1000 records)
   - Compare memory usage

2. **Load Tests**
   - Test concurrent user scenarios
   - Measure response times under load
   - Verify cache effectiveness under load

### Property-Based Tests

1. **Cache Invalidation Property Test**
   - Generate random entity modifications
   - Verify cache returns updated data after modification
   - Test across all cached entity types

**Testing Framework:**
- Unit Tests: xUnit
- Mocking: Moq
- Property-Based Testing: FsCheck (C# port of QuickCheck)
- Performance Testing: BenchmarkDotNet
- Integration Testing: xUnit with TestContainers for database

**Test Configuration:**
- Property-based tests should run minimum 100 iterations
- Each property test must be tagged with: `**Feature: performance-optimization, Property {number}: {property_text}**`

## Implementation Notes

### Query Optimization Best Practices

1. **Always use AsNoTracking() for read-only queries**
   - Reduces memory overhead
   - Improves query performance
   - Use for all GET operations that don't modify data

2. **Use AsSplitQuery() for collections with large data**
   - Prevents cartesian explosion in joins
   - Better for queries with multiple Include statements
   - Trade-off: Multiple queries vs. large result set

3. **Avoid Select N+1 in LINQ**
   - Never use `.ToList()` followed by `.Select()` with async operations
   - Use `SelectMany` or `Join` for related data

4. **Use compiled queries for frequently executed queries**
   - EF Core can compile LINQ queries for reuse
   - Reduces query compilation overhead

### Cache Implementation Best Practices

1. **Cache Key Naming Convention**
   - Use format: `{entity-type}-{operation}-{parameters}`
   - Example: `education-packages-active`, `room-by-id-5`

2. **Cache Expiration Strategy**
   - Static data (shift definitions): 30 minutes
   - Semi-static data (rooms, packages): 5-10 minutes
   - Dynamic data (appointments): No caching

3. **Cache Invalidation Strategy**
   - Invalidate on write operations (Create, Update, Delete)
   - Use cache key prefixes for bulk invalidation
   - Consider using cache tags for complex invalidation

### Database Index Best Practices

1. **Index Selection Criteria**
   - Index columns used in WHERE clauses
   - Index columns used in JOIN conditions
   - Index columns used in ORDER BY clauses
   - Consider composite indexes for multi-column filters

2. **Index Maintenance**
   - Monitor index usage with database statistics
   - Remove unused indexes (they slow down writes)
   - Rebuild fragmented indexes periodically

3. **Index Trade-offs**
   - Indexes speed up reads but slow down writes
   - Each index consumes disk space
   - Too many indexes can hurt performance

## Migration Strategy

### Phase 1: Add Database Indexes
- Create migration for new indexes
- Apply to development environment first
- Monitor query performance improvements
- Apply to production during low-traffic window

### Phase 2: Optimize Repository Queries
- Update repository methods with eager loading
- Add query projection where beneficial
- Deploy and monitor for regressions

### Phase 3: Optimize Service Layer
- Refactor service methods to use batch queries
- Replace loops with single queries
- Deploy and monitor performance

### Phase 4: Implement Caching
- Add cache service implementation
- Integrate caching into services
- Monitor cache hit rates
- Tune cache expiration times based on metrics

### Rollback Plan

If performance degrades or bugs are introduced:
1. Revert service layer changes (Phase 3)
2. Revert repository changes (Phase 2)
3. Keep database indexes (Phase 1) - they don't cause regressions
4. Disable caching (Phase 4) by removing cache service registration

## Performance Metrics

### Key Performance Indicators (KPIs)

1. **Query Execution Time**
   - Target: < 100ms for simple queries
   - Target: < 500ms for complex queries with joins
   - Measure: Average, P95, P99

2. **Database Query Count**
   - Target: Eliminate all N+1 patterns
   - Target: < 5 queries per API request
   - Measure: Count queries per endpoint

3. **API Response Time**
   - Target: < 200ms for GET requests
   - Target: < 500ms for POST/PUT requests
   - Measure: Average, P95, P99

4. **Cache Hit Rate**
   - Target: > 80% for cached entities
   - Measure: (Cache Hits / Total Requests) * 100

5. **Memory Usage**
   - Target: < 500MB for cache
   - Monitor: Cache size and eviction rate

### Monitoring

- Use Application Insights or similar APM tool
- Log slow queries (> 1 second)
- Track cache hit/miss rates
- Monitor database connection pool usage
- Alert on performance degradation

## Success Criteria

The optimization is successful when:

1. ✅ All N+1 query problems are eliminated
2. ✅ Database query count reduced by > 50% for list operations
3. ✅ API response times improved by > 30%
4. ✅ No functional regressions (all tests pass)
5. ✅ Cache hit rate > 80% for static data
6. ✅ Memory usage remains acceptable (< 500MB for cache)
7. ✅ All existing functionality works identically
