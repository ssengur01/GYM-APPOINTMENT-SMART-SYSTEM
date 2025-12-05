import React, { useState, useEffect } from 'react';
import { useAuth, UserRole } from '../../contexts/AuthContext';
import api from '../../config/api';
import CompensationCreditsDisplay from '../Appointments/CompensationCreditsDisplay';
import AppointmentModal from '../Appointments/AppointmentModal';
import LoadingSpinner from '../common/LoadingSpinner';
import type { CompensationCredit } from '../../types/compensation';
import './CustomerPackagesView.css';

interface Customer {
  id: number;
  firstName: string;
  lastName: string;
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

const CustomerPackagesView: React.FC = () => {
  const { user } = useAuth();
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [packages, setPackages] = useState<CustomerPackage[]>([]);
  const [selectedCustomerId, setSelectedCustomerId] = useState<string>('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  
  // Requirements 4.1: State for compensation credits
  const [compensationCredits, setCompensationCredits] = useState<CompensationCredit[]>([]);
  const [creditsLoading, setCreditsLoading] = useState(false);
  const [creditsError, setCreditsError] = useState<string | null>(null);
  
  const isCustomer = user?.role === UserRole.Customer;

  useEffect(() => {
    if (isCustomer) {
      // Müşteri ise direkt kendi paketlerini yükle
      loadMyPackages();
    } else {
      // Admin ise müşteri listesini yükle
      loadCustomers();
    }
  }, [isCustomer]);

  const loadCustomers = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await api.get('/customer');
      setCustomers(response.data);
    } catch (err: any) {
      const errorMessage = err.message || 'Müşteriler yüklenemedi';
      setError(errorMessage);
      console.error('Error loading customers:', err);
    } finally {
      setLoading(false);
    }
  };

  const loadMyPackages = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await api.get('/educationpackage/my-packages');
      setPackages(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Paketleriniz yüklenemedi');
    } finally {
      setLoading(false);
    }
  };

  const loadCustomerPackages = async () => {
    if (!selectedCustomerId) {
      setError('Lütfen bir müşteri seçin');
      return;
    }

    try {
      setLoading(true);
      setError(null);
      const response = await api.get(`/educationpackage/customer/${selectedCustomerId}/history`);
      setPackages(response.data);
      
      // Requirements 4.1: Fetch compensation credits when customer is selected
      await loadCompensationCredits(selectedCustomerId);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Paket geçmişi yüklenemedi');
    } finally {
      setLoading(false);
    }
  };

  /**
   * Requirements 4.1: Fetch compensation credits for selected customer
   * Handles loading and error states
   */
  const loadCompensationCredits = async (customerId: string) => {
    try {
      setCreditsLoading(true);
      setCreditsError(null);
      const response = await api.get(`/appointment/customer/${customerId}/compensation-credits`);
      
      // API returns { success, data, count }
      if (response.data.success && response.data.data) {
        setCompensationCredits(response.data.data);
      } else {
        setCompensationCredits([]);
      }
    } catch (err: any) {
      setCreditsError(err.response?.data?.message || 'Telafi kredileri yüklenemedi');
      setCompensationCredits([]);
    } finally {
      setCreditsLoading(false);
    }
  };

  const handleDeactivate = async (packageId: number) => {
    if (!window.confirm('Bu paketi deaktif etmek istediğinizden emin misiniz?')) {
      return;
    }

    try {
      setLoading(true);
      await api.post(`/educationpackage/customer-package/${packageId}/deactivate`);
      alert('Paket başarıyla deaktif edildi');
      if (isCustomer) {
        await loadMyPackages();
      } else {
        await loadCustomerPackages();
      }
    } catch (err: any) {
      const errorMessage = err.message || 'Paket deaktif edilemedi';
      alert(errorMessage);
      console.error('Error deactivating package:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleActivate = async (packageId: number) => {
    if (!window.confirm('Bu paketi aktif etmek istediğinizden emin misiniz?')) {
      return;
    }

    try {
      setLoading(true);
      await api.post(`/educationpackage/customer-package/${packageId}/activate`);
      alert('Paket başarıyla aktif edildi');
      if (isCustomer) {
        await loadMyPackages();
      } else {
        await loadCustomerPackages();
      }
    } catch (err: any) {
      const errorMessage = err.message || 'Paket aktif edilemedi';
      alert(errorMessage);
      console.error('Error activating package:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (packageId: number) => {
    if (!window.confirm('Bu paketi silmek istediğinizden emin misiniz? Bu işlem geri alınamaz.')) {
      return;
    }

    try {
      setLoading(true);
      await api.delete(`/educationpackage/customer-package/${packageId}`);
      alert('Paket başarıyla silindi');
      await loadCustomerPackages();
    } catch (err: any) {
      const errorMessage = err.message || 'Paket silinemedi';
      alert(errorMessage);
      console.error('Error deleting package:', err);
    } finally {
      setLoading(false);
    }
  };

  /**
   * Requirements 5.1, 5.2, 5.3, 5.5: Handler for creating compensation appointment
   * Opens AppointmentModal with pre-filled compensation credit ID
   */
  const [showAppointmentModal, setShowAppointmentModal] = useState(false);
  const [selectedCreditId, setSelectedCreditId] = useState<number | null>(null);

  const handleCreateCompensationAppointment = (creditId: number) => {
    setSelectedCreditId(creditId);
    setShowAppointmentModal(true);
  };

  const handleAppointmentModalClose = () => {
    setShowAppointmentModal(false);
    setSelectedCreditId(null);
  };

  const handleAppointmentCreated = () => {
    setShowAppointmentModal(false);
    setSelectedCreditId(null);
    // Refresh compensation credits after successful appointment creation
    if (selectedCustomerId) {
      loadCompensationCredits(selectedCustomerId);
    }
  };

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('tr-TR', { 
      day: '2-digit', 
      month: '2-digit', 
      year: 'numeric'
    });
  };

  const isExpired = (endDate: string) => {
    return new Date(endDate) < new Date();
  };

  return (
    <div className="customer-packages-view">
      <h2>{isCustomer ? 'Paketlerim' : 'Müşteri Paket Atamaları'}</h2>

      {!isCustomer && (
        <div className="filters">
          <div className="form-group">
            <label>Müşteri</label>
            <select
              value={selectedCustomerId}
              onChange={(e) => setSelectedCustomerId(e.target.value)}
            >
              <option value="">Müşteri Seçin</option>
              {customers.map((customer) => (
                <option key={customer.id} value={customer.id}>
                  {customer.firstName} {customer.lastName}
                </option>
              ))}
            </select>
          </div>

          <button 
            className="btn btn-primary" 
            onClick={loadCustomerPackages}
            disabled={loading || !selectedCustomerId}
          >
            {loading ? 'Yükleniyor...' : 'Görüntüle'}
          </button>
        </div>
      )}

      {loading && <LoadingSpinner message="Yükleniyor..." />}
      
      {error && <div className="error-message">{error}</div>}

      {packages.length === 0 && !loading && (isCustomer || selectedCustomerId) ? (
        <div className="empty-state">
          {isCustomer ? 'Size atanmış paket bulunamadı' : 'Bu müşteriye atanmış paket bulunamadı'}
        </div>
      ) : packages.length > 0 ? (
        <div className="packages-table-wrapper">
          <table className="data-table">
            <thead>
              <tr>
                <th>Paket Adı</th>
                <th>Haftalık Ders</th>
                <th>Başlangıç</th>
                <th>Bitiş</th>
                <th>Durum</th>
                {!isCustomer && <th>İşlemler</th>}
              </tr>
            </thead>
            <tbody>
              {packages.map((pkg) => (
                <tr key={pkg.id}>
                  <td>{pkg.packageName}</td>
                  <td>{pkg.weeklyLessonCount}</td>
                  <td>{formatDate(pkg.startDate)}</td>
                  <td>{formatDate(pkg.endDate)}</td>
                  <td>
                    {pkg.isActive && !isExpired(pkg.endDate) && (
                      <span className="badge badge-success">Aktif</span>
                    )}
                    {pkg.isActive && isExpired(pkg.endDate) && (
                      <span className="badge badge-warning">Süresi Dolmuş</span>
                    )}
                    {!pkg.isActive && (
                      <span className="badge badge-inactive">Pasif</span>
                    )}
                  </td>
                  {!isCustomer && (
                    <td>
                      {pkg.isActive && (
                        <button 
                          className="btn btn-sm btn-secondary" 
                          onClick={() => handleDeactivate(pkg.id)}
                          title="Deaktif Et"
                        >
                          Deaktif Et
                        </button>
                      )}
                      {!pkg.isActive && (
                        <>
                          <button 
                            className="btn btn-sm btn-success" 
                            onClick={() => handleActivate(pkg.id)}
                            title="Aktif Et"
                          >
                            Aktif Et
                          </button>
                          <button 
                            className="btn btn-sm btn-danger" 
                            onClick={() => handleDelete(pkg.id)}
                            title="Sil"
                          >
                            Sil
                          </button>
                        </>
                      )}
                    </td>
                  )}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      ) : null}

      {/* Requirements 4.1: Display compensation credits for selected customer */}
      {!isCustomer && selectedCustomerId && (
        <div className="compensation-credits-section">
          {creditsLoading ? (
            <LoadingSpinner message="Telafi kredileri yükleniyor..." />
          ) : creditsError ? (
            <div className="error-message">
              {creditsError}
              <button 
                className="btn btn-sm btn-secondary" 
                onClick={() => loadCompensationCredits(selectedCustomerId)}
                style={{ marginLeft: '1rem' }}
              >
                Tekrar Dene
              </button>
            </div>
          ) : (
            <CompensationCreditsDisplay 
              credits={compensationCredits}
              onCreateAppointment={handleCreateCompensationAppointment}
            />
          )}
        </div>
      )}

      {/* Requirements 5.1, 5.2, 5.3, 5.5: AppointmentModal for compensation appointment creation */}
      {showAppointmentModal && selectedCustomerId && selectedCreditId && (
        <AppointmentModal
          isOpen={showAppointmentModal}
          onClose={handleAppointmentModalClose}
          onSuccess={handleAppointmentCreated}
          compensationCreditId={selectedCreditId}
          prefilledCustomerId={parseInt(selectedCustomerId)}
        />
      )}
    </div>
  );
};

export default CustomerPackagesView;
