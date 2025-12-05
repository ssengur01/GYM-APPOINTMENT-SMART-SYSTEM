import React, { useState } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../../config/api';
import './AdminAssignmentModal.css';

interface Tenant {
  id: number;
  name: string;
  contactEmail: string;
  isActive: boolean;
  createdAt: string;
  adminUserId: number;
}

interface AdminAssignmentModalProps {
  tenant: Tenant;
  onClose: () => void;
  onSuccess: () => void;
}

const AdminAssignmentModal: React.FC<AdminAssignmentModalProps> = ({
  tenant,
  onClose,
  onSuccess,
}) => {
  const { t } = useTranslation();
  const [formData, setFormData] = useState({
    email: '',
    password: '',
    firstName: '',
    lastName: '',
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);

    try {
      await api.post('/tenant/assign-admin', {
        tenantId: tenant.id,
        ...formData,
      });
      alert(t('tenants.assignAdminSuccess'));
      onSuccess();
    } catch (err: any) {
      setError(err.response?.data?.message || t('tenants.assignAdminError'));
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>{t('tenants.assignAdmin')}</h2>
          <button className="close-btn" onClick={onClose}>
            &times;
          </button>
        </div>

        <div className="tenant-info">
          <p>
            <strong>{t('tenants.tenantName')}:</strong> {tenant.name}
          </p>
        </div>

        <form onSubmit={handleSubmit}>
          {error && <div className="error-message">{error}</div>}

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="firstName">{t('common.firstName')}</label>
              <input
                type="text"
                id="firstName"
                name="firstName"
                value={formData.firstName}
                onChange={handleChange}
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="lastName">{t('common.lastName')}</label>
              <input
                type="text"
                id="lastName"
                name="lastName"
                value={formData.lastName}
                onChange={handleChange}
                required
              />
            </div>
          </div>

          <div className="form-group">
            <label htmlFor="email">{t('common.email')}</label>
            <input
              type="email"
              id="email"
              name="email"
              value={formData.email}
              onChange={handleChange}
              required
            />
          </div>

          <div className="form-group">
            <label htmlFor="password">{t('auth.password')}</label>
            <input
              type="password"
              id="password"
              name="password"
              value={formData.password}
              onChange={handleChange}
              required
              minLength={6}
            />
          </div>

          <div className="form-actions">
            <button type="button" className="btn btn-secondary" onClick={onClose} disabled={loading}>
              {t('common.cancel')}
            </button>
            <button type="submit" className="btn btn-primary" disabled={loading}>
              {loading ? t('common.loading') : t('tenants.assignAdmin')}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default AdminAssignmentModal;
