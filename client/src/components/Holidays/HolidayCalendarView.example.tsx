/**
 * Example usage of HolidayCalendarView component
 * This file demonstrates how to integrate the calendar view into a page
 */

import React, { useState } from 'react';
import HolidayCalendarView from './HolidayCalendarView';
import type { HolidayDto } from './HolidayCalendarView';

const HolidayCalendarExample: React.FC = () => {
  const [selectedDate] = useState(new Date());
  const [filterType, setFilterType] = useState<'all' | 'holiday' | 'official'>('all');

  // Example holidays data
  const holidays: HolidayDto[] = [
    {
      id: 1,
      date: '2024-01-01',
      description: 'Yılbaşı',
      isOfficial: true,
    },
    {
      id: 2,
      date: '2024-04-23',
      description: 'Ulusal Egemenlik ve Çocuk Bayramı',
      isOfficial: true,
    },
    {
      id: 3,
      date: '2024-05-01',
      description: 'İşçi Bayramı',
      isOfficial: false,
    },
  ];

  const handleDateClick = (date: Date) => {
    console.log('Date clicked:', date);
    // Handle date click - e.g., open appointment modal for official holidays
  };

  const handleDateRightClick = (date: Date, _event: React.MouseEvent) => {
    console.log('Date right-clicked:', date);
    // Handle right click - e.g., show context menu to add/remove holiday
  };

  return (
    <div>
      <h1>Holiday Calendar View Example</h1>
      
      {/* Filter buttons */}
      <div style={{ marginBottom: '20px' }}>
        <button onClick={() => setFilterType('all')}>Tüm Tatiller</button>
        <button onClick={() => setFilterType('holiday')}>Sadece Tatil Günleri</button>
        <button onClick={() => setFilterType('official')}>Sadece Resmi Tatiller</button>
      </div>

      {/* Calendar view */}
      <HolidayCalendarView
        holidays={holidays}
        selectedDate={selectedDate}
        onDateClick={handleDateClick}
        onDateRightClick={handleDateRightClick}
        filterType={filterType}
      />
    </div>
  );
};

export default HolidayCalendarExample;
