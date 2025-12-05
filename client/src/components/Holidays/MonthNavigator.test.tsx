import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import MonthNavigator from './MonthNavigator';

describe('MonthNavigator Integration Tests', () => {
  const defaultProps = {
    currentDate: new Date(2024, 0, 15), // January 15, 2024
    onPreviousMonth: vi.fn(),
    onNextMonth: vi.fn(),
    onToday: vi.fn(),
  };

  describe('Month navigator rendering (Requirement 7.1)', () => {
    it('should render month and year display', () => {
      render(<MonthNavigator {...defaultProps} />);
      
      expect(screen.getByText('Ocak 2024')).toBeInTheDocument();
    });

    it('should render previous month button', () => {
      render(<MonthNavigator {...defaultProps} />);
      
      const prevButton = screen.getByLabelText('Önceki ay');
      expect(prevButton).toBeInTheDocument();
    });

    it('should render next month button', () => {
      render(<MonthNavigator {...defaultProps} />);
      
      const nextButton = screen.getByLabelText('Sonraki ay');
      expect(nextButton).toBeInTheDocument();
    });

    it('should render today button', () => {
      render(<MonthNavigator {...defaultProps} />);
      
      const todayButton = screen.getByText('Bugün');
      expect(todayButton).toBeInTheDocument();
    });
  });

  describe('Month navigation interactions (Requirement 7.2, 7.3, 7.4)', () => {
    it('should call onPreviousMonth when clicking previous button', async () => {
      const user = userEvent.setup();
      const onPreviousMonth = vi.fn();
      
      render(
        <MonthNavigator
          {...defaultProps}
          onPreviousMonth={onPreviousMonth}
        />
      );
      
      const prevButton = screen.getByLabelText('Önceki ay');
      await user.click(prevButton);
      
      expect(onPreviousMonth).toHaveBeenCalledTimes(1);
    });

    it('should call onNextMonth when clicking next button', async () => {
      const user = userEvent.setup();
      const onNextMonth = vi.fn();
      
      render(
        <MonthNavigator
          {...defaultProps}
          onNextMonth={onNextMonth}
        />
      );
      
      const nextButton = screen.getByLabelText('Sonraki ay');
      await user.click(nextButton);
      
      expect(onNextMonth).toHaveBeenCalledTimes(1);
    });

    it('should call onToday when clicking today button', async () => {
      const user = userEvent.setup();
      const onToday = vi.fn();
      
      render(
        <MonthNavigator
          {...defaultProps}
          onToday={onToday}
        />
      );
      
      const todayButton = screen.getByText('Bugün');
      await user.click(todayButton);
      
      expect(onToday).toHaveBeenCalledTimes(1);
    });
  });

  describe('Month display updates (Requirement 7.5)', () => {
    it('should update display when currentDate changes', () => {
      const { rerender } = render(<MonthNavigator {...defaultProps} />);
      
      expect(screen.getByText('Ocak 2024')).toBeInTheDocument();
      
      // Change to February
      rerender(
        <MonthNavigator
          {...defaultProps}
          currentDate={new Date(2024, 1, 15)}
        />
      );
      
      expect(screen.getByText('Şubat 2024')).toBeInTheDocument();
    });

    it('should display correct month names for all months', () => {
      const months = [
        'Ocak', 'Şubat', 'Mart', 'Nisan', 'Mayıs', 'Haziran',
        'Temmuz', 'Ağustos', 'Eylül', 'Ekim', 'Kasım', 'Aralık'
      ];
      
      months.forEach((monthName, index) => {
        const { rerender } = render(
          <MonthNavigator
            {...defaultProps}
            currentDate={new Date(2024, index, 1)}
          />
        );
        
        expect(screen.getByText(`${monthName} 2024`)).toBeInTheDocument();
        
        // Clean up for next iteration
        rerender(<div />);
      });
    });

    it('should handle year changes correctly', () => {
      const { rerender } = render(
        <MonthNavigator
          {...defaultProps}
          currentDate={new Date(2024, 11, 15)} // December 2024
        />
      );
      
      expect(screen.getByText('Aralık 2024')).toBeInTheDocument();
      
      // Change to January 2025
      rerender(
        <MonthNavigator
          {...defaultProps}
          currentDate={new Date(2025, 0, 15)}
        />
      );
      
      expect(screen.getByText('Ocak 2025')).toBeInTheDocument();
    });
  });

  describe('Button accessibility', () => {
    it('should have proper aria labels', () => {
      render(<MonthNavigator {...defaultProps} />);
      
      expect(screen.getByLabelText('Önceki ay')).toBeInTheDocument();
      expect(screen.getByLabelText('Sonraki ay')).toBeInTheDocument();
      expect(screen.getByLabelText('Bugüne dön')).toBeInTheDocument();
    });

    it('should have proper titles for tooltips', () => {
      render(<MonthNavigator {...defaultProps} />);
      
      const prevButton = screen.getByLabelText('Önceki ay');
      const nextButton = screen.getByLabelText('Sonraki ay');
      const todayButton = screen.getByLabelText('Bugüne dön');
      
      expect(prevButton).toHaveAttribute('title', 'Önceki ay');
      expect(nextButton).toHaveAttribute('title', 'Sonraki ay');
      expect(todayButton).toHaveAttribute('title', 'Bugüne dön');
    });
  });
});
