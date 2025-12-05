import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../../config/api';
import '../Trainers/TrainerForm.css';

interface Package {
  id: number;
  name: string;
  weeklyLessonCount: number;
  hourlyRate: number;
  durationDays: number;
}

interface Customer {
  id: number;
  firstName: string;
  lastName: string;
}

interface PackageAssignmentModalProps {
  package: Package;
  onClose: () => void;
  onSuccess: () => void;
}

const PackageAssignmentModal: React.FC<PackageAssignmentModalProps> = ({ package: pkg, onClose, onSuccess }) => {
  const { t } = useTranslation();
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [formData, setFormData] = useState({
    customerId: '',
    educationPackageId: pkg.id,
    startDate: new Date().toISOString().split('T')[0],
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    loadCustomers();
  }, []);

  const loadCustomers = async () => {
    try {
      const response = await api.get('/customer');
      setCustomers(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || t('customers.loadError'));
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: name === 'customerId' ? value : name === 'educationPackageId' ? Number(value) : value,
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);

    try {
      await api.post('/educationpackage/assign', formData);
      alert(t('packages.assignSuccess'));
      onSuccess();
    } catch (err: any) {
      setError(err.response?.data?.message || t('packages.assignError'));
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>{t('packages.assignToCustomer')}</h2>
          <button className="close-btn" onClick={onClose}>
            &times;
          </button>
        </div>

        <form onSubmit={handleSubmit}>
          {error && <div className="error-message">{error}</div>}

          <div className="package-info">
            <h3>{pkg.name}</h3>
            <p>{t('packages.weeklyLessonCount')}: {pkg.weeklyLessonCount}</p>
            <p>{t('packages.hourlyRate')}: {pkg.hourlyRate} ₺</p>
            <p>{t('packages.durationDays')}: {pkg.durationDays}</p>
          </div>

          <div className="form-group">
            <label htmlFor="customerId">{t('packages.selectCustomer')}</label>
            <select
              id="customerId"
              name="customerId"
              value={formData.customerId}
              onChange={handleChange}
              required
            >
              <option value="">{t('packages.selectCustomer')}</option>
              {customers.map((customer) => (
                <option key={customer.id} value={customer.id}>
                  {customer.firstName} {customer.lastName}
                </option>
              ))}
            </select>
          </div>

          <div className="form-group">
            <label htmlFor="startDate">{t('packages.startDate')}</label>
            <input
              type="date"
              id="startDate"
              name="startDate"
              value={formData.startDate}
              onChange={handleChange}
              required
            />
          </div>

          <div className="form-actions">
            <button type="button" className="btn btn-secondary" onClick={onClose} disabled={loading}>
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

export default PackageAssignmentModal;
