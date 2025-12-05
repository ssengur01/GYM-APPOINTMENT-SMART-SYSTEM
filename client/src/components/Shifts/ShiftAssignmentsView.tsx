import React, { useState, useEffect } from 'react';
import api from '../../config/api';
import ShiftAssignmentModal from './ShiftAssignmentModal';
import './ShiftAssignmentsView.css';

interface Trainer {
  id: number;
  firstName: string;
  lastName: string;
}

interface ShiftAssignment {
  id: number;
  trainerId: number;
  shiftDefinitionId: number;
  date: string;
  shiftName: string;
  startTime: string;
  endTime: string;
  isHoliday: boolean;
  isOvertimeWork: boolean;
}

const ShiftAssignmentsView: React.FC = () => {
  const [trainers, setTrainers] = useState<Trainer[]>([]);
  const [assignments, setAssignments] = useState<ShiftAssignment[]>([]);
  const [selectedTrainerId, setSelectedTrainerId] = useState<string>('');
  const [startDate, setStartDate] = useState<string>(
    new Date(new Date().getFullYear(), new Date().getMonth(), 1).toISOString().split('T')[0]
  );
  const [endDate, setEndDate] = useState<string>(
    new Date(new Date().getFullYear(), new Date().getMonth() + 1, 0).toISOString().split('T')[0]
  );
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [showModal, setShowModal] = useState(false);
  const [editingAssignment, setEditingAssignment] = useState<ShiftAssignment | null>(null);

  useEffect(() => {
    loadTrainers();
  }, []);

  const loadTrainers = async () => {
    try {
      const response = await api.get('/trainer');
      setTrainers(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Eğitmenler yüklenemedi');
    }
  };

  const loadAssignments = async () => {
    if (!selectedTrainerId) {
      setError('Lütfen bir eğitmen seçin');
      return;
    }

    try {
      setLoading(true);
      setError(null);
      const response = await api.get(
        `/shift/assignments/trainer/${selectedTrainerId}?startDate=${startDate}&endDate=${endDate}`
      );
      setAssignments(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Vardiya atamaları yüklenemedi');
    } finally {
      setLoading(false);
    }
  };

  const handleAdd = () => {
    setEditingAssignment(null);
    setShowModal(true);
  };

  const handleEdit = (assignment: ShiftAssignment) => {
    setEditingAssignment(assignment);
    setShowModal(true);
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm('Bu vardiya atamasını silmek istediğinizden emin misiniz?')) {
      return;
    }

    try {
      await api.delete(`/shift/assignments/${id}`);
      alert('Vardiya ataması başarıyla silindi');
      loadAssignments(); // Reload the list
    } catch (err: any) {
      alert(err.response?.data?.message || 'Vardiya ataması silinemedi');
    }
  };

  const handleModalClose = () => {
    setShowModal(false);
    setEditingAssignment(null);
  };

  const handleModalSuccess = () => {
    setShowModal(false);
    setEditingAssignment(null);
    loadAssignments();
  };

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('tr-TR', { 
      day: '2-digit', 
      month: '2-digit', 
      year: 'numeric',
      weekday: 'long'
    });
  };

  return (
    <div className="shift-assignments-view">
      <div className="section-header">
        <h2>Vardiya Atamaları</h2>
        {selectedTrainerId && (
          <button className="btn btn-primary" onClick={handleAdd}>
            + Yeni Atama
          </button>
        )}
      </div>

      <div className="filters">
        <div className="form-group">
          <label>Eğitmen</label>
          <select
            value={selectedTrainerId}
            onChange={(e) => setSelectedTrainerId(e.target.value)}
          >
            <option value="">Eğitmen Seçin</option>
            {trainers.map((trainer) => (
              <option key={trainer.id} value={trainer.id}>
                {trainer.firstName} {trainer.lastName}
              </option>
            ))}
          </select>
        </div>

        <div className="form-group">
          <label>Başlangıç Tarihi</label>
          <input
            type="date"
            value={startDate}
            onChange={(e) => setStartDate(e.target.value)}
          />
        </div>

        <div className="form-group">
          <label>Bitiş Tarihi</label>
          <input
            type="date"
            value={endDate}
            onChange={(e) => setEndDate(e.target.value)}
          />
        </div>

        <button 
          className="btn btn-primary" 
          onClick={loadAssignments}
          disabled={loading || !selectedTrainerId}
        >
          {loading ? 'Yükleniyor...' : 'Görüntüle'}
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      {assignments.length === 0 && !loading && selectedTrainerId ? (
        <div className="empty-state">Bu tarih aralığında vardiya ataması bulunamadı</div>
      ) : assignments.length > 0 ? (
        <div className="assignments-table-wrapper">
          <table className="data-table">
            <thead>
              <tr>
                <th>Tarih</th>
                <th>Vardiya</th>
                <th>Başlangıç</th>
                <th>Bitiş</th>
                <th>Durum</th>
                <th>İşlemler</th>
              </tr>
            </thead>
            <tbody>
              {assignments.map((assignment) => (
                <tr key={assignment.id}>
                  <td>{formatDate(assignment.date)}</td>
                  <td>{assignment.shiftName}</td>
                  <td>{assignment.startTime}</td>
                  <td>{assignment.endTime}</td>
                  <td>
                    {assignment.isHoliday && (
                      <span className="badge badge-warning">Tatil</span>
                    )}
                    {assignment.isOvertimeWork && (
                      <span className="badge badge-info">Fazla Mesai</span>
                    )}
                    {!assignment.isHoliday && !assignment.isOvertimeWork && (
                      <span className="badge badge-success">Normal</span>
                    )}
                  </td>
                  <td>
                    <button 
                      className="btn btn-sm btn-secondary" 
                      onClick={() => handleEdit(assignment)}
                      title="Düzenle"
                    >
                      Düzenle
                    </button>
                    <button 
                      className="btn btn-sm btn-danger" 
                      onClick={() => handleDelete(assignment.id)}
                      title="Sil"
                    >
                      Sil
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      ) : null}

      {showModal && (
        <ShiftAssignmentModal
          assignment={editingAssignment}
          trainerId={selectedTrainerId ? parseInt(selectedTrainerId) : undefined}
          onClose={handleModalClose}
          onSuccess={handleModalSuccess}
        />
      )}
    </div>
  );
};

export default ShiftAssignmentsView;
