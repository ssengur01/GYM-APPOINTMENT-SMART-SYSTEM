# Design Document

## Overview

Spor Salonu Randevu Takip Sistemi, çok kiracılı (multi-tenant) bir SaaS platformudur. Sistem, Clean Architecture ve Domain-Driven Design prensipleri kullanılarak geliştirilecektir. Her tenant (stüdyo) kendi izole veri alanına sahip olacak ve sistem tamamen Türkçe dilinde çalışacaktır.

### Teknoloji Stack
- **Backend:** C# .NET Core 8.0
- **Database:** Microsoft SQL Server
- **Frontend:** React 18 with TypeScript
- **Authentication:** JWT (JSON Web Tokens)
- **ORM:** Entity Framework Core
- **API:** RESTful API with ASP.NET Core Web API

### Temel Prensipler
- Multi-tenancy: Her tenant'ın verisi izole edilmiş
- Clean Architecture: Katmanlı mimari ile bağımlılık yönetimi
- Domain-Driven Design: İş mantığı domain katmanında
- SOLID prensipleri
- Test-driven development

## Architecture

### Katman Yapısı

```
┌─────────────────────────────────────────────┐
│   Presentation Layer (API / UI)             │
│   - Controllers                             │
│   - DTOs / ViewModels                       │
│   - Middleware (Auth, Tenant Resolution)    │
├─────────────────────────────────────────────┤
│   Application Layer                         │
│   - Services (Business Logic)               │
│   - Interfaces                              │
│   - Validators (FluentValidation)           │
│   - Commands / Queries (CQRS pattern)       │
├─────────────────────────────────────────────┤
│   Domain Layer                              │
│   - Entities                                │
│   - Value Objects                           │
│   - Domain Events                           │
│   - Aggregates                              │
│   - Domain Services                         │
├─────────────────────────────────────────────┤
│   Infrastructure Layer                      │
│   - Data Access (EF Core)                   │
│   - Repositories                            │
│   - External Services                       │
│   - Email / SMS Services                    │
└─────────────────────────────────────────────┘
```

### Multi-Tenancy Stratejisi

**Database Per Tenant Approach:**
- Her tenant için ayrı database schema
- TenantId ile veri izolasyonu
- Middleware seviyesinde tenant resolution
- JWT token içinde TenantId bilgisi

**Tenant Resolution Flow:**
```
Request → JWT Validation → Extract TenantId → Set DbContext Filter → Execute Query
```

## Components and Interfaces

### 1. Authentication & Authorization

**Components:**
- `AuthenticationService`: JWT token oluşturma ve doğrulama
- `AuthorizationService`: Rol tabanlı yetkilendirme
- `TenantResolutionMiddleware`: Her request'te tenant belirleme

**Interfaces:**
```csharp
public interface IAuthenticationService
{
    Task<AuthenticationResult> AuthenticateAsync(string email, string password);
    Task<bool> ValidateTokenAsync(string token);
    Task<ClaimsPrincipal> GetPrincipalFromTokenAsync(string token);
}

public interface IAuthorizationService
{
    Task<bool> CanAccessResourceAsync(int userId, string resource, string action);
    Task<bool> IsInRoleAsync(int userId, string role);
}
```

### 2. Tenant Management

**Components:**
- `TenantService`: Tenant CRUD işlemleri
- `TenantRepository`: Tenant veri erişimi

**Interfaces:**
```csharp
public interface ITenantService
{
    Task<Tenant> CreateTenantAsync(CreateTenantDto dto);
    Task<Tenant> GetTenantByIdAsync(int tenantId);
    Task<bool> IsTenantActiveAsync(int tenantId);
}

public interface ITenantRepository
{
    Task<Tenant> AddAsync(Tenant tenant);
    Task<Tenant> GetByIdAsync(int id);
    Task<List<Tenant>> GetAllAsync();
}
```

### 3. Randevu Management

**Components:**
- `AppointmentService`: Randevu iş mantığı
- `AppointmentValidationService`: Randevu validasyon kuralları
- `AppointmentRepository`: Randevu veri erişimi

**Interfaces:**
```csharp
public interface IAppointmentService
{
    Task<Appointment> CreateAppointmentAsync(CreateAppointmentDto dto);
    Task<Appointment> CreateCompensationAppointmentAsync(CreateCompensationAppointmentDto dto);
    Task<List<Appointment>> GetAppointmentsByDateRangeAsync(DateTime start, DateTime end);
    Task<bool> CancelAppointmentAsync(int appointmentId);
}

public interface IAppointmentValidationService
{
    Task<ValidationResult> ValidateAppointmentCreationAsync(CreateAppointmentDto dto);
    Task<bool> IsTrainerAvailableAsync(int trainerId, DateTime dateTime);
    Task<bool> IsRoomCapacityAvailableAsync(int roomId, DateTime dateTime);
    Task<bool> HasCustomerReachedWeeklyLimitAsync(int customerId, DateTime date);
}
```

### 4. Vardiya Management

**Components:**
- `ShiftService`: Vardiya iş mantığı
- `ShiftRotationService`: Otomatik vardiya rotasyonu
- `ShiftRepository`: Vardiya veri erişimi

**Interfaces:**
```csharp
public interface IShiftService
{
    Task<Shift> CreateShiftDefinitionAsync(CreateShiftDto dto);
    Task<List<ShiftAssignment>> AssignMonthlyShiftsAsync(int trainerId, int year, int month);
    Task<List<ShiftAssignment>> GetTrainerShiftsAsync(int trainerId, DateTime start, DateTime end);
}

public interface IShiftRotationService
{
    Task<List<ShiftAssignment>> GenerateMonthlyRotationAsync(int trainerId, int year, int month);
    List<DateTime> GetWorkingDaysInMonth(int year, int month, List<DateTime> holidays);
}
```

### 5. Telafi (Compensation) Management

**Components:**
- `CompensationService`: Telafi kredisi yönetimi
- `CompensationRepository`: Telafi veri erişimi

**Interfaces:**
```csharp
public interface ICompensationService
{
    Task<CompensationCredit> CreateCompensationCreditAsync(int customerId, int missedAppointmentId);
    Task<bool> HasAvailableCompensationCreditAsync(int customerId);
    Task<List<CompensationCredit>> GetActiveCreditsAsync(int customerId);
    Task UseCompensationCreditAsync(int creditId, int appointmentId);
}
```

### 6. Prim (Bonus) Calculation

**Components:**
- `BonusCalculationService`: Prim hesaplama
- `BonusRepository`: Prim veri erişimi

**Interfaces:**
```csharp
public interface IBonusCalculationService
{
    Task<Bonus> CalculateBonusAsync(int appointmentId);
    Task<List<Bonus>> GetTrainerBonusesAsync(int trainerId, DateTime start, DateTime end);
    Task<decimal> GetTotalBonusAmountAsync(int trainerId, DateTime start, DateTime end);
}
```

### 7. Calendar & Availability

**Components:**
- `CalendarService`: Takvim görünümü veri hazırlama
- `AvailabilityService`: Müsaitlik hesaplama

**Interfaces:**
```csharp
public interface ICalendarService
{
    Task<DailyCalendarView> GetDailyViewAsync(DateTime date);
    Task<WeeklyCalendarView> GetWeeklyViewAsync(DateTime weekStart);
    Task<MonthlyCalendarView> GetMonthlyViewAsync(int year, int month);
}

public interface IAvailabilityService
{
    Task<RoomAvailability> GetRoomAvailabilityAsync(int roomId, DateTime dateTime);
    Task<List<TrainerAvailability>> GetAvailableTrainersAsync(DateTime dateTime);
}
```

## Data Models

### Core Entities

#### Tenant
```csharp
public class Tenant
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string ContactEmail { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public ICollection<User> Users { get; set; }
    public ICollection<Trainer> Trainers { get; set; }
    public ICollection<Customer> Customers { get; set; }
    public ICollection<Room> Rooms { get; set; }
}
```

#### User
```csharp
public class User
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public UserRole Role { get; set; } // SuperAdmin, StudioAdmin, Trainer, Customer
    public bool IsActive { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
}

public enum UserRole
{
    SuperAdmin,
    StudioAdmin,
    Trainer,
    Customer
}
```

#### Trainer (Eğitmen)
```csharp
public class Trainer
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int UserId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
    public User User { get; set; }
    public ICollection<ShiftAssignment> ShiftAssignments { get; set; }
    public ICollection<Appointment> Appointments { get; set; }
}
```

#### Customer (Müşteri)
```csharp
public class Customer
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int? UserId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public CustomerLevel Level { get; set; } // Başlangıç, Orta, Gelişmiş
    public bool IsActive { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
    public User User { get; set; }
    public ICollection<CustomerPackage> Packages { get; set; }
    public ICollection<Appointment> Appointments { get; set; }
    public ICollection<CompensationCredit> CompensationCredits { get; set; }
}

public enum CustomerLevel
{
    Baslangic,
    Orta,
    Gelismis
}
```

#### Room (Salon)
```csharp
public class Room
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; }
    public int Capacity { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
    public ICollection<Appointment> Appointments { get; set; }
}
```

#### ShiftDefinition (Vardiya Tanımı)
```csharp
public class ShiftDefinition
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; } // Sabah, Öğlen, Akşam
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
    public ICollection<ShiftAssignment> Assignments { get; set; }
}
```

#### ShiftAssignment (Vardiya Ataması)
```csharp
public class ShiftAssignment
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int TrainerId { get; set; }
    public int ShiftDefinitionId { get; set; }
    public DateTime Date { get; set; }
    public bool IsHoliday { get; set; }
    public bool IsOvertimeWork { get; set; } // Fazla mesai
    
    // Navigation
    public Tenant Tenant { get; set; }
    public Trainer Trainer { get; set; }
    public ShiftDefinition ShiftDefinition { get; set; }
}
```

#### Holiday (Tatil Günü)
```csharp
public class Holiday
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
}
```

#### EducationPackage (Eğitim Paketi)
```csharp
public class EducationPackage
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; }
    public int WeeklyLessonCount { get; set; } // Haftada kaç ders
    public decimal HourlyRate { get; set; } // Saatlik ücret
    public int DurationDays { get; set; } // Paket süresi (gün)
    public bool IsActive { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
    public ICollection<CustomerPackage> CustomerPackages { get; set; }
}
```

#### CustomerPackage (Müşteri Paket Ataması)
```csharp
public class CustomerPackage
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int CustomerId { get; set; }
    public int EducationPackageId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
    public Customer Customer { get; set; }
    public EducationPackage EducationPackage { get; set; }
}
```

#### Appointment (Randevu)
```csharp
public class Appointment
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int CustomerId { get; set; }
    public int TrainerId { get; set; }
    public int RoomId { get; set; }
    public DateTime DateTime { get; set; }
    public int DurationMinutes { get; set; }
    public AppointmentStatus Status { get; set; }
    public bool IsCompensation { get; set; } // Telafi randevusu mu?
    public int? CompensationCreditId { get; set; }
    public bool IsHolidayWork { get; set; } // Tatil günü çalışması mı?
    public bool AttendanceConfirmed { get; set; } // Yoklama onayı
    public DateTime? AttendanceConfirmedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
    public Customer Customer { get; set; }
    public Trainer Trainer { get; set; }
    public Room Room { get; set; }
    public CompensationCredit CompensationCredit { get; set; }
    public Bonus Bonus { get; set; }
}

public enum AppointmentStatus
{
    Scheduled,
    Completed,
    Cancelled,
    NoShow
}
```

#### CompensationCredit (Telafi Kredisi)
```csharp
public class CompensationCredit
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int CustomerId { get; set; }
    public int MissedAppointmentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
    public int? UsedInAppointmentId { get; set; }
    public DateTime? UsedAt { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
    public Customer Customer { get; set; }
    public Appointment MissedAppointment { get; set; }
    public Appointment UsedInAppointment { get; set; }
}
```

#### BonusRule (Prim Kuralı)
```csharp
public class BonusRule
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; }
    public BonusCalculationType CalculationType { get; set; } // Percentage, FixedAmount
    public decimal Value { get; set; } // Yüzde veya sabit tutar
    public int? EducationPackageId { get; set; } // Belirli paket için
    public bool IsActive { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
    public EducationPackage EducationPackage { get; set; }
}

public enum BonusCalculationType
{
    Percentage,
    FixedAmount
}
```

#### Bonus (Prim)
```csharp
public class Bonus
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int TrainerId { get; set; }
    public int AppointmentId { get; set; }
    public int BonusRuleId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CalculatedAt { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? PaidAt { get; set; }
    
    // Navigation
    public Tenant Tenant { get; set; }
    public Trainer Trainer { get; set; }
    public Appointment Appointment { get; set; }
    public BonusRule BonusRule { get; set; }
}
```

### Value Objects

#### TimeSlot
```csharp
public class TimeSlot : ValueObject
{
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }
    
    public TimeSlot(TimeSpan startTime, TimeSpan endTime)
    {
        if (startTime >= endTime)
            throw new ArgumentException("Start time must be before end time");
            
        StartTime = startTime;
        EndTime = endTime;
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return StartTime;
        yield return EndTime;
    }
}
```

#### DateRange
```csharp
public class DateRange : ValueObject
{
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    
    public DateRange(DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate)
            throw new ArgumentException("Start date must be before or equal to end date");
            
        StartDate = startDate;
        EndDate = endDate;
    }
    
    public bool Contains(DateTime date)
    {
        return date >= StartDate && date <= EndDate;
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return StartDate;
        yield return EndDate;
    }
}
```



## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system-essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Authentication & Authorization Properties

**Property 1: JWT Token Contains TenantId**
*For any* valid user credentials, when authentication succeeds, the generated JWT token should contain the user's TenantId.
**Validates: Requirements 1.1**

**Property 2: Invalid Credentials Rejection**
*For any* invalid credential combination, the authentication attempt should be rejected with a Turkish error message.
**Validates: Requirements 1.2**

**Property 3: Token Validation on Protected Endpoints**
*For any* protected endpoint access attempt, the system should validate the JWT token before granting access.
**Validates: Requirements 1.3**

**Property 4: Expired Token Rejection**
*For any* expired JWT token, the system should reject the request and require re-authentication.
**Validates: Requirements 1.4**

### Multi-Tenancy Properties

**Property 5: Tenant Data Isolation**
*For any* newly created tenant, the system should create an isolated data space that is inaccessible to other tenants.
**Validates: Requirements 2.1**

**Property 6: Admin Privilege Scoping**
*For any* Stüdyo Yöneticisi assignment, the granted admin privileges should be scoped only to that specific tenant.
**Validates: Requirements 2.2**

**Property 7: Cross-Tenant Access Denial**
*For any* attempt by a user from one tenant to access another tenant's data, the system should deny access and return an authorization error.
**Validates: Requirements 2.3**

**Property 8: Tenant Initialization**
*For any* newly created tenant, the system should initialize default settings and configurations.
**Validates: Requirements 2.4**

### Entity Management Properties

**Property 9: Eğitmen Tenant Isolation**
*For any* eğitmen record creation, the eğitmen's data should be stored within the tenant's isolated data space.
**Validates: Requirements 3.1**

**Property 10: Eğitmen Unique Identifier**
*For any* eğitmen created within a tenant, the system should assign a unique identifier that is unique within that tenant.
**Validates: Requirements 3.2**

**Property 11: Eğitmen Update Persistence**
*For any* eğitmen information update, the system should validate and persist the changes.
**Validates: Requirements 3.3**

**Property 12: Eğitmen Deletion Referential Integrity**
*For any* eğitmen deletion attempt, if active randevular exist, the system should prevent deletion.
**Validates: Requirements 3.4**

**Property 13: Müşteri Seviye Assignment**
*For any* müşteri record creation, the system should store personal information and assign a seviye (Başlangıç, Orta, or Gelişmiş).
**Validates: Requirements 4.1**

**Property 14: Müşteri Paket Requirement**
*For any* randevu creation attempt for a müşteri, the system should require an active eğitim paketi assignment.
**Validates: Requirements 4.2**

**Property 15: Müşteri Update Persistence**
*For any* müşteri information update including seviye, the system should validate and persist the changes.
**Validates: Requirements 4.3**

**Property 16: Müşteri Deletion Referential Integrity**
*For any* müşteri deletion attempt, if active randevular exist, the system should prevent deletion.
**Validates: Requirements 4.4**

### Salon Management Properties

**Property 17: Salon Creation Storage**
*For any* salon creation, the system should store the salon name and maximum capacity.
**Validates: Requirements 5.1**

**Property 18: Salon Capacity Enforcement**
*For any* randevu creation attempt for a salon, if the capacity is reached, the system should prevent creation.
**Validates: Requirements 5.2**

**Property 19: Salon Availability Display**
*For any* salon availability display, the system should show dolu (occupied), boş (available), and toplam kapasite (total capacity) counts accurately.
**Validates: Requirements 5.3**

**Property 20: Salon Capacity Update Validation**
*For any* salon capacity update, if the new capacity is less than current occupancy, the system should reject the update.
**Validates: Requirements 5.4**

### Vardiya Management Properties

**Property 21: Vardiya Time Validation**
*For any* vardiya creation where başlangıç saati is after bitiş saati, the system should reject the creation with a validation error.
**Validates: Requirements 6.2**

**Property 22: Vardiya Deletion Referential Integrity**
*For any* vardiya deletion attempt, if active assignments exist, the system should prevent deletion.
**Validates: Requirements 6.4**

**Property 23: Tatil Günü Vardiya Exclusion**
*For any* defined tatil günü, the system should prevent automatic vardiya assignments for that date.
**Validates: Requirements 7.1**

**Property 24: Tatil Günü Fazla Mesai Marking**
*For any* randevu created on a tatil günü, the system should mark the eğitmen's hours as fazla mesai.
**Validates: Requirements 7.2**

**Property 25: Vardiya Rotation Tatil Exclusion**
*For any* vardiya schedule generation, the system should exclude tatil günleri from automatic rotation.
**Validates: Requirements 7.3**

**Property 26: Fazla Mesai Separate Tracking**
*For any* prim calculation, the system should separately track fazla mesai hours on tatil günleri.
**Validates: Requirements 7.4**

**Property 27: Vardiya Rotation Pattern**
*For any* monthly vardiya assignment, the system should assign vardiyalar following the rotation pattern (Sabah, Akşam, Sabah, Öğlen) across weeks.
**Validates: Requirements 9.1**

**Property 28: Vardiya Pazar and Tatil Skipping**
*For any* vardiya assignment, the system should skip Pazar günleri and tatil günleri.
**Validates: Requirements 9.2**

### Eğitim Paketi Properties

**Property 29: Single Active Paket Enforcement**
*For any* müşteri, when an eğitim paketi is assigned, the system should enforce that only one paket can be active at a time.
**Validates: Requirements 8.2**

**Property 30: Haftalık Ders Sayısı Control**
*For any* paket with defined haftalık ders sayısı, the system should use this value to control randevu creation frequency.
**Validates: Requirements 8.3**

**Property 31: Paket Bitiş Tarihi Enforcement**
*For any* paket with a bitiş tarihi, the system should prevent randevu creation beyond that date.
**Validates: Requirements 8.4**

### Randevu Creation Properties

**Property 32: Eğitmen Vardiya Validation**
*For any* randevu creation attempt, the system should validate that the eğitmen has an assigned vardiya for the selected date and time.
**Validates: Requirements 10.1**

**Property 33: Salon Capacity Validation**
*For any* randevu creation attempt, the system should validate that the salon capacity is not exceeded for that time slot.
**Validates: Requirements 10.2**

**Property 34: Müşteri Paket Validation**
*For any* randevu creation attempt, the system should validate that the müşteri has an active eğitim paketi assigned.
**Validates: Requirements 10.3**

**Property 35: Tatil Günü Fazla Mesai Recording**
*For any* randevu created on a tatil günü by Stüdyo Yöneticisi, the system should record it as fazla mesai for the eğitmen.
**Validates: Requirements 10.4**

**Property 36: Weekly Limit Validation**
*For any* randevu creation attempt, the system should validate that the müşteri's haftalık ders sayısı limit is not exceeded.
**Validates: Requirements 10.5**

**Property 37: Weekly Randevu Counting**
*For any* randevu creation, the system should count the müşteri's existing randevular for the current week starting from Monday.
**Validates: Requirements 11.1, 11.3**

**Property 38: Weekly Limit Prevention**
*For any* müşteri whose weekly randevu count equals the paket's haftalık ders sayısı, the system should prevent additional randevu creation for that week.
**Validates: Requirements 11.2**

**Property 39: Remaining Ders Hakkı Display**
*For any* randevu creation form display, the system should show the müşteri's remaining ders hakkı for the current week accurately.
**Validates: Requirements 11.4**

### Automatic Scheduling Properties

**Property 40: Two-Day Paket Distribution**
*For any* müşteri's first randevu with a 2-day paket, the system should automatically determine the second ders day according to the predefined distribution table.
**Validates: Requirements 12.1**

**Property 41: Three-Day Paket Distribution**
*For any* müşteri's first randevu with a 3-day paket, the system should automatically determine additional ders days according to the predefined distribution table.
**Validates: Requirements 12.2**

**Property 42: Distribution Table Compliance**
*For any* ders günleri suggestion, the system should follow the predefined distribution table based on the starting day and haftalık ders sayısı.
**Validates: Requirements 12.3, 12.4**

### Calendar View Properties

**Property 43: Daily View Completeness**
*For any* günlük görünüm selection, the system should display all salonlar with hourly time slots and accurate occupancy information.
**Validates: Requirements 13.1**

**Property 44: Weekly View Completeness**
*For any* haftalık görünüm selection, the system should display exactly seven days with all salonlar and their occupancy status.
**Validates: Requirements 13.2**

**Property 45: Takvim Cell Display Accuracy**
*For any* takvim cell display, the system should show dolu sayısı, boş sayısı, and toplam kapasite with correct color coding (Yeşil: Boş, Sarı: Dolmak üzere, Kırmızı: Dolu).
**Validates: Requirements 13.4**

**Property 46: Modal Pre-filling**
*For any* right-click on a takvim cell, the system should open a randevu creation modal with salon, tarih, and saat pre-filled from the clicked cell.
**Validates: Requirements 14.1**

**Property 47: Eğitmen Availability Display**
*For any* eğitmen dropdown display in the modal, the system should show each eğitmen's current occupancy count and availability status.
**Validates: Requirements 14.3**

**Property 48: Randevu Form Validation**
*For any* randevu form submission, the system should validate all randevu rules before creating the randevu.
**Validates: Requirements 14.4**

### Telafi System Properties

**Property 49: Automatic Telafi Credit Creation**
*For any* müşteri who misses a scheduled randevu, the system should automatically create a telafi kredisi.
**Validates: Requirements 15.1**

**Property 50: Telafi Credit Limit Enforcement**
*For any* telafi kredisi creation, the system should enforce that total telafi credits do not exceed the maksimum telafi ders saati defined in settings.
**Validates: Requirements 15.2**

**Property 51: Telafi Credit Expiration**
*For any* telafi kredisi creation, the system should set an expiration date based on stüdyo rules (same week or same month).
**Validates: Requirements 15.3**

**Property 52: Expired Credit Prevention**
*For any* expired telafi kredisi, the system should mark it as invalid and prevent its use.
**Validates: Requirements 15.4**

**Property 53: Telafi Randevu Weekly Limit Exemption**
*For any* telafi randevu creation, the system should not count it against the müşteri's haftalık ders sayısı limit.
**Validates: Requirements 16.1**

**Property 54: Telafi Credit Validation**
*For any* telafi randevu creation attempt, the system should validate that the müşteri has available telafi kredisi.
**Validates: Requirements 16.2**

**Property 55: Telafi Randevu Date Validation**
*For any* telafi randevu creation, the system should enforce that the randevu date does not exceed the paket bitiş tarihi.
**Validates: Requirements 16.3**

**Property 56: Telafi Randevu Standard Validation**
*For any* telafi randevu creation, the system should apply all standard randevu validation rules (eğitmen vardiya, salon capacity).
**Validates: Requirements 16.4**

### Prim Calculation Properties

**Property 57: Prim Calculation Trigger**
*For any* ders that is completed with yoklama onayı and duration of 45 minutes, the system should calculate the eğitmen's prim based on the defined prim kuralı.
**Validates: Requirements 17.1, 17.4**

**Property 58: Percentage-Based Prim Calculation**
*For any* prim calculation with yüzde bazlı kural, the system should multiply ders ücreti by the prim yüzdesi.
**Validates: Requirements 17.2**

**Property 59: Fixed-Amount Prim Calculation**
*For any* prim calculation with sabit tutar kural, the system should use the fixed prim amount.
**Validates: Requirements 17.3**

**Property 60: Prim Record Storage**
*For any* prim calculation, the system should store the prim record with eğitmen, ders, and tutar information.
**Validates: Requirements 17.5**

### Role-Based Access Control Properties

**Property 61: Super Admin Access Restriction**
*For any* Super Admin user, the system should grant access only to tenant management and platform-level settings, not to tenant-specific randevular or vardiyalar.
**Validates: Requirements 18.1**

**Property 62: Stüdyo Yöneticisi Tenant Scope**
*For any* Stüdyo Yöneticisi user, the system should grant access to all randevular, vardiyalar, and tanımlar within their tenant only.
**Validates: Requirements 18.2**

**Property 63: Eğitmen Data Filtering**
*For any* Eğitmen user, the system should display only randevular and vardiyalar assigned to that eğitmen.
**Validates: Requirements 18.3**

**Property 64: Müşteri Data Filtering**
*For any* Müşteri user, the system should display only randevular and paket information for that müşteri.
**Validates: Requirements 18.4**

**Property 65: Unauthorized Access Denial**
*For any* user attempting to access resources outside their role permissions, the system should deny access and return an authorization error.
**Validates: Requirements 18.5**

### Reporting Properties

**Property 66: Prim Report Completeness**
*For any* prim report request, the system should display eğitmen-based prim summaries with all required ders detayları (ders tarihi, ders tipi, paket bilgisi, hesaplanan prim tutarı, ödeme durumu).
**Validates: Requirements 19.1, 19.2**

**Property 67: Monthly Prim Aggregation**
*For any* monthly prim report generation, the system should aggregate all completed dersler for each eğitmen.
**Validates: Requirements 19.3**

**Property 68: Prim Payment Recording**
*For any* prim marked as paid, the system should update the ödeme durumu and record the payment date.
**Validates: Requirements 19.4**

### Müşteri Seviye Properties

**Property 69: Seviye Requirement**
*For any* müşteri creation, the system should require a seviye assignment (Başlangıç, Orta, or Gelişmiş).
**Validates: Requirements 20.1**

**Property 70: Seviye Update Persistence**
*For any* müşteri seviye update, the system should save the change and make it available for reporting.
**Validates: Requirements 20.2**

**Property 71: Seviye Display in Lists**
*For any* müşteri list display, the system should show the seviye information and enable filtering and sorting by seviye.
**Validates: Requirements 20.3**

**Property 72: Seviye-Based Report Analytics**
*For any* report generation, the system should include seviye-based analytics and grouping options.
**Validates: Requirements 20.4**

## Error Handling

### Error Categories

1. **Validation Errors**
   - Input validation failures
   - Business rule violations
   - Data integrity constraints

2. **Authentication/Authorization Errors**
   - Invalid credentials
   - Expired tokens
   - Insufficient permissions
   - Cross-tenant access attempts

3. **Business Logic Errors**
   - Capacity exceeded
   - Weekly limit reached
   - Paket expired
   - No available telafi credit

4. **System Errors**
   - Database connection failures
   - External service failures
   - Unexpected exceptions

### Error Response Format

All API errors will follow a consistent format:

```json
{
  "success": false,
  "errorCode": "VALIDATION_ERROR",
  "message": "Hata mesajı Türkçe olarak",
  "details": {
    "field": "email",
    "reason": "Geçersiz e-posta formatı"
  },
  "timestamp": "2024-11-25T10:30:00Z"
}
```

### Error Handling Strategy

- **Fail Fast**: Validate inputs early and return errors immediately
- **Descriptive Messages**: All error messages in Turkish
- **Logging**: Log all errors with context for debugging
- **Graceful Degradation**: System should remain stable even when errors occur
- **Transaction Rollback**: Database transactions should rollback on errors

## Testing Strategy

### Unit Testing

**Framework**: xUnit for C# backend, Jest for React frontend

**Coverage Goals**:
- Domain entities and value objects: 100%
- Business logic services: 90%+
- Repositories: 80%+
- Controllers: 80%+

**Unit Test Focus**:
- Individual method behavior
- Edge cases (empty inputs, boundary values)
- Error conditions
- Value object immutability
- Entity validation rules

**Example Unit Tests**:
- TimeSlot validation (start before end)
- DateRange contains method
- Salon capacity validation
- Vardiya time validation
- Müşteri seviye assignment

### Property-Based Testing

**Framework**: FsCheck for C# .NET

**Configuration**: Each property-based test should run a minimum of 100 iterations.

**Property Test Tagging**: Each property-based test MUST be tagged with a comment explicitly referencing the correctness property in the design document using this format:
```csharp
// Feature: spor-salonu-randevu-sistemi, Property 1: JWT Token Contains TenantId
[Property]
public Property JwtTokenContainsTenantId() { ... }
```

**Property Test Focus**:
- Universal properties that should hold across all inputs
- Invariants (e.g., salon capacity never exceeded)
- Round-trip properties (e.g., serialization/deserialization)
- Metamorphic properties (e.g., weekly count ≤ paket limit)
- Business rule enforcement across random data

**Example Property Tests**:
- For any valid credentials, JWT contains TenantId (Property 1)
- For any tenant, data is isolated from other tenants (Property 7)
- For any randevu creation, salon capacity is enforced (Property 33)
- For any müşteri, only one active paket at a time (Property 29)
- For any telafi randevu, weekly limit is not counted (Property 53)

### Integration Testing

**Framework**: xUnit with WebApplicationFactory for API testing

**Integration Test Focus**:
- API endpoint behavior
- Database operations
- Multi-tenant data isolation
- Authentication and authorization flows
- End-to-end business scenarios

**Example Integration Tests**:
- Complete randevu creation flow
- Vardiya rotation assignment
- Telafi credit creation and usage
- Prim calculation and reporting
- Role-based access control

### Test Data Generation

**Strategy**: Use FsCheck generators for property-based tests

**Generators Needed**:
- Valid/invalid email addresses
- Valid/invalid time ranges
- Random dates within/outside paket periods
- Random tenant IDs
- Random user roles
- Random salon capacities and occupancies
- Random paket configurations

### Testing Best Practices

- Tests should be independent and isolated
- Use in-memory database for unit/integration tests
- Mock external services
- Test both happy path and error scenarios
- Property tests should use smart generators that constrain to valid input space
- Each correctness property should be implemented by a SINGLE property-based test
- Tests should be fast and deterministic

