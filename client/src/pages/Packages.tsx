import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import { useAuth, UserRole } from '../contexts/AuthContext';
import api from '../config/api';
import PackageForm from '../components/Packages/PackageForm';
import CustomerPackagesView from '../components/Packages/CustomerPackagesView';
import PackageAssignmentModal from '../components/Packages/PackageAssignmentModal';
import './Packages.css';

interface Package {
  id: number;
  name: string;
  weeklyLessonCount: number;
  hourlyRate: number;
  durationDays: number;
  isActive: boolean;
}

const Packages: React.FC = () => {
  const { t } = useTranslation();
  const { user } = useAuth();
  const [packages, setPackages] = useState<Package[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [showAssignmentModal, setShowAssignmentModal] = useState(false);
  const [editingPackage, setEditingPackage] = useState<Package | null>(null);
  const [assigningPackage, setAssigningPackage] = useState<Package | null>(null);
  
  const isCustomer = user?.role === UserRole.Customer;
  const [loading, setLoading] = useState(!isCustomer);

  useEffect(() => {
    if (!isCustomer) {
      loadPackages();
    }
  }, [isCustomer]);

  const loadPackages = async () => {
    if (isCustomer) {
      setLoading(false);
      return;
    }

    try {
      setLoading(true);
      setError(null);
      const response = await api.get('/educationpackage');
      setPackages(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || t('packages.loadError'));
    } finally {
      setLoading(false);
    }
  };

  const handleAdd = () => {
    setEditingPackage(null);
    setShowForm(true);
  };

  const handleEdit = (pkg: Package) => {
    setEditingPackage(pkg);
    setShowForm(true);
  };

  const handleToggleStatus = async (pkg: Package) => {
    const action = pkg.isActive ? 'pasif' : 'aktif';
    if (!window.confirm(`Bu paketi ${action} yapmak istediğinizden emin misiniz?`)) {
      return;
    }

    try {
      await api.post(`/educationpackage/${pkg.id}/toggle-status`);
      alert(`Paket başarıyla ${action} edildi`);
      loadPackages();
    } catch (err: any) {
      alert(err.response?.data?.message || `Paket ${action} edilemedi`);
    }
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm(t('packages.deleteConfirm'))) {
      return;
    }

    try {
      await api.delete(`/educationpackage/${id}`);
      alert(t('packages.deleteSuccess'));
      loadPackages();
    } catch (err: any) {
      alert(err.response?.data?.message || t('packages.deleteError'));
    }
  };

  const handleAssign = (pkg: Package) => {
    setAssigningPackage(pkg);
    setShowAssignmentModal(true);
  };

  const handleFormClose = () => {
    setShowForm(false);
    setEditingPackage(null);
  };

  const handleFormSuccess = () => {
    setShowForm(false);
    setEditingPackage(null);
    loadPackages();
  };

  const handleAssignmentClose = () => {
    setShowAssignmentModal(false);
    setAssigningPackage(null);
  };

  const handleAssignmentSuccess = () => {
    setShowAssignmentModal(false);
    setAssigningPackage(null);
  };

  if (loading) {
    return <div className="loading">{t('common.loading')}</div>;
  }

  return (
    <div className="packages-page">
      <div className="page-header">
        <h1>{t('packages.title')}</h1>
        {!isCustomer && (
          <button className="btn btn-primary" onClick={handleAdd}>
            {t('packages.addPackage')}
          </button>
        )}
      </div>

      {error && <div className="error-message">{error}</div>}

      {isCustomer ? (
        <CustomerPackagesView />
      ) : (
        <>
          {packages.length === 0 ? (
            <div className="empty-state">{t('packages.noPackages')}</div>
          ) : (
            <table className="data-table">
              <thead>
                <tr>
                  <th>{t('common.name')}</th>
                  <th>{t('packages.weeklyLessonCount')}</th>
                  <th>{t('packages.hourlyRate')}</th>
                  <th>{t('packages.durationDays')}</th>
                  <th>{t('common.status')}</th>
                  <th>{t('common.actions')}</th>
                </tr>
              </thead>
              <tbody>
                {packages.map((pkg) => (
                  <tr key={pkg.id}>
                    <td>{pkg.name}</td>
                    <td>{pkg.weeklyLessonCount}</td>
                    <td>{pkg.hourlyRate} ₺</td>
                    <td>{pkg.durationDays}</td>
                    <td>
                      <span className={`status-badge ${pkg.isActive ? 'active' : 'inactive'}`}>
                        {pkg.isActive ? t('common.active') : t('common.inactive')}
                      </span>
                    </td>
                    <td>
                      <button className="btn btn-sm btn-primary" onClick={() => handleAssign(pkg)}>
                        {t('packages.assignToCustomer')}
                      </button>
                      <button className="btn btn-sm btn-secondary" onClick={() => handleEdit(pkg)}>
                        {t('common.edit')}
                      </button>
                      <button 
                        className={`btn btn-sm ${pkg.isActive ? 'btn-warning' : 'btn-success'}`}
                        onClick={() => handleToggleStatus(pkg)}
                        title={pkg.isActive ? 'Pasif Yap' : 'Aktif Yap'}
                      >
                        {pkg.isActive ? 'Pasif Yap' : 'Aktif Yap'}
                      </button>
                      <button className="btn btn-sm btn-danger" onClick={() => handleDelete(pkg.id)}>
                        {t('common.delete')}
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}

          <CustomerPackagesView />
        </>
      )}

      {showForm && (
        <PackageForm
          package={editingPackage}
          onClose={handleFormClose}
          onSuccess={handleFormSuccess}
        />
      )}

      {showAssignmentModal && assigningPackage && (
        <PackageAssignmentModal
          package={assigningPackage}
          onClose={handleAssignmentClose}
          onSuccess={handleAssignmentSuccess}
        />
      )}
    </div>
  );
};

export default Packages;
