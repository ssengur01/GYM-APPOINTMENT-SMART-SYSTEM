import React, { useState, useEffect } from 'react';
import { useAuth, UserRole } from '../contexts/AuthContext';
import api from '../config/api';
import { showError, getErrorMessage } from '../utils/toast';
import './MyAppointments.css';

interface Appointment {
  id: number;
  customerName: string;
  trainerName: string;
  roomName: string;
  dateTime: string;
  durationMinutes: number;
  status: string | number;
  isCompensation: boolean;
  isHolidayWork: boolean;
}

interface CustomerPackage {
  id: number;
  packageName: string;
  weeklyLessonCount: number;
  startDate: string;
  endDate: string;
  isActive: boolean;
}

const MyAppointments: React.FC = () => {
  const { user } = useAuth();
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [packages, setPackages] = useState<CustomerPackage[]>([]);
  const [loadingAppointments, setLoadingAppointments] = useState(true);
  const [loadingPackages, setLoadingPackages] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    loadData();
  }, [user?.role]);

  const loadData = async () => {
    try {
      setError(null);

      // Get appointments for next 30 days
      const now = new Date();
      const futureDate = new Date();
      futureDate.setDate(now.getDate() + 30);

      const startDate = now.toISOString();
      const endDate = futureDate.toISOString();

      if (user?.role === UserRole.Customer) {
        // Customer: Get customer info and their appointments/packages
        const customerResponse = await api.get('/customer/me');
        const customer = customerResponse.data;

        if (!customer) {
          setError('Müşteri bilgisi bulunamadı');
          setLoadingAppointments(false);
          setLoadingPackages(false);
          return;
        }

        const customerId = customer.id;

        // Load appointments and packages independently
        api.get(`/appointment?startDate=${startDate}&endDate=${endDate}&customerId=${customerId}`)
          .then(res => {
            setAppointments(res.data);
            setLoadingAppointments(false);
          })
          .catch(err => {
            console.error('Randevular yüklenemedi:', err);
            setLoadingAppointments(false);
          });

        api.get(`/educationpackage/customer/${customerId}/history`)
          .then(res => {
            setPackages(res.data);
            setLoadingPackages(false);
          })
          .catch(err => {
            console.error('Paketler yüklenemedi:', err);
            setLoadingPackages(false);
          });

      } else if (user?.role === UserRole.Trainer) {
        // Trainer: Get trainer info and their appointments (no packages)
        setLoadingPackages(false); // Trainers don't have packages

        const trainerResponse = await api.get('/trainer/me');
        const trainer = trainerResponse.data;

        if (!trainer) {
          setError('Eğitmen bilgisi bulunamadı');
          setLoadingAppointments(false);
          return;
        }

        const trainerId = trainer.id;

        // Load trainer's appointments
        api.get(`/appointment?startDate=${startDate}&endDate=${endDate}&trainerId=${trainerId}`)
          .then(res => {
            setAppointments(res.data);
            setLoadingAppointments(false);
          })
          .catch(err => {
            console.error('Randevular yüklenemedi:', err);
            setLoadingAppointments(false);
          });
      }

    } catch (err: any) {
      const errorMsg = getErrorMessage(err, 'Veriler yüklenirken hata oluştu');
      setError(errorMsg);
      showError(errorMsg);
      setLoadingAppointments(false);
      setLoadingPackages(false);
    }
  };

  const getStatusBadge = (status: string | number) => {
    // Convert number status to string
    const statusString = typeof status === 'number' 
      ? ['Scheduled', 'Completed', 'Cancelled', 'NoShow'][status] || 'Unknown'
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

  const formatDate = (dateStr: string) => {
    const date = new Date(dateStr);
    return date.toLocaleDateString('tr-TR', {
      day: 'numeric',
      month: 'long',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  return (
    <div className="my-appointments-page">
      <div className="page-header">
        <h1>{user?.role === UserRole.Trainer ? 'Randevularım' : 'Randevularım ve Paketlerim'}</h1>
      </div>

      {error && <div className="error-message">{error}</div>}

      {/* Packages Section - Only for Customers */}
      {user?.role === UserRole.Customer && (
      <div className="section">
        <h2>Eğitim Paketlerim</h2>
        {loadingPackages ? (
          <div className="packages-grid">
            {[1, 2].map((i) => (
              <div key={i} className="package-card skeleton">
                <div className="package-header">
                  <div className="skeleton-text" style={{ width: '60%', height: '24px' }}></div>
                </div>
                <div className="package-details">
                  <div className="skeleton-text" style={{ width: '80%', height: '16px', marginBottom: '8px' }}></div>
                  <div className="skeleton-text" style={{ width: '70%', height: '16px', marginBottom: '8px' }}></div>
                  <div className="skeleton-text" style={{ width: '75%', height: '16px' }}></div>
                </div>
              </div>
            ))}
          </div>
        ) : packages.length === 0 ? (
          <div className="empty-state">Henüz paket ataması yapılmamış</div>
        ) : (
          <div className="packages-grid">
            {packages.map((pkg) => (
              <div key={pkg.id} className={`package-card ${pkg.isActive ? 'active' : 'inactive'}`}>
                <div className="package-header">
                  <h3>{pkg.packageName}</h3>
                  {pkg.isActive && <span className="active-badge">Aktif</span>}
                </div>
                <div className="package-details">
                  <div className="detail-row">
                    <span className="label">Haftalık Ders:</span>
                    <span className="value">{pkg.weeklyLessonCount} ders</span>
                  </div>
                  <div className="detail-row">
                    <span className="label">Başlangıç:</span>
                    <span className="value">{new Date(pkg.startDate).toLocaleDateString('tr-TR')}</span>
                  </div>
                  <div className="detail-row">
                    <span className="label">Bitiş:</span>
                    <span className="value">{new Date(pkg.endDate).toLocaleDateString('tr-TR')}</span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
      )}

      {/* Appointments Section */}
      <div className="section">
        <h2>Yaklaşan Randevularım</h2>
        {loadingAppointments ? (
          <div className="appointments-list">
            {[1, 2, 3].map((i) => (
              <div key={i} className="appointment-card skeleton">
                <div className="appointment-header">
                  <div className="skeleton-text" style={{ width: '50%', height: '20px' }}></div>
                  <div className="skeleton-text" style={{ width: '30%', height: '20px' }}></div>
                </div>
                <div className="appointment-details">
                  <div className="skeleton-text" style={{ width: '70%', height: '16px', marginBottom: '8px' }}></div>
                  <div className="skeleton-text" style={{ width: '60%', height: '16px', marginBottom: '8px' }}></div>
                  <div className="skeleton-text" style={{ width: '50%', height: '16px' }}></div>
                </div>
              </div>
            ))}
          </div>
        ) : appointments.length === 0 ? (
          <div className="empty-state">Yaklaşan randevu bulunmuyor</div>
        ) : (
          <div className="appointments-list">
            {appointments.map((appointment) => (
              <div key={appointment.id} className="appointment-card">
                <div className="appointment-header">
                  <div className="appointment-date">
                    <span className="icon">📅</span>
                    <span className="date-text">{formatDate(appointment.dateTime)}</span>
                  </div>
                  <div className="appointment-badges">
                    {getStatusBadge(appointment.status)}
                    {appointment.isCompensation && (
                      <span className="compensation-badge">Telafi</span>
                    )}
                  </div>
                </div>
                <div className="appointment-details">
                  {user?.role === UserRole.Trainer ? (
                    <>
                      <div className="detail-item">
                        <span className="icon">👤</span>
                        <span className="label">Müşteri:</span>
                        <span className="value">{appointment.customerName}</span>
                      </div>
                      <div className="detail-item">
                        <span className="icon">🏠</span>
                        <span className="label">Salon:</span>
                        <span className="value">{appointment.roomName}</span>
                      </div>
                      <div className="detail-item">
                        <span className="icon">⏱️</span>
                        <span className="label">Süre:</span>
                        <span className="value">{appointment.durationMinutes} dakika</span>
                      </div>
                    </>
                  ) : (
                    <>
                      <div className="detail-item">
                        <span className="icon">🏋️</span>
                        <span className="label">Eğitmen:</span>
                        <span className="value">{appointment.trainerName}</span>
                      </div>
                      <div className="detail-item">
                        <span className="icon">🏠</span>
                        <span className="label">Salon:</span>
                        <span className="value">{appointment.roomName}</span>
                      </div>
                      <div className="detail-item">
                        <span className="icon">⏱️</span>
                        <span className="label">Süre:</span>
                        <span className="value">{appointment.durationMinutes} dakika</span>
                      </div>
                    </>
                  )}
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
};

export default MyAppointments;
