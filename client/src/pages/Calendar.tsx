import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../config/api';
import LoadingSpinner from '../components/common/LoadingSpinner';
import { showError, getErrorMessage } from '../utils/toast';
import './Calendar.css';
import AppointmentModal from '../components/Appointments/AppointmentModal';
import CalendarCellDetailsModal from '../components/Calendar/CalendarCellDetailsModal';

type ViewMode = 'daily' | 'weekly' | 'monthly';

interface CalendarCell {
  roomId: number;
  roomName: string;
  dateTime: string;
  occupiedCount: number;
  availableCount: number;
  totalCapacity: number;
  status: 'Available' | 'AlmostFull' | 'Full';
  appointments: any[];
}

interface TimeSlot {
  hour: number;
  displayTime: string;
}

interface Room {
  id: number;
  name: string;
  capacity: number;
  isActive: boolean;
}

interface DailyCalendarView {
  date: string;
  timeSlots: TimeSlot[];
  rooms: Room[];
  cells: { [key: string]: CalendarCell };
}

interface WeeklyCalendarView {
  weekStartDate: string;
  weekEndDate: string;
  days: DailyCalendarView[];
}

interface DailySummary {
  date: string;
  totalAppointments: number;
  totalOccupancy: number;
  totalCapacity: number;
  overallStatus: 'Available' | 'AlmostFull' | 'Full';
}

interface MonthlyCalendarView {
  year: number;
  month: number;
  monthName: string;
  dailySummaries: DailySummary[];
}

const Calendar: React.FC = () => {
  const { t } = useTranslation();
  const [viewMode, setViewMode] = useState<ViewMode>('daily');
  const [currentDate, setCurrentDate] = useState(new Date());
  const [dailyView, setDailyView] = useState<DailyCalendarView | null>(null);
  const [weeklyView, setWeeklyView] = useState<WeeklyCalendarView | null>(null);
  const [monthlyView, setMonthlyView] = useState<MonthlyCalendarView | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [showAppointmentModal, setShowAppointmentModal] = useState(false);
  const [selectedCell, setSelectedCell] = useState<{
    roomId: number;
    roomName: string;
    dateTime: string;
  } | null>(null);
  const [showDetailsModal, setShowDetailsModal] = useState(false);
  const [detailsModalData, setDetailsModalData] = useState<{
    roomName: string;
    dateTime: string;
    appointments: any[];
    capacity: number;
  } | null>(null);

  useEffect(() => {
    loadCalendarData();
  }, [viewMode, currentDate]);

  const loadCalendarData = async () => {
    setLoading(true);
    setError(null);
    try {
      if (viewMode === 'daily') {
        const dateStr = currentDate.toISOString().split('T')[0];
        const response = await api.get(`/calendar/daily?date=${dateStr}`);
        setDailyView(response.data);
      } else if (viewMode === 'weekly') {
        const dateStr = currentDate.toISOString().split('T')[0];
        const response = await api.get(`/calendar/weekly?weekStartDate=${dateStr}`);
        setWeeklyView(response.data);
      } else if (viewMode === 'monthly') {
        const year = currentDate.getFullYear();
        const month = currentDate.getMonth() + 1;
        const response = await api.get(`/calendar/monthly?year=${year}&month=${month}`);
        setMonthlyView(response.data);
      }
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, t('calendar.loadError'));
      setError(errorMsg);
      showError(errorMsg);
    } finally {
      setLoading(false);
    }
  };

  const handlePrevious = () => {
    const newDate = new Date(currentDate);
    if (viewMode === 'daily') {
      newDate.setDate(newDate.getDate() - 1);
    } else if (viewMode === 'weekly') {
      // Haftalık görünümde tam 7 gün geriye git
      newDate.setDate(newDate.getDate() - 7);
      // Saat bilgisini sıfırla
      newDate.setHours(0, 0, 0, 0);
    } else if (viewMode === 'monthly') {
      newDate.setMonth(newDate.getMonth() - 1);
    }
    setCurrentDate(newDate);
  };

  const handleNext = () => {
    const newDate = new Date(currentDate);
    if (viewMode === 'daily') {
      newDate.setDate(newDate.getDate() + 1);
    } else if (viewMode === 'weekly') {
      // Haftalık görünümde tam 7 gün ileriye git
      newDate.setDate(newDate.getDate() + 7);
      // Saat bilgisini sıfırla
      newDate.setHours(0, 0, 0, 0);
    } else if (viewMode === 'monthly') {
      newDate.setMonth(newDate.getMonth() + 1);
    }
    setCurrentDate(newDate);
  };

  const handleToday = () => {
    setCurrentDate(new Date());
  };

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'Available':
        return 'status-available';
      case 'AlmostFull':
        return 'status-almost-full';
      case 'Full':
        return 'status-full';
      default:
        return '';
    }
  };

  const handleCellClick = (cell: CalendarCell) => {
    setDetailsModalData({
      roomName: cell.roomName,
      dateTime: cell.dateTime,
      appointments: cell.appointments || [],
      capacity: cell.totalCapacity
    });
    setShowDetailsModal(true);
  };

  const handleCellRightClick = (e: React.MouseEvent, cell: CalendarCell) => {
    e.preventDefault();
    setSelectedCell({
      roomId: cell.roomId,
      roomName: cell.roomName,
      dateTime: cell.dateTime
    });
    setShowAppointmentModal(true);
  };

  const handleAppointmentCreated = () => {
    setShowAppointmentModal(false);
    setSelectedCell(null);
    loadCalendarData();
  };

  const formatDate = (dateStr: string) => {
    const date = new Date(dateStr);
    return date.toLocaleDateString('tr-TR', { 
      year: 'numeric', 
      month: 'long', 
      day: 'numeric' 
    });
  };



  const getDayName = (dateStr: string) => {
    const date = new Date(dateStr);
    const dayIndex = date.getDay();
    const days = ['sunday', 'monday', 'tuesday', 'wednesday', 'thursday', 'friday', 'saturday'];
    return t(`calendar.${days[dayIndex]}`);
  };

  return (
    <div className="calendar-container">
      <div className="calendar-header">
        <h1>{t('calendar.title')}</h1>
        
        <div className="calendar-controls">
          <div className="view-switcher">
            <button
              className={viewMode === 'daily' ? 'active' : ''}
              onClick={() => setViewMode('daily')}
            >
              {t('calendar.dailyView')}
            </button>
            <button
              className={viewMode === 'weekly' ? 'active' : ''}
              onClick={() => setViewMode('weekly')}
            >
              {t('calendar.weeklyView')}
            </button>
            <button
              className={viewMode === 'monthly' ? 'active' : ''}
              onClick={() => setViewMode('monthly')}
            >
              {t('calendar.monthlyView')}
            </button>
          </div>

          <div className="navigation-controls">
            <button onClick={handlePrevious}>
              {viewMode === 'daily' && t('calendar.previousDay')}
              {viewMode === 'weekly' && t('calendar.previousWeek')}
              {viewMode === 'monthly' && t('calendar.previousMonth')}
            </button>
            <button onClick={handleToday}>{t('calendar.today')}</button>
            <button onClick={handleNext}>
              {viewMode === 'daily' && t('calendar.nextDay')}
              {viewMode === 'weekly' && t('calendar.nextWeek')}
              {viewMode === 'monthly' && t('calendar.nextMonth')}
            </button>
          </div>
        </div>
      </div>

      {error && <div className="error-message">{error}</div>}
      {loading && <LoadingSpinner />}

      {!loading && !error && (
        <>
          {viewMode === 'daily' && dailyView && (
            <div className="daily-view">
              <h2>{formatDate(dailyView.date)}</h2>
              <div className="calendar-grid">
                <div className="grid-header">
                  <div className="time-column-header">{t('calendar.time')}</div>
                  {dailyView.rooms.map(room => (
                    <div key={room.id} className="room-column-header">
                      {room.name}
                    </div>
                  ))}
                </div>
                <div className="grid-body">
                  {dailyView.timeSlots.map(timeSlot => (
                    <div key={timeSlot.hour} className="time-row">
                      <div className="time-cell">{timeSlot.displayTime}</div>
                      {dailyView.rooms.map(room => {
                        const cellKey = `${room.id}_${timeSlot.hour}`;
                        const cell = dailyView.cells[cellKey];
                        return (
                          <div
                            key={cellKey}
                            className={`calendar-cell ${cell ? getStatusColor(cell.status) : ''}`}
                            onClick={() => cell && handleCellClick(cell)}
                            onContextMenu={(e) => cell && handleCellRightClick(e, cell)}
                            style={{ cursor: cell ? 'pointer' : 'default' }}
                          >
                            {cell && (
                              <div className="cell-content">
                                <div className="occupancy-info">
                                  <span className="occupied">{cell.occupiedCount} {t('calendar.occupied')}</span>
                                  <span className="available">{cell.availableCount} {t('calendar.available')}</span>
                                  <span className="capacity">{cell.totalCapacity} {t('calendar.capacity')}</span>
                                </div>
                              </div>
                            )}
                          </div>
                        );
                      })}
                    </div>
                  ))}
                </div>
              </div>
            </div>
          )}

          {viewMode === 'weekly' && weeklyView && (
            <div className="weekly-view">
              <h2>
                {formatDate(weeklyView.weekStartDate)} - {formatDate(weeklyView.weekEndDate)}
              </h2>
              <div className="week-grid">
                {weeklyView.days.map((day, index) => (
                  <div key={index} className="day-column">
                    <div className="day-header">
                      <div className="day-name">{getDayName(day.date)}</div>
                      <div className="day-date">{new Date(day.date).getDate()}</div>
                    </div>
                    <div className="day-content">
                      {day.rooms.map(room => {
                        // cells is a dictionary, convert to array and filter
                        const roomCells = Object.values(day.cells).filter(c => c.roomId === room.id);
                        const totalOccupied = roomCells.reduce((sum, c) => sum + c.occupiedCount, 0);
                        const totalCapacity = roomCells.reduce((sum, c) => sum + c.totalCapacity, 0);
                        const allAppointments = roomCells.flatMap(c => c.appointments || []);
                        const status = totalCapacity === 0 ? 'Available' : 
                                      totalOccupied === 0 ? 'Available' :
                                      totalOccupied >= totalCapacity ? 'Full' : 'AlmostFull';
                        
                        return (
                          <div 
                            key={room.id} 
                            className={`room-summary ${getStatusColor(status)}`}
                            onClick={() => {
                              // Show all appointments for this room on this day
                              setDetailsModalData({
                                roomName: room.name,
                                dateTime: day.date,
                                appointments: allAppointments,
                                capacity: totalCapacity
                              });
                              setShowDetailsModal(true);
                            }}
                            onContextMenu={(e) => {
                              e.preventDefault();
                              // Sağ tık ile randevu oluştur
                              setSelectedCell({
                                roomId: room.id,
                                roomName: room.name,
                                dateTime: day.date
                              });
                              setShowAppointmentModal(true);
                            }}
                            style={{ cursor: 'pointer' }}
                          >
                            <div className="room-name">{room.name}</div>
                            <div className="room-stats">
                              {totalOccupied}/{totalCapacity}
                            </div>
                          </div>
                        );
                      })}
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}

          {viewMode === 'monthly' && monthlyView && (
            <div className="monthly-view">
              <h2>{monthlyView.monthName} {monthlyView.year}</h2>
              <div className="month-grid">
                {monthlyView.dailySummaries.map((summary, index) => {
                  const date = new Date(summary.date);
                  return (
                    <div 
                      key={index} 
                      className={`month-cell ${getStatusColor(summary.overallStatus)}`}
                      onClick={async () => {
                        // Load daily view for this date to get appointments
                        try {
                          const dateStr = summary.date.split('T')[0];
                          const response = await api.get(`/calendar/daily?date=${dateStr}`);
                          const dayData = response.data;
                          
                          // Collect all appointments from all cells
                          const allAppointments = Object.values(dayData.cells).flatMap((cell: any) => cell.appointments || []);
                          
                          setDetailsModalData({
                            roomName: 'Tüm Salonlar',
                            dateTime: summary.date,
                            appointments: allAppointments,
                            capacity: summary.totalCapacity
                          });
                          setShowDetailsModal(true);
                        } catch (err) {
                          showError('Randevu detayları yüklenemedi');
                        }
                      }}
                      style={{ cursor: 'pointer' }}
                    >
                      <div className="cell-date">{date.getDate()}</div>
                      <div className="cell-summary">
                        <div>{summary.totalAppointments} {t('calendar.appointments')}</div>
                        <div>{summary.totalOccupancy}/{summary.totalCapacity}</div>
                      </div>
                    </div>
                  );
                })}
              </div>
            </div>
          )}
        </>
      )}

      {showAppointmentModal && selectedCell && (
        <AppointmentModal
          isOpen={showAppointmentModal}
          onClose={() => {
            setShowAppointmentModal(false);
            setSelectedCell(null);
          }}
          onSuccess={handleAppointmentCreated}
          prefilledData={{
            roomId: selectedCell.roomId,
            roomName: selectedCell.roomName,
            dateTime: selectedCell.dateTime
          }}
        />
      )}

      {showDetailsModal && detailsModalData && (
        <CalendarCellDetailsModal
          isOpen={showDetailsModal}
          onClose={() => {
            setShowDetailsModal(false);
            setDetailsModalData(null);
          }}
          roomName={detailsModalData.roomName}
          dateTime={detailsModalData.dateTime}
          appointments={detailsModalData.appointments}
          capacity={detailsModalData.capacity}
          onAppointmentCancelled={loadCalendarData}
        />
      )}
    </div>
  );
};

export default Calendar;
