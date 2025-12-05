import React from 'react';
import './HolidayFilterBar.css';

export type FilterType = 'all' | 'holiday' | 'official';

interface HolidayFilterBarProps {
  filterType: FilterType;
  onFilterChange: (type: FilterType) => void;
  holidayCount: number;
  officialHolidayCount: number;
}

const HolidayFilterBar: React.FC<HolidayFilterBarProps> = ({
  filterType,
  onFilterChange,
  holidayCount,
  officialHolidayCount,
}) => {
  const totalCount = holidayCount + officialHolidayCount;

  return (
    <div className="holiday-filter-bar">
      <button
        className={`filter-button ${filterType === 'all' ? 'active' : ''}`}
        onClick={() => onFilterChange('all')}
      >
        <span className="filter-label">Tüm Tatiller</span>
        <span className="filter-count">{totalCount}</span>
      </button>

      <button
        className={`filter-button ${filterType === 'holiday' ? 'active' : ''}`}
        onClick={() => onFilterChange('holiday')}
      >
        <span className="filter-label">Sadece Tatil Günleri</span>
        <span className="filter-count">{holidayCount}</span>
      </button>

      <button
        className={`filter-button ${filterType === 'official' ? 'active' : ''}`}
        onClick={() => onFilterChange('official')}
      >
        <span className="filter-label">Sadece Resmi Tatiller</span>
        <span className="filter-count">{officialHolidayCount}</span>
      </button>
    </div>
  );
};

export default HolidayFilterBar;
