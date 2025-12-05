/**
 * Calendar utility functions for holiday calendar view
 * Provides date manipulation and calendar grid generation
 */

export interface CalendarGrid {
  weeks: CalendarWeek[];
  month: number;
  year: number;
}

export interface CalendarWeek {
  days: CalendarDay[];
}

export interface CalendarDay {
  date: Date;
  dayNumber: number;
  isCurrentMonth: boolean;
  isToday: boolean;
  isWeekend: boolean;
}

/**
 * Checks if a given date is today
 * @param date - The date to check
 * @returns true if the date is today, false otherwise
 */
export function isToday(date: Date): boolean {
  const today = new Date();
  return (
    date.getDate() === today.getDate() &&
    date.getMonth() === today.getMonth() &&
    date.getFullYear() === today.getFullYear()
  );
}

/**
 * Checks if two dates are the same day
 * @param date1 - First date
 * @param date2 - Second date
 * @returns true if both dates are on the same day, false otherwise
 */
export function isSameDay(date1: Date, date2: Date): boolean {
  return (
    date1.getDate() === date2.getDate() &&
    date1.getMonth() === date2.getMonth() &&
    date1.getFullYear() === date2.getFullYear()
  );
}

/**
 * Formats a month and year for display
 * @param month - Month (0-11)
 * @param year - Year (e.g., 2024)
 * @returns Formatted string (e.g., "Ocak 2024")
 */
export function formatMonthYear(month: number, year: number): string {
  const monthNames = [
    'Ocak',
    'Şubat',
    'Mart',
    'Nisan',
    'Mayıs',
    'Haziran',
    'Temmuz',
    'Ağustos',
    'Eylül',
    'Ekim',
    'Kasım',
    'Aralık',
  ];
  
  return `${monthNames[month]} ${year}`;
}

/**
 * Gets all days in a given month
 * @param year - Year (e.g., 2024)
 * @param month - Month (0-11)
 * @returns Array of Date objects for each day in the month
 */
export function getMonthDays(year: number, month: number): Date[] {
  const days: Date[] = [];
  const lastDay = new Date(year, month + 1, 0).getDate();
  
  for (let day = 1; day <= lastDay; day++) {
    days.push(new Date(year, month, day));
  }
  
  return days;
}

/**
 * Generates a calendar grid for a given month and year
 * The grid starts on Sunday and includes days from previous/next months to fill the grid
 * @param year - Year (e.g., 2024)
 * @param month - Month (0-11)
 * @returns CalendarGrid object with weeks array
 */
export function generateCalendarGrid(year: number, month: number): CalendarGrid {
  const firstDay = new Date(year, month, 1);
  const lastDay = new Date(year, month + 1, 0);
  const startDate = new Date(firstDay);
  
  // Start from Sunday (day 0)
  startDate.setDate(startDate.getDate() - firstDay.getDay());
  
  const weeks: CalendarWeek[] = [];
  let currentDate = new Date(startDate);
  
  // Generate weeks until we've covered the entire month
  // Ensure at least 4 weeks and continue until we've passed the last day of the month
  while (currentDate <= lastDay || weeks.length < 4) {
    const week: CalendarDay[] = [];
    
    // Generate 7 days for the week
    for (let i = 0; i < 7; i++) {
      week.push({
        date: new Date(currentDate),
        dayNumber: currentDate.getDate(),
        isCurrentMonth: currentDate.getMonth() === month,
        isToday: isToday(currentDate),
        isWeekend: currentDate.getDay() === 0 || currentDate.getDay() === 6,
      });
      currentDate.setDate(currentDate.getDate() + 1);
    }
    
    weeks.push({ days: week });
    
    // Stop if we've moved to the next month and have at least 4 weeks
    if (currentDate.getMonth() !== month && weeks.length >= 4) {
      break;
    }
  }
  
  return { weeks, month, year };
}
