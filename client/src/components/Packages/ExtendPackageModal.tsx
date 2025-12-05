import React, { useState, useEffect } from 'react';
import api from '../../config/api';
import './ExtendPackageModal.css';

interface EducationPackage {
  id: number;
  name: string;
  durationDays: number;
  weeklyLessonCount: number;
  hourlyRate: number;
}

interface Props {
  customerPackageId: number;
  customerName: string;
  currentEndDate: string;
  onClose: () => void;
  onSuccess: (newEndDate: string) => void;
}

const ExtendPackageModal: React.FC<Props> = ({ 
  customerPackageId, 
  customerName, 
  currentEndDate,
  onClose, 
  onSuccess 
}) => {
  const [packages, setPackages] = useState<EducationPackage[]>([]);
  const [selectedPackageId, setSelectedPackageId] = useState<number>(0);
  const [loading, setLoading] = useState(false);
  const [loadingPackages, setLoadingPackages] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    loadPackages();
  }, []);

  const loadPackages = async () => {
    try {
      setLoadingPackages(true);
      const response = await api.get('/educationpackage');
      setPackages(response.data);
      
      // İlk paketi varsayılan olarak seç
      if (response.data.length > 0) {
        setSelectedPackageId(response.data[0].id);
      }
    } catch (err: any) {
      setError(err.response?.data?.message || 'Paketler yüklenemedi');
    } finally {
      setLoadingPackages(false);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!selectedPackageId) {
      setError('Lütfen bir paket seçin');
      return;
    }

    setLoading(true);
    setError(null);

    try {
      const response = await api.post(`/customer/packages/${customerPackageId}/extend`, {
        educationPackageId: selectedPackageId
      });
      
      alert(response.data.message);
      onSuccess(response.data.newEndDate);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Paket uzatılamadı');
    } finally {
      setLoading(false);
    }
  };

  const getSelectedPackage = () => {
    return packages.find(p => p.id === selectedPackageId);
  };

  const calculateNewEndDate = () => {
    const selectedPackage = getSelectedPackage();
    if (!selectedPackage) return '-';
    
    const current = new Date(currentEndDate);
    const newDate = new Date(current);
    newDate.setDate(newDate.getDate() + selectedPackage.durationDays);
    return newDate.toLocaleDateString('tr-TR', {
      day: 'numeric',
      month: 'long',
      year: 'numeric'
    });
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content extend-package-modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>📦 Paketi Uzat</h2>
          <button className="close-btn" onClick={onClose}>×</button>
        </div>

        <form onSubmit={handleSubmit}>
          {error && <div className="error-message">{error}</div>}

          <div className="customer-info">
            <p><strong>Müşteri:</strong> {customerName}</p>
            <p><strong>Mevcut Bitiş Tarihi:</strong> {new Date(currentEndDate).toLocaleDateString('tr-TR', {
              day: 'numeric',
              month: 'long',
              year: 'numeric'
            })}</p>
          </div>

          {loadingPackages ? (
            <div style={{ textAlign: 'center', padding: '2rem', color: '#6c757d' }}>
              <p>Paketler yükleniyor...</p>
            </div>
          ) : packages.length === 0 ? (
            <div style={{ textAlign: 'center', padding: '2rem', color: '#dc3545' }}>
              <p>Sistemde kayıtlı paket bulunamadı</p>
            </div>
          ) : (
            <>
              <div className="form-group">
                <label>Hangi Paket ile Uzatmak İstiyorsunuz?</label>
                <div className="package-options">
                  {packages.map((pkg) => (
                    <div
                      key={pkg.id}
                      className={`package-option ${selectedPackageId === pkg.id ? 'active' : ''}`}
                      onClick={() => setSelectedPackageId(pkg.id)}
                    >
                      <div className="package-option-header">
                        <strong>{pkg.name}</strong>
                        <span className="package-duration">{pkg.durationDays} Gün</span>
                      </div>
                      <div className="package-option-details">
                        <span>📚 {pkg.weeklyLessonCount} ders/hafta</span>
                        <span>💰 {pkg.hourlyRate} ₺/saat</span>
                      </div>
                    </div>
                  ))}
                </div>
              </div>

              <div className="new-end-date">
                <p>
                  <strong>Yeni Bitiş Tarihi:</strong> 
                  <span className="highlight"> {calculateNewEndDate()}</span>
                </p>
                {getSelectedPackage() && (
                  <p style={{ fontSize: '0.875rem', marginTop: '0.5rem', color: '#047857' }}>
                    +{getSelectedPackage()!.durationDays} gün uzatılacak
                  </p>
                )}
              </div>

              <div className="modal-actions">
                <button type="button" className="btn btn-secondary" onClick={onClose}>
                  İptal
                </button>
                <button type="submit" className="btn btn-primary" disabled={loading || !selectedPackageId}>
                  {loading ? '⏳ Uzatılıyor...' : `✅ Paketi Uzat`}
                </button>
              </div>
            </>
          )}
        </form>
      </div>
    </div>
  );
};

export default ExtendPackageModal;
