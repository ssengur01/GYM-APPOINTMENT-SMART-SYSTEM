import React, { useState } from 'react';
import MonthNavigator from './MonthNavigator';

/**
 * Example usage of MonthNavigator component
 * 
 * This example demonstrates:
 * - Previous month navigation
 * - Next month navigation
 * - Return to today functionality
 * - Month/year display
 */
const MonthNavigatorExample: React.FC = () => {
  const [currentDate, setCurrentDate] = useState(new Date());

  const handlePreviousMonth = () => {
    setCurrentDate((prevDate) => {
      const newDate = new Date(prevDate);
      newDate.setMonth(newDate.getMonth() - 1);
      return newDate;
    });
  };

  const handleNextMonth = () => {
    setCurrentDate((prevDate) => {
      const newDate = new Date(prevDate);
      newDate.setMonth(newDate.getMonth() + 1);
      return newDate;
    });
  };

  const handleToday = () => {
    setCurrentDate(new Date());
  };

  return (
    <div style={{ padding: '20px' }}>
      <h2>MonthNavigator Component Example</h2>
      
      <MonthNavigator
        currentDate={currentDate}
        onPreviousMonth={handlePreviousMonth}
        onNextMonth={handleNextMonth}
        onToday={handleToday}
      />

      <div style={{ marginTop: '20px', padding: '16px', backgroundColor: '#f5f5f5', borderRadius: '8px' }}>
        <h3>Current State:</h3>
        <p><strong>Selected Date:</strong> {currentDate.toLocaleDateString('tr-TR')}</p>
        <p><strong>Month:</strong> {currentDate.getMonth() + 1}</p>
        <p><strong>Year:</strong> {currentDate.getFullYear()}</p>
      </div>

      <div style={{ marginTop: '20px', padding: '16px', backgroundColor: '#e3f2fd', borderRadius: '8px' }}>
        <h3>Features:</h3>
        <ul>
          <li>Click the left arrow to go to the previous month</li>
          <li>Click the right arrow to go to the next month</li>
          <li>Click "Bugün" button to return to the current month</li>
          <li>The month and year are displayed in Turkish format</li>
          <li>Responsive design adapts to different screen sizes</li>
        </ul>
      </div>
    </div>
  );
};

export default MonthNavigatorExample;
