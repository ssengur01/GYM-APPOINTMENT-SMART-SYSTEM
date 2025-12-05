# Holiday Calendar Feature - Technical Documentation

## Overview

This document provides technical details about the Holiday Calendar feature implementation, including architecture, data models, API endpoints, and integration points.

## Table of Contents

1. [Architecture](#architecture)
2. [Database Schema](#database-schema)
3. [Backend Implementation](#backend-implementation)
4. [Frontend Implementation](#frontend-implementation)
5. [API Endpoints](#api-endpoints)
6. [Bonus Calculation Integration](#bonus-calculation-integration)
7. [Testing](#testing)
8. [Migration Guide](#migration-guide)

---

## Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                      Frontend (React)                        │
├─────────────────────────────────────────────────────────────┤
│  Holidays.tsx                                                │
│    ├── HolidayCalendarView                                   │
│    │     ├── CalendarDay                                     │
│    │     └── Tooltip                                         │
│    ├── HolidayContextMenu                                    │
│    ├── HolidayFilterBar                                      │
│    ├── MonthNavigator                                        │
│    └── AppointmentModal (existing)                           │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                    Backend API (.NET)                        │
├─────────────────────────────────────────────────────────────┤
│  Controllers                                                 │
│    ├── HolidayController                                     │
│    └── AppointmentController                                 │
│                                                              │
│  Services                                                    │
│    ├── HolidayService                                        │
│    ├── AppointmentService                                    │
│    ├── BonusCalculationService                              │
│    └── PrimReportingService                                  │
│                                                              │
│  Repositories                                                │
│    ├── HolidayRepository                                     │
│    └── AppointmentRepository                                 │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                    Database (SQL Server)                     │
├─────────────────────────────────────────────────────────────┤
│  Tables                                                      │
│    ├── Holidays (+ IsOfficial column)                       │
│    └── Appointments (+ IsOfficialHolidayAppointment column) │
└─────────────────────────────────────────────────────────────┘
```

### Component Interaction Flow

1. **Page Load**: `Holidays.tsx` loads → fetches holidays for current month
2. **Calendar Render**: `HolidayCalendarView` generates calendar grid → renders `CalendarDay` components
3. **Right-Click**: User right-clicks → `HolidayContextMenu` opens → holiday created/deleted
4. **Filter**: User selects filter → `HolidayFilterBar` updates → calendar re-renders with filtered data
5. **Appointment**: User clicks official holiday → `AppointmentModal` opens → appointment created with `IsOfficialHolidayAppointment = true`

---

## Database Schema

### Holidays Table Changes

```sql
-- Migration: 20251128090613_AddHolidayAndAppointmentOfficialFlags

ALTER TABLE Holidays
ADD IsOfficial BIT NOT NULL DEFAULT 0;

CREATE INDEX IX_Holidays_Date_IsOfficial 
ON Holidays(Date, IsOfficial);
```

**Column Details:**
- `IsOfficial` (BIT): 
  - `0` = Regular holiday (studio closed, no operations)
  - `1` = Official holiday (appointments allowed, overtime pay)

### Appointments Table Changes

```sql
ALTER TABLE Appointments
ADD IsOfficialHolidayAppointment BIT NOT NULL DEFAULT 0;

CREATE INDEX IX_Appointments_IsOfficialHolidayAppointment 
ON Appointments(IsOfficialHolidayAppointment);
```

**Column Details:**
- `IsOfficialHolidayAppointment` (BIT):
  - `0` = Regular appointment
  - `1` = Appointment created on official holiday (overtime)

### Entity Relationships

```
Tenant (1) ──────── (*) Holiday
                         ├── Id
                         ├── TenantId
                         ├── Date
                         ├── Description
                         └── IsOfficial (NEW)

Tenant (1) ──────── (*) Appointment
                         ├── Id
                         ├── TenantId
                         ├── DateTime
                         ├── CustomerId
                         ├── TrainerId
                         ├── RoomId
                         ├── Status
                         └── IsOfficialHolidayAppointment (NEW)
```

---

## Backend Implementation

### DTOs

#### HolidayDto
```csharp
public class HolidayDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsOfficial { get; set; } // NEW
    public int TenantId { get; set; }
}
```

#### CreateHolidayDto
```csharp
public class CreateHolidayDto
{
    [Required]
    public DateTime Date { get; set; }
    
    [Required]
    public string Description { get; set; } = string.Empty;
    
    public bool IsOfficial { get; set; } // NEW
}
```

#### UpdateHolidayDto
```csharp
public class UpdateHolidayDto
{
    [Required]
    public DateTime Date { get; set; }
    
    [Required]
    public string Description { get; set; } = string.Empty;
    
    public bool IsOfficial { get; set; } // NEW
}
```

#### AppointmentDto
```csharp
public class AppointmentDto
{
    // ... existing properties ...
    public bool IsOfficialHolidayAppointment { get; set; } // NEW (read-only)
}
```

### Services

#### HolidayService

**Key Methods:**

```csharp
public async Task<HolidayDto> CreateHolidayAsync(CreateHolidayDto dto)
{
    // Check for duplicate
    var existing = await _holidayRepository.GetByDateAsync(dto.Date);
    if (existing != null)
    {
        throw new InvalidOperationException("Bu tarihte zaten bir tatil günü tanımlı");
    }
    
    var holiday = new Holiday
    {
        TenantId = _tenantService.GetCurrentTenantId(),
        Date = dto.Date.Date, // Normalize to date only
        Description = dto.Description,
        IsOfficial = dto.IsOfficial // NEW
    };
    
    var created = await _holidayRepository.CreateAsync(holiday);
    return MapToDto(created);
}

public async Task<HolidayDto> UpdateHolidayAsync(int id, UpdateHolidayDto dto)
{
    var holiday = await _holidayRepository.GetByIdAsync(id);
    if (holiday == null)
    {
        throw new NotFoundException("Tatil günü bulunamadı");
    }
    
    holiday.Date = dto.Date.Date;
    holiday.Description = dto.Description;
    holiday.IsOfficial = dto.IsOfficial; // NEW
    
    var updated = await _holidayRepository.UpdateAsync(holiday);
    return MapToDto(updated);
}
```

#### AppointmentService

**Key Changes:**

```csharp
public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto)
{
    // ... existing validation ...
    
    // Check if appointment date is an official holiday
    var holiday = await _holidayRepository.GetByDateAsync(dto.DateTime.Date);
    var isOfficialHoliday = holiday?.IsOfficial ?? false;
    
    // Validate: cannot create appointment on regular holiday
    if (holiday != null && !holiday.IsOfficial)
    {
        throw new InvalidOperationException("Normal tatil günlerinde randevu oluşturulamaz");
    }
    
    var appointment = new Appointment
    {
        // ... existing fields ...
        IsOfficialHolidayAppointment = isOfficialHoliday // NEW
    };
    
    var created = await _appointmentRepository.CreateAsync(appointment);
    return MapToDto(created);
}
```

#### BonusCalculationService

**Key Changes:**

```csharp
public async Task<decimal> CalculateTrainerBonusAsync(int trainerId, DateTime startDate, DateTime endDate)
{
    var appointments = await _appointmentRepository
        .GetByTrainerAndDateRangeAsync(trainerId, startDate, endDate);
    
    decimal regularBonus = 0;
    decimal overtimeBonus = 0;
    
    foreach (var appointment in appointments)
    {
        if (appointment.Status != AppointmentStatus.Completed)
            continue;
            
        var bonusAmount = await GetBonusAmountForAppointment(appointment);
        
        if (appointment.IsOfficialHolidayAppointment) // NEW
        {
            // Apply overtime multiplier
            overtimeBonus += bonusAmount * _overtimeMultiplier;
        }
        else
        {
            regularBonus += bonusAmount;
        }
    }
    
    return regularBonus + overtimeBonus;
}
```

#### PrimReportingService

**Key Changes:**

```csharp
public async Task<PrimReportDto> GetTrainerPrimReportAsync(int trainerId, int month, int year)
{
    var appointments = await _appointmentRepository
        .GetByTrainerAndMonthAsync(trainerId, month, year);
    
    var regularAppointments = appointments
        .Where(a => !a.IsOfficialHolidayAppointment)
        .ToList();
        
    var officialHolidayAppointments = appointments
        .Where(a => a.IsOfficialHolidayAppointment) // NEW
        .ToList();
    
    return new PrimReportDto
    {
        TrainerId = trainerId,
        Month = month,
        Year = year,
        RegularAppointmentCount = regularAppointments.Count,
        RegularBonus = CalculateRegularBonus(regularAppointments),
        OfficialHolidayAppointmentCount = officialHolidayAppointments.Count, // NEW
        OfficialHolidayBonus = CalculateOvertimeBonus(officialHolidayAppointments), // NEW
        TotalBonus = CalculateRegularBonus(regularAppointments) + 
                     CalculateOvertimeBonus(officialHolidayAppointments)
    };
}
```

---

## Frontend Implementation

### Components

#### HolidayCalendarView

**Location**: `client/src/components/Holidays/HolidayCalendarView.tsx`

**Props:**
```typescript
interface HolidayCalendarViewProps {
  holidays: HolidayDto[];
  selectedDate: Date;
  onDateChange: (date: Date) => void;
  onHolidayCreate: (date: Date, isOfficial: boolean, description: string) => void;
  onHolidayDelete: (holidayId: number) => void;
  onAppointmentCreate: (date: Date) => void;
  filterType: 'all' | 'holiday' | 'official';
}
```

**Key Features:**
- Generates calendar grid using `generateCalendarGrid` utility
- Renders 7 columns (days) × 4-6 rows (weeks)
- Applies color coding based on holiday type
- Handles click and right-click events

#### CalendarDay

**Location**: `client/src/components/Holidays/CalendarDay.tsx`

**Props:**
```typescript
interface CalendarDayProps {
  date: Date;
  isCurrentMonth: boolean;
  isToday: boolean;
  holiday?: HolidayDto;
  onClick: () => void;
  onContextMenu: (e: React.MouseEvent) => void;
}
```

**Styling Classes:**
- `.calendar-day` - Base style
- `.calendar-day.today` - Blue border for today
- `.calendar-day.holiday` - Red background for regular holiday
- `.calendar-day.official-holiday` - Orange background for official holiday
- `.calendar-day.other-month` - Faded for days outside current month

#### HolidayContextMenu

**Location**: `client/src/components/Holidays/HolidayContextMenu.tsx`

**Props:**
```typescript
interface HolidayContextMenuProps {
  position: { x: number; y: number };
  date: Date;
  existingHoliday?: HolidayDto;
  onMarkAsHoliday: () => void;
  onMarkAsOfficialHoliday: () => void;
  onRemoveHoliday: () => void;
  onClose: () => void;
}
```

**Features:**
- Positioned at mouse click coordinates
- Adjusts position if near screen edge
- Closes on click outside
- Shows different options based on existing holiday

#### HolidayFilterBar

**Location**: `client/src/components/Holidays/HolidayFilterBar.tsx`

**Props:**
```typescript
interface HolidayFilterBarProps {
  filterType: 'all' | 'holiday' | 'official';
  onFilterChange: (type: 'all' | 'holiday' | 'official') => void;
  holidayCount: number;
  officialHolidayCount: number;
}
```

**Features:**
- Three filter buttons
- Shows count for each type
- Highlights active filter

### Utilities

#### Calendar Grid Generation

**Location**: `client/src/utils/calendarUtils.ts`

```typescript
export function generateCalendarGrid(year: number, month: number): CalendarGrid {
  const firstDay = new Date(year, month, 1);
  const lastDay = new Date(year, month + 1, 0);
  const startDate = new Date(firstDay);
  startDate.setDate(startDate.getDate() - firstDay.getDay()); // Start from Sunday
  
  const weeks: CalendarWeek[] = [];
  let currentDate = new Date(startDate);
  
  while (currentDate <= lastDay || weeks.length < 6) {
    const week: CalendarDay[] = [];
    for (let i = 0; i < 7; i++) {
      week.push({
        date: new Date(currentDate),
        dayNumber: currentDate.getDate(),
        isCurrentMonth: currentDate.getMonth() === month,
        isToday: isToday(currentDate),
        isWeekend: currentDate.getDay() === 0 || currentDate.getDay() === 6
      });
      currentDate.setDate(currentDate.getDate() + 1);
    }
    weeks.push({ days: week });
    if (currentDate.getMonth() !== month && weeks.length >= 4) break;
  }
  
  return { weeks, month, year };
}

export function isToday(date: Date): boolean {
  const today = new Date();
  return date.getDate() === today.getDate() &&
         date.getMonth() === today.getMonth() &&
         date.getFullYear() === today.getFullYear();
}

export function isSameDay(date1: Date, date2: Date): boolean {
  return date1.getDate() === date2.getDate() &&
         date1.getMonth() === date2.getMonth() &&
         date1.getFullYear() === date2.getFullYear();
}
```

### State Management

**Location**: `client/src/pages/Holidays.tsx`

```typescript
interface HolidaysPageState {
  currentDate: Date;
  holidays: HolidayDto[];
  filterType: 'all' | 'holiday' | 'official';
  loading: boolean;
  contextMenu: {
    visible: boolean;
    position: { x: number; y: number };
    date: Date | null;
    existingHoliday?: HolidayDto;
  };
  appointmentModal: {
    visible: boolean;
    selectedDate: Date | null;
  };
}
```

---

## API Endpoints

### Holiday Endpoints

#### GET /api/holidays
Get all holidays for tenant

**Response:**
```json
[
  {
    "id": 1,
    "date": "2025-01-01",
    "description": "New Year",
    "isOfficial": true,
    "tenantId": 1
  }
]
```

#### GET /api/holidays/{id}
Get holiday by ID

#### POST /api/holidays
Create new holiday

**Request:**
```json
{
  "date": "2025-01-01",
  "description": "New Year",
  "isOfficial": true
}
```

#### PUT /api/holidays/{id}
Update holiday

**Request:**
```json
{
  "date": "2025-01-01",
  "description": "New Year's Day",
  "isOfficial": true
}
```

#### DELETE /api/holidays/{id}
Delete holiday

### Appointment Endpoints

#### POST /api/appointments
Create appointment (with official holiday check)

**Request:**
```json
{
  "customerId": 1,
  "trainerId": 2,
  "roomId": 3,
  "dateTime": "2025-01-01T10:00:00",
  "durationMinutes": 60
}
```

**Response:**
```json
{
  "id": 123,
  "customerId": 1,
  "trainerId": 2,
  "roomId": 3,
  "dateTime": "2025-01-01T10:00:00",
  "status": "Scheduled",
  "isOfficialHolidayAppointment": true
}
```

---

## Bonus Calculation Integration

### Overtime Multiplier Configuration

The overtime multiplier is configured in tenant settings:

```csharp
public class Tenant
{
    // ... existing properties ...
    public decimal OvertimeMultiplier { get; set; } = 1.5m; // Default 1.5x
}
```

### Bonus Calculation Flow

```
1. Appointment Created on Official Holiday
   ↓
2. IsOfficialHolidayAppointment = true
   ↓
3. Bonus Calculation Service
   ↓
4. Apply Overtime Multiplier
   ↓
5. Add to Prim Report
```

### Example Calculation

```
Regular Appointment: 100 TL
Official Holiday Appointment: 100 TL × 1.5 = 150 TL

Trainer has:
- 20 regular appointments = 20 × 100 = 2000 TL
- 3 official holiday appointments = 3 × 150 = 450 TL
- Total = 2450 TL
```

---

## Testing

### Unit Tests

**Location**: `tests/SporSalonuRandevuSistemi.Tests/`

#### HolidayApiTests.cs
```csharp
[Fact]
public async Task CreateHoliday_WithIsOfficial_ShouldSaveCorrectly()
{
    // Arrange
    var dto = new CreateHolidayDto
    {
        Date = new DateTime(2025, 1, 1),
        Description = "New Year",
        IsOfficial = true
    };
    
    // Act
    var result = await _holidayService.CreateHolidayAsync(dto);
    
    // Assert
    Assert.True(result.IsOfficial);
}
```

#### AppointmentApiTests.cs
```csharp
[Fact]
public async Task CreateAppointment_OnOfficialHoliday_ShouldMarkAsOfficialHolidayAppointment()
{
    // Arrange
    await CreateOfficialHoliday(new DateTime(2025, 1, 1));
    var dto = new CreateAppointmentDto
    {
        DateTime = new DateTime(2025, 1, 1, 10, 0, 0),
        // ... other fields
    };
    
    // Act
    var result = await _appointmentService.CreateAppointmentAsync(dto);
    
    // Assert
    Assert.True(result.IsOfficialHolidayAppointment);
}
```

### Integration Tests

**Location**: `client/src/pages/Holidays.integration.test.tsx`

```typescript
describe('Holiday Calendar Integration', () => {
  it('should create official holiday appointment', async () => {
    // Arrange
    render(<Holidays />);
    const officialHolidayDay = screen.getByTestId('calendar-day-2025-01-01');
    
    // Act
    fireEvent.click(officialHolidayDay);
    
    // Assert
    expect(screen.getByText('Create Appointment')).toBeInTheDocument();
  });
});
```

---

## Migration Guide

### Database Migration

```bash
# Apply migration
dotnet ef database update

# Rollback if needed
dotnet ef database update <previous-migration-name>
```

### Data Migration

If you have existing holidays and want to mark some as official:

```sql
-- Mark specific holidays as official
UPDATE Holidays
SET IsOfficial = 1
WHERE Description LIKE '%Bayram%' 
   OR Description LIKE '%Festival%'
   OR Description LIKE '%National%';
```

### Frontend Deployment

1. Build frontend:
```bash
cd client
npm run build
```

2. Deploy to server

3. Clear browser cache for users

---

## Performance Considerations

### Database Indexes

```sql
-- Existing indexes
CREATE INDEX IX_Holidays_TenantId ON Holidays(TenantId);
CREATE INDEX IX_Holidays_Date ON Holidays(Date);

-- New indexes
CREATE INDEX IX_Holidays_Date_IsOfficial ON Holidays(Date, IsOfficial);
CREATE INDEX IX_Appointments_IsOfficialHolidayAppointment 
ON Appointments(IsOfficialHolidayAppointment);
```

### Caching Strategy

- Cache holidays for current month (5 minute TTL)
- Invalidate cache on holiday create/update/delete
- Use memory cache for frequently accessed data

### Query Optimization

```csharp
// Efficient query for official holidays
var officialHolidays = await _context.Holidays
    .Where(h => h.TenantId == tenantId && h.IsOfficial)
    .OrderBy(h => h.Date)
    .ToListAsync();

// Efficient query for overtime appointments
var overtimeAppointments = await _context.Appointments
    .Where(a => a.TenantId == tenantId && 
                a.IsOfficialHolidayAppointment &&
                a.DateTime >= startDate &&
                a.DateTime <= endDate)
    .Include(a => a.Trainer)
    .ToListAsync();
```

---

## Troubleshooting

### Common Issues

#### Issue: Appointments not marked as official holiday
**Solution**: Check that holiday exists for the date and `IsOfficial = true`

#### Issue: Bonus calculation incorrect
**Solution**: Verify `OvertimeMultiplier` in tenant settings

#### Issue: Context menu not appearing
**Solution**: Check browser console for JavaScript errors, verify event handlers

#### Issue: Calendar not loading
**Solution**: Check API endpoint, verify authentication, check network tab

---

## Future Enhancements

1. **Bulk Holiday Import**: Import holidays from CSV/Excel
2. **Holiday Templates**: Pre-defined holiday sets (national holidays, religious festivals)
3. **Multi-day Holidays**: Support for holiday ranges
4. **Holiday Notifications**: Notify trainers about upcoming official holidays
5. **Custom Overtime Rates**: Different rates for different holiday types

---

## References

- [Requirements Document](.kiro/specs/tatil-takvim-gorunumu/requirements.md)
- [Design Document](.kiro/specs/tatil-takvim-gorunumu/design.md)
- [Tasks Document](.kiro/specs/tatil-takvim-gorunumu/tasks.md)

---

**Version**: 1.0  
**Last Updated**: November 2025  
**Maintained By**: Development Team
