import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../../config/api';
import { showSuccess, showError, getErrorMessage } from '../../utils/toast';
import FormField from '../common/FormField';
import '../Trainers/TrainerForm.css';

interface Shift {
  id: number;
  name: string;
  startTime: string;
  endTime: string;
}

interface ShiftFormProps {
  shift: Shift | null;
  onClose: () => void;
  onSuccess: () => void;
}

interface ValidationErrors {
  name?: string;
  startTime?: string;
  endTime?: string;
}

const ShiftForm: React.FC<ShiftFormProps> = ({ shift, onClose, onSuccess }) => {
  const { t } = useTranslation();
  const [formData, setFormData] = useState({
    name: '',
    startTime: '',
    endTime: '',
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [validationErrors, setValidationErrors] = useState<ValidationErrors>({});

  useEffect(() => {
    if (shift) {
      setFormData({
        name: shift.name,
        startTime: shift.startTime,
        endTime: shift.endTime,
      });
    }
  }, [shift]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));
    
    // Clear validation error for this field
    if (validationErrors[name as keyof ValidationErrors]) {
      setValidationErrors((prev) => ({
        ...prev,
        [name]: undefined,
      }));
    }
  };

  const validateForm = (): boolean => {
    const errors: ValidationErrors = {};

    if (!formData.name.trim()) {
      errors.name = t('common.required');
    } else if (formData.name.trim().length < 2) {
      errors.name = t('common.minLength', { min: 2 });
    }

    if (!formData.startTime) {
      errors.startTime = t('common.required');
    }

    if (!formData.endTime) {
      errors.endTime = t('common.required');
    }

    if (formData.startTime && formData.endTime && formData.startTime >= formData.endTime) {
      errors.endTime = t('shifts.timeValidation');
    }

    setValidationErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!validateForm()) {
      setError(t('common.validationError'));
      return;
    }

    setLoading(true);
    setError(null);

    try {
      if (shift) {
        await api.put(`/shift/definitions/${shift.id}`, formData);
        showSuccess(t('shifts.updateSuccess'));
      } else {
        await api.post('/shift/definitions', formData);
        showSuccess(t('shifts.createSuccess'));
      }
      onSuccess();
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, shift ? t('shifts.updateError') : t('shifts.createError'));
      setError(errorMsg);
      showError(errorMsg);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>{shift ? t('shifts.editShift') : t('shifts.addShift')}</h2>
          <button className="close-btn" onClick={onClose}>
            &times;
          </button>
        </div>

        <form onSubmit={handleSubmit}>
          {error && <div className="error-message">{error}</div>}

          <FormField
            label={t('common.name')}
            name="name"
            type="text"
            value={formData.name}
            onChange={handleChange}
            required
            hint={t('shifts.timeHint')}
            error={validationErrors.name}
          />

          <FormField
            label={t('common.startTime')}
            name="startTime"
            type="time"
            value={formData.startTime}
            onChange={handleChange}
            required
            error={validationErrors.startTime}
          />

          <FormField
            label={t('common.endTime')}
            name="endTime"
            type="time"
            value={formData.endTime}
            onChange={handleChange}
            required
            error={validationErrors.endTime}
          />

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

export default ShiftForm;
