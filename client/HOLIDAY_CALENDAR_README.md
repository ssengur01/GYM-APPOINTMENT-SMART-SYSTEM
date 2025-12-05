# Holiday Calendar Feature Documentation

## Overview

This directory contains comprehensive documentation for the Holiday Calendar feature, which allows studio administrators to manage holidays visually and create appointments on official holidays with overtime pay calculation.

## Documentation Files

### 📘 User Guides

#### 1. [Turkish User Guide](TATIL_TAKVIM_KULLANIM_KILAVUZU.md)
**Tatil Takvimi Kullanım Kılavuzu**
- Complete user guide in Turkish
- Step-by-step instructions
- Screenshots and examples
- FAQ section
- **Audience**: Studio administrators and managers

#### 2. [English User Guide](HOLIDAY_CALENDAR_USER_GUIDE.md)
**Holiday Calendar User Guide**
- Complete user guide in English
- Detailed feature explanations
- Usage scenarios
- Troubleshooting tips
- **Audience**: International users and administrators

#### 3. [Quick Reference Guide](HOLIDAY_CALENDAR_QUICK_REFERENCE.md)
**Quick Reference Guide**
- Quick actions and shortcuts
- Color coding guide
- Common scenarios
- Troubleshooting quick fixes
- **Audience**: All users (quick lookup)

### 🔧 Technical Documentation

#### 4. [Technical Documentation](HOLIDAY_CALENDAR_TECHNICAL_DOCS.md)
**Holiday Calendar Technical Documentation**
- Architecture overview
- Database schema changes
- API endpoints
- Backend implementation details
- Frontend component structure
- Integration points
- Testing strategies
- Migration guide
- **Audience**: Developers and technical staff

## Feature Summary

### What's New

✨ **Visual Calendar View**
- Monthly calendar grid layout
- Color-coded holiday types
- Interactive day selection
- Hover tooltips with holiday details

✨ **Two Holiday Types**
- **Regular Holidays** (Red): Studio closed, no operations
- **Official Holidays** (Orange): Appointments allowed, overtime pay

✨ **Quick Holiday Management**
- Right-click context menu
- Add/remove holidays instantly
- Filter by holiday type
- Month navigation

✨ **Official Holiday Appointments**
- Create appointments on official holidays
- Automatic overtime marking
- Enhanced bonus calculation
- Separate reporting

✨ **Bonus Calculation Enhancement**
- Overtime pay for official holiday work
- Separate reporting sections
- Automatic calculation updates
- Configurable overtime multiplier

## Getting Started

### For Users
1. Start with the [Quick Reference Guide](HOLIDAY_CALENDAR_QUICK_REFERENCE.md) for immediate actions
2. Read the full [User Guide](TATIL_TAKVIM_KULLANIM_KILAVUZU.md) (Turkish) or [User Guide](HOLIDAY_CALENDAR_USER_GUIDE.md) (English) for comprehensive understanding
3. Refer to FAQ sections for common questions

### For Developers
1. Review the [Technical Documentation](HOLIDAY_CALENDAR_TECHNICAL_DOCS.md)
2. Check database migration scripts
3. Review API endpoint changes
4. Run tests to verify implementation

### For Administrators
1. Read the user guide to understand features
2. Configure overtime multiplier in tenant settings
3. Train staff on new features
4. Monitor bonus calculations

## Key Concepts

### Holiday Types

| Type | Color | Appointments | Overtime | Use Case |
|------|-------|--------------|----------|----------|
| Regular Holiday | 🔴 Red | ❌ No | N/A | Studio closed days |
| Official Holiday | 🟠 Orange | ✅ Yes | ✅ Yes | National/religious holidays |

### Appointment Marking

When an appointment is created on an official holiday:
1. System checks if date is an official holiday
2. Sets `IsOfficialHolidayAppointment = true`
3. Bonus calculation applies overtime multiplier
4. Appears in separate section of bonus reports

### Bonus Calculation

```
Regular Bonus = Regular Appointments × Unit Rate
Overtime Bonus = Official Holiday Appointments × Unit Rate × Multiplier
Total Bonus = Regular Bonus + Overtime Bonus
```

## Database Changes

### New Columns

**Holidays Table:**
- `IsOfficial` (BIT): Distinguishes regular vs official holidays

**Appointments Table:**
- `IsOfficialHolidayAppointment` (BIT): Marks overtime appointments

### Indexes

```sql
IX_Holidays_Date_IsOfficial
IX_Appointments_IsOfficialHolidayAppointment
```

## API Changes

### Updated DTOs
- `HolidayDto` + `IsOfficial`
- `CreateHolidayDto` + `IsOfficial`
- `UpdateHolidayDto` + `IsOfficial`
- `AppointmentDto` + `IsOfficialHolidayAppointment`

### Updated Services
- `HolidayService`: Official holiday support
- `AppointmentService`: Official holiday checking
- `BonusCalculationService`: Overtime calculation
- `PrimReportingService`: Separate overtime reporting

## Frontend Components

### New Components
- `HolidayCalendarView`: Main calendar grid
- `CalendarDay`: Individual day cell
- `HolidayContextMenu`: Right-click menu
- `HolidayFilterBar`: Filter controls
- `MonthNavigator`: Month navigation

### Updated Pages
- `Holidays.tsx`: Redesigned with calendar view

## Testing

### Unit Tests
- Holiday CRUD operations
- Appointment creation on official holidays
- Bonus calculation with overtime
- Filter functionality

### Integration Tests
- End-to-end holiday management flow
- Appointment creation flow
- Bonus report generation
- Calendar navigation

## Migration Path

### Phase 1: Database
```bash
dotnet ef database update
```

### Phase 2: Backend
- Deploy updated API
- Verify endpoints

### Phase 3: Frontend
```bash
cd client
npm run build
```

### Phase 4: Verification
- Test holiday creation
- Test appointment creation
- Verify bonus calculations
- Check reports

## Configuration

### Tenant Settings

```csharp
public class Tenant
{
    // Overtime multiplier for official holidays
    public decimal OvertimeMultiplier { get; set; } = 1.5m;
}
```

Default: 1.5x (150% of regular rate)

## Support & Troubleshooting

### Common Issues

1. **Appointments not marked as overtime**
   - Verify holiday is marked as official (orange)
   - Check date matches exactly

2. **Context menu not appearing**
   - Ensure right-click (not left-click)
   - Check browser console for errors

3. **Bonus calculation incorrect**
   - Verify overtime multiplier in settings
   - Check appointment status (must be completed)

4. **Calendar not loading**
   - Check API connectivity
   - Verify authentication
   - Check browser console

### Getting Help

- Check FAQ in user guides
- Review troubleshooting sections
- Contact system administrator
- Review technical documentation

## Version History

### Version 1.0 (November 2025)
- Initial release
- Calendar view implementation
- Official holiday support
- Overtime calculation
- Comprehensive documentation

## Future Enhancements

Planned features:
- Bulk holiday import (CSV/Excel)
- Holiday templates (national holidays)
- Multi-day holiday ranges
- Holiday notifications
- Custom overtime rates per holiday type

## Related Documentation

- [Requirements Document](../.kiro/specs/tatil-takvim-gorunumu/requirements.md)
- [Design Document](../.kiro/specs/tatil-takvim-gorunumu/design.md)
- [Tasks Document](../.kiro/specs/tatil-takvim-gorunumu/tasks.md)

## License & Credits

Part of Spor Salonu Randevu Sistemi (Sports Studio Appointment System)

---

**Documentation Version**: 1.0  
**Last Updated**: November 2025  
**Maintained By**: Development Team

For questions or feedback about this documentation, please contact the development team.
