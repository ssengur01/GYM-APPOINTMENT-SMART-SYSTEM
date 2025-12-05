import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../../config/api';
import '../Trainers/TrainerForm.css';

interface Holiday {
  id: number;
  date: string;
  description: string;
}

interface HolidayFormProps {
  holiday: Holiday | null;
  onClose: () => void;
  onSuccess: () => void;
}

const HolidayForm: React.FC<HolidayFormProps> = ({ holiday, onClose, onSuccess }) => {
  const { t } = useTranslation();
  const [formData, setFormData] = useState({
    date: '',
    description: '',
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (holiday) {
      // Convert date to YYYY-MM-DD format for input
      const date = new Date(holiday.date);
      const formattedDate = date.toISOString().split('T')[0];
      setFormData({
        date: formattedDate,
        description: holiday.description,
      });
    }
  }, [holiday]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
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
      if (holiday) {
        await api.put(`/holiday/${holiday.id}`, formData);
        alert(t('holidays.updateSuccess'));
      } else {
        await api.post('/holiday', formData);
        alert(t('holidays.createSuccess'));
      }
      onSuccess();
    } catch (err: any) {
      setError(err.response?.data?.message || (holiday ? t('holidays.updateError') : t('holidays.createError')));
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>{holiday ? t('holidays.editHoliday') : t('holidays.addHoliday')}</h2>
          <button className="close-btn" onClick={onClose}>
            &times;
          </button>
        </div>

        <form onSubmit={handleSubmit}>
          {error && <div className="error-message">{error}</div>}

          <div className="form-group">
            <label htmlFor="date">{t('common.date')}</label>
            <input
              type="date"
              id="date"
              name="date"
              value={formData.date}
              onChange={handleChange}
              required
            />
          </div>

          <div className="form-group">
            <label htmlFor="description">{t('common.description')}</label>
            <textarea
              id="description"
              name="description"
              value={formData.description}
              onChange={handleChange}
              rows={3}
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

export default HolidayForm;
