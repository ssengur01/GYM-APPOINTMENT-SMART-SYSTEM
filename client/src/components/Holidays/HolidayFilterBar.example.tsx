import React, { useState } from 'react';
import HolidayFilterBar, { type FilterType } from './HolidayFilterBar';

/**
 * Example usage of HolidayFilterBar component
 * 
 * This component demonstrates how to use the HolidayFilterBar
 * to filter holidays by type (all, holiday only, or official holiday only)
 */
const HolidayFilterBarExample: React.FC = () => {
  const [filterType, setFilterType] = useState<FilterType>('all');

  // Example counts
  const holidayCount = 5; // Number of regular holidays
  const officialHolidayCount = 3; // Number of official holidays

  const handleFilterChange = (type: FilterType) => {
    setFilterType(type);
    console.log('Filter changed to:', type);
  };

  return (
    <div style={{ padding: '20px', maxWidth: '800px', margin: '0 auto' }}>
      <h2>Holiday Filter Bar Example</h2>
      
      <HolidayFilterBar
        filterType={filterType}
        onFilterChange={handleFilterChange}
        holidayCount={holidayCount}
        officialHolidayCount={officialHolidayCount}
      />

      <div style={{ marginTop: '20px', padding: '16px', backgroundColor: '#f5f5f5', borderRadius: '8px' }}>
        <h3>Current Filter: {filterType}</h3>
        <p>
          {filterType === 'all' && 'Showing all holidays (regular + official)'}
          {filterType === 'holiday' && 'Showing only regular holidays'}
          {filterType === 'official' && 'Showing only official holidays'}
        </p>
      </div>
    </div>
  );
};

export default HolidayFilterBarExample;
