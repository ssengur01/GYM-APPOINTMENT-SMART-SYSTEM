import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import { useNavigate } from 'react-router-dom';
import { useAuth, UserRole } from '../contexts/AuthContext';
import api from '../config/api';
import ShiftForm from '../components/Shifts/ShiftForm';
import MonthlyAssignmentModal from '../components/Shifts/MonthlyAssignmentModal';
import ShiftAssignmentsView from '../components/Shifts/ShiftAssignmentsView';
import './Shifts.css';

interface Shift {
  id: number;
  name: string;
  startTime: string;
  endTime: string;
}

const Shifts: React.FC = () => {
  const { t } = useTranslation();
  const { user } = useAuth();
  const navigate = useNavigate();

  // Redirect trainers to their own shifts page
  useEffect(() => {
    if (user?.role === UserRole.Trainer) {
      navigate('/my-shifts', { replace: true });
    }
  }, [user, navigate]);
  const [shifts, setShifts] = useState<Shift[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [showAssignmentModal, setShowAssignmentModal] = useState(false);
  const [editingShift, setEditingShift] = useState<Shift | null>(null);

  useEffect(() => {
    loadShifts();
  }, []);

  const loadShifts = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await api.get('/shift/definitions');
      setShifts(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || t('shifts.loadError'));
    } finally {
      setLoading(false);
    }
  };

  const handleAdd = () => {
    setEditingShift(null);
    setShowForm(true);
  };

  const handleEdit = (shift: Shift) => {
    setEditingShift(shift);
    setShowForm(true);
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm(t('shifts.deleteConfirm'))) {
      return;
    }

    try {
      await api.delete(`/shift/definitions/${id}`);
      alert(t('shifts.deleteSuccess'));
      loadShifts();
    } catch (err: any) {
      alert(err.response?.data?.message || t('shifts.deleteError'));
    }
  };

  const handleFormClose = () => {
    setShowForm(false);
    setEditingShift(null);
  };

  const handleFormSuccess = () => {
    setShowForm(false);
    setEditingShift(null);
    loadShifts();
  };

  const handleAssignmentClose = () => {
    setShowAssignmentModal(false);
  };

  const handleAssignmentSuccess = () => {
    setShowAssignmentModal(false);
  };

  if (loading) {
    return <div className="loading">{t('common.loading')}</div>;
  }

  return (
    <div className="shifts-page">
      <div className="page-header">
        <h1>{t('shifts.title')}</h1>
        <div className="header-actions">
          <button className="btn btn-secondary" onClick={() => setShowAssignmentModal(true)}>
            {t('shifts.assignMonthly')}
          </button>
          <button className="btn btn-primary" onClick={handleAdd}>
            {t('shifts.addShift')}
          </button>
        </div>
      </div>

      {error && <div className="error-message">{error}</div>}

      {shifts.length === 0 ? (
        <div className="empty-state">{t('shifts.noShifts')}</div>
      ) : (
        <table className="data-table">
          <thead>
            <tr>
              <th>{t('common.name')}</th>
              <th>{t('common.startTime')}</th>
              <th>{t('common.endTime')}</th>
              <th>{t('common.actions')}</th>
            </tr>
          </thead>
          <tbody>
            {shifts.map((shift) => (
              <tr key={shift.id}>
                <td>{shift.name}</td>
                <td>{shift.startTime}</td>
                <td>{shift.endTime}</td>
                <td>
                  <button className="btn btn-sm btn-secondary" onClick={() => handleEdit(shift)}>
                    {t('common.edit')}
                  </button>
                  <button className="btn btn-sm btn-danger" onClick={() => handleDelete(shift.id)}>
                    {t('common.delete')}
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      {showForm && (
        <ShiftForm
          shift={editingShift}
          onClose={handleFormClose}
          onSuccess={handleFormSuccess}
        />
      )}

      {showAssignmentModal && (
        <MonthlyAssignmentModal
          onClose={handleAssignmentClose}
          onSuccess={handleAssignmentSuccess}
        />
      )}

      {/* Vardiya Atamaları Görüntüleme */}
      <ShiftAssignmentsView />
    </div>
  );
};

export default Shifts;
