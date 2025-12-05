import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../../config/api';
import { showSuccess, showError, getErrorMessage } from '../../utils/toast';
import LoadingSpinner from '../common/LoadingSpinner';
import type { CompensationCredit } from '../../types/compensation';
import CompensationCreditsDisplay from './CompensationCreditsDisplay';
import './AppointmentModal.css';

interface Customer {
  id: number;
  firstName: string;
  lastName: string;
  level: string;
}

interface Trainer {
  id: number;
  firstName: string;
  lastName: string;
}

interface TrainerAvailability {
  trainerId: number;
  trainerName: string;
  isAvailable: boolean;
  hasShiftAssignment: boolean;
  currentOccupancyCount: number;
  shiftName?: string;
}

interface CustomerPackage {
  id: number;
  customerId: number;
  educationPackageId: number;
  packageName: string;
  weeklyLessonCount: number;
  startDate: string;
  endDate: string;
  isActive: boolean;
}

interface AppointmentModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSuccess: () => void;
  prefilledData?: {
    roomId?: number;
    roomName?: string;
    dateTime: string;
  };
  compensationCreditId?: number;
  prefilledCustomerId?: number;
}

const AppointmentModal: React.FC<AppointmentModalProps> = ({
  isOpen,
  onClose,
  onSuccess,
  prefilledData,
  compensationCreditId,
  prefilledCustomerId
}) => {
  const { t } = useTranslation();
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [trainers, setTrainers] = useState<Trainer[]>([]);
  const [trainerAvailability, setTrainerAvailability] = useState<TrainerAvailability[]>([]);
  const [rooms, setRooms] = useState<any[]>([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [showDropdown, setShowDropdown] = useState(false);
  const [selectedCustomerId, setSelectedCustomerId] = useState<number | null>(null);
  const [selectedTrainerId, setSelectedTrainerId] = useState<number | null>(null);
  const [selectedRoomId, setSelectedRoomId] = useState<number | null>(prefilledData?.roomId && prefilledData.roomId > 0 ? prefilledData.roomId : null);
  const [dateTime, setDateTime] = useState(prefilledData?.dateTime || '');
  const [duration, setDuration] = useState(60);
  const [isCompensation, setIsCompensation] = useState(false);
  const [customerPackage, setCustomerPackage] = useState<CustomerPackage | null>(null);
  const [compensationCredits, setCompensationCredits] = useState<CompensationCredit[]>([]);
  const [remainingLessons, setRemainingLessons] = useState<number | null>(null);
  const [suggestedLessonDays, setSuggestedLessonDays] = useState<number[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (isOpen) {
      loadInitialData();
      
      // Requirements 5.1, 5.2: Pre-fill customer if provided (for compensation appointments)
      if (prefilledCustomerId) {
        setSelectedCustomerId(prefilledCustomerId);
        const customer = customers.find(c => c.id === prefilledCustomerId);
        if (customer) {
          setSearchTerm(`${customer.firstName} ${customer.lastName}`);
        }
      }
      
      // Requirements 5.1, 5.2: Set compensation flag if credit ID is provided
      if (compensationCreditId) {
        setIsCompensation(true);
      }
    }
  }, [isOpen, prefilledCustomerId, compensationCreditId]);

  useEffect(() => {
    if (selectedCustomerId) {
      loadCustomerData(selectedCustomerId);
    }
  }, [selectedCustomerId]);

  useEffect(() => {
    if (dateTime) {
      loadTrainerAvailability();
    }
  }, [dateTime]);

  const loadInitialData = async () => {
    setLoading(true);
    setError(null);
    try {
      const [customersRes, trainersRes, roomsRes] = await Promise.all([
        api.get('/customer'),
        api.get('/trainer'),
        api.get('/room')
      ]);
      setCustomers(customersRes.data);
      setTrainers(trainersRes.data);
      setRooms(roomsRes.data);
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, 'Veriler yüklenirken bir hata oluştu');
      setError(errorMsg);
      showError(errorMsg);
      console.error('Error loading initial data:', err);
    } finally {
      setLoading(false);
    }
  };

  const loadCustomerData = async (customerId: number) => {
    try {
      // Load active package
      const packageRes = await api.get(`/educationpackage/customer/${customerId}/active`);
      if (packageRes.data) {
        setCustomerPackage(packageRes.data);
        
        // Load remaining lessons for the week
        const remainingRes = await api.get(`/appointment/customer/${customerId}/remaining-lessons`);
        setRemainingLessons(remainingRes.data.remainingLessons);

        // Load suggested lesson days for weekly rotation
        try {
          const suggestedDaysRes = await api.get(`/appointment/customer/${customerId}/suggested-lesson-days`);
          if (suggestedDaysRes.data && suggestedDaysRes.data.suggestedDays) {
            setSuggestedLessonDays(suggestedDaysRes.data.suggestedDays.map((d: any) => d.dayOfWeek));
          }
        } catch (suggestedDaysErr) {
          // If endpoint not found or error, just continue without suggested days
          console.warn('Suggested lesson days endpoint not available:', suggestedDaysErr);
          setSuggestedLessonDays([]);
        }
      }

      // Load compensation credits
      const creditsRes = await api.get(`/appointment/customer/${customerId}/compensation-credits`);
      const creditsData = creditsRes.data.data || creditsRes.data;
      setCompensationCredits(Array.isArray(creditsData) ? creditsData.filter((c: CompensationCredit) => !c.isUsed) : []);
    } catch (err: any) {
      console.error('Error loading customer data:', err);
      // Don't show error toast here as it's not critical for the modal to function
    }
  };

  const loadTrainerAvailability = async () => {
    if (!dateTime) return;
    
    try {
      const response = await api.get(`/appointment/trainer-availability?dateTime=${dateTime}`);
      setTrainerAvailability(response.data);
    } catch (err: any) {
      console.error('Error loading trainer availability:', err);
    }
  };

  const filteredCustomers = customers.filter(customer =>
    `${customer.firstName} ${customer.lastName}`.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!selectedCustomerId || !selectedTrainerId || !selectedRoomId || !dateTime) {
      setError(t('appointments.validationError'));
      return;
    }

    setLoading(true);
    setError(null);

    try {
      const appointmentData = {
        customerId: selectedCustomerId,
        trainerId: selectedTrainerId,
        roomId: selectedRoomId,
        dateTime: dateTime,
        durationMinutes: duration,
        isCompensation: isCompensation,
        compensationCreditId: compensationCreditId
      };

      // Requirements 5.1, 5.2, 5.3, 5.5: Call compensation endpoint if credit ID is provided
      if (compensationCreditId) {
        const response = await api.post('/appointment/compensation', appointmentData);
        
        // Handle success response
        if (response.data.success) {
          showSuccess(response.data.message || 'Telafi randevusu başarıyla oluşturuldu');
        } else {
          showSuccess(t('appointments.createSuccess'));
        }
      } else if (isCompensation) {
        await api.post('/appointment/compensation', appointmentData);
        showSuccess('Telafi randevusu başarıyla oluşturuldu');
      } else {
        await api.post('/appointment', appointmentData);
        showSuccess(t('appointments.createSuccess'));
      }

      onSuccess();
    } catch (err: any) {
      // Requirements 5.1, 5.2, 5.3, 5.5: Handle specific compensation errors
      let errorMsg = getErrorMessage(err, t('appointments.createError'));
      
      // Handle specific error messages from backend
      if (err.response?.data?.message) {
        errorMsg = err.response.data.message;
      }
      
      // Provide user-friendly error messages
      if (errorMsg.includes('kullanılabilir telafi kredisi')) {
        errorMsg = 'Kullanılabilir telafi krediniz bulunmamaktadır.';
      } else if (errorMsg.includes('süresi dolmuş')) {
        errorMsg = 'Seçilen telafi kredisinin süresi dolmuş.';
      } else if (errorMsg.includes('zaten kullanılmış')) {
        errorMsg = 'Bu telafi kredisi daha önce kullanılmış.';
      } else if (errorMsg.includes('müsait değil')) {
        errorMsg = 'Seçilen eğitmen bu saatte müsait değil.';
      } else if (errorMsg.includes('kapasite')) {
        errorMsg = 'Salon kapasitesi dolu.';
      } else if (errorMsg.includes('paket bitiş')) {
        errorMsg = 'Randevu tarihi paket bitiş tarihini aşıyor.';
      }
      
      setError(errorMsg);
      showError(errorMsg);
    } finally {
      setLoading(false);
    }
  };

  const getTrainerAvailabilityInfo = (trainerId: number) => {
    return trainerAvailability.find(ta => ta.trainerId === trainerId);
  };

  if (!isOpen) return null;

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>
            {compensationCreditId ? 'Telafi Randevusu Oluştur' : t('appointments.createAppointment')}
          </h2>
          <button className="close-button" onClick={onClose}>&times;</button>
        </div>

        <form onSubmit={handleSubmit}>
          <div className="modal-body">
            {loading && <LoadingSpinner message="Yükleniyor..." />}
            
            {error && (
              <div className="error-message">
                {error}
                <button 
                  type="button"
                  className="btn btn-sm btn-secondary" 
                  onClick={loadInitialData}
                  style={{ marginLeft: '1rem' }}
                >
                  Tekrar Dene
                </button>
              </div>
            )}
            
            {/* Requirements 5.1, 5.3: Show info banner for compensation appointments */}
            {compensationCreditId && (
              <div className="info-banner" style={{
                backgroundColor: '#e3f2fd',
                border: '1px solid #2196f3',
                borderRadius: '4px',
                padding: '12px',
                marginBottom: '16px',
                color: '#1565c0'
              }}>
                <strong>ℹ️ Telafi Randevusu:</strong> Bu randevu telafi krediniz kullanılarak oluşturulacaktır. 
                Haftalık ders limitiniz bu randevudan etkilenmeyecektir.
              </div>
            )}

            {/* Prefilled Room */}
            {prefilledData?.roomId && prefilledData.roomId > 0 && prefilledData.roomName && (
              <div className="form-group">
                <label>{t('appointments.room')}</label>
                <input
                  type="text"
                  value={prefilledData.roomName}
                  disabled
                  className="form-control"
                />
              </div>
            )}

            {/* Room Selection (if not prefilled) */}
            {(!prefilledData?.roomId || prefilledData.roomId === 0) && (
              <div className="form-group">
                <label>{t('appointments.selectRoom')}</label>
                <select
                  value={selectedRoomId || ''}
                  onChange={(e) => setSelectedRoomId(Number(e.target.value))}
                  className="form-control"
                  required
                >
                  <option value="">{t('appointments.selectRoom')}</option>
                  {rooms.map(room => (
                    <option key={room.id} value={room.id}>
                      {room.name} ({t('common.capacity')}: {room.capacity})
                    </option>
                  ))}
                </select>
              </div>
            )}

            {/* Date and Time */}
            <div className="form-group">
              <label>{t('appointments.dateTime')}</label>
              <input
                type="datetime-local"
                value={dateTime}
                onChange={(e) => setDateTime(e.target.value)}
                className="form-control"
                required
              />
              {selectedCustomerId && customerPackage && (customerPackage.weeklyLessonCount === 2 || customerPackage.weeklyLessonCount === 3) && dateTime && !isCompensation && (
                <div className="lesson-day-info">
                  {(() => {
                    const selectedDate = new Date(dateTime);
                    const selectedDayOfWeek = selectedDate.getDay();
                    const dayNames = ['Pazar', 'Pazartesi', 'Salı', 'Çarşamba', 'Perşembe', 'Cuma', 'Cumartesi'];
                    
                    // If we have suggested days from API, use them
                    if (suggestedLessonDays.length > 0 && suggestedLessonDays.length < 7) {
                      const isValidDay = suggestedLessonDays.includes(selectedDayOfWeek);
                      const suggestedDayNames = suggestedLessonDays.map(d => dayNames[d]).join(', ');
                      
                      return (
                        <small className={isValidDay ? 'text-success' : 'text-danger'}>
                          {isValidDay ? (
                            <>✓ Bu gün ders günlerinizden biri</>
                          ) : (
                            <>⚠ Uyarı: Ders günleriniz: {suggestedDayNames}</>
                          )}
                        </small>
                      );
                    }
                    
                    // Fallback: Show info message
                    return (
                      <small className="text-info">
                        ℹ️ Haftalık {customerPackage.weeklyLessonCount} gün ders paketiniz var. İlk randevunuz rotasyonu belirleyecek.
                      </small>
                    );
                  })()}
                </div>
              )}
            </div>

            {/* Duration */}
            <div className="form-group">
              <label>{t('appointments.duration')}</label>
              <input
                type="number"
                value={duration}
                onChange={(e) => setDuration(Number(e.target.value))}
                className="form-control"
                min="15"
                step="15"
                required
              />
            </div>

            {/* Customer Search */}
            <div className="form-group">
              <label>{t('appointments.customer')}</label>
              <input
                type="text"
                placeholder={t('appointments.searchCustomer')}
                value={searchTerm}
                onChange={(e) => {
                  setSearchTerm(e.target.value);
                  setShowDropdown(true);
                }}
                onFocus={() => setShowDropdown(true)}
                className="form-control"
                disabled={!!prefilledCustomerId}
              />
              {searchTerm && showDropdown && (
                <div className="customer-dropdown">
                  {filteredCustomers.map(customer => (
                    <div
                      key={customer.id}
                      className={`customer-item ${selectedCustomerId === customer.id ? 'selected' : ''}`}
                      onClick={() => {
                        setSelectedCustomerId(customer.id);
                        setSearchTerm(`${customer.firstName} ${customer.lastName}`);
                        setShowDropdown(false);
                      }}
                    >
                      {customer.firstName} {customer.lastName}
                    </div>
                  ))}
                  {filteredCustomers.length === 0 && (
                    <div className="no-results">{t('common.search')}</div>
                  )}
                </div>
              )}
            </div>

            {/* Customer Package Info */}
            {selectedCustomerId && customerPackage && (
              <div className="package-info">
                <h4>{customerPackage.packageName}</h4>
                <p>{t('appointments.remainingLessons')}: {remainingLessons !== null ? remainingLessons : '-'}</p>
              </div>
            )}

            {/* Compensation Credits */}
            {selectedCustomerId && compensationCredits.length > 0 && (
              <>
                <CompensationCreditsDisplay credits={compensationCredits} />
                <div className="form-group">
                  <label>
                    <input
                      type="checkbox"
                      checked={isCompensation}
                      onChange={(e) => setIsCompensation(e.target.checked)}
                    />
                    {' '}{t('appointments.useCompensationCredit')}
                  </label>
                  {isCompensation && (
                    <div className="compensation-info">
                      <small className="compensation-note">{t('appointments.compensationNote')}</small>
                    </div>
                  )}
                </div>
              </>
            )}

            {/* Trainer Selection */}
            <div className="form-group">
              <label>{t('appointments.trainer')}</label>
              <select
                value={selectedTrainerId || ''}
                onChange={(e) => setSelectedTrainerId(Number(e.target.value))}
                className="form-control"
                required
              >
                <option value="">{t('appointments.selectTrainer')}</option>
                {trainers.map(trainer => {
                  const availability = getTrainerAvailabilityInfo(trainer.id);
                  return (
                    <option key={trainer.id} value={trainer.id}>
                      {trainer.firstName} {trainer.lastName}
                      {availability && ` - ${availability.isAvailable ? t('appointments.available') : t('appointments.notAvailable')}`}
                      {availability && ` (${t('appointments.currentOccupancy')}: ${availability.currentOccupancyCount})`}
                    </option>
                  );
                })}
              </select>
            </div>

            {/* Trainer Availability Display */}
            {selectedTrainerId && trainerAvailability.length > 0 && (
              <div className="trainer-availability-info">
                {(() => {
                  const availability = getTrainerAvailabilityInfo(selectedTrainerId);
                  if (availability) {
                    return (
                      <div className={`availability-badge ${availability.isAvailable ? 'available' : 'not-available'}`}>
                        {availability.isAvailable ? (
                          <>
                            <span className="status-icon">✓</span>
                            {t('appointments.available')}
                            {availability.shiftName && ` - ${availability.shiftName}`}
                          </>
                        ) : (
                          <>
                            <span className="status-icon">✗</span>
                            {t('appointments.notAvailable')}
                          </>
                        )}
                      </div>
                    );
                  }
                  return null;
                })()}
              </div>
            )}
          </div>

          <div className="modal-footer">
            <button type="button" onClick={onClose} className="btn btn-secondary">
              {t('common.cancel')}
            </button>
            <button type="submit" className="btn btn-primary" disabled={loading}>
              {loading ? t('common.loading') : t('common.save')}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default AppointmentModal;
