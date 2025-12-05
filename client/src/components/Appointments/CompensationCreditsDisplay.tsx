import React from 'react';
import type { CompensationCredit } from '../../types/compensation';
import './CompensationCreditsDisplay.css';

interface CompensationCreditsDisplayProps {
  credits: CompensationCredit[];
  onCreateAppointment?: (creditId: number) => void;
}

/**
 * CompensationCreditsDisplay Component
 * Requirements 4.1: Display customer's compensation credits
 * Requirements 4.2: Show credit details (created date, expiration date, source appointment, status)
 * Requirements 4.3: Visual indicators for credit status (active: green, used: blue, expired: gray)
 */
const CompensationCreditsDisplay: React.FC<CompensationCreditsDisplayProps> = ({
  credits,
  onCreateAppointment
}) => {
  const formatDate = (dateStr: string) => {
    const date = new Date(dateStr);
    return date.toLocaleDateString('tr-TR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    });
  };

  const formatDateTime = (dateStr: string) => {
    const date = new Date(dateStr);
    return date.toLocaleString('tr-TR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  const formatDuration = (minutes: number) => {
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;
    if (hours > 0 && mins > 0) {
      return `${hours} saat ${mins} dakika`;
    } else if (hours > 0) {
      return `${hours} saat`;
    } else {
      return `${mins} dakika`;
    }
  };

  // Requirements 4.1, 4.3: Filter credits by status
  const activeCredits = credits.filter(c => c.isActive);
  const usedCredits = credits.filter(c => c.isUsed);
  const expiredCredits = credits.filter(c => c.isExpired);

  return (
    <div className="compensation-credits-display">
      <h3>Telafi Kredileri</h3>
      
      {credits.length === 0 && (
        <div className="no-credits">
          Telafi krediniz bulunmamaktadır.
        </div>
      )}

      {/* Requirements 4.1, 4.3: Active credits section with green indicator */}
      {activeCredits.length > 0 && (
        <div className="credits-section">
          <h4 className="section-title active-title">
            <span className="status-indicator active"></span>
            Aktif Telafi Kredileri ({activeCredits.length})
          </h4>
          <div className="credits-list">
            {activeCredits.map(credit => (
              <div key={credit.id} className="credit-card active">
                <div className="credit-header">
                  <span className="credit-status-badge active">Aktif</span>
                  <span className="credit-duration">{formatDuration(credit.durationMinutes)}</span>
                </div>
                
                {/* Requirements 4.2: Display source appointment details */}
                <div className="credit-info">
                  <div className="info-row">
                    <span className="info-label">Kaynak Randevu:</span>
                    <span className="info-value">{formatDateTime(credit.missedAppointmentDate)}</span>
                  </div>
                  <div className="info-row">
                    <span className="info-label">Eğitmen:</span>
                    <span className="info-value">{credit.missedAppointmentTrainer}</span>
                  </div>
                  <div className="info-row">
                    <span className="info-label">Salon:</span>
                    <span className="info-value">{credit.missedAppointmentRoom}</span>
                  </div>
                  <div className="info-row">
                    <span className="info-label">Oluşturulma:</span>
                    <span className="info-value">{formatDate(credit.createdAt)}</span>
                  </div>
                  <div className="info-row">
                    <span className="info-label">Son Kullanma:</span>
                    <span className="info-value">{formatDate(credit.expiresAt)}</span>
                  </div>
                </div>
                
                {/* Requirements 4.3: Add "Randevu Oluştur" button for active credits */}
                {onCreateAppointment && (
                  <button
                    className="create-appointment-btn"
                    onClick={() => onCreateAppointment(credit.id)}
                  >
                    Randevu Oluştur
                  </button>
                )}
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Requirements 4.1, 4.3: Used credits section with blue indicator */}
      {usedCredits.length > 0 && (
        <div className="credits-section">
          <h4 className="section-title used-title">
            <span className="status-indicator used"></span>
            Kullanılmış Krediler ({usedCredits.length})
          </h4>
          <div className="credits-list">
            {usedCredits.map(credit => (
              <div key={credit.id} className="credit-card used">
                <div className="credit-header">
                  <span className="credit-status-badge used">Kullanıldı</span>
                  <span className="credit-duration">{formatDuration(credit.durationMinutes)}</span>
                </div>
                
                {/* Requirements 4.2: Display source appointment details */}
                <div className="credit-info">
                  <div className="info-row">
                    <span className="info-label">Kaynak Randevu:</span>
                    <span className="info-value">{formatDateTime(credit.missedAppointmentDate)}</span>
                  </div>
                  <div className="info-row">
                    <span className="info-label">Eğitmen:</span>
                    <span className="info-value">{credit.missedAppointmentTrainer}</span>
                  </div>
                  <div className="info-row">
                    <span className="info-label">Salon:</span>
                    <span className="info-value">{credit.missedAppointmentRoom}</span>
                  </div>
                  <div className="info-row">
                    <span className="info-label">Oluşturulma:</span>
                    <span className="info-value">{formatDate(credit.createdAt)}</span>
                  </div>
                  {credit.usedAt && (
                    <div className="info-row">
                      <span className="info-label">Kullanım Tarihi:</span>
                      <span className="info-value">{formatDate(credit.usedAt)}</span>
                    </div>
                  )}
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Requirements 4.1, 4.3: Expired credits section with gray indicator */}
      {expiredCredits.length > 0 && (
        <div className="credits-section">
          <h4 className="section-title expired-title">
            <span className="status-indicator expired"></span>
            Süresi Dolmuş Krediler ({expiredCredits.length})
          </h4>
          <div className="credits-list">
            {expiredCredits.map(credit => (
              <div key={credit.id} className="credit-card expired">
                <div className="credit-header">
                  <span className="credit-status-badge expired">Süresi Doldu</span>
                  <span className="credit-duration">{formatDuration(credit.durationMinutes)}</span>
                </div>
                
                {/* Requirements 4.2: Display source appointment details */}
                <div className="credit-info">
                  <div className="info-row">
                    <span className="info-label">Kaynak Randevu:</span>
                    <span className="info-value">{formatDateTime(credit.missedAppointmentDate)}</span>
                  </div>
                  <div className="info-row">
                    <span className="info-label">Eğitmen:</span>
                    <span className="info-value">{credit.missedAppointmentTrainer}</span>
                  </div>
                  <div className="info-row">
                    <span className="info-label">Salon:</span>
                    <span className="info-value">{credit.missedAppointmentRoom}</span>
                  </div>
                  <div className="info-row">
                    <span className="info-label">Oluşturulma:</span>
                    <span className="info-value">{formatDate(credit.createdAt)}</span>
                  </div>
                  <div className="info-row">
                    <span className="info-label">Son Kullanma:</span>
                    <span className="info-value">{formatDate(credit.expiresAt)}</span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      <div className="compensation-note">
        <p>
          <strong>Not:</strong> Telafi kredileri, iptal edilen randevularınız için oluşturulur. 
          Aktif kredilerinizi kullanarak haftalık ders limitinizi aşmadan yeni randevu oluşturabilirsiniz.
        </p>
      </div>
    </div>
  );
};

export default CompensationCreditsDisplay;
