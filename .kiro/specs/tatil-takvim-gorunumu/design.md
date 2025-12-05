# Design Document

## Overview

Tatil Takvim Görünümü özelliği, mevcut Tatil Günleri sayfasını liste görünümünden aylık takvim görünümüne dönüştürür. Sistem, stüdyo yöneticilerinin tatil günlerini görsel olarak yönetmesini, resmi tatil günlerinde randevu oluşturmasını ve tatil türlerine göre filtreleme yapmasını sağlar.

Bu özellik, mevcut Holiday ve Appointment sistemlerini kullanır ve sadece frontend görünümünü ve kullanıcı etkileşimlerini değiştirir. Calendar sayfası ve mevcut randevu sistemi değiştirilmez.

## Architecture

### High-Level Architecture

```mermaid
graph TB
    A[Holidays Page] --> B[Calendar Component]
    B --> C[Holiday Service]
    B --> D[Appointment Modal]
    C --> E[Holiday Repository]
    D --> F[Appointment Service]
    
    B --> G[Context Menu]
    B --> H[Filter Component]
    B --> I[Tooltip Component]
    
    G --> C
    H --> B
```

### Component Interaction Flow

1. **Sayfa Yükleme**: Holidays.tsx yüklenir, mevcut ay için tatiller çekilir
2. **Takvim Render**: CalendarView component tatilleri takvim formatında gösterir
3. **Sağ Tık**: Context menu açılır, tatil ekleme/çıkarma seçenekleri gösterilir
4. **Filtreleme**: Filter component ile tatil türleri filtrelenir
5. **Randevu Oluşturma**: Resmi tatil gününe tıklanınca AppointmentModal açılır

## Components and Interfaces

### 1. Frontend Components

#### HolidayCalendarView Component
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

interface CalendarDay {
  date: Date;
  isCurrentMonth: boolean;
  isToday: boolean;
  holiday?: HolidayDto;
}
```

#### HolidayContextMenu Component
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

#### HolidayFilterBar Component
```typescript
interface HolidayFilterBarProps {
  filterType: 'all' | 'holiday' | 'official';
  onFilterChange: (type: 'all' | 'holiday' | 'official') => void;
  holidayCount: number;
  officialHolidayCount: number;
}
```

### 2. Backend DTOs (Mevcut)

```csharp
// Mevcut HolidayDto'ya ekleme yapılacak
public class HolidayDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsOfficial { get; set; } // YENİ: Resmi tatil mi?
    public int TenantId { get; set; }
}

// Mevcut CreateHolidayDto'ya ekleme yapılacak
public class CreateHolidayDto
{
    [Required]
    public DateTime Date { get; set; }
    
    [Required]
    public string Description { get; set; } = string.Empty;
    
    public bool IsOfficial { get; set; } // YENİ: Resmi tatil mi?
}
```

### 3. Database Schema Changes

```sql
-- Holiday tablosuna yeni kolon ekleme
ALTER TABLE Holidays
ADD IsOfficial BIT NOT NULL DEFAULT 0;

-- Appointment tablosuna yeni kolon ekleme (resmi tatil randevusu işaretlemek için)
ALTER TABLE Appointments
ADD IsOfficialHolidayAppointment BIT NOT NULL DEFAULT 0;

-- Index ekleme (performans için)
CREATE INDEX IX_Holidays_Date_IsOfficial ON Holidays(Date, IsOfficial);
CREATE INDEX IX_Appointments_IsOfficialHolidayAppointment ON Appointments(IsOfficialHolidayAppointment);
```

## Data Models

### Frontend State Management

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

### Calendar Grid Structure

```typescript
interface CalendarGrid {
  weeks: CalendarWeek[];
  month: number;
  year: number;
}

interface CalendarWeek {
  days: CalendarDay[];
}

interface CalendarDay {
  date: Date;
  dayNumber: number;
  isCurrentMonth: boolean;
  isToday: boolean;
  isWeekend: boolean;
  holiday?: HolidayDto;
  displayClass: 'normal' | 'holiday' | 'official-holiday' | 'today';
}
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system-essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Acceptance Criteria Testing Prework

**1.1 Aylık takvim görünümünü göstermek**
Thoughts: Bu bir UI rendering gereksinimidir. Takvimin 7 gün x 4-6 hafta grid yapısında render edildiğini test edebiliriz.
Testable: yes - example

**1.2 Mevcut ayın tüm günlerini göstermek**
Thoughts: Herhangi bir ay için, takvimin o ayın tüm günlerini içerdiğini doğrulayabiliriz. Bu bir property'dir.
Testable: yes - property

**1.3 Normal tatil günlerini kırmızı renkte göstermek**
Thoughts: UI renk testi. CSS class'ının doğru uygulandığını test edebiliriz.
Testable: yes - example

**1.4 Resmi tatil günlerini turuncu/sarı renkte göstermek**
Thoughts: UI renk testi. CSS class'ının doğru uygulandığını test edebiliriz.
Testable: yes - example

**2.1 Context menu göstermek**
Thoughts: Sağ tık event'inde context menu'nün render edildiğini test edebiliriz.
Testable: yes - example

**2.5 Tatil kaydını oluşturmak veya güncellemek**
Thoughts: Herhangi bir tarih için tatil oluşturulduğunda, API'ye doğru data gönderildiğini test edebiliriz.
Testable: yes - property

**3.5 Sadece seçilen tatil türlerini göstermek**
Thoughts: Filtre seçildiğinde, takvimde sadece o türdeki tatillerin gösterildiğini doğrulayabiliriz.
Testable: yes - property

**4.1 Randevu oluşturma modal'ını açmak**
Thoughts: Resmi tatil gününe tıklandığında modal'ın açıldığını test edebiliriz.
Testable: yes - example

**4.4 Randevuyu normal şekilde kaydetmek**
Thoughts: Resmi tatilde oluşturulan randevunun database'e kaydedildiğini doğrulayabiliriz.
Testable: yes - property

**4.5 Randevuyu "resmi tatil randevusu" olarak işaretlemek**
Thoughts: Resmi tatilde oluşturulan her randevunun IsOfficialHolidayAppointment = true olduğunu doğrulayabiliriz.
Testable: yes - property

**5.1 Bugünün tarihini vurgulamak**
Thoughts: Takvimde bugünün tarihinin özel CSS class'ı aldığını test edebiliriz.
Testable: yes - example

**6.1 Tatil açıklamasını tooltip olarak göstermek**
Thoughts: Hover event'inde tooltip'in render edildiğini test edebiliriz.
Testable: yes - example

**7.5 O ayın tatil günlerini yüklemek**
Thoughts: Ay değiştirildiğinde, API'den o ayın tatillerinin çekildiğini doğrulayabiliriz.
Testable: yes - property

**8.1 Randevuyu "IsOfficialHolidayAppointment" olarak işaretlemek**
Thoughts: Bu 4.5 ile aynı property.
Testable: yes - property (duplicate)

**8.2 Resmi tatil randevularını fazla mesai olarak hesaplamak**
Thoughts: Prim hesaplama servisinde, IsOfficialHolidayAppointment=true olan randevuların fazla mesai olarak hesaplandığını doğrulayabiliriz.
Testable: yes - property

### Property Reflection

Redundant properties:
- Property 8.1 ve 4.5 aynı şeyi test ediyor (randevuyu resmi tatil olarak işaretleme)
- Bunları tek property'de birleştirebiliriz

### Correctness Properties

**Property 1: Calendar grid completeness**
*For any* month and year, the calendar grid should contain all days of that month
**Validates: Requirements 1.2**

**Property 2: Holiday filtering**
*For any* filter selection (all/holiday/official), the displayed holidays should match the filter criteria
**Validates: Requirements 3.5**

**Property 3: Holiday creation persistence**
*For any* date and holiday type, creating a holiday should result in a database record with correct IsOfficial flag
**Validates: Requirements 2.5**

**Property 4: Official holiday appointment marking**
*For any* appointment created on an official holiday date, the appointment should have IsOfficialHolidayAppointment = true
**Validates: Requirements 4.5, 8.1**

**Property 5: Overtime calculation for official holidays**
*For any* appointment with IsOfficialHolidayAppointment = true, the bonus calculation should treat it as overtime
**Validates: Requirements 8.2**

**Property 6: Month navigation data loading**
*For any* month change, the system should load holidays for the new month from the API
**Validates: Requirements 7.5**

## Error Handling

### Frontend Error Handling

1. **API Errors**
   - Network failures: Show toast error, retry option
   - 404 Not Found: Show empty calendar
   - 401 Unauthorized: Redirect to login
   - 500 Server Error: Show error message, log to console

2. **Context Menu Errors**
   - Click outside: Close menu
   - Invalid date: Show error toast
   - Duplicate holiday: Show warning, ask to update

3. **Appointment Modal Errors**
   - Modal close: Clean up state
   - Validation errors: Show inline errors
   - Save failures: Show error toast, keep modal open

### Backend Error Handling

1. **Holiday Creation**
   - Duplicate date: Return 400 with message
   - Invalid date: Return 400 with validation error
   - Database error: Return 500, log error

2. **Appointment Creation on Official Holiday**
   - No trainer available: Return 400 with message
   - Invalid date: Return 400 with validation error
   - Holiday not found: Create appointment anyway (holiday check is optional)

## Testing Strategy

### Unit Testing

1. **Calendar Grid Generation**
   - Test month grid generation for various months
   - Test week calculation
   - Test day classification (current month, today, weekend)

2. **Holiday Filtering**
   - Test filter logic for all/holiday/official
   - Test empty state handling
   - Test multiple holidays on same day

3. **Date Utilities**
   - Test date formatting
   - Test month navigation
   - Test today detection

### Integration Testing

1. **Holiday CRUD Operations**
   - Create holiday via context menu
   - Update holiday type
   - Delete holiday
   - Load holidays for month

2. **Appointment Creation Flow**
   - Click official holiday date
   - Fill appointment form
   - Verify IsOfficialHolidayAppointment flag
   - Verify appointment appears in calendar

3. **Filter and Navigation**
   - Change filter, verify display
   - Navigate months, verify data loading
   - Combine filter and navigation

## Implementation Notes

### Frontend Implementation

#### Calendar Grid Algorithm

```typescript
function generateCalendarGrid(year: number, month: number): CalendarGrid {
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
```

#### Context Menu Positioning

```typescript
function handleContextMenu(e: React.MouseEvent, date: Date) {
  e.preventDefault();
  const x = e.clientX;
  const y = e.clientY;
  
  // Adjust if menu would go off-screen
  const menuWidth = 200;
  const menuHeight = 120;
  const adjustedX = x + menuWidth > window.innerWidth ? x - menuWidth : x;
  const adjustedY = y + menuHeight > window.innerHeight ? y - menuHeight : y;
  
  setContextMenu({
    visible: true,
    position: { x: adjustedX, y: adjustedY },
    date,
    existingHoliday: findHolidayForDate(date)
  });
}
```

### Backend Implementation

#### Holiday Service Update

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
```

#### Appointment Service Update

```csharp
public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto)
{
    // ... existing validation ...
    
    // Check if appointment date is an official holiday
    var holiday = await _holidayRepository.GetByDateAsync(dto.DateTime.Date);
    var isOfficialHoliday = holiday?.IsOfficial ?? false;
    
    var appointment = new Appointment
    {
        // ... existing fields ...
        IsOfficialHolidayAppointment = isOfficialHoliday // NEW
    };
    
    // ... rest of creation logic ...
}
```

### CSS Styling

```css
.calendar-day {
  border: 1px solid #e0e0e0;
  padding: 8px;
  min-height: 80px;
  cursor: pointer;
  transition: background-color 0.2s;
}

.calendar-day.today {
  border: 2px solid #2196F3;
  box-shadow: 0 0 8px rgba(33, 150, 243, 0.3);
}

.calendar-day.holiday {
  background-color: #ffebee;
  border-color: #f44336;
}

.calendar-day.official-holiday {
  background-color: #fff3e0;
  border-color: #ff9800;
}

.calendar-day.holiday:hover,
.calendar-day.official-holiday:hover {
  opacity: 0.8;
  transform: scale(1.02);
}

.calendar-day.other-month {
  opacity: 0.4;
}

.context-menu {
  position: fixed;
  background: white;
  border: 1px solid #ccc;
  border-radius: 4px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.15);
  z-index: 1000;
}

.context-menu-item {
  padding: 8px 16px;
  cursor: pointer;
  transition: background-color 0.2s;
}

.context-menu-item:hover {
  background-color: #f5f5f5;
}
```

## Migration Strategy

### Phase 1: Backend Updates
1. Add IsOfficial column to Holidays table
2. Add IsOfficialHolidayAppointment column to Appointments table
3. Update Holiday DTOs and service
4. Update Appointment service to check official holidays

### Phase 2: Frontend Components
1. Create HolidayCalendarView component
2. Create HolidayContextMenu component
3. Create HolidayFilterBar component
4. Add calendar grid generation utilities

### Phase 3: Integration
1. Update Holidays.tsx to use new components
2. Integrate with existing AppointmentModal
3. Update API calls to include IsOfficial flag
4. Test all interactions

### Phase 4: Bonus Calculation Update
1. Update BonusCalculationService to check IsOfficialHolidayAppointment
2. Update PrimReportingService to show official holiday overtime
3. Add tests for overtime calculation

## Dependencies

- **React**: Frontend framework
- **date-fns**: Date manipulation and formatting
- **Existing AppointmentModal**: Reuse for appointment creation
- **Existing Holiday API**: Extend with IsOfficial support
- **Existing Appointment API**: Extend with IsOfficialHolidayAppointment support

## Performance Considerations

1. **Calendar Rendering**: Memoize calendar grid generation
2. **Holiday Loading**: Load only current month's holidays
3. **Context Menu**: Use React Portal for better performance
4. **Filter**: Client-side filtering (holidays already loaded)
5. **Tooltip**: Debounce hover events

