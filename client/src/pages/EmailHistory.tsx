import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../config/api';
import EmailHistoryTable from '../components/EmailHistory/EmailHistoryTable';
import LoadingSpinner from '../components/common/LoadingSpinner';
import { showError, getErrorMessage } from '../utils/toast';
import './EmailHistory.css';

interface EmailReminder {
  id: number;
  appointmentId: number;
  customerId: number;
  customerName: string;
  customerEmail: string;
  appointmentDateTime: string;
  scheduledSendTime: string;
  status: number;
  retryCount: number;
  sentAt: string | null;
  errorMessage: string | null;
}

interface EmailHistoryResponse {
  reminders: EmailReminder[];
  startDate: string;
  endDate: string;
  totalCount: number;
}

const EmailHistory: React.FC = () => {
  const { t } = useTranslation();
  const [reminders, setReminders] = useState<EmailReminder[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  
  // Date range state - default to last 30 days
  const [startDate, setStartDate] = useState<string>(() => {
    const date = new Date();
    date.setDate(date.getDate() - 30);
    return date.toISOString().split('T')[0];
  });
  
  const [endDate, setEndDate] = useState<string>(() => {
    const date = new Date();
    return date.toISOString().split('T')[0];
  });

  const [statusFilter, setStatusFilter] = useState<number | null>(null);
  const [filteredReminders, setFilteredReminders] = useState<EmailReminder[]>([]);

  useEffect(() => {
    loadEmailHistory();
  }, []);

  useEffect(() => {
    filterReminders();
  }, [reminders, statusFilter]);

  const loadEmailHistory = async () => {
    try {
      setLoading(true);
      setError(null);
      
      const params = new URLSearchParams();
      if (startDate) {
        params.append('startDate', new Date(startDate).toISOString());
      }
      if (endDate) {
        params.append('endDate', new Date(endDate).toISOString());
      }

      const response = await api.get<EmailHistoryResponse>(
        `/email-reminders/history?${params.toString()}`
      );
      
      setReminders(response.data.reminders);
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, t('emailHistory.loadError'));
      setError(errorMsg);
      showError(errorMsg);
    } finally {
      setLoading(false);
    }
  };

  const filterReminders = () => {
    let filtered = [...reminders];

    if (statusFilter !== null) {
      filtered = filtered.filter((r) => r.status === statusFilter);
    }

    setFilteredReminders(filtered);
  };

  const handleDateRangeChange = () => {
    if (startDate && endDate) {
      const start = new Date(startDate);
      const end = new Date(endDate);
      
      if (start > end) {
        showError(t('emailHistory.invalidDateRange'));
        return;
      }
      
      loadEmailHistory();
    }
  };

  const handleRefresh = () => {
    loadEmailHistory();
  };

  const getStatusCounts = () => {
    const counts = {
      total: reminders.length,
      pending: reminders.filter((r) => r.status === 0).length,
      sent: reminders.filter((r) => r.status === 1).length,
      failed: reminders.filter((r) => r.status === 2).length,
      cancelled: reminders.filter((r) => r.status === 3).length,
    };
    return counts;
  };

  const counts = getStatusCounts();

  if (loading && reminders.length === 0) {
    return <LoadingSpinner fullScreen />;
  }

  return (
    <div className="email-history-page">
      <div className="page-header">
        <h1>{t('emailHistory.title')}</h1>
        <button className="btn btn-secondary" onClick={handleRefresh}>
          {t('emailHistory.refresh')}
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      <div className="email-history-filters">
        <div className="date-range-filter">
          <div className="filter-group">
            <label>{t('emailHistory.startDate')}</label>
            <input
              type="date"
              value={startDate}
              onChange={(e) => setStartDate(e.target.value)}
              className="date-input"
            />
          </div>

          <div className="filter-group">
            <label>{t('emailHistory.endDate')}</label>
            <input
              type="date"
              value={endDate}
              onChange={(e) => setEndDate(e.target.value)}
              className="date-input"
            />
          </div>

          <button
            className="btn btn-primary"
            onClick={handleDateRangeChange}
            disabled={loading}
          >
            {t('emailHistory.applyFilter')}
          </button>
        </div>

        <div className="status-filter">
          <label>{t('emailHistory.filterByStatus')}</label>
          <select
            value={statusFilter ?? ''}
            onChange={(e) =>
              setStatusFilter(e.target.value ? Number(e.target.value) : null)
            }
            className="status-select"
          >
            <option value="">{t('emailHistory.allStatuses')}</option>
            <option value="0">{t('emailHistory.statusPending')}</option>
            <option value="1">{t('emailHistory.statusSent')}</option>
            <option value="2">{t('emailHistory.statusFailed')}</option>
            <option value="3">{t('emailHistory.statusCancelled')}</option>
          </select>
        </div>
      </div>

      <div className="email-history-stats">
        <div className="stat-card">
          <div className="stat-label">{t('emailHistory.total')}</div>
          <div className="stat-value">{counts.total}</div>
        </div>
        <div className="stat-card stat-sent">
          <div className="stat-label">{t('emailHistory.statusSent')}</div>
          <div className="stat-value">{counts.sent}</div>
        </div>
        <div className="stat-card stat-pending">
          <div className="stat-label">{t('emailHistory.statusPending')}</div>
          <div className="stat-value">{counts.pending}</div>
        </div>
        <div className="stat-card stat-failed">
          <div className="stat-label">{t('emailHistory.statusFailed')}</div>
          <div className="stat-value">{counts.failed}</div>
        </div>
        <div className="stat-card stat-cancelled">
          <div className="stat-label">{t('emailHistory.statusCancelled')}</div>
          <div className="stat-value">{counts.cancelled}</div>
        </div>
      </div>

      <EmailHistoryTable reminders={filteredReminders} loading={loading} />
    </div>
  );
};

export default EmailHistory;
