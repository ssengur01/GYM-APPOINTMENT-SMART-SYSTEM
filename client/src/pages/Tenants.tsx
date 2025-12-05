import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../config/api';
import TenantForm from '../components/Tenants/TenantForm';
import AdminAssignmentModal from '../components/Tenants/AdminAssignmentModal';
import ViewCredentialsModal from '../components/Tenants/ViewCredentialsModal';
import './Tenants.css';

interface Tenant {
  id: number;
  name: string;
  contactEmail: string;
  taxNumber?: string;
  taxAddress?: string;
  phoneNumber?: string;
  isActive: boolean;
  createdAt: string;
  adminUserId: number;
}

const Tenants: React.FC = () => {
  const { t } = useTranslation();
  const [tenants, setTenants] = useState<Tenant[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [showAdminModal, setShowAdminModal] = useState(false);
  const [showCredentialsModal, setShowCredentialsModal] = useState(false);
  const [selectedTenant, setSelectedTenant] = useState<Tenant | null>(null);
  const [editingTenant, setEditingTenant] = useState<Tenant | null>(null);

  useEffect(() => {
    loadTenants();
  }, []);

  const loadTenants = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await api.get('/tenant');
      setTenants(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || t('tenants.loadError'));
    } finally {
      setLoading(false);
    }
  };

  const handleAdd = () => {
    setEditingTenant(null);
    setShowForm(true);
  };

  const handleEdit = (tenant: Tenant) => {
    setEditingTenant(tenant);
    setShowForm(true);
  };

  const handleActivate = async (id: number) => {
    try {
      await api.post(`/tenant/${id}/activate`);
      alert(t('tenants.activateSuccess'));
      loadTenants();
    } catch (err: any) {
      alert(err.response?.data?.message || t('tenants.activateError'));
    }
  };

  const handleDeactivate = async (id: number) => {
    try {
      await api.post(`/tenant/${id}/deactivate`);
      alert(t('tenants.deactivateSuccess'));
      loadTenants();
    } catch (err: any) {
      alert(err.response?.data?.message || t('tenants.deactivateError'));
    }
  };

  const handleAssignAdmin = (tenant: Tenant) => {
    setSelectedTenant(tenant);
    setShowAdminModal(true);
  };

  const handleViewCredentials = (tenant: Tenant) => {
    setSelectedTenant(tenant);
    setShowCredentialsModal(true);
  };

  const handleFormClose = () => {
    setShowForm(false);
    setEditingTenant(null);
  };

  const handleFormSuccess = () => {
    setShowForm(false);
    setEditingTenant(null);
    loadTenants();
  };

  const handleAdminModalClose = () => {
    setShowAdminModal(false);
    setSelectedTenant(null);
  };

  const handleAdminModalSuccess = () => {
    setShowAdminModal(false);
    setSelectedTenant(null);
    loadTenants();
  };

  const handleCredentialsModalClose = () => {
    setShowCredentialsModal(false);
    setSelectedTenant(null);
  };

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('tr-TR', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  };

  if (loading) {
    return <div className="loading">{t('common.loading')}</div>;
  }

  return (
    <div className="tenants-page">
      <div className="page-header">
        <h1>{t('tenants.title')}</h1>
        <button className="btn btn-primary" onClick={handleAdd}>
          {t('tenants.addTenant')}
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      {tenants.length === 0 ? (
        <div className="empty-state">{t('tenants.noTenants')}</div>
      ) : (
        <table className="data-table">
          <thead>
            <tr>
              <th>{t('tenants.tenantName')}</th>
              <th>{t('tenants.contactEmail')}</th>
              <th>Telefon</th>
              <th>Vergi No</th>
              <th>Vergi Adresi</th>
              <th>{t('tenants.createdAt')}</th>
              <th>{t('common.status')}</th>
              <th>{t('common.actions')}</th>
            </tr>
          </thead>
          <tbody>
            {tenants.map((tenant) => (
              <tr key={tenant.id}>
                <td>{tenant.name}</td>
                <td>{tenant.contactEmail}</td>
                <td>{tenant.phoneNumber || '-'}</td>
                <td>{tenant.taxNumber || '-'}</td>
                <td>{tenant.taxAddress || '-'}</td>
                <td>{formatDate(tenant.createdAt)}</td>
                <td>
                  <span className={`status-badge ${tenant.isActive ? 'active' : 'inactive'}`}>
                    {tenant.isActive ? t('common.active') : t('common.inactive')}
                  </span>
                </td>
                <td>
                  <button
                    className="btn btn-sm btn-info"
                    onClick={() => handleViewCredentials(tenant)}
                    style={{ marginRight: '0.5rem' }}
                  >
                    👁️ Görüntüle
                  </button>
                  <button
                    className="btn btn-sm btn-primary"
                    onClick={() => handleEdit(tenant)}
                    style={{ marginRight: '0.5rem' }}
                  >
                    ✏️ Düzenle
                  </button>
                  <button
                    className="btn btn-sm btn-secondary"
                    onClick={() => handleAssignAdmin(tenant)}
                  >
                    {t('tenants.assignAdmin')}
                  </button>
                  {tenant.isActive ? (
                    <button
                      className="btn btn-sm btn-warning"
                      onClick={() => handleDeactivate(tenant.id)}
                    >
                      {t('tenants.deactivate')}
                    </button>
                  ) : (
                    <button
                      className="btn btn-sm btn-success"
                      onClick={() => handleActivate(tenant.id)}
                    >
                      {t('tenants.activate')}
                    </button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      {showForm && <TenantForm tenant={editingTenant || undefined} onClose={handleFormClose} onSuccess={handleFormSuccess} />}

      {showCredentialsModal && selectedTenant && (
        <ViewCredentialsModal
          tenantId={selectedTenant.id}
          tenantName={selectedTenant.name}
          onClose={handleCredentialsModalClose}
        />
      )}

      {showAdminModal && selectedTenant && (
        <AdminAssignmentModal
          tenant={selectedTenant}
          onClose={handleAdminModalClose}
          onSuccess={handleAdminModalSuccess}
        />
      )}
    </div>
  );
};

export default Tenants;
