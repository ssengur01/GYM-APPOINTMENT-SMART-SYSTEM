# Holiday Calendar View Component

## Overview
The HolidayCalendarView component displays holidays in a monthly calendar grid format with color-coded holiday types and interactive features.

## Features Implemented

### ✅ Task 8 Requirements
1. **Monthly calendar grid rendering** - Uses `generateCalendarGrid` utility to create a 7-day x 4-6 week grid
2. **Day rendering** - Each day is rendered with appropriate styling and interactivity
3. **Color-coded holidays**:
   - Regular holidays: Red background (#ffebee with #f44336 border)
   - Official holidays: Orange/yellow background (#fff3e0 with #ff9800 border)
4. **Today highlighting** - Blue border (#2196F3) with shadow effect
5. **Hover tooltip support** - Shows holiday description and type on hover

## Component Props

```typescript
interface HolidayCalendarViewProps {
  holidays: HolidayDto[];           // Array of holidays to display
  selectedDate: Date;                // Current month/year to display
  onDateClick: (date: Date) => void; // Handler for day clicks
  onDateRightClick: (date: Date, event: React.MouseEvent) => void; // Handler for right-clicks
  filterType: 'all' | 'holiday' | 'official'; // Filter type for holidays
}
```

## Holiday DTO

```typescript
interface HolidayDto {
  id: number;
  date: string;        // ISO date string
  description: string; // Holiday name/description
  isOfficial: boolean; // true for official holidays, false for regular holidays
}
```

## Usage Example

```tsx
import HolidayCalendarView from './components/Holidays/HolidayCalendarView';

function HolidaysPage() {
  const [selectedDate, setSelectedDate] = useState(new Date());
  const [holidays, setHolidays] = useState<HolidayDto[]>([]);
  const [filterType, setFilterType] = useState<'all' | 'holiday' | 'official'>('all');

  const handleDateClick = (date: Date) => {
    // Handle date click (e.g., open appointment modal for official holidays)
  };

  const handleDateRightClick = (date: Date, event: React.MouseEvent) => {
    // Handle right-click (e.g., show context menu to add/remove holiday)
  };

  return (
    <HolidayCalendarView
      holidays={holidays}
      selectedDate={selectedDate}
      onDateClick={handleDateClick}
      onDateRightClick={handleDateRightClick}
      filterType={filterType}
    />
  );
}
```

## Styling

The component uses CSS classes for styling:
- `.calendar-day` - Base day cell
- `.today` - Today's date (blue border)
- `.holiday` - Regular holiday (red)
- `.official-holiday` - Official holiday (orange)
- `.other-month` - Days from adjacent months (grayed out)

## Responsive Design

The component is fully responsive with breakpoints at:
- Desktop: Full size (100px min-height)
- Tablet (768px): Medium size (80px min-height)
- Mobile (480px): Compact size (60px min-height)

## Integration with Existing Code

The component integrates with:
- `calendarUtils.ts` - For calendar grid generation and date utilities
- `Tooltip.tsx` - For hover tooltips
- Existing Holiday API structure (extended with `isOfficial` field)

---

# Holiday Filter Bar Component

## Overview
The HolidayFilterBar component provides filtering options to display different types of holidays in the calendar view.

## Features Implemented

### ✅ Task 11 Requirements
1. **"Tüm Tatiller" filter option** - Shows all holidays (regular + official)
2. **"Sadece Tatil Günleri" filter option** - Shows only regular holidays
3. **"Sadece Resmi Tatiller" filter option** - Shows only official holidays
4. **Active filter highlighting** - Active filter button is highlighted with blue background
5. **Holiday count display** - Shows count badges for each filter type

## Component Props

```typescript
interface HolidayFilterBarProps {
  filterType: 'all' | 'holiday' | 'official'; // Current active filter
  onFilterChange: (type: FilterType) => void;  // Handler for filter changes
  holidayCount: number;                        // Count of regular holidays
  officialHolidayCount: number;                // Count of official holidays
}
```

## Usage Example

```tsx
import HolidayFilterBar from './components/Holidays/HolidayFilterBar';

function HolidaysPage() {
  const [filterType, setFilterType] = useState<'all' | 'holiday' | 'official'>('all');
  const [holidays, setHolidays] = useState<HolidayDto[]>([]);

  // Calculate counts
  const holidayCount = holidays.filter(h => !h.isOfficial).length;
  const officialHolidayCount = holidays.filter(h => h.isOfficial).length;

  return (
    <HolidayFilterBar
      filterType={filterType}
      onFilterChange={setFilterType}
      holidayCount={holidayCount}
      officialHolidayCount={officialHolidayCount}
    />
  );
}
```

## Styling

The component uses CSS classes for styling:
- `.filter-button` - Base filter button
- `.active` - Active filter (blue background)
- `.filter-label` - Filter text label
- `.filter-count` - Count badge

## Visual Design

- **Default state**: White background with gray border
- **Hover state**: Slight elevation with shadow
- **Active state**: Blue background (#2196F3) with white text
- **Count badges**: Rounded pills showing holiday counts

## Responsive Design

The component is fully responsive with breakpoints at:
- Desktop: Horizontal layout with gap
- Tablet (768px): Slightly smaller buttons
- Mobile (480px): Vertical stack, full-width buttons

---

# Month Navigator Component

## Overview
The MonthNavigator component provides navigation controls for moving between months in the holiday calendar view.

## Features Implemented

### ✅ Task 12 Requirements
1. **Previous month button** - Navigate to the previous month with left arrow icon
2. **Next month button** - Navigate to the next month with right arrow icon
3. **Return to today button** - Jump back to the current month with "Bugün" button
4. **Month/year display** - Shows current month and year in Turkish format
5. **Month change events** - Triggers callbacks for month navigation

## Component Props

```typescript
interface MonthNavigatorProps {
  currentDate: Date;                // Current date being displayed
  onPreviousMonth: () => void;      // Handler for previous month button
  onNextMonth: () => void;          // Handler for next month button
  onToday: () => void;              // Handler for today button
}
```

## Usage Example

```tsx
import MonthNavigator from './components/Holidays/MonthNavigator';

function HolidaysPage() {
  const [currentDate, setCurrentDate] = useState(new Date());

  const handlePreviousMonth = () => {
    setCurrentDate((prevDate) => {
      const newDate = new Date(prevDate);
      newDate.setMonth(newDate.getMonth() - 1);
      return newDate;
    });
  };

  const handleNextMonth = () => {
    setCurrentDate((prevDate) => {
      const newDate = new Date(prevDate);
      newDate.setMonth(newDate.getMonth() + 1);
      return newDate;
    });
  };

  const handleToday = () => {
    setCurrentDate(new Date());
  };

  return (
    <MonthNavigator
      currentDate={currentDate}
      onPreviousMonth={handlePreviousMonth}
      onNextMonth={handleNextMonth}
      onToday={handleToday}
    />
  );
}
```

## Styling

The component uses CSS classes for styling:
- `.month-navigator` - Container with flexbox layout
- `.nav-button` - Base navigation button
- `.nav-button-prev` - Previous month button
- `.nav-button-next` - Next month button
- `.nav-button-today` - Today button (blue background)
- `.month-display` - Month/year display area
- `.month-year-text` - Month/year text

## Visual Design

- **Navigation buttons**: White background with gray border, arrow icons
- **Today button**: Blue background (#2196F3) with white text
- **Month display**: White background with centered text
- **Hover effects**: Slight elevation with shadow
- **Active state**: Pressed down effect

## Responsive Design

The component is fully responsive with breakpoints at:
- Desktop: Horizontal layout with all buttons in a row
- Tablet (768px): Slightly smaller buttons and text
- Mobile (480px): Wraps "Bugün" button to full width below navigation

## Accessibility

- All buttons have `aria-label` attributes for screen readers
- Buttons have `title` attributes for tooltips
- Keyboard navigation supported
- Focus states visible

## Integration

The component integrates with:
- `calendarUtils.ts` - Uses `formatMonthYear` for month/year display
- Works seamlessly with HolidayCalendarView for month navigation

## Files Created

1. `HolidayCalendarView.tsx` - Main calendar component
2. `HolidayCalendarView.css` - Calendar styles
3. `HolidayCalendarView.example.tsx` - Calendar usage example
4. `HolidayFilterBar.tsx` - Filter bar component
5. `HolidayFilterBar.css` - Filter bar styles
6. `HolidayFilterBar.example.tsx` - Filter bar usage example
7. `MonthNavigator.tsx` - Month navigation component
8. `MonthNavigator.css` - Month navigator styles
9. `MonthNavigator.example.tsx` - Month navigator usage example
10. `README.md` - This documentation

## Requirements Validated

### HolidayCalendarView
- ✅ Requirement 1.1: Monthly calendar view display
- ✅ Requirement 1.2: Show all days of current month
- ✅ Requirement 1.3: Red color for regular holidays
- ✅ Requirement 1.4: Orange/yellow color for official holidays
- ✅ Requirement 5.1: Highlight today's date
- ✅ Requirement 6.1: Tooltip on hover showing holiday details

### HolidayFilterBar
- ✅ Requirement 3.1: Display filter list above calendar
- ✅ Requirement 3.2: "Tüm Tatiller" option
- ✅ Requirement 3.3: "Sadece Tatil Günleri" option
- ✅ Requirement 3.4: "Sadece Resmi Tatiller" option
- ✅ Active filter highlighting
- ✅ Holiday count display

### MonthNavigator
- ✅ Requirement 7.1: Display month and year selector
- ✅ Requirement 7.2: Previous month button
- ✅ Requirement 7.3: Next month button
- ✅ Requirement 7.4: Return to today button
- ✅ Month change event handling
