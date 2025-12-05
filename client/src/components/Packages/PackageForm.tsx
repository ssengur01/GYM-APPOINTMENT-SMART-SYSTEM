import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../../config/api';
import { showSuccess, showError, getErrorMessage } from '../../utils/toast';
import FormField from '../common/FormField';
import '../Trainers/TrainerForm.css';

interface Package {
  id: number;
  name: string;
  weeklyLessonCount: number;
  hourlyRate: number;
  durationDays: number;
  isActive: boolean;
}

interface PackageFormProps {
  package: Package | null;
  onClose: () => void;
  onSuccess: () => void;
}

interface ValidationErrors {
  name?: string;
  weeklyLessonCount?: string;
  hourlyRate?: string;
  durationDays?: string;
}

const PackageForm: React.FC<PackageFormProps> = ({ package: pkg, onClose, onSuccess }) => {
  const { t } = useTranslation();
  const [formData, setFormData] = useState({
    name: '',
    weeklyLessonCount: 1,
    hourlyRate: 0,
    durationDays: 30,
    isActive: true,
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [validationErrors, setValidationErrors] = useState<ValidationErrors>({});

  useEffect(() => {
    if (pkg) {
      setFormData({
        name: pkg.name,
        weeklyLessonCount: pkg.weeklyLessonCount,
        hourlyRate: pkg.hourlyRate,
        durationDays: pkg.durationDays,
        isActive: pkg.isActive,
      });
    }
  }, [pkg]);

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

    if (formData.weeklyLessonCount < 1 || formData.weeklyLessonCount > 7) {
      errors.weeklyLessonCount = '1-7 arası bir değer giriniz';
    }

    if (formData.hourlyRate < 0) {
      errors.hourlyRate = t('common.mustBePositive');
    }

    if (formData.durationDays < 1) {
      errors.durationDays = t('common.minValue', { min: 1 });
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
      
      if (pkg) {
        // Backend C# PascalCase bekliyor
        dataToSend.Id = pkg.id;
        await api.put(`/educationpackage/${pkg.id}`, dataToSend);
        showSuccess(t('packages.updateSuccess'));
      } else {
        await api.post('/educationpackage', dataToSend);
        showSuccess(t('packages.createSuccess'));
      }
      onSuccess();
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, pkg ? t('packages.updateError') : t('packages.createError'));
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
          <h2>{pkg ? t('packages.editPackage') : t('packages.addPackage')}</h2>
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
            label={t('packages.weeklyLessonCount')}
            name="weeklyLessonCount"
            type="number"
            value={formData.weeklyLessonCount}
            onChange={handleChange}
            required
            min={1}
            max={7}
            hint={t('packages.weeklyLessonHint')}
            error={validationErrors.weeklyLessonCount}
          />

          <FormField
            label={t('packages.hourlyRate')}
            name="hourlyRate"
            type="number"
            value={formData.hourlyRate}
            onChange={handleChange}
            required
            min={0}
            step="0.01"
            hint={t('packages.hourlyRateHint')}
            error={validationErrors.hourlyRate}
          />

          <FormField
            label={t('packages.durationDays')}
            name="durationDays"
            type="number"
            value={formData.durationDays}
            onChange={handleChange}
            required
            min={1}
            hint={t('packages.durationHint')}
            error={validationErrors.durationDays}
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

export default PackageForm;
