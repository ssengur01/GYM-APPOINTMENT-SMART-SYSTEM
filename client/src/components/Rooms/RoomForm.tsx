import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../../config/api';
import { showSuccess, showError, getErrorMessage } from '../../utils/toast';
import FormField from '../common/FormField';
import '../Trainers/TrainerForm.css';

interface Room {
  id: number;
  name: string;
  capacity: number;
  isActive: boolean;
}

interface RoomFormProps {
  room: Room | null;
  onClose: () => void;
  onSuccess: () => void;
}

interface ValidationErrors {
  name?: string;
  capacity?: string;
}

const RoomForm: React.FC<RoomFormProps> = ({ room, onClose, onSuccess }) => {
  const { t } = useTranslation();
  const [formData, setFormData] = useState({
    name: '',
    capacity: 1,
    isActive: true,
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [validationErrors, setValidationErrors] = useState<ValidationErrors>({});

  useEffect(() => {
    if (room) {
      setFormData({
        name: room.name,
        capacity: room.capacity,
        isActive: room.isActive,
      });
    }
  }, [room]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
    const { name, value, type } = e.target;
    const checked = (e.target as HTMLInputElement).checked;
    setFormData((prev) => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : type === 'number' ? Number(value) : value,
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

    if (formData.capacity < 1) {
      errors.capacity = t('common.minValue', { min: 1 });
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
      const dataToSend: any = { ...formData };
      
      if (room) {
        // Backend C# PascalCase bekliyor
        dataToSend.Id = room.id;
        await api.put(`/room/${room.id}`, dataToSend);
        showSuccess(t('rooms.updateSuccess'));
      } else {
        await api.post('/room', dataToSend);
        showSuccess(t('rooms.createSuccess'));
      }
      onSuccess();
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, room ? t('rooms.updateError') : t('rooms.createError'));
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
          <h2>{room ? t('rooms.editRoom') : t('rooms.addRoom')}</h2>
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
            error={validationErrors.name}
          />

          <FormField
            label={t('common.capacity')}
            name="capacity"
            type="number"
            value={formData.capacity}
            onChange={handleChange}
            required
            min={1}
            hint={t('rooms.capacityHint')}
            error={validationErrors.capacity}
          />

          <FormField
            label={t('common.active')}
            name="isActive"
            type="checkbox"
            value={formData.isActive}
            onChange={handleChange}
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

export default RoomForm;
