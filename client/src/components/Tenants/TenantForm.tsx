import React, { useState } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../../config/api';
import './TenantForm.css';

interface Tenant {
  id: number;
  name: string;
  contactEmail: string;
  taxNumber?: string;
  taxAddress?: string;
  phoneNumber?: string;
}

interface TenantFormProps {
  tenant?: Tenant;
  onClose: () => void;
  onSuccess: () => void;
}

const TenantForm: React.FC<TenantFormProps> = ({ tenant, onClose, onSuccess }) => {
  const { t } = useTranslation();
  const isEditMode = !!tenant;
  
  const [formData, setFormData] = useState({
    name: tenant?.name || '',
    contactEmail: tenant?.contactEmail || '',
    taxNumber: tenant?.taxNumber || '',
    taxAddress: tenant?.taxAddress || '',
    phoneNumber: tenant?.phoneNumber || '',
    adminEmail: '',
    adminPassword: '',
    adminFirstName: '',
    adminLastName: '',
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
      if (isEditMode && tenant) {
        // Update existing tenant
        await api.put(`/tenant/${tenant.id}`, {
          id: tenant.id,
          name: formData.name,
          contactEmail: formData.contactEmail,
          taxNumber: formData.taxNumber,
          taxAddress: formData.taxAddress,
          phoneNumber: formData.phoneNumber,
        });
        alert('Stüdyo başarıyla güncellendi');
      } else {
        // Create new tenant
        await api.post('/tenant', formData);
        alert(t('tenants.createSuccess'));
      }
      onSuccess();
    } catch (err: any) {
      setError(err.response?.data?.message || (isEditMode ? 'Stüdyo güncellenemedi' : t('tenants.createError')));
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content tenant-form-modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>{isEditMode ? 'Stüdyo Düzenle' : t('tenants.addTenant')}</h2>
          <button className="close-btn" onClick={onClose}>
            &times;
          </button>
        </div>

        <form onSubmit={handleSubmit}>
          {error && <div className="error-message">{error}</div>}

          <div className="form-section">
            <h3>{t('tenants.title')}</h3>
            <div className="form-group">
              <label htmlFor="name">{t('tenants.tenantName')}</label>
              <input
                type="text"
                id="name"
                name="name"
                value={formData.name}
                onChange={handleChange}
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="contactEmail">{t('tenants.contactEmail')}</label>
              <input
                type="email"
                id="contactEmail"
                name="contactEmail"
                value={formData.contactEmail}
                onChange={handleChange}
                required
              />
            </div>

            <div className="form-row">
              <div className="form-group">
                <label htmlFor="taxNumber">Vergi No</label>
                <input
                  type="text"
                  id="taxNumber"
                  name="taxNumber"
                  value={formData.taxNumber}
                  onChange={handleChange}
                  placeholder="1234567890"
                />
              </div>

              <div className="form-group">
                <label htmlFor="phoneNumber">Telefon Numarası</label>
                <input
                  type="tel"
                  id="phoneNumber"
                  name="phoneNumber"
                  value={formData.phoneNumber}
                  onChange={handleChange}
                  placeholder="0555 123 45 67"
                />
              </div>
            </div>

            <div className="form-group">
              <label htmlFor="taxAddress">Vergi Adresi</label>
              <input
                type="text"
                id="taxAddress"
                name="taxAddress"
                value={formData.taxAddress}
                onChange={handleChange}
                placeholder="Vergi dairesi adresi"
              />
            </div>
          </div>

          {!isEditMode && (
          <div className="form-section">
            <h3>{t('tenants.adminInfo')}</h3>
            <div className="form-row">
              <div className="form-group">
                <label htmlFor="adminFirstName">{t('tenants.adminFirstName')}</label>
                <input
                  type="text"
                  id="adminFirstName"
                  name="adminFirstName"
                  value={formData.adminFirstName}
                  onChange={handleChange}
                  required
                />
              </div>

              <div className="form-group">
                <label htmlFor="adminLastName">{t('tenants.adminLastName')}</label>
                <input
                  type="text"
                  id="adminLastName"
                  name="adminLastName"
                  value={formData.adminLastName}
                  onChange={handleChange}
                  required
                />
              </div>
            </div>

            <div className="form-group">
              <label htmlFor="adminEmail">{t('tenants.adminEmail')}</label>
              <input
                type="email"
                id="adminEmail"
                name="adminEmail"
                value={formData.adminEmail}
                onChange={handleChange}
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="adminPassword">{t('tenants.adminPassword')}</label>
              <input
                type="password"
                id="adminPassword"
                name="adminPassword"
                value={formData.adminPassword}
                onChange={handleChange}
                required
                minLength={6}
              />
            </div>
          </div>
          )}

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

export default TenantForm;
