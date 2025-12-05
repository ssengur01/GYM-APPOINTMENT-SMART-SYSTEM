# Holiday Calendar User Guide

## Table of Contents
1. [Overview](#overview)
2. [Holiday Calendar View](#holiday-calendar-view)
3. [Adding and Managing Holidays](#adding-and-managing-holidays)
4. [Creating Appointments on Official Holidays](#creating-appointments-on-official-holidays)
5. [Filtering and Navigation](#filtering-and-navigation)
6. [Bonus Calculation Changes](#bonus-calculation-changes)

---

## Overview

The Holiday Calendar feature allows studio administrators to visually manage holiday days. With this feature you can:

- View holiday days in a monthly calendar view
- Quickly add holiday days using right-click context menu
- Distinguish between regular holidays and official holidays
- Create appointments on official holiday days
- Filter by holiday types

### Holiday Types

**Regular Holiday (Red)**: Days when the studio is closed. No operations can be performed on these days.

**Official Holiday (Orange/Yellow)**: Official holidays and religious festivals. Appointments can be created on these days but shift assignments cannot be made. Trainers working on official holidays receive overtime pay.

---

## Holiday Calendar View

### Accessing the Calendar

1. Click on **"Holidays"** tab from the left menu
2. Monthly calendar view opens automatically
3. Current month and holiday days are displayed

### Calendar Features

#### Color Coding
- **White**: Regular working day
- **Red**: Regular holiday (studio closed)
- **Orange/Yellow**: Official holiday (appointments allowed)
- **Blue Border**: Today's date

#### Visual Hints
- Hover over holiday days to see holiday description
- Tooltip shows holiday name and type (Holiday/Official Holiday)
- Today's date is highlighted with a blue border

---

## Adding and Managing Holidays

### Adding a Holiday

#### Method 1: Right-Click Menu (Recommended)

1. **Right-click** on the day you want to mark as a holiday
2. Select an option from the menu:
   - **"Mark as Holiday"**: Adds regular holiday (red)
   - **"Mark as Official Holiday"**: Adds official holiday (orange)
3. Enter holiday description (e.g., "Ramadan Festival", "New Year")
4. Confirm

#### Method 2: Manual Addition

1. Click **"Add Holiday"** button above the calendar
2. Select date
3. Enter holiday description
4. Select holiday type (Regular/Official)
5. Save

### Updating a Holiday

1. **Right-click** on the existing holiday day
2. Select **"Remove Holiday Mark"**
3. Mark again with the new holiday type

### Deleting a Holiday

1. **Right-click** on the holiday day you want to delete
2. Select **"Remove Holiday Mark"**
3. Confirm

---

## Creating Appointments on Official Holidays

### Important Information

You can create appointments on official holiday days (orange/yellow colored days). Trainers working on these days receive **overtime pay**.

### Appointment Creation Steps

1. **Left-click** on an **official holiday day** (orange/yellow) in the calendar
2. Appointment creation modal window opens
3. Selected date is automatically filled
4. Enter appointment details:
   - Select customer
   - Select trainer
   - Select time
   - Select room
5. Click **"Create Appointment"** button

### Important Notes

- Clicking on **regular holiday days** (red) will NOT open the appointment modal
- You can only create appointments by clicking on **official holiday days** (orange)
- Appointments created on official holidays are automatically marked as "Official Holiday Appointment"
- These appointments appear as **overtime** in bonus reports

### Official Holiday Appointment Features

- Appointment is saved normally
- System automatically marks as `IsOfficialHolidayAppointment = true`
- Overtime bonus is calculated for the trainer
- If appointment is cancelled, overtime calculation is updated

---

## Filtering and Navigation

### Holiday Filtering

Use the filter bar above the calendar to filter holidays:

1. **"All Holidays"**: Shows both regular and official holidays (default)
2. **"Regular Holidays Only"**: Shows only regular holidays (red)
3. **"Official Holidays Only"**: Shows only official holidays (orange)

Each filter option shows the count of that type of holiday.

### Month Navigation

Use the navigation buttons above the calendar to navigate between months:

- **◀ Previous Month**: Go to previous month
- **Today**: Return to current month
- **Next Month ▶**: Go to next month

When the month is changed, holiday days for that month are automatically loaded.

---

## Bonus Calculation Changes

### Official Holiday Overtime System

Appointments created on official holiday days are calculated as **overtime** for trainers and earn additional bonus.

### How It Works

1. **Appointment Creation**: When an appointment is created on an official holiday day, the system automatically marks this appointment as "Official Holiday Appointment"

2. **Bonus Calculation**: The bonus calculation service treats appointments with `IsOfficialHolidayAppointment = true` as overtime

3. **Reporting**: Official holiday working days are shown in a separate section in bonus reports

### Display in Bonus Reports

#### Bonus Report Sections

**Regular Working Days**
- Weekday appointments
- Regular bonus calculation

**Official Holiday Working Days** (NEW)
- Appointments given on official holidays
- Calculated with overtime bonus
- Shown in a separate line

**Total Bonus**
- Regular bonus + Official holiday bonus

### Example Scenario

**Situation**: 1st day of Ramadan Festival (Official Holiday)

1. Trainer Ali gives 3 appointments on the 1st day of the festival
2. Each appointment is automatically marked as "Official Holiday Appointment"
3. In bonus report:
   - Regular working days: 20 appointments → 2000 TL
   - Official holiday working days: 3 appointments → 450 TL (overtime)
   - **Total Bonus: 2450 TL**

### Appointment Cancellation

When an official holiday appointment is cancelled:
- Appointment status is updated to "Cancelled"
- Overtime calculation is automatically updated
- Bonus reports reflect the new status

### Bonus Calculation Formula

```
Regular Appointment Bonus = Number of Appointments × Unit Bonus
Official Holiday Bonus = Official Holiday Appointments × Unit Bonus × Overtime Multiplier
Total Bonus = Regular Appointment Bonus + Official Holiday Bonus
```

**Note**: Overtime multiplier can be configured from tenant settings.

---

## Frequently Asked Questions

### Q: Can I create appointments on regular holiday days?
**A**: No. You cannot create appointments on regular holiday days (red). You can only create appointments on official holiday days (orange).

### Q: Is there an extra charge for official holiday appointments?
**A**: No extra charge is taken from the customer. However, the trainer receives overtime bonus.

### Q: Can I mark a day as both regular holiday and official holiday?
**A**: No. A day can be either a regular holiday or an official holiday. To change the holiday type, you need to remove the existing holiday and add it again with the new type.

### Q: Can I add holidays to past dates?
**A**: Yes. You can add holidays to past dates. However, this does not affect past appointments.

### Q: What happens to the bonus if an official holiday appointment is cancelled?
**A**: When the appointment is cancelled, the overtime calculation is automatically updated and reflected in bonus reports.

### Q: Where can I view bonus reports?
**A**: Click on the "Bonus Reports" tab from the left menu to view detailed bonus reports.

---

## Technical Notes

### Database Changes

Two new columns have been added to the database with this feature:

1. **Holidays.IsOfficial**: Determines holiday type (false = Regular Holiday, true = Official Holiday)
2. **Appointments.IsOfficialHolidayAppointment**: Determines whether the appointment was created on an official holiday

### API Changes

- `HolidayDto`, `CreateHolidayDto`, `UpdateHolidayDto` → `IsOfficial` property added
- `AppointmentDto` → `IsOfficialHolidayAppointment` property added (display only)

---

## Support

If you experience any issues or have suggestions, please contact your system administrator.

**Version**: 1.0  
**Last Updated**: November 2025
