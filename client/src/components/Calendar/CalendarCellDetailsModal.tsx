import React, { useState } from 'react';
import './CalendarCellDetailsModal.css';
import ConfirmDialog from '../common/ConfirmDialog';
import api from '../../config/api';
import { showSuccess, showError, getErrorMessage } from '../../utils/toast';
import LoadingSpinner from '../common/LoadingSpinner';

interface Appointment {
  id: number;
  customerName: string;
  trainerName: string;
  dateTime: string;
  durationMinutes: number;
  status: string | number;
  isCompensation: boolean;
}

interface CalendarCellDetailsModalProps {
  isOpen: boolean;
  onClose: () => void;
  roomName: string;
  dateTime: string;
  appointments: Appointment[];
  capacity: number;
  onAppointmentCancelled?: () => void;
}

const CalendarCellDetailsModal: React.FC<CalendarCellDetailsModalProps> = ({
  isOpen,
  onClose,
  roomName,
  dateTime,
  appointments: initialAppointments,
  capacity,
  onAppointmentCancelled
}) => {
  const [showCancelDialog, setShowCancelDialog] = useState(false);
  const [selectedAppointment, setSelectedAppointment] = useState<Appointment | null>(null);
  const [appointments, setAppointments] = useState<Appointment[]>(initialAppointments);
  const [isCancelling, setIsCancelling] = useState(false);

  // Update local appointments when prop changes
  React.useEffect(() => {
    setAppointments(initialAppointments);
  }, [initialAppointments]);

  if (!isOpen) return null;

  const formatDateTime = (dateTimeStr: string) => {
    const date = new Date(dateTimeStr);
    return date.toLocaleString('tr-TR', {
      day: 'numeric',
      month: 'long',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  const formatTime = (dateTimeStr: string) => {
    const date = new Date(dateTimeStr);
    return date.toLocaleTimeString('tr-TR', {
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  const getStatusBadge = (status: string | number) => {
    // Convert number status to string
    // Status enum: 0=Scheduled, 1=Cancelled, 2=Completed, 3=NoShow
    const statusString = typeof status === 'number' 
      ? ['Scheduled', 'Cancelled', 'Completed', 'NoShow'][status] || 'Unknown'
      : status;

    const statusMap: { [key: string]: { label: string; className: string } } = {
      'Scheduled': { label: 'Planlandı', className: 'status-scheduled' },
      'Completed': { label: 'Tamamlandı', className: 'status-completed' },
      'Cancelled': { label: 'İptal', className: 'status-cancelled' },
      'NoShow': { label: 'Gelmedi', className: 'status-noshow' }
    };
    const statusInfo = statusMap[statusString] || { label: statusString, className: '' };
    return <span className={`status-badge ${statusInfo.className}`}>{statusInfo.label}</span>;
  };

  const canCancelAppointment = (status: string | number) => {
    // Check if status is 'Scheduled' (string) or 0 (number enum value)
    return status === 'Scheduled' || status === 0;
  };

  const handleCancelClick = (appointment: Appointment) => {
    setSelectedAppointment(appointment);
    setShowCancelDialog(true);
  };

  const handleConfirmCancel = async () => {
    if (!selectedAppointment) return;

    setIsCancelling(true);
    setShowCancelDialog(false);

    try {
      const response = await api.post(`/appointment/${selectedAppointment.id}/cancel`);
      
      if (response.data.success) {
        // Update the appointment status in the local state
        setAppointments(prevAppointments =>
          prevAppointments.map(apt =>
            apt.id === selectedAppointment.id
              ? { ...apt, status: 'Cancelled' }
              : apt
          )
        );

        // Show success message with compensation credit info
        const compensationCredit = response.data.compensationCredit;
        let successMessage = response.data.message || 'Randevu başarıyla iptal edildi';
        
        if (compensationCredit) {
          const expiresAt = new Date(compensationCredit.expiresAt);
          const formattedExpiry = expiresAt.toLocaleDateString('tr-TR', {
            day: 'numeric',
            month: 'long',
            year: 'numeric'
          });
          successMessage += `. Telafi kredisi oluşturuldu (Son kullanma: ${formattedExpiry})`;
        }
        
        showSuccess(successMessage);

        // Notify parent component to refresh data
        if (onAppointmentCancelled) {
          onAppointmentCancelled();
        }
      } else {
        showError(response.data.message || 'Randevu iptal edilemedi');
      }
    } catch (error: any) {
      const errorMessage = getErrorMessage(error, 'Randevu iptal edilirken bir hata oluştu');
      showError(errorMessage);
    } finally {
      setIsCancelling(false);
      setSelectedAppointment(null);
    }
  };

  const handleCancelDialogClose = () => {
    setShowCancelDialog(false);
    setSelectedAppointment(null);
  };

  const formatAppointmentDetails = () => {
    if (!selectedAppointment) return '';
    
    const date = new Date(selectedAppointment.dateTime);
    const formattedDate = date.toLocaleDateString('tr-TR', {
      day: 'numeric',
      month: 'long',
      year: 'numeric'
    });
    const formattedTime = date.toLocaleTimeString('tr-TR', {
      hour: '2-digit',
      minute: '2-digit'
    });

    return `${selectedAppointment.customerName} - ${selectedAppointment.trainerName}\n${formattedDate} ${formattedTime} (${selectedAppointment.durationMinutes} dakika)`;
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content cell-details-modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>Salon Detayları</h2>
          <button className="close-button" onClick={onClose} disabled={isCancelling}>×</button>
        </div>

        {isCancelling && (
          <div className="modal-loading-overlay">
            <LoadingSpinner />
            <p>Randevu iptal ediliyor...</p>
          </div>
        )}

        <div className="modal-body">
          <div className="cell-info">
            <div className="info-row">
              <span className="info-label">Salon:</span>
              <span className="info-value">{roomName}</span>
            </div>
            <div className="info-row">
              <span className="info-label">Tarih & Saat:</span>
              <span className="info-value">{formatDateTime(dateTime)}</span>
            </div>
            <div className="info-row">
              <span className="info-label">Doluluk:</span>
              <span className="info-value">
                {appointments.length} / {capacity}
                {appointments.length >= capacity && (
                  <span className="full-badge">DOLU</span>
                )}
              </span>
            </div>
          </div>

          <div className="appointments-section">
            <h3>Randevular ({appointments.length})</h3>
            {appointments.length === 0 ? (
              <div className="no-appointments">
                <p>Bu zaman diliminde randevu bulunmamaktadır.</p>
              </div>
            ) : (
              <div className="appointments-list">
                {appointments.map((appointment) => (
                  <div key={appointment.id} className="appointment-card">
                    <div className="appointment-header">
                      <span className="appointment-time">{formatTime(appointment.dateTime)}</span>
                      {getStatusBadge(appointment.status)}
                      {appointment.isCompensation && (
                        <span className="compensation-badge">Telafi</span>
                      )}
                    </div>
                    <div className="appointment-details">
                      <div className="detail-row">
                        <span className="detail-icon">👤</span>
                        <span className="detail-label">Müşteri:</span>
                        <span className="detail-value">{appointment.customerName}</span>
                      </div>
                      <div className="detail-row">
                        <span className="detail-icon">🏋️</span>
                        <span className="detail-label">Eğitmen:</span>
                        <span className="detail-value">{appointment.trainerName}</span>
                      </div>
                      <div className="detail-row">
                        <span className="detail-icon">⏱️</span>
                        <span className="detail-label">Süre:</span>
                        <span className="detail-value">{appointment.durationMinutes} dakika</span>
                      </div>
                    </div>
                    {canCancelAppointment(appointment.status) && (
                      <div className="appointment-actions">
                        <button 
                          className="btn-cancel-appointment"
                          onClick={() => handleCancelClick(appointment)}
                          disabled={isCancelling}
                        >
                          İptal Et
                        </button>
                      </div>
                    )}
                  </div>
                ))}
              </div>
            )}
          </div>
        </div>

        <div className="modal-footer">
          <button className="btn btn-secondary" onClick={onClose} disabled={isCancelling}>
            Kapat
          </button>
        </div>
      </div>

      <ConfirmDialog
        isOpen={showCancelDialog}
        title="Randevu İptal Et"
        message={`Bu randevuyu iptal etmek istediğinizden emin misiniz?\n\n${formatAppointmentDetails()}`}
        warning="İptal edilen randevu için otomatik olarak telafi kredisi oluşturulacaktır. Müşteri bu krediyi kullanarak haftalık ders limitine takılmadan yeni randevu alabilir."
        confirmText="Evet, İptal Et"
        cancelText="Vazgeç"
        confirmButtonClass="btn-danger"
        onConfirm={handleConfirmCancel}
        onCancel={handleCancelDialogClose}
      />
    </div>
  );
};

export default CalendarCellDetailsModal;
