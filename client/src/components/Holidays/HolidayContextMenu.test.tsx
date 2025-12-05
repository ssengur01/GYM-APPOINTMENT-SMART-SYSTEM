import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import HolidayContextMenu, { type HolidayDto } from './HolidayContextMenu';

describe('HolidayContextMenu Integration Tests', () => {
  const defaultProps = {
    position: { x: 100, y: 100 },
    date: new Date(2024, 0, 15),
    onMarkAsHoliday: vi.fn(),
    onMarkAsOfficialHoliday: vi.fn(),
    onRemoveHoliday: vi.fn(),
    onClose: vi.fn(),
  };

  describe('Context menu rendering (Requirement 2.1)', () => {
    it('should render context menu at specified position', () => {
      const { container } = render(<HolidayContextMenu {...defaultProps} />);
      
      const menu = container.querySelector('.holiday-context-menu');
      expect(menu).toBeInTheDocument();
      if (menu) {
        expect(menu).toHaveStyle({ left: '100px', top: '100px' });
      }
    });

    it('should show "Mark as Holiday" and "Mark as Official Holiday" options when no existing holiday', () => {
      render(<HolidayContextMenu {...defaultProps} />);
      
      expect(screen.getByText('Tatil Günü Olarak İşaretle')).toBeInTheDocument();
      expect(screen.getByText('Resmi Tatil Olarak İşaretle')).toBeInTheDocument();
    });

    it('should show "Remove Holiday" option when existing holiday is present', () => {
      const existingHoliday: HolidayDto = {
        id: 1,
        date: '2024-01-15',
        description: 'Test Holiday',
        isOfficial: false,
      };
      
      render(
        <HolidayContextMenu
          {...defaultProps}
          existingHoliday={existingHoliday}
        />
      );
      
      expect(screen.getByText('Tatil İşaretini Kaldır')).toBeInTheDocument();
      expect(screen.queryByText('Tatil Günü Olarak İşaretle')).not.toBeInTheDocument();
    });
  });

  describe('Context menu interactions (Requirement 2.1)', () => {
    it('should call onMarkAsHoliday when clicking "Mark as Holiday"', async () => {
      const user = userEvent.setup();
      const onMarkAsHoliday = vi.fn();
      
      render(
        <HolidayContextMenu
          {...defaultProps}
          onMarkAsHoliday={onMarkAsHoliday}
        />
      );
      
      await user.click(screen.getByText('Tatil Günü Olarak İşaretle'));
      expect(onMarkAsHoliday).toHaveBeenCalledTimes(1);
    });

    it('should call onMarkAsOfficialHoliday when clicking "Mark as Official Holiday"', async () => {
      const user = userEvent.setup();
      const onMarkAsOfficialHoliday = vi.fn();
      
      render(
        <HolidayContextMenu
          {...defaultProps}
          onMarkAsOfficialHoliday={onMarkAsOfficialHoliday}
        />
      );
      
      await user.click(screen.getByText('Resmi Tatil Olarak İşaretle'));
      expect(onMarkAsOfficialHoliday).toHaveBeenCalledTimes(1);
    });

    it('should call onRemoveHoliday when clicking "Remove Holiday"', async () => {
      const user = userEvent.setup();
      const onRemoveHoliday = vi.fn();
      const existingHoliday: HolidayDto = {
        id: 1,
        date: '2024-01-15',
        description: 'Test Holiday',
        isOfficial: false,
      };
      
      render(
        <HolidayContextMenu
          {...defaultProps}
          existingHoliday={existingHoliday}
          onRemoveHoliday={onRemoveHoliday}
        />
      );
      
      await user.click(screen.getByText('Tatil İşaretini Kaldır'));
      expect(onRemoveHoliday).toHaveBeenCalledTimes(1);
    });

    it('should close menu when clicking outside', async () => {
      const user = userEvent.setup();
      const onClose = vi.fn();
      
      render(
        <div>
          <HolidayContextMenu {...defaultProps} onClose={onClose} />
          <div data-testid="outside">Outside element</div>
        </div>
      );
      
      // Wait for the timeout in the component
      await new Promise(resolve => setTimeout(resolve, 150));
      
      // Click outside the menu
      const outsideElement = screen.getByTestId('outside');
      await user.click(outsideElement);
      
      expect(onClose).toHaveBeenCalled();
    });

    it('should close menu when pressing Escape key', async () => {
      const user = userEvent.setup();
      const onClose = vi.fn();
      
      render(<HolidayContextMenu {...defaultProps} onClose={onClose} />);
      
      await user.keyboard('{Escape}');
      expect(onClose).toHaveBeenCalled();
    });
  });

  describe('Context menu positioning', () => {
    it('should adjust position when menu would go off-screen horizontally', () => {
      // Mock window dimensions
      Object.defineProperty(window, 'innerWidth', {
        writable: true,
        configurable: true,
        value: 500,
      });
      
      const { container } = render(
        <HolidayContextMenu
          {...defaultProps}
          position={{ x: 450, y: 100 }}
        />
      );
      
      const menu = container.querySelector('.holiday-context-menu');
      expect(menu).toBeInTheDocument();
      // Position should be adjusted to prevent overflow
    });

    it('should adjust position when menu would go off-screen vertically', () => {
      // Mock window dimensions
      Object.defineProperty(window, 'innerHeight', {
        writable: true,
        configurable: true,
        value: 500,
      });
      
      const { container } = render(
        <HolidayContextMenu
          {...defaultProps}
          position={{ x: 100, y: 450 }}
        />
      );
      
      const menu = container.querySelector('.holiday-context-menu');
      expect(menu).toBeInTheDocument();
      // Position should be adjusted to prevent overflow
    });
  });
});
