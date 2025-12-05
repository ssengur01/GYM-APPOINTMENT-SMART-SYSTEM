import React, { useState, useEffect } from 'react';
import api from '../../config/api';
import './ShiftAssignmentModal.css';

interface ShiftDefinition {
  id: number;
  name: string;
  startTime: string;
  endTime: string;
}

interface ShiftAssignment {
  id: number;
  trainerId: number;
  shiftDefinitionId: number;
  date: string;
  isHoliday: boolean;
  isOvertimeWork: boolean;
}

interface Props {
  assignment?: ShiftAssignment | null;
  trainerId?: number;
  onClose: () => void;
  onSuccess: () => void;
}

const ShiftAssignmentModal: React.FC<Props> = ({ assignment, trainerId, onClose, onSuccess }) => {
  const [shiftDefinitions, setShiftDefinitions] = useState<ShiftDefinition[]>([]);
  const [trainers, setTrainers] = useState<any[]>([]);
  const [formData, setFormData] = useState({
    trainerId: assignment?.trainerId || trainerId || 0,
    shiftDefinitionId: assignment?.shiftDefinitionId || 0,
    date: assignment?.date ? assignment.date.split('T')[0] : new Date().toISOString().split('T')[0],
    isHoliday: assignment?.isHoliday || false,
    isOvertimeWork: assignment?.isOvertimeWork || false,
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    loadShiftDefinitions();
    if (!assignment) {
      loadTrainers();
    }
  }, []);

  const loadShiftDefinitions = async () => {
    try {
      const response = await api.get('/shift/definitions');
      setShiftDefinitions(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Vardiya tanımları yüklenemedi');
    }
  };

  const loadTrainers = async () => {
    try {
      const response = await api.get('/trainer');
      setTrainers(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Eğitmenler yüklenemedi');
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);

    try {
      if (assignment) {
        // Update existing assignment
        await api.put(`/shift/assignments/${assignment.id}`, {
          shiftDefinitionId: formData.shiftDefinitionId,
          date: formData.date,
          isHoliday: formData.isHoliday,
          isOvertimeWork: formData.isOvertimeWork,
        });
        alert('Vardiya ataması başarıyla güncellendi');
      } else {
        // Create new assignment
        await api.post('/shift/assignments', {
          trainerId: formData.trainerId,
          shiftDefinitionId: formData.shiftDefinitionId,
          date: formData.date,
          isHoliday: formData.isHoliday,
          isOvertimeWork: formData.isOvertimeWork,
        });
        alert('Vardiya ataması başarıyla oluşturuldu');
      }
      onSuccess();
    } catch (err: any) {
      setError(err.response?.data?.message || 'İşlem başarısız');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>{assignment ? 'Vardiya Atamasını Düzenle' : 'Yeni Vardiya Ataması'}</h2>
          <button className="close-btn" onClick={onClose}>×</button>
        </div>

        <form onSubmit={handleSubmit}>
          {error && <div className="error-message">{error}</div>}

          {!assignment && (
            <div className="form-group">
              <label>Eğitmen *</label>
              <select
                value={formData.trainerId}
                onChange={(e) => setFormData({ ...formData, trainerId: parseInt(e.target.value) })}
                required
                disabled={!!trainerId}
              >
                <option value={0}>Eğitmen Seçin</option>
                {trainers.map((trainer) => (
                  <option key={trainer.id} value={trainer.id}>
                    {trainer.firstName} {trainer.lastName}
                  </option>
                ))}
              </select>
            </div>
          )}

          <div className="form-group">
            <label>Vardiya *</label>
            <select
              value={formData.shiftDefinitionId}
              onChange={(e) => setFormData({ ...formData, shiftDefinitionId: parseInt(e.target.value) })}
              required
            >
              <option value={0}>Vardiya Seçin</option>
              {shiftDefinitions.map((shift) => (
                <option key={shift.id} value={shift.id}>
                  {shift.name} ({shift.startTime} - {shift.endTime})
                </option>
              ))}
            </select>
          </div>

          <div className="form-group">
            <label>Tarih *</label>
            <input
              type="date"
              value={formData.date}
              onChange={(e) => setFormData({ ...formData, date: e.target.value })}
              required
            />
          </div>

          <div className="form-group checkbox-group">
            <label>
              <input
                type="checkbox"
                checked={formData.isHoliday}
                onChange={(e) => setFormData({ ...formData, isHoliday: e.target.checked })}
              />
              Tatil Günü
            </label>
          </div>

          <div className="form-group checkbox-group">
            <label>
              <input
                type="checkbox"
                checked={formData.isOvertimeWork}
                onChange={(e) => setFormData({ ...formData, isOvertimeWork: e.target.checked })}
              />
              Fazla Mesai
            </label>
          </div>

          <div className="modal-actions">
            <button type="button" className="btn btn-secondary" onClick={onClose}>
              İptal
            </button>
            <button type="submit" className="btn btn-primary" disabled={loading}>
              {loading ? 'Kaydediliyor...' : 'Kaydet'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default ShiftAssignmentModal;
