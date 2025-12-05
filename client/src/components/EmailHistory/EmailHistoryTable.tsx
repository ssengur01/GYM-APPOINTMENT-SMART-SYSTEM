import React from 'react';
import { useTranslation } from 'react-i18next';
import './EmailHistoryTable.css';

interface EmailReminder {
  id: number;
  appointmentId: number;
  customerId: number;
  customerName: string;
  customerEmail: string;
  appointmentDateTime: string;
  scheduledSendTime: string;
  status: number; // 0: Pending, 1: Sent, 2: Failed, 3: Cancelled
  retryCount: number;
  sentAt: string | null;
  errorMessage: string | null;
}

interface EmailHistoryTableProps {
  reminders: EmailReminder[];
  loading: boolean;
}

const EmailHistoryTable: React.FC<EmailHistoryTableProps> = ({ reminders, loading }) => {
  const { t } = useTranslation();

  const getStatusLabel = (status: number): string => {
    switch (status) {
      case 0:
        return t('emailHistory.statusPending');
      case 1:
        return t('emailHistory.statusSent');
      case 2:
        return t('emailHistory.statusFailed');
      case 3:
        return t('emailHistory.statusCancelled');
      default:
        return t('common.unknown');
    }
  };

  const getStatusClass = (status: number): string => {
    switch (status) {
      case 0:
        return 'status-pending';
      case 1:
        return 'status-sent';
      case 2:
        return 'status-failed';
      case 3:
        return 'status-cancelled';
      default:
        return '';
    }
  };

  const formatDateTime = (dateString: string): string => {
    const date = new Date(dateString);
    return date.toLocaleString('tr-TR', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  if (loading) {
    return (
      <div className="email-history-loading">
        <p>{t('common.loading')}</p>
      </div>
    );
  }

  if (reminders.length === 0) {
    return (
      <div className="email-history-empty">
        <p>{t('emailHistory.noReminders')}</p>
      </div>
    );
  }

  return (
    <div className="email-history-table-container">
      <table className="email-history-table">
        <thead>
          <tr>
            <th>{t('emailHistory.customerName')}</th>
            <th>{t('emailHistory.appointmentDate')}</th>
            <th>{t('emailHistory.sentDate')}</th>
            <th>{t('emailHistory.status')}</th>
            <th>{t('emailHistory.retryCount')}</th>
          </tr>
        </thead>
        <tbody>
          {reminders.map((reminder) => (
            <tr
              key={reminder.id}
              className={reminder.status === 2 ? 'failed-row' : ''}
            >
              <td>
                <div className="customer-info">
                  <div className="customer-name">{reminder.customerName}</div>
                  <div className="customer-email">{reminder.customerEmail}</div>
                </div>
              </td>
              <td>{formatDateTime(reminder.appointmentDateTime)}</td>
              <td>
                {reminder.sentAt
                  ? formatDateTime(reminder.sentAt)
                  : t('emailHistory.notSent')}
              </td>
              <td>
                <span className={`status-badge ${getStatusClass(reminder.status)}`}>
                  {getStatusLabel(reminder.status)}
                </span>
                {reminder.errorMessage && (
                  <div className="error-tooltip" title={reminder.errorMessage}>
                    ⚠️
                  </div>
                )}
              </td>
              <td>
                {reminder.retryCount > 0 && (
                  <span className="retry-count">{reminder.retryCount}</span>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default EmailHistoryTable;
