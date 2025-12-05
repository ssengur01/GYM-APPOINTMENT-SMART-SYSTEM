import React, { useState } from 'react';
import Tooltip from './Tooltip';
import './FormField.css';

interface FormFieldProps {
  label: string;
  name: string;
  type?: 'text' | 'email' | 'tel' | 'number' | 'date' | 'time' | 'datetime-local' | 'password' | 'textarea' | 'select' | 'checkbox';
  value: string | number | boolean;
  onChange: (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => void;
  required?: boolean;
  min?: number | string;
  max?: number | string;
  step?: number | string;
  pattern?: string;
  placeholder?: string;
  hint?: string;
  tooltip?: string;
  error?: string;
  disabled?: boolean;
  rows?: number;
  options?: Array<{ value: string | number; label: string }>;
  className?: string;
}

const FormField: React.FC<FormFieldProps> = ({
  label,
  name,
  type = 'text',
  value,
  onChange,
  required = false,
  min,
  max,
  step,
  pattern,
  placeholder,
  hint,
  tooltip,
  error,
  disabled = false,
  rows = 3,
  options = [],
  className = ''
}) => {
  const [showPassword, setShowPassword] = useState(false);

  const renderInput = () => {
    const commonProps = {
      id: name,
      name,
      required,
      disabled,
      className: `form-control ${error ? 'error' : ''}`,
    };

    if (type === 'checkbox') {
      return (
        <input
          {...commonProps}
          type="checkbox"
          checked={value as boolean}
          onChange={onChange}
          className="form-checkbox"
        />
      );
    }

    if (type === 'textarea') {
      return (
        <textarea
          {...commonProps}
          value={value as string}
          onChange={onChange}
          placeholder={placeholder}
          rows={rows}
        />
      );
    }

    if (type === 'select') {
      return (
        <select
          {...commonProps}
          value={value as string | number}
          onChange={onChange}
        >
          {options.map((option) => (
            <option key={option.value} value={option.value}>
              {option.label}
            </option>
          ))}
        </select>
      );
    }

    // Password field with toggle
    if (type === 'password') {
      return (
        <div className="password-input-wrapper">
          <input
            {...commonProps}
            type={showPassword ? 'text' : 'password'}
            value={value as string | number}
            onChange={onChange}
            placeholder={placeholder}
          />
          <button
            type="button"
            className="password-toggle-btn"
            onClick={() => setShowPassword(!showPassword)}
            disabled={disabled}
            aria-label={showPassword ? 'Şifreyi gizle' : 'Şifreyi göster'}
          >
            {showPassword ? (
              <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                <path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24"></path>
                <line x1="1" y1="1" x2="23" y2="23"></line>
              </svg>
            ) : (
              <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path>
                <circle cx="12" cy="12" r="3"></circle>
              </svg>
            )}
          </button>
        </div>
      );
    }

    return (
      <input
        {...commonProps}
        type={type}
        value={value as string | number}
        onChange={onChange}
        min={min}
        max={max}
        step={step}
        pattern={pattern}
        placeholder={placeholder}
      />
    );
  };

  if (type === 'checkbox') {
    return (
      <div className={`form-group checkbox-group ${className}`}>
        <label className="checkbox-label">
          {renderInput()}
          <span className="checkbox-text">
            {label}
            {tooltip && (
              <Tooltip content={tooltip}>
                <span className="info-icon">ℹ️</span>
              </Tooltip>
            )}
          </span>
        </label>
        {hint && <small className="form-hint">{hint}</small>}
        {error && <div className="form-error">{error}</div>}
      </div>
    );
  }

  return (
    <div className={`form-group ${className}`}>
      <label htmlFor={name} className="form-label">
        {label}
        {required && <span className="required-mark">*</span>}
        {tooltip && (
          <Tooltip content={tooltip}>
            <span className="info-icon">ℹ️</span>
          </Tooltip>
        )}
      </label>
      {renderInput()}
      {hint && <small className="form-hint">{hint}</small>}
      {error && <div className="form-error">{error}</div>}
    </div>
  );
};

export default FormField;
