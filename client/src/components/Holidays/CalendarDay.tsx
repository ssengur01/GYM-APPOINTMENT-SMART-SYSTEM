import React from 'react';
import Tooltip from '../common/Tooltip';
import type { CalendarDay as CalendarDayType } from '../../utils/calendarUtils';

export interface HolidayDto {
  id: number;
  date: string;
  description: string;
  isOfficial: boolean;
}

interface CalendarDayProps {
  day: CalendarDayType;
  holiday?: HolidayDto;
  onClick: (date: Date) => void;
  onRightClick: (date: Date, event: React.MouseEvent) => void;
  shouldShowHoliday: boolean;
}

const CalendarDay: React.FC<CalendarDayProps> = ({
  day,
  holiday,
  onClick,
  onRightClick,
  shouldShowHoliday,
}) => {
  // Get CSS class for the day
  const getDayClass = (): string => {
    const classes = ['calendar-day'];
    
    if (!day.isCurrentMonth) {
      classes.push('other-month');
    }
    
    if (day.isToday) {
      classes.push('today');
    }
    
    if (holiday && shouldShowHoliday) {
      if (holiday.isOfficial) {
        classes.push('official-holiday');
      } else {
        classes.push('holiday');
      }
    }
    
    return classes.join(' ');
  };

  // Get tooltip content for the day
  const getTooltipContent = (): string => {
    if (!holiday || !shouldShowHoliday) return '';
    
    const type = holiday.isOfficial ? 'Resmi Tatil' : 'Tatil Günü';
    return `${holiday.description} (${type})`;
  };

  // Handle day click
  const handleClick = () => {
    // Only trigger click for official holidays or non-holiday days
    if (!holiday || holiday.isOfficial) {
      onClick(day.date);
    }
  };

  // Handle day right click
  const handleRightClick = (event: React.MouseEvent) => {
    event.preventDefault();
    onRightClick(day.date, event);
  };

  return (
    <Tooltip content={getTooltipContent()}>
      <div
        className={getDayClass()}
        onClick={handleClick}
        onContextMenu={handleRightClick}
      >
        <span className="day-number">{day.dayNumber}</span>
      </div>
    </Tooltip>
  );
};

export default CalendarDay;
