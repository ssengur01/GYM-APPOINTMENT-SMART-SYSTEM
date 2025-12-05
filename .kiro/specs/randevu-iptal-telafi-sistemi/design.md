# Design Document

## Overview

Bu tasarım, takvim modal penceresinde randevu iptal özelliği ve otomatik telafi kredisi sistemi için kapsamlı bir çözüm sunar. Sistem, mevcut Clean Architecture ve DDD prensiplerine uygun olarak tasarlanmıştır ve backend (C# .NET Core) ile frontend (React) arasında tutarlı bir entegrasyon sağlar.

Temel özellikler:
- Takvim modal penceresinde her randevu için "İptal Et" butonu
- İptal edilen randevular için otomatik telafi kredisi oluşturma
- Maksimum telafi saati limiti kontrolü
- Telafi kredisi ile haftalık ders limiti olmadan randevu oluşturma
- Telafi kredisi geçerlilik süresi yönetimi (haftalık/aylık)
- İptal ve telafi işlemleri için raporlama

## Architecture

### System Context

```
┌─────────────────────────────────────────────────────────┐
│                    Frontend (React)                      │
│  ┌──────────────────────────────────────────────────┐  │
│  │  CalendarCellDetailsModal Component              │  │
│  │  - Randevu listesi görüntüleme                   │  │
│  │  - İptal Et butonu                               │  │
│  │  - Onay dialogu                                  │  │
│  └──────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────┐  │
│  │  CustomerPackagesView Component                  │  │
│  │  - Telafi kredileri görüntüleme                  │  │
│  │  - Telafi randevusu oluşturma                    │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          │
                          │ HTTP/REST API
                          ▼
┌─────────────────────────────────────────────────────────┐
│              Backend API Layer (.NET Core)               │
│  ┌──────────────────────────────────────────────────┐  │
│  │  AppointmentController                           │  │
│  │  - CancelAppointment(id)                         │  │
│  │  - CreateCompensationAppointment(dto)            │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────┐
│           Application Layer (Business Logic)             │
│  ┌──────────────────────────────────────────────────┐  │
│  │  IAppointmentService                             │  │
│  │  - CancelAppointmentAsync()                      │  │
│  │  - CreateCompensationAppointmentAsync()          │  │
│  └──────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────┐  │
│  │  ICompensationService                            │  │
│  │  - CreateCompensationCreditAsync()               │  │
│  │  - GetActiveCreditsAsync()                       │  │
│  │  - UseCompensationCreditAsync()                  │  │
│  │  - ValidateMaxCompensationHours()                │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────┐
│              Domain Layer (Core Business)                │
│  ┌──────────────────────────────────────────────────┐  │
│  │  Appointment Entity                              │  │
│  │  - Status (Scheduled, Cancelled, NoShow, etc.)   │  │
│  │  - IsCompensation flag                           │  │
│  └──────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────┐  │
│  │  CompensationCredit Entity                       │  │
│  │  - CustomerId, MissedAppointmentId               │  │
│  │  - ExpiresAt, IsUsed                             │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────┐
│         Infrastructure Layer (Data Access)               │
│  ┌──────────────────────────────────────────────────┐  │
│  │  AppointmentRepository                           │  │
│  │  CompensationRepository                          │  │
│  │  ApplicationDbContext (EF Core)                  │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
                  ┌───────────────┐
                  │  MSSQL Server │
                  └───────────────┘
```

### Component Interaction Flow

**Randevu İptal Akışı:**
```
User → CalendarCellDetailsModal → ConfirmDialog → API Call
  → AppointmentController.CancelAppointment()
  → AppointmentService.CancelAppointmentAsync()
  → CompensationService.CreateCompensationCreditAsync()
  → Repository.SaveChanges()
  → Response → UI Update
```

**Telafi Randevusu Oluşturma Akışı:**
```
User → CustomerPackagesView → AppointmentModal → API Call
  → AppointmentController.CreateCompensationAppointment()
  → AppointmentService.CreateCompensationAppointmentAsync()
  → CompensationService.UseCompensationCreditAsync()
  → AppointmentValidationService (skip weekly limit check)
  → Repository.SaveChanges()
  → Response → UI Update
```

## Components and Interfaces

### Backend Components

#### 1. AppointmentController (API Layer)

```csharp
[ApiController]
[Route("api/[controller]")]
public class AppointmentController : BaseController
{
    /// <summary>
    /// Cancels an appointment and creates compensation credit
    /// </summary>
    [HttpPost("{id}/cancel")]
    [TenantAuthorize(UserRole.Admin)]
    public async Task<IActionResult> CancelAppointment(int id);
    
    /// <summary>
    /// Creates a compensation appointment using available credit
    /// </summary>
    [HttpPost("compensation")]
    [TenantAuthorize(UserRole.Admin)]
    public async Task<IActionResult> CreateCompensationAppointment(
        [FromBody] CreateAppointmentDto dto);
}
```

#### 2. IAppointmentService (Application Layer)

```csharp
public interface IAppointmentService
{
    /// <summary>
    /// Cancels an appointment and triggers compensation credit creation
    /// Validates: Only scheduled appointments can be cancelled
    /// </summary>
    Task<bool> CancelAppointmentAsync(int appointmentId);
    
    /// <summary>
    /// Creates a compensation appointment bypassing weekly limit check
    /// Validates: All other rules (trainer availability, room capacity, package end date)
    /// </summary>
    Task<AppointmentDto> CreateCompensationAppointmentAsync(
        CreateAppointmentDto dto);
}
```

#### 3. ICompensationService (Application Layer)

```csharp
public interface ICompensationService
{
    /// <summary>
    /// Creates compensation credit with expiration date calculation
    /// Validates: Maximum compensation hours limit
    /// </summary>
    Task<CompensationCredit> CreateCompensationCreditAsync(
        int customerId, 
        int missedAppointmentId);
    
    /// <summary>
    /// Validates if customer can receive more compensation credits
    /// Checks: Total unused credits duration vs maximum allowed hours
    /// </summary>
    Task<bool> CanCreateCompensationCreditAsync(
        int customerId, 
        int durationMinutes);
    
    /// <summary>
    /// Gets active compensation credits for customer
    /// Filters: IsUsed = false AND ExpiresAt > DateTime.Now
    /// </summary>
    Task<IEnumerable<CompensationCreditDto>> GetActiveCreditsAsync(
        int customerId);
    
    /// <summary>
    /// Uses compensation credit for appointment
    /// Updates: IsUsed = true, UsedInAppointmentId, UsedAt
    /// </summary>
    Task UseCompensationCreditAsync(int creditId, int appointmentId);
    
    /// <summary>
    /// Calculates expiration date based on system parameters
    /// Rules: Weekly (end of week) or Monthly (end of month)
    /// Constraint: Cannot exceed package end date
    /// </summary>
    DateTime CalculateExpirationDate(
        DateTime missedAppointmentDate,
        DateTime packageEndDate,
        string expirationType);
}
```

#### 4. AppointmentValidationService Enhancement

```csharp
public class AppointmentValidationService : IAppointmentValidationService
{
    /// <summary>
    /// Validates appointment creation with optional weekly limit bypass
    /// </summary>
    Task<ValidationResult> ValidateAppointmentCreationAsync(
        CreateAppointmentDto dto,
        bool bypassWeeklyLimit = false);
}
```

### Frontend Components

#### 1. CalendarCellDetailsModal Enhancement

```typescript
interface CalendarCellDetailsModalProps {
  isOpen: boolean;
  onClose: () => void;
  roomName: string;
  dateTime: string;
  appointments: Appointment[];
  capacity: number;
  onAppointmentCancelled?: () => void; // Callback for refresh
}

interface Appointment {
  id: number;
  customerName: string;
  trainerName: string;
  dateTime: string;
  durationMinutes: number;
  status: string;
  isCompensation: boolean;
  canCancel: boolean; // Computed: status === 'Scheduled'
}
```

#### 2. CompensationCreditsDisplay Component (New)

```typescript
interface CompensationCreditsDisplayProps {
  customerId: number;
  onCreateCompensationAppointment?: (creditId: number) => void;
}

interface CompensationCreditDto {
  id: number;
  missedAppointmentDate: string;
  missedAppointmentTrainer: string;
  missedAppointmentRoom: string;
  createdAt: string;
  expiresAt: string;
  isUsed: boolean;
  usedInAppointmentDate?: string;
  durationMinutes: number;
}
```

## Data Models

### Database Schema Changes

Mevcut tablolar yeterli, ancak bazı alanlar ve indeksler eklenecek:

#### CompensationCredits Table (Existing - No Changes Needed)

```sql
CREATE TABLE CompensationCredits (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TenantId INT NOT NULL,
    CustomerId INT NOT NULL,
    MissedAppointmentId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    ExpiresAt DATETIME2 NOT NULL,
    IsUsed BIT NOT NULL DEFAULT 0,
    UsedInAppointmentId INT NULL,
    UsedAt DATETIME2 NULL,
    
    CONSTRAINT FK_CompensationCredits_Customer 
        FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    CONSTRAINT FK_CompensationCredits_MissedAppointment 
        FOREIGN KEY (MissedAppointmentId) REFERENCES Appointments(Id),
    CONSTRAINT FK_CompensationCredits_UsedInAppointment 
        FOREIGN KEY (UsedInAppointmentId) REFERENCES Appointments(Id)
);

-- Performance indexes
CREATE INDEX IX_CompensationCredits_Customer_Active 
    ON CompensationCredits(CustomerId, IsUsed, ExpiresAt)
    WHERE IsUsed = 0;

CREATE INDEX IX_CompensationCredits_Tenant 
    ON CompensationCredits(TenantId);
```

#### Appointments Table (Existing - No Changes Needed)

Mevcut alanlar yeterli:
- `Status` (AppointmentStatus enum)
- `IsCompensation` (bool)
- `CompensationCreditId` (int?)

### DTOs

#### CompensationCreditDto

```csharp
public class CompensationCreditDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; }
    public int MissedAppointmentId { get; set; }
    public DateTime MissedAppointmentDate { get; set; }
    public string MissedAppointmentTrainer { get; set; }
    public string MissedAppointmentRoom { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
    public int? UsedInAppointmentId { get; set; }
    public DateTime? UsedAt { get; set; }
    public bool IsExpired => !IsUsed && DateTime.Now > ExpiresAt;
    public bool IsActive => !IsUsed && DateTime.Now <= ExpiresAt;
}
```

#### CancelAppointmentResultDto

```csharp
public class CancelAppointmentResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public CompensationCreditDto? CompensationCredit { get; set; }
}
```

### System Parameters

Yeni sistem parametreleri eklenecek (Tenant bazında):

```csharp
public class TenantSettings
{
    // Existing settings...
    
    // Compensation settings
    public int MaxCompensationHours { get; set; } = 10; // Default: 10 hours
    public string CompensationExpirationType { get; set; } = "Monthly"; // "Weekly" or "Monthly"
}
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system-essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property Reflection

After analyzing all acceptance criteria, several properties can be consolidated:
- Properties 2.2 and 2.3 can be combined into a single "cancel creates credit" property
- Property 5.5 is duplicate of 4.4 (credit marking as used)
- Properties related to UI rendering (1.2, 1.4, 4.2, 7.2) can be combined into comprehensive display properties

### Core Properties

**Property 1: Cancel button visibility**
*For any* list of appointments displayed in the modal, each appointment with status "Scheduled" should have a visible and enabled "İptal Et" button, while appointments with status "Cancelled" should have the button disabled or hidden
**Validates: Requirements 1.2, 1.3**

**Property 2: Appointment cancellation creates compensation credit**
*For any* scheduled appointment, when it is cancelled, the system should update the appointment status to "Cancelled" AND automatically create exactly one compensation credit for the customer
**Validates: Requirements 2.2, 2.3**

**Property 3: Compensation credit contains source appointment reference**
*For any* compensation credit created, the credit record should contain references to the source appointment's date, time, trainer, and room information
**Validates: Requirements 2.4**

**Property 4: Compensation credit expiration calculation**
*For any* compensation credit created, the expiration date should be calculated based on system parameters (weekly or monthly) and should never exceed the customer's package end date
**Validates: Requirements 2.5, 6.2, 6.3, 6.4**

**Property 5: Maximum compensation hours enforcement**
*For any* customer, the total duration of all active (unused and not expired) compensation credits should not exceed the maximum compensation hours limit defined in system parameters
**Validates: Requirements 3.1, 3.2, 3.3**

**Property 6: Active credits filtering**
*For any* customer, when retrieving active compensation credits, the system should return only credits where IsUsed = false AND ExpiresAt > current date/time
**Validates: Requirements 4.1, 4.3**

**Property 7: Credit usage marks as used and links appointment**
*For any* compensation credit, when it is used to create an appointment, the credit should be marked with IsUsed = true, UsedInAppointmentId should reference the new appointment, and UsedAt should be set to the current timestamp
**Validates: Requirements 4.4, 5.5**

**Property 8: Compensation appointment bypasses weekly limit**
*For any* appointment created using a compensation credit, the system should not enforce the weekly lesson limit check, but should still enforce all other validation rules (trainer availability, room capacity, package end date)
**Validates: Requirements 5.1, 5.3**

**Property 9: Compensation appointment flagging**
*For any* appointment created using a compensation credit, the appointment should have IsCompensation = true and CompensationCreditId should reference the used credit
**Validates: Requirements 5.2**

**Property 10: Expiration date respects package end date**
*For any* compensation credit, if the calculated expiration date (based on weekly/monthly rules) exceeds the customer's package end date, the expiration date should be set to the package end date instead
**Validates: Requirements 6.4**

**Property 11: Cancelled appointments report filtering**
*For any* date range in the cancellation report, the system should return only appointments with status "Cancelled" and include cancellation metadata (cancelled date, cancelled by user, compensation credit status)
**Validates: Requirements 7.1, 7.2**

**Property 12: Compensation credits report grouping**
*For any* compensation credits report, credits should be correctly grouped by status (active: IsUsed=false AND ExpiresAt>now, used: IsUsed=true, expired: IsUsed=false AND ExpiresAt<=now)
**Validates: Requirements 7.3, 7.4**

## Error Handling

### Backend Error Scenarios

#### 1. Appointment Cancellation Errors

```csharp
public class AppointmentCancellationException : Exception
{
    public enum ErrorCode
    {
        AppointmentNotFound,
        AppointmentAlreadyCancelled,
        AppointmentAlreadyCompleted,
        UnauthorizedCancellation,
        CompensationCreditCreationFailed,
        MaxCompensationHoursExceeded
    }
    
    public ErrorCode Code { get; set; }
    public string UserMessage { get; set; }
}
```

**Error Handling Strategy:**
- `AppointmentNotFound`: Return 404 with Turkish message "Randevu bulunamadı"
- `AppointmentAlreadyCancelled`: Return 400 with "Bu randevu zaten iptal edilmiş"
- `AppointmentAlreadyCompleted`: Return 400 with "Tamamlanmış randevu iptal edilemez"
- `UnauthorizedCancellation`: Return 403 with "Bu işlem için yetkiniz yok"
- `CompensationCreditCreationFailed`: Return 500 with "Telafi kredisi oluşturulamadı"
- `MaxCompensationHoursExceeded`: Return 400 with "Maksimum telafi saati limitine ulaşıldı"

#### 2. Compensation Credit Errors

```csharp
public class CompensationCreditException : Exception
{
    public enum ErrorCode
    {
        NoAvailableCredit,
        CreditExpired,
        CreditAlreadyUsed,
        MaxHoursExceeded,
        InvalidExpirationDate
    }
    
    public ErrorCode Code { get; set; }
    public string UserMessage { get; set; }
}
```

**Error Handling Strategy:**
- `NoAvailableCredit`: Return 400 with "Kullanılabilir telafi kredisi bulunamadı"
- `CreditExpired`: Return 400 with "Telafi kredisinin süresi dolmuş"
- `CreditAlreadyUsed`: Return 400 with "Bu telafi kredisi daha önce kullanılmış"
- `MaxHoursExceeded`: Return 400 with "Maksimum telafi saati limitine ulaşıldı. Yeni kredi oluşturulamaz"
- `InvalidExpirationDate`: Return 500 with "Geçerlilik tarihi hesaplanamadı"

### Frontend Error Handling

#### User-Friendly Error Messages

```typescript
const ERROR_MESSAGES = {
  APPOINTMENT_NOT_FOUND: 'Randevu bulunamadı. Sayfa yenilenecek.',
  ALREADY_CANCELLED: 'Bu randevu zaten iptal edilmiş.',
  ALREADY_COMPLETED: 'Tamamlanmış randevu iptal edilemez.',
  UNAUTHORIZED: 'Bu işlem için yetkiniz bulunmamaktadır.',
  MAX_HOURS_EXCEEDED: 'Maksimum telafi saati limitine ulaşıldı. Yeni telafi kredisi oluşturulamaz.',
  NO_AVAILABLE_CREDIT: 'Kullanılabilir telafi krediniz bulunmamaktadır.',
  CREDIT_EXPIRED: 'Seçilen telafi kredisinin süresi dolmuş.',
  CREDIT_ALREADY_USED: 'Bu telafi kredisi daha önce kullanılmış.',
  NETWORK_ERROR: 'Bağlantı hatası. Lütfen tekrar deneyin.',
  UNKNOWN_ERROR: 'Beklenmeyen bir hata oluştu. Lütfen tekrar deneyin.'
};
```

#### Error Display Strategy

- Use toast notifications for transient errors
- Use modal dialogs for critical errors requiring user action
- Provide actionable error messages with next steps
- Log errors to console for debugging
- Refresh data after error resolution

### Validation Rules

#### Pre-Cancellation Validation

```csharp
public class CancellationValidator
{
    public ValidationResult Validate(Appointment appointment, User user)
    {
        // 1. Check appointment exists
        if (appointment == null)
            return ValidationResult.Fail("Randevu bulunamadı");
        
        // 2. Check appointment status
        if (appointment.Status == AppointmentStatus.Cancelled)
            return ValidationResult.Fail("Bu randevu zaten iptal edilmiş");
        
        if (appointment.Status == AppointmentStatus.Completed)
            return ValidationResult.Fail("Tamamlanmış randevu iptal edilemez");
        
        // 3. Check user authorization
        if (user.Role != UserRole.Admin)
            return ValidationResult.Fail("Sadece yöneticiler randevu iptal edebilir");
        
        // 4. Check tenant match
        if (appointment.TenantId != user.TenantId)
            return ValidationResult.Fail("Bu randevuya erişim yetkiniz yok");
        
        return ValidationResult.Success();
    }
}
```

#### Compensation Credit Creation Validation

```csharp
public class CompensationCreditValidator
{
    public async Task<ValidationResult> ValidateCreationAsync(
        int customerId, 
        int durationMinutes)
    {
        // 1. Get customer's active credits
        var activeCredits = await _compensationService
            .GetActiveCreditsAsync(customerId);
        
        // 2. Calculate total active hours
        var totalActiveMinutes = activeCredits
            .Sum(c => c.DurationMinutes);
        
        // 3. Get max hours from tenant settings
        var maxMinutes = _tenantSettings.MaxCompensationHours * 60;
        
        // 4. Check if adding new credit would exceed limit
        if (totalActiveMinutes + durationMinutes > maxMinutes)
        {
            return ValidationResult.Fail(
                $"Maksimum telafi saati limitine ({_tenantSettings.MaxCompensationHours} saat) " +
                $"ulaşıldı. Mevcut aktif telafi: {totalActiveMinutes / 60.0:F1} saat");
        }
        
        return ValidationResult.Success();
    }
}
```

## Testing Strategy

### Unit Testing

**Test Framework:** xUnit for C# backend, Jest/React Testing Library for frontend

**Backend Unit Tests:**

1. **AppointmentService Tests**
   - `CancelAppointment_WithValidAppointment_UpdatesStatusAndCreatesCredit()`
   - `CancelAppointment_WithCancelledAppointment_ThrowsException()`
   - `CancelAppointment_WithCompletedAppointment_ThrowsException()`
   - `CreateCompensationAppointment_WithValidCredit_BypassesWeeklyLimit()`
   - `CreateCompensationAppointment_WithExpiredCredit_ThrowsException()`

2. **CompensationService Tests**
   - `CreateCompensationCredit_WithValidAppointment_CreatesCredit()`
   - `CreateCompensationCredit_ExceedingMaxHours_ThrowsException()`
   - `CalculateExpirationDate_Weekly_ReturnsEndOfWeek()`
   - `CalculateExpirationDate_Monthly_ReturnsEndOfMonth()`
   - `CalculateExpirationDate_ExceedingPackageEnd_ReturnsPackageEndDate()`
   - `GetActiveCredits_FiltersCorrectly()`
   - `UseCompensationCredit_UpdatesCreditStatus()`

3. **Validation Tests**
   - `CancellationValidator_ValidatesAllRules()`
   - `CompensationCreditValidator_EnforcesMaxHours()`

**Frontend Unit Tests:**

1. **CalendarCellDetailsModal Tests**
   - `renders cancel button for scheduled appointments`
   - `hides cancel button for cancelled appointments`
   - `shows confirmation dialog on cancel click`
   - `calls API and refreshes on successful cancel`
   - `displays error message on cancel failure`

2. **CompensationCreditsDisplay Tests**
   - `displays active credits correctly`
   - `marks expired credits`
   - `marks used credits`
   - `enables create appointment for active credits`
   - `disables create appointment for expired/used credits`

### Property-Based Testing

**Test Framework:** FsCheck for C# backend

**Property Tests:**

1. **Property Test: Cancellation Always Creates Credit**
```csharp
[Property]
public Property CancelAppointment_AlwaysCreatesCompensationCredit()
{
    return Prop.ForAll(
        GenerateScheduledAppointment(),
        appointment =>
        {
            // Act
            var result = _appointmentService.CancelAppointmentAsync(appointment.Id).Result;
            
            // Assert
            var credits = _compensationService.GetActiveCreditsAsync(appointment.CustomerId).Result;
            return credits.Any(c => c.MissedAppointmentId == appointment.Id);
        });
}
```

2. **Property Test: Max Hours Never Exceeded**
```csharp
[Property]
public Property CompensationCredits_NeverExceedMaxHours()
{
    return Prop.ForAll(
        GenerateCustomerWithCredits(),
        customer =>
        {
            // Get all active credits
            var activeCredits = _compensationService
                .GetActiveCreditsAsync(customer.Id).Result;
            
            // Calculate total minutes
            var totalMinutes = activeCredits.Sum(c => c.DurationMinutes);
            var maxMinutes = _tenantSettings.MaxCompensationHours * 60;
            
            // Assert
            return totalMinutes <= maxMinutes;
        });
}
```

3. **Property Test: Expiration Never Exceeds Package End**
```csharp
[Property]
public Property CompensationCredit_ExpirationNeverExceedsPackageEnd()
{
    return Prop.ForAll(
        GenerateAppointmentWithPackage(),
        (appointment, package) =>
        {
            // Act
            var credit = _compensationService
                .CreateCompensationCreditAsync(
                    appointment.CustomerId, 
                    appointment.Id).Result;
            
            // Assert
            return credit.ExpiresAt <= package.EndDate;
        });
}
```

4. **Property Test: Compensation Appointment Bypasses Weekly Limit**
```csharp
[Property]
public Property CompensationAppointment_BypassesWeeklyLimit()
{
    return Prop.ForAll(
        GenerateCustomerAtWeeklyLimit(),
        customer =>
        {
            // Arrange: Customer already has max weekly appointments
            var credit = CreateCompensationCredit(customer.Id);
            var dto = CreateAppointmentDto(customer.Id, credit.Id);
            
            // Act: Should succeed despite weekly limit
            var result = _appointmentService
                .CreateCompensationAppointmentAsync(dto).Result;
            
            // Assert
            return result != null && result.IsCompensation;
        });
}
```

5. **Property Test: Active Credits Filtering**
```csharp
[Property]
public Property GetActiveCredits_OnlyReturnsActiveCredits()
{
    return Prop.ForAll(
        GenerateCustomerWithMixedCredits(),
        customer =>
        {
            // Act
            var activeCredits = _compensationService
                .GetActiveCreditsAsync(customer.Id).Result;
            
            // Assert: All returned credits must be active
            return activeCredits.All(c => 
                !c.IsUsed && c.ExpiresAt > DateTime.Now);
        });
}
```

### Integration Testing

**Test Scenarios:**

1. **End-to-End Cancellation Flow**
   - Create appointment → Cancel appointment → Verify credit created → Verify appointment status updated

2. **End-to-End Compensation Appointment Flow**
   - Create appointment → Cancel (creates credit) → Create compensation appointment using credit → Verify credit marked as used

3. **Max Hours Limit Enforcement**
   - Create multiple appointments → Cancel all → Verify total credits don't exceed max hours

4. **Expiration Date Calculation**
   - Test weekly expiration with various start dates
   - Test monthly expiration with various start dates
   - Test package end date constraint

### Test Data Generators

```csharp
public static class TestDataGenerators
{
    public static Gen<Appointment> GenerateScheduledAppointment()
    {
        return from customerId in Gen.Choose(1, 1000)
               from trainerId in Gen.Choose(1, 100)
               from roomId in Gen.Choose(1, 50)
               from dateTime in GenerateFutureDateTime()
               from duration in Gen.Elements(45, 60, 90)
               select new Appointment
               {
                   CustomerId = customerId,
                   TrainerId = trainerId,
                   RoomId = roomId,
                   DateTime = dateTime,
                   DurationMinutes = duration,
                   Status = AppointmentStatus.Scheduled
               };
    }
    
    public static Gen<DateTime> GenerateFutureDateTime()
    {
        return from days in Gen.Choose(1, 365)
               from hours in Gen.Choose(8, 20)
               select DateTime.Now.AddDays(days).Date.AddHours(hours);
    }
    
    public static Gen<(Customer, List<CompensationCredit>)> 
        GenerateCustomerWithMixedCredits()
    {
        return from customer in GenerateCustomer()
               from activeCount in Gen.Choose(0, 5)
               from usedCount in Gen.Choose(0, 5)
               from expiredCount in Gen.Choose(0, 5)
               let activeCredits = GenerateActiveCredits(customer.Id, activeCount)
               let usedCredits = GenerateUsedCredits(customer.Id, usedCount)
               let expiredCredits = GenerateExpiredCredits(customer.Id, expiredCount)
               select (customer, activeCredits.Concat(usedCredits).Concat(expiredCredits).ToList());
    }
}
```

## Implementation Notes

### Performance Considerations

1. **Database Indexes**
   - Index on `CompensationCredits(CustomerId, IsUsed, ExpiresAt)` for fast active credit queries
   - Index on `Appointments(Status, DateTime)` for cancellation reports

2. **Caching Strategy**
   - Cache tenant settings (MaxCompensationHours, ExpirationType) with 1-hour TTL
   - Invalidate customer credit cache on credit creation/usage

3. **Query Optimization**
   - Use `.Include()` for eager loading of navigation properties
   - Project to DTOs to avoid over-fetching

### Security Considerations

1. **Authorization**
   - Only Admin role can cancel appointments
   - Only Admin role can create compensation appointments
   - Tenant isolation enforced at all levels

2. **Input Validation**
   - Validate appointment ID exists and belongs to tenant
   - Validate customer ID exists and belongs to tenant
   - Sanitize all user inputs

3. **Audit Trail**
   - Log all cancellation actions with user ID and timestamp
   - Log all compensation credit creation/usage

### Localization

All user-facing messages should be in Turkish:
- Success messages
- Error messages
- UI labels
- Validation messages

### Accessibility

- Ensure cancel button has proper ARIA labels
- Provide keyboard navigation support
- Use semantic HTML elements
- Ensure sufficient color contrast for status badges
