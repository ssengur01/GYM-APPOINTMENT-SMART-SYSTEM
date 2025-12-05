import React from 'react';
import { generateCalendarGrid, isSameDay } from '../../utils/calendarUtils';
import CalendarDay from './CalendarDay';
import './HolidayCalendarView.css';

export interface HolidayDto {
  id: number;
  date: string;
  description: string;
  isOfficial: boolean;
}

interface HolidayCalendarViewProps {
  holidays: HolidayDto[];
  selectedDate: Date;
  onDateClick: (date: Date) => void;
  onDateRightClick: (date: Date, event: React.MouseEvent) => void;
  filterType: 'all' | 'holiday' | 'official';
}

const HolidayCalendarView: React.FC<HolidayCalendarViewProps> = ({
  holidays,
  selectedDate,
  onDateClick,
  onDateRightClick,
  filterType,
}) => {
  const year = selectedDate.getFullYear();
  const month = selectedDate.getMonth();
  const calendarGrid = generateCalendarGrid(year, month);

  // Find holiday for a specific date
  const findHolidayForDate = (date: Date): HolidayDto | undefined => {
    return holidays.find((holiday) => {
      const holidayDate = new Date(holiday.date);
      return isSameDay(holidayDate, date);
    });
  };

  // Filter holidays based on filter type
  const shouldShowHoliday = (holiday: HolidayDto): boolean => {
    if (filterType === 'all') return true;
    if (filterType === 'holiday') return !holiday.isOfficial;
    if (filterType === 'official') return holiday.isOfficial;
    return true;
  };

  const weekDays = ['Paz', 'Pzt', 'Sal', 'Çar', 'Per', 'Cum', 'Cmt'];

  return (
    <div className="holiday-calendar-view">
      <div className="calendar-header">
        {weekDays.map((day) => (
          <div key={day} className="calendar-header-day">
            {day}
          </div>
        ))}
      </div>
      
      <div className="calendar-body">
        {calendarGrid.weeks.map((week, weekIndex) => (
          <div key={weekIndex} className="calendar-week">
            {week.days.map((day, dayIndex) => {
              const holiday = findHolidayForDate(day.date);
              
              return (
                <CalendarDay
                  key={dayIndex}
                  day={day}
                  holiday={holiday}
                  onClick={onDateClick}
                  onRightClick={onDateRightClick}
                  shouldShowHoliday={holiday ? shouldShowHoliday(holiday) : false}
                />
              );
            })}
          </div>
        ))}
      </div>
    </div>
  );
};

export default HolidayCalendarView;
