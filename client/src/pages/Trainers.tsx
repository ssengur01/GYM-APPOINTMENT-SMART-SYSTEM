import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../config/api';
import TrainerForm from '../components/Trainers/TrainerForm';
import LoadingSpinner from '../components/common/LoadingSpinner';
import ConfirmDialog from '../components/common/ConfirmDialog';
import { showSuccess, showError, getErrorMessage } from '../utils/toast';
import './Trainers.css';

interface Trainer {
  id: number;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  email: string;
  isActive: boolean;
}

const Trainers: React.FC = () => {
  const { t } = useTranslation();
  const [trainers, setTrainers] = useState<Trainer[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [editingTrainer, setEditingTrainer] = useState<Trainer | null>(null);
  const [searchTerm, setSearchTerm] = useState('');
  const [deleteConfirm, setDeleteConfirm] = useState<{ show: boolean; trainerId: number | null }>({
    show: false,
    trainerId: null,
  });

  useEffect(() => {
    loadTrainers();
  }, []);

  const loadTrainers = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await api.get('/trainer');
      setTrainers(response.data);
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, t('trainers.loadError'));
      setError(errorMsg);
      showError(errorMsg);
    } finally {
      setLoading(false);
    }
  };

  const handleAdd = () => {
    setEditingTrainer(null);
    setShowForm(true);
  };

  const handleEdit = (trainer: Trainer) => {
    setEditingTrainer(trainer);
    setShowForm(true);
  };

  const handleDeleteClick = (id: number) => {
    setDeleteConfirm({ show: true, trainerId: id });
  };

  const handleDeleteConfirm = async () => {
    if (!deleteConfirm.trainerId) return;

    try {
      setLoading(true);
      await api.delete(`/trainer/${deleteConfirm.trainerId}`);
      showSuccess(t('trainers.deleteSuccess'));
      loadTrainers();
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, t('trainers.deleteError'));
      showError(errorMsg);
    } finally {
      setLoading(false);
      setDeleteConfirm({ show: false, trainerId: null });
    }
  };

  const handleFormClose = () => {
    setShowForm(false);
    setEditingTrainer(null);
  };

  const handleFormSuccess = () => {
    setShowForm(false);
    setEditingTrainer(null);
    loadTrainers();
  };

  // Filtreleme fonksiyonu
  const filteredTrainers = trainers.filter((trainer) => {
    const searchLower = searchTerm.toLowerCase().trim();
    if (!searchLower) return true;
    
    const fullName = `${trainer.firstName} ${trainer.lastName}`.toLowerCase();
    return fullName.includes(searchLower) || 
           trainer.firstName.toLowerCase().includes(searchLower) ||
           trainer.lastName.toLowerCase().includes(searchLower);
  });

  if (loading) {
    return <LoadingSpinner fullScreen />;
  }

  return (
    <div className="trainers-page">
      <div className="page-header">
        <h1>{t('trainers.title')}</h1>
        <button className="btn btn-primary" onClick={handleAdd}>
          {t('trainers.addTrainer')}
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      {/* Arama Filtresi */}
      <div className="search-filter">
        <input
          type="text"
          className="search-input"
          placeholder={t('trainers.searchPlaceholder') || 'Ad veya soyada göre ara...'}
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
        />
        {searchTerm && (
          <button 
            className="btn btn-sm btn-secondary" 
            onClick={() => setSearchTerm('')}
            style={{ marginLeft: '10px' }}
          >
            {t('common.clear') || 'Temizle'}
          </button>
        )}
      </div>

      {trainers.length === 0 ? (
        <div className="empty-state">{t('trainers.noTrainers')}</div>
      ) : filteredTrainers.length === 0 ? (
        <div className="empty-state">
          {t('trainers.noResults') || 'Arama kriterlerine uygun eğitmen bulunamadı.'}
        </div>
      ) : (
        <table className="data-table">
          <thead>
            <tr>
              <th>{t('common.firstName')}</th>
              <th>{t('common.lastName')}</th>
              <th>{t('common.email')}</th>
              <th>{t('common.phone')}</th>
              <th>{t('common.status')}</th>
              <th>{t('common.actions')}</th>
            </tr>
          </thead>
          <tbody>
            {filteredTrainers.map((trainer) => (
              <tr key={trainer.id}>
                <td>{trainer.firstName}</td>
                <td>{trainer.lastName}</td>
                <td>{trainer.email}</td>
                <td>{trainer.phoneNumber}</td>
                <td>
                  <span className={`status-badge ${trainer.isActive ? 'active' : 'inactive'}`}>
                    {trainer.isActive ? t('common.active') : t('common.inactive')}
                  </span>
                </td>
                <td>
                  <button className="btn btn-sm btn-secondary" onClick={() => handleEdit(trainer)}>
                    {t('common.edit')}
                  </button>
                  <button className="btn btn-sm btn-danger" onClick={() => handleDeleteClick(trainer.id)}>
                    {t('common.delete')}
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      {showForm && (
        <TrainerForm
          trainer={editingTrainer}
          onClose={handleFormClose}
          onSuccess={handleFormSuccess}
        />
      )}

      <ConfirmDialog
        isOpen={deleteConfirm.show}
        title={t('trainers.deleteTrainer')}
        message={t('trainers.deleteConfirm')}
        warning={t('trainers.deleteWarning')}
        onConfirm={handleDeleteConfirm}
        onCancel={() => setDeleteConfirm({ show: false, trainerId: null })}
      />
    </div>
  );
};

export default Trainers;
