# Requirements Document

## Introduction

This document outlines the requirements for optimizing the performance of the Sports Salon Appointment System. The system currently experiences slow response times due to N+1 query problems, unnecessary database includes, and inefficient query patterns. This optimization will focus on database query optimization without introducing caching layers like Redis.

## Glossary

- **N+1 Query Problem**: A performance anti-pattern where an application executes one query to fetch a list of records, then executes N additional queries (one for each record) to fetch related data
- **Eager Loading**: Loading related entities in a single query using Include/ThenInclude
- **Lazy Loading**: Loading related entities only when accessed (causes N+1 problems)
- **Query Projection**: Selecting only the required columns instead of entire entities
- **Batch Query**: Combining multiple queries into a single database round-trip
- **System**: The Sports Salon Appointment System backend
- **Database Context**: Entity Framework Core DbContext for database operations

## Requirements

### Requirement 1: Optimize AppointmentService Query Performance

**User Story:** As a system administrator, I want appointment-related operations to execute quickly, so that users experience fast response times when viewing and creating appointments.

#### Acceptance Criteria

1. WHEN the System retrieves trainer availability THEN the System SHALL use a single batch query instead of individual queries per trainer
2. WHEN the System calculates remaining weekly lessons THEN the System SHALL use query projection to fetch only required fields
3. WHEN the System loads appointment details THEN the System SHALL use eager loading for related entities (Customer, Trainer, Room)
4. WHEN the System retrieves appointments by date range THEN the System SHALL include all related entities in a single query

### Requirement 2: Optimize CustomerService Query Performance

**User Story:** As a system administrator, I want customer listing operations to execute quickly, so that the customer management interface loads without delay.

#### Acceptance Criteria

1. WHEN the System retrieves all customers THEN the System SHALL use query projection to check active packages without loading full package entities
2. WHEN the System retrieves active customers THEN the System SHALL use a single query with appropriate joins
3. WHEN the System checks for active packages THEN the System SHALL use EXISTS clause instead of loading package collections
4. WHEN the System updates customer information THEN the System SHALL only load entities that need modification

### Requirement 3: Optimize AuthenticationService Query Performance

**User Story:** As a user, I want login operations to complete quickly, so that I can access the system without waiting.

#### Acceptance Criteria

1. WHEN a user authenticates THEN the System SHALL load only the required user fields for token generation
2. WHEN the System validates tenant information THEN the System SHALL use query projection instead of loading full Tenant entity
3. WHEN generating JWT tokens THEN the System SHALL not perform unnecessary database queries
4. WHEN the System verifies passwords THEN the System SHALL use indexed email lookups

### Requirement 4: Optimize AppointmentValidationService Query Performance

**User Story:** As a system administrator, I want appointment validation to execute quickly, so that appointment creation does not experience delays.

#### Acceptance Criteria

1. WHEN the System validates trainer shifts THEN the System SHALL use indexed queries on date and trainer ID
2. WHEN the System validates room capacity THEN the System SHALL use aggregation queries instead of loading all appointments
3. WHEN the System validates weekly limits THEN the System SHALL use COUNT queries instead of loading appointment collections
4. WHEN the System checks package end dates THEN the System SHALL use query projection to fetch only the end date field

### Requirement 5: Add Database Indexes for Common Queries

**User Story:** As a database administrator, I want appropriate indexes on frequently queried columns, so that database queries execute efficiently.

#### Acceptance Criteria

1. WHEN the System queries appointments by date range THEN the System SHALL use an index on DateTime column
2. WHEN the System queries appointments by customer THEN the System SHALL use an index on CustomerId column
3. WHEN the System queries appointments by trainer THEN the System SHALL use an index on TrainerId column
4. WHEN the System queries shift assignments by date THEN the System SHALL use a composite index on TrainerId and Date
5. WHEN the System queries users by email THEN the System SHALL use a unique index on Email column

### Requirement 6: Optimize Repository Query Patterns

**User Story:** As a developer, I want repository methods to use efficient query patterns, so that data access operations perform optimally.

#### Acceptance Criteria

1. WHEN repositories fetch entities with relationships THEN the System SHALL use Include with ThenInclude for nested relationships
2. WHEN repositories count records THEN the System SHALL use CountAsync instead of loading and counting in memory
3. WHEN repositories check for existence THEN the System SHALL use AnyAsync instead of loading entities
4. WHEN repositories fetch filtered data THEN the System SHALL apply filters at the database level using Where clauses
5. WHEN repositories fetch paginated data THEN the System SHALL use Skip and Take at the database level

### Requirement 7: Implement Query Result Caching in Memory

**User Story:** As a system administrator, I want frequently accessed static data to be cached in memory, so that repeated queries do not hit the database.

#### Acceptance Criteria

1. WHEN the System retrieves education packages THEN the System SHALL cache active packages in memory for 5 minutes
2. WHEN the System retrieves room information THEN the System SHALL cache room data in memory for 10 minutes
3. WHEN the System retrieves shift definitions THEN the System SHALL cache shift definitions in memory for 30 minutes
4. WHEN cached data is modified THEN the System SHALL invalidate the relevant cache entries
5. WHEN the System starts THEN the System SHALL not pre-load cache to avoid startup delays
