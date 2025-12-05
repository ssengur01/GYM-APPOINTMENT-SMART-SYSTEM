import React from 'react';
import { formatMonthYear } from '../../utils/calendarUtils';
import './MonthNavigator.css';

interface MonthNavigatorProps {
  currentDate: Date;
  onPreviousMonth: () => void;
  onNextMonth: () => void;
  onToday: () => void;
}

const MonthNavigator: React.FC<MonthNavigatorProps> = ({
  currentDate,
  onPreviousMonth,
  onNextMonth,
  onToday,
}) => {
  const month = currentDate.getMonth();
  const year = currentDate.getFullYear();
  const displayText = formatMonthYear(month, year);

  return (
    <div className="month-navigator">
      <button
        className="nav-button nav-button-prev"
        onClick={onPreviousMonth}
        aria-label="Önceki ay"
        title="Önceki ay"
      >
        <svg
          width="20"
          height="20"
          viewBox="0 0 20 20"
          fill="none"
          xmlns="http://www.w3.org/2000/svg"
        >
          <path
            d="M12.5 15L7.5 10L12.5 5"
            stroke="currentColor"
            strokeWidth="2"
            strokeLinecap="round"
            strokeLinejoin="round"
          />
        </svg>
      </button>

      <div className="month-display">
        <span className="month-year-text">{displayText}</span>
      </div>

      <button
        className="nav-button nav-button-next"
        onClick={onNextMonth}
        aria-label="Sonraki ay"
        title="Sonraki ay"
      >
        <svg
          width="20"
          height="20"
          viewBox="0 0 20 20"
          fill="none"
          xmlns="http://www.w3.org/2000/svg"
        >
          <path
            d="M7.5 15L12.5 10L7.5 5"
            stroke="currentColor"
            strokeWidth="2"
            strokeLinecap="round"
            strokeLinejoin="round"
          />
        </svg>
      </button>

      <button
        className="nav-button nav-button-today"
        onClick={onToday}
        aria-label="Bugüne dön"
        title="Bugüne dön"
      >
        Bugün
      </button>
    </div>
  );
};

export default MonthNavigator;
