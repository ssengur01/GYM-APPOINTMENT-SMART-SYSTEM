import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../../config/api';
import '../Trainers/TrainerForm.css';

interface Trainer {
  id: number;
  firstName: string;
  lastName: string;
}

interface ShiftDefinition {
  id: number;
  name: string;
  startTime: string;
  endTime: string;
}

interface MonthlyAssignmentModalProps {
  onClose: () => void;
  onSuccess: () => void;
}

const MonthlyAssignmentModal: React.FC<MonthlyAssignmentModalProps> = ({ onClose, onSuccess }) => {
  const { t } = useTranslation();
  const [trainers, setTrainers] = useState<Trainer[]>([]);
  const [shifts, setShifts] = useState<ShiftDefinition[]>([]);
  const [formData, setFormData] = useState({
    trainerId: '',
    year: new Date().getFullYear(),
    month: new Date().getMonth() + 1,
    startingShiftId: '',
    useRotation: false,
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    loadTrainers();
    loadShifts();
  }, []);

  const loadTrainers = async () => {
    try {
      const response = await api.get('/trainer');
      setTrainers(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || t('trainers.loadError'));
    }
  };

  const loadShifts = async () => {
    try {
      const response = await api.get('/shift/definitions');
      setShifts(response.data);
    } catch (err: any) {
      console.error('Vardiyalar yüklenemedi:', err);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLSelectElement | HTMLInputElement>) => {
    const { name, value, type } = e.target;
    const checked = (e.target as HTMLInputElement).checked;
    setFormData((prev) => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : (name === 'trainerId' || name === 'startingShiftId' ? value : Number(value)),
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);

    try {
      // Backend C# PascalCase bekliyor
      const dataToSend: any = {
        TrainerId: Number(formData.trainerId),
        Year: formData.year,
        Month: formData.month
      };

      // Rotasyon kullanılıyorsa başlangıç vardiyasını ekle
      if (formData.useRotation && formData.startingShiftId) {
        dataToSend.StartingShiftId = Number(formData.startingShiftId);
        dataToSend.UseRotation = true;
      }
      
      await api.post('/shift/assignments/monthly', dataToSend);
      alert(t('shifts.assignSuccess'));
      onSuccess();
    } catch (err: any) {
      setError(err.response?.data?.message || t('shifts.assignError'));
    } finally {
      setLoading(false);
    }
  };

  const currentYear = new Date().getFullYear();
  const years = [currentYear - 1, currentYear, currentYear + 1];
  const months = Array.from({ length: 12 }, (_, i) => i + 1);

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>{t('shifts.assignMonthly')}</h2>
          <button className="close-btn" onClick={onClose}>
            &times;
          </button>
        </div>

        <form onSubmit={handleSubmit}>
          {error && <div className="error-message">{error}</div>}

          <div className="form-group">
            <label htmlFor="trainerId">{t('shifts.selectTrainer')}</label>
            <select
              id="trainerId"
              name="trainerId"
              value={formData.trainerId}
              onChange={handleChange}
              required
            >
              <option value="">{t('shifts.selectTrainer')}</option>
              {trainers.map((trainer) => (
                <option key={trainer.id} value={trainer.id}>
                  {trainer.firstName} {trainer.lastName}
                </option>
              ))}
            </select>
          </div>

          <div className="form-group">
            <label htmlFor="year">{t('shifts.selectYear')}</label>
            <select
              id="year"
              name="year"
              value={formData.year}
              onChange={handleChange}
              required
            >
              {years.map((year) => (
                <option key={year} value={year}>
                  {year}
                </option>
              ))}
            </select>
          </div>

          <div className="form-group">
            <label htmlFor="month">{t('shifts.selectMonth')}</label>
            <select
              id="month"
              name="month"
              value={formData.month}
              onChange={handleChange}
              required
            >
              {months.map((month) => (
                <option key={month} value={month}>
                  {month}
                </option>
              ))}
            </select>
          </div>

          <div className="form-group checkbox-group">
            <label>
              <input
                type="checkbox"
                name="useRotation"
                checked={formData.useRotation}
                onChange={handleChange}
              />
              <span>Otomatik Vardiya Rotasyonu Kullan</span>
            </label>
            <small style={{ display: 'block', marginTop: '8px', color: '#6c757d' }}>
              Haftalık olarak vardiyalar otomatik değişir (örn: 2 sabah, 3 öğle, 1 sabah, 2 öğle)
            </small>
          </div>

          {formData.useRotation && (
            <div className="form-group">
              <label htmlFor="startingShiftId">İlk Vardiyayı Seç</label>
              <select
                id="startingShiftId"
                name="startingShiftId"
                value={formData.startingShiftId}
                onChange={handleChange}
                required={formData.useRotation}
              >
                <option value="">Vardiya Seçin</option>
                {shifts.map((shift) => (
                  <option key={shift.id} value={shift.id}>
                    {shift.name} ({shift.startTime} - {shift.endTime})
                  </option>
                ))}
              </select>
              <small style={{ display: 'block', marginTop: '8px', color: '#6c757d' }}>
                Seçilen vardiya ile başlayıp, haftalık olarak diğer vardiyalara geçilecek
              </small>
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

export default MonthlyAssignmentModal;
