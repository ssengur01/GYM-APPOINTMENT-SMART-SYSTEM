import React, { useEffect, useRef } from 'react';
import './HolidayContextMenu.css';

export interface HolidayDto {
  id: number;
  date: string;
  description: string;
  isOfficial: boolean;
}

interface HolidayContextMenuProps {
  position: { x: number; y: number };
  date: Date;
  existingHoliday?: HolidayDto;
  onMarkAsHoliday: () => void;
  onMarkAsOfficialHoliday: () => void;
  onRemoveHoliday: () => void;
  onClose: () => void;
}

const HolidayContextMenu: React.FC<HolidayContextMenuProps> = ({
  position,
  existingHoliday,
  onMarkAsHoliday,
  onMarkAsOfficialHoliday,
  onRemoveHoliday,
  onClose,
}) => {
  const menuRef = useRef<HTMLDivElement>(null);

  // Adjust menu position to stay within screen bounds
  const getAdjustedPosition = () => {
    if (!menuRef.current) return position;

    const menuWidth = menuRef.current.offsetWidth || 200;
    const menuHeight = menuRef.current.offsetHeight || 120;
    
    let adjustedX = position.x;
    let adjustedY = position.y;

    // Adjust horizontal position if menu would go off-screen
    if (position.x + menuWidth > window.innerWidth) {
      adjustedX = position.x - menuWidth;
    }

    // Adjust vertical position if menu would go off-screen
    if (position.y + menuHeight > window.innerHeight) {
      adjustedY = position.y - menuHeight;
    }

    return { x: adjustedX, y: adjustedY };
  };

  // Handle click outside to close menu
  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (menuRef.current && !menuRef.current.contains(event.target as Node)) {
        onClose();
      }
    };

    // Add event listener with a small delay to prevent immediate closing
    const timeoutId = setTimeout(() => {
      document.addEventListener('mousedown', handleClickOutside);
    }, 100);

    return () => {
      clearTimeout(timeoutId);
      document.removeEventListener('mousedown', handleClickOutside);
    };
  }, [onClose]);

  // Handle escape key to close menu
  useEffect(() => {
    const handleEscape = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        onClose();
      }
    };

    document.addEventListener('keydown', handleEscape);

    return () => {
      document.removeEventListener('keydown', handleEscape);
    };
  }, [onClose]);

  const adjustedPosition = getAdjustedPosition();

  return (
    <div
      ref={menuRef}
      className="holiday-context-menu"
      style={{
        left: `${adjustedPosition.x}px`,
        top: `${adjustedPosition.y}px`,
      }}
    >
      {!existingHoliday ? (
        <>
          <div
            className="context-menu-item"
            onClick={onMarkAsHoliday}
          >
            Tatil Günü Olarak İşaretle
          </div>
          <div
            className="context-menu-item"
            onClick={onMarkAsOfficialHoliday}
          >
            Resmi Tatil Olarak İşaretle
          </div>
        </>
      ) : (
        <div
          className="context-menu-item context-menu-item-danger"
          onClick={onRemoveHoliday}
        >
          Tatil İşaretini Kaldır
        </div>
      )}
    </div>
  );
};

export default HolidayContextMenu;
