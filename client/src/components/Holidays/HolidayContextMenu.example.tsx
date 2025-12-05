import React, { useState } from 'react';
import HolidayContextMenu from './HolidayContextMenu';

/**
 * Example usage of HolidayContextMenu component
 * 
 * This component demonstrates how to integrate the context menu
 * with a calendar view for holiday management.
 */
const HolidayContextMenuExample: React.FC = () => {
  const [contextMenu, setContextMenu] = useState<{
    visible: boolean;
    position: { x: number; y: number };
    date: Date | null;
    existingHoliday?: { id: number; date: string; description: string; isOfficial: boolean };
  }>({
    visible: false,
    position: { x: 0, y: 0 },
    date: null,
  });

  // Handle right-click on a calendar day
  const handleRightClick = (date: Date, event: React.MouseEvent) => {
    event.preventDefault();
    
    // Check if this date already has a holiday (mock data)
    const existingHoliday = undefined; // Replace with actual holiday lookup
    
    setContextMenu({
      visible: true,
      position: { x: event.clientX, y: event.clientY },
      date,
      existingHoliday,
    });
  };

  // Handle marking as regular holiday
  const handleMarkAsHoliday = () => {
    if (contextMenu.date) {
      console.log('Mark as holiday:', contextMenu.date);
      // Call API to create holiday with isOfficial: false
    }
  };

  // Handle marking as official holiday
  const handleMarkAsOfficialHoliday = () => {
    if (contextMenu.date) {
      console.log('Mark as official holiday:', contextMenu.date);
      // Call API to create holiday with isOfficial: true
    }
  };

  // Handle removing holiday
  const handleRemoveHoliday = () => {
    if (contextMenu.existingHoliday) {
      console.log('Remove holiday:', contextMenu.existingHoliday.id);
      // Call API to delete holiday
    }
  };

  // Handle closing context menu
  const handleCloseContextMenu = () => {
    setContextMenu({
      visible: false,
      position: { x: 0, y: 0 },
      date: null,
    });
  };

  return (
    <div>
      <div
        style={{
          width: '100px',
          height: '100px',
          border: '1px solid black',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
          cursor: 'pointer',
        }}
        onContextMenu={(e) => handleRightClick(new Date(), e)}
      >
        Right-click me
      </div>

      {contextMenu.visible && contextMenu.date && (
        <HolidayContextMenu
          position={contextMenu.position}
          date={contextMenu.date}
          existingHoliday={contextMenu.existingHoliday}
          onMarkAsHoliday={handleMarkAsHoliday}
          onMarkAsOfficialHoliday={handleMarkAsOfficialHoliday}
          onRemoveHoliday={handleRemoveHoliday}
          onClose={handleCloseContextMenu}
        />
      )}
    </div>
  );
};

export default HolidayContextMenuExample;
