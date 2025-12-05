import React, { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import api from '../../config/api';
import { showSuccess, showError, getErrorMessage } from '../../utils/toast';
import FormField from '../common/FormField';
import '../Trainers/TrainerForm.css';

interface Customer {
  id: number;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  email: string;
  level: number;
  isActive: boolean;
}

interface CustomerFormProps {
  customer: Customer | null;
  onClose: () => void;
  onSuccess: () => void;
}

interface ValidationErrors {
  firstName?: string;
  lastName?: string;
  phoneNumber?: string;
  email?: string;
  password?: string;
}

const CustomerForm: React.FC<CustomerFormProps> = ({ customer, onClose, onSuccess }) => {
  const { t } = useTranslation();
  const [formData, setFormData] = useState({
    firstName: '',
    lastName: '',
    phoneNumber: '',
    email: '',
    password: '',
    level: 0,
    isActive: true,
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [validationErrors, setValidationErrors] = useState<ValidationErrors>({});

  useEffect(() => {
    if (customer) {
      setFormData({
        firstName: customer.firstName,
        lastName: customer.lastName,
        phoneNumber: customer.phoneNumber,
        email: customer.email,
        password: '', // Güncelleme sırasında şifre opsiyonel
        level: customer.level,
        isActive: customer.isActive,
      });
    }
  }, [customer]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
    const { name, value, type } = e.target;
    const checked = (e.target as HTMLInputElement).checked;
    setFormData((prev) => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : type === 'select-one' ? Number(value) : value,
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

    if (!formData.firstName.trim()) {
      errors.firstName = t('common.required');
    } else if (formData.firstName.trim().length < 2) {
      errors.firstName = t('common.minLength', { min: 2 });
    }

    if (!formData.lastName.trim()) {
      errors.lastName = t('common.required');
    } else if (formData.lastName.trim().length < 2) {
      errors.lastName = t('common.minLength', { min: 2 });
    }

    if (!formData.email.trim()) {
      errors.email = t('common.required');
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.email)) {
      errors.email = t('common.invalidEmail');
    }

    if (!formData.phoneNumber.trim()) {
      errors.phoneNumber = t('common.required');
    } else if (!/^[0-9\s\-\+\(\)]{10,}$/.test(formData.phoneNumber)) {
      errors.phoneNumber = t('common.invalidPhone');
    }

    // Şifre kontrolü - Sadece yeni müşteri oluştururken zorunlu
    if (!customer) {
      if (!formData.password.trim()) {
        errors.password = t('common.required');
      } else if (formData.password.length < 6) {
        errors.password = 'Şifre en az 6 karakter olmalıdır';
      }
    } else if (formData.password && formData.password.length < 6) {
      // Güncelleme sırasında şifre girilmişse minimum uzunluk kontrolü
      errors.password = 'Şifre en az 6 karakter olmalıdır';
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
      // Güncelleme sırasında şifre boşsa, şifre alanını gönderme
      const dataToSend: any = { ...formData };
      if (customer && !formData.password) {
        delete dataToSend.password;
      }

      if (customer) {
        // Backend C# PascalCase bekliyor
        dataToSend.Id = customer.id;
        await api.put(`/customer/${customer.id}`, dataToSend);
        showSuccess(t('customers.updateSuccess'));
      } else {
        await api.post('/customer', dataToSend);
        showSuccess(t('customers.createSuccess'));
      }
      onSuccess();
    } catch (err: any) {
      const errorMsg = getErrorMessage(err, customer ? t('customers.updateError') : t('customers.createError'));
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
          <h2>{customer ? t('customers.editCustomer') : t('customers.addCustomer')}</h2>
          <button className="close-btn" onClick={onClose}>
            &times;
          </button>
        </div>

        <form onSubmit={handleSubmit}>
          {error && <div className="error-message">{error}</div>}

          <FormField
            label={t('common.firstName')}
            name="firstName"
            type="text"
            value={formData.firstName}
            onChange={handleChange}
            required
            error={validationErrors.firstName}
          />

          <FormField
            label={t('common.lastName')}
            name="lastName"
            type="text"
            value={formData.lastName}
            onChange={handleChange}
            required
            error={validationErrors.lastName}
          />

          <FormField
            label={t('common.email')}
            name="email"
            type="email"
            value={formData.email}
            onChange={handleChange}
            required
            error={validationErrors.email}
          />

          <FormField
            label={customer ? 'Şifre (Değiştirmek için doldurun)' : 'Şifre'}
            name="password"
            type="password"
            value={formData.password}
            onChange={handleChange}
            required={!customer}
            hint={customer ? 'Boş bırakırsanız şifre değişmez' : 'Müşterinin giriş şifresi (min. 6 karakter)'}
            placeholder="••••••••"
            error={validationErrors.password}
          />

          <FormField
            label={t('common.phone')}
            name="phoneNumber"
            type="tel"
            value={formData.phoneNumber}
            onChange={handleChange}
            required
            hint={t('customers.phoneHint')}
            placeholder="0555 123 45 67"
            error={validationErrors.phoneNumber}
          />

          <FormField
            label={t('customers.level')}
            name="level"
            type="select"
            value={formData.level}
            onChange={handleChange}
            required
            tooltip={t('customers.levelHint')}
            options={[
              { value: 0, label: t('customers.levelBaslangic') },
              { value: 1, label: t('customers.levelOrta') },
              { value: 2, label: t('customers.levelGelismis') },
            ]}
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

export default CustomerForm;
