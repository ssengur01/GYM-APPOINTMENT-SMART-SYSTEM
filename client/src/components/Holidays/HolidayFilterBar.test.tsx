import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import HolidayFilterBar, { type FilterType } from './HolidayFilterBar';

describe('HolidayFilterBar Integration Tests', () => {
  const defaultProps = {
    filterType: 'all' as FilterType,
    onFilterChange: vi.fn(),
    holidayCount: 5,
    officialHolidayCount: 3,
  };

  describe('Filter bar rendering (Requirement 3.1, 3.2, 3.3, 3.4)', () => {
    it('should render all three filter buttons', () => {
      render(<HolidayFilterBar {...defaultProps} />);
      
      expect(screen.getByText('Tüm Tatiller')).toBeInTheDocument();
      expect(screen.getByText('Sadece Tatil Günleri')).toBeInTheDocument();
      expect(screen.getByText('Sadece Resmi Tatiller')).toBeInTheDocument();
    });

    it('should display correct counts for each filter', () => {
      render(<HolidayFilterBar {...defaultProps} />);
      
      // Total count (5 + 3 = 8)
      expect(screen.getByText('8')).toBeInTheDocument();
      // Holiday count
      expect(screen.getByText('5')).toBeInTheDocument();
      // Official holiday count
      expect(screen.getByText('3')).toBeInTheDocument();
    });

    it('should highlight active filter', () => {
      const { container } = render(
        <HolidayFilterBar {...defaultProps} filterType="holiday" />
      );
      
      const buttons = container.querySelectorAll('.filter-button');
      const activeButton = container.querySelector('.filter-button.active');
      
      expect(buttons.length).toBe(3);
      expect(activeButton).toBeInTheDocument();
      expect(activeButton?.textContent).toContain('Sadece Tatil Günleri');
    });
  });

  describe('Filter interactions (Requirement 3.5)', () => {
    it('should call onFilterChange with "all" when clicking "Tüm Tatiller"', async () => {
      const user = userEvent.setup();
      const onFilterChange = vi.fn();
      
      render(
        <HolidayFilterBar
          {...defaultProps}
          onFilterChange={onFilterChange}
        />
      );
      
      await user.click(screen.getByText('Tüm Tatiller'));
      expect(onFilterChange).toHaveBeenCalledWith('all');
    });

    it('should call onFilterChange with "holiday" when clicking "Sadece Tatil Günleri"', async () => {
      const user = userEvent.setup();
      const onFilterChange = vi.fn();
      
      render(
        <HolidayFilterBar
          {...defaultProps}
          onFilterChange={onFilterChange}
        />
      );
      
      await user.click(screen.getByText('Sadece Tatil Günleri'));
      expect(onFilterChange).toHaveBeenCalledWith('holiday');
    });

    it('should call onFilterChange with "official" when clicking "Sadece Resmi Tatiller"', async () => {
      const user = userEvent.setup();
      const onFilterChange = vi.fn();
      
      render(
        <HolidayFilterBar
          {...defaultProps}
          onFilterChange={onFilterChange}
        />
      );
      
      await user.click(screen.getByText('Sadece Resmi Tatiller'));
      expect(onFilterChange).toHaveBeenCalledWith('official');
    });

    it('should update active state when filter changes', () => {
      const { container, rerender } = render(
        <HolidayFilterBar {...defaultProps} filterType="all" />
      );
      
      let activeButton = container.querySelector('.filter-button.active');
      expect(activeButton?.textContent).toContain('Tüm Tatiller');
      
      rerender(
        <HolidayFilterBar {...defaultProps} filterType="official" />
      );
      
      activeButton = container.querySelector('.filter-button.active');
      expect(activeButton?.textContent).toContain('Sadece Resmi Tatiller');
    });
  });

  describe('Filter counts update', () => {
    it('should update counts when props change', () => {
      const { rerender } = render(<HolidayFilterBar {...defaultProps} />);
      
      expect(screen.getByText('8')).toBeInTheDocument(); // 5 + 3
      expect(screen.getByText('5')).toBeInTheDocument();
      expect(screen.getByText('3')).toBeInTheDocument();
      
      rerender(
        <HolidayFilterBar
          {...defaultProps}
          holidayCount={10}
          officialHolidayCount={7}
        />
      );
      
      expect(screen.getByText('17')).toBeInTheDocument(); // 10 + 7
      expect(screen.getByText('10')).toBeInTheDocument();
      expect(screen.getByText('7')).toBeInTheDocument();
    });

    it('should handle zero counts', () => {
      render(
        <HolidayFilterBar
          {...defaultProps}
          holidayCount={0}
          officialHolidayCount={0}
        />
      );
      
      const zeroCounts = screen.getAllByText('0');
      expect(zeroCounts.length).toBeGreaterThanOrEqual(3);
    });
  });
});
