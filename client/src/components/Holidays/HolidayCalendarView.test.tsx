import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import HolidayCalendarView, { type HolidayDto } from './HolidayCalendarView';

describe('HolidayCalendarView Integration Tests', () => {
  const mockHolidays: HolidayDto[] = [
    {
      id: 1,
      date: '2024-01-01',
      description: 'Yılbaşı',
      isOfficial: true,
    },
    {
      id: 2,
      date: '2024-01-15',
      description: 'Tatil Günü',
      isOfficial: false,
    },
  ];

  const defaultProps = {
    holidays: mockHolidays,
    selectedDate: new Date(2024, 0, 1), // January 1, 2024
    onDateClick: vi.fn(),
    onDateRightClick: vi.fn(),
    filterType: 'all' as const,
  };

  describe('Takvim render testi (Requirement 1.1)', () => {
    it('should render calendar grid with 7 columns for weekdays', () => {
      render(<HolidayCalendarView {...defaultProps} />);
      
      // Check for weekday headers
      expect(screen.getByText('Paz')).toBeInTheDocument();
      expect(screen.getByText('Pzt')).toBeInTheDocument();
      expect(screen.getByText('Sal')).toBeInTheDocument();
      expect(screen.getByText('Çar')).toBeInTheDocument();
      expect(screen.getByText('Per')).toBeInTheDocument();
      expect(screen.getByText('Cum')).toBeInTheDocument();
      expect(screen.getByText('Cmt')).toBeInTheDocument();
    });

    it('should render all days of the month', () => {
      const { container } = render(<HolidayCalendarView {...defaultProps} />);
      
      // January 2024 has 31 days
      const calendarBody = container.querySelector('.calendar-body');
      expect(calendarBody).toBeInTheDocument();
      
      // Check that we have 31 days in the current month (not including other-month days)
      const currentMonthDays = container.querySelectorAll('.calendar-day:not(.other-month)');
      expect(currentMonthDays.length).toBe(31);
      
      // Verify day numbers are present using getAllByText
      const dayOnes = screen.getAllByText('1');
      expect(dayOnes.length).toBeGreaterThan(0);
      
      const dayThirtyOnes = screen.getAllByText('31');
      expect(dayThirtyOnes.length).toBeGreaterThan(0);
    });

    it('should display holidays with correct styling', () => {
      const { container } = render(<HolidayCalendarView {...defaultProps} />);
      
      // Check that holiday days have the appropriate classes
      const holidayDays = container.querySelectorAll('.calendar-day.holiday, .calendar-day.official-holiday');
      expect(holidayDays.length).toBeGreaterThan(0);
    });
  });

  describe('Sağ tık menü testi (Requirement 2.1)', () => {
    it('should call onDateRightClick when right-clicking a day', async () => {
      const user = userEvent.setup();
      const onDateRightClick = vi.fn();
      
      render(
        <HolidayCalendarView
          {...defaultProps}
          onDateRightClick={onDateRightClick}
        />
      );
      
      // Find a calendar day and right-click it
      const dayElement = screen.getByText('15');
      await user.pointer({ keys: '[MouseRight>]', target: dayElement });
      
      expect(onDateRightClick).toHaveBeenCalled();
    });
  });

  describe('Filtreleme testi (Requirement 3.5)', () => {
    it('should show all holidays when filter is "all"', () => {
      const { container } = render(
        <HolidayCalendarView {...defaultProps} filterType="all" />
      );
      
      // Both holidays should be visible
      const holidayDays = container.querySelectorAll('.calendar-day.holiday, .calendar-day.official-holiday');
      expect(holidayDays.length).toBe(2);
    });

    it('should show only regular holidays when filter is "holiday"', () => {
      const { container } = render(
        <HolidayCalendarView {...defaultProps} filterType="holiday" />
      );
      
      // Only non-official holidays should be visible
      const regularHolidays = container.querySelectorAll('.calendar-day.holiday');
      expect(regularHolidays.length).toBe(1);
    });

    it('should show only official holidays when filter is "official"', () => {
      const { container } = render(
        <HolidayCalendarView {...defaultProps} filterType="official" />
      );
      
      // Only official holidays should be visible
      const officialHolidays = container.querySelectorAll('.calendar-day.official-holiday');
      expect(officialHolidays.length).toBe(1);
    });
  });

  describe('Randevu oluşturma flow testi (Requirement 4.1)', () => {
    it('should call onDateClick when clicking on an official holiday', async () => {
      const user = userEvent.setup();
      const onDateClick = vi.fn();
      
      const { container } = render(
        <HolidayCalendarView
          {...defaultProps}
          onDateClick={onDateClick}
        />
      );
      
      // Click on January 1st (official holiday) - find by class
      const officialHolidayDay = container.querySelector('.calendar-day.official-holiday');
      expect(officialHolidayDay).toBeInTheDocument();
      
      if (officialHolidayDay) {
        await user.click(officialHolidayDay);
        expect(onDateClick).toHaveBeenCalled();
        const callArg = onDateClick.mock.calls[0][0];
        expect(callArg).toBeInstanceOf(Date);
      }
    });

    it('should NOT call onDateClick when clicking on a regular holiday', async () => {
      const user = userEvent.setup();
      const onDateClick = vi.fn();
      
      const { container } = render(
        <HolidayCalendarView
          {...defaultProps}
          onDateClick={onDateClick}
        />
      );
      
      // Click on January 15th (regular holiday) - find by class
      const regularHolidayDay = container.querySelector('.calendar-day.holiday:not(.official-holiday)');
      expect(regularHolidayDay).toBeInTheDocument();
      
      if (regularHolidayDay) {
        await user.click(regularHolidayDay);
        // Regular holidays should NOT trigger appointment creation
        expect(onDateClick).not.toHaveBeenCalled();
      }
    });

    it('should call onDateClick when clicking on a non-holiday day', async () => {
      const user = userEvent.setup();
      const onDateClick = vi.fn();
      
      const { container } = render(
        <HolidayCalendarView
          {...defaultProps}
          onDateClick={onDateClick}
        />
      );
      
      // Click on a non-holiday day
      const normalDay = container.querySelector('.calendar-day:not(.holiday):not(.official-holiday):not(.other-month)');
      expect(normalDay).toBeInTheDocument();
      
      if (normalDay) {
        await user.click(normalDay);
        expect(onDateClick).toHaveBeenCalled();
      }
    });
  });

  describe('Ay navigasyonu testi (Requirement 7.5)', () => {
    it('should render calendar for different months', () => {
      const { container, rerender } = render(<HolidayCalendarView {...defaultProps} />);
      
      // January should have days from 1-31 in current month
      const januaryDays = container.querySelectorAll('.calendar-day:not(.other-month)');
      expect(januaryDays.length).toBe(31);
      
      // Change to February (28 days in 2024)
      rerender(
        <HolidayCalendarView
          {...defaultProps}
          selectedDate={new Date(2024, 1, 1)}
          holidays={[]}
        />
      );
      
      // February should have 29 days (2024 is a leap year)
      const februaryDays = container.querySelectorAll('.calendar-day:not(.other-month)');
      expect(februaryDays.length).toBe(29);
    });

    it('should update holidays when month changes', () => {
      const februaryHolidays: HolidayDto[] = [
        {
          id: 3,
          date: '2024-02-14',
          description: 'Sevgililer Günü',
          isOfficial: false,
        },
      ];
      
      const { container, rerender } = render(
        <HolidayCalendarView {...defaultProps} />
      );
      
      // January has 2 holidays
      let holidayDays = container.querySelectorAll('.calendar-day.holiday, .calendar-day.official-holiday');
      expect(holidayDays.length).toBe(2);
      
      // Change to February with different holidays
      rerender(
        <HolidayCalendarView
          {...defaultProps}
          selectedDate={new Date(2024, 1, 1)}
          holidays={februaryHolidays}
        />
      );
      
      // February has 1 holiday
      holidayDays = container.querySelectorAll('.calendar-day.holiday, .calendar-day.official-holiday');
      expect(holidayDays.length).toBe(1);
    });
  });
});
