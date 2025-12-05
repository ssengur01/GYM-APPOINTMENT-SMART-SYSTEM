import React, { useState, useEffect } from 'react';
import api from '../config/api';
import LoadingSpinner from '../components/common/LoadingSpinner';
import './MyShifts.css';

interface ShiftAssignment {
  id: number;
  trainerId: number;
  date: string;
  shiftName: string;
  startTime: string;
  endTime: string;
  isHoliday: boolean;
  isOvertimeWork: boolean;
}

const MyShifts: React.FC = () => {
  const [assignments, setAssignments] = useState<ShiftAssignment[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [startDate, setStartDate] = useState<string>(
    new Date(new Date().getFullYear(), new Date().getMonth(), 1).toISOString().split('T')[0]
  );
  const [endDate, setEndDate] = useState<string>(
    new Date(new Date().getFullYear(), new Date().getMonth() + 1, 0).toISOString().split('T')[0]
  );

  useEffect(() => {
    loadMyShifts();
  }, [startDate, endDate]);

  const loadMyShifts = async () => {
    try {
      setLoading(true);
      setError(null);
      
      // Get trainer info first to get trainerId
      const trainerResponse = await api.get('/trainer/me');
      const trainerId = trainerResponse.data.id;
      
      // Then get shift assignments
      const response = await api.get(
        `/shift/assignments/trainer/${trainerId}?startDate=${startDate}&endDate=${endDate}`
      );
      setAssignments(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Vardiyalar yüklenirken hata oluştu');
    } finally {
      setLoading(false);
    }
  };

  const formatShortDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('tr-TR', { 
      day: '2-digit', 
      month: 'short'
    });
  };

  const getDayOfWeek = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('tr-TR', { weekday: 'short' });
  };

  const groupByWeek = () => {
    const weeks: { [key: string]: ShiftAssignment[] } = {};
    
    assignments.forEach(assignment => {
      const date = new Date(assignment.date);
      const weekStart = new Date(date);
      weekStart.setDate(date.getDate() - date.getDay() + 1); // Monday
      const weekKey = weekStart.toISOString().split('T')[0];
      
      if (!weeks[weekKey]) {
        weeks[weekKey] = [];
      }
      weeks[weekKey].push(assignment);
    });
    
    return weeks;
  };

  if (loading) {
    return <LoadingSpinner fullScreen />;
  }

  const weeks = groupByWeek();

  return (
    <div className="my-shifts-page">
      <div className="page-header">
        <h1>Vardiyalarım</h1>
      </div>

      <div className="date-filters">
        <div className="form-group">
          <label>Başlangıç Tarihi</label>
          <input
            type="date"
            value={startDate}
            onChange={(e) => setStartDate(e.target.value)}
          />
        </div>

        <div className="form-group">
          <label>Bitiş Tarihi</label>
          <input
            type="date"
            value={endDate}
            onChange={(e) => setEndDate(e.target.value)}
          />
        </div>
      </div>

      {error && <div className="error-message">{error}</div>}

      {assignments.length === 0 ? (
        <div className="empty-state">
          Bu tarih aralığında size atanmış vardiya bulunmuyor
        </div>
      ) : (
        <div className="shifts-calendar">
          {Object.keys(weeks).sort().map(weekKey => (
            <div key={weekKey} className="week-group">
              <h3 className="week-header">
                {new Date(weekKey).toLocaleDateString('tr-TR', { 
                  day: 'numeric', 
                  month: 'long',
                  year: 'numeric'
                })} Haftası
              </h3>
              <div className="week-grid">
                {weeks[weekKey].sort((a, b) => 
                  new Date(a.date).getTime() - new Date(b.date).getTime()
                ).map(assignment => (
                  <div key={assignment.id} className="shift-card">
                    <div className="shift-date">
                      <div className="day-name">{getDayOfWeek(assignment.date)}</div>
                      <div className="date-number">{formatShortDate(assignment.date)}</div>
                    </div>
                    <div className="shift-details">
                      <div className="shift-name">{assignment.shiftName}</div>
                      <div className="shift-time">
                        {assignment.startTime} - {assignment.endTime}
                      </div>
                      {assignment.isHoliday && (
                        <span className="badge badge-warning">Tatil</span>
                      )}
                      {assignment.isOvertimeWork && (
                        <span className="badge badge-info">Fazla Mesai</span>
                      )}
                    </div>
                  </div>
                ))}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default MyShifts;
