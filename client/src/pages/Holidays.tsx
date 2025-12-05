import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../config/api';
import HolidayCalendarView from '../components/Holidays/HolidayCalendarView';
import type { HolidayDto } from '../components/Holidays/HolidayCalendarView';
import HolidayFilterBar from '../components/Holidays/HolidayFilterBar';
import type { FilterType } from '../components/Holidays/HolidayFilterBar';
import MonthNavigator from '../components/Holidays/MonthNavigator';
import HolidayContextMenu from '../components/Holidays/HolidayContextMenu';
import AppointmentModal from '../components/Appointments/AppointmentModal';
import { showSuccess, showError } from '../utils/toast';
import './Holidays.css';

interface HolidaysPageState {
  currentDate: Date;
  holidays: HolidayDto[];
  filterType: FilterType;
  loading: boolean;
  contextMenu: {
    visible: boolean;
    position: { x: number; y: number };
    date: Date | null;
    existingHoliday?: HolidayDto;
  };
  appointmentModal: {
    visible: boolean;
    selectedDate: Date | null;
  };
}

const Holidays: React.FC = () => {
  const { t } = useTranslation();
  
  const [state, setState] = useState<HolidaysPageState>({
    currentDate: new Date(),
    holidays: [],
    filterType: 'all',
    loading: true,
    contextMenu: {
      visible: false,
      position: { x: 0, y: 0 },
      date: null,
    },
    appointmentModal: {
      visible: false,
      selectedDate: null,
    },
  });

  // Load holidays for the current month
  const loadHolidays = async (date: Date) => {
    try {
      setState(prev => ({ ...prev, loading: true }));
      
      // Get start and end of the month
      const year = date.getFullYear();
      const month = date.getMonth();
      const startDate = new Date(year, month, 1);
      const endDate = new Date(year, month + 1, 0);
      
      // Format dates for API
      const startDateStr = startDate.toISOString().split('T')[0];
      const endDateStr = endDate.toISOString().split('T')[0];
      
      // Load holidays with IsOfficial support using the range endpoint
      const response = await api.get(`/holiday/range?startDate=${startDateStr}&endDate=${endDateStr}`);
      
      console.log('Loaded holidays:', response.data);
      
      setState(prev => ({
        ...prev,
        holidays: response.data,
        loading: false,
      }));
    } catch (err: any) {
      console.error('Error loading holidays:', err);
      showError(err.response?.data?.message || 'Tatiller yüklenirken bir hata oluştu');
      setState(prev => ({ ...prev, loading: false }));
    }
  };

  useEffect(() => {
    loadHolidays(state.currentDate);
  }, [state.currentDate]);

  // Month navigation handlers
  const handlePreviousMonth = () => {
    setState(prev => {
      const newDate = new Date(prev.currentDate);
      newDate.setMonth(newDate.getMonth() - 1);
      return { ...prev, currentDate: newDate };
    });
  };

  const handleNextMonth = () => {
    setState(prev => {
      const newDate = new Date(prev.currentDate);
      newDate.setMonth(newDate.getMonth() + 1);
      return { ...prev, currentDate: newDate };
    });
  };

  const handleToday = () => {
    setState(prev => ({ ...prev, currentDate: new Date() }));
  };

  // Filter change handler
  const handleFilterChange = (filterType: FilterType) => {
    setState(prev => ({ ...prev, filterType }));
  };

  // Date click handler - open appointment modal for official holidays
  const handleDateClick = (date: Date) => {
    // Find if this date has an official holiday
    const holiday = state.holidays.find(h => {
      const holidayDate = new Date(h.date);
      return (
        holidayDate.getFullYear() === date.getFullYear() &&
        holidayDate.getMonth() === date.getMonth() &&
        holidayDate.getDate() === date.getDate() &&
        h.isOfficial
      );
    });

    // Only open appointment modal if it's an official holiday
    if (holiday) {
      setState(prev => ({
        ...prev,
        appointmentModal: {
          visible: true,
          selectedDate: date,
        },
      }));
    }
  };

  // Date right-click handler - open context menu
  const handleDateRightClick = (date: Date, event: React.MouseEvent) => {
    event.preventDefault();
    
    // Find if this date already has a holiday
    const existingHoliday = state.holidays.find(h => {
      const holidayDate = new Date(h.date);
      return (
        holidayDate.getFullYear() === date.getFullYear() &&
        holidayDate.getMonth() === date.getMonth() &&
        holidayDate.getDate() === date.getDate()
      );
    });

    setState(prev => ({
      ...prev,
      contextMenu: {
        visible: true,
        position: { x: event.clientX, y: event.clientY },
        date,
        existingHoliday,
      },
    }));
  };

  // Context menu handlers
  const handleMarkAsHoliday = async () => {
    if (!state.contextMenu.date) return;

    try {
      // Format date correctly without timezone issues
      const year = state.contextMenu.date.getFullYear();
      const month = String(state.contextMenu.date.getMonth() + 1).padStart(2, '0');
      const day = String(state.contextMenu.date.getDate()).padStart(2, '0');
      const dateStr = `${year}-${month}-${day}`;
      
      await api.post('/holiday', {
        date: dateStr,
        description: 'Tatil Günü',
        isOfficial: false,
      });

      showSuccess('Tatil günü başarıyla eklendi');
      await loadHolidays(state.currentDate);
    } catch (err: any) {
      console.error('Error creating holiday:', err);
      showError(err.response?.data?.message || 'Tatil günü eklenirken bir hata oluştu');
    } finally {
      handleContextMenuClose();
    }
  };

  const handleMarkAsOfficialHoliday = async () => {
    if (!state.contextMenu.date) return;

    try {
      // Format date correctly without timezone issues
      const year = state.contextMenu.date.getFullYear();
      const month = String(state.contextMenu.date.getMonth() + 1).padStart(2, '0');
      const day = String(state.contextMenu.date.getDate()).padStart(2, '0');
      const dateStr = `${year}-${month}-${day}`;
      
      await api.post('/holiday', {
        date: dateStr,
        description: 'Resmi Tatil',
        isOfficial: true,
      });

      showSuccess('Resmi tatil başarıyla eklendi');
      await loadHolidays(state.currentDate);
    } catch (err: any) {
      console.error('Error creating official holiday:', err);
      showError(err.response?.data?.message || 'Resmi tatil eklenirken bir hata oluştu');
    } finally {
      handleContextMenuClose();
    }
  };

  const handleRemoveHoliday = async () => {
    if (!state.contextMenu.existingHoliday) return;

    try {
      await api.delete(`/holiday/${state.contextMenu.existingHoliday.id}`);
      showSuccess('Tatil işareti kaldırıldı');
      await loadHolidays(state.currentDate);
    } catch (err: any) {
      console.error('Error removing holiday:', err);
      showError(err.response?.data?.message || 'Tatil kaldırılırken bir hata oluştu');
    } finally {
      handleContextMenuClose();
    }
  };

  const handleContextMenuClose = () => {
    setState(prev => ({
      ...prev,
      contextMenu: {
        visible: false,
        position: { x: 0, y: 0 },
        date: null,
      },
    }));
  };

  // Appointment modal handlers
  const handleAppointmentModalClose = () => {
    setState(prev => ({
      ...prev,
      appointmentModal: {
        visible: false,
        selectedDate: null,
      },
    }));
  };

  const handleAppointmentSuccess = () => {
    showSuccess('Randevu başarıyla oluşturuldu');
    handleAppointmentModalClose();
  };

  // Calculate holiday counts for filter bar
  const holidayCount = state.holidays.filter(h => !h.isOfficial).length;
  const officialHolidayCount = state.holidays.filter(h => h.isOfficial).length;

  if (state.loading) {
    return <div className="loading">{t('common.loading')}</div>;
  }

  return (
    <div className="holidays-page">
      <div className="page-header">
        <h1>{t('holidays.title')}</h1>
      </div>

      {/* Month Navigator */}
      <MonthNavigator
        currentDate={state.currentDate}
        onPreviousMonth={handlePreviousMonth}
        onNextMonth={handleNextMonth}
        onToday={handleToday}
      />

      {/* Filter Bar */}
      <HolidayFilterBar
        filterType={state.filterType}
        onFilterChange={handleFilterChange}
        holidayCount={holidayCount}
        officialHolidayCount={officialHolidayCount}
      />

      {/* Calendar View */}
      <HolidayCalendarView
        holidays={state.holidays}
        selectedDate={state.currentDate}
        onDateClick={handleDateClick}
        onDateRightClick={handleDateRightClick}
        filterType={state.filterType}
      />

      {/* Context Menu */}
      {state.contextMenu.visible && state.contextMenu.date && (
        <HolidayContextMenu
          position={state.contextMenu.position}
          date={state.contextMenu.date}
          existingHoliday={state.contextMenu.existingHoliday}
          onMarkAsHoliday={handleMarkAsHoliday}
          onMarkAsOfficialHoliday={handleMarkAsOfficialHoliday}
          onRemoveHoliday={handleRemoveHoliday}
          onClose={handleContextMenuClose}
        />
      )}

      {/* Appointment Modal */}
      {state.appointmentModal.visible && state.appointmentModal.selectedDate && (
        <AppointmentModal
          isOpen={state.appointmentModal.visible}
          onClose={handleAppointmentModalClose}
          onSuccess={handleAppointmentSuccess}
          prefilledData={{
            dateTime: new Date(
              state.appointmentModal.selectedDate.getFullYear(),
              state.appointmentModal.selectedDate.getMonth(),
              state.appointmentModal.selectedDate.getDate(),
              9,
              0
            ).toISOString().slice(0, 16),
            roomId: undefined,
            roomName: undefined,
          }}
        />
      )}
    </div>
  );
};

export default Holidays;
