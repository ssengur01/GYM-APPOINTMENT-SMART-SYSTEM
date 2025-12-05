# Implementation Plan

- [x] 1. Add database indexes for query optimization




  - Create EF Core migration to add indexes on frequently queried columns
  - Add index on `Appointments.DateTime`
  - Add index on `Appointments.CustomerId`
  - Add index on `Appointments.TrainerId`
  - Add index on `Appointments.RoomId`
  - Add composite index on `Appointments(DateTime, Status)`
  - Add composite index on `ShiftAssignments(TrainerId, Date)`
  - Add composite index on `CustomerPackages(CustomerId, IsActive, EndDate)`
  - Ensure unique index exists on `Users.Email`
  - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5_

- [x] 2. Implement in-memory cache service








  - Create `ICacheService` interface with GetOrSetAsync, Remove, and RemoveByPrefix methods
  - Implement `MemoryCacheService` using `IMemoryCache`
  - Register cache service in dependency injection
  - _Requirements: 7.1, 7.2, 7.3, 7.4_

- [ ]* 2.1 Write property test for cache invalidation
  - **Property 1: Cache invalidation consistency**
  - **Validates: Requirements 7.4**

- [x] 3. Optimize AppointmentService query patterns





  - Refactor `GetTrainerAvailabilityAsync` to use single batch query for all trainers
  - Optimize `GetRemainingWeeklyLessonsAsync` to use query projection
  - Update `MapToDtoAsync` to always use repository method with includes
  - Add `AsNoTracking()` to all read-only queries
  - _Requirements: 1.1, 1.2, 1.3, 1.4_

- [ ]* 3.1 Write unit tests for optimized AppointmentService methods
  - Test `GetTrainerAvailabilityAsync` returns correct availability
  - Test `GetRemainingWeeklyLessonsAsync` calculates correctly
  - Test `MapToDtoAsync` includes all related entities
  - _Requirements: 1.1, 1.2, 1.3_

- [x] 4. Optimize CustomerService query patterns





  - Refactor `GetAllCustomersAsync` to use query projection for active package check
  - Optimize `GetCustomerByUserIdAsync` to use EXISTS subquery
  - Add `AsNoTracking()` to read-only queries
  - _Requirements: 2.1, 2.2, 2.3_

- [ ]* 4.1 Write unit tests for optimized CustomerService methods
  - Test `GetAllCustomersAsync` returns correct HasActivePackage flag
  - Test `GetCustomerByUserIdAsync` returns correct data
  - Verify query projection works correctly
  - _Requirements: 2.1, 2.2, 2.3_

- [x] 5. Optimize AuthenticationService query patterns





  - Refactor `AuthenticateAsync` to use query projection for TenantName
  - Remove unnecessary Include of full Tenant entity
  - Add `AsNoTracking()` to authentication query
  - _Requirements: 3.1, 3.2, 3.3_

- [ ]* 5.1 Write unit tests for optimized AuthenticationService
  - Test authentication returns correct token with TenantName
  - Verify query projection works correctly
  - Test authentication performance
  - _Requirements: 3.1, 3.2_

- [x] 6. Optimize AppointmentValidationService query patterns




  - Refactor `ValidateWeeklyLimitAsync` to use query projection for WeeklyLessonCount
  - Ensure all validation methods use efficient queries
  - Add `AsNoTracking()` to validation queries
  - _Requirements: 4.1, 4.2, 4.3, 4.4_

- [ ]* 6.1 Write unit tests for optimized validation methods
  - Test `ValidateWeeklyLimitAsync` works correctly
  - Test all validation methods return correct results
  - Verify query optimization doesn't break validation logic
  - _Requirements: 4.1, 4.2, 4.3, 4.4_

- [x] 7. Optimize repository query patterns





  - Update `AppointmentRepository` to use `AsNoTracking()` for read queries
  - Update `CustomerRepository` to use `AsNoTracking()` for read queries
  - Ensure all Include statements are necessary
  - Add `AsSplitQuery()` where appropriate for multiple collections
  - _Requirements: 6.1, 6.2, 6.3, 6.4_

- [ ]* 7.1 Write unit tests for optimized repositories
  - Test repository methods return correct data
  - Verify eager loading works correctly
  - Test `AsNoTracking()` doesn't break functionality
  - _Requirements: 6.1, 6.2, 6.3_

- [x] 8. Integrate caching into services






  - Add caching to `EducationPackageService` for active packages (5 min expiration)
  - Add caching to `RoomService` for room data (10 min expiration)
  - Add caching to `ShiftDefinitionService` for shift definitions (30 min expiration)
  - Implement cache invalidation on Create/Update/Delete operations
  - _Requirements: 7.1, 7.2, 7.3, 7.4_

- [ ]* 8.1 Write integration tests for caching
  - Test cache hit/miss scenarios
  - Test cache expiration works correctly
  - Test cache invalidation on data modification
  - Test concurrent cache access
  - _Requirements: 7.1, 7.2, 7.3, 7.4_

- [x] 9. Checkpoint - Verify all optimizations work correctly





  - Run all existing tests to ensure no regressions
  - Measure query count reduction
  - Measure API response time improvements
  - Verify cache hit rates
  - Ensure all tests pass, ask the user if questions arise

- [ ]* 10. Performance testing and benchmarking
  - Create benchmark tests using BenchmarkDotNet
  - Measure query execution times before/after
  - Test with varying data volumes (10, 100, 1000 records)
  - Compare memory usage
  - Document performance improvements
  - _Requirements: All_

- [ ]* 11. Load testing
  - Create load tests for concurrent user scenarios
  - Measure response times under load
  - Verify cache effectiveness under load
  - Test database connection pool usage
  - _Requirements: All_
